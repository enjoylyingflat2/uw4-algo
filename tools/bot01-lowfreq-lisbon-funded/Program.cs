using Uw4.Bot.Nav;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;

if(args.Length!=3)throw new ArgumentException("Usage: Opening <game repo> <new-full-tape> <independently verified London input tape>");
string root=args[0];
const uint seed=503004;
const string required="e63c7e7437531c3182a439eb2e4a905b3454ca9c";
using var proc=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("git", $"-C \"{root}\" rev-parse HEAD"){RedirectStandardOutput=true})!;
string commit=proc.StandardOutput.ReadToEnd().Trim();
if(commit!=required)throw new InvalidOperationException($"Wrong game version {commit}");
var data=BotSession.GameData.Load(root);
var s=HeadlessVideo.StartAtTitle(data,seed);
var bs=BotSession.Attach(s,data,"title→newgame_3");
bool diagnostic=args[1]=="diagnostic";
var driver=new TrialDriver(s,new SessionExecutor(s),signEveryStep:!diagnostic);
var head=new TapeHead{Source="bot01 李華梅 A 指定種子503004；真標題重錄；倫敦修兩船，南特合約酒，里斯本自然領E175並公開售書",Hero=3,Seed=seed,BotSeed=seed,DataFingerprint=VideoTape.DataFingerprint(data.Root,3),Commit=commit,StartRuleSig=VideoTape.RuleSig(s),StartFlowSig=VideoTape.FlowSig(s),Created=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")};

using var recording=diagnostic?null:new TapeWriter(args[1],head);
int nn=0;
bool continuing=false;bool econNow=false;bool economyTack=false;bool purchaseLeg=false;bool observedSafeManual=false; int marketTrim=0; long lastMarketTrim=-200;
string stage="杭州開局";
TapeRecord Step(TrialOp op){
 var r=driver.Execute(op);
 bs.ObserveExternal(op.Kind.ToString(),r.Ok,r.Reason);
 r.Day=bs.ElapsedDays;
 recording?.Write(r);nn++;
 if(r.Ok==false)throw new InvalidOperationException($"#{r.N} {r.Act??r.K}: {r.Reason} ({s.Pending.Screen}/{s.Pending.Kind})");
 return r;
}
void Drain(){
 for(int i=0;i<300;i++){
  if(s.Pending.Kind==PendingKind.EventDialog)Step(new TrialOp(TrialOpKind.Submit,new AdvanceDialog(),false,stage,"閱讀劇情","正常"));
  else if(s.Screen.Dialogs.Count>0)Step(new TrialOp(TrialOpKind.Dismiss,null,false,stage,"閱讀訊息","正常"));
  else return;
 }
 throw new InvalidOperationException("dialog cap");
}
void A(PlayerAction act){
 if(act is SelectAutoSailTarget or TurnSail or SailStep)throw new InvalidOperationException("not a legal A input");
 Step(new TrialOp(TrialOpKind.Submit,act,false,stage,act.GetType().Name,"正常"));Drain();
}
var wheels=(from x in Enumerable.Range(-32,65) from y in Enumerable.Range(-32,65) let z=x*x+y*y where z>0&&z<=1024 orderby z descending select (x,y,h:bs.Queries.For(bs.World).Sailing.Atan256(x,y))).DistinctBy(p=>p.h).ToArray();
Console.WriteLine("Angles "+wheels.Length);
var w=bs.World;var r=bs.Queries.For(w);var nav=new SeaNavigator(bs,bs.Queries,new List<string>());
bool returning=false,init=false,west=false;int leg=0,dest=55,manilaGate=0,exitLeg=0;bool exitTrim=false,northQuarter=false,northTrim=false,osakaBay=false,kyotoTrim=false;int osakaReturnTrim=0;bool iceActive=false; int iceTrim=0; long lastIceTrim=-200;var southTrim=new HashSet<int>();int ceylonOut=0;long straitStart=-1,cruiseStart=-1;double straitDist=0,cruiseDist=0;bool straitChecked=false;
int northLeg=0;
long northStart=-1;
double northInitial=0;
(int X,int Y)[] northLine=[(33544,7144),(33816,6920),(34136,6624),(34344,6416),(34368,6308)];
void VerifyNorthLine(int x,int y){
 var pass=PassMap.Shared(r.Sailing);
 var end=northLine[^1];
 var official=pass.FindPath(x,y,end.X,end.Y)??throw new InvalidOperationException("海圖無合法水路");
 Console.WriteLine("PassMap baseline="+string.Join("→",official));
 foreach(var (pt,idx) in northLine.Select((p,i)=>(p,i))){
  int count=(int)Math.Ceiling(PassMap.PixelDistance(x,y,pt.X,pt.Y)/8);
  int[] levels=Enumerable.Range(0,count+1).Select(i=>pass.LevelAtPixel((int)Math.Round(x+(pt.X-x)*i/(double)count),(int)Math.Round(y+(pt.Y-y)*i/(double)count))).ToArray();
  int min=levels.Min();
  if(min==0||(idx<northLine.Length-1&&min<2&&!(idx==0&&levels[0]==1&&levels.Skip(1).All(l=>l==2))))throw new InvalidOperationException($"航點段未在開水：{idx}, level{min}");
  Console.WriteLine($"Open chart leg {idx} {count+1} samples min {min}");(x,y)=pt;
 }
}
void SailInput(PlayerAction act){
 if(act is ToggleHalfSail){A(act);for(int i=0;i<15;i++){while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"全帆順著出港方向走半秒","正常",true)).K=="c"){} Drain();}return;}
 void Input(PlayerAction a,string d)=>Step(new TrialOp(TrialOpKind.Submit,a,false,stage,d,"正常"));
 while(act is TurnSail)act=nav.NextAction(); // offline recommendations only
 bool SoundPoint(){
  var f=bs.PlayerFleet;var pass=PassMap.Shared(r.Sailing);var target=w.TownStatics[55];
  double d=PassMap.PixelDistance(f.PosX,f.PosY,target.SeaEntryX,target.SeaEntryY);
  if(f.PosY<6690||d>560||nav.SailableDays()<d/(48*0.75)+5)return false;
  int n=(int)Math.Ceiling(d/6);
  for(int i=1;i<n-2;i++)if(pass.LevelAtPixel(f.PosX+(target.SeaEntryX-f.PosX)*i/n,f.PosY+(target.SeaEntryY-f.PosY)*i/n)==0)return false;
  return true;
 }
 if(purchaseLeg&&dest==55&&SoundPoint()){
  if(!observedSafeManual){Console.WriteLine($" 交易末腿公開水路成立 t{w.WorldTick} x/y{bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY}；糧{nav.SailableDays()}日");observedSafeManual=true;}
  var f=bs.PlayerFleet;
  act=new SailStep(1,Heading:r.Sailing.DirectionTo(f.PosX,f.PosY,w.TownStatics[55].SeaEntryX,w.TownStatics[55].SeaEntryY));
  if(nav.Destination?.TownId!=55)nav.SetDestination(SeaDestination.Town(w,55,"泉州"));
 }
 if(dest>=0&&nn>6170&&nav.Destination?.TownId is int rescue&&rescue!=dest){
   Console.WriteLine($"救援改港：原 {w.TownStatics[dest].Name}，策略改 {w.TownStatics[rescue].Name}；t={w.WorldTick}，餘糧={nav.SailableDays()}。未重拒或續航。");
   throw new InvalidOperationException("救援改港，這一航段立即截停");
 }
 if(act is not SailStep st || st.Heading is not int h)throw new Exception(act.ToString());
 bool trim=false;int trimDelta=4,trimTicks=15;
 if(returning) {
   int x=bs.PlayerFleet.PosX,y=bs.PlayerFleet.PosY;
   if(!init){trim=true;init=true;}
   if(leg==0&&x>=33608)leg++;
   if(leg==1&&y<=6600)leg++;
   if(leg==2&&x<=33590)leg++;
   var pt=leg switch{0=>(33657,6860),1=>(33644,6564),2=>(33540,6584),_=>(33481,6630)};
   h=r.Sailing.DirectionTo(x,y,pt.Item1,pt.Item2);
   if(leg>=2&&!west&&s.Screen.Ocean!.Heading>180&&s.Screen.Ocean!.Heading<235){trim=true;west=true;}
 }
 if(dest==55&&!returning && bs.PlayerFleet.PosY>=6670 && bs.PlayerFleet.PosY<6800 && bs.PlayerFleet.PosX>=33580)h=140;
 if(dest==49&&bs.PlayerFleet.PosY>=8315){
   int x=bs.PlayerFleet.PosX,y=bs.PlayerFleet.PosY;
   if(manilaGate==0&&y>=8385&&x>=33328)manilaGate=1;
   var pt=manilaGate==0?(33345,8398):(33416,8392);
   h=r.Sailing.DirectionTo(x,y,pt.Item1,pt.Item2);
 }
 if(dest==55&&bs.CurrentTown==49){
   int x=bs.PlayerFleet.PosX,y=bs.PlayerFleet.PosY;
   if(exitLeg==0&&x<=33288)exitLeg=1;
   if(exitLeg==1&&y<=7548)exitLeg=2;
   if(exitLeg<2){
    var pt=exitLeg==0?(33272,8392):(33260,7520);
    h=r.Sailing.DirectionTo(x,y,pt.Item1,pt.Item2);
    int current=s.Screen.Ocean!.Heading;
    if(exitLeg==1&&!exitTrim&&(current<=15||current>=241)){exitTrim=true;trim=true;}
   }
 }
 if(dest==58&&bs.CurrentTown==55){
   int x=bs.PlayerFleet.PosX,y=bs.PlayerFleet.PosY;
   var port=northLine[^1];
   double remaining=PassMap.PixelDistance(x,y,port.X,port.Y);
   if(northStart<0){VerifyNorthLine(x,y);northStart=w.WorldTick;northInitial=remaining;}
   if(!northQuarter&&w.WorldTick-northStart>=312){
     northQuarter=true;Console.WriteLine($"North first quarter budget: elapsed={w.WorldTick-northStart}; net={northInitial-remaining:F1} of {northInitial:F1}px; supplies={nav.SailableDays()}");
     if(northInitial-remaining<0.08*northInitial)throw new InvalidOperationException("北行第一個四分之一補給窗未能有效淨前進");
   }
   var p=northLine[northLeg];
   // 已越過下一航點的東向經線或靠近時，才換到下一個外海段。
   if(northLeg<northLine.Length-1&&(PassMap.PixelDistance(x,y,p.X,p.Y)<=38||x>=p.X&&y<=p.Y+32))p=northLine[++northLeg];
   h=r.Sailing.DirectionTo(x,y,p.X,p.Y);
   int current=s.Screen.Ocean!.Heading;
   if(!northTrim&&x>=33500&&current<88&&northLeg<=2) {
     if(nn<=10387){northTrim=true;trim=true;}
     else if(northLeg>=1&&Math.Abs(SeaNavigator.SignedAngle(h-current))<=12){
       northTrim=true;
       int ideal=nav.BestSailAngle(current,x,y),delta=SeaNavigator.SignedAngle(ideal-w.PlayerFleetSailAngle);
       var wind=r.Sailing.ConditionsAt(x,y);
       if(Math.Abs(delta)>=34){trim=true;trimDelta=Math.Sign(delta)*4;}
       Console.WriteLine($"回程北返：實風={wind.WindAngle}/{wind.WindSpeed}、航向={current}、現有帆={w.PlayerFleetSailAngle}、理想={ideal}；"+(trim?"按住一方向半秒":"維持原帆，不強行轉60"));
     }
   }
 }
 if(dest==59&&bs.CurrentTown==58&&nn>15000&&osakaReturnTrim<2){
   var f=bs.PlayerFleet;int current=s.Screen.Ocean!.Heading;
   var chart=PassMap.Shared(r.Sailing);
   bool phase1=osakaReturnTrim==0&&f.PosY>=6352&&f.PosY<=6500&&current is >=96 and <=124;
   bool phase2=osakaReturnTrim==1&&f.PosX>=34520&&current is >=22 and <=63;
   if((phase1||phase2)&&Math.Abs(SeaNavigator.SignedAngle(h-current))<=13&&chart.LevelAtPixel(f.PosX,f.PosY)==2){
     int ideal=nav.BestSailAngle(current,f.PosX,f.PosY),delta=SeaNavigator.SignedAngle(ideal-w.PlayerFleetSailAngle);
     if(Math.Abs(delta)>=34){osakaReturnTrim++;trim=true;trimDelta=Math.Sign(delta)*4;
       var wind=r.Sailing.ConditionsAt(f.PosX,f.PosY);
       Console.WriteLine($"大阪回程風實測／合法半秒：t={w.WorldTick}，風{wind.WindAngle}/{wind.WindSpeed}，航向{current}，帆角{w.PlayerFleetSailAngle}→目標{ideal}，按{trimDelta}");
     }
   }
 }
 if(dest==59&&bs.CurrentTown==58){
   int bx=bs.PlayerFleet.PosX,by=bs.PlayerFleet.PosY;
   if(!osakaBay&&bx>=35015&&by>=6154&&by<=6188&&(w.Towns[59].TownFlags&2)!=0) {
     osakaBay=true;
     Console.WriteLine($"OSAKA bay: port discovered, maintain east-southeast until landing question; n={nn},t={w.WorldTick},x/y={bx}/{by}");
   }
   if(osakaBay)h=72;
 }
 if(dest==80&&bs.CurrentTown==44&&nn>10387){
   int x=bs.PlayerFleet.PosX,y=bs.PlayerFleet.PosY;
   if(ceylonOut==0&&y>=9350){
    ceylonOut=1;var pass=PassMap.Shared(r.Sailing);var path=pass.FindPath(x,y,30712,9368);
    if(path==null)throw new InvalidOperationException("錫蘭出灣後無合法開水線");
    Console.WriteLine($"錫蘭南出後折東：海圖 {string.Join("→",path)}");
   }
   if(ceylonOut==1&&x>=30702)ceylonOut=2;
   var pt=ceylonOut switch{0=>(28877,9372),1=>(30712,9368),_=>(30785,9398)};
   h=r.Sailing.DirectionTo(x,y,pt.Item1,pt.Item2);
   if(straitStart<0){straitStart=w.WorldTick;straitDist=PassMap.PixelDistance(x,y,30785,9398);}
   if(!straitChecked&&w.WorldTick-straitStart>=315){
    straitChecked=true;
    double left=PassMap.PixelDistance(x,y,30785,9398);
    double bulk=(straitDist-left)/(w.WorldTick-straitStart);
    double observed=cruiseStart>=0?(cruiseDist-left)/Math.Max(1,w.WorldTick-cruiseStart):0;
    Console.WriteLine($"出口與巡航分開計：全段含出灣{bulk:F2}px/刻；巡航刻數{w.WorldTick-cruiseStart}");
    double required=(left+64)/Math.Max(1,48.0*(nav.SailableDays()-3));
    Console.WriteLine($"錫蘭回程安全窗：每刻淨走{observed:F2}px，餘程保3日所需{required:F2}px／刻，糧{nav.SailableDays()}日");
    if(cruiseStart<0||w.WorldTick-cruiseStart<60||observed<required)throw new InvalidOperationException("整段實測進度不足，不冒低糧跨海");
   }
   if(ceylonOut>0&&!southTrim.Contains(dest)&&Math.Abs(SeaNavigator.SignedAngle(h-s.Screen.Ocean!.Heading))<=12)
   {
    int best=nav.BestSailAngle(s.Screen.Ocean!.Heading,x,y),delta=SeaNavigator.SignedAngle(best-w.PlayerFleetSailAngle);
    if(Math.Abs(delta)>=34){southTrim.Add(dest);trim=true;trimDelta=Math.Sign(delta)*4;Console.WriteLine($"錫蘭外海持帆：t={w.WorldTick}，帆角={w.PlayerFleetSailAngle}，目標={best}，按{trimDelta}");}
   }
 }
 if(dest==57&&bs.CurrentTown==59&&!kyotoTrim){
   var f=bs.PlayerFleet;var current=s.Screen.Ocean!.Heading;
   if(f.PosX<=34730&&f.PosX>=34300&&current is >=184 and <=245&&Math.Abs(SeaNavigator.SignedAngle(h-current))<=16
      &&PassMap.Shared(r.Sailing).LevelAtPixel(f.PosX,f.PosY)==2){
    int best=nav.BestSailAngle(current,f.PosX,f.PosY),delta=SeaNavigator.SignedAngle(best-w.PlayerFleetSailAngle);
    if(Math.Abs(delta)>=34){
     kyotoTrim=true;trim=true;trimDelta=Math.Sign(delta)*4;
     Console.WriteLine($"Kyoto open-sea sustained trim n={nn} t={w.WorldTick} from={w.PlayerFleetSailAngle} best={best} sign={trimDelta}");
    }
   }
 }
 if(purchaseLeg&&dest==55&&observedSafeManual&&SoundPoint()){
  var f=bs.PlayerFleet;
  int heading=r.Sailing.DirectionTo(f.PosX,f.PosY,w.TownStatics[55].SeaEntryX,w.TownStatics[55].SeaEntryY);
  h=heading;
  if(marketTrim==0&&Math.Abs(SeaNavigator.SignedAngle(s.Screen.Ocean!.Heading-heading))<=12&&w.PlayerFleetSailAngle!=60){
   trim=true;trimDelta=4;marketTrim++;lastMarketTrim=w.WorldTick;
  }
 }
 if(economyTack&&dest is 54 or 55&&!(purchaseLeg&&dest==55)){
   var f=bs.PlayerFleet; var sea=r.Sailing.ConditionsAt(f.PosX,f.PosY); var pass=PassMap.Shared(r.Sailing);
   bool open=pass.LevelAtPixel(f.PosX,f.PosY)==2&&pass.LevelAtPixel(f.PosX-16,f.PosY-16)==2&&pass.LevelAtPixel(f.PosX+16,f.PosY+16)==2;
   if(dest==55&&open&&sea.WindAngle is <24 or >244&&f.PosX>=33475&&f.PosY>=6686&&f.PosY<7110){
    // Windward over open water: west-southwest, not the dead-upwind 140 heading recycled from the coastal exit.
    if(Enumerable.Range(1,8).All(i=>pass.LevelAtPixel(f.PosX-8*i,f.PosY+3*i)>0))h=180;
   }
   if(open&&marketTrim<2&&w.WorldTick-lastMarketTrim>=144&&Math.Abs(SeaNavigator.SignedAngle(s.Screen.Ocean!.Heading-h))<=10){
    var current=s.Screen.Ocean!.Heading;
    int best=nav.BestSailAngle(current,f.PosX,f.PosY),delta=SeaNavigator.SignedAngle(best-w.PlayerFleetSailAngle);
    if(Math.Abs(delta)>=32&&!(dest==55&&f.PosY<6658)){
     trim=true;trimDelta=Math.Sign(delta)*4;trimTicks=Math.Abs(delta)>=92?30:15;lastMarketTrim=w.WorldTick;marketTrim++;
     Console.WriteLine($"TRADE_TACK t={w.WorldTick} h={current}, wind={sea.WindAngle}, sail={w.PlayerFleetSailAngle}, desired={best}, hold {trimTicks}");
    }
   }
 }
 if(iceActive){
   var f=bs.PlayerFleet; int current=s.Screen.Ocean!.Heading;
   var pass=PassMap.Shared(r.Sailing);
   if(iceTrim<(dest==35?4:dest is 74 or 71?3:2)&&(!stage.Contains("科爾夫")||iceTrim==0||current<86)&&w.WorldTick-lastIceTrim>=180&&Math.Abs(SeaNavigator.SignedAngle(h-current))<=12&&((pass.LevelAtPixel(f.PosX,f.PosY)==2&&pass.LevelAtPixel(f.PosX+32,f.PosY+32)==2&&pass.LevelAtPixel(f.PosX-32,f.PosY-32)==2)
        || (dest==35&&f.PosY>11690&&current is >=95 and <=160&&pass.LevelAtPixel(f.PosX-12,f.PosY+25)>0))){

     int best=nav.BestSailAngle(current,f.PosX,f.PosY), delta=SeaNavigator.SignedAngle(best-w.PlayerFleetSailAngle);
     bool capeStable=dest!=35||((r.Sailing.ConditionsAt(f.PosX,f.PosY).WindAngle>=30)?current is >=104 and <=174&&delta<0:current is >=167 and <=204&&delta>0);
     bool atlanticStable=dest!=71||current is >=150 and <=208&&(r.Sailing.ConditionsAt(f.PosX,f.PosY).WindAngle is >=56 and <=155?delta<0:true);
     if(Math.Abs(delta)>=34&&capeStable&&atlanticStable){iceTrim++;lastIceTrim=w.WorldTick;trim=true;trimDelta=Math.Sign(delta)*4;
      if((stage.Contains("科爾夫")||dest is 75 or 74 or 35 or 71)&&Math.Abs(delta)>=90)trimTicks=30;Console.WriteLine($"ICE TRIM {w.WorldTick}: wind {f.PosX}/{f.PosY}, sail {w.PlayerFleetSailAngle} -> {best}");}
   }
 }
 if(!(dest==80&&bs.CurrentTown==44&&nn>10387)&&(dest is 54 or 56 or 81 or 47 or 80 or 44 or 42)&&(bs.CurrentTown is 57 or 54 or 56 || (dest==56&&bs.CurrentTown==55) || (nn>7672&&bs.CurrentTown is 81 or 47 or 80 or 44))&&!southTrim.Contains(dest)){
   var f=bs.PlayerFleet;var current=s.Screen.Ocean!.Heading;
   if(Math.Abs(SeaNavigator.SignedAngle(h-current))<=12&&PassMap.Shared(r.Sailing).LevelAtPixel(f.PosX,f.PosY)==2&&
      PassMap.Shared(r.Sailing).LevelAtPixel(f.PosX-32,f.PosY+32)==2&&PassMap.Shared(r.Sailing).LevelAtPixel(f.PosX+32,f.PosY-32)==2){
    int best=nav.BestSailAngle(current,f.PosX,f.PosY),delta=SeaNavigator.SignedAngle(best-w.PlayerFleetSailAngle);
    if(Math.Abs(delta)>=34){
     southTrim.Add(dest);trim=true;trimDelta=Math.Sign(delta)*4;
     Console.WriteLine($"SOUTH OPEN-SEA TRIM dest={dest} n={nn} t={w.WorldTick} from={w.PlayerFleetSailAngle} best={best} sign={trimDelta}");
    }
   }
 }
 var pick=wheels.MinBy(p=>Math.Abs(((p.h-h+384)%256)-128));
 var o=s.Screen.Ocean!;
 Console.WriteLine($"{nn} {w.WorldTick} {bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} rudder {o.Rudder} to {pick.h} heading {o.Heading} sail {o.SailAngle} wind {o.WindAngle} {o.WindSpeed}");
 if(trim&&(iceActive||economyTack))Input(new HoldControls(null,trimDelta),$"按住{(trimDelta<0?"左":"右")}帆鍵約{trimTicks/30.0:F1}秒");
 else if(trim)Input(new HoldControls(null,trimDelta),(dest==57||dest==59&&nn>15000||(dest is 54 or 56 or 81 or 47 or 80 or 44 or 42)&&(bs.CurrentTown is 57 or 54 or 56 || (dest==56&&bs.CurrentTown==55) || (nn>7672&&bs.CurrentTown is 81 or 47 or 80 or 44)))?(trimDelta>0?"順風側按住右帆半秒":"順風側按住左帆半秒"):"按住右鍵半秒");
 else if(o.Rudder is null || Math.Abs(((pick.h-o.Rudder.Value+384)%256)-128)>5){
   int minutes=(int)Math.Round(pick.h*720.0/256);
   Input(new SteerWheel(pick.x,pick.y),$"點舵輪 {(minutes/60==0?12:minutes/60)}:{minutes%60:00} 方向 ({568+pick.x},{384+pick.y})");
 }
 for(int i=0;i<(trim?trimTicks+15:15);i++){
   while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"保持航向","正常",true)).K=="c"){}
   bool interrupted=s.Pending.Screen!=ScreenId.OceanSceneView||s.Pending.Kind!=PendingKind.Action||s.Screen.Dialogs.Count>0;
   Drain();
   if(trim&&i==trimTicks-1&&(!(iceActive||economyTack)||!interrupted))Input(new HoldControls(null,0),"放開調帆鍵，維持航向半秒");
   if(interrupted)break;
 }
 if(trim&&dest==80&&bs.CurrentTown==44&&ceylonOut==1&&
    s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action) {
   cruiseStart=w.WorldTick;
   cruiseDist=PassMap.PixelDistance(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,30785,9398);
 }
}
void Y(bool yes){Step(new TrialOp(TrialOpKind.YesNo,null,yes,stage,yes?"選是":"選否","正常"));Drain();}
void S(string name=""){
 Console.WriteLine($"{name} n={nn} t={w.WorldTick} T{bs.CurrentTown} gold={bs.Gold} days={nav.SailableDays()} fatigue={bs.PlayerFleet.Fatigue} crew="+string.Join(",",bs.PlayerShips.Select(a=>a.SailorCount))+$" {s.Pending.Screen} {s.Pending.MsgId} {s.Pending.Text}");
}
bool ShowOneNormalRetreat(){
 var battlefield=s.Screen.NavalBattle;
 if(battlefield==null||battlefield.Siege!=null||s.Pending.Kind!=PendingKind.Action)return false;
 var initial=battlefield.Ships.Where(x=>x.Side==0).ToDictionary(x=>x.MobileSlot);
 var mine=battlefield.Ships.FirstOrDefault(x=>x.Side==0&&x.MobileSlot%5==0);
 if(mine?.ScreenX==null||mine.ScreenY==null||initial.Count!=2)return false;
 var enemy=battlefield.Ships.Where(x=>x.Side>=2&&x.MobileSlot%5==0&&x.ScreenX!=null&&x.ScreenY!=null).MinBy(x=>Math.Pow(x.ScreenX!.Value-mine!.ScreenX!.Value,2)+Math.Pow(x.ScreenY!.Value-mine!.ScreenY!.Value,2));
 if(mine?.ScreenX==null||mine.ScreenY==null||enemy==null||initial.Count!=2)return false;
 double vX=mine.ScreenX.Value-enemy.ScreenX!.Value,vY=mine.ScreenY.Value-enemy.ScreenY!.Value;
 if(Math.Abs(vX)<0.1&&Math.Abs(vY)<0.1)return false;
 int dx=Math.Abs(vX)>Math.Abs(vY)?Math.Sign(vX)*28:0,dy=dx==0?Math.Sign(vY)*28:0;
 string old=stage;stage="遇海盜，只依畫面轉舵撤離";
 Console.WriteLine($"合法離戰試一次：可見敵旗相對差{vX:F1}/{vY:F1}，離最遠軸舵{dx}/{dy}");
 A(new SteerWheel(dx,dy));
 int n=0;
 while(s.Pending.Screen==ScreenId.NavalBattleView&&s.Pending.Kind==PendingKind.Action&&n<240){
  var ally=s.Screen.NavalBattle?.Ships.Where(x=>x.Side==0).ToArray();
  if(ally==null||ally.Length!=2||ally.Any(x=>!initial.TryGetValue(x.MobileSlot,out var was)||x.SailorCount<Math.Max(12,was.SailorCount-4)||x.Durability*100<was.Durability*90))break;
  Step(new TrialOp(TrialOpKind.Submit,new SailStep(1,BattleFrames:1),false,stage,"保持背離舵向；普通畫面時鐘單格","正常"));n++;Drain();
 }
 stage=old;
 Fact($"正常撤離末畫面{n}格 {s.Pending.Screen}；船體和員額 {string.Join("|",bs.PlayerShips.Select(x=>$"{x.Durability}/{x.SailorCount}"))}");
 return s.Pending.Screen==ScreenId.OceanSceneView&&bs.PlayerShips.Count()==2;
}
void SailTo(int id,params (int X,int Y)[] mids){
 bool eastAtlantic=id==32&&bs.CurrentTown==71;
 dest=id;if(economyTack){marketTrim=0;lastMarketTrim=-200;}var name=w.TownStatics[id].Name;stage=$"航往{name}";
 if(!bs.AtSea){
  A(new EnterFacility(3));S();if(s.Pending.MsgId==54)Y(true);if(id==59&&bs.CurrentTown==58){Fact("長崎加裝後實補給");if(nav.SailableDays()<29||bs.Gold<12000)throw new InvalidOperationException("改造後可航未達29日，不再出發");}
  A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
  A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));S("depart");
 }
 if(continuing&&id==60&&bs.CurrentTown==49){
  A(new OpenCrewAlloc());A(new AdjustCrewAlloc(0,48));A(new AdjustCrewAlloc(1,48));A(new ConfirmCrewAlloc());if(s.Pending.MsgId==77)Y(true);
  foreach(var p in new[]{(33900,8300),(34290,7240),(34282,7090),(34272,7060),(34249,7054)}){
    nav.SetDestination(new SeaDestination(null,p.Item1,p.Item2,"Naha east"));
    for(int i=0;i<130&&s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>2&&Math.Pow(bs.PlayerFleet.PosX-p.Item1,2)+Math.Pow(bs.PlayerFleet.PosY-p.Item2,2)>144;i++)SailInput(nav.NextAction());
    S("approach Naha");Console.WriteLine($"xy={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY}");
  }
 }
 SeaDestination FinalDestination()=>id==11&&bs.CurrentTown==4?new SeaDestination(11,19020,5744,"北側進里斯本碼頭"):SeaDestination.Town(w,id,name);
 int mi=0;long capeStart=w.WorldTick;double? capeStartRem=null;bool firstCape=false,secondCape=false;
 long rollingTick=w.WorldTick;double rollingRem=0,liveRate=0;
 if(mids.Length>0)nav.SetDestination(new SeaDestination(null,mids[0].X,mids[0].Y,"沿岸水道"));
 else nav.SetDestination(id==80&&bs.CurrentTown==44&&nn>10387?new SeaDestination(null,28877,9372,"錫蘭往南出灣避岸"):SeaDestination.Town(w,id,name));int fights=0;
 for(int i=0;i<850&&s.Pending.Screen!=ScreenId.TownSceneView;i++){
  if(id==63&&nn==54992&&bs.CurrentTown==63&&s.Pending.Screen==ScreenId.EventChoiceMenu){
   var offer=s.Pending.MenuOptions?.FirstOrDefault(q=>q.Text=="讓我們看看情況吧。")??throw new InvalidOperationException("未見聖約翰的真E51選項");
   if(s.Pending.MenuOptions?.Any(q=>q.Text=="請適可而止吧！")!=true)throw new InvalidOperationException("非已核E51選單");
   A(new ChooseMenuItem(offer.Index));
   Fact($"聖約翰E51={s.EventRecordState(51).Completed} F18={w.Forces[3].DiplomaticStates[18]}/{w.Forces[3].DiplomaticFriendship[18]} F19={w.Forces[3].DiplomaticStates[19]}/{w.Forces[3].DiplomaticFriendship[19]}");
   if(w.Forces[3].DiplomaticStates[18]!=1||w.Forces[3].DiplomaticStates[19]!=0)throw new InvalidOperationException("外交不是已驗安全條件");
   if(s.Pending.Screen==ScreenId.TownSceneView)break;
  }
  if(id==40&&nn==40427&&bs.CurrentTown==40&&s.Pending.Screen==ScreenId.EventChoiceMenu){
   var offer=s.Pending.MenuOptions?.FirstOrDefault(q=>q.Text=="好啊！")??throw new InvalidOperationException("未見伍丁的真共同戰線選項");
   if(s.Pending.MenuOptions?.Any(q=>q.Text=="我不能同意！")!=true)throw new InvalidOperationException("非已核共同戰線事件");
   int before=w.Forces[3].DiplomaticStates[13];
   A(new ChooseMenuItem(offer.Index));
   Fact($"馬斯喀特共同戰線 E40={s.EventRecordState(40).Completed} 與伍丁外交{before}→{w.Forces[3].DiplomaticStates[13]} 友好{w.Forces[3].DiplomaticFriendship[13]}");
   if(s.Pending.Screen==ScreenId.TownSceneView)break;
  }
  if(s.Pending.Kind==PendingKind.YesNo){
   if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=1522 and <=1529&&dest is 27 or 15){
    var ato=w.Forces[0].DiplomaticStates[3];var friendship=w.Forces[0].DiplomaticFriendship[3];var challenge=s.Pending.Text;
    Y(false);Console.WriteLine($"未加入海戰：{challenge}，與F0 真外交{ato}→{w.Forces[0].DiplomaticStates[3]}、友好{friendship}→{w.Forces[0].DiplomaticFriendship[3]}");
    if(w.Forces[0].DiplomaticStates[3]!=ato)throw new InvalidOperationException("外交反常，不繼續");
   }else if(s.Pending.MsgId is >=70 and <=76){bool want=s.Pending.Text!.Contains(name);if(id==59)Console.WriteLine($"DOCK QUESTION: #{nn} t={w.WorldTick} {s.Pending.Text} answer={want}");Y(want);}else throw new Exception($"prompt {s.Pending.MsgId}");
  }else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>2){
   if(i%45==0)Console.WriteLine($"SEA {w.WorldTick} pos={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} toward {id} days={nav.SailableDays()}");
   if(id==80&&bs.CurrentTown==44&&nn>10387&&ceylonOut>=1&&nav.Destination?.TownId==null)nav.SetDestination(FinalDestination());
   if(mi<mids.Length&&PassMap.PixelDistance(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,mids[mi].X,mids[mi].Y)<((id==25||id==11&&bs.CurrentTown==4)&&mi>=mids.Length-2?12:45)){
     mi++;
     if(mi==mids.Length)nav.SetDestination(FinalDestination());
     else nav.SetDestination(new SeaDestination(null,mids[mi].X,mids[mi].Y,"沿岸水道"));
   }
   if(eastAtlantic||(id==35&&(args.Contains("mozCape")||args.Contains("stGeorge")||(args.Contains("havana153")||args.Contains("veracruz153"))))||(id==71&&(args.Contains("havana153")||args.Contains("veracruz153")))){
    var f=bs.PlayerFleet;var port=w.TownStatics[id];var rest=mids.Skip(mi).Append((X:port.SeaEntryX,Y:port.SeaEntryY)).ToArray();
    var mid=rest[0];double rem=PassMap.PixelDistance(f.PosX,f.PosY,mid.X,mid.Y)+rest.Zip(rest.Skip(1),(a,b)=>PassMap.PixelDistance(a.X,a.Y,b.X,b.Y)).Sum();
    long dt=w.WorldTick-capeStart;
    if(capeStartRem==null){capeStartRem=rem;rollingRem=rem;}
    if(w.WorldTick-rollingTick>=90){liveRate=(rollingRem-rem)/(w.WorldTick-rollingTick);rollingTick=w.WorldTick;rollingRem=rem;}
    if(!firstCape&&dt>=175||firstCape&&!secondCape&&dt>=520||eastAtlantic&&firstCape&&secondCape&&w.WorldTick>=rollingTick&&nav.SailableDays()<10){
      bool first=!firstCape; if(first)firstCape=true;else secondCape=true;
      double rate=(capeStartRem.Value-rem)/dt;
      double need=(rem+80)/Math.Max(1,(nav.SailableDays()-4)*48.0);
      Console.WriteLine($"PROGRESSCHECK T{id} t={w.WorldTick} total={rate:F2} open={liveRate:F2} need={need:F2} rem={rem:F0} days={nav.SailableDays()}");
      if(liveRate<need||rate<need*(first?0.77:0.95))throw new InvalidOperationException("未達保四日之實測速度，不跨");
    }
    if(id==35&&rem<400&&w.Towns[35].ForceShares.Any(q=>q.ForceId==12&&q.SharePercent==100)&&w.Forces[3].DiplomaticStates[12]==2)
      throw new InvalidOperationException("開普敦途中變敵獨占，安全截停不入砲程");
   }
   SailInput(nav.NextAction());
  }else if(id==11&&bs.CurrentTown==11&&s.Pending.Screen==ScreenId.EventChoiceMenu&&s.Pending.MenuOptions?.Any(o=>o.Text=="付錢吧")==true) {
  if(bs.Gold<17000||s.Pending.MenuOptions?.Any(o=>o.Text=="沒有這種錢")!=true)throw new InvalidOperationException("非已核E62或本金不足");
  var g=bs.Gold;long tk=w.WorldTick;
  A(new ChooseMenuItem(s.Pending.MenuOptions!.First(o=>o.Text=="付錢吧").Index));
  Fact($"里斯本E62={s.EventRecordState(62).Completed} 船匠7={w.Persons[7].ForceId==3} 金{(long)g-bs.Gold} 刻{w.WorldTick-tk} 船數{bs.PlayerShips.Count()}");
  while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962)Y(false);
  if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));
  if(s.Pending.Screen==ScreenId.TownSceneView)break;
 }else if(s.Pending.Screen==ScreenId.NavalBattleView&&fights++<2){
   S("遇海戰，未採用舊控制介面");
   Console.WriteLine("BATTLE TRACE "+string.Join(" | ",s.DialogLog.TakeLast(14).Select(x=>x.MsgId+":"+x.Text)));
   foreach(var slot in w.BattleParticipantSlots.Where(x=>x.FleetId<w.Fleets.Length)){
    var x=w.Fleets[slot.FleetId];Console.WriteLine($"BATTLE FLEET slot{slot.FleetId} side{slot.Side} F{x.ForceId} commander{x.CommanderPersonId} where{x.PosX}/{x.PosY} home{x.CurrentTownId}");
   }

   if(id==17&&bs.CurrentTown==19&&fights==1&&mids.Length>0&&ShowOneNormalRetreat()){
    continue;
   }
   throw new InvalidOperationException("有海戰，未合法安全離戰，守閾值截停");
  }else{
   S("stopped");
   throw new Exception($"stalled towards {id} at {bs.PlayerFleet.PosX},{bs.PlayerFleet.PosY}");
  }
 }
 if(bs.CurrentTown!=id||s.Pending.Screen!=ScreenId.TownSceneView)throw new Exception("not docked");
 S("arrive");
}
 void Letter(string t){stage=$"致來島：{t}";
  A(new OpenDeck());A(new DeckOp(DeckOpKind.Slot,14));A(new DeckOp(DeckOpKind.Slot,15));if(w.FlagshipCabinPersonIds[15]!=3)throw new Exception("deputy not assigned");
  A(new DeckOp(DeckOpKind.Leave));A(new EnterFacility(5));S();
  A(new SelectGuildMenu(2)); A(new ChooseMenuItem(s.Pending.MenuOptions!.First(k=>k.Text.Contains(t)).Index));
  A(new ChooseMenuItem(s.Pending.MenuOptions!.First(k=>k.Text.Contains("來島")).Index)); S();
  if(s.Pending.Kind==PendingKind.YesNo)Y(true); S();
  A(new ChooseMenuItem(6));A(new SelectGuildMenu(5));A(new OpenDeck());A(new DeckOp(DeckOpKind.Slot,15));A(new DeckOp(DeckOpKind.Slot,14));A(new DeckOp(DeckOpKind.Leave));S();
 }
