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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "d86c55a40a6c0426822ba8de4bfb8281ee9905bb9030c05ea6e59473aa58e28e", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(44040)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(44040, 42570, "d6d3824bbe1c6ec6");
int stage = 0; void Send(int i)
{
    if (d.Ops >= 44040 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
void Sleep() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Month(); Send(41347); }
void Seq(int i, int j) { for (; i <= j; i++) Send(i); }
void Exit(string why)
{
    tw.End(new TapeEnd { Stop = "未完賽 早西" + why, Ops = d.Ops, Days = Tick() / 48, RuleSig = d.SignNow(), FlowSig = VideoTape.FlowSig(s) });
}
void Read()
{
    Console.WriteLine($"MORN {d.Ops} t{Tick()} rel{SchemeRules.State(w, 3, 4)} g{b.Gold} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} T3={Pct(3, 3)}/{Pct(3, 1)} T4={Pct(4, 3)} T5={Pct(5, 3)}/{Pct(5, 5)} P3={q.Ability.GetPersonStat(3, 8, 19, 0)} North={string.Join(',', new[] { 1, 2, 3, 4, 5 }.Select(i => w.Forces[i].SeaAreaInfluence[0]))} F4={w.Forces[4].TreasuryGold}");
    foreach (int idx in new[] { 8, 24, 25, 46 }) { var f = w.Fleets[idx]; Console.WriteLine($"F4MOV {Tick()} {idx} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); }
    foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 4)) Console.WriteLine($"POST {Tick()} k{k.Kind} due{k.ExpireTick}");
    foreach (int j in Enumerable.Range(0, w.Towns.Length).Where(y => y < 6 || y == 90 || Pct(y, 4) > 0)) { var t = w.Towns[j]; Console.WriteLine($"NPORT {j} {t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); }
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
void ProxyLog() { var f = w.Fleets[63]; Console.WriteLine($"PROXY {d.Ops} {Tick()} {b.Gold} commander{f.CommanderPersonId} mode{f.ActionOrderMode} flags{f.NavigationFlags} pos{f.PosX},{f.PosY} target{f.ActionTargetTownId} crew={string.Join(',', f.ShipInstanceIds.Where(i => i < w.Ships.Length).Select(i => $"{i}:{w.Ships[i].SailorCount}"))} #86 {w.Items[86].Flags} p18 {q.Proxy.Leadership(18)} #114 {ShipyardRules.FigureheadOf(w.Ships[8])}"); }

void ProxyTwo() { var f = w.Fleets[64]; Console.WriteLine($"PROXY2 {d.Ops} {Tick()} {b.Gold} commander{f.CommanderPersonId} mode{f.ActionOrderMode} flags{f.NavigationFlags} pos{f.PosX},{f.PosY} target{f.ActionTargetTownId} crew={string.Join(',', f.ShipInstanceIds.Where(i => i < w.Ships.Length).Select(i => $"{i}:{w.Ships[i].SailorCount}"))} #86 {w.Items[86].Flags} p24 {q.Proxy.Leadership(24)} #114 {ShipyardRules.FigureheadOf(w.Ships[8])}"); }

void Ledger() { ProxyLog(); ProxyTwo(); foreach (var id in new[] { 0, 1 }) { var a = w.ProxyFleetRecords[id]; Console.WriteLine($"BAL{63 + id} n{d.Ops} t{Tick()} g{b.Gold} current{a.CurrentRevenue}-{a.CurrentExpense}-{a.CarryoverLoss} last{a.PrevRevenue}-{a.PrevExpense}-{a.PrevCarryoverLoss}"); } }
void Month()
{
    Clear(); for (int rj = 0; rj < 2 && s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 99; rj++)
    {
        Ledger(); var rr = w.ProxyFleetRecords[0]; Console.WriteLine($"ASK99 amount {rr.CurrentRevenue}-{rr.CurrentExpense}-{rr.CarryoverLoss} g{b.Gold} {s.Screen.YesNo?.Text}"); Send(41618); for (int j = 0; j < 40 && s.Screen.Dialogs.Count > 0; j++) { Ledger(); Console.WriteLine($"LEDGER {d.Ops} {Tick()} g{b.Gold} {s.Screen.Dialogs[0].Line.MsgId}"); Send(s.Pending.Kind == PendingKind.EventDialog ? 41346 : 41343); }
        Ledger(); Console.WriteLine($"PAST {rr.PrevRevenue}-{rr.PrevExpense}-{rr.PrevCarryoverLoss} g{b.Gold}");
    }
}
void Safe()
{
    Check(!q.Sailing.IsAutoSailing, "automatic");
    for (int i = 0; i < w.Fleets.Length; i++)
    {
        var f = w.Fleets[i]; if (i == w.PlayerFleetId || (f.NavigationFlags & 1) != 0 || f.ShipInstanceIds[0] >= w.Ships.Length) continue;
        int z = Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y()));
        if (z <= 135 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= 25 && b.PlayerShips.Sum(a => a.Food) >= 25 && b.PlayerShips.Sum(a => a.Durability) >= 85 && w.MobileShips.Take(2).Sum(a => a.Durability) >= 85 && b.PlayerShips.All(a => a.SailorCount >= q.Ships.RequiredCrew(a)) && w.Ships[8].CaptainPersonId == 26 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
}
void Go(int port, int day, params (int x, int y, int range, bool slow)[] leg)
{
    int held = 0;
    foreach (var pt in leg)
    {
        double nearest = double.MaxValue, startdist = -1; uint tstart = Tick(); int bad = 0; uint probeT = Tick(); double probeD = -1;
        State();
        for (; Tick() / 48 <= day;)
        {
            Month(); if (stage == 405 && Tick() == 51192) return; if (stage == 404 && d.Ops == 51228) return; if (stage == 400 && Tick() == 50304) return; if (stage == 393 && Tick() == 47939) return; if (stage == 392 && Tick() == 47901) return; Safe(); if (port == -101 && w.Towns[1].TownFlags != 1) { if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 72) { Send(5953); Clear(); } State(); return; }
            if (Tick() % 48 == 0) { Ledger(); State(); }
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                if (port == 9 && s.Pending.MsgId == 72 && Math.Abs(X() - 21168) < 50 && Math.Abs(Y() - 3392) < 50) { Console.WriteLine($"HAM {s.Screen.YesNo?.Text}"); Send(5953); Clear(); continue; }
                if (port <= -2)
                {
                    int v = -port; var name = q.Villages.VillageName(v); Console.WriteLine($"VILLAGE {d.Ops} t{Tick()} {name} {s.Screen.YesNo?.Text} {X()},{Y()} fatigue{b.PlayerFleet.Fatigue}");
                    Check(s.Pending.MsgId >= 70 && s.Pending.MsgId <= 76 && q.Villages.IsDiscovered(v) && s.Screen.YesNo!.Text.Contains(name), "village query");
                    Send(41616); Clear(); State(); Console.WriteLine($"E301 {s.PlayedEvents.Contains(301)}");
                    Check(s.Pending.Screen == ScreenId.VillageMenu, "menu"); if (v == 7) Check(b.PlayerFleet.Fatigue < 45, "fatigue");
                    if (v == 4 || v == 2) { App(new ChooseMenuItem(1)); Month(); }
                    App(new ChooseMenuItem(0)); Clear(); State(); App(new ChooseMenuItem(4)); Clear(); State(); ProxyLog(); return;
                }
                Check(port >= 0 && s.Pending.MsgId == 72 && Math.Abs(w.TownStatics[port].MapX - X()) < 80 && Math.Abs(w.TownStatics[port].MapY - Y()) < 80, "unknown dock query"); Send(41616); Clear(); State(); Check(b.CurrentTown == port, "wrong port"); return;
            }
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea");
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (probeD < 0) probeD = dist;
            if (Tick() - probeT >= 24) { int wd = q.Sailing.ConditionsAt(X(), Y()).WindAngle; int th = (int)Math.Round(Math.Atan2(dx, -dy) * 128 / Math.PI); int dif = Math.Abs(D(th - wd - 128)); Console.WriteLine($"VMG24 t{Tick()} {X()},{Y()} gain{probeD - dist:f1} left{dist:f1} w{wd} h{th & 255} dif{dif}"); Check(dif > 5 || dist < 150 || probeD - dist >= 36, "headwind"); probeT = Tick(); probeD = dist; }
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); Check(startdist - dist >= 200 || dist < 200, "slow sailing"); tstart = Tick(); startdist = dist; }
            if (dist <= pt.range || pt.range >= 6 && dist < 48 && pt.range >= 20 && dist > nearest || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > 22) throw new Exception("no progress");
            double scale = 29.8 / dist;
            int wx = (int)Math.Round(dx * scale), wy = (int)Math.Round(dy * scale); int target = q.Sailing.Atan256(wx, wy);
            bool slow = pt.slow || Math.Abs(D(target - o.Heading)) > 34;
            if (q.Sailing.IsHalfSail != slow) App(new ToggleHalfSail(slow));
            if (Math.Abs(D(target - (o.Rudder ?? o.Heading))) >= 2) App(new SteerWheel(wx, wy));
            int best = nav.BestSailAngle(Math.Abs(D(target - o.Heading)) > 16 ? target : o.Heading, X(), Y());
            int turn = D(best - w.PlayerFleetSailAngle); int delta = slow || Math.Abs(turn) <= 2 ? 0 : Math.Sign(turn) * 4;
            if (held != delta) { App(new HoldControls(null, delta)); held = delta; }
            if (Tick() % 12 == 0 || dist < 15) Console.WriteLine($"POS {d.Ops} {Tick()} {X()} {Y()} {pt.x} {pt.y} h{o.Heading} des{target} sa{o.SailAngle} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}");
            if (stage >= 405) { var step = d.Execute(new TrialOp(TrialOpKind.SeaStep, new SailStep(1), false, "華梅北海", "海上畫面步", "A", true)); step.Day = step.Tick / 48; step.RuleSig = d.SignNow(); Check(step.Ok, "sea frame"); tw.Write(step); if (step.K == "c") Console.WriteLine($"CAMERA n{d.Ops} t{Tick()}"); } else Send(41615);
        }
        if (stage == 402 && Tick() == 50736) return; if (stage == 400 && Tick() == 50304) return; Check(Tick() / 48 <= day, "time");
    }
    if (port != -1) throw new Exception("unprompted port");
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


{
    stage = 384;
    Go(63, 920, (11200, 8800, 8, false), (12048, 8592, 6, false), (12554, 7874, 7, false), (12656, 7924, 1, false)); State(); Fill(); ProxyLog(); West(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); Leave(); Go(-13, 938, (16810, 5674, 10, false), (16880, 5682, 1, false)); State(); Ledger(); Read();
}
Gate(45012, 43461, "84e199657335acd6");

{
    stage = 385;
    Check(SchemeRules.State(w, 3, 4) == 0, "peace"); Go(-101, 940, (19512, 4296, 7, false), (19610, 4306, 1, false)); Read(); Go(0, 940, (19500, 4308, 7, false), (19352, 4416, 6, false), (19384, 4456, 6, false), (20064, 4392, 9, false), (20104, 4376, 6, false), (20124, 4340, 5, true), (20122, 4329, 1, true)); State(); Fill(); Console.WriteLine($"LIME {d.Ops} {Tick()} fatigue{b.PlayerFleet.Fatigue} flag32={w.EventFlags[1] & 1} slot0={s.ExportEventProgress()?.Vars[0]} E258={s.PlayedEvents.Contains(258)} #21={w.Items[21].Flags}"); for (int k = 0; k < 2 && !s.PlayedEvents.Contains(258) && s.Pending.Screen == ScreenId.TownSceneView; k++) { App(new EnterFacility(5)); Clear(); State(); }
    Console.WriteLine($"LIME {d.Ops} {Tick()} fatigue{b.PlayerFleet.Fatigue} flag32={w.EventFlags[1] & 1} slot0={s.ExportEventProgress()?.Vars[0]} E258={s.PlayedEvents.Contains(258)} #21={w.Items[21].Flags}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); ProxyLog(); foreach (int j in new[] { 0, 8, 11, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))} {string.Join(' ', u.SpecialtySlots.Select((z, i) => new { key = q.Specialty.GetSpecialtyCommodity(j, i, true), z.Stock, z.MonthlyBought }).Where(a => a.key is 90 or 91 or 93).Select(a => $"{a.key}:{a.Stock}/{a.MonthlyBought}"))}"); }
}
Gate(46004, 44292, "db4c7e8515f1c0c0");

