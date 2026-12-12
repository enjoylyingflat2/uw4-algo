// Make a short uw4-video-tape/1 test: title -> hero N opening -> plaza shopkeeper clicks (phase 推骰) -> normal policy ops.
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;

string root = args[0], outPath = args[1];
int hero = int.Parse(args[2]); int clicks = int.Parse(args[3]); int tail = int.Parse(args[4]);
uint seed = args.Length > 5 ? uint.Parse(args[5]) : 20261124;   // any uint; 20261124 is only an example
string commit = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("git", $"-C \"{root}\" rev-parse HEAD") { RedirectStandardOutput = true })!.StandardOutput.ReadToEnd().Trim();
var data = BotSession.GameData.Load(root);
GameSession s = HeadlessVideo.StartAtTitle(data, seed);
BotSession bs = BotSession.Attach(s, data, $"title→newgame_{hero}");
var log = new List<string>();
var policy = new TrialPolicy(bs, hero, log);
var driver = new TrialDriver(s, new SessionExecutor(s), signEveryStep: false);
var head = new TapeHead { Source = "claude test tape (fast-forward check)", Hero = hero, Seed = seed, BotSeed = seed,
    DataFingerprint = VideoTape.DataFingerprint(data.Root, hero), Commit = commit,
    StartRuleSig = VideoTape.RuleSig(s), StartFlowSig = VideoTape.FlowSig(s), Created = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
int n = 0;
var tw = new TapeWriter(outPath, head);
// Order: Execute -> policy.Observe -> fill Day -> sign -> write.
void Put(TapeRecord r, bool sign) { if (sign) r.RuleSig = driver.SignNow(); r.Day = bs.ElapsedDays; tw.Write(r); n++; }
bool InTown() { var sc = s.Screen; return sc.Title == null && bs.World.Fleets.Length > 0 && sc.TopScreen == ScreenId.TownSceneView && sc.Dialogs.Count == 0 && sc.Event == null && (sc.TownInfo?.TownId ?? -1) >= 0; }
for (int g = 0; g < 3000 && !InTown(); g++) { var op = policy.Next(); var r = driver.Execute(op); policy.Observe(op, r.Ok, r.Reason); Put(r, true); }
Console.WriteLine($"data fingerprint {head.DataFingerprint} commit {commit}");
Console.WriteLine($"opening done ops={n} town={s.Screen.TownInfo?.TownId} day={bs.ElapsedDays} rng={bs.World.RngState}");
const string G = "目標：測試推骰快轉";
Put(driver.Execute(new TrialOp(TrialOpKind.Submit, new EnterFacility(0), false, G, "進廣場", "TAS")), true);
while (s.Screen.Dialogs.Count > 0) Put(driver.Execute(new TrialOp(TrialOpKind.Dismiss, null, false, G, "看完對話", "TAS")), true);
Console.WriteLine($"plaza screen={s.Screen.TopScreen} pending={s.Pending?.Screen}");
var seg = new List<TapeRecord>();
int i;
for (i = 1; i <= clicks; i++)
{
    if (s.Pending.Screen != ScreenId.PlazaMenu) { Console.WriteLine($"stop at click {i}: pending {s.Pending.Screen}"); break; }
    var r = driver.Execute(new TrialOp(TrialOpKind.Submit, new ChooseMenuItem(0), false, G, $"點店主 {i}/{clicks}", "推骰"));
    if (!r.Ok) Console.WriteLine($"click {i} rejected: {r.Reason}");
    r.Day = bs.ElapsedDays; seg.Add(r);
    while (s.Screen.Dialogs.Count > 0) { var d = driver.Execute(new TrialOp(TrialOpKind.Dismiss, null, false, G, $"點店主 {i}/{clicks}", "推骰")); d.Day = bs.ElapsedDays; seg.Add(d); }
}
if (seg.Count > 0) seg[^1].RuleSig = driver.SignNow();   // dice segment: only its last op carries a rule signature
foreach (var r in seg) { tw.Write(r); n++; }
Console.WriteLine($"clicks done {i - 1}, seg ops {seg.Count}, total {n}, gold={bs.World.Forces[bs.World.PlayerForceId].TreasuryGold} rng={bs.World.RngState} tick={bs.World.WorldTick}");
Put(driver.Execute(new TrialOp(TrialOpKind.Submit, new LeaveFacility(), false, G, "離開廣場", "TAS")), true);
while (s.Screen.Dialogs.Count > 0) Put(driver.Execute(new TrialOp(TrialOpKind.Dismiss, null, false, G, "看完對話", "TAS")), true);
int t0 = n;
for (int k = 0; k < tail; k++)
{
    var op = policy.Next();
    if (op.Kind == TrialOpKind.Done) break;
    var r = driver.Execute(op); policy.Observe(op, r.Ok, r.Reason); Put(r, true);
}
Console.WriteLine($"tail ops {n - t0}, day={bs.ElapsedDays}, town={s.Screen.TownInfo?.TownId}, top={s.Screen.TopScreen}");
tw.End(new TapeEnd { Stop = "test end", Ops = driver.Ops, Days = bs.ElapsedDays, RuleSig = VideoTape.RuleSig(s), FlowSig = VideoTape.FlowSig(s) });
File.WriteAllLines(Path.ChangeExtension(outPath, ".log"), log);
tw.Dispose();
