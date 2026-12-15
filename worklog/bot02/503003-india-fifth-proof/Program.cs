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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "75500d9c42b423ff7cd8c7c22dfd6cb54db146ed31820fc2c6735c7e9f200287", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(71169)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(71169, 76470, "6824945223166dc5");
int stage = 0; void Send(int i)
{
    if (d.Ops >= 71169 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; if (line.MsgId == 100 || line.MsgId == 98 || line.MsgId == 97) Report73(); Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
    var x = src.Ops[i - 1];
    var r = d.Replay(x, true); r.Day = r.Tick / 48;
    Check(r.K == x.K && r.Ok, $"action {i} rejected {r.Reason} {VideoTape.FlowSig(s)}"); tw.Write(r);
    if (r.Act != "SailStep" || r.Tick % 48 == 0) Console.WriteLine($"OP {d.Ops} cmd{i} {r.Act}/{r.K} {r.Tick} {r.Gold} {r.FlowSig}");
}
void Report73() { var e = w.Fleets[15]; var t = w.Towns[73]; Console.WriteLine($"R73 n{d.Ops} t{Tick()} af{w.Forces[3].SeaAreaInfluence[2]} {Pct(73, 3)}/{Pct(73, 11)} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} {e.CurrentTownId}→{e.ActionTargetTownId} {e.PosX},{e.PosY} m{e.ActionOrderMode} f{e.NavigationFlags}"); }
int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id));
void Indian() { foreach (int x in new[] { 13, 14 }) { var f = w.Forces[x]; Console.WriteLine($"IND {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{(f.LeaderPersonId < 236 ? w.GetPerson(f.LeaderPersonId).TalkMark : -1)}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => w.Fleets[k].ForceId is 13 or 14)) { var f = w.Fleets[k]; Console.WriteLine($"MOBIND {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 38, 39, 40, 41, 42, 43, 44, 45, 46, 76, 77, 78, 79 }) { var t = w.Towns[j]; Console.WriteLine($"INPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 13, 14 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
void L14(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(14))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 14)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void L13(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(13))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 13)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
void RestNorth() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Month(); Check(s.Pending.Kind != PendingKind.YesNo, "pending choice"); Send(41347); Read(); State(); }
void T42() { Indian(); State(); Console.WriteLine($"T42G {Tick()} g{b.Gold} gate{V(42)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)} id28={w.Items[28].Flags}"); }
void Prices331() { int[] towns = { 42, 76, 40, 38 }; foreach (int town in towns) { var u = w.Towns[town]; for (int k = 0; k < 5; k++) { int id = q.Specialty.GetSpecialtyCommodity(town, k, true); if (id == 106) continue; int grade = q.Specialty.GetSpecialtyGrade(town, k); Console.WriteLine($"PRICE {town} slot{k} commodity{id} grade{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(town, id, grade)} quota{q.Cart.GetBuyQuota(town, k)} sale={string.Join(',', towns.Select(dst => $"{dst}:{q.Prices.GetSellPrice(dst, id, grade)}"))}"); } } }
void Info331() { var f = w.Forces[16]; Console.WriteLine($"F16 {f.TreasuryGold} leader{f.LeaderPersonId} plan{q.Ability.GetPersonStat(f.LeaderPersonId, 8, 19, 0)}"); foreach (int j in new[] { 47, 50, 51, 52, 53, 83, 84, 93 }) { var t = w.Towns[j]; Console.WriteLine($"SEAPORT {j} flag{t.TownFlags} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } }
void Report42() { T42(); foreach (int k in new[] { 3, 13, 14 }) Console.WriteLine($"POSTURE {k} {w.Forces[k].StrategicPosture[0]}/{w.Forces[k].StrategicPosture[1]} friend3 {SchemeRules.Friendship(w, k, 3)}"); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && (k.ForceB is 13 or 14))) Console.WriteLine($"POST {Tick()} F{k.ForceB} k{k.Kind} due{k.ExpireTick}"); }
void Order42(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 14) == 2 && Pct(42, 3) + qty < 100, "order range"); if (mil) { App(new EnterFacility(6)); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(6)); Clear(); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O42 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 2100 && qty * step <= s.Pending.MaxAmount && b.Gold >= 100000 + step * qty, "T42 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Report42(); Check(Pct(42, 3) > 0, "lost seat"); }
void Declare13() { Send(41138); Clear(); Check(VideoTape.FlowSig(s).Contains("GuildMenu"), "first story"); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(13))); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Report42(); var declaration = w.SchemeSlots.Single(z => z.ForceA == 3 && z.ForceB == 13 && z.Kind == 4); int endday = (int)declaration.ExpireTick / 48; Console.WriteLine($"DUE4 {declaration.ExpireTick} last {endday}"); }
void Order40(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 13) == 2 && Pct(40, 3) + qty < 100, "order range"); if (mil) { App(new EnterFacility(6)); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(6)); Clear(); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O40 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 2100 && qty * step <= s.Pending.MaxAmount && b.Gold >= 22000 + step * qty, "T40 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Report42(); Check(Pct(40, 3) > 0, "lost seat"); }
void Report40() { Report42(); Prices331(); Console.WriteLine($"T40G {Tick()} {V(40)} gold{b.Gold} C{q.Schemes.Scheming()}"); }
void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
void Order38(bool mil, int qty) { Check(qty > 0 && qty <= 20 && SchemeRules.State(w, 3, 13) == 2 && Pct(38, 3) + qty < 100, "order range"); if (mil) { App(new EnterFacility(6)); Clear(); Send(41628); Clear(); } else { App(new EnterFacility(6)); Clear(); Send(41621); Clear(); } int step = s.Pending.Step; Console.WriteLine($"O38 {Tick()} {mil} price{step} x{qty} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 2100 && qty * step <= s.Pending.MaxAmount && b.Gold >= (mil ? 3000 : 0) + step * qty, "T38 price"); App(new CommercialInvest(step * qty)); Month(); Send(mil ? 41632 : 41626); Report42(); Check(Pct(38, 3) > 0, "lost seat"); }
void Sell34(int id) { Check((w.Items[id].Flags & 4) != 0, "stock"); App(new EnterFacility(5)); Clear(); if (s.Pending.Screen == ScreenId.TownSceneView) { App(new EnterFacility(5)); Clear(); } Check(s.Pending.Screen == ScreenId.GuildMenu, "guild"); App(new SelectGuildMenu(1)); Clear(); App(new SelectItemSlot(id)); Clear(); Console.WriteLine($"SALE #{id} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1274, "quote"); Send(41618); Clear(); State(); if (s.Pending.Screen == ScreenId.ItemSelectView) { App(new CancelItemSelect()); Clear(); } App(new SelectGuildMenu(5)); Clear(); State(); Check((w.Items[id].Flags & 4) == 0, "sale"); }
void SellFish() { Check(Load(5) == 12, "cargo"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); for (int i = 0; i <= 4; i++) { if (s.Screen.Trading!.SelectedShipSlot != i) App(new SelectShip(i)); App(new SellAll()); } Console.WriteLine($"TOTAL38 {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome > 2556, "price"); App(new ConfirmTrade()); Month(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) { Send(41618); Month(); } Check(Load(5) == 0, "inventory"); App(new SelectTradeMenu(3)); Clear(); Report42(); }
void Macro347() { foreach (int x in new[] { 13, 14, 15, 16, 17 }) { var f = w.Forces[x]; Console.WriteLine($"IND {x} g{f.TreasuryGold} cap{f.CapitalTownId} friend{SchemeRules.Friendship(w, x, 3)} stance{f.StrategicPosture[0]}/{f.StrategicPosture[1]} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{(f.LeaderPersonId < 236 ? w.GetPerson(f.LeaderPersonId).TalkMark : -1)}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => w.Fleets[k].ForceId is >= 13 and <= 17)) { var f = w.Fleets[k]; Console.WriteLine($"MOBIND {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in Enumerable.Range(38, 23).Concat(Enumerable.Range(76, 10)).Append(93)) { var t = w.Towns[j]; Console.WriteLine($"INPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 13, 14, 15, 16, 17 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); Console.WriteLine($"MACRO {Tick()} {X()},{Y()} acc3={q.Ability.CalcAccountingCap(3)} i168={w.Items[168].Flags} i178={w.Items[178].Flags} i186={w.Items[186].Flags}"); }
void Guild38() { Console.WriteLine($"GUILD38 {Tick()} V{V(38)} staff{q.Ability.GetPersonStat(3, 8, 19, 0)} list {string.Join(',', q.Guild.OwnedItems().Select(i => $"{i}:{q.Guild.BasePrice(i)}"))} requests {string.Join(',', q.Requests.ListRows(38).Select(z => $"{z.Kind}:{z.Label}"))}"); }
void BuyEight(int cid, int qty) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"SHOP {string.Join('|', tr.Offers)}"); var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Price <= 488 && r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } Check(left == 0 && s.Screen.Trading!.TotalExpense == qty * r.Price, "amount"); App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == cid)) == qty, "inventory"); State(); }
void SellEight() { Check(Load(8) == 12, "cargo"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); for (int i = 0; i <= 4; i++) { if (s.Screen.Trading!.SelectedShipSlot != i) App(new SelectShip(i)); App(new SellAll()); } Console.WriteLine($"TOTAL40 {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome > 5340, "price"); App(new ConfirmTrade()); Month(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) { Send(41618); Month(); } Check(Load(8) == 0, "inventory"); App(new SelectTradeMenu(3)); Clear(); Report42(); }
void Add40(int qty) { Check(qty > 0 && qty <= 20 && b.CurrentTown == 40 && SchemeRules.State(w, 3, 13) == 2 && Pct(40, 3) + qty <= 99, "range"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); int step = s.Pending.Step; Console.WriteLine($"ADD40 {Tick()} {qty}x{step}"); Check(step == 1899 && qty * step <= s.Pending.MaxAmount && b.Gold >= 18000 + qty * step, "T40 price"); App(new CommercialInvest(step * qty)); Month(); App(new SelectTradeMenu(3)); Clear(); Report42(); }
void BuyMix40() { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"MIX {string.Join('|', tr.Offers)}"); var r = tr.Offers.Single(a => a.CommodityId == 54); var u = tr.Offers.Single(a => a.CommodityId == 12); Check(r.Price <= 522 && u.Price <= 756 && r.Remaining + u.Remaining >= 12, "quota"); int left = 12, high = Math.Min(12, (int)r.Remaining); foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(12 - left < high ? r.OfferRow : u.OfferRow)); } Check(left == 0 && s.Screen.Trading!.TotalExpense == high * r.Price + (12 - high) * u.Price, "amount"); App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); Check(Load(54) == high && Load(12) == 12 - high, "inventory"); State(); }
void Cert151() { Report42(); Console.WriteLine($"EVID {d.Ops} t{Tick()} E116={s.PlayedEvents.Contains(116)} E117={s.PlayedEvents.Contains(117)} #177={w.Items[177].Flags} #184={w.Items[184].Flags} #158={w.Items[158].Flags} #151={w.Items[151].Flags} loc{w.Items[151].PosX},{w.Items[151].PosY}"); }
void Sell54() { Check(Load(54) == 12, "cargo"); App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); for (int i = 0; i <= 4; i++) { if (s.Screen.Trading!.SelectedShipSlot != i) App(new SelectShip(i)); App(new SellAll()); } Console.WriteLine($"TOTAL42 {s.Screen.Trading!.TotalIncome}"); Check(s.Screen.Trading!.TotalIncome > 5324, "price"); App(new ConfirmTrade()); Month(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) { Send(41618); Month(); } Check(Load(54) == 0, "inventory"); App(new SelectTradeMenu(3)); Clear(); Report42(); }
void Buy56(int cid, int qty) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"SHOP {string.Join('|', tr.Offers)}"); var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Price <= 1550 && r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } Check(left == 0 && s.Screen.Trading!.TotalExpense == qty * r.Price, "amount"); App(new ConfirmTrade()); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId is 18 or 893) Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == cid)) == qty, "inventory"); State(); }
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
        if (f.ForceId == 13 && f.ActionOrderMode != 6 && z <= 135 && SchemeRules.State(w, 3, 13) == 2) throw new Exception("F13 close " + i); if (i == 15 && z <= 160) throw new Exception("F11 gate"); if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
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
            Month(); Safe(); if (Tick() == 76127) State(); if (Tick() == 75695) { State(); Console.WriteLine($"D1576end {w.Items[stage >= 357 ? 151 : 126].Flags}"); }
            if (port == 41) Check(Pct(41, 13) < 100, "T41 closed"); if (port == 38) Check(Pct(38, 13) < 100, "T38 closed"); if (port == 40) { Check(Pct(40, 13) < 100, "T40 closed"); if (Tick() % 24 == 0) { var f = w.Fleets[34]; Console.WriteLine($"TRACK34 {Tick()} {f.PosX},{f.PosY} m{f.ActionOrderMode} target{f.ActionTargetTownId} T76:{Pct(76, 3)}/{Pct(76, 13)} IN{w.Forces[3].SeaAreaInfluence[3]}"); } }
            if (Tick() % 48 == 0) { var a = w.Fleets[18]; Console.WriteLine($"F14MOVE {Tick()} {a.PosX},{a.PosY} rel{SchemeRules.State(w, 3, 14)} m{a.ActionOrderMode}→{a.ActionTargetTownId} T76 share{Pct(76, 3)}/{Pct(76, 13)}"); }
            if (port == 76 && Tick() >= 73680 && SchemeRules.State(w, 3, 14) == 2) throw new Exception("west hold"); if (port == 76) Check(Pct(76, 13) < 100, "T76 full"); if (Tick() == 68592 || Tick() == 68593) { foreach (int k in new[] { 16, 27 }) { var a = w.Fleets[k]; Console.WriteLine($"D1429 {k} {a.PosX},{a.PosY} m{a.ActionOrderMode}→{a.ActionTargetTownId} T37:{Pct(37, 12)} g{b.Gold}"); } }
            if (port == 34 && Math.Max(Math.Abs(w.TownStatics[34].MapX - X()), Math.Abs(w.TownStatics[34].MapY - Y())) < 171) Check(Pct(34, 12) < 100, "T34 closed"); if (Tick() == 64224 || Tick() == 64223) { var t36 = w.Towns[36]; Console.WriteLine($"D1338 {Tick()} g{b.Gold} AF{w.Forces[3].SeaAreaInfluence[2]} T36={Pct(36, 3)}/{Pct(36, 12)} C{t36.EconomyDev} M{t36.MilitaryDev} F16 {w.Fleets[16].ActionOrderMode}→{w.Fleets[16].ActionTargetTownId} F27 {w.Fleets[27].ActionOrderMode}→{w.Fleets[27].ActionTargetTownId}"); }
            if (Tick() % 48 == 0) Console.WriteLine($"T34NOW {Tick()} F12 {Pct(34, 12)} F11T29 {Pct(29, 11)} P15 {w.Fleets[15].PosX},{w.Fleets[15].PosY} p16 {w.Fleets[16].PosX},{w.Fleets[16].PosY} p27 {w.Fleets[27].PosX},{w.Fleets[27].PosY}"); if (Tick() == 53499) { State(); double q1 = Math.Sqrt(Math.Pow(X() - 19424, 2) + Math.Pow(Y() - 4552, 2)); Console.WriteLine($"SIX {Tick()} range{q1}"); if (X() >= 19424 && q1 > 125) throw new Exception("D6 gate"); }
            if (Tick() % 48 == 0) { ProxyLog(); State(); Console.WriteLine($"DAWN {Tick()} T29={Pct(29, 11)} #15 {w.Fleets[15].PosX},{w.Fleets[15].PosY} to{w.Fleets[15].ActionTargetTownId}"); }
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                if (s.Pending.MsgId == 72 && port == -1) { Send(5953); Clear(); continue; }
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
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea"); if (port == -1 && (w.Items[stage >= 357 ? 151 : 126].Flags & 3) == 1 && Math.Sqrt(Math.Pow(X() - w.Items[stage >= 357 ? 151 : 126].PosX, 2) + Math.Pow(Y() - w.Items[stage >= 357 ? 151 : 126].PosY, 2)) <= q.SeaSearch.Radius() - 1) return;
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); Check(startdist - dist >= 160 || dist < 160, "slow sailing"); tstart = Tick(); startdist = dist; }
            if (dist <= pt.range || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > 48) { if (stage == 352 && Tick() == 77187) return; throw new Exception("no progress"); }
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
    stage = 350;
    foreach (int id in new[] { 164, 165, 172 }) Sell34(id); BuyEight(8, 12); Fill(); while (Tick() / 48 < 1597) { RestNorth(); Report42(); }
    Seq(41679, 41682); for (int i = 0; i < 5; i++) { Console.WriteLine($"NOW38 {Tick()} V{V(38)}/{q.Schemes.Scheming()}"); if (V(38) >= q.Schemes.Scheming()) break; Check(b.Gold >= 16000, "cash"); L13(i == 0 ? 41 : 39); Report42(); }
    Seq(41675, 41678); Fleet(); Prices331(); Report42();

}
Gate(71309, 76854, "14fa9a874e96bf72");

