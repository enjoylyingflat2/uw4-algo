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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "c9e1b80c16cfda3b76cdab7ef167a4e7df0d83c78eb609337644bc2354590a9c", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(73783)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(73783, 81802, "b505fa7a8f8e701b");
int stage = 0; void Send(int i)
{
    if (d.Ops >= 73783 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
    Check(b.PlayerShips.Sum(a => a.Water) >= 35 && b.PlayerShips.Sum(a => a.Food) >= 35 && b.PlayerShips.Sum(a => a.Durability) >= 175 && w.MobileShips.Take(5).Sum(a => a.Durability) >= 175 && b.PlayerShips.All(a => a.SailorCount >= q.Ships.RequiredCrew(a)) && w.Ships[8].CaptainPersonId == 26 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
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
            if (stage == 517 && Tick() == 82775 || stage == 518 && Tick() == 82798 || stage == 519 && Tick() == 82821) return; if (stage == 526 && Tick() == 84752) return; Month(); Safe(); if (port == 83) { if (Tick() % 48 == 0) { foreach (int j in new[] { 20, 35, 36 }) { var u = w.Fleets[j]; Console.WriteLine($"EAST {Tick()} #{j} {u.PosX},{u.PosY}→{u.ActionTargetTownId} m{u.ActionOrderMode}"); } Console.WriteLine($"T52SEA {Tick()} {Pct(52, 16)} {Pct(53, 16)} {Pct(83, 16)} {Pct(84, 16)}"); } Check(Pct(83, 16) < 100 || Math.Pow(w.TownStatics[83].MapX - X(), 2) + Math.Pow(w.TownStatics[83].MapY - Y(), 2) > 180 * 180, "T83 full"); }
            if (port == 53) { if (Tick() % 48 == 0) { foreach (int j in new[] { 20, 35, 36 }) { var u = w.Fleets[j]; Console.WriteLine($"EAST {Tick()} #{j} {u.PosX},{u.PosY}→{u.ActionTargetTownId} m{u.ActionOrderMode}"); } Console.WriteLine($"T52SEA {Tick()} {Pct(52, 16)} {Pct(53, 16)} {Pct(83, 16)} {Pct(84, 16)}"); } Check(Pct(53, 16) < 100 || Math.Pow(w.TownStatics[53].MapX - X(), 2) + Math.Pow(w.TownStatics[53].MapY - Y(), 2) > 180 * 180, "T53 full"); }
            if (port == 52) { if (Tick() % 48 == 0) { foreach (int j in new[] { 20, 35, 36 }) { var u = w.Fleets[j]; Console.WriteLine($"EAST {Tick()} #{j} {u.PosX},{u.PosY}→{u.ActionTargetTownId} m{u.ActionOrderMode}"); } Console.WriteLine($"T52SEA {Tick()} {Pct(52, 16)} {Pct(53, 16)} {Pct(83, 16)} {Pct(84, 16)}"); } Check(Pct(52, 16) < 100 || Math.Pow(w.TownStatics[52].MapX - X(), 2) + Math.Pow(w.TownStatics[52].MapY - Y(), 2) > 180 * 180, "T52 full"); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId >= 70 && s.Pending.MsgId <= 76 && Math.Abs(w.TownStatics[93].MapX - X()) < 60 && Math.Abs(w.TownStatics[93].MapY - Y()) < 60) { Send(5953); Clear(); continue; } }
            if (SchemeRules.State(w, 3, 16) == 2) { foreach (int id16 in new[] { 20, 35, 36 }) { var f16 = w.Fleets[id16]; Check((f16.NavigationFlags & 1) != 0 || Math.Max(Math.Abs(X() - f16.PosX), Math.Abs(Y() - f16.PosY)) > 135, "F16 near " + id16); } }
            if (port == 42) { var pr = w.Fleets[57]; if (Tick() % 48 == 0) Console.WriteLine($"PIR {Tick()} #57 {pr.PosX},{pr.PosY} T{pr.CurrentTownId}→{pr.ActionTargetTownId}"); Check((pr.NavigationFlags & 1) != 0 || Math.Max(Math.Abs(X() - pr.PosX), Math.Abs(Y() - pr.PosY)) > 135 && pr.ActionTargetTownId != 41, "pir57"); var fr = w.Fleets[5]; Check(SchemeRules.State(w, 3, 13) != 2 || fr.ActionTargetTownId != 41 || fr.PosX > X() + 580, "5W"); }
            if (port == -1 && Math.Pow(X() - w.Items[76].PosX, 2) + Math.Pow(Y() - w.Items[76].PosY, 2) <= Math.Pow(q.SeaSearch.Radius(), 2)) return; foreach (int fId in new[] { 5, 18, 34 }) { var foe = w.Fleets[fId]; if (SchemeRules.State(w, 3, foe.ForceId) == 2 && (foe.NavigationFlags & 1) == 0) { int distF = Math.Max(Math.Abs(foe.PosX - X()), Math.Abs(foe.PosY - Y())); if (Tick() % 48 == 0) Console.WriteLine($"MOBLIVE {Tick()} #{fId} {foe.PosX},{foe.PosY} {foe.CurrentTownId}→{foe.ActionTargetTownId} m{foe.ActionOrderMode} d{distF}"); Check(distF > 135, "hostile fleet " + fId); } }
            if (port == -101 && w.Towns[1].TownFlags != 1) { if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 72) { Send(5953); Clear(); } State(); return; }
            if (Tick() % 48 == 0) { Ledger(); State(); if (Tick() >= 48000 && Tick() <= 48288) Read(); }
            if (port == 1) Check(SchemeRules.State(w, 3, 4) == 0 && Pct(1, 4) < 100, "war or Bristol lost");
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                if (port == 8 && s.Pending.MsgId == 72 && Math.Abs(X() - 21376) < 50 && Math.Abs(Y() - 3872) < 50) { Send(5953); Clear(); continue; }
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
                Check(port >= 0 && s.Pending.MsgId >= 70 && s.Pending.MsgId <= 76 && Math.Abs(w.TownStatics[port].MapX - X()) < 80 && Math.Abs(w.TownStatics[port].MapY - Y()) < 80, "unknown dock query"); Send(41616); Clear(); State(); Check(b.CurrentTown == port, "wrong port"); return;
            }
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea");
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (probeD < 0) probeD = dist;
            if (Tick() - probeT >= 24) { int wd = q.Sailing.ConditionsAt(X(), Y()).WindAngle; int th = (int)Math.Round(Math.Atan2(dx, -dy) * 128 / Math.PI); int dif = Math.Abs(D(th - wd - 128)); Console.WriteLine($"VMG24 t{Tick()} {X()},{Y()} gain{probeD - dist:f1} left{dist:f1} w{wd} h{th & 255} dif{dif}"); Check(dif > 5 || dist < 100 || probeD - dist >= 36, "headwind"); probeT = Tick(); probeD = dist; }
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
            if (stage == 520 && d.Ops == 74806) return; var step = d.Execute(new TrialOp(TrialOpKind.SeaStep, new SailStep(1), false, "華梅北海", "海上畫面步", "A", true)); step.Day = step.Tick / 48; step.RuleSig = d.SignNow(); Check(step.Ok, "sea frame"); tw.Write(step); if (step.K == "c") Console.WriteLine($"CAMERA n{d.Ops} t{Tick()}");
        }
        Check(Tick() / 48 <= day, "time");
    }
    if (port != -1) throw new Exception("unprompted port");
}
void Leave() { App(new EnterFacility(3)); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 54) Send(41618); Clear(); App(new SelectPierMenu(0)); Clear(); App(new SelectDepartMenu(0)); Clear(); }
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


