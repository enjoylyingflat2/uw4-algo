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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "595f4ccf903c7c366d6705f028705427ec1431f93d7f5e3cb765628839d17f39", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(36010)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(36010, 35118, "109df1e33450be5d");
void Send(int i)
{
    if (d.Ops >= 36010 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
        if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= 25 && b.PlayerShips.Sum(a => a.Food) >= 25 && b.PlayerShips.Sum(a => a.Durability) >= 85 && w.MobileShips.Take(2).Sum(a => a.Durability) >= 85 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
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
            Month(); Safe(); if (Tick() % 48 == 0) { ProxyLog(); State(); }
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                if (port <= -2)
                {
                    int v = -port; var name = q.Villages.VillageName(v); Console.WriteLine($"VILLAGE {d.Ops} t{Tick()} {name} {s.Screen.YesNo?.Text} {X()},{Y()} fatigue{b.PlayerFleet.Fatigue}");
                    Check(s.Pending.MsgId >= 70 && s.Pending.MsgId <= 76 && q.Villages.IsDiscovered(v) && s.Screen.YesNo!.Text.Contains(name), "village query");
                    Send(41616); Clear(); State(); Console.WriteLine($"E301 {s.PlayedEvents.Contains(301)}");
                    Check(s.Pending.Screen == ScreenId.VillageMenu, "menu"); if (v == 7) Check(b.PlayerFleet.Fatigue < 45, "fatigue");
                    if (v == 4 || v == 2 && (d.Ops >= 41111 || b.PlayerFleet.Fatigue >= 15)) { App(new ChooseMenuItem(1)); Month(); }
                    App(new ChooseMenuItem(0)); Clear(); State(); App(new ChooseMenuItem(4)); Clear(); State(); ProxyLog(); return;
                }
                Check(port >= 0 && s.Pending.MsgId == 72 && Math.Abs(w.TownStatics[port].MapX - X()) < 80 && Math.Abs(w.TownStatics[port].MapY - Y()) < 80, "unknown dock query"); Send(41616); Clear(); State(); Check(b.CurrentTown == port, "wrong port"); return;
            }
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea");
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); Check(startdist - dist >= 200 || dist < 200, "slow sailing"); tstart = Tick(); startdist = dist; }
            if (dist <= pt.range || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > 22) throw new Exception("no progress");
            double scale = 29.8 / dist;
            int wx = (int)Math.Round(dx * scale), wy = (int)Math.Round(dy * scale); int target = q.Sailing.Atan256(wx, wy);
            bool slow = pt.slow || Math.Abs(D(target - o.Heading)) > 34;
            if (q.Sailing.IsHalfSail != slow) App(new ToggleHalfSail(slow));
            if (Math.Abs(D(target - (o.Rudder ?? o.Heading))) >= 2) App(new SteerWheel(wx, wy));
            int best = nav.BestSailAngle(Math.Abs(D(target - o.Heading)) > 16 ? target : o.Heading, X(), Y());
            int turn = D(best - w.PlayerFleetSailAngle); int delta = slow || Math.Abs(turn) <= (d.Ops >= 40952 ? 2 : 4) ? 0 : Math.Sign(turn) * 4;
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
    void Roster()
    {
        Console.WriteLine($"SLOTS {string.Join(',', w.BattleParticipantSlots.Select(z => z.FleetId))}");
        foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"PLAYER {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} refused={q.Shipyard.CaptainRefusalLine(id)} stats={string.Join(',', Enumerable.Range(0, 10).Select(k => q.Ability.GetPersonStat(id, k, 0, 0)))}");
        foreach (var sh in b.PlayerShips) Console.WriteLine($"DECK {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} rooms={string.Join(',', sh.RoomTypes)}");
        Console.WriteLine($"AVAILABLE {q.Shipyard.FreeShipSlot()} dock {string.Join(',', q.Shipyard.DockedShips(61))}");
    }
    void Stock() { Roster(); State(); int t = b.CurrentTown; Console.WriteLine($"STOCK86 {q.Guild.StockOf(t).Contains(86)} home{w.Items[86].HomeTownId} base{q.Guild.BasePrice(86)} P22={q.Ability.CalcAccountingCap(22)} actual{q.Guild.BasePrice(86) * (100 - q.Ability.CalcAccountingCap(22) / 50) / 100} stock{string.Join(',', q.Guild.StockOf(t))}"); foreach (int id in new[] { 18, 23, 24, 26 }) Console.WriteLine($"CAP {id} leadership{q.Proxy.Leadership(id)} diplomat{q.Ability.GetPersonStat(id, 7, 6, 0)}"); var sh = w.Ships[8]; Console.WriteLine($"STORED {sh.ShipTypeId} fig{ShipyardRules.FigureheadOf(sh)} rooms {string.Join(',', sh.RoomTypes)}"); }
    Stock(); App(new EnterFacility(2)); Clear(); State(); Check(s.Pending.MsgId == 947, "repair"); Send(41618); Clear(); State(); App(new SelectShipyardMenu(5)); Clear(); Stock(); Read();
}
Gate(36014, 35166, "d1124dc3ec25e733");

