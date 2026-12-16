using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Data;

var game = Path.GetFullPath(args[0]);
var outTape = Path.GetFullPath(args[1]);
int cashCycles = int.Parse(args[2]);
const uint seed = 503003;
const string pin = "e63c7e7437531c3182a439eb2e4a905b3454ca9c";
var g = new System.Diagnostics.ProcessStartInfo("git") { RedirectStandardOutput = true };
foreach (var arg in new[] {"-C", game, "rev-parse", "HEAD"}) g.ArgumentList.Add(arg);
using var git = System.Diagnostics.Process.Start(g)!;
var commit = git.StandardOutput.ReadToEnd().Trim();
git.WaitForExit();
Check(git.ExitCode==0 && commit==pin,"wrong Core");
var data=BotSession.GameData.Load(game);
var s=HeadlessVideo.StartAtTitle(data,seed);
World W()=>s.World;
var driver=new TrialDriver(s,new SessionExecutor(s),signEveryStep:false);
var head=new TapeHead {Source="Bot02 李華梅 B・杭州資本實驗・未完賽",Hero=3,Seed=seed,BotSeed=seed,Commit=commit,DataFingerprint=VideoTape.DataFingerprint(data.Root,3),
 StartRuleSig=VideoTape.RuleSig(s),StartFlowSig=VideoTape.FlowSig(s),Created=""};
Check(head.DataFingerprint=="8f495a4803c97ec0fa1136b9","wrong data");
Console.WriteLine($"PIN {commit} DATA {head.DataFingerprint} START {head.StartRuleSig} {head.StartFlowSig}");
using var tw=new TapeWriter(outTape,head);
TapeRecord? pending=null;
int diceOps=0;
string phase="杭州開局",goal="由標題開始指定種子 503003 的李華梅 B 局";
string stop="此段待完成；未完賽";
uint Gold()=>W().PlayerForceId < W().Forces.Length ? W().Forces[W().PlayerForceId].TreasuryGold : 0;
bool Street()=>s.Pending.Kind==PendingKind.Action && s.Pending.Screen==ScreenId.TownSceneView && s.Screen.Dialogs.Count==0;
void Put(TrialOp op)
{
    if(pending is not null) tw.Write(pending);
    pending=driver.Execute(op);
    pending.Day=pending.Tick/48;
    if(phase=="推骰") diceOps++;
    if(phase!="推骰") pending.RuleSig=driver.SignNow();
    Check(pending.Ok!=false,$"n{pending.N} {pending.Act} rejected: {pending.Reason}");
}
void Act(PlayerAction a,string doing)=>Put(new TrialOp(TrialOpKind.Submit,a,false,goal,doing,phase));
void Yes(string doing)=>Put(new TrialOp(TrialOpKind.YesNo,null,true,goal,doing,phase));
void Dialogs()
{
    for(int i=0;i<220 && (s.Pending.Kind==PendingKind.EventDialog || s.Screen.Dialogs.Count>0);i++)
      if(s.Pending.Kind==PendingKind.EventDialog) Act(new AdvanceDialog(),"閱讀並關閉劇情對話");
      else Put(new TrialOp(TrialOpKind.Dismiss,null,false,goal,"關閉一般對話覆層",phase));
    Check(s.Pending.Kind!=PendingKind.EventDialog && s.Screen.Dialogs.Count==0,"dialogs still open");
}
void Expect(ScreenId id, PendingKind kind)
    =>Check(s.Pending.Screen==id && s.Pending.Kind==kind,$"expected {id}/{kind}, got {s.Pending.Screen}/{s.Pending.Kind}, n{driver.Ops}");
