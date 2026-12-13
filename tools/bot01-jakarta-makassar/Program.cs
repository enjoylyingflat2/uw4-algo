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
string stage="杭州開局";
TapeRecord Step(TrialOp op){
 var before=nn>=19790?bs.PlayerShips.Sum(x=>(int)x.SailorCount):-1;
 var r=driver.Execute(op);
 if(before>=0 &&(bs.PlayerShips.Sum(x=>(int)x.SailorCount)!=before||s.Screen.Dialogs.Count>0))Console.WriteLine($"LOSS n={nn+1} t={bs.World.WorldTick} fat={bs.PlayerFleet.Fatigue} crew={before}->{bs.PlayerShips.Sum(x=>(int)x.SailorCount)} days={new SeaNavigator(bs,bs.Queries,new List<string>()).SailableDays()} dialogs="+string.Join(";",s.Screen.Dialogs.Select(x=>x.Line.MsgId)));
 if(nn>=19790&&nn<22176&&bs.World.WorldTick%48==0)Console.WriteLine($"MOBILE {bs.World.WorldTick} fat={bs.PlayerFleet.Fatigue} n="+string.Join(",",bs.PlayerFleet.MobileShipIds.Where(id=>id<bs.World.MobileShips.Length).Select(id=>bs.World.MobileShips[id].SailorCount))+" w/f="+bs.PlayerShips.Sum(x=>(int)x.Water)+"/"+bs.PlayerShips.Sum(x=>(int)x.Food));
 bs.ObserveExternal(op.Kind.ToString(),r.Ok,r.Reason);
 r.Day=bs.ElapsedDays;
 tape.Write(r); nn++;
 if(r.Ok==false)throw new InvalidOperationException($"#{r.N} {r.Act??r.K}: {r.Reason} ({s.Pending.Screen}/{s.Pending.Kind})");
 return r;
}
void Drain(){
 for(int i=0;i<300;i++){
  if(s.Pending.Kind==PendingKind.EventDialog&&nn>=13539)Console.WriteLine($"PLAY {nn} {new Uw4.Bot.Quest.LiveEventState(s).Playing}");
  if(s.Pending.Kind==PendingKind.EventDialog)Step(new TrialOp(TrialOpKind.Submit,new AdvanceDialog(),false,stage,"閱讀劇情","正常"));
  else if(s.Screen.Dialogs.Count>0)Step(new TrialOp(TrialOpKind.Dismiss,null,false,stage,"閱讀訊息","正常"));
  else return;
 }
 throw new InvalidOperationException("dialog cap");
}
void A(PlayerAction act){
 if(act is SelectAutoSailTarget || act is SailStep { FramePhase: not null })throw new InvalidOperationException("not a legal A input");
 Step(new TrialOp(TrialOpKind.Submit,act,false,stage,act.GetType().Name,"正常"));Drain();
}
var wheels=(from x in Enumerable.Range(-32,65) from y in Enumerable.Range(-32,65) let z=x*x+y*y where z>0&&z<=1024 orderby z descending select (x,y,h:bs.Queries.For(bs.World).Sailing.Atan256(x,y))).DistinctBy(p=>p.h).ToArray();
Console.WriteLine("Angles "+wheels.Length);
var w=bs.World;var r=bs.Queries.For(w);var nav=new SeaNavigator(bs,bs.Queries,new List<string>());
var src=TapeFile.Load(args[2]);
if(src.Head.Hero!=3||src.Head.Seed!=seed||src.Head.Commit!=commit||src.Ops.Count!=18781)throw new Exception("wrong tape");
foreach(var ex in src.Ops){
 var got=driver.Replay(ex,false);
 if(TrialDriver.Compare(ex,got).Detail is {} diff)throw new Exception(diff);
 bs.ObserveExternal(ex.K switch {"a" when ex.Cam==true=>"SeaStep","a"=>"Submit","y"=>"YesNo","c"=>"SeaStep","d"=>"Dismiss",_=>ex.K},got.Ok,got.Reason);
 tape.Write(ex); nn++;
}
void Y(bool yes){Step(new TrialOp(TrialOpKind.YesNo,null,yes,stage,yes?"選是":"選否","正常"));Drain();}
void Status(string name) => Console.WriteLine($"{name} n={nn} t={w.WorldTick} T{bs.CurrentTown} XY={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} gold={bs.Gold} days={nav.SailableDays()} fat={bs.PlayerFleet.Fatigue} crew={string.Join(",",bs.PlayerShips.Select(x=>x.SailorCount))} k={s.Pending.Kind} sc={s.Pending.Screen}/{s.Pending.MsgId} dip16={Dipl()} f16ports="+string.Join(",",Enumerable.Range(0,97).Where(i=>r.Town.GetForceShare(i,16)>0).Select(i=>$"{i}={r.Town.GetForceShare(i,16)}"))+$" ourT83={r.Town.GetPlayerShare(83)} ourSEA={w.Forces[3].SeaAreaInfluence[4]} rs={driver.SignNow()}");
int Dipl()=>w.Forces[3].DiplomaticStates[16];
bool done=false;
try{
 Status("D407起點");
 if(driver.SignNow()!="8f8026b03c7c4279"||bs.CurrentTown!=50||Dipl()!=0)throw new Exception("bad start");
 stage="雅加達出港，沿爪哇北側開放海面往馬加撒";
 A(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54)Y(true);
 if(s.Pending.Screen!=ScreenId.PierMenu)throw new Exception("no pier menu");
 A(new SelectPierMenu(0));
 while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
 A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));
 Status("正常出海");
 var start=w.WorldTick;var crew=bs.PlayerShips.Sum(x=>x.SailorCount);
 bool held=false;int trimSince=-10000;int moves=0, holding=0;int aimX=33256,aimY=10552;int rejects=0;int best=10000;long lastProgress=w.WorldTick;
 for(int p=0;p<3000 && s.Pending.Screen!=ScreenId.TownSceneView;p++){
  if(Dipl()!=0)throw new Exception("neutrality changed");
  if(bs.PlayerShips.Sum(x=>x.SailorCount)<crew||nav.SailableDays()<8||bs.PlayerFleet.Fatigue>70||w.WorldTick-start>1600)throw new Exception("safety budget");
  if(s.Pending.Kind==PendingKind.YesNo){
   if(s.Pending.MsgId==99 || (s.Pending.MsgId is >=70 and <=76 && s.Pending.Text?.Contains("馬加撒")!=true)){
    if(++rejects>2)throw new Exception("unexpected encounter or approach");
    if(!s.Pending.Text!.Contains("港")&&s.Pending.MsgId==99)throw new Exception("unknown encounter: "+s.Pending.Text);
    Console.WriteLine("DECLINE "+s.Pending.Text);Y(false);continue;
   }
   if(s.Pending.MsgId is >=70 and <=76 && s.Pending.Text!.Contains("馬加撒")){Console.WriteLine("T83 dock prompt "+s.Pending.Text);Y(true);continue;}
   throw new Exception("unexpected yes/no "+s.Pending.MsgId+" "+s.Pending.Text);
  }
  if(s.Pending.Screen!=ScreenId.OceanSceneView || s.Pending.Kind!=PendingKind.Action)throw new Exception("unexpected screen");
  var xy=(x:(int)bs.PlayerFleet.PosX,y:(int)bs.PlayerFleet.PosY);var o=s.Screen.Ocean!;
  int dist=(int)double.Hypot(xy.x-aimX,xy.y-aimY);
  if(dist<best-10){best=dist;lastProgress=w.WorldTick;}
  if(w.WorldTick-lastProgress>=150)throw new Exception("no progress 150 ticks");
  if(o.Rudder==null && moves==0)Console.WriteLine($"initial wind {o.WindAngle} sail {o.SailAngle} heading {o.Heading}");
  if(held && holding>=15){A(new HoldControls(null,0));held=false;holding=0;}
  if(moves%15==0 && !held){
   var h=r.Sailing.DirectionTo(xy.x,xy.y,aimX,aimY);
   var pick=wheels.MinBy(q=>Math.Abs(SeaNavigator.SignedAngle(q.h-h)));
   int delta=SeaNavigator.SignedAngle(nav.BestSailAngle(h,xy.x,xy.y)-o.SailAngle);
   if(w.WorldTick-trimSince>=120 && Math.Abs(SeaNavigator.SignedAngle(h-o.Heading))<12 && Math.Abs(delta)>=45 && dist>120){
    A(new HoldControls(null,delta>0?4:-4));held=true;holding=0;trimSince=(int)w.WorldTick;
   }else if(o.Rudder==null||Math.Abs(SeaNavigator.SignedAngle(h-o.Rudder.Value))>=4){
    int minute=(int)Math.Round(h*720.0/256);
    Step(new TrialOp(TrialOpKind.Submit,new SteerWheel(pick.x,pick.y),false,stage,$"點可見舵輪約{(minute/60==0?12:minute/60)}:{minute%60:D2}","正常"));
   }
  }
  for(int rep=0;rep<4;rep++){
   var op=Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"順舵航行一刻","正常",true));
   if(op.K=="c")continue;
   moves++;if(held)holding++;break;
  }
  Drain();
  if(moves%90==0)Status("海上");
 }
 if(bs.CurrentTown!=83||s.Pending.Screen!=ScreenId.TownSceneView||Dipl()!=0)throw new Exception("not docked neutrally");
 Status("真靠馬加撒");
 var beforeGold=bs.Gold;var f16=r.Town.GetForceShare(83,16);
 if(f16==0||w.Towns[83].ForceShares.Sum(f=>(int)f.SharePercent)>=100||r.Town.GetPlayerShare(83)!=0)throw new Exception("live vacancy closed or not comparable");
 stage="正常向馬加撒總督府簽一袋合約，不宣戰";
 A(new EnterFacility(7));
 var c=s.Pending.MenuOptions?.FirstOrDefault(q=>q.Text=="合約");if(c==null)throw new Exception("no contract button");
 A(new ChooseMenuItem(c.Index));
 if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MinAmount<=0||s.Pending.MinAmount>500)throw new Exception("unexpected contract quote");
 int quote=s.Pending.MinAmount;A(new CommercialInvest(quote));
 if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));
 if(r.Town.GetPlayerShare(83)!=1||Dipl()!=0||beforeGold-bs.Gold!=quote)throw new Exception("contract did not post");
 Status($"真簽1% 價格{quote}");done=true;
}catch(Exception e){Console.WriteLine(e);Status("截停");}
tape.End(new TapeEnd{Stop=done?"未完賽：馬加撒中立1%":"未完賽：中立海路診斷停點",Ops=nn,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