{
    void Roster()
    {
        Console.WriteLine($"SLOTS {string.Join(',', w.BattleParticipantSlots.Select(z => z.FleetId))}");
        foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"PLAYER {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} refused={q.Shipyard.CaptainRefusalLine(id)} stats={string.Join(',', Enumerable.Range(0, 10).Select(k => q.Ability.GetPersonStat(id, k, 0, 0)))}");
        foreach (var sh in b.PlayerShips) Console.WriteLine($"DECK {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} rooms={string.Join(',', sh.RoomTypes)}");
        Console.WriteLine($"AVAILABLE {q.Shipyard.FreeShipSlot()} dock {string.Join(',', q.Shipyard.DockedShips(61))}");
    }
    App(new EnterFacility(2)); Clear(); App(new SelectShipyardMenu(3)); Clear();
    for (int k = 1; k < 5; k++)
    {
        var pre = b.Gold; var time = Tick(); App(new SelectShipSlot(k)); Clear(); var start = s.Screen.Remodel!; Check(start.ShipId == 9 + k && start.ShipTypeId == 3 && start.Rooms[9] == 10, "ship"); foreach (int pos in new[] { 10, 17, 11, 16 }) { for (int j = 0; j < 5 && s.Screen.Remodel!.Rooms[pos] != 10; j++) App(new RemodelAction(pos)); Check(s.Screen.Remodel!.Rooms[pos] == 10, "room"); }
        var v = s.Screen.Remodel!; Console.WriteLine($"R {k} {v.Cost}/{v.Days} {string.Join(',', v.Rooms)}"); Check(v.Days == 2 && v.Cost <= -4000 && v.Rooms.Count(z => z == 10) == 5 && v.Rooms[22] == 9 && v.Rooms[23] == 9, "different quote"); App(new ConfirmRemodel()); Clear(); State(); Check(b.Gold >= pre + 4000 && Tick() == time + 96, "actual");
    }
    App(new SelectShipSlot(-1)); Clear(); App(new SelectShipyardMenu(5)); Clear(); State(); Roster(); void ReadTerms()
    {
        Console.WriteLine($"FORM {q.Proxy.CanForm(61)} cand{string.Join(',', q.Proxy.CandidateCommanders())} caplist{string.Join(',', Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166).Select(i => $"{i}:{q.Proxy.Leadership(i)}"))}");
        foreach (int id in new[] { 8, 9, 10, 11, 12, 13 })
        {
            var sh = w.Ships[id]; var rooms = sh.RoomTypes.ToArray(); Console.WriteLine($"T61ROOM {id} {string.Join(',', rooms)}"); foreach (int slot in new[] { 10, 17 })
            {
                if (rooms[slot] != 8) continue; rooms[slot] = 10;
                var p = new Uw4.Core.Prompts.RemodelPlan(sh.SailConfig.ToArray(), sh.EquipmentFlags, rooms, sh.CannonId, sh.Name);
                Console.WriteLine($"RESTORE {id} change through slot{slot} cargo{rooms.Count(r => r == 10)} net{q.Shipyard.RemodelRawCost(61, sh, p)} day{ShipyardRules.PrepDays(sh.SailConfig, sh.EquipmentFlags, sh.RoomTypes, sh.CannonId, sh.SailConfig, sh.EquipmentFlags, rooms, sh.CannonId)}");
            }
        }
        Console.WriteLine($"T61 ITEM #86:{w.Items[86].BonusValue}/{w.Items[86].EquipEffectType}");
    }
    ReadTerms();
}
Gate(36063, 35550, "07932e6accedae2d");

