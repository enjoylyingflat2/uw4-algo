using Uw4.Bot.Nav;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;

if(args.Length!=2)throw new ArgumentException("Usage: Opening <game repo> <out.tape.jsonl>");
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
 if(act is SelectAutoSailTarget || act is SailStep { FramePhase: not null })throw new InvalidOperationException("not a legal A input");
 Step(new TrialOp(TrialOpKind.Submit,act,false,stage,act.GetType().Name,"正常"));Drain();
}
void SailInput(PlayerAction act){
 if(act is SailStep step){
  if(step.FramePhase is not null)throw new InvalidOperationException("invalid A frame phase");
  while(Step(new TrialOp(TrialOpKind.SeaStep,step,false,stage,"手動航海","正常",true)).K=="c"){}
  Drain();
 }else A(act);
}
void Y(bool yes){Step(new TrialOp(TrialOpKind.YesNo,null,yes,stage,yes?"選是":"選否","正常"));Drain();}
var w=bs.World;var r=bs.Queries.For(w);var nav=new SeaNavigator(bs,bs.Queries,new List<string>());
void S(string name=""){
 Console.WriteLine($"{name} n={nn} t={w.WorldTick} T{bs.CurrentTown} gold={bs.Gold} days={nav.SailableDays()} fatigue={bs.PlayerFleet.Fatigue} crew="+string.Join(",",bs.PlayerShips.Select(a=>a.SailorCount))+$" {s.Pending.Screen} {s.Pending.MsgId} {s.Pending.Text}");
}
void SailTo(int id){
 var name=w.TownStatics[id].Name;stage=$"航往{name}";
 if(!bs.AtSea){
  A(new EnterFacility(3));S();if(s.Pending.MsgId==54)Y(true);
  A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
  A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));S("depart");
 }
 nav.SetDestination(SeaDestination.Town(w,id,name));int fights=0;
 for(int i=0;i<850&&s.Pending.Screen!=ScreenId.TownSceneView;i++){
  if(s.Pending.Kind==PendingKind.YesNo){
   if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76)Y(s.Pending.Text!.Contains(name));else throw new Exception($"prompt {s.Pending.MsgId}");
  }else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>2){
   if(i%45==0)Console.WriteLine($"SEA {w.WorldTick} pos={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} toward {id} days={nav.SailableDays()}");
   SailInput(nav.NextAction());
  }else if(s.Pending.Screen==ScreenId.NavalBattleView&&fights++<2){
   var ctrl=new Uw4.Bot.Player.NavalBattleController(bs,nav,new List<string>(),new());ctrl.OnBattleStart();
   for(int j=0;j<240&&s.Pending.Screen==ScreenId.NavalBattleView;j++){var act=ctrl.NextAction(s.Screen.NavalBattle);if(ctrl.Stance!="撤退")break;A(act);}
   if(s.Pending.Screen==ScreenId.NavalBattleView)throw new Exception("retreat incomplete");
   nav.SetDestination(SeaDestination.Town(w,id,name));S("retreat");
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
 void TradeEast(int to,bool unload,bool buy){stage=$"跑商：{w.TownStatics[bs.CurrentTown].Name}";
  int at=bs.CurrentTown;long cash=bs.Gold;
  var lots=Enumerable.Range(0,5).Select(i=>(slot:i,id:r.Specialty.GetSpecialtyCommodity(at,i,true), g:r.Specialty.GetSpecialtyGrade(at,i))).Where(x=>x.id>=0&&x.id<106).Select(x=>(x.slot,x.id,max:r.Cart.GetBuyQuota(at,x.slot),buy:r.Prices.GetBuyPrice(at,x.id,x.g),sell:r.Prices.GetSellPrice(to,x.id,x.g))).Where(x=>x.max>0&&x.sell>x.buy).OrderByDescending(x=>x.sell-x.buy).ToArray();
  Console.WriteLine("MARKET "+at+" to="+to+" "+string.Join(" ",lots));
  A(new EnterFacility(1));A(new SelectTradeMenu(0));
  if(unload)for(int ship=0;ship<2;ship++){A(new SelectShip(ship));A(new SellAll());}
  if(buy){
   int filled=0;
   foreach(var l in lots)for(int q=0;q<l.max&&filled<6&&cash-l.buy>=9000;q++){
     int row=Array.FindIndex(w.TradeCart.OfferRows,x=>x.SlotIndex==l.slot&&x.RemainingBuyable>0);if(row<0)break;
     A(new SelectShip(filled/3));int old=(int)w.TradeCart.TotalExpense;A(new BuySpecialty(row));
     if(w.TradeCart.TotalExpense==old)throw new Exception("empty purchase");cash-=l.buy; filled++;
   }
  }
  A(new ConfirmTrade());if(s.Pending.Kind==PendingKind.YesNo)Y(true);
  if(s.Pending.Screen==ScreenId.TradeMenu)A(new SelectTradeMenu(3));S("traded");
 }

try {
A(new ChooseMenuItem(1));A(new ChooseMenuItem(3));A(new ChooseMenuItem(0));
if(s.Pending.Screen!=ScreenId.TownSceneView||bs.CurrentTown!=54)throw new InvalidOperationException("opening not at Hangzhou");
Fact("Chosen title seed "+seed.ToString());
Letter("親善");Fact("First good-faith sent");
TradeEast(55,false,true);SailTo(55);
TradeEast(54,true,true);SailTo(54);TradeEast(55,true,false);Fact("Completed first trading cycle");
var variant="chosen seed "+seed.ToString();
Fact("BEFORE TRUCE "+variant);Console.WriteLine($"TOTALS {w.Forces[3].SeaAreaInfluence.Sum(v=>(int)v)}/{w.Forces[17].SeaAreaInfluence.Sum(v=>(int)v)}");
Letter("停戰");Fact("DISPATCHED");Console.WriteLine($"EL={r.Ability.GetPersonStat(3,7,5,0)} posture={w.Forces[3].StrategicPosture[1]}/{w.Forces[17].StrategicPosture[1]}");
bool Pending()=>w.SchemeSlots.Any(q=>q.Kind==3&&q.ForceA==3&&q.ForceB==17);
if(!Pending())throw new Exception("no letter");
for(int i=0;i<4&&Pending();i++){
 int dst=bs.CurrentTown==54?55:54;
 // Immediately embark and use remaining cargo when already loaded.
 TradeEast(dst,true,true);
 SailTo(dst);Fact("real trade route");
}
Fact("FINAL "+variant);for(int q=54;q<=59;q++)Console.WriteLine($"PORT {q} {w.TownStatics[q].Name} player={r.Town.GetPlayerShare(q)} dev={w.Towns[q].EconomyDev}/{w.Towns[q].MilitaryDev} shares={string.Join(" ",w.Towns[q].ForceShares.Select(x=>$"{x.ForceId}:{x.SharePercent}"))}");Console.WriteLine($"TOTALS {w.Forces[3].SeaAreaInfluence.Sum(v=>(int)v)}/{w.Forces[17].SeaAreaInfluence.Sum(v=>(int)v)} E108={s.EventRecordState(108).Completed} hash={driver.SignNow()}");

if(w.Forces[3].DiplomaticStates[17]==0){
  static string Ds(ulong t)=>$"D{t/48}+{t%48}";
  void Facts(string k){Fact(k);Console.WriteLine($"RANKS "+string.Join(" ",Enumerable.Range(0,24).Where(i=>w.Forces[i].CapitalTownId!=98).OrderByDescending(i=>w.Forces[i].SeaAreaInfluence[5]).Take(5).Select(i=>$"{i}:{w.Forces[i].SeaAreaInfluence[5]}"))+$" E108={s.EventRecordState(108).Completed} item186={(w.Items[186].Flags&4)!=0} F17capital={w.Forces[17].CapitalTownId}");}
  void Invest(int points){A(new EnterFacility(6)); while(points>0){A(new ChooseMenuItem(1));int step=(int)s.Pending.MinAmount;int add=Math.Min(20,points);int paid=add*step;Console.WriteLine($"COST {bs.CurrentTown} {add}% at {step}; cash={bs.Gold}");if(bs.Gold-paid<12000||paid>s.Pending.MaxAmount)throw new Exception("below 12k reserve");
   A(new CommercialInvest(paid));points-=add;}
   A(new LeaveFacility());Facts("After investment");}
  Facts("pre-E108");A(new EnterFacility(5));Facts("pre-E108 observed guild");if(s.Pending.Screen==ScreenId.GuildMenu) A(new SelectGuildMenu(5));
  for(int lap=0;lap<3;lap++){
    TradeEast(55,true,true);SailTo(55);TradeEast(54,true,true);
    if(lap==0)Invest(40);
    else if(lap==1)Invest(18);
    SailTo(54);TradeEast(55,true,false);
    if(lap==1){int points=Math.Min(20,(int)((bs.Gold-14000)/2000));if(points>0) Invest(points);}
    Facts("loop end "+lap);
    if(w.Forces[3].SeaAreaInfluence[5]>=w.Forces[17].SeaAreaInfluence[5])break;
  }
  A(new EnterFacility(5));Facts("E108 check");Console.WriteLine($"E108 END {Ds((ulong)w.WorldTick)} {driver.SignNow()}");
}
} catch(Exception ex){Console.Error.WriteLine(ex.ToString());Environment.ExitCode=1;}
bool reached=s.EventRecordState(108).Completed&&(w.Items[186].Flags&4)!=0;
tape.End(new TapeEnd{Stop=reached?"未完賽：E108／#186 已核對":"未完賽：路線中斷",Ops=driver.Ops,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
Console.WriteLine($"FINAL {driver.Ops} {w.WorldTick} {reached} {head.DataFingerprint}");
