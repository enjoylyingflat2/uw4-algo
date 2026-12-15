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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "6215118a51b0fa7d848cffdf7c5f7aa5ae8784b82cfe65c744b6d39de3b7792c", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(44296)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(44296, 42735, "00ef720058e3ec99");
void Send(int i)
{
    if (d.Ops >= 44296 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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

void Month()
{
    Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 99)
    {
        ProxyLog(); var rr = w.ProxyFleetRecords[0]; Console.WriteLine($"ASK99 amount {rr.CurrentRevenue}-{rr.CurrentExpense}-{rr.CarryoverLoss} g{b.Gold} {s.Screen.YesNo?.Text}"); Send(41618); for (int j = 0; j < 40 && s.Screen.Dialogs.Count > 0; j++) { ProxyLog(); Console.WriteLine($"LEDGER {d.Ops} {Tick()} g{b.Gold} {s.Screen.Dialogs[0].Line.MsgId}"); Send(s.Pending.Kind == PendingKind.EventDialog ? 41346 : 41343); }
        ProxyLog(); Console.WriteLine($"PAST {rr.PrevRevenue}-{rr.PrevExpense}-{rr.PrevCarryoverLoss} g{b.Gold}");
    }
}
bool stormSegment = false;
void Safe()
{
    Check(!q.Sailing.IsAutoSailing, "automatic");
    for (int i = 0; i < w.Fleets.Length; i++)
    {
        var f = w.Fleets[i]; if (i == w.PlayerFleetId || (f.NavigationFlags & 1) != 0 || f.ShipInstanceIds[0] >= w.Ships.Length) continue;
        int z = Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y()));
        if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= 25 && b.PlayerShips.Sum(a => a.Food) >= 25 && (stormSegment ? w.MobileShips[0].Durability >= 40 && w.MobileShips[1].Durability >= 18 && w.MobileShips[0].SailorCount >= 40 && w.MobileShips[1].SailorCount >= 10 : b.PlayerShips.Sum(a => a.Durability) >= 85 && w.MobileShips.Take(2).Sum(a => a.Durability) >= 85) && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
}
void Go(int port, int day, params (int x, int y, int range, bool slow)[] leg)
{
    int held = 0;
    foreach (var pt in leg)
    {
        double nearest = double.MaxValue, startdist = -1; uint tstart = Tick(); int bad = 0;
        State();
        for (; Tick() / 48 <= day;)
        {
            Month(); Safe(); if (d.Ops >= 48045 && port == -1 && (w.Towns[1].TownFlags & 2) != 0) { if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 72) Send(5953); State(); return; }
            if (Tick() % 48 == 0) { ProxyLog(); State(); }
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                if (port == 9 && s.Pending.MsgId == 72 && Math.Abs(X() - 21168) < 50 && Math.Abs(Y() - 3392) < 50) { Send(5953); Clear(); continue; }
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
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); Check(startdist - dist >= 200 || dist < 200, "slow sailing"); tstart = Tick(); startdist = dist; }
            if (dist <= pt.range || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > (d.Ops < 46958 ? 22 : 48)) throw new Exception("no progress");
            double scale = 29.8 / dist;
            int wx = (int)Math.Round(dx * scale), wy = (int)Math.Round(dy * scale); int target = q.Sailing.Atan256(wx, wy);
            bool slow = w.PlayerFleetStatus == 2 && (w.MobileShips[0].Durability <= 43 || w.MobileShips[1].Durability <= 22) || pt.slow || Math.Abs(D(target - o.Heading)) > 34;
            if (q.Sailing.IsHalfSail != slow) App(new ToggleHalfSail(slow));
            if (Math.Abs(D(target - (o.Rudder ?? o.Heading))) >= 2) App(new SteerWheel(wx, wy));
            int best = nav.BestSailAngle(Math.Abs(D(target - o.Heading)) > 16 ? target : o.Heading, X(), Y());
            int turn = D(best - w.PlayerFleetSailAngle); int delta = slow || Math.Abs(turn) <= 2 ? 0 : Math.Sign(turn) * 4;
            if (held != delta) { App(new HoldControls(null, delta)); held = delta; }
            if (Tick() % 12 == 0 || dist < 15) Console.WriteLine($"POS {d.Ops} {Tick()} {X()} {Y()} {pt.x} {pt.y} h{o.Heading} des{target} sa{o.SailAngle} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}");
            Send(41615);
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