{
    stage = 386;
    Leave(); Go(9, 954, (20156, 4324, 6, false), (20176, 4304, 5, false), (20224, 4192, 7, false), (20528, 3648, 9, false), (20920, 3624, 9, false), (21096, 3552, 8, false), (21176, 3416, 9, false), (21200, 3552, 9, false), (21384, 3752, 6, false), (21408, 3784, 6, true), (21408, 3832, 6, true), (21405, 3860, 1, true)); State(); Fill(); if (b.PlayerShips.Sum(a => a.Water) < 250) Fill(); State(); Console.WriteLine($"E214 {s.PlayedEvents.Contains(214)}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); Check(s.PlayedEvents.Contains(214) && w.Items[74].Flags == 9, "rumor"); Leave(); Go(-1, 958, (21432, 3896, 7, false), (21688, 3904, 7, false), (22300, 3857, 6, false)); Find(69); State(); Go(-1, 962, (21688, 3904, 7, false), (21440, 3896, 7, false), (21411, 3840, 5, true), (21408, 3784, 6, true), (21384, 3752, 6, false), (21200, 3552, 7, false), (21096, 3552, 7, false), (20920, 3624, 7, false), (20872, 3688, 7, false), (20880, 3826, 5, false)); Find(74); State(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); Go(5, 961, (20848, 3944, 8, false), (20960, 4016, 6, false), (20992, 4054, 1, true)); State(); Check(s.PlayedEvents.Contains(61), "E61 absent"); Fill(); Leave(); Go(3, 966, (20960, 4016, 6, true), (20472, 3992, 8, false), (20212, 4192, 8, false), (20240, 4312, 1, false)); State(); Read(); Check(s.PlayedEvents.Contains(70), "E70 absent"); int remain = 100 - w.Towns[3].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent); Check(remain >= 0 && remain <= 11, "space"); if (remain > 0) { Send(41620); Send(41621); Clear(); int price = s.Pending.Step * remain; Check(price > 0 && price <= s.Pending.MaxAmount, "price"); Console.WriteLine($"CONTRACT {remain} {price}"); App(new CommercialInvest(price)); Clear(); Send(41626); }
    State(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"ACC {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} state{w.Persons[id].State} {q.Ability.CalcAccountingCap(id)}"); Ledger();
}
Gate(47790, 45723, "bd106f5a97576a14");

{
    stage = 387;
    Fill(); Leave(); Go(0, 965, (20172, 4272, 6, false), (20137, 4278, 1, false)); State(); Fill(); Console.WriteLine($"LIME {d.Ops} {Tick()} fatigue{b.PlayerFleet.Fatigue} flag32={w.EventFlags[1] & 1} slot0={s.ExportEventProgress()?.Vars[0]} E258={s.PlayedEvents.Contains(258)} #21={w.Items[21].Flags}"); App(new EnterFacility(5)); Clear(); State(); Console.WriteLine($"E261 {s.PlayedEvents.Contains(261)} T0={w.Towns[0].FacilityBitmask:X}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"ACC {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} state{w.Persons[id].State} {q.Ability.CalcAccountingCap(id)}"); Check(s.PlayedEvents.Contains(261), "E261"); App(new EnterFacility(5)); Clear(); App(new SelectGuildMenu(1)); Clear(); foreach (int i in new[] { 69, 74 }) { Check((w.Items[i].Flags & 4) != 0, "asset"); App(new SelectItemSlot(i)); Clear(); Console.WriteLine($"SALE {i} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1274, "quote"); Send(41618); Clear(); State(); }
    Send(41136); Clear(); Send(41137); Clear(); Read(); Console.WriteLine($"P39 {w.Persons[39].TalkMark} D{Tick() / 48}"); Console.WriteLine($"DIPS {V(0)} p3staff {q.Ability.GetPersonStat(3, 8, 19, 0)} p3dip {q.Ability.GetPersonStat(3, 7, 6, 0)} p23dip {q.Ability.GetPersonStat(23, 7, 6, 0)} p39={w.GetPerson(39).TalkMark}"); Ledger(); State();
}
Gate(47874, 45746, "7abb9a7e0d227af1");