{
    void Roster()
    {
        Console.WriteLine($"SLOTS {string.Join(',', w.BattleParticipantSlots.Select(z => z.FleetId))}");
        foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"PLAYER {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} refused={q.Shipyard.CaptainRefusalLine(id)} stats={string.Join(',', Enumerable.Range(0, 10).Select(k => q.Ability.GetPersonStat(id, k, 0, 0)))}");
        foreach (var sh in b.PlayerShips) Console.WriteLine($"DECK {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} rooms={string.Join(',', sh.RoomTypes)}");
        Console.WriteLine($"AVAILABLE {q.Shipyard.FreeShipSlot()} dock {string.Join(',', q.Shipyard.DockedShips(61))}");
    }
    void Stock() { Roster(); State(); int t = b.CurrentTown; Console.WriteLine($"STOCK86 {q.Guild.StockOf(t).Contains(86)} home{w.Items[86].HomeTownId} base{q.Guild.BasePrice(86)} P22={q.Ability.CalcAccountingCap(22)} actual{q.Guild.BasePrice(86) * (100 - q.Ability.CalcAccountingCap(22) / 50) / 100} stock{string.Join(',', q.Guild.StockOf(t))}"); foreach (int id in new[] { 18, 23, 24, 26 }) Console.WriteLine($"CAP {id} leadership{q.Proxy.Leadership(id)} diplomat{q.Ability.GetPersonStat(id, 7, 6, 0)}"); var sh = w.Ships[8]; Console.WriteLine($"STORED {sh.ShipTypeId} fig{ShipyardRules.FigureheadOf(sh)} rooms {string.Join(',', sh.RoomTypes)}"); }
    App(new EnterFacility(2)); Clear(); App(new SelectShipyardMenu(3)); Clear(); App(new SelectShipSlot(0)); Clear(); foreach (int idx in new[] { 10, 17 }) { for (int j = 0; j < 4 && s.Screen.Remodel!.Rooms[idx] != 10; j++) App(new RemodelAction(idx)); }
    var v = s.Screen.Remodel!; Console.WriteLine($"R {v.Cost} {v.Days} {string.Join(',', v.Rooms)}"); Check(v.Cost == -5600 && v.Days == 2 && v.Rooms.Count(z => z == 10) == 3 && v.Rooms.Count(z => z == 9) == 4, "quote"); App(new ConfirmRemodel()); Clear(); State(); if (s.Pending.MsgId is >= 77 and <= 82) { Send(41618); Clear(); }
    App(new SelectShipSlot(-1)); Clear(); App(new SelectShipyardMenu(5)); Clear(); Stock(); Check(b.Gold == 321141 && w.Ships[9].SailorCount >= 50 && q.Guild.StockOf(61).Contains(86) && q.Guild.BasePrice(86) <= 82000 && w.FlagshipCabinPersonIds[19] == 22, "status");
    App(new EnterFacility(5)); Clear(); Check(s.Pending.Screen == ScreenId.GuildMenu, "guild"); App(new SelectGuildMenu(0)); Clear(); App(new SelectItemSlot(86)); App(new ConfirmItemInfo()); Clear(); Check(s.Pending.MsgId == 1260, "no offer"); Send(41618); Clear(); State(); if (s.Pending.Screen == ScreenId.ItemSelectView) { App(new CancelItemSelect()); Clear(); }
    App(new SelectGuildMenu(5)); Clear(); Check(b.Gold >= 230000, "money");
    int eq = Enumerable.Range(0, 5).FirstOrDefault(k => q.Deck.EquippableItems(k, 18).Contains(86) && w.Persons[18].EquippedItems[k] >= w.Items.Length, -1); Console.WriteLine($"EQUIP slot{eq} P18eq{string.Join(',', w.Persons[18].EquippedItems)}"); Check(eq >= 0 && w.FlagshipCabinPersonIds[15] == 18, "P18"); App(new OpenDeck()); App(new DeckOp(DeckOpKind.ToggleMode)); App(new DeckOp(DeckOpKind.Slot, 15)); App(new PanelOp(PanelOpKind.EquipSlot, eq)); App(new PanelOp(PanelOpKind.Pick, 86)); Send(17739); Clear(); Check(s.Pending.MsgId == 351, "confirm equip"); Send(41618); Clear(); Send(17741); Send(17742); State(); Stock(); Console.WriteLine($"FORM {q.Proxy.CanForm(61)} c{string.Join(',', q.Proxy.CandidateCommanders())} f{q.Proxy.FreeFleetSlot()} money{q.Proxy.CanAffordDeposit}");
}
Gate(36100, 35646, "86921c2f2cc88bc3");