{
    try { Go(63, 920, (11200, 8800, 8, false), (12048, 8592, 6, false), (12554, 7874, 7, false), (12656, 7924, 1, false)); State(); Fill(); ProxyLog(); West(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); } catch (Exception e) when (e.Message == "no progress" || e.Message == "slow sailing" || e.Message == "supply or damage") { State(); }
}
Gate(44324, 42758, "d858ca5343acc9f2");

{
    Go(63, 920, (11200, 8800, 8, false), (12048, 8592, 6, false), (12554, 7874, 7, false), (12656, 7924, 1, false)); State(); Fill(); ProxyLog(); West(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
}
Gate(44657, 43055, "a9a5d50366a1d00a");

{
    Leave(); Go(-13, 935, (16810, 5674, 10, false), (16880, 5682, 1, false)); State(); ProxyLog(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
}
Gate(45329, 43681, "6dad16294f3de399");

{
    try { Go(0, 960, (19048, 4968, 10, false), (19466, 4554, 8, false), (19802, 4426, 8, false), (19992, 4384, 8, false), (20086, 4376, 7, false), (20124, 4352, 5, true), (20122, 4329, 1, true)); State(); Fill(); Console.WriteLine($"LIME {d.Ops} {Tick()} fatigue{b.PlayerFleet.Fatigue} flag32={w.EventFlags[1] & 1} slot0={s.ExportEventProgress()?.Vars[0]} E258={s.PlayedEvents.Contains(258)} #21={w.Items[21].Flags}"); for (int k = 0; k < 2 && !s.PlayedEvents.Contains(258) && s.Pending.Screen == ScreenId.TownSceneView; k++) { App(new EnterFacility(5)); Clear(); State(); } Console.WriteLine($"LIME {d.Ops} {Tick()} fatigue{b.PlayerFleet.Fatigue} flag32={w.EventFlags[1] & 1} slot0={s.ExportEventProgress()?.Vars[0]} E258={s.PlayedEvents.Contains(258)} #21={w.Items[21].Flags}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); ProxyLog(); } catch (Exception e) when (e.Message == "no progress" || e.Message == "slow sailing" || e.Message == "supply or damage") { State(); }
}
Gate(45433, 43776, "4c26f1288ee8e58c"); stormSegment = true;

{
    Console.WriteLine($"MOBILE {d.Ops} {Tick()} {string.Join(' ', w.MobileShips.Take(2).Select(a => $"{a.Durability}/{a.SailorCount}"))} fatigue={b.PlayerFleet.Fatigue} status={w.PlayerFleetStatus} #114={ShipyardRules.FigureheadOf(w.Ships[8])}"); Go(0, 960, (19048, 4968, 10, false), (19466, 4554, 8, false), (19802, 4426, 8, false), (19992, 4384, 8, false), (20086, 4376, 7, false), (20124, 4352, 5, true), (20122, 4329, 1, true)); State(); Fill(); Console.WriteLine($"LIME {d.Ops} {Tick()} fatigue{b.PlayerFleet.Fatigue} flag32={w.EventFlags[1] & 1} slot0={s.ExportEventProgress()?.Vars[0]} E258={s.PlayedEvents.Contains(258)} #21={w.Items[21].Flags}"); for (int k = 0; k < 2 && !s.PlayedEvents.Contains(258) && s.Pending.Screen == ScreenId.TownSceneView; k++) { App(new EnterFacility(5)); Clear(); State(); }
    Console.WriteLine($"LIME {d.Ops} {Tick()} fatigue{b.PlayerFleet.Fatigue} flag32={w.EventFlags[1] & 1} slot0={s.ExportEventProgress()?.Vars[0]} E258={s.PlayedEvents.Contains(258)} #21={w.Items[21].Flags}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); ProxyLog(); foreach (int j in new[] { 0, 8, 11, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))} {string.Join(' ', u.SpecialtySlots.Select((z, i) => new { key = q.Specialty.GetSpecialtyCommodity(j, i, true), z.Stock, z.MonthlyBought }).Where(a => a.key is 90 or 91 or 93).Select(a => $"{a.key}:{a.Stock}/{a.MonthlyBought}"))}"); }
}
Gate(46124, 44385, "71aebd72bb5b9655"); stormSegment = false;

{
    try { App(new EnterFacility(2)); Clear(); State(); Check(s.Pending.MsgId == 947, "repair"); Send(41618); Clear(); State(); App(new SelectShipyardMenu(5)); Clear(); State(); Check(b.PlayerShips.Sum(x => x.Durability) == 85, "repair incomplete"); foreach (int j in new[] { 0, 8, 9, 11, 13, 15, 29, 32, 72, 73 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} facilities{u.FacilityBitmask:X} pool{u.EconomyInvestAccum}/{u.MilitaryInvestAccum} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))} {string.Join(' ', u.SpecialtySlots.Select((z, i) => new { key = q.Specialty.GetSpecialtyCommodity(j, i, true), z.Stock, z.MonthlyBought }).Where(a => a.key is 90 or 91 or 93).Select(a => $"{a.key}:{a.Stock}/{a.MonthlyBought}"))}"); } foreach (int z in new[] { 3, 5, 11, 12 }) { var f = w.Forces[z]; Console.WriteLine($"FORCE{z} cap{f.CapitalTownId} g{f.TreasuryGold} rel{SchemeRules.State(w, 3, z)} areas{string.Join(',', f.SeaAreaInfluence)} p{f.LeaderPersonId} talk{w.Persons[f.LeaderPersonId].TalkMark}"); } foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId is 11 or 12)) { var f = w.Fleets[i]; Console.WriteLine($"AFMOV {i} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } Leave(); Go(9, 948, (20156, 4324, 6, true), (20176, 4304, 6, false), (20224, 4192, 8, false), (20920, 3624, 9, false), (21096, 3552, 8, false), (21176, 3416, 9, false), (21200, 3552, 9, false), (21384, 3752, 6, false), (21408, 3784, 6, true), (21408, 3832, 6, true), (21405, 3860, 1, true)); State(); Fill(); if (b.PlayerShips.Sum(a => a.Water) < 250) Fill(); State(); Console.WriteLine($"E214 {s.PlayedEvents.Contains(214)}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); foreach (int j in new[] { 0, 8, 9, 11, 13, 15, 29, 32, 72, 73 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} facilities{u.FacilityBitmask:X} pool{u.EconomyInvestAccum}/{u.MilitaryInvestAccum} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))} {string.Join(' ', u.SpecialtySlots.Select((z, i) => new { key = q.Specialty.GetSpecialtyCommodity(j, i, true), z.Stock, z.MonthlyBought }).Where(a => a.key is 90 or 91 or 93).Select(a => $"{a.key}:{a.Stock}/{a.MonthlyBought}"))}"); } foreach (int z in new[] { 3, 5, 11, 12 }) { var f = w.Forces[z]; Console.WriteLine($"FORCE{z} cap{f.CapitalTownId} g{f.TreasuryGold} rel{SchemeRules.State(w, 3, z)} areas{string.Join(',', f.SeaAreaInfluence)} p{f.LeaderPersonId} talk{w.Persons[f.LeaderPersonId].TalkMark}"); } foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId is 11 or 12)) { var f = w.Fleets[i]; Console.WriteLine($"AFMOV {i} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } } catch (Exception e) when (e.Message == "no progress" || e.Message == "slow sailing" || e.Message == "supply or damage") { State(); }
}
Gate(46490, 44751, "d3ee02a8af39027d");

{
    Go(9, 948, (20528, 3648, 9, false), (20920, 3624, 9, false), (21096, 3552, 8, false), (21176, 3416, 9, false), (21200, 3552, 9, false), (21384, 3752, 6, false), (21408, 3784, 6, true), (21408, 3832, 6, true), (21405, 3860, 1, true)); State(); Fill(); if (b.PlayerShips.Sum(a => a.Water) < 250) Fill(); State(); Console.WriteLine($"E214 {s.PlayedEvents.Contains(214)}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); foreach (int j in new[] { 0, 8, 9, 11, 13, 15, 29, 32, 72, 73 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} facilities{u.FacilityBitmask:X} pool{u.EconomyInvestAccum}/{u.MilitaryInvestAccum} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))} {string.Join(' ', u.SpecialtySlots.Select((z, i) => new { key = q.Specialty.GetSpecialtyCommodity(j, i, true), z.Stock, z.MonthlyBought }).Where(a => a.key is 90 or 91 or 93).Select(a => $"{a.key}:{a.Stock}/{a.MonthlyBought}"))}"); }
    foreach (int z in new[] { 3, 5, 11, 12 }) { var f = w.Forces[z]; Console.WriteLine($"FORCE{z} cap{f.CapitalTownId} g{f.TreasuryGold} rel{SchemeRules.State(w, 3, z)} areas{string.Join(',', f.SeaAreaInfluence)} p{f.LeaderPersonId} talk{w.Persons[f.LeaderPersonId].TalkMark}"); }
    foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId is 11 or 12)) { var f = w.Fleets[i]; Console.WriteLine($"AFMOV {i} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); }
    foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"ACC {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} state{w.Persons[id].State} {q.Ability.CalcAccountingCap(id)}");
}
Gate(46958, 45126, "8d7bf5028f041dd0");

