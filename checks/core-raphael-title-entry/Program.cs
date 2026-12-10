using Uw4.Core.Time;
using Uw4.Algo.Calculators;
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
bool viaCrete=args.Contains("istanbul-via-crete");
bool istanbul=viaCrete||args.Contains("istanbul-guild-gate");
if(!args.Contains("athens")&&!istanbul)return;
if(!Hop(12,"休達",new[]{(18952,5800),(18952,5912),(19248,6016),(19336,6016),(19384,6040)}))return;
if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Dialogs(true);}
if(!Hop(27,"阿爾及爾",new[]{(20328,5896)}))return;
if(!Hop(28,"突尼斯",new[]{(20456,5800),(21160,5784),(21144,5880)}))return;
if(!Hop(17,"西拉庫薩",new[]{(21320,5848),(21656,5976),(21736,5880),(21704,5880)}))return;
if(!Hop(20,"克里特",new[]{(22360,6008),(22648,5976),(22808,6056)}))return;
if(!Hop(19,"雅典",new[]{(22648,5976),(22600,5800)}))return;
Console.WriteLine($"E50 game {s.PlayedEvents.Contains(50)}; #9 {w.Persons[9].ForceId}, #11 {w.Persons[11].ForceId}, flag4 {w.EventFlags[0]&16}, UI {s.Pending.Screen}, events {string.Join(',',s.PlayedEvents)}, dialog {string.Join(" | ",s.DialogLog.TakeLast(5).Select(l=>l.Text))}");
Check(w.WorldTick==1600 && s.PlayedEvents.Contains(50) && w.Persons[9].ForceId==w.PlayerForceId && w.Persons[11].ForceId==w.PlayerForceId && (w.EventFlags[0]&16)!=0, "Athens verifies E50, crew and flag 4");
if(istanbul)
{
    Check(w.WorldTick==1600&&force.TreasuryGold==28140&&f.CurrentTownId==19&&
          s.PlayedEvents.Contains(50)&&(w.Items[23].Flags&4)==0,"authenticated Athens E50 starting evidence");
    const int ist=22;
    Console.WriteLine($"Athens before onward voyage: public share {s.Screen.TownInfo?.TopForces.FirstOrDefault(x=>x.IsPlayerForce)?.SharePercent??0}%; no cargo purchased.");
    if(viaCrete && !Hop(20,"克里特",new[]{(22808,6056)}))
    {
        Console.WriteLine("STOP before the one intermediate resupply; do not infer an Istanbul condition.");
        return;
    }
    if(viaCrete)Check(w.WorldTick==1695&&f.CurrentTownId==20&&(f.NavigationFlags&8)==0&&ship.Water==49&&ship.Food==48&&
      ship.SailorCount==9&&f.Fatigue==0&&force.TreasuryGold==28126,"exact landing at legal Crete refill port");
    var leg=viaCrete?new[]{(22824,5544),(23192,5464)}:new[]{(22648,5976),(22824,5896),(22824,5544),(23192,5464)};
    if(!Hop(ist,"伊斯坦堡",leg))
    {
        if(viaCrete)
        {
            var coast=s.Screen.Ocean;
            Check(w.WorldTick==4176&&f.CurrentTownId==20&&(f.NavigationFlags&8)!=0&&coast?.FleetX==22942&&coast.FleetY==5519&&
               ship.Water==0&&ship.Food==0&&ship.SailorCount==9&&f.Fatigue==60&&force.TreasuryGold==28122&&
               !s.PlayedEvents.Contains(309)&&!s.PlayedEvents.Contains(119)&&(w.Items[182].Flags&4)==0,
               "expected same adjacent Crete split safety stop, no Istanbul event");
            Console.WriteLine("PASS Crete-first mode: true Crete t1695, refill 4 gold, ship water/food zero at t4176, no Istanbul dock, E309, E119 or #182.");
            return;
        }
        var o=s.Screen.Ocean;
        Check(w.WorldTick==3984&&f.CurrentTownId==19&&(f.NavigationFlags&8)!=0&&o?.FleetX==22943&&o.FleetY==5518&&
            ship.Water==5&&ship.Food==0&&ship.SailorCount==9&&f.Fatigue==55&&force.TreasuryGold==28126&&
            !s.PlayedEvents.Contains(309)&&!s.PlayedEvents.Contains(119)&&(w.Items[182].Flags&4)==0,
            "expected same-food safety stop with no Istanbul event");
        Console.WriteLine("PASS actual Athens-to-Istanbul safety stop: t3984, after 2384 ticks, 14 gold supplies, 9 crew, water/food 5/0, fatigue 55. No Istanbul dock, E309, E119 or #182.");
        return;
    }
    Check(f.CurrentTownId==ist&&s.Pending.Screen==ScreenId.TownSceneView,"actually at Istanbul town");
    uint arrived=w.WorldTick, cash=force.TreasuryGold;
    var town=s.Screen.TownInfo;
    Console.WriteLine($"Istanbul public share {town?.TopForces.FirstOrDefault(x=>x.IsPlayerForce)?.SharePercent??0}%; guild {town?.FacilityOpen[5]}, gate {town?.FacilityOpen[11]}.");
    Send(new OpenRouteMap());Dialogs();
    if(s.Screen.RouteMap?.AreaId!=1){Send(new SwitchRouteMapArea(1));Dialogs();}
    if(s.Screen.RouteMap?.Frame?.ForceBarIds.Contains((int)w.PlayerForceId)==true)
    {
       Send(new SelectRouteMapForce(w.PlayerForceId));Dialogs();
       Console.WriteLine($"Istanbul public regional influence {s.Screen.RouteMap?.Frame?.ForceInfo?.AreaInfluence}");
       Send(new CloseRouteMapForceInfo());Dialogs();
    }
    else Console.WriteLine("Istanbul compare influence: no own bar on first page, unknown.");
    Send(new CloseRouteMap());Dialogs();
    var entered=s.Submit(new EnterFacility(5));Dialogs();
    Console.WriteLine($"Istanbul guild entry {entered.Accepted}, E309={s.PlayedEvents.Contains(309)}, E311={s.PlayedEvents.Contains(311)}, flag20={(w.EventFlags[0]&1u<<20)!=0}; new screen {s.Pending.Screen}.");
    if(s.Pending.Screen==ScreenId.GuildMenu){Send(new SelectGuildMenu(5));Dialogs();}
    Check(s.Pending.Screen==ScreenId.TownSceneView,"back to the street to inspect exposed gate");
    var gate=s.Submit(new EnterFacility(11));Dialogs();
    Console.WriteLine($"Istanbul gate accepted {gate.Accepted}, reason {gate.Reason}, displayed {s.Screen.TownInfo?.FacilityOpen[11]}; E119 {s.PlayedEvents.Contains(119)}, #182 held {(w.Items[182].Flags&4)!=0}.");
    Check(w.WorldTick==arrived&&force.TreasuryGold==cash,"entry checks must not silently spend or wait");
    if(!gate.Accepted&&!s.PlayedEvents.Contains(309)&&!s.PlayedEvents.Contains(119))
       Console.WriteLine($"PASS true Athens→Istanbul, door remains closed at tick {arrived}, cash {cash}; no #182. Sailing advance {arrived-1600}, net treasury change {(long)cash-28140}.");
    return;
}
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
if(args.Contains("flagship-extra-supply-quote"))
{
 // Read a staged remodel quote. ConfirmRemodel is intentionally never sent (zero-cost plans may commit directly).
 const int slot=9;
 var oldRooms=ship.RoomTypes.ToArray();
 var oldSail=ship.SailConfig.ToArray();
 var oldPeople=w.FlagshipCabinPersonIds.ToArray();
 var oldFleet=f.ShipInstanceIds.ToArray();
 var oldStores=(ship.Water,ship.Food);
 var oldCrew=ship.SailorCount;
 var oldCannon=ship.CannonId;
 var oldEquipment=ship.EquipmentFlags;
 var oldDurability=ship.Durability;
 Check(oldRooms[slot]==10&&oldRooms.Count(x=>x==9)==1&&oldRooms.Count(x=>x==10)==2&&
   oldPeople[slot]==236&&ship.CargoSlots.All(c=>c.CommodityId==106)&&oldCrew==9&&oldStores==(45,43),
   "Real Lisbon single flagship with one supply room and an unoccupied empty cargo room to repurpose");
 Send(new EnterFacility(2)); Dialogs();
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947){Check(s.AnswerYesNo(false).Accepted,"Decline optional repairs");Dialogs();}
 Check(s.Pending.Screen==ScreenId.ShipyardMenu,"Shipyard entry");
 Send(new SelectShipyardMenu(3));Dialogs();
 var flagship=s.Screen.ShipSelect!.Rows.Single(row=>row.Index==0&&row.ShipTypeId==ship.ShipTypeId);
 Send(new SelectShipSlot(flagship.Index));Dialogs();
 var view=s.Screen.Remodel!;
 Check(view.ShipId==f.ShipInstanceIds[0]&&view.Rooms.SequenceEqual(oldRooms.Select(r=>(int)r)),"Public original flagship deck");
 for(int attempt=0;attempt<4&&s.Screen.Remodel!.Rooms[slot]!=9;attempt++)Send(new RemodelAction(slot));
 view=s.Screen.Remodel!;
 Check(view.Rooms[slot]==9&&view.Rooms.Count(r=>r==9)==2&&view.Rooms.Count(r=>r==10)==1&&
   view.Rooms.Select((r,i)=>(r,i)).Where(x=>x.r!=oldRooms[x.i]).Select(x=>x.i).SequenceEqual(new[]{slot})&&
   view.Sail.SequenceEqual(view.OriginalSail)&&view.Hull==view.OriginalHull&&view.CannonId==view.OriginalCannonId&&
   view.Cost==0&&view.Days==2&&view.Gold==arrivalCash,
   "Public staged quote changes only one empty cargo room, not personnel rooms, existing supply, sails, hull or cannon");
 Console.WriteLine($"FLAGSHIP QUOTE {view.Name} type {view.ShipTypeId} slot {slot} cargo 10→stores 9; supply 1→2; cargo 2→1; quote {view.Cost} gold / {view.Days} days; cash {view.Gold}; nonempty deck posts (index:person) {string.Join(',',oldPeople.Select((person,index)=>(person,index)).Where(x=>x.person!=236).Select(x=>$"{x.index}:{x.person}"))}.");
 Send(new CancelRemodel());Dialogs();
 Check(s.Screen.Remodel is null&&s.Screen.ShipSelect is not null,"Cancellation returns to ship selection");
 Send(new SelectShipSlot(-1));Dialogs();Send(new SelectShipyardMenu(5));Dialogs();
 Check(s.Pending.Screen==ScreenId.TownSceneView&&f.CurrentTownId==11&&f.ShipInstanceIds.SequenceEqual(oldFleet)&&
  w.WorldTick==arrival&&force.TreasuryGold==arrivalCash&&ship.RoomTypes.SequenceEqual(oldRooms)&&
  w.FlagshipCabinPersonIds.SequenceEqual(oldPeople)&&ship.SailConfig.SequenceEqual(oldSail)&&
  oldStores==(ship.Water,ship.Food)&&oldCrew==ship.SailorCount&&oldCannon==ship.CannonId&&
  oldEquipment==ship.EquipmentFlags&&oldDurability==ship.Durability&&ship.CargoSlots.All(c=>c.CommodityId==106),
  "Cancelled quote leaves real street, clock, cash, flagship, hull, crew, deck posts, cargo and supplies unchanged");
 Console.WriteLine($"PASS staged-only cancellation t{w.WorldTick}, cash {force.TreasuryGold}, actual supply rooms {ship.RoomTypes.Count(r=>r==9)}, W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}. No departure or remodel.");
 return;
}
if(args.Contains("africa-saint-george-safety")||args.Contains("africa-public-progress")||(args.Contains("africa-public-route50")||(args.Contains("africa-public-route50-dock")||(args.Contains("africa-public-route107")||args.Contains("africa-public-cape-outlet")))))
{
// The public sail stops on the first unsafe leg. This check asserts a boundary, not a port or material award.
Check(Hop(30,"馬德拉",new[]{(18888,5768),(18152,6376)})&&w.WorldTick==4022&&force.TreasuryGold==28012,"Real Madeira stop");
Check(Measure(31,"拉斯帕馬斯",(18152,6824),out var successfulGuard)&&w.WorldTick==4138&&force.TreasuryGold==28004&&
 ship.SailorCount==9&&ship.Water==47&&ship.Food==47&&f.Fatigue==8,"Real Las Palmas last safe dock");
if((args.Contains("africa-public-route50")||(args.Contains("africa-public-route50-dock")||(args.Contains("africa-public-route107")||args.Contains("africa-public-cape-outlet")))))
{
 MeasureVisibleRoute50();
 if(args.Contains("africa-public-route107")&&f.CurrentTownId==32&&s.Pending.Screen==ScreenId.TownSceneView)
   MeasurePublicAfricaRelay();
 if(args.Contains("africa-public-cape-outlet")&&f.CurrentTownId==32&&s.Pending.Screen==ScreenId.TownSceneView)
   MeasureCapeOutlet();
 return;
}
Check(!Measure(32,"綠角",(18056,8376),out var failedGuard)&&w.WorldTick==6528&&force.TreasuryGold==27998&&
 ship.SailorCount==9&&ship.Water==4&&ship.Food==0&&f.Fatigue==69&&s.Pending.Screen==ScreenId.OceanSceneView&&
 !s.EventScans.Any(k=>k.Kind==4&&(k.W1==32||k.W1==29))&&(w.Items[165].Flags&4)==0&&(w.Items[176].Flags&4)==0&&
 (w.Items[182].Flags&4)==0&&(w.RuinStates[10]&1)==0&&!s.PlayedEvents.Contains(119)&&!s.PlayedEvents.Contains(125),
 "First safety stop at food zero: no Cape Verde or Saint George port scan, map, ruin, or material");
if(args.Contains("africa-public-progress"))
{
 Check(successfulGuard is null&&failedGuard==4234&&w.WorldTick-failedGuard.Value==2294,
   "Public-only progress guard recognizes the poor leg 2294 ticks before food zero without flagging the successful leg");
 Console.WriteLine($"PROGRESS RESULT successFlag={successfulGuard?.ToString()??"none"} failureFlag={failedGuard?.ToString()??"none"} actualLossTick={w.WorldTick}.");
}
Console.WriteLine("PASS exact public safety boundary; no Saint George guild quote, no E125, and no #176 or #182.");

 return;
}
bool aprilOil=args.Contains("april-ceuta-oil");
bool aprilEmpty=args.Contains("april-ceuta-empty");
bool aprilAlternative=aprilOil||aprilEmpty||args.Contains("april-alternative");
bool mayControl=args.Contains("may-control");
bool reinvestMay=args.Contains("may-reinvest");
bool maySecondLoop=reinvestMay||args.Contains("may-second-loop");
bool restockTest=maySecondLoop||aprilAlternative||args.Contains("restock-check");
if(mayControl||restockTest||args.Contains("purchase-loop")||args.Contains("control-loop"))
{
 bool purchase=restockTest||args.Contains("purchase-loop");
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
    if(restockTest&&cid==82&&Calendar.At(w.WorldTick).Month==3)
   {
     var market=s.Screen.Trading!;
     var qt=market.Offers.Single(x=>x.CommodityId==82&&!x.DoublePrice);
     var t=Calendar.At(w.WorldTick);
     Console.WriteLine($"March true pre-purchase {t.Month}/{t.Day} t{w.WorldTick}, almond quote {qt.Price}/{qt.Remaining}");
   }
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
    if(bought>0){
      var q=s.Screen.Trading!;
      if((mayControl||maySecondLoop)&&Calendar.At(w.WorldTick).Month==5)
      {
         var offers=q.Offers.Where(x=>x.CommodityId==cid);
         Console.WriteLine($"May buy staged #{cid} x{bought}, quote cost {q.TotalExpense}; remaining {string.Join(',',offers.Select(x=>$"{x.Price}/{x.Remaining}"))}, before t{w.WorldTick}.");
      }
      ManualTradeSettlement.Result? beforeDay=null;
      if(restockTest&&cid==82&&Calendar.At(w.WorldTick).Month==3)
      {
        int slotId=Array.FindIndex(w.TownStatics[11].SpecialtySlots,x=>x.CommodityId==82);
        var sl=w.Towns[11].SpecialtySlots[slotId];
        int share=w.Towns[11].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>(int)x.SharePercent);
        int full=w.TownStatics[11].SpecialtySlots[slotId].BaseSupply*(w.Towns[11].EconomyDev/50+100)/100;
        var holds=new List<ManualTradeSettlement.Hold>();
        for(byte i=0;i<f.ShipInstanceIds.Length&&f.ShipInstanceIds[i]!=208;i++)
        {
          var boat=w.Ships[f.ShipInstanceIds[i]];
          for(byte j=0;j<boat.CargoSlots.Length;j++)
          {
            var c=boat.CargoSlots[j];
            if(c.CommodityId==cid) holds.Add(new(i,j,c.CommodityId,c.Grade,c.BuyPrice));
          }
        }
        // Market cart stages cargo independently; the cash/slot assertion uses actual public quote.
        beforeDay=ManualTradeSettlement.Evaluate(new(old,q.TotalExpense,q.TotalIncome,true,[],holds,
          [new((byte)slotId,sl.Stock,sl.MonthlyBought,full,share,0,bought,false)]));
        Check(beforeDay.Status==ManualTradeSettlement.Status.Settled&&beforeDay.Treasury==9926&&
              beforeDay.Specialties[0].Stock==30&&beforeDay.Specialties[0].MonthlyBought==7&&beforeDay.RequiresCoreRequote,
              "Pre-advance ManualTradeSettlement matches known staged cash and quota decrement");
      }
      Send(new ConfirmTrade());Dialogs();Yes();ClearReport();
      if(beforeDay is not null)
      {
        var sl=w.Towns[11].SpecialtySlots[beforeDay.Specialties[0].Slot];
        Check(force.TreasuryGold==beforeDay.Treasury&&sl.Stock==beforeDay.Specialties[0].Stock&&
              sl.MonthlyBought==beforeDay.Specialties[0].MonthlyBought,"Core same-month actual matches projection");
      }
    }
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
    if((mayControl||maySecondLoop)&&Calendar.At(w.WorldTick).Month==5)
       Console.WriteLine($"May sell staged #{cid} x{sold}, public quote revenue {s.Screen.Trading!.TotalIncome}, before t{w.WorldTick}.");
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
 int almondSlot=Array.FindIndex(w.TownStatics[11].SpecialtySlots,x=>x.CommodityId==82);
 void LogQuote(string phase)
 {
   var d=Calendar.At(w.WorldTick);
   var slot=w.Towns[11].SpecialtySlots[almondSlot];
   OpenTrade();
   var visible=s.Screen.Trading!.Offers.Where(x=>x.CommodityId==82).ToArray();
   int regular=visible.Where(x=>!x.DoublePrice).Sum(x=>x.Remaining);
   Check(d.Month==4 ? regular==0&&slot.Stock==30&&slot.MonthlyBought==7 : d.Month==5&&regular==7&&slot.Stock==37&&slot.MonthlyBought==0,
         "Same Lisbon public future quote, fixed non-restock vs restock boundary");
   Console.WriteLine($"{phase} {d.Month}/{d.Day} tick {w.WorldTick} cash {force.TreasuryGold}; almond normal {regular}, offers {string.Join(",",visible.Select(x=>$"{x.Price}/{x.Remaining}/double={x.DoublePrice}"))}; stock {slot.Stock}, bought {slot.MonthlyBought}.");
   Send(new CancelTrade());Dialogs();
   Send(new SelectTradeMenu(3));Dialogs();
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
 if(mayControl)
 {
   Check(!purchase&&w.WorldTick==4461&&force.TreasuryGold==30988&&f.CurrentTownId==11&&
         f.ShipInstanceIds.Count(x=>x!=208)==1&&ship.CargoSlots.All(x=>x.CommodityId==106),"Same observed one-ship April endpoint");
   uint a=w.WorldTick, aGold=force.TreasuryGold;
   Send(new EnterFacility(8));Dialogs();
   foreach(int nights in new[]{2,0})
   {
     Send(new SelectInnMenu(1));Dialogs();Send(new SelectInnDaysMenu(nights));Dialogs();
     for(int j=0;j<12&&s.Pending.Kind==PendingKind.YesNo;j++)
     {
       Check(s.AnswerYesNo(s.Pending.MsgId!=99).Accepted,"Real inn payment / decline report");Dialogs();
     }
     Check(s.Pending.Screen==ScreenId.InnMenu,"Back at public inn after waiting");
   }
   Check(w.WorldTick==6045 && force.TreasuryGold==30955,"33-day lawful nearest alignment; five ticks before comparable 6050");
   Send(new SelectInnMenu(2));Dialogs();
   var date=Calendar.At(w.WorldTick);
   uint start=w.WorldTick,startGold=force.TreasuryGold,minCash=startGold;
   int minW=int.MaxValue,minF=int.MaxValue,maxFatigue=0;
   void ObserveAtSea(){minCash=Math.Min(minCash,force.TreasuryGold);minW=Math.Min(minW,ship.Water);minF=Math.Min(minF,ship.Food);maxFatigue=Math.Max(maxFatigue,f.Fatigue);}
   Console.WriteLine($"CONTROL MAY from {a}/{aGold}: PUBLIC wait {start-a} ticks/{aGold-startGold} gold; start {date.Month}/{date.Day}+{date.HourTick} t{start}, cash {startGold}, one ship, crew {ship.SailorCount}; five ticks before t6050.");
   OpenTrade();
   var quote=s.Screen.Trading!.Offers.Single(x=>x.CommodityId==82&&!x.DoublePrice);
   Console.WriteLine($"Control same Lisbon quote almond {quote.Price}/{quote.Remaining}, buy max two reachable holds");
   Send(new CancelTrade());Dialogs();Send(new SelectTradeMenu(3));Dialogs();
   int almonds=BuyOneKind(82);
   Check(almonds==2,"Two real almonds fit; no second ship");
   uint afterBuy1=force.TreasuryGold; minCash=Math.Min(minCash,afterBuy1);
   if(!Hop(12,"休達",new[]{(18952,5800),(18952,5912),(19248,6016),(19336,6016),(19384,6040)},ObserveAtSea))
   {Console.WriteLine("CONTROL STOP before Ceuta; no sale or completed first leg.");return;}
   uint ceuta=w.WorldTick,beforeSell1=force.TreasuryGold;
   SellKind(82);
   uint afterSell1=force.TreasuryGold;
   int furs=BuyOneKind(101);
   uint afterBuy2=force.TreasuryGold; minCash=Math.Min(minCash,afterBuy2);
   if(!Hop(11,"里斯本",new[]{(19336,6016),(19248,6016),(18952,5912),(18952,5800),(19016,5752)},ObserveAtSea))
   {Console.WriteLine("CONTROL STOP before same Lisbon endpoint; no fur sale.");return;}
   uint lisbon=w.WorldTick,beforeSell2=force.TreasuryGold;
   if(furs>0)SellKind(101);
   uint goods=startGold-afterBuy1+afterSell1-afterBuy2, proceeds=afterSell1-beforeSell1+force.TreasuryGold-beforeSell2;
   uint waterBill=afterBuy1-beforeSell1+afterBuy2-beforeSell2;
   Check(f.CurrentTownId==11&&(f.NavigationFlags&8)==0&&ceuta==6250&&lisbon==6699&&w.WorldTick==6747&&
         goods==3002&&proceeds==5968&&waterBill==18&&furs==2&&minCash==29327&&force.TreasuryGold==33903&&
         minW==43&&minF==45&&ship.Water==43&&ship.Food==45&&maxFatigue==1&&ship.SailorCount==9&&
         ship.CargoSlots.All(x=>x.CommodityId==106)&&(long)proceeds-goods-waterBill==(long)force.TreasuryGold-startGold,
         "True same port return and cash reconciled");
   Console.WriteLine($"PASS CONTROL MAY: Lisbon {start}->{ceuta} Ceuta->{lisbon} Lisbon dock->{w.WorldTick} settled; almonds {almonds}, furs {furs}, goods {goods}, proceeds {proceeds}, pier {waterBill}, cash {startGold}->{force.TreasuryGold}, floor {minCash}; minimum W/F {minW}/{minF}, final {ship.Water}/{ship.Food}/{ship.SailorCount}, max fatigue {maxFatigue}.");
 }
 if(restockTest)
 {
   Check(w.WorldTick==4610&&force.TreasuryGold==24333,"Original complete first trip did not change");
   var second=w.Ships[f.ShipInstanceIds[1]];
   Console.WriteLine($"TRUE RETURN before re-quote: Lisbon dock t4562 / settle t4610; fleet water/food {ship.Water+second.Water}/{ship.Food+second.Food}; flagship {ship.Water}/{ship.Food}, merchant {second.Water}/{second.Food}, crew {ship.SailorCount}/{second.SailorCount}, fatigue {f.Fatigue}.");
   LogQuote("April after real first round");
   if(aprilAlternative)
   {
     const int ceuta=12;
     uint cash=force.TreasuryGold, date=w.WorldTick;
     var hls=f.ShipInstanceIds.Where(id=>id!=208).Select(id=>w.Ships[id]).ToArray();
     Check(hls.All(h=>h.CargoSlots.All(x=>x.CommodityId==106)),"Actual empty fleet");
     OpenTrade();
     var market=s.Screen.Trading!;
     Console.WriteLine($"REAL OPEN MARKET: {string.Join(" | ",market.Offers.Select(x=>$"{x.CommodityId} {x.Name} {x.Price} ×{x.Remaining} double={x.DoublePrice}"))}");
     var oil=market.Offers.Single(x=>x.CommodityId==14&&x.Remaining>0&&!x.DoublePrice);
     // One possible cargo only, because it is a specialty here and not in Ceuta;
     // that establishes neither the current sale quote nor a profit.
     Check(!w.TownStatics[ceuta].SpecialtySlots.Any(x=>x.CommodityId==14),"Oil is not a Ceuta local specialty");
     Send(new SelectShip(0));Dialogs();
     Send(new BuySpecialty(oil.OfferRow));Dialogs();
     var staged=s.Screen.Trading!;
     Check(staged.TotalExpense==oil.Price&&staged.GoldAfterSettlement==cash-oil.Price&&
           staged.CargoSlots.Count(x=>x.CommodityId==14&&x.IsNewPurchase)==1&&force.TreasuryGold==cash&&w.WorldTick==date,
       "Oil candidate is a legal staged trade (not settled)");
     Console.WriteLine($"Candidate #14 {oil.Name}, normal {oil.Remaining}, unit {oil.Price}, one-unit quote cash {staged.GoldAfterSettlement}; destination sale unknown.");
     if(aprilOil)
     {
       Send(new ConfirmTrade());Dialogs();Yes();ClearReport();
       Check(w.WorldTick==date+48&&force.TreasuryGold==cash-oil.Price&&
             hls.Sum(h=>h.CargoSlots.Count(x=>x.CommodityId==14))==1,"Real one-unit oil purchase");
     }
     else {Send(new CancelTrade());Dialogs();}
     Send(new SelectTradeMenu(3));Dialogs();
     if(!aprilOil)
       Check(s.Pending.Screen==ScreenId.TownSceneView&&force.TreasuryGold==cash&&w.WorldTick==date&&
             hls.All(h=>h.CargoSlots.All(x=>x.CommodityId==106)), "Discard staged option leaves empty baseline unchanged");
     if(aprilOil||aprilEmpty)
     {
       uint t0=w.WorldTick, departCash=force.TreasuryGold;
       bool arrived=Hop(ceuta,"休達",new[]{(18952,5800),(18952,5912),(19248,6016),(19336,6016),(19384,6040)});
       Console.WriteLine($"APRIL ARRIVAL oil={aprilOil}, reached {arrived}, depart {t0}, world {w.WorldTick}, cash {force.TreasuryGold}, departure resupply net {(long)departCash-force.TreasuryGold}; water/food [{string.Join(",",hls.Select(h=>$"{h.Water}/{h.Food}"))}], crew [{string.Join(",",hls.Select(h=>h.SailorCount))}], fatigue {f.Fatigue}.");
       if(!arrived)
       {
         Check(f.CurrentTownId!=ceuta|| (f.NavigationFlags&8)!=0,"No claimed Ceuta landing");
         Check(!aprilOil||hls.Sum(h=>h.CargoSlots.Count(x=>x.CommodityId==14))==1,"Oil retained, no sale");
         Console.WriteLine($"SAFE STOP trade={aprilOil}, no sale or arrival, no later option simulated.");
         return;
       }
       Check(f.CurrentTownId==ceuta && (f.NavigationFlags&8)==0 && hls.Sum(h=>h.Water)>0 && hls.Sum(h=>h.Food)>0, "Actual safe Ceuta");
       Check(w.WorldTick==(aprilOil?4811u:4767u)&&force.TreasuryGold==(aprilOil?23881u:24303u)&&
             hls.Sum(h=>h.Water)==(aprilOil?145:144)&&hls.Sum(h=>h.Food)==144&&
             hls.Select(h=>(int)h.SailorCount).SequenceEqual(new[]{9,10}), "Recorded April common arrival");
       if(aprilOil)
       {
         uint placeCash=force.TreasuryGold, placeTick=w.WorldTick;
         SellKind(14);
         Check(placeTick==4811&&w.WorldTick==4859&&force.TreasuryGold==24570&&force.TreasuryGold-placeCash==689&&
               hls.All(h=>h.CargoSlots.All(x=>x.CommodityId==106)),"Actual oil disposition and cash");
         Console.WriteLine($"APRIL SALE actual {force.TreasuryGold-placeCash}, net commodity {(long)force.TreasuryGold-placeCash-oil.Price}, settled {w.WorldTick}, gold {force.TreasuryGold}");
       }
       Console.WriteLine($"PASS APRIL endpoint oil={aprilOil} t{w.WorldTick} cash {force.TreasuryGold}, fleet supplies {hls.Sum(h=>h.Water)}/{hls.Sum(h=>h.Food)}, treasury change {(long)force.TreasuryGold-cash}, resource quote not treated as income");
       return;
     }
     Send(new EnterFacility(3));Dialogs();
     if(s.Pending.MsgId==54){Check(s.AnswerYesNo(false).Accepted,"Do not purchase supplies during menu probe");Dialogs();}
     if(s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"Do not change supply ratio");Dialogs();}
     Check(s.Pending.Screen==ScreenId.PierMenu&&w.WorldTick==date&&force.TreasuryGold==cash,"Public no-refill pier");
     Send(new SelectPierMenu(0));Dialogs();
     Check(s.Pending.Screen==ScreenId.DepartMenu&&w.WorldTick==date&&force.TreasuryGold==cash,"Empty manual departure option, not executed");
     Console.WriteLine($"PASS empty alternative at t{date}: public departure menu {string.Join(" | ",s.Pending.MenuOptions?.Select(x=>x.Text)??[])}, cash {cash}, true remaining water/food {hls.Sum(x=>x.Water)}/{hls.Sum(x=>x.Food)}, no sailing or order confirmation.");
     return;
   }

   if(reinvestMay)
   {
     var town=w.Towns[11]; uint costBefore=force.TreasuryGold,eventTick=w.WorldTick;
     int dev=town.EconomyDev, share=town.ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent);
     Send(new EnterFacility(1));Dialogs();Send(new SelectTradeMenu(1));Dialogs();
     Check(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step>0,"Public quote for commercial reinvestment");
     int pay=s.Pending.Step;
     Check(pay<=s.Pending.MaxAmount&&force.TreasuryGold>=pay+18000,"Approve a one-bag fixed test while retaining working reserves");
     Console.WriteLine($"MAY REINVEST quote {s.Pending.MinAmount}/{s.Pending.Step}/{s.Pending.MaxAmount}, chosen1 bag {pay}, starting dev {dev}, share {share}.");
     Send(new CommercialInvest(pay));Dialogs();ClearReport();
     Check(w.WorldTick==eventTick+48&&force.TreasuryGold==costBefore-pay&&town.EconomyDev==dev,"Share and cash settle before economy converts at month end");
     Console.WriteLine($"MAY REINVEST prepaid {pay}; t{eventTick}->{w.WorldTick}; dev {town.EconomyDev}; share {share}->{town.ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent)}; pool {town.EconomyInvestAccum}.");
     Send(new SelectTradeMenu(3));Dialogs();Send(new EnterFacility(8));Dialogs();
     foreach(int days in new[]{10,10,3,3,3})
     {
       Send(new SelectInnMenu(1));Dialogs();Send(new SelectInnDaysMenu(days==10?1:0));Dialogs();
       for(int j=0;j<12&&s.Pending.Kind==PendingKind.YesNo;j++){Check(s.AnswerYesNo(s.Pending.MsgId!=99).Accepted,"Inn payment / decline report");Dialogs();}
     }
     Check(w.WorldTick==6050&&town.EconomyDev>dev,"Exactly same May tick, with actual positive monthly development");
     Console.WriteLine($"MAY REINVEST settled t{w.WorldTick} dev {dev}->{town.EconomyDev}; share {town.ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent)}; cash {force.TreasuryGold}.");
   }
   else
   {
   Send(new EnterFacility(8));Dialogs();
   for(int i=0;Calendar.At(w.WorldTick).Month<5 && i<3;i++)
   {
     Send(new SelectInnMenu(1));Dialogs();Send(new SelectInnDaysMenu(1));Dialogs();
     for(int j=0;j<12&&s.Pending.Kind==PendingKind.YesNo;j++)
     {
       Check(s.AnswerYesNo(s.Pending.MsgId!=99).Accepted,"Inn payment / decline report");Dialogs();
     }
   }
   }
   Check(Calendar.At(w.WorldTick).Month==5 && s.Pending.Screen==ScreenId.InnMenu,"Public waiting reached May");
   Send(new SelectInnMenu(2));Dialogs();
   LogQuote(maySecondLoop?"May matched re-quote before second purchase":"May re-quote, no second purchase");
   if(maySecondLoop)
   {
      var hulls=f.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
      Check(w.WorldTick==6050&&(reinvestMay||force.TreasuryGold==24303)&&f.CurrentTownId==11&&(f.NavigationFlags&8)==0&&hulls.Length==2&&
            hulls.All(h=>h.CargoSlots.All(x=>x.CommodityId==106)),"same May public buy anchor, two empty ships");
      uint start=w.WorldTick,startCash=force.TreasuryGold,minCash=startCash;
      int minWater=int.MaxValue,minFood=int.MaxValue,maxFatigue=0;
      void ObserveSea()
      {
        minWater=Math.Min(minWater,hulls.Min(h=>(int)h.Water));
        minFood=Math.Min(minFood,hulls.Min(h=>(int)h.Food));
        minCash=Math.Min(minCash,force.TreasuryGold);
        maxFatigue=Math.Max(maxFatigue,f.Fatigue);
      }
      Console.WriteLine($"MAY LOOP START t{start}, cash {startCash}, waiting cost versus April {(long)24333-startCash}, crews {string.Join('/',hulls.Select(h=>h.SailorCount))}.");
      Check(BuyOneKind(82)==7,"May legally filled all seven normal almond holds");
      uint outAlmond=force.TreasuryGold; minCash=Math.Min(minCash,outAlmond);
      if(!Hop(12,"休達",new[]{(18952,5800),(18952,5912),(19248,6016),(19336,6016),(19384,6040)},ObserveSea))
      { Console.WriteLine("May loop stop before Ceuta; no revenue or common endpoint."); return; }
      uint dockCeuta=w.WorldTick, beforeSell=force.TreasuryGold;
      SellKind(82);
      uint afterSell=force.TreasuryGold;
      int furs=BuyOneKind(101);
      uint outFur=force.TreasuryGold; minCash=Math.Min(minCash,outFur);
      if(!Hop(11,"里斯本",new[]{(19336,6016),(19248,6016),(18952,5912),(18952,5800),(19016,5752)},ObserveSea))
      { Console.WriteLine("May loop stop before true Lisbon return; no return revenue or common endpoint."); return; }
      uint dockLisbon=w.WorldTick,beforeFurSale=force.TreasuryGold;
      if(furs>0) SellKind(101);
      uint gross=(afterSell-beforeSell)+(force.TreasuryGold-beforeFurSale);
      uint goods=(startCash-outAlmond)+(afterSell-outFur);
      uint waterBill=(outAlmond-beforeSell)+(outFur-beforeFurSale);
      Check(reinvestMay||Calendar.At(w.WorldTick).Month==5&&f.CurrentTownId==11&&(f.NavigationFlags&8)==0&&
         dockCeuta==6251&&dockLisbon==6719&&w.WorldTick==6767&&furs==5&&force.TreasuryGold==32032&&minCash==18673&&
         startCash-outAlmond==5600&&afterSell-beforeSell==10521&&afterSell-outFur==3675&&force.TreasuryGold-beforeFurSale==6525&&
         outAlmond-beforeSell==30&&outFur-beforeFurSale==12&&gross==17046&&goods==9275&&waterBill==42&&
         minWater==44&&minFood==43&&maxFatigue==7&&
         (long)gross-goods-waterBill==(long)force.TreasuryGold-startCash&&
         hulls.All(h=>h.CargoSlots.All(x=>x.CommodityId==106))&&hulls.Select(h=>(int)h.SailorCount).SequenceEqual(new[]{9,10})&&minWater>0&&minFood>0,
         "true May same-world closed cash/crew/supply reconciliation");
      Console.WriteLine($"MAY LOOP: Lisbon {start}→Ceuta {dockCeuta}→Lisbon dock {dockLisbon} settle {w.WorldTick}; 7 almond/{furs} fur; revenue {gross}, goods cost {goods}, pier cost {waterBill}, cash {startCash}->{force.TreasuryGold}, minimum {minCash}; min per-ship stores {minWater}/{minFood}, max fatigue {maxFatigue}, final {string.Join(';',hulls.Select(h=>$"{h.Water}/{h.Food}/{h.SailorCount}"))}.");
      OpenTrade();
      var finalAlmond=s.Screen.Trading!.Offers.Single(x=>x.CommodityId==82&&!x.DoublePrice);
      Console.WriteLine($"May same-Lisbon actual re-quote: almond price {finalAlmond.Price}, normal remaining {finalAlmond.Remaining}; no third purchase.");
      Send(new CancelTrade());Dialogs();Send(new SelectTradeMenu(3));Dialogs();
      Check(reinvestMay||finalAlmond.Price==808&&finalAlmond.Remaining==0&&w.Towns[11].SpecialtySlots[almondSlot].Stock==30&&
         w.Towns[11].SpecialtySlots[almondSlot].MonthlyBought==7&&w.WorldTick==6767&&force.TreasuryGold==32032,
         "second cycle exhausts the same-month almond quota again; quote inspection is read-only");
      Check(Calendar.At(w.WorldTick).Month==5&&f.CurrentTownId==11&&(f.NavigationFlags&8)==0&&
         hulls.All(h=>h.CargoSlots.All(x=>x.CommodityId==106))&&minWater>0&&minFood>0&&
         (long)gross-goods-waterBill==(long)force.TreasuryGold-startCash, "Both arms must reconcile declared cash, actual route and use no inventory");
      Console.WriteLine("PASS second commercial loop: actual market amounts, time, safety, cash floor and post-trade quota cross-checked from public run.");
   }
 }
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

