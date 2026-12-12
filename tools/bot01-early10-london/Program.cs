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
bool continuing=false;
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
int waypoint=0;(int x,int y)[] steps=[];bool southward=true;bool returning=false,init=false,west=false;int leg=0;
void SailInput(PlayerAction act){
 if(act is ToggleHalfSail){A(act);for(int i=0;i<15;i++){while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"全帆順著出港方向走半秒","正常",true)).K=="c"){} Drain();}return;}
 void Input(PlayerAction a,string d)=>Step(new TrialOp(TrialOpKind.Submit,a,false,stage,d,"正常"));
 while(act is TurnSail)act=nav.NextAction(); // offline recommendations only
 if(act is not SailStep st || st.Heading is not int h)throw new Exception(act.ToString());
 bool trim=false;int rot=4;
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
 if(southward&&w.WorldTick<9696&&!returning && bs.PlayerFleet.PosY>=6670 && bs.PlayerFleet.PosY<6800 && bs.PlayerFleet.PosX>=33580)h=140;
 if(southward&&w.WorldTick<9696&&!returning&&bs.PlayerShips.Count()>=4&&bs.PlayerFleet.PosY>=6800&&bs.PlayerFleet.PosY<7150)h=r.Sailing.DirectionTo(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,33377,7162); if(steps.Length>0){
int xx=bs.PlayerFleet.PosX,yy=bs.PlayerFleet.PosY;
while(waypoint<steps.Length-1&&double.Hypot(xx-steps[waypoint].x,yy-steps[waypoint].y)<45)waypoint++;
var aim=steps[waypoint];h=r.Sailing.DirectionTo(xx,yy,aim.x,aim.y);
var ocean=s.Screen.Ocean!;
if(w.WorldTick>=32450&&h>=222&&ocean.SailAngle==196){trim=true;rot=4;init=true;}else if(w.WorldTick>=30220&&ocean.SailAngle==0&&h>150&&h<220){trim=true;rot=-4;init=true;}else if(w.WorldTick>=18728&&yy<6490&&h>15&&h<50&&ocean.SailAngle==0){trim=true;rot=4;init=true;}else if(w.WorldTick>=11674&&bs.PlayerFleet.PosX<23600&&h>=163&&h<=203&&ocean.WindAngle<30&&ocean.SailAngle!=60&&ocean.SailAngle!=63){trim=true;rot=4;init=true;}else if(w.WorldTick>=18926&&ocean.WindAngle>225&&h>=150&&h<217&&ocean.SailAngle!=60&&ocean.SailAngle!=63){trim=true;rot=4;init=true;}else if((w.WorldTick<5713||w.WorldTick>6831||waypoint>=1)&&(!init||(w.WorldTick>10524&&w.WorldTick<11434))&&Math.Abs(((h-ocean.Heading+384)%256)-128)<14){int diff=((nav.BestSailAngle(h,xx,yy)-ocean.SailAngle+384)%256)-128; if(Math.Abs(diff)>(w.WorldTick>10524?54:34)){trim=true;init=true;rot=diff<0?-4:4;}}
}else if(w.WorldTick>=10927){int xx=bs.PlayerFleet.PosX,yy=bs.PlayerFleet.PosY;h=yy<8810&&xx>32120?r.Sailing.DirectionTo(xx,yy,32120,8840):r.Sailing.DirectionTo(xx,yy,31944,8840);if(!init&&yy>=7580){init=true;trim=true;}}var pick=wheels.MinBy(p=>Math.Abs(((p.h-h+384)%256)-128));
 var o=s.Screen.Ocean!;
 Console.WriteLine($"{nn} {w.WorldTick} {bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} rudder {o.Rudder} to {pick.h} heading {o.Heading} sail {o.SailAngle} wind {o.WindAngle} {o.WindSpeed}");
 if(trim)Input(new HoldControls(null,rot),rot>0?"按住右鍵半秒":"按住左鍵半秒");
 else if(o.Rudder is null || Math.Abs(((pick.h-o.Rudder.Value+384)%256)-128)>5){
   int minutes=(int)Math.Round(pick.h*720.0/256);
   Input(new SteerWheel(pick.x,pick.y),$"點舵輪 {(minutes/60==0?12:minutes/60)}:{minutes%60:00} 方向 ({568+pick.x},{384+pick.y})");
 }
 for(int i=0;i<(trim?30:15);i++){
   while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"保持航向","正常",true)).K=="c"){}
   bool interrupted=s.Pending.Screen!=ScreenId.OceanSceneView||s.Pending.Kind!=PendingKind.Action||s.Screen.Dialogs.Count>0;
   Drain();
   if(trim&&i==14)Input(new HoldControls(null,0),"放開調帆鍵，維持航向半秒");
   if(interrupted)break;
 }
}
void Y(bool yes){Step(new TrialOp(TrialOpKind.YesNo,null,yes,stage,yes?"選是":"選否","正常"));Drain();}
void S(string name=""){
 Console.WriteLine($"{name} n={nn} t={w.WorldTick} T{bs.CurrentTown} gold={bs.Gold} days={nav.SailableDays()} fatigue={bs.PlayerFleet.Fatigue} crew="+string.Join(",",bs.PlayerShips.Select(a=>a.SailorCount))+$" {s.Pending.Screen} {s.Pending.MsgId} {s.Pending.Text}");
}
void SailTo(int id){void Input(PlayerAction a,string d)=>Step(new TrialOp(TrialOpKind.Submit,a,false,stage,d,"正常"));void Hull(){Console.WriteLine("HULL "+string.Join(",",bs.PlayerShips.Select(x=>$"{x.Durability}/{x.MaxDurability}")));}
 var name=w.TownStatics[id].Name;stage=$"航往{name}";
 if(!bs.AtSea){
  A(new EnterFacility(3));S();if(s.Pending.MsgId==54)Y(true);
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
 nav.SetDestination(SeaDestination.Town(w,id,name));var dawn=w.WorldTick;int fights=0,px=0,py=0,pt=0;
 for(int i=0;i<850&&s.Pending.Screen!=ScreenId.TownSceneView;i++){
  if(s.Pending.Kind==PendingKind.YesNo){
   if(id==11&&s.Pending.MsgId==54){S("arrival supplies");Y(true);if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));}else if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76)Y(s.Pending.Text!.Contains(name));else throw new Exception($"prompt {s.Pending.MsgId}");
   }else if(s.Pending.Screen==ScreenId.EventChoiceMenu&&id>=61&&s.Pending.MenuOptions!.Any(z=>z.Text.Contains("看看情況"))){A(new ChooseMenuItem(s.Pending.MenuOptions!.First(z=>z.Text.Contains("看看情況")).Index));}else if(s.Pending.Screen==ScreenId.EventChoiceMenu&&id==11&&s.Pending.MenuOptions!.Any(z=>z.Text=="付錢吧")){A(new ChooseMenuItem(0));}else if(s.Pending.Screen==ScreenId.PlazaMenu&&id==13){A(new ChooseMenuItem(7));}else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>2){
   if(id==32&&w.WorldTick>dawn+360&&w.WorldTick>40971&&((bs.PlayerFleet.PosX-14104)*2200 < (w.WorldTick-dawn)*3952))throw new Exception("insufficient eastward rate");if(w.WorldTick>=25907){if((id==17?w.WorldTick>27507:w.WorldTick>dawn+2310)||bs.PlayerFleet.Fatigue>(id>=61||w.WorldTick>=40971?83:55))throw new Exception("budget");if(Math.Abs(bs.PlayerFleet.PosX-px)+Math.Abs(bs.PlayerFleet.PosY-py)>12){px=bs.PlayerFleet.PosX;py=bs.PlayerFleet.PosY;pt=(int)w.WorldTick;}else if(w.WorldTick-pt>=90)throw new Exception("stalled");}if(i>80&&i%8==0&&id==15&&bs.PlayerFleet.Fatigue>=98)throw new Exception("safe stop");if(i%45==0)Console.WriteLine($"SEA {w.WorldTick} pos={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} toward {id} days={nav.SailableDays()}");
   SailInput(nav.NextAction());
  }else if(s.Pending.Screen==ScreenId.NavalBattleView&&fights++<2){
   if(id==17&&w.WorldTick>25657){int fid=w.BattleParticipantSlots.First(x=>x.FleetId!=3&&x.FleetId<70).FleetId;var f=w.Fleets[fid];Console.WriteLine($"PIRATE {fid} commander={f.CommanderPersonId} mode={f.ActionOrderMode} xy={f.PosX}/{f.PosY} player={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY}");Hull();var esc=r.Sailing.DirectionTo(f.PosX,f.PosY,bs.PlayerFleet.PosX,bs.PlayerFleet.PosY);var wh=wheels.MinBy(p=>Math.Abs(((p.h-esc+384)%256)-128));Input(new SteerWheel(wh.x,wh.y),$"點舵輪避開襲船 ({568+wh.x},{384+wh.y})");}else if(id!=15||w.WorldTick<19822)throw new Exception("海戰，停止");S("遭遇");for(int g=0;g<130&&s.Pending.Screen==ScreenId.NavalBattleView&&s.Pending.Kind==PendingKind.Action;g++){while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"保持航向避開遭遇","正常",true)).K=="c"){}Drain();}S("海戰後");Hull();if(id==17){steps=[(22648,5976),(22500,6080),(22360,6008),(21704,5880)];waypoint=0;init=false;}if(w.WorldTick>=25657&&bs.PlayerShips.Sum(z=>z.SailorCount)!=114)throw new Exception("損員");if(s.Pending.Screen==ScreenId.NavalBattleView)throw new Exception("海戰未脫離");
  }else{
   S("stopped");if(s.Pending.MenuOptions!=null)Console.WriteLine("CHOICES "+string.Join(",",s.Pending.MenuOptions.Select(x=>$"{x.Index}:{x.Text}")));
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
  var lots=Enumerable.Range(0,5).Select(i=>(slot:i,id:r.Specialty.GetSpecialtyCommodity(at,i,true), g:r.Specialty.GetSpecialtyGrade(at,i))).Where(x=>x.id>=0&&x.id<106).Select(x=>(x.slot,x.id,max:at==25?1:r.Cart.GetBuyQuota(at,x.slot),buy:r.Prices.GetBuyPrice(at,x.id,x.g),sell:r.Prices.GetSellPrice(to,x.id,x.g))).Where(x=>x.max>0&&x.sell>x.buy).OrderByDescending(x=>continuing?(x.sell-x.buy)/Math.Max(1.0,x.buy):x.sell-x.buy).ToArray();
  Console.WriteLine("MARKET "+at+" to="+to+" "+string.Join(" ",lots));
  A(new EnterFacility(1));A(new SelectTradeMenu(0));
  if(unload)for(int ship=0;ship<bs.PlayerShips.Count();ship++){if(!bs.PlayerShips.ElementAt(ship).CargoSlots.Any(z=>z.CommodityId<106))continue;if(w.TradeCart.SelectedShipSlot!=ship)A(new SelectShip(ship));A(new SellAll());}
  if(buy){
   int filled=0;
   foreach(var l in lots)for(int q=0;q<l.max&&filled<(bs.PlayerShips.Count()==2?6:bs.PlayerShips.Count()==5?15:10)&&cash-l.buy>=(continuing?12200:9000);q++){
     int row=Array.FindIndex(w.TradeCart.OfferRows,x=>x.SlotIndex==l.slot&&x.RemainingBuyable>0);if(row<0)break;
     int target=filled<6?filled/3:filled>=10?4:2+(filled-6)/2;if(w.TradeCart.SelectedShipSlot!=target)A(new SelectShip(target));int old=(int)w.TradeCart.TotalExpense;A(new BuySpecialty(row));
     if(w.TradeCart.TotalExpense==old)throw new Exception("empty purchase");cash-=l.buy; filled++;
   }
  }
  A(new ConfirmTrade());if(s.Pending.Kind==PendingKind.YesNo)Y(true);
  if(s.Pending.Screen==ScreenId.TradeMenu)A(new SelectTradeMenu(3));S("traded");Console.WriteLine("LOAD "+string.Join(",",bs.PlayerShips.SelectMany(x=>x.CargoSlots).Where(z=>z.CommodityId<106).Select(z=>z.CommodityId)));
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
if(w.WorldTick!=954||driver.SignNow()!="2a0d804f95f20850")throw new Exception("prefix mismatch");
returning=false;Letter("停戰");Fact("停戰已寄");
for(int n=2;n<=2&&bs.ElapsedDays<140;n++){
 returning=false;init=false;west=false;leg=0;
 TradeEast(55,false,true);SailTo(55);
 returning=true;TradeEast(54,true,true);SailTo(54);TradeEast(55,true,false);Fact($"回航{n}售清");
 if(bs.Gold>=120000)break;
}

if(w.WorldTick!=2006||bs.Gold!=78027)throw new Exception("D41 mismatch");
if(args.Length==3){
 stage="買船驗證";
 A(new EnterFacility(2));if(s.Pending.MsgId==947)Y(false);A(new SelectShipyardMenu(0));
 for(int i=0;i<2;i++){
 A(new SelectShipyardBuyMenu(0));var choices=s.Pending.ShipChoices!.ToList();int idx=choices.FindIndex(c=>c.ShipTypeId==27);
 if(idx<0||choices[idx].Price!=1700)throw new Exception("quote");
 A(new SelectShipSlot(idx));if(s.Pending.MsgId!=257)throw new Exception("257");Y(true);A(new ConfirmShipName());if(s.Pending.MsgId!=310)throw new Exception("310");Y(true);}
 A(new SelectShipyardBuyMenu(2));A(new SelectShipyardMenu(5)); A(new OpenCrewAlloc());
 foreach(var k in new[]{0,2,3,0}){var v=s.Screen.CrewAlloc!; int cnt=k==0&&v.Rows[0].Count<57?v.MaxTargetFor(k):v.ReqTargetFor(k);Console.WriteLine($"CREW {k} {cnt}"); A(new AdjustCrewAlloc(k,cnt));}
 A(new ConfirmCrewAlloc());S("crew set");
}
int[] towns={54,55,56,57,58,59,60,61,80,81,82,83,84,85,86,87,88,89,90,91,92,93};
void Scan(int t){
var tw=w.Towns[t];Console.WriteLine($"PORT {t} {w.TownStatics[t].Name} inv={r.Investment.CalcInvestRange(t,0)} contract={r.Palace.MinContractFee(t)} seen={r.Town.IsTownDiscovered(t)} shares="+string.Join("/",tw.ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}")));
for(int j=0;j<5;j++){var z=tw.SpecialtySlots[j];int item=r.Specialty.GetSpecialtyCommodity(t,j,true);if(item>=106)continue;
var g=r.Specialty.GetSpecialtyGrade(t,j);Console.WriteLine($"# {item} cap={w.TownStatics[t].SpecialtySlots[j].BaseSupply*(tw.EconomyDev/50+100)/100} stock={z.Stock} bought={z.MonthlyBought} quota={r.Cart.GetBuyQuota(t,j)} buy={r.Prices.GetBuyPrice(t,item,g)} sell(19,17,28,20)="+string.Join(",",new[]{19,17,28,20}.Select(x=>r.Prices.GetSellPrice(x,item,g))));}}
for(int n=3;n<=4&&w.WorldTick<7000&&bs.Gold<200000;n++){
returning=false;init=false;west=false;leg=0;
TradeEast(55,false,true);SailTo(55);
if(n==4){TradeEast(56,true,true);southward=false;SailTo(56);Scan(56);if(r.Town.GetPlayerShare(56)==0&&w.Towns[56].ForceShares.Any(x=>x.ForceId==26)){int f=r.Town.IsFacilityOpen(56,6)?6:7;if(!r.Town.IsFacilityOpen(56,f))throw new Exception("no office"); stage="澳門合約";A(new EnterFacility(f));S();A(new ChooseMenuItem(0));S();if(s.Pending.Kind==PendingKind.Amount)A(new CommercialInvest(r.Palace.MinContractFee(56)));S();if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));}if(r.Town.GetPlayerShare(56)>0){TradeEast(55,true,false);Scan(56);S("澳門結束");}break;}returning=true;TradeEast(54,true,true);SailTo(54);TradeEast(55,true,false);Fact($"early{n}");}void Refill(){stage="補給";A(new EnterFacility(3));if(s.Pending.Screen==ScreenId.EventChoiceMenu){Console.WriteLine("PROMPTS "+string.Join(",",s.Pending.MenuOptions!.Select(x=>$"{x.Index}:{x.Text}")));A(new ChooseMenuItem(s.Pending.MenuOptions!.First(x=>x.Enabled).Index));S("事件後");if(s.Pending.Screen==ScreenId.TownSceneView)A(new EnterFacility(3));}S("價");if(s.Pending.MsgId==54)Y(true);if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));S("補滿");}
void HoldPlus(int i, params int[] js){
stage="錫蘭增加物資";A(new EnterFacility(2));if(s.Pending.MsgId==947)Y(false);A(new SelectShipyardMenu(3));A(new SelectShipSlot(i));
foreach(int j in js){for(int z=0;z<5&&s.Pending.Remodel!.Rooms[j]!=9;z++)A(new RemodelAction(j));if(s.Pending.Remodel!.Rooms[j]!=9)throw new Exception("no supply room");}
A(new ConfirmRemodel());S("改造報價");if(s.Pending.Kind==PendingKind.YesNo)Y(true);if(s.Pending.Screen==ScreenId.ShipSelectView)A(new SelectShipSlot(-1));if(s.Pending.Screen==ScreenId.ShipyardMenu)A(new SelectShipyardMenu(5));Console.WriteLine("supply/hold "+string.Join(",",bs.PlayerShips.Select(z=>$"{z.RoomTypes.Count(x=>x==9)}/{z.RoomTypes.Count(x=>x==10)}")));S("改裝後");}
if(w.WorldTick!=3953||bs.Gold!=135557)throw new Exception("D82 mismatch");
HoldPlus(0,24);HoldPlus(1,24);Refill();
void NextSea(int town,params (int,int)[] path){Scan(town);steps=path;waypoint=0;init=false;SailTo(town);Scan(town);S("到達下一港");}
void NavCost(int t){Console.WriteLine("REL T"+t+" "+string.Join(",",w.Towns[t].ForceShares.Where(x=>x.ForceId<24).Select(x=>$"{x.ForceId}/{x.SharePercent}/R{w.Forces[3].DiplomaticStates[x.ForceId]}")));}
NavCost(81);NextSea(81,(32120,8840),(31944,8840));if(bs.PlayerFleet.Fatigue>28)Rest(4);
NavCost(47);NextSea(47,(31880,9960),(31720,10024),(31400,9832),(31320,9736));if(bs.PlayerFleet.Fatigue>28)Rest(4);
NavCost(80);NextSea(80,(31224,9720),(30856,9352),(30792,9400));if(bs.PlayerFleet.Fatigue>20)Rest(4);
NavCost(44);NextSea(44,(30856,9352),(29160,9352),(28856,9384),(28856,9256));Refill();if(w.WorldTick!=6831||bs.Gold!=131561)throw new Exception("D142 mismatch");void Fleet12(){Console.WriteLine($"F12 D{bs.ElapsedDays} rel={w.Forces[3].DiplomaticStates[12]} E47={new Uw4.Bot.Quest.LiveEventState(s).Record(46)} "+string.Join(",",Enumerable.Range(0,94).Select(x=>(t:x,n:r.Town.GetForceShare(x,12))).Where(y=>y.n>0)));}Fleet12();Scan(37);
Rest(4);NavCost(37);NextSea(37,(28340,9340),(25200,9800),(25016,9800));Fleet12();foreach(int k in new[]{34,35,36,37,75}){NavCost(k);Scan(k);}
int t=37;int office=r.Town.IsFacilityOpen(t,6)?6:7;if(r.Town.IsFacilityOpen(t,office)&&r.Town.GetPlayerShare(t)==0&&w.Towns[t].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>x.SharePercent)<100){stage="摩加迪休合約";A(new EnterFacility(office));S();if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(0));S();if(s.Pending.Kind==PendingKind.Amount)A(new CommercialInvest(r.Palace.MinContractFee(t)));S();if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));}Fleet12();Scan(37);Refill();void Audit(){Console.WriteLine("BUDGET "+w.Forces[12].TreasuryGold+" cap="+w.Forces[12].CapitalTownId+" active="+w.Fleets.Count(b=>(b.NavigationFlags&1)==0&&b.CommanderPersonId!=236&&w.Persons[b.CommanderPersonId].ForceId==12)+" rank="+string.Join("/",w.Forces.Select((o,i)=>i+":"+o.SeaAreaInfluence[2])));for(int u=0;u<w.Towns.Length;u++){if(r.Town.GetForceShare(u,12)<=0)continue;Console.WriteLine($"SHARE {u} {r.Town.GetForceShare(u,12)} self={r.Town.GetPlayerShare(u)} contract={r.Palace.MinContractFee(u)} comm={r.Investment.CalcInvestRange(u,0)} mil={r.Palace.MilitaryStep(u)} k={w.Towns[u].EconomyDev+w.Towns[u].MilitaryDev+1000}");}}
Audit();Rest(6);NavCost(75);NextSea(75,(24424,10456));Audit();t=75;office=r.Town.IsFacilityOpen(t,6)?6:7;if(r.Town.IsFacilityOpen(t,office)&&r.Town.GetPlayerShare(t)==0&&w.Towns[t].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>x.SharePercent)<100){stage="蒙巴薩合約";A(new EnterFacility(office));S();if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(0));S();if(s.Pending.Kind==PendingKind.Amount)A(new CommercialInvest(r.Palace.MinContractFee(t)));S();if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));}Fleet12();Audit();Scan(75);Refill();Fleet12();Scan(74);Scan(36);Scan(34);Scan(35);Scan(33);
void LegWest(int t,params (int,int)[] p){if(r.Town.GetForceShare(t,12)==100&&w.Forces[3].DiplomaticStates[12]==2)throw new Exception("F12 hostile exclusive");NextSea(t,p);Fleet12();if(t!=34&&bs.PlayerFleet.Fatigue>20)Rest(9);Refill();}
LegWest(74,(24920,11736),(25048,11752));
LegWest(34,(24920,11736),(24120,12730),(23896,12744));if(r.Town.IsFacilityOpen(34,2)){HoldPlus(2,9,10);Refill();}LegWest(35,(24176,12744),(24176,13240),(23048,13816),(22168,13912),(22088,13832));
LegWest(33,(21960,13832),(21160,11960),(21448,11064));Audit();void Hull(){Console.WriteLine("HULL "+string.Join(",",bs.PlayerShips.Select(x=>$"{x.Durability}/{x.MaxDurability}")));}
Hull();