{
    Leave(); Go(-1, 958, (21432, 3896, 7, false), (21688, 3904, 7, false), (22300, 3857, 6, false)); Find(69); State(); Go(-1, 962, (21688, 3904, 7, false), (21440, 3896, 7, false), (21411, 3840, 5, true), (21408, 3784, 6, true), (21384, 3752, 6, false), (21200, 3552, 7, false), (21096, 3552, 7, false), (20920, 3624, 7, false), (20872, 3688, 7, false), (20880, 3826, 5, false)); Find(74); State(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); foreach (int j in new[] { 0, 8, 11, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))} {string.Join(' ', u.SpecialtySlots.Select((z, i) => new { key = q.Specialty.GetSpecialtyCommodity(j, i, true), z.Stock, z.MonthlyBought }).Where(a => a.key is 90 or 91 or 93).Select(a => $"{a.key}:{a.Stock}/{a.MonthlyBought}"))}"); }
}
Gate(47717, 45730, "2ba667ba3a9c1dc8");

{
    Go(5, 961, (20848, 3944, 8, false), (20960, 4016, 6, false), (20992, 4054, 1, true)); State(); Check(s.PlayedEvents.Contains(61), "E61 absent"); App(new EnterFacility(3)); Clear();
}
Gate(47838, 45787, "9af8473327f717a2");

