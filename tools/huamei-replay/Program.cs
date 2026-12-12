using System.IO.Compression;
using System.Text.Json;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;

if (args.Length is < 2 or > 3)
    throw new ArgumentException("Expected: <uw4-game directory> <fixed operations .jsonl.gz> [title seed]");

var data = BotSession.GameData.Load(args[0]);
var seed = args.Length == 3 ? uint.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture) : 503003u;
var session = Uw4.Bot.Video.HeadlessVideo.StartAtTitle(data, seed);
var bot = BotSession.Attach(session, data, "title→newgame_3");
var types = typeof(PlayerAction).Assembly.GetTypes()
    .Where(t => !t.IsAbstract && typeof(PlayerAction).IsAssignableFrom(t))
    .ToDictionary(t => t.Name);

int actions = 0, checkpoints = 0;
using var input = File.OpenRead(args[1]);
using var gzip = new GZipStream(input, CompressionMode.Decompress);
using var reader = new StreamReader(gzip);
while (reader.ReadLine() is { } line)
{
    using var json = JsonDocument.Parse(line);
    var item = json.RootElement;
    var kind = item.GetProperty("t").GetString();
    var index = item.GetProperty("n").GetInt32();
    if (kind == "h")
    {
        if (index != actions ||
            item.GetProperty("tick").GetInt64() != bot.World.WorldTick ||
            item.GetProperty("hash").GetString() != ActionTape.StateHash(bot))
            throw new InvalidDataException($"Checkpoint diverged after input {actions}.");
        checkpoints++;
        continue;
    }
    if (index != actions + 1)
        throw new InvalidDataException($"Wrong input index: {index}.");

    var accepted = kind switch
    {
        "a" => bot.TrySubmit((PlayerAction)item.GetProperty("args")
            .Deserialize(types[item.GetProperty("kind").GetString()!])!),
        "y" => bot.TryAnswer(item.GetProperty("yes").GetBoolean()),
        _ => throw new InvalidDataException($"Unknown item type: {kind}.")
    };
    if (accepted != item.GetProperty("ok").GetBoolean())
        throw new InvalidDataException($"Input {index} diverged: {bot.LastReject}.");
    if (session.Pending.Kind != PendingKind.EventDialog)
        session.DismissAllDialogs();
    actions++;
}

Console.WriteLine($"{actions} actions; {checkpoints} checkpoints; tick {bot.World.WorldTick}; " +
    $"gold {bot.Gold}; {ActionTape.StateHash(bot)}");