{
    stage = 351;
    Order38(true, 11); Check(b.Gold >= 3000 && Pct(38, 3) == 51, "T38 military"); Leave(); Go(-1, 1607, (25440, 6832, 10, false), (25781, 7076, 10, false), (25960, 7080, 10, false)); Report42();

}
Gate(71427, 76992, "5f16f5e2d3c29d90");

{
    stage = 352;
    App(new ToggleAnchor(true)); while (Tick() < 77088) { Safe(); Send(41615); Month(); Safe(); }
    Report42(); Check(Pct(41, 13) < 100, "T41 unopened"); Check(Math.Max(Math.Abs(w.Fleets[5].PosX - 26512), Math.Abs(w.Fleets[5].PosY - 7364)) > 455, "T40 approach"); App(new ToggleAnchor(false)); Go(40, 1612, (26232, 7064, 8, false), (26280, 7048, 6, true), (26376, 7192, 10, false), (26512, 7364, 1, false));
}
Gate(71717, 77187, "ac136abb0d41133d");

{
    stage = 353;
    Report42(); Go(40, 1613, (26312, 7112, 8, true), (26376, 7192, 10, true), (26512, 7364, 1, false)); Check(b.CurrentTown == 40, "T40"); Report42(); SellEight(); while (Tick() / 48 < 1611) { RestNorth(); Report42(); }
    Prices331(); Report42();

}
Gate(71853, 77361, "236730d038de7eff");

