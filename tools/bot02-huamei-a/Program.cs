using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Bot.Nav;
using Uw4.Bot.Quest;
using Uw4.Core.Prompts;
using Uw4.Core.Flow;

const int hero = 3;
const string commit = "e63c7e7437531c3182a439eb2e4a905b3454ca9c";
const string phase = "東亞開局";
const string goal = "從標題開始，完成杭州開場；未完賽";
if (args.Length is < 3 or > 4) throw new ArgumentException("usage: Opening <core-root> <tape> <uint-seed> [direct|trade|oneway|direct-story|west|west-direct]");
var data = BotSession.GameData.Load(args[0]);
uint seed = uint.Parse(args[2]);
string fingerprint = VideoTape.DataFingerprint(data.Root, hero);
if (fingerprint != "8f495a4803c97ec0fa1136b9") throw new InvalidOperationException("Wrong Core data");
using (var git = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("git", $"-C \"{data.Root}\" rev-parse HEAD") {RedirectStandardOutput = true})!)
{
    string actual = git.StandardOutput.ReadToEnd().Trim();
    git.WaitForExit();
    if (git.ExitCode != 0 || actual != commit) throw new InvalidOperationException("Wrong Core commit");
}
GameSession session = HeadlessVideo.StartAtTitle(data, seed);
var bot = BotSession.Attach(session, data, "bot02-huamei-a");
var policy = new TrialPolicy(bot, hero, new List<string>());
var driver = new TrialDriver(session, new SessionExecutor(session));
using var tape = new TapeWriter(args[1], new TapeHead {
    Source = "bot02 A：未完賽", Hero = hero, Seed = seed, BotSeed = seed, Commit = commit,
    DataFingerprint = fingerprint, StartRuleSig = VideoTape.RuleSig(session), StartFlowSig = VideoTape.FlowSig(session)
});
bool InHangzhou() => session.Screen.TopScreen == ScreenId.TownSceneView
    && session.Screen.TownInfo?.TownId == 54 && session.Screen.Dialogs.Count == 0 && session.Screen.Event == null;
while (!InHangzhou()) {
    if (driver.Ops >= 128) throw new InvalidOperationException("Opening did not reach Hangzhou");
    var step = policy.Next() with { Phase = phase, Goal = goal, Doing = driver.Ops switch {
        0 => "選新遊戲", 1 => "選李華梅", 2 => "確認開局", _ => "按畫面推進開場劇情"
    }};
    if (step.Sea || step.Action is not (null or ChooseMenuItem or AdvanceDialog))
        throw new InvalidOperationException($"Outside opening scope: {step.Action}");
    var record = driver.Execute(step);
    if (record.Ok == false) throw new InvalidOperationException(record.Reason ?? "Opening operation rejected");
    policy.Observe(step, record.Ok, record.Reason);
    record.Day = bot.World.WorldTick / 48;
    tape.Write(record);
}
string mode = args.Length == 4 ? args[3] : "opening";
if (mode is not ("opening" or "direct" or "trade" or "oneway" or "direct-story" or "west" or "west-direct")) throw new ArgumentException("Unknown route");
int AngleDistance(int a, int b) => Math.Abs(((a - b + 128) & 255) - 128);
int trims = 0;
var sailing = bot.Queries.For(bot.World).Sailing;
var wheel = (from dx in Enumerable.Range(-31,63)
             from dy in Enumerable.Range(-31,63)
             let norm = dx*dx + dy*dy
             where norm>=400 && norm<=961
             let h = sailing.Atan256(dx,dy)
             select (dx,dy,h)).ToArray();
