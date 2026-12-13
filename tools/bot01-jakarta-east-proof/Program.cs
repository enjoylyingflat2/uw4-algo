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
 int h=0;if(steps.Length==0)throw new Exception("缺航點");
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
 if(southward&&w.WorldTick<9696&&!returning&&bs.PlayerShips.Count()>=4&&bs.PlayerFleet.PosY>=6800&&bs.PlayerFleet.PosY<7150)h=r.Sailing.DirectionTo(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,33377,7162); if(steps.Length>0 && (w.WorldTick>=14067||bs.CurrentTown!=59)){
int xx=bs.PlayerFleet.PosX,yy=bs.PlayerFleet.PosY;
while(waypoint<steps.Length-1&&double.Hypot(xx-steps[waypoint].x,yy-steps[waypoint].y)<45)waypoint++;
var aim=steps[waypoint];h=r.Sailing.DirectionTo(xx,yy,aim.x,aim.y);
var ocean=s.Screen.Ocean!;
if((!init||w.WorldTick>31222)&&Math.Abs(((h-ocean.Heading+384)%256)-128)<14){int diff=((nav.BestSailAngle(h,xx,yy)-ocean.SailAngle+384)%256)-128; if(Math.Abs(diff)>(w.WorldTick>31222?35:54)){trim=true;init=true;rot=diff<0?-4:4;}}
}else if(w.WorldTick>=36500){int xx=bs.PlayerFleet.PosX,yy=bs.PlayerFleet.PosY;h=yy<8810&&xx>32120?r.Sailing.DirectionTo(xx,yy,32120,8840):r.Sailing.DirectionTo(xx,yy,31944,8840);if(!init&&yy>=7580){init=true;trim=true;}}var pick=wheels.MinBy(p=>Math.Abs(((p.h-h+384)%256)-128));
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
  A(new EnterFacility(3));S();if(s.Pending.MsgId==54)Y(true);if(id==46||id==45){Fact("錫蘭前補給");if(nav.SailableDays()<50)throw new Exception("不足50日");}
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
 nav.SetDestination(SeaDestination.Town(w,id,name));int fights=0,px=0,py=0,pt=0;
 for(int i=0;i<850&&s.Pending.Screen!=ScreenId.TownSceneView;i++){
  if(s.Pending.Kind==PendingKind.YesNo){
   if(id==11&&s.Pending.MsgId==54){S("arrival supplies");Y(true);if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));}else if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76)Y(s.Pending.Text!.Contains(name));else throw new Exception($"prompt {s.Pending.MsgId}");
   }else if(s.Pending.Screen==ScreenId.EventChoiceMenu&&id==11&&s.Pending.MenuOptions!.Any(z=>z.Text=="付錢吧")){A(new ChooseMenuItem(0));}else if(s.Pending.Screen==ScreenId.PlazaMenu&&id==13){A(new ChooseMenuItem(7));}else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>2){
   if(w.WorldTick>=3516){if(w.WorldTick>40000||bs.PlayerFleet.Fatigue>68||nav.SailableDays()<6)throw new Exception("budget");if(Math.Abs(bs.PlayerFleet.PosX-px)+Math.Abs(bs.PlayerFleet.PosY-py)>12){px=bs.PlayerFleet.PosX;py=bs.PlayerFleet.PosY;pt=(int)w.WorldTick;}else if(w.WorldTick-pt>=90)throw new Exception("stalled");}if(i>80&&i%8==0&&id==15&&bs.PlayerFleet.Fatigue>=98)throw new Exception("safe stop");if(i%45==0)Console.WriteLine($"SEA {w.WorldTick} pos={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} toward {id} days={nav.SailableDays()}");
   SailInput(nav.NextAction());
  }else if(s.Pending.Screen==ScreenId.NavalBattleView&&fights++<2){
   if(id==17&&w.WorldTick>25657){int fid=w.BattleParticipantSlots.First(x=>x.FleetId!=3&&x.FleetId<70).FleetId;var f=w.Fleets[fid];Console.WriteLine($"PIRATE {fid} commander={f.CommanderPersonId} mode={f.ActionOrderMode} xy={f.PosX}/{f.PosY} player={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY}");Hull();var esc=r.Sailing.DirectionTo(f.PosX,f.PosY,bs.PlayerFleet.PosX,bs.PlayerFleet.PosY);var wh=wheels.MinBy(p=>Math.Abs(((p.h-esc+384)%256)-128));Input(new SteerWheel(wh.x,wh.y),$"點舵輪避開襲船 ({568+wh.x},{384+wh.y})");}else if(id!=15||w.WorldTick<19822)throw new Exception("海戰，停止");S("遭遇");for(int g=0;g<130&&s.Pending.Screen==ScreenId.NavalBattleView&&s.Pending.Kind==PendingKind.Action;g++){while(Step(new TrialOp(TrialOpKind.SeaStep,new SailStep(1),false,stage,"保持航向避開遭遇","正常",true)).K=="c"){}Drain();}S("海戰後");Hull();if(id==17){steps=[(22648,5976),(22500,6080),(22360,6008),(21704,5880)];waypoint=0;init=false;}if(w.WorldTick>=25657&&bs.PlayerShips.Sum(z=>z.SailorCount)!=84)throw new Exception("損員");if(s.Pending.Screen==ScreenId.NavalBattleView)throw new Exception("海戰未脫離");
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
       void Invest(int town,bool mil,int[] batches){
        if(batches.Length==0)return;
        stage=$"正常投資 {w.TownStatics[town].Name}";
        A(new EnterFacility(mil?6:1));
        foreach(int n in batches){
         int my=w.Forces[3].SeaAreaInfluence[5],share=r.Town.GetPlayerShare(town);long gold=bs.Gold;
         if(mil)A(new ChooseMenuItem(1));else A(new SelectTradeMenu(1));
         if(s.Pending.Kind!=PendingKind.Amount)throw new InvalidOperationException("未見合法投資金額格");
         int amount=s.Pending.MinAmount*n;
         if(bs.Gold-amount<20000||amount>s.Pending.MaxAmount){A(new CommercialInvest(0));throw new InvalidOperationException("真報價超過保留現金，不再付款");}
         A(new CommercialInvest(amount));
         Console.WriteLine($"TRUEINV T{town} 金{gold-bs.Gold} 股{share}→{r.Town.GetPlayerShare(town)} 勢力{my}→{w.Forces[3].SeaAreaInfluence[5]}");
         if(r.Town.GetPlayerShare(town)<=share)throw new InvalidOperationException("付款後未提升持股，不重複購買");
        }
        if(mil)A(new ChooseMenuItem(7));else A(new SelectTradeMenu(3));
       }
var src=TapeFile.Load(args[2]);
if(src.Head.Hero!=3||src.Head.Seed!=seed||src.Head.Commit!=commit||src.Ops.Count<27869)throw new Exception("wrong tape");
foreach(var ex in src.Ops.Take(27869)){
 var got=driver.Replay(ex,false);if(TrialDriver.Compare(ex,got).Detail is {} diff)throw new Exception(diff);
 bs.ObserveExternal(ex.K switch {"a" when ex.Cam==true=>"SeaStep","a"=>"Submit","y"=>"YesNo","c"=>"SeaStep","d"=>"Dismiss",_=>ex.K},got.Ok,got.Reason);tape.Write(ex);nn++; if(nn==1867||nn==2834||nn==27869||nn==27869)Console.WriteLine($"CHECK {nn} {w.WorldTick} {driver.SignNow()} T{bs.CurrentTown} {bs.Gold} {w.Forces[3].SeaAreaInfluence[5]}:{w.Forces[17].SeaAreaInfluence[5]} rel={w.Forces[3].DiplomaticStates[17]}");
}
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
void Travel(int id,params (int,int)[] pts){
 if(bs.Gold<90000||(!Held(186)&&!Held(160))||w.Forces[3].DiplomaticStates[17]!=0)throw new Exception("not safe");
 if(bs.PlayerFleet.Fatigue>32)Rest(3);
 southward=false;steps=pts;waypoint=0;init=false;SailTo(id);Fact($"T{id} held186={Held(186)}");
}
try{if(driver.SignNow()!="1600762f20b7a745")throw new Exception("bad prefix");foreach(var b in bs.PlayerShips)Console.WriteLine("ROOMS "+string.Join(",",b.RoomTypes));
Rest(3);
 stage="大阪船廠：冰海補給艙";
 if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("非一般街道");
 A(new EnterFacility(2));if(s.Pending.MsgId==947)Y(false);A(new SelectShipyardMenu(3));
 for(int ship=0;ship<1;ship++) {
  A(new SelectShipSlot(ship));
  foreach(int slot in new[]{24,10}){
   int initRoom=slot==24?21:10;
   if(s.Pending.Remodel?.Rooms[slot]!=initRoom)throw new InvalidOperationException($"船{ship} 格{slot}不是預期可見艙");
   for(int i=0;i<4&&s.Pending.Remodel?.Rooms[slot]!=9;i++)A(new RemodelAction(slot));
   if(s.Pending.Remodel?.Rooms[slot]!=9)throw new InvalidOperationException("無可見的物資艙選項");
  }
  A(new ConfirmRemodel());S($"冰海報價 船{ship}");
  if(s.Pending.Kind==PendingKind.YesNo)Y(true);
  if(bs.PlayerShips.ElementAt(ship).RoomTypes[24]!=9||bs.PlayerShips.ElementAt(ship).RoomTypes[10]!=9||bs.Gold<20000)throw new InvalidOperationException("物資艙改造未完成 / 保留金不足");
  S($"冰海改裝 船{ship}");
 }
 A(new SelectShipSlot(-1));A(new SelectShipyardMenu(5));
 stage="大阪港補滿冰海物資";
 A(new EnterFacility(3));S("補給報價"); if(s.Pending.MsgId==54)Y(true);
 Fact("冰海補給與改裝完成");
 if(nav.SailableDays()<49||bs.Gold<20000)throw new InvalidOperationException("未取得安全續航");
 A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
 A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));
 void VillageOption(string label){
  var choice=s.Pending.MenuOptions!.FirstOrDefault(x=>x.Text.Contains(label))??throw new InvalidOperationException("無可見村選項:"+label);
  A(new ChooseMenuItem(choice.Index)); S(label);
 }
 void ReachVillage(string expected,int cx,int cy,params (int X,int Y)[] mids){
stage="航往"+expected;southward=false;steps=mids.Append((cx,cy)).ToArray();waypoint=0;init=false;int lx=-1,ly=-1;
for(int k=0;k<245;k++){
if(s.Pending.Screen==ScreenId.VillageMenu){Fact(expected+"實停");return;}
if(s.Pending.Kind==PendingKind.YesNo){
if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76){S("靠港");Y(s.Pending.Text!.Contains(expected));}
else throw new Exception(s.Pending.Text);
}else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>3&&(bs.PlayerFleet.Fatigue<75||(double.Hypot(bs.PlayerFleet.PosX-cx,bs.PlayerFleet.PosY-cy)<300&&bs.PlayerFleet.Fatigue<90&&nav.SailableDays()>7))){
int x=bs.PlayerFleet.PosX,y=bs.PlayerFleet.PosY;
if(k%6==0){if(Math.Abs(x-lx)+Math.Abs(y-ly)<16)throw new Exception("低進度先停");lx=x;ly=y;}
if(double.Hypot(x-cx,y-cy)<120)waypoint=steps.Length-1;
SailInput(new SailStep(1));
}else throw new Exception("安全停");
}throw new Exception("limit");}
 ReachVillage("北海道",35728,5264,(34980,6268),(35076,6320),(35696,6180),(35860,5710),(35836,5355));
 VillageOption("補給");VillageOption("住宿");
 if(nav.SailableDays()<45)throw new InvalidOperationException("北海道補給不夠");
 VillageOption("出港");
 ReachVillage("科爾夫",38384,3296,(35776,5380),(36000,5380),(36400,5310),(37700,4480),(38384,3600));
 Fact($"科爾夫 E305={s.EventRecordState(305).Completed} #179={Held(179)}");
 if(!s.EventRecordState(305).Completed||!Held(179))throw new InvalidOperationException("已進科爾夫但未取到竹藝品");
 VillageOption("補給");VillageOption("住宿");
 Fact($"科爾夫可回程 #179={Held(179)}，保五船");