{
    stage = 388;
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 6000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    Send(41150); Month(); Console.WriteLine($"PLAN {string.Join('|', s.Pending.MenuOptions!.Select(m => m.Text))}"); Check(s.Pending.Screen == ScreenId.EventChoiceMenu && s.Pending.MenuOptions!.Count == 3, "choice"); Send(41156); Month(); State(); Read(); Console.WriteLine($"LONDON E255 {s.PlayedEvents.Contains(255)} E90 {s.PlayedEvents.Contains(90)} #174 {w.Items[174].Flags} V{V(0)}"); Check((w.Items[174].Flags & 4) != 0 && Pct(0, 3) > 0 && s.PlayedEvents.Contains(90) && SchemeRules.State(w, 3, 4) == 0, "necklace"); if (Tick() / 48 >= 958 && Tick() / 48 <= 961) { Seq(41679, 41682); while (Tick() / 48 <= 961 && V(0) < q.Schemes.Scheming()) { Console.WriteLine($"WINDOW {V(0)} vs {q.Schemes.Scheming()}"); Ln(1); } Seq(41675, 41678); }
    State(); Read(); Ledger();
}
Gate(47996, 46178, "37d750853bd0b351");

{
    stage = 389;
    void GateT0() { Read(); Check(Pct(0, 3) >= 1 && SchemeRules.State(w, 3, 4) == 0, "loss of seat or war"); }
    GateT0(); for (int k = 0; k < 3; k++) { Sleep(); GateT0(); }
    Check(w.Persons[39].TalkMark > 0 && SchemeRules.State(w, 3, 4) == 0 && Tick() / 48 < 973 && (w.Towns[1].TownFlags & 2) != 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(y => Pct(y, 4) > 0), "war rules"); Send(41138); Clear(); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Read(); GateT0(); Console.WriteLine($"STAFF {V(0)}"); while (Tick() / 48 < 971) { Sleep(); GateT0(); }
    Ledger(); State(); Console.WriteLine($"STAFF {V(0)}");
}
Gate(48064, 46610, "50f72babd87c5ac0");

