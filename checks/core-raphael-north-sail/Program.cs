using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var d=BotSession.GameData.Load(args[0]);
var w=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_0.json"));
var f=w.Fleets[w.PlayerFleetId]; 
var s=GameSession.StartGame(w,d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library,resumeFromSave:false);
Drain(s);
Send(s,new EnterFacility(4));Drain(s);
Send(s,new SelectTavernMenu(2));Drain(s);
Yes(s,true);
for(int i=0;i<8&&s.Pending.Kind==PendingKind.YesNo;i++)Yes(s,false);
Send(s,new AdjustCrewAlloc(0,9));Drain(s);
Send(s,new ConfirmCrewAlloc());Drain(s);
 if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine($"Allocation: {s.Pending.MsgId} {s.Pending.Text}");Yes(s,true);}
Send(s,new SelectTavernMenu(4));Drain(s);
var h=w.Ships[f.ShipInstanceIds[0]];
Console.WriteLine($"Opening crew {h.SailorCount} tick {w.WorldTick}, gold {Gold()}");
if(!Hop(4,"南特",new[]{(18888,5768),(18888,5144),(19864,4936)}))throw new InvalidOperationException("Expected route checkpoint not reached.");
if(!Hop(2,"阿姆斯特丹",new[]{(19448,4696),(19448,4488),(19768,4456),(20056,4408),(20216,4280),(20472,3992),(20712,3992),(20712,4088),(20680,4120)}))throw new InvalidOperationException("Expected route checkpoint not reached.");
Send(s,new EnterFacility(5));Drain(s);
Send(s,new SelectGuildMenu(0));Drain(s);
if(s.Pending.ItemIds?.Contains(162)!=true)throw new InvalidOperationException("Expected normal Amsterdam #162 listing.");
Send(s,new SelectItemSlot(162));Drain(s);Send(s,new ConfirmItemInfo());Drain(s);uint gold=Gold();Yes(s,true);
Console.WriteLine($"Map #162 at {w.WorldTick}, owned {(w.Items[162].Flags&4)!=0}, paid {gold-Gold()}, remaining {Gold()}");
if(w.WorldTick!=1604 || (w.Items[162].Flags&4)==0 || gold-Gold()!=500 || s.PlayedEvents.Contains(297)) throw new Exception("Amsterdam milestone changed");
if(args.Contains("london")){
 if(s.Pending.Screen==ScreenId.ItemSelectView){Send(s,new CancelItemSelect());Drain(s);}
 Send(s,new SelectGuildMenu(5));Drain(s);
 if(!Hop(0,"倫敦",new[]{(20712,4088),(20712,3992),(20472,3992),(20216,4280),(20136,4280)}))throw new InvalidOperationException("Expected route checkpoint not reached.");
 var from=s.DialogLog.Count;
 var gate=s.Submit(new EnterFacility(11));Drain(s);
 Console.WriteLine($"London gate first accepted {gate.Accepted}: {gate.Reason}, {s.Pending.Screen}; {string.Join(" | ",s.DialogLog.Skip(from).Select(l=>l.Text))}");
 if(gate.Accepted||s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("Expected London first gate to be shut");
 {
   from=s.DialogLog.Count;
   Send(s,new EnterFacility(5));Drain(s);
   Console.WriteLine($"London guild E298/index297 {s.PlayedEvents.Contains(297)}, precursor E297/index296 {s.PlayedEvents.Contains(296)}, #162 held {(w.Items[162].Flags&4)!=0}; {s.Pending.Screen}; {string.Join(" | ",s.DialogLog.Skip(from).Select(l=>l.Text))}");
   if(s.Pending.Screen==ScreenId.GuildMenu){Send(s,new SelectGuildMenu(5));Drain(s);}
   if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("Expected return to London town");
   {
      gate=s.Submit(new EnterFacility(11));Drain(s);
      Console.WriteLine($"London gate after guild accepted {gate.Accepted}: {gate.Reason}, ruin0 {w.RuinStates[0]}, {s.Pending.Screen}");
      if(w.WorldTick!=1833 || (w.Items[162].Flags&4)==0 || gate.Accepted || w.RuinStates[0]!=0 || s.PlayedEvents.Contains(296) || s.PlayedEvents.Contains(297)) throw new Exception("London milestone changed");
   }
 }
}
uint Gold()=>w.Forces[w.PlayerForceId].TreasuryGold;
bool Hop(int id,string name,(int X,int Y)[] via){
 Send(s,new EnterFacility(3));Drain(s);
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes(s,true);
 Console.WriteLine($"Dep {name} tick {w.WorldTick}, {h.Water}/{h.Food}/{h.SailorCount}, fatigue {f.Fatigue}, gold {Gold()}");
 Send(s,new SelectPierMenu(0));Drain(s);Send(s,new SelectDepartMenu(0));Drain(s);
 int stage=0;
 int Signed(int n)=>((n+128)&255)-128;
 for(int i=0;i<2500;i++){
  var v=s.Screen.Ocean;
  if(v==null||v.Water==0||v.Food==0||v.Fatigue>=100)break;
  var p=via[stage];
  if(stage<via.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)p=via[++stage];
  int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
  bool slow=Math.Abs(Signed(heading-v.Heading))>=12;
  if(v.HalfSail!=slow)Send(s,new ToggleHalfSail(slow));
  int sail=Signed(v.SailAngle), target=slow?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
  if(sail!=target)Send(s,new TurnSail(sail>target?-4:4));
  Send(s,new SailStep(1,Heading:heading));Drain(s);
  if(s.Pending.Kind==PendingKind.YesNo){
   if(s.Pending.Text?.Contains(name)==true){Yes(s,true);
     if(f.CurrentTownId!=id||s.Pending.Screen!=ScreenId.TownSceneView)throw new Exception("Not docked");
     Console.WriteLine($"Dock {name} tick {w.WorldTick}, {h.Water}/{h.Food}/{h.SailorCount}, fatigue {f.Fatigue}, gold {Gold()}");return true;}
   if(s.Pending.MsgId is 99 or >=70 and <=76){Yes(s,false);continue;}
   break;
  }
 }
 Console.WriteLine($"STOP going {name}, phase {stage}, {w.WorldTick}, {h.Water}/{h.Food}/{h.SailorCount}, fatigue {f.Fatigue}, gold {Gold()}; {s.Pending.Screen} {s.Pending.Text}, {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}");
 return false;
}
void Yes(GameSession s,bool yes){if(!s.AnswerYesNo(yes).Accepted)throw new Exception("Expected yes/no "+s.Pending.Screen);Drain(s);}
static void Drain(GameSession s)
{
    int i=0;
    for(;i<600&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(s,new AdvanceDialog());
    if(i==600)throw new InvalidOperationException("Too many dialogs");
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}");
}