{

    void Roster()
    {
        Console.WriteLine($"SLOTS {string.Join(',', w.BattleParticipantSlots.Select(z => z.FleetId))}");
        foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"PLAYER {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} refused={q.Shipyard.CaptainRefusalLine(id)} stats={string.Join(',', Enumerable.Range(0, 10).Select(k => q.Ability.GetPersonStat(id, k, 0, 0)))}");
        foreach (var sh in b.PlayerShips) Console.WriteLine($"DECK {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} rooms={string.Join(',', sh.RoomTypes)}");
        Console.WriteLine($"AVAILABLE {q.Shipyard.FreeShipSlot()} dock {string.Join(',', q.Shipyard.DockedShips(61))}");
    }
    void Take(int id) { var dock = s.Screen.DockShipSwap!; var card = dock.DockSlots.Single(a => a.ShipId == id); App(new DockShipSwapOp("dock_to_fleet", card.Slot)); Clear(); }
    App(new EnterFacility(3)); Clear(); if (s.Pending.MsgId == 54) { Send(41618); Clear(); }
    App(new SelectPierMenu(1)); Clear(); App(new SelectDockMenu(0)); Clear();
    for (int k = 4; k >= 1; k--) { App(new DockShipSwapOp("fleet_to_dock", k)); Clear(); }
    Take(8); App(new OpenDockCrewAlloc()); Clear(); App(new AdjustCrewAlloc(0, 40)); App(new AdjustCrewAlloc(1, 10)); App(new ConfirmCrewAlloc()); Clear(); State(); if (s.Pending.MsgId is >= 77 and <= 82) { Send(41618); Clear(); }
    App(new ConfirmDockShipSwap()); Clear(); Roster(); State();
    Check(q.Proxy.CanForm(61) && q.Proxy.FreeFleetSlot() == 63 && q.Proxy.CandidateCommanders().Contains(18) && q.Shipyard.CaptainRefusalLine(18) == null && b.Gold >= 230000 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114 && Enumerable.Range(10, 4).All(i => w.Ships[i].SailorCount == 44), "form");
    App(new SelectDockMenu(3)); Clear(); App(new SelectPerson(18)); Clear(); Check(s.Pending.MsgId == 272, "person"); Send(41618); Clear(); foreach (int i in Enumerable.Range(10, 4)) Take(i);
    App(new ConfirmDockShipSwap()); Clear(); Console.WriteLine($"ASK {s.Screen.YesNo?.Text}"); Check(s.Pending.Kind == PendingKind.YesNo && s.Screen.YesNo!.Text.Contains("這樣可以嗎"), "formation"); Send(41618); Clear();
    Check(s.Pending.Screen == ScreenId.ProxyOrderMenu && s.Pending.MenuOptions!.Any(m => m.Enabled && m.Text.Contains("海域委任") && m.Index == 0), "order"); App(new ChooseMenuItem(0)); Clear(); Check(q.Proxy.OrderTownRefusal(63, 1, 66) == null, "T66"); App(new SelectProxyTown(66)); Clear(); ProxyLog(); Check(w.Fleets[63].CommanderPersonId == 18 && w.Fleets[63].ActionOrderMode == 1 && w.Fleets[63].ActionTargetTownId == 66 && b.Gold >= 130000, "wrong order"); App(new SelectDockMenu(6)); Clear(); App(new SelectPierMenu(3)); Clear(); State(); Roster();
    if (q.Deck.RosterPeople().Contains(18) && !q.Deck.RemovalBreaksJob(18, 2))
    {
        App(new OpenInfo()); Clear(); App(new ChooseMenuItem(0)); Clear(); App(new PanelOp(PanelOpKind.Pick, 18)); App(new PanelOp(PanelOpKind.EquipSlot, 2)); Clear(); var panel = (ItemDetailPanel)s.Screen.Panel!; Check(panel.CanUnequip && panel.Item.ItemId == 86, "equip"); App(new PanelOp(PanelOpKind.Unequip)); Clear(); ProxyLog();
        App(new PanelOp(PanelOpKind.Close)); Clear(); App(new PanelOp(PanelOpKind.Close)); Clear(); App(new ChooseMenuItem(7)); Clear();
    }
    ProxyLog(); State(); Roster();
}
Gate(36140, 35646, "db11b06eeda838a1");

