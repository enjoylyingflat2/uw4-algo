using Uw4.Bot.Nav;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;

if(args.Length is <2 or >3)throw new ArgumentException("Usage: Opening <game repo> <out.tape.jsonl>");
string root=args[0];
const uint seed=503004;
const string required="e63c7e7437531c3182a439eb2e4a905b3454ca9c";
using var proc=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("git", $"-C \"{root}\" rev-parse HEAD"){RedirectStandardOutput=true})!;
string commit=proc.StandardOutput.ReadToEnd().Trim();
if(commit!=required)throw new InvalidOperationException($"Wrong game version {commit}");
var data=BotSession.GameData.Load(root);
var s=HeadlessVideo.StartAtTitle(data,seed);
var bs=BotSession.Attach(s,data,"title→newgame_3");
var driver=new TrialDriver(s,new SessionExecutor(s),signEveryStep:true);
var head=new TapeHead{Source="bot01 李華梅 A：指定種子 503004，正常跑商及停戰",Hero=3,Seed=seed,BotSeed=seed,DataFingerprint=VideoTape.DataFingerprint(data.Root,3),Commit=commit,StartRuleSig=VideoTape.RuleSig(s),StartFlowSig=VideoTape.FlowSig(s),Created=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")};
using var tape=new TapeWriter(args[1],head);
int nn=0;
bool continuing=false;bool econNow=false;bool economyTack=false;bool purchaseLeg=false;bool observedSafeManual=false; int marketTrim=0; long lastMarketTrim=-200;
string stage="杭州開局";
TapeRecord Step(TrialOp op){
 var r=driver.Execute(op);
 bs.ObserveExternal(op.Kind.ToString(),r.Ok,r.Reason);
 r.Day=bs.ElapsedDays;
 tape.Write(r); nn++;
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
   if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76){bool want=s.Pending.Text!.Contains(name);if(id==59)Console.WriteLine($"DOCK QUESTION: #{nn} t={w.WorldTick} {s.Pending.Text} answer={want}");Y(want);}else throw new Exception($"prompt {s.Pending.MsgId}");
  }else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>2){
   if(i%45==0)Console.WriteLine($"SEA {w.WorldTick} pos={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} toward {id} days={nav.SailableDays()}");
   if(id==80&&bs.CurrentTown==44&&nn>10387&&ceylonOut>=1&&nav.Destination?.TownId==null)nav.SetDestination(SeaDestination.Town(w,id,name));
   if(mi<mids.Length&&PassMap.PixelDistance(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,mids[mi].X,mids[mi].Y)<45){
     mi++;
     if(mi==mids.Length)nav.SetDestination(SeaDestination.Town(w,id,name));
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
  }else if(s.Pending.Screen==ScreenId.NavalBattleView&&fights++<2){
   S("遇海戰，未採用舊控制介面");
   throw new InvalidOperationException("有海戰，低頻實驗於第一筆戰鬥操作前截停");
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
A(new ChooseMenuItem(1));A(new ChooseMenuItem(3));A(new ChooseMenuItem(0));
if(s.Pending.Screen!=ScreenId.TownSceneView||bs.CurrentTown!=54)throw new InvalidOperationException("opening not at Hangzhou");
Fact("Chosen title seed "+seed.ToString());
Letter("親善");Fact("First good-faith sent");
TradeEast(55,false,true);SailTo(55);
returning=true; TradeEast(54,true,true);SailTo(54);TradeEast(55,true,false);Fact("完成杭州泉州往返");
if(nn!=919||w.WorldTick!=954||driver.SignNow()!="2a0d804f95f20850")throw new InvalidOperationException("開局未能從標題重現 919 錨");
returning=false;Letter("停戰");Fact("停戰已寄，不等候");
SailTo(49);A(new EnterFacility(0));
if(s.Pending.Screen==ScreenId.TownSceneView&&(w.EventFlags[0]&16)==0)A(new EnterFacility(0));
Fact($"馬尼拉 E141={s.EventRecordState(141).Completed} flag4={(w.EventFlags[0]&16)!=0}");
foreach(var d in s.DialogLog.Where(d=>d.Text.Contains("停戰")).TakeLast(6))Console.WriteLine($"DIPLOMACY {d.Text}");
if(!(s.EventRecordState(141).Completed&&(w.EventFlags[0]&16)!=0)) throw new InvalidOperationException("未完成馬尼拉旗4");
if(nn!=1803||w.WorldTick!=1753||driver.SignNow()!="8c16014bb235e501")throw new InvalidOperationException("馬尼拉前綴與已驗錄帶不同");
if(s.Pending.Screen==ScreenId.PlazaMenu)A(new LeaveFacility());
foreach(int next in new[]{55,58,59}){
 if(next==58&&(nn!=2604||w.WorldTick!=2535||driver.SignNow()!="22f10599a1fc85c7"))throw new InvalidOperationException("泉州錨不同");
 if(bs.Gold<12000||w.Forces[3].DiplomaticStates[17]!=0)throw new InvalidOperationException("需有12k預留且來島維持和平");
 if(next==59){
  if(nn!=3459||w.WorldTick!=3372||driver.SignNow()!="750a7a46f7b93994")throw new InvalidOperationException("長崎錨不同");
  stage="長崎船廠：旗艦一貨艙改物資";
  A(new EnterFacility(2));if(s.Pending.MsgId==947)throw new InvalidOperationException("此方案不混入自動修理");
  A(new SelectShipyardMenu(3));A(new SelectShipSlot(0));
  if(s.Pending.Remodel?.Rooms[9]!=10)throw new InvalidOperationException("尚未證實旗艦這格是貨艙");
  for(int i=0;i<4&&s.Pending.Remodel?.Rooms[9]!=9;i++)A(new RemodelAction(9));
  if(s.Pending.Remodel?.Rooms[9]!=9)throw new InvalidOperationException("無可見的物資艙選項");
  A(new ConfirmRemodel());Fact("物資艙改裝報價");
  if(s.Pending.Kind==PendingKind.YesNo)Y(true);
  if(bs.PlayerShips.First().RoomTypes[9]!=9||bs.Gold<12000)throw new InvalidOperationException("物資艙未實際完成或金額低於保留");
  if(s.Pending.Screen==ScreenId.ShipSelectView)A(new SelectShipSlot(-1));
  if(s.Pending.Screen==ScreenId.ShipyardMenu)A(new SelectShipyardMenu(5));
  Fact("長崎旗艦已加一格物資艙；無減員");
 }
 SailTo(next);
}
A(new EnterFacility(4));
if(s.Pending.Screen==ScreenId.TavernMenu&&!s.EventRecordState(278).Completed){
 A(new SelectTavernMenu(0));if(s.Pending.MsgId==64)Y(true);
 if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
 if(s.Pending.Screen==ScreenId.TownSceneView)A(new EnterFacility(4));
}
if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
Fact($"大阪 E278={s.EventRecordState(278).Completed}");
if(!s.EventRecordState(278).Completed)throw new InvalidOperationException("未完成大阪E278");
if(nn!=4736||w.WorldTick!=4650||driver.SignNow()!="862fd32570385e2b")throw new InvalidOperationException("大阪基準不同");
if(bs.Gold<24000||w.Forces[3].DiplomaticStates[17]!=0)throw new InvalidOperationException("須保買碗、補給與12k現金，且來島和平");
SailTo(57); Rest(2);
BuyItem(142);
if(!Held(142))throw new InvalidOperationException("首次公會未買到#142，不刷架");
Fact("京城實購 #142");
if(nn!=5755||w.WorldTick!=5710||driver.SignNow()!="78c1e3164a9835a1")throw new InvalidOperationException("京城基準不同");
foreach(int next in (args.Contains("anchor")?new[]{54}:new[]{54,55,56})){
 if(!Held(142)||bs.Gold<12000||w.Forces[3].DiplomaticStates[17]!=0)throw new InvalidOperationException("缺碗／預留金／和平，不出港");
 SailTo(next);
 if(next==54&&(nn!=6170||w.WorldTick!=6105||driver.SignNow()!="83066bf7b18a7f46"))throw new InvalidOperationException("杭州安全錨不同");
 if(next==55)Fact("泉州中繼；不為不確定銷路額外買貨");
}
if(!args.Contains("anchor")){
stage="澳門三段劇情";
A(new EnterFacility(4));Fact("澳門酒館 E279="+s.EventRecordState(279).Completed);
foreach(int place in new[]{3,7}){if(s.Pending.Screen!=ScreenId.TownSceneView)break;A(new EnterFacility(place));Fact("澳門設施 "+place);}
Fact($"澳門連鎖 E279={s.EventRecordState(279).Completed} E280={s.EventRecordState(280).Completed} E281={s.EventRecordState(281).Completed} #142={Held(142)}");
if(!s.EventRecordState(281).Completed)throw new InvalidOperationException("澳門E281尚未完成");
if(args.Length==3&&args[2] is "relay" or "calicut" or "return" or "ice" or "iceback" or "icehang" or "icenaga" or "icenorth" or "icegates" or "icemarket" or "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){SailTo(81);Fact("吉阿丁停泊 #142="+Held(142));}
if(args.Length==3&&args[2] is "calicut" or "return" or "ice" or "iceback" or "icehang" or "icenaga" or "icenorth" or "icegates" or "icemarket" or "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
 if(nn!=7672||w.WorldTick!=7517||driver.SignNow()!="212fae0b6595b381")throw new InvalidOperationException("吉阿丁前綴不同");
 foreach(int port in new[]{47,80,44,42}){
  if(!Held(142)||bs.Gold<12000)throw new InvalidOperationException("旅費不足或黑碗遺失");
  foreach(var fs in w.Towns[port].ForceShares.Where(f=>f.ForceId<24&&f.SharePercent>0)){
   var lo=Math.Min(3,(int)fs.ForceId);var hi=Math.Max(3,(int)fs.ForceId);
   var state=w.Forces[lo].DiplomaticStates[hi];
   Console.WriteLine($"預檢 水道終港T{port} F{fs.ForceId} share={fs.SharePercent} dip={state}");
   if(fs.SharePercent==100&&state==2)throw new InvalidOperationException("終港敵對獨佔，勿盲進");
  }
  SailTo(port);
 }
 stage="卡利亥特：塞維與首次公會";
 A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
 if(s.Pending.Screen==ScreenId.TownSceneView)A(new EnterFacility(0));if(s.Pending.Screen==ScreenId.PlazaMenu)A(new LeaveFacility());
 Fact($"卡利亥特塞維勢力={w.GetPerson(25).ForceId} #142={Held(142)}");
 BuyItem(171);
 Fact("卡利亥特 #171="+Held(171));
 if(!Held(171))throw new InvalidOperationException("首次公會未買到 #171，不重進、不洗架");
if(args.Contains("return")||args.Contains("ice")||args.Contains("iceback")||args.Contains("icehang")||args.Contains("icenaga")||args.Contains("icenorth")||args.Contains("icegates")||args.Contains("icemarket")||args.Contains("icee108")||args.Contains("proof153")||args.Contains("west153")||args.Contains("africa153")||args.Contains("moz153")||args.Contains("mozCape")||args.Contains("stGeorge")||(args.Contains("havana153")||args.Contains("veracruz153"))){
 if(nn!=10387||w.WorldTick!=10045||driver.SignNow()!="4d9fc25a4cd11d5e")throw new InvalidOperationException("卡利亥特基準不同");
 southTrim.Clear();
 int cargoBefore=bs.PlayerShips.Sum(x=>x.CargoSlots.Count(k=>k.CommodityId!=Uw4.Data.Uw4Constants.NO_COMMODITY));long cashBefore=bs.Gold;
 bool optionalCargo=Enumerable.Range(0,5).Any(q=>{
   int item=r.Specialty.GetSpecialtyCommodity(42,q,true),grade=r.Specialty.GetSpecialtyGrade(42,q);
   return item is >=0 and <106&&r.Cart.GetBuyQuota(42,q)>0&&r.Prices.GetBuyPrice(42,item,grade)>0&&r.Prices.GetSellPrice(55,item,grade)>r.Prices.GetBuyPrice(42,item,grade);
 });
 if(optionalCargo&&bs.Gold>=20000)TradeEast(55,false,true,2);
 int cargoAfter=bs.PlayerShips.Sum(x=>x.CargoSlots.Count(k=>k.CommodityId!=Uw4.Data.Uw4Constants.NO_COMMODITY));
 Console.WriteLine($"印度順路貨：新增={cargoAfter-cargoBefore}，實付={cashBefore-bs.Gold}，卡利市佔={r.Town.GetPlayerShare(42)}；無合法可買配額不進交易");
 foreach(int port in new[]{44,80,47,81,56,55,58,59}){
  if(!Held(171)||!Held(142)||bs.Gold<12000||w.Forces[3].DiplomaticStates[17]!=0)throw new InvalidOperationException("缺道具、現金或停戰，不盲走");
  foreach(var fs in w.Towns[port].ForceShares.Where(f=>f.ForceId<24&&f.SharePercent>0)){
   var lo=Math.Min(3,(int)fs.ForceId);var hi=Math.Max(3,(int)fs.ForceId);
   if(fs.SharePercent==100&&w.Forces[lo].DiplomaticStates[hi]==2)throw new InvalidOperationException("終港敵對獨佔，不盲走");
  }
  if(port==80&&bs.CurrentTown==44)Rest(2);
  if(port==58){northLeg=0;northQuarter=false;northTrim=false;northStart=-1;}
  if(port==59)osakaBay=false;
  SailTo(port);
  if(port==55&&cargoAfter>cargoBefore){long beforeSale=bs.Gold;TradeEast(55,true,false);Console.WriteLine($"泉州實收={bs.Gold-beforeSale}");}
 }
 A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
 Fact("大阪酒館 E282="+s.EventRecordState(282).Completed);
 A(new EnterFacility(11));
 var compass=s.Pending.MenuOptions?.FirstOrDefault(q=>q.Text.Contains("依靠磁石"));
 if(compass!=null){Console.WriteLine($"可見選項 {compass.Text}");A(new ChooseMenuItem(compass.Index));}
 Fact($"大阪 E282={s.EventRecordState(282).Completed} E277={s.EventRecordState(277).Completed} E96={s.EventRecordState(96).Completed} #171={Held(171)} #142={Held(142)} #186={Held(186)}");
 if(!(s.EventRecordState(277).Completed&&s.EventRecordState(96).Completed))throw new InvalidOperationException("大阪磁石前置尚不齊");
 if(args[2] is "ice" or "iceback" or "icehang" or "icenaga" or "icenorth" or "icegates" or "icemarket" or "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
 if(nn!=16262||w.WorldTick!=15790||driver.SignNow()!="b5ecb4a930786148")throw new InvalidOperationException("大阪 E96 既驗起點不同");
 stage="大阪船廠：冰海補給艙";
 if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("非一般街道");
 A(new EnterFacility(2));if(s.Pending.MsgId==947)Y(false);A(new SelectShipyardMenu(3));
 for(int ship=0;ship<2;ship++) {
  A(new SelectShipSlot(ship));
  foreach(int slot in new[]{24,10}){
   int initRoom=slot==24?21:10;
   if(s.Pending.Remodel?.Rooms[slot]!=initRoom)throw new InvalidOperationException($"船{ship} 格{slot}不是預期可見艙");
   for(int i=0;i<4&&s.Pending.Remodel?.Rooms[slot]!=9;i++)A(new RemodelAction(slot));
   if(s.Pending.Remodel?.Rooms[slot]!=9)throw new InvalidOperationException("無可見的物資艙選項");
  }
  A(new ConfirmRemodel());S($"冰海報價 船{ship}");
  if(s.Pending.Kind==PendingKind.YesNo)Y(true);
  if(bs.PlayerShips.ElementAt(ship).RoomTypes[24]!=9||bs.PlayerShips.ElementAt(ship).RoomTypes[10]!=9||bs.Gold<12000)throw new InvalidOperationException("物資艙改造未完成 / 保留金不足");
  S($"冰海改裝 船{ship}");
 }
 A(new SelectShipSlot(-1));A(new SelectShipyardMenu(5));
 stage="大阪港補滿冰海物資";
 A(new EnterFacility(3));S("補給報價"); if(s.Pending.MsgId==54)Y(true);
 Fact("冰海補給與改裝完成");
 if(nav.SailableDays()<47||bs.Gold<12000)throw new InvalidOperationException("未取得安全續航");
 A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
 A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));
 void VillageOption(string label){
  var choice=s.Pending.MenuOptions!.FirstOrDefault(x=>x.Text.Contains(label))??throw new InvalidOperationException("無可見村選項:"+label);
  A(new ChooseMenuItem(choice.Index)); S(label);
 }
 void ReachVillage(string expected,int cx,int cy,params (int X,int Y)[] mids){
  dest=-1;iceActive=true;iceTrim=0;lastIceTrim=-200;nav.CommitLeg=true;stage="正常航往"+expected;
  var targets=mids.Append(expected=="卡里比布"?(X:cx-24,Y:cy+8):(X:cx,Y:cy+32)).ToArray();int idx=0;
  for(int k=0;k<225;k++){
   if(s.Pending.Screen==ScreenId.VillageMenu){
    Fact(expected+"實停");return;
   }
   if(s.Pending.Kind==PendingKind.YesNo){
     if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76){bool want=s.Pending.Text!.Contains(expected);S("可見靠港選擇");Y(want);}
     else throw new InvalidOperationException("未處理正常互動："+s.Pending.Text);
   }else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>3){
    int x=bs.PlayerFleet.PosX,y=bs.PlayerFleet.PosY;
    if(idx<targets.Length-1&&PassMap.PixelDistance(x,y,targets[idx].X,targets[idx].Y)<45)idx++;
    if(k%15==0)Console.WriteLine($"ICE {expected} index={idx} t={w.WorldTick} pos={x},{y} days={nav.SailableDays()}");
    var pt=targets[idx];nav.SetDestination(new SeaDestination(null,pt.X,pt.Y,expected+" 南側開水"));
    var act=nav.NextAction();
    if(nav.Destination?.TownId is int routeTown)throw new InvalidOperationException("遊戲抵達前航線建議改港 "+w.TownStatics[routeTown].Name);
    if(PassMap.PixelDistance(x,y,cx,cy)<120&&act is SailStep)
      act=new SailStep(1,Heading:r.Sailing.DirectionTo(x,y,cx,cy));
    SailInput(act);
   }else{S("冰海安全截停");throw new InvalidOperationException("未合法抵村，不續航");}
  }
  throw new InvalidOperationException("補給村試航達上限");
 }
 ReachVillage("北海道",35728,5264);
 VillageOption("補給");VillageOption("住宿");
 if(nav.SailableDays()<45)throw new InvalidOperationException("北海道補給不夠");
 VillageOption("出港");
 ReachVillage("科爾夫",38384,3296,(36400,5310),(37700,4480),(38384,3600));
 Fact($"科爾夫 E305={s.EventRecordState(305).Completed} #179={Held(179)}");
 if(!s.EventRecordState(305).Completed||!Held(179))throw new InvalidOperationException("已進科爾夫但未取到竹藝品");
 VillageOption("補給");VillageOption("住宿");
 Fact($"科爾夫可回程 #179={Held(179)}，保兩船");
 if(args[2] is "iceback" or "icehang" or "icenaga" or "icenorth" or "icegates" or "icemarket" or "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
  if(nn!=19300||w.WorldTick!=18994||driver.SignNow()!="92f768a672a28353"||nav.SailableDays()<45)throw new InvalidOperationException("不符合科村基準");
  VillageOption("出港");
  ReachVillage("北海道",35728,5264,(38384,3600),(37700,4480),(36500,5350));
  if(!Held(179))throw new InvalidOperationException("#179 未保留");
  VillageOption("補給");VillageOption("住宿");
  Fact($"回北海道 #179={Held(179)}；#186={Held(186)}");
  if(args[2] is "icehang" or "icenaga" or "icenorth" or "icegates" or "icemarket" or "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
   if(nn!=21122||w.WorldTick!=20788||driver.SignNow()!="7016449157cdb1d1"||nav.SailableDays()<45)throw new InvalidOperationException("北海道回程基準不同");
   VillageOption("出港");
   iceActive=true; iceTrim=0; lastIceTrim=-200; dest=58;stage="正常回長崎：北海道西側水道";
   var pass=PassMap.Shared(r.Sailing);
   var points=new[]{(35688,5368),(35640,5400),(35496,5416),(34456,6200)};
   foreach(var pt in points){
    nav.SetDestination(new SeaDestination(null,pt.Item1,pt.Item2,"西南外海中繼"));
    for(int i=0;i<180;i++){
     if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=70 and <=76){
      if(s.Pending.Text?.Contains("長崎")==true){Y(true);break;}
      Y(false);
     }
     if(s.Pending.Screen==ScreenId.TownSceneView)break;
     if(s.Pending.Screen!=ScreenId.OceanSceneView||nav.SailableDays()<7)throw new InvalidOperationException("寄港前有互動或餘糧不足");
     int x=bs.PlayerFleet.PosX,y=bs.PlayerFleet.PosY; double d=PassMap.PixelDistance(x,y,pt.Item1,pt.Item2);
     if(d<30)break;
     var a=nav.NextAction();if(nav.Destination?.TownId is int rescue)throw new InvalidOperationException("導航另建議救援到 "+w.TownStatics[rescue].Name);
     if(a is SailStep){
      int h=r.Sailing.DirectionTo(x,y,pt.Item1,pt.Item2);
      if(d<125||Enumerable.Range(1,8).All(j=>pass.LevelAtPixel(x+(pt.Item1-x)*j/(int)Math.Max(8,d),y+(pt.Item2-y)*j/(int)Math.Max(8,d))>0))
        a=new SailStep(1,Heading:h);
     }
     SailInput(a);
     if(i==179)throw new InvalidOperationException("未實抵中繼點");
    }
    S($"經可航中繼 {pt}");
    if(s.Pending.Screen==ScreenId.TownSceneView)break;
   }
   if(s.Pending.Screen==ScreenId.OceanSceneView)SailTo(58);
   if(bs.CurrentTown!=58||s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("未真正到長崎");
   Fact("冰海竹藝品回東亞長崎");
   iceActive=false;
   if(bs.Gold<12000||!Held(179))throw new InvalidOperationException("現金／物品前提不足");
   if(args[2] is "icenorth" or "icegates" or "icemarket" or "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
    if(nn!=22325||w.WorldTick!=21961||driver.SignNow()!="786c30792b0a1f28")throw new InvalidOperationException("長崎基準不符");
    stage="長崎碼頭出航前檢查船體";
    A(new EnterFacility(2)); S("長崎維修報價");
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Y(bs.Gold>=17000);
    if(s.Pending.Screen==ScreenId.ShipyardMenu)A(new SelectShipyardMenu(5));
    Fact("長崎檢查維修");
    bool blocked=w.Towns[57].ForceShares.Any(f=>f.ForceId<24&&f.SharePercent==100&&w.Forces[Math.Min(3,(int)f.ForceId)].DiplomaticStates[Math.Max(3,(int)f.ForceId)]==2);
    if(!blocked){
     SailTo(57,(34024,6232),(33960,6152),(33976,6072));
     stage="京城王宮簽最低合約";
     long cg=bs.Gold;
     if(r.Town.GetPlayerShare(57)==0){
      A(new EnterFacility(6));var contract=s.Pending.MenuOptions?.FirstOrDefault(x=>x.Text=="合約");
      if(contract!=null){
       A(new ChooseMenuItem(contract.Index));
       if(s.Pending.Kind==PendingKind.Amount){int fee=s.Pending.MinAmount; A(new CommercialInvest(bs.Gold-fee>=12000?fee:0));}
      }
      if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));
     }
     Fact($"京城實持股 {r.Town.GetPlayerShare(57)}%，實付{cg-bs.Gold}，仍持#179={Held(179)}");
     if(!Held(169)&&r.Guild.StockOf(57).Contains(169)&&bs.Gold>14500)BuyItem(169);
    }
    if(bs.Gold<12000)throw new InvalidOperationException("未留12k週轉");
    SailTo(54,(33976,6088),(33560,6600));
    if(!Held(170)&&r.Guild.StockOf(54).Contains(170)&&bs.Gold>14500)BuyItem(170);
    A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
    Fact($"杭州中繼：E144={s.EventRecordState(144).Completed}、#169={Held(169)}、#170={Held(170)}、#179={Held(179)}、#186={Held(186)}");
    if(args[2] is "icegates" or "icemarket" or "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
     if(nn!=23521||w.WorldTick!=23169||driver.SignNow()!="6d3afd5015efc628")throw new InvalidOperationException("杭州 E144 基準不符");
     void TavernEntry(){A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));}
     void GateChoice(string label){
      var match=s.Pending.MenuOptions?.FirstOrDefault(k=>k.Text.Contains(label))??throw new InvalidOperationException("未出現原可見選項: "+label);
      A(new ChooseMenuItem(match.Index));
     }
     int Inf()=>w.Forces[3].SeaAreaInfluence[5];
     long priorTradeGold=bs.Gold;
     TradeEast(57,false,true,1);
     Console.WriteLine($"杭→京貨行實扣 {priorTradeGold-bs.Gold}");
     SailTo(57,(33560,6600),(33976,6088));
     TavernEntry();
     Fact($"京城酒館 E145={s.EventRecordState(145).Completed}");
     if(!s.EventRecordState(145).Completed)throw new InvalidOperationException("京城未真觸發E145");
     stage="京城城門走小路";
     int beforeGate=Inf();
     A(new EnterFacility(11));GateChoice("暫且前進");GateChoice("尋找小路");
     Fact($"京城第一城門 E294={s.EventRecordState(294).Completed} E64={s.EventRecordState(64).Completed} 勢力{beforeGate}→{Inf()}");
     if(!s.EventRecordState(294).Completed)throw new InvalidOperationException("京城城門未完成");
     if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("京城城門後尚未回街");
     priorTradeGold=bs.Gold;
     TradeEast(54,true,true,1);
     Console.WriteLine($"京城聯單淨現金 {bs.Gold-priorTradeGold}");
     SailTo(54,(33976,6088),(33560,6600));
     priorTradeGold=bs.Gold;
     TradeEast(57,true,false,1);
     Console.WriteLine($"杭州賣出實收 {bs.Gold-priorTradeGold}");
     TavernEntry();Fact($"杭州酒館 E146={s.EventRecordState(146).Completed}");
     TavernEntry();Fact($"杭州酒館 E285={s.EventRecordState(285).Completed}");
     if(!s.EventRecordState(146).Completed||!s.EventRecordState(285).Completed)throw new InvalidOperationException("杭州城門前置缺");
     stage="杭州城門探索紫禁城";
     beforeGate=Inf();
     A(new EnterFacility(11));
     if(s.Pending.MenuOptions?.Any(q=>q.Text.Contains("趕走"))==true)GateChoice("趕走");
     Fact($"杭州第二城門 E284={s.EventRecordState(284).Completed} 勢力{beforeGate}→{Inf()}");
     if(!s.EventRecordState(284).Completed)throw new InvalidOperationException("杭州城門未完成");
     if(args[2] is "icemarket" or "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
      if(nn!=25240||w.WorldTick!=24790||driver.SignNow()!="6d375e78d71902b9")throw new InvalidOperationException("兩城門錨不同");
      econNow=true;
      void MarketLoop(string plan,int hold) {
       if(!Held(142)||!Held(179)||bs.Gold<12000||w.Forces[3].DiplomaticStates[17]!=0)throw new InvalidOperationException("營運前提不符");
       long g=bs.Gold,t=w.WorldTick;int rival=w.Forces[17].SeaAreaInfluence[5];long start,end;
       TradeEast(55,false,true,hold);start=w.WorldTick; SailTo(55);end=w.WorldTick;
       TradeEast(54,true,true,hold);long t2=w.WorldTick;SailTo(54);long end2=w.WorldTick;
       TradeEast(55,true,false,hold);
       Fact($"ECON {plan} 真實淨現金={bs.Gold-g}；總刻={w.WorldTick-t}；航海刻={end-start+end2-t2}；來島國力{rival}→{w.Forces[17].SeaAreaInfluence[5]}；艙{hold}；留底{bs.Gold}");
       if(bs.Gold<=g||bs.Gold<12000)throw new InvalidOperationException("這一輪未止血，保留資金，不盲跑");
      }
      stage="杭州船廠：兩物資艙還成貨艙";
      long modGold=bs.Gold,modTick=w.WorldTick;
      A(new EnterFacility(2));if(s.Pending.MsgId==947)Y(bs.Gold>=16000);
      if(s.Pending.Screen!=ScreenId.ShipyardMenu)throw new InvalidOperationException("杭州不提供合法改艙");
      A(new SelectShipyardMenu(3));
      for(int ix=0;ix<2;ix++){
       A(new SelectShipSlot(ix));
       if(s.Pending.Remodel?.Rooms[10]!=9)throw new InvalidOperationException("物資艙不是預期形狀");
       A(new RemodelAction(10));
       if(s.Pending.Remodel?.Rooms[10]!=10)throw new InvalidOperationException("沒有可見貨艙候選");
       A(new ConfirmRemodel());S("還原行情");
       if(s.Pending.Kind==PendingKind.YesNo){if(s.Pending.MsgId!=1467)throw new InvalidOperationException("非預期改造報價");Y(bs.Gold>=18000);}
       if(bs.PlayerShips.ElementAt(ix).RoomTypes[10]!=10)throw new InvalidOperationException("合法改艙未完成");
      }
      A(new SelectShipSlot(-1));A(new SelectShipyardMenu(5));
      Fact($"ECON 五艙改造實付={modGold-bs.Gold}；所耗刻={w.WorldTick-modTick}；總貨艙={bs.PlayerShips.Sum(a=>Math.Min(5,a.RoomTypes.Count(q=>q==10)))}");
      MarketLoop("五艙第一圈",5);
      MarketLoop("五艙第二圈",5);
      if(args[2] is "icee108" or "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
       if(nn!=28502||w.WorldTick!=28342||driver.SignNow()!="407796e40765aa6b")throw new InvalidOperationException("兩輪現金流錨不同");
       int Gap(){
        int my=w.Forces[3].SeaAreaInfluence[5];
        int target=w.Forces.Take(24).Select((f,i)=>(f,i)).Where(q=>q.i!=3).Max(q=>q.f.SeaAreaInfluence[5]+(q.i<3?1:0));
        return Math.Max(0,target-my);
       }
       (int Cost,int Gain,int[] Bags)[] NextOptions(int town,bool military){
        var v=w.Towns[town];int own=r.Town.GetPlayerShare(town);
        if(own<=0||v.ForceShares.Any(q=>q.ForceId<24&&q.ForceId!=3&&q.SharePercent>0))throw new InvalidOperationException("非純空股正股港，不作預測投資");
        int cap=100-own, k=v.EconomyDev+v.MilitaryDev+1000;int unit=Math.Max(1,(military?v.MilitaryDev:v.EconomyDev)/2);
        var cases=new (int Cost,int Gain,int[] Bags)[cap+1];cases[0]=(0,0,[]);
        for(int j=1;j<=cap;j++)for(int n=1;n<=Math.Min(20,j);n++){
         var prior=cases[j-n];int gain=prior.Gain+k*n/2000;
         if(cases[j].Bags==null||gain>cases[j].Gain||(gain==cases[j].Gain&&prior.Bags.Length+1<cases[j].Bags.Length))
          cases[j]=(unit*j,gain,prior.Bags.Append(n).OrderDescending().ToArray());
        }
        return cases;
       }
       (int Cost,int Gain,int[] Q,int[] H)? MakePlan(int gap){
        var cand=from q in NextOptions(55,true) from h in NextOptions(54,false)
                 where q.Gain+h.Gain>=gap
                 orderby (q.Bags.Length+h.Bags.Length)+(q.Cost+h.Cost)/500.0
                 select (q.Cost+h.Cost,q.Gain+h.Gain,q.Bags,h.Bags);
        return cand.FirstOrDefault() is var x&&x.Item3!=null?x:null;
       }
       void Invest(int town,bool mil,int[] batches){
        if(batches.Length==0)return;
        stage=$"正常投資 {w.TownStatics[town].Name}";
        A(new EnterFacility(mil?6:1));
        foreach(int n in batches){
         int my=w.Forces[3].SeaAreaInfluence[5],share=r.Town.GetPlayerShare(town);long gold=bs.Gold;
         if(mil)A(new ChooseMenuItem(1));else A(new SelectTradeMenu(1));
         if(s.Pending.Kind!=PendingKind.Amount)throw new InvalidOperationException("未見合法投資金額格");
         int amount=s.Pending.MinAmount*n;
         if(bs.Gold-amount<12000||amount>s.Pending.MaxAmount){A(new CommercialInvest(0));throw new InvalidOperationException("真報價超過保留現金，不再付款");}
         A(new CommercialInvest(amount));
         Console.WriteLine($"TRUEINV T{town} 金{gold-bs.Gold} 股{share}→{r.Town.GetPlayerShare(town)} 勢力{my}→{w.Forces[3].SeaAreaInfluence[5]}");
         if(r.Town.GetPlayerShare(town)<=share)throw new InvalidOperationException("付款後未提升持股，不重複購買");
        }
        if(mil)A(new ChooseMenuItem(7));else A(new SelectTradeMenu(3));
       }
       economyTack=true;
       int cycles=0;
       for(;;){
        var p=MakePlan(Gap()+8)??throw new InvalidOperationException("和平兩港空股無法補缺");
        Console.WriteLine($"PLAN t={w.WorldTick} gold={bs.Gold} gap={Gap()} cost={p.Cost} pts={p.Gain} Q={string.Join(',',p.Q)} H={string.Join(',',p.H)}");
        if(bs.Gold>=12000+p.Cost+1800)break;
        if(cycles++==4)throw new InvalidOperationException("新四個真交易圈還未達安全付款門檻，不先掏空");
        MarketLoop($"五艙動態補本{cycles}",5);
       }
       if(Gap()>0){
        purchaseLeg=true;
        TradeEast(55,false,true,5);
        SailTo(55);
        TradeEast(54,true,true,5);
        var p=MakePlan(Gap()+10)??throw new InvalidOperationException("泉州實價無法補缺");
        Console.WriteLine($"QUANZHOU plan {bs.Gold} gap{Gap()} cost{p.Cost}");
        if(bs.Gold<p.Cost+12000)throw new InvalidOperationException("未達兩城買滿所需，保本金");
        Invest(55,true,p.Q);
        purchaseLeg=false;
        SailTo(54);
        TradeEast(55,true,false,5);
        var direct=NextOptions(54,false).Where(a=>a.Gain>=Gap()).FirstOrDefault();
        if(Gap()>0&&direct.Bags==null)throw new InvalidOperationException("杭州空股已不足，勿做空投資");
        if(Gap()>0)Invest(54,false,direct.Bags);
       }
       Fact($"E108前真實榜差={Gap()} #179={Held(179)}");
       if(Gap()!=0||w.Forces[3].DiplomaticStates[17]!=0)throw new InvalidOperationException("門檻尚未達，勿算E108");
       stage="杭州公會武經總要";
       A(new EnterFacility(5));if(s.Pending.Screen==ScreenId.GuildMenu)A(new SelectGuildMenu(5));
       Fact($"杭州E108={s.EventRecordState(108).Completed} #186={Held(186)} #179={Held(179)}");
       if(!Held(186)||!s.EventRecordState(108).Completed)throw new InvalidOperationException("榜首後未真持186");
       if(args[2] is "proof153" or "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
        if(nn!=32682||w.WorldTick!=32977||driver.SignNow()!="4cf8e0439cf1d182")throw new InvalidOperationException("E108前綴不同");
        stage="杭州碼頭：組合武經總要與竹藝品";
        A(new EnterFacility(3));if(s.Pending.MsgId==54)Y(true);
        Fact($"杭州E109={s.EventRecordState(109).Completed} #160={Held(160)} #179={Held(179)} #186={Held(186)}");
        if(!Held(160)||!s.EventRecordState(109).Completed||Held(179)||Held(186))throw new InvalidOperationException("未正常組合 #160");
        A(new OpenInfo());A(new ChooseMenuItem(5));A(new PanelOp(PanelOpKind.Tab,5));A(new PanelOp(PanelOpKind.Pick,160));A(new PanelOp(PanelOpKind.UseItem));
        var picture=(s.Pending.Panel as ItemDetailPanel)?.HegemonyMap??throw new InvalidOperationException("未顯示原版羊皮紙");
        int tile=Uw4.Data.Uw4Constants.MAP_TILE_PIXELS;
        var tbl=r.Sailing.Tables;var matches=new List<(int X,int Y)>();
        // Only use the 64x80 land silhouette displayed to the player; match it to the Sea Area coast chart.
        bool Match(int tx,int ty,int stride){
         for(int y=0;y<picture.Height;y+=stride)for(int x=0;x<picture.Width;x+=stride)
          if((tbl.CellClass(tx-picture.Width/2+x,ty-picture.Height/2+y)==2)!=picture.IsLand(x,y))return false;
         return true;
        }
        for(int ty=4600/tile;ty<9000/tile;ty++)for(int tx=31600/tile;tx<38300/tile;tx++)
         if(Match(tx,ty,5)&&Match(tx,ty,1))matches.Add((tx*tile+tile/2,ty*tile+tile/2));
        Console.WriteLine($"VISIBLEMAP {picture.Width}×{picture.Height} cross inferred {string.Join(";",matches)}");
        if(matches.Count!=1)throw new InvalidOperationException("公開羊皮紙比對結果非唯一，不使用隱藏寶物座標");
        var mapCross=matches.Single();var proofMap=PassMap.Shared(r.Sailing);int rad=r.SeaSearch.Radius();
        var spots=(from ox in Enumerable.Range(-5,11) from oy in Enumerable.Range(-5,11)
           let x=mapCross.X+ox*4 let y=mapCross.Y+oy*4
           let dist=Math.Sqrt(ox*ox+oy*oy)*4
           where dist<rad-12&&proofMap.LevelAtPixel(x,y)>0
           let route=proofMap.FindPath(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,x,y)
           where route!=null&&route.Count>0
           orderby dist,PassMap.PixelDistance(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,x,y)
           select (x,y,dist)).Take(1).ToArray();
        if(spots.Length!=1)throw new InvalidOperationException("叉號旁沒有公開海圖可達的探查點");
        var pt=spots.Single();Console.WriteLine($"VISIBLE approach=({pt.x},{pt.y}), delta={pt.dist:F0}, radius{rad}");
        A(new PanelOp(PanelOpKind.Close));A(new PanelOp(PanelOpKind.Close));A(new PanelOp(PanelOpKind.Close));
        A(new ChooseMenuItem(7));
        if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));
        stage="找證前先安全從泉州與澳門補給";
        purchaseLeg=true;observedSafeManual=false;SailTo(55);purchaseLeg=false;
        SailTo(56);Fact("持圖真到澳門安全補給港");
        economyTack=false;
        if(s.Pending.Screen==ScreenId.PierMenu||s.Pending.Screen==ScreenId.TownSceneView){
         if(s.Pending.Screen==ScreenId.TownSceneView){A(new EnterFacility(3));if(s.Pending.MsgId==54)Y(true);}
         A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
         A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));
        }
        stage="公開地圖找東亞證：沿岸正常航海";dest=-1;iceActive=true;iceTrim=0;lastIceTrim=-200;
        nav.SetDestination(new SeaDestination(null,pt.x,pt.y,"地圖交叉記號岸邊"));
        for(int i=0;i<220&&PassMap.PixelDistance(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,mapCross.X,mapCross.Y)>=rad-12;i++){
         if(s.Pending.Kind==PendingKind.YesNo&&(s.Pending.MsgId==99||s.Pending.MsgId is >=70 and <=76)){Y(false);continue;}
         if(s.Pending.Screen!=ScreenId.OceanSceneView||nav.SailableDays()<6)throw new InvalidOperationException("抵地圖叉號前有互動或距離超限");
         var act=nav.NextAction();if(nav.Destination?.TownId!=null)throw new InvalidOperationException("改救援港，停止專項探圖");
         SailInput(act);
        }
        if(PassMap.PixelDistance(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,mapCross.X,mapCross.Y)>=rad-12)throw new InvalidOperationException("仍未進自公開圖確立的安全探索半徑");
        A(new ToggleAnchor(true));
        stage="停船，正常探索並閱讀證物卡";
        A(new OpenExplore());
        if(s.Pending.Kind!=PendingKind.YesNo)throw new InvalidOperationException("並無可見搜尋問句");
        Step(new TrialOp(TrialOpKind.YesNo,null,true,stage,"確認搜尋","正常"));
        for(int j=0;j<40;j++){
         if(s.Screen.FoundItem is { } found){
          Console.WriteLine($"FOUND CARD BEFORE CLOSE id={found.ItemId} {found.Name} held={Held(found.ItemId)} n={nn} t={w.WorldTick}");
          Step(new TrialOp(TrialOpKind.Submit,new AdvanceDialog(),false,stage,"看完並關閉證物卡","正常"));Drain();break;
         }
         if(s.Pending.Kind==PendingKind.EventDialog)Step(new TrialOp(TrialOpKind.Submit,new AdvanceDialog(),false,stage,"閱讀搜尋對話","正常"));
         else if(s.Screen.Dialogs.Count>0)Step(new TrialOp(TrialOpKind.Dismiss,null,false,stage,"閱讀搜尋訊息","正常"));
         else break;
        }
        Fact($"東亞證實持 #153={Held(153)} #160={Held(160)}");
        if(!Held(153))throw new InvalidOperationException("公開首次探索未取得指定證，不盲重複");
        if(args[2] is "west153" or "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
         if(nn!=34474||w.WorldTick!=34702||driver.SignNow()!="2a245f55d5d46edc")throw new InvalidOperationException("一證基準不同");
         if(!Held(142))throw new InvalidOperationException("已失去送禮用#142");
         stage="東亞證後，解錨返澳門合法補給";
         A(new ToggleAnchor(false));iceActive=false;economyTack=false;
         southTrim.Clear();SailTo(56);
         bool TryTradeTo(int next){
          if(r.Town.GetPlayerShare(bs.CurrentTown)<=0||r.Town.GetPlayerShare(next)<=0||bs.Gold<=17500)return false;
          bool good=Enumerable.Range(0,5).Any(i=>{
           int here=bs.CurrentTown,c=r.Specialty.GetSpecialtyCommodity(here,i,true),g=r.Specialty.GetSpecialtyGrade(here,i);
           return c is >=0 and <106&&r.Cart.GetBuyQuota(here,i)>0&&r.Prices.GetSellPrice(next,c,g)>r.Prices.GetBuyPrice(here,c,g)+500;
          });
          if(good){econNow=true;TradeEast(next,false,true,3);econNow=false;}
          return good;
         }
         void SafeSail(int next,params (int X,int Y)[] mids){
          if(bs.Gold<12000||!Held(153))throw new InvalidOperationException("未守本金或東亞證");
          bool enemy=w.Towns[next].ForceShares.Any(f=>f.ForceId<24&&f.SharePercent==100&&w.Forces[Math.Min((int)f.ForceId,3)].DiplomaticStates[Math.Max((int)f.ForceId,3)]==2);
          if(enemy)throw new InvalidOperationException("目的港敵獨佔，不冒進");
          bool cargo=TryTradeTo(next);
          SailTo(next,mids);
          if(cargo){TradeEast(56,true,false,1);}
          Fact("一證後真停"+w.TownStatics[next].Name);
         }
         foreach(int t in new[]{81,47,80,44,42})SafeSail(t);
         if(!Held(142))throw new InvalidOperationException("進送禮前碗不在");
         stage="卡利亥特正常酒館送黑琉璃碗";
         A(new EnterFacility(4));
         for(int i=0;i<2&&s.Pending.Screen==ScreenId.TavernMenu&&Held(142);i++){
          A(new SelectTavernMenu(0));
          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==64)Y(true);
          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==991){Console.WriteLine("真送禮可見確認："+s.Pending.Text);Y(true);}
         }
         if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
         Fact($"卡利亥特真送禮 #142={Held(142)} 女侍TalkMark={w.Persons[226].TalkMark} E116={s.EventRecordState(116).Completed}");
         if(Held(142)||w.Persons[226].TalkMark!=2)throw new InvalidOperationException("兩次正常對話未證送禮");
         SafeSail(43);
         if(nn!=39222||w.WorldTick!=39323||driver.SignNow()!="d2485990192e924b")throw new InvalidOperationException("哥亞合法錨不同");
         Rest(2);iceActive=true;iceTrim=0;lastIceTrim=-200;
         SafeSail(77,(28168,8312));
         if(nav.SailableDays()<8&&bs.Gold<13000)throw new InvalidOperationException("喀拉蚩補給前未保安全本金");
         Rest(1);iceTrim=0;lastIceTrim=-200;
         SafeSail(40,(27800,7720));
         iceTrim=0;lastIceTrim=-200;
         SafeSail(41,(26328,7144));
         iceTrim=0;lastIceTrim=-200;
         SafeSail(38,(26248,7048),(26104,7096),(25736,7048),(25528,6896),(25496,6760));
         iceActive=false;
         A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
         Fact($"巴斯拉E129={s.EventRecordState(129).Completed} 阿爾20加入={w.Persons[20].ForceId==3}");
         if(!s.EventRecordState(129).Completed||w.Persons[20].ForceId!=3)throw new InvalidOperationException("實到巴斯拉但未招阿爾");
         if(args[2] is "africa153" or "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
          if(nn!=41299||w.WorldTick!=41404||driver.SignNow()!="01d0a6242660d2d7")throw new InvalidOperationException("巴斯拉 E129 前綴不同");
          void AfricaLeg(int town,params (int X,int Y)[] mids){
           if(w.Forces[3].DiplomaticStates[13]==2)throw new InvalidOperationException("東行同盟已成敵，禁止不檢查直航");
           iceActive=true;iceTrim=0;lastIceTrim=-200;
           SafeSail(town,mids);
           if(nav.SailableDays()<10||bs.PlayerFleet.Fatigue>32)Rest(1);
          }
          AfricaLeg(41,(25496,6760),(25528,6896),(25736,7048),(26104,7096),(26248,7048));
          if(nn!=42053||w.WorldTick!=42138||bs.CurrentTown!=41)throw new InvalidOperationException("荷姆玆前綴不同");
          // Open chart detour east of the pirate's Muscat port lane.
          AfricaLeg(76,(26328,7144),(26640,7216),(26960,7460),(26976,7616),(26744,7920),(26296,8248));
          AfricaLeg(37,(26040,8648),(25320,9544),(25112,9752));
          Fact("AFRICA FIRST 摩加迪休正常入港");
          if(nn!=43634||w.WorldTick!=43681||driver.SignNow()!="65a351ac1dda6e38"||!s.EventRecordState(47).Completed)throw new InvalidOperationException("摩加迪休E47基準不同");
          AfricaLeg(74,(25240,9950),(25240,10200),(25180,10780),(25080,11208),(25064,11720));
          Fact($"AFRICA MAD 真停馬達加斯加 #153={Held(153)} 非洲勢力={w.Forces[3].SeaAreaInfluence[2]} 對F12={w.Forces[3].DiplomaticStates[12]}");
          if(bs.CurrentTown!=74)throw new InvalidOperationException("馬達加斯加中繼尚未抵達");
          if(args[2] is "moz153" or "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
           if(nn!=44977||w.WorldTick!=45022||driver.SignNow()!="a65445613cd79766")throw new InvalidOperationException("馬達加斯加前綴不同");
           AfricaLeg(36,(24920,11768),(24568,11624));
           if(w.Towns[36].ForceShares.Any(q=>q.ForceId==12&&q.SharePercent==100))throw new InvalidOperationException("敵港轉獨占不續改裝");
           stage="莫三比克正常船廠重新分配物資";
           A(new EnterFacility(2));if(s.Pending.MsgId==947){S("真修船報價");Y(bs.Gold>=18000);}
           if(s.Pending.Screen!=ScreenId.ShipyardMenu)throw new InvalidOperationException("莫三比克船廠未開");
           A(new SelectShipyardMenu(3));
           long refitGold=bs.Gold,refitTick=w.WorldTick;
           for(int i=0;i<2;i++){
            A(new SelectShipSlot(i));
            if(s.Pending.Remodel?.Rooms[10]!=10)throw new InvalidOperationException("船廠未見預期貨艙");
            for(int j=0;j<4&&s.Pending.Remodel?.Rooms[10]!=9;j++)A(new RemodelAction(10));
            if(s.Pending.Remodel?.Rooms[10]!=9)throw new InvalidOperationException("貨艙不能改成物資艙");
            A(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo){S("真改裝報價");Y(bs.Gold>=18000);}
            if(bs.PlayerShips.ElementAt(i).RoomTypes[10]!=9)throw new InvalidOperationException("改裝未生效");
           }
           A(new SelectShipSlot(-1));A(new SelectShipyardMenu(5));
           Console.WriteLine($"MOZ REFIT 實金{refitGold-bs.Gold} 實刻{w.WorldTick-refitTick}");
           stage="莫三比克滿補四十八日";
           A(new EnterFacility(3));S("真滿補報價");if(s.Pending.MsgId==54)Y(true);
           if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));
           Fact($"AFRICA MOZ 真補給 {nav.SailableDays()}日");
           if(nav.SailableDays()<48||bs.Gold<12000)throw new InvalidOperationException("未安全滿補，不跨");
           if(args[2] is "mozCape" or "stGeorge" or "havana153" or "veracruz153"){
            if(nn!=45491||w.WorldTick!=45684||driver.SignNow()!="3c0c45b1c49ad4ab")throw new InvalidOperationException("莫三比克滿補前綴不同");
            stage="渡航準備：只把僚艦設為必要數，旗艦原樣";
            A(new OpenCrewAlloc());
            var row=s.Screen.CrewAlloc!.Rows[1];var flag=s.Screen.CrewAlloc!.Rows[0];
            if(row.ReqCrew!=15||row.Count!=57||flag.Count!=57)throw new InvalidOperationException("僚艦必要數真面板不同");
            // Exact payload from FacilityLayer.Crew.cs's visible 「必要數」 button for this one row.
            A(new AdjustCrewAlloc(1,row.ReqCrew));A(new ConfirmCrewAlloc());
            if(s.Pending.MsgId==77)Y(true);
            Fact("正式旗艦57、僚艦必要15");
            if(bs.PlayerShips.First().SailorCount!=57||bs.PlayerShips.Last().SailorCount!=15||nav.SailableDays()<76)
             throw new InvalidOperationException("真續航未達76日，不出發");
            AfricaLeg(35,(24472,12376),(24040,12920),(23208,13640),(23016,13768),(22776,13832),(22184,13896),(22120,13880));
            Fact($"AFRICA CAPE 正常實靠開普敦 #153={Held(153)}");
            if(args[2] is "stGeorge" or "havana153" or "veracruz153"){
             if(nn!=47923||w.WorldTick!=48107||driver.SignNow()!="ef08b22c94ee3ee0")throw new InvalidOperationException("開普敦中繼前綴不同");
             stage="開普敦碼頭合法補滿";
             A(new EnterFacility(3));if(s.Pending.MsgId==54)Y(true);
             if(nav.SailableDays()<73||bs.Gold<12000)throw new InvalidOperationException("西岸未合法全補");
             Fact("開普敦真滿補後出港");
             A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
             A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));
             ReachVillage("卡里比布",21616,12560,(22008,13832),(21640,13000),(21576,12664),(21576,12584));
             int beforeVillage=nav.SailableDays();
             if(beforeVillage<30)VillageOption("補給");
             if(s.Pending.MenuOptions?.Any(q=>q.Text.Contains("修理船"))==true)VillageOption("修理船");
             Fact($"卡里比布真停選擇餘糧{beforeVillage}→{nav.SailableDays()}合法修船");
             VillageOption("出港");
             AfricaLeg(33,(21272,12008),(21304,11208));
             AfricaLeg(73);
             AfricaLeg(29,(20776,9976),(20776,9896));
             stage="聖喬治碼頭 E140 正常邀船木工";
             A(new EnterFacility(3));if(s.Pending.MsgId==54)Y(true);
             var invited=s.Pending.MenuOptions?.FirstOrDefault(q=>q.Text=="拜託");
             if(invited!=null)A(new ChooseMenuItem(invited.Index));
             if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));
             Fact($"聖喬治E140={s.EventRecordState(140).Completed} 船木工26加入={w.Persons[26].ForceId==3} #153={Held(153)}");
             if(!s.EventRecordState(140).Completed||w.Persons[26].ForceId!=3)throw new InvalidOperationException("未真招船木工");
             if(args[2] is "havana153" or "veracruz153"){
              if(nn!=49729||w.WorldTick!=49892||driver.SignNow()!="722eca35d173d095")throw new InvalidOperationException("聖喬治前綴不同");
              if(s.Pending.MsgId!=54)throw new InvalidOperationException("沒見169金正式補給");
              Y(true);if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));
              if(nav.SailableDays()<76||bs.Gold<12000)throw new InvalidOperationException("聖喬治未有76日糧");
              AfricaLeg(32,(20392,9320),(19768,9496),(19144,9544),(19064,9512),(18968,9448),(18584,9192),(18056,8664));
              stage="綠角長途海航前在正常旅館休養";
              Rest(12);Fact("綠角真休養後才跨洋");
              if(bs.PlayerFleet.Fatigue>8)throw new InvalidOperationException("正常旅館疲勞仍高於8，不出發");
              AfricaLeg(71,(16136,8776),(14216,9320));
              AfricaLeg(63,(12760,8040),(12744,7976),(12696,7928));
              AfricaLeg(61,(11464,7416),(10856,7400));
              Fact($"HAVANA E63={s.EventRecordState(63).Completed} 查理21加入={w.Persons[21].ForceId==3} #153={Held(153)}");
              if(!s.EventRecordState(63).Completed||w.Persons[21].ForceId!=3)throw new InvalidOperationException("未有哈瓦那查理");
              if(args[2]=="veracruz153"){
               if(nn!=56094||w.WorldTick!=56488||driver.SignNow()!="659ef4c6f0c8fd0c")throw new InvalidOperationException("哈瓦那可核前綴不同");
               bool CanSign(int t)=>w.Towns[t].ForceShares.Sum(x=>(int)x.SharePercent)<100;
               bool SignAtCurrent(){
                int t=bs.CurrentTown;
                if(r.Town.GetPlayerShare(t)>0)return true;
                if(!CanSign(t))return false;
                stage=$"總督府正常簽1% {w.TownStatics[t].Name}";
                long g=bs.Gold;int legalOffice=r.Town.IsFacilityOpen(t,6)?6:7;if(!r.Town.IsFacilityOpen(t,legalOffice))return false;A(new EnterFacility(legalOffice));
                var opt=s.Pending.MenuOptions?.FirstOrDefault(x=>x.Text=="合約");
                if(opt!=null){A(new ChooseMenuItem(opt.Index));if(s.Pending.Kind==PendingKind.Amount){int fee=s.Pending.MinAmount;A(new CommercialInvest(bs.Gold-fee>=17000?fee:0));}}
                if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));
                Fact($"新大陸{w.TownStatics[t].Name}實持股{r.Town.GetPlayerShare(t)}%，簽約實付{g-bs.Gold}");
                return r.Town.GetPlayerShare(t)>0;
               }
               long newStart=bs.Gold;int actualLots=0;
               bool tradeReady=CanSign(66)&&CanSign(65)&&bs.Gold>=23000;
               if(tradeReady){
                AfricaLeg(66);
                if(SignAtCurrent()){
                 int from=66,to=65;
                 stage="美利達少量高價差貨，只買公開配額";
                 var lots=Enumerable.Range(0,5).Select(i=>(slot:i,id:r.Specialty.GetSpecialtyCommodity(from,i,true),g:r.Specialty.GetSpecialtyGrade(from,i))).Where(x=>x.id>=0&&x.id<106).Select(x=>(x.slot,x.id,buy:r.Prices.GetBuyPrice(from,x.id,x.g),sell:r.Prices.GetSellPrice(to,x.id,x.g))).Where(x=>x.sell>x.buy).OrderByDescending(x=>x.sell-x.buy).ToArray();
                 A(new EnterFacility(1));A(new SelectTradeMenu(0));
                 foreach(var l in lots){
                  int meridaRow=Array.FindIndex(w.TradeCart.OfferRows,x=>x.SlotIndex==l.slot&&x.RemainingBuyable>0);
                  if(meridaRow<0||actualLots>=3||bs.Gold-w.TradeCart.TotalExpense-l.buy<17000)continue;
                  A(new SelectShip(actualLots<bs.PlayerShips.First().RoomTypes.Count(k=>k==10)?0:1));var prev=w.TradeCart.TotalExpense;A(new BuySpecialty(meridaRow));
                  if(w.TradeCart.TotalExpense>prev){actualLots++;Console.WriteLine($"TRADE BUY #{l.id} +{w.TradeCart.TotalExpense-prev}");}
                 }
                 A(new ConfirmTrade());if(s.Pending.Kind==PendingKind.YesNo)Y(true);
                 if(s.Pending.Screen==ScreenId.TradeMenu)A(new SelectTradeMenu(3));
                }
               }
               AfricaLeg(65);
               stage="委拉克路斯正常公會買 #172";
               BuyItem(172);
               if(Held(172)&&actualLots>0&&SignAtCurrent())TradeEast(66,true,false);
               Fact($"VERACRUZ #172={Held(172)} 實貨{actualLots} 淨額{bs.Gold-newStart} F18={w.Forces[3].DiplomaticStates[18]} F19={w.Forces[3].DiplomaticStates[19]}");
               if(w.Forces[3].DiplomaticStates[19]!=0||bs.Gold<12000||!Held(172))throw new InvalidOperationException("和平、12k本金或正常公會地圖缺其一，不硬推");
               if(nn!=57268||w.WorldTick!=57656||driver.SignNow()!="863bec547b6231b6")throw new InvalidOperationException("委拉克路斯已核真前綴不同");
               // T70 雙向紙估毛額不足付航時；沿已驗水路直接返東。
               AfricaLeg(61,(10216,7464));
               AfricaLeg(63,(11464,7416));
               AfricaLeg(71,(12696,7928),(12744,7976),(12760,8040));
               stage="卡恩內返洲前真休養、準備補給";
               Rest(12);
               A(new EnterFacility(3));if(s.Pending.MsgId==54)Y(true);if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));
               if(bs.PlayerFleet.Fatigue>8||nav.SailableDays()<76||bs.Gold<12000)throw new InvalidOperationException("疲勞、續航或本金未達，不跨洋");
               Fact("卡恩內真滿補起航");
               if(nn!=59553||w.WorldTick!=60103||driver.SignNow()!="fbd75cd88178b873")throw new InvalidOperationException("卡恩內真整備盤不同");
               var launch=w.WorldTick;
               AfricaLeg(32,(14216,9320),(16136,8776));
               Fact($"綠角正常抵達，含休息{w.WorldTick-launch}刻，#172={Held(172)},#153={Held(153)}");
               if(!Held(172)||!Held(153)||bs.CurrentTown!=32||s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("綠角目標未成立");

              }

             }
            }
           }
          }
         }
        }
       }
      }
     }
    }
   }
   if(args[2]=="icehang"){
   SailTo(54);
   if(!Held(170)&&r.Guild.StockOf(54).Contains(170)&&bs.Gold>14500)BuyItem(170);
   A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
   Fact($"杭州中繼：E144={s.EventRecordState(144).Completed}、#170={Held(170)}、#179={Held(179)}、#186={Held(186)}");
   }
  }
 }
 }

}

}
}


}catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}
bool reached=args.Contains("veracruz153")?bs.CurrentTown==32&&Held(172)&&Held(153):args.Contains("havana153")?bs.CurrentTown==61&&w.Persons[21].ForceId==3:args.Contains("stGeorge")?bs.CurrentTown==29&&w.Persons[26].ForceId==3:args.Contains("mozCape")?bs.CurrentTown==35&&s.Pending.Screen==ScreenId.TownSceneView:args.Contains("moz153")?bs.CurrentTown==36&&nav.SailableDays()>=48:args.Contains("africa153")?bs.CurrentTown==74&&s.Pending.Screen==ScreenId.TownSceneView:args.Contains("west153")?!Held(142)&&w.Persons[20].ForceId==3:args.Contains("proof153")?Held(153):args.Contains("icegates")?s.EventRecordState(284).Completed&&s.EventRecordState(294).Completed:args.Contains("icenorth")?bs.CurrentTown==54&&s.Pending.Screen==ScreenId.TownSceneView:args.Contains("icenaga")?bs.CurrentTown==58&&s.Pending.Screen==ScreenId.TownSceneView:args.Contains("icehang")?bs.CurrentTown==54&&s.Pending.Screen==ScreenId.TownSceneView:args.Contains("ice")||args.Contains("iceback")?Held(179)&&s.EventRecordState(305).Completed:Held(142)&&(args.Contains("anchor")?bs.CurrentTown==54:args.Contains("return")?s.EventRecordState(96).Completed:args.Contains("calicut")?Held(171):s.EventRecordState(281).Completed);
tape.End(new TapeEnd{Stop=Environment.ExitCode==0?(args.Contains("veracruz153")?"未完賽：正常返跨大西洋、實泊綠角":(args.Contains("havana153")||args.Contains("veracruz153"))?"未完賽：哈瓦那E63查理入隊":args.Contains("stGeorge")?"未完賽：聖喬治 E140 船木工入隊":args.Contains("mozCape")?"未完賽：48日安全過好望角":args.Contains("moz153")?"未完賽：莫三比克合法改艙補給":args.Contains("africa153")?"未完賽：馬達加斯加非洲中繼":args.Contains("west153")?"未完賽：卡利送禮及巴斯拉阿爾":args.Contains("proof153")?"未完賽：正式取得東亞證#153":args.Contains("icee108")?"未完賽：和平取得E108/#186":args.Contains("icemarket")?"未完賽：杭州泉州實現現金流":args.Contains("icegates")?"未完賽：京城杭州兩城門":args.Contains("icenorth")?"未完賽：冰海北繞京城返杭州":args.Contains("icenaga")?"未完賽：冰海帶#179返長崎":args.Contains("icehang")?"未完賽：冰海帶#179返杭州":args.Contains("anchor")?"未完賽：低頻杭州安全停泊":args.Contains("iceback")?"未完賽：低頻 #179 安全回北海道":args.Contains("ice")?"未完賽：低頻科爾夫 E305/#179 已取及補給":args.Contains("return")?"未完賽：低頻大阪 E96 已核對":args.Contains("calicut")?"未完賽：低頻卡利亥特 #171 已持":"未完賽：低頻澳門劇情及南行中繼"):"未完賽：路線中斷",Ops=driver.Ops,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
Console.WriteLine($"FINAL {driver.Ops} {w.WorldTick} {reached} {head.DataFingerprint}");