VillageOption("出港");ReachVillage("北海道",35728,5264,(38384,3600),(37700,4480),(36400,5310),(36000,5380),(35776,5380));VillageOption("補給");VillageOption("住宿");Fact($"回北海道 #179={Held(179)} #186={Held(186)}");VillageOption("出港");
Travel(58,(35688,5368),(35640,5400),(35496,5416),(34456,6200),(34376,6280));
Fact($"回長崎 #179={Held(179)} #186={Held(186)}");
stage="從長崎合圖";
        A(new EnterFacility(3));if(s.Pending.MsgId==54)Y(true);
        Fact($"長崎E109={s.EventRecordState(109).Completed} #160={Held(160)} #179={Held(179)} #186={Held(186)}");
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
Travel(55,(34272,6264),(34272,6424),(34136,6624),(33816,6920),(33544,7144),(33320,7176));
if(bs.PlayerFleet.Fatigue>30)Rest(3);
stage="公開航圖：泉州沿岸";
steps=[(33104,7352),(32900,7550),(pt.x,pt.y)];waypoint=0;init=false;
        if(s.Pending.Screen==ScreenId.PierMenu||s.Pending.Screen==ScreenId.TownSceneView){
         if(s.Pending.Screen==ScreenId.TownSceneView){A(new EnterFacility(3));if(s.Pending.MsgId==54)Y(true);}
         A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
         A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));
        }
        for(int i=0;i<220&&PassMap.PixelDistance(bs.PlayerFleet.PosX,bs.PlayerFleet.PosY,mapCross.X,mapCross.Y)>=rad-12;i++){
         if(s.Pending.Kind==PendingKind.YesNo&&(s.Pending.MsgId==99||s.Pending.MsgId is >=70 and <=76)){Y(false);continue;}
         if(s.Pending.Screen!=ScreenId.OceanSceneView||nav.SailableDays()<6)throw new InvalidOperationException("抵地圖叉號前有互動或距離超限");
SailInput(new SailStep(1));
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
        Console.WriteLine($"F16 dip={w.Forces[3].DiplomaticStates[16]} T50 ours={r.Town.GetPlayerShare(50)} 16={r.Town.GetForceShare(50,16)} #168={Held(168)} #171={Held(171)} #25={w.Persons[25].ForceId} gift={w.Persons[226].TalkMark} E38={s.EventRecordState(38).Completed}");Fact($"東亞證實持 #153={Held(153)} #160={Held(160)}");
        if(!Held(153))throw new InvalidOperationException("公開首次探索未取得指定證，不盲重複");
}catch(Exception x){Console.WriteLine(x);Fact("stop");}
Console.WriteLine("END "+driver.SignNow());tape.End(new TapeEnd{Stop="未完賽：東亞證",Ops=nn,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
