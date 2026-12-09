using Uw4.Core;
using Uw4.Data;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Events;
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
bool sellIron=args.Contains("iron-sell");
bool keepIron=args.Contains("iron-keep");
bool fleetProbe=args.Contains("amsterdam-fleet-probe");
bool west=fleetProbe||sellIron||keepIron||args.Contains("amsterdam-west");
bool gerhardt=args.Contains("first-tow-gerhardt");
bool towProbe=gerhardt||args.Contains("first-tow");
if(!west&&!args.Contains("amsterdam")&&!towProbe)return;
var ship=w.Ships[f.ShipInstanceIds[0]];
Send(new CancelTrade());Dialogs();
Send(new SelectTradeMenu(3));Dialogs();
if(!Hop(9,"哥本哈根",new[]{(21784,3928),(21400,3880)}))return;
bool north=west&&args.Contains("north-material"), first=args.Contains("fixture-first"), finishFixture=west&&args.Contains("north-material-conditional");
bool Has(int i)=>(w.Items[i].Flags&4)!=0;
if(north)
{
 Check(w.WorldTick==341&&f.CurrentTownId==9&&!Has(174)&&!Has(181)&&!s.PlayedEvents.Contains(47),"Real same Copenhagen t341 anchor before fixture");
 uint tick=w.WorldTick, cash=force.TreasuryGold;
 var best=w.Forces.Where(p=>p.CapitalTownId!=98).Max(p=>p.SeaAreaInfluence[0]);
 w.Items[174].Flags|=4; // fixed material; not a verified London acquisition
 if(first)force.SeaAreaInfluence[0]=(ushort)(best+1); // the only difference between two cases
 Send(new EnterFacility(1));Dialogs();
 Check(s.Pending.Screen==ScreenId.TradeMenu,"Public Copenhagen market");
 Send(new SelectTradeMenu(3));Dialogs();
 Console.WriteLine($"Fixed same Copenhagen market-to-street t{w.WorldTick} cash{force.TreasuryGold} North {force.SeaAreaInfluence[0]} vs {best}; E47={s.PlayedEvents.Contains(47)} #181={Has(181)}.");
 Check(s.PlayedEvents.Contains(47)==first&&!s.PlayedEvents.Contains(48)&&!Has(181)&&w.WorldTick==tick&&force.TreasuryGold==cash&&s.Pending.Screen==ScreenId.TownSceneView,
   "Copenhagen real street action E47 reminder only with North Sea first, no material granted.");
}
if(west)
{
 var member=w.Persons[21].ForceId==w.PlayerForceId &&
     !w.Fleets.Where((fl,id)=>id!=w.PlayerFleetId).Any(fl=>fl.CommanderPersonId==21&&(fl.NavigationFlags&1)==0);
 Check(member&&w.FlagshipCabinPersonIds.Contains((byte)21),"E44 recruit #21 genuinely aboard with cabin assignment, before trying alternative");
 Console.WriteLine($"Alternate preflight: genuine #21 crew, flagship position {Array.IndexOf(w.FlagshipCabinPersonIds,(byte)21)}, E138 already complete, no Oslo dock.");
 if(!Hop(2,"阿姆斯特丹",new[]{(21400,3768),(21288,3640),(21192,3560),(21080,3560),(20904,3640),(20824,3736),(20712,3992),(20712,4088),(20680,4120)}))
 {
   if(north)Check(w.WorldTick==602&&s.Pending.Screen==ScreenId.NavalBattleView&&s.PlayedEvents.Contains(31)&&!s.PlayedEvents.Contains(46)&&
       !s.PlayedEvents.Contains(139)&&!s.PlayedEvents.Contains(48)&&!Has(181),
       "Both Copenhagen fixture approaches stop at first actual battle, no material/Amsterdam claim");
   return;
 }
 Check(!north,"Copenhagen paired fixture did not stop at its recorded first battle point");
}
else
{
 if(!Hop(8,"奧斯陸",new[]{(21400,3768),(21288,3640),(21176,3416)}))return;
 if(!Hop(2,"阿姆斯特丹",new[]{(20824,3736),(20712,3992),(20712,4088),(20680,4120)}))return;
}
Console.WriteLine($"Amsterdam genuine arrival, E46 {s.PlayedEvents.Contains(46)}, E48 {s.PlayedEvents.Contains(48)}, #181 {(w.Items[181].Flags&4)!=0}; public dialog {string.Join(" | ",s.DialogLog.TakeLast(16).Select(d=>d.Text))}; {s.Pending.Screen}, options {string.Join('|',s.Pending.MenuOptions?.Select(e=>$"{e.Index}:{e.Text}")??[])}.");
if(west&&!north)Check(w.WorldTick==913&&f.CurrentTownId==2&&s.PlayedEvents.Contains(46)&&!s.PlayedEvents.Contains(31)&&
              !s.PlayedEvents.Contains(48)&&(w.Items[181].Flags&4)==0&&Cargo()=="94,94"&&
              ship.Water==128&&ship.Food==127&&ship.SailorCount==19&&f.Fatigue==8&&force.TreasuryGold==44678,
              "Verified western public arrival: E46 without combat or false material");
