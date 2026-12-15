using System.Text.Json;
using System.Security.Cryptography;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
void Check(bool ok, string why) { if (!ok) throw new InvalidOperationException(why); }
var data = BotSession.GameData.Load(args[0]); var src = TapeFile.Load(args[1]);
Check(VideoTape.DataFingerprint(data.Root, 3) == "8f495a4803c97ec0fa1136b9", "wrong data");
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[1]))) == "4ba7736577d27b23cd8b9c2f7939105e74c4f5c75bb5d391b50333dfcc4a3f61", "wrong source");
var s = HeadlessVideo.StartAtTitle(data, 503003u); var b = BotSession.Attach(s, data, "輕船西航里斯本"); var d = new TrialDriver(s, new SessionExecutor(s), false);
using var tw = new TapeWriter(args[2], src.Head);
var prior = src; foreach (var x in prior.Ops.Take(29362)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(29362, 27610, "6b9c3aa681c5d7c2");
// Reuse only normal menu/button templates, not their results.
void Send(int i)
{
    if (d.Ops >= 29362 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
    var x = src.Ops[i - 1];

    var r = d.Replay(x, true); r.Day = r.Tick / 48;
    Check(r.K == x.K && r.Ok, $"action {i} rejected {r.Reason} {VideoTape.FlowSig(s)}"); tw.Write(r);
    if (r.Act != "SailStep" || r.Tick % 48 == 0) Console.WriteLine($"OP {d.Ops} cmd{i} {r.Act}/{r.K} {r.Tick} {r.Gold} {r.FlowSig}");
}
void Clear()
{
    for (int j = 0; j < 100; j++)
    {
        if (s.Pending.Kind == PendingKind.EventDialog) { Send(41346); continue; }
        if (s.Screen.Dialogs.Count > 0) { Send(41343); continue; }
        return;
    }
    throw new Exception("unexpected chain");
}
void Sleep() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Clear(); Send(41347); }
void Seq(int i, int j) { for (; i <= j; i++) Send(i); }
void Exit(string why)
{
    tw.End(new TapeEnd { Stop = "未完賽 早西" + why, Ops = d.Ops, Days = Tick() / 48, RuleSig = d.SignNow(), FlowSig = VideoTape.FlowSig(s) });
}
var nav = new Uw4.Bot.Nav.SeaNavigator(b, b.Queries, new List<string>());
int X() => b.PlayerFleet.PosX; int Y() => b.PlayerFleet.PosY;
void State()
{
    Console.WriteLine($"STATE n{d.Ops} t{Tick()} g{b.Gold} pos{X()},{Y()} town{b.CurrentTown} {VideoTape.FlowSig(s)} ships {string.Join(' ', b.PlayerShips.Select(sh => $"{sh.Durability}/{sh.SailorCount}w{sh.Water}f{sh.Food}"))} items {string.Join(' ', new[] { 21, 111, 114, 148, 149, 155, 162, 174, 181 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
}
void App(PlayerAction pa)
{
    var rr = d.Execute(new TrialOp(TrialOpKind.Submit, pa, false, "華梅北海", pa.ToString()!, "A")); rr.RuleSig = d.SignNow(); rr.Day = rr.Tick / 48; Check(rr.Ok, "rejected " + pa + " " + rr.Reason); tw.Write(rr);
}
int D(int v) => ((v + 128) & 255) - 128;
void Safe()
{
    Check(!q.Sailing.IsAutoSailing, "automatic");
    for (int i = 0; i < w.Fleets.Length; i++)
    {
        var f = w.Fleets[i]; if (i == w.PlayerFleetId || (f.NavigationFlags & 1) != 0 || f.ShipInstanceIds[0] >= w.Ships.Length) continue;
        int z = Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y()));
        if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= 40 && b.PlayerShips.Sum(a => a.Food) >= 40 && b.PlayerShips.Sum(a => a.Durability) >= 85, "supply or damage");
}
bool beforeThirdLetter = false;
void Go(int port, int day, params (int x, int y, int range, bool slow)[] leg)
{
    int held = 0;
    foreach (var pt in leg)
    {
        double nearest = double.MaxValue; int bad = 0;
        State();
        for (; Tick() / 48 <= day;)
        {
            Clear(); Safe(); if (Tick() % 48 == 0) West(); if (beforeThirdLetter && Tick() / 48 == 587) return;
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                Check(port >= 0 && s.Pending.MsgId == 72 && Math.Abs(w.TownStatics[port].MapX - X()) < 80 && Math.Abs(w.TownStatics[port].MapY - Y()) < 80, "unknown dock query"); Send(41616); Clear(); State(); Check(b.CurrentTown == port, "wrong port"); return;
            }
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea");
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (dist <= pt.range || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > 22) throw new Exception("no progress");
            double scale = 29.8 / dist;
            int wx = (int)Math.Round(dx * scale), wy = (int)Math.Round(dy * scale); int target = q.Sailing.Atan256(wx, wy);
            bool slow = pt.slow || port != 66 && Math.Abs(D(target - o.Heading)) > 34;
            if (q.Sailing.IsHalfSail != slow) App(new ToggleHalfSail(slow));
            if (Math.Abs(D(target - (o.Rudder ?? o.Heading))) >= 2) App(new SteerWheel(wx, wy));
            int best = nav.BestSailAngle(Math.Abs(D(target - o.Heading)) > 16 ? target : o.Heading, X(), Y());
            int turn = D(best - w.PlayerFleetSailAngle); int delta = slow || Math.Abs(turn) <= 4 ? 0 : Math.Sign(turn) * 4;
            if (held != delta) { App(new HoldControls(null, delta)); held = delta; }
            if (Tick() % 12 == 0 || dist < 15) Console.WriteLine($"POS {d.Ops} {Tick()} {X()} {Y()} {pt.x} {pt.y} h{o.Heading} des{target} sa{o.SailAngle} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}");
            Send(41615);
        }
        Check(Tick() / 48 <= day, "time");
    }
    if (port >= 0) throw new Exception("unprompted port");
}
void Leave() { App(new EnterFacility(3)); Clear(); App(new SelectPierMenu(0)); Clear(); App(new SelectDepartMenu(0)); Clear(); }
void Fill() { App(new EnterFacility(3)); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 54) Send(41618); Clear(); State(); if (s.Pending.Screen == ScreenId.PierMenu) App(new SelectPierMenu(3)); Clear(); State(); Check(b.Gold > 1500, "low balance"); }
void Americas()
{
    Console.WriteLine($"ITEMS {string.Join(' ', Enumerable.Range(0, w.Items.Length).Where(id => (w.Items[id].Flags & 4) != 0).Select(id => $"{id}:{w.Items[id].Flags}"))}"); Console.WriteLine($"TREAS {string.Join(' ', Enumerable.Range(0, w.Items.Length).Where(id => new[] { 32, 97, 200 }.Contains(id) || (w.Items[id].Flags & 3) == 1).Select(id => $"{id}:k{data.Texts.ItemCategory(id)}r{w.Items[id].RegionIndex}f{w.Items[id].Flags}"))}");
    foreach (int x in new[] { 12, 16 }) Console.WriteLine($"AF {x} g{w.Forces[x].TreasuryGold} cap{w.Forces[x].CapitalTownId} rel{SchemeRules.State(w, 3, x)}");
    var foe = w.Forces[19];
    Console.WriteLine($"AREA cap{foe.CapitalTownId} over{foe.OverlordForceId} rel{SchemeRules.State(w, 3, 19)} g{foe.TreasuryGold} myg{b.Gold} items {string.Join(' ', new[] { 165, 167, 168, 171, 172, 142, 114, 32 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
    foreach (int k in Enumerable.Range(0, w.Forces.Length).Where(k => w.Forces[k].CapitalTownId != 98)) Console.WriteLine($"INFL {k} {string.Join(',', w.Forces[k].SeaAreaInfluence)}");
    foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => new[] { 23, 38, 40, 47 }.Contains(k) || w.Fleets[k].ForceId is 12 or 16 or 19))
    {
        var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}");
    }
    foreach (int j in Enumerable.Range(0, w.Towns.Length).Where(z => z == 10 || z == 33 || z >= 61 && z <= 71 || Pct(z, 19) > 0 || Pct(z, 12) > 0 || Pct(z, 16) > 0)) { var t = w.Towns[j]; Console.WriteLine($"PORT {j} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); }
    foreach (var sh in b.PlayerShips) Console.WriteLine($"ROOM {string.Join(',', sh.CargoSlots.Take(sh.RoomTypes.Count(x => x == 10)).Select(z => z.CommodityId))} TYPES {string.Join(',', sh.RoomTypes)}");
}
void Find(int id) { var tar = w.Items[id]; var rr = q.SeaSearch.Radius(); double dist = Math.Sqrt(Math.Pow(tar.PosX - X(), 2) + Math.Pow(tar.PosY - Y(), 2)); Console.WriteLine($"RADIUS {id} {dist}/{rr} pos={X()},{Y()}"); Check(dist <= rr, "outside"); App(new OpenExplore()); Check(s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is >= 2272 and <= 2279, "explore prompt"); Send(33371); Clear(); State(); Check((w.Items[id].Flags & 4) != 0, "no find"); }
void Evidence()
{
    Console.WriteLine($"EVENTS {string.Join(',', s.PlayedEvents)}");
    Console.WriteLine($"BAG {string.Join(' ', new[] { 21, 32, 71, 97, 114, 142, 148, 149, 155, 162, 164, 165, 167, 168, 171, 172, 174, 181, 200 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
    foreach (var sh in b.PlayerShips) Console.WriteLine($"HOLD figure={ShipyardRules.FigureheadOf(sh)} cargo={sh.RoomTypes.Count(z => z == 10)} free={sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == 106)}");
    foreach (var j in new[] { 0, 7, 10, 33 }) Console.WriteLine($"MARKET {j} {string.Join(' ', w.TownStatics[j].SpecialtySlots.Select(z => z.CommodityId))}");
}
int V(int j) { var t = w.Towns[j]; var cal = Uw4.Core.Time.Calendar.At(Tick()); return (t.EconomyDev + t.MilitaryDev + 7 * j + 47 * ((int)(Tick() / 17520) + cal.MonthIndex + cal.DayInMonth)) % 600; }
void West()
{
    State(); Americas(); var f = w.Forces[19];
    Console.WriteLine($"WEST n{d.Ops} t{Tick()} g{b.Gold} P3={q.Ability.GetPersonStat(3, 8, 19, 0)} C={q.Schemes.Scheming()} gate={V(b.CurrentTown)} f43={w.Items[43].Flags} NW={w.Forces[3].SeaAreaInfluence[6]} enemy={f.SeaAreaInfluence[6]}");
    foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 19)) Console.WriteLine($"POST {Tick()} k{k.Kind} due{k.ExpireTick}");
}

