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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "a20bad834b335a64fa718f4b5e93c0caaf8be4e4e33b5aa1f4296b33affcae23", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(52197)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(52197, 51439, "dddeaf198d59ef9d");
void Send(int i)
{
    if (d.Ops >= 52197 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
void Safe()
{
    Check(!q.Sailing.IsAutoSailing, "automatic");
    for (int i = 0; i < w.Fleets.Length; i++)
    {
        var f = w.Fleets[i]; if (i == w.PlayerFleetId || (f.NavigationFlags & 1) != 0 || f.ShipInstanceIds[0] >= w.Ships.Length) continue;
        int z = Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y()));
        if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= (d.Ops >= 53741 ? 35 : 25) && b.PlayerShips.Sum(a => a.Food) >= (d.Ops >= 53741 ? 35 : 25) && b.PlayerShips.Sum(a => a.Durability) >= (d.Ops >= 53741 ? 175 : 85) && w.MobileShips.Take(d.Ops >= 53741 ? 5 : 2).Sum(a => a.Durability) >= (d.Ops >= 53741 ? 175 : 85) && ShipyardRules.FigureheadOf(w.Ships[8]) == 114, "supply or damage");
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
            Month(); Safe(); if (Tick() % 48 == 0) { ProxyLog(); State(); var f5 = w.Fleets[9]; Console.WriteLine($"OSLOD {Tick()} T8F5={Pct(8, 5)} T7gate={V(7)} T9gate={V(9)} #9{f5.PosX},{f5.PosY} {f5.CurrentTownId}→{f5.ActionTargetTownId} m{f5.ActionOrderMode} f{f5.NavigationFlags}"); }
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
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); Check(startdist - dist >= (d.Ops >= 53741 ? 160 : 200) || dist < (d.Ops >= 53741 ? 160 : 200), "slow sailing"); tstart = Tick(); startdist = dist; }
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
    Go(-1, 1088, (22576, 3512, 6, true), (22576, 3504, 6, true), (22552, 3448, 7, true), (22528, 3416, 8, false), (22280, 3288, 9, false), (22024, 3040, 7, false)); Find(32); State(); Go(7, 1088, (22144, 3376, 8, false), (22088, 3416, 7, true), (22072, 3432, 1, true)); State(); Check(b.CurrentTown == 7 && (w.Items[32].Flags & 4) != 0, "stock"); Fill(); App(new EnterFacility(5)); Clear(); Check(s.Pending.Screen == ScreenId.GuildMenu, "guild"); App(new SelectGuildMenu(1)); Clear(); App(new SelectItemSlot(32)); Clear(); Console.WriteLine($"SALE #{32} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1274, "quote"); Send(41618); Clear(); State(); if (s.Pending.Screen == ScreenId.ItemSelectView) { App(new CancelItemSelect()); Clear(); }
    App(new SelectGuildMenu(5)); Clear(); State(); West(); void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    F5Log(); Console.WriteLine($"FOCUS day{Tick() / 48} F5name{q.Schemes.ForceName(5)} F5N={w.Forces[5].SeaAreaInfluence[0]} N={w.Forces[3].SeaAreaInfluence[0]} P3acc={q.Ability.CalcAccountingCap(3)} P3s={q.Ability.GetPersonStat(3, 8, 19, 0)} gate7,9={V(7)},{V(9)}");
}
Gate(52801, 51919, "50786bef9a35ec31");

{
    void Clerk() { var a3 = w.GetPerson(3); Console.WriteLine($"P3 {Tick()} {a3.SeaExp}+{a3.TradeExp} LV{AbilityRules.ExpLevel(a3.SeaExp)}+{AbilityRules.ExpLevel(a3.TradeExp)} {a3.Stats[3]}/{a3.Stats[4]} mod{AbilityRules.ModStat(a3, 3)}/{AbilityRules.ModStat(a3, 4)} type{a3.PersonType} state{a3.State} acc{q.Ability.CalcAccountingCap(3)} permit19={q.Deck.CheckPlace(3, q.Deck.RoomTypeOf(19)).Ok} fatigue{b.PlayerFleet.Fatigue} V7={V(7)}"); foreach (var sh in b.PlayerShips) Console.WriteLine($"HOLD {Array.IndexOf(w.Ships, sh)} figure={ShipyardRules.FigureheadOf(sh)} cargo={sh.RoomTypes.Count(z => z == 10)} free={sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == 106)} rooms={string.Join(',', sh.RoomTypes)}"); }
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(5))); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 5)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    Clerk(); for (int i = 0; i < 4; i++) { Sleep(); Clerk(); }
    Seq(41679, 41682); for (int i = 0; i < 4; i++) { Ln(8); Clerk(); }
    Seq(41675, 41678); State(); F5Log(); Console.WriteLine($"FOCUS day{Tick() / 48} F5name{q.Schemes.ForceName(5)} F5N={w.Forces[5].SeaAreaInfluence[0]} N={w.Forces[3].SeaAreaInfluence[0]} P3acc={q.Ability.CalcAccountingCap(3)} P3s={q.Ability.GetPersonStat(3, 8, 19, 0)} gate7,9={V(7)},{V(9)}");
}
Gate(52881, 52303, "f736451811bf777b");