LegWest(29,(20600,9960),(20440,9304));Hull();stage="聖喬治檢修";A(new EnterFacility(2));S("維修");if(s.Pending.MsgId==947)Y(true);S("維修後");if(s.Pending.Screen==ScreenId.ShipyardMenu)A(new SelectShipyardMenu(5));Hull();
LegWest(72,(19864,9560),(19016,9560),(18488,9160),(18488,8968));
LegWest(32,(18136,8824),(18056,8376));
LegWest(31,(18024,7672),(18056,6824),(18152,6824));
NavCost(11);NextSea(11,(18952,5912),(18952,5800),(19016,5752));Hull();foreach(var x in new[]{11,13,15,18,23}){Scan(x);NavCost(x);}Console.WriteLine("STATUS E175="+new Uw4.Bot.Quest.LiveEventState(s).Record(174));Console.WriteLine("DATE "+Uw4.Core.Time.Calendar.At(w.WorldTick)+" #24="+w.Persons[24].ForceId);S("Inn before");A(new EnterFacility(8));S("Inn after");Console.WriteLine("E175="+new Uw4.Bot.Quest.LiveEventState(s).Record(174)+" #83="+Held(83));if(s.Pending.Screen==ScreenId.InnMenu)A(new SelectInnMenu(2));S("Lisbon");if(Held(83)){stage="里斯本正常公會售出";A(new EnterFacility(5));A(new SelectGuildMenu(1));A(new SelectItemSlot(83));S("offer");if(s.Pending.MsgId==1274)Y(true);if(s.Pending.Screen==ScreenId.ItemSelectView)A(new CancelItemSelect());if(s.Pending.Screen==ScreenId.GuildMenu)A(new SelectGuildMenu(5));S("sold");Console.WriteLine("83 held="+Held(83));}if(w.WorldTick!=19822||bs.Gold!=191680||VideoTape.RuleSig(s)!="668cb156f5dc27fb")throw new Exception("Lisbon mismatch");
stage="里斯本修船";A(new EnterFacility(2));S("維修");if(s.Pending.MsgId==947)Y(true);S("維修後");if(s.Pending.Screen==ScreenId.ShipyardMenu)A(new SelectShipyardMenu(5));Hull();
NextSea(13,(18952,5800),(18952,5912),(19304,5976));Console.WriteLine("T13 "+string.Join(",",r.Guild.StockOf(13)));NavCost(13);NextSea(15,(19336,6024),(19944,5976),(20216,5856),(20144,5650),(20195,5472),(20696,5304),(21016,5096));Hull();foreach(var x in new[]{11,13,15,18,23}){Scan(x);NavCost(x);}Console.WriteLine("Genoa shelf "+string.Join(",",r.Guild.StockOf(15))+" med="+string.Join(",",w.Forces.Select((x,i)=>i+":"+x.SeaAreaInfluence[1])));if(bs.CurrentTown==15){Console.WriteLine("GENOA "+r.Palace.MilitaryStep(15)+" fee="+r.Palace.MinContractFee(15)+" k="+(w.Towns[15].EconomyDev+w.Towns[15].MilitaryDev+1000));} if(VideoTape.RuleSig(s)!="e1bde5929831cf64")throw new Exception("Genoa mismatch");BuyItem(136);A(new EnterFacility(2));S("維修");if(s.Pending.MsgId==947)Y(true);if(s.Pending.Screen==ScreenId.ShipyardMenu)A(new SelectShipyardMenu(5));Hull();Rest(10);Refill();S("Genoa");
NextSea(28,(21160,5352),(21160,5784),(21144,5880));NextSea(17,(21320,5848),(21656,5976),(21736,5880),(21704,5880));NextSea(25,(21736,5880),(22250,6280),(22680,6280),(23448,6472));stage="亞力山卓酒館正常認識、送彩色玻璃小花#136";
A(new EnterFacility(4));
for(int i=0;i<2&&s.Pending.Screen==ScreenId.TavernMenu&&Held(136);i++){
 A(new SelectTavernMenu(0));
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==64)Y(true);
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==991){Console.WriteLine("亞力山卓可見送禮："+s.Pending.Text);Y(true);}
}
if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
if(!Held(136)&&!s.EventRecordState(221).Completed&&s.Pending.Screen==ScreenId.TownSceneView){
 A(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));
}
Fact($"亞力山卓真送#136={!Held(136)} 女侍#223={w.Persons[223].TalkMark} E221={s.EventRecordState(221).Completed} E106={s.EventRecordState(106).Completed}");
if(Held(136)||w.Persons[223].TalkMark!=2||!s.EventRecordState(221).Completed||s.EventRecordState(106).Completed)throw new InvalidOperationException("真送禮、城門或未啟限時優先，未全達不續航");
var opened = Enumerable.Range(9,3).Where(k=>r.Town.IsFacilityOpen(25,k)).ToArray();
Console.WriteLine("真遺跡入口 "+string.Join(",",opened));
if(!opened.Contains(9))throw new InvalidOperationException("金字塔招牌未開");
stage="亞力山卓金字塔正常答謎";
A(new EnterFacility(9));
foreach(string answer in new[]{"知道","我們（人類）","２人"}){
 if(s.Pending.Screen!=ScreenId.EventChoiceMenu)throw new InvalidOperationException("不是既知答題畫面");
 var opt=s.Pending.MenuOptions!.FirstOrDefault(o=>o.Text==answer)??throw new InvalidOperationException("看不到既知答題選項");
 A(new ChooseMenuItem(opt.Index));
}
Fact($"金字塔 E89={s.EventRecordState(89).Completed} 真持#27={Held(27)}");
if(!Held(27))throw new InvalidOperationException("未得殘月彎刀");
stage="早局正常公會售金字塔新獎勵，不動原裝";
A(new EnterFacility(5));A(new SelectGuildMenu(1));
if(!r.Guild.OwnedItems().Contains(27))throw new InvalidOperationException("不是可售貨");
A(new SelectItemSlot(27));
if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=1274)throw new InvalidOperationException("沒有真售價");
Console.WriteLine("可見報價 "+s.Pending.Text);var cashbefore=bs.Gold;
Y(true);
if(s.Pending.Screen==ScreenId.ItemSelectView)A(new CancelItemSelect());if(s.Pending.Screen==ScreenId.GuildMenu)A(new SelectGuildMenu(5));
Fact($"金字塔真成交：金{cashbefore}→{bs.Gold}，#27={Held(27)}，隊形未改；E106={s.EventRecordState(106).Completed}");
if(bs.Gold-cashbefore!=35200||Held(27)||!s.EventRecordState(89).Completed||bs.CurrentTown!=25||bs.PlayerShips.Count()!=4)throw new Exception("missing exact early sale confirmation");
Console.WriteLine($"EARLY E89 SALE {nn} {w.WorldTick} {VideoTape.RuleSig(s)}");
S("Alex");if(VideoTape.RuleSig(s)!="29c0d131d54e7715")throw new Exception("bad prefix");Scan(25);Scan(19);NavCost(19);Console.WriteLine("ATHENS "+string.Join(",",r.Guild.StockOf(19)));void SmallContract(int u){stage="小額簽約";int f=r.Town.IsFacilityOpen(u,6)?6:7;A(new EnterFacility(f));S();A(new ChooseMenuItem(0));S();if(s.Pending.Kind==PendingKind.Amount)A(new CommercialInvest(r.Palace.MinContractFee(u)));S();if(s.Pending.Screen==ScreenId.PalaceMenu)A(new ChooseMenuItem(7));if(r.Town.GetPlayerShare(u)==0)throw new Exception("無持股");}SmallContract(25);TradeEast(19,false,true);NextSea(19,(23416,6416),(23200,6110),(23060,6008),(22872,6008),(22648,5976),(22600,5800));SmallContract(19);TradeEast(17,true,false);BuyItem(164);S("Athens");Hull();Console.WriteLine($"Exit E106={s.EventRecordState(106).Completed} {VideoTape.RuleSig(s)}");Rest(3);Console.WriteLine("NPC "+string.Join(" ",w.Fleets.Select((z,i)=>(z,i)).Where(v=>v.z.ActionOrderMode==8&&Math.Abs(v.z.PosX-22600)<800).Select(v=>$"{v.i}:{v.z.CommanderPersonId}:{v.z.PosX}/{v.z.PosY}")));NextSea(17,(22648,5976),(22360,6008),(21704,5880));Hull();Refill();S("WestRefill");Console.WriteLine($"West E106={s.EventRecordState(106).Completed} {VideoTape.RuleSig(s)}");if(VideoTape.RuleSig(s)!="39869ab6ccd357e9")throw new Exception("bad T17");Rest(5);void Atl(int u,params(int,int)[] p){NavCost(u);Scan(u);NextSea(u,p);Hull();Rest(10);Refill();S("ATL");Console.WriteLine($"West E106={s.EventRecordState(106).Completed} {VideoTape.RuleSig(s)}");} Atl(28,(21736,5880),(21656,5976),(21320,5848),(21144,5880));Atl(27,(21160,5784),(20456,5800),(20328,5896));Atl(12,(20056,5896),(19384,6040));Atl(31,(19336,6024),(18152,6824));Atl(32,(18056,6824),(18024,7672),(18056,8376));NavCost(61);NavCost(63);Atl(71,(14104,9384));Atl(68,(13240,8728),(12552,8728),(12136,8664),(12072,8760));NavCost(61);Console.WriteLine($"E51 {s.EventRecordState(51).Completed} F18={w.Forces[3].DiplomaticStates[18]} F19={w.Forces[3].DiplomaticStates[19]}");if(VideoTape.RuleSig(s)!="0e8fa5ff4bd76d97")throw new Exception("T68 mismatch");Atl(64,(12136,8664),(12136,8584),(11480,8024));NavCost(61);if(w.Forces[3].DiplomaticStates[18]==2)throw new Exception("F18");NextSea(61,(11432,8104),(10520,7704),(10536,7352),(10856,7416));Console.WriteLine($"E51={s.EventRecordState(51).Completed} E63={s.EventRecordState(63).Completed} Charlie={w.Persons[21].ForceId} E106={s.EventRecordState(106).Completed} {VideoTape.RuleSig(s)}");Hull();if(!s.EventRecordState(63).Completed||w.Persons[21].ForceId!=3)throw new Exception("Charlie");if(VideoTape.RuleSig(s)!="bc5eae772720bf3e")throw new Exception("bad Havana");Rest(4);Refill();NavCost(65);if(w.Forces[3].DiplomaticStates[19]!=0)throw new Exception("F19");NextSea(65,(10536,7352),(10104,7368),(9304,7832));BuyItem(172);if(!Held(172))throw new Exception("no map");Rest(8);Refill();NavCost(61);if(w.Forces[3].DiplomaticStates[18]==2)throw new Exception("F18");NextSea(61,(10104,7368),(10536,7352),(10856,7416));S("Havana map");stage="哈瓦那城門";Console.WriteLine("OPEN "+string.Join(",",Enumerable.Range(0,14).Where(x=>r.Town.IsFacilityOpen(61,x))));if(r.Town.IsFacilityOpen(61,11))A(new EnterFacility(11));S("E296後");Console.WriteLine($"E296={s.EventRecordState(296).Completed} E102={s.EventRecordState(102).Completed} item180={Held(180)} E106={s.EventRecordState(106).Completed} {VideoTape.RuleSig(s)}");if(s.Pending.MenuOptions!=null)Console.WriteLine("CHOICES "+string.Join(",",s.Pending.MenuOptions.Select(x=>$"{x.Index}:{x.Text}")));if(VideoTape.RuleSig(s)!="c7da4c81344e99e5")throw new Exception("anchor");Rest(4);Refill();Atl(64,(10536,7352),(10520,7704),(11432,8104),(11480,8024));Atl(68,(12136,8584),(12136,8664),(12072,8760));Atl(71,(12136,8664),(12552,8728),(13240,8728),(14104,9384));Console.WriteLine($"Charlie={w.Persons[21].ForceId} map={Held(172)}");Atl(32,(18056,8376));Console.WriteLine($"Charlie={w.Persons[21].ForceId} map={Held(172)}");Atl(31,(18024,7672),(18056,6824),(18152,6824));Atl(11,(18952,5912),(18952,5800),(19016,5752));Console.WriteLine("shelf2 "+string.Join(",",r.Guild.StockOf(2))+" shelf0 "+string.Join(",",r.Guild.StockOf(0)));Atl(4,(18888,5768),(18888,5144),(19864,4936));Atl(3,(19448,4696),(19448,4488),(20056,4408),(20216,4280),(20248,4312));NextSea(2,(20472,3992),(20712,3992),(20712,4088),(20680,4120));BuyItem(128);BuyItem(162);S("Amsterdam");Console.WriteLine($"Charlie={w.Persons[21].ForceId} map={Held(172)} 128={Held(128)} 162={Held(162)} E106={s.EventRecordState(106).Completed} {VideoTape.RuleSig(s)}");if(VideoTape.RuleSig(s)!="369581361de7275e"||w.Forces[3].DiplomaticStates[4]!=0)throw new Exception("not neutral");NavCost(0);NextSea(0,(20712,4088),(20712,3992),(20472,3992),(20216,4280),(20136,4280));if(bs.CurrentTown!=0||w.Forces[3].DiplomaticStates[4]!=0)throw new Exception("stop outside");stage="倫敦瑪麗禮物";Console.WriteLine("pre215 "+w.Persons[215].TalkMark);A(new EnterFacility(4));for(int i=0;i<2&&s.Pending.Screen==ScreenId.TavernMenu&&Held(128);i++){A(new SelectTavernMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==64)Y(true);if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==991){S("gift");Y(true);}}if(s.Pending.Screen==ScreenId.TavernMenu)A(new SelectTavernMenu(4));S("London");Hull();Console.WriteLine($"215={w.Persons[215].TalkMark} F4={w.Forces[3].DiplomaticStates[4]} north={w.Forces[3].SeaAreaInfluence[0]} Charlie={w.Persons[21].ForceId} map={Held(172)} 128={Held(128)} 162={Held(162)} E106={s.EventRecordState(106).Completed} E256={s.EventRecordState(256).Completed} {VideoTape.RuleSig(s)}");}catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}
bool reached=bs.CurrentTown==0;
tape.End(new TapeEnd{Stop=Environment.ExitCode==0?$"未完賽：D41十艙倫敦送禮":"未完賽：路線中斷",Ops=driver.Ops,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
Console.WriteLine($"FINAL {driver.Ops} {w.WorldTick} {reached} {head.DataFingerprint}");
