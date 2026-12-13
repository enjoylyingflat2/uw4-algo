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
var cfg = "44-80-47-49-60-59-60-56-60-59-122_12_24_3_1_6_5_1_1_0_0_0_50_12_3_0_6_5_99_1_12_3_4_3_0_3_0_3_0_20_2_1_0_1_0_1_1_1_0_2_0_54_3_3_12_5392_20_0_2".Split('_');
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
int lastState=2;
int Here() => session.Screen.TownInfo?.TownId ?? -1;
void Execute(TrialOpKind k, PlayerAction? a, string doing, bool yes = false)
{
    var step = new TrialOp(k, a, yes, $"西行對照：{mode}", doing, "西行測試", k == TrialOpKind.SeaStep);
    var r = driver.Execute(step);
    if (r.Ok == false) throw new InvalidOperationException($"{doing}: {r.Reason}");
    r.Day = bot.World.WorldTick / 48;
    tape.Write(r);
    if(bot.World.WorldTick>9200&& Uw4.Core.Rules.SchemeRules.State(bot.World,3,17)!=lastState){lastState=Uw4.Core.Rules.SchemeRules.State(bot.World,3,17);Console.WriteLine($"外交狀態{lastState} t{bot.World.WorldTick}");}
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
    int bags=target==57?1:param(target switch {75=>7,34=>8,35=>9,_=>10},1);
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
    Console.WriteLine($"港 {target} 實付 {before-bot.Gold}，我方 {r.Town.GetPlayerShare(target)}%，#12 {r.Town.GetForceShare(target,12)}%，tick={bot.World.WorldTick}");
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
void PickChart(int id)
{
    var state = new LiveEventState(session);
    ulong old = bot.Gold;
    bool opened=false;
    Act(new EnterFacility(5),"東亞進公會");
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
            if (state.ItemHeld(id)) { Act(new CancelItemSelect(),"已買地圖，離開名單"); continue; }
            if (p.Screen==ScreenId.ItemInfoView && p.InfoItemId==id) { Act(new ConfirmItemInfo(),"確認寶物"); continue; }
            if (p.ItemIds?.Contains(id)==true) { Act(new SelectItemSlot(id),"挑選寶物 #指定"); continue; }
            throw new InvalidOperationException("正常貨架沒有寶物 #指定");
        }
        if (p.Kind==PendingKind.YesNo && p.MsgId==1260)
        { Execute(TrialOpKind.YesNo,null,"確認購買寶物",true); continue; }
        throw new InvalidOperationException($"未處理公會畫面 {p.Kind}/{p.Screen}/{p.Text}");
    }
    if (!state.ItemHeld(id)) throw new InvalidOperationException("#指定 未入手");
    Console.WriteLine($"寶物 #指定 已持有，實付 {old-bot.Gold}，tick={bot.World.WorldTick}，現金 {bot.Gold}");
}