void Snap(string label)=>Console.WriteLine($"{label} n{driver.Ops} t{W().WorldTick} gold{Gold()} rng{W().RngState} rs{driver.SignNow()} fs{VideoTape.FlowSig(s)}");
int CashLoops=0;
try
{
    if(args.Length>3)
    {
        bool batchCheck=args.Length>6 && args[6]=="batch-check";
        if(batchCheck)
        {
             using var raw=File.OpenRead(args[3]);
             string sum=Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(raw));
             Check(sum=="8604e517c3706640515b19e532599f1d04ef95106564b3bd4f2a5b81bb1e4eec",
                   "batch check permitted only for byte-identical known B training prefix");
        }
        int rulesChecked=0;
        var old=TapeFile.Load(args[3]);
        Check(old.Head.Seed==seed && old.Head.Hero==3 && old.Head.Commit==pin && old.Head.BotSeed==seed &&
              old.Head.DataFingerprint==head.DataFingerprint && old.Head.StartRuleSig==head.StartRuleSig && old.Head.StartFlowSig==head.StartFlowSig
              && old.Head.Source==head.Source && old.End is not null,"not our immutable B title prefix");
        foreach(var src in old.Ops)
        {
            bool sign=src.RuleSig is not null && (!batchCheck || src.Phase!="外海練人" ||
               (src.FlowSig?.Contains("pAction/OceanSceneView|tOceanSceneView/OceanSceneView|dq0|aw0|")??false));
            if(sign) rulesChecked++;
            var got=driver.Replay(src,sign ? true : null);
            var cmp=TrialDriver.Compare(src,got);
            Check(cmp.Detail is null && got.Tick==src.Tick && got.Gold==src.Gold && src.N==got.N,$"replay diff at {src.N}: {cmp.Detail}");
            tw.Write(src);
            if(src.Doing=="確認公會回購 #94") CashLoops++;
        }
        Check(old.End!.Ops==driver.Ops && old.End.RuleSig==driver.SignNow() && old.End.FlowSig==VideoTape.FlowSig(s),"prefix end mismatch");
        if(batchCheck)Console.WriteLine($"BATCH_CHECK all input/result/tick/gold/flow and every training-as-a-batch end rule; rules={rulesChecked}; official pending");
        Snap($"SAME_PREFIX cycles{CashLoops}");
    }
    else
    {
        Expect(ScreenId.TitleView,PendingKind.Menu);
        Act(new ChooseMenuItem(1),"標題選新遊戲");
        Expect(ScreenId.ScenarioSelectView,PendingKind.Menu);
        Act(new ChooseMenuItem(3),"選李華梅");
        Expect(ScreenId.PlayerStatusView,PendingKind.Menu);
        Act(new ChooseMenuItem(0),"確認開局");
        Dialogs();
        Check(Street() && s.Screen.TownInfo?.TownId==54 && Gold()==40000 && W().WorldTick==0,"wrong Hangzhou start");
        Snap("HANGZHOU");
    }
    if(args.Length>=6 && args[5]=="finish") { FinishHomeAndFit(long.Parse(args[4])); }
    else if(args.Length>=6 && args[5]=="outfit") { Fit29(long.Parse(args[4])); stop="29型及五人整備；未完賽"; }
    else if(args.Length>=6 && args[5]=="short") { int outTicks=ShortAutoLeg(54,55,160); int backTicks=ShortAutoLeg(55,54,160); Console.WriteLine($"SHORT_TOTAL out={outTicks} back={backTicks} ticks={outTicks+backTicks} verdict={(outTicks+backTicks<=170?"pass":outTicks+backTicks<=220?"review":"fail")}"); stop="雙向正常自航測試；未完賽"; }
    else if(args.Length>=5) AdvanceDrill(int.Parse(args[4]), args.Length>=6 ? args[5] : "initial");
    else {
    Check(s.Screen.TownInfo?.TownId==54 && (Street()||s.Pending.Screen==ScreenId.PlazaMenu),"not Hangzhou street/plaza");
    for(int awardCount=0;CashLoops<cashCycles && Gold()<500000 && awardCount<cashCycles+8;awardCount++)
    {
        phase="杭州資本";goal="從杭州廣場抽到真寄放物，公會出售 #94，核對同城零刻循環";
        if(Street()) Act(new EnterFacility(0),"進杭州廣場");
        Dialogs();
        Expect(ScreenId.PlazaMenu,PendingKind.Menu);
        var trend=W().Towns[54].TrendSlots.Where(x=>x.CommodityId<105).Select(x=>W().Commodities[x.CommodityId].CategoryId).ToHashSet();
        var shop=s.Screen.Plaza!.Shops.FirstOrDefault(x=>x.CommodityId>=105 || !trend.Contains(W().Commodities[x.CommodityId].CategoryId));
        Check(shop is not null,"沒有可抽獎的非同流行類店");
        int[] pool=Enumerable.Range(0,Math.Min(208,W().Items.Length)).Where(i=>(W().Items[i].Flags&0x14)==0 && W().Items[i].HomeTownId==54).ToArray();
        Check(pool.Length>0 && pool.Contains(94),"無 #94 於寄放抽取池");
        var model=Predict(W().RngState,pool);
        var oldTick=W().WorldTick; var oldCash=Gold(); var n0=driver.Ops; int dice0=diceOps;
        Console.WriteLine($"PLAN n{n0} t{oldTick} g{oldCash} shop{shop!.Index} #{shop.CommodityId} pool={string.Join(",",pool)} rng0={W().RngState} clicks={model.clicks} expected_item={model.item} expected_rng_end={model.end}");
        phase="推骰";
        for(int j=1;j<=model.clicks;j++)
        {
            if(j==model.clicks)phase="杭州資本";
            var next=Next(W().RngState); bool hit=Roll(next,10000)==0;
            Check(hit==(j==model.clicks),"prediction not matching the live start value");
            uint expected=hit?Next(Next(next)):Next(next);
            Act(new ChooseMenuItem(shop.Index),hit?$"第 {j} 次點零售店，預測抽中 #{model.item}":$"點杭州非同流行商品店主 {j}/{model.clicks}");
            if(j==model.clicks-1)
            {
                Dialogs();
                pending!.RuleSig=driver.SignNow();
                pending.Doing+="；核對推骰末筆";
            }
            else Dialogs();
            Expect(ScreenId.PlazaMenu,PendingKind.Menu);
            Check(W().WorldTick==oldTick && Gold()==oldCash && W().RngState==expected,$"店主輪次 {j} 實骰／刻／金不合");
        }
        Check(W().RngState==model.end && (W().Items[model.item].Flags&4)!=0 && W().Items[model.item].HomeTownId!=54,"raw prediction mismatch");
        Snap($"PRIZE item{model.item} clicks{model.clicks} diceops{diceOps-dice0}");
        Act(new LeaveFacility(),"離開杭州廣場");
        Dialogs();Check(Street(),"plaza not exited");
        if(model.item!=94){Snap("KEEP "+model.item);continue;}
        Act(new EnterFacility(5),"進同港公會");
        Dialogs();Expect(ScreenId.GuildMenu,PendingKind.Menu);
        Act(new SelectGuildMenu(1),"選賣出寶物");
        Dialogs();
        Check(s.Pending.Kind==PendingKind.Item && s.Screen.ItemSelect!.Items.Any(i=>i.ItemId==94),"公會未顯示 #94");
        Act(new SelectItemSlot(94),"選 #94");
        Dialogs();Check(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==1274,"非 1274 賣價確認");
        Yes("確認公會回購 #94");
        Dialogs();
        Check(W().Items[94].HomeTownId==54 && (W().Items[94].Flags&0x14)==0 && Gold()>oldCash && W().WorldTick==oldTick,"回購／寄放不合");
        if(s.Pending.Kind==PendingKind.Item){Act(new CancelItemSelect(),"退出後續選物，不賣其他事件物");Dialogs();}
        Expect(ScreenId.GuildMenu,PendingKind.Menu);
        Act(new LeaveFacility(),"離開公會回街");
        Dialogs();Check(Street(),"guild not exited");
        CashLoops++;
        Snap($"CYCLE {CashLoops} gain={Gold()-oldCash} click={model.clicks} spent_ticks={W().WorldTick-oldTick} item94={W().Items[94].Flags}:{W().Items[94].HomeTownId}");
    }
    Check(CashLoops==cashCycles || Gold()>=500000,"cycle count under target");
    Check(W().WorldTick<=96,"capital beyond D2");
    stop=Gold()>=500000?"杭州資本硬門達成；未完賽":"杭州兩輪結構驗證；未完賽";
    }
}
catch(Exception e){Console.Error.WriteLine(e); Environment.ExitCode=2;}
finally
{
    if(pending is not null)
    {
        pending.RuleSig=driver.SignNow();
        tw.Write(pending);
    }
    Snap($"STOP {stop}");
    tw.End(new TapeEnd {Stop=stop,Ops=driver.Ops,Days=W().WorldTick/48,RuleSig=driver.SignNow(),FlowSig=VideoTape.FlowSig(s)});
}
static uint Next(uint s)=>unchecked(s*214013u+2531011u);
static int Roll(uint r,int mod)=>(int)((r>>16)&32767u)%mod;
static (int clicks,int item,uint end) Predict(uint r,int[] pool)
{
    for(int i=1;i<=150000;i++)
    {
        r=Next(r);
        if(Roll(r,10000)==0)
        {
            r=Next(r);
            return (i,pool[Roll(r,pool.Length)],Next(r));
        }
        r=Next(r);
    }
    throw new Exception("no matching draw within 150000 real shop clicks");
}
static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}


