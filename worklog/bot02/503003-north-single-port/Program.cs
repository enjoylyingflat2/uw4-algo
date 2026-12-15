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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "653dcb2fd761348b75902053b22fa0fc2547cdb781c14b5c22850ae5e5c2bf81", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(49203)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(49203, 47584, "edfafb279820182c");
void Send(int i)
{
    if (d.Ops >= 49203 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
            Month(); Safe(); Check(Pct(1, 4) < 100 && SchemeRules.State(w, 3, 4) == 0, "seat or F4 war"); if (Tick() % 48 == 0) { Read(); ProxyLog(); State(); }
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
            if (startdist < 0) startdist = dist; if (Tick() - tstart >= 96) { Console.WriteLine($"VMG {Tick()} {X()},{Y()} {startdist - dist} left{dist} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}"); Check(startdist - dist >= 200 || dist < 200, "slow sailing"); tstart = Tick(); startdist = dist; }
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
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    Check((w.Items[174].Flags & 4) != 0 && Pct(0, 3) > 0 && Tick() / 48 == 991, "first gate"); Read(); Seq(41679, 41682); for (int i = 0; i < 4; i++) { Check(Pct(0, 3) > 0 && Tick() / 48 == 991 + i && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "seat or extra port"); Console.WriteLine($"WINDOW {V(0)} vs {q.Schemes.Scheming()}"); Ln(i == 0 && Pct(1, 4) >= 94 ? 1 : 0); }
    Seq(41675, 41678); Read(); Sleep(); State(); Read(); Console.WriteLine($"DIPLO P3stat7 {q.Ability.GetPersonStat(3, 7, 0, 0)}/{q.Ability.GetPersonStat(3, 7, 6, 0)} P23 {q.Ability.GetPersonStat(23, 7, 0, 0)}/{q.Ability.GetPersonStat(23, 7, 6, 0)} E257{s.PlayedEvents.Contains(257)} E258{s.PlayedEvents.Contains(258)} {string.Join(' ', new[] { 21, 69, 74, 142, 149, 154, 161, 180, 187 }.Select(id => $"{id}:{w.Items[id].Flags}"))}");
}
Gate(49269, 47824, "dfff51d2b85c13cc");

{
    try { Send(41138); Clear(); Send(41140); Clear(); Send(41143); Clear(); var enemy = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(enemy.Index)); Clear(); Check(s.Pending.MsgId == 1304, "confirm war"); Send(41146); Month(); Send(41148); Clear(); Send(41149); Clear(); Read(); Leave(); Go(1, 1008, (20124, 4340, 6, true), (20100, 4364, 8, false), (20012, 4380, 9, false), (19420, 4444, 9, false), (19372, 4444, 9, false), (19364, 4428, 6, true), (19364, 4412, 6, true), (19500, 4308, 8, false), (19620, 4306, 1, false)); State(); Read(); } catch (Exception e) when (e.Message == "no progress" || e.Message == "unprompted port") { State(); }
}
Gate(49466, 47946, "9bfc23ab2758470f");

{
    try { Go(1, 1005, (20056, 4388, 8, true), (19420, 4444, 9, false), (19372, 4444, 10, true), (19364, 4428, 8, true), (19364, 4412, 6, true), (19500, 4308, 8, false), (19620, 4306, 1, false)); State(); Read(); } catch (Exception e) when (e.Message == "no progress" || e.Message == "unprompted port") { State(); }
}
Gate(49708, 48130, "99672b280dcbcd87");

{
    Go(1, 1005, (19628, 4306, 1, true)); State(); Read(); void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 6000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    Check(b.CurrentTown == 1 && Pct(1, 4) < 100 && SchemeRules.State(w, 3, 4) == 0, "berth"); Fill(); Send(41620); Send(41621); Clear(); int fee = s.Pending.Step; Check(fee > 0 && fee <= s.Pending.MaxAmount, "quote"); App(new CommercialInvest(fee)); Month(); Send(41626); State(); Read(); int spare = 100 - Pct(1, 4) - Pct(1, 3); if (spare > 0 && SchemeRules.State(w, 3, 4) == 0 && Pct(1, 3) > 0) BuyT(spare); State(); Read();
}
Gate(49737, 48227, "8ccd3ca36fd1bd82");