{

    void Roster()
    {
        Console.WriteLine($"SLOTS {string.Join(',', w.BattleParticipantSlots.Select(z => z.FleetId))}");
        foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"PLAYER {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} refused={q.Shipyard.CaptainRefusalLine(id)} stats={string.Join(',', Enumerable.Range(0, 10).Select(k => q.Ability.GetPersonStat(id, k, 0, 0)))}");
        foreach (var sh in b.PlayerShips) Console.WriteLine($"DECK {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} rooms={string.Join(',', sh.RoomTypes)}");
        Console.WriteLine($"AVAILABLE {q.Shipyard.FreeShipSlot()} dock {string.Join(',', q.Shipyard.DockedShips(61))}");
    }
    void Seat(int person, int slot)
    {
        Check(q.Deck.Unassigned().Contains(person) && q.Deck.CheckPlace(person, q.Deck.RoomTypeOf(slot)).Ok, "seat");
        App(new DeckOp(DeckOpKind.Unassigned)); Clear(); var panel = (PersonSelectPanel)s.Screen.Panel!; Check(panel.People.Any(z => z.PersonId == person), "panel"); App(new PanelOp(PanelOpKind.Pick, person)); App(new DeckOp(DeckOpKind.Slot, slot)); Clear(); Console.WriteLine($"SEAT {person} {slot}"); Check(w.FlagshipCabinPersonIds[slot] == person, "not seated");
    }
    Check(b.Gold == 140687 && w.Fleets[63].CommanderPersonId == 18 && w.FlagshipCabinPersonIds[19] == 22 && (w.Items[86].Flags & 4) > 0, "before sale");
    App(new EnterFacility(5)); Clear(); App(new SelectGuildMenu(1)); Clear(); App(new SelectItemSlot(86)); Clear(); Console.WriteLine("SALE " + s.Screen.YesNo?.Text); Check(s.Pending.MsgId == 1274, "offer"); Send(41618); Clear(); State(); ProxyLog(); Check(b.Gold > 200000, "payment"); if (s.Pending.Screen == ScreenId.ItemSelectView) { App(new CancelItemSelect()); Clear(); }
    App(new SelectGuildMenu(5)); Clear();
    App(new OpenDeck()); Clear(); Seat(23, 15);
    int sl = Enumerable.Range(0, 31).First(k => w.FlagshipCabinPersonIds[k] == 236 && q.Deck.RoomTypeOf(k) < 21 && q.Deck.CheckPlace(24, q.Deck.RoomTypeOf(k)).Ok && q.Deck.RoomTypeOf(k) is not (7 or 9 or 10)); Seat(24, sl); App(new DeckOp(DeckOpKind.Leave)); Clear(); App(new EnterFacility(3)); Clear(); if (s.Pending.MsgId == 54) { Send(41618); Clear(); }
    App(new SelectPierMenu(1)); Clear(); App(new SelectDockMenu(1)); Clear(); Check(q.Shipyard.CaptainCandidates().Contains(24) && q.Shipyard.CaptainRefusalLine(24) == null, "P24"); App(new SelectShipSlot(0)); Clear(); App(new SelectPerson(24)); Clear(); App(new SelectShipSlot(-1)); Clear(); App(new SelectDockMenu(6)); Clear(); App(new SelectPierMenu(3)); Clear();
    State(); Roster(); ProxyLog(); Check(w.FlagshipCabinPersonIds[15] == 23 && w.FlagshipCabinPersonIds[8] == 15 && w.FlagshipCabinPersonIds[3] == 3 && w.FlagshipCabinPersonIds[19] == 22 && w.Ships[8].CaptainPersonId == 24 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114 && w.Fleets[63].CommanderPersonId == 18, "status");
}
Gate(36172, 35646, "bc6c584be38be177");

