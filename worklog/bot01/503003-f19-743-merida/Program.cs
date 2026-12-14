// BOT01 503003 新錄帶，起點須回放同源標題至 #20631 或後續核實存點，非 WgTY。
using Uw4.Bot.Nav;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;

if(args.Length<4||File.Exists(args[2]))throw new Exception("Need game, prefix, unused output path, and verified prefix length");
int start=int.Parse(args[3]),stop=args.Length>4?int.Parse(args[4]):26156;
const uint seed=503003;
const string required="e63c7e7437531c3182a439eb2e4a905b3454ca9c";
using var proc=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("git", $"-C \"{args[0]}\" rev-parse HEAD"){RedirectStandardOutput=true})!;
string commit=proc.StandardOutput.ReadToEnd().Trim();
if(commit!=required)throw new Exception("check recording pin");
var data=BotSession.GameData.Load(args[0]);
var s=HeadlessVideo.StartAtTitle(data,seed);
var bs=BotSession.Attach(s,data,"title→newgame_3");
var driver=new TrialDriver(s,new SessionExecutor(s),signEveryStep:true);
var head=new TapeHead{Source="BOT01 503003 海航新帶，開局參照 BOT02 ad01435",Hero=3,Seed=seed,BotSeed=seed,DataFingerprint=VideoTape.DataFingerprint(data.Root,3),Commit=commit,StartRuleSig=VideoTape.RuleSig(s),StartFlowSig=VideoTape.FlowSig(s),Created=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")};
if(head.DataFingerprint!="8f495a4803c97ec0fa1136b9")throw new Exception("fingerprint");
// Same TapeWriter interface as the older public BOT01 route runner.
using var tape=new TapeWriter(args[2],head);
var w=bs.World;var r=bs.Queries.For(w);
int nn=0;
string stage="合法原帶前綴回放與重建核對";
long last=-1;
int destination=13;long deadline=stop*48L;bool allowExit=false;
int X()=>bs.PlayerFleet.PosX;int G()=>bs.PlayerFleet.PosY;
bool Sea()=>s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action;
bool Held(int i)=>(w.Items[i].Flags&4)!=0;
void S(string title="")=>Console.WriteLine($"{title} #{nn} t={w.WorldTick} T{bs.CurrentTown} gold={bs.Gold} {s.Pending.Screen} q{s.Pending.MsgId} {s.Pending.Text}");
void Check(string tag)=>S($"{tag} rs={driver.SignNow()}");
void MailDiag(){
 if(w.WorldTick<25700)return;
if(w.WorldTick>31440 && s.Screen.Dialogs.FirstOrDefault()?.Line is {} msg && msg.MsgId is 373 or 398 or 399 or 400 or 1029 or 2835 or 2836)Console.WriteLine($"MSG19 @t{w.WorldTick} q{msg.MsgId} {msg.ShownText} F19={w.Forces[3].DiplomaticStates[19]} T64={r.Town.GetForceShare(64,19)} T65={r.Town.GetForceShare(65,19)}");
 if(s.Screen.Dialogs.FirstOrDefault()?.Line is {} q&&q.MsgId is 373 or 398 or 399 or 400 or 2835 or 2836 or 2837)Console.WriteLine($"MAILCHECK #{nn} t{w.WorldTick} q{q.MsgId} {q.ShownText} STATUS={w.Forces[3].DiplomaticStates[4]} T0={r.Town.GetForceShare(0,4)} T1={r.Town.GetForceShare(1,4)}");
}
var src=TapeFile.Load(args[1]);
foreach(var ex in src.Ops.Take(start)){
 MailDiag();var got=driver.Replay(ex,false);
 if(TrialDriver.Compare(ex,got).Detail is {} diff)throw new Exception(diff);
 bs.ObserveExternal(ex.K switch {"a" when ex.Cam==true=>"SeaStep","a"=>"Submit","y"=>"YesNo","c"=>"SeaStep","d"=>"Dismiss",_=>ex.K},got.Ok,got.Reason);
 tape.Write(ex);nn++;
}
if(nn!=start||driver.SignNow()!=args[5]||w.WorldTick!=long.Parse(args[6]))throw new Exception("prefix incomplete");
TapeRecord Step(TrialOp op){
 if(w.WorldTick>=deadline||s.Pending.Screen==ScreenId.NavalBattleView&&!allowExit)throw new Exception("stop gate");
 if(bs.AtSea&&bs.PlayerShips.Any(q=>q.SailorCount==0||q.Water==0||q.Food==0))throw new Exception("supply");
 MailDiag();var rec=driver.Execute(op);
 bs.ObserveExternal(op.Kind.ToString(),rec.Ok,rec.Reason);
 rec.Day=bs.ElapsedDays;
 tape.Write(rec);nn++;
 if(rec.Ok==false)throw new InvalidOperationException($"#{nn} {rec.Act??rec.K}: {rec.Reason}");
 
 return rec;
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
 if(act is SelectAutoSailTarget || act is SailStep { FramePhase: not null })throw new InvalidOperationException("not a legal A input");
 Step(new TrialOp(TrialOpKind.Submit,act,false,stage,act.GetType().Name,"正常"));Drain();
}
void Y(bool yes){Step(new TrialOp(TrialOpKind.YesNo,null,yes,stage,yes?"選是":"選否","正常"));Drain();}
var wheels=(from x in Enumerable.Range(-32,65) from y in Enumerable.Range(-32,65) let z=x*x+y*y where z>0&&z<=1024 orderby z descending select (x,y,h:bs.Queries.For(bs.World).Sailing.Atan256(x,y))).DistinctBy(p=>p.h).ToArray();
void Rest(int nights){
 if(bs.PlayerFleet.Fatigue<=0)return;
 A(new EnterFacility(8));
 for(int i=0;i<nights&&s.Pending.Screen==ScreenId.InnMenu&&bs.PlayerFleet.Fatigue>0;i++){
  A(new SelectInnMenu(0));if(s.Pending.MsgId==1387)Y(true);
 }
 if(s.Pending.Screen==ScreenId.InnMenu)A(new SelectInnMenu(2));
}
int oldX=X(),oldY=G(),oldT=(int)w.WorldTick;
void NewLeg(int target){
 destination=target;
 stage="補給後航往"+w.TownStatics[target].Name;
 A(new EnterFacility(3));S("pier");if(s.Pending.MsgId==54)Y(true);
 if(s.Pending.Screen!=ScreenId.PierMenu)throw new Exception("unavailable");
 A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
 A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));
 for(int i=0;i<10&&s.Pending.MsgId is 1529 or 1526;i++)Y(false);
 if(!Sea())throw new Exception("not at sea");
 oldX=X();oldY=G();oldT=(int)w.WorldTick;if(last>=0&&w.WorldTick-last<2)Beat(5);
}
int Heading(double x,double y)=>((int)Math.Round(Math.Atan2(x-X(),G()-y)*128/Math.PI)+256)&255;
int wind()=>s.Screen.Ocean!.WindAngle;
void Log(string why)=>Console.WriteLine($"H {w.WorldTick} {X()}/{G()} h={s.Screen.Ocean!.Heading} w={wind()} {why}");
void Beat(int num,PlayerAction? act=null){
 if(!Sea())throw new Exception("not at sea");
 if(w.WorldTick-oldT>=48){if(double.Hypot(X()-oldX,G()-oldY)<10)throw new Exception("stalled");oldX=X();oldY=G();oldT=(int)w.WorldTick;}
 if(act!=null){
  if(last>=0&&w.WorldTick-last<2)throw new Exception("cadence");
  last=w.WorldTick;
  Log($"{act} for {num}");A(act);
 }
 for(int i=0;i<num;i++){
  if(destination==1&&w.Forces[3].DiplomaticStates[4]==2&&r.Town.GetForceShare(1,4)==100&&double.Hypot(X()-19656,G()-4328)<175)throw new Exception("stay clear of exclusive port");
  while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"觀察航道與風帆", "正常",true)).K=="c"){}
  if((s.Pending.MsgId==1526||s.Pending.MsgId==1529)&&s.Pending.Kind==PendingKind.YesNo)Y(false);
  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=70 and <=76){S("DOCK"); bool yes0=s.Pending.Text!.Contains(w.TownStatics[destination].Name);Y(yes0);if(yes0)return;}
  if(!Sea()||s.Screen.Dialogs.Count>0){if(s.Pending.Screen!=ScreenId.NavalBattleView)Drain();if(!bs.AtSea&&bs.CurrentTown==destination&&s.Pending.Screen==ScreenId.TownSceneView)return;if(!Sea())throw new Exception("interrupt");}
 }
}
void Steer(int h,int ticks,int tolerance=0){
 var wh=wheels.MinBy(p=>Math.Abs(((p.h-h+384)&255)-128));
 var cur=s.Screen.Ocean!.Rudder;
 Beat(ticks,(cur!=null&&Math.Abs(((wh.h-cur.Value+384)&255)-128)<=tolerance)?null:new SteerWheel(wh.x,wh.y));
}
void Trim(int angle,int after=5){
 int sa=s.Screen.Ocean!.SailAngle;if(sa>128)sa-=256;
 int amt=(angle-sa)/4;if(Math.Abs(amt)<5)throw new Exception("short trim");Beat(Math.Abs(amt),new HoldControls(null,Math.Sign(amt)*4));if(!Sea())return;Beat(after,new HoldControls(null,0));
}
void Reef(bool half,int ticks=5)=>Beat(ticks,new ToggleHalfSail(half));
void Harbor(int id){
 if(bs.AtSea||bs.CurrentTown!=id||s.Pending.Screen!=ScreenId.TownSceneView)throw new Exception("failed port "+id);
 Check("PORT");if(bs.PlayerShips.Sum(a=>(int)a.SailorCount)!=55)throw new Exception("crew losses");
}
void Way(int x,int y,int stop,int step=20,int tol=2){
 int startX=X(),startY=G();while(Sea()&&double.Hypot(X()-x,G()-y)>stop){
  if(stop>2&& (x-X())*(x-startX)+(y-G())*(y-startY)<=0){ if(double.Hypot(X()-x,G()-y)<Math.Max(28,stop*(stop>=20?4.0:2)))break;throw new Exception("crossed outside corridor");}
  int aim=Heading(x,y);
  int delta(int v)=>((v+384)&255)-128;
  int err=Math.Abs(delta(aim-s.Screen.Ocean!.Rudder!.Value));
  var p=r.Ships.SailPower(w.Ships[bs.PlayerFleet.ShipInstanceIds[0]]);
  int f=Math.Min(32,Math.Abs(aim-wind())),m=p.Main*f/32+p.Front,l=p.Lateen*f/32+p.Mizzen;
  long Push(int a){
   long d=r.Sailing.Dir((a+64)&255),e=r.Sailing.Dir((a+aim-wind()+64)&255);
   long raw=(Math.Abs(delta(a))>42?d*l:d*m+128L*l)*e*s.Screen.Ocean!.WindSpeed/131072;
   return raw<=0?96:raw+l+192;
  }
  var sa=delta(s.Screen.Ocean!.SailAngle);
  var best=new[]{0,20,-20,40,-40,60,-60}.OrderByDescending(Push).ThenBy(a=>Math.Abs(a-sa)).First();
  double dist=double.Hypot(X()-x,G()-y);
  if(err<=5&&dist>48&&(Push(best)>Push(sa)*1.17||Push(sa)==96&&Push(best)>96)&&Math.Abs(best-sa)>=20) {Trim(best); continue;}
  int ticks=Math.Clamp((int)Math.Round((dist-stop/3)/5.0),5,step);
  if(err>8&&dist>120)ticks=8;
  Steer(aim,ticks,dist>170?tol:Math.Min(1,tol));
 }
}
void FinishHarbor(int id,int gx,int gy){Way(gx,gy,2,10,0);Harbor(id);}
int MinFood()=>bs.PlayerShips.Min(a=>Math.Min((int)a.Water,(int)a.Food)/Math.Max(1,(a.SailorCount+9)/10));
void Gate(string k,int days){
 Check(k);
 if(!bs.PlayerShips.Any(a=>Uw4.Core.Rules.ShipyardRules.FigureheadOf(a)==114)||w.Persons[20].ForceId!=3||w.Persons[25].ForceId!=3||bs.PlayerShips.Sum(q=>(int)q.SailorCount)!=55||MinFood()<days||bs.Gold<25000)throw new Exception("crew or supply");
}
void DB()=>Check("status");
void NS(){
 var f=w.Forces[4];Console.WriteLine($"NS n{nn} t{w.WorldTick} nsg={w.Forces[3].SeaAreaInfluence[0]} F4={f.SeaAreaInfluence[0]} F4money={f.TreasuryGold} F4cap={f.CapitalTownId} P39={w.Persons[39].TalkMark} dip={w.Forces[3].DiplomaticStates[4]} crew={string.Join("/",bs.PlayerShips.Select(a=>$"{a.SailorCount}:{a.Food}:{a.Water}"))} fat={bs.PlayerFleet.Fatigue} P3={r.Deck.SlotOf(3)} sch={r.Schemes.Scheming()}");
 Console.WriteLine("F4 ports "+string.Join(" ",Enumerable.Range(0,w.Towns.Length).Where(i=>r.Town.GetForceShare(i,4)>0||i==1||i==0).Select(i=>$"T{i}:F4={r.Town.GetForceShare(i,4)} F3={r.Town.GetPlayerShare(i)} seen={r.Town.IsTownDiscovered(i)}")));
 foreach(var z in w.Fleets.Where(z=>z.CommanderPersonId is 39 or 56 or 57 or 74))Console.WriteLine($"P{z.CommanderPersonId} navy={z.NavigationFlags} T{z.CurrentTownId} order={z.ActionOrderMode}/{z.ActionTargetTownId} ships={string.Join("/",z.ShipInstanceIds)}");
}
void Roster()=>Check("crew");
void Window(){Check("window");if(!bs.AtSea)Console.WriteLine($"window T{bs.CurrentTown} {Seed()}/{r.Schemes.Scheming()}");}
void WestBoard(string k){Check(k); Console.WriteLine($"E256={s.EventRecordState(256).Completed} E257={s.EventRecordState(257).Completed} E258={s.EventRecordState(258).Completed} E261={s.EventRecordState(261).Completed} held={string.Join("/",new[]{21,69,74,95,111,128,149,162}.Where(i=>Held(i)))}");}
void BuyBook(int item,int cap){
 // Reconstructed from the normal e63 GuildMenu/ItemInfo sequence, not a saved trace.
 if(!r.Guild.StockOf(13).Contains(item)||r.Guild.BasePrice(item)>cap)throw new Exception("stock");
 A(new EnterFacility(5));A(new SelectGuildMenu(0));A(new SelectItemSlot(item));
 if(s.Pending.Screen==ScreenId.ItemInfoView)A(new ConfirmItemInfo());
 if(s.Pending.Kind==PendingKind.YesNo)Y(true);
 if(s.Pending.Screen==ScreenId.ItemSelectView)A(new CancelItemSelect());
 if(s.Pending.Screen==ScreenId.GuildMenu)A(new SelectGuildMenu(5));
 if(!Held(item))throw new Exception("book");
}
void Send(int target,int num){int town=bs.CurrentTown;for(int i=0;i<num;i++){
 if(!r.Schemes.PlanTowns(4,town).Contains(target)||!r.Schemes.RegionRivals(town).Contains(4)||r.Schemes.FreePlayerSlot()<0||bs.Gold<26000)break;
 stage="酒館參謀傳話：克利福德軍在"+w.TownStatics[target].Name+"之惡評";if(s.Pending.Screen==ScreenId.TownSceneView)A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.EventChoiceMenu&&s.Pending.MenuOptions!.Any(x=>x.Text=="不接受"))A(new ChooseMenuItem(s.Pending.MenuOptions!.First(x=>x.Text=="不接受").Index));S("bar");if(s.Pending.Screen!=ScreenId.TavernMenu||!s.Pending.MenuOptions!.Any(z=>z.Index==3))break;
 A(new SelectTavernMenu(3));if(s.Pending.Screen!=ScreenId.PlanMenu||!s.Pending.MenuOptions!.Any(z=>z.Index==8))break;
 A(new ChooseMenuItem(8));if(s.Pending.Screen!=ScreenId.SelectForceView)break;A(new ChooseMenuItem(r.Schemes.RegionRivals(town).ToList().IndexOf(4)));if(s.Pending.Screen!=ScreenId.SelectTownView)break;A(new ChooseMenuItem(r.Schemes.PlanTowns(4,town).ToList().IndexOf(target)));S("confirm");if(s.Pending.Kind!=PendingKind.YesNo)break;Y(true);Check("SENT");Window();foreach(var q in w.SchemeSlots.Where(q=>q.Kind<=9&&q.ForceA==3&&q.ForceB==4))Console.WriteLine($"mail {q.Kind}→{q.TargetTownId} @ {q.ExpireTick}");}
 if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
}