Fleet FleetNow()=>W().Fleets[W().PlayerFleetId];
string Crew()=>string.Join(",",FleetNow().MobileShipIds.Where(i=>i<W().MobileShips.Length && W().MobileShips[i].ShipSlot!=Uw4Constants.NO_SHIP).Select(i=>$"{i}:{W().MobileShips[i].SailorCount}:{W().MobileShips[i].Durability}"));
bool InOcean()=>s.Pending.Kind==PendingKind.Action && s.Pending.Screen==ScreenId.OceanSceneView && s.Screen.Dialogs.Count==0;
bool NearLand()
{
    var f=FleetNow(); var c=data.Texts.SeaChart; int x=f.PosX/c.CellPixels,y=f.PosY/c.CellPixels;
    return new (int x,int y)[]{(0,0),(0,1),(0,-1),(-1,0),(1,0)}.Any(a=>Uw4.Core.Rules.SeaSearchRules.IsLandTile(c.TileValue(x+a.x,y+a.y)));
}
void Roster(string label)
{
    var f=FleetNow(); var o=s.Screen.Ocean;
    Snap($"{label} xy={f.PosX}:{f.PosY} land={NearLand()} crew={Crew()} fat={f.Fatigue} water={o?.Water}/food={o?.Food} anchor={o?.Anchored}");
    foreach(int i in Enumerable.Range(0,235))
    {
       var p=W().GetPerson(i);
       if(p.ForceId!=W().PlayerForceId)continue;
       Console.WriteLine($"{label} PERSON P{i} stat={string.Join(",",p.Stats)} sea={p.SeaExp} trade={p.TradeExp} state={p.State}");
    }
}
void AdvanceDrill(int reps, string mode)
{
    phase="近杭州實航";goal="一次正常手航到外海五格全水點，在同一海點零刻訓練";
    if(mode=="initial")
    {
        Check(Street() && s.Screen.TownInfo?.TownId==54 && Gold()>=500000,"drill must depart original qualified capital end");
        Act(new EnterFacility(3),"進杭州碼頭");
        Dialogs();
        if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54){Yes("正常補給");Dialogs();}
        Expect(ScreenId.PierMenu,PendingKind.Menu);
        Act(new SelectPierMenu(0),"碼頭選出港"); Dialogs();
        Expect(ScreenId.DepartMenu,PendingKind.Menu);
        Act(new SelectDepartMenu(0),"選手動出海"); Dialogs();
        Check(InOcean(),"未進一般航行");
        Snap($"DEPART xy={FleetNow().PosX}:{FleetNow().PosY} crew={Crew()}");
        Act(new ToggleHalfSail(true),"近岸半帆控速");
        Dialogs(); Check(InOcean(),"未在一般海面");
        const int targetX=33528,targetY=6616;
        for(int j=0;j<32 && NearLand();j++)
        {
            var f=FleetNow();
            int h=((int)Math.Round(Math.Atan2(targetX-f.PosX,f.PosY-targetY)*128/Math.PI)+256)%256;
            bool cam=s.Screen.Ocean is { } a && a.Anchored;
            Check(!cam,"unexpected dropped anchor");
            var t=W().WorldTick;
            Act(new SailStep(1,h),"半帆正常手航離開陸地五格");
            Dialogs();
            Check(InOcean(),"航行出現非普通海面");
            Check(W().WorldTick>t,"航行未過刻");
            if(j%4==0) Console.WriteLine($"WATER t{W().WorldTick} xy={f.PosX}:{f.PosY} h={h} land={NearLand()}");
        }
        Check(!NearLand(),"32 刻未達外海安全點");
        Act(new ToggleAnchor(),"外海下錨，訓練前固定位置");
        Dialogs();
    }

    if(mode=="ui") FormalCoast();
    if(mode=="sail")
    {
        Check(InOcean() && NearLand(),"not genuine former half-sail point");
        var b=BotSession.Attach(s,data,"B 海圖風帆預算");
        var nav=new Uw4.Bot.Nav.SeaNavigator(b,b.Queries,new List<string>());
        Console.WriteLine($"REAL WIND t{W().WorldTick} wind={s.Screen.Ocean!.WindAngle}/{s.Screen.Ocean!.WindSpeed} heading={s.Screen.Ocean!.Heading} sail={s.Screen.Ocean!.SailAngle}");
        Act(new ToggleHalfSail(false),"恢復全帆，由實風調帆");
        Dialogs();
        const int tx=33528,ty=6616;
        var f0=FleetNow(); int sailX0=f0.PosX, sailY0=f0.PosY;
        for(int j=0;j<64 && NearLand();j++)
        {
            var f=FleetNow();
            var o=s.Screen.Ocean!;
            int h=((int)Math.Round(Math.Atan2(tx-f.PosX,f.PosY-ty)*128/Math.PI)+256)%256;
            int best=nav.BestSailAngle(h,f.PosX,f.PosY);
            int delta=((best-o.SailAngle+128)&255)-128;
            if (Math.Abs(delta)>=4)
                Act(new AdjustSailAngle(delta>0?4:-4,1,h),"依可見風向全帆調一格並真進一刻");
            else Act(new SailStep(1,h),"按正常手航全帆進一刻");
            Dialogs(); Check(InOcean(),"航行出現非普通海面");
            if(j%8==0)Console.WriteLine($"SAIL t{W().WorldTick} xy={f.PosX}:{f.PosY} h{h} sa={s.Screen.Ocean!.SailAngle} best={best} land={NearLand()}");
            if(j==23 && NearLand())Check(Math.Sqrt(Math.Pow(f.PosX-sailX0,2)+Math.Pow(f.PosY-sailY0,2))>=16,"24 刻淨進 <16，先停");
        }
        Check(!NearLand(),"全帆 +64 刻仍未到外海");
        Act(new ToggleAnchor(true),"外海下錨，訓練前固定位置"); Dialogs();
    }
    Check(InOcean() && s.Screen.Ocean!.Anchored && !NearLand(),"not anchored open water");
    Roster("TRAIN PRE");
    var oldTick=W().WorldTick;
    var oldGold=Gold();
    var c0=Crew();
    var x0=FleetNow().PosX;var y0=FleetNow().PosY;
    Check(mode!="ui" || W().WorldTick<36,"預留給真回港的 D0 時間不足");
    int did=0;
    phase="外海練人";goal="普通探索版，量海員經驗成長、疲勞，保持船員與世界刻";
    for(int i=1;i<=reps;i++)
    {
        Act(new OpenExplore(),$"開海上探索第 {i}/{reps} 次");
        Dialogs(); Check(s.Pending.Kind==PendingKind.YesNo,"未出普通搜索問句");
        Yes($"答是，正常探索第 {i}/{reps} 次");
        Dialogs();
        Check(InOcean() && W().WorldTick==oldTick && c0==Crew() && Gold()==oldGold
            && FleetNow().PosX==x0 && FleetNow().PosY==y0,"探索意外改刻、船員、耐久、金或位置");
        did=i;
        if(i is 1 or 5 or 20 or 50 or 250 or 500 or 1000 or 2500 or 5000 or 7500 or 10000 or 15000 or 20000 or 25000 or 30000 || i==reps)
            Roster($"TRAIN {i}");
        if(i==10000 || i==15000 || i==20000) { int sum=Assess(); if(sum>=1350) break; }
    }
    if(mode=="ui" || mode=="home") ReturnHangzhou();
    stop=$"外海安全探索 {did} 次；未完賽";
}


