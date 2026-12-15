using System.Security.Cryptography;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
var started=System.Diagnostics.Stopwatch.StartNew();
void Must(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
var data=BotSession.GameData.Load(args[0]);
Must(VideoTape.DataFingerprint(data.Root,3)=="8f495a4803c97ec0fa1136b9","data fingerprint");
var s=HeadlessVideo.StartAtTitle(data,503003u);var b=BotSession.Attach(s,data,"B normal UI");
var w=b.World;var q=b.Queries.For(w);var d=new TrialDriver(s,new SessionExecutor(s),true);
Must(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[2])))=="fb123ed71035bd8335c105108f00bb372ce765db793545db82cdeffc71b2cb6c","same baseline file required");
var src=TapeFile.Load(args[2]); Must(src.Head.StartRuleSig==d.SignNow() && src.Head.StartFlowSig==VideoTape.FlowSig(s),"same title");
src.Head.Source="BOT01 B 杭州→泉州同起點手航對照";
using var tw=new TapeWriter(args[1],src.Head);
int recorded=0; string phase="測量門檻";
const int MaxTick=650;
void Op(TrialOpKind kind,PlayerAction? action=null,bool yes=false,string? note=null){
 Must(started.Elapsed<TimeSpan.FromMinutes(18) && w.WorldTick<=MaxTick && (kind!=TrialOpKind.SeaStep||w.WorldTick<MaxTick),"bounded t650");
 var r=d.Execute(new TrialOp(kind,action,yes,"B：合法船員配置與航線",note??action?.ToString()??kind.ToString(),phase,kind==TrialOpKind.SeaStep));
 Must(r.Ok,"rejected "+action+" "+r.Reason);
 r.Day=r.Tick/48;r.RuleSig=d.SignNow();tw.Write(r);recorded++;
}
void A(PlayerAction a)=>Op(TrialOpKind.Submit,a);
void Y(bool yes)=>Op(TrialOpKind.YesNo,null,yes,yes?"確認":"取消");
void Drain(){
 for(int i=0;i<110;i++){
  if(s.Screen.Dialogs.Count>0)Console.WriteLine("DIALOG "+s.Screen.Dialogs[0].Line.MsgId+" "+s.Screen.Dialogs[0].Line.ShownText);
  if(s.Pending.Kind==PendingKind.EventDialog){A(new AdvanceDialog());continue;}
  if(s.Screen.Dialogs.Count>0){Op(TrialOpKind.Dismiss);continue;}
  return;
 }
 throw new Exception("dialog bound");
}
int[] ids={3,13,14,15,24};
int Stat(int p)=>q.Deck.AbilityIn(p,3);
int X()=>b.PlayerFleet.PosX; int Yp()=>b.PlayerFleet.PosY;
int hp()=>b.PlayerFleet.MobileShipIds.Where(i=>i<w.MobileShips.Length).Select(i=>(int)w.MobileShips[i].Durability).DefaultIfEmpty(0).Min();
void Note(string stage)=>Console.WriteLine($"{stage} n{recorded} t{w.WorldTick} rs{d.SignNow()} {X()},{Yp()} town{b.CurrentTown} auto{q.Sailing.IsAutoSailing} ship{hp()} crew{string.Join(',',b.PlayerShips.Select(x=>x.SailorCount))} sup{string.Join(',',b.PlayerShips.Select(x=>$"{x.Water}/{x.Food}"))} fat{b.PlayerFleet.Fatigue} weather{w.PlayerFleetStatus} wind{q.Sailing.ConditionsAt(X(),Yp()).WindAngle} stats{string.Join(',',ids.Select(x=>$"{x}:{Stat(x)}"))} slots{string.Join(',',w.FlagshipCabinPersonIds)} {VideoTape.FlowSig(s)}");
int Delta(int x)=>((x+128)&255)-128;
var nav=new Uw4.Bot.Nav.SeaNavigator(b,b.Queries,new List<string>());
void SeaSafe(){
 Must(w.PlayerFleetStatus is not (2 or 3) && b.PlayerShips.All(a=>a.Water>5&&a.Food>5&&a.SailorCount>=q.Ships.RequiredCrew(a)),"safety");
 Must(s.Pending.Kind==PendingKind.Action&&s.Pending.Screen==ScreenId.OceanSceneView,"unexpected sea prompt");
}
void Tick(){Op(TrialOpKind.SeaStep,new SailStep(1),note:"正常航海一刻");Drain();}
void Sail(int port,params (int x,int y,int radius)[] way){
 int held=200;
 foreach(var u in way){
  int px=X(),py=Yp(),stale=0;uint from=w.WorldTick;
  while(true){
   if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId is >=70 and <=76){
    string name=w.TownStatics[55].Name;
    bool target=port==55 && s.Screen.YesNo?.Text.Contains(name)==true;
    if(target){Y(true);Drain();Must(b.CurrentTown==55&&s.Pending.Screen==ScreenId.TownSceneView,"real Quanzhou dock");return;} Y(false);Drain();
   }
   SeaSafe();
   int dx=u.x-X(),dy=u.y-Yp();double dist=Math.Sqrt(dx*dx+dy*dy);if(dist<=u.radius)break;
   Must(w.WorldTick-from<=180,"leg bound"); if(X()==px&&Yp()==py)stale++;else stale=0;Must(stale<=22,"coast stop");px=X();py=Yp();
   var o=s.Screen.Ocean!;int wx=(int)Math.Round(dx*29.8/dist),wy=(int)Math.Round(dy*29.8/dist), aim=q.Sailing.Atan256(wx,wy);
   bool half=u.radius<14||Math.Abs(Delta(aim-o.Heading))>32;
   if(q.Sailing.IsHalfSail!=half)A(new ToggleHalfSail(half));
   if(Math.Abs(Delta(aim-(o.Rudder??o.Heading)))>=2)A(new SteerWheel(wx,wy));
   int best=nav.BestSailAngle(Math.Abs(Delta(aim-o.Heading))>16?aim:o.Heading,X(),Yp());
   int diff=Delta(best-w.PlayerFleetSailAngle), need=Math.Abs(diff)<=2?0:Math.Sign(diff)*4;
   if(held!=need){A(new HoldControls(null,need));held=need;}Tick();
  }
  Note("WAY");
 }
 Must(port<0,"no harbor prompt");
}
void Pier(int mode){A(new EnterFacility(3));Drain();if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Y(true);Drain();}A(new SelectPierMenu(0));Drain();A(new SelectDepartMenu(mode));Drain();}
void UnusedTarget(){Must(s.Pending.Screen==ScreenId.AutoSailTargetSelect,"not normal route map");A(new OpenRouteMapTownInfo(55));Drain();if(s.Screen.RouteMap?.Frame?.OverlapMenu?.Options.Count>0)A(new PickRouteMapOverlap(0));A(new ConfirmAutoSailMove());Drain();}
try{
 foreach(var x in src.Ops.Take(563)){
   var rr=d.Replay(x,true); var diff=TrialDriver.Compare(x,rr);
   Must(diff.Detail==null,"earliest prefix diff "+x.N+" "+diff.Detail);
   tw.Write(x);recorded++;
 }
 Must(recorded==563&&w.WorldTick==318&&d.SignNow()=="0ecc6d2942380582"&&b.CurrentTown==54,"exact same state");
 phase="杭州至泉州手航"; Note("MANUAL_BASELINE");
 Pier(0); Must(!q.Sailing.IsAutoSailing,"only manual"); Note("MANUAL_START");
 Sail(55,(33496,6616,10),(33608,6600,17),(33624,6616,13),(33624,6696,14),(33448,7032,22),(33336,7160,12),(33320,7176,3));
 Note("MANUAL_END");
 tw.End(new TapeEnd{Ops=recorded,Days=w.WorldTick/48,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s),Stop="B 子路線，未完賽：杭州至泉州同起點手航"});
}catch(Exception e){Console.WriteLine("STOP "+e);Note("STOP");tw.End(new TapeEnd{Ops=recorded,Days=w.WorldTick/48,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s),Stop="B 子路線停線，未完賽"});Environment.ExitCode=2;}
