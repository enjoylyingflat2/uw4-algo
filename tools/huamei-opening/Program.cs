using Uw4.Bot.Nav;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using System.Text.Json;
var data=BotSession.GameData.Load(args[0]);
var s=Uw4.Bot.Video.HeadlessVideo.StartAtTitle(data,503003u);
var bs=BotSession.Attach(s,data,"title→newgame_3");int n=0;
using var outp=new StreamWriter(args[3]);int nn=0;
void WriteA(PlayerAction act){outp.WriteLine(JsonSerializer.Serialize(new{t="a",n=++nn,kind=act.GetType().Name,args=(object)act,ok=true}));}
void H(){outp.WriteLine(JsonSerializer.Serialize(new{t="h",n=nn,tick=bs.World.WorldTick,hash=ActionTape.StateHash(bs)}));outp.Flush();}
void DR(){
 for(int i=0;i<200 && s.Pending.Kind==PendingKind.EventDialog;i++){
  if(!bs.TrySubmit(new AdvanceDialog())) throw new Exception(bs.LastReject);WriteA(new AdvanceDialog());
 }
 s.DismissAllDialogs();
}
void A(PlayerAction z){if(!bs.TrySubmit(z))throw new Exception($"{z}: {bs.LastReject}, {s.Pending.Screen}/{s.Pending.Kind}");WriteA(z);DR();}
void Y(bool yn){if(!bs.TryAnswer(yn))throw new Exception(bs.LastReject);outp.WriteLine(JsonSerializer.Serialize(new{t="y",n=++nn,yes=yn,ok=true}));DR();}
void State()=>Console.WriteLine($"n={nn} t={bs.World.WorldTick} {s.Pending.Screen} {s.Pending.MsgId}:{s.Pending.Text} "+string.Join('|',s.Pending.MenuOptions?.Select(v=>$"{v.Index}:{v.Text}")??[]));
for(int i=0;i<20;i++){
 State();var picks=s.Screen.Title?.PickedSkills??Array.Empty<int>();
 if(s.Pending.Screen==ScreenId.TitleView)A(new ChooseMenuItem(s.Pending.MenuOptions!.First(z=>z.Text.Contains("新遊戲")).Index));
 else if(s.Pending.Screen==ScreenId.ScenarioSelectView)A(new ChooseMenuItem(3));
 else if(s.Pending.Screen==ScreenId.PlayerStatusView)A(new ChooseMenuItem(0));
 else if(s.Pending.Screen==ScreenId.SkillMenu){var pr=new[]{"會計","交涉","測量","航海","砲術","語言"};var c=pr.Select(t=>s.Pending.MenuOptions!.FirstOrDefault(q=>q.Enabled&&!picks.Contains(q.Index)&&q.Text.Contains(t))).FirstOrDefault(q=>q!=null);if(c==null)break;A(new ChooseMenuItem(c.Index));}
 else if(s.Pending.Kind==PendingKind.YesNo)Y(true);else break;
}
var w=bs.World;var r=bs.Queries.For(w);var f=bs.PlayerFleet;var nav=new SeaNavigator(bs,bs.Queries,new List<string>());
void S(){H();State();Console.WriteLine($"town={bs.CurrentTown} gold={bs.Gold} days={nav.SailableDays()} ships="+string.Join(',',bs.PlayerShips.Select(k=>$"{k.Name}/{k.SailorCount}/{k.RoomTypes.Count(z=>z==10)}"))+" events="+string.Join(',',Enumerable.Range(1,340).Where(i=>s.EventRecordState(i).Completed)));}
int cap = int.Parse(args[1]);
if(cap>3){
 A(new EnterFacility(2));A(new SelectShipyardMenu(3));
 for(int j=0;j<2;j++){
  A(new SelectShipSlot(j)); State();
  foreach(int ix in (cap==5?new[]{24,22}:new[]{24})){
   if(!s.Pending.Remodel!.Rooms.Any())throw new Exception();
   for(int j2=0;j2<5 && s.Pending.Remodel!.Rooms[ix]!=10;j2++)A(new RemodelAction(ix));
   if(s.Pending.Remodel!.Rooms[ix]!=10)throw new Exception("slot "+ix);
  }
  A(new ConfirmRemodel()); State();
  if(s.Pending.Kind==PendingKind.YesNo)Y(true); S();
 }
 A(new SelectShipSlot(-1));A(new SelectShipyardMenu(5));
}
void Exchange(int destination,bool unload,bool buy){
 int from=bs.CurrentTown;
 long cash=bs.Gold;
 var lots=Enumerable.Range(0,5).Select(i=>(i,id:r.Specialty.GetSpecialtyCommodity(from,i,true),g:r.Specialty.GetSpecialtyGrade(from,i))).Where(x=>x.id>=0&&x.id<106).Select(x=>(x.i,x.id,quantity:r.Cart.GetBuyQuota(from,x.i), buy:r.Prices.GetBuyPrice(from,x.id,x.g), sell:r.Prices.GetSellPrice(destination,x.id,x.g))).Where(x=>x.quantity>0&&x.sell>x.buy).OrderByDescending(x=>x.sell-x.buy).ToArray();
 Console.WriteLine("QUOTE "+from+" "+string.Join(" ",lots));
 A(new EnterFacility(1));A(new SelectTradeMenu(0));
 if(unload)for(int ship=0;ship<2;ship++){A(new SelectShip(ship));A(new SellAll());}
 if(buy){
 int filled=0;
 foreach(var lot in lots)for(int q=0;q<lot.quantity && filled<cap*2 && (cash-lot.buy)>=10000;q++){
  A(new SelectShip(filled/cap));int row=Array.FindIndex(w.TradeCart.OfferRows,o=>o.SlotIndex==lot.i&&o.RemainingBuyable>0); if(row<0)break; int old=(int)w.TradeCart.TotalExpense; A(new BuySpecialty(row)); if(w.TradeCart.TotalExpense==old)throw new Exception("buy no change"); cash-=lot.buy; filled++;
 }
 }
 A(new ConfirmTrade()); for(int i=0;i<3&&s.Pending.Kind==PendingKind.YesNo;i++)Y(true);
 if(s.Pending.Screen==ScreenId.TradeMenu)A(new SelectTradeMenu(3)); S();
}
void Voyage(int destination){
 var town=w.TownStatics[destination].Name;
 A(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Y(true);
 A(new SelectPierMenu(0));
 while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 29 or 30 or 92)Y(s.Pending.MsgId!=29);
 A(new SelectDepartMenu(0)); if(s.Pending.Screen==ScreenId.DepartMenu)A(new SelectDepartMenu(0));
 nav.SetDestination(SeaDestination.Town(w,destination,town));
 for(int i=0;i<550&&s.Pending.Screen!=ScreenId.TownSceneView;i++){
  if(s.Pending.Kind==PendingKind.YesNo){ if(s.Pending.MsgId==99)Y(false);else if(s.Pending.MsgId is >=70 and <=76)Y(s.Pending.Text!.Contains(town));else throw new Exception($"msg {s.Pending.MsgId}");}
  else if(s.Pending.Screen==ScreenId.OceanSceneView&&bs.AtSea&&nav.SailableDays()>2)A(nav.NextAction()); else throw new Exception($"stalled {s.Pending.Screen} {nav.SailableDays()}");
 }
 if(bs.CurrentTown!=destination||s.Pending.Screen!=ScreenId.TownSceneView)throw new Exception("arrival"); S();
}
S(); Exchange(55,false,true); Voyage(55); Exchange(54,true,true); Voyage(54); Exchange(55,true,false);
Console.WriteLine($"LAP1 {bs.Gold} {w.WorldTick}");
Exchange(55,false,true); Voyage(55); Exchange(54,true,true); Voyage(54); Exchange(55,true,false);
Console.WriteLine($"LAP2 {bs.Gold} {w.WorldTick}");
if(args[2]=="target"){
 for(int i=3;i<=8&&bs.Gold<120000;i++){
  Exchange(55,false,true);Voyage(55);Exchange(54,true,true);Voyage(54);Exchange(55,true,false);
  Console.WriteLine($"LAP{i} {bs.Gold} {w.WorldTick}");
 }
 Console.WriteLine($"TARGET {cap} {bs.Gold} {w.WorldTick} {ActionTape.StateHash(bs)}");
}