void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id)); void Africa() { Fleet(); foreach (int x in new[] { 11, 12 }) { var f = w.Forces[x]; Console.WriteLine($"AF {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{w.GetPerson(f.LeaderPersonId).TalkMark}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => k == 15 || w.Fleets[k].ForceId is 11 or 12)) { var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75 }) { var t = w.Towns[j]; Console.WriteLine($"AFPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 11, 12 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
void L34(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(12))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 12)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void RestNorth() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Month(); Check(s.Pending.Kind != PendingKind.YesNo, "pending choice"); Send(41347); Read(); State(); }
void Trade34() { Africa(); foreach (int k in new[] { 3, 12 }) Console.WriteLine($"STANCE {k}: {w.Forces[k].StrategicPosture[0]}/{w.Forces[k].StrategicPosture[1]} friend12→3={SchemeRules.Friendship(w, 12, 3)} gate{V(b.CurrentTown)} P3={q.Ability.GetPersonStat(3, 8, 19, 0)}"); Console.WriteLine($"EV {string.Join(',', s.PlayedEvents)}"); }
void Focus() { Trade34(); Console.WriteLine($"El3={q.Ability.GetPersonStat(3, 7, 6, 0)} El23={q.Ability.GetPersonStat(23, 7, 6, 0)} f3={w.Forces[3].SeaAreaInfluence.Sum(a => (int)a)} f12={w.Forces[12].SeaAreaInfluence.Sum(a => (int)a)} menu{string.Join(',', q.Schemes.LetterMenu(b.CurrentTown))} target3={string.Join(',', q.Schemes.LetterTargets(3, b.CurrentTown))}"); }
void Cargo(params (int, int, int)[] orders) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); long cost = 0; foreach (var (cid, qty, cap) in orders) { var tr = s.Screen.Trading!; var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Price > 0 && r.Price <= cap && r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } cost += qty * r.Price; Check(left == 0 && s.Screen.Trading!.TotalExpense == cost, "amount"); } App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); foreach (var (cid, qty, cap) in orders) Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == cid)) == qty, "inventory"); State(); }
void SellCargo(int min) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); for (int id = 0; id < 5; id++) { if (s.Screen.Trading!.SelectedShipSlot != id) App(new SelectShip(id)); for (int j = 0; j < 6; j++) { var it = s.Screen.Trading!.CargoSlots.FirstOrDefault(z => z.IsRoom && z.CommodityId != null); if (it == null) break; App(new MoveCargoToSell(id, it.CargoSlot)); } } Clear(); Console.WriteLine($"INCOME {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome >= min, "sale"); App(new ConfirmTrade()); Month(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) { Send(41618); Month(); } App(new SelectTradeMenu(3)); Clear(); Focus(); }
void BuyF(int kind, int qty, int limit = 2000) { int town = b.CurrentTown; int bf = Pct(town, 3); if (kind == 0) { Send(41620); Send(41621); Clear(); } else if (kind == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {town} {kind} {step}×{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= limit && step * qty <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * qty)); Month(); if (kind == 0) Send(41626); else if (kind == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Focus(); }
void Prices310() { int[] towns = { 75, 37, 76, 39, 42, 43, 38 }; foreach (int town in towns) { var u = w.Towns[town]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(town, k, true); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(town, k); Console.WriteLine($"PRICE {town} slot{k} commodity{id} grade{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(town, id, grade)} quota{q.Cart.GetBuyQuota(town, k)} sale={string.Join(',', towns.Select(dst => $"{dst}:{q.Prices.GetSellPrice(dst, id, grade)}"))}"); } } }
void Indian() { foreach (int x in new[] { 13, 14 }) { var f = w.Forces[x]; Console.WriteLine($"IND {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{(f.LeaderPersonId < 236 ? w.GetPerson(f.LeaderPersonId).TalkMark : -1)}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => w.Fleets[k].ForceId is 13 or 14)) { var f = w.Fleets[k]; Console.WriteLine($"MOBIND {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 38, 39, 40, 41, 42, 43, 44, 45, 46, 76, 77, 78, 79 }) { var t = w.Towns[j]; Console.WriteLine($"INPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 13, 14 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
void F74() { Focus(); Console.WriteLine($"F74 center {w.TownStatics[74].MapX},{w.TownStatics[74].MapY} gate {V(74)}/{V(36)}/{V(34)} 50f{w.Items[50].Flags} 71f{w.Items[71].Flags}"); }
void Write34(int count) { Seq(41679, 41682); for (int r = 0; r < count && V(b.CurrentTown) < q.Schemes.Scheming(); r++) { L34(34); F74(); if (w.Fleets[16].ActionOrderMode == 2) break; } Seq(41675, 41678); Check(w.Fleets[16].ActionOrderMode != 2, "#16 m2"); }
void Verify34() { Focus(); var enemy = w.Fleets[27]; Console.WriteLine($"BOSS34 D{Tick() / 48} n{d.Ops} cap={w.Forces[12].CapitalTownId} ev49={s.PlayedEvents.Contains(49)} ev119={s.PlayedEvents.Contains(119)} items183={w.Items[183].Flags} 157={w.Items[157].Flags} 150={w.Items[150].Flags}"); }
void Prices84() { int[] towns = { 34, 76, 84, 93 }; foreach (int town in towns) { var u = w.Towns[town]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(town, k, true); Console.WriteLine($"GOOD town{town} k{k} open{id} base{w.TownStatics[town].SpecialtySlots[k].CommodityId}"); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(town, k); Console.WriteLine($"PRICE {town} slot{k} commodity{id} grade{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(town, id, grade)} quota{q.Cart.GetBuyQuota(town, k)} sale={string.Join(',', towns.Select(dst => $"{dst}:{q.Prices.GetSellPrice(dst, id, grade)}"))}"); } } }
void Marks47() { Console.WriteLine($"PEOPLE {string.Join(',', q.Deck.CompanionPool())} caps {string.Join(',', b.PlayerShips.Select(z => z.CaptainPersonId))} P4={w.Items[4].Flags}"); foreach (int n in new[] { 47, 84, 93, 55, 76 }) { Console.WriteLine($"FAC {n} mask{w.Towns[n].FacilityBitmask} share3 {Pct(n, 3)}"); for (int k = 0; k < 5; k++) Console.WriteLine($"GOOD {n} k{k} id{w.TownStatics[n].SpecialtySlots[k].CommodityId} open{q.Specialty.GetSpecialtyCommodity(n, k, true)} {JsonSerializer.Serialize(w.Towns[n].SpecialtySlots[k], new JsonSerializerOptions { IncludeFields = true })}"); } Console.WriteLine($"PROOF {Tick()} {string.Join(' ', new[] { 148, 149, 150, 154, 157, 183 }.Select(k => $"{k}:{w.Items[k].Flags}"))}"); }
void Sell34(int id) { Check((w.Items[id].Flags & 4) != 0, "stock"); App(new EnterFacility(5)); Clear(); if (s.Pending.Screen == ScreenId.TownSceneView) { App(new EnterFacility(5)); Clear(); } Check(s.Pending.Screen == ScreenId.GuildMenu, "guild"); App(new SelectGuildMenu(1)); Clear(); App(new SelectItemSlot(id)); Clear(); Console.WriteLine($"SALE #{id} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1274, "quote"); Send(41618); Clear(); State(); if (s.Pending.Screen == ScreenId.ItemSelectView) { App(new CancelItemSelect()); Clear(); } App(new SelectGuildMenu(5)); Clear(); State(); Check((w.Items[id].Flags & 4) == 0, "sale"); }
void Print34() { Verify34(); F74(); Indian(); Prices84(); foreach (int id in new[] { 12, 13, 14 }) Console.WriteLine($"FRIEND {id} {SchemeRules.Friendship(w, id, 3)} {SchemeRules.Friendship(w, 3, id)}"); Console.WriteLine($"TACTIC F12 pid{w.Forces[12].LeaderPersonId} {q.Ability.GetPersonStat(w.Forces[12].LeaderPersonId, 8, 0, 0)} P3:{q.Ability.GetPersonStat(3, 8, 19, 0)} estimate {q.Schemes.PlanEstimate(3, 12)} copper{Load(95)}"); }
void ReadIndia() { F74(); Indian(); Prices310(); foreach (int id in new[] { 13, 14 }) { var f = w.Forces[id]; Console.WriteLine($"IFR {id} rel{SchemeRules.State(w, 3, id)} friend{SchemeRules.Friendship(w, id, 3)} rev{SchemeRules.Friendship(w, 3, id)} posture{f.StrategicPosture[0]}/{f.StrategicPosture[1]} plan{q.Schemes.PlanEstimate(3, id)}"); } Console.WriteLine($"P3 acc{q.Ability.CalcAccountingCap(3)} tact{q.Ability.GetPersonStat(3, 8, 19, 0)} helm{q.Ability.GetPersonStat(3, 7, 6, 0)} gate42:{V(42)} gate76:{V(76)} load31:{Load(31)} 63:{Load(63)} 71f{w.Items[71].Flags}"); }
void L14(int dst, bool open = false) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(open ? 41685 : 41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(14))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 14)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void L13(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(13))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 13)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void Duty14() { ReadIndia(); Console.WriteLine($"K4 {string.Join(',', q.Schemes.LetterTargets(4, b.CurrentTown))} P49 {w.GetPerson(49).TalkMark}"); Check(q.Schemes.LetterTargets(4, b.CurrentTown).Contains(14) && w.GetPerson(49).TalkMark > 0, "F14 not known"); { Send(41138); Clear(); Check(VideoTape.FlowSig(s).Contains("GuildMenu"), "first story"); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(14))); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); ReadIndia(); var declaration = w.SchemeSlots.Single(z => z.ForceA == 3 && z.ForceB == 14 && z.Kind == 4); int endday = (int)declaration.ExpireTick / 48; Console.WriteLine($"DUE4 {declaration.ExpireTick} last {endday}"); } }
void Report42() { ReadIndia(); foreach (int k in new[] { 3, 13, 14 }) Console.WriteLine($"POSTURE {k} {w.Forces[k].StrategicPosture[0]}/{w.Forces[k].StrategicPosture[1]} friend3 {SchemeRules.Friendship(w, k, 3)}"); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && (k.ForceB is 13 or 14))) Console.WriteLine($"POST {Tick()} F{k.ForceB} k{k.Kind} due{k.ExpireTick}"); }
void Order42(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 14) == 2 && Pct(42, 3) + qty < 100, "order range"); if (mil) { App(new EnterFacility(6)); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(6)); Clear(); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O42 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 2100 && qty * step <= s.Pending.MaxAmount && b.Gold >= 100000 + step * qty, "T42 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Report42(); Check(Pct(42, 3) > 0, "lost seat"); }
void Declare13() { Send(41138); Clear(); Check(VideoTape.FlowSig(s).Contains("GuildMenu"), "first story"); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(13))); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Report42(); var declaration = w.SchemeSlots.Single(z => z.ForceA == 3 && z.ForceB == 13 && z.Kind == 4); int endday = (int)declaration.ExpireTick / 48; Console.WriteLine($"DUE4 {declaration.ExpireTick} last {endday}"); }
void SwitchDeputy(int srcSlot, int dst) { App(new OpenDeck()); App(new DeckOp(DeckOpKind.Slot, srcSlot)); App(new DeckOp(DeckOpKind.Slot, dst)); Clear(); App(new DeckOp(DeckOpKind.Leave)); Console.WriteLine($"DEPUTY P3 slot {q.Deck.SlotOf(3)} P23 slot {q.Deck.SlotOf(23)}"); Check(q.Deck.SlotOf(3) == dst, "swap"); }
void Peace() { Check(SchemeRules.State(w, 3, 14) == 2, "not at war"); Send(41248); Clear(); Check(VideoTape.FlowSig(s).Contains("GuildMenu"), "not menu"); Send(41252); Clear(); Console.WriteLine("OPTIONS " + string.Join(',', s.Pending.MenuOptions!.Select(m => $"{m.Index}:{m.Text}/{m.Enabled}"))); Check(s.Pending.MenuOptions!.Any(m => m.Index == 3 && m.Enabled), "peace option"); Send(41255); Clear(); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(14))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PEACE {Tick()} {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1304, "peace confirm"); Send(41258); Month(); Seq(41260, 41261); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 14 && k.Kind != 11)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void Seat(int person, int slot)
{
    Check(q.Deck.Unassigned().Contains(person) && q.Deck.CheckPlace(person, q.Deck.RoomTypeOf(slot)).Ok, "seat");
    App(new DeckOp(DeckOpKind.Unassigned)); Clear(); var panel = (PersonSelectPanel)s.Screen.Panel!; Check(panel.People.Any(z => z.PersonId == person), "panel"); App(new PanelOp(PanelOpKind.Pick, person)); App(new DeckOp(DeckOpKind.Slot, slot)); Clear(); Console.WriteLine($"SEAT {person} {slot}"); Check(w.FlagshipCabinPersonIds[slot] == person, "not seated");
}
void Order40(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 13) == 2 && Pct(40, 3) + qty < 100, "order range"); if (mil) { App(new EnterFacility(6)); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(6)); Clear(); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O40 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 2200 && qty * step <= s.Pending.MaxAmount && b.Gold >= 22000 + step * qty, "T40 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Report42(); Check(Pct(40, 3) > 0, "lost seat"); }
void Prices331() { int[] towns = { 42, 76, 40, 38, 41 }; foreach (int town in towns) { var u = w.Towns[town]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(town, k, true); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(town, k); Console.WriteLine($"PRICE {town} slot{k} commodity{id} grade{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(town, id, grade)} quota{q.Cart.GetBuyQuota(town, k)} sale={string.Join(',', towns.Select(dst => $"{dst}:{q.Prices.GetSellPrice(dst, id, grade)}"))}"); } } }
void Order41(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 13) == 2 && Pct(41, 3) + qty < 100, "order range"); if (mil) { App(new EnterFacility(6)); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(6)); Clear(); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O41 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 2100 && qty * step <= s.Pending.MaxAmount && b.Gold >= 22000 + step * qty, "T41 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Report42(); Check(Pct(41, 3) > 0, "lost seat"); }
void Order38(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 13) == 2 && Pct(38, 3) + qty < 100, "order range"); if (mil) { App(new EnterFacility(6)); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(6)); Clear(); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O38 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 2100 && qty * step <= s.Pending.MaxAmount && b.Gold >= (mil ? 19000 : 0) + step * qty, "T38 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Report42(); Check(Pct(38, 3) > 0, "lost seat"); }
int Axis(int j) => Math.Max(Math.Abs(w.Fleets[j].PosX - X()), Math.Abs(w.Fleets[j].PosY - Y())); void Pir() { for (int j = 0; j < w.Fleets.Length; j++) { var z = w.Fleets[j]; if (j != 57 && ((z.NavigationFlags & 1) != 0 || z.ShipInstanceIds[0] >= w.Ships.Length || q.NavalBattle.ClassifyEncounter(z) != NavalBattleRules.EncounterKind.Pirate)) continue; Console.WriteLine($"PIR {Tick()} #{j} P{z.CommanderPersonId} {z.PosX},{z.PosY} T{z.CurrentTownId}→{z.ActionTargetTownId} m{z.ActionOrderMode} f{z.NavigationFlags} fat{z.Fatigue} r{z.AutoSailRouteId} d{Axis(j)}"); } }
void Mix41(int min, params (int, int, int)[] orders) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); for (int id = 0; id < 5; id++) { if (s.Screen.Trading!.SelectedShipSlot != id) App(new SelectShip(id)); for (int j = 0; j < 6; j++) { var it = s.Screen.Trading!.CargoSlots.FirstOrDefault(z => z.IsRoom && z.CommodityId != null); if (it == null) break; App(new MoveCargoToSell(id, it.CargoSlot)); } } Clear(); Console.WriteLine($"INCOME {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome >= min, "sale"); long cost = 0; foreach (var (cid, qty, cap) in orders) { var tr = s.Screen.Trading!; var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Price > 0 && r.Price <= cap && r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } cost += qty * r.Price; Check(left == 0 && s.Screen.Trading!.TotalExpense == cost, "amount"); } App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); foreach (var (cid, qty, cap) in orders) Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == cid)) == qty, "inventory"); State(); }
void Cert151() { Report42(); Console.WriteLine($"EVID {d.Ops} t{Tick()} E116={s.PlayedEvents.Contains(116)} E117={s.PlayedEvents.Contains(117)} #177={w.Items[177].Flags} #184={w.Items[184].Flags} #158={w.Items[158].Flags} #151={w.Items[80].Flags} loc{w.Items[76].PosX},{w.Items[76].PosY}"); }
void Macro347() { foreach (int x in new[] { 13, 14, 15, 16, 17 }) { var f = w.Forces[x]; Console.WriteLine($"IND {x} g{f.TreasuryGold} cap{f.CapitalTownId} friend{SchemeRules.Friendship(w, x, 3)} stance{f.StrategicPosture[0]}/{f.StrategicPosture[1]} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{(f.LeaderPersonId < 236 ? w.GetPerson(f.LeaderPersonId).TalkMark : -1)}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => w.Fleets[k].ForceId is >= 13 and <= 17)) { var f = w.Fleets[k]; Console.WriteLine($"MOBIND {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in Enumerable.Range(38, 23).Concat(Enumerable.Range(76, 10)).Append(93)) { var t = w.Towns[j]; Console.WriteLine($"INPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 13, 14, 15, 16, 17 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
void Sea358() { Macro347(); foreach (int i in Enumerable.Range(0, w.Items.Length).Where(i => (w.Items[i].RegionIndex == 4 && (w.Items[i].Flags & 3) == 1) || new[] { 80, 30, 76, 96, 56, 4 }.Contains(i))) { var z = w.Items[i]; Console.WriteLine($"SEABAG {i} r{z.RegionIndex} f{z.Flags} kind{data.Texts.ItemCategory(i)} pos{z.PosX},{z.PosY}"); } foreach (int j in new[] { 47, 48, 49, 50, 51, 52, 53, 80, 81, 82, 83, 84, 93 }) { var u = w.Towns[j]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(j, k, true); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"SEAWARE {j} slot{k} id{id} g{grade} stk{u.SpecialtySlots[k].Stock}/{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, id, grade)} quota{q.Cart.GetBuyQuota(j, k)}"); } } }
void TreatSEA() { App(new EnterFacility(4)); Month(); if (s.Pending.Screen == ScreenId.TownSceneView) { App(new EnterFacility(4)); Month(); } Check(s.Pending.Screen == ScreenId.TavernMenu, "tavern"); Send(33511); Clear(); Check(s.Pending.MsgId == 1010, "treat prompt"); Send(41618); Month(); Send(33517); Clear(); Console.WriteLine($"TREAT {Tick()} i80{w.Items[80].Flags}"); }
void ContractMinor(int town, int n) { Check(b.CurrentTown == town && Pct(town, 3) == 0 && w.Towns[town].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent) <= 100 - n, "space"); Send(41620); Clear(); Send(41621); Clear(); int fee = s.Pending.Step; Check(fee > 0 && fee <= 800 && fee * n <= s.Pending.MaxAmount && b.Gold >= 15000 + fee * n, "minor price"); App(new CommercialInvest(fee * n)); Month(); Send(41626); State(); }
void SeaDipl() { Console.WriteLine($"DIP F15/16 {SchemeRules.State(w, 15, 16)} friend{SchemeRules.Friendship(w, 15, 16)} P51 {w.GetPerson(51).TalkMark} P50 {w.GetPerson(50).TalkMark} gate{V(b.CurrentTown)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
void L16(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(16))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 16)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void MsgSea(int v, int start, int until, params int[] dest) { Check(b.CurrentTown == v, "town"); if (Tick() / 48 == start - 1) RestNorth(); if (Tick() / 48 < start || Tick() / 48 > until || V(v) >= q.Ability.GetPersonStat(3, 8, 19, 0)) return; Seq(41679, 41682); foreach (int id in dest) { Console.WriteLine($"SEAPOST {Tick()} T{v}→{id} gate{V(v)}"); if (Tick() / 48 > until || V(v) >= q.Schemes.Scheming()) break; L16(id); } Seq(41675, 41678); }
void Declare16() { Send(41138); Clear(); Check(VideoTape.FlowSig(s).Contains("GuildMenu"), "first story"); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(16))); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Report42(); var declaration = w.SchemeSlots.Single(z => z.ForceA == 3 && z.ForceB == 16 && z.Kind == 4); int endday = (int)declaration.ExpireTick / 48; Console.WriteLine($"DUE4 {declaration.ExpireTick} last {endday}"); }
void BriefSEA() { Console.WriteLine($"SEAW {Tick()} rel{SchemeRules.State(w, 3, 16)} V{V(b.CurrentTown)} g{b.Gold} 50={Pct(50, 3)}/{Pct(50, 16)} 51={Pct(51, 3)}/{Pct(51, 16)} #30={w.Items[30].Flags}"); foreach (int j in new[] { 20, 35, 36 }) { var f = w.Fleets[j]; Console.WriteLine($"CSEA {Tick()} #{j} {f.PosX},{f.PosY} {f.CurrentTownId}→{f.ActionTargetTownId} r{f.AutoSailRouteId} m{f.ActionOrderMode} fat{f.Fatigue} f{f.NavigationFlags}"); } }

{
    stage = 514;
    Check(q.Deck.SlotOf(23) == 15 && SchemeRules.State(w, 3, 16) == 0, "deputy"); Declare16(); BriefSEA(); SeaDipl(); Sea358(); Fill(); Leave(); Go(84, 1715, (31368, 9800, 9, false), (32680, 10744, 12, false), (32664, 10808, 9, false), (32616, 10824, 7, false), (32558, 10830, 1, false)); State(); BriefSEA(); SeaDipl(); Sea358(); Check(b.CurrentTown == 84 && s.Pending.Screen == ScreenId.TownSceneView, "T84"); Fill();
}
Gate(74281, 82242, "a5546faac59b7191");

{
    stage = 515;
    for (int i = 0; i < 5; i++) { Check(SchemeRules.State(w, 3, 16) == 2 && Pct(84, 3) > 0 && Tick() / 48 <= 1717, "84"); bool noIncoming = new[] { 20, 35, 36 }.All(id => w.Fleets[id].ActionTargetTownId != 84); int add = Math.Min(20, (noIncoming ? 100 : 99) - Pct(84, 3)); if (add <= 0) break; BuyF(2, add, 583); BriefSEA(); Console.WriteLine($"ACT84 {Tick()} {Pct(84, 3)}/{Pct(84, 16)}"); }
    Sea358(); SeaDipl(); if (Tick() / 48 == 1718 && V(84) < q.Ability.GetPersonStat(3, 8, 19, 0)) { Seq(41679, 41682); foreach (int target in new[] { 52, 52, 84, 53 }) { if ((target == 52 && Pct(52, 16) < 97) || (target == 53 && Pct(53, 16) < 96) || Pct(target, 16) == 0 || V(84) >= q.Schemes.Scheming()) continue; L16(target); BriefSEA(); } Seq(41675, 41678); }
    Sea358(); SeaDipl();
}
Gate(74355, 82626, "4c0669d1123dc572");

{
    stage = 516;
    Seq(41679, 41682); Check(V(84) < q.Schemes.Scheming(), "no window"); L16(83); Seq(41675, 41678); BriefSEA(); Sea358(); SeaDipl(); State(); foreach (var z in w.SchemeSlots.Where(h => h.ForceA == 3 && h.ForceB == 16 && h.Kind == 8)) Console.WriteLine($"EASTDue {z.ExpireTick}");
}
Gate(74375, 82674, "fc8d37c5da0dd420");

{
    stage = 517;
    Leave(); Go(52, 1737, (32616, 10824, 6, false), (32664, 10808, 7, false), (32680, 10744, 9, false), (33272, 10040, 10, false), (33304, 9912, 9, false), (33448, 9816, 9, false), (33912, 9800, 10, false), (34148, 9844, 1, false));
}
Gate(74538, 82775, "ba82e98f78cb1733");

{
    stage = 518;
    Go(52, 1737, (32872, 10472, 9, true), (32912, 10472, 10, false), (33272, 10040, 10, false), (33304, 9912, 9, false), (33448, 9816, 9, false), (33912, 9800, 10, false), (34148, 9844, 1, false));
}
Gate(74568, 82798, "34c956fa411c43a2");

{
    stage = 519;
    Go(52, 1737, (32866, 10422, 6, true), (32904, 10384, 10, false), (33272, 10040, 10, false), (33304, 9912, 9, false), (33448, 9816, 9, false), (33912, 9800, 10, false), (34148, 9844, 1, false));
}
Gate(74601, 82821, "2a35235ff6d6df05");

{
    stage = 520;
    Go(52, 1737, (32887, 10392, 10, false), (32944, 10352, 13, false), (33272, 10040, 10, false), (33304, 9912, 9, false), (33448, 9816, 9, false), (33912, 9800, 10, false), (34148, 9844, 1, false));
}
Gate(74806, 82968, "5f6c57463a1fadd5");

{
    stage = 521;
    Check(X() == 33879 && Y() == 9800 && Tick() == 82968, "anchor"); App(new ToggleAnchor(true)); State(); BriefSEA();
    while (Tick() < 1735 * 48 && w.Fleets[35].PosY <= 10015) { Month(); Safe(); Check(q.Sailing.IsAnchored && s.Pending.Screen == ScreenId.OceanSceneView, "anchor"); foreach (int j in new[] { 20, 35, 36 }) Check(Axis(j) > 135, "risk"); var step = d.Execute(new TrialOp(TrialOpKind.SeaStep, new SailStep(1), false, "華梅北海", "海上畫面步", "A", true)); step.Day = step.Tick / 48; step.RuleSig = d.SignNow(); Check(step.Ok, "sea frame"); tw.Write(step); Month(); if (Tick() % 48 == 0) { BriefSEA(); Console.WriteLine($"T52SEA {Tick()} {Pct(52, 16)} {Pct(53, 16)} {Pct(83, 16)} {Pct(84, 16)}"); Ledger(); if (Tick() / 48 == 1733) Sea358(); } }
    State(); BriefSEA(); Sea358(); Check(Pct(52, 16) < 100 && new[] { 20, 35, 36 }.All(j => w.Fleets[j].PosY > 10015), "waiting"); App(new ToggleAnchor(false)); Go(52, 1737, (33912, 9800, 10, false), (34148, 9844, 1, false)); State(); BriefSEA(); Sea358(); SeaDipl(); Check(b.CurrentTown == 52 && s.Pending.Screen == ScreenId.TownSceneView && Pct(52, 16) < 100 && SchemeRules.State(w, 3, 16) == 2, "T52 entry");
}
Gate(75146, 83274, "013e6f97bdaa553c");

{
    stage = 522;
    void O52(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 16) == 2 && Pct(52, 3) + qty < 100 && b.CurrentTown == 52, "range52"); App(new EnterFacility(6)); Clear(); Send(mil ? 41628 : 41621); Clear(); int step = s.Pending.Step; Console.WriteLine($"ORDER 52 {mil} {step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= (mil ? 1290 : 1601) && qty * step <= s.Pending.MaxAmount, "T52 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); BriefSEA(); Console.WriteLine($"SPICE52 {Tick()} {Pct(52, 3)}/{Pct(52, 16)}"); Check(Pct(52, 3) > 0, "lost"); }
    O52(false, 17); for (int j = 0; j < 4 && Pct(52, 3) < 97; j++) O52(true, Math.Min(20, 97 - Pct(52, 3))); Fill(); Sea358(); SeaDipl(); State();
}
Gate(75180, 83514, "ea3e39380ba6d0ad");