{
    void Clerk() { var a3 = w.GetPerson(3); Console.WriteLine($"P3 {Tick()} {a3.SeaExp}+{a3.TradeExp} REAL LV{AbilityRules.ExpLevel(a3.SeaExp)}+{AbilityRules.ExpLevel(a3.TradeExp)} {a3.Stats[3]}/{a3.Stats[4]} mod{AbilityRules.ModStat(a3, 3)}/{AbilityRules.ModStat(a3, 4)} type{a3.PersonType} state{a3.State} acc{q.Ability.CalcAccountingCap(3)} permit19={q.Deck.CheckPlace(3, q.Deck.RoomTypeOf(19)).Ok} fatigue{b.PlayerFleet.Fatigue} V7={V(7)}"); foreach (var sh in b.PlayerShips) Console.WriteLine($"HOLD {Array.IndexOf(w.Ships, sh)} figure={ShipyardRules.FigureheadOf(sh)} cargo={sh.RoomTypes.Count(z => z == 10)} free={sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == 106)} rooms={string.Join(',', sh.RoomTypes)}"); }
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    Clerk(); Leave(); Go(8, 1103, (22144, 3376, 6, true), (22288, 3576, 8, false), (22272, 3728, 9, false), (21688, 3904, 9, false), (21440, 3896, 8, false), (21411, 3840, 7, true), (21408, 3784, 7, true), (21384, 3752, 7, true), (21200, 3552, 9, false), (21176, 3416, 1, true)); Check(b.CurrentTown == 8, "T8"); State(); Clerk(); F5Log();
}
Gate(53453, 52748, "d7e983b664d4f106");

{
    void Clerk() { var a3 = w.GetPerson(3); Console.WriteLine($"P3 {Tick()} {a3.SeaExp}+{a3.TradeExp} REAL LV{AbilityRules.ExpLevel(a3.SeaExp)}+{AbilityRules.ExpLevel(a3.TradeExp)} {a3.Stats[3]}/{a3.Stats[4]} mod{AbilityRules.ModStat(a3, 3)}/{AbilityRules.ModStat(a3, 4)} type{a3.PersonType} state{a3.State} acc{q.Ability.CalcAccountingCap(3)} permit19={q.Deck.CheckPlace(3, q.Deck.RoomTypeOf(19)).Ok} fatigue{b.PlayerFleet.Fatigue} V7={V(7)}"); foreach (var sh in b.PlayerShips) Console.WriteLine($"HOLD {Array.IndexOf(w.Ships, sh)} figure={ShipyardRules.FigureheadOf(sh)} cargo={sh.RoomTypes.Count(z => z == 10)} free={sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == 106)} rooms={string.Join(',', sh.RoomTypes)}"); }
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    void Watch8() { State(); Clerk(); F5Log(); foreach (int j in new[] { 0, 7, 8, 9, 13, 15 }) Console.WriteLine($"VPORT {j} {V(j)}"); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 5)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    Check(b.CurrentTown == 8 && Pct(8, 5) == 84 && Pct(8, 3) == 0, "arrived"); int qty = q.Ability.CalcAccountingCap(3) >= 160 ? 1 : 13; App(new EnterFacility(6)); Clear(); Send(41621); Clear(); int fee = s.Pending.Step; Console.WriteLine($"ENTRY {fee} × {qty} max{s.Pending.MaxAmount}"); Check(fee > 0 && fee * qty <= s.Pending.MaxAmount, "quote"); App(new CommercialInvest(fee * qty)); Month(); Send(41626); Watch8();
}
Gate(53464, 52796, "b429d87677293692");