void North(string tag){NS();Window();WestBoard(tag);
foreach(int i in new[]{0,1,2,4,5,9}){var t=w.Towns[i];var cal=Uw4.Core.Time.Calendar.At(w.WorldTick);Console.WriteLine($"QUOTE T{i} char={r.Palace.MinContractFee(i)} mil={r.Palace.MilitaryStep(i)} econ={t.EconomyDev/2} seed={(t.EconomyDev+t.MilitaryDev+i*7+47*((int)(w.WorldTick/(48*365))+cal.MonthIndex+cal.DayInMonth))%600}");}
if(!bs.AtSea){int sch=r.Schemes.Scheming();foreach(int town in new[]{0,1,2,5,9}){var t=w.Towns[town];var windows=new List<string>();for(int d=0;d<=25;d++){uint tick=w.WorldTick+(uint)(d*48);var cal=Uw4.Core.Time.Calendar.At(tick);int seed2=(t.EconomyDev+t.MilitaryDev+town*7+47*((int)(tick/(48*365))+cal.MonthIndex+cal.DayInMonth))%600;if(seed2<sch)windows.Add($"{tick/48}:{seed2}");} Console.WriteLine($"FROZEN T{town} {t.EconomyDev}+{t.MilitaryDev} role={sch} RIVAL={r.Schemes.HasPlanRival(town)} AIMS={string.Join(",",r.Schemes.PlanTowns(4,town))} {string.Join(" ",windows)}");}}
Console.WriteLine($"TREA E213={s.EventRecordState(213).Completed} E214={s.EventRecordState(214).Completed} #95={w.Items[95].Flags} #69={w.Items[69].Flags} #74={w.Items[74].Flags}");}

