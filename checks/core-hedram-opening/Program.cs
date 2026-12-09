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

Send(new ChooseMenuItem(1));Send(new ChooseMenuItem(1));Send(new ChooseMenuItem(0)); Dialogs();
var w=s.World; var f=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId];
string Cargo()=>string.Join(',',f.ShipInstanceIds.Where(i=>i!=208).SelectMany(i=>w.Ships[i].CargoSlots).Where(c=>c.CommodityId!=106).Select(c=>c.CommodityId));
Console.WriteLine($"Title hero {w.ProtagonistId}, port {f.CurrentTownId}, time {w.WorldTick}, E {string.Join(',',s.PlayedEvents)}, cargo {Cargo()}, gold {force.TreasuryGold}; {s.Pending.Screen}/{s.Pending.Text}");
Check(w.ProtagonistId==1&&f.CurrentTownId==7&&w.WorldTick==0&&force.TreasuryGold==45000&&s.PlayedEvents.Contains(44)&&Cargo()=="94,94"&&s.Pending.Screen==ScreenId.TownSceneView,"Hedram legal Stockholm opening");
int scans=s.EventScans.Count;
Send(new EnterFacility(1)); Dialogs();
Check(s.Pending.Screen==ScreenId.EventChoiceMenu&&s.Pending.MenuOptions?.Any(o=>o.Index==1&&o.Text=="不賣也行")==true,"Visible E138 retain cargo choice");
{
 Console.WriteLine($"E138 visible choice {string.Join('|',s.Pending.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}")??[])}; cargo {Cargo()}");
 Send(new ChooseMenuItem(1)); Dialogs();
}
Console.WriteLine($"Stockholm market opened {s.Pending.Screen}, E138 {s.PlayedEvents.Contains(138)}, cargo {Cargo()}, scan keys {string.Join(';',s.EventScans.Skip(scans).Select(k=>$"{k.Kind}/{k.W1}/{k.W2}"))}");
Check(s.PlayedEvents.Contains(138)&&s.EventScans.Skip(scans).Any(k=>k.Kind==7&&k.W1==7&&k.W2==1)&&
      w.WorldTick==0&&force.TreasuryGold==45000&&Cargo()=="94,94"&&s.Pending.Screen==ScreenId.TownSceneView,
      "E138 no-sale leaves two genuine units and returns to the street");
Send(new EnterFacility(1)); Dialogs();
Check(s.PlayedEvents.Count(e=>e==138)==1&&s.Pending.Screen==ScreenId.TradeMenu,"E138 has no second replay, public trade menu");
Send(new SelectTradeMenu(0));Dialogs();
var offers=s.Screen.Trading?.Offers;
Console.WriteLine($"Stockholm public market offers {string.Join(';',offers?.Select(x=>$"{x.CommodityId}:{x.Price}/{x.Remaining}")??[])}; {s.Pending.Screen}.");
Check(s.Pending.Screen==ScreenId.TradingView&&offers?.Count>0,"Real market opened");
Check(offers?.Any(x=>x.CommodityId==94)!=true&&Cargo()=="94,94"&&w.WorldTick==0&&force.TreasuryGold==45000,
      "Iron comes from legitimate opening cargo, not Stockholm stock");
Console.WriteLine("PASS title/E44 to authentic E138 without combat, trade, or cash and without selling the two boxes.");
bool west=args.Contains("amsterdam-west");
if(!west&&!args.Contains("amsterdam"))return;
var ship=w.Ships[f.ShipInstanceIds[0]];
Send(new CancelTrade());Dialogs();
Send(new SelectTradeMenu(3));Dialogs();
if(!Hop(9,"哥本哈根",new[]{(21784,3928),(21400,3880)}))return;
if(west)
{
 var member=w.Persons[21].ForceId==w.PlayerForceId &&
     !w.Fleets.Where((fl,id)=>id!=w.PlayerFleetId).Any(fl=>fl.CommanderPersonId==21&&(fl.NavigationFlags&1)==0);
 Check(member&&w.FlagshipCabinPersonIds.Contains((byte)21),"E44 recruit #21 genuinely aboard with cabin assignment, before trying alternative");
 Console.WriteLine($"Alternate preflight: genuine #21 crew, flagship position {Array.IndexOf(w.FlagshipCabinPersonIds,(byte)21)}, E138 already complete, no Oslo dock.");
 if(!Hop(2,"阿姆斯特丹",new[]{(21400,3768),(21288,3640),(21192,3560),(21080,3560),(20904,3640),(20824,3736),(20712,3992),(20712,4088),(20680,4120)}))return;
}
else
{
 if(!Hop(8,"奧斯陸",new[]{(21400,3768),(21288,3640),(21176,3416)}))return;
 if(!Hop(2,"阿姆斯特丹",new[]{(20824,3736),(20712,3992),(20712,4088),(20680,4120)}))return;
}
Console.WriteLine($"Amsterdam genuine arrival, E46 {s.PlayedEvents.Contains(46)}, E48 {s.PlayedEvents.Contains(48)}, #181 {(w.Items[181].Flags&4)!=0}; public dialog {string.Join(" | ",s.DialogLog.TakeLast(16).Select(d=>d.Text))}; {s.Pending.Screen}, options {string.Join('|',s.Pending.MenuOptions?.Select(e=>$"{e.Index}:{e.Text}")??[])}.");
if(west)Check(w.WorldTick==913&&f.CurrentTownId==2&&s.PlayedEvents.Contains(46)&&!s.PlayedEvents.Contains(31)&&
              !s.PlayedEvents.Contains(48)&&(w.Items[181].Flags&4)==0&&Cargo()=="94,94"&&
              ship.Water==128&&ship.Food==127&&ship.SailorCount==19&&f.Fatigue==8&&force.TreasuryGold==44678,
              "Verified western public arrival: E46 without combat or false material");