void StrictSeaTick(int x,int y,Uw4.Bot.Nav.SeaNavigator nav,string reason)
{
    var f=FleetNow();var view=s.Screen.Ocean!;
    int dx=x-f.PosX,dy=y-f.PosY;
    int bm=((int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)+256)%256;
    double len=Math.Max(1,Math.Sqrt((double)dx*dx+(double)dy*dy));
    int px=(int)Math.Round(32*dx/len),py=(int)Math.Round(32*dy/len);
    if(px==0 && py==0)throw new Exception("zero steering vector");
    if(view.Rudder!=bm)Act(new SteerWheel(px,py),"點操舵輪朝當前水線下一點");
    var real=s.Screen.Ocean!.Rudder??bm;
    int target=nav.BestSailAngle(real,f.PosX,f.PosY);
    int delta=((target-view.SailAngle+128)&255)-128;
    PlayerAction walk=Math.Abs(delta)<4?new SailStep(1):new AdjustSailAngle(delta>0?4:-4,1);
    Put(new TrialOp(TrialOpKind.SeaStep,walk,false,goal,reason,phase));
    Dialogs();
}
void FormalCoast()
{
    Check(Street() && s.Screen.TownInfo?.TownId==54 && Gold()==520000 && W().WorldTick==0,"not D0 qualified cash checkpoint");
    Act(new EnterFacility(3),"進杭州碼頭");
    Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54){Yes("正常補滿糧水");Dialogs();}
    Expect(ScreenId.PierMenu,PendingKind.Menu);
    Act(new SelectPierMenu(0),"碼頭選出港");Dialogs();
    Expect(ScreenId.DepartMenu,PendingKind.Menu);
    Act(new SelectDepartMenu(0),"選手動出海");Dialogs();
    Check(InOcean() && !s.Screen.Ocean!.Anchored,"manual departure gate");
    var b=BotSession.Attach(s,data,"Bot02 B 舵輪與帆預算");
    var nav=new Uw4.Bot.Nav.SeaNavigator(b,b.Queries,new List<string>());
    if(s.Screen.Ocean!.HalfSail) Act(new ToggleHalfSail(false),"保持全帆");
    for(int j=0;j<60 && NearLand();j++)
    {
        StrictSeaTick(33528,6616,nav,"可見風向調帆並獨立正常推進一刻");
        Check(InOcean(),"未到訓點而改頁");
    }
    Check(InOcean() && !NearLand(),"舵輪手航未達五格外海");
    Act(new ToggleAnchor(true),"外海下錨");Dialogs();
}
void ReturnHangzhou()
{
    phase="外海回杭州";goal="正常起錨、回同港真靠，住宿按疲勞與整備";
    var b=BotSession.Attach(s,data,"Bot02 B 訓練回港");
    var nav=new Uw4.Bot.Nav.SeaNavigator(b,b.Queries,new List<string>());
    Act(new ToggleAnchor(false),"起錨，準備正常手航回杭州");Dialogs();
    for(int i=0;i<105 && InOcean();i++)
    {
       StrictSeaTick(33468,6628,nav,"依實風舵向杭州港口水域，一刻推進");
       if(InOcean()) CrewLegal(b);
       if(i%8==0)Console.WriteLine($"RETURN t{W().WorldTick} xy={FleetNow().PosX}:{FleetNow().PosY} wind={s.Screen.Ocean?.WindAngle} fat={FleetNow().Fatigue} crew={Crew()} screen={s.Pending.Screen} q={s.Pending.MsgId}");
       if(s.Pending.Kind==PendingKind.YesNo)
       {
           Check(s.Pending.MsgId is >=72 and <=80 && Math.Abs(FleetNow().PosX-33440)<=40 && Math.Abs(FleetNow().PosY-6640)<=40,"非預期靠港詢問");
           Yes("杭州靠港確認"); Dialogs(); break;
       }
    }
    Check(Street() && s.Screen.TownInfo?.TownId==54,"未正常返杭州");
    Roster("HOME");
    for(int j=0;j<5 && FleetNow().Fatigue>0;j++)
    {
       Act(new EnterFacility(8),"住宿恢復疲勞");Dialogs();Expect(ScreenId.InnMenu,PendingKind.Menu);
       Act(new SelectInnMenu(0),"正常住宿一晚");Dialogs();Expect(ScreenId.InnMenu,PendingKind.Menu);
       Act(new SelectInnMenu(2),"離開旅館");Dialogs();Check(Street(),"住宿後未返街");
       Roster($"INN {j+1}");
    }
    Check(FleetNow().Fatigue==0,"五晚後仍有疲勞");
    Act(new EnterFacility(3),"回杭州碼頭補糧水");Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54){Yes("正常補到滿");Dialogs();}
    Expect(ScreenId.PierMenu,PendingKind.Menu);
    Act(new SelectPierMenu(3),"補給後退出碼頭");Dialogs();Check(Street(),"未回街");
    Roster("READY");
}