void CheckWest() { West(); Check(!Enumerable.Range(0, w.Towns.Length).Any(j => Pct(j, 19) > 0 && j != 65 && j != 66 && j != 67), "new enemy city"); }
void WestPost(int dest)
{
    Check(V(b.CurrentTown) < q.Schemes.Scheming(), "actual gate");
    Seq(41683, 41688);
    string name = q.Schemes.ForceName(19);
    Console.WriteLine($"QUEST {name} {string.Join('|', s.Pending.MenuOptions.Select(m => m.Text))}");
    var foe = s.Pending.MenuOptions.Single(m => m.Enabled && m.Text.Contains(name));
    App(new ChooseMenuItem(foe.Index)); Clear();
    Console.WriteLine($"CHOOSE {w.TownStatics[dest].Name} {string.Join('|', s.Pending.MenuOptions.Select(m => m.Text))}");
    var town = s.Pending.MenuOptions.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dest].Name));
    App(new ChooseMenuItem(town.Index)); Clear();
    Check(s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 1124, "confirm"); Send(28163); Clear(); Send(41694); CheckWest();
}
void InvestTown(int n)
{
    int j = b.CurrentTown, c = (int)q.Investment.CalcInvestRange(j, 0), m = (int)q.Palace.MilitaryStep(j);
    bool mil = m < c; int step = mil ? m : c; Check(n > 0 && n <= 20 && b.Gold - step * n >= 105000, "payment cap");
    if (mil) Seq(41627, 41629); else { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); }
    Console.WriteLine($"PAY {j} {mil} {n} {step} {s.Pending.Step} {s.Pending.MaxAmount}");
    Check(s.Pending.Step == step && n * step <= s.Pending.MaxAmount, "step"); App(new CommercialInvest(n * step)); Clear(); if (mil) Send(41632); else { App(new SelectTradeMenu(3)); Clear(); }
    CheckWest();
}
// Three letters to T67, then lock the capital to four shares.
CheckWest(); Seq(41679, 41682); West(); WestPost(67); WestPost(67);
if (V(65) < q.Schemes.Scheming() && Pct(67, 19) > 0) WestPost(67); Seq(41720, 41723);
for (int i = 0; i < 2 && Pct(65, 19) > 4 && Tick() / 48 < 580; i++) { Check(Pct(65, 19) <= 28, "sudden shares"); InvestTown(Math.Min(20, Pct(65, 19) - 4)); }
West();
Gate(29419, 27850, "9c2babe172b4cd2e");
bool Away() { return new[] { 23, 38, 40, 47 }.All(i => Math.Max(Math.Abs(w.Fleets[i].PosX - X()), Math.Abs(w.Fleets[i].PosY - Y())) > 160) && w.Fleets[47].PosX > 9470 && w.Fleets[47].CurrentTownId == 65; }
// Cross from Veracruz and turn north at the D587 mail.
West(); for (int k = 1; k <= 3 && !Away(); k++) { Sleep(); West(); }
Check(Away(), "ship not gone"); Leave();
Go(-1, 589, (9320, 7720, 12, false), (9280, 7584, 12, false), (9176, 7506, 4, true)); Find(43); West();
beforeThirdLetter = true; Go(-1, 587, (9880, 7352, 17, false), (10200, 7384, 12, false)); beforeThirdLetter = false;
Gate(29778, 28176, "c5b879db955e9e58");
West(); Go(61, 599, (10197, 7383, 10, false), (10544, 7336, 8, false), (10752, 7416, 7, false), (10841, 7412, 1, true)); Check(s.PlayedEvents.Contains(63), "E63"); West(); Fill();
Send(29849); Clear(); Seq(29852, 29854); Check(s.Pending.MsgId == 1274, "#43 sale"); Send(29855); Clear(); Seq(29859, 29863); Check(s.Pending.MsgId == 1010, "#86"); Send(29864); Clear(); Send(29869); West(); Check((w.Items[86].Flags & 3) == 1, "#86 missing");

