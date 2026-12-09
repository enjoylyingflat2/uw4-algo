using Uw4.Core;
using Uw4.Data;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
var data = BotSession.GameData.Load(args[0]);
var s = GameSession.StartAtTitle(data.Texts, GameOptions.Original, new MemorySaveSlotStore(), new FileWorldSource(data.SavesDir), data.Library);
void Check(bool yes, string label)
{
    if(!yes) throw new InvalidOperationException($"{label}; pending={s.Pending.Kind}/{s.Pending.Screen}, msg={s.Pending.MsgId}, tick={s.World.WorldTick}");
}
void Send(PlayerAction action)
{
    var result=s.Submit(action);
    Check(result.Accepted,$"{action}: {result.Reason}");
}
void Dialogs(bool opening = false)
{
    for(int i=0;i<500;i++)
    {
        if(s.Pending.Kind==PendingKind.EventDialog) Send(new AdvanceDialog());
        else if(opening && s.Pending.Screen==ScreenId.EventChoiceMenu) Send(new ChooseMenuItem(0));
        else return;
    }
    throw new InvalidOperationException("Dialogue bound");
}
void Yes()
{
    Check(s.Pending.Kind==PendingKind.YesNo,"Yes/no");
    Check(s.AnswerYesNo(true).Accepted,"Answer yes");
    Dialogs();
}
Send(new ChooseMenuItem(1));Send(new ChooseMenuItem(0));Send(new ChooseMenuItem(0));
Check(s.Pending.Kind==PendingKind.EventDialog,"Opening skill prompt");
Send(new AdvanceDialog());
foreach (var skill in new[]{0,1,2}) Send(new ChooseMenuItem(skill));
Check(s.AnswerYesNo(true).Accepted,"Confirm skill"); Dialogs(true);
var w=s.World; var f=w.Fleets[w.PlayerFleetId]; var ship=w.Ships[f.ShipInstanceIds[0]]; var force=w.Forces[w.PlayerForceId];
Check(w.WorldTick==0 && force.TreasuryGold==30000 && ship.SailorCount==0,"Opening state");
Send(new EnterFacility(4)); Dialogs();
Check(s.Pending.Screen==ScreenId.TavernMenu,"Tavern");
Send(new SelectTavernMenu(2)); Dialogs(); Yes();
Check(s.Pending.Kind==PendingKind.CrewAlloc && s.Pending.CrewTarget>=9,"Allocate 9");
uint hired=force.TreasuryGold;
Check(w.WorldTick==48,"Hire advances one day");
Send(new AdjustCrewAlloc(0,9)); Send(new ConfirmCrewAlloc()); Dialogs();
if(s.Pending.Kind==PendingKind.YesNo) Yes();
Check(ship.SailorCount==9 && s.Pending.Screen==ScreenId.TavernMenu,"Crew assigned");
Send(new LeaveFacility()); Dialogs();
bool autoPier=s.Pending.Screen!=ScreenId.TownSceneView;
if (!autoPier) { Send(new EnterFacility(3)); Dialogs(); }
Check(w.CurrentFacilityId==3 && s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54,"Pier resupply, not exit confirmation");
Yes();
Check(force.TreasuryGold==hired-100 && ship.Water==50 && ship.Food==50 && s.Pending.Screen==ScreenId.PierMenu,"Refill result");
Send(new SelectPierMenu(0)); Dialogs();
Check(s.Pending.Screen==ScreenId.DepartMenu,"Depart choice");
Send(new SelectDepartMenu(0)); Dialogs();
if (s.Pending.Screen==ScreenId.EventChoiceMenu)
{
    var answer=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled && x.Text.Trim()=="沒問題。");
    Check(answer is not null,"Known fixed departure tutorial choice");
    Send(new ChooseMenuItem(answer!.Index)); Dialogs();
}
Check(s.Pending.Screen==ScreenId.OceanSceneView,"Reached at-sea input");
Check(w.WorldTick==48 && w.PlayerFleetDepartureTownId==11 && !s.PlayedEvents.Contains(139),"No-buy departure");
Console.WriteLine($"fixed Raphael opening without market visit: hire {30000-hired}, supply {hired-force.TreasuryGold}, cash {force.TreasuryGold}, crew {ship.SailorCount}, water/food {ship.Water}/{ship.Food}, first departure tick {w.WorldTick}, origin {w.PlayerFleetDepartureTownId}, auto pier {autoPier}. No SailStep or changed seed.");
Console.WriteLine($"Departure #9={w.Persons[9].ForceId}, played {string.Join(',',s.PlayedEvents)}");
Check(s.PlayedEvents.Contains(46) && w.Persons[9].ForceId==w.PlayerForceId, "Published E46 and #9 first departure membership");
if(!args.Contains("athens"))return;
Check(Hop(12,"休達",new[]{(18952,5800),(18952,5912),(19248,6016),(19336,6016),(19384,6040)}),"round trip reached Ceuta");
if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Dialogs(true);}
if(!Hop(27,"阿爾及爾",new[]{(20328,5896)}))return;
if(!Hop(28,"突尼斯",new[]{(20456,5800),(21160,5784),(21144,5880)}))return;
if(!Hop(17,"西拉庫薩",new[]{(21320,5848),(21656,5976),(21736,5880),(21704,5880)}))return;
if(!Hop(20,"克里特",new[]{(22360,6008),(22648,5976),(22808,6056)}))return;
if(!Hop(19,"雅典",new[]{(22648,5976),(22600,5800)}))return;
Console.WriteLine($"E50 game {s.PlayedEvents.Contains(50)}; #9 {w.Persons[9].ForceId}, #11 {w.Persons[11].ForceId}, flag4 {w.EventFlags[0]&16}, UI {s.Pending.Screen}, events {string.Join(',',s.PlayedEvents)}, dialog {string.Join(" | ",s.DialogLog.TakeLast(5).Select(l=>l.Text))}");
Check(w.WorldTick==1600 && s.PlayedEvents.Contains(50) && w.Persons[9].ForceId==w.PlayerForceId && w.Persons[11].ForceId==w.PlayerForceId && (w.EventFlags[0]&16)!=0, "Athens verifies E50, crew and flag 4");
if(!args.Contains("merchant"))return;
if(!Hop(20,"克里特",new[]{(22648,5976),(22808,6056)}))throw new Exception("Return leg not complete");
if(!Hop(17,"西拉庫薩",new[]{(22648,5976),(22360,6008),(21736,5880),(21704,5880)}))throw new Exception("Return leg not complete");
if(!Hop(28,"突尼斯",new[]{(21736,5904),(21712,6040),(21600,6120),(21400,6120),(21320,5848),(21160,5784),(21144,5880)}))throw new Exception("Return leg not complete");
 Console.WriteLine($"Tunis choice {s.Pending.Text}: {string.Join("|",s.Pending.MenuOptions?.Select(k=>k.Index+":"+k.Text)??Array.Empty<string>())}; {string.Join("|",s.DialogLog.TakeLast(5).Select(x=>x.Text))}");
 if(s.Pending.Screen==ScreenId.EventChoiceMenu){var skip=s.Pending.MenuOptions?.Single(x=>x.Text.Trim()=="已經沒事兒了。"); Check(skip!=null,"known optional tutorial refusal"); Send(new ChooseMenuItem(skip!.Index)); Dialogs();}
