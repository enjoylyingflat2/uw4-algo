// duet/huamei-a：李華梅路線 Bot。
//   run   --game <遊戲倉庫> --seed <uint> [--max-days N] [--minutes M] [--tape out.tape.jsonl] [--log out.log]
// 不給 --tape 是搜尋模式（直接送、不簽章，行為與錄帶相同）；給了就全程經同一個 TrialDriver 寫 uw4-video-tape/1。
using System.Text;
using System.Text.Json;
using Uw4.Bot.Harness;
using Uw4.Bot.Speedrun;

string Arg(string name, string def) { int i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : def; }
string cmd = args.Length > 0 ? args[0] : "run";
string game = Path.GetFullPath(Arg("--game", Path.Combine(AppContext.BaseDirectory, "../../../../../../uw4-game")));
switch (cmd)
{
    case "run":
        {
            string? tape = Arg("--tape", "") is { Length: > 0 } t ? Path.GetFullPath(t) : null;
            string commit = "";
            if (tape != null)
            {
                var psi = new System.Diagnostics.ProcessStartInfo("git", $"-C \"{game}\" rev-parse HEAD") { RedirectStandardOutput = true };
                commit = System.Diagnostics.Process.Start(psi)!.StandardOutput.ReadToEnd().Trim();
            }
            var cfg = new HuameiConfig(Seed: uint.Parse(Arg("--seed", "1")), MaxDays: long.Parse(Arg("--max-days", "3650")),
                MaxSteps: int.Parse(Arg("--max-steps", "3000000")), Minutes: double.Parse(Arg("--minutes", "30")),
                Stage: Arg("--stage", "econ"), TapePath: tape, Commit: commit);
            var runner = new HuameiRunner(BotSession.GameData.Load(game), cfg);
            var res = runner.Run();
            string log = Arg("--log", "");
            if (log.Length > 0)
            {
                File.WriteAllLines(log, runner.Log, new UTF8Encoding(false));
                File.WriteAllLines(log + ".visits.txt", runner.Visits, new UTF8Encoding(false));
            }
            Console.WriteLine("HUAMEI_JSON:" + JsonSerializer.Serialize(res, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
            return 0;
        }
    case "events":
        {
            // events --game <repo> --ids 268,269 : place, first line and trigger requirements of hero 3's events.
            var data = BotSession.GameData.Load(game);
            var k = new Uw4.Bot.Graph.GameKnowledge(data.DataDir, data.SavesDir);
            var g = Uw4.Bot.Graph.EventGraphBuilder.Build(k, int.Parse(Arg("--hero", "3")));
            foreach (var id in Arg("--ids", "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse))
            {
                if (!g.ByEvent.TryGetValue(id, out var n)) { Console.WriteLine($"E{id}: none"); continue; }
                Console.WriteLine($"E{id} @ {n.PlaceText} | {n.Label} | core {n.PlayableInCore}");
                foreach (var r in n.TriggerRequirements)
                    Console.WriteLine($"   need: {r.Text}" + (r.Alternatives.Count > 1 ? $"  [{string.Join(" OR ", r.Alternatives.Select(a => a.Text))}]" : ""));
                foreach (var e in n.Effects.Where(e => e.ReachableInCore).Take(12))
                    Console.WriteLine($"   eff#{e.Pc}: {e.Effect}");
            }
            return 0;
        }
    default:
        Console.Error.WriteLine($"unknown command {cmd}");
        return 2;
}
