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
}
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