{
    stage = 523;
    void O52(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 16) == 2 && Pct(52, 3) + qty < 100 && b.CurrentTown == 52, "range52"); App(new EnterFacility(6)); Clear(); Send(mil ? 41628 : 41621); Clear(); int step = s.Pending.Step; Console.WriteLine($"ORDER 52 {mil} {step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= (mil ? 1290 : 1601) && qty * step <= s.Pending.MaxAmount, "T52 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); BriefSEA(); Console.WriteLine($"SPICE52 {Tick()} {Pct(52, 3)}/{Pct(52, 16)}"); Check(Pct(52, 3) > 0, "lost"); } while (Tick() / 48 < 1742) { if (Pct(52, 3) < 97) O52(true, 97 - Pct(52, 3)); else RestNorth(); BriefSEA(); }
    Sea358(); SeaDipl(); Check(Pct(52, 3) >= 97, "rebuy"); Seq(41679, 41682); foreach (int j in new[] { 52, 52, 53, 53, 83 }) { if (j == 83 && Pct(j, 16) < 96) continue; Check(V(52) < q.Schemes.Scheming(), "last window"); L16(j); BriefSEA(); }
    Seq(41675, 41678); Sea358(); SeaDipl(); State(); foreach (var z in w.SchemeSlots.Where(h => h.ForceA == 3 && h.ForceB == 16 && h.Kind == 8)) Console.WriteLine($"EASTDue {z.ExpireTick}");
}
Gate(75266, 83898, "851c0fabad75803f");

