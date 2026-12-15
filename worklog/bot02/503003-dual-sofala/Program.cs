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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "f5bdc004ced462afe15bbda162a0516c8ebaaafe91b18a36b8dcebb362eadb1f", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(59266)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(59266, 62993, "9ea5dca1093308e5");
int stage = 0; void Send(int i)
{
    if (d.Ops >= 59266 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
            Month(); Safe(); if ((stage == 434 && Tick() == 63932) || (stage == 435 && Tick() == 63956)) return; if (stage >= 434 && stage <= 436) { Check(w.Fleets[16].ActionOrderMode != 2 || w.Fleets[16].ActionTargetTownId != 74, "#16 T74"); if (Tick() % 48 == 0) { var a16 = w.Fleets[16]; Console.WriteLine($"TARGET {Tick()} {a16.PosX},{a16.PosY} m{a16.ActionOrderMode} T{a16.ActionTargetTownId} T34 F12:{Pct(34, 12)}"); } }
            if (stage == 438) { if (Tick() % 48 == 0) { var a16 = w.Fleets[16]; Console.WriteLine($"TARGET {Tick()} {a16.PosX},{a16.PosY} m{a16.ActionOrderMode} T{a16.ActionTargetTownId} T34 F12:{Pct(34, 12)}"); } foreach (int ix in new[] { 16, 27 }) { var ef = w.Fleets[ix]; Check(Math.Max(Math.Abs(ef.PosX - X()), Math.Abs(ef.PosY - Y())) > 160, "near"); } }
            if (stage >= 443) { if (port == -1 && Math.Pow(X() - w.Items[150].PosX, 2) + Math.Pow(Y() - w.Items[150].PosY, 2) <= Math.Pow(q.SeaSearch.Radius(), 2)) return; }
            if (stage == 431 && port == -1 && (w.Towns[74].TownFlags != 1 || w.Fleets[16].ActionOrderMode == 2 && w.Fleets[16].ActionTargetTownId == 74)) return; if (port == -101 && w.Towns[1].TownFlags != 1) { if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 72) { Send(5953); Clear(); } State(); return; }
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
                Check(port >= 0 && s.Pending.MsgId == 72 && Math.Abs(w.TownStatics[port].MapX - X()) < 80 && Math.Abs(w.TownStatics[port].MapY - Y()) < 80, "unknown dock query"); Send(41616); Clear(); State(); Check(b.CurrentTown == port, "wrong port"); return;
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
            var step = d.Execute(new TrialOp(TrialOpKind.SeaStep, new SailStep(1), false, "華梅北海", "海上畫面步", "A", true)); step.Day = step.Tick / 48; step.RuleSig = d.SignNow(); Check(step.Ok, "sea frame"); tw.Write(step); if (step.K == "c") Console.WriteLine($"CAMERA n{d.Ops} t{Tick()}");
        }
        Check(Tick() / 48 <= day, "time");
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

{
    stage = 431;
    Cargo((95, 12, 1450)); Check(Load(95) == 12, "qty"); Fill(); Focus(); Leave(); Go(-1, 1328, (25144, 10280, 24, false), (25144, 11624, 16, false), (25052, 11748, 4, false)); Focus();
}
Gate(59760, 63419, "0959f0849b00ced2");

{
    stage = 432;
    F74(); Go(74, 1324, (25052, 11748, 1, false)); F74(); Write34(2); F74(); Safe(); App(new EnterFacility(3)); Clear();
}
Gate(59819, 63524, "e7deba77c991562a");

{
    stage = 433;
    Check(s.Pending.MsgId == 54, "restock"); Send(41618); Clear(); App(new SelectPierMenu(0)); Clear(); App(new SelectDepartMenu(0)); Clear(); Go(36, 1329, (24936, 11768, 10, false), (24559, 11634, 1, false)); F74(); Check(w.Fleets[16].ActionOrderMode != 2 && w.Fleets[16].AutoSailRouteId == 201, "#16 left"); if (Tick() / 48 >= 1326) Write34(1330 - (int)Tick() / 48); F74();
}
Gate(60030, 63840, "43a45c9ef70aae8f");