Gate(29943, 28268, "3f99a554b6984e04");
// T61: mixed shares and four letters targeting T65.
West(); Check(Pct(61, 18) == 84 && Pct(61, 3) == 0, "share"); Seq(29870, 29873); Console.WriteLine($"CONTRACT {s.Pending.Step}"); Check(s.Pending.Step * 16 <= 12000, "quote"); App(new CommercialInvest((int)s.Pending.Step * 16)); Clear(); Send(29876); West(); Check(Pct(61, 18) == 84 && Pct(61, 3) == 16, "mixed"); Sleep(); West(); CheckWest(); Check(Pct(66, 19) <= 18 && Pct(67, 19) == 0, "D590 miss"); Sleep(); West(); Seq(41679, 41682); for (int day = 591; day < 595; day++)
{
    bool Close(int k) { var f = w.Fleets[k]; return f.ActionTargetTownId == 66 && Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y())) < 500; }
    Check(!Close(23) || !Close(40), "close"); Check(Tick() / 48 == day && Pct(65, 19) > 0, "check"); WestPost(65);
}
Seq(41720, 41723); West(); Console.WriteLine($"T66 {V(66)}");
Gate(30018, 28604, "040985695a6e4f2d");
// Wait east of T66 until both traffic lanes clear.
bool Westbound() { return new[] { 23, 40 }.All(i => { var f = w.Fleets[i]; return f.PosX <= 9912 && f.ActionTargetTownId != 66; }) && new[] { 38, 47 }.All(i => w.Fleets[i].ActionTargetTownId != 66); }
Leave(); Go(-1, 604, (10752, 7416, 7, false), (10672, 7440, 9, false), (10544, 7544, 8, false), (10336, 7576, 8, false), (10240, 7496, 6, true)); West();
if (!Westbound()) { App(new ToggleAnchor(true)); while (Tick() <= 29038 && !Westbound()) { Safe(); Send(41615); Clear(); Check(s.Pending.Screen == ScreenId.OceanSceneView, "not ocean"); if (Tick() % 48 == 0) West(); } Check(Westbound(), "D604 blockade"); App(new ToggleAnchor(false)); }

Gate(30404, 28902, "d871119c8f35157e");
// Use the north arc at full sail rather than half sail into the headwind.
West(); Go(66, 604, (10068, 7464, 22, false), (10080, 7604, 1, false)); CheckWest(); Check(Tick() < 29040, "time miss"); int left = Pct(66, 19); Check(w.Forces[19].CapitalTownId == 65 && new[] { 23, 40, 38, 47 }.All(i => w.Fleets[i].ActionTargetTownId != 66) && left >= 11 && left <= 15 && Pct(66, 3) + left == 100, "wrong stock inbound"); InvestTown(left);
Gate(30513, 29027, "f03c33c5b7f75b91");
Sleep(); West(); Evidence();
Gate(30528, 29075, "1a26b2feef490d15");
Check(w.Forces[19].CapitalTownId == 98 && !Enumerable.Range(0, w.Towns.Length).Any(j => Pct(j, 19) > 0), "F19 active");
Exit("新陸" + Tick() / 48);