{
    stage = 524;
    Check(Pct(53, 16) < 100 && new[] { 20, 35, 36 }.All(j => Axis(j) > 160), "opening"); Leave(); Go(53, 1754, (34104, 9960, 8, false), (34152, 10360, 10, false), (34200, 10424, 1, false)); State(); BriefSEA(); Sea358(); SeaDipl(); Check(b.CurrentTown == 53 && s.Pending.Screen == ScreenId.TownSceneView && Pct(53, 16) < 100, "T53");
}
Gate(75535, 84133, "27e4e551cdc392fc");

{
    stage = 525;
    void TailF16() { BriefSEA(); Console.WriteLine($"EASTShare {Tick()} cap{w.Forces[16].CapitalTownId} " + string.Join(' ', new[] { 50, 51, 52, 53, 83, 84, 93 }.Select(j => $"{j}:{Pct(j, 3)}/{Pct(j, 16)}"))); }
    Check(Pct(53, 16) < 100 && SchemeRules.State(w, 3, 16) == 2, "53"); BuyF(0, 19, 1700); TailF16(); for (int k = 0; k < 4 && Pct(53, 16) > 0; k++) { int goal = w.Forces[16].CapitalTownId == 53 ? 97 : 99; int add = Math.Min(20, goal - Pct(53, 3)); if (add < 1) break; BuyF(2, add, 1281); TailF16(); }
    Fill(); State(); Sea358(); SeaDipl();
}
Gate(75581, 84373, "11c878d526d9cb99");