{
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    CheckNorth(); Sleep(); CheckNorth(); Sleep(); CheckNorth(); Check(SchemeRules.State(w, 3, 4) == 2, "not at war"); BuyT(20); CheckNorth(); BuyT(20); CheckNorth();
}
Gate(49766, 48419, "8d7a025aef8c5e19");

{
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    CheckNorth(); Seq(41679, 41682); for (int i = 0; i < 2; i++) { Ln(0); CheckNorth(); }
    Seq(41675, 41678); for (int i = 0; i < 2; i++) { BuyT(20); CheckNorth(); }
    bool incoming = new[] { 8, 24, 25, 46 }.Any(i => w.Fleets[i].ActionTargetTownId == 1 && (w.Fleets[i].CurrentTownId != 1 || (w.Fleets[i].NavigationFlags & 8) != 0)); int amount = Math.Min(20, Pct(1, 4) - (incoming ? 1 : 0)); Console.WriteLine($"LAST {incoming} {amount}"); if (amount > 0) BuyT(amount); State(); Read();
}
Gate(49816, 48659, "a53c74772d5cbeec");

{
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    Sleep(); CheckNorth(); Sleep(); CheckNorth();
}
Gate(49828, 48755, "7e72e7b5022bcd5e");

{
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    bool HeadingT1(int i) { var f = w.Fleets[i]; return f.ActionTargetTownId == 1 && (f.CurrentTownId != 1 || (f.NavigationFlags & 8) != 0); }
    bool Other() => new[] { 8, 24, 46 }.Any(HeadingT1);
    Check(Pct(1, 4) == 1, "1%"); BuyT(1); CheckNorth(); bool repaired = false; while (Tick() / 48 <= 1022) { Check(!Other(), "another inbound"); if (Pct(1, 4) > 0) { int z = Pct(1, 4); Check(!repaired && z <= 12 && !HeadingT1(25) && w.Fleets[25].CurrentTownId == 1 && z + Pct(1, 3) == 100, "counter"); BuyT(z); repaired = true; CheckNorth(); continue; } if (Tick() / 48 >= 1019) break; Sleep(); CheckNorth(); }
    State(); Read();
}
Gate(49862, 48947, "325b69a43d8d72fa");

{
    try
    {
        void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
        void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
        void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
        bool HeadingT1(int i) { var f = w.Fleets[i]; return f.ActionTargetTownId == 1 && (f.CurrentTownId != 1 || (f.NavigationFlags & 8) != 0); }
        bool Other() => new[] { 8, 24, 46 }.Any(HeadingT1);
        CheckNorth(); bool repairDone = false; while (Tick() / 48 <= 1022) { Check(!Other() && SchemeRules.State(w, 3, 4) == 2, "new inbound"); if (Pct(1, 4) > 0) { int z = Pct(1, 4); Check(!repairDone && z <= 12 && !HeadingT1(25) && w.Fleets[25].CurrentTownId == 1 && z + Pct(1, 3) == 100, "counter"); if (q.Deck.SlotOf(3) == 12) Seq(41675, 41678); BuyT(z); repairDone = true; CheckNorth(); continue; } Check(V(1) < q.Ability.GetPersonStat(3, 8, 19, 0), "gate"); if (q.Deck.SlotOf(3) == 3) Seq(41679, 41682); Ln(0); CheckNorth(); }
        if (q.Deck.SlotOf(3) == 12) Seq(41675, 41678); State(); Read();
    }
    catch (InvalidOperationException e) when (e.Message == "counter") { State(); }
}
Gate(49880, 48995, "91eb23ea740ab0a1");

{
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    bool HeadingT1(int i) { var f = w.Fleets[i]; return f.ActionTargetTownId == 1 && (f.CurrentTownId != 1 || (f.NavigationFlags & 8) != 0); }
    bool Other() => new[] { 8, 24, 46 }.Any(HeadingT1);
    CheckNorth(); bool repairDone = false; while (Tick() / 48 <= 1022) { Check(!Other() && SchemeRules.State(w, 3, 4) == 2, "new inbound"); if (Pct(1, 4) > 0) { int z = 100 - Pct(1, 3); Check(!repairDone && z <= 12 && !HeadingT1(25) && w.Fleets[25].CurrentTownId == 1 && z + Pct(1, 3) == 100, "counter"); if (q.Deck.SlotOf(3) == 12) Seq(41675, 41678); BuyT(z); repairDone = true; CheckNorth(); continue; } Check(V(1) < q.Ability.GetPersonStat(3, 8, 19, 0), "gate"); if (q.Deck.SlotOf(3) == 3) Seq(41679, 41682); Ln(0); CheckNorth(); }
    if (q.Deck.SlotOf(3) == 12) Seq(41675, 41678); State(); Read();
}
Gate(49922, 49139, "8cdc247b7bd08cf4");