void RefillAt(int id){Harbor(id);stage=w.TownStatics[id].Name+"碼頭補給";A(new EnterFacility(3));if(s.Pending.MsgId==54)Y(true);if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));Gate("filled",39);for(int d=0;d<4&&bs.PlayerFleet.Fatigue>15;d++)Rest(1);if(bs.PlayerFleet.Fatigue>18)throw new Exception("too tired");}
void Explore(int id){var panel=s.Screen.Ocean!.Scene!.Panel;Console.WriteLine($"SEARCH {id} {X()}/{G()} radius={r.SeaSearch.Radius()} {panel.LatDir}{panel.LatValue} {panel.LonDir}{panel.LonValue}");A(new OpenExplore());S();if(s.Pending.Kind==PendingKind.YesNo)Y(true);S("result");Check("found="+Held(id));if(!Held(id)||bs.PlayerShips.Sum(x=>(int)x.SailorCount)!=55)throw new Exception("not found or losses");}

void Switch(int a,int b){A(new OpenDeck());A(new DeckOp(DeckOpKind.Slot,a));A(new DeckOp(DeckOpKind.Slot,b));A(new DeckOp(DeckOpKind.Leave));if(r.Deck.SlotOf(3)!=b)throw new Exception("role");}
void Lodge(){var pre=w.WorldTick;stage="旅館休息及等待酒館計畫時機";A(new EnterFacility(8));if(s.Pending.Screen==ScreenId.InnMenu){A(new SelectInnMenu(0));if(s.Pending.MsgId==1387)Y(true);}if(s.Pending.Screen==ScreenId.InnMenu)A(new SelectInnMenu(2));if(w.WorldTick!=pre+48)throw new Exception("inn");}
int Seed(){int at=bs.CurrentTown;var t=w.Towns[at];var cal=Uw4.Core.Time.Calendar.At(w.WorldTick);return (t.EconomyDev+t.MilitaryDev+at*7+47*((int)(w.WorldTick/(48*365))+cal.MonthIndex+cal.DayInMonth))%600;}