{
    stage = 526;
    void TailF16() { BriefSEA(); Console.WriteLine($"EASTShare {Tick()} cap{w.Forces[16].CapitalTownId} " + string.Join(' ', new[] { 50, 51, 52, 53, 83, 84, 93 }.Select(j => $"{j}:{Pct(j, 3)}/{Pct(j, 16)}"))); }
    Leave(); Go(83, 1773, (34160, 10992, 16, false), (33672, 11224, 11, false), (33608, 11192, 12, false), (33336, 11016, 15, false), (33208, 11000, 12, false), (33224, 10936, 12, false), (33224, 10568, 9, false), (33252, 10556, 1, false));
}
Gate(76044, 84752, "93c49aae50f5cf6a");

{
    stage = 527;
    void TailF16() { BriefSEA(); Console.WriteLine($"EASTShare {Tick()} cap{w.Forces[16].CapitalTownId} " + string.Join(' ', new[] { 50, 51, 52, 53, 83, 84, 93 }.Select(j => $"{j}:{Pct(j, 3)}/{Pct(j, 16)}"))); }
    Go(83, 1773, (33232, 10996, 7, false), (33224, 10936, 14, false), (33224, 10568, 9, false), (33252, 10556, 1, false)); State(); TailF16(); Sea358(); SeaDipl(); Check(b.CurrentTown == 83 && s.Pending.Screen == ScreenId.TownSceneView && Pct(83, 16) < 100 && SchemeRules.State(w, 3, 16) == 2, "T83"); if (Pct(83, 16) > 0 && Pct(83, 3) == 0) { BuyF(0, 17, 950); TailF16(); int posts = 0, mils = 0; while (Tick() / 48 < 1780 && Pct(83, 16) > 0) { if (V(83) < q.Ability.GetPersonStat(3, 8, 19, 0) && posts < 3) { Seq(41679, 41682); while (V(83) < q.Schemes.Scheming() && posts < 3 && Pct(83, 16) > 0) { L16(83); posts++; TailF16(); } Seq(41675, 41678); if (posts == 0) break; } else if (mils < 4 && Pct(83, 3) < 97) { BuyF(2, Math.Min(20, 97 - Pct(83, 3)), 800); mils++; TailF16(); } else break; } }
    Fill(); Sea358(); SeaDipl();
}
Gate(76257, 85224, "1c5f76a83b4b411e");