void StopAt(int id,int expected){
 Act(new EnterFacility(id),"走訪劇情地點");
 for(int i=0;i<80;i++){
 if(Resolve())continue;var q=session.Pending;
 if(q.Screen==ScreenId.TownSceneView)break;
 Console.WriteLine($"地點 {id} {q.Screen} {q.Text} {string.Join(",",q.MenuOptions?.Select(x=>x.Text)??[])}");
 if(q.Screen==ScreenId.EventChoiceMenu && q.MenuOptions?.Any(o=>o.Text is "暫且前進" or "繼續前進" or "趕走")==true){Pick(q.MenuOptions.Any(o=>o.Text=="尋找小路")?1:0,"前進找小路或趕走");continue;}
 if(q.Screen==ScreenId.TavernMenu){Pick(4,"離開酒館");continue;}
 if(q.Kind==PendingKind.YesNo){Execute(TrialOpKind.YesNo,null,"同意探訪",true);continue;}
 break;}
 Console.WriteLine($"地點 {Here()} E{expected}={session.EventRecordState(expected).Completed} t{bot.World.WorldTick} gold{bot.Gold} 道具{string.Join(",",bot.Queries.For(bot.World).Guild.OwnedItems())} 旗{bot.World.Towns[Here()].FacilityBitmask}");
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
void Peace(){
 var w=bot.World; var r=bot.Queries.For(w);
 int lead=w.Forces[17].LeaderPersonId;
 Console.WriteLine($"Peace 首領{lead} 記號{(lead<235?w.GetPerson(lead).TalkMark:-1)} 雙方={Uw4.Core.Rules.SchemeRules.State(w,w.PlayerForceId,17)} 區域={string.Join(",",w.Forces[w.PlayerForceId].SeaAreaInfluence)}");
 if(Uw4.Core.Rules.SchemeRules.State(w,w.PlayerForceId,17)!=2)return;
 void Deputy(int from,int to){
 Act(new OpenDeck(),"調整副官");while(Resolve()){}
 if(session.Pending.Panel is DeckPanel deck&&!deck.Personnel){Act(new DeckOp(DeckOpKind.ToggleMode),"人事");while(Resolve()){}}
 Act(new DeckOp(DeckOpKind.Slot,from),"選擇李華梅");while(Resolve()){}
 Act(new DeckOp(DeckOpKind.Slot,to),"調動李華梅");while(Resolve()){}
 if(w.FlagshipCabinPersonIds[to]!=3)throw new InvalidOperationException("副官調動失敗");
 Act(new DeckOp(DeckOpKind.Leave),"退出甲板");while(Resolve()){}
 }
 Deputy(14,15);
 Act(new EnterFacility(5),"交涉文書");
 bool sent=false; int count=0;
 for(int i=0;i<40;i++){
 if(Resolve())continue;var p=session.Pending;
 Console.WriteLine($"{p.Screen} {p.Text} {string.Join(",",p.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}")??[])}");
 if(p.Screen==ScreenId.TownSceneView)break;
 if(p.Screen==ScreenId.GuildMenu){if(sent){Pick(5,"離開");break;}Pick(2,"交涉");sent=true;continue;}
 if(p.Screen==ScreenId.LetterMenu){Pick(count>=(session.EventRecordState(305).Completed?param(43,2):param(38,3))?6:3,"停戰或返回");continue;}
 if(p.Screen==ScreenId.SelectForceView){Pick(p.MenuOptions!.First(x=>x.Text.Contains("來島")).Index,"來島家");continue;}
 if(p.Kind==PendingKind.YesNo){Execute(TrialOpKind.YesNo,null,"確認停戰",true);count++;continue;}
 throw new InvalidOperationException($"文書 {p.Screen}");
 }
 while(Resolve()){}
 Deputy(15,14);Console.WriteLine($"送出{count}封 t{bot.World.WorldTick} 金{bot.Gold}");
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
void Rank(string name){
 var w=bot.World;var r=bot.Queries.For(w);var p=w.PlayerForceId;
 var sea=Uw4.Core.Rules.TownQueries.RegionOf(w,54);
 Console.WriteLine($"RANK {name} t{w.WorldTick} cash{bot.Gold} P{p} sea{sea} crew{string.Join("/",bot.PlayerShips.Select(x=>x.SailorCount))} F{string.Join(" ",Enumerable.Range(0,24).Where(i=>w.Forces[i].CapitalTownId!=98&&w.Forces[i].SeaAreaInfluence[sea]>0).OrderByDescending(i=>w.Forces[i].SeaAreaInfluence[sea]).Select(i=>$"{i}:{w.Forces[i].SeaAreaInfluence[sea]}dip{Uw4.Core.Rules.SchemeRules.State(w,p,i)}"))}");
 foreach(int tid in new[]{54,55,56,57,58,59,60,85}){
 var z=w.Towns[tid];
 Console.WriteLine($"Q {tid} {session.TownName(tid)} contract{(z.EconomyDev+z.MilitaryDev)/4} C{z.EconomyDev/2} M{z.MilitaryDev/2} fac{z.FacilityBitmask} pool{z.EconomyInvestAccum}/{z.MilitaryInvestAccum} holds{string.Join("/",z.ForceShares.Where(x=>x.SharePercent>0).Select(x=>$"{x.ForceId}:{x.SharePercent}"))}");}
}
void WaitCap(){while(Resolve()){}}
void BuyEast(bool military,int qty){
 var w=bot.World;var r=bot.Queries.For(w);var p=w.PlayerForceId;var tid=Here();
 if(qty<=0||r.Town.GetPlayerShare(tid)<=0)return;
 Act(new EnterFacility(military?6:1),"進交易所或王宮");
 int n=0;
 for(int i=0;i<80;i++){
 if (Resolve())continue;
 var q=session.Pending;
 if(q.Screen==ScreenId.TownSceneView)break;
 if(q.Screen==ScreenId.PalaceMenu||q.Screen==ScreenId.TradeMenu){
 if(qty<=0||n>5){Pick(military?7:3,"退出");break;}
 Pick(1,military?"軍投":"商投");n++;continue;}
 if(q.Kind==PendingKind.Amount){
 int units=Math.Min(qty,q.MaxAmount/q.MinAmount);
 Console.WriteLine($"BUY t{w.WorldTick} T{tid} {military} quote{q.MinAmount} qty{units} gold{bot.Gold}");
 if(bot.Gold<q.MinAmount*units+6000)throw new InvalidOperationException("不足買入");
 Act(new CommercialInvest(units*q.MinAmount),"買當前份額");qty-=units;continue;}
 throw new InvalidOperationException($"投資異常{q.Screen}");}
 while(Resolve()){}
 Console.WriteLine($"AFTER T{tid} t{w.WorldTick} held{r.Town.GetPlayerShare(tid)} cash{bot.Gold} inf{w.Forces[p].SeaAreaInfluence[5]}/{w.Forces[17].SeaAreaInfluence[5]} dip{Uw4.Core.Rules.SchemeRules.State(w,p,17)} friend{w.Forces[p].DiplomaticFriendship[17]} posture{string.Join(".",w.Forces[p].StrategicPosture)}/{string.Join(".",w.Forces[17].StrategicPosture)}");
}
void CapCrew(int rounds,int main,int aux){
 if(rounds<=0)return;
 Act(new EnterFacility(4),"募集水手");WaitCap();
 Pick(2,"募集");WaitCap();
 for(int n=0;n<8&&session.Pending.Kind==PendingKind.YesNo;n++){
  Console.WriteLine($"CAP ask {session.Pending.MsgId}/{session.Pending.Text}");Execute(TrialOpKind.YesNo,null,"答覆",n<rounds);WaitCap();}
 if(session.Screen.CrewAlloc is {} v){
  Console.WriteLine($"CAP alloc target{v.Target} "+string.Join("|",v.Rows.Select(h=>$"{h.ShipName} {h.Count}/{h.Capacity} req{h.ReqCrew}")));
  int left=v.Target;int[] wants=v.Rows.Select((h,i)=>Math.Min(h.Capacity,i==0?main:aux)).ToArray();
  for(int i=wants.Length-1;i>=0;i--){wants[i]=Math.Min(left,wants[i]);left-=wants[i];}
  foreach(bool dec in new[]{true,false})for(int i=0;i<wants.Length;i++){
   var c=session.Screen.CrewAlloc!.Rows[i].Count;
   if(c==wants[i]||(wants[i]<c)!=dec)continue;Act(new AdjustCrewAlloc(i,wants[i]),"分配水手");WaitCap();}
  Act(new ConfirmCrewAlloc(),"完成調配");WaitCap();
  if(session.Pending.Kind==PendingKind.YesNo){Console.WriteLine($"CAP crewend {session.Pending.Text}");Execute(TrialOpKind.YesNo,null,"確認配置",true);WaitCap();}
 }
 if(session.Pending.Screen==ScreenId.TavernMenu){Pick(4,"離開酒館");WaitCap();}
 Console.WriteLine($"TrueCrew {string.Join("/",bot.PlayerShips.Select(x=>x.SailorCount))}");
}

