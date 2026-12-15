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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "449f8622842cce77fe21aed5ea4200dd6de65f2b7a594651e39ce1e2dc3eec21", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(64095)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(64095, 67970, "1b898de5fd793c6e");
int stage = 0; void Send(int i)
{
    if (d.Ops >= 64095 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; if (line.MsgId == 100 || line.MsgId == 98 || line.MsgId == 97) Report73(); Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
    var x = src.Ops[i - 1];
    var r = d.Replay(x, true); r.Day = r.Tick / 48;
    Check(r.K == x.K && r.Ok, $"action {i} rejected {r.Reason} {VideoTape.FlowSig(s)}"); tw.Write(r);
    if (r.Act != "SailStep" || r.Tick % 48 == 0) Console.WriteLine($"OP {d.Ops} cmd{i} {r.Act}/{r.K} {r.Tick} {r.Gold} {r.FlowSig}");
}
void Report73() { var e = w.Fleets[15]; var t = w.Towns[73]; Console.WriteLine($"R73 n{d.Ops} t{Tick()} af{w.Forces[3].SeaAreaInfluence[2]} {Pct(73, 3)}/{Pct(73, 11)} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} {e.CurrentTownId}→{e.ActionTargetTownId} {e.PosX},{e.PosY} m{e.ActionOrderMode} f{e.NavigationFlags}"); }
void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id)); void Africa() { Fleet(); foreach (int x in new[] { 11, 12 }) { var f = w.Forces[x]; Console.WriteLine($"AF {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{w.GetPerson(f.LeaderPersonId).TalkMark}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => k == 15 || w.Fleets[k].ForceId is 11 or 12)) { var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75 }) { var t = w.Towns[j]; Console.WriteLine($"AFPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 11, 12 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
void L34(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(12))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 12)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void RestNorth() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Month(); Check(s.Pending.Kind != PendingKind.YesNo, "pending choice"); Send(41347); Read(); State(); }
void Trade34() { Africa(); foreach (int k in new[] { 3, 12 }) Console.WriteLine($"STANCE {k}: {w.Forces[k].StrategicPosture[0]}/{w.Forces[k].StrategicPosture[1]} friend12→3={SchemeRules.Friendship(w, 12, 3)} gate{V(b.CurrentTown)} P3={q.Ability.GetPersonStat(3, 8, 19, 0)}"); Console.WriteLine($"EV {string.Join(',', s.PlayedEvents)}"); }
void Focus() { Trade34(); Console.WriteLine($"El3={q.Ability.GetPersonStat(3, 7, 6, 0)} El23={q.Ability.GetPersonStat(23, 7, 6, 0)} f3={w.Forces[3].SeaAreaInfluence.Sum(a => (int)a)} f12={w.Forces[12].SeaAreaInfluence.Sum(a => (int)a)} menu{string.Join(',', q.Schemes.LetterMenu(b.CurrentTown))} target3={string.Join(',', q.Schemes.LetterTargets(3, b.CurrentTown))}"); }
void Indian() { foreach (int x in new[] { 13, 14, 15, 16, 17 }) { var f = w.Forces[x]; Console.WriteLine($"IND {x} g{f.TreasuryGold} cap{f.CapitalTownId} friend{SchemeRules.Friendship(w, x, 3)} stance{f.StrategicPosture[0]}/{f.StrategicPosture[1]} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{(f.LeaderPersonId < 236 ? w.GetPerson(f.LeaderPersonId).TalkMark : -1)}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => w.Fleets[k].ForceId is >= 13 and <= 17)) { var f = w.Fleets[k]; Console.WriteLine($"MOBIND {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in Enumerable.Range(38, 23).Concat(Enumerable.Range(76, 10)).Append(93)) { var t = w.Towns[j]; Console.WriteLine($"INPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 13, 14, 15, 16, 17 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); Console.WriteLine($"MACRO {Tick()} {X()},{Y()} acc3={q.Ability.CalcAccountingCap(3)} i168={w.Items[168].Flags} i178={w.Items[178].Flags} i186={w.Items[186].Flags}"); }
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
void Safe()
{
    Check(!q.Sailing.IsAutoSailing, "automatic");
    for (int i = 0; i < w.Fleets.Length; i++)
    {
        var f = w.Fleets[i]; if (i == w.PlayerFleetId || (f.NavigationFlags & 1) != 0 || f.ShipInstanceIds[0] >= w.Ships.Length) continue;
        int z = Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y()));
        if (i == 15 && z <= 160) throw new Exception("F11 gate"); if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    var hp = w.MobileShips.Take(5).Select(k => k.Durability).ToArray(); if (Tick() % 48 == 0 || Tick() == 60864) Console.WriteLine($"Storm {Tick()} p{w.PlayerFleetStatus} {string.Join(',', hp)}"); Check(b.PlayerShips.Sum(a => a.Water) >= 35 && b.PlayerShips.Sum(a => a.Food) >= 35 && hp[0] >= 40 && hp.Skip(1).All(h => h >= 20) && b.PlayerShips.Sum(x => x.SailorCount) >= 54 && hp.Sum(a => (int)a) >= 175 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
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
            Month(); Safe(); Check(SchemeRules.State(w, 3, 13) != 2, "F13 war"); if (port == 76) Check(Pct(76, 13) < 100, "T76 full"); if (Tick() == 69120 || Tick() == 69121) { foreach (int k in new[] { 16, 27 }) { var a = w.Fleets[k]; Console.WriteLine($"D1440 {k} {a.PosX},{a.PosY} m{a.ActionOrderMode}→{a.ActionTargetTownId} T37:{Pct(37, 12)} g{b.Gold}"); } }
            if (Tick() == 69120) Check(Math.Sqrt(Math.Pow(X() - 23922, 2) + Math.Pow(Y() - 12738, 2)) < 1389, "D1440 slow"); if (port == 34 && Math.Max(Math.Abs(w.TownStatics[34].MapX - X()), Math.Abs(w.TownStatics[34].MapY - Y())) < 171) Check(Pct(34, 12) < 100, "T34 closed"); if (Tick() == 64224 || Tick() == 64223) { var t36 = w.Towns[36]; Console.WriteLine($"D1338 {Tick()} g{b.Gold} AF{w.Forces[3].SeaAreaInfluence[2]} T36={Pct(36, 3)}/{Pct(36, 12)} C{t36.EconomyDev} M{t36.MilitaryDev} F16 {w.Fleets[16].ActionOrderMode}→{w.Fleets[16].ActionTargetTownId} F27 {w.Fleets[27].ActionOrderMode}→{w.Fleets[27].ActionTargetTownId}"); }
            if (Tick() % 48 == 0) Console.WriteLine($"T34NOW {Tick()} F12 {Pct(34, 12)} F11T29 {Pct(29, 11)} P15 {w.Fleets[15].PosX},{w.Fleets[15].PosY} p16 {w.Fleets[16].PosX},{w.Fleets[16].PosY} p27 {w.Fleets[27].PosX},{w.Fleets[27].PosY}"); if (Tick() == 53499) { State(); double q1 = Math.Sqrt(Math.Pow(X() - 19424, 2) + Math.Pow(Y() - 4552, 2)); Console.WriteLine($"SIX {Tick()} range{q1}"); if (X() >= 19424 && q1 > 125) throw new Exception("D6 gate"); }
            if (Tick() % 48 == 0) { ProxyLog(); State(); Console.WriteLine($"DAWN {Tick()} T29={Pct(29, 11)} #15 {w.Fleets[15].PosX},{w.Fleets[15].PosY} to{w.Fleets[15].ActionTargetTownId}"); }
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                if (s.Pending.MsgId == 72 && Math.Abs(w.TownStatics[74].MapX - X()) < 60 && Math.Abs(w.TownStatics[74].MapY - Y()) < 60) { Send(5953); Clear(); continue; }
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
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea"); if (port == -1 && stage >= 325 && (w.Items[150].Flags & 3) == 1 && Math.Sqrt(Math.Pow(X() - w.Items[150].PosX, 2) + Math.Pow(Y() - w.Items[150].PosY, 2)) <= q.SeaSearch.Radius() - 1) return; if (port == -1 && (w.Items[50].Flags & 3) == 1 && Math.Sqrt(Math.Pow(X() - w.Items[50].PosX, 2) + Math.Pow(Y() - w.Items[50].PosY, 2)) <= q.SeaSearch.Radius() - 1) return;
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); if ((stage == 319 && Tick() == 68893) || (stage == 320 && Tick() == 69226)) return; Check(startdist - dist >= 160 || dist < 160, "slow sailing"); tstart = Tick(); startdist = dist; }
            if (dist <= pt.range || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > 48) throw new Exception("no progress");
            double scale = 29.8 / dist;
            int wx = (int)Math.Round(dx * scale), wy = (int)Math.Round(dy * scale); int target = q.Sailing.Atan256(wx, wy);
            bool slow = w.PlayerFleetStatus is 2 or 3 || pt.slow || Math.Abs(D(target - o.Heading)) > 34;
            if (q.Sailing.IsHalfSail != slow) App(new ToggleHalfSail(slow));
            if (Math.Abs(D(target - (o.Rudder ?? o.Heading))) >= 2) App(new SteerWheel(wx, wy));
            int best = nav.BestSailAngle(Math.Abs(D(target - o.Heading)) > 16 ? target : o.Heading, X(), Y());
            int turn = D(best - w.PlayerFleetSailAngle); int delta = slow || Math.Abs(turn) <= 2 ? 0 : Math.Sign(turn) * 4;
            if (held != delta) { App(new HoldControls(null, delta)); held = delta; }
            if (Tick() % 12 == 0 || dist < 15) Console.WriteLine($"POS {d.Ops} {Tick()} {X()} {Y()} {pt.x} {pt.y} h{o.Heading} des{target} sa{o.SailAngle} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}");
            Send(41615);
        }
        if (stage == 325 && Tick() == 70896) return; Check(Tick() / 48 <= day, "time");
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
    stage = 319;
    Leave(); Go(-1, 1435, (25264, 9912, 9, false), (25176, 11448, 10, false), (25168, 11700, 4, true)); Find(50); Africa(); Go(34, 1435, (25056, 11748, 6, true), (24952, 11752, 8, false), (23922, 12738, 1, true));
}
Gate(65121, 68893, "ec2b5744dffe7cb0");

{
    stage = 320;
    Indian(); Africa(); Go(34, 1451, (24784, 11776, 11, false), (24728, 12792, 14, false), (23922, 12738, 1, true));
}
Gate(65487, 69226, "34b542197180e6d2");

{
    stage = 321;
    Go(34, 1447, (24000, 12432, 14, false), (23968, 12784, 9, false), (23922, 12738, 1, false)); Check(b.CurrentTown == 34, "T34"); Focus(); void Sell34(int id) { Check((w.Items[id].Flags & 4) != 0, "stock"); App(new EnterFacility(5)); Clear(); if (s.Pending.Screen == ScreenId.TownSceneView) { App(new EnterFacility(5)); Clear(); } Check(s.Pending.Screen == ScreenId.GuildMenu, "guild"); App(new SelectGuildMenu(1)); Clear(); App(new SelectItemSlot(id)); Clear(); Console.WriteLine($"SALE #{id} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1274, "quote"); Send(41618); Clear(); State(); if (s.Pending.Screen == ScreenId.ItemSelectView) { App(new CancelItemSelect()); Clear(); } App(new SelectGuildMenu(5)); Clear(); State(); Check((w.Items[id].Flags & 4) == 0, "sale"); }
    Sell34(71); Sell34(50); Focus(); if (V(34) < q.Ability.GetPersonStat(3, 8, 19, 0)) { Seq(41679, 41682); for (int i = 0; i < 2 && V(34) < q.Schemes.Scheming(); i++) L34(34); Seq(41675, 41678); Focus(); }
    Check(Pct(34, 12) < 100 && SchemeRules.State(w, 3, 12) == 2, "T34 shares"); Send(41620); Send(41621); Clear(); int fee = s.Pending.Step; Console.WriteLine($"T34 PRICE {fee}"); Check(fee > 0 && fee <= 2000 && s.Pending.MaxAmount >= fee * 18, "T34 price"); App(new CommercialInvest(fee * 18)); Month(); Send(41626); Focus();

}
Gate(65820, 69617, "57326e26547ad2ed");

{
    stage = 322;
    void Verify34() { Focus(); var enemy = w.Fleets[27]; Console.WriteLine($"BOSS34 D{Tick() / 48} n{d.Ops} cap={w.Forces[12].CapitalTownId} ev49={s.PlayedEvents.Contains(49)} ev119={s.PlayedEvents.Contains(119)} items183={w.Items[183].Flags} 157={w.Items[157].Flags} 150={w.Items[150].Flags}"); Check(w.Forces[12].CapitalTownId != 98 && enemy.ActionOrderMode != 2, "F12 cap or m2"); }
    void Buy34(int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 12) == 2 && Pct(34, 3) + qty <= 98, "order"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); int step = s.Pending.Step; Console.WriteLine($"PRICE34 {Tick()} {step} x{qty}"); Check(step == 1687 && qty * step <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * qty)); Month(); App(new SelectTradeMenu(3)); Clear(); Verify34(); }
    void Deal34() { Check(Load(95) == 12, "cargo"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); for (int i = 0; i <= 4; i++) { if (s.Screen.Trading!.SelectedShipSlot != i) App(new SelectShip(i)); App(new SellAll()); } Console.WriteLine($"TOTAL34 {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome > 19596, "price"); App(new ConfirmTrade()); Month(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) { Send(41618); Month(); } Check(Load(95) == 0, "inventory"); App(new SelectTradeMenu(3)); Clear(); Verify34(); }
    for (int i = 0; i < 4; i++) Buy34(20); if (Pct(34, 12) > 2 && Pct(34, 3) < 98) Buy34(98 - Pct(34, 3)); Deal34(); Fill(); RestNorth(); Focus();
}
Gate(65873, 69905, "866640ede93cd3f6");

{
    stage = 323;
    void Verify34() { Focus(); var enemy = w.Fleets[27]; Console.WriteLine($"BOSS34 D{Tick() / 48} n{d.Ops} cap={w.Forces[12].CapitalTownId} ev49={s.PlayedEvents.Contains(49)} ev119={s.PlayedEvents.Contains(119)} items183={w.Items[183].Flags} 157={w.Items[157].Flags} 150={w.Items[150].Flags}"); }
    void Prices84() { int[] towns = { 34, 76, 84, 93 }; foreach (int town in towns) { var u = w.Towns[town]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(town, k, true); Console.WriteLine($"GOOD town{town} k{k} open{id} base{w.TownStatics[town].SpecialtySlots[k].CommodityId}"); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(town, k); Console.WriteLine($"PRICE {town} slot{k} commodity{id} grade{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(town, id, grade)} quota{q.Cart.GetBuyQuota(town, k)} sale={string.Join(',', towns.Select(dst => $"{dst}:{q.Prices.GetSellPrice(dst, id, grade)}"))}"); } } }
    RestNorth(); Verify34(); Check(V(34) == 22, "gate"); Seq(41679, 41682); L34(34); Seq(41675, 41678); Verify34(); while (Tick() / 48 < 1461 && w.Forces[12].CapitalTownId != 98 && Pct(74, 12) == 0) { RestNorth(); Verify34(); }
}
Gate(65929, 70145, "19e75df769d38e70");

{
    stage = 324;
    void Verify34() { Focus(); var enemy = w.Fleets[27]; Console.WriteLine($"BOSS34 D{Tick() / 48} n{d.Ops} cap={w.Forces[12].CapitalTownId} ev49={s.PlayedEvents.Contains(49)} ev119={s.PlayedEvents.Contains(119)} items183={w.Items[183].Flags} 157={w.Items[157].Flags} 150={w.Items[150].Flags}"); }
    void Prices84() { int[] towns = { 34, 76, 84, 93 }; foreach (int town in towns) { var u = w.Towns[town]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(town, k, true); Console.WriteLine($"GOOD town{town} k{k} open{id} base{w.TownStatics[town].SpecialtySlots[k].CommodityId}"); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(town, k); Console.WriteLine($"PRICE {town} slot{k} commodity{id} grade{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(town, id, grade)} quota{q.Cart.GetBuyQuota(town, k)} sale={string.Join(',', towns.Select(dst => $"{dst}:{q.Prices.GetSellPrice(dst, id, grade)}"))}"); } } }
    Clear(); Verify34(); Check(s.Pending.Screen == ScreenId.TownSceneView, "E49"); App(new EnterFacility(3)); Clear(); State(); if (s.Pending.Screen == ScreenId.PierMenu) App(new SelectPierMenu(3)); Clear(); Verify34(); Console.WriteLine("MAP168 " + JsonSerializer.Serialize(w.Items[168], new JsonSerializerOptions { IncludeFields = true })); Prices84();

}
Gate(65973, 70145, "952d6578793cb462");

{
    stage = 325;
    void Market31(int cid, int qty) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"SHOP {string.Join('|', tr.Offers)}"); var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Price == 829 && r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } Check(left == 0 && s.Screen.Trading!.TotalExpense == qty * r.Price, "amount"); App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == cid)) == qty, "inventory"); State(); }
    void Marks47() { Console.WriteLine($"PEOPLE {string.Join(',', q.Deck.CompanionPool())} caps {string.Join(',', b.PlayerShips.Select(z => z.CaptainPersonId))} P4={w.Items[4].Flags}"); foreach (int n in new[] { 47, 84, 93, 55, 76 }) { Console.WriteLine($"FAC {n} mask{w.Towns[n].FacilityBitmask} share3 {Pct(n, 3)}"); for (int k = 0; k < 5; k++) Console.WriteLine($"GOOD {n} k{k} id{w.TownStatics[n].SpecialtySlots[k].CommodityId} open{q.Specialty.GetSpecialtyCommodity(n, k, true)} {JsonSerializer.Serialize(w.Towns[n].SpecialtySlots[k], new JsonSerializerOptions { IncludeFields = true })}"); } Console.WriteLine($"PROOF {Tick()} {string.Join(' ', new[] { 148, 149, 150, 154, 157, 183 }.Select(k => $"{k}:{w.Items[k].Flags}"))}"); }
    Marks47(); if (Pct(76, 3) > 0) Market31(31, 12); Leave(); Go(-1, 1476, (23928, 12768, 6, true), (24304, 12344, 11, false), (24592, 11688, 8, false), (24544, 11400, 9, false), (24544, 11040, 9, false), (24488, 11040, 8, false), (24394, 10872, 3, true));
}
Gate(66772, 70896, "055beffeac19b208");