if(finishFixture||west&&args.Contains("north-natural"))
{
 uint tick=w.WorldTick,cash=force.TreasuryGold;
 Check(f.CurrentTownId==2&&s.PlayedEvents.Contains(46)&&!s.PlayedEvents.Contains(48)&&!Has(181)&&
     s.PlayedEvents.Contains(47)==(north&&first),"Amsterdam actual leg reached before first pier visit, #181 not awarded on dock");
 Send(new EnterFacility(3)); Dialogs();
 Check(s.PlayedEvents.Contains(139)&&s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54&&
       w.WorldTick==tick&&force.TreasuryGold==cash&&!Has(181),"Amsterdam public pier E139 before supply, not #181");
 Console.WriteLine($"Amsterdam first pier: t{tick} cash{cash}, E139={s.PlayedEvents.Contains(139)}, North {force.SeaAreaInfluence[0]} vs #4 {w.Forces[4].SeaAreaInfluence[0]}, #181={Has(181)}.");
 Check(s.AnswerYesNo(false).Accepted,"Decline pier refill"); Dialogs();
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"Decline second pier refill");Dialogs();}
 Check(s.Pending.Screen==ScreenId.PierMenu,"At Amsterdam pier ready to return");
 Send(new SelectPierMenu(3)); Dialogs();
 Console.WriteLine($"Amsterdam pier to street: E47={s.PlayedEvents.Contains(47)}, E48={s.PlayedEvents.Contains(48)}, #181={Has(181)}, t{w.WorldTick} cash{force.TreasuryGold}, {s.Pending.Screen}, scans={string.Join(';',s.EventScans.TakeLast(5).Select(k=>$"{k.Kind}/{k.W1}/{k.W2}"))}");
 Check(s.PlayedEvents.Contains(48)==(north&&first)&&Has(181)==(north&&first)&&!Has(155)&&!Has(148)&&s.Pending.Screen==ScreenId.TownSceneView&&
       w.WorldTick==tick&&force.TreasuryGold==cash,"Only first with real E47 and E139 can claim material #181 at Amsterdam");
 if(!finishFixture)return;
 // Isolated conditional check: copy the immediate Amsterdam scene, assume #174 and the E47 reminder
 // already obtained elsewhere in January, and vary only North Sea first. This is not a legal run.
 w.Items[174].Flags|=4;
 if(first)force.SeaAreaInfluence[0]=816;
 var records=Enumerable.Range(1,400).Where(e=>e is not(48 or 140)).ToDictionary(e=>e,_=>new EventRecordState{Locked=true});
 foreach(int e in new[]{44,46,47,129,137,138,139}) records[e]=new EventRecordState{Locked=true,Completed=true};
 s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
 Dialogs();
 if(s.Pending.Screen==ScreenId.TownSceneView&&!Has(181))
 {
   Send(new EnterFacility(1)); Dialogs();
   Check(s.Pending.Screen==ScreenId.TradeMenu,"Use public market to return to street");
   Send(new SelectTradeMenu(3)); Dialogs();
 }
 Console.WriteLine($"Isolated E47/E139 completed, player North {force.SeaAreaInfluence[0]}, first={first}: E48={s.PlayedEvents.Contains(48)}, #181={Has(181)}, t{w.WorldTick} cash{force.TreasuryGold}, {s.Pending.Screen}, scans={string.Join(';',s.EventScans.TakeLast(5).Select(k=>$"{k.Kind}/{k.W1}/{k.W2}"))}");
 Check(s.PlayedEvents.Contains(48)==first&&Has(181)==first&&!Has(155)&&!Has(148)&&s.Pending.Screen==ScreenId.TownSceneView&&
       w.WorldTick==tick&&force.TreasuryGold==cash,"Only first can claim material #181 at Amsterdam once E47 and E139 have completed");
 if(first)
 {
   Send(new EnterFacility(3)); Dialogs();
   Console.WriteLine($"Isolated next pier: E140={s.PlayedEvents.Contains(140)}, #174={Has(174)}, #181={Has(181)}, #155={Has(155)}, #148={Has(148)}, {s.Pending.Screen}.");
   Check(s.PlayedEvents.Contains(140)&&!Has(174)&&!Has(181)&&Has(155)&&!Has(148)&&w.WorldTick==tick&&force.TreasuryGold==cash,
      "North Sea public pier E140 consumes both materials and grants map, not proof.");
 }
 return;
}