{
    Check(s.Pending.MsgId == 54, "refill"); Send(41618); Clear(); App(new SelectPierMenu(0)); Clear(); App(new SelectDepartMenu(0)); Clear(); Go(3, 966, (20960, 4016, 6, true), (20472, 3992, 8, false), (20212, 4192, 8, false), (20240, 4312, 1, false)); State(); Read(); Check(s.PlayedEvents.Contains(70), "E70 absent"); int remain = 100 - w.Towns[3].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent); Check(remain > 0 && remain <= 11, "space"); Send(41620); Send(41621); Clear(); int price = s.Pending.Step * remain; Check(price > 0 && price <= s.Pending.MaxAmount, "price"); Console.WriteLine($"CONTRACT {remain} {price}"); App(new CommercialInvest(price)); Clear(); Send(41626); State(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"ACC {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} state{w.Persons[id].State} {q.Ability.CalcAccountingCap(id)}");
}
Gate(48045, 45974, "1b90bda98cc36e9b");

{
    Fill(); Leave(); Go(-1, 979, (20150, 4336, 5, false), (20064, 4392, 6, false), (19432, 4472, 8, false), (19368, 4464, 5, false), (19352, 4424, 5, false), (19496, 4304, 6, false), (19612, 4306, 1, false)); State(); Read(); Check((w.Towns[1].TownFlags & 2) != 0, "T1 absent"); Go(0, 980, (19496, 4304, 6, false), (19352, 4424, 5, false), (19368, 4464, 5, false), (19432, 4472, 8, false), (20048, 4408, 6, false), (20110, 4376, 6, false), (20124, 4352, 5, true), (20124, 4330, 1, true)); State(); Fill(); Console.WriteLine($"LIME {d.Ops} {Tick()} fatigue{b.PlayerFleet.Fatigue} flag32={w.EventFlags[1] & 1} slot0={s.ExportEventProgress()?.Vars[0]} E258={s.PlayedEvents.Contains(258)} #21={w.Items[21].Flags}"); App(new EnterFacility(5)); Clear(); State(); Console.WriteLine($"E261 {s.PlayedEvents.Contains(261)} T0={w.Towns[0].FacilityBitmask:X}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"ACC {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} state{w.Persons[id].State} {q.Ability.CalcAccountingCap(id)}"); foreach (int j in new[] { 0, 8, 11, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))} {string.Join(' ', u.SpecialtySlots.Select((z, i) => new { key = q.Specialty.GetSpecialtyCommodity(j, i, true), z.Stock, z.MonthlyBought }).Where(a => a.key is 90 or 91 or 93).Select(a => $"{a.key}:{a.Stock}/{a.MonthlyBought}"))}"); }
}
Gate(48946, 46624, "b1460a64840b66b0");