void SellExtra(){
 var r=bot.Queries.For(bot.World);
 Console.WriteLine($"ITEMS {string.Join("/",r.Guild.OwnedItems().Select(n=>$"{n}:{r.Guild.BasePrice(n)}"))}");
 if(!r.Guild.OwnedItems().Contains(116)) return;
 Act(new EnterFacility(5),"進杭州公會");
 for(int i=0;i<50;i++){
 if(Resolve())continue;
 var q=session.Pending;
 if(q.Screen==ScreenId.GuildMenu){
  if(r.Guild.OwnedItems().Any(n=>n==116)){Pick(1,"換現金");continue;}
  Pick(5,"離開公會");break;
 }
 if(q.Kind==PendingKind.Item){
  var slot=q.ItemIds?.FirstOrDefault(n=>n==116,-1)??-1;
  if(slot<0){Act(new CancelItemSelect(),"停止販賣");continue;}
  Act(new SelectItemSlot(slot),$"出售{slot}");continue;
 }
 if(q.Kind==PendingKind.YesNo&&q.MsgId==1274){Console.WriteLine($"SALE {q.Text}");Execute(TrialOpKind.YesNo,null,"確認售出",true);continue;}
 throw new InvalidOperationException($"公會異常{q.Screen} {q.Text}");
 }
 WaitCap();Rank("Cash");
}
void Sail(int target, int retries = 0)
{
    int steer(int i,int def)=>post ? (i switch {1=>300,2=>12,3=>3,5=>6,6=>5,_=>def}):(target is 35 or 33 or 72 or 29 or 73 or 32 or 31 or 30 or 11)?param(i+11,param(i,def)):param(i,def);
    bool homeward=false; bool village=target==122;
    bool korf=false,hok=param(34,0)==1;
    bool hunting=target==153;var name = hunting?"東亞真證":village?"科爾夫補給村":session.TownName(target);
    if(session.Pending.Screen!=ScreenId.OceanSceneView)Act(new EnterFacility(3), "進碼頭補水糧");
    bool departed = false;
    int wp=0;
    (int X,int Y)[] points = village?param(35,0) switch{1=>[(35496,6352),(35896,5784)],2=>[(35712,6464),(36120,5616)],_=>[]} :Here()==59 && target!=59 ? param(31,0) switch {
        1=>[(35136,6592),(34864,6952)],
        2=>[(35480,6408),(35304,6936),(34576,7144)],
        3=>[(35256,6632),(34984,7096)],
        4=>[(35496,6272),(35672,6696),(34968,7152)],
        _=>[]
    }: target==59 ? (session.EventRecordState(281).Completed?param(33,2):param(30,0)) switch {
        1=>[(35232,7008),(35352,6504)],
        2=>[(34864,6952),(35136,6592)],
        3=>[(35424,7232),(35528,6464)],
        _=>[]
    }: Here()==34 && target==35 ? param(26,0) switch
    {
        1 => [(24248,12816),(24224,13200),(23640,13696)],
        2 => [(24080,12872),(24120,13296),(23472,13872)],
        _ => []
    } : [];
    void SetAim()
    {
        if(hunting){var it=bot.World.Items[153];nav.SetDestination(new SeaDestination(null,it.PosX,it.PosY,"東亞真證"));nav.CommitLeg=true;}
        else if(wp<points.Length)
        {
            var q=points[wp];
            nav.SetDestination(new SeaDestination(null,q.X,q.Y,"外海離岸航段"));
        }
        else if(village){nav.SetDestination(hok?new SeaDestination(null,38368,3280,"科爾夫補給村"):new SeaDestination(null,35712,5248,"北海道補給村"));nav.CommitLeg=true;Console.WriteLine($"起程往{nav.Destination} t{bot.World.WorldTick} 餘糧{nav.SailableDays()}");}
        else nav.SetDestination(SeaDestination.Town(bot.World,target,name));
    }

    int holds = 0;
    int sailReleaseTick = -1;
    for (int i=0; i<16000 && driver.Ops<54000; i++)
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
            if(village && (q.Contains("北海道")||q.Contains("科爾夫"))){
                korf=q.Contains("科爾夫");Console.WriteLine($"抵村 {q} tick={bot.World.WorldTick} 糧{nav.SailableDays()} 水手{bot.PlayerShips.Sum(z=>z.SailorCount)}");
                Execute(TrialOpKind.YesNo,null,q,true);continue;
            }
            if (!q.Contains("停靠")) throw new InvalidOperationException($"海上意外選擇 {p.MsgId}: {q}");
            int offered = Enumerable.Range(0,bot.World.TownStatics.Length)
                .Where(t=>!string.IsNullOrEmpty(session.TownName(t)) && q.Contains(session.TownName(t),StringComparison.Ordinal))
                .OrderByDescending(t=>session.TownName(t).Length).FirstOrDefault(-1);
            bool accept = offered == target || (offered >= 0 && nav.ShouldDock(offered,false));
            if (accept && offered != target)
                Console.WriteLine($"接受避險港 {offered} {session.TownName(offered)}，存糧 {nav.SailableDays()}，tick={bot.World.WorldTick}");
            Execute(TrialOpKind.YesNo, null, q, accept); continue;
        }
        if(p.Screen==ScreenId.VillageMenu){
            var choice=(homeward&&param(47,0)==1? new[]{0,1,2,3,4}:new[]{0,1,2,4}).First(i=>p.MenuOptions!.Any(o=>o.Index==i && o.Enabled));Pick(choice,"補給、住宿、修理後出港");while(Resolve()){}
            if(choice==3&&session.Screen.CrewAlloc is {} cv){
 Console.WriteLine($"北海道募人 {cv.Total}→{cv.Target}");
 foreach(var a in cv.StepsTo(cv.AveragePreset())) Act(a,"平均配置");
 Act(new ConfirmCrewAlloc(),"確認募人");while(Resolve()){}}
 if(choice==4){Console.WriteLine($"出村 t{bot.World.WorldTick} 糧{nav.SailableDays()} E305={session.EventRecordState(305).Completed} #179={new LiveEventState(session).ItemHeld(179)}");if(korf){
                var w=bot.World;var rq=bot.Queries.For(w);
                foreach(int j in Enumerable.Range(54,7)){var tt=w.Towns[j];Console.WriteLine($"港價 {j} 我{rq.Town.GetPlayerShare(j)} 他{rq.Town.GetForceShare(j,17)} 商{tt.EconomyDev} 軍{tt.MilitaryDev} 旗{tt.FacilityBitmask}");}
                if(param(41,0)==0)return;
                if(param(46,0)>0){
 Act(new OpenCrewAlloc(),"分配水手");while(Resolve()){}
 if(session.Screen.CrewAlloc is {} ca){
   int size=param(46,30);
   foreach(var a in ca.StepsTo(new[]{size,size})) Act(a,"保留返航水手");
   Act(new ConfirmCrewAlloc(),"確認水手配置");while(Resolve()){}
   if(session.Pending.Kind==PendingKind.YesNo){ Execute(TrialOpKind.YesNo,null,"確認未配置人數",true);while(Resolve()){}}
   Console.WriteLine($"水手 {ca.Total}→{2*size} 可航{nav.SailableDays()} 畫面{session.Pending.Screen}");
 }
}
homeward=true; hok=false; wp=0;points=param(40,0) switch{1=>[(37600,3936),(36592,4552)],2=>[(36960,4144),(35912,4904)],_=>[]}; SetAim();nav.CommitLeg=true;
            }else if(homeward){
                village=false;target=param(41,0);name=session.TownName(target);
                points=param(42,0) switch{1=>[(35896,5784),(35496,6352)],2=>[(35896,5784),(35496,6352),(35136,6912),(34472,7352)],3=>[(35760,5760),(35584,6592),(34752,7440)],_=>[]};wp=0;SetAim();
            }else{hok=true;SetAim();}}
            continue;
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
            if((village?param(37,1):param(25,0))==2)
                h=Math.Abs(dx)>=Math.Abs(dy)?(dx>=0?64:192):(dy>=0?128:0);
            var point=wheel.MinBy(q=>AngleDistance(q.h,h));
            var people=bot.PlayerShips.Sum(z=>z.SailorCount);
            Console.WriteLine($"遭遇 {enemy.ForceName}/{enemy.CaptainName}，往畫面反方向撤離，tick={bot.World.WorldTick}，我方{people}人");
            if (sailReleaseTick>=0)
            { Act(new HoldControls(null,0),"放開帆角鍵"); sailReleaseTick=-1; }
            if ((village?param(37,1):param(25,0))==4) Act(new ToggleHalfSail(true),"開半帆改風向");
            if ((village?param(37,1):param(25,0))!=3) Act(new SteerWheel(point.dx,point.dy),"從畫面避開敵旗艦");
            Console.WriteLine($"戰場起點：我 {me.FineX:F1},{me.FineY:F1} 船首{me.Heading}／敵 {enemy.FineX:F1},{enemy.FineY:F1}；選舵{h}");
            for(int frame=0;frame<2100 && session.Screen.BaseScreen==ScreenId.NavalBattleView;frame++)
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
            
            SetAim();
            continue;
        }
        if (p.Kind == PendingKind.Action && p.Screen == ScreenId.OceanSceneView)
        {
            if (!departed)
            {
                departed = true;
                SetAim();
            }
            if(hunting&&bot.Queries.For(bot.World).SeaSearch.FindTreasure()==153){
 if(sailReleaseTick>=0)Act(new HoldControls(null,0),"釋放");
 Act(new OpenExplore(),"地圖方位探查");WaitCap();
 if(session.Pending.Kind==PendingKind.YesNo){Execute(TrialOpKind.YesNo,null,"確認探索",true);WaitCap();}
 Console.WriteLine($"Seek {session.Pending.Screen} {session.Pending.Text}");
 return;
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
                if(PassMap.PixelDistance(f.PosX,f.PosY,q.X,q.Y)<=96)
                { Console.WriteLine($"外海航點 {q} 已過 tick={bot.World.WorldTick}"); wp++; SetAim(); }
            }
            if(homeward&& village){ if(nav.Destination?.TownId!=null)SetAim(); nav.CommitLeg=true; if(bot.World.WorldTick%96==0)Console.WriteLine($"回程 t{bot.World.WorldTick} {nav.FleetPos()} {nav.Destination} 糧{nav.SailableDays()}"); } var a = nav.NextAction();
            int period = post ? steer(2,24) : param(20,12);
            if(homeward && village)period=param(44,6);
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
            if(homeward && village && bot.World.WorldTick>14800){ var fl=bot.PlayerFleet; int west=param(45,5400);int gx=fl.PosX>36464?36360:fl.PosX>36048?35980:fl.PosX>35755?35736:35728; int gy=gx==35728?5264:gx==36360?5220:west;
                a=new SailStep(1,Heading:bot.Queries.For(bot.World).Sailing.DirectionTo(fl.PosX,fl.PosY,gx,gy)); }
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
            Sail(target); if(target==122){
                    Console.WriteLine($"返抵 {Here()} t{bot.World.WorldTick} 狀態{Uw4.Core.Rules.SchemeRules.State(bot.World,3,17)}");
                    if(Here()>=0){
                      var ownX=bot.World.Forces[3];var oppX=bot.World.Forces[17];
                      Console.WriteLine($"返抵分數 t{bot.World.WorldTick} 金{bot.Gold} 我{ownX.SeaAreaInfluence.Sum(a=>(int)a)} 對{oppX.SeaAreaInfluence.Sum(a=>(int)a)} 友好{ownX.DiplomaticFriendship[17]} 目標{ownX.StrategicPosture[1]}/{oppX.StrategicPosture[1]}");
                      if(ownX.StrategicPosture[1]==oppX.StrategicPosture[1]&&(bot.World.Towns[Here()].FacilityBitmask & (1u<<5))!=0) Peace();
                      if(Here()==54){Rest(2); Sail(55);}else if(Here()==55){Rest(2);Sail(54);Peace(); Rest(2);Sail(55);}
                      Console.WriteLine($"往返 {Here()}  t{bot.World.WorldTick} 狀態{Uw4.Core.Rules.SchemeRules.State(bot.World,3,17)}");
                    }
if(Here()==55&&Uw4.Core.Rules.SchemeRules.State(bot.World,3,17)==0){
 var w=bot.World;var r=bot.Queries.For(w);var ff=w.Forces;
 Rank("T55");Console.WriteLine($"55 inv{string.Join("/",r.Guild.OwnedItems())} #109flags{w.Items[109].Flags} crew{string.Join("/",bot.PlayerShips.Select(x=>x.SailorCount))}");
 Trade(54,true);WaitCap();CapCrew(1,106,21);if(w.WorldTick<20352)Rest(1);Rank("pre-entry");
 BuyEast(false,34);BuyEast(true,36);
 Rank("TradeT55");Sail(54);Rank("T54");
 if(Here()==54){
  Trade(55,true);WaitCap();Rank("SaleT54"); SellExtra();
  if(w.WorldTick<21600 ||bot.Gold<64000){Sail(55);Trade(54,true);WaitCap();Rank("Return");Sail(54);Trade(55,false);WaitCap();Rank("ReSale");}
  for(int tx=0;tx<4;tx++){
  int need=ff[17].SeaAreaInfluence[5]-ff[3].SeaAreaInfluence[5];
  Console.WriteLine($"GAP {need} t{w.WorldTick} cash{bot.Gold} held179={new LiveEventState(session).ItemHeld(179)}");
  if(need<=0)break;
  int lots=Math.Min(Math.Max(0,(int)bot.Gold-6000)/1800,Math.Min(20,(int)Math.Ceiling(need/4.3)));
  if(lots<1)break;
  BuyEast(false,lots);
  }
  if(ff[17].SeaAreaInfluence[5]<=ff[3].SeaAreaInfluence[5]){
   Act(new EnterFacility(5),"杭州公會");WaitCap();
   Console.WriteLine($"RANK guild E108={session.EventRecordState(108).Completed} {session.Pending.Screen} {session.Pending.Text} {string.Join(",",session.Pending.MenuOptions?.Select(x=>x.Text)??[])} #179={new LiveEventState(session).ItemHeld(179)}");
   Console.WriteLine($"GUILD E108 {session.EventRecordState(108).Completed} #186 {new LiveEventState(session).ItemHeld(186)}");
   if(session.Pending.Screen==ScreenId.GuildMenu){Pick(5,"離開公會");WaitCap();}
   if(new LiveEventState(session).ItemHeld(186)){
    Act(new EnterFacility(3),"東亞碼頭合圖");WaitCap();
    Console.WriteLine($"PIER E109 {session.EventRecordState(109).Completed} #160 {new LiveEventState(session).ItemHeld(160)} #153flag {w.Items[153].Flags} {session.Pending.Screen} {session.Pending.Text}");
    if(session.Pending.Screen==ScreenId.PierMenu){Pick(3,"退出碼頭");WaitCap();}
    if((w.Items[153].Flags&3)==1&&new LiveEventState(session).ItemHeld(160)){
     Console.WriteLine($"VISIBLE 153 {w.Items[153].PosX}/{w.Items[153].PosY} radius{r.SeaSearch.Radius()}");
     Sail(153);
     Console.WriteLine($"FIND 153 {new LiveEventState(session).ItemHeld(153)} tick{w.WorldTick} cash{bot.Gold}");

     Sail(57);ContractOne(57);PickChart(142);WaitCap();PickChart(169);WaitCap();Rest(1);Sail(54); StopAt(4,144);PickChart(170);WaitCap();
     Rest(1);Sail(57); StopAt(4,145);
     if((w.Towns[57].FacilityBitmask&(1<<11))!=0)StopAt(11,294);
     if(session.Pending.Screen==ScreenId.TownSceneView){Rest(1);Sail(54);StopAt(4,146);StopAt(4,285);
      if((w.Towns[54].FacilityBitmask&(1<<11))!=0)StopAt(11,284);
       if(new LiveEventState(session).ItemHeld(131)){
 for(int xx=0;xx<3&&session.Pending.Screen==ScreenId.TownSceneView;xx++){Act(new EnterFacility(5),"進杭州公會");WaitCap();}
 for(int i=0;i<70;i++){if(Resolve())continue;var q=session.Pending;
 if(q.Screen==ScreenId.GuildMenu){if(r.Guild.OwnedItems().Any(n=>n is 131 or 169 or 170 or 171)){Pick(1,"出售");continue;}Pick(5,"離開");break;}
 if(q.Kind==PendingKind.Item){var slot=q.ItemIds?.FirstOrDefault(n=>n is 131 or 169 or 170 or 171,-1)??-1;
 if(slot<0){Act(new CancelItemSelect(),"停止販賣");continue;}Act(new SelectItemSlot(slot),$"出售{slot}");continue;}
 if(q.Kind==PendingKind.YesNo&&q.MsgId==1274){Console.WriteLine($"SALE {q.Text} 金{bot.Gold}"); Execute(TrialOpKind.YesNo,null,"確認售出",true);continue;}
 throw new InvalidOperationException($"賣寶 {q.Screen} {q.Text}");}
 WaitCap();
 Console.WriteLine($"出售後 t{w.WorldTick} 金{bot.Gold} 持有{string.Join(",",r.Guild.OwnedItems())}");
 Trade(55,true);WaitCap();Sail(55);Trade(54,false);WaitCap();Console.WriteLine($"順賣泉州 t{w.WorldTick} 金{bot.Gold}");
 int[] south=param(48,0)==1?[81,50,47,44,42,40,38]:[80,44,42,40,38];
 foreach(int dst in south){
 Sail(dst);WaitCap();
 Console.WriteLine($"南下 {Here()} t{w.WorldTick} 金{bot.Gold} 疲{bot.PlayerFleet.Fatigue} 水手{string.Join(",",bot.PlayerShips.Select(x=>x.SailorCount))} 區域值{string.Join(",",w.Forces[3].SeaAreaInfluence)}");
 if(dst==50){PickChart(168);WaitCap();}
 if(dst==42){
 Act(new EnterFacility(4),"酒館送委奈治爾黑琉璃碗");
 for(int j=0;j<180;j++){if(Resolve())continue;var q=session.Pending;
 if(q.Screen==ScreenId.TownSceneView){Act(new EnterFacility(4),"再訪卡利亥特酒館");continue;}
 if(q.Screen==ScreenId.TavernMenu){if(w.GetPerson(226).TalkMark>=2){Pick(4,"退出");break;}Pick(0,"喝一杯");continue;}
 if(q.Kind==PendingKind.YesNo&&q.MsgId is 64 or 991){Execute(TrialOpKind.YesNo,null,"同意交談送禮",true);continue;}
 throw new InvalidOperationException($"贈碗 {q.Screen} {q.Text}");}
 WaitCap(); Console.WriteLine($"贈碗 t{w.WorldTick} 委奈治爾={w.GetPerson(226).TalkMark} #142={new LiveEventState(session).ItemHeld(142)}");
 }
 if(dst==38){StopAt(4,129); Console.WriteLine($"阿爾{w.GetPerson(20).ForceId} 印度洋{string.Join(",",Enumerable.Range(0,24).Where(fi=>w.Forces[fi].SeaAreaInfluence[3]>0).Select(fi=>$"{fi}:{w.Forces[fi].SeaAreaInfluence[3]}"))}");foreach(int px in new[]{38,40,41,42,43,44,45,46,78,79}){var pt=w.Towns[px];Console.WriteLine($"#港{px} 商{pt.EconomyDev} 軍{pt.MilitaryDev} 份{string.Join(",",pt.ForceShares.Select(h=>$"{h.ForceId}:{h.SharePercent}"))}");}break;}
 if(bot.PlayerFleet.Fatigue>22)Rest(1);
 }

}
      }

    }
   }
  }
 }
}
                    break;}
 if(Here()==47 && !post){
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
            if(target==59){
Console.WriteLine($"大阪狀態櫻子={bot.World.GetPerson(231).TalkMark} flag4={(bot.World.EventFlags[0]&16)!=0}");void TavernOsaka()
        {
            Act(new EnterFacility(4),"進大阪酒館");
            while(Resolve()) {}
            if(session.Pending.Screen==ScreenId.TavernMenu)
            {
                if(!session.EventRecordState(278).Completed)
                {
                    Pick(0,"喝一杯");
                    while(Resolve()) {}
                    if(session.Pending.MsgId==64 && session.Pending.Kind==PendingKind.YesNo)
                        Execute(TrialOpKind.YesNo,null,"接受櫻子搭話",true);
                    while(Resolve()) {}
                }
                if(session.Pending.Screen==ScreenId.TavernMenu) Pick(4,"離開酒館");
            }
            while(Resolve()) {}
        }
        TavernOsaka();
        if(!session.EventRecordState(278).Completed) TavernOsaka();
        Console.WriteLine($"大阪 E278={session.EventRecordState(278).Completed}，tick={bot.World.WorldTick}");
        if(!session.EventRecordState(281).Completed&&param(39,0)==3){
            var ownX=bot.World.Forces[3];var oppX=bot.World.Forces[17];
            Console.WriteLine($"早寄 t{bot.World.WorldTick} 金{bot.Gold} 我{ownX.SeaAreaInfluence.Sum(a=>(int)a)} 對{oppX.SeaAreaInfluence.Sum(a=>(int)a)} 友好{ownX.DiplomaticFriendship[17]} 目標{ownX.StrategicPosture[1]}/{oppX.StrategicPosture[1]} 說明{rules.Deck.AbilityIn(3,6)}");
            if(ownX.StrategicPosture[1]==oppX.StrategicPosture[1])Peace();}
        if(session.EventRecordState(281).Completed){
            var state=new LiveEventState(session);
            Console.WriteLine($"再訪 E282={session.EventRecordState(282).Completed} 地圖{state.ItemHeld(171)} mask {town.FacilityBitmask}");
            if(session.EventRecordState(282).Completed && (town.FacilityBitmask & (1u<<11))!=0){
                Act(new EnterFacility(11),"參訪大阪遺跡");
                for(int i=0; i<220; i++){
                    if(Resolve())continue;
                    var q=session.Pending;
                    if(q.Screen==ScreenId.TownSceneView)break;
                    Console.WriteLine($"寺院 {q.Screen} {q.Text} {string.Join(",",q.MenuOptions?.Select(x=>x.Text)??[])}");
                    if(q.Screen==ScreenId.EventChoiceMenu && q.MenuOptions?.Any(x=>x.Text.Contains("磁石"))==true){Pick(0,"依靠磁石");continue;}
                    if(q.Kind==PendingKind.YesNo){Execute(TrialOpKind.YesNo,null,"參拜",true);continue;}
                    break;
                }
            }
            Console.WriteLine($"寺院後 t{bot.World.WorldTick} E277={session.EventRecordState(277).Completed} 已持有 {string.Join(",",Enumerable.Range(150,50).Where(i=>state.ItemHeld(i)))}");
            var own=bot.World.Forces[3];var opp=bot.World.Forces[17];
            Console.WriteLine($"停戰 t{bot.World.WorldTick} 金{bot.Gold} 我{own.SeaAreaInfluence.Sum(a=>(int)a)} 對{opp.SeaAreaInfluence.Sum(a=>(int)a)} 友好{own.DiplomaticFriendship[17]} 目標{own.StrategicPosture[1]}/{opp.StrategicPosture[1]} 說明{string.Join(",",Enumerable.Range(0,40).Where(i=>bot.World.GetPerson(i).ForceId==3).Select(i=>$"{i}:{rules.Deck.AbilityIn(i,6)}"))} 交戰{Uw4.Core.Rules.SchemeRules.State(bot.World,3,17)}");
            if(param(39,0)==0)Peace();if(param(36,0)!=1) Rest(param(36,0));continue;
        }
        
}
if(target==56 && session.EventRecordState(278).Completed){foreach(var f in new[]{4,3,7})
            {
                Act(new EnterFacility(f),"澳門依序：酒館、碼頭、總督府");
                while(Resolve()) {}
                if (session.Pending.Screen == ScreenId.TavernMenu) Pick(4,"離開酒館");
                if (session.Pending.Screen == ScreenId.PierMenu) Pick(3,"離開碼頭");
                if (session.Pending.Screen == ScreenId.PalaceMenu) Pick(7,"離開總督府");
                while(Resolve()) {}
            }
            Console.WriteLine($"澳門 E279={session.EventRecordState(279).Completed}, E280={session.EventRecordState(280).Completed}, E281={session.EventRecordState(281).Completed}，tick={bot.World.WorldTick}"); }
if(target==56 && param(39,0)==1) Peace(); if(target==11){ Lisbon();continue;}
            if (post && !(target==59 && param(32,0)>0)) Rest();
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
            Console.WriteLine($"畫面 {session.Pending.Screen} {session.Pending.Text} {string.Join(",",session.Pending.MenuOptions?.Select(x=>x.Text)??[])}");foreach(var line in navLog.TakeLast(6)) Console.WriteLine(line);
            break;
        }
    }
}
tape.End(new TapeEnd { Stop = $"未完賽：港 {Here()}，尚未拿證", Ops = driver.Ops,
    Days = bot.World.WorldTick / 48, RuleSig = VideoTape.RuleSig(session), FlowSig = VideoTape.FlowSig(session) });
Console.WriteLine($"事件 {string.Join(",",session.PlayedEvents)}");
Console.WriteLine($"未完賽：港 {Here()} trim={trims} tick={bot.World.WorldTick} ops={driver.Ops} gold={bot.World.Forces[bot.World.PlayerForceId].TreasuryGold}");