var nav = new SeaNavigator(bot, bot.Queries, new List<string>());
int Here() => session.Screen.TownInfo?.TownId ?? -1;
void Execute(TrialOpKind k, PlayerAction? a, string doing, bool yes = false)
{
    var step = new TrialOp(k, a, yes, $"西行對照：{mode}", doing, "西行測試", k == TrialOpKind.SeaStep);
    var r = driver.Execute(step);
    if (r.Ok == false) throw new InvalidOperationException($"{doing}: {r.Reason}");
    r.Day = bot.World.WorldTick / 48;
    tape.Write(r);
}
void Act(PlayerAction action, string doing) => Execute(TrialOpKind.Submit, action, doing);
void Pick(int id, string doing)
{
    var p = session.Pending;
    if (p.MenuOptions?.Any(x => x.Index == id && x.Enabled) != true)
        throw new InvalidOperationException($"選單缺 {id}: {p.Screen}");
    Act(UiDriver.MenuAction(p.Screen, id), doing);
}
bool Resolve()
{
    var p = session.Pending;
    if (p.Kind == PendingKind.EventDialog) { Act(new AdvanceDialog(), "繼續劇情"); return true; }
    if (session.Screen.Dialogs.Count > 0) { Execute(TrialOpKind.Dismiss, null, "關閉訊息"); return true; }
    return false;
}
void Trade(int destination, bool buy)
{
    Act(new EnterFacility(1), "進交易所");
    bool confirmed = false, opened = false;
    int shipIndex = 0;
    for (int i=0; i<100; i++)
    {
        if (Resolve()) continue;
        var p = session.Pending;
        if (p.Kind == PendingKind.YesNo && session.Screen.BaseScreen == ScreenId.TradingView)
        {
            Execute(TrialOpKind.YesNo, null, "確認成交", true); continue;
        }
        if (p.Screen == ScreenId.TradeMenu)
        {
            var item = p.MenuOptions!.First(x=>x.Enabled && x.Text.Contains(opened ? "離開" : "交易"));
            Pick(item.Index, item.Text);
            if (opened) return;
            opened = true; continue;
        }
        if (p.Screen == ScreenId.TradingView && session.Screen.Trading is {} t)
        {
            var ships = t.Ships.Where(s=>s.HasShip).Select(s=>s.ShipSlot).ToArray();
            if (!confirmed && shipIndex < ships.Length)
            {
                int slot = ships[shipIndex];
                if(t.SelectedShipSlot != slot) { Act(new SelectShip(slot),$"選第 {shipIndex+1} 船"); continue; }
                if(t.CargoSlots.FirstOrDefault(c=>c.IsRoom && c.CommodityId != null && !c.IsNewPurchase) is {} sale)
                { Act(new MoveCargoToSell(slot,sale.CargoSlot),$"賣 {sale.Name}"); continue; }
                if (buy && t.CargoSlots.Any(c=>c.IsRoom && c.CommodityId == null))
                {
                    var item = t.Offers.Where(o=>o.Remaining>0 && t.GoldAfterSettlement >= o.Price + 10000)
                        .Select(o=>(offer:o,gain:(long)bot.Queries.For(bot.World).Prices.GetSellPrice(destination,o.CommodityId,o.Grade)-o.Price))
                        .Where(o=>o.gain>0).OrderByDescending(o=>o.gain).FirstOrDefault();
                    if(item.offer is {} offer) { Act(new BuySpecialty(offer.OfferRow), $"買 {offer.Name}"); continue; }
                }
                shipIndex++; continue;
            }
            if (!confirmed && (t.TotalExpense>0 || t.TotalIncome>0))
            { Act(new ConfirmTrade(), "結算交易"); confirmed = true; continue; }
            Act(new CancelTrade(),"關閉交易"); continue;
        }
        throw new InvalidOperationException($"未處理交易訊息 {p.Kind} / {p.Screen} / {p.Text}");
    }
    throw new InvalidOperationException("交易超出上限");
}
void Sail(int target)
{
    var name = session.TownName(target);
    Act(new EnterFacility(3), "進碼頭補水糧");
    bool departed = false;
    for (int i=0; i<16000 && driver.Ops<30000; i++)
    {
        if (Resolve()) continue;
        var p = session.Pending;
        if (departed && p.Screen == ScreenId.TownSceneView)
        {
            Console.WriteLine($"靠港 {Here()} {session.TownName(Here())} tick={bot.World.WorldTick} gold={bot.Gold} fatigue={bot.PlayerFleet.Fatigue}");
            if (Here() != target) throw new InvalidOperationException($"改靠 {Here()}，原目的 {target}");
            return;
        }
        if (p.Kind == PendingKind.SupplyRatio) { Act(new AdjustSupplyRatio(50),"水糧各半"); continue; }
        if (p.Kind == PendingKind.YesNo && !departed && (p.Text ?? "").Contains("補充"))
        { Execute(TrialOpKind.YesNo, null, "付費補滿水糧", true); continue; }
        if (p.Kind == PendingKind.YesNo && departed)
        {
            string q = p.Text ?? session.Screen.YesNo?.Text ?? "";
            if (!q.Contains("停靠")) throw new InvalidOperationException($"海上意外選擇 {p.MsgId}: {q}");
            Execute(TrialOpKind.YesNo, null, q, q.Contains(name)); continue;
        }
        if (p.Screen == ScreenId.PierMenu) { Pick(0, "選出港"); continue; }
        if (p.Screen == ScreenId.DepartMenu) { Pick(0, "選手動出海"); continue; }
        if (p.Kind == PendingKind.Action && p.Screen == ScreenId.OceanSceneView)
        {
            if (!departed)
            {
                departed = true;
                nav.SetDestination(SeaDestination.Town(bot.World,target,name));
            }
            var a = nav.NextAction();
            // Click only real positions within the Godot wheel, then let the normal timer run.
            // Use one conservative trim budget for the entire attempted route.
            if (a is TurnSail trim && trims < 20)
            {
                Act(trim, trim.Delta>0 ? "帆角右轉一格" : "帆角左轉一格");
                trims++;
                continue;
            }
            if (a is TurnSail) a = new SailStep(1);
            if (a is SailStep st)
            {
                if (st.Heading is int h && session.Screen.Ocean?.Rudder is int rudder)
                {
                    int d = h & 255;
                    if (AngleDistance(rudder,d)>2)
                    {
                        var point = wheel.MinBy(p=>AngleDistance(p.h,d));
                        if (point.h != rudder)
                            Act(new SteerWheel(point.dx,point.dy),$"點舵輪：{TrialPolicy.Compass(d)} ({point.dx},{point.dy})");
                    }
                }
                Execute(TrialOpKind.SeaStep, new SailStep(1), $"手動航行往{name}");
            }
            else if (a is ToggleAnchor or ToggleHalfSail) Act(a, "恢復正常航行");
            else throw new InvalidOperationException($"未白列航行動作 {a}");
            continue;
        }
        throw new InvalidOperationException($"未處理航行訊息 {p.Kind} / {p.Screen} / {p.Text}");
    }
    throw new InvalidOperationException($"航行超出上限：{target} tick={bot.World.WorldTick}");
}
if (mode is "oneway" or "west" or "west-direct")
{
    Trade(55, true);
    Sail(55);
    Trade(49, false);
    Console.WriteLine($"泉州順路成交 tick={bot.World.WorldTick} gold={bot.Gold}");
}
if (mode == "trade")
{
    Trade(55, true);
    Sail(55);
    Trade(54, true);
    Sail(54);
    Trade(54, false);
    Console.WriteLine($"泉州一趟成交 tick={bot.World.WorldTick} gold={bot.Gold}");
}
if (mode != "opening")
{
    try { Sail(49); }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"此路未抵達：{e.Message} (tick={bot.World.WorldTick})");
    }
}
if ((mode is "direct-story" or "oneway" or "west" or "west-direct") && Here() == 49)
{
    // The first visit can play E110 and return to the street; the next can play E141.
    var state = new LiveEventState(session);
    for (int visit=0; visit<2 && !state.Flag(4) && session.Screen.TopScreen==ScreenId.TownSceneView; visit++)
    {
        Act(new EnterFacility(0), $"馬尼拉第 {visit+1} 次進廣場，先看順序事件");
        for (int i=0; i<128 && Resolve(); i++) {}
    }
    Console.WriteLine($"馬尼拉廣場 E110={state.Completed(109)} E141={state.Completed(140)} flag4={state.Flag(4)} tick={bot.World.WorldTick}");
}
if ((mode is "west" or "west-direct") && Here() == 49)
{
    if (session.Pending.Screen == ScreenId.PlazaMenu) Pick(7, "離開廣場");
    while (Resolve()) {}
    foreach (int target in mode == "west" ? new[]{81,47} : new[]{47})
    {
        try
        {
            Sail(target);
            var town = bot.World.Towns[target];
            var rules = bot.Queries.For(bot.World);
            Console.WriteLine($"西行港 {target} 補給餘 {rules.Pier.SailableDays()} 天，我方份額 {rules.Town.GetPlayerShare(target)}%");
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"西行未達 {target}：{e.Message} (tick={bot.World.WorldTick})");
            break;
        }
    }
}
tape.End(new TapeEnd { Stop = $"未完賽：港 {Here()}，尚未拿證", Ops = driver.Ops,
    Days = bot.World.WorldTick / 48, RuleSig = VideoTape.RuleSig(session), FlowSig = VideoTape.FlowSig(session) });
Console.WriteLine($"未完賽：港 {Here()} trim={trims} tick={bot.World.WorldTick} ops={driver.Ops} gold={bot.World.Forces[bot.World.PlayerForceId].TreasuryGold}");