if(!Hop(27,"阿爾及爾",new[]{(21160,5784),(20456,5804),(20328,5896)}))throw new Exception("Return leg not complete");
if(!Hop(12,"休達",new[]{(19992,5856),(19384,6040)}))throw new Exception("Return leg not complete");
if (s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Dialogs();}
if(!Hop(11,"里斯本",new[]{(19336,6016),(19248,6016),(18952,5912),(18952,5800),(19016,5752)}))throw new Exception("Return leg not complete");
Check(f.CurrentTownId==11 && s.Pending.Screen==ScreenId.TownSceneView,"public Lisbon common endpoint");
var arrival=w.WorldTick; uint arrivalCash=force.TreasuryGold;
Check(arrival==3743&&arrivalCash==28026,"comparison same state");
Console.WriteLine($"MERCHANT BASE: port {f.CurrentTownId}, tick {arrival}, available gold {arrivalCash}; crew {ship.SailorCount}; water {ship.Water}; food {ship.Food}.");
if(args.Contains("purchase-loop")||args.Contains("control-loop"))
{
 bool purchase=args.Contains("purchase-loop");
 void ClearReport()
 {
   if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==99){Check(s.AnswerYesNo(false).Accepted,"decline reading report");Dialogs();}
 }
 void EnterShipyard()
 {
   Send(new EnterFacility(2));Dialogs();
   if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==947){Check(s.AnswerYesNo(false).Accepted,"decline optional repair");Dialogs();}
 }
 if(purchase)
 {
   EnterShipyard(); Send(new SelectShipyardMenu(0));Dialogs(); Send(new SelectShipyardBuyMenu(0));Dialogs();
   var buyRow=s.Screen.ShipSelect!.Rows.Single(x=>x.ShipTypeId==21);
   Send(new SelectShipSlot(buyRow.Index));Dialogs();
   Check(s.Pending.MsgId==257,"medium ship purchase quote");Yes();
   Send(new ConfirmShipName("里斯本商船"));Dialogs();Yes();ClearReport();
   if(s.Pending.Screen==ScreenId.ShipyardBuyMenu){Send(new SelectShipyardBuyMenu(2));Dialogs();}
   Check(s.Pending.Screen==ScreenId.ShipyardMenu && f.ShipInstanceIds[1]!=208,"medium ship joined");
   Console.WriteLine($"SHIP paid/settled {arrivalCash-force.TreasuryGold}, gold {force.TreasuryGold}, tick {w.WorldTick}");
   Send(new SelectShipyardMenu(3));Dialogs();Send(new SelectShipSlot(1));Dialogs();
   foreach(int room in new[]{11,22,24})
   {
     for(int i=0;i<5&&s.Screen.Remodel!.Rooms[room]!=10;i++)Send(new RemodelAction(room));
     Check(s.Screen.Remodel!.Rooms[room]==10,"cargo room committed on plan");
   }
   var plan=s.Screen.Remodel!;
   Check(plan.Rooms.Count(x=>x==10)==5 && plan.Rooms.Count(x=>x==9)==2,"five cargo two supply");
   Console.WriteLine($"REFIT quote cost={plan.Cost} days={plan.Days}");
   Send(new ConfirmRemodel());Dialogs();ClearReport();
   if(s.Pending.Kind==PendingKind.YesNo)Yes();
   if(s.Screen.ShipSelect!=null){Send(new SelectShipSlot(-1));Dialogs();}
   Send(new SelectShipyardMenu(5));Dialogs();
   Send(new EnterFacility(4));Dialogs();Send(new SelectTavernMenu(2));Dialogs();Yes();ClearReport();
   if(s.Pending.Kind==PendingKind.YesNo){Check(s.AnswerYesNo(false).Accepted,"one hiring round only");Dialogs();}
   Check(s.Pending.Kind==PendingKind.CrewAlloc&&s.Pending.CrewTarget>=19,"enough recruits for two ships");
   Send(new AdjustCrewAlloc(0,9));Send(new AdjustCrewAlloc(1,10));Send(new ConfirmCrewAlloc());Dialogs();
   if(s.Pending.Kind==PendingKind.YesNo)Yes();
   Send(new SelectTavernMenu(4));Dialogs();
   Console.WriteLine($"AFTER SHIP, REFIT, HIRE cash {force.TreasuryGold}, elapsed {w.WorldTick-arrival}; crews {ship.SailorCount}/{w.Ships[f.ShipInstanceIds[1]].SailorCount}");
 }
 int BuyOneKind(int cid)
 {
    OpenTrade();
    int bought=0;
    for(int i=0;i<f.ShipInstanceIds.Length && f.ShipInstanceIds[i]!=208;i++)
    {
       var h=w.Ships[f.ShipInstanceIds[i]];
       int cap=h.RoomTypes.Count(x=>x==10);
       Send(new SelectShip(i));Dialogs();
       for(int j=0;j<cap;j++)
       {
         var offer=s.Screen.Trading!.Offers.FirstOrDefault(x=>x.CommodityId==cid&&x.Remaining>0&&!x.DoublePrice);
         if(offer==null) break;
         Send(new BuySpecialty(offer.OfferRow));Dialogs();
         bought++;
       }
    }
    var old=force.TreasuryGold;
    if(bought>0){Send(new ConfirmTrade());Dialogs();Yes();ClearReport();}
    else {Send(new CancelTrade());Dialogs();}
    Send(new SelectTradeMenu(3));Dialogs();
    Console.WriteLine($"Trade buy {cid} x{bought}, outflow {old-force.TreasuryGold}, at {w.WorldTick}");
    return bought;
 }
 void SellKind(int cid)
 {
    OpenTrade();
    int sold=0;
    for(int i=0;i<f.ShipInstanceIds.Length&&f.ShipInstanceIds[i]!=208;i++)
      for(int j=w.Ships[f.ShipInstanceIds[i]].CargoSlots.Length-1;j>=0;j--)
       if(w.Ships[f.ShipInstanceIds[i]].CargoSlots[j].CommodityId==cid){Send(new MoveCargoToSell(i,j));Dialogs();sold++;}
    Check(sold>0,"stock to sell");
    var old=force.TreasuryGold;
    Send(new ConfirmTrade());Dialogs();Yes();ClearReport();
    Send(new SelectTradeMenu(3));Dialogs();
    Console.WriteLine($"Trade sell {cid} x{sold}, inflow {force.TreasuryGold-old}, at {w.WorldTick}");
 }
 void OpenTrade()
 {
   Send(new EnterFacility(1));Dialogs();
   if(s.Pending.Screen==ScreenId.EventChoiceMenu){
     var done=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Text.Trim()=="原來如此。");
     Check(done!=null,"market tutorial");
     Send(new ChooseMenuItem(done!.Index));Dialogs();
     if(s.Pending.Screen==ScreenId.TownSceneView){Send(new EnterFacility(1));Dialogs();}
   }
   Send(new SelectTradeMenu(0));Dialogs();Check(s.Pending.Screen==ScreenId.TradingView,"trade screen");
 }
 Check(BuyOneKind(82)==(purchase?7:2),"normal almond purchase quantity");
 Check(Hop(12,"休達",new[]{(18952,5800),(18952,5912),(19248,6016),(19336,6016),(19384,6040)}),"round trip reached Ceuta");
 SellKind(82);
 Console.WriteLine($"COMMON CEUTA {purchase}: tick {w.WorldTick}, cash {force.TreasuryGold}");
 Check(BuyOneKind(101)==(purchase?5:2),"normal fur purchase quantity");
 Check(Hop(11,"里斯本",new[]{(19336,6016),(19248,6016),(18952,5912),(18952,5800),(19016,5752)}),"round trip returned to Lisbon");
 SellKind(101);
 Check(f.CurrentTownId==11&&w.WorldTick==(purchase?4610u:4461u)&&force.TreasuryGold==(purchase?24333u:30988u),"actual common settlement");
 Console.WriteLine($"COMMON LISBON {purchase}: tick {w.WorldTick}, cash {force.TreasuryGold}; delta from common start {(long)force.TreasuryGold-arrivalCash}");
 return;
}
Send(new EnterFacility(2));Dialogs();
 if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==947){Console.WriteLine($"Public repair optional: {s.Pending.Text}"); Check(s.AnswerYesNo(false).Accepted,"decline optional repairs");Dialogs();}
