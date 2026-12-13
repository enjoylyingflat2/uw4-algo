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
if (args.Length is < 3 or > 4) throw new ArgumentException("usage: Opening <core-root> <tape> <uint-seed> [direct|trade|oneway|direct-story|west|west-direct|india|india-via]");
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
if (args.Length==4 && args[3]=="inspect")
{
    var prefix=TapeFile.Load(args[1]);
    if(prefix.Head.Seed!=seed || prefix.Head.DataFingerprint!=fingerprint) throw new InvalidOperationException("前綴不同");
    var check=new TrialDriver(session,new SessionExecutor(session),false);
    foreach(var op in prefix.Ops)
    {
        var got=check.Replay(op,false);
        if(got.K!=op.K || got.Ok!=op.Ok) throw new InvalidOperationException($"重播分岔 {op.N}");
    }
    if(VideoTape.RuleSig(session)!=prefix.End?.RuleSig || VideoTape.FlowSig(session)!=prefix.End.FlowSig) throw new InvalidOperationException("終點不同");
    Console.WriteLine($"事件: {string.Join(",",session.PlayedEvents)}");
    if (session.Screen.TopScreen==ScreenId.NavalBattleView){
        var b = BotSession.Attach(session,data,"inspect");
        int fid=b.Queries.For(b.World).NavalBattle.FindPrimaryEnemyFleetId();
        Console.WriteLine($"enemyFleet={fid}, force={(fid>=0 && fid<b.World.Fleets.Length?b.World.Fleets[fid].ForceId:-1)}");
    }
    foreach(var line in session.DialogLog.TakeLast(14)) Console.WriteLine(line.Text);
    foreach(var row in session.Pending.MenuOptions ?? []) Console.WriteLine($"{row.Index}/{row.Enabled}:{row.Text}");
    return;
}
var bot = BotSession.Attach(session, data, "bot02-huamei-a");
var policy = new TrialPolicy(bot, hero, new List<string>());
var driver = new TrialDriver(session, new SessionExecutor(session), true);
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
var cfg = "75-34-35-33-72-32-31-11-31-61-65-67_12_24_3_1_6_5_1_1_0_0_0_50_12_3_0_6_5_99_1_12_3_4_3_0_3_0_3_0_20".Split('_');
int param(int i, int def) => cfg.Length>i ? int.Parse(cfg[i]) : def;
bool post = false;
string mode = args.Length == 4 ? args[3] : "opening";
if (mode is not ("opening" or "direct" or "trade" or "oneway" or "direct-story" or "west" or "west-direct" or "india" or "india-via" or "supply" or "africa" or "africa-safe" or "africa-aden")) throw new ArgumentException("Unknown route");
int AngleDistance(int a, int b) => Math.Abs(((a - b + 128) & 255) - 128);
int trims = 0;
var sailing = bot.Queries.For(bot.World).Sailing;
var wheel = (from dx in Enumerable.Range(-31,63)
             from dy in Enumerable.Range(-31,63)
             let norm = dx*dx + dy*dy
             where norm>=400 && norm<=961
             let h = sailing.Atan256(dx,dy)
             select (dx,dy,h)).ToArray();