{
    stage = 390;
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 400000, "investment cap"); Seq(41318, 41319); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41323); Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0), "seat or new port"); }
    void SwitchDeputy(int srcSlot, int dst) { App(new OpenDeck()); App(new DeckOp(DeckOpKind.Slot, srcSlot)); App(new DeckOp(DeckOpKind.Slot, dst)); Clear(); App(new DeckOp(DeckOpKind.Leave)); Console.WriteLine($"DEPUTY P3 slot {q.Deck.SlotOf(3)} P23 slot {q.Deck.SlotOf(23)}"); Check(q.Deck.SlotOf(3) == dst, "swap"); }
    void Peace() { Check(SchemeRules.State(w, 3, 4) == 2, "not at war"); Send(41248); Clear(); Send(41252); Clear(); Console.WriteLine("OPTIONS " + string.Join(',', s.Pending.MenuOptions!.Select(m => $"{m.Index}:{m.Text}/{m.Enabled}"))); Check(s.Pending.MenuOptions!.Any(m => m.Index == 3 && m.Enabled), "peace option"); Send(41255); Clear(); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PEACE {Tick()} {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1304, "peace confirm"); Send(41258); Month(); Seq(41260, 41261); Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0), "seat or new port"); }
    void Seat(int person, int slot)
    {
        Check(q.Deck.Unassigned().Contains(person) && q.Deck.CheckPlace(person, q.Deck.RoomTypeOf(slot)).Ok, "seat");
        App(new DeckOp(DeckOpKind.Unassigned)); Clear(); var panel = (PersonSelectPanel)s.Screen.Panel!; Check(panel.People.Any(z => z.PersonId == person), "panel"); App(new PanelOp(PanelOpKind.Pick, person)); App(new DeckOp(DeckOpKind.Slot, slot)); Clear(); Console.WriteLine($"SEAT {person} {slot}"); Check(w.FlagshipCabinPersonIds[slot] == person, "not seated");
    }
    void CheckF() { Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0) && !new[] { 8, 24, 25, 46 }.Any(i => w.Fleets[i].ActionOrderMode == 4), "lost gate"); }
    Seq(41679, 41682); Ln(1); CheckF(); Ln(Pct(1, 4) <= 90 ? 0 : 1); Seq(41675, 41678); CheckF(); Check(SchemeRules.State(w, 3, 4) == 0, "early"); Sleep(); CheckF(); Check(SchemeRules.State(w, 3, 4) == 2, "war"); BuyT(20); CheckF(); BuyT(20); CheckF(); SwitchDeputy(3, 15); if (s.Pending.Screen == ScreenId.DeckPersonnelView) { App(new DeckOp(DeckOpKind.Leave)); Clear(); }
    Peace(); CheckF(); Peace(); CheckF(); SwitchDeputy(15, 3); if (s.Pending.Screen == ScreenId.DeckPersonnelView) { App(new DeckOp(DeckOpKind.Leave)); Clear(); }
    App(new OpenDeck()); Clear(); Seat(23, 15); App(new DeckOp(DeckOpKind.Leave)); Clear(); State(); Read(); Ledger(); Console.WriteLine($"WIN {V(0)}");
}
Gate(48167, 46946, "816ba3808fc76be0");