{
    stage = 434;
    Fill(); Leave(); Go(-1, 1336, (24600, 11608, 8, false), (24984, 11640, 16, false), (25144, 11704, 2, false));
}
Gate(60184, 63932, "86c11014574658df");

{
    stage = 435;
    Find(50); F74(); Go(74, 1336, (25053, 11747, 1, false));
}
Gate(60216, 63956, "3db1b6ea584a63fe");

{
    stage = 436;
    Go(74, 1336, (25108, 11748, 9, false), (25053, 11747, 1, false)); F74(); Fill(); if (Tick() / 48 <= 1334 && V(74) < q.Ability.GetPersonStat(3, 8, 19, 0)) { Seq(41679, 41682); for (int j = 0; j < 5 && V(74) < q.Schemes.Scheming() && Tick() / 48 <= 1335; j++) { L34(34); F74(); Check(w.Fleets[16].ActionOrderMode != 2 || w.Fleets[16].ActionTargetTownId != 74, "#16 T74"); } Seq(41675, 41678); }
    F74();
}
Gate(60326, 64108, "b6439282a806c2e8");

{
    stage = 437;
    for (int j = 0; j < 3; j++) { Sleep(); F74(); Ledger(); }
    Check(Tick() / 48 == 1338 && V(74) == 135, "D1338"); Seq(41679, 41682); L34(34); F74(); L34(Pct(35, 12) > 0 ? 35 : 34); Seq(41675, 41678); F74();
}
Gate(60388, 64348, "dcf8a3a4ba73577e");

{
    stage = 438;
    Leave(); Go(34, 1352, (24952, 11752, 10, false), (23922, 12738, 1, false)); F74(); Verify34(); Prices84();
}
Gate(60881, 64799, "dadbd4890a49dfd2");

{
    stage = 439;
    Check(b.CurrentTown == 34, "town"); Print34(); Sell34(50); SellCargo(15408); Check(Load(95) == 0, "still copper"); Fill(); Print34(); if (Tick() / 48 == 1350) Sleep(); Check(Tick() / 48 == 1351 && V(34) == 35, "gate"); Write34(4); Print34();
}
Gate(60988, 65087, "f096d234306e1cba");

{
    stage = 440;
    void LogSpot() { Verify34(); Ledger(); Console.WriteLine($"SEAL n{d.Ops} D{Tick() / 48}+{Tick() % 48} g{b.Gold} T34 {Pct(34, 3)}/{Pct(34, 12)} others{Enumerable.Range(0, w.Towns.Length).Where(k => k != 34).Sum(j => Pct(j, 12))} gate{V(34)} open{w.SchemeSlots.Count(k => k.Kind == 8 && k.ForceA == 3 && k.ForceB == 12)}"); }
    bool StopSpot() { var f = w.Fleets[16]; return w.Forces[12].CapitalTownId == 98 || Enumerable.Range(0, w.Towns.Length).Any(j => j != 34 && Pct(j, 12) > 0) || f.ActionTargetTownId < 98 && f.ActionTargetTownId != 34 && Pct(f.ActionTargetTownId, 3) > 0 || Tick() / 48 >= 1368 && Pct(34, 12) > 22; }
    Check(b.PlayerShips.Sum(z => z.Food) >= 350 && b.PlayerShips.Sum(z => z.Water) >= 350, "full"); while (!StopSpot() && Tick() / 48 < 1364) { Sleep(); LogSpot(); } while (!StopSpot() && Tick() / 48 <= 1370) { var letters = w.SchemeSlots.Count(k => k.Kind == 8 && k.ForceA == 3 && k.ForceB == 12); if (letters >= 1 + (Pct(34, 12) + 2) / 3 || V(34) >= q.Ability.GetPersonStat(3, 8, 19, 0)) break; Seq(41679, 41682); L34(34); Seq(41675, 41678); LogSpot(); }
    Print34();
}
Gate(61036, 65471, "d70b465184c12188");

