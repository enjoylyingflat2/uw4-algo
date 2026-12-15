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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "436756993634951713ff37a79937605d64317b70f9114feec23fc44ecb7a7e1b", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(60176)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(60176, 62777, "0263b5b59a4a3277");
int stage = 0; void Send(int i)
{
    if (d.Ops >= 60176 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; if (line.MsgId == 100 || line.MsgId == 98 || line.MsgId == 97) Report73(); Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
void Lure(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41686); var act = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Index == 6 && m.Text.Contains("引導")); App(new ChooseMenuItem(act.Index)); Clear(); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(12))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.Kind == PendingKind.YesNo && s.Screen.YesNo!.Text.Contains(w.TownStatics[dst].Name), "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 12)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void Order36(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 12) == 2 && Pct(36, 3) + qty < 100, "order range"); if (mil) { Send(41627); Clear(); Send(41628); Clear(); } else { Send(41620); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O36 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 1550 && qty * step <= s.Pending.MaxAmount && b.Gold >= 100000 + step * qty, "T36 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Focus(); Check(Pct(36, 3) > 0, "lost seat"); }
int spent = 0; bool posted = false; void Buy75(bool mil, int qty) { Check(Tick() / 48 < 1343 && Pct(75, 3) + qty <= 79 && Pct(75, 12) < 100 && new[] { 16, 27 }.All(i => w.Fleets[i].ActionTargetTownId != 75), "port flag"); if (Pct(36, 12) > 0 && V(75) < q.Ability.GetPersonStat(3, 8, 19, 0) && !posted) { Seq(41679, 41682); L34(36); Seq(41675, 41678); posted = true; Focus(); } Check(Tick() / 48 < 1343, "deadline"); if (mil) { Send(41627); Clear(); Send(41628); Clear(); } else { Send(41620); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O75 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount} spent{spent}"); Check(step > 0 && qty * step <= s.Pending.MaxAmount && spent + step * qty <= 52000, "T75 price"); App(new CommercialInvest(step * qty)); Month(); spent += step * qty; Send(mil ? 41632 : 41626); Focus(); Check(Pct(75, 3) > 0, "seat"); }
void Prices310() { int[] towns = { 75, 37, 76, 39, 42, 43, 38 }; foreach (int town in towns) { var u = w.Towns[town]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(town, k, true); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(town, k); Console.WriteLine($"PRICE {town} slot{k} commodity{id} grade{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(town, id, grade)} quota{q.Cart.GetBuyQuota(town, k)} sale={string.Join(',', towns.Select(dst => $"{dst}:{q.Prices.GetSellPrice(dst, id, grade)}"))}"); } } }
void Indian() { foreach (int x in new[] { 13, 14 }) { var f = w.Forces[x]; Console.WriteLine($"IND {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{(f.LeaderPersonId < 236 ? w.GetPerson(f.LeaderPersonId).TalkMark : -1)}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => w.Fleets[k].ForceId is 13 or 14)) { var f = w.Fleets[k]; Console.WriteLine($"MOBIND {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 38, 39, 40, 41, 42, 43, 44, 45, 46, 76, 77, 78, 79 }) { var t = w.Towns[j]; Console.WriteLine($"INPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 13, 14 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
void Market(int cid, int qty) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"SHOP {string.Join('|', tr.Offers)}"); var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Price == 1633 && r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } Check(left == 0 && s.Screen.Trading!.TotalExpense == qty * r.Price, "amount"); App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == cid)) == qty, "inventory"); State(); }
void Deal76() { Check(b.CurrentTown == 76 && Pct(76, 13) < 100 && Load(79) == 12, "T76"); Focus(); Indian(); Send(41620); Send(41621); Clear(); int fee = s.Pending.Step; Console.WriteLine($"C76 {fee}"); Check(fee > 0 && fee <= 1500 && fee <= s.Pending.MaxAmount, "T76 quote"); App(new CommercialInvest(fee)); Month(); Send(41626); Check(Pct(76, 3) == 1, "contract"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); for (int i = 0; i <= 4; i++) { if (s.Screen.Trading!.SelectedShipSlot != i) App(new SelectShip(i)); App(new SellAll()); } Console.WriteLine($"TOTAL76 {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome > 19596, "price"); App(new ConfirmTrade()); Month(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) { Send(41618); Month(); } Check(Load(79) == 0, "inventory"); App(new SelectTradeMenu(3)); Clear(); Fill(); Focus(); Indian(); }
void Order37(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 12) == 2 && Pct(37, 3) + qty < 100, "order range"); if (mil) { Send(41627); Clear(); Send(41628); Clear(); } else { Send(41620); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O37 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step == 1070 && qty * step <= s.Pending.MaxAmount && b.Gold >= 100000 + step * qty, "T37 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Focus(); Check(Pct(37, 3) > 0, "lost seat"); }
void Market95(int cid, int qty) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"SHOP {string.Join('|', tr.Offers)}"); var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Price <= 1450 && r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } Check(left == 0 && s.Screen.Trading!.TotalExpense == qty * r.Price, "amount"); App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == cid)) == qty, "inventory"); State(); }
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
        if (i == 15 && z <= 160) throw new Exception("F11 gate"); if (z <= (stage >= 311 ? 118 : 119) && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    var hp = w.MobileShips.Take(5).Select(k => k.Durability).ToArray(); if (Tick() % 48 == 0 || Tick() == 60864) Console.WriteLine($"Storm {Tick()} p{w.PlayerFleetStatus} {string.Join(',', hp)}"); Check(b.PlayerShips.Sum(a => a.Water) >= 35 && b.PlayerShips.Sum(a => a.Food) >= 35 && hp[0] >= 40 && hp.Skip(1).All(h => h >= 20) && b.PlayerShips.Sum(x => x.SailorCount) >= 54 && (stage < 314 ? hp.Sum(a => (int)a) >= 175 : (w.Items[71].Flags & 4) != 0 && b.PlayerShips.All(sh => sh.SailorCount >= q.Ships.RequiredCrew(sh))) && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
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
            Month(); if ((stage == 313 && Tick() == 65760) || (stage == 314 && Tick() == 66720)) return; Safe(); if (stage >= 311) Check(SchemeRules.State(w, 3, 13) != 2, "F13 war"); if (port == 76) Check(Pct(76, 13) < 100, "T76 full"); if (Tick() == 64224 || Tick() == 64223) { var t36 = w.Towns[36]; Console.WriteLine($"D1338 {Tick()} g{b.Gold} AF{w.Forces[3].SeaAreaInfluence[2]} T36={Pct(36, 3)}/{Pct(36, 12)} C{t36.EconomyDev} M{t36.MilitaryDev} F16 {w.Fleets[16].ActionOrderMode}→{w.Fleets[16].ActionTargetTownId} F27 {w.Fleets[27].ActionOrderMode}→{w.Fleets[27].ActionTargetTownId}"); }
            if (Tick() % 48 == 0) Console.WriteLine($"T34NOW {Tick()} F12 {Pct(34, 12)} F11T29 {Pct(29, 11)} P15 {w.Fleets[15].PosX},{w.Fleets[15].PosY} p16 {w.Fleets[16].PosX},{w.Fleets[16].PosY} p27 {w.Fleets[27].PosX},{w.Fleets[27].PosY}"); if (Tick() == 53499) { State(); double q1 = Math.Sqrt(Math.Pow(X() - 19424, 2) + Math.Pow(Y() - 4552, 2)); Console.WriteLine($"SIX {Tick()} range{q1}"); if (X() >= 19424 && q1 > 125) throw new Exception("D6 gate"); }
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
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea"); if (stage == 312 && port == -1 && (w.Items[71].Flags & 3) == 1 && Math.Sqrt(Math.Pow(X() - w.Items[71].PosX, 2) + Math.Pow(Y() - w.Items[71].PosY, 2)) <= q.SeaSearch.Radius() - 1) return;
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); Check(startdist - dist >= 160 || dist < 160, "slow sailing"); tstart = Tick(); startdist = dist; }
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
        if (stage == 314 && Tick() == 66720) return; Check(Tick() / 48 <= day, "time");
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
    stage = 307;
    var oldPorts = Enumerable.Range(0, 97).Where(i => Pct(i, 12) > 0).ToArray(); void Snap() { Focus(); var ports = Enumerable.Range(0, 97).Where(i => Pct(i, 12) > 0).ToArray(); Console.WriteLine($"PORTS12 {Tick()} {string.Join(',', ports)}"); Check(!ports.Except(oldPorts).Any(), "new port"); }
    Fill(); while (Tick() / 48 < 1312) { RestNorth(); Snap(); }
    Seq(41679, 41682); for (int d1 = 0; d1 < 3; d1++) { L34(36); Snap(); }
    int est = q.Schemes.PlanEstimate(3, 12); Console.WriteLine($"PLAN {est} {V(36)}"); if (est >= 100) Lure(34); else L34(36); Seq(41675, 41678); Snap(); while (Tick() / 48 < 1328 && Pct(36, 12) == 100) { RestNorth(); Snap(); }
    State();

}
Gate(60321, 63497, "73caf32f50ec4084");