{
    stage = 354;
    Add40(20); Add40(99 - Pct(40, 3)); Prices331(); BuyMix40(); Fill(); Report42(); Fleet();

}
Gate(71898, 77505, "b2038aac2078c53f");

{
    stage = 355;
    Leave(); Go(42, 1631, (26536, 7352, 6, true), (28436, 8840, 1, false)); Check(b.CurrentTown == 42, "T42"); Cert151(); App(new EnterFacility(4)); Month(); Cert151();
}
Gate(72318, 77802, "12f1792b8f16c59e");

{
    stage = 356;
    Send(41694); App(new EnterFacility(8)); Month(); Cert151(); if (s.Pending.Screen == ScreenId.InnMenu) Send(41347); Check(s.PlayedEvents.Contains(117) && s.Pending.Screen == ScreenId.TownSceneView, "E117"); Prices331(); Sell54(); Cert151(); Console.WriteLine($"T42gate {V(42)}"); if ((w.Items[151].Flags & 3) == 1 && s.PlayedEvents.Contains(117)) { Buy56(56, 12); Fill(); Cert151(); Fleet(); }

}
Gate(72373, 77898, "9a235e699cd624d9");

{
    stage = 357;
    Leave(); Go(-1, 1640, (25624, 8360, 8, false), (25608, 8345, 3, true)); Find(151); Cert151(); foreach (int id in new[] { 149, 154, 148, 150, 151 }) { Console.WriteLine($"OWN {id}:{w.Items[id].Flags}"); Check((w.Items[id].Flags & 4) != 0, "proof"); }
    Prices331(); Fleet();

}
Gate(72758, 78253, "a5667dbeb2c716e8");
Exit("新陸" + Tick() / 48);