{
    stage = 441;
    void LogSpot() { Verify34(); Ledger(); Console.WriteLine($"SEAL n{d.Ops} D{Tick() / 48}+{Tick() % 48} g{b.Gold} T34 {Pct(34, 3)}/{Pct(34, 12)} others{Enumerable.Range(0, w.Towns.Length).Where(k => k != 34).Sum(j => Pct(j, 12))} gate{V(34)} open{w.SchemeSlots.Count(k => k.Kind == 8 && k.ForceA == 3 && k.ForceB == 12)}"); }
    Sleep(); LogSpot(); for (int i = 0; i < 7 && Tick() / 48 <= 1370 && w.Forces[12].CapitalTownId != 98; i++) { if (V(34) >= q.Ability.GetPersonStat(3, 8, 19, 0)) break; int next = Pct(36, 12) > 0 ? 36 : 34; int letters = w.SchemeSlots.Count(k => k.Kind == 8 && k.ForceA == 3 && k.ForceB == 12); if (i >= 4 && (Pct(34, 12) + Pct(36, 12) > 22 || letters >= 1 + (Pct(34, 12) + Pct(36, 12) + 2) / 3)) break; Seq(41679, 41682); L34(next); Seq(41675, 41678); LogSpot(); if (Pct(36, 12) > 0 || Pct(35, 12) > 0 || Pct(75, 12) > 0) break; }
    Print34();
}
Gate(61162, 65759, "6fe590439caa0f7d");

{
    stage = 442;
    void LogSpot() { Verify34(); Ledger(); Console.WriteLine($"SEAL n{d.Ops} D{Tick() / 48}+{Tick() % 48} g{b.Gold} T34 {Pct(34, 3)}/{Pct(34, 12)} others{Enumerable.Range(0, w.Towns.Length).Where(k => k != 34).Sum(j => Pct(j, 12))} gate{V(34)} open{w.SchemeSlots.Count(k => k.Kind == 8 && k.ForceA == 3 && k.ForceB == 12)}"); }
    Seq(41679, 41682); for (int j = 0; j < 2; j++) { L34(34); LogSpot(); }
    Seq(41675, 41678); var expiry = w.SchemeSlots.Where(k => k.Kind == 8 && k.ForceA == 3 && k.ForceB == 12).Max(k => k.ExpireTick); while (Tick() / 48 <= expiry / 48 && w.Forces[12].CapitalTownId != 98) { Sleep(); Clear(); LogSpot(); if (Enumerable.Range(0, w.Towns.Length).Any(j => j != 34 && Pct(j, 12) > 0)) break; }
    if (w.Forces[12].CapitalTownId == 98) { Clear(); Verify34(); Check(s.Pending.Screen == ScreenId.TownSceneView, "E49"); App(new EnterFacility(3)); Clear(); State(); if (s.Pending.Screen == ScreenId.PierMenu) App(new SelectPierMenu(3)); Clear(); Verify34(); }
    Print34();
}
Gate(61309, 66239, "e1e8d2773b754f27");

{
    stage = 443;
    Check(Pct(76, 13) < 100, "no slot"); Cargo((31, 6, 725), (63, 6, 1201)); Leave(); Go(-1, 1401, (24344, 12264, 22, false), (24568, 11656, 10, false), (24520, 11128, 6, false), (24392, 10888, 1, false)); Find(150); Verify34(); Indian(); Marks47(); Console.WriteLine($"FOUR t{Tick()} g{b.Gold} load{Load(31)}/{Load(63)} flags {w.Items[149].Flags}/{w.Items[154].Flags}/{w.Items[148].Flags}/{w.Items[150].Flags}");
}
Gate(61641, 66521, "f25a3c9233ea915b");
Exit("新陸" + Tick() / 48);