{
    stage = 308;
    Order36(false, 19); for (int i = 0; i < 3; i++) Order36(true, 20); Seq(41679, 41682); for (int i = 0; i < 2; i++) { L34(36); Focus(); }
    Seq(41675, 41678); Focus(); for (int i = 0; i < 2 && Pct(36, 3) < 99; i++) Order36(true, Math.Min(20, 99 - Pct(36, 3))); State();

}
Gate(60401, 63881, "df0d64485d3606f0");

{
    stage = 309;
    Leave(); Go(75, 1343, (24544, 11400, 8, false), (24488, 10568, 8, false), (24428, 10448, 1, true)); Check(b.CurrentTown == 75, "T75"); Focus(); Fill(); Buy75(false, 19); for (int i = 0; i < 3; i++) Buy75(true, 20); Focus();

}
Gate(60630, 64270, "eef042fdf6965912");

{
    stage = 310;
    Seq(41679, 41682); for (int i = 0; i < 3 && V(75) < q.Schemes.Scheming(); i++) { L34(75); Focus(); }
    Seq(41675, 41678); Check(Pct(75, 3) == 79, "T75 share"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); Check(s.Pending.Step == 862 && s.Pending.MaxAmount >= 862 * 17, "T75 price"); App(new CommercialInvest(862 * 17)); Month(); App(new SelectTradeMenu(3)); Clear(); Focus(); Indian(); Prices310(); Console.WriteLine($"B71 {w.Items[71].Flags} {w.Items[71].PosX},{w.Items[71].PosY}");

}
Gate(60681, 64462, "5331a3daa2f520cc");