{
    void Clerk() { var a3 = w.GetPerson(3); Console.WriteLine($"P3 {Tick()} {a3.SeaExp}+{a3.TradeExp} REAL LV{AbilityRules.ExpLevel(a3.SeaExp)}+{AbilityRules.ExpLevel(a3.TradeExp)} {a3.Stats[3]}/{a3.Stats[4]} mod{AbilityRules.ModStat(a3, 3)}/{AbilityRules.ModStat(a3, 4)} type{a3.PersonType} state{a3.State} acc{q.Ability.CalcAccountingCap(3)} permit19={q.Deck.CheckPlace(3, q.Deck.RoomTypeOf(19)).Ok} fatigue{b.PlayerFleet.Fatigue} V7={V(7)}"); foreach (var sh in b.PlayerShips) Console.WriteLine($"HOLD {Array.IndexOf(w.Ships, sh)} figure={ShipyardRules.FigureheadOf(sh)} cargo={sh.RoomTypes.Count(z => z == 10)} free={sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == 106)} rooms={string.Join(',', sh.RoomTypes)}"); }
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    void Watch8() { State(); Clerk(); F5Log(); foreach (int j in new[] { 0, 7, 8, 9, 13, 15 }) Console.WriteLine($"VPORT {j} {V(j)}"); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 5)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    void Market(int cid, int qty) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"SHOP {string.Join('|', tr.Offers)}"); var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } Check(left == 0 && s.Screen.Trading!.TotalExpense == qty * r.Price, "amount"); App(new ConfirmTrade()); Clear(); }
    Market(93, 5);
}
Gate(53474, 52796, "2eff0aec7d186b67");