int Assess()
{
    var b=BotSession.Attach(s,data,"B 訓練航技核算");
    var q=b.Queries.For(W());
    int[] people={13,14,15,24};
    int sum=0, surv=0;
    foreach(int i in people)
    {
        int nav=q.Ability.GetPersonStat(i,3,3,0);
        int total=nav+people.Where(j=>j!=i).Sum(j=>q.Ability.GetPersonStat(j,2,0,0));
        if(total>sum){sum=total;surv=i;}
    }
    var crews=new[]{3,13,14,15,24};
    var gun=crews.Select(i=>$"P{i}:{q.Ability.GetPersonStat(i,6,8,0)}");
    Console.WriteLine($"SKILLS n{driver.Ops} t{W().WorldTick} captain=P3 survey=P{surv} main={string.Join(',',people.Where(j=>j!=surv))} sum={sum} helm=empty gun={string.Join(',',gun)}");
    return sum;
}
void CrewLegal(BotSession b)
{
    var f=FleetNow(); var q=b.Queries.For(W());
    for(int slot=0;slot<f.ShipInstanceIds.Length;slot++)
    {
        byte id=f.ShipInstanceIds[slot];
        if(id==Uw4Constants.NO_SHIP)continue;
        var ship=W().Ships[id]; var m=f.MobileShipIds[slot];
        int required = q.Ships.RequiredCrew(ship);
        Check(m<W().MobileShips.Length && W().MobileShips[m].SailorCount>=required && W().MobileShips[m].Durability>0,$"actual crew/durability illegal slot{slot} m{m}, required{required}");
    }
}