{
    ProxyLog(); Check(Tick() / 48 < 755 && b.Gold >= 130000 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "departure"); Leave(); Go(69, 772, (10960, 7408, 8, false), (11096, 7424, 8, false), (11296, 7472, 8, false), (11510, 7606, 8, false), (11642, 7658, 8, false), (12858, 7898, 8, false), (12986, 7962, 8, false), (16090, 10554, 7, false), (16154, 10730, 6, false), (16156, 10869, 1, false)); State(); Fill(); ProxyLog(); West();
}
Gate(37123, 36480, "204498c6c59658c2");

{
    Leave(); Go(-2, 774, (16152, 11464, 10, false), (15416, 12536, 9, false), (15320, 12584, 9, false), (15144, 12584, 1, false)); State();
}
Gate(37603, 36883, "544013ad3db168bf");

{
    Go(-7, 789, (13656, 14312, 9, false), (13272, 14344, 1, false)); State();
}
Gate(38032, 37294, "3c8a886a01579513");

{
    Go(-4, 815, (12760, 16152, 9, false), (12544, 16248, 8, false), (12104, 16248, 8, false), (11512, 15896, 9, false), (11544, 14504, 8, false), (11816, 14296, 1, false)); State();
}
Gate(38660, 37832, "4c49f239673da9cf");

{
    try { Go(-17, 835, (11208, 11032, 6, false), (11240, 10968, 1, false)); State(); West(); } catch (InvalidOperationException e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); } catch (Exception e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); }
}
Gate(38714, 37868, "dace56ebd0e0529c");

{
    Go(-17, 835, (11728, 14280, 20, true), (11208, 11032, 6, false), (11240, 10968, 1, false)); State(); West(); Console.WriteLine($"E127 {s.PlayedEvents.Contains(127)} E301 {s.PlayedEvents.Contains(301)} #180={w.Items[180].Flags} #187={w.Items[187].Flags}");
}
Gate(39385, 38423, "47d4464ad30ceb73");

{
    Go(-4, 819, (11208, 11032, 8, false), (11816, 14296, 1, false)); State();
}
Gate(40271, 39190, "6f1ea71466c960ac");