void Fact(string k){S(k); Console.WriteLine($"F3/F17={w.Forces[3].SeaAreaInfluence[5]}/{w.Forces[17].SeaAreaInfluence[5]} state={w.Forces[3].DiplomaticStates[17]} friend={w.Forces[3].DiplomaticFriendship[17]}");foreach(var q in w.SchemeSlots.Where(q=>q.Kind<=9&&q.ForceA==3&&q.ForceB==17))Console.WriteLine($"mail {q.Kind} @ {q.ExpireTick}");}
 void TradeEast(int to,bool unload,bool buy,int maxCargo=6){stage=$"跑商：{w.TownStatics[bs.CurrentTown].Name}";
  int at=bs.CurrentTown;long cash=bs.Gold;
  var lots=Enumerable.Range(0,5).Select(i=>(slot:i,id:r.Specialty.GetSpecialtyCommodity(at,i,true), g:r.Specialty.GetSpecialtyGrade(at,i))).Where(x=>x.id>=0&&x.id<106).Select(x=>(x.slot,x.id,max:r.Cart.GetBuyQuota(at,x.slot),buy:r.Prices.GetBuyPrice(at,x.id,x.g),sell:r.Prices.GetSellPrice(to,x.id,x.g))).Where(x=>x.max>0&&x.sell>x.buy).OrderByDescending(x=>continuing?(x.sell-x.buy)/Math.Max(1.0,x.buy):x.sell-x.buy).ToArray();
  Console.WriteLine("MARKET "+at+" to="+to+" "+string.Join(" ",lots));
  A(new EnterFacility(1));A(new SelectTradeMenu(0));
  if(unload)for(int ship=0;ship<2;ship++){A(new SelectShip(ship));A(new SellAll());}
  if(buy){
   int filled=0;
   foreach(var l in lots)for(int q=0;q<l.max&&filled<maxCargo&&cash-l.buy>=(continuing||econNow?12200:9000);q++){
     int row=Array.FindIndex(w.TradeCart.OfferRows,x=>x.SlotIndex==l.slot&&x.RemainingBuyable>0);if(row<0)break;
     int ix=filled/3;
     if(econNow){int first=Math.Min(5,bs.PlayerShips.First().RoomTypes.Count(k=>k==10));ix=filled<first?0:1;}
     A(new SelectShip(ix));int old=(int)w.TradeCart.TotalExpense;A(new BuySpecialty(row));
     if(w.TradeCart.TotalExpense==old)throw new Exception("empty purchase");cash-=l.buy; filled++;
   }
  }
  Console.WriteLine($"交易報價收入 {w.TradeCart.TotalIncome} 支出 {w.TradeCart.TotalExpense}");
  A(new ConfirmTrade());if(s.Pending.Kind==PendingKind.YesNo)Y(true);
  if(s.Pending.Screen==ScreenId.TradeMenu)A(new SelectTradeMenu(3));S("traded");
 }