{
    stage = 391;
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 400000, "investment cap"); Seq(41318, 41319); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41323); Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0), "seat or new port"); }
    void SwitchDeputy(int srcSlot, int dst) { App(new OpenDeck()); App(new DeckOp(DeckOpKind.Slot, srcSlot)); App(new DeckOp(DeckOpKind.Slot, dst)); Clear(); App(new DeckOp(DeckOpKind.Leave)); Console.WriteLine($"DEPUTY P3 slot {q.Deck.SlotOf(3)} P23 slot {q.Deck.SlotOf(23)}"); Check(q.Deck.SlotOf(3) == dst, "swap"); }
    void Peace() { Check(SchemeRules.State(w, 3, 4) == 2, "not at war"); Send(41248); Clear(); Send(41252); Clear(); Console.WriteLine("OPTIONS " + string.Join(',', s.Pending.MenuOptions!.Select(m => $"{m.Index}:{m.Text}/{m.Enabled}"))); Check(s.Pending.MenuOptions!.Any(m => m.Index == 3 && m.Enabled), "peace option"); Send(41255); Clear(); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PEACE {Tick()} {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1304, "peace confirm"); Send(41258); Month(); Seq(41260, 41261); Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0), "seat or new port"); }
    void Seat(int person, int slot)
    {
        Check(q.Deck.Unassigned().Contains(person) && q.Deck.CheckPlace(person, q.Deck.RoomTypeOf(slot)).Ok, "seat");
        App(new DeckOp(DeckOpKind.Unassigned)); Clear(); var panel = (PersonSelectPanel)s.Screen.Panel!; Check(panel.People.Any(z => z.PersonId == person), "panel"); App(new PanelOp(PanelOpKind.Pick, person)); App(new DeckOp(DeckOpKind.Slot, slot)); Clear(); Console.WriteLine($"SEAT {person} {slot}"); Check(w.FlagshipCabinPersonIds[slot] == person, "not seated");
    }
    void G() { Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0) && !new[] { 8, 24, 25, 46 }.Any(i => w.Fleets[i].ActionOrderMode == 4), "lost gate"); }
    Seq(41679, 41682); Ln(1); Seq(41675, 41678); G(); while (Tick() / 48 < 986) { if (Tick() / 48 < 985 && Pct(0, 3) < 96 && SchemeRules.State(w, 3, 4) == 2) BuyT(Math.Min(20, 96 - Pct(0, 3))); else Sleep(); G(); if (SchemeRules.State(w, 3, 4) != 2) break; }
    State(); Ledger(); Console.WriteLine($"WIN {V(0)}");
}
Gate(48240, 47330, "06b90f74dde53d26");

