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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "afeeddbd1bddc0812df898ff98bae1597608e24ae2c8d98a7d4ee8c60aec4ce0", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(30528)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(30528, 29075, "1a26b2feef490d15");
void Send(int i, int amount = 0)
{
    if (d.Ops >= 30528 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
void Sleep() { Send(41342); Clear(); Send(41344); Check(s.Pending.MsgId == 1387, "sleep"); Send(41345); Clear(); Send(41347); }
void Seq(int i, int j) { for (; i <= j; i++) Send(i); }
void Exit(string why)
{
    tw.End(new TapeEnd { Stop = "未完賽 早西" + why, Ops = d.Ops, Days = Tick() / 48, RuleSig = d.SignNow(), FlowSig = VideoTape.FlowSig(s) });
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
void Safe()
{
    Check(!q.Sailing.IsAutoSailing, "automatic");
    for (int i = 0; i < w.Fleets.Length; i++)
    {
        var f = w.Fleets[i]; if (i == w.PlayerFleetId || (f.NavigationFlags & 1) != 0 || f.ShipInstanceIds[0] >= w.Ships.Length) continue;
        int z = Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y()));
        if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= 31 && b.PlayerShips.Sum(a => a.Food) >= 31 && b.PlayerShips.Sum(a => a.Durability) >= 85, "supply or damage");
}
void Go(int port, int day, params (int x, int y, int range, bool slow)[] leg)
{
    int held = 0;
    foreach (var pt in leg)
    {
        double nearest = double.MaxValue; int bad = 0;
        State();
        for (; Tick() / 48 <= day;)
        {
            Clear(); Safe(); if (Tick() % 48 == 0) West();
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                Check(port >= 0 && s.Pending.MsgId == 72 && Math.Abs(w.TownStatics[port].MapX - X()) < 80 && Math.Abs(w.TownStatics[port].MapY - Y()) < 80, "unknown dock query"); Send(41616); Clear(); State(); Check(b.CurrentTown == port, "wrong port"); return;
            }
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea");
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (port == 70 && Tick() == 32417 && pt.x == 10468 && X() < 10400) return; if (dist <= pt.range || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > 22) throw new Exception("no progress");
            double scale = 29.8 / dist;
            int wx = (int)Math.Round(dx * scale), wy = (int)Math.Round(dy * scale); int target = q.Sailing.Atan256(wx, wy);
            bool slow = pt.slow || Math.Abs(D(target - o.Heading)) > 34;
            if (q.Sailing.IsHalfSail != slow) App(new ToggleHalfSail(slow));
            if (Math.Abs(D(target - (o.Rudder ?? o.Heading))) >= 2) App(new SteerWheel(wx, wy));
            int best = nav.BestSailAngle(Math.Abs(D(target - o.Heading)) > 16 ? target : o.Heading, X(), Y());
            int turn = D(best - w.PlayerFleetSailAngle); int delta = slow || Math.Abs(turn) <= 4 ? 0 : Math.Sign(turn) * 4;
            if (held != delta) { App(new HoldControls(null, delta)); held = delta; }
            if (Tick() % 12 == 0 || dist < 15) Console.WriteLine($"POS {d.Ops} {Tick()} {X()} {Y()} {pt.x} {pt.y} h{o.Heading} des{target} sa{o.SailAngle} wind{q.Sailing.ConditionsAt(X(), Y()).WindAngle}");
            Send(41615);
        }
        Check(Tick() / 48 <= day, "time");
    }
    if (port >= 0) throw new Exception("unprompted port");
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

void CheckWest() { West(); Check(!Enumerable.Range(0, w.Towns.Length).Any(j => Pct(j, 19) > 0 && j != 65 && j != 66 && j != 67), "new enemy city"); }
void InvestTown(int n)
{
    int j = b.CurrentTown, c = (int)q.Investment.CalcInvestRange(j, 0), m = (int)q.Palace.MilitaryStep(j);
    bool mil = m < c; int step = mil ? m : c; Check(n > 0 && n <= 20 && b.Gold - step * n >= 60000, "payment cap");
    if (mil) Seq(41627, 41629); else { App(new EnterFacility(1)); Clear(); App(new SelectTradeMenu(1)); Clear(); }
    Console.WriteLine($"PAY {j} {mil} {n} {step} {s.Pending.Step} {s.Pending.MaxAmount}");
    Check(s.Pending.Step == step && n * step <= s.Pending.MaxAmount, "step"); App(new CommercialInvest(n * step)); Clear(); if (mil) Send(41632); else { App(new SelectTradeMenu(3)); Clear(); }
    CheckWest();
}
// Unproductive course: change bearing or finish the ongoing wide return turn. Never roll back.
try
{
    West(); Evidence(); Check(w.Forces[19].CapitalTownId == 98 && (w.Items[86].Flags & 3) == 1, "NW status");
    Console.WriteLine($"LEAD {w.Forces[19].LeaderPersonId}"); foreach (int z in Enumerable.Range(0, w.Fleets.Length).Where(i => w.Fleets[i].ActionOrderMode == 9 || new[] { 23, 38, 40, 47 }.Contains(i))) { var f = w.Fleets[z]; Console.WriteLine($"ACT {z} F{f.ForceId} P{f.CommanderPersonId} {f.PosX},{f.PosY} {f.ActionOrderMode} {f.NavigationFlags} ships{string.Join(',', f.ShipInstanceIds)}"); }
    Fill(); Leave();
    Go(71, 625, (10200, 7552, 10, false), (10336, 7576, 10, false), (12944, 8768, 17, false), (13240, 8768, 15, false), (14108, 9380, 1, false));
}
catch (InvalidOperationException e) when (e.Message == "no progress") { State(); }
catch (Exception e) when (e.Message == "no progress") { State(); }
Gate(30723, 29221, "8d5116d8e9f6f7dd");
Go(71, 625, (10944, 7984, 9, false), (11160, 8136, 14, false), (12944, 8736, 15, false), (13240, 8736, 13, false), (14108, 9380, 1, false)); West(); Fill(); Check(w.Towns[71].ForceShares.All(z => z.ForceId == 26), "claimed"); Seq(29870, 29873); Check(s.Pending.Step * 20 == 2500, "price"); Send(30810); Clear(); Send(29876); West(); for (int i = 0; i < 4; i++) { Check(Pct(71, 3) == 20 * (1 + i) && q.Palace.MilitaryStep(71) == 100, "price"); InvestTown(20); }
West();
Gate(31602, 30135, "3088c0953d3a804e");
Leave(); Go(-1, 644, (14952, 9456, 10, false), (16008, 10528, 5, false)); Find(86); West(); Go(69, 644, (16256, 10552, 15, false), (16152, 10872, 1, false)); West();

Gate(32081, 30548, "6c0df33d4e34423c");
Fill(); Seq(31547, 31549); Check(s.Pending.MsgId == 1010, "tavern"); Send(31550); Clear(); Send(31555); West(); Check((w.Items[201].Flags & 3) == 1, "#201 missing");
int gold = (int)b.Gold; Seq(31559, 31564); Clear(); Send(31565); West(); Seq(31566, 31571); Clear(); Send(31572); West();
var t69 = w.Towns[69]; Check(Math.Abs(t69.EconomyDev - 1138) < 140 && Math.Abs(t69.MilitaryDev - 1213) < 140, "new prices");
for (int k = 0; k < 3; k++)
{
    if (k == 0) Seq(31566, 31569); else Seq(31580, 31582);
    int price = (int)s.Pending.Step * 20; Check(price <= s.Pending.MaxAmount && b.Gold - price >= 65000 && gold - b.Gold + price <= 55000, "cost cap");
    App(new CommercialInvest(price)); Clear(); Send(k == 0 ? 31572 : 31585); West();
}
Check(Pct(69, 3) == 100, "stock"); Leave(); Go(-1, 675, (16090, 10554, 9, false), (16240, 7952, 20, false), (12986, 7962, 12, false), (12858, 7898, 8, false), (11642, 7658, 8, false), (11578, 7626, 7, false), (11510, 7606, 4, false)); Find(201); West();
Gate(33318, 31907, "1bd5e871181f9e90");
void GuildSale(params int[] ids)
{
    Send(33518); Clear(); if (s.Pending.Screen == ScreenId.TownSceneView) { Send(33523); Clear(); }
    Check(s.Pending.Screen == ScreenId.GuildMenu, "guild"); Evidence();
    foreach (int id in ids) { Send(33527); Clear(); Check(s.Screen.ItemSelect!.Items.Any(m => m.ItemId == id), "inventory"); App(new SelectItemSlot(id)); Check(s.Pending.Kind == PendingKind.YesNo && s.Pending.MsgId == 1274, "price"); var before = b.Gold; Send(33530); Clear(); Check(b.Gold > before && (w.Items[id].Flags & 4) == 0, "sale"); Console.WriteLine($"SOLD {id} {before} {b.Gold}"); App(new CancelItemSelect()); Clear(); }
    Send(33543); Clear();
}
Go(61, 675, (11296, 7472, 10, false), (11096, 7424, 10, false), (10960, 7408, 10, false), (10841, 7412, 1, false)); West(); Fill(); GuildSale(86, 201); Seq(33509, 33511); Check(s.Pending.MsgId == 1010, "tavern"); Send(33512); Clear(); Send(33517); West(); Check((w.Items[84].Flags & 3) == 1, "#84 missing"); Leave(); Go(-1, 675, (10822, 7034, 4, false)); Find(84);
try { Go(61, 675, (10841, 7412, 1, false)); } catch (Exception e) when (e.Message == "no progress") { State(); }
Gate(33557, 32064, "527ff7e107d378e8");
Go(61, 675, (10841, 7412, 1, false)); Fill(); GuildSale(84); West();
Gate(33703, 32181, "8347b9f5c8b89707");
void Batch(bool army, int expected, int bags = 20) { if (!army) Seq(31566, 31569); else Seq(31580, 31582); int cost = expected * bags; Check(s.Pending.Step == expected && cost <= s.Pending.MaxAmount && b.Gold - cost >= 105000, "price changed"); App(new CommercialInvest(cost)); Clear(); Send(army ? 31585 : 31572); West(); }
Leave(); Go(70, 682, (10752, 7416, 7, false), (10672, 7440, 8, false), (10544, 7544, 8, false), (10392, 7624, 8, false), (10468, 8210, 1, false));
Gate(34005, 32417, "ceee17874c76802e");
Go(70, 682, (10688, 8024, 10, false), (10468, 8210, 1, false)); West(); Fill(); Check(Pct(70, 3) == 95 && w.Towns[70].EconomyDev == 911 && w.Towns[70].MilitaryDev == 1008, "price/stock"); foreach (bool army in new[] { false, false, true, true }) { Batch(army, army ? 504 : 455); Check(Pct(70, 3) == 100, "not full"); }
Gate(34214, 32754, "de72fa13a2a1a535");
Leave(); Go(65, 697, (10392, 7624, 12, false), (10336, 7576, 9, false), (10200, 7552, 10, false), (9320, 7808, 10, false), (9308, 7824, 1, true)); West(); App(new EnterFacility(7)); Clear(); State(); Evidence(); Check(s.PlayedEvents.Contains(127), "no E127"); if (s.Pending.Screen.ToString() == "PalaceMenu") { Send(41632); Clear(); }
Fill(); West();
Gate(34683, 33055, "2b95e2cc6dd8505f");
Check(Pct(65, 3) == 92 && w.Towns[65].MilitaryDev == 3210 && w.Towns[65].ForceShares.Where(z => z.ForceId != 26).Sum(z => (int)z.SharePercent) == 92, "stock"); Batch(true, 1605); Check(Pct(65, 3) == 100, "not 100"); Batch(true, 1605);
Gate(34695, 33151, "cb7c99aec11f6876");
Leave(); Go(61, 715, (9880, 7448, 12, false), (10200, 7384, 15, false), (10544, 7336, 12, false), (10752, 7416, 12, false), (10841, 7412, 1, false)); West(); Fill(); while (Tick() / 48 < 699) { Sleep(); West(); }
Check(w.Forces[3].SeaAreaInfluence[6] >= 2000, "under NW"); Send(33518); Clear(); Evidence(); West(); if (s.Pending.Screen == ScreenId.GuildMenu) { Send(33543); Clear(); }
State();
Gate(34963, 33566, "99deb00272e46194"); Exit("新陸" + Tick() / 48);