{
    App(new EnterFacility(5)); Clear(); App(new SelectGuildMenu(1)); Clear(); foreach (int i in new[] { 69, 74 }) { Check((w.Items[i].Flags & 4) != 0, "asset"); App(new SelectItemSlot(i)); Clear(); Console.WriteLine($"SALE {i} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1274, "quote"); Send(41618); Clear(); State(); }
    Send(41136); Clear(); Send(41137); Clear(); Read(); Console.WriteLine($"P39 {w.Persons[39].TalkMark} D{Tick() / 48}"); Check(w.Persons[39].TalkMark > 0 && SchemeRules.State(w, 3, 4) == 0 && Tick() / 48 < 973 && (w.Towns[1].TownFlags & 2) != 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(y => Pct(y, 4) > 0), "war rules"); Send(41138); Clear(); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Read(); Send(41150); Month(); Console.WriteLine($"PLAN {string.Join('|', s.Pending.MenuOptions!.Select(m => m.Text))}"); Check(s.Pending.Screen == ScreenId.EventChoiceMenu && s.Pending.MenuOptions!.Count == 3, "choice"); Send(41156); Month(); State(); Read(); Console.WriteLine($"LONDON E255 {s.PlayedEvents.Contains(255)} E90 {s.PlayedEvents.Contains(90)} #174 {w.Items[174].Flags} V{V(0)}");
}
Gate(49029, 46720, "8d8514eff49849b8");

{
    Clear(); State(); Read(); Console.WriteLine($"LONDON E255 {s.PlayedEvents.Contains(255)} E90 {s.PlayedEvents.Contains(90)} #174 {w.Items[174].Flags} V{V(0)}"); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
}
Gate(49043, 46912, "34a1970d135c2274");

{
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    Check((w.Items[174].Flags & 4) != 0 && Pct(0, 3) > 0 && Tick() / 48 == 977, "first gate"); Sleep(); Read(); Seq(41679, 41682); for (int i = 0; i < 4; i++) { Check(Pct(0, 3) > 0 && SchemeRules.State(w, 3, 4) == 0 && Tick() / 48 == 978 + i, "seat or war"); Console.WriteLine($"WINDOW {V(0)} vs {q.Schemes.Scheming()}"); Ln(1); }
    Seq(41675, 41678); Read(); Check(SchemeRules.State(w, 3, 4) == 2 && Pct(0, 3) > 0, "war");
}
Gate(49107, 47152, "a6d58cd0198b817f");

{
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 400000, "investment cap"); Seq(41318, 41319); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41323); Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0), "seat or new port"); }
    void SwitchDeputy(int srcSlot, int dst) { App(new OpenDeck()); App(new DeckOp(DeckOpKind.Slot, srcSlot)); App(new DeckOp(DeckOpKind.Slot, dst)); Clear(); App(new DeckOp(DeckOpKind.Leave)); Console.WriteLine($"DEPUTY P3 slot {q.Deck.SlotOf(3)} P23 slot {q.Deck.SlotOf(23)}"); Check(q.Deck.SlotOf(3) == dst, "swap"); }
    Check(SchemeRules.State(w, 3, 4) == 2 && Pct(0, 3) > 0 && b.CurrentTown == 0, "war"); BuyT(20); BuyT(20); SwitchDeputy(3, 15);
}
Gate(49123, 47248, "6e64cf661ab5518a");