{
    stage = 392;
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    void N() { Read(); Check(SchemeRules.State(w, 3, 4) == 0 && Pct(1, 4) < 100 && Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0), "berth or war"); }
    N(); while (Tick() / 48 < 988) { Sleep(); N(); }
    int count = Pct(1, 4) >= 86 ? 2 : 1; Seq(41679, 41682); for (int i = 0; i < count; i++) { Ln(1); N(); }
    Seq(41675, 41678); while (Tick() / 48 < 995) { Sleep(); N(); }
    Send(41138); Clear(); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Read(); Leave(); Go(1, 1005, (20172, 4272, 6, false), (20176, 4312, 6, false), (20064, 4392, 9, false), (19432, 4472, 8, false), (19368, 4464, 6, false), (19352, 4424, 6, false), (19496, 4304, 6, false), (19619, 4306, 1, false));
}
Gate(48501, 47901, "c75355662ef6e0d3");

{
    stage = 393;
    Go(1, 1005, (20164, 4336, 8, true), (20064, 4392, 12, false), (19432, 4472, 8, false), (19368, 4464, 6, false), (19352, 4424, 6, false), (19496, 4304, 6, false), (19619, 4306, 1, false));
}
Gate(48560, 47939, "53ff6aa2ad7b4b99");

{
    stage = 394;
    Go(1, 1005, (20064, 4392, 12, false), (19432, 4472, 8, false), (19368, 4464, 6, false), (19352, 4424, 6, false), (19496, 4304, 6, false), (19619, 4306, 1, false)); State(); Read(); void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 6000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    Check(b.CurrentTown == 1 && Pct(1, 4) < 100 && SchemeRules.State(w, 3, 4) == 0, "berth"); Fill(); Send(41620); Send(41621); Clear(); int fee = s.Pending.Step; Check(fee > 0 && fee <= s.Pending.MaxAmount, "quote"); App(new CommercialInvest(fee)); Month(); Send(41626); State(); Read(); int spare = 100 - Pct(1, 4) - Pct(1, 3); if (spare > 0 && SchemeRules.State(w, 3, 4) == 0 && Pct(1, 3) > 0) BuyT(spare); State(); Read(); Ledger(); Console.WriteLine($"WIN {V(1)}");
}
Gate(48910, 48234, "9d971c7d5bcaca02");

{
    stage = 395;
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    Console.WriteLine($"FLAGS {w.EventFlags[0]:X8}/{w.EventFlags[1]:X8} #4={w.EventFlags[0] & 16} #34={w.EventFlags[1] & 4} P231={w.GetPerson(231).TalkMark} items171/144={w.Items[171].Flags}/{w.Items[144].Flags} mask59={w.Towns[59].FacilityBitmask}"); foreach (int i in new[] { 141, 278, 279, 281, 282, 96 }) Console.WriteLine($"EVENT {i} {s.PlayedEvents.Contains(i)}"); foreach (int i in new[] { 14, 15, 28 }) Console.WriteLine($"PERSON {i} state={w.GetPerson(i).State} cabin={Array.IndexOf(w.FlagshipCabinPersonIds, (byte)i)}"); CheckNorth(); Seq(41679, 41682); Ln(0); Seq(41675, 41678); CheckNorth(); Check(SchemeRules.State(w, 3, 4) == 2, "war"); for (int i = 0; i < 4; i++) { BuyT(20); CheckNorth(); }
    int add = Math.Min(20, Pct(1, 4) - 1); if (add > 0) BuyT(add); State(); Read(); Ledger();
}
Gate(48962, 48522, "ca4c2e7f98100d02");

{
    stage = 396;
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    CheckNorth(); BuyT(5); CheckNorth(); Ledger();
}
Gate(48968, 48570, "f2c9ac42f2712ad7");

