using Uw4.Core;
using Uw4.Data;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
var data = BotSession.GameData.Load(args[0]);
var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_1.json"));
var f=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId]; var ship=w.Ships[f.ShipInstanceIds[0]];
// Controlled pre-start one-hull capture setup. From GameSession startup only public inputs, no combat.
var slot=Enumerable.Range(8,92).First(i=>w.Ships[i].ShipTypeId==40);
var rules=new RuleBook(new RuleContext(w,data.Texts,null!,GameOptions.Original));
for(int i=1;i<w.BattleParticipantSlots.Length;i++) w.BattleParticipantSlots[i].Side=0;
for(int i=5;i<w.MobileShips.Length;i++) w.MobileShips[i].ShipSlot=Uw4Constants.NO_SHIP;
w.BattleParticipantSlots[1].Side=2;
var captured=w.MobileShips[5]; captured.ShipSlot=f.ShipInstanceIds[0]; captured.BattleState=4; captured.BattleFlags=0; captured.Durability=45;
if(rules.NavalBattle.TowCapturedShips(false)!=1)throw new Exception("tow setup");
var h=w.Ships[slot]; h.MaxDurability=ship.MaxDurability;
w.BattleParticipantSlots[1].Side=0; captured.ShipSlot=Uw4Constants.NO_SHIP; captured.BattleState=0;
var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,resumeFromSave:true);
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

Dialogs();
Console.WriteLine($"setup {w.WorldTick} at {f.CurrentTownId}; slot {slot} type {h.ShipTypeId} dock {h.DockedTownId} flag {h.EquipmentFlags}");
Check(h.DockedTownId==98&&(h.EquipmentFlags&32768)!=0&&h.CargoSlots.All(c=>c.CommodityId==106),"single staged hull");
if(!Hop(9,"哥本哈根",new[]{(21784,3928),(21400,3880)}))throw new Exception("no arrival");
Check(slot==8&&w.WorldTick==262&&force.TreasuryGold==44700&&h.ShipTypeId==11&&h.DockedTownId==9&&(h.EquipmentFlags&32768)==0,"tow unloaded only when docking");
Send(new EnterFacility(2)); Dialogs();
Send(new SelectShipyardMenu(1)); Dialogs();
var choices=s.Pending.ShipChoices!;
var index=Enumerable.Range(0,choices.Count).Single(i=>choices[i].ShipId==slot);
uint money=force.TreasuryGold, t=w.WorldTick;
var quote=choices[index].Price;
Check(quote==10700,"exact rendered sale quote for this staged hull");
Send(new SelectShipSlot(index)); Dialogs();
Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==933&&force.TreasuryGold==money&&w.WorldTick==t,"quote only");
Console.WriteLine($"quote {quote} slot {slot} name {h.Name}; {s.Pending.Text}; money {money} t{t}");
bool sell=args.Contains("sell");
Check(s.AnswerYesNo(sell).Accepted,"answer");Dialogs();
Check(w.WorldTick==t&&force.TreasuryGold==money+(sell?quote:0)&&(h.ShipTypeId==40)==sell,"outcome");
Console.WriteLine($"PASS public sale={sell}; t{w.WorldTick}; treasury {force.TreasuryGold}; hull type {h.ShipTypeId}; dock {h.DockedTownId}");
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