bool Held(int i)=>(w.Items[i].Flags&4)!=0;
void BuyItem(int item){
 A(new EnterFacility(5));
 if(!r.Guild.StockOf(bs.CurrentTown).Contains(item)){
  Console.WriteLine($"Item #{item} not on offered shelf");
  foreach(var q in Uw4.Core.Persistence.WorldRequests.Slots(w).Where(x=>x.IssuerTownId==bs.CurrentTown && x.ItemId==item))Console.WriteLine($"Reserved request: {q.Kind} -> {q.TargetTownId}");
  if(s.Pending.Screen==ScreenId.GuildMenu)A(new SelectGuildMenu(5));
  return;
 }
 A(new SelectGuildMenu(0));A(new SelectItemSlot(item));A(new ConfirmItemInfo());if(s.Pending.Kind==PendingKind.YesNo)Y(true);
 if(s.Pending.Screen==ScreenId.ItemSelectView)A(new CancelItemSelect());if(s.Pending.Screen==ScreenId.GuildMenu)A(new SelectGuildMenu(5));
 Fact($"item #{item}:{Held(item)}");
}
void Rest(int nights){
 if(bs.PlayerFleet.Fatigue<=0)return;
 A(new EnterFacility(8));
 for(int i=0;i<nights&&s.Pending.Screen==ScreenId.InnMenu&&bs.PlayerFleet.Fatigue>0;i++){
  A(new SelectInnMenu(0));if(s.Pending.MsgId==1387)Y(true);
 }
 if(s.Pending.Screen==ScreenId.InnMenu)A(new SelectInnMenu(2));
 Fact("依法住宿");
}