void MeasureVisibleRoute50()
{
 bool extended=(args.Contains("africa-public-route50-dock")||args.Contains("africa-public-route107")||args.Contains("africa-public-cape-outlet"));
 uint t0=w.WorldTick,gold=force.TreasuryGold;
 Send(new OpenRouteMap());Dialogs();
 Send(new SwitchRouteMapArea(1));Dialogs();
 var chart=s.Screen.RouteMap!;
 var frame=chart.Frame!;
 var line=frame.Routes.SingleOrDefault(r=>r.RouteId==50);
 string Print(IEnumerable<(int X,int Y)> points)=>string.Join(';',points.Select(q=>$"{q.X}/{q.Y}"));
 Console.WriteLine($"ROUTE50 chart region{chart.AreaId} {chart.AreaName}, visible frame rows {frame.Routes.Count}, mastered={line?.Mastered}, points {Print(line?.Points??[])}; fog {string.Join(';',frame.Fog)}; t{w.WorldTick} gold{force.TreasuryGold}.");
 // Two turn points must both be inside the displayed screen and unobscured by fog; Cape Verde is outside this area's screen.
 bool Visible((int X,int Y) p)=>p.X is >=16 and <624&&p.Y is >=64 and <464&&
   !frame.Fog.Any(r=>p.X>=r.X&&p.X<r.X+r.W&&p.Y>=r.Y&&p.Y<r.Y+r.H);
 if(line is null||line.Points.Count!=4||!line.Points.Skip(1).Take(2).All(Visible))
 {
  Send(new CloseRouteMap());Dialogs();Check(w.WorldTick==t0&&force.TreasuryGold==gold,"Read-only map");
  Console.WriteLine("STOP no public turn points; did not use internal route data or sail.");
  return;
 }
 // Central estimate of each rounded display pixel's world cell; not the raw route table or hidden coordinates.
 var via=line.Points.Skip(1).Take(2).Select(p=>
  (X:chart.Left+(int)Math.Round((p.X-16+0.5)*chart.Width/608),
   Y:chart.Top+(int)Math.Round((p.Y-64+0.5)*chart.Height/400))).ToArray();
 Console.WriteLine($"ROUTE50 public turn estimates {Print(via)} from chart bounds {chart.Left}/{chart.Top}/{chart.Width}/{chart.Height}.");
 if(extended)
 {
   Send(new SwitchRouteMapArea(2));Dialogs();
   var africa=s.Screen.RouteMap!;
   var af=africa.Frame!;
   var last=af.Routes.SingleOrDefault(r=>r.RouteId==50);
   var final=last?.Points.LastOrDefault();
   bool seen=final is { } fpt && fpt.X is >=16 and <624&&fpt.Y is >=64 and <464&&
      !af.Fog.Any(r=>fpt.X>=r.X&&fpt.X<r.X+r.W&&fpt.Y>=r.Y&&fpt.Y<r.Y+r.H);
   Console.WriteLine($"ROUTE50 Africa public frame {africa.AreaId}; endpoint visible={seen}; route listed={last!=null}.");
   if(!seen)
   {
      Send(new CloseRouteMap());Dialogs();
      Check(w.WorldTick==t0&&force.TreasuryGold==gold,"Unknown chart end remains untouched");
      return;
   }
   var q=final!.Value;
   via=via.Append((africa.Left+(int)Math.Round((q.X-16+0.5)*africa.Width/608),africa.Top+(int)Math.Round((q.Y-64+0.5)*africa.Height/400))).ToArray();
 }
 Send(new CloseRouteMap());Dialogs();Check(w.WorldTick==t0&&force.TreasuryGold==gold,"Map left unchanged");
 int waypoint=0;
 double credit=double.PositiveInfinity;
 uint creditAt=t0;
 string? stop=null;
 bool docked=Hop(32,"綠角",via,stopBeforeStep:ShouldStop);
 Console.WriteLine($"ROUTE50 final t{w.WorldTick}, stop {stop}, screen {s.Pending.Screen}, port {f.CurrentTownId}, cash {force.TreasuryGold}, W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}.");
 if(extended)
 {
    Check(docked ? f.CurrentTownId==32&&s.Pending.Screen==ScreenId.TownSceneView : stop is not null,"Report only true Cape Verde docking or observed safety stop");
    Check(docked&&w.WorldTick==4546&&force.TreasuryGold==27998&&ship.Water==43&&ship.Food==42&&ship.SailorCount==9&&f.Fatigue==11,"Exact public Cape Verde dock, time, gold, and safety");
    Check((w.Items[176].Flags&4)==0,"No Saint George material awarded");
    return;
 }
 Check(w.WorldTick<=t0+144&&s.Pending.Screen==ScreenId.OceanSceneView&&stop is not null&&
   (w.Items[176].Flags&4)==0&&!s.PlayedEvents.Contains(125),"Bounded public observation only");

 bool ShouldStop()
 {
   if(s.Screen.Ocean is not { } v)return true;
   uint t=w.WorldTick;
   var p=via[waypoint];
   if(Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)
   {
      if(waypoint==via.Length-1){stop=extended?"reached visible endpoint without a dock":"reached second visible waypoint";return true;}
      waypoint++;p=via[waypoint];credit=double.PositiveInfinity;creditAt=t;
      Console.WriteLine($"ROUTE50 reached public waypoint {waypoint} at t{t}; pos {v.FleetX}/{v.FleetY}.");
   }
   var dx=p.X-v.FleetX;var dy=p.Y-v.FleetY;
   double d=Math.Sqrt(dx*dx+dy*dy);
   if(credit-d>=16){credit=d;creditAt=t;}
   if(t-creditAt>=96)stop="96-tick stall";
   else if(extended&&(v.Water<=5||v.Food<=5||v.Fatigue>=80))stop="conservative resource cap";
   else if(t-t0>=(extended?950:144))stop=extended?"950-tick cap":"144-tick cap";
   if((t-t0)%48==0||stop is not null)
    Console.WriteLine($"ROUTE50 t{t} +{t-t0} leg {waypoint+1} pos {v.FleetX}/{v.FleetY}; d={d:F2}, credit={credit:F2}@{creditAt}; {v.Water}/{v.Food} fatigue{v.Fatigue}.");
   return stop is not null;
 }
}
void MeasureCapeOutlet()
{
 uint t0=w.WorldTick, gold=force.TreasuryGold;
 // No destination or map dump: examine only the eight neighbours that project onto the public ocean view.
 Send(new EnterFacility(3));Dialogs(true);
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
 Send(new SelectPierMenu(0));Dialogs();Send(new SelectDepartMenu(0));Dialogs();
 var v=s.Screen.Ocean!;
 var chart=v.Chart!;
 var projection=v.Scene!;
 var px=v.FleetX;
 var py=v.FleetY;
 int n=chart.CellPixels, tx=px/n,ty=py/n;
 bool Visible(int x,int y)=>projection.WorldToScreen(x,y) is { } p&&p.X>=0&&p.X<256&&p.Y>=0&&p.Y<400;
 bool IsVisibleClear(int x,int y)
 {
   if(!Visible(x,y))return false;
   int cx=x/n,cy=y/n;
   int cell=chart.CellClass(cx,cy);
   if(cell==0)return true;
   if(cell==2)return false;
   int rx=x%n,ry=y%n;
   int sx=rx<5?-1:rx>=n-5?1:0,sy=ry<5?-1:ry>=n-5?1:0;
   if(sx!=0&&(!Visible((cx+sx)*n+n/2,cy*n+n/2)||chart.CellClass(cx+sx,cy)==2))return false;
   if(sy!=0&&(!Visible(cx*n+n/2,(cy+sy)*n+n/2)||chart.CellClass(cx,cy+sy)==2))return false;
   return true;
 }
 int options=0;
 for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
 {
   if(dx==0&&dy==0)continue;
   int x=(tx+dx)*n+n/2,y=(ty+dy)*n+n/2;
   if(!Visible(x,y)||chart.CellClass(tx+dx,ty+dy)!=0)continue;
   int steps=Math.Max(Math.Abs(x-px),Math.Abs(y-py));
   if(steps>=16&&Enumerable.Range(1,steps).All(i=>IsVisibleClear(px+(x-px)*i/steps,py+(y-py)*i/steps)))options++;
 }
 Console.WriteLine($"CAPE OUTLET: t{t0}, start tile={chart.CellClass(tx,ty)}, local visible corridors={options}, pier paid {gold-force.TreasuryGold}.");
 Check(t0==4546&&w.WorldTick==t0&&chart.CellClass(tx,ty)==1&&options==0&&gold-force.TreasuryGold==30&&ship.Water==50&&ship.Food==50,
       "No supported adjacent exit found in initial viewport; stop without a movement step");
}
void MeasurePublicAfricaRelay()
{
 const int id=72;
 uint start=w.WorldTick, gold=force.TreasuryGold;
 Send(new OpenRouteMap());Dialogs();
 Send(new SwitchRouteMapArea(2));Dialogs();
 var chart=s.Screen.RouteMap!;
 var frame=chart.Frame!;
 var line=frame.Routes.SingleOrDefault(r=>r.RouteId==107);
 bool Visible((int X,int Y) p)=>p.X is >=16 and <624&&p.Y is >=64 and <464&&
   !frame.Fog.Any(r=>p.X>=r.X&&p.X<r.X+r.W&&p.Y>=r.Y&&p.Y<r.Y+r.H);
 bool display=line is { Points.Count: 3 }&&line.Points.All(Visible);
 Console.WriteLine($"ROUTE107 region {chart.AreaId}; candidate line complete and public={display}; t{start} cash {gold}.");
 if(!display)
 {
   Send(new CloseRouteMap());Dialogs();
   Check(w.WorldTick==start&&force.TreasuryGold==gold,"Unrevealed route must not be followed");
   return;
 }
 var via=line!.Points.Skip(1).Select(p=>
  (X:chart.Left+(int)Math.Round((p.X-16+0.5)*chart.Width/608),
   Y:chart.Top+(int)Math.Round((p.Y-64+0.5)*chart.Height/400))).ToArray();
 Send(new CloseRouteMap());Dialogs();
 Check(w.WorldTick==start&&force.TreasuryGold==gold,"Read-only Africa map");
 int leg=0;
 double credit=double.PositiveInfinity;
 uint since=start;
 string? stop=null;
 bool docked=Hop(id,"希拉雷奧湟",via,stopBeforeStep:ShouldStop);
 Console.WriteLine($"ROUTE107 outcome docked={docked}, stop={stop}, t{w.WorldTick}, {s.Pending.Screen}, port {f.CurrentTownId}, cash {force.TreasuryGold}, W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}.");
 Check(!docked||(f.CurrentTownId==id&&s.Pending.Screen==ScreenId.TownSceneView),"Only real docking qualifies");
 Check(!docked&&stop=="96-tick stall"&&w.WorldTick==4642&&force.TreasuryGold==27968&&ship.Water==49&&ship.Food==48&&ship.SailorCount==9&&f.Fatigue==11,"Exact public route107 first-leg stall with reserves");
 Check((w.Items[176].Flags&4)==0,"No Saint George material awarded in relay");

 bool ShouldStop()
 {
   if(s.Screen.Ocean is not { } v)return true;
   var p=via[leg];
   uint t=w.WorldTick;
   if(leg+1<via.Length&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)
   {leg++;p=via[leg];since=t;credit=double.PositiveInfinity;}
   double dx=p.X-v.FleetX,dy=p.Y-v.FleetY,d=Math.Sqrt(dx*dx+dy*dy);
   if(credit-d>=16){credit=d;since=t;}
   if(t-since>=96)stop="96-tick stall";
   else if(v.Water<=5||v.Food<=5||v.Fatigue>=80)stop="conservative safety cap";
   else if(t-start>=1250)stop="test cap";
   if((t-start)%96==0||stop is not null)
     Console.WriteLine($"ROUTE107 leg {leg+1} t{t}, remaining d={d:F0}, water/food={v.Water}/{v.Food}, fatigue={v.Fatigue}.");
   return stop is not null;
 }
}
bool Measure(int port,string name,(int X,int Y) point,out uint? firstFlag)
{
 if(!args.Contains("africa-public-progress")){firstFlag=null;return Hop(port,name,new[]{point});}
 uint start=w.WorldTick;
 var rows=new List<(uint T,int X,int Y,int W,int F,int Fat,double Distance,double Best,double Credit,uint CreditAt)>();
 double best=double.PositiveInfinity, credit=double.PositiveInfinity;
 uint creditAt=start;
 uint? flag=null;
 // Credit the best distance after each full 16px cumulative gain; never reset for drift or jitter.
 bool arrived=Hop(port,name,new[]{point},Capture);
 if(!arrived)Capture(); // Hop stops before taking further action on zero supplies.
 Check(rows.Count>=2&&rows[0].T==start&&rows[^1].T>=w.WorldTick-1,"Public trace sampled across the whole leg");
 foreach(var r in rows.Where(r=>r.T==start||(r.T-start)%48==0||flag==r.T||r.T==rows[^1].T))
 {
   Console.WriteLine($"PROGRESS {name} t{r.T} (+{r.T-start}) pos={r.X}/{r.Y} legTarget={point.X}/{point.Y} water/food={r.W}/{r.F} fatigue={r.Fat} d={r.Distance:F2} best={r.Best:F2} credit={r.Credit:F2}@{r.CreditAt}");
 }
 Console.WriteLine($"PROGRESS {name} firstFlag={flag?.ToString()??"none"} terminal t{w.WorldTick} arrived={arrived}, lastSea={rows[^1].T}, W/F={ship.Water}/{ship.Food}.");
 if(port==31)
   Check(rows[0].X==18159&&rows[0].Y==6370&&rows.Any(r=>r.T==4118&&r.X==18155&&r.Y==6738),
         "Successful control reflects position-based progress");
 if(port==32)
   Check(rows.Any(r=>r.T==4234&&r.X==18148&&r.Y==6826&&r.W==49&&r.F==48&&r.Fat==8),
         "First flag still has measured reserves and low fatigue");
 firstFlag=flag;
 return arrived;

 void Capture()
 {
   var v=s.Screen.Ocean;
   if(v==null||s.Pending.Screen!=ScreenId.OceanSceneView||rows.Count>0&&rows[^1].T==w.WorldTick)return;
   uint t=w.WorldTick;
   int dx=Math.Abs(point.X-v.FleetX);dx=Math.Min(dx,40000-dx);
   int dy=point.Y-v.FleetY;
   double distance=Math.Sqrt((double)dx*dx+(double)dy*dy);
   best=Math.Min(best,distance);
   if(credit-best>=16){credit=best;creditAt=t;}
   if(flag is null&&t-creditAt>=96)flag=t;
   rows.Add((t,v.FleetX,v.FleetY,v.Water,v.Food,v.Fatigue,distance,best,credit,creditAt));
 }
}
bool Hop(int id,string name,(int X,int Y)[] via,Action? observe=null,Func<bool>? stopBeforeStep=null){
 if(s.Pending.Screen!=ScreenId.OceanSceneView){
 Send(new EnterFacility(3));Dialogs(true);
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
 Console.WriteLine($"Dep {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");
 Send(new SelectPierMenu(0));Dialogs();Send(new SelectDepartMenu(0));Dialogs(); }
 int stage=0;
 int Signed(int n)=>((n+128)&255)-128;
 for(int i=0;i<2500;i++){
  observe?.Invoke();
  if(stopBeforeStep?.Invoke()==true)return false;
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
     observe?.Invoke();
     Console.WriteLine($"Dock {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");return true;}
   if(s.Pending.MsgId is 99 or >=70 and <=76 || !istanbul && args.Contains("merchant") && s.Pending.Text?.Contains("支援嗎")==true){Check(s.AnswerYesNo(false).Accepted,"Decline");Dialogs(true);continue;}
   break;
  }
 }
 Console.WriteLine($"STOP going {name}, phase {stage}, {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}; {s.Pending.Screen} {s.Pending.Text}, {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}");
 return false;
}