if(fleetProbe)
{
  uint t=w.WorldTick, funds=force.TreasuryGold;
  var initialCabins=w.FlagshipCabinPersonIds.ToArray();
  Send(new OpenDeck());Dialogs();
  Send(new DeckOp(DeckOpKind.ToggleMode));Dialogs();
  Send(new DeckOp(DeckOpKind.Roster));Dialogs();
  Check(s.Screen.Panel is PersonStatusPanel {Roster:not null},"Actual visible roster");
  var ids=((PersonStatusPanel)s.Screen.Panel!).Roster!.People.Select(x=>x.PersonId).ToArray();
  var proxy=new CoreQueries(data.Texts).For(w).Proxy;
  var eligible=proxy.CandidateCommanders();
  int max=0;
  var expected=new Dictionary<int,int>{[1]=107,[19]=117,[26]=96,[21]=84};
  Check(ids.ToHashSet().SetEquals(expected.Keys),"Exact public roster at former Amsterdam stop");
  foreach(var id in ids)
  {
    Send(new PanelOp(PanelOpKind.Pick,id));Dialogs();
    var panel=s.Screen.Panel as PersonStatusPanel;
    Check(panel?.PersonId==id,"Public roster selection");
    Check(panel!.Abilities[1]==expected[id] && proxy.Leadership(id)==expected[id] &&
          panel.Marks.Any(mark=>mark.Ability==1&&mark.Threshold==150), "Public leadership, captain context, and visible commander threshold");
    if(id!=(int)w.ProtagonistId)max=Math.Max(max,proxy.Leadership(id));
    Console.WriteLine($"Public roster {id} {panel!.Name} current-room effective leadership {panel.Abilities[1]}, base {panel.BaseAbilities[1]}, marks [{string.Join(",",panel.Marks.Where(x=>x.Ability==1).Select(x=>x.Name+":"+x.Threshold))}]; Core read-only captain-context leadership {proxy.Leadership(id)}, eligible {eligible.Contains(id)} (not the panel's room).");
  }
  Send(new PanelOp(PanelOpKind.Close));Dialogs();
  Send(new DeckOp(DeckOpKind.Leave));Dialogs();
  Check(s.Pending.Screen==ScreenId.TownSceneView,"Return to town from public roster");
  bool present=s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(2)==true;
  Console.WriteLine($"Amsterdam shipyard is publicly open: {present}");
  if(!present){Console.WriteLine("STOP no shipyard available");return;}
  Send(new EnterFacility(2));Dialogs();
  if(s.Pending.MsgId==947){Check(s.AnswerYesNo(false).Accepted,"Do not repair");Dialogs();}
  Check(s.Pending.Screen==ScreenId.ShipyardMenu,"Amsterdam public shipyard");
  Check(s.Pending.MenuOptions?.Any(x=>x.Index==4)==true,"Shipyard has public dock");
  Send(new SelectShipyardMenu(4));Dialogs();
  Check(s.Pending.Screen==ScreenId.DockMenu,"Amsterdam public dock options");
  var menu=s.Pending.MenuOptions!.ToArray();
  Console.WriteLine($"Dock options [{string.Join(", ",menu.Select(x=>x.Index+":"+x.Text))}]; captain-context maximum excluding protagonist {max}, candidates {eligible.Count}, force exists {proxy.PlayerForceExists}, deposit independently affordable {proxy.CanAffordDeposit}.");
  Check(!menu.Any(m=>m.Index==3)&&eligible.Count==0&&max==117,"Formation unavailable; no candidate at 150");
  Check(w.WorldTick==t&&force.TreasuryGold==funds&&w.FlagshipCabinPersonIds.SequenceEqual(initialCabins),"Read-only actions never changed date, cash, or cabin assignments");
  Console.WriteLine("PASS natural Amsterdam: no valid captain, no publicly offered formation; no ship purchased or fleet formed.");
  return;
}
if(sellIron||keepIron)
{
    Check(w.WorldTick==913&&force.TreasuryGold==44678 && Cargo()=="94,94", "True shared Amsterdam state");
    int oldCount=s.PlayedEvents.Count;
    Send(new EnterFacility(1)); Dialogs();
    Check(s.Pending.Screen==ScreenId.TradeMenu,"Amsterdam public trade menu");
    Send(new SelectTradeMenu(0)); Dialogs();
    Check(s.Pending.Screen==ScreenId.TradeMenu&&s.DialogLog.TakeLast(2).Any(x=>x.Text.Contains("先與王宮簽完合約")), "Zero-share rejection");
    Check(w.WorldTick==913&&force.TreasuryGold==44678,"Blocked market did not settle");
    Send(new SelectTradeMenu(3));Dialogs();
    Send(new EnterFacility(6));Dialogs();
    Console.WriteLine($"Amsterdam palace {s.Pending.Screen} {string.Join(" | ",s.Pending.MenuOptions?.Select(x=>x.Index+":"+x.Text)??[])}");
    Send(new ChooseMenuItem(0));Dialogs();
    Check(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step>0,"Public minimum contract quoted");
    uint contract=(uint)s.Pending.Step;
    Send(new CommercialInvest((int)contract));Dialogs();
    Check(force.TreasuryGold==44678-contract&&w.WorldTick==961,"Same-branch real one-bag contract");
    int ownShare=w.Towns[2].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>(int)x.SharePercent);
    Console.WriteLine($"Amsterdam legal contract {contract} at {w.WorldTick}, own market share {ownShare}, cash {force.TreasuryGold}");
    Check(ownShare==1,"One-bag contract actual share");
    Send(new ChooseMenuItem(7));Dialogs();
    Send(new EnterFacility(1));Dialogs();
    Send(new SelectTradeMenu(0));Dialogs();
    uint settledContract=force.TreasuryGold;
    Check(s.Pending.Screen==ScreenId.TradingView,"Amsterdam public trading view");
    for(int j=ship.CargoSlots.Length-1;j>=0;j--)
        if(ship.CargoSlots[j].CommodityId==94){Send(new MoveCargoToSell(0,j));Dialogs();}
    var quote=s.Screen.Trading!;
    Console.WriteLine($"Amsterdam two iron quotes: [ {string.Join(", ",quote.SellSlots.Where(x=>x.CommodityId==94).Select(x=>x.SellPrice))} ]; total {quote.TotalIncome}, projected funds {quote.GoldAfterSettlement}; cash still {force.TreasuryGold} t{w.WorldTick}.");
    Check(quote.SellSlots.Count(x=>x.CommodityId==94)==2 && quote.TotalIncome>0 && quote.TotalExpense==0 &&
        force.TreasuryGold==settledContract&&w.WorldTick==961,"Two iron units in sale cart, not yet income");
    if(sellIron){Send(new ConfirmTrade());Dialogs();Yes();}
    else{Send(new CancelTrade());Dialogs();}
    if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Dialogs();}
    Check(s.PlayedEvents.Contains(138)&&s.PlayedEvents.Count(x=>x==138)==1&&s.PlayedEvents.Contains(46)&&
        !s.PlayedEvents.Contains(48) && (w.Items[181].Flags&4)==0 &&
        (sellIron?Cargo()==""&&force.TreasuryGold==settledContract+quote.TotalIncome&&w.WorldTick==1009:
        Cargo()=="94,94"&&force.TreasuryGold==settledContract&&w.WorldTick==961),"Cash and E138 completion depend only on confirmed transaction");
    Console.WriteLine($"PASS Amsterdam sell={sellIron} t{w.WorldTick}, cash {force.TreasuryGold}, iron {Cargo()}, E138 retained, #181 absent; new events {string.Join(',',s.PlayedEvents.Skip(oldCount))}");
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
   if(towProbe) ProbeFirstTow();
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