{
    stage = 528;
    void TailF16() { BriefSEA(); Console.WriteLine($"EASTShare {Tick()} cap{w.Forces[16].CapitalTownId} " + string.Join(' ', new[] { 50, 51, 52, 53, 83, 84, 93 }.Select(j => $"{j}:{Pct(j, 3)}/{Pct(j, 16)}"))); }
    Check(Pct(83, 3) == 93 && SchemeRules.State(w, 3, 16) == 2, "T83"); BuyF(2, 4, 620); TailF16(); Sea358(); SeaDipl();
}
Gate(76263, 85272, "cef7d1166e5205a1");

{
    stage = 529;
    void TailF16() { BriefSEA(); Console.WriteLine($"EASTShare {Tick()} cap{w.Forces[16].CapitalTownId} " + string.Join(' ', new[] { 50, 51, 52, 53, 83, 84, 93 }.Select(j => $"{j}:{Pct(j, 3)}/{Pct(j, 16)}"))); }
    bool PressureOk() { return Pct(84, 16) <= 14 && !Enumerable.Range(0, w.Towns.Length).Any(j => j != 83 && j != 84 && Pct(j, 16) > 0) && SchemeRules.State(w, 3, 16) == 2; }
    void GuardSea() { TailF16(); Check(PressureOk(), "T84>14 or new port"); } while (Tick() / 48 < 1782) { RestNorth(); GuardSea(); }
    Sea358(); SeaDipl(); if (Pct(83, 16) > 0 && Pct(83, 3) < 97) { BuyF(2, Math.Min(20, 97 - Pct(83, 3)), 620); GuardSea(); }
    Seq(41679, 41682); bool extra = false; while (Tick() / 48 <= 1786 && V(83) < q.Schemes.Scheming()) { int dst = Pct(83, 16) > 0 && !extra ? 83 : 84; if (Pct(dst, 16) == 0) break; L16(dst); if (dst == 83) extra = true; GuardSea(); }
    Seq(41675, 41678); Sea358(); SeaDipl(); State(); foreach (var z in w.SchemeSlots.Where(h => h.ForceA == 3 && h.ForceB == 16 && h.Kind == 8)) Console.WriteLine($"EASTDue {z.ExpireTick}");
}
Gate(76371, 85800, "5a658ea5b9269559");

