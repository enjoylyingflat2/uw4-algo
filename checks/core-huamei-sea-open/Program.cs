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
Send(new ChooseMenuItem(1));Send(new ChooseMenuItem(3));Send(new ChooseMenuItem(0));
Dialogs(true);
var w=s.World; var f=w.Fleets[w.PlayerFleetId]; var ship=w.Ships[f.ShipInstanceIds[0]]; var force=w.Forces[w.PlayerForceId];
Console.WriteLine($"Title hero {w.ProtagonistId}, port {f.CurrentTownId}, events {string.Join(',',s.PlayedEvents)}, gold {force.TreasuryGold}, crew {ship.SailorCount}, E.Asia influence {force.SeaAreaInfluence[5]}, #15 force {w.Persons[15].ForceId}, UI {s.Pending.Screen}");
Check(w.ProtagonistId==3&&f.CurrentTownId==54,"Hua Mei Hangzhou");
if(!Hop(57,"京城",new[]{(33624,6552),(33944,6104),(34056,6008)}))return;
int pre=s.EventScans.Count;
Send(new EnterFacility(0));Dialogs(true);
Console.WriteLine($"Seoul E142 {s.PlayedEvents.Contains(142)}, #28 force {w.Persons[28].ForceId}, #15 force {w.Persons[15].ForceId}, tick {w.WorldTick}, gold {force.TreasuryGold}; {string.Join(';',s.EventScans.Skip(pre).Select(q=>$"{q.Kind}/{q.W1}/{q.W2}"))}, {s.Pending.Screen}");
Check(w.WorldTick==442 && s.PlayedEvents.Contains(142) && w.Persons[28].ForceId==w.PlayerForceId && (w.Items[186].Flags&4)==0 && force.TreasuryGold==39400 && ship.SailorCount==57, "Seoul partner without proof material");
if(!Hop(54,"杭州",new[]{(33944,6104),(33624,6552),(33480,6632)}))return;
if(!Hop(55,"泉州",new[]{(33560,6600),(33656,6600),(33656,6808),(33320,7176)}))return;
if(!Hop(49,"馬尼拉",new[]{(33288,7288),(33272,8392),(33416,8392)}))return;
int scan=s.EventScans.Count;
Send(new EnterFacility(0));Dialogs(true);
Console.WriteLine($"Indochina E141 {s.PlayedEvents.Contains(141)}, flag4 {w.EventFlags[0]&16}, UI {s.Pending.Screen}, scans {string.Join(';',s.EventScans.Skip(scan).Select(q=>$"{q.Kind}/{q.W1}/{q.W2}"))}, {string.Join(" | ",s.DialogLog.TakeLast(5).Select(l=>l.Text))}");
if(!s.PlayedEvents.Contains(141) && s.Pending.Screen==ScreenId.TownSceneView){Send(new EnterFacility(0));Dialogs(true);Console.WriteLine($"Second documented entry E141 {s.PlayedEvents.Contains(141)}, flag4 {w.EventFlags[0]&16}, events {string.Join(',',s.PlayedEvents)}, UI {s.Pending.Screen}; {string.Join(" | ",s.DialogLog.TakeLast(5).Select(l=>l.Text))}");}
bool Hop(int id,string name,(int X,int Y)[] via){
 if(s.Pending.Screen!=ScreenId.OceanSceneView){
 Send(new EnterFacility(3));Dialogs(true);
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
 Console.WriteLine($"Dep {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");
 Send(new SelectPierMenu(0));Dialogs();Send(new SelectDepartMenu(0));Dialogs(true); }
 int stage=0;
 int Signed(int n)=>((n+128)&255)-128;
 for(int i=0;i<2500;i++){
  var v=s.Screen.Ocean;
  if(s.Pending.Screen!=ScreenId.OceanSceneView||v==null||v.Water<=3||v.Food<=3||v.Fatigue>=100)break;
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
