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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3]))) == "0c6206a1e48bbefbb20039a6b2b7c94aff27cce8f94c2bbb5edea042ca2d6e0f", "wrong prior"); var prior = TapeFile.Load(args[3]); foreach (var x in prior.Ops.Take(35249)) { var r = d.Replay(x, false); Check(r.K == x.K && x.Ok == r.Ok, "prefix"); tw.Write(x); }
var w = b.World; var q = b.Queries.For(w);
int Pct(int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
uint Tick() => w.WorldTick;
void Gate(int n, uint t, string sig = "")
{
    string rs = d.SignNow(); Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w, 3, 4)} T0={Pct(0, 3)}/{Pct(0, 4)} T1={Pct(1, 3)}/{Pct(1, 4)} {VideoTape.FlowSig(s)}");
    Check(d.Ops == n && Tick() == t && (sig == "" || sig == rs), "gate " + n);
}
Gate(35249, 34430, "070df009fd96b872");
void Send(int i, int amount = 0)
{
    if (d.Ops >= 35249 && s.Screen.Dialogs.Count > 0) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}"); }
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
void Safe()
{
    Check(!q.Sailing.IsAutoSailing, "automatic");
    for (int i = 0; i < w.Fleets.Length; i++)
    {
        var f = w.Fleets[i]; if (i == w.PlayerFleetId || (f.NavigationFlags & 1) != 0 || f.ShipInstanceIds[0] >= w.Ships.Length) continue;
        int z = Math.Max(Math.Abs(f.PosX - X()), Math.Abs(f.PosY - Y()));
        if (z <= 118 && (f.ForceId == 19 || q.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None)) throw new Exception("threat " + i + " " + z);
    }
    Check(b.PlayerShips.Sum(a => a.Water) >= 40 && b.PlayerShips.Sum(a => a.Food) >= 40 && b.PlayerShips.Sum(a => a.Durability) >= 85, "supply or damage");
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
            if (s.Pending.Screen == ScreenId.OceanSceneView) { var hp = w.MobileShips.Take(5).Select(k => (int)k.Durability).ToArray(); if (Tick() % 6 == 0) Console.WriteLine($"HP {Tick()} {string.Join(',', hp)}"); Check(hp.Min() >= 6, "damage"); } while (s.Screen.Dialogs.Count > 0 && s.Pending.Kind != PendingKind.YesNo) { var line = s.Screen.Dialogs[0].Line; Console.WriteLine($"TEXT {d.Ops} {line.MsgId} {line.ShownText}"); Check(!new[] { "風暴", "龍捲", "暴風", "觸礁", "擱淺", "受損", "海嘯", "岩礁" }.Any(x => line.ShownText.Contains(x)), "hazard"); Send(s.Pending.Kind == PendingKind.EventDialog ? 41346 : 41343); }
            Check(s.Screen.Dialogs.Count == 0, "unexpected text"); Safe(); if (Tick() % 48 == 0) West();
            if (s.Pending.Kind == PendingKind.YesNo)
            {
                Check(port >= 0 && s.Pending.MsgId == 72 && Math.Abs(w.TownStatics[port].MapX - X()) < 80 && Math.Abs(w.TownStatics[port].MapY - Y()) < 80, "unknown dock query"); Send(41616); Clear(); State(); Check(b.CurrentTown == port, "wrong port"); return;
            }
            Check(s.Pending.Screen == ScreenId.OceanSceneView, "non-sea");
            var o = s.Screen.Ocean!; int dx = pt.x - X(), dy = pt.y - Y(); double dist = Math.Sqrt(dx * dx + dy * dy);
            if (dist <= pt.range || pt.range >= 6 && nearest < pt.range + 5 && dist > nearest + 2) break; if (dist < nearest) { nearest = dist; bad = 0; } else if (++bad > 22) throw new Exception("no progress");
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

void Cash() { Console.WriteLine($"CASH n{d.Ops} t{Tick()} g{b.Gold} F1 {w.Forces[1].TreasuryGold} F3 {w.Forces[3].TreasuryGold} #172:{w.Items[172].Flags} #180:{w.Items[180].Flags} E29:{s.PlayedEvents.Contains(29)} E299:{s.PlayedEvents.Contains(299)} E296:{s.PlayedEvents.Contains(296)} E102:{s.PlayedEvents.Contains(102)} {VideoTape.FlowSig(s)}"); }
void Speech() { for (int k = 0; k < 96 && s.Screen.Dialogs.Count != 0; k++) { Cash(); var l = s.Screen.Dialogs[0].Line; Console.WriteLine($"DIALOG {l.MsgId} {l.ShownText}"); if (s.Pending.Kind == PendingKind.EventDialog) Send(41346); else if (s.Pending.Kind != PendingKind.YesNo) Send(41343); else break; } Cash(); }
void ScreenB() { var a = s.Screen.NavalBattle; Console.WriteLine($"BATTLE n{d.Ops} t{Tick()} {VideoTape.FlowSig(s)} {string.Join(' ', a?.Ships.Select(m => $"F{m.FleetId}/#{m.ShipTypeId}({m.MobileSlot}:{m.BattleState}){m.Durability}/{m.SailorCount}") ?? Array.Empty<string>())}"); }
ScreenB(); Check(s.PlayedEvents.Contains(34) && w.BattleParticipantSlots.Any(m => m.FleetId == 62) && w.Fleets[62].ShipInstanceIds[0] == 206, "precondition");
int lastSeen = 400; uint progressed = Tick(); int around = 0; int input = -999; for (int n = 0; n < 880 && Tick() < 35183; n++)
{
    if (s.Screen.Dialogs.Count != 0) Speech(); if (s.Pending.Screen != ScreenId.NavalBattleView || s.PlayedEvents.Contains(29)) break;
    var a = s.Screen.NavalBattle; Check(a != null && s.Pending.Screen == ScreenId.NavalBattleView && s.Screen.Dialogs.Count == 0, "first prompt");
    var team = a!.Ships.Where(x => x.FleetId == 3).ToArray();
    Check(team.Length == 5 && team.All(x => x.BattleState is not (5 or 7) && x.Durability > 0 && x.SailorCount > 0) && team.Any(x => x.MobileSlot == 0 && x.Durability > 27), "health halt");
    var lead = team.Single(x => x.MobileSlot == 0); var ghost = a.Ships.FirstOrDefault(x => x.FleetId == 62);
    if (ghost == null) break;
    if (ghost.Durability < lastSeen) { lastSeen = ghost.Durability; progressed = Tick(); }
    if (Tick() - progressed >= 120) { Console.WriteLine("TIMEOUT"); break; }
    if (n % 4 == 0 && ghost.ScreenX != null)
    {
        int dx = (int)Math.Round(ghost.FineX - lead.FineX), dy = (int)Math.Round(ghost.FineY - lead.FineY);
        double dist = Math.Sqrt(dx * dx + dy * dy);
        int bearing = q.Sailing.Atan256(dx, dy);
        if (around == 0) around = D(lead.Heading - bearing) < 0 ? -1 : 1;
        int h = (bearing + around * (int)Math.Clamp(64 - 0.75 * (dist - 52), 16, 97)) & 255;
        if (lead.FineY > 7400 && Math.Abs(D(h - 128)) < 62) h = lead.FineX < ghost.FineX ? 48 : 208;
        Console.WriteLine($"USER {n} {Tick()} {lead.FineX},{lead.FineY} h{lead.Heading} npc{dx},{dy} h{ghost.Heading} desired{h} r{dist}");
        if (input == -999 || Math.Abs(D(h - input)) > 7) { int wx = (int)Math.Round(30 * Math.Sin(h * Math.PI / 128)), wy = -(int)Math.Round(30 * Math.Cos(h * Math.PI / 128)); App(new SteerWheel(wx, wy)); input = q.Sailing.Atan256(wx, wy); }
    }
    App(new SailStep(1)); ScreenB(); if (s.PlayedEvents.Contains(29)) break;
}
Speech(); State(); Evidence(); Read(); Gate(35881, 35010, "af223f5b8508c7e3"); State(); Go(61, 734, (10841, 7412, 1, false)); State(); Check(s.Pending.Screen == ScreenId.TownSceneView, "not street"); Cash(); App(new EnterFacility(5)); Speech(); Evidence(); Check(s.PlayedEvents.Contains(299) && s.Pending.Screen == ScreenId.TownSceneView, "guild event"); App(new EnterFacility(11)); Speech(); Evidence(); State(); Read(); Gate(36010, 35118, "109df1e33450be5d"); Exit("新陸" + Tick() / 48);