{
    void Clerk() { var a3 = w.GetPerson(3); Console.WriteLine($"P3 {Tick()} {a3.SeaExp}+{a3.TradeExp} REAL LV{AbilityRules.ExpLevel(a3.SeaExp)}+{AbilityRules.ExpLevel(a3.TradeExp)} {a3.Stats[3]}/{a3.Stats[4]} mod{AbilityRules.ModStat(a3, 3)}/{AbilityRules.ModStat(a3, 4)} type{a3.PersonType} state{a3.State} acc{q.Ability.CalcAccountingCap(3)} permit19={q.Deck.CheckPlace(3, q.Deck.RoomTypeOf(19)).Ok} fatigue{b.PlayerFleet.Fatigue} V7={V(7)}"); foreach (var sh in b.PlayerShips) Console.WriteLine($"HOLD {Array.IndexOf(w.Ships, sh)} figure={ShipyardRules.FigureheadOf(sh)} cargo={sh.RoomTypes.Count(z => z == 10)} free={sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == 106)} rooms={string.Join(',', sh.RoomTypes)}"); }
    void F5Log() { var oslo = w.Towns[8]; Console.WriteLine($"OSLO E124 {s.PlayedEvents.Contains(124)} E125 {s.PlayedEvents.Contains(125)} E126 {s.PlayedEvents.Contains(126)} T8 pools{oslo.EconomyInvestAccum}/{oslo.MilitaryInvestAccum} F5={w.Forces[5].TreasuryGold}"); foreach (int i in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ForceId == 5)) { var f = w.Fleets[i]; Console.WriteLine($"F5MOV {i} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 0, 2, 8, 9, 13, 15 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } } }
    void Watch8() { State(); Clerk(); F5Log(); foreach (int j in new[] { 0, 7, 8, 9, 13, 15 }) Console.WriteLine($"VPORT {j} {V(j)}"); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 5)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    void Yard(int town) { Console.WriteLine($"YARD T{town} f={w.Towns[town].MarketFlag}"); foreach (var spec in q.Shipyard.BuildableSpecs(town, 4)) Console.WriteLine($"PRICE {town} {spec.Id} {spec.Name} {q.Shipyard.AdjustShipPriceByMarket(town, q.Shipyard.NewShipBasePrice(spec))}"); foreach (var sh in b.PlayerShips) Console.WriteLine($"LOAD {Array.IndexOf(w.Ships, sh)}: {string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); }
    Console.WriteLine($"QUESTION {s.Pending.MsgId}"); Check(s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 18, "transaction"); Send(41618); Month(); State(); if (s.Pending.Screen == ScreenId.TradingView) { App(new ConfirmTrade()); Clear(); }
    if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 893) Send(41618); Month(); Check(s.Pending.Screen != ScreenId.TradingView && s.Pending.Kind != PendingKind.YesNo, "confirm"); App(new SelectTradeMenu(3)); Clear(); Check(b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == 93)) == 5, "inventory"); Watch8(); Fill(); Leave(); Go(0, 1111, (20536, 3976, 10, false), (20137, 4278, 1, false)); Watch8(); Yard(0);
}
Gate(53673, 53019, "8287308707f53b91");

{
    void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
    int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id)); void Buy0() { var before = b.Gold; App(new SelectShipyardBuyMenu(0)); Clear(); var list = q.Shipyard.StandardShipChoices(0).ToList(); int row = list.FindIndex(z => z.ShipTypeId == 0); Check(row >= 0 && list[row].Price == 1500, "offer"); App(new SelectShipSlot(row)); Clear(); Check(s.Pending.MsgId == 257, "buy"); Send(41618); Clear(); App(new ConfirmShipName()); Clear(); Check(s.Pending.MsgId == 310, "name"); Send(41618); Clear(); Fleet(); Check(b.Gold + 1500 == before && b.PlayerShips.Last().RoomTypes.Count(z => z == 10) == 2 && b.PlayerShips.Last().RoomTypes.Count(z => z == 9) == 1, "actual price or slots"); }
    Check(Load(93) == 5, "cargo"); App(new EnterFacility(2)); Clear(); App(new SelectShipyardMenu(0)); Clear(); for (int i = 0; i < 3; i++) Buy0(); App(new SelectShipyardBuyMenu(2)); Clear(); App(new SelectShipyardMenu(3)); Clear(); App(new SelectShipSlot(0)); Clear(); for (int a = 0; a < 4 && s.Screen.Remodel!.Rooms[9] != 10; a++) App(new RemodelAction(9)); var v = s.Screen.Remodel!; Console.WriteLine($"R {v.Cost} {v.Days} {string.Join(',', v.Rooms)}"); Check(v.Cost == 0 && v.Days == 2 && v.Rooms.Count(z => z == 10) == 4 && v.Rooms.Count(z => z == 9) == 3, "quote"); App(new ConfirmRemodel()); Clear(); if (s.Pending.MsgId == 1467) { Send(41618); Clear(); }
    Fleet(); Check(Load(93) == 5 && ShipyardRules.FigureheadOf(w.Ships[8]) == 114 && b.PlayerShips.Sum(sh => sh.RoomTypes.Count(z => z == 10)) == 12, "remodel"); App(new SelectShipSlot(-1)); Clear(); App(new SelectShipyardMenu(5)); Clear(); App(new EnterFacility(4)); Clear(); App(new SelectTavernMenu(2)); Clear(); if (s.Pending.Kind == PendingKind.YesNo) { Console.WriteLine($"HIRE {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId is >= 1040 and <= 1065 or >= 1200 and <= 1240, "ask"); Send(41618); Clear(); State(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId >= 1214) { Send(5953); Clear(); } }
    int people = s.Screen.CrewAlloc!.Target; Console.WriteLine($"TOTAL {people}"); Check(people >= 70, "need 70"); int[] sizes = { 30, 10, 10, 10, 10 }; for (int k = 0; k < 5; k++) App(new AdjustCrewAlloc(k, sizes[k])); App(new ConfirmCrewAlloc()); Clear(); if (s.Pending.MsgId is >= 77 and <= 82) { Send(41618); Clear(); }
    App(new SelectTavernMenu(4)); Clear(); Fleet(); Check(b.PlayerShips.All(z => q.Ships.RequiredCrew(z) <= z.SailorCount), "crew");
}
Gate(53716, 53163, "486a0bc66b6d4a98");

{
    void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
    int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id)); void Africa() { Fleet(); foreach (int x in new[] { 11, 12 }) { var f = w.Forces[x]; Console.WriteLine($"AF {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{w.GetPerson(f.LeaderPersonId).TalkMark}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => k == 15 || w.Fleets[k].ForceId is 11 or 12)) { var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75 }) { var t = w.Towns[j]; Console.WriteLine($"AFPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 11, 12 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
    App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(0)); Clear(); var tr = s.Screen.Trading!; Console.WriteLine($"SHOP {string.Join('|', tr.Offers)}"); uint total = 0; foreach (var (cid, qty) in new[] { (90, 5), (91, 2) }) { var r = tr.Offers.Single(a => a.CommodityId == cid); Check(r.Remaining >= qty, "quota"); int left = qty; foreach (var sh in tr.Ships.Where(z => z.HasShip)) { if (left == 0) break; if (s.Screen.Trading!.SelectedShipSlot != sh.ShipSlot) App(new SelectShip(sh.ShipSlot)); int free = s.Screen.Trading!.CargoSlots.Count(z => z.IsRoom && z.CommodityId == null); for (int i = 0; i < free && left > 0; i++, left--) App(new BuySpecialty(r.OfferRow)); } total += (uint)qty * r.Price; Check(left == 0 && s.Screen.Trading!.TotalExpense == total, "amount"); }
    App(new ConfirmTrade()); Clear(); Console.WriteLine($"ASK {s.Pending.MsgId} {s.Screen.YesNo?.Text}"); Check(s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 18, "transaction"); Send(41618); Month(); App(new SelectTradeMenu(3)); Clear(); Check(Load(93) == 5 && Load(90) == 5 && Load(91) == 2, "inventory"); Fill(); Africa();
}
Gate(53741, 53211, "052220dfbab6b46c");

{
    void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
    int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id)); void Africa() { Fleet(); foreach (int x in new[] { 11, 12 }) { var f = w.Forces[x]; Console.WriteLine($"AF {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{w.GetPerson(f.LeaderPersonId).TalkMark}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => k == 15 || w.Fleets[k].ForceId is 11 or 12)) { var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75 }) { var t = w.Towns[j]; Console.WriteLine($"AFPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 11, 12 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
    Check(Load(93) == 5 && Load(90) == 5 && Load(91) == 2, "load"); Leave(); Go(-1, 1145, (20172, 4272, 7, true), (20176, 4312, 7, true), (20064, 4392, 8, false), (19784, 4448, 10, false), (19424, 4552, 10, false)); Fleet(); var supply = b.PlayerShips.Sum(a => Math.Min(a.Water, a.Food)); Console.WriteLine($"LEFT {supply} dt{Tick() - 53211}"); try { if (4200.0 / (supply / 7 - 5) * (Tick() - 53211) < 48 * 770) Go(32, 1170, (18688, 5368, 14, false), (18000, 7624, 13, false), (18016, 8336, 8, false), (18056, 8376, 1, false)); } catch (Exception e) when (e.Message == "no progress") { Console.WriteLine(e.Message); }
    Africa();
}
Gate(54454, 53789, "fc85e2422df324a1");

{
    void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
    int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id)); void Africa() { Fleet(); foreach (int x in new[] { 11, 12 }) { var f = w.Forces[x]; Console.WriteLine($"AF {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{w.GetPerson(f.LeaderPersonId).TalkMark}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => k == 15 || w.Fleets[k].ForceId is 11 or 12)) { var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75 }) { var t = w.Towns[j]; Console.WriteLine($"AFPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 11, 12 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
    Go(32, 1170, (18216, 6844, 8, true), (18216, 6952, 9, true), (18000, 7624, 12, false), (18016, 8336, 9, false), (18056, 8376, 1, false)); Africa();
}
Gate(54786, 54044, "79cbacd799877475");

{
    void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
    int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id)); void Africa() { Fleet(); foreach (int x in new[] { 11, 12 }) { var f = w.Forces[x]; Console.WriteLine($"AF {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{w.GetPerson(f.LeaderPersonId).TalkMark}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => k == 15 || w.Fleets[k].ForceId is 11 or 12)) { var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75 }) { var t = w.Towns[j]; Console.WriteLine($"AFPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 11, 12 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
    Check(b.CurrentTown == 32 && Load(93) == 5 && Load(90) == 5 && Load(91) == 2, "T32"); Fill(); if (w.GetPerson(46).TalkMark == 0) { App(new EnterFacility(4)); Clear(); if (s.Pending.Screen == ScreenId.TavernMenu) { App(new SelectTavernMenu(0)); Clear(); if (s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 64) { Send(5953); Clear(); } if (s.Pending.Screen == ScreenId.TavernMenu) { App(new SelectTavernMenu(4)); Clear(); } } }
    Africa(); Console.WriteLine($"T32 door{V(32)} E66 {s.PlayedEvents.Contains(66)} mark{w.GetPerson(46).TalkMark} p3{q.Ability.GetPersonStat(3, 8, 19, 0)} T70{Pct(70, 3)}");
}
Gate(54795, 54044, "1b5ac2cefa64b03d");

{
    void Fleet() { State(); foreach (var sh in b.PlayerShips) Console.WriteLine($"CARRY {Array.IndexOf(w.Ships, sh)} type{sh.ShipTypeId} cap{sh.CaptainPersonId} crew{sh.SailorCount} required{q.Ships.RequiredCrew(sh)} max{q.Ships.MaxCrewCapacity(sh)} stores{sh.RoomTypes.Count(z => z == 9) * 50} cargo{sh.RoomTypes.Count(z => z == 10)} load{string.Join(',', sh.CargoSlots.Select(z => z.CommodityId))}"); Console.WriteLine($"OFFICERS {string.Join(',', w.FlagshipCabinPersonIds)}"); }
    int Load(int id) => b.PlayerShips.Sum(sh => sh.CargoSlots.Take(sh.RoomTypes.Count(z => z == 10)).Count(z => z.CommodityId == id)); void Africa() { Fleet(); foreach (int x in new[] { 11, 12 }) { var f = w.Forces[x]; Console.WriteLine($"AF {x} g{f.TreasuryGold} cap{f.CapitalTownId} rel{SchemeRules.State(w, 3, x)} leader{f.LeaderPersonId} talk{w.GetPerson(f.LeaderPersonId).TalkMark}"); } foreach (int k in Enumerable.Range(0, w.Fleets.Length).Where(k => k == 15 || w.Fleets[k].ForceId is 11 or 12)) { var f = w.Fleets[k]; Console.WriteLine($"MOB {k} f{f.ForceId} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}"); } foreach (int j in new[] { 29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75 }) { var t = w.Towns[j]; Console.WriteLine($"AFPORT {j} flag{t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j, 0)}/{q.Palace.MilitaryStep(j)} {string.Join(',', t.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); } foreach (int j in new[] { 3, 11, 12 }) Console.WriteLine($"INFL {j} {string.Join(',', w.Forces[j].SeaAreaInfluence)}"); }
    void Zone() { State(); Console.WriteLine($"GREEN n{d.Ops} D{Tick() / 48}+{Tick() % 48} fatigue{b.PlayerFleet.Fatigue} T32={Pct(32, 3)}/{Pct(32, 11)} T29={Pct(29, 3)}/{Pct(29, 11)} gate{V(32)} P3{q.Ability.GetPersonStat(3, 8, 19, 0)}"); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(q.Schemes.ForceName(11))); App(new ChooseMenuItem(foe.Index)); Clear(); Console.WriteLine($"PORTS {string.Join('|', s.Pending.MenuOptions!.Select(z => z.Text))}"); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); foreach (var k in w.SchemeSlots.Where(k => k.ForceA == 3 && k.ForceB == 11)) Console.WriteLine($"LETTER {Tick()} k{k.Kind} due{k.ExpireTick}"); }
    void RestNorth() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Month(); Check(s.Pending.Kind != PendingKind.YesNo, "pending choice"); Send(41347); Read(); State(); }
    void Cape(int way) { if (way == 0) { Send(41620); Send(41621); Clear(); } else if (way == 1) { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); } else { Send(41627); Clear(); Send(41628); Clear(); } int step = s.Pending.Step; Console.WriteLine($"ORDER {way} {step} max{s.Pending.MaxAmount}"); Check(step > 0 && step <= 194 && step * 20 <= s.Pending.MaxAmount, "price"); App(new CommercialInvest(step * 20)); Month(); if (way == 0) Send(41626); else if (way == 1) { App(new SelectTradeMenu(3)); Clear(); } else Send(41632); Zone(); }
    Zone(); if (b.PlayerFleet.Fatigue > 0) RestNorth(); Zone(); Africa(); Check(Tick() / 48 == 1126 && w.Towns[32].EconomyDev == 342 && w.Towns[32].MilitaryDev == 388 && w.GetPerson(46).TalkMark != 0, "gate"); Cape(0); Cape(1); Check(V(32) == 36, "window"); Seq(41679, 41682); for (int i = 0; i < 3; i++) { Ln(29); Zone(); }
    Seq(41675, 41678); for (int i = 0; i < 2; i++) { if (Pct(32, 3) + Pct(32, 11) >= 100) break; Cape(2); }
    Africa();
}
Gate(54874, 54428, "e4291e1ec62601b9");
Exit("新陸" + Tick() / 48);
