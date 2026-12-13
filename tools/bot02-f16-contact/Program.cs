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
var pre=TapeFile.Load("start.jsonl");
var replay=new TrialDriver(session,new SessionExecutor(session),false);
foreach(var op in pre.Ops){var r=replay.Replay(op,false); if(r.K!=op.K||r.Ok!=op.Ok)throw new Exception("prefix divergence");}
if(VideoTape.RuleSig(session)!="7d0523b811f3e8af"||VideoTape.FlowSig(session)!=pre.End!.FlowSig)throw new Exception("prefix signature");
var bot = BotSession.Attach(session, data, "bot02-huamei-a");
var policy = new TrialPolicy(bot, hero, new List<string>());
var driver = new TrialDriver(session, new SessionExecutor(session), true);
using var tape = new TapeWriter(args[1], new TapeHead {
    Source = "bot02 A：未完賽", Hero = hero, Seed = seed, BotSeed = seed, Commit = commit,
    DataFingerprint = fingerprint, StartRuleSig = pre.Head.StartRuleSig, StartFlowSig = pre.Head.StartFlowSig
});
foreach(var op in pre.Ops)tape.Write(op);
var cfg = "75-34-35-33-72-32-31-11_12_24_3_1_6_5_1_1_0_0_0_50_12_3_0_6_5_99_1_12_3_4_3_0_3_0_3".Split('_');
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
    if(k==TrialOpKind.SeaStep&&bot.World.WorldTick>=2111||driver.Ops>=1200) throw new Exception("deadline"); var step = new TrialOp(k, a, yes, $"西行對照：{mode}", doing, "西行測試", k == TrialOpKind.SeaStep);
    var r = driver.Execute(step);
    if (r.Ok == false) throw new InvalidOperationException($"{doing}: {r.Reason}");
    r.Day = bot.World.WorldTick / 48;
    r.N+=1870; tape.Write(r);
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
uint lastCheck=0;
bool warCheck(){
Act(new OpenRouteMap(),"看航線圖");drain();
if(session.Screen.RouteMap?.Frame?.ForceBarIds.Contains(16)!=true)throw new Exception("no visible F16 slot");
Act(new SelectRouteMapForce(16),"點庫恩商會");drain();
var shown=session.Screen.RouteMap?.Frame?.ForceInfo??throw new Exception("no F16 detail");
Console.WriteLine($"DIP {bot.World.WorldTick} {nav.FleetPos()} {shown.ForceName} {shown.RelationText} power={shown.AreaInfluence} days={nav.SailableDays()} gold={bot.Gold}");
Act(new CloseRouteMapForceInfo(),"離開資料");Act(new CloseRouteMap(),"收圖");drain();
lastCheck=bot.World.WorldTick;
return shown.RelationText=="交戰中";
}
void Sail(int target, int retries = 0)
{
    int steer(int i,int def)=>(target is 35 or 33 or 72 or 29 or 73 or 32 or 31 or 30 or 11)?param(i+11,param(i,def)):param(i,def);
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
                if (retries >= 0) throw new InvalidOperationException($"已補給改靠兩次，未到 {target}");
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
        if (p.Kind == PendingKind.Action && p.Screen == ScreenId.OceanSceneView)
        {
            if(target==84&&bot.World.WorldTick!=lastCheck&&(bot.World.WorldTick%48==0||bot.World.WorldTick==2111)&&warCheck())throw new Exception("war confirmed");
if(nav.SailableDays()<=10) throw new Exception("reserve");if (!departed)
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

void Show(string tag){
var p=session.Pending;var t=session.Screen.TownInfo;
Console.WriteLine($"{tag} {bot.World.WorldTick} {bot.Gold} T{Here()} {p.Screen} {p.Text} ships:{string.Join("/",bot.PlayerShips.Select(x=>x.SailorCount))} C{t?.EconomyDev} W{t?.MilitaryDev} {string.Join("/",t?.TopForces.Select(x=>$"{x.ForceName}:{x.SharePercent}:{x.Color}")??[])} {string.Join("/",p.MenuOptions?.Where(x=>x.Enabled).Select(x=>$"{x.Index}:{x.Text}")??[])}");}
void drain(){while(Resolve()){}}
void deck(int from,int to){
Act(new OpenDeck(),"人事配置");drain();
Act(new DeckOp(DeckOpKind.Slot,from),"選華梅");Act(new DeckOp(DeckOpKind.Slot,to),"調任");Act(new DeckOp(DeckOpKind.Leave),"離開");drain();
if(bot.World.FlagshipCabinPersonIds[to]!=3)throw new Exception("deck");}
try{
Show("start");if(bot.Gold!=125836||bot.World.WorldTick!=1425)throw new Exception("wrong start");
Pick(3,"離開碼頭");drain();Show("T47");
var st=new LiveEventState(session);Console.WriteLine($"#142={st.ItemHeld(142)} E141={session.PlayedEvents.Contains(141)} #14Force={bot.World.GetPerson(14).ForceId} days={nav.SailableDays()} deck14/15={bot.World.FlagshipCabinPersonIds[14]}/{bot.World.FlagshipCabinPersonIds[15]}");
if(nav.SailableDays()<=12||bot.PlayerShips.Count()!=2||bot.PlayerShips.Any(z=>z.SailorCount!=57)||bot.World.FlagshipCabinPersonIds[14]!=3)throw new Exception("unexpected initial state");
deck(14,15);Act(new EnterFacility(5),"查公會");drain();Show("guild");
bool Has(int i)=>session.Pending.MenuOptions?.Any(x=>x.Enabled&&x.Index==i)==true;
if(session.Pending.Screen==ScreenId.GuildMenu&&Has(2)){
Pick(2,"文書");drain();Show("letter");
if(session.Pending.Screen==ScreenId.LetterMenu&&Has(4)){
Pick(4,"查宣戰對象");drain();Show("targets");
if(session.Pending.Screen==ScreenId.SelectForceView&&session.Pending.Panel is SelectListPanel panel){
int idx=Array.IndexOf(panel.Ids.ToArray(),16);
if(idx<0)Act(new ChooseMenuItem(-1),"取消");
else{Pick(idx,"公開顯名的庫恩");drain();Show("confirm");if(session.Pending.Kind!=PendingKind.YesNo)throw new Exception("unexpected confirmation"); Execute(TrialOpKind.YesNo,null,"宣戰一封",true);}
drain();}}
if(session.Pending.Screen==ScreenId.LetterMenu){Pick(6,"取消");drain();}}
if(session.Pending.Screen!=ScreenId.GuildMenu)throw new Exception("unexpected guild");
Pick(5,"離開");drain();deck(15,14);Show("ready");
Sail(51);Show("T51");Sail(50);Show("T50");
Act(new EnterFacility(5),"看貨架");drain();Show("guild50");if(session.Pending.Screen==ScreenId.GuildMenu&&Has(0)){Pick(0,"看商品");drain();Console.WriteLine($"#168={session.Pending.ItemIds?.Contains(168)}");}
if(VideoTape.RuleSig(session)!="e2a5418997b530df"||VideoTape.FlowSig(session)!=TapeFile.Load("contact.jsonl").End!.FlowSig)throw new Exception("contact drift");
if(session.Pending.ItemIds?.Contains(168)!=true||st.ItemHeld(168))throw new Exception("map missing/owned");
Act(new SelectItemSlot(168),"詢價#168");drain();if(session.Pending.Screen==ScreenId.ItemInfoView&&session.Pending.InfoItemId==168){Act(new ConfirmItemInfo(),"確認地圖");drain();}Show("map");
var priceText=(session.Pending.Text??session.Screen.YesNo?.Text??"").Normalize(System.Text.NormalizationForm.FormKC);
if(session.Pending.MsgId!=1260||!int.TryParse(new string(priceText.Where(char.IsAsciiDigit).ToArray()),out var cost))throw new Exception("unread quote");
Execute(TrialOpKind.YesNo,null,"只買六千金以內#168",cost<=6000);drain();
if(session.Pending.Kind==PendingKind.Item){Act(new CancelItemSelect(),"退");drain();}
if(session.Pending.Screen!=ScreenId.GuildMenu)throw new Exception("guild");
Pick(5,"離開");drain();Show("owned="+st.ItemHeld(168));
var t50=session.Screen.TownInfo!;
Console.WriteLine("public "+string.Join("/",t50.TopForces.Select(f=>$"{f.ForceId}:{f.ForceName}:{f.Color}:{f.SharePercent}")));
if(t50.TopForces.Any(f=>f.IsPlayerForce&&f.SharePercent>0))throw new Exception("unexpected shares");
Act(new EnterFacility(t50.FacilityOpen[6]?6:7),"只問價");drain();Show("palace");
foreach(int k in new[]{0,1}){
if(session.Pending.Screen!=ScreenId.PalaceMenu||!Has(k))throw new Exception("quote absent");
Pick(k,"詢價");drain();var q=session.Pending;
Console.WriteLine($"QUOTE {k} {q.Kind} {q.Step} {q.MaxAmount}");
if(q.Kind==PendingKind.Amount){Act(new CommercialInvest(0),"取消，不買");drain();}
}
Pick(7,"離開");drain();Show("done");
if(VideoTape.RuleSig(session)!="b09905401a698fa6"||VideoTape.FlowSig(session)!=TapeFile.Load("quote.jsonl").End!.FlowSig)throw new Exception("quote drift");
if(!warCheck()){Sail(84);Show("T84");warCheck();}
}catch(Exception ex){Console.WriteLine("STOP "+ex.Message);Show("end");}
tape.End(new TapeEnd { Stop = $"未完賽：港 {Here()}，尚未拿證", Ops = 1870+driver.Ops,
    Days = bot.World.WorldTick / 48, RuleSig = VideoTape.RuleSig(session), FlowSig = VideoTape.FlowSig(session) });
Console.WriteLine($"事件 {string.Join(",",session.PlayedEvents)}");
Console.WriteLine($"未完賽：港 {Here()} trim={trims} tick={bot.World.WorldTick} ops={driver.Ops} gold={bot.World.Forces[bot.World.PlayerForceId].TreasuryGold}");