void Fit29(long ceiling)
{
    Check(Street() && s.Screen.TownInfo?.TownId==54 && FleetNow().Fatigue<90,"must be safely recovered in Hangzhou first");
    phase="杭州整備"; goal="造船廠正常購一艘29型，同批改三桅與首尾帆，實保合格員額";
    var startGold=Gold(); var startTick=W().WorldTick;
    var oldIds=FleetNow().ShipInstanceIds.Where(x=>x!=Uw4Constants.NO_SHIP).ToArray();
    Act(new EnterFacility(2),"進杭州造船廠"); Dialogs();Expect(ScreenId.ShipyardMenu,PendingKind.Menu);
    Act(new SelectShipyardMenu(0),"選購船"); Dialogs();
    Expect(ScreenId.ShipyardBuyMenu,PendingKind.Menu);
    Act(new SelectShipyardBuyMenu(0),"看標準船型");Dialogs();
    var choices=s.Pending.ShipChoices ?? throw new Exception("no buy choices");
    int choice=Array.FindIndex(choices.ToArray(),c=>c.ShipTypeId==29 && c.Enabled);
    Check(choice>=0,"正常造船清單缺29");
    long cost=choices[choice].Price;
    Console.WriteLine($"BUY29 quote={cost} t{W().WorldTick} gold{Gold()}");
    Check(cost<=ceiling && Gold()>=cost+410000,"standard 29 over approved ceiling");
    Act(new SelectShipSlot(choice),"從實貨架選大型中國帆船");Dialogs();
    Check(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==257,"not normal ship buy");
    Yes("正常購買大型中國帆船");Dialogs();
    Check(s.Pending.Kind==PendingKind.Text,"ship name not prompted");
    Act(new ConfirmShipName(),"保留船型預設名字");Dialogs();
    Check(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==310,"confirm default name");
    Yes("確認正常船名");Dialogs();Expect(ScreenId.ShipyardBuyMenu,PendingKind.Menu);
    Act(new SelectShipyardBuyMenu(2),"退出購船選單");Dialogs();Expect(ScreenId.ShipyardMenu,PendingKind.Menu);
    var active=FleetNow().ShipInstanceIds.Where(x=>x!=Uw4Constants.NO_SHIP).ToArray();
    int sid=active.Single(i=>!oldIds.Contains(i));
    Check(W().Ships[sid].ShipTypeId==29 && cost==startGold-Gold(),"not actual standard #29 purchase");
    Snap($"BUY29 id{sid} tick_change={W().WorldTick-startTick} cost={cost}");
    Act(new SelectShipyardMenu(3),"正常改裝大型中國帆船");Dialogs();
    var mods=s.Pending.ShipChoices ?? throw new Exception("no remodel choices");
    int modIndex=Array.FindIndex(mods.ToArray(),c=>c.ShipId==sid && c.Enabled);
    Check(modIndex>=0,"cannot remodel new 29");
    Act(new SelectShipSlot(modIndex),"選新購入的船");Dialogs();
    var m=s.Screen.Remodel ?? throw new Exception("no remodel panel");
    int[] wanted={13,13,13};
    for(int i=0;i<3;i++)
    {
        int diff=m.Sail[i]^wanted[i];
        foreach((int bit,int code) in new[]{(2,60),(4,63),(8,66)})
            if((diff&bit)!=0) Act(new RemodelAction(code+i),"在可見改造帆鈕換到三角帆與上帆");
    }
    for(int i=0;i<4 && (s.Screen.Remodel!.Hull&1)==0;i++)Act(new RemodelAction(96),"切換船首裝備到首帆");
    for(int i=0;i<3 && (s.Screen.Remodel!.Hull&2)==0;i++)Act(new RemodelAction(97),"切換船尾裝備到尾帆");
    m=s.Screen.Remodel!;
    Console.WriteLine($"FIT29 quote={m.Cost} days={m.Days} hull={m.Hull} sails={string.Join(',',m.Sail)}");
    Check(m.Sail.SequenceEqual(wanted) && (m.Hull&3)==3 && m.Cost+cost<=ceiling && Gold()>=m.Cost+410000 && m.Days<=5,"rig preview outside approved window");
    Act(new ConfirmRemodel(),"確認畫面方案");
    Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo)
    {
        Check(s.Pending.MsgId==1467,"not ordinary remodel quote");
        Yes("接受可見報價，造船廠施工");Dialogs();
    }
    Check(W().Ships[sid].SailConfig.SequenceEqual(wanted.Select(x=>(byte)x)) && (W().Ships[sid].EquipmentFlags&3)==3,"rig was not applied");
    Check(s.Pending.Kind==PendingKind.Ship,"not back to remodel ship list");
    Act(new SelectShipSlot(-1),"退出改裝船舶列表");Dialogs();
    Expect(ScreenId.ShipyardMenu,PendingKind.Menu);
    Act(new SelectShipyardMenu(5),"退出船廠");Dialogs();Check(Street(),"not street");
    var b=BotSession.Attach(s,data,"B 新旗艦員額核");
    var q=b.Queries.For(W());
    int req=q.Ships.RequiredCrew(W().Ships[sid]);
    Act(new OpenCrewAlloc(),"正常分配水手，從兩艘舊船移給新29型");Dialogs();
    var crews=s.Screen.CrewAlloc ?? throw new Exception("missing crew screen");
    int total=crews.Rows.Sum(x=>x.Count);
    var newRow=crews.Rows.Single(x=>x.ShipId==sid);
    int want=Math.Min(total,Math.Min(newRow.Capacity,req+6));
    Check(want>=req && total==crews.Target,"need recruit more actual sailors");
    int left=total-want;
    foreach(var x in crews.Rows.Where(x=>x.ShipId!=sid))
    {
        int c=Math.Min(left,x.Count);
        if(c!=x.Count)Act(new AdjustCrewAlloc(x.Slot,c),"由舊船調員，不令總員變動");
        left-=c;
    }
    Check(left==0,"crew transfer was not internally balanced");
    Act(new AdjustCrewAlloc(newRow.Slot,want),"把已釋出的人員調到29型");
    Act(new ConfirmCrewAlloc(),"確定真員額");
    Dialogs();Check(Street() && W().Ships[sid].SailorCount==want,"new ship sailor allocation not accepted");
    Act(new EnterFacility(3),"回碼頭補並進船塢");Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54){Yes("正常付補糧款");Dialogs();}
    Expect(ScreenId.PierMenu,PendingKind.Menu);
    Act(new SelectPierMenu(1),"碼頭進船塢");Dialogs();Expect(ScreenId.PierDockMenu,PendingKind.Menu);
    Act(new SelectDockMenu(0),"選交換船舶");Dialogs();
    foreach(int id in oldIds)
    {
        var panel=s.Screen.DockShipSwap??throw new Exception("missing swap panel");
        var row=panel.FleetSlots.First(x=>x?.ShipId==id)!;
        Act(new DockShipSwapOp("fleet_to_dock",row.Slot),"將舊船寄存杭州，保留唯一29型");
    }
    Check(s.Screen.DockShipSwap!.FleetSlots.Count(x=>x is not null)==1 && s.Screen.DockShipSwap!.FleetSlots.Any(x=>x?.ShipId==sid),"wrong swap preview");
    Act(new ConfirmDockShipSwap(),"確定將29型換為唯一旗艦");Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo)
    {
        Check(s.Pending.MsgId==265,"unexpected flagship confirmation");
        Yes("正常確認變更旗艦");Dialogs();
    }
    Expect(ScreenId.PierDockMenu,PendingKind.Menu);
    Act(new SelectDockMenu(6),"退出船塢");Dialogs();Expect(ScreenId.PierMenu,PendingKind.Menu);
    Act(new SelectPierMenu(3),"退出碼頭");Dialogs();
    Check(Street() && FleetNow().ShipInstanceIds[0]==sid && FleetNow().ShipInstanceIds.Skip(1).All(x=>x==Uw4Constants.NO_SHIP) &&
          oldIds.All(i=>W().Ships[i].DockedTownId==54) && W().Ships[sid].SailorCount==want,"unexpected post-swap flagship or crew");
    var survey=FindSurvey(q);
    var surveySlot=Array.IndexOf(W().Ships[sid].RoomTypes,(byte)3);
    var captSlot=Array.IndexOf(W().Ships[sid].RoomTypes,(byte)5);
    var helmSlot=Array.IndexOf(W().Ships[sid].RoomTypes,(byte)4);
    Check(surveySlot>=3 && captSlot>=3 && helmSlot>=3 && W().Ships[sid].RoomTypes.Take(3).All(i=>i==0),"old tests wrong cabin layout");
    PlaceDeck(new[]{3,survey,13,14,15,24}.Distinct().ToArray(), new[]{(captSlot,3),(surveySlot,survey)}.Concat(
        new[]{13,14,15,24}.Where(x=>x!=survey).Select((x,i)=>(i,x))).ToArray());
    Check(W().FlagshipCabinPersonIds[helmSlot]==Uw4Constants.NO_PERSON,"want known unfilled helm");
    Roster($"OUTFIT id={sid} req={req} crew={want} days={(W().WorldTick-startTick)/48.0:F3} goldspend={startGold-Gold()}");
}
int FindSurvey(Uw4.Core.Rules.RuleBook q)
{
    int[] p={13,14,15,24};
    return p.OrderByDescending(id=>q.Ability.GetPersonStat(id,3,3,0)+p.Where(j=>j!=id).Sum(j=>q.Ability.GetPersonStat(j,2,0,0))).First();
}
void PlaceDeck(int[] ids,(int slot,int person)[] loc)
{
    Act(new OpenDeck(),"開真甲板人事配置");Dialogs();
    foreach(int p in ids)
    {
        int from=Array.IndexOf(W().FlagshipCabinPersonIds,(byte)p);
        if(from>=0)
        {
            Act(new DeckOp(DeckOpKind.Slot,from),"取下原職人選");
            Check(s.Screen.Panel is DeckPanel z && z.HeldPersonId==p,"failed to pick from cabin");
            Act(new DeckOp(DeckOpKind.Unassigned),"暫放未配置，保證不兼職");Dialogs();
        }
    }
    foreach(var (slot,person) in loc)
    {
        Check(W().FlagshipCabinPersonIds[slot]==Uw4Constants.NO_PERSON,"position not empty");
        Act(new DeckOp(DeckOpKind.Unassigned),"打開未配置人選層");Dialogs();
        Check(s.Screen.Panel is PersonSelectPanel panel && panel.People.Any(x=>x.PersonId==person),"person unavailable in normal panel");
        Act(new PanelOp(PanelOpKind.Pick,person),"按正常人物圖卡");
        Act(new DeckOp(DeckOpKind.Slot,slot),"放入實際艙位");Dialogs();
        Check(W().FlagshipCabinPersonIds[slot]==person,"person refused room");
    }
    Act(new DeckOp(DeckOpKind.Leave),"完成甲板配置，回原畫面");Dialogs();Check(Street(),"not street");
}