try{
int My(int i)=>r.Town.GetPlayerShare(i);int English(int i)=>r.Town.GetForceShare(i,4);int Vac(int i)=>100-w.Towns[i].ForceShares.Where(x=>x.ForceId<26).Sum(x=>(int)x.SharePercent);int Day()=>(int)(w.WorldTick/48);bool War()=>w.Forces[3].DiplomaticStates[4]==2;
void Chart(string op){
Console.WriteLine($"DATE n{nn} D{Day()}+{w.WorldTick%48} {op} gold={bs.Gold} north={w.Forces[3].SeaAreaInfluence[0]} war={War()} T0={My(0)}/{English(0)}/{Vac(0)} T1={My(1)}/{English(1)}/{Vac(1)} letter={Seed()}/{r.Schemes.Scheming()}");
foreach(var q in w.SchemeSlots.Where(q=>q.Kind<=9&&q.ForceA==3&&q.ForceB==4))Console.WriteLine($"MAIL kind{q.Kind} T{q.TargetTownId} due{q.ExpireTick} estD{(q.ExpireTick+47L)/48}");
if(Enumerable.Range(2,w.Towns.Length-2).Any(i=>English(i)>0))throw new Exception("F4 expanded");
}
void Afr(){
Console.WriteLine($"REGION {string.Join(",",w.Forces[3].SeaAreaInfluence)} #21={w.Items[21].Flags} #191={w.Items[191].Flags} INFO="+string.Join("/",Enumerable.Range(0,w.Items.Length).Where(i=>(w.Items[i].Flags&3)==1).Select(i=>$"{i}:{w.Items[i].Flags}")));
foreach(int i in new[]{9,28,29,31,32,33,73}){var t=w.Towns[i];Console.WriteLine($"AF T{i} e{t.EconomyDev} m{t.MilitaryDev} us{My(i)} open{Vac(i)} char{r.Palace.MinContractFee(i)} mil{r.Palace.MilitaryStep(i)} pools={t.EconomyInvestAccum}/{t.MilitaryInvestAccum} shares="+string.Join("/",t.ForceShares.Where(x=>x.ForceId<26&&x.SharePercent>0).Select(x=>$"{x.ForceId}:{x.SharePercent}")));}}

void NewWorld(){var f=w.Forces[19];Console.WriteLine($"F19 cap={f.CapitalTownId} gold={f.TreasuryGold} points={f.SeaAreaInfluence[6]} self={w.Forces[3].SeaAreaInfluence[6]} cargo={string.Join("/",bs.PlayerShips.Select(a=>a.RoomTypes.Count(z=>z==10)))} dip={w.Forces[3].DiplomaticStates[19]} E51={s.EventRecordState(51).Completed} #21={w.Items[21].Flags} days={MinFood()} fat={bs.PlayerFleet.Fatigue}");
foreach(int i in Enumerable.Range(61,11)){var t=w.Towns[i];Console.WriteLine($"NW T{i} e{t.EconomyDev} m{t.MilitaryDev} own{My(i)} open{Vac(i)} char{r.Palace.MinContractFee(i)} mil{r.Palace.MilitaryStep(i)} pools={t.EconomyInvestAccum}/{t.MilitaryInvestAccum} shares="+string.Join("/",t.ForceShares.Where(x=>x.ForceId<26&&x.SharePercent>0).Select(x=>$"{x.ForceId}:{x.SharePercent}")));}}
void Report(string tag){
 Gate(tag,6);Check(tag);NS();NewWorld();foreach(var z in w.Fleets.Where(z=>z.CommanderPersonId is 54 or 70 or 72 or 75))Console.WriteLine($"P{z.CommanderPersonId} navy={z.NavigationFlags} T{z.CurrentTownId} order={z.ActionOrderMode}/{z.ActionTargetTownId} ships={string.Join("/",z.ShipInstanceIds)}");}

void Gossip(int id,int item){
 Harbor(id);stage=w.TownStatics[id].Name+"酒館請眾人喝酒、聽新大陸傳聞";A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.EventChoiceMenu&&s.Pending.MenuOptions!.Any(x=>x.Text=="不接受"))A(new ChooseMenuItem(s.Pending.MenuOptions!.First(x=>x.Text=="不接受").Index));S("tavern");if(s.Pending.Screen!=ScreenId.TavernMenu)throw new Exception("tavern");
 if((w.Items[item].Flags&1)==0){A(new SelectTavernMenu(1));S("treat");if(s.Pending.Kind==PendingKind.YesNo)Y(true);Check("treated");}Console.WriteLine($"#54={w.Items[54].Flags} #62={w.Items[62].Flags} P54={w.Persons[54].TalkMark}");
 for(int i=0;i<3&&w.Persons[54].TalkMark==0&&s.Pending.Screen==ScreenId.TavernMenu;i++){A(new SelectTavernMenu(0));if(s.Pending.MsgId==64)Y(false);Console.WriteLine($"drink{i} P54={w.Persons[54].TalkMark}");}
 if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));Harbor(id);if((w.Items[item].Flags&1)==0||w.Persons[54].TalkMark==0)throw new Exception("rumor unknown");
}