Check(s.Pending.Screen==ScreenId.ShipyardMenu,"Lisbon shipyard");
Send(new SelectShipyardMenu(0));Dialogs();
Send(new SelectShipyardBuyMenu(0));Dialogs();
var row=s.Screen.ShipSelect?.Rows.SingleOrDefault(r=>r.ShipTypeId==21);
Check(row!=null,"Medium #21 on public standard ship list");
Console.WriteLine($"Public #21 {row!.Name}: {row.PriceText}, enabled={row.Enabled}");
Send(new SelectShipSlot(row.Index));Dialogs();
Console.WriteLine($"Selected #21 pending {s.Pending.Kind}/{s.Pending.Screen}/{s.Pending.MsgId}: {s.Pending.Text}");
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==257)
{
 Check(s.AnswerYesNo(false).Accepted,"decline inspected public quote");Dialogs();
}
if(s.Pending.Screen==ScreenId.ShipSelectView){Send(new SelectShipSlot(-1));Dialogs();}
if(s.Pending.Screen==ScreenId.ShipyardBuyMenu){Send(new SelectShipyardBuyMenu(2));Dialogs();}
if(s.Pending.Screen==ScreenId.ShipyardMenu){Send(new SelectShipyardMenu(5));Dialogs();}
Check(s.Pending.Screen==ScreenId.TownSceneView,"exit quote inspection");
Send(new EnterFacility(1));Dialogs();
if(s.Pending.Screen==ScreenId.EventChoiceMenu){
 var done=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Text.Trim()=="原來如此。");
 Check(done!=null,"recognized optional market-share tutorial");
 Send(new ChooseMenuItem(done!.Index));Dialogs();
 if(s.Pending.Screen==ScreenId.TownSceneView){Send(new EnterFacility(1));Dialogs();}
}
Send(new SelectTradeMenu(0));Dialogs();
Check(s.Pending.Screen==ScreenId.TradingView,"opened Lisbon public trade");
foreach(var offer in s.Screen.Trading!.Offers.Where(o=>!o.DoublePrice))
    Console.WriteLine($"Public normal-price offer: {offer.Name} grade {offer.Grade} quote {offer.Price} remaining {offer.Remaining}");
