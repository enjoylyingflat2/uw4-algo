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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "95713f9c1ad617d091dc7f45ede77cf5296b1c22561cea1dafa71a83c6b4a0f1", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(34963)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(34963, 33566, "99deb00272e46194");
void Send(int i, int amount = 0)
{
    if (d.Ops >= 35133 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
    var x = src.Ops[i - 1];
    if (amount > 0) { Check(x.Act == "CommercialInvest" && s.Pending.Step == q.Palace.MilitaryStep(1) && amount <= s.Pending.MaxAmount, "payment"); x = new TapeRecord { Act = x.Act, Args = JsonSerializer.SerializeToElement(new { Amount = amount }), Goal = x.Goal, Phase = x.Phase, Doing = new CommercialInvest(amount).ToString() }; }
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
    Console.WriteLine($"NEAR {Tick()} {string.Join(',', w.BattleParticipantSlots.Select(z => z.FleetId))}"); Check(w.BattleParticipantSlots.Skip(1).Any(z => z.FleetId == 70), "all slots occupied"); Check(!q.Sailing.IsAutoSailing, "automatic");
    for (int i = 0; i < w.Fleets.Length; i++)
    {
        var f = w.Fleets[i]; if (i == w.PlayerFleetId || (f.NavigationFlags & 1) != 0 || f.ShipInstanceIds[0] >= w.Ships.Length) continue;
        int z = Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y()));
        if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= 160 && b.PlayerShips.Sum(a => a.Food) >= 160 && b.PlayerShips.Sum(a => a.Durability) >= 255, "supply or damage");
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