void Place(int town,int amount,int budget){
 int rate=r.Palace.MinContractFee(town);int facility=r.Town.IsFacilityOpen(town,6)?6:7;
 if(!r.Town.IsFacilityOpen(town,facility)||bs.Gold<300000||My(town)>0||Vac(town)<amount||amount*rate>budget)throw new Exception("no appropriate vacancy");
 stage=w.TownStatics[town].Name+"戰時，與總督正常簽約";var cash=bs.Gold;
 A(new EnterFacility(facility));if(s.Pending.Screen!=ScreenId.PalaceMenu)throw new Exception("governor");A(new ChooseMenuItem(0));var pad=s.Screen.InvestmentPad;
 if(pad==null||pad.Step!=rate||!pad.Slots.Any(q=>q.ClickAmount==rate*amount))throw new Exception("price discrepancy");
 A(new CommercialInvest(rate*amount));if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));
 Console.WriteLine($"PAID T{town} {amount}×{rate}, actual={cash-bs.Gold} shares={My(town)}");if(My(town)<1||cash-bs.Gold!=rate*amount)throw new Exception("stake");
}
void Post19(int target,int num){int town=bs.CurrentTown;for(int i=0;i<num;i++){
 if(!r.Schemes.PlanTowns(19,town).Contains(target)||!r.Schemes.RegionRivals(town).Contains(19)||r.Schemes.FreePlayerSlot()<0||bs.Gold<26000)break;
 stage="酒館參謀傳話：埃斯康特軍在"+w.TownStatics[target].Name+"之惡評";if(s.Pending.Screen==ScreenId.TownSceneView)A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.EventChoiceMenu&&s.Pending.MenuOptions!.Any(x=>x.Text=="不接受"))A(new ChooseMenuItem(s.Pending.MenuOptions!.First(x=>x.Text=="不接受").Index));S("bar");Console.WriteLine("menu "+string.Join("/",s.Pending.MenuOptions!.Select(m=>m.Text)));if(s.Pending.Screen!=ScreenId.TavernMenu||!s.Pending.MenuOptions!.Any(z=>z.Index==3))break;
 A(new SelectTavernMenu(3));if(s.Pending.Screen!=ScreenId.PlanMenu||!s.Pending.MenuOptions!.Any(z=>z.Index==8))break;
 A(new ChooseMenuItem(8));if(s.Pending.Screen!=ScreenId.SelectForceView)break;A(new ChooseMenuItem(r.Schemes.RegionRivals(town).ToList().IndexOf(19)));if(s.Pending.Screen!=ScreenId.SelectTownView)break;A(new ChooseMenuItem(r.Schemes.PlanTowns(19,town).ToList().IndexOf(target)));S("confirm");if(s.Pending.Kind!=PendingKind.YesNo)break;Y(true);Check("SENT");Window();foreach(var q in w.SchemeSlots.Where(q=>q.Kind<=9&&q.ForceA==3&&q.ForceB==19))Console.WriteLine($"mail {q.Kind}→{q.TargetTownId} @ {q.ExpireTick}");}
 if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
}


