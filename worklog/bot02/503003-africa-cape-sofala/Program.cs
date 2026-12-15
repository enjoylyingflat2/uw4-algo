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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "7176782eaa8462c3eddcd5cf4cfbd8ad8a034fdcb687e2ae56785933cf1dc137", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(57569)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(57569, 59830, "256f45a6fe066164");
int stage = 0; void Send(int i)
{
    if (d.Ops >= 57569 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; if (line.MsgId == 100 || line.MsgId == 98 || line.MsgId == 97) Report73(); Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
void Offers() { int[] towns = { 34, 75, 37, 76, 42, 43, 38 }; foreach (int town in towns) { var u = w.Towns[town]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(town, k, true); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(town, k); Console.WriteLine($"PRICE {town} slot{k} commodity{id} grade{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(town, id, grade)} quota{q.Cart.GetBuyQuota(town, k)} sale={string.Join(',', towns.Select(dst => $"{dst}:{q.Prices.GetSellPrice(dst, id, grade)}"))}"); } } }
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
    var hp = w.MobileShips.Take(5).Select(k => k.Durability).ToArray(); if (Tick() % 48 == 0 || Tick() == 60864) Console.WriteLine($"Storm {Tick()} p{w.PlayerFleetStatus} {string.Join(',', hp)}"); Check(b.PlayerShips.Sum(a => a.Water) >= 35 && b.PlayerShips.Sum(a => a.Food) >= 35 && hp[0] >= 40 && hp.Skip(1).All(h => h >= 20) && b.PlayerShips.Sum(x => x.SailorCount) >= 54 && hp.Sum(a => (int)a) >= 150 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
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
            Month(); if (stage >= 306) Check(SchemeRules.State(w, 3, 12) == 0, "neutral"); if (stage == 296 && Tick() == 60864) return; Safe(); if (Tick() % 48 == 0) Console.WriteLine($"T34NOW {Tick()} F12 {Pct(34, 12)} F11T29 {Pct(29, 11)} P15 {w.Fleets[15].PosX},{w.Fleets[15].PosY} p16 {w.Fleets[16].PosX},{w.Fleets[16].PosY} p27 {w.Fleets[27].PosX},{w.Fleets[27].PosY}"); if (Tick() == 53499) { State(); double q1 = Math.Sqrt(Math.Pow(X() - 19424, 2) + Math.Pow(Y() - 4552, 2)); Console.WriteLine($"SIX {Tick()} range{q1}"); if (X() >= 19424 && q1 > 125) throw new Exception("D6 gate"); }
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
            bool slow = stage >= 298 && w.PlayerFleetStatus is 2 or 3 || pt.slow || Math.Abs(D(target - o.Heading)) > 34;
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
    stage = 295;
    void Market(int cid, int qty) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"SHOP {string.Join('|', tr.Offers)}"); var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Price == 383 && r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } Check(left == 0 && s.Screen.Trading!.TotalExpense == qty * r.Price, "amount"); App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == cid)) == qty, "inventory"); State(); }
    Market(48, 12); Trade34(); Check(Load(48) == 12, "cargo");
}
Gate(57592, 59878, "200183b2ca6c331c");

{
    stage = 296;
    App(new EnterFacility(3)); Clear(); if (s.Pending.MsgId == 54) { Send(41618); Clear(); }
    App(new SelectPierMenu(1)); Clear(); App(new SelectDockMenu(0)); Clear(); App(new OpenDockCrewAlloc()); Clear(); for (int k = 0; k < 5; k++) App(new AdjustCrewAlloc(k, k == 0 ? 30 : 10)); App(new ConfirmCrewAlloc()); Clear(); State(); if (s.Pending.MsgId is >= 77 and <= 82) { Send(41618); Clear(); }
    App(new ConfirmDockShipSwap()); Clear(); Fleet(); App(new SelectDockMenu(6)); Clear(); App(new SelectPierMenu(3)); Clear(); Check(w.FlagshipCabinPersonIds[3] == 3 && w.FlagshipCabinPersonIds[8] == 15 && Load(48) == 12 && b.PlayerShips.Sum(z => z.SailorCount) == 70, "crew"); Trade34(); Leave(); Go(35, 1288, (20456, 9432, 8, false), (20472, 10344, 12, false), (21640, 13336, 15, false), (21912, 13752, 10, false), (22072, 13864, 10, false), (22086, 13840, 1, true));
}
Gate(58886, 60864, "3004f5f32b781f0e");