{
    stage = 397;
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    CheckNorth(); BuyT(1); bool held = false; int posted = 0; while (Tick() / 48 <= 1017 && w.Forces[4].CapitalTownId != 98) { CheckNorth(); var day = Tick() / 48; if (Pct(1, 3) < 100 && held) { if (day >= 1014 && posted == 0 && V(1) < q.Ability.GetPersonStat(3, 8, 19, 0)) { Seq(41679, 41682); Ln(0); posted++; Seq(41675, 41678); if (w.Forces[4].CapitalTownId == 98) break; } int need = 100 - Pct(1, 3); Console.WriteLine($"REPAIR day{Tick() / 48} qty{need} cost{q.Palace.MilitaryStep(1)}"); Check(need > 0 && need <= 12, "unexpected siege"); BuyT(need); Check(Pct(1, 3) == 100, "regain"); held = false; continue; } Check(Pct(1, 3) == 100, "unexpected loss"); held = true; if (day >= 1014 && V(1) < q.Ability.GetPersonStat(3, 8, 19, 0) && posted < 4) { Seq(41679, 41682); do { Ln(0); posted++; if (w.Forces[4].CapitalTownId == 98 || Pct(1, 3) < 100 || Pct(0, 4) == 0) break; } while (Tick() / 48 <= 1017 && V(1) < q.Schemes.Scheming() && posted < 4); Seq(41675, 41678); } else { if (day >= 1014 && posted > 0) break; Sleep(); } }
    State(); Read(); Ledger(); Console.WriteLine($"WIN {V(1)} posts{posted} cap{w.Forces[4].CapitalTownId}");
}
Gate(49050, 48906, "7b0fe901272001ac");

{
    stage = 398;
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); } while (Tick() / 48 < 1030 && w.Forces[4].CapitalTownId != 98) { CheckNorth(); Check(Pct(1, 3) == 100, "lost"); if (Tick() / 48 is 1026 or 1027 && V(1) < q.Ability.GetPersonStat(3, 8, 19, 0)) { Seq(41679, 41682); Ln(0); Seq(41675, 41678); } else Sleep(); Read(); State(); }
    Console.WriteLine($"FINISH {d.Ops} cap{w.Forces[4].CapitalTownId} over{w.Forces[4].OverlordForceId} North={string.Join(',', w.Forces.Take(24).Select((f, i) => $"{i}:{f.SeaAreaInfluence[0]}"))}"); foreach (int i in new[] { 8, 24, 25, 46 }) { var f = w.Fleets[i]; Console.WriteLine($"REMAINS {i} F{f.ForceId} mode{f.ActionOrderMode} flags{f.NavigationFlags} {f.PosX},{f.PosY} ships{string.Join(',', f.ShipInstanceIds)}"); }
    foreach (int j in new[] { 0, 2, 8, 9, 13 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } }
    Console.WriteLine($"WIN {V(1)}");
}
Gate(49163, 49482, "4e353de000782a32");

{
    stage = 399;
    Check(w.Forces[4].CapitalTownId == 98 && Enumerable.Range(0, w.Towns.Length).All(j => Pct(j, 4) == 0), "dissolution"); Leave(); Go(0, 1047, (19496, 4304, 7, false), (19352, 4424, 7, false), (19368, 4464, 8, true), (19432, 4472, 8, false), (20048, 4408, 9, false), (20110, 4376, 7, false), (20124, 4352, 6, true), (20124, 4330, 1, true)); State(); Read(); Check(b.CurrentTown == 0, "T0"); Fill(); Check(s.PlayedEvents.Contains(124), "E124"); if (b.PlayerShips.Sum(a => a.Water) < 250) Fill(); State(); Console.WriteLine($"E124 {s.PlayedEvents.Contains(124)} gate{V(0)} P3={q.Ability.GetPersonStat(3, 8, 19, 0)}"); foreach (int j in new[] { 0, 2, 8, 9, 13 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } }
    Console.WriteLine($"P3ACC {q.Ability.CalcAccountingCap(3)}");
}
Gate(49716, 49912, "2c94be75f45383a2");

{
    stage = 400;
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    Leave(); Go(2, 1047, (20152, 4336, 6, true), (20176, 4304, 7, false), (20224, 4192, 8, false), (20528, 3992, 10, false), (20696, 4016, 7, false), (20714, 4056, 6, true), (20682, 4118, 1, true));
}
Gate(50222, 50304, "47e6aedd5cd5e71b");