if(west&&args.Contains("london"))
{
 const int london=0, gate=11;
 if(!Hop(london,"倫敦",new[]{(20712,4088),(20712,3992),(20472,3992),(20216,4280),(20136,4280)})) return;
 bool gateOpen=s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(gate)==true;
 int seen=s.DialogLog.Count, londonScans=s.EventScans.Count;
 Console.WriteLine($"London genuine arrival t{w.WorldTick}, cash {force.TreasuryGold}, water/food {ship.Water}/{ship.Food}, #174 {(w.Items[174].Flags&4)!=0}; gate {gateOpen}, name {s.Screen.TownInfo?.FacilityNames.ElementAtOrDefault(gate)}.");
 if(!gateOpen||s.Pending.Screen!=ScreenId.TownSceneView)
 {
  Console.WriteLine($"No legal gate action attempted; visible {s.Pending.Screen}, options {string.Join('|',s.Pending.MenuOptions?.Select(q=>q.Text)??[])}.");
  return;
 }
 Send(new EnterFacility(gate)); Dialogs();
 Console.WriteLine($"After once visiting visible gate: {s.Pending.Screen}; ruin0 {(w.RuinStates[0]&1)!=0}; E117 {s.PlayedEvents.Contains(117)}, #174 {(w.Items[174].Flags&4)!=0}; events {string.Join(',',s.PlayedEvents)}; scans {string.Join(';',s.EventScans.Skip(londonScans).Select(q=>$"{q.Kind}/{q.W1}/{q.W2}"))}; dialogue {string.Join(" | ",s.DialogLog.Skip(seen).TakeLast(12).Select(d=>d.Text))}.");
}

bool Hop(int id,string name,(int X,int Y)[] via){
 if(s.Pending.Screen!=ScreenId.OceanSceneView){
 Send(new EnterFacility(3));Dialogs();
 if(s.Pending.Screen==ScreenId.EventChoiceMenu && s.PlayedEvents.Contains(137)){
   var pick=s.Pending.MenuOptions?.SingleOrDefault(o=>o.Text=="可以");
   Check(pick is not null,"Visible E137 supplies tutorial");
   Send(new ChooseMenuItem(pick!.Index));Dialogs();
 }
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
 if(s.Pending.Screen!=ScreenId.PierMenu){Console.WriteLine($"STOP before sailing: {s.Pending.Screen}, {s.Pending.Text}; stock {ship.Water}/{ship.Food}, sailors {ship.SailorCount}");return false;}
 Console.WriteLine($"Dep {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");
 Send(new SelectPierMenu(0));Dialogs();
 if(s.Pending.Screen!=ScreenId.DepartMenu){Console.WriteLine($"STOP departure mode {s.Pending.Screen}, text {s.Pending.Text}; {string.Join(" | ",s.DialogLog.TakeLast(8).Select(d=>d.Text))}");return false;}
 Send(new SelectDepartMenu(0));Dialogs(); }
 int stage=0, scan0=s.EventScans.Count, dialog0=s.DialogLog.Count;
 var played0=s.PlayedEvents.Count;
 int Signed(int n)=>((n+128)&255)-128;
 for(int i=0;i<2500;i++){
  var v=s.Screen.Ocean;
  if(s.Pending.Screen is ScreenId.NavalBattleView or ScreenId.BoardingView or ScreenId.DuelView) {
   Console.WriteLine($"STOP on first public fight screen {s.Pending.Screen} while heading to {name}, tick {w.WorldTick}, resources W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, treasury {force.TreasuryGold}; {s.Screen.Duel}; events since depart {string.Join(',',s.PlayedEvents.Skip(played0))}; scans {string.Join(';',s.EventScans.Skip(scan0).Where(x=>x.Kind is 1 or 2 or 3).TakeLast(12).Select(x=>$"{x.Kind}/{x.W1}/{x.W2}/{x.W3}/{x.W4}"))}; latest visible {string.Join(" | ",s.DialogLog.Skip(dialog0).TakeLast(12).Select(d=>d.Text))}");
   if(!west)Check(name=="奧斯陸" && w.WorldTick==500 && s.Pending.Screen==ScreenId.NavalBattleView && s.PlayedEvents.Contains(31) && ship.Water==144 && ship.Food==144 && ship.SailorCount==19 && !s.PlayedEvents.Contains(46)&&!s.PlayedEvents.Contains(48)&&(w.Items[181].Flags&4)==0,"Fixed first E31 naval battle safe stop");
   return false;
  }
  if(v==null||v.Water==0||v.Food==0||v.Fatigue>=100)break;
  var p=via[stage];
  if(stage<via.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)p=via[++stage];
  int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
  bool slow=Math.Abs(Signed(heading-v.Heading))>=12;
  if(v.HalfSail!=slow)Send(new ToggleHalfSail(slow));
  int sail=Signed(v.SailAngle), target=slow?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
  if(sail!=target)Send(new TurnSail(sail>target?-4:4));
  Send(new SailStep(1,Heading:heading));Dialogs();
  if(s.Pending.Kind==PendingKind.YesNo){
   if(s.Pending.Text?.Contains(name)==true){Yes();
     if(f.CurrentTownId!=id)throw new Exception("Not docked");
     Console.WriteLine($"Dock {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");return true;}
   if(s.Pending.MsgId is 99 or >=70 and <=76){Check(s.AnswerYesNo(false).Accepted,"Decline");Dialogs();continue;}
   break;
  }
 }
 Console.WriteLine($"STOP going {name}, phase {stage}, {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}; {s.Pending.Screen} {s.Pending.Text}, {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}");
 return false;
}