void Roster()
{
    Console.WriteLine($"SLOTS {string.Join(',', w.BattleParticipantSlots.Select(z => z.FleetId))}");
    foreach (int id in Enumerable.Range(0, w.Persons.Length).Where(i => w.Persons[i].ForceId == 3 && i < 166)) Console.WriteLine($"PLAYER {id} cabin{Array.IndexOf(w.FlagshipCabinPersonIds, (byte)id)} refused={q.Shipyard.CaptainRefusalLine(id)} stats={string.Join(',', Enumerable.Range(0, 10).Select(k => q.Ability.GetPersonStat(id, k, 0, 0)))}");
    foreach (var sh in b.PlayerShips) Console.WriteLine($"DECK {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} rooms={string.Join(',', sh.RoomTypes)}");
    Console.WriteLine($"AVAILABLE {q.Shipyard.FreeShipSlot()} dock {string.Join(',', q.Shipyard.DockedShips(61))}");
}
void Buy3() { var before = b.Gold; App(new SelectShipyardBuyMenu(0)); Clear(); var list = q.Shipyard.StandardShipChoices(61).ToList(); int row = list.FindIndex(z => z.ShipTypeId == 3); Check(row >= 0 && list[row].Price == 13400 && before >= 193400, "offer"); App(new SelectShipSlot(row)); Clear(); Check(s.Pending.MsgId == 257, "buy"); Send(41618); Clear(); App(new ConfirmShipName()); Clear(); Check(s.Pending.MsgId == 310, "name"); Send(41618); Clear(); State(); Roster(); Check(b.Gold + 13400 == before, "actual price"); }
Roster(); App(new EnterFacility(3)); Clear(); App(new SelectPierMenu(1)); Clear(); App(new SelectDockMenu(0)); Clear(); App(new OpenDockCrewAlloc()); Clear(); App(new AdjustCrewAlloc(1, 0)); App(new AdjustCrewAlloc(0, 50)); App(new ConfirmCrewAlloc()); Clear(); State(); App(new DockShipSwapOp("fleet_to_dock", 1)); App(new ConfirmDockShipSwap()); Clear(); State(); Roster();
Check(q.Shipyard.DockedShips(61).Any(k => w.Ships[k].ShipTypeId == 27 && ShipyardRules.FigureheadOf(w.Ships[k]) == 114), "lost27"); App(new SelectDockMenu(6)); Clear(); App(new SelectPierMenu(3)); Clear(); App(new EnterFacility(2)); Clear(); App(new SelectShipyardMenu(0)); Clear(); Buy3(); Gate(34981, 33566, "55bbd26358e5f5ec"); for (int i = 0; i < 3; i++) Buy3(); App(new SelectShipyardBuyMenu(2)); Clear(); App(new SelectShipyardMenu(5)); Clear(); State(); Evidence(); West(); Gate(34998, 33566, "d3db9ddefcffd59e"); long quote = 0; foreach (var sh in b.PlayerShips) { var rows = sh.RoomTypes.ToArray(); Check(rows[10] == 10 && rows[17] == 10 && rows.Count(z => z == 9) == 4, "layout"); rows[10] = rows[17] = 8; var p = new Uw4.Core.Prompts.RemodelPlan(sh.SailConfig, sh.EquipmentFlags, rows, sh.CannonId, sh.Name); var price = q.Shipyard.AdjustShipPriceByMarket(61, q.Shipyard.RemodelRawCost(61, sh, p)); var days = ShipyardRules.PrepDays(sh.SailConfig, sh.EquipmentFlags, sh.RoomTypes, sh.CannonId, p.SailConfig, p.EquipmentFlags, p.RoomTypes, p.CannonId); Console.WriteLine($"PLAN {sh.ShipTypeId} price{price} days{days}"); Check(days == 2, "time"); quote += price; }
App(new EnterFacility(2)); Clear(); App(new SelectShipyardMenu(3)); Clear();
for (int k = 0; k < 5; k++) { var pre = b.Gold; var time = Tick(); App(new SelectShipSlot(k)); Clear(); foreach (int pos in new[] { 10, 10, 17, 17 }) App(new RemodelAction(pos)); App(new ConfirmRemodel()); Clear(); State(); Check(quote <= 54000, "max cost"); if (s.Pending.MsgId == 1467) { Send(41618); Clear(); } Check(Tick() == time + 96, "date"); Console.WriteLine($"PAID {k} cost{pre - b.Gold} t{Tick()} g{b.Gold}"); Roster(); }
App(new SelectShipSlot(-1)); Clear(); App(new SelectShipyardMenu(5)); Clear(); State(); App(new EnterFacility(4)); Clear(); App(new SelectTavernMenu(1)); Clear(); Check(s.Pending.MsgId == 1010, "treat"); Send(41618); Clear(); State(); App(new SelectTavernMenu(2)); Clear(); for (int day = 0; day < 6 && s.Pending.Kind == PendingKind.YesNo; day++) { Console.WriteLine($"HIRE {day} {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId is >= 1040 and <= 1065 or >= 1200 and <= 1240, "ask"); Send(41618); Clear(); State(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId >= 1214) { Send(5953); Clear(); break; } }
int people = s.Screen.CrewAlloc!.Target; Console.WriteLine($"TOTAL {people}"); Check(people >= 306, "need 306"); int[] sizes = { 70, 59, 59, 59, 59 }; if (people >= 320) sizes[0] = 80; for (int k = 1; k <= 4 && people > sizes.Sum(); k++) sizes[k] = 60;
for (int k = 0; k < 5; k++) App(new AdjustCrewAlloc(k, sizes[k])); App(new ConfirmCrewAlloc()); Clear(); if (s.Pending.MsgId is >= 77 and <= 82) { Send(41618); Clear(); }
App(new SelectTavernMenu(4)); Clear(); Roster(); State(); Gate(35090, 34334, "d8ec54c8c7954d66"); void Seat(int person, int slot)
{
    Check(q.Deck.Unassigned().Contains(person) && q.Deck.CheckPlace(person, q.Deck.RoomTypeOf(slot)).Ok, "seat");
    App(new DeckOp(DeckOpKind.Unassigned)); Clear(); var panel = (PersonSelectPanel)s.Screen.Panel!; Check(panel.People.Any(z => z.PersonId == person), "panel"); App(new PanelOp(PanelOpKind.Pick, person)); App(new DeckOp(DeckOpKind.Slot, slot)); Clear(); Console.WriteLine($"SEAT {person} {slot}"); Check(w.FlagshipCabinPersonIds[slot] == person, "not seated");
}
Fill(); Check(b.Gold >= 180000 && b.PlayerShips.Sum(sh => sh.Water) == 1000 && b.PlayerShips.Sum(sh => sh.Food) == 1000, "supply"); App(new OpenDeck()); Clear(); Seat(15, 8);
var appointed = new List<int>(); foreach (var pid in new[] { 24, 23, 14, 26, 21, 16, 20, 7, 17, 25 }) { if (appointed.Count == 4) break; int slot = Enumerable.Range(0, 31).FirstOrDefault(k => w.FlagshipCabinPersonIds[k] == 236 && q.Deck.RoomTypeOf(k) < 21 && q.Deck.CheckPlace(pid, q.Deck.RoomTypeOf(k)).Ok && q.Deck.RoomTypeOf(k) is not (7 or 9 or 10), -1); if (slot < 0) continue; Seat(pid, slot); appointed.Add(pid); }
App(new DeckOp(DeckOpKind.Leave)); Clear(); Check(appointed.Count == 4, "not enough"); App(new EnterFacility(3)); Clear(); App(new SelectPierMenu(1)); Clear(); App(new SelectDockMenu(1)); Clear(); for (int i = 0; i < 4; i++) { Check(q.Shipyard.CaptainCandidates().Contains(appointed[i]) && q.Shipyard.CaptainRefusalLine(appointed[i]) == null, "candidate"); App(new SelectShipSlot(i)); Clear(); App(new SelectPerson(appointed[i])); Clear(); Roster(); }
App(new SelectShipSlot(-1)); Clear(); App(new SelectDockMenu(6)); Clear(); App(new SelectPierMenu(3)); Clear(); State(); Roster(); Gate(35133, 34334, "723a3925f996a6a1"); for (int j = 0; j < 1; j++)
{
    var start = Tick(); if (j > 0) Fill(); Leave(); State(); Console.WriteLine($"ROUND {j + 1} t{start}"); if (!q.Sailing.IsHalfSail) App(new ToggleHalfSail(true));
    int dest = X() <= 10856 ? 10868 : 10844; int turn = X() <= 10856 ? 1 : -1; bool outYet = false;
    while (Tick() <= 34847)
    {
        Safe(); Check(j >= 2 || Tick() - 34334 <= 200, "two legs over 200"); if (s.Pending.Kind == PendingKind.YesNo) { Check(outYet && s.Pending.MsgId == 72 && Tick() > start, "no reentry"); Send(41616); Clear(); State(); Evidence(); Console.WriteLine($"RETURN {j + 1} t{Tick()} delta{Tick() - start} cumulative{Tick() - 34334}"); break; }
        Check(s.Pending.Screen == ScreenId.OceanSceneView, "unexpected");
        var o = s.Screen.Ocean!; int h = o.Heading, x = X(), y = Y(); double r = Math.Sqrt((x - 10856) * (x - 10856) + (y - 7448) * (y - 7448)); if (Tick() > start && r > 40) outYet = true;
        if (r >= 46 && Math.Abs(D(128 - h)) < 95) { dest = Math.Clamp(x + Math.Sign(128 - h) * 3, 10842, 10872); }
        int dx = dest - x, dy = 7417 - y; double scale = 30 / Math.Max(1, Math.Sqrt(dx * dx + dy * dy)); int wx = (int)Math.Round(dx * scale), wy = (int)Math.Round(dy * scale); int target = q.Sailing.Atan256(wx, wy);
        if (Math.Abs(D(target - (o.Rudder ?? o.Heading))) >= 2) App(new SteerWheel(wx, wy));
        if ((Tick() - start) % 8 == 0 || r <= 41 || r >= 46 && Tick() - start < 4) Console.WriteLine($"TR {d.Ops} {Tick()} {x},{y} h{h} r{r} go{dest},7417 wind{q.Sailing.ConditionsAt(x, y).WindAngle}"); if (Tick() >= 34847) throw new Exception("time"); Send(41615); Clear();
    }
    if (s.PlayedEvents.Contains(34) || s.Pending.Screen != ScreenId.TownSceneView || Tick() >= 34847) break;
}
Gate(35249, 34430, "070df009fd96b872"); void ScreenB() { var a = s.Screen.NavalBattle; Console.WriteLine($"BATTLE n{d.Ops} t{Tick()} {VideoTape.FlowSig(s)} {string.Join(' ', a?.Ships.Select(m => $"F{m.FleetId}/#{m.ShipTypeId}({m.MobileSlot}:{m.BattleState}){m.Durability}/{m.SailorCount}") ?? Array.Empty<string>())}"); }
ScreenB(); Check(s.PlayedEvents.Contains(34) && w.BattleParticipantSlots.Any(m => m.FleetId == 62) && w.Fleets[62].ShipInstanceIds[0] == 206, "precondition");
for (int n = 0; n < 167 && Tick() < 34670; n++)
{
    var a = s.Screen.NavalBattle; Check(a != null && s.Pending.Screen == ScreenId.NavalBattleView && s.Screen.Dialogs.Count == 0, "first prompt");
    var team = a!.Ships.Where(x => x.FleetId == 3).ToArray();
    Check(team.Length == 5 && team.All(x => x.Durability > 0 && x.SailorCount > 0) && team.Any(x => x.MobileSlot == 0 && x.Durability > 27), "health halt");
    App(new SailStep(1)); ScreenB(); if (s.PlayedEvents.Contains(29)) break;
}
State(); Evidence(); Gate(35416, 34596, "3efcdd40d5dbc010"); Clear(); State(); Evidence(); Gate(35417, 34596, "23f1eaa1118599c0"); Exit("新陸" + Tick() / 48);
