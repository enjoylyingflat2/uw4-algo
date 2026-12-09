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
if(!Hop(12,"休達",new[]{(18952,5800),(18952,5912),(19248,6016),(19336,6016),(19384,6040)}))return;
if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Dialogs(true);}
uint landed=w.WorldTick, cash=force.TreasuryGold;
Check(landed==206&&cash==28200&&f.CurrentTownId==12&&(f.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&
      s.PlayedEvents.Contains(46)&&w.Persons[9].ForceId==w.PlayerForceId,"genuine fixed Rafael Ceuta arrival and Furio membership");
var local=s.Screen.TownInfo;
Check(local?.TopForces.Any(x=>x.ForceId==w.PlayerForceId&&x.SharePercent==20)==true,"public Ceuta share 20");
Send(new OpenRouteMap());Dialogs();
var m=s.Screen.RouteMap?.Frame;
Check(m?.PortSpots.Any(o=>o.TownId==11)==true&&m.PortSpots.Any(o=>o.TownId==12),"both public port marks");
Send(new OpenRouteMapTownInfo(11));Dialogs();
if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null){Send(new PickRouteMapOverlap(0));Dialogs();}
var lisbon=s.Screen.RouteMap?.Frame?.TownPanel?.Info;
Check(lisbon?.TownId==11&&lisbon.TopForces.Any(x=>x.ForceId==w.PlayerForceId&&x.SharePercent==20),"public Lisbon share 20");
Send(new CloseRouteMapTownInfo());Dialogs();
Send(new CloseRouteMap());Dialogs();
Send(new OpenDeck());Dialogs();
var deck=s.Screen.Panel as DeckPanel;
Check(deck is not null,"public crew deck");
var survey=deck!.Slots.SingleOrDefault(x=>x.RoomName.Contains("測量"));
Check(survey?.Slot==7&&survey.PersonId>=235,"public survey room exists and is empty");
Send(new DeckOp(DeckOpKind.Slot,survey!.Slot));Dialogs();
var recommendation=s.Screen.Panel as RecommendPanel;
Check(recommendation?.Threshold==120&&recommendation.Candidates.Count==0&&
      w.WorldTick==landed&&force.TreasuryGold==cash&&w.FlagshipCabinPersonIds[7]>=235&&
      f.CurrentTownId==12&&(f.NavigationFlags&8)==0,"empty public recommendation at threshold120 and no assignment or departure");
Console.WriteLine($"PASS Ceuta t{landed}, cash {cash}, public Lisbon/Ceuta shares 20/20; survey room #7 threshold 120, recommendation empty, Furio already aboard. No appointment, auto departure or auto arrival tested; no assertion about arbitrary assignment.");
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
   if(s.Pending.MsgId is 99 or >=70 and <=76){Check(s.AnswerYesNo(false).Accepted,"Decline");Dialogs(true);continue;}
   break;
  }
 }
 Console.WriteLine($"STOP going {name}, phase {stage}, {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}; {s.Pending.Screen} {s.Pending.Text}, {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}");
 return false;
}