{
    stage = 311;
    Market(79, 12); Leave(); Go(76, 1368, (25864, 9000, 13, false), (25928, 8568, 7, false), (25976, 8552, 6, true), (26016, 8580, 1, true)); Deal76(); Leave(); Go(39, 1375, (25944, 8552, 7, false), (25120, 8524, 1, true)); Check(b.CurrentTown == 39, "T39"); Fill(); Focus(); Indian();

}
Gate(61553, 65308, "cec9f7ef079a48ed");

{
    stage = 312;
    Leave(); Go(-1, 1389, (24952, 8616, 8, false), (24840, 8600, 8, false), (23736, 6888, 11, false), (23704, 6864, 8, false), (23654, 6792, 6, false), (23628, 6728, 3, true)); Find(71); Console.WriteLine($"CLAIM71 {Tick()} {w.Items[71].Flags}"); Africa(); Indian();

}
Gate(62001, 65701, "f5dbe3bf6f6a5ba2");

{
    stage = 313; Go(39, 1389, (23654, 6792, 6, true));

}
Gate(62063, 65760, "374dc3ba9b086af8");

{
    stage = 314; Go(39, 1389, (23654, 6792, 6, true), (23704, 6864, 8, false), (23736, 6888, 6, true), (24840, 8600, 10, false), (24952, 8616, 8, false), (25120, 8524, 1, true));
}
Gate(63234, 66720, "15892ce5437f301b");