void Print19(){NS();Window();NewWorld();Console.WriteLine("possible "+string.Join(",",r.Schemes.PlanTowns(19,bs.CurrentTown)));foreach(var q in w.SchemeSlots.Where(q=>q.Kind<=9&&q.ForceA==3&&q.ForceB==19))Console.WriteLine($"mail {q.Kind}→{q.TargetTownId} @ {q.ExpireTick}");}
void Sale(int item){
 if(!Held(item)||!r.Guild.OwnedItems().Contains(item))throw new Exception("item sale availability");
 stage=w.TownStatics[bs.CurrentTown].Name+"，將所得寶物售予公會";long funds=bs.Gold;A(new SelectGuildMenu(1));A(new SelectItemSlot(item));S("offer");if(s.Pending.MsgId==1274)Y(true);if(Held(item))throw new Exception("sale");if(s.Pending.Screen==ScreenId.ItemSelectView)A(new CancelItemSelect());Console.WriteLine($"SALE {item} gain={bs.Gold-funds} acc={r.Ability.CalcAccountingCap(3)}");}

void Sell(int item){
 Harbor(65);Switch(12,19);A(new EnterFacility(5));if(s.Pending.Screen!=ScreenId.GuildMenu)throw new Exception("guild");Sale(item);A(new SelectGuildMenu(5));Harbor(65);Switch(19,12);Check("income");}
