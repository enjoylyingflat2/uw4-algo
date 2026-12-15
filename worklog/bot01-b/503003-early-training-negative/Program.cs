using System.Security.Cryptography;
using Uw4.Bot.Harness;
using Uw4.Bot.Nav;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
var sw=System.Diagnostics.Stopwatch.StartNew();
void Must(bool yes,string why){if(!yes)throw new InvalidOperationException(why);}
var data=BotSession.GameData.Load(args[0]);
Must(VideoTape.DataFingerprint(data.Root,3)=="8f495a4803c97ec0fa1136b9","fingerprint");
Must(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[1])))=="fb123ed71035bd8335c105108f00bb372ce765db793545db82cdeffc71b2cb6c","prefix bytes");
var src=TapeFile.Load(args[1]);
Must(src.Head.Hero==3&&src.Head.Seed==503003&&src.Head.Commit=="e63c7e7437531c3182a439eb2e4a905b3454ca9c","wrong head");
var s=HeadlessVideo.StartAtTitle(data,503003u);var d=new TrialDriver(s,new SessionExecutor(s),true);var b=BotSession.Attach(s,data,"BOT01 B opening");
Must(d.SignNow()==src.Head.StartRuleSig&&VideoTape.FlowSig(s)==src.Head.StartFlowSig,"title sig");
src.Head.Source="BOT01 B：深水訓練＋京城／麻六甲／卡利亥特，未完賽";
using var wr=new TapeWriter(args[2],src.Head);
int recorded=0, training=0;
foreach(var z in src.Ops.Take(184)){
 var r=d.Replay(z,true);Must(TrialDriver.Compare(z,r).Detail==null&&z.Tick==r.Tick,$"first diff {z.N}");
 wr.Write(z);recorded++;b.ObserveExternal(z.K,r.Ok,r.Reason);
}
var w=b.World;var q=b.Queries.For(w);var nav=new SeaNavigator(b,b.Queries,new List<string>());
int X()=>b.PlayerFleet.PosX;int Yp()=>b.PlayerFleet.PosY;
int D(int a)=>((a+128)&255)-128;
int Crew()=>b.PlayerShips.Sum(z=>(int)z.SailorCount);
int Hp()=>b.PlayerFleet.MobileShipIds.Where(i=>i<w.MobileShips.Length).Select(i=>(int)w.MobileShips[i].Durability).DefaultIfEmpty(0).Min();
bool Held(int i)=>(w.Items[i].Flags&4)!=0&&w.Items[i].HomeTownId==98;
int[] basePeople=[13,14,15,24];
int Stat(int p,int room)=>q.Deck.AbilityIn(p,room);
bool Able(int p,int room)=>q.Deck.CheckLimits(p,room)==null&&q.Deck.MeetsThreshold(p,room);
void Log(string stage)=>Console.WriteLine($"{stage} n{recorded} t{w.WorldTick} D{w.WorldTick/48}+{w.WorldTick%48} rs{d.SignNow()} xy{X()},{Yp()} T{b.CurrentTown} gold{b.Gold} f{b.PlayerFleet.Fatigue} crew{string.Join(',',b.PlayerShips.Select(z=>z.SailorCount))} hp{Hp()} supply{q.Pier.SailableDays()} hold142/105/171 {Held(142)}/{Held(105)}/{Held(171)} E132/134/100 {s.PlayedEvents.Contains(132)}/{s.PlayedEvents.Contains(134)}/{s.PlayedEvents.Contains(100)} {VideoTape.FlowSig(s)}");
void Stats(string stage)=>Console.WriteLine($"{stage} trained={training} "+string.Join(' ',new[]{3,13,14,15,24}.Select(i=>$"P{i}:Helm{Stat(i,4)},Mast{Stat(i,0)},Survey{Stat(i,3)},exp{w.GetPerson(i).SeaExp}/{w.GetPerson(i).TradeExp},eligible {Able(i,4)}/{Able(i,3)}")));
string phase="推骰";
void Op(TrialOpKind k,PlayerAction? a=null,bool yes=false){
 Must(sw.Elapsed.TotalMinutes<18&&recorded<12000&&w.WorldTick<3840,"run cap");
 Must(a is not SelectAutoSailTarget&&a is not SailStep {Heading:not null}&&a is not SailStep {FramePhase:not null},"forbidden entry");
 var rr=d.Execute(new TrialOp(k,a,yes,"同局西航起步",a?.ToString()??k.ToString(),phase,k==TrialOpKind.SeaStep));rr.Day=rr.Tick/48;
 b.ObserveExternal(k.ToString(),rr.Ok,rr.Reason);
 Must(rr.Ok,$"rejected {a} q{s.Pending.MsgId} {rr.Reason}");wr.Write(rr);recorded++;
}
void A(PlayerAction a)=>Op(TrialOpKind.Submit,a);
void Drain(){
 for(int i=0;i<160;i++){
  if(s.Pending.Kind==PendingKind.EventDialog){A(new AdvanceDialog());continue;}
  if(s.Screen.Dialogs.Count>0){Op(TrialOpKind.Dismiss);continue;}
  return;
 }
 throw new Exception("dialog cap");
}
void S(PlayerAction act){A(act);Drain();}
void Y(bool yes){Op(TrialOpKind.YesNo,null,yes);Drain();}
void SeaSafe(){
 Must(b.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&!q.Sailing.IsAutoSailing,"unexpected sea UI");
 Must(w.PlayerFleetStatus is not (2 or 3)&&Hp()>=25&&b.PlayerShips.All(z=>z.Water>0&&z.Food>0&&z.SailorCount>=q.Ships.RequiredCrew(z)),"weather or supplies/crew");
 for(int i=0;i<w.Fleets.Length;i++){
  var enemy=w.Fleets[i];
  if(i==w.PlayerFleetId||(enemy.NavigationFlags&1)!=0||enemy.ShipInstanceIds[0]>=w.Ships.Length)continue;
  if(Math.Max(Math.Abs(enemy.PosX-X()),Math.Abs(enemy.PosY-Yp()))<=112&&q.NavalBattle.ClassifyEncounter(enemy)!=NavalBattleRules.EncounterKind.None)throw new Exception("enemy "+i);
 }
}
void PickPair(){
 var pair=(from helm in basePeople from survey in basePeople where helm!=survey&&Able(helm,4)&&Able(survey,3) orderby (Stat(helm,4)+Stat(survey,3)) descending select (helm,survey)).FirstOrDefault();
 Must(pair.helm!=0,"no valid survey/helm pair");
 var ship=b.PlayerShips.First();var roles=new List<(int p,int slot)>{(pair.helm,Array.IndexOf(ship.RoomTypes,(byte)4)),(pair.survey,Array.IndexOf(ship.RoomTypes,(byte)3))};
 var extra=basePeople.Where(i=>i!=pair.helm&&i!=pair.survey&&Able(i,0)).OrderByDescending(i=>Stat(i,0)).ToArray();
 roles.AddRange(ship.RoomTypes.Select((r,j)=>(r,j)).Where(z=>z.r==0).Select(z=>z.j).Zip(extra,(j,p)=>(p,j)));
 S(new OpenDeck());foreach(var t in roles){
  Must(t.slot>=0&&w.FlagshipCabinPersonIds[t.slot]==236,"deck slots unavailable");
  S(new DeckOp(DeckOpKind.Unassigned));S(new PanelOp(PanelOpKind.Pick,t.p));S(new DeckOp(DeckOpKind.Slot,t.slot));
  Must(w.FlagshipCabinPersonIds[t.slot]==t.p,"crew assignment did not stick");
 }
 S(new DeckOp(DeckOpKind.Leave));Console.WriteLine("ASSIGN "+string.Join(' ',roles));
}
int sailHeld=0;
bool DockIf(int port){
 if(s.Pending.Kind!=PendingKind.YesNo)return false;
 Must(s.Pending.MsgId is >=70 and <=76,"unexpected sea prompt "+s.Pending.MsgId+" "+s.Pending.Text);
 bool yes=s.Screen.YesNo?.Text.Contains(w.TownStatics[port].Name)==true;Y(yes);
 if(!yes)return false;
 Must(!b.AtSea&&b.CurrentTown==port&&s.Pending.Screen==ScreenId.TownSceneView,"harbor failed");return true;
}
bool StepToward(int x,int y,int port,int radius,bool tight,bool final){
 int x0=X(),y0=Yp(),same=0; uint checkT=w.WorldTick;
 while(true){
  if(DockIf(port))return true;
  SeaSafe();
  var dist=double.Hypot(X()-x,Yp()-y);
  if(!final&&dist<=radius)return false;
  if(X()==x0&&Yp()==y0)same++;else same=0;
  x0=X();y0=Yp();Must(same<19,"no sailing progress at "+x+","+y);
  var o=s.Screen.Ocean!;
  int heading=q.Sailing.DirectionTo(X(),Yp(),x,y);
  bool reef=(tight&&(dist<65||Math.Abs(D(heading-o.Heading))>23))||(final&&dist<45);
  if(q.Sailing.IsHalfSail!=reef)S(new ToggleHalfSail(reef));
  int err=Math.Abs(D(heading-(o.Rudder??o.Heading)));
  if(err>=(tight?2:3)){
   double ar=heading*Math.PI/128;
   S(new SteerWheel((int)Math.Round(30*Math.Sin(ar)),(int)Math.Round(-30*Math.Cos(ar))));
  }
  int best=nav.BestSailAngle(Math.Abs(D(heading-o.Heading))>14?heading:o.Heading,X(),Yp());
  int diff=D(best-w.PlayerFleetSailAngle);int need=Math.Abs(diff)<4?0:Math.Sign(diff)*4;
  if(sailHeld!=need){S(new HoldControls(null,need));sailHeld=need;}
  uint old=w.WorldTick;Op(TrialOpKind.SeaStep,new SailStep(1));Drain();
  if(w.WorldTick>old&&w.WorldTick%48==0&&w.WorldTick-checkT>=48){Log($"SAIL→T{port}");checkT=w.WorldTick;}
 }
}
void Sail(int port,params (int x,int y)[] via){
 SeaSafe();
 var map=PassMap.Shared(q.Sailing);
 var t=w.TownStatics[port];
 var dst=nav.DockApproach(port);
 Console.WriteLine($"ROUTE T{port} from ({X()},{Yp()}) via {string.Join(' ',via)} dock {dst}, entry{t.SeaEntryX},{t.SeaEntryY}");
 foreach(var target in via.Append(dst)){
  var path=map.FindPath(X(),Yp(),target.Item1,target.Item2);
  Must(path!=null&&path.Count>0,"no passable chart path");
  Console.WriteLine("PATH "+string.Join(" ",path!));
  foreach(var u in path!.Skip(1)){
   bool tight=map.LevelAtPixel(u.X,u.Y)==1;
   if(StepToward(u.X,u.Y,port,tight?7:20,tight,false)){Log("PORT");return;}
  }
 }
 if(StepToward(dst.X,dst.Y,port,0,true,true)){Log("PORT");return;}
 throw new Exception("no harbor prompt");
}
void Store(bool buy,int id){
 S(new EnterFacility(5));Must(s.Pending.Screen==ScreenId.GuildMenu,"guild entry");
 S(new SelectGuildMenu(buy?0:1));Must(s.Pending.Screen==ScreenId.ItemSelectView,"item screen");
 S(new SelectItemSlot(id));if(buy)S(new ConfirmItemInfo());
 Must(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==(buy?1260:1274),"wrong item confirmation");
 uint g=b.Gold; Y(true);Must(Held(id)==buy&&b.Gold!=g,"item or cash didn't update");
 S(new CancelItemSelect());S(new SelectGuildMenu(5));
 Console.WriteLine($"TRADE item#{id} delta={(long)b.Gold-g}");
}
void Rest(int limit,int max){
 if(b.PlayerFleet.Fatigue<=limit||!q.Town.IsFacilityOpen(b.CurrentTown,8))return;
 S(new EnterFacility(8));
 for(int i=0;i<max&&b.PlayerFleet.Fatigue>limit&&s.Pending.Screen==ScreenId.InnMenu;i++){
  S(new SelectInnMenu(0));Must(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387,"rest prompt");Y(true);
 }
 Must(s.Pending.Screen==ScreenId.InnMenu,"rest end");S(new SelectInnMenu(2));Log("REST");
}
void RefillAndDepart(){
 S(new EnterFacility(3));
 for(int i=0;i<3&&s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 951 or 957;i++)Y(true);
 if(s.Pending.Screen==ScreenId.TownSceneView)S(new EnterFacility(3));
 for(int i=0;i<3&&s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 951 or 957;i++)Y(true);
 Must(s.Pending.Screen==ScreenId.PierMenu,"ordinary pier");Log("REFILL");
 S(new SelectPierMenu(0));Must(s.Pending.Screen==ScreenId.DepartMenu,"ordinary departure");S(new SelectDepartMenu(0));sailHeld=0;SeaSafe();
}
void Gift(){
 S(new EnterFacility(4));
 if(s.Pending.Screen==ScreenId.TownSceneView)S(new EnterFacility(4));
 for(int i=0;i<4&&s.Pending.Screen==ScreenId.TavernMenu&&Held(142);i++){
  S(new SelectTavernMenu(0));
  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==64)Y(true);
  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==991)Y(true);
 }
 Must(s.Pending.Screen==ScreenId.TavernMenu,"gift tavern unexpected UI");S(new SelectTavernMenu(4));
 Must(!Held(142)&&s.PlayedEvents.Contains(100),"no E100");
}
bool success=false;
try{
 Must(recorded==184&&w.WorldTick==94&&d.SignNow()=="2f374d4791b48a5e"&&X()==33731&&Yp()==6650&&b.PlayerShips.Select(z=>(int)z.SailorCount).SequenceEqual(new[]{57,57}),"anchor mismatch");
 Log("START");Stats("STATS_START");
 bool Target()=>basePeople.Any(h=>Able(h,4)&&Stat(h,4)>=190&&basePeople.Any(p=>p!=h&&Able(p,3)&&Stat(p,3)>=190));
 while(training<1024&&!Target()){
  SeaSafe();Must(!q.SeaSearch.IsNearLand(X(),Yp()),"not public deep-water position");
  A(new OpenExplore());Must(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=2272 and <=2279,"public explore prompt");Y(true);
  Must(w.WorldTick==94&&Crew()==114&&b.Gold==39400,"training changed time/cash/crew");training++;
  if(training is 1 or 23 or 128 or 256 or 512 or 768 or 1024)Stats("TRAIN");
 }
 Log("TRAIN_END");Stats("STATS_END");
 phase="正常手航";
 PickPair();
 Sail(57);Store(true,142);
 Rest(30,8);
 RefillAndDepart();Sail(56);
 Rest(30,3);RefillAndDepart();Sail(81);
 Rest(30,3);RefillAndDepart();Sail(47);
 S(new EnterFacility(1));Must(s.PlayedEvents.Contains(132)&&Held(105),"normally entered exchange without E132/#105");Log("MALACCA");
 Store(false,105);Log("MALACCA_SOLD");
 Rest(30,4);RefillAndDepart();Sail(42);
 Gift();Store(true,171);
 Must(s.PlayedEvents.Contains(134)&&Held(171),"no E134/#171");Log("CALICUT");success=true;
}catch(Exception e){Console.WriteLine("STOP "+e.Message);Log("STOP_STATE");Environment.ExitCode=2;}
wr.End(new TapeEnd{Ops=recorded,Days=w.WorldTick/48,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s),Stop=success?"未完賽：西航開局完成 #105/E100/#171":"未完賽：開局壓力試驗停線"});
