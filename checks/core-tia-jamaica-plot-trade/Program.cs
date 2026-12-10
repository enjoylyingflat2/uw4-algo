using Uw4.Core;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var d=BotSession.GameData.Load(args[0]);
var stock=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_6.json"));
int Share(Uw4.Data.World w,int t)=>w.Towns[t].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>(int)x.SharePercent);
if(stock.Forces[21].TreasuryGold!=50000||Share(stock,67)!=0||Share(stock,68)!=0)throw new Exception("Unexpected stock baseline");
var s=GameSession.StartAtTitle(d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library);
void Check(bool x,string note) { if(!x)throw new Exception($"{note}; {s.Pending.Kind}/{s.Pending.Screen}/{s.Pending.MsgId} {s.Pending.Text}; tick {s.World.WorldTick}; events {string.Join(',',s.PlayedEvents)}; last {string.Join(" | ",s.DialogLog.TakeLast(3).Select(x=>x.Text))}"); }
void Do(PlayerAction a){var r=s.Submit(a);Check(r.Accepted,r.Reason??a.ToString()!);}
void Drain(){for(int i=0;i<950&&s.Pending.Kind==PendingKind.EventDialog;i++)Do(new AdvanceDialog());}
Do(new ChooseMenuItem(1));
Do(new ChooseMenuItem(6));
Do(new ChooseMenuItem(0));
Drain();
var w=s.World;var pf=w.Forces[w.PlayerForceId];
Console.WriteLine($"Stock #6 funds={stock.Forces[21].TreasuryGold} shares #67/#68={Share(stock,67)}/{Share(stock,68)}");
Console.WriteLine($"Title opening hero={w.ProtagonistId}, events={string.Join(',',s.PlayedEvents)}, flags0={w.EventFlags[0]}, funds={pf.TreasuryGold}, shares #67/#68={Share(w,67)}/{Share(w,68)}, tick={w.WorldTick}, screen={s.Pending.Screen}");
Check(w.ProtagonistId==6&&s.PlayedEvents.Contains(30)&&!s.PlayedEvents.Contains(114)&&pf.TreasuryGold==0&&Share(w,67)==20&&Share(w,68)==20&&(w.EventFlags[0]&1)!=0,"E30 must really run before pier");
Check(s.Pending.Screen==ScreenId.TownSceneView,"normal town after E30");
Do(new EnterFacility(3));Drain();
Console.WriteLine($"First public pier E114={s.PlayedEvents.Contains(114)}, funds={pf.TreasuryGold}, shares #67/#68={Share(w,67)}/{Share(w,68)}, tick={w.WorldTick}, screen={s.Pending.Screen}; last {string.Join(" | ",s.DialogLog.TakeLast(5).Select(x=>x.Text))}");
Check(s.PlayedEvents.Contains(114)&&pf.TreasuryGold==50000&&Share(w,67)==20&&Share(w,68)==20,"E114 restores exactly 50000 on public pier before any spending");
(int area,int total) PublicInfluence()
{
 Do(new OpenRouteMap());Drain();
 Do(new SwitchRouteMapArea(6));Drain();
 Do(new SelectRouteMapForce(21));Drain();
 var f=s.Screen.RouteMap?.Frame?.ForceInfo;
 Check(f?.ForceId==21&&f.IsPlayer,"public own force map info");
 var result=(f!.AreaInfluence,f.TotalInfluence);
 Do(new CloseRouteMapForceInfo());Drain();
 Do(new CloseRouteMap());Drain();
 return result;
}
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(true).Accepted,"public refill");Drain();}
Check(s.Pending.Screen==ScreenId.PierMenu,"public pier after loan/refill");
Do(new SelectPierMenu(3));Drain();
Check(s.Pending.Screen==ScreenId.TownSceneView,"leave departure prep to read public own influence");
var startInf=PublicInfluence();
Console.WriteLine($"Before Jamaica: region {startInf.area} world total {startInf.total}, now {pf.TreasuryGold}.");
Do(new EnterFacility(3));Drain();
Do(new SelectPierMenu(0));Drain();
Do(new SelectDepartMenu(0));Drain();
if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine($"Departure question {s.Pending.MsgId}: {s.Pending.Text}"); Check(s.AnswerYesNo(true).Accepted,"departure confirmation");Drain();}
int stage=0;
var way=new[]{(11480,8024)};
int Signed(int n)=>((n+128)&255)-128;
for(int i=0;i<2200;i++)
{
   if(s.Pending.Kind==PendingKind.YesNo && s.Pending.Text?.Contains("牙買加")==true)
   {
     Check(s.AnswerYesNo(true).Accepted,"dock Jamaica");Drain();
     break;
   }
   if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Check(s.AnswerYesNo(false).Accepted,"month report");Drain();continue;}
   if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=70 and <=76){Check(s.AnswerYesNo(false).Accepted,"not the intended port");Drain();continue;}
   var v=s.Screen.Ocean;
   Check(v!=null&&v.Water>0&&v.Food>0&&v.Fatigue<100,"safe sailing");
   var p=way[stage];
   if(stage<way.Length-1&&Math.Abs(p.Item1-v!.FleetX)<=8&&Math.Abs(p.Item2-v.FleetY)<=8)p=way[++stage];
   int heading=(int)Math.Round(Math.Atan2(p.Item1-v!.FleetX,-(p.Item2-v.FleetY))*128/Math.PI)&255;
   bool turn=Math.Abs(Signed(heading-v.Heading))>=12;
   if(v.HalfSail!=turn)Do(new ToggleHalfSail(turn));
   int trim=turn?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
   int sail=Signed(v.SailAngle);
   if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
   Do(new SailStep(1,Heading:heading));Drain();
}
Check(w.Fleets[w.PlayerFleetId].CurrentTownId==64&&s.Pending.Screen==ScreenId.TownSceneView,"formal Jamaica arrival");
Console.WriteLine($"Jamaica t{w.WorldTick}, treasury {pf.TreasuryGold}, public E31={s.PlayedEvents.Contains(31)}, E115={s.PlayedEvents.Contains(115)}, E32={s.PlayedEvents.Contains(32)}");
Do(new EnterFacility(7));Drain();
Do(new ChooseMenuItem(0));Drain();
Check(s.Pending.Kind==PendingKind.Amount&&s.Pending.MaxAmount>=s.Pending.Step*2,"two public bags quote");
int fee=s.Pending.Step*2;
uint before=pf.TreasuryGold;
Do(new CommercialInvest(fee));Drain();
Check(Share(w,64)==2&&before-pf.TreasuryGold==fee,"two bags legal price and shares");
Do(new ChooseMenuItem(7));Drain();
var endInf=PublicInfluence();
Console.WriteLine($"Jamaica public two-bag contract paid {fee}; own share {Share(w,64)}%; region influence {startInf.area}->{endInf.area}, world total {startInf.total}->{endInf.total}; treasury {pf.TreasuryGold}; tick {w.WorldTick}; E31={s.PlayedEvents.Contains(31)}, E115={s.PlayedEvents.Contains(115)}, E32={s.PlayedEvents.Contains(32)}");
Check(endInf.area<350&&!s.PlayedEvents.Contains(32),"does not buy through 350");
Check(w.WorldTick==443&&Share(w,64)==2&&s.PlayedEvents.Contains(31)&&!s.PlayedEvents.Contains(115),"same public Jamaica prefix");