void Invest(int port,int bags){
 Harbor(port);
 int our=My(port);int foe=r.Town.GetForceShare(port,19);
 bool cap=w.Forces[19].CapitalTownId==port;
 bool mil=r.Palace.MilitaryStep(port)<w.Towns[port].EconomyDev/2;
 int cost=mil?r.Palace.MilitaryStep(port):w.Towns[port].EconomyDev/2;
 if(our<1||w.Forces[3].DiplomaticStates[19]!=2||bags<1||bags>20||foe<1||bags>foe+Vac(port)-(cap?4:0)||bs.Gold<300000+bags*cost||cost>1650)throw new Exception("terms");
 long cash=bs.Gold;var before=w.WorldTick;stage=w.TownStatics[port].Name+(mil?"軍事投資":"商業投資");
 if(mil){A(new EnterFacility(r.Town.IsFacilityOpen(port,6)?6:7));if(s.Pending.Screen!=ScreenId.PalaceMenu)throw new Exception("palace");A(new ChooseMenuItem(1));}
 else{A(new EnterFacility(1));if(s.Pending.Kind!=PendingKind.Menu)throw new Exception("market");A(new SelectTradeMenu(1));}
 var pad=s.Screen.InvestmentPad;if(pad==null||pad.Step!=cost||!pad.Slots.Any(q=>q.ClickAmount==cost*bags))throw new Exception("price");
 A(new CommercialInvest(cost*bags));
 if(mil)A(new ChooseMenuItem(7));else A(new SelectTradeMenu(3));
 Console.WriteLine($"BATCH T{port} {our}→{My(port)} F19 {foe}→{r.Town.GetForceShare(port,19)} {cost}×{bags} paid={cash-bs.Gold} D{Day()}");Print19();if(w.WorldTick!=before+48||My(port)<=our||bs.Gold<300000)throw new Exception("renegotiate");
}
void SailOut(){allowExit=true;stage="猶加敦海峽遭遇，以北方開水面全帆脫離";
string intro=string.Join("|",s.Screen.Dialogs.Select(z=>z.Line.ShownText));Console.WriteLine(intro);Console.WriteLine($"TRUE FLEET {s.Screen.Dialogs.FirstOrDefault()?.Line.ShownText}");S("encounter");Drain();NS();
bool Battle()=>s.Pending.Screen==ScreenId.NavalBattleView&&s.Pending.Kind==PendingKind.Action;
if(!Battle()||s.Screen.NavalBattle?.Siege!=null)throw new Exception("not encounter");
var starttime=w.WorldTick;
void Plot(){
Console.WriteLine($"ETA {w.WorldTick-starttime} {X()}/{G()} h={s.Screen.Ocean?.Heading} sail={s.Screen.Ocean?.SailAngle} wind={s.Screen.Ocean?.WindAngle}");
if(s.Screen.NavalBattle is {} b)Console.WriteLine(string.Join("|",b.Ships.Where(o=>o.ShipSlot==0||o.ParticipantSlot==0).Select(o=>$"F{o.FleetId} {o.CaptainName} crew={o.SailorCount} hp={o.Durability}")));}
Plot();if(r.Sailing.IsHalfSail)A(new ToggleHalfSail(false));var hd=wheels.MinBy(p=>Math.Abs(p.h-(intro.Contains("北")?15:6)));A(new SteerWheel(hd.x,hd.y));
for(int j=0;j<72&&Battle()&&w.WorldTick<starttime+72;j++){


 while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"保持航向觀察脫離","正常",true)).K=="c"){}
 if(j%4==3)Plot();
 if(s.Screen.NavalBattle is {} b&&b.Ships.Where(o=>o.ParticipantSlot==0).Sum(o=>o.SailorCount)<55)throw new Exception("loss");
 if(s.Screen.Dialogs.Count>0||s.Pending.Kind==PendingKind.EventDialog){S("escape");Drain();}}