try {
var src=TapeFile.Load(args[2]);
if(src.Head.Hero!=3||src.Head.Seed!=seed||src.Head.Commit!=commit||src.Head.DataFingerprint!=head.DataFingerprint||src.Head.StartRuleSig!=head.StartRuleSig||src.Head.StartFlowSig!=head.StartFlowSig)throw new InvalidOperationException("綠角輸入帶頭不可重放");
const int cut=76863;
if(src.Ops.Count<cut||src.Ops[cut-1].RuleSig!="2e0435409b992b5c")throw new InvalidOperationException("要同一條倫敦合規卷前綴");
foreach(var expected in src.Ops.Take(cut)){
 var got=driver.Replay(expected,checkpoint:!diagnostic);
 if(TrialDriver.Compare(expected,got).Detail is { } d)throw new InvalidOperationException(d);
 bs.ObserveExternal(expected.K switch {"a" when expected.Cam==true=>"SeaStep","a"=>"Submit","y"=>"YesNo","c"=>"SeaStep","d"=>"Dismiss",_=>expected.K},got.Ok,got.Reason);
 got.Day=bs.ElapsedDays;
 if((!diagnostic&&(got.RuleSig==null||got.FlowSig==null))||(diagnostic?w.WorldTick:got.Tick)!=expected.Tick||(diagnostic?bs.Gold:got.Gold)!=expected.Gold||got.Day!=expected.Day)throw new InvalidOperationException($"逐筆重錄偏差 #{got.N}");
 recording?.Write(got);
 if(got.N%10000==0)Console.WriteLine($"重新執行真標題至 {got.N}");

}
nn=cut;
void AfricaLeg(int town,params (int X,int Y)[] mids){
 iceActive=true;iceTrim=0;lastIceTrim=-200;
 SailTo(town,mids);
 if(nav.SailableDays()<10||bs.PlayerFleet.Fatigue>32)Rest(1);
 Fact("正式起點診斷真停 "+w.TownStatics[town].Name);
}
               bool CanSign(int t)=>w.Towns[t].ForceShares.Sum(x=>(int)x.SharePercent)<100;

bool Hostile(int t)=>w.Towns[t].ForceShares.Any(x=>x.ForceId<24&&x.SharePercent==100&&w.Forces[Math.Min(3,(int)x.ForceId)].DiplomaticStates[Math.Max(3,(int)x.ForceId)]==2);
void Port(int t){
 var a=w.Towns[t];Console.WriteLine($"PORT {t} {w.TownStatics[t].Name} spare={100-a.ForceShares.Sum(x=>(int)x.SharePercent)} shares="+string.Join(",",a.ForceShares.Where(q=>q.SharePercent>0).Select(q=>$"{q.ForceId}:{q.SharePercent}")));
}
(int X,int Y)[] ChartLeg(int dest,params (int X,int Y)[] points){
 var map=PassMap.Shared(r.Sailing);
 var a=w.TownStatics[bs.CurrentTown];var b=w.TownStatics[dest];
 var route=points.Prepend((a.SeaEntryX,a.SeaEntryY)).Append((b.SeaEntryX,b.SeaEntryY)).ToArray();
 var outp=new List<(int X,int Y)>();
 foreach(var(u,v) in route.Zip(route.Skip(1))){
  var p=map.FindPath(u.Item1,u.Item2,v.Item1,v.Item2)??throw new InvalidOperationException("海圖未找到一段水路");
  outp.AddRange(p.Skip(1));
 }
 Console.WriteLine($"公開航圖：{string.Join("→",outp)}");
 return outp.SkipLast(1).TakeWhile(x=>(x.X!=b.SeaEntryX||x.Y!=b.SeaEntryY)).ToArray();
}
if(nn!=76863||w.WorldTick!=77880||driver.SignNow()!="2e0435409b992b5c"||VideoTape.FlowSig(s)!=src.Ops[cut-1].FlowSig||bs.CurrentTown!=0||bs.Gold!=49467||!Held(162)||Held(128)||!Held(153)||s.EventRecordState(106).Completed)throw new InvalidOperationException("不是同一盤倫敦合法預備點");
stage="倫敦船廠公開互換一間重複特殊房為參謀室";
foreach(var (v,pid) in w.Persons.Select((x,i)=>(x,i)).Where(k=>k.x.ForceId==3).OrderByDescending(k=>r.Ability.GetPersonStat(k.i,8,19,0)))
 Console.WriteLine($"STAFF PERSON {pid} raw={r.Ability.GetPersonStat(pid,8,19,0)} items={string.Join(",",v.EquippedItems)}");
Console.WriteLine("謀略裝備持有："+string.Join(" ",new[]{109,110,111}.Select(i=>$"#{i}={Held(i)}")));
long ta=w.WorldTick,ga=bs.Gold;
var initialHulls=bs.PlayerShips.Select(a=>(HP:a.Durability,Max:r.Shipyard.MaxDurabilityOf(a))).ToArray();
int repairExpected=initialHulls.Sum(q=>10*Math.Max(0,q.Max-q.HP));
Console.WriteLine("倫敦可修前船體："+string.Join("|",initialHulls)+" 費估"+repairExpected);
if(repairExpected>4000||bs.Gold-repairExpected<12000)throw new InvalidOperationException("修費不在安全額");
A(new EnterFacility(2));
if(s.Pending.MsgId==947){S("倫敦真可見修船報價");Y(true);}
if(s.Pending.Screen!=ScreenId.ShipyardMenu||bs.PlayerShips.Any(a=>a.Durability<r.Shipyard.MaxDurabilityOf(a)))throw new InvalidOperationException("沒有合法船廠修復");
Fact($"倫敦就地合法修船付{ga-bs.Gold} 過{w.WorldTick-ta}刻，各船{string.Join("/",bs.PlayerShips.Select(s=>s.Durability))}");
ta=w.WorldTick;ga=bs.Gold;
A(new SelectShipyardMenu(3));A(new SelectShipSlot(0));
if(s.Pending.Remodel==null||s.Pending.Remodel.Rooms[19]!=12||s.Pending.Remodel.Rooms.Count(q=>q==12)!=2)throw new InvalidOperationException("不是原盤重複特房");
for(int i=0;i<4&&s.Pending.Remodel!.Rooms[19]!=19;i++){
 A(new RemodelAction(19));Console.WriteLine("可見房型："+s.Pending.Remodel!.Rooms[19]);
}
if(s.Pending.Remodel!.Rooms[19]!=19)throw new InvalidOperationException("沒有可見參謀室改法");
A(new ConfirmRemodel());
if(s.Pending.Kind==PendingKind.YesNo){S("可見改造確認");if(s.Pending.MsgId!=1467)throw new InvalidOperationException("非已知改造報價");Y(true);}
A(new SelectShipSlot(-1));A(new SelectShipyardMenu(5));
Fact($"真改重複房到參謀室{bs.PlayerShips.First().RoomTypes[19]} 費用{ga-bs.Gold} 過刻{w.WorldTick-ta} 艙數一樣");
if(bs.PlayerShips.First().RoomTypes[19]!=19||bs.Gold!=ga)throw new InvalidOperationException("未驗免費特殊房結果");
stage="真參謀室正常指派最有謀略的建議人選";
A(new OpenDeck());A(new DeckOp(DeckOpKind.Slot,19));
Console.WriteLine($"STAFF VISIBLE before pick {s.Pending.Screen}/{s.Pending.Kind}, options="+string.Join(",",s.Pending.MenuOptions?.Select(x=>x.Text)??Array.Empty<string>()));
A(new PanelOp(PanelOpKind.Pick,0));
for(int j=0;j<3&&s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView;j++){A(new DeckOp(DeckOpKind.Leave));S("通常離開甲板");}
Console.WriteLine($"STAFF LIVE pending={s.Pending.Screen}/{s.Pending.Kind} {s.Pending.MsgId} {s.Pending.Text} captain={w.FlagshipCabinPersonIds[14]} role={r.Schemes.Scheming()} pid={w.FlagshipCabinPersonIds[19]} day={Uw4.Core.Time.Calendar.At(w.WorldTick).Day} plan={string.Join(",",r.Schemes.PlanMenu(0))} rivals={string.Join(",",r.Schemes.RegionRivals(0))}");
if(r.Schemes.Scheming()>=150&&r.Schemes.RegionRivals(0).Contains(4)&&s.Pending.Screen==ScreenId.TownSceneView){
 A(new EnterFacility(4));
 Console.WriteLine($"STAFF REAL TAVERN {s.Pending.Screen} "+string.Join("|",s.Pending.MenuOptions?.Select(x=>x.Index+":"+x.Text)??Array.Empty<string>()));
 if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
 A(new OpenDeck());
 A(new DeckOp(DeckOpKind.Slot,19));A(new DeckOp(DeckOpKind.Slot,14));
 for(int j=0;j<3&&s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView;j++)A(new DeckOp(DeckOpKind.Leave));
 Console.WriteLine($"CAPTAIN RESTORED #14={w.FlagshipCabinPersonIds[14]} #19={w.FlagshipCabinPersonIds[19]} {s.Pending.Screen} t={w.WorldTick} gold={bs.Gold}; not launched");
 if(w.FlagshipCabinPersonIds[14]!=3||w.FlagshipCabinPersonIds[19]!=236||s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("回任艦長未確認");

}



if(Hostile(4)||w.FlagshipCabinPersonIds[14]!=3)throw new InvalidOperationException("南特已敵佔或缺艦長，不能啟航");
AfricaLeg(4,ChartLeg(4));Port(4);
stage="南特只當可交易港簽1%，不為虛估勢力";
var chartGold=bs.Gold;
if(r.Town.GetPlayerShare(4)==0&&CanSign(4)){
 int office=r.Town.IsFacilityOpen(4,6)?6:7;
 if(r.Town.IsFacilityOpen(4,office))A(new EnterFacility(office));
 if(s.Pending.Screen==ScreenId.PalaceMenu){
  var option=s.Pending.MenuOptions!.FirstOrDefault(o=>o.Text=="合約");
  Console.WriteLine("南特可見宮殿："+string.Join("|",s.Pending.MenuOptions!.Select(x=>x.Index+":"+x.Text)));
  if(option!=null)A(new ChooseMenuItem(option.Index));
  if(s.Pending.Kind==PendingKind.Amount)A(new CommercialInvest(s.Pending.MinAmount<=1500?s.Pending.MinAmount:0));
 }
 if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));
}
Fact($"南特實簽1%={r.Town.GetPlayerShare(4)} 花{chartGold-bs.Gold}");
if(r.Town.GetPlayerShare(4)==1){
 stage="南特交易所實買至多兩箱葡萄酒";
 A(new EnterFacility(1));A(new SelectTradeMenu(0));A(new SelectShip(0));
 long bg=bs.Gold;int bought=0;
 foreach(var x in w.TradeCart.OfferRows.Select((q,i)=>(q,i)).Where(e=>e.q.SlotIndex<5))Console.WriteLine($"NANTES CART row{x.i} slot{x.q.SlotIndex} id{r.Specialty.GetSpecialtyCommodity(4,(int)x.q.SlotIndex,true)} remaining{x.q.RemainingBuyable}");
 for(int i=0;i<2;i++){
  int ri=Array.FindIndex(w.TradeCart.OfferRows,x=>x.RemainingBuyable>0&&r.Specialty.GetSpecialtyCommodity(4,(int)x.SlotIndex,true)==35);
  if(ri<0)break;
  long before=w.TradeCart.TotalExpense;A(new BuySpecialty(ri));
  if(w.TradeCart.TotalExpense<=before||w.TradeCart.TotalExpense>2500)break;
  bought++;
 }
 if(bought>0&&w.TradeCart.TotalExpense<=2500){A(new ConfirmTrade());if(s.Pending.Kind==PendingKind.YesNo)Y(true);}
 else A(new CancelTrade());
 if(s.Pending.Screen==ScreenId.TradeMenu)A(new SelectTradeMenu(3));
 Fact($"南特葡萄酒#35實艙{bs.PlayerShips.Sum(x=>x.CargoSlots.Count(y=>y.CommodityId==35))} 實付{bg-bs.Gold}");
}
if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("市場未關");
var cl=Uw4.Core.Time.Calendar.At(w.WorldTick);
int seedN=(w.Towns[4].EconomyDev+w.Towns[4].MilitaryDev+4*7+47*((int)(w.WorldTick/(48*365))+cl.MonthIndex+cl.DayInMonth))%600;
Console.WriteLine($"NANTES TAVERN DATE seed={seedN} rivalF4={r.Schemes.RegionRivals(4).Contains(4)} LondonVacancy={100-w.Towns[0].ForceShares.Sum(x=>(int)x.SharePercent)} crew={w.FlagshipCabinPersonIds[14]}/{w.FlagshipCabinPersonIds[19]}");
if(seedN>=195||!r.Schemes.RegionRivals(4).Contains(4))Console.WriteLine("當日不移任、不硬等、不送壞話");
Console.WriteLine($"NANTES CASH & PREREQ {nn} {w.WorldTick} {driver.SignNow()}");
if(w.FlagshipCabinPersonIds[14]!=3||Hostile(11)||nav.SailableDays()<30||bs.Gold<12000)throw new InvalidOperationException("西南出海安全/船位不足");