var navLog = new List<string>();
var nav = new SeaNavigator(bot, bot.Queries, navLog);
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
void Rest(int minimum=0)
{
    if (minimum==0 && bot.PlayerFleet.Fatigue<=12) return;
    uint start=bot.World.WorldTick;
    Act(new EnterFacility(8),"進旅館消疲勞");
    int nights=0;
    for(int i=0;i<120;i++)
    {
        if (Resolve()) continue;
        var p=session.Pending;
        if(p.Screen==ScreenId.InnMenu)
        {
            if((nights>=minimum && bot.PlayerFleet.Fatigue<=12) || nights>=7) { Pick(2,"離開旅館"); break; }
            Pick(0,"住宿一日"); nights++; continue;
        }
        if(p.Kind==PendingKind.YesNo && (p.MsgId is 1387 or 1390))
        { Execute(TrialOpKind.YesNo,null,"確認住宿",true); continue; }
        throw new InvalidOperationException($"未處理住宿 {p.Kind}/{p.Screen}/{p.Text}");
    }
    while(Resolve()) {}
    Console.WriteLine($"旅館 {nights} 次，耗 {bot.World.WorldTick-start} 刻，疲勞 {bot.PlayerFleet.Fatigue}");
}
void ContractOne(int target)
{
    var r = bot.Queries.For(bot.World);
    var before = bot.Gold;
    int bags=target==67?param(29,1):param(target switch {75=>7,34=>8,35=>9,_=>10},1);
    if (bags<=0) return;
    var town=bot.World.Towns[target];
    var room=(town.FacilityBitmask & (1u<<7)) != 0 ? 7 : (town.FacilityBitmask & (1u<<6)) != 0 ? 6 : -1;
    if (room<0) { Console.WriteLine($"港 {target} 無合約設施"); return; }
    if (r.Town.GetPlayerShare(target)>0) return;
    Act(new EnterFacility(room),"進總督府／王宮測據點");
    bool attempted=false;
    for (int i=0; i<80; i++)
    {
        if (Resolve()) continue;
        var p=session.Pending;
        if (p.Screen==ScreenId.TownSceneView) break;
        if (p.Screen==ScreenId.PalaceMenu)
        {
            if (!attempted && p.MenuOptions?.Any(c=>c.Index==0 && c.Enabled)==true)
            { Pick(0,"簽一袋合約"); attempted=true; continue; }
            Pick(7,"離開總督府／王宮");
            break;
        }
        if (p.Kind==PendingKind.Amount && p.MinAmount is >0 and <=5000)
        { int cost=Math.Min(p.MaxAmount/p.MinAmount,bags)*p.MinAmount; Act(new CommercialInvest(cost),$"付合約金 {cost}"); continue; }
        throw new InvalidOperationException($"未處理合約畫面 {p.Kind}/{p.Screen}/{p.Text}");
    }
    Console.WriteLine($"港 {target} 實付 {before-bot.Gold}，我方 {r.Town.GetPlayerShare(target)}%，#19 {r.Town.GetForceShare(target,19)}%，tick={bot.World.WorldTick}");
    while(Resolve()) {}
}
void BuyMap()
{
    var state = new LiveEventState(session);
    ulong old = bot.Gold;
    bool opened=false;
    Act(new EnterFacility(5),"卡利亥特進公會");
    for (int i=0; i<65; i++)
    {
        if (Resolve()) continue;
        var p=session.Pending;
        if (p.Screen==ScreenId.GuildMenu)
        {
            if (opened) { Pick(5,"離開公會"); break; }
            Pick(0,"購買寶物"); opened=true; continue;
        }
        if (p.Kind==PendingKind.Item)
        {
            if (state.ItemHeld(171)) { Act(new CancelItemSelect(),"已買地圖，離開名單"); continue; }
            if (p.Screen==ScreenId.ItemInfoView && p.InfoItemId==171) { Act(new ConfirmItemInfo(),"確認金閣寺地圖"); continue; }
            if (p.ItemIds?.Contains(171)==true) { Act(new SelectItemSlot(171),"挑選金閣寺地圖 #171"); continue; }
            throw new InvalidOperationException("正常貨架沒有金閣寺地圖 #171");
        }
        if (p.Kind==PendingKind.YesNo && p.MsgId==1260)
        { Execute(TrialOpKind.YesNo,null,"確認購買金閣寺地圖",true); continue; }
        throw new InvalidOperationException($"未處理公會畫面 {p.Kind}/{p.Screen}/{p.Text}");
    }
    if (!state.ItemHeld(171)) throw new InvalidOperationException("#171 未入手");
    Console.WriteLine($"金閣寺地圖 #171 已持有，實付 {old-bot.Gold}，tick={bot.World.WorldTick}，現金 {bot.Gold}");
}
void F19(){
 var w=bot.World; var r=bot.Queries.For(w);
 int lead=w.Forces[19].LeaderPersonId;
 Console.WriteLine($"F19 首領{lead} 記號{(lead<235?w.GetPerson(lead).TalkMark:-1)} 雙方={Uw4.Core.Rules.SchemeRules.State(w,w.PlayerForceId,19)} 區域={string.Join(",",w.Forces[w.PlayerForceId].SeaAreaInfluence)}");
 if(Uw4.Core.Rules.SchemeRules.State(w,w.PlayerForceId,19)==2)return;
 Act(new OpenDeck(),"配置外交官");
 bool picked=false;
 for(int i=0;i<50;i++){
 if(Resolve())continue;var p=session.Pending;
 if(p.Screen==ScreenId.TownSceneView)break;
 if(p.Panel is DeckPanel panel){
 if(panel.EventFlashSlot>=0){Act(new DeckOp(DeckOpKind.EventAdvance),"檢視");continue;}
 if(!panel.Personnel){Act(new DeckOp(DeckOpKind.ToggleMode),"人事");continue;}
 var slot=panel.Slots.First(s=>s.RoomType==6);
 Console.WriteLine($"外交官 {slot.PersonId}");
 if(slot.PersonId>=235&&!picked){Act(new DeckOp(DeckOpKind.Slot,slot.Slot),"副官室");picked=true;continue;}
 Act(new DeckOp(DeckOpKind.Leave),"完成");continue;
 }
 if(p.Panel is RecommendPanel rec){
 Console.WriteLine(string.Join(",",rec.Candidates.Select(c=>$"{c.Name} {c.Value}")));
 int idx=rec.Candidates.ToList().FindIndex(c=>c.PersonId!=3);
 if(idx>=0)Act(new PanelOp(PanelOpKind.Pick,idx),"配置副官");else Act(new PanelOp(PanelOpKind.Cancel),"取消"); continue;
 }
 throw new InvalidOperationException($"甲板 {p.Screen}");
 }
 Act(new EnterFacility(5),"交涉文書");
 bool sent=false; bool sentLetter=false;
 for(int i=0;i<40;i++){
 if(Resolve())continue;var p=session.Pending;
 Console.WriteLine($"{p.Screen} {p.Text} {string.Join(",",p.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}")??[])}");
 if(p.Screen==ScreenId.TownSceneView)break;
 if(p.Screen==ScreenId.GuildMenu){if(sent){Pick(5,"離開");break;}Pick(2,"交涉");sent=true;continue;}
 if(p.Screen==ScreenId.LetterMenu){Pick(sentLetter?6:4,"宣戰布告或者返回");continue;}
 if(p.Screen==ScreenId.SelectForceView){Pick(p.MenuOptions!.First(x=>x.Text.Contains("斯康")||x.Text.Contains("斯坎")).Index,"Escante");continue;}
 if(p.Kind==PendingKind.YesNo){Execute(TrialOpKind.YesNo,null,"確認宣戰",true);sentLetter=true;continue;}
 throw new InvalidOperationException($"文書 {p.Screen}");
 }
 while(Resolve()){}
}
void Market67(){
 var w=bot.World;var r=bot.Queries.For(w);
 int room=(w.Towns[67].FacilityBitmask & (1u<<7)) != 0 ? 7:6;
 Act(new EnterFacility(room),"發展港口");
 int n=0;
 for(int i=0;i<70;i++){
 if(Resolve())continue;var p=session.Pending;
 if(p.Screen==ScreenId.TownSceneView)break;
 if(p.Screen==ScreenId.PalaceMenu){
 Console.WriteLine($"#67 t{w.WorldTick} 金{bot.Gold} 我{r.Town.GetPlayerShare(67)} 他{r.Town.GetForceShare(67,19)} 狀態{Uw4.Core.Rules.SchemeRules.State(w,w.PlayerForceId,19)}");
 if(n>=7 || r.Town.GetForceShare(67,19)==0 || r.Town.GetPlayerShare(67)+r.Town.GetForceShare(67,19)>=100&&Uw4.Core.Rules.SchemeRules.State(w,w.PlayerForceId,19)!=2){ Pick(7,"返回");break; }
 Pick(1,"軍投"); n++; continue;
 }
 if(p.Kind==PendingKind.Amount){Act(new CommercialInvest(Math.Min(p.MaxAmount,(100-r.Town.GetPlayerShare(67))*p.MinAmount)),"補足份額");continue;}
 throw new InvalidOperationException($"軍投 {p.Screen}");
 }
}
void BuyMap172()
{
    var state = new LiveEventState(session);
    ulong old = bot.Gold;
    bool opened=false; int req=0;
    Act(new EnterFacility(5),"委拉克路斯進公會");
    for (int i=0; i<65; i++)
    {
        if (Resolve()) continue;
        var p=session.Pending;
        if (p.Screen==ScreenId.GuildMenu)
        {
            if(req==0 && Uw4.Core.Persistence.WorldRequests.Slots(bot.World).Any(x=>x.IssuerTownId==65&&x.Kind==7&&x.ItemId==172)){
                    var job=Uw4.Core.Persistence.WorldRequests.Slots(bot.World).First(x=>x.IssuerTownId==65&&x.Kind==7&&x.ItemId==172);
                    Console.WriteLine($"運送#172到{job.TargetTownId}");Pick(3,"接受地圖運送委託"); req=1;continue;
            }
            if(req==1){Console.WriteLine($"接受運送後 持有#172={state.ItemHeld(172)}"); if(param(28,0)==1){Pick(4,"中斷委託另購地圖");req=2;continue;} Pick(5,"離開公會");break;}
            if (opened) { Pick(5,"離開公會"); break; }
            Pick(0,"購買寶物"); opened=true; continue;
        }
        if(p.Screen==ScreenId.GuildRequestMenu){Pick(p.MenuOptions!.First(x=>x.Text.Contains("運送寶物")).Index,"運送寶物");continue;}
        if(p.Screen==ScreenId.RequestInfoView){Pick(0,"決定");continue;}
        if(p.Kind==PendingKind.YesNo && (p.MsgId==2854 || p.Text?.Contains("去古代城市遺跡的地圖送到斯德哥爾摩")==true)){Execute(TrialOpKind.YesNo,null,"確認委託操作",true);continue;}
        if (p.Kind==PendingKind.Item)
        {
            if (state.ItemHeld(172)) { Act(new CancelItemSelect(),"已買地圖，離開名單"); continue; }
            if (p.Screen==ScreenId.ItemInfoView && p.InfoItemId==172) { Act(new ConfirmItemInfo(),"確認古代城市遺跡地圖"); continue; }
            if (p.ItemIds?.Contains(172)==true) { Act(new SelectItemSlot(172),"挑選古代城市遺跡地圖 #172"); continue; }
            Console.WriteLine($"#172 home={bot.World.Items[172].HomeTownId} flags={bot.World.Items[172].Flags} stock={string.Join(",",p.ItemIds??[])}");
            foreach(var slot in Uw4.Core.Persistence.WorldRequests.Slots(bot.World).Where(x=>x.IssuerTownId==65))Console.WriteLine($"request {slot.Kind} / {slot.ItemId}");
            Act(new CancelItemSelect(),"離開");continue;
        }
        if (p.Kind==PendingKind.YesNo && p.MsgId==1260)
        { Execute(TrialOpKind.YesNo,null,"確認購買古代城市遺跡地圖",true); continue; }
        throw new InvalidOperationException($"未處理公會畫面 {p.Kind}/{p.Screen}/{p.Text}");
    }
    if (!state.ItemHeld(172)) return;
    Console.WriteLine($"古代城市遺跡地圖 #172 已持有，實付 {old-bot.Gold}，tick={bot.World.WorldTick}，現金 {bot.Gold}");
}
void Lisbon()
{
    var state=new LiveEventState(session);
    Console.WriteLine($"里斯本 {bot.World.WorldTick} {Uw4.Core.Rules.TownQueries.CalcMonthDay(bot.World.WorldTick)} {nav.FleetPos()}");
    Act(new EnterFacility(8),"里斯本旅館尋找洛克的駕船指南書");
    while(Resolve()) {}
    if(session.Pending.Screen==ScreenId.InnMenu) Pick(2,"離開旅館");
    while(Resolve()){}
    Console.WriteLine($"E175 {state.Completed(174)} #83 {state.ItemHeld(83)} {session.Pending.Screen}");
    if(!state.ItemHeld(83)) throw new InvalidOperationException($"沒出現#83 {session.Pending.Text}");
    ulong old=bot.Gold;
    Act(new EnterFacility(5),"到里斯本同業公會賣書");
    for(int i=0;i<65;i++){
        if(Resolve())continue;
        var q=session.Pending;
        if(q.Screen==ScreenId.GuildMenu){
            if(state.ItemHeld(83)){Pick(1,"賣出寶物");continue;}
            Pick(5,"離開同業公會");break;
        }
        if(q.Kind==PendingKind.Item){
            if(!state.ItemHeld(83)){Act(new CancelItemSelect(),"完成出售");continue;}
            if(q.ItemIds?.Contains(83)==true){Act(new SelectItemSlot(83),"選取洛克的駕船指南書");continue;}
        }
        if(q.Kind==PendingKind.YesNo && q.MsgId==1274){Execute(TrialOpKind.YesNo,null,"確認出售指南書",true);continue;}
        throw new InvalidOperationException($"未處理賣書訊息 {q.Kind}/{q.Screen}/{q.Text}");
    }
    while(Resolve()){}
    Console.WriteLine($"賣書前 {old} 後 {bot.Gold} #83={state.ItemHeld(83)} {bot.World.WorldTick} {Uw4.Core.Rules.TownQueries.CalcMonthDay(bot.World.WorldTick)}");
}
void RefitSupply()
{
    var planned = new HashSet<int>();
    ulong beforeGold=bot.Gold;
    uint beforeTick=bot.World.WorldTick;
    bool opened = false;
    int? slot = null;
    Act(new EnterFacility(2),"進造船廠");
    for (int i=0; i<90; i++)
    {
        if (Resolve()) continue;
        var p = session.Pending;
        if (p.Screen == ScreenId.ShipyardMenu)
        {
            var item = p.MenuOptions?.FirstOrDefault(x=>x.Enabled && x.Text.Contains(opened?"離開":"改造"));
            if (item==null) throw new InvalidOperationException("船廠沒有改造選項");
            Pick(item.Index,item.Text);
            if(opened) break;
            opened=true;
            continue;
        }
        if (p.Kind == PendingKind.Ship)
        {
            var choices = p.ShipChoices ?? throw new InvalidOperationException("沒有船可改造");
            int idx = Enumerable.Range(0,choices.Count).FirstOrDefault(j=>choices[j].Enabled
                && !planned.Contains(choices[j].ShipId)
                && bot.PlayerFleet.ShipInstanceIds.Contains((byte)choices[j].ShipId), -1);
            slot=null;
            if(idx>=0) planned.Add(choices[idx].ShipId);
            Act(new SelectShipSlot(idx),idx>=0 ? "選一艘還沒加物資艙的船" : "離開改造選船");
            continue;
        }
        if (p.Kind == PendingKind.Remodel && p.Remodel is {} rem)
        {
            int mask=param(27,0);
            int ctrl=-1;
            for(int j=0;j<3;j++){
                if((rem.Sail[j]&1)==0)continue;
                if((mask&1)!=0 && (rem.Sail[j]&4)==0) {ctrl=63+j;break;}
                if((mask&2)!=0 && (rem.Sail[j]&8)==0) {ctrl=66+j;break;}
            }
            if(ctrl>=0){Console.WriteLine($"帆 {string.Join(",",rem.Sail)} 控制{ctrl}");Act(new RemodelAction(ctrl),"加裝副帆");continue;}
            slot ??= Enumerable.Range(0,rem.Rooms.Length).FirstOrDefault(j=>rem.Rooms[j]==10
                && (j!=4 || rem.FigureheadItemId is null), -1);
            if (slot < 0) { Act(new CancelRemodel(),"無空貨艙，取消"); continue; }
            if (rem.Rooms[slot.Value]==9) Act(new ConfirmRemodel(),"確定增加一間物資艙");
            else Act(new RemodelAction(slot.Value),"調整艙室類型");
            continue;
        }
        if (p.Kind == PendingKind.YesNo && p.MsgId==1467)
        {
            ulong quote=0;
            foreach(char c in (p.Text ?? "")) {
                if(c is >= '０' and <= '９') quote=quote*10+(ulong)(c-'０');
                else if(c is >= '0' and <= '9') quote=quote*10+(ulong)(c-'0');
            }
            if (quote==0 || quote>12000 || bot.Gold<quote+20000) throw new InvalidOperationException($"改造報價未確認：{p.Text}");
            Execute(TrialOpKind.YesNo,null,$"確認 {quote} 金改造",true);
            continue;
        }
        throw new InvalidOperationException($"未處理改造訊息 {p.Kind} / {p.Screen} / {p.Text}");
    }
    Console.WriteLine($"改裝物資艙：{planned.Count} 艘，耗 {beforeGold-bot.Gold} 金，{bot.World.WorldTick-beforeTick} 刻");
}
bool atlantic=false;
void Sail(int target, int retries = 0)
{
    int steer(int i,int def)=>atlantic ? (i switch {1=>300,2=>12,3=>3,5=>6,6=>5,_=>def}):(target is 35 or 33 or 72 or 29 or 73 or 32 or 31 or 30 or 11)?param(i+11,param(i,def)):param(i,def);
    var name = session.TownName(target);
    Act(new EnterFacility(3), "進碼頭補水糧");
    bool departed = false;
    int wp=0;
    (int X,int Y)[] points = Here()==34 && target==35 ? param(26,0) switch
    {
        1 => [(24248,12816),(24224,13200),(23640,13696)],
        2 => [(24080,12872),(24120,13296),(23472,13872)],
        _ => []
    } : [];
    void SetAim()
    {
        if(wp<points.Length)
        {
            var q=points[wp];
            nav.SetDestination(new SeaDestination(null,q.X,q.Y,"外海離岸航段"));
        }
        else nav.SetDestination(SeaDestination.Town(bot.World,target,name));
    }

    int holds = 0;
    int sailReleaseTick = -1;
    for (int i=0; i<16000 && driver.Ops<30000; i++)
    {
        if (Resolve()) continue;
        var p = session.Pending;
        if (departed && p.Screen == ScreenId.TownSceneView)
        {
            Console.WriteLine($"靠港 {Here()} {session.TownName(Here())} tick={bot.World.WorldTick} gold={bot.Gold} fatigue={bot.PlayerFleet.Fatigue}");
            if (Here() != target)
            {
                if (retries >= 2) throw new InvalidOperationException($"已補給改靠兩次，未到 {target}");
                Console.WriteLine($"改靠 {Here()} 補給後重試 {target}，tick={bot.World.WorldTick}，存糧 {nav.SailableDays()}");
                Sail(target,retries+1);
            }
            return;
        }
        if (p.Screen==ScreenId.EventChoiceMenu && session.PlayedEvents.LastOrDefault()==51 && p.MenuOptions?.Any(o=>o.Index==0 && o.Enabled && o.Text.Trim()=="讓我們看看情況吧。")==true) {
            Console.WriteLine($"E51 {bot.World.WorldTick}"); Pick(0,"先合作");continue; }
        if (p.Screen==ScreenId.EventChoiceMenu && session.PlayedEvents.LastOrDefault()==62 && p.MenuOptions?.Any(o=>o.Index==1 && o.Enabled && o.Text.Trim()=="沒有這種錢")==true) {
            Console.WriteLine($"E62 {bot.World.WorldTick} {Uw4.Core.Rules.TownQueries.CalcMonthDay(bot.World.WorldTick)} {nav.FleetPos()}");
            Pick(param(19,1),param(19,1)==1?"暫不雇用傑拿斯":"付1000聘請傑拿斯");continue; }
        if (p.Screen==ScreenId.EventChoiceMenu && session.PlayedEvents.LastOrDefault()==140 && p.MenuOptions?.Any(o=>o.Index==1 && o.Enabled && o.Text.Trim()=="再考慮")==true)
        { Pick(1,"已認識曼努埃爾，不重聽說明"); continue; }
        if (!departed && p.Screen==ScreenId.TownSceneView && session.PlayedEvents.LastOrDefault()==140) { Act(new EnterFacility(3),"曼努埃爾加入後重回碼頭");continue; }
        if (p.Screen==ScreenId.EventChoiceMenu && session.PlayedEvents.LastOrDefault()==40
            && p.MenuOptions?.FirstOrDefault(c=>c.Index==0 && c.Enabled)?.Text.Trim() is "好啊！")
        { Pick(0,"E40 同意伍丁的共同戰線，不另開印度洋戰爭"); continue; }
        if (p.Kind == PendingKind.SupplyRatio) { Act(new AdjustSupplyRatio(50),"水糧各半"); continue; }
        if (p.Kind == PendingKind.YesNo && !departed && (p.Text ?? "").Contains("補充"))
        { Execute(TrialOpKind.YesNo, null, "付費補滿水糧", true); continue; }
        if (p.Kind == PendingKind.YesNo && departed)
        {
            string q = p.Text ?? session.Screen.YesNo?.Text ?? "";
            if (!q.Contains("停靠")) throw new InvalidOperationException($"海上意外選擇 {p.MsgId}: {q}");
            int offered = Enumerable.Range(0,bot.World.TownStatics.Length)
                .Where(t=>!string.IsNullOrEmpty(session.TownName(t)) && q.Contains(session.TownName(t),StringComparison.Ordinal))
                .OrderByDescending(t=>session.TownName(t).Length).FirstOrDefault(-1);
            bool accept = offered == target || (offered >= 0 && nav.ShouldDock(offered,false));
            if (accept && offered != target)
                Console.WriteLine($"接受避險港 {offered} {session.TownName(offered)}，存糧 {nav.SailableDays()}，tick={bot.World.WorldTick}");
            Execute(TrialOpKind.YesNo, null, q, accept); continue;
        }
        if (p.Screen == ScreenId.PierMenu) { Pick(0, "選出港"); continue; }
        if (p.Screen == ScreenId.DepartMenu) { Pick(0, "選手動出海"); continue; }
        if(post && param(25,0)>0 && p.Kind==PendingKind.Action && p.Screen==ScreenId.NavalBattleView && session.Screen.NavalBattle is {} battle)
        {
            var me=battle.Ships.FirstOrDefault(z=>z.Side==0 && z.MobileSlot%5==0);
            var enemy=battle.Ships.Where(z=>z.Side==2 && z.MobileSlot%5==0)
                .MinBy(z=>Math.Abs(z.FineX-(me?.FineX??0))+Math.Abs(z.FineY-(me?.FineY??0)));
            if(me is null || enemy is null || battle.Siege!=null) throw new InvalidOperationException("沒有可見的敵我旗艦");
            int dx=(int)Math.Round(me.FineX-enemy.FineX);
            int dy=(int)Math.Round(me.FineY-enemy.FineY);
            int h=sailing.Atan256(dx,dy);
            if(param(25,0)==2)
                h=Math.Abs(dx)>=Math.Abs(dy)?(dx>=0?64:192):(dy>=0?128:0);
            var point=wheel.MinBy(q=>AngleDistance(q.h,h));
            var people=bot.PlayerShips.Sum(z=>z.SailorCount);
            Console.WriteLine($"遭遇 {enemy.ForceName}/{enemy.CaptainName}，往畫面反方向撤離，tick={bot.World.WorldTick}，我方{people}人");
            if (sailReleaseTick>=0)
            { Act(new HoldControls(null,0),"放開帆角鍵"); sailReleaseTick=-1; }
            if (param(25,0)==4) Act(new ToggleHalfSail(true),"開半帆改風向");
            if (param(25,0)!=3) Act(new SteerWheel(point.dx,point.dy),"從畫面避開敵旗艦");
            Console.WriteLine($"戰場起點：我 {me.FineX:F1},{me.FineY:F1} 船首{me.Heading}／敵 {enemy.FineX:F1},{enemy.FineY:F1}；選舵{h}");
            for(int frame=0;frame<600 && session.Screen.BaseScreen==ScreenId.NavalBattleView;frame++)
            {
                if(Resolve()) continue;
                if(session.Pending.Kind!=PendingKind.Action) break;
                Execute(TrialOpKind.SeaStep,new SailStep(1,BattleFrames:1),"保持航向等待脫離");
                if ((frame+1)%180==0 && session.Screen.NavalBattle is {} diagnostic)
                {
                    foreach (var z in diagnostic.Ships.Where(z=>z.MobileSlot%5==0))
                        Console.WriteLine($"戰場 {frame+1} 幀：{z.Side} ({z.FineX:F1},{z.FineY:F1}) 首向{z.Heading} 水手{z.SailorCount}");
                }
            }
            while(Resolve()) {}
            if(session.Pending.Screen!=ScreenId.OceanSceneView)
                throw new InvalidOperationException($"撤離未回航行畫面：{session.Pending.Kind}/{session.Pending.Screen}");
            Console.WriteLine($"撤離後回海面，tick={bot.World.WorldTick}，水手 {people}→{bot.PlayerShips.Sum(z=>z.SailorCount)}");
            if(bot.PlayerShips.Sum(z=>z.SailorCount)<people) throw new InvalidOperationException("此撤離試跑造成水手損失");
            nav.SetDestination(SeaDestination.Town(bot.World,target,name));
            continue;
        }
        if (p.Kind == PendingKind.Action && p.Screen == ScreenId.OceanSceneView)
        {
            if (!departed)
            {
                departed = true;
                SetAim();
            }
            if (sailReleaseTick >= 0)
            {
                if (bot.World.WorldTick < sailReleaseTick)
                {
                    Execute(TrialOpKind.SeaStep, new SailStep(1), "按住帆角鍵，繼續走船");
                    continue;
                }
                Act(new HoldControls(null,0), "放開帆角鍵");
                sailReleaseTick = -1;
            }
            if(wp<points.Length)
            {
                var q=points[wp]; var f=bot.PlayerFleet;
                if(PassMap.PixelDistance(f.PosX,f.PosY,q.X,q.Y)<=32)
                { Console.WriteLine($"外海航點 {q} 已過 tick={bot.World.WorldTick}"); wp++; SetAim(); }
            }
            var a = nav.NextAction();
            int period = post ? steer(2,24) : param(20,12);
            int turnEvery = post ? steer(5,6) : param(21,6);
            if (a is TurnSail held
                && bot.World.WorldTick % period == 0
                && (!post || holds < steer(1,50)))
            {
                Act(new HoldControls(null,held.Delta),held.Delta>0?"按住右帆角鍵":"按住左帆角鍵");
                sailReleaseTick = checked((int)bot.World.WorldTick + (post?steer(3,3):param(22,6)));
                holds++;
                Execute(TrialOpKind.SeaStep,new SailStep(1),"帆鍵按住時正常航行");
                continue;
            }
            // Obtain a heading after local, non-mutating trim suggestions; never submit TurnSail.
            for(int j=0;j<13 && a is TurnSail;j++) a=nav.NextAction();
            if (a is TurnSail) a = new SailStep(1);
            if (a is SailStep st)
            {
                if (st.Heading is int h && session.Screen.Ocean?.Rudder is int rudder)
                {
                    int d = h & 255;
                    if (bot.World.WorldTick%turnEvery==0 && AngleDistance(rudder,d)>(post?steer(6,2):param(23,5)))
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
if (mode is "oneway" or "west" or "west-direct" or "india" or "india-via" or "supply" or "africa" or "africa-safe" or "africa-aden")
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
if ((mode is "direct-story" or "oneway" or "west" or "west-direct" or "india" or "india-via" or "supply" or "africa" or "africa-safe" or "africa-aden") && Here() == 49)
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
if ((mode is "west" or "west-direct" or "india" or "india-via" or "supply" or "africa" or "africa-safe" or "africa-aden") && Here() == 49)
{
    if (session.Pending.Screen == ScreenId.PlazaMenu) Pick(7, "離開廣場");
    while (Resolve()) {}
    int[] ports = mode switch
    {
        "west" => [81,47],
        "india" => [47,80,44,42],
        "africa" or "africa-safe" => [47,80,44,42,..cfg[0].Split('-').Select(int.Parse)],
        "africa-aden" => [47,80,44,42,40,39,37,75,34],
        "india-via" or "supply" => [47,80,46,44,42],
        _ => [47]
    };
    foreach (int target in ports)
    {
        try
        {
            if (Here()==34 && target==35 && param(24,0)>0) Rest(param(24,0));
            Sail(target);
 if(Here()==47){
 var st=new LiveEventState(session);
 Console.WriteLine($"麻六甲 t{bot.World.WorldTick} 金{bot.Gold}");
 Act(new EnterFacility(1),"進交易所");
 for(int gi=0;gi<300;gi++){
 if(Resolve())continue;
 if(session.Pending.Screen==ScreenId.TradeMenu){Pick(session.Pending.MenuOptions!.First(o=>o.Enabled&&o.Text.Contains("離開")).Index,"退出");continue;}
 break;
 }
 Console.WriteLine($"交易所 E132 {st.Completed(131)} #105 {st.ItemHeld(105)} t{bot.World.WorldTick} 金{bot.Gold} 畫面{session.Pending.Screen}");
 if(st.ItemHeld(105)){
 Act(new EnterFacility(5),"進公會");
 for(int j=0;j<80;j++){
 if(Resolve())continue;var q=session.Pending;
 if(q.Screen==ScreenId.GuildMenu){if(st.ItemHeld(105)){Pick(1,"賣");continue;} Pick(5,"退出");break;}
 if(q.Kind==PendingKind.Item){
 if(!st.ItemHeld(105)){Act(new CancelItemSelect(),"完成");continue;}
 if(q.ItemIds?.Contains(105)==true){Act(new SelectItemSlot(105),"選105");continue;}
 }
 if(q.Kind==PendingKind.YesNo && q.MsgId==1274){Execute(TrialOpKind.YesNo,null,"賣",true);continue;}
 Console.WriteLine($"未處理 {q.Screen} {q.Text}");break;
 }
 Console.WriteLine($"出公會 #105 {st.ItemHeld(105)} t{bot.World.WorldTick} 金{bot.Gold}");
 }

 }


            var town = bot.World.Towns[target];
            var rules = bot.Queries.For(bot.World);
            Console.WriteLine($"西行港 {target} 補給餘 {rules.Pier.SailableDays()} 天，我方份額 {rules.Town.GetPlayerShare(target)}%");
            if (mode=="supply" && target==47) RefitSupply();
            if(target==11){ Lisbon();atlantic=true;nav=new SeaNavigator(bot,bot.Queries,navLog); Rest();continue;}
            if(atlantic){
                var w=bot.World;
                Console.WriteLine($"新大陸 t{w.WorldTick} 現金 {bot.Gold} #21={w.GetPerson(21).ForceId} F19 {w.Forces[19].TreasuryGold} 新大陸股 {string.Join(",",new[]{64,65,66,67,68,70}.Select(id=>rules.Town.GetForceShare(id,19)))}");
                if (target==65){BuyMap172();while(Resolve()){} F19();}
                if (target==67){ContractOne(67); Market67();}
                if (target==31)Rest();
                continue;
            }
            if (post) Rest();
            if ((mode is "africa" or "africa-safe" or "africa-aden") && target is 37 or 75 or 34 or 35 or 33 or 72 or 29 or 73 or 32 or 31 or 30 or 11) {
               ContractOne(target);
               Console.WriteLine($"當前 {target} 現金 {bot.Gold} tick={bot.World.WorldTick} 商{town.EconomyDev} 軍{town.MilitaryDev} 各海域勢力 {string.Join(",",bot.World.Forces[bot.World.PlayerForceId].SeaAreaInfluence)} F12 {string.Join(",",bot.World.Forces[12].SeaAreaInfluence)} ");
               if (param(11,0)>0 && target<=param(18,99) && rules.Town.GetPlayerShare(target)>0) {
                   int nextPort=Array.IndexOf(ports,target)+1;
                   Trade(nextPort<ports.Length ? ports[nextPort] : target,nextPort<ports.Length);
                   while(Resolve()) {}
                   Console.WriteLine($"交易 {target} 現金 {bot.Gold} tick={bot.World.WorldTick}");
               }
            }
            if (target==42)
            {
                BuyMap();
                if (mode is "africa" or "africa-safe" or "africa-aden")
                {
                    while (Resolve()) {}
                    var state = new LiveEventState(session);
                    if (session.Screen.TopScreen==ScreenId.TownSceneView && !state.Completed(133))
                    {
                        Act(new EnterFacility(0),"卡利亥特進廣場，找塞維");
                        for(int k=0; k<128 && Resolve(); k++) {}
                        if(session.Pending.Screen==ScreenId.PlazaMenu) Pick(7, "離開廣場");
                        while (Resolve()) {}
                    }
                    Console.WriteLine($"塞維招募劇情 E134={state.Completed(133)}");
                    if (mode is "africa-safe" or "africa-aden")
                    {
                        post=true; if(param(4,1)>0) RefitSupply();
                        while(Resolve()) {}
                        Rest();
                    }
                }
            }
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"西行未達 {target}：{e.Message} (tick={bot.World.WorldTick})");
            foreach(var line in navLog.TakeLast(6)) Console.WriteLine(line);
            break;
        }
    }
}
tape.End(new TapeEnd { Stop = $"未完賽：港 {Here()}，尚未拿證", Ops = driver.Ops,
    Days = bot.World.WorldTick / 48, RuleSig = VideoTape.RuleSig(session), FlowSig = VideoTape.FlowSig(session) });
Console.WriteLine($"事件 {string.Join(",",session.PlayedEvents)}");
Console.WriteLine($"未完賽：港 {Here()} trim={trims} tick={bot.World.WorldTick} ops={driver.Ops} gold={bot.World.Forces[bot.World.PlayerForceId].TreasuryGold}");