Plot();NS();allowExit=false;Check("post exit");if(!Sea()||bs.PlayerShips.Count()!=2||bs.PlayerShips.Sum(z=>(int)z.SailorCount)<55||!bs.PlayerShips.Any(a=>Uw4.Core.Rules.ShipyardRules.FigureheadOf(a)==114))throw new Exception("stop");}


SailOut();destination=66;oldX=X();oldY=G();oldT=(int)w.WorldTick;Report("post");stage="過岬向西沿半島北岸進美利達";
if(G()>7445)Way(X(),7410,29,12,1);Way(10230,7440,18,10,1);FinishHarbor(66,10072,7608);Report("T66");Print19();
if(w.Forces[19].CapitalTownId!=66||r.Palace.MinContractFee(66)>691||r.Palace.MilitaryStep(66)>450||Vac(66)<16||r.Town.GetForceShare(66,19)!=63)throw new Exception("ask"); 
if(Day()>=749)throw new Exception("window");Place(66,16,11056);
for(int i=0;i<4&&Day()<749&&My(66)<96;i++)Invest(66,Math.Min(20,96-My(66)));
Report("review");Print19();
}catch(Exception e){Console.WriteLine(e);}
if(Sea())Log("stop");Check("END");tape.End(new TapeEnd{Stop="未完賽：BOT01 503003 由D424重錄，非WgTY",Ops=nn,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
