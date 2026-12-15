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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "2d4f8ce6211268b54df38c0007471842c608aed3a6de1bf3a2bd590d3b7af7d1", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(54874)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(54874, 54428, "e4291e1ec62601b9");
void Send(int i)
{
    if (d.Ops >= 54874 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; if (line.MsgId == 100 || line.MsgId == 98 || line.MsgId == 97) Report73(); Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
    var x = src.Ops[i - 1];
    var r = d.Replay(x, true); r.Day = r.Tick / 48;
    Check(r.K == x.K && r.Ok, $"action {i} rejected {r.Reason} {VideoTape.FlowSig(s)}"); tw.Write(r);
    if (r.Act != "SailStep" || r.Tick % 48 == 0) Console.WriteLine($"OP {d.Ops} cmd{i} {r.Act}/{r.K} {r.Tick} {r.Gold} {r.FlowSig}");
}
void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id));
void Africa() { Fleet(); foreach (int x in new[] { 11, 12 }) { var f = w.Forces[x]; Console.WriteLine($"AF {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{w.GetPerson(f.LeaderPersonId).TalkMark}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => k == 15 || w.Fleets[k].ForceId is 11 or 12)) { var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75 }) { var t = w.Towns[j]; Console.WriteLine($"AFPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 11, 12 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
void Indian() { foreach (int x in new[] { 13, 14 }) { var f = w.Forces[x]; Console.WriteLine($"IND {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{(f.LeaderPersonId < 236 ? w.GetPerson(f.LeaderPersonId).TalkMark : -1)}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => w.Fleets[k].ForceId is 13 or 14)) { var f = w.Fleets[k]; Console.WriteLine($"MOBIND {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 38, 39, 40, 41, 42, 43, 44, 45, 46, 76, 77, 78, 79 }) { var t = w.Towns[j]; Console.WriteLine($"INPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 13, 14 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(11))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 11)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void RestNorth() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Month(); Check(s.Pending.Kind != PendingKind.YesNo, "pending choice"); Send(41347); Read(); State(); }
void Report73() { var e = w.Fleets[15]; var t = w.Towns[73]; Console.WriteLine($"R73 n{d.Ops} t{Tick()} af{w.Forces[3].SeaAreaInfluence[2]} {Pct(73, 3)}/{Pct(73, 11)} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} {e.CurrentTownId}→{e.ActionTargetTownId} {e.PosX},{e.PosY} m{e.ActionOrderMode} f{e.NavigationFlags}"); }
void Extra() { Console.WriteLine($"POSTURE12: {w.Forces[12].StrategicPosture[0]}/{w.Forces[12].StrategicPosture[1]} friendship12→3={SchemeRules.Friendship(w, 12, 3)} viceP23:{q.Ability.GetPersonStat(23, 7, 6, 0)} med101:{w.Items[101].Flags} P14:{q.Ability.GetPersonStat(14, 1, 5, 0)} #110:{w.Items[110].Flags} E82:{s.PlayedEvents.Contains(82)} E212:{s.PlayedEvents.Contains(212)}"); }
void L34(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(12))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 12)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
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
        if (i == 15 && d.Ops > 56162 && z <= 119) throw new Exception("F11 gate"); if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= 35 && b.PlayerShips.Sum(a => a.Food) >= 35 && b.PlayerShips.Sum(a => a.Durability) >= 175 && w.MobileShips.Take(5).Sum(a => a.Durability) >= 175 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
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
            Month(); Safe(); if (Tick() == 56880 || Tick() == 58462) Report73(); if (Tick() == 53499) { State(); double q1 = Math.Sqrt(Math.Pow(X() - 19424, 2) + Math.Pow(Y() - 4552, 2)); Console.WriteLine($"SIX {Tick()} range{q1}"); if (X() >= 19424 && q1 > 125) throw new Exception("D6 gate"); }
            if (Tick() % 48 == 0) { ProxyLog(); State(); Console.WriteLine($"DAWN {Tick()} T29={Pct(29, 11)} #15 {w.Fleets[15].PosX},{w.Fleets[15].PosY} to{w.Fleets[15].ActionTargetTownId}"); }
            if (s.Pending.Kind == PendingKind.YesNo)
            {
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
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); Check(startdist - dist >= 160 || dist < 160, "slow sailing"); tstart = Tick(); startdist = dist; }
            if (dist <= pt.range || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > 48) throw new Exception("no progress");
            double scale = 29.8 / dist;
            int wx = (int)Math.Round(dx * scale), wy = (int)Math.Round(dy * scale); int target = q.Sailing.Atan256(wx, wy);
            bool slow = pt.slow || Math.Abs(D(target - o.Heading)) > 34;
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
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T72={Pct(72, 3)}/{Pct(72, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(72)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 280 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    Leave(); Go(72, 1154, (18120, 8648, 9, false), (18184, 8808, 8, false), (18472, 8984, 7, false), (18488, 8968, 1, true)); Check(b.CurrentTown == 72, "port"); Zone(); Fill(); Check(w.Towns[72].EconomyDev == 762 && w.Towns[72].MilitaryDev == 358 && SchemeRules.State(w, 3, 11) == 0, "condition"); Cape(0); if (Pct(72, 11) + Pct(72, 3) < 100) Cape(2); Africa();
}
Gate(55090, 54654, "f590fad2713468e0");

{
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T72={Pct(72, 3)}/{Pct(72, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(72)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 280 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    Cape(2); Africa(); if (Pct(29, 11) > 96 && V(72) == 23) { Seq(41679, 41682); Ln(29); Seq(41675, 41678); Zone(); Africa(); }
    if (Pct(29, 11) <= 96) { Leave(); Go(29, 1161, (18504, 9128, 8, false), (18616, 9272, 10, false), (19128, 9592, 12, false), (19816, 9512, 12, false), (20440, 9304, 1, false)); Check(b.CurrentTown == 29, "port"); Africa(); Fill(); Africa(); }
}
Gate(55419, 54948, "5c0532ac69e11137");

{
    Check(w.FlagshipCabinPersonIds[15] == 23 && Pct(29, 11) == 89 && SchemeRules.State(w, 3, 11) == 0, "starting"); Send(41620); Clear(); Send(41621); Clear(); Console.WriteLine($"FEE {s.Pending.Step} max{s.Pending.MaxAmount}"); Check(s.Pending.Step == 1115 && s.Pending.MaxAmount >= 1115 * 11, "fee"); App(new CommercialInvest(1115 * 11)); Month(); Send(41626); State(); Check(Pct(29, 3) == 11, "contract"); RestNorth(); Africa(); Send(41138); Clear(); if (s.Pending.Screen == ScreenId.EventChoiceMenu) { var unsure = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("再考慮")); App(new ChooseMenuItem(unsure.Index)); Clear(); }
    if (s.Pending.Screen == ScreenId.TownSceneView) { Send(41138); Clear(); }
    Check(s.Pending.Screen == ScreenId.GuildMenu, "guild"); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("西魯韋拉")); App(new ChooseMenuItem(enemy.Index)); Clear(); Console.WriteLine($"WAR {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Africa(); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 11)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}");
}
Gate(55445, 55092, "768323b9c6cf9488");

{
    void Log29() { var z = w.Towns[29]; State(); Console.WriteLine($"SAINT {d.Ops} D{Tick() / 48}+{Tick() % 48} T29={Pct(29, 3)}/{Pct(29, 11)} C{z.EconomyDev}/{z.MilitaryDev} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} gates{V(29)} rel{SchemeRules.State(w, 3, 11)} ship15={w.Fleets[15].PosX},{w.Fleets[15].PosY} to{w.Fleets[15].ActionTargetTownId} f{w.Fleets[15].NavigationFlags} m{w.Fleets[15].ActionOrderMode}"); }
    void Pay29(bool mil, int step, int qty) { int before = (int)b.Gold; Check(Pct(29, 3) > 0, "no share"); if (mil) { Send(41627); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } Console.WriteLine($"PAY29 {mil} {s.Pending.Step} max{s.Pending.MaxAmount} ask{qty}"); Check(s.Pending.Step == step && s.Pending.MaxAmount >= step * qty, "step"); App(new CommercialInvest(step * qty)); Month(); if (mil) Send(41632); else { App(new SelectTradeMenu(3)); Clear(); } Log29(); Check(Pct(29, 3) > 0 && b.Gold + step * qty == before, "cost or seat"); }
    Log29(); for (int i = 0; i < 2; i++) { Pay29(false, 1215, 20); Pay29(true, 1014, 20); }
    Check(Tick() / 48 == 1151 && SchemeRules.State(w, 3, 11) == 0, "neutral"); Seq(41679, 41682); for (int n = 0; n < 3; n++) { Ln(29); Log29(); Check(Pct(29, 3) > 0, "lost seat"); }
    Seq(41675, 41678); Africa(); Check(Tick() / 48 == 1154 && SchemeRules.State(w, 3, 11) == 0, "monthly neutral"); RestNorth(); Log29(); Africa();
}
Gate(55526, 55476, "3f51ab7660406e07");

{
    void Log29() { var z = w.Towns[29]; State(); Console.WriteLine($"SAINT {d.Ops} D{Tick() / 48}+{Tick() % 48} T29={Pct(29, 3)}/{Pct(29, 11)} C{z.EconomyDev}/{z.MilitaryDev} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} gates{V(29)} rel{SchemeRules.State(w, 3, 11)} ship15={w.Fleets[15].PosX},{w.Fleets[15].PosY} to{w.Fleets[15].ActionTargetTownId} f{w.Fleets[15].NavigationFlags} m{w.Fleets[15].ActionOrderMode}"); }
    void Pay29(bool mil, int step, int qty) { int before = (int)b.Gold; Check(Pct(29, 3) > 0, "no share"); if (mil) { Send(41627); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } Console.WriteLine($"PAY29 {mil} {s.Pending.Step} max{s.Pending.MaxAmount} ask{qty}"); Check(s.Pending.Step == step && s.Pending.MaxAmount >= step * qty, "step"); App(new CommercialInvest(step * qty)); Month(); if (mil) Send(41632); else { App(new SelectTradeMenu(3)); Clear(); } Log29(); Check(Pct(29, 3) > 0 && b.Gold + step * qty == before, "cost or seat"); }
    void Gift() { Console.WriteLine($"GIFT P226={w.GetPerson(226).TalkMark} #142={w.Items[142].Flags} events{string.Join(',', new[] { 116, 274, 275, 276 }.Select(k => $"{k}={s.PlayedEvents.Contains(k)}"))} members {string.Join(',', new[] { 21, 7, 26, 16 }.Select(k => $"{k}:F{w.GetPerson(k).ForceId} crew={q.Deck.CompanionPool().Contains(k)}"))}"); }
    Gift(); Log29(); Check(SchemeRules.State(w, 3, 11) == 2 && Pct(29, 11) == 89 && Pct(29, 3) == 11, "war"); int k = 0; foreach (int n in new[] { 20, 20, 20, 20, 8 }) { bool mil = k++ >= 2; Pay29(mil, mil ? 1412 : 1636, n); var f = w.Fleets[15]; Check(Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y())) > 300, "approach"); }
    Africa();
}
Gate(55558, 55716, "1e4f8abe1b15f946");

{
    Leave(); Go(73, 1167, (20512, 9656, 8, false), (20664, 9952, 10, false), (20694, 9972, 1, true)); Check(b.CurrentTown == 73, "T73"); Fill(); Africa(); Console.WriteLine($"WIN {V(73)} F11{w.Forces[11].CapitalTownId}");
}
Gate(55761, 55825, "e0a198ebd09dda1f");

{
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T73={Pct(73, 3)}/{Pct(73, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(73)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 261 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    void Eval73() { Zone(); var m = w.Fleets[15]; var z = w.Towns[73]; Console.WriteLine($"S73 {Tick()} F11cap={w.Forces[11].CapitalTownId} #15({m.PosX},{m.PosY}) {m.CurrentTownId}→{m.ActionTargetTownId} m{m.ActionOrderMode} f{m.NavigationFlags} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} book={w.Items[101].Flags}"); }
    Indian(); Eval73(); Seq(41679, 41682); for (int i = 0; i < 3; i++) { Ln(73); Eval73(); }
    Seq(41675, 41678); Cape(0); Eval73(); for (int i = 0; i < 6; i++) { if (Pct(73, 11) == 0 || w.Forces[11].CapitalTownId != 73 || i >= 4 && Pct(73, 3) != 99) break; var m = w.Fleets[15]; if (m.ActionTargetTownId == 73 && Math.Max(Math.Abs(m.PosX - X()), Math.Abs(m.PosY - Y())) < 270) break; int prev = Pct(73, 11); Cape(1); Eval73(); if (Pct(73, 11) > prev) break; }
    Africa();
}
Gate(55840, 56209, "82259783d585dd40");

{
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T73={Pct(73, 3)}/{Pct(73, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(73)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 261 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    void Eval73() { Zone(); var m = w.Fleets[15]; var z = w.Towns[73]; Console.WriteLine($"S73 {Tick()} F11cap={w.Forces[11].CapitalTownId} #15({m.PosX},{m.PosY}) {m.CurrentTownId}→{m.ActionTargetTownId} m{m.ActionOrderMode} f{m.NavigationFlags} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} book={w.Items[101].Flags}"); }
    bool docked = false, away = false; for (int i = 0; i < 11; i++) { Cape(i < 6 ? 1 : 2); Eval73(); var f = w.Fleets[15]; if (f.CurrentTownId == 73 && (f.NavigationFlags & 8) == 0) docked = true; else if (docked && (f.NavigationFlags & 8) != 0) away = true; Console.WriteLine($"AT73 {Tick()} docked={docked} away={away}"); if (!docked && w.Forces[11].CapitalTownId != 73 || Pct(73, 11) >= 5 || Tick() / 48 >= 1177 && Pct(73, 11) > 0 || away && f.ActionTargetTownId == 73) break; }
    Africa(); Indian();
}
Gate(55916, 56737, "950e588c2806752f");

{
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T73={Pct(73, 3)}/{Pct(73, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(73)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 261 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    void Eval73() { Zone(); var m = w.Fleets[15]; var z = w.Towns[73]; Console.WriteLine($"S73 {Tick()} F11cap={w.Forces[11].CapitalTownId} #15({m.PosX},{m.PosY}) {m.CurrentTownId}→{m.ActionTargetTownId} m{m.ActionOrderMode} f{m.NavigationFlags} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} book={w.Items[101].Flags}"); }
    void S33() { Africa(); var e = w.Fleets[15]; Console.WriteLine($"WEST33 {Tick()} {X()},{Y()} {e.CurrentTownId}→{e.ActionTargetTownId} {e.PosX},{e.PosY}"); }
    Leave(); Go(-1, 1197, (20680, 10032, 8, false), (21032, 10856, 10, false)); S33();
}
Gate(56162, 56950, "29502d0f1b247b34");

{
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T73={Pct(73, 3)}/{Pct(73, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(73)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 261 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); Report73(); }
    void Eval73() { Zone(); var m = w.Fleets[15]; var z = w.Towns[73]; Console.WriteLine($"S73 {Tick()} F11cap={w.Forces[11].CapitalTownId} #15({m.PosX},{m.PosY}) {m.CurrentTownId}→{m.ActionTargetTownId} m{m.ActionOrderMode} f{m.NavigationFlags} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} book={w.Items[101].Flags}"); }
    void S33() { Africa(); var e = w.Fleets[15]; Console.WriteLine($"WEST33 {Tick()} {X()},{Y()} {e.CurrentTownId}→{e.ActionTargetTownId} {e.PosX},{e.PosY}"); }
    void Snap() { Console.WriteLine($"GIFTS {string.Join(',', new[] { 126, 70, 75, 138, 167, 184 }.Select(k => $"{k}:f{w.Items[k].Flags}:r{w.Items[k].RegionIndex}"))} events{string.Join(',', new[] { 79, 182, 243, 274, 275, 276 }.Select(k => $"{k}={s.PlayedEvents.Contains(k)}"))} members {string.Join(',', new[] { 7, 10, 21, 22, 29 }.Select(k => $"{k}:F{w.GetPerson(k).ForceId} crew={q.Deck.CompanionPool().Contains(k)}"))} cand{string.Join(',', q.Proxy.CandidateCommanders())} caplist{string.Join(',', q.Deck.CompanionPool().Select(i => $"{i}:{q.Proxy.Leadership(i)}"))}"); }
    void End33() { Go(33, 1197, (21442, 11058, 1, false)); Check(b.CurrentTown == 33, "T33"); Fill(); S33(); Snap(); Check(Pct(33, 11) == 20 && w.Towns[33].EconomyDev == 300 && w.Towns[33].MilitaryDev == 200, "T33 shares"); for (int j = 0; j < 5; j++) { Check(Tick() / 48 < 1197 && w.Fleets[15].ActionTargetTownId != 33, "T33 stop"); Cape(j == 0 ? 0 : 1); Console.WriteLine($"T33CON {d.Ops} t{Tick()} {Pct(33, 3)}/{Pct(33, 11)}"); } S33(); Indian(); }
    App(new ToggleAnchor(true)); for (int j = 0; j < 48 && Y() - w.Fleets[15].PosY <= 160; j++) { Safe(); Send(41615); Month(); Safe(); Check(s.Pending.Screen == ScreenId.OceanSceneView, "no ocean"); }
    Report73(); Check(Y() - w.Fleets[15].PosY > 160, "#15"); App(new ToggleAnchor(false)); End33(); Extra();
}
Gate(56347, 57310, "72594815ed126cb2");

{
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T73={Pct(73, 3)}/{Pct(73, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(73)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step == (way == 1 ? 150 : 100) && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    void Eval73() { Zone(); var m = w.Fleets[15]; var z = w.Towns[73]; Console.WriteLine($"S73 {Tick()} F11cap={w.Forces[11].CapitalTownId} #15({m.PosX},{m.PosY}) {m.CurrentTownId}→{m.ActionTargetTownId} m{m.ActionOrderMode} f{m.NavigationFlags} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} book={w.Items[101].Flags}"); }
    void S33() { Africa(); var e = w.Fleets[15]; Console.WriteLine($"WEST33 {Tick()} {X()},{Y()} {e.CurrentTownId}→{e.ActionTargetTownId} {e.PosX},{e.PosY}"); }
    int j = 0; foreach (int way in new[] { 1, 2, 1, 1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 }) { int budget = (int)b.Gold - (way == 1 ? 3000 : 2000); Cape(way); Report73(); var z = w.Towns[33]; Console.WriteLine($"INV33 {++j} {way} t{Tick()} costok={b.Gold == budget} gold{b.Gold} af{w.Forces[3].SeaAreaInfluence[2]} C{z.EconomyDev} M{z.MilitaryDev} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum}"); Check((b.Gold == budget || Tick() == 58366 && b.Gold == budget + 50313 + 1553) && Pct(33, 3) == 100 && Tick() / 48 <= 1215, "T33 quote or share"); }
    S33(); Extra();
}
Gate(56492, 58366, "71a68954a9a9b778");

{
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T73={Pct(73, 3)}/{Pct(73, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(73)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 261 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    void Eval73() { Zone(); var m = w.Fleets[15]; var z = w.Towns[73]; Console.WriteLine($"S73 {Tick()} F11cap={w.Forces[11].CapitalTownId} #15({m.PosX},{m.PosY}) {m.CurrentTownId}→{m.ActionTargetTownId} m{m.ActionOrderMode} f{m.NavigationFlags} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} book={w.Items[101].Flags}"); }
    void S33() { Africa(); var e = w.Fleets[15]; Console.WriteLine($"WEST33 {Tick()} {X()},{Y()} {e.CurrentTownId}→{e.ActionTargetTownId} {e.PosX},{e.PosY}"); }
    Africa(); Leave(); Go(29, 1230, (20888, 10776, 14, false), (20440, 9320, 20, false), (20440, 9304, 1, false)); Check(b.CurrentTown == 29, "T29"); Africa(); Fill(); Check(Pct(29, 3) == 99 && Pct(29, 11) == 0, "share"); Seq(41627, 41629); int cost = s.Pending.Step; Check(cost == 1858, "price"); App(new CommercialInvest(cost)); Month(); Send(41632); Africa(); Report73();
}
Gate(56974, 58852, "4da319926720edb5");

{
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T73={Pct(73, 3)}/{Pct(73, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(73)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step == 291 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    void Eval73() { Zone(); var m = w.Fleets[15]; var z = w.Towns[73]; Console.WriteLine($"S73 {Tick()} F11cap={w.Forces[11].CapitalTownId} #15({m.PosX},{m.PosY}) {m.CurrentTownId}→{m.ActionTargetTownId} m{m.ActionOrderMode} f{m.NavigationFlags} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} book={w.Items[101].Flags}"); }
    void S33() { Africa(); var e = w.Fleets[15]; Console.WriteLine($"WEST33 {Tick()} {X()},{Y()} {e.CurrentTownId}→{e.ActionTargetTownId} {e.PosX},{e.PosY}"); }
    void Build73() { Check(b.CurrentTown == 73, "T73"); Fill(); Africa(); for (int j = 0; j < 9 && Tick() / 48 < 1238; j++) { Cape(2); Report73(); Check(Pct(73, 3) == 100 && w.Fleets[15].CurrentTownId == 33, "T73 risk"); } Africa(); }
    Check(b.CurrentTown == 29 && (w.Items[101].Flags & 4) != 0, "stock"); App(new EnterFacility(5)); Clear(); if (s.Pending.Screen == ScreenId.TownSceneView) { App(new EnterFacility(5)); Clear(); }
    Check(s.Pending.Screen == ScreenId.GuildMenu, "guild"); App(new SelectGuildMenu(1)); Clear(); App(new SelectItemSlot(101)); Clear(); Console.WriteLine($"SALE #101 {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1274, "quote"); Send(41618); Clear(); State(); if (s.Pending.Screen == ScreenId.ItemSelectView) { App(new CancelItemSelect()); Clear(); }
    App(new SelectGuildMenu(5)); Clear(); State(); Check((w.Items[101].Flags & 4) == 0, "sale"); Leave(); Go(73, 1238, (20440, 9320, 5, true), (20692, 9971, 1, false)); Build73();
}
Gate(57186, 59386, "f5acde51cc095dd3");

{
    void Trade34() { Africa(); foreach (int k in new[] { 3, 12 }) Console.WriteLine($"STANCE {k}: {w.Forces[k].StrategicPosture[0]}/{w.Forces[k].StrategicPosture[1]} friend12→3={SchemeRules.Friendship(w, 12, 3)} gate{V(b.CurrentTown)} P3={q.Ability.GetPersonStat(3, 8, 19, 0)}"); Console.WriteLine($"EV {string.Join(',', s.PlayedEvents)}"); }
    Trade34(); Seq(41679, 41682); L34(34); L34(34); Seq(41675, 41678); Trade34(); Leave(); Go(29, 1250, (20440, 9320, 15, false), (20440, 9304, 1, false)); Check(b.CurrentTown == 29, "T29"); Fill(); Trade34();
}
Gate(57447, 59686, "403af64448fe8bef");

{
    void Trade34() { Africa(); foreach (int k in new[] { 3, 12 }) Console.WriteLine($"STANCE {k}: {w.Forces[k].StrategicPosture[0]}/{w.Forces[k].StrategicPosture[1]} friend12→3={SchemeRules.Friendship(w, 12, 3)} gate{V(b.CurrentTown)} P3={q.Ability.GetPersonStat(3, 8, 19, 0)}"); Console.WriteLine($"EV {string.Join(',', s.PlayedEvents)}"); }
    void Story29() { Console.WriteLine($"CHAIN n{d.Ops} t{Tick()} g{b.Gold} F3{w.Forces[3].TreasuryGold} AF{w.Forces[3].SeaAreaInfluence[2]} load93/90/91={Load(93)}/{Load(90)}/{Load(91)} mask={w.Towns[29].FacilityBitmask:X} #165f{w.Items[165].Flags} #176f{w.Items[176].Flags} {string.Join(',', new[] { 290, 291, 292, 293, 288, 99 }.Select(k => $"{k}={s.PlayedEvents.Contains(k)}"))} {VideoTape.FlowSig(s)}"); }
    void Guild29() { Trade34(); Story29(); Check(w.Forces[3].SeaAreaInfluence[2] >= 1000, "AF gate"); for (int j = 290; j <= 293; j++) { if (s.PlayedEvents.Contains(j)) continue; Check(s.Pending.Screen == ScreenId.TownSceneView, "town"); App(new EnterFacility(5)); Month(); Story29(); Check(s.PlayedEvents.Contains(j), "story gate"); } Check(s.Pending.Screen == ScreenId.TownSceneView, "ruins"); App(new EnterFacility(11)); Month(); Story29(); Trade34(); }
    Trade34(); Check(Pct(34, 12) > 93, "T34 open"); Seq(41679, 41682); L34(34); if (Pct(34, 12) > 93) L34(34); Seq(41675, 41678); while (Tick() / 48 < 1246) RestNorth(); Guild29();
}
Gate(57529, 59830, "e75884e66868a0b6");

{
    void Trade34() { Africa(); foreach (int k in new[] { 3, 12 }) Console.WriteLine($"STANCE {k}: {w.Forces[k].StrategicPosture[0]}/{w.Forces[k].StrategicPosture[1]} friend12→3={SchemeRules.Friendship(w, 12, 3)} gate{V(b.CurrentTown)} P3={q.Ability.GetPersonStat(3, 8, 19, 0)}"); Console.WriteLine($"EV {string.Join(',', s.PlayedEvents)}"); }
    void Story29() { Console.WriteLine($"CHAIN n{d.Ops} t{Tick()} g{b.Gold} F3{w.Forces[3].TreasuryGold} AF{w.Forces[3].SeaAreaInfluence[2]} load93/90/91={Load(93)}/{Load(90)}/{Load(91)} mask={w.Towns[29].FacilityBitmask:X} #165f{w.Items[165].Flags} #176f{w.Items[176].Flags} {string.Join(',', new[] { 290, 291, 292, 293, 288, 99 }.Select(k => $"{k}={s.PlayedEvents.Contains(k)}"))} {VideoTape.FlowSig(s)}"); }
    void ReadOffer() { for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(29, k, true); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(29, k); Console.WriteLine($"OFF29 slot{k} commodity{id} grade{grade} price{q.Prices.GetBuyPrice(29, id, grade)} cap{q.Cart.GetBuyQuota(29, k)} stock{w.Towns[29].SpecialtySlots[k].Stock} calc35={q.Prices.GetSellPrice(35, id, grade)} calc34={q.Prices.GetSellPrice(34, id, grade)}"); } }
    Story29(); Console.WriteLine($"CHOOSE {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var drop = s.Pending.MenuOptions!.Single(z => z.Enabled && z.Text.Contains("消滅")); Check(drop.Index == 0, "choice"); App(new ChooseMenuItem(drop.Index)); Month(); Story29(); Trade34(); ReadOffer();
}
Gate(57569, 59830, "256f45a6fe066164");
Exit("新陸" + Tick() / 48);
