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
 var old=bs.World.WorldTick;var r=driver.Execute(op);
 if(old!=bs.World.WorldTick&&bs.World.WorldTick%48==0)Console.WriteLine($"MARK {nn+1} {bs.World.WorldTick} rel={bs.World.Forces[3].DiplomaticStates[17]} friend={bs.World.Forces[3].DiplomaticFriendship[17]} share={bs.World.Towns[59].ForceShares.Where(g=>g.ForceId==3).Sum(g=>g.SharePercent)} items={bs.World.Items[186].Flags}/{bs.World.Items[142].Flags} mail="+string.Join(",",bs.World.SchemeSlots.Where(q=>q.ForceA==17&&q.Kind<=9).Select(q=>$"{q.ForceA}>{q.ForceB}/{q.Kind}@{q.ExpireTick}")));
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
 int h=act is SailStep {Heading:int hh}?hh:0;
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
while(waypoint<steps.Length-1&&double.Hypot(xx-steps[waypoint].x,yy-steps[waypoint].y)<27)waypoint++;
var aim=steps[waypoint];h=r.Sailing.DirectionTo(xx,yy,aim.x,aim.y);
var ocean=s.Screen.Ocean!;
if(waypoint>=5&&ocean.Heading>=200&&ocean.Heading<=235&&(ocean.WindAngle<16||ocean.WindAngle>240)&&ocean.SailAngle==196){trim=true;rot=4;init=true;}else if(waypoint<5&&waypoint>=1&&ocean.WindAngle<64&&ocean.Heading>=120&&ocean.SailAngle==0){trim=true;rot=-4;init=true;}else if(waypoint>=1&&ocean.Heading>=130&&ocean.Heading<=239&&ocean.WindAngle is >90 and <145&&ocean.SailAngle==0&&ocean.Heading-ocean.WindAngle>60){trim=true;rot=-4;init=true;}else if(!init&&waypoint>=1&&Math.Abs(((h-ocean.Heading+384)%256)-128)<14){int diff=((nav.BestSailAngle(h,xx,yy)-ocean.SailAngle+384)%256)-128; if(Math.Abs(diff)>(w.WorldTick>10524?54:34)){trim=true;init=true;rot=diff<0?-4:4;}}
}else if(w.WorldTick>=999999){int xx=bs.PlayerFleet.PosX,yy=bs.PlayerFleet.PosY;h=yy<8810&&xx>32120?r.Sailing.DirectionTo(xx,yy,32120,8840):r.Sailing.DirectionTo(xx,yy,31944,8840);if(!init&&yy>=7580){init=true;trim=true;}}var pick=wheels.MinBy(p=>Math.Abs(((p.h-h+384)%256)-128));
 var o=s.Screen.Ocean!;
 Console.WriteLine($"{nn} {w.WorldTick} {bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} rudder {o.Rudder} to {pick.h} heading {o.Heading} sail {o.SailAngle} fatigue={bs.PlayerFleet.Fatigue} days={nav.SailableDays()} wind {o.WindAngle} {o.WindSpeed}");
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
 if(s.Pending.Screen==ScreenId.TownSceneView){
  A(new EnterFacility(3));S();if(s.Pending.MsgId==54)Y(true);
  A(new SelectPierMenu(0));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
  A(new SelectDepartMenu(0));if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));S("depart");
 }
 if(continuing&&id==60&&bs.CurrentTown==49){
  A(new OpenCrewAlloc());A(new AdjustCrewAlloc(0,48));A(new AdjustCrewAlloc(1,48));A(new ConfirmCrewAlloc());if(s.Pending.MsgId==77)Y(true);
  foreach(var p in new[]{(33900,8300),(34290,7240),(34282,7090),(34272,7060),(34249,7054)}){
    nav.SetDestination(new SeaDestination(null,p.Item1,p.Item2,"Naha east"));
    for(int i=0;i<130&&s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>4&&Math.Pow(bs.PlayerFleet.PosX-p.Item1,2)+Math.Pow(bs.PlayerFleet.PosY-p.Item2,2)>144;i++)SailInput(new SailStep(1));
    S("approach Naha");Console.WriteLine($"xy={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY}");
  }
 }
 nav.SetDestination(SeaDestination.Town(w,id,name));int fights=0,px=0,py=0,pt=0;
 for(int i=0;i<850&&s.Pending.Screen!=ScreenId.TownSceneView;i++){
  if(s.Pending.Kind==PendingKind.YesNo){
   if(id==11&&s.Pending.MsgId==54){S("arrival supplies");Y(true);if(s.Pending.Screen==ScreenId.PierMenu)A(new SelectPierMenu(3));}else if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76)Y(s.Pending.Text!.Contains(name));else throw new Exception($"prompt {s.Pending.MsgId}");
   }else if(s.Pending.Screen==ScreenId.EventChoiceMenu&&id==11&&s.Pending.MenuOptions!.Any(z=>z.Text=="付錢吧")){A(new ChooseMenuItem(0));}else if(s.Pending.Screen==ScreenId.PlazaMenu&&id==13){A(new ChooseMenuItem(7));}else if(s.Pending.Screen==ScreenId.OceanSceneView&&nav.SailableDays()>4){
   if(bs.PlayerFleet.MobileShipIds.Take(4).Sum(z=>(int)w.MobileShips[z].SailorCount)<72||bs.PlayerFleet.MobileShipIds.Take(4).Sum(z=>(int)w.MobileShips[z].Durability)<144)throw new Exception("損船");if(w.WorldTick>=3516){if(w.WorldTick>69000||bs.PlayerFleet.Fatigue>75)throw new Exception("budget");if(Math.Abs(bs.PlayerFleet.PosX-px)+Math.Abs(bs.PlayerFleet.PosY-py)>12){px=bs.PlayerFleet.PosX;py=bs.PlayerFleet.PosY;pt=(int)w.WorldTick;}else if(w.WorldTick-pt>=90)throw new Exception("stalled");}if(i>80&&i%8==0&&id==15&&bs.PlayerFleet.Fatigue>=98)throw new Exception("safe stop");if(i%12==0)Hull();if(i%45==0)Console.WriteLine("MOBILE "+string.Join(",",bs.PlayerFleet.MobileShipIds.Take(4).Select(z=>w.MobileShips[z].Durability)));if(i%45==0)Console.WriteLine($"SEA {w.WorldTick} pos={bs.PlayerFleet.PosX}/{bs.PlayerFleet.PosY} toward {id} days={nav.SailableDays()}");
   SailInput(steps.Length==0?nav.NextAction():new SailStep(1));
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
if(src.Head.Hero!=3||src.Head.Seed!=seed||src.Head.Commit!=commit||src.Ops.Count<57462)throw new Exception("wrong tape");
foreach(var ex in src.Ops.Take(57462)){
 var got=driver.Replay(ex,false);if(TrialDriver.Compare(ex,got).Detail is {} diff)throw new Exception(diff);
 bs.ObserveExternal(ex.K switch {"a" when ex.Cam==true=>"SeaStep","a"=>"Submit","y"=>"YesNo","c"=>"SeaStep","d"=>"Dismiss",_=>ex.K},got.Ok,got.Reason);tape.Write(ex);nn++; if(nn==1867||nn==2834||nn==57462||nn==57462)Console.WriteLine($"CHECK {nn} {w.WorldTick} {driver.SignNow()} T{bs.CurrentTown} {bs.Gold} {w.Forces[3].SeaAreaInfluence[5]}:{w.Forces[17].SeaAreaInfluence[5]} rel={w.Forces[3].DiplomaticStates[17]}");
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
 if(bs.Gold<20000||!Held(153)||w.Forces[3].DiplomaticStates[17]!=0)throw new Exception("not safe");
 if(bs.PlayerFleet.Fatigue>32)Rest(3);
 southward=false;steps=pts;waypoint=0;init=false;SailTo(id);Fact($"T{id} held153={Held(153)}");
}

try{if(driver.SignNow()!="e8d1d00693196091")throw new Exception("bad prefix");foreach(var b in bs.PlayerShips)Console.WriteLine("ROOMS "+string.Join(",",b.RoomTypes));
void H(){Console.WriteLine("HULL "+string.Join(",",bs.PlayerShips.Select(x=>$"{x.Durability}/{x.MaxDurability}")));if(bs.PlayerShips.Any(sh=>sh.Durability<1))throw new Exception("hull");}
void W(int id,params (int,int)[] p){Console.WriteLine($"PORT{id} "+string.Join(",",w.Towns[id].ForceShares.Select(q=>$"{q.ForceId}:{q.SharePercent}")));if(w.Towns[id].ForceShares.Any(q=>q.ForceId==12&&q.SharePercent==100))throw new Exception("獨占停");if(bs.PlayerFleet.Fatigue>20)Rest(6);Travel(id,p);H();}
Fact($"#24勢力{w.Persons[24].ForceId}");if(w.Persons[24].ForceId!=3||Held(83)||s.EventRecordState(175).Completed)throw new Exception("不符合前提");
stage="綠角西行里斯本";W(31,(18024,7672),(18056,6824),(18152,6824));W(11,(18952,5912),(18952,5800),(19016,5752));

var natural=Uw4.Core.Time.Calendar.At(w.WorldTick);
Fact($"自然南返里斯本 月日 {natural.MonthIndex+1}/{natural.Day} E175={s.EventRecordState(175).Completed} 舵手書#83持有{Held(83)}");
if(!s.EventRecordState(175).Completed&&natural.Day>=15&&w.Persons[24].ForceId==3){
 stage="南返里斯本自然日旅館拿E175，不多等";
 long t=w.WorldTick;A(new EnterFacility(8));if(s.Pending.Screen==ScreenId.InnMenu)A(new SelectInnMenu(2));
 Fact($"自然日 E175={s.EventRecordState(175).Completed} #83={Held(83)} 取得耗刻{w.WorldTick-t}");
}
if(!s.EventRecordState(175).Completed||!Held(83)||bs.CurrentTown!=11)throw new InvalidOperationException("自然南返沒實際領書；未改錢");
stage="里斯本公會查真架與出售新舵手書；不盲買#111";
long gSale=bs.Gold,tSale=w.WorldTick;
A(new EnterFacility(5));
Console.WriteLine("里斯本真架 "+string.Join(",",r.Guild.StockOf(11))+" #111="+r.Guild.StockOf(11).Contains(111));
Console.WriteLine("任務條目 "+string.Join("|",Uw4.Core.Persistence.WorldRequests.Slots(w).Where(j=>!j.IsEmpty&&j.IssuerTownId==11).Select(j=>$"{j.Kind}/{j.ItemId}/{j.TargetTownId}")));
A(new SelectGuildMenu(1));
if(!r.Guild.OwnedItems().Contains(83))throw new InvalidOperationException("正常公會不給賣新舵手書");
A(new SelectItemSlot(83));
if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=1274)throw new InvalidOperationException("非標準正常售價");
Console.WriteLine("自然南返新書真報價 "+s.Pending.Text);Y(true);
if(s.Pending.Screen==ScreenId.ItemSelectView)A(new CancelItemSelect());if(s.Pending.Screen==ScreenId.GuildMenu)A(new SelectGuildMenu(5));
if(Held(83)||bs.Gold-gSale!=72000||w.WorldTick!=tSale)throw new InvalidOperationException("未實收正常72k或有過日");
Fact($"自然南返真售書 {gSale}→{bs.Gold} 增{bs.Gold-gSale} t={w.WorldTick}, four ships, no departure");
}catch(Exception x){Console.WriteLine(x);Fact("stop");}
Console.WriteLine("END "+driver.SignNow());tape.End(new TapeEnd{Stop="未完賽：里斯本",Ops=nn,Days=bs.ElapsedDays,RuleSig=VideoTape.RuleSig(s),FlowSig=VideoTape.FlowSig(s)});