void ProbeFirstTow()
{
    Check(s.Pending.Screen==ScreenId.NavalBattleView && w.WorldTick==500,"Normal first battle, not a terminal fixture");
    if(gerhardt)
    {
        int source=Array.IndexOf(w.FlagshipCabinPersonIds,(byte)19);
        int room=Array.FindIndex(ship.RoomTypes.ToArray(), room=>room==7);
        Console.WriteLine($"DECK before: Gerhardt source {source}, sailor room {room}, cabins {string.Join(',',w.FlagshipCabinPersonIds)}");
        Check(room>=0,"Public sailor room exists");
        Send(new OpenDeck()); Dialogs();
        if(source>=0 && source!=room)
        {
            Send(new DeckOp(DeckOpKind.Slot,source)); Dialogs();
            Send(new DeckOp(DeckOpKind.Slot,room)); Dialogs();
        }
        else if(source<0)
        {
            Send(new DeckOp(DeckOpKind.Slot,room)); Dialogs();
            Check(s.Screen.Panel is RecommendPanel,"Sailor-room recommendation");
            var panel=(RecommendPanel)s.Screen.Panel!;
            int idx=Array.FindIndex(panel.Candidates.ToArray(), c=>c.PersonId==19);
            Check(idx>=0,"Gerhardt openly eligible for sailor room");
            Send(new PanelOp(PanelOpKind.Pick,idx)); Dialogs();
        }
        Send(new DeckOp(DeckOpKind.Leave)); Dialogs();
        Check(w.FlagshipCabinPersonIds[room]==19 && s.Pending.Screen==ScreenId.NavalBattleView && w.WorldTick==500,
            "Gerhardt assigned with no clock or battle advance");
        Console.WriteLine($"DECK after: {string.Join(',',w.FlagshipCabinPersonIds)}");
    }
    var start=s.Screen.NavalBattle!;
    var own=start.Ships.Single(q=>q.FleetId==w.PlayerFleetId&&q.ShipSlot==0);
    var rival=start.Ships.Where(q=>q.Side!=own.Side).OrderBy(q=>Math.Pow(q.FineX-own.FineX,2)+Math.Pow(q.FineY-own.FineY,2)).FirstOrDefault();
    int scansBefore=s.EventScans.Count, playedBefore=s.PlayedEvents.Count, frames=0;
    uint goldBefore=force.TreasuryGold;
    void Status(string when)
    {
        var rows=s.Screen.NavalBattle?.Ships.Select(q=>$"{q.MobileSlot}/{q.FleetId}/{q.ShipSlot}:{q.Name} dur{q.Durability} crew{q.SailorCount} state{q.BattleState} x/y{q.FineX}/{q.FineY} h{q.Heading}")??[];
        Console.WriteLine($"{when} t{w.WorldTick} frames {frames} {s.Pending.Screen}; funds {force.TreasuryGold}; {string.Join(" | ",rows)}");
    }
    Status("START");
    if(rival is null){ Console.WriteLine("STOP no opposing ship in view at battle entry"); return; }
    while(s.Pending.Screen==ScreenId.NavalBattleView && frames<240)
    {
        var boats=s.Screen.NavalBattle!.Ships;
        var me=boats.SingleOrDefault(q=>q.MobileSlot==own.MobileSlot);
        var them=boats.SingleOrDefault(q=>q.MobileSlot==rival.MobileSlot);
        if(me is null||them is null||me.Durability<=own.Durability/2||me.SailorCount<=own.SailorCount/2) break;
        int heading=(int)Math.Round(Math.Atan2(them.FineX-me.FineX,-(them.FineY-me.FineY))*128/Math.PI)&255;
        Send(new SailStep(1,Heading:heading,BattleFrames:1)); Dialogs();
        frames++;
        if(frames%60==0)Status("CHECK");
    }
    Status("STOP");
    int towed=w.Ships.Skip(8).Take(92).Count(h=>h.ShipTypeId!=40&&(h.EquipmentFlags&32768)!=0);
    Check(frames==118 && w.WorldTick==540 && s.Pending.Screen==ScreenId.NavalBattleView &&
        s.Screen.NavalBattle!.Ships.Single(q=>q.MobileSlot==own.MobileSlot) is {Durability:60,SailorCount:7} &&
        !s.EventScans.Skip(scansBefore).Any(k=>k.Kind==2) && towed==0 && force.TreasuryGold==44678,
        "Recorded first battle safety stop, no settlement, tow, or cash");
    Check(s.Screen.NavalBattle!.Ships.Where(q=>q.Side!=own.Side).OrderBy(q=>q.MobileSlot).Select(q=>q.SailorCount).SequenceEqual(gerhardt?new[]{10,21,10}:new[]{14,21,15}), "Observed opponent crew differences");
    Console.WriteLine($"PASS genuine first E31 battle stop: towed={towed}; no shipyard visited, no sale, no result.");
    Console.WriteLine($"Results {string.Join(';',s.EventScans.Skip(scansBefore).Where(k=>k.Kind==2).Select(k=>$"{k.W1}/{k.W2}/{k.W3}/{k.W4}"))}; events {string.Join(',',s.PlayedEvents.Skip(playedBefore))}; cash delta {(long)force.TreasuryGold-goldBefore}; ship slots {string.Join(',',f.ShipInstanceIds)}; {s.Pending.Text}; {string.Join(" | ",s.DialogLog.TakeLast(8).Select(q=>q.Text))}");
}
