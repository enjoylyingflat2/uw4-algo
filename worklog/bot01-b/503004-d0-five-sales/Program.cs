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
Must(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[1])))=="16276b3899feeb7fd5f5de3093d74e1fafc10dd52fda046fc126d22c6e910a4b","prefix bytes");
var src=TapeFile.Load(args[1]);
Must(src.Head.Hero==3&&src.Head.Seed==503004&&src.Head.Commit=="e63c7e7437531c3182a439eb2e4a905b3454ca9c","wrong head");
var s=HeadlessVideo.StartAtTitle(data,503004u);var d=new TrialDriver(s,new SessionExecutor(s),true);var b=BotSession.Attach(s,data,"BOT01 B opening");
Must(d.SignNow()==src.Head.StartRuleSig&&VideoTape.FlowSig(s)==src.Head.StartFlowSig,"title sig");
src.Head.Source="BOT01 B：杭州五筆#94→整備→麻六甲，未完賽";
using var wr=new TapeWriter(args[2],src.Head);
int recorded=0, training=0;
foreach(var z in src.Ops.Take(29021)){
 Must(sw.Elapsed.TotalMinutes<60,"overall time cap"); var r=d.Replay(z,true);Must(TrialDriver.Compare(z,r).Detail==null&&z.Tick==r.Tick,$"first diff {z.N}");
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
 Must(sw.Elapsed.TotalMinutes<60&&recorded<140000&&w.WorldTick<=3360,"run cap");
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
 Must(w.PlayerFleetStatus is not (2 or 3)&&Hp()>=25&&b.PlayerShips.All(z=>z.Water>0&&z.Food>0&&z.SailorCount>=Math.Max(55,q.Ships.RequiredCrew(z))&&Math.Min(z.Water,z.Food)*10/z.SailorCount>=5),"weather or supplies/crew");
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
uint Next(uint x)=>unchecked(x*214013u+2531011u);
int Draw(uint x,int m)=>(int)((x>>16)&32767)%m;
void Quote(long cost,int days=0){Must(cost>=0&&240000L-b.Gold+cost<=155000&&b.Gold-cost>=80000&&w.WorldTick+48L*days<=21*48,"predeparture quote/time ceiling");}
void Fleet(string m){Log(m);foreach(var z in b.PlayerShips)Console.WriteLine($"SHIP {Array.IndexOf(w.Ships,z)} type{z.ShipTypeId} crew{z.SailorCount}/{q.Ships.MaxCrewCapacity(z)} cannon{z.CannonId} rooms{string.Join(',',z.RoomTypes)} w{z.Water} f{z.Food} hp{z.Durability}");}
void Prep(){
 phase="整備"; S(new EnterFacility(2));Must(s.Pending.Screen==ScreenId.ShipyardMenu,"not shipyard");
 S(new SelectShipyardMenu(0));Must(s.Pending.Screen==ScreenId.ShipyardBuyMenu,"not buy menu");
 for(int j=0;j<3;j++){
  S(new SelectShipyardBuyMenu(0));var p=s.Screen.ShipSelect;var row=p?.Rows.SingleOrDefault(z=>z.ShipTypeId==28&&z.Enabled);Must(row!=null,"type28 not stock");
  string price=string.Concat(row!.PriceText.Select(c=>c is >= '０' and <= '９'?(char)(c-'０'+'0'):c).Where(c=>c is >= '0' and <= '9'));
  Must(int.TryParse(price,out int sale)&&sale>0,"non-numeric stock price");Quote(sale);Console.WriteLine("HULL QUOTE "+sale);
  S(new SelectShipSlot(row.Index));Must(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==257,"not hull confirmation");var g=b.Gold;Y(true);
  S(new CancelTextPad());Must(s.Pending.MsgId==310,"not hull naming");Y(true);
  Must(s.Pending.Screen==ScreenId.ShipyardBuyMenu&&b.Gold==g-sale&&b.PlayerShips.Count()==3+j,"new hull not assigned");
 }
 S(new SelectShipyardBuyMenu(2));S(new SelectShipyardMenu(3));
 var ids=b.PlayerShips.Select(z=>Array.IndexOf(w.Ships,z)).ToArray();
 foreach(int id in ids){
  var list=s.Screen.ShipSelect;var ship=w.Ships[id];int pos=Array.IndexOf(ids,id);
  Must(list?.Rows.Count==5&&list.Rows[pos].Enabled,"refit row invisible");S(new SelectShipSlot(list!.Rows[pos].Index));
  RemodelView V()=>s.Screen.Remodel??throw new Exception("not remodel view");
  Must(V().ShipId==id,"refit wrong hull");
  while(V().Rooms.Count(k=>k==8)<2){int z=Enumerable.Range(0,V().Rooms.Count).FirstOrDefault(i=>V().Rooms[i]==7||V().Rooms[i]==10,-1);Must(z>=0,"no gun slot");for(int t=0;t<3&&V().Rooms[z]!=8;t++)S(new RemodelAction(z));Must(V().Rooms[z]==8,"gun slot unchanged");}
  if(V().Rooms.Count(k=>k==9)<4){int z=Enumerable.Range(0,V().Rooms.Count).FirstOrDefault(i=>V().Rooms[i]==10||V().Rooms[i]==21,-1);Must(z>=0,"no spare supply slot");for(int t=0;t<4&&V().Rooms[z]!=9;t++)S(new RemodelAction(z));Must(V().Rooms[z]==9,"supply unchanged");}
  Must(V().Rooms.Contains(10),"no cargo room");
  S(new OpenCannonSelect());S(new SelectCannon(3));var v=V();Must(v.CannonId==3,"wrong barrel");Quote(v.Cost,v.Days);Console.WriteLine($"REFIT QUOTE {id} {v.Cost} {v.Days}");
  S(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Y(true);
  Must(ship.CannonId==3&&ship.RoomTypes.Count(k=>k==8)==2&&ship.RoomTypes.Count(k=>k==9)>=4,"refit uncommitted");
 }
 S(new SelectShipSlot(-1));S(new SelectShipyardMenu(5));
 S(new EnterFacility(4));Must(s.Pending.Screen==ScreenId.TavernMenu,"no tavern");Quote(1000);S(new SelectTavernMenu(1));
 Must(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=1004 and <=1011,"expected treat quote");Y(true);
 S(new SelectTavernMenu(2));int rc=w.Towns[54].EconomyDev/5+500;int rounds=0;
 while(s.Pending.Kind==PendingKind.YesNo){
  if(rounds>0&&Crew()+q.Tavern.LastRecruited>=306){Y(false);break;}
  Quote(rc,1);Must(rounds++<8,"recruit loops");Y(true);
 }
 var cr=s.Screen.CrewAlloc;Must(cr!=null&&cr.Target>=306,"unready crew pool");
 var target=cr!.Rows.Select((z,i)=>cr.Target/5+(i<cr.Target%5?1:0)).ToArray();Must(cr.Rows.Count==5&&cr.Rows.Select((z,i)=>target[i]>=Math.Max(55,z.ReqCrew)&&target[i]<=Math.Min(80,z.Capacity)).All(z=>z),"not enough balanced stable crew");
 foreach(var a in cr.StepsTo(target))S(a);S(new ConfirmCrewAlloc());S(new SelectTavernMenu(4));Fleet("PREP READY");
}
try{
 Must(recorded==29021&&w.WorldTick==0&&d.SignNow()=="1a0a19e93eb49ccd"&&w.RngState==2460443296&&b.Gold==80000&&Held(23)&&Held(170),"anchor mismatch");Log("PREFIX VERIFIED");
 int sales=1;while(sales<5){
  phase="推骰";Must(s.Pending.Screen==ScreenId.PlazaMenu&&w.Towns[54].TrendSlots.All(x=>x.CommodityId==106)&&w.Items.Take(208).Where(z=>(z.Flags&20)==0&&z.HomeTownId==54).Select(z=>(int)z.Id).SequenceEqual(new[]{94}),"not one-item ordinary plaza");
  uint x=w.RngState;int count=0;for(int j=1;j<=(130000-recorded-35)/2;j++){x=Next(x);if(Draw(x,10000)==0){count=j;break;}x=Next(x);}
  Console.WriteLine($"NEXT {sales+1} {count} n{recorded} rng{w.RngState}");Must(count>0,"next payout over 130k cap");
  int k=s.Screen.Plaza!.Shops[0].Index;for(int j=1;j<=count;j++){uint y=Next(Next(w.RngState));if(j==count)y=Next(y);S(new ChooseMenuItem(k));Must(w.WorldTick==0&&w.RngState==y&&Held(94)==(j==count),"plaza predictor first diff");}
  phase="驗收";S(new LeaveFacility());S(new EnterFacility(5));S(new SelectGuildMenu(1));S(new SelectItemSlot(94));Must(s.Pending.MsgId==1274&&s.Screen.YesNo?.Text.Contains("４００００")==true,"not exact ordinary quote");uint g=b.Gold;Y(true);Must(w.WorldTick==0&&b.Gold-g==40000&&w.Items[94].HomeTownId==54&&w.Items[94].Flags==8,"not exact payout");sales++;Log("PAYOUT "+sales);S(new CancelItemSelect());S(new SelectGuildMenu(5));if(sales<5)S(new EnterFacility(0));
 }
 Must(b.Gold==240000,"wrong balance");Prep();
 phase="航行"; S(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Y(true);
 Must(s.Pending.Screen==ScreenId.PierMenu&&b.PlayerShips.All(z=>Math.Min(z.Water,z.Food)*10/z.SailorCount>=25)&&240000-b.Gold<=155000&&w.WorldTick<=21*48,"launch supplies/schedule"); Fleet("LAUNCH"); S(new SelectPierMenu(0));S(new SelectDepartMenu(0));sailHeld=0;
 Sail(56);Rest(30,3);RefillAndDepart();Sail(81);Rest(30,3);RefillAndDepart();Sail(47);
 Fleet("MALACCA");S(new EnterFacility(1)); Fleet("E132");Must(Held(105)&&s.PlayedEvents.Contains(132),"no E132");
}catch(Exception e){Console.WriteLine("STOP "+e);Fleet("STOP");Environment.ExitCode=2;}
Console.WriteLine("GLOBAL "+string.Join(" ",Enumerable.Range(0,w.Fleets.Length).Where(i=>w.Fleets[i].ForceId==16).Select(i=>$"fleet{i}:{w.Fleets[i].ActionOrderMode}/{w.Fleets[i].NavigationFlags}/{w.Fleets[i].PosX},{w.Fleets[i].PosY}")));
Console.WriteLine($"F16 cap{w.Forces[16].CapitalTownId} treasury{w.Forces[16].TreasuryGold} inf{string.Join(',',w.Forces[16].SeaAreaInfluence)} player {string.Join(',',w.Forces[3].SeaAreaInfluence)}");
foreach(int town in new[]{47,51,52,83})Console.WriteLine($"T{town} C{w.Towns[town].EconomyDev} M{w.Towns[town].MilitaryDev} "+string.Join(' ',w.Towns[town].ForceShares.Select(s=>$"{s.ForceId}:{s.SharePercent}")));
wr.End(new TapeEnd{Ops=recorded,Days=w.WorldTick/48,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s),Stop="B integrated proof; 未完賽"});