bool sugar=args.Contains("one-sugar");
const uint cashFloor=45000;
uint buyPrice=0;
Do(new EnterFacility(1));Drain();Do(new SelectTradeMenu(0));Drain();
Check(s.Pending.Screen==ScreenId.TradingView&&s.Screen.Trading is not null,"normal public Jamaica market");
var quote=s.Screen.Trading!.Offers.SingleOrDefault(x=>x.CommodityId==11);
Console.WriteLine($"Public Jamaica quote sugar t{w.WorldTick}: {quote?.Price}, quota {quote?.Remaining}, grade {quote?.Grade}, doubles {quote?.DoublePrice}; all offers {string.Join(';',s.Screen.Trading.Offers.Select(x=>$"{x.CommodityId}/{x.Price}/{x.Remaining}"))}.");
if(quote is null||quote.Remaining<1||s.Screen.Trading.CargoSlots.Count(x=>x.IsRoom&&x.CommodityId is null)<1||quote.Price+cashFloor>pf.TreasuryGold)
{
 Do(new CancelTrade());Drain();Console.WriteLine("STOP unavailable public executable #11; no departure or spending.");return;
}
buyPrice=quote.Price;
if(sugar)
{
 Do(new BuySpecialty(quote.OfferRow));Drain();
 Check(s.Screen.Trading!.TotalExpense==buyPrice&&s.Screen.Trading.GoldAfterSettlement>=cashFloor,"one affordable sugar lot genuine cart");
 Do(new ConfirmTrade());Drain();Check(s.Pending.Kind==PendingKind.YesNo&&s.AnswerYesNo(true).Accepted,"genuine settlement");Drain();
 Check(pf.TreasuryGold==48950-buyPrice&&w.WorldTick==491,"single public purchase exact charge and daily time");
 Console.WriteLine($"Committed one #11 at {buyPrice}; t{w.WorldTick}, treasury {pf.TreasuryGold}.");
}
else {Do(new CancelTrade());Drain();}
Do(new SelectTradeMenu(3));Drain();
uint priorTick=w.WorldTick;
uint priorGold=pf.TreasuryGold;
Do(new EnterFacility(3));Drain();
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(true).Accepted,"public refill Jamaica");Drain();}
Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(0));Drain();
bool arrived=Leg(67,"波多韋羅",new[]{(11112,8952)});
Check(arrived&&w.Fleets[w.PlayerFleetId].CurrentTownId==67&&s.Pending.Screen==ScreenId.TownSceneView,"formal home arrival");
Console.WriteLine($"Natural return to #67 t{w.WorldTick}; travel+departure {w.WorldTick-priorTick}; operational charge {priorGold-pf.TreasuryGold}. E31={s.PlayedEvents.Contains(31)}, E115 before pier={s.PlayedEvents.Contains(115)}");
Do(new EnterFacility(3));Drain();
Check(s.PlayedEvents.Contains(115)&&s.PlayedEvents.Contains(31)&&Share(w,64)==2&&!s.PlayedEvents.Contains(32),"normal E115 with Jamaica shares and no E32");
Console.WriteLine($"Public #67 pier E115=True; tick {w.WorldTick}; {s.Pending.Kind}/{s.Pending.Screen}/{s.Pending.MsgId}; last {string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text))}");
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(false).Accepted,"decline optional refill during evidence check");Drain();}
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"decline ratio change");Drain();}
if(s.Pending.Screen==ScreenId.PierMenu){Do(new SelectPierMenu(3));Drain();}
var after=PublicInfluence();
Check(after.total==41&&after.area==41,"observable regional and world total conserved");
Console.WriteLine($"Portobelo final tick {w.WorldTick}, cash {pf.TreasuryGold}, regional/world {after.area}/{after.total}, player shares 64/67/68 = {Share(w,64)}/{Share(w,67)}/{Share(w,68)}.");
if(sugar)
{
 uint saleAt=w.WorldTick,cashBeforeSale=pf.TreasuryGold;
 Do(new EnterFacility(1));Drain();Do(new SelectTradeMenu(0));Drain();
 var lot=s.Screen.Trading?.CargoSlots.SingleOrDefault(x=>x.IsRoom&&x.CommodityId==11);
 Check(s.Pending.Screen==ScreenId.TradingView&&lot is not null&&lot.CostPrice==buyPrice&&lot.UnitPrice is not null,"real sugar carried one lot to named Portobelo");
 Console.WriteLine($"Actual #67 sell quote {lot!.UnitPrice}, original cost {buyPrice}, at t{w.WorldTick}, cash {pf.TreasuryGold}; E115 live.");
 Do(new MoveCargoToSell(0,lot.CargoSlot));Drain();
 uint sell=s.Screen.Trading!.TotalIncome;
 Check(sell>0&&s.Screen.Trading.GoldAfterSettlement>=cashFloor,"public one-lot positive settlement");
 Do(new ConfirmTrade());Drain();Check(s.Pending.Kind==PendingKind.YesNo&&s.AnswerYesNo(true).Accepted,"genuine sale");Drain();
 Check(pf.TreasuryGold==cashBeforeSale+sell&&w.WorldTick==saleAt+48,"real sale receipt");
 Do(new SelectTradeMenu(3));Drain();
 var finalInf=PublicInfluence(); Check(finalInf.total==41&&finalInf.area==41&&s.PlayedEvents.Contains(115),"ordinary trade not influence and E115 retained");
 Console.WriteLine($"PASS treatment: buy{buyPrice} sell{sell}; t{w.WorldTick}, remaining {pf.TreasuryGold}, net versus shared 48950 {(long)pf.TreasuryGold-48950}, E115 True, world{finalInf.total}.");
}
else Console.WriteLine($"PASS control: no trade, t{w.WorldTick}, remaining {pf.TreasuryGold}, net versus shared 48950 {(long)pf.TreasuryGold-48950}, E115 True, world{after.total}.");
bool investHome=args.Contains("portobelo-commercial20");
if(args.Contains("ruin21")||investHome)
{
   Check(w.WorldTick==(sugar?733:637) && pf.TreasuryGold==(sugar?49730:48908) && (w.RuinStates[21]&1)==0&&s.Pending.Screen==ScreenId.TownSceneView,"untouched real homeport fixture");
   uint tick=w.WorldTick, cash=pf.TreasuryGold;
   var attempt=s.Submit(new EnterFacility(11));Drain();
   Console.WriteLine($"Public #67 gate accepted={attempt.Accepted}, reason={attempt.Reason}, last={string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text))}");
   Check(attempt.Accepted,"public #67 ruin entrance usable");
   {
      Check((w.RuinStates[21]&1)!=0,"real first discovery");
      var found=PublicInfluence();
      Check(found.area==71&&found.total==71&&w.WorldTick==tick&&pf.TreasuryGold==cash,"zero-cost first discovery +30");
      Check(!new[]{147,148,32}.Any(s.PlayedEvents.Contains),"did not trigger unrelated material or E32");
      Console.WriteLine($"Public #21 discovered; regional/world {after.area}/{after.total}->{found.area}/{found.total}; tick {tick}->{w.WorldTick}; gold {cash}->{pf.TreasuryGold}; E147/148/32 all false.");
      if(args.Contains("refit-quote"))
      {
         Check(sugar && tick==733 && cash==49730,"same live sugar branch");
         Do(new EnterFacility(2));Drain();
         Check(s.Pending.Screen==ScreenId.ShipyardMenu,"actual home shipyard");
         Do(new SelectShipyardMenu(3));Drain();Do(new SelectShipSlot(0));Drain();
         var baseView=s.Screen.Remodel ?? throw new Exception("no public refit view");
         var slot=Enumerable.Range(0,baseView.Rooms.Count).First(i=>baseView.Rooms[i]==10);
         Check(baseView.Rooms.Count(r=>r==9)==4&&baseView.Rooms.Count(r=>r==10)==3,"actual original 4 supply, 3 cargo");
         for(int cycle=0;cycle<4&&s.Screen.Remodel?.Rooms[slot]!=9;cycle++){Do(new RemodelAction(slot));Drain();}
         var refitQuote=s.Screen.Remodel ?? throw new Exception("lost refitQuote");
         Check(refitQuote.Rooms.Count(r=>r==9)==5 && refitQuote.Rooms.Count(r=>r==10)==2 && refitQuote.Rooms.Where((r,i)=>i!=slot).SequenceEqual(baseView.Rooms.Where((r,i)=>i!=slot)) && w.WorldTick==tick && pf.TreasuryGold==cash,"one empty cargo to supply; nothing else changed");
         Console.WriteLine($"Public refit quote: slot {slot}, cost {refitQuote.Cost}, days {refitQuote.Days}; 4 supply/3 cargo -> 5/2; cash {cash}; tick {tick}.");
         var playerShip=w.Ships[baseView.ShipId];
         if(args.Contains("refit-apply"))
         {
            Check(refitQuote.Cost==0&&refitQuote.Days==2,"public fee and duration");
            var crew=playerShip.SailorCount;
            Do(new ConfirmRemodel());Drain();
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)
            {Check(s.AnswerYesNo(true).Accepted,"public confirm refit");Drain();}
            Check(w.WorldTick==tick+96&&pf.TreasuryGold==cash&&playerShip.SailorCount==crew&&playerShip.RoomTypes[slot]==9,
               "actual remodel reflects quoted time, fee, crew and room");
            Do(new SelectShipSlot(-1));Drain();Do(new LeaveFacility());Drain();
         }
         else
         {
            Do(new CancelRemodel());Drain();
            Check(w.WorldTick==tick&&pf.TreasuryGold==cash,"quote cancelled");
            if(!args.Contains("refill-control"))return;
            Do(new SelectShipSlot(-1));Drain();Do(new LeaveFacility());Drain();
         }
         uint refillAt=w.WorldTick, refillCash=pf.TreasuryGold;
         Check(s.Pending.Screen==ScreenId.TownSceneView,"back to town from shipyard");
         Do(new EnterFacility(3));Drain();
         Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54&&s.AnswerYesNo(true).Accepted,"real public port refill");Drain();
         if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962)
         {Check(s.AnswerYesNo(false).Accepted,"keep supply ratio");Drain();}
         Check(w.WorldTick==refillAt && s.Pending.Screen==ScreenId.PierMenu,"refill, no departure");
         bool applied=args.Contains("refit-apply");
         Check(playerShip.Water==(applied?250:200) && playerShip.Food==(applied?250:200) && playerShip.SailorCount==31 && refillCash-pf.TreasuryGold==(applied?124:24),"actual single-hull supplies and cash at the dock");
         Console.WriteLine($"Real refill: t{w.WorldTick}, cash {pf.TreasuryGold}, cost {refillCash-pf.TreasuryGold}, hull W/F {playerShip.Water}/{playerShip.Food}, crew {playerShip.SailorCount}.");
      }
      if(investHome)
      {
         Check(s.Screen.TownInfo?.TownId==67&&s.Screen.TownInfo.EconomyDev==100&&s.Screen.TownInfo.MilitaryDev==200&&
              s.Screen.TownInfo.TopForces.Any(x=>x.IsPlayerForce&&x.SharePercent==20),"observable Portobelo market anchor");
         Do(new EnterFacility(1));Drain();
         Do(new SelectTradeMenu(1));Drain();
         Check(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step==50&&s.Pending.MaxAmount==1000,"public 20-bag commercial quote");
         Do(new CommercialInvest(1000));Drain();
         Check(s.Pending.Screen==ScreenId.TradeMenu,"commercial settlement returned to trade options");
         Do(new SelectTradeMenu(3));Drain();
         var gained=PublicInfluence();
         Check(w.WorldTick==tick+48&&cash-pf.TreasuryGold==1000&&Share(w,67)==40&&gained.area==84&&gained.total==84,
              "one payment must produce expected exact shares, 48 ticks, and +13 regional/world points");
         Check(s.PlayedEvents.Contains(115)&&!s.PlayedEvents.Contains(32)&&!s.PlayedEvents.Contains(116)&&w.Persons[36].ForceId!=w.PlayerForceId,
              "tested growth is not a #36 recruitment or E32/E116");
         Console.WriteLine($"PASS one actual Portobelo commercial payment 1000: t{tick}->{w.WorldTick}, treasury {cash}->{pf.TreasuryGold}, shares 20->40%, region/world {found.area}/{found.total}->{gained.area}/{gained.total}; E32 false, #36 absent.");
      }
   }
}
bool Leg(int dest,string name,(int X,int Y)[] path)
{
 int i=0;
 uint posStart=w.WorldTick;
 for(int n=0;n<650;n++)
 {
   if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.Text?.Contains(name)==true){Check(s.AnswerYesNo(true).Accepted,"formal dock");Drain();return true;}
   if(s.Pending.Kind==PendingKind.YesNo&&(s.Pending.MsgId is 99 or >=70 and <=76 || s.Pending.Text?.Contains("支援嗎")==true)){Check(s.AnswerYesNo(false).Accepted,"decline optional");Drain();continue;}
   if(s.Screen.Ocean is not {} v||v.Water<25||v.Food<25||v.Fatigue>=60||pf.TreasuryGold<45000) {Console.WriteLine($"Stop to {name}: {s.Pending.Screen}/{s.Pending.MsgId} {s.Pending.Text}, tick {w.WorldTick}.");return false;}
   var p=path[i];
   if(i<path.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)p=path[++i];
   int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
   bool turn=Math.Abs(Signed(heading-v.Heading))>=12;
   if(v.HalfSail!=turn)Do(new ToggleHalfSail(turn));
   int trim=turn?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
   int sail=Signed(v.SailAngle);
   if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
   Do(new SailStep(1,Heading:heading));Drain();
 }
 return false;
}
