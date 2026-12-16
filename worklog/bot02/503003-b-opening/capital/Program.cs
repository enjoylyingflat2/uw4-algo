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
string stop="杭州資本門未過";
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
        var old=TapeFile.Load(args[3]);
        Check(old.Head.Seed==seed && old.Head.Hero==3 && old.Head.Commit==pin && old.Head.BotSeed==seed &&
              old.Head.DataFingerprint==head.DataFingerprint && old.Head.StartRuleSig==head.StartRuleSig && old.Head.StartFlowSig==head.StartFlowSig
              && old.Head.Source==head.Source && old.End is not null,"not our immutable B title prefix");
        foreach(var src in old.Ops)
        {
            var got=driver.Replay(src,src.RuleSig is not null ? true : null);
            var cmp=TrialDriver.Compare(src,got);
            Check(cmp.Detail is null && got.Tick==src.Tick && got.Gold==src.Gold && src.N==got.N,$"replay diff at {src.N}: {cmp.Detail}");
            tw.Write(src);
            if(src.Doing=="確認公會回購 #94") CashLoops++;
        }
        Check(old.End!.Ops==driver.Ops && old.End.RuleSig==driver.SignNow() && old.End.FlowSig==VideoTape.FlowSig(s),"prefix end mismatch");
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