{
    stage = 326;
    void Marks47() { Console.WriteLine($"PEOPLE {string.Join(',', q.Deck.CompanionPool())} caps {string.Join(',', b.PlayerShips.Select(z => z.CaptainPersonId))} P4={w.Items[4].Flags}"); foreach (int n in new[] { 47, 84, 93, 55, 76 }) { Console.WriteLine($"FAC {n} mask{w.Towns[n].FacilityBitmask} share3 {Pct(n, 3)}"); for (int k = 0; k < 5; k++) Console.WriteLine($"GOOD {n} k{k} id{w.TownStatics[n].SpecialtySlots[k].CommodityId} open{q.Specialty.GetSpecialtyCommodity(n, k, true)} {JsonSerializer.Serialize(w.Towns[n].SpecialtySlots[k], new JsonSerializerOptions { IncludeFields = true })}"); } Console.WriteLine($"PROOF {Tick()} {string.Join(' ', new[] { 148, 149, 150, 154, 157, 183 }.Select(k => $"{k}:{w.Items[k].Flags}"))}"); }
    Go(-1, 1482, (24386, 10944, 6, false), (24394, 10872, 2, true)); Find(150); Focus(); Marks47();

}
Gate(66917, 71025, "6f2961cc3dc726c4");
Exit("新陸" + Tick() / 48);