{
    stage = 401;
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    Go(2, 1056, (20696, 4016, 7, false), (20714, 4056, 6, true), (20682, 4118, 1, true)); Check(b.CurrentTown == 2, "T2"); State(); App(new EnterFacility(4)); Clear(); State(); Check(s.PlayedEvents.Contains(125) && (w.Items[181].Flags & 4) != 0, "E125"); if (s.Pending.Screen == ScreenId.TavernMenu) { Send(41694); Clear(); }
    Fill(); State(); Check(s.PlayedEvents.Contains(126) && (w.Items[155].Flags & 4) != 0, "E126"); if (b.PlayerShips.Sum(a => a.Water) < 250) Fill(); Console.WriteLine($"WINDOW {Tick()} gate{V(2)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); F5Log(); Read();
}
Gate(50339, 50377, "2de77bc78cfaf8a6");

{
    stage = 402;
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(5))); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 5)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    if (Tick() / 48 >= 1043 && Tick() / 48 <= 1046 && V(2) < q.Ability.GetPersonStat(3, 8, 19, 0)) { Seq(41679, 41682); for (int i = 0; i < 2 && Tick() / 48 <= 1046 && V(2) < q.Schemes.Scheming(); i++) Ln(8); Seq(41675, 41678); }
    Leave(); Go(9, 1056, (20712, 4064, 6, true), (20712, 3936, 7, false), (20920, 3624, 9, false), (21096, 3552, 9, false), (21200, 3552, 9, false), (21384, 3752, 7, false), (21408, 3784, 6, true), (21408, 3832, 6, true), (21405, 3860, 1, true));
}
Gate(50794, 50736, "905d46905b11858f");

{
    stage = 403;
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(5))); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 5)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    Go(9, 1060, (21384, 3752, 9, false), (21408, 3784, 6, false), (21408, 3832, 6, false), (21402, 3860, 1, false)); Check(b.CurrentTown == 9, "T9"); Fill(); State(); F5Log(); Console.WriteLine($"FOCUS day{Tick() / 48} F5name{q.Schemes.ForceName(5)} F5N={w.Forces[5].SeaAreaInfluence[0]} N={w.Forces[3].SeaAreaInfluence[0]} P3acc={q.Ability.CalcAccountingCap(3)} P3s={q.Ability.GetPersonStat(3, 8, 19, 0)} gate7,9={V(7)},{V(9)}"); Console.WriteLine($"BRIEF C7={w.Towns[7].EconomyDev} M7={w.Towns[7].MilitaryDev} #32={w.Items[32].Flags}"); Check(b.CurrentTown == 9 && Tick() / 48 >= 1055, "arrival"); while (Tick() / 48 < 1057 && V(9) >= q.Ability.GetPersonStat(3, 8, 19, 0)) Sleep(); Seq(41679, 41682); for (int i = 0; i < 5 && Tick() / 48 <= 1061 && V(9) < q.Schemes.Scheming(); i++) { Ln(8); }
    Seq(41675, 41678); State(); F5Log(); Console.WriteLine($"FOCUS day{Tick() / 48} F5name{q.Schemes.ForceName(5)} F5N={w.Forces[5].SeaAreaInfluence[0]} N={w.Forces[3].SeaAreaInfluence[0]} P3acc={q.Ability.CalcAccountingCap(3)} P3s={q.Ability.GetPersonStat(3, 8, 19, 0)} gate7,9={V(7)},{V(9)}");
}
Gate(50924, 50934, "203be654f28f2d06");

{
    stage = 404;
    Leave(); Go(-1, 1075, (21432, 3896, 8, true), (21688, 3904, 8, false), (22272, 3728, 9, false), (22288, 3576, 8, false), (22432, 3568, 8, false), (22520, 3560, 7, false), (22552, 3545, 5, false));
}
Gate(51228, 51168, "252628c1a596d8e3");

{
    stage = 405;
    Go(-1, 1077, (22272, 3728, 9, false), (22288, 3576, 8, false), (22432, 3568, 8, false), (22520, 3560, 7, false), (22552, 3545, 5, false));
}
Gate(51273, 51192, "4bcc4140330c865d");

{
    stage = 406;
    Go(-1, 1077, (22136, 3880, 24, false), (22272, 3728, 9, false), (22288, 3576, 8, false), (22432, 3568, 8, false), (22520, 3560, 7, false), (22552, 3545, 5, false)); Find(148); State(); West(); void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    F5Log(); Console.WriteLine($"FOCUS day{Tick() / 48} F5name{q.Schemes.ForceName(5)} F5N={w.Forces[5].SeaAreaInfluence[0]} N={w.Forces[3].SeaAreaInfluence[0]} P3acc={q.Ability.CalcAccountingCap(3)} P3s={q.Ability.GetPersonStat(3, 8, 19, 0)} gate7,9={V(7)},{V(9)}"); Console.WriteLine($"PROOFS {string.Join(',', new[] { 149, 154, 148 }.Select(y => $"{y}:{w.Items[y].Flags}"))}"); Check(new[] { 149, 154, 148 }.All(y => w.Items[y].Flags == 14), "3 proofs");
}
Gate(51615, 51460, "a9159781f9680598");
Exit("新陸" + Tick() / 48);
