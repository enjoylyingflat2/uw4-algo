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
int taps=0;long t0=-1; double dist0=0;bool pass=false;
double Gap()=>double.Hypot(bs.PlayerFleet.PosX-24552,bs.PlayerFleet.PosY-11640);
void Check(){
 if(t0<0)return;
 if(w.WorldTick-t0==576){Fact($"P12 gap={Gap()} net={dist0-Gap()} neutral={w.Forces[3].DiplomaticStates[12]} E47={s.EventRecordState(47).Completed} rs={driver.SignNow()}");if(dist0-Gap()<740)throw new Exception("12 day no");pass=true;}
 if(nav.SailableDays()<8||bs.PlayerFleet.Fatigue>=80||bs.Gold<220000||w.WorldTick>=343*48||w.Forces[3].DiplomaticStates[12]!=0||s.EventRecordState(47).Completed)throw new Exception("unsafe");
}
void SailInput(PlayerAction act){
 if(act is ToggleHalfSail){A(act);for(int i=0;i<15;i++){while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"全帆順著出港方向走半秒","正常",true)).K=="c"){} Check();Drain();}return;}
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
 if(southward&&w.WorldTick<15000&&!returning && bs.PlayerFleet.PosY>=6670 && bs.PlayerFleet.PosY<6800 && bs.PlayerFleet.PosX>=33580)h=140;
 if(southward&&w.WorldTick<15000&&!returning&&bs.PlayerShips.Count()>=4&&bs.PlayerFleet.PosY>=6800&&bs.PlayerFleet.PosY<7150)h=r.Sailing.DirectionTo(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,33377,7162); if(steps.Length>0){
int xx=bs.PlayerFleet.PosX,yy=bs.PlayerFleet.PosY;
while(waypoint<steps.Length-1&&double.Hypot(xx-steps[waypoint].x,yy-steps[waypoint].y)<45)waypoint++;
var aim=steps[waypoint];h=r.Sailing.DirectionTo(xx,yy,aim.x,aim.y);
var ocean=s.Screen.Ocean!;
if(w.WorldTick>=18926&&ocean.WindAngle>225&&h>=150&&h<217&&ocean.SailAngle!=60&&ocean.SailAngle!=63){trim=true;rot=4;init=true;}else if(!init&&(bs.CurrentTown!=76||h>=145&&h<186)&&(bs.CurrentTown!=80||h>170&&h<210)&&Math.Abs(((h-ocean.Heading+384)%256)-128)<14){int diff=((nav.BestSailAngle(h,xx,yy)-ocean.SailAngle+384)%256)-128; if(Math.Abs(diff)>34){trim=true;init=true;rot=diff<0?-4:4;}}
}else if(w.WorldTick>=50000){int xx=bs.PlayerFleet.PosX,yy=bs.PlayerFleet.PosY;h=yy<8810&&xx>32120?r.Sailing.DirectionTo(xx,yy,32120,8840):r.Sailing.DirectionTo(xx,yy,31944,8840);if(!init&&yy>=7580){init=true;trim=true;}}var pick=wheels.MinBy(p=>Math.Abs(((p.h-h+384)%256)-128));
 var o=s.Screen.Ocean!;
 Console.WriteLine($"{nn} {w.WorldTick} {bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} rudder {o.Rudder} to {pick.h} heading {o.Heading} sail {o.SailAngle} wind {o.WindAngle} {o.WindSpeed}");
 if(w.WorldTick==13497){
 var flag=w.Ships[bs.PlayerFleet.ShipInstanceIds[0]];
 var empty=Enumerable.Range(0,Math.Min(flag.RoomTypes.Length,w.FlagshipCabinPersonIds.Length)).Where(i=>flag.RoomTypes[i]==0&&w.FlagshipCabinPersonIds[i]==236).ToArray();
 Console.WriteLine($"DZ: {nn} {driver.SignNow()} empty={string.Join(",",empty)} canLeft={o.Scene?.Gauge.CanReduceSail}");
 if(nn!=12814||driver.SignNow()!="2c9a882d0c7a5f0a"||empty.Length==0||o.Scene?.Gauge.CanReduceSail!=true)throw new Exception("bad anchor");
 trim=true;rot=-4;init=true;
 }
 if(w.WorldTick>=13527&&taps<5){
 if(w.WorldTick!=13527+taps*15||o.SailAngle!=196-taps*4||o.Scene?.Gauge.CanReduceSail!=true)throw new Exception("not ordinary left");
 Input(new TurnSail(-4),"輕按方向左鍵一次，隔半秒再按"); taps++;
 Console.WriteLine($"DZ: tap {taps} angle {s.Screen.Ocean!.SailAngle}"); 
 }
 else if(trim)Input(new HoldControls(null,rot),rot>0?"按住右鍵半秒":"按住左鍵半秒");
 else if(o.Rudder is null || Math.Abs(((pick.h-o.Rudder.Value+384)%256)-128)>5){
   int minutes=(int)Math.Round(pick.h*720.0/256);
   Input(new SteerWheel(pick.x,pick.y),$"點舵輪 {(minutes/60==0?12:minutes/60)}:{minutes%60:00} 方向 ({568+pick.x},{384+pick.y})");
 }
 for(int i=0;i<(trim?30:15);i++){
   while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"保持航向","正常",true)).K=="c"){}
   Check();bool interrupted=s.Pending.Screen!=ScreenId.OceanSceneView||s.Pending.Kind!=PendingKind.Action||s.Screen.Dialogs.Count>0;
   Drain();
   if(trim&&i==14)Input(new HoldControls(null,0),"放開調帆鍵，維持航向半秒");
   if(interrupted && (s.Pending.Screen!=ScreenId.OceanSceneView||s.Pending.Kind!=PendingKind.Action))break;
 }
}
void Y(bool yes){Step(new TrialOp(TrialOpKind.YesNo,null,yes,stage,yes?"選是":"選否","正常"));Drain();}
void S(string name=""){
 Console.WriteLine($"{name} n={nn} t={w.WorldTick} T{bs.CurrentTown} gold={bs.Gold} days={nav.SailableDays()} fatigue={bs.PlayerFleet.Fatigue} crew="+string.Join(",",bs.PlayerShips.Select(a=>a.SailorCount))+$" {s.Pending.Screen} {s.Pending.MsgId} {s.Pending.Text}");
}
void SailTo(int id){
 var name=w.TownStatics[id].Name;stage=$"航往{name}";
 if(!bs.AtSea){
  A(new EnterFacility(3));S();if(s.Pending.MsgId==54)Y(true);
  A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
  A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));S("depart");if(nav.SailableDays()<53)throw new Exception("航期不足");t0=w.WorldTick;dist0=Gap();Fact($"start gap={dist0} rs={driver.SignNow()}");Check();
 }
 if(continuing&&id==60&&bs.CurrentTown==49){
  A(new OpenCrewAlloc());A(new AdjustCrewAlloc(0,48));A(new AdjustCrewAlloc(1,48));A(new ConfirmCrewAlloc());if(s.Pending.MsgId==77)Y(true);
  foreach(var p in new[]{(33900,8300),(34290,7240),(34282,7090),(34272,7060),(34249,7054)}){
    nav.SetDestination(new SeaDestination(null,p.Item1,p.Item2,"Naha east"));
    for(int i=0;i<130&&s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>2&&Math.Pow(bs.PlayerFleet.PosX-p.Item1,2)+Math.Pow(bs.PlayerFleet.PosY-p.Item2,2)>144;i++)SailInput(nav.NextAction());
    S("approach Naha");Console.WriteLine($"xy={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY}");
  }
 }
 nav.SetDestination(SeaDestination.Town(w,id,name));int fights=0;
 for(int i=0;i<850&&s.Pending.Screen!=ScreenId.TownSceneView;i++){
  if(s.Pending.Kind==PendingKind.YesNo){
   Fact($"ASK neutral={w.Forces[3].DiplomaticStates[12]} E47={s.EventRecordState(47).Completed}");if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76)Y(s.Pending.Text!.Contains(name));else throw new Exception($"prompt {s.Pending.MsgId}");
  }else if(s.Pending.Screen==ScreenId.EventChoiceMenu&&id==76&&s.Pending.MenuOptions!.Any(z=>z.Text=="好啊！")){A(new ChooseMenuItem(0));Fact($"伍丁同盟 {w.Forces[3].DiplomaticStates[13]}");
  }else if(s.Pending.Screen==ScreenId.PlazaMenu&&id==13){A(new ChooseMenuItem(7));}else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>5&&bs.PlayerFleet.Fatigue<90){
   if(i%45==0)Console.WriteLine($"SEA {w.WorldTick} pos={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} toward {id} days={nav.SailableDays()}");
   SailInput(nav.NextAction());
  }else if(s.Pending.Screen==ScreenId.NavalBattleView&&fights++<2){
   throw new Exception("海戰，停止");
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
  var lots=Enumerable.Range(0,5).Select(i=>(slot:i,id:r.Specialty.GetSpecialtyCommodity(at,i,true), g:r.Specialty.GetSpecialtyGrade(at,i))).Where(x=>x.id>=0&&x.id<106).Select(x=>(x.slot,x.id,max:r.Cart.GetBuyQuota(at,x.slot),buy:r.Prices.GetBuyPrice(at,x.id,x.g),sell:r.Prices.GetSellPrice(to,x.id,x.g))).Where(x=>x.max>0&&x.sell>x.buy).OrderByDescending(x=>continuing?(x.sell-x.buy)/Math.Max(1.0,x.buy):x.sell-x.buy).ToArray();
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
var src=TapeFile.Load(args[2]);
if(src.Head.Hero!=3||src.Head.Seed!=seed||src.Head.Commit!=commit||src.Ops.Count<12657)throw new Exception("wrong tape");
foreach(var ex in src.Ops.Take(12657)){
 var got=driver.Replay(ex,false);if(TrialDriver.Compare(ex,got).Detail is {} diff)throw new Exception(diff);
 bs.ObserveExternal(ex.K switch {"a" when ex.Cam==true=>"SeaStep","a"=>"Submit","y"=>"YesNo","c"=>"SeaStep","d"=>"Dismiss",_=>ex.K},got.Ok,got.Reason);tape.Write(ex);nn++; if(nn==1867||nn==2834||nn==12657||nn==12657)Console.WriteLine($"CHECK {nn} {w.WorldTick} {driver.SignNow()} T{bs.CurrentTown} {bs.Gold} {w.Forces[3].SeaAreaInfluence[5]}:{w.Forces[17].SeaAreaInfluence[5]} rel={w.Forces[3].DiplomaticStates[17]}");
}
try {
void Scan(int t){var tw=w.Towns[t];Console.WriteLine($"PORT {t} {w.TownStatics[t].Name} {r.Palace.MinContractFee(t)} {r.Palace.MilitaryStep(t)} {r.Investment.CalcInvestRange(t,0)} {tw.EconomyDev+tw.MilitaryDev+1000} {100-tw.ForceShares.Where(z=>z.ForceId<24).Sum(z=>z.SharePercent)}");}
void Board(){Console.WriteLine($"BOARD n{nn} t{w.WorldTick} gold={bs.Gold} F3={w.Forces[3].SeaAreaInfluence[4]} F15={w.Forces[15].SeaAreaInfluence[4]} F16={w.Forces[16].SeaAreaInfluence[4]}");foreach(int t in new[]{47,48,49,50,51,52,53,80,81,82,83,84})Scan(t);}
void NextSea(int town,params (int,int)[] path){Scan(town);steps=path;waypoint=0;init=false;SailTo(town);Scan(town);S("到達下一港");}
void NavCost(int t){Console.WriteLine("REL T"+t+" "+string.Join(",",w.Towns[t].ForceShares.Where(x=>x.ForceId<24).Select(x=>$"{x.ForceId}/{x.SharePercent}/R{w.Forces[3].DiplomaticStates[x.ForceId]}")));}
if(driver.SignNow()!="429e60e124147ff7")throw new Exception("bad");
southward=false;
void Market(int at){Board();NavCost(at);Console.WriteLine($"STAT T{at} shipyard={r.Town.IsFacilityOpen(at,2)} owner={r.Town.GetPlayerShare(at)} items={string.Join(",",r.Guild.OwnedItems())}");foreach(var j in Enumerable.Range(0,5)){int id=r.Specialty.GetSpecialtyCommodity(at,j,true);if(id>=106||id<0)continue;var g=r.Specialty.GetSpecialtyGrade(at,j);Console.WriteLine($"PRICE T{at} #{id} {r.Cart.GetBuyQuota(at,j)} {r.Prices.GetBuyPrice(at,id,g)} T80 T44 T42 T38 "+string.Join(",",new[]{80,44,42,38}.Select(t=>r.Prices.GetSellPrice(t,id,g))));}}
void West(int id,params (int,int)[] path){if(bs.Gold<220000||w.Forces[3].DiplomaticStates[13]==2||bs.PlayerShips.Sum(z=>z.SailorCount)<110)throw new Exception("不安全");if(bs.PlayerFleet.Fatigue>22)Rest(4);NextSea(id,path);Market(id);}
void Audit(){Fact($"F12={w.Forces[3].DiplomaticStates[12]} #168={Held(168)} E134={s.EventRecordState(134).Completed} P25={w.Persons[25].ForceId} P20={w.Persons[20].ForceId} #168Shelf={r.Guild.StockOf(50).Contains(168)} E47={s.EventRecordState(47).Completed} E129={s.EventRecordState(129).Completed} E112={s.EventRecordState(112).Completed} E263={s.EventRecordState(263).Completed} sig={driver.SignNow()}");foreach(int a in new[]{37,47,50,76})NavCost(a);Board();}
Audit();stage="索哥德拉：旗艦調必要數";A(new OpenCrewAlloc());var ce=s.Screen.CrewAlloc!;int aim=ce.ReqTargetFor(0);if(aim!=40)throw new Exception("必要數不符");A(new AdjustCrewAlloc(0,aim));A(new ConfirmCrewAlloc());if(s.Pending.MsgId==77)Y(true);Fact("減載二船");Rest(10);if(bs.PlayerFleet.Fatigue!=0||bs.PlayerShips.Sum(z=>z.SailorCount)!=82)throw new Exception("rest");
NextSea(36,(26160,8560),(26176,8816),(25400,9504),(25064,10400),(24656,11176),(24552,11640));Audit();
stage="碼頭正常補給";A(new EnterFacility(3));S("價");if(s.Pending.MsgId==54)Y(true);if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));S("補滿");Audit();
}catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}
bool reached=bs.CurrentTown==36;
tape.End(new TapeEnd{Stop=Environment.ExitCode==0?$"未完賽：卡利直東非":"未完賽：路線中斷",Ops=driver.Ops,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
Console.WriteLine($"FINAL {driver.Ops} {w.WorldTick} {reached} {head.DataFingerprint}");