{
    stage = 298;
    void Cash35() { Trade34(); Check(Pct(35, 12) <= 80 && Pct(34, 12) < 100 && new[] { 16, 27 }.All(id => w.Fleets[id].ActionTargetTownId != 35), "harbour"); Send(41620); Send(41621); Clear(); int step = s.Pending.Step; Check(step == 351, "contract"); App(new CommercialInvest(step * 20)); Month(); Send(41626); Trade34(); Check(Pct(35, 3) == 20 && Load(48) == 12, "contract2"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); App(new SellAll()); Clear(); Console.WriteLine($"INCOME35 {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome >= 4596, "cotton"); App(new ConfirmTrade()); Month(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) { Send(41618); Month(); } Console.WriteLine($"OFFER35 {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(Load(48) == 8, "offer"); }
    Safe(); Go(35, 1288, (21912, 13752, 10, false), (22072, 13864, 10, false), (22092, 13833, 1, true)); Check(b.CurrentTown == 35, "T35"); Fill(); Cash35();
}
Gate(59343, 61314, "c15f916de823f4b6");

{
    stage = 299;
    Check(Load(48) == 8, "cotton"); App(new SelectTradeMenu(0)); Clear(); for (int i = 1; i <= 4; i++) { App(new SelectShip(i)); App(new SellAll()); }
    Console.WriteLine($"REST35 {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome > 3064, "price"); App(new ConfirmTrade()); Month(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) { Send(41618); Month(); }
    Check(Load(48) == 0, "stock"); App(new SelectTradeMenu(3)); Clear(); Focus(); foreach (int n in new[] { 20, 20, 20, 19 }) { Check(new[] { 16, 27 }.All(i => w.Fleets[i].ActionTargetTownId != 35) && Pct(34, 12) < 100, "route"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); Check(s.Pending.Step == 303 && s.Pending.MaxAmount >= n * 303, "T35 price"); App(new CommercialInvest(n * 303)); Month(); App(new SelectTradeMenu(3)); Clear(); Console.WriteLine($"S35 {Tick()} {Pct(35, 3)}/{Pct(35, 12)} T34{Pct(34, 12)} g{b.Gold}"); }
    Focus(); Check(Pct(35, 3) == 99 && Pct(34, 12) < 100, "T35");
}
Gate(59386, 61554, "bcdd72d41aee2a3a");

{
    stage = 300;
    Check(Load(48) == 0 && b.PlayerShips.All(z => z.SailorCount >= q.Ships.RequiredCrew(z)), "safety"); Leave(); Go(34, 1304, (22104, 13848, 7, true), (22200, 13896, 9, false), (23048, 13784, 13, false), (23768, 13064, 12, false), (23896, 12760, 8, false), (23896, 12744, 1, true)); Check(b.CurrentTown == 34, "T34"); Fill(); Focus();
}
Gate(59713, 61816, "f4f3ece6b8cb75ee");

{
    stage = 301;
    Seq(41679, 41682); L34(35); if (V(34) < q.Schemes.Scheming() && Pct(35, 12) > 0) L34(35); Seq(41675, 41678); Focus(); App(new EnterFacility(2)); Clear(); State(); Console.WriteLine($"REPAIR {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 947, "repair"); Send(41618); Month(); State(); App(new SelectShipyardMenu(5)); Clear(); Focus();
}
Gate(59751, 61960, "8865b4f8a44ad30d");

{
    stage = 302;
    void SwitchDeputy(int srcSlot, int dst) { App(new OpenDeck()); App(new DeckOp(DeckOpKind.Slot, srcSlot)); App(new DeckOp(DeckOpKind.Slot, dst)); Clear(); App(new DeckOp(DeckOpKind.Leave)); Console.WriteLine($"DEPUTY P3 slot {q.Deck.SlotOf(3)} P23 slot {q.Deck.SlotOf(23)}"); Check(q.Deck.SlotOf(3) == dst, "swap"); }
    void Peace() { Check(SchemeRules.State(w, 3, 12) == 2, "not at war"); Send(41248); Clear(); Send(41252); Clear(); Console.WriteLine("OPTIONS " + string.Join(',', s.Pending.MenuOptions!.Select(m => $"{m.Index}:{m.Text}/{m.Enabled}"))); Check(s.Pending.MenuOptions!.Any(m => m.Index == 3 && m.Enabled), "peace option"); Send(41255); Clear(); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(12))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PEACE {Tick()} {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1304, "peace confirm"); Send(41258); Month(); Seq(41260, 41261); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 12 && k.Kind != 11)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    void Seat(int person, int slot)
    {
        Check(q.Deck.Unassigned().Contains(person) && q.Deck.CheckPlace(person, q.Deck.RoomTypeOf(slot)).Ok, "seat");
        App(new DeckOp(DeckOpKind.Unassigned)); Clear(); var panel = (PersonSelectPanel)s.Screen.Panel!; Check(panel.People.Any(z => z.PersonId == person), "panel"); App(new PanelOp(PanelOpKind.Pick, person)); App(new DeckOp(DeckOpKind.Slot, slot)); Clear(); Console.WriteLine($"SEAT {person} {slot}"); Check(w.FlagshipCabinPersonIds[slot] == person, "not seated");
    }
    SwitchDeputy(3, 15); if (s.Screen.GetType().Name == "DeckPersonnelView" || VideoTape.FlowSig(s).Contains("DeckPersonnelView")) { App(new DeckOp(DeckOpKind.Leave)); Clear(); }
    Send(41248); Clear();
}
Gate(59760, 61960, "180c635185f534b4");

{
    stage = 303;
    void SwitchDeputy(int srcSlot, int dst) { App(new OpenDeck()); App(new DeckOp(DeckOpKind.Slot, srcSlot)); App(new DeckOp(DeckOpKind.Slot, dst)); Clear(); App(new DeckOp(DeckOpKind.Leave)); Console.WriteLine($"DEPUTY P3 slot {q.Deck.SlotOf(3)} P23 slot {q.Deck.SlotOf(23)}"); Check(q.Deck.SlotOf(3) == dst, "swap"); }
    void Peace() { Check(SchemeRules.State(w, 3, 12) == 2, "not at war"); Send(41248); Clear(); Check(VideoTape.FlowSig(s).Contains("GuildMenu"), "not menu"); Send(41252); Clear(); Console.WriteLine("OPTIONS " + string.Join(',', s.Pending.MenuOptions!.Select(m => $"{m.Index}:{m.Text}/{m.Enabled}"))); Check(s.Pending.MenuOptions!.Any(m => m.Index == 3 && m.Enabled), "peace option"); Send(41255); Clear(); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(12))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PEACE {Tick()} {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1304, "peace confirm"); Send(41258); Month(); Seq(41260, 41261); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 12 && k.Kind != 11)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    void Seat(int person, int slot)
    {
        Check(q.Deck.Unassigned().Contains(person) && q.Deck.CheckPlace(person, q.Deck.RoomTypeOf(slot)).Ok, "seat");
        App(new DeckOp(DeckOpKind.Unassigned)); Clear(); var panel = (PersonSelectPanel)s.Screen.Panel!; Check(panel.People.Any(z => z.PersonId == person), "panel"); App(new PanelOp(PanelOpKind.Pick, person)); App(new DeckOp(DeckOpKind.Slot, slot)); Clear(); Console.WriteLine($"SEAT {person} {slot}"); Check(w.FlagshipCabinPersonIds[slot] == person, "not seated");
    }
    Offers(); for (int i = 0; i < 4; i++) Peace(); SwitchDeputy(15, 3); if (!VideoTape.FlowSig(s).Contains("DeckPersonnelView")) App(new OpenDeck()); Clear(); Seat(23, 15); App(new DeckOp(DeckOpKind.Leave)); Clear(); if (VideoTape.FlowSig(s).Contains("DeckPersonnelView")) App(new DeckOp(DeckOpKind.Leave)); Focus(); Offers();
}
Gate(59819, 62152, "2a79d11700f20eb3");

{
    stage = 304;
    for (int i = 0; i < 3; i++) { RestNorth(); Check(b.CurrentTown == 34 && Pct(34, 12) < 100, "T34"); }
    Focus(); Seq(41679, 41682); if (Pct(35, 12) > 0) L34(35); else L34(75); Focus();
}
Gate(59857, 62344, "143dc6cab8575610");

{
    stage = 305;
    for (int day = 1298; day <= 1300; day++) { Check(Tick() / 48 == day && Pct(35, 12) == 0, "open"); L34(day == 1299 ? 37 : 75); Focus(); if (SchemeRules.State(w, 3, 12) != 2) break; }
    Seq(41675, 41678); while (Tick() / 48 < 1306 && SchemeRules.State(w, 3, 12) == 2) { RestNorth(); Focus(); }
    Focus(); Offers();
}
Gate(59893, 62440, "1b3d5dd8f7607d2a");

{
    stage = 306;
    Seq(41679, 41682); L34(75); Seq(41675, 41678); int open = 100 - w.Towns[34].ForceShares.Where(z => z.ForceId != 26).Sum(z => (int)z.SharePercent); Check(open > 0 && open <= 12, "T34 shares"); Send(41620); Send(41621); Clear(); int fee = s.Pending.Step; Console.WriteLine($"C34 {fee} x{open}"); Check(fee > 0 && fee * open <= s.Pending.MaxAmount, "T34 quote"); App(new CommercialInvest(fee * open)); Month(); Send(41626); Focus(); Check(Pct(34, 3) == open && q.Deck.SlotOf(23) == 15, "T34 contract"); Send(41138); Clear(); Check(VideoTape.FlowSig(s).Contains("GuildMenu"), "first story"); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(12))); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Focus(); var declaration = w.SchemeSlots.Single(z => z.ForceA == 3 && z.ForceB == 12 && z.Kind == 4); int endday = (int)declaration.ExpireTick / 48; Console.WriteLine($"DUE4 {declaration.ExpireTick} last {endday}"); Leave(); Go(-1, endday, (23928, 12768, 6, true), (24304, 12344, 12, false)); Check(Tick() + 140 < (endday + 1) * 48, "timing"); Go(36, endday, (24592, 11688, 9, false), (24556, 11632, 1, true)); Check(b.CurrentTown == 36, "T36"); Focus();
}
Gate(60176, 62777, "0263b5b59a4a3277");
Exit("新陸" + Tick() / 48);