{
    stage = 315;
    Go(39, 1398, (25086, 8576, 7, false), (25122, 8520, 1, false)); Check(b.CurrentTown == 39, "T39"); Fill(); Focus(); Indian(); Console.WriteLine($"RESTORE {w.Towns[b.CurrentTown].FacilityBitmask}"); if ((w.Towns[b.CurrentTown].FacilityBitmask & 4) != 0 && b.PlayerShips.Sum(sh => sh.Durability) < 175) { App(new EnterFacility(2)); Clear(); State(); Console.WriteLine($"REPAIR {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 947, "repair"); Send(41618); Month(); State(); App(new SelectShipyardMenu(5)); Clear(); Focus(); }

}
Gate(63307, 66817, "19a37b0135c100e5");

{
    stage = 316;
    Leave(); Go(-1, 1408, (25704, 8664, 7, false), (25720, 8984, 8, false), (25288, 9592, 10, false)); Africa(); Check(Pct(37, 12) < 100 && new[] { 16, 27 }.All(i => w.Fleets[i].CurrentTownId != 37 || Math.Max(Math.Abs((int)w.Fleets[i].PosX - 25016), Math.Abs((int)w.Fleets[i].PosY - 9800)) > 160), "T37 standby"); Go(37, 1408, (25064, 9800, 9, false), (25008, 9804, 1, true)); Check(b.CurrentTown == 37 && Pct(37, 12) < 100, "T37"); Focus(); int gate = V(37), stat = q.Ability.GetPersonStat(3, 8, 19, 0); Console.WriteLine($"GATE37 {gate} {stat}"); if (Tick() / 48 >= 1399 && gate < stat && (gate + 94) >= stat && Pct(34, 12) == 100) { Seq(41679, 41682); L34(34); Seq(41675, 41678); }
    Send(41620); Send(41621); Clear(); int fee = s.Pending.Step; Console.WriteLine($"C37 {fee}"); Check(fee > 0 && fee <= 1200 && 19 * fee <= s.Pending.MaxAmount, "quote"); App(new CommercialInvest(19 * fee)); Month(); Send(41626); Fill(); Focus();

}
Gate(63977, 67442, "bd99cc2c0907e369");

{
    stage = 317;
    for (int i = 0; i < 4; i++) Order37(true, 20); Check(Pct(37, 3) == 99, "T37 seat"); for (int k = 0; k < 5; k++) { if (q.Specialty.GetSpecialtyCommodity(37, k, true) != 95) continue; int g = q.Specialty.GetSpecialtyGrade(37, k), p = (int)q.Prices.GetBuyPrice(37, 95, g), pp = (int)q.Prices.GetSellPrice(34, 95, g), qt = q.Cart.GetBuyQuota(37, k); Console.WriteLine($"COPPER {g} buy{p} sale{pp} quota{qt}"); if (qt >= 12 && p <= 1450 && pp >= 2000) Market95(95, 12); break; } while (Tick() / 48 < 1412) { RestNorth(); Focus(); }
    Check(V(37) == 39, "gate"); Seq(41679, 41682); L34(34); Focus(); L34(34); Focus(); Console.WriteLine($"K6EST {q.Schemes.PlanEstimate(3, 12)} SHIP {Load(95)} ITEM {w.Items[71].Flags}");

}
Gate(64067, 67874, "bb184b4ce29cdb14");

{
    stage = 318;
    L34(37); L34(37); Seq(41675, 41678); Focus(); Console.WriteLine($"OBS {w.Items[50].Flags} xy{w.Items[50].PosX},{w.Items[50].PosY} {w.Items[71].Flags} {Load(95)}");

}
Gate(64095, 67970, "1b898de5fd793c6e");
Exit("新陸" + Tick() / 48);