{
    stage = 530;
    void TailF16() { BriefSEA(); Console.WriteLine($"EASTShare {Tick()} cap{w.Forces[16].CapitalTownId} " + string.Join(' ', new[] { 50, 51, 52, 53, 83, 84, 93 }.Select(j => $"{j}:{Pct(j, 3)}/{Pct(j, 16)}"))); }
    void F16Exit() { TailF16(); foreach (int j in new[] { 20, 35, 36 }) { var f = w.Fleets[j]; Console.WriteLine($"EXIT16 {j} F{f.ForceId} m{f.ActionOrderMode} flags{f.NavigationFlags} first{f.ShipInstanceIds[0]}"); } Console.WriteLine($"PATH16 {d.Ops} {Tick()} E112={s.PlayedEvents.Contains(112)} #178={w.Items[178].Flags} #185={w.Items[185].Flags} #152={w.Items[152].Flags}"); } while (Tick() / 48 < 1797 && w.Forces[16].CapitalTownId != 98) { RestNorth(); TailF16(); if (Tick() / 48 == 1794) Sea358(); Check(!Enumerable.Range(0, w.Towns.Length).Any(j => j != 84 && Pct(j, 16) > 0) && Pct(84, 16) <= 14, "newport"); }
    F16Exit(); Sea358(); SeaDipl(); if (w.Forces[16].CapitalTownId == 98) { Fill(); F16Exit(); if (s.PlayedEvents.Contains(112) && b.PlayerShips.Sum(z => z.Water) < 350 && s.Pending.Screen == ScreenId.TownSceneView) Fill(); F16Exit(); State(); }
}
Gate(76459, 86232, "10d89d00fe4c6c79");
Exit("新陸" + Tick() / 48);