{
    void BuyT(int qty) { int j = b.CurrentTown; int step = q.Palace.MilitaryStep(j); Check(qty > 0 && qty <= 20 && b.Gold - qty * step >= 250000, "investment cap"); Send(41627); Clear(); Send(41628); Clear(); Check(s.Pending.Step == step && s.Pending.MaxAmount >= qty * step, "expense"); App(new CommercialInvest(qty * step)); Month(); Send(41632); Read(); }
    void CheckNorth() { State(); Read(); Console.WriteLine($"PRESENT gate{V(1)} value{q.Ability.GetPersonStat(3, 8, 19, 0)}"); Check(Pct(0, 4) > 0 && Pct(1, 3) > 0 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "new port, seat or London clear"); }
    void Ln(int dst) { Check(V(b.CurrentTown) < q.Schemes.Scheming(), "scheme closed"); Seq(41683, 41688); var foe = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains("克利福德")); App(new ChooseMenuItem(foe.Index)); Clear(); var port = s.Pending.MenuOptions!.Single(m => m.Enabled && m.Text.Contains(w.TownStatics[dst].Name)); App(new ChooseMenuItem(port.Index)); Clear(); Console.WriteLine($"POSTNEW {Tick()} dest{dst} {s.Screen.YesNo?.Text}"); Check(s.Pending.MsgId == 1124, "confirm"); Send(41692); Month(); Send(41694); Read(); }
    CheckNorth(); Check(Pct(1, 3) == 100 && Pct(0, 4) <= 17 && b.Gold > 250000 && !new[] { 8, 24, 46 }.Any(i => w.Fleets[i].ActionTargetTownId == 1) && w.Forces[3].SeaAreaInfluence[0] >= w.Forces.Take(24).Max(f => f.SeaAreaInfluence[0]), "D1023"); Seq(41679, 41682); for (int i = 0; i < 2; i++) { Ln(0); CheckNorth(); Check(Pct(1, 3) == 100, "lost station"); }
    Seq(41675, 41678); State(); Read();
}
Gate(49954, 49235, "2916d346595e8cd0");

{
    void RestNorth() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Month(); Check(s.Pending.Kind != PendingKind.YesNo, "pending choice"); Send(41347); Read(); State(); } while (Tick() / 48 < 1034 && w.Forces[4].CapitalTownId != 98) { RestNorth(); Check(Pct(1, 3) == 100 && !Enumerable.Range(2, w.Towns.Length - 2).Any(j => Pct(j, 4) > 0), "rebuy or third port"); }
    Console.WriteLine($"FINISH {d.Ops} cap{w.Forces[4].CapitalTownId} over{w.Forces[4].OverlordForceId} North={string.Join(',', w.Forces.Take(24).Select((f, i) => $"{i}:{f.SeaAreaInfluence[0]}"))}"); foreach (int i in new[] { 8, 24, 25, 46 }) { var f = w.Fleets[i]; Console.WriteLine($"REMAINS {i} F{f.ForceId} mode{f.ActionOrderMode} flags{f.NavigationFlags} {f.PosX},{f.PosY} ships{string.Join(',', f.ShipInstanceIds)}"); }
    foreach (int j in new[] { 0, 2, 8, 9, 13 }) { var u = w.Towns[j]; Console.WriteLine($"TRADE {j} flags{u.TownFlags} C{u.EconomyDev} M{u.MilitaryDev} {string.Join(',', u.ForceShares.Select(z => $"{z.ForceId}:{z.SharePercent}"))}"); for (int k = 0; k < 5; k++) { int cid = q.Specialty.GetSpecialtyCommodity(j, k, true); if (cid is 90 or 91 or 93) { int grade = q.Specialty.GetSpecialtyGrade(j, k); Console.WriteLine($"OFFER {j} {cid} g{grade} stk{u.SpecialtySlots[k].Stock} bought{u.SpecialtySlots[k].MonthlyBought} price{q.Prices.GetBuyPrice(j, cid, grade)} normalQuota{q.Cart.GetBuyQuota(j, k)}"); } } }
}
Gate(50017, 49619, "c1312328e72dab6b");
Exit("新陸" + Tick() / 48);