{
    try { Go(-7, 854, (11544, 14504, 9, false), (10960, 15552, 9, false), (11512, 15896, 9, false), (12104, 16248, 8, false), (12192, 16344, 8, false), (12544, 16248, 8, false), (12760, 16152, 9, false), (13272, 14344, 1, false)); State(); } catch (InvalidOperationException e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); } catch (Exception e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); }
}
Gate(40488, 39391, "7a73672662de39fa");

{
    try { Go(-7, 854, (10808, 14888, 9, false), (11384, 15824, 9, false), (11512, 15896, 9, false), (12104, 16248, 8, false), (12192, 16344, 8, false), (12544, 16248, 8, false), (12760, 16152, 9, false), (13272, 14344, 1, false)); State(); } catch (InvalidOperationException e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); } catch (Exception e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); }
}
Gate(40952, 39836, "92e634a5a9029a54");

{
    try { Go(-7, 854, (11488, 15616, 9, false), (11512, 15896, 9, false), (12104, 16248, 8, false), (12192, 16344, 8, false), (12544, 16248, 8, false), (12760, 16152, 9, false), (13272, 14344, 1, false)); State(); } catch (InvalidOperationException e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); } catch (Exception e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); }
}
Gate(41111, 39981, "06145e8ffefd9e03");

{
    Go(-7, 854, (11608, 15848, 6, false), (12104, 16248, 8, false), (12192, 16344, 8, false), (12544, 16248, 8, false), (12760, 16152, 9, false), (13272, 14344, 1, false)); State();
}
Gate(42011, 40752, "4acfef0fd333604c");

{
    try { Go(-2, 867, (13656, 14312, 9, false), (15144, 12584, 1, false)); Check(b.PlayerFleet.Fatigue == 0, "inn"); Go(69, 877, (15320, 12584, 9, false), (15416, 12536, 9, false), (16152, 11464, 9, false), (16156, 10869, 1, false)); State(); Fill(); West(); Console.WriteLine($"E127 {s.PlayedEvents.Contains(127)} E301 {s.PlayedEvents.Contains(301)} E128 {s.PlayedEvents.Contains(128)} #180={w.Items[180].Flags} #187={w.Items[187].Flags} #161={w.Items[161].Flags} #154={w.Items[154].Flags}"); } catch (InvalidOperationException e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); } catch (Exception e) when (e.Message == "no progress" || e.Message == "slow sailing") { State(); }
}
Gate(42289, 40997, "0a4a325732cebc92");

{
    Go(-2, 867, (14456, 13496, 12, false), (15144, 12584, 1, false)); Check(b.PlayerFleet.Fatigue == 0, "inn"); Go(69, 877, (15320, 12584, 9, false), (15416, 12536, 9, false), (16152, 11464, 9, false), (16156, 10869, 1, false)); State(); Fill(); West(); Console.WriteLine($"E127 {s.PlayedEvents.Contains(127)} E301 {s.PlayedEvents.Contains(301)} E128 {s.PlayedEvents.Contains(128)} #180={w.Items[180].Flags} #187={w.Items[187].Flags} #161={w.Items[161].Flags} #154={w.Items[154].Flags}");
}
Gate(42862, 41482, "c50e9e091351c651");

{
    Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}"); Fill(); Check(b.PlayerShips.Sum(a => a.Water) == 250 && b.PlayerShips.Sum(a => a.Food) == 250, "fill"); Leave(); Go(-1, 920, (16154, 10730, 6, false), (16090, 10554, 8, false), (15744, 8656, 8, false), (13248, 8768, 7, false), (12736, 8752, 5, false), (12048, 8592, 5, false), (11200, 8800, 7, false), (10916, 8976, 4, false)); State(); Find(154); State(); West(); Console.WriteLine($"DUAL #149={w.Items[149].Flags} #154={w.Items[154].Flags} stores{b.PlayerShips.Sum(a => a.Water)}");
}
Gate(44296, 42735, "00ef720058e3ec99");
Exit("新陸" + Tick() / 48);