void FillPort(bool departWizard)
{
    Act(new EnterFacility(3),"進當前目的港碼頭");
    Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54){Yes("在真碼頭正常付補給");Dialogs();}
    Expect(ScreenId.PierMenu,PendingKind.Menu);
    if(!departWizard)
    {
        Act(new SelectPierMenu(3),"補給後離開碼頭");Dialogs();
        Check(Street(),"not street after harbor");
    }
}
int ShortAutoLeg(int source,int destination,int cap)
{
    Check(Street() && s.Screen.TownInfo?.TownId==source,"wrong origin town");
    phase="正常自動航線";goal=$"由實泊港 {source} 正常航線圖到 {destination}，核真離港至實靠所用遊戲刻";
    var beforeSupply=W().WorldTick;
    FillPort(true);
    Act(new SelectPierMenu(0),"在碼頭按出港");Dialogs();
    Expect(ScreenId.DepartMenu,PendingKind.Menu);
    Act(new SelectDepartMenu(1),"玩家出港選自動移動");Dialogs();
    Check(s.Screen.RouteMap is { } map,"正常航線圖未打開");
    if(s.Screen.RouteMap!.AreaId!=5){Act(new SwitchRouteMapArea(5),"切換東亞航線圖");Dialogs();}
    Act(new OpenRouteMapTownInfo(destination),"打開實港目的港面板");Dialogs();
    var town=s.Screen.RouteMap!.Frame?.TownPanel;
    Check(town is not null && town.Info.TownId==destination,"未顯示真目的港");
    Console.WriteLine($"ROUTE_PANEL #{destination} CanAutoMove={town!.CanAutoMove} world_t={W().WorldTick}");
    var t0=W().WorldTick;
    Check(Gold()>=410000,"cash floor before auto confirmation");
    Act(new ConfirmAutoSailMove(),"按正常港口面板的自動移動確認");Dialogs();
    Check(InOcean() && s.Screen.Ocean!.AutoSailTargetTownId==destination,"確認接受但仍在港圖／未真出航");
    Snap($"AUTO_BEGIN from{source} to{destination} before_supply_t={beforeSupply} xy={FleetNow().PosX}:{FleetNow().PosY}");
    int srcX=FleetNow().PosX,srcY=FleetNow().PosY, lastX=srcX,lastY=srcY;double distance=0;
    var b=BotSession.Attach(s,data,"B 正常自航員額安全檢");
    while(InOcean() && W().WorldTick-t0<cap)
    {
        var now=W().WorldTick;
        Put(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,goal,"正常自動移動畫面過一刻",phase));
        Dialogs();
        var f=FleetNow();
        distance+=Math.Sqrt(Math.Pow(f.PosX-lastX,2)+Math.Pow(f.PosY-lastY,2));
        lastX=f.PosX; lastY=f.PosY;
        if(InOcean())
        {
           Check(W().WorldTick>now && s.Screen.Ocean!.SailableDays>=5,"缺刻／糧不足");
           CrewLegal(b);
           Check(s.Screen.Ocean!.AutoSailTargetTownId==destination,"自動航線中止或改港");
        }
    }
    var tArr=W().WorldTick;
    var ask=s.Pending;
    Check(ask.Kind==PendingKind.YesNo && ask.MsgId is >=72 and <=80 && 
          Math.Abs(FleetNow().PosX-W().TownStatics[destination].SeaEntryX)<=15 &&
          Math.Abs(FleetNow().PosY-W().TownStatics[destination].SeaEntryY)<=15,"不是同一自航的目的港靠泊提示");
    Yes("到達真目的港，正常答靠港");Dialogs();
    Check(Street() && s.Screen.TownInfo?.TownId==destination && distance>800 && tArr>t0,"未實際航抵真街");
    Snap($"AUTO_END from{source} to{destination} start={t0} ask={tArr} arrival_t={W().WorldTick} pixels={distance:F2} ticks={W().WorldTick-t0} prep_ticks={t0-beforeSupply} xy={FleetNow().PosX}:{FleetNow().PosY}");
    return checked((int)(W().WorldTick-t0));
}