var shipsBefore=bs.PlayerShips.Select(a=>(HP:a.Durability,Max:r.Shipyard.MaxDurabilityOf(a))).ToArray();
Console.WriteLine("南特出航前實船體："+string.Join("|",shipsBefore));
long repaid=bs.Gold,repairT=w.WorldTick;
if(shipsBefore.Any(x=>10*x.HP<=7*x.Max)){
 if(!r.Town.IsFacilityOpen(4,2))throw new InvalidOperationException("南特無船廠，留安全錨");
 int repairs=shopsBeforeCost(shipsBefore);
 if(repairs>4000||bs.Gold-repairs<12000)throw new InvalidOperationException("修船成本不在安全額，留南特");
 A(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947){S("真修船可見報價");Y(true);}
 if(s.Pending.Screen==ScreenId.ShipyardMenu)A(new SelectShipyardMenu(5));
}
int shopsBeforeCost((ushort HP,int Max)[] a)=>a.Sum(q=>10*Math.Max(0,q.Max-q.HP));
if(bs.PlayerShips.Any(a=>10*a.Durability<=7*r.Shipyard.MaxDurabilityOf(a)))throw new InvalidOperationException("未全修到可遠航 ");
Fact($"南特合法修船真付 {repaid-bs.Gold} 耗刻{w.WorldTick-repairT}");
var lisbonChart=PassMap.Shared(r.Sailing);
var pilot=(X:18920,Y:5704);var turn=(X:18976,Y:5752);var mouth=(X:19020,Y:5744);
bool clear((int X,int Y)a,(int X,int Y)b)=>Enumerable.Range(0,51).All(i=>lisbonChart.LevelAtPixel(a.X+(b.X-a.X)*i/50,a.Y+(b.Y-a.Y)*i/50)>0);
bool water=clear(pilot,turn)&&clear(turn,mouth);
Console.WriteLine($"里斯本北來沿岬折入兩段核圖 {pilot}->{turn}->{mouth} water={water}");
if(!water)throw new InvalidOperationException("北來折入圖路不成立，不試航");
AfricaLeg(11,ChartLeg(11,(19036,5080),(18760,5290),pilot,turn));
var natural=Uw4.Core.Time.Calendar.At(w.WorldTick);
Fact($"自然南返里斯本 月日 {natural.MonthIndex+1}/{natural.Day} E175={s.EventRecordState(175).Completed} 舵手書#83持有{Held(83)}");
if(!s.EventRecordState(175).Completed&&natural.Day>=15&&w.Persons[24].ForceId==3){
 stage="南返里斯本自然日旅館拿E175，不多等";
 long t=w.WorldTick;A(new EnterFacility(8));if(s.Pending.Screen==ScreenId.InnMenu)A(new SelectInnMenu(2));
 Fact($"自然日 E175={s.EventRecordState(175).Completed} #83={Held(83)} 取得耗刻{w.WorldTick-t}");
}
if(!s.EventRecordState(175).Completed||!Held(83)||bs.CurrentTown!=11)throw new InvalidOperationException("自然南返沒實際領書；未改錢");
stage="里斯本公會查真架與出售新舵手書；不盲買#111";
long gSale=bs.Gold,tSale=w.WorldTick;
A(new EnterFacility(5));
Console.WriteLine("里斯本真架 "+string.Join(",",r.Guild.StockOf(11))+" #111="+r.Guild.StockOf(11).Contains(111));
Console.WriteLine("任務條目 "+string.Join("|",Uw4.Core.Persistence.WorldRequests.Slots(w).Where(j=>!j.IsEmpty&&j.IssuerTownId==11).Select(j=>$"{j.Kind}/{j.ItemId}/{j.TargetTownId}")));
A(new SelectGuildMenu(1));
if(!r.Guild.OwnedItems().Contains(83))throw new InvalidOperationException("正常公會不給賣新舵手書");
A(new SelectItemSlot(83));
if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=1274)throw new InvalidOperationException("非標準正常售價");
Console.WriteLine("自然南返新書真報價 "+s.Pending.Text);Y(true);
if(s.Pending.Screen==ScreenId.ItemSelectView)A(new CancelItemSelect());if(s.Pending.Screen==ScreenId.GuildMenu)A(new SelectGuildMenu(5));
if(Held(83)||bs.Gold-gSale!=72000||w.WorldTick!=tSale)throw new InvalidOperationException("未實收正常72k或有過日");
Fact($"自然南返真售書 {gSale}→{bs.Gold} 增{bs.Gold-gSale} t={w.WorldTick}, two ships, no departure");
if(s.Pending.Screen!=ScreenId.TownSceneView||bs.CurrentTown!=11||w.FlagshipCabinPersonIds[14]!=3||bs.PlayerShips.Count()!=2)throw new InvalidOperationException("未真安全停里斯本");
Console.WriteLine($"SOUTH LISBON END {nn} {w.WorldTick} {driver.SignNow()}");
}catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}
recording?.End(new TapeEnd{Stop=Environment.ExitCode==0?"未完賽：倫敦修船、南特酒、里斯本自然E175售書":"未完賽：中途截停",Ops=driver.Ops,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