Check(w.WorldTick==arrival&&force.TreasuryGold==arrivalCash,"no purchase, trade or elapsed time from probe");
bool Hop(int id,string name,(int X,int Y)[] via){
 if(s.Pending.Screen!=ScreenId.OceanSceneView){
 Send(new EnterFacility(3));Dialogs(true);
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
 Console.WriteLine($"Dep {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");
 Send(new SelectPierMenu(0));Dialogs();Send(new SelectDepartMenu(0));Dialogs(); }
 int stage=0;
 int Signed(int n)=>((n+128)&255)-128;
 for(int i=0;i<2500;i++){
  var v=s.Screen.Ocean;
  if(v==null||v.Water==0||v.Food==0||v.Fatigue>=100)break;
  var p=via[stage];
  if(stage<via.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)p=via[++stage];
  int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
  bool slow=Math.Abs(Signed(heading-v.Heading))>=12;
  if(v.HalfSail!=slow)Send(new ToggleHalfSail(slow));
  int sail=Signed(v.SailAngle), target=slow?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
  if(sail!=target)Send(new TurnSail(sail>target?-4:4));
  Send(new SailStep(1,Heading:heading));Dialogs(true);
  if(s.Pending.Kind==PendingKind.YesNo){
   if(s.Pending.Text?.Contains(name)==true){Yes();
     if(f.CurrentTownId!=id)throw new Exception("Not docked");
     Console.WriteLine($"Dock {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");return true;}
   if(s.Pending.MsgId is 99 or >=70 and <=76 || s.Pending.Text?.Contains("支援嗎")==true){Check(s.AnswerYesNo(false).Accepted,"Decline");Dialogs(true);continue;}
   break;
  }
 }
 Console.WriteLine($"STOP going {name}, phase {stage}, {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}; {s.Pending.Screen} {s.Pending.Text}, {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}");
 return false;
}