void FinishHomeAndFit(long cap)
{
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId is >=72 and <=80)
    {
        phase="訓後實回港";goal="確認當前真提示為杭州才靠港";
        var ask=s.Pending.Text??"";
        Console.WriteLine($"DOCK_ASK q={s.Pending.MsgId} text={ask} xy={FleetNow().PosX}:{FleetNow().PosY}");
        Check(s.Pending.MsgId==72 && ask.Contains("杭州"),"不在已確認的杭州靠泊提示，勿答");
        Yes("以可見杭州名稱確認真靠港");Dialogs();
        Check(Street() && s.Screen.TownInfo?.TownId==54,"normal Hangzhou berthing failed");
        Roster("HOME");
        Act(new EnterFacility(8),"進杭州旅館");Dialogs();Expect(ScreenId.InnMenu,PendingKind.Menu);
        Act(new SelectInnMenu(0),"選正常住宿一晚");Dialogs();
    }

    Check(s.Screen.TownInfo?.TownId==54 && s.Pending.Kind==PendingKind.YesNo &&
          s.Pending.MsgId==1387,"must resume genuine Hangzhou inn yes/no");
    var homeT=W().WorldTick;
    var homeG=Gold();
    phase="杭州住宿與裝船";goal="只住一晚降疲，以正常船廠與甲板整備驗收實航";
    Yes("確認一晚普通住宿");Dialogs();Expect(ScreenId.InnMenu,PendingKind.Menu);
    Act(new SelectInnMenu(2),"退旅館回杭州街");Dialogs(); Check(Street(),"inn must return street");
    Roster("ONE_NIGHT_T54");
    // A separate quote ceiling reserves a small provision budget before the first sailing confirmation.
    Fit29(Math.Min(cap-(homeG-Gold())-2000, Gold()-412000));
    var used=homeG-Gold();var elapsed=W().WorldTick-homeT;
    Check(used<=cap && Gold()>=412000 && elapsed<=288,"outfit prep exceeded ASTR06 budget or time");
    stop="杭州一晚、29型與甲板實整備；未完賽";
    Console.WriteLine($"PREP elapsed={elapsed} spent={used} cash={Gold()} fatigue={FleetNow().Fatigue}; shortest double test pending");
    Check(FleetNow().Fatigue<90,"疲勞超測試預留");
    int outward=ShortAutoLeg(54,55,160), back=ShortAutoLeg(55,54,160);
    int pair=outward+back;
    Console.WriteLine($"SHORT_TOTAL out={outward} back={back} ticks={pair} verdict={(pair<=170?"pass":pair<=220?"review":"fail")}");
    stop="杭州↔泉州雙向正常自航檢；未完賽";

}