{
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 400000, "investment cap"); Seq(41318, 41319); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41323); Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0), "seat or new port"); }
    void SwitchDeputy(int srcSlot, int dst) { App(new OpenDeck()); App(new DeckOp(DeckOpKind.Slot, srcSlot)); App(new DeckOp(DeckOpKind.Slot, dst)); Clear(); App(new DeckOp(DeckOpKind.Leave)); Console.WriteLine($"DEPUTY P3 slot {q.Deck.SlotOf(3)} P23 slot {q.Deck.SlotOf(23)}"); Check(q.Deck.SlotOf(3) == dst, "swap"); }
    void Peace() { Check(SchemeRules.State(w, 3, 4) == 2, "not at war"); Send(41248); Clear(); Send(41252); Clear(); Console.WriteLine("OPTIONS " + string.Join(',', s.Pending.MenuOptions!.Select(m => $"{m.Index}:{m.Text}/{m.Enabled}"))); Check(s.Pending.MenuOptions!.Any(m => m.Index == 3 && m.Enabled), "peace option"); Send(41255); Clear(); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PEACE {Tick()} {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1304, "peace confirm"); Send(41258); Month(); Seq(41260, 41261); Read(); Check(Pct(0, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(i => Pct(i, 4) > 0), "seat or new port"); }
    void Seat(int person, int slot)
    {
        Check(q.Deck.Unassigned().Contains(person) && q.Deck.CheckPlace(person, q.Deck.RoomTypeOf(slot)).Ok, "seat");
        App(new DeckOp(DeckOpKind.Unassigned)); Clear(); var panel = (PersonSelectPanel)s.Screen.Panel!; Check(panel.People.Any(z => z.PersonId == person), "panel"); App(new PanelOp(PanelOpKind.Pick, person)); App(new DeckOp(DeckOpKind.Slot, slot)); Clear(); Console.WriteLine($"SEAT {person} {slot}"); Check(w.FlagshipCabinPersonIds[slot] == person, "not seated");
    }
    App(new DeckOp(DeckOpKind.Leave)); Clear(); Peace(); Peace(); SwitchDeputy(15, 3); App(new OpenDeck()); Clear(); Seat(23, 15); App(new DeckOp(DeckOpKind.Leave)); Clear(); for (int x = 0; x < 4 && Pct(0, 4) > 4; x++) { BuyT(Math.Min(20, Pct(0, 4) - 4)); }
    State(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
}
Gate(49190, 47536, "8319725e9a2fa72c");

{
    Sleep(); State(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
}
Gate(49203, 47584, "edfafb279820182c");
Exit("新陸" + Tick() / 48);
