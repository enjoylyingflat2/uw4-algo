using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;

const int hero = 3;
const string commit = "e63c7e7437531c3182a439eb2e4a905b3454ca9c";
const string phase = "東亞開局";
const string goal = "從標題開始，完成杭州開場；未完賽";
if (args.Length != 3) throw new ArgumentException("usage: Opening <core-root> <tape> <uint-seed>");
var data = BotSession.GameData.Load(args[0]);
uint seed = uint.Parse(args[2]);
string fingerprint = VideoTape.DataFingerprint(data.Root, hero);
if (fingerprint != "8f495a4803c97ec0fa1136b9") throw new InvalidOperationException("Wrong Core data");
using (var git = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("git", $"-C \"{data.Root}\" rev-parse HEAD") {RedirectStandardOutput = true})!)
{
    string actual = git.StandardOutput.ReadToEnd().Trim();
    git.WaitForExit();
    if (git.ExitCode != 0 || actual != commit) throw new InvalidOperationException("Wrong Core commit");
}
GameSession session = HeadlessVideo.StartAtTitle(data, seed);
var bot = BotSession.Attach(session, data, "bot02-huamei-a");
var policy = new TrialPolicy(bot, hero, new List<string>());
var driver = new TrialDriver(session, new SessionExecutor(session));
using var tape = new TapeWriter(args[1], new TapeHead {
    Source = "bot02 A：未完賽", Hero = hero, Seed = seed, BotSeed = seed, Commit = commit,
    DataFingerprint = fingerprint, StartRuleSig = VideoTape.RuleSig(session), StartFlowSig = VideoTape.FlowSig(session)
});
bool InHangzhou() => session.Screen.TopScreen == ScreenId.TownSceneView
    && session.Screen.TownInfo?.TownId == 54 && session.Screen.Dialogs.Count == 0 && session.Screen.Event == null;
while (!InHangzhou()) {
    if (driver.Ops >= 128) throw new InvalidOperationException("Opening did not reach Hangzhou");
    var step = policy.Next() with { Phase = phase, Goal = goal, Doing = driver.Ops switch {
        0 => "選新遊戲", 1 => "選李華梅", 2 => "確認開局", _ => "按畫面推進開場劇情"
    }};
    if (step.Sea || step.Action is not (null or ChooseMenuItem or AdvanceDialog))
        throw new InvalidOperationException($"Outside opening scope: {step.Action}");
    var record = driver.Execute(step);
    if (record.Ok == false) throw new InvalidOperationException(record.Reason ?? "Opening operation rejected");
    policy.Observe(step, record.Ok, record.Reason);
    record.Day = bot.World.WorldTick / 48;
    tape.Write(record);
}
tape.End(new TapeEnd { Stop = "未完賽：杭州開場，尚未拿證", Ops = driver.Ops,
    Days = bot.World.WorldTick / 48, RuleSig = VideoTape.RuleSig(session), FlowSig = VideoTape.FlowSig(session) });
Console.WriteLine($"未完賽：杭州 tick={bot.World.WorldTick} ops={driver.Ops} gold={bot.World.Forces[bot.World.PlayerForceId].TreasuryGold}");
