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
Send(new ChooseMenuItem(1));Send(new ChooseMenuItem(2));Send(new ChooseMenuItem(0));
Dialogs(true);
var w=s.World; var f=w.Fleets[w.PlayerFleetId]; var ship=w.Ships[f.ShipInstanceIds[0]]; var force=w.Forces[w.PlayerForceId];
Console.WriteLine($"Title Hero {w.ProtagonistId}, port {f.CurrentTownId}, events {string.Join(',',s.PlayedEvents)}, {force.TreasuryGold} gold, crew {ship.SailorCount}, N.Sea influence {force.SeaAreaInfluence[0]}");
Check(w.ProtagonistId==2 && f.CurrentTownId==2 && force.TreasuryGold==35000 && ship.SailorCount==16,"Li Lu Yi in Amsterdam");
Send(new EnterFacility(1)); Dialogs(true);
Send(new SelectTradeMenu(0)); Dialogs(true);
Check(s.Pending.Screen==ScreenId.TradingView && s.Screen.Trading?.Offers.Any(o=>o.CommodityId==35)==false,"ordinary market, no wine");
Console.WriteLine($"Normal market {s.Pending.Screen}; {string.Join(";",s.Screen.Trading?.Offers.Select(o=>$"{o.CommodityId}:{o.Price}/{o.Remaining}")??[])}");

if(!args.Contains("london"))return;
Send(new CancelTrade());Dialogs();
Send(new SelectTradeMenu(3));Dialogs();
Check(Hop(0,"倫敦",new[]{(20712,4088),(20712,3992),(20472,3992),(20216,4280),(20136,4280)}),"actually docked London");
if(s.Pending.Screen==ScreenId.EventChoiceMenu && s.Pending.MenuOptions?.Any(x=>x.Text=="就算沒聽過，也明白吧。") == true){Send(new ChooseMenuItem(1));Dialogs();}
Console.WriteLine($"London E28 {s.PlayedEvents.Contains(28)}; flag28 {((w.EventFlags[0]>>28)&1)}, material #181 {(w.Items[181].Flags&4)!=0}; {s.Pending.Screen} {s.Pending.Text}; public dialogue {string.Join(" | ",s.DialogLog.TakeLast(6).Select(l=>l.Text))}");
Check(w.WorldTick==230 && !s.PlayedEvents.Contains(28) && (w.Items[181].Flags&4)==0 &&
      force.TreasuryGold==34900,"first arrival tutorial did not trigger E28");
if(!args.Contains("revisit"))return;
var before=s.EventScans.Count;
Send(new EnterFacility(5));Dialogs(true);Send(new SelectGuildMenu(5));Dialogs(true);
Check(w.WorldTick==230 && force.TreasuryGold==34900 && s.PlayedEvents.Contains(28) &&
      s.EventScans.Skip(before).Any(x=>x.Kind==5&&x.W1==0) && (w.Items[181].Flags&4)==0 &&
      s.Pending.Screen==ScreenId.TownSceneView,"E28 on guild-to-street, no second docking");
Console.WriteLine("E28 triggered at London by leaving the guild on the same tick; no material yet.");
Check(Hop(2,"阿姆斯特丹",new[]{(20216,4280),(20472,3992),(20712,3992),(20712,4088),(20680,4120)}),"actually returned to Amsterdam");
Send(new EnterFacility(4));Dialogs(true);
if(s.Pending.Screen==ScreenId.TavernMenu){Send(new SelectTavernMenu(4));Dialogs(true);}
if(s.Pending.Screen==ScreenId.TownSceneView){Send(new EnterFacility(4));Dialogs(true);}
Console.WriteLine($"Amsterdam E132 {s.PlayedEvents.Contains(132)} #181 {(w.Items[181].Flags&4)!=0}, {w.WorldTick}, {force.TreasuryGold}");
Check(w.WorldTick==574 && s.PlayedEvents.Contains(132) && (w.Items[181].Flags&4)!=0 && force.TreasuryGold==34890 && ship.SailorCount==16, "Public London-to-Amsterdam first material");
bool genoa=args.Contains("genoa");
if(!args.Contains("wine")&&!genoa)return;
if(s.Pending.Screen==ScreenId.TavernMenu){Send(new SelectTavernMenu(4));Dialogs(true);}
bool giftRoute=!genoa&&args.Contains("wine")&&args.Contains("mary");
if(giftRoute){
  Check(w.WorldTick==574&&!Gift()&&!Map(),"first Amsterdam opportunity");
  uint g0=force.TreasuryGold;
  Send(new EnterFacility(5));Dialogs();Send(new SelectGuildMenu(0));Dialogs();
  Check(s.Pending.ItemIds?.Contains(128)==true,"public Amsterdam #128 stock");
  Send(new SelectItemSlot(128));Dialogs();Send(new ConfirmItemInfo());Dialogs();Yes();
  Check(Gift()&&!Map()&&w.WorldTick==574&&g0-force.TreasuryGold==1500,"only #128 purchased for 1500, no time or map");
  Console.WriteLine($"Amsterdam bought Mary's glass beads t{w.WorldTick}, 1500 gold; no map acquired.");
  if(s.Pending.Screen==ScreenId.ItemSelectView){Send(new CancelItemSelect());Dialogs();}
  Check(s.Pending.Screen==ScreenId.GuildMenu,"guild after purchase");
  var back=s.Pending.MenuOptions?.FirstOrDefault(x=>x.Text.Contains("離開"));
  Check(back is not null,"leave guild option");
  Send(new SelectGuildMenu(back!.Index));Dialogs();
}
Check(Hop(4,"南特",new[]{(20712,4088),(20712,3992),(20472,3992),(20216,4280),(20056,4408),(19768,4456),(19448,4488),(19448,4696),(19864,4936)}),"actually docked Nantes");
Check(w.WorldTick==(giftRoute?1701u:1700u)&&force.TreasuryGold==(giftRoute?33368u:34868u),"same Nantes starting state");
if(genoa){
Check(Hop(11,"里斯本",new[]{(18888,5144),(18888,5768),(19016,5752)}),"real Genoa route port");
if(s.Pending.Screen==ScreenId.EventChoiceMenu){
 var choice=s.Pending.MenuOptions?.SingleOrDefault(q=>q.Enabled&&q.Text.Contains("不要捉弄人"));
 Check(choice is not null,"Lisbon public E77 choice"); Send(new ChooseMenuItem(choice!.Index));Dialogs();Console.WriteLine($"Lisbon branch {s.Pending.Screen} {s.Pending.Text}, events {string.Join(',',s.PlayedEvents)}");}
Check(Hop(13,"塞爾維亞",new[]{(18952,5800),(18952,5912),(19304,5976)}),"real Genoa route port");
Check(Hop(12,"休達",new[]{(19248,6016),(19336,6016),(19384,6040)}),"real Genoa route port");
Check(Hop(27,"阿爾及爾",new[]{(20328,5896)}),"real Genoa route port");
Check(Hop(15,"熱那亞",new[]{(21016,5096)}),"real Genoa route port");
Send(new EnterFacility(4));Dialogs(true);
Console.WriteLine($"Genoa E167 {s.PlayedEvents.Contains(167)}, crew #9 force {w.Persons[9].ForceId}, tick {w.WorldTick}, gold {force.TreasuryGold}, UI {s.Pending.Screen}: {string.Join(" | ",s.DialogLog.TakeLast(5).Select(l=>l.Text))}");
Check(w.WorldTick==2895 && s.PlayedEvents.Contains(167) && w.Persons[9].ForceId==w.PlayerForceId && (w.Items[181].Flags&4)!=0 && force.TreasuryGold==34720, "Genoa continuous crew milestone");
 return;
}
var port=w.Towns[4];
Console.WriteLine($"Nantes before: share {string.Join(';',port.ForceShares.Select(q=>$"{q.ForceId}:{q.SharePercent}"))}, influence {force.SeaAreaInfluence[0]}, free active cargo {ship.RoomTypes.Count(x=>x==10)}");
Send(new EnterFacility(7));Dialogs(true);
Send(new ChooseMenuItem(0));Dialogs(true);
Console.WriteLine($"Nantes contract: {s.Pending.Kind} step {s.Pending.Step} max {s.Pending.MaxAmount}");
if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step!=1050)throw new Exception("Contract quote changed");
Send(new CommercialInvest(8400));Dialogs(true);Send(new ChooseMenuItem(7));Dialogs(true);
Send(new EnterFacility(1));Dialogs(true);Send(new SelectTradeMenu(0));Dialogs(true);
var offer=s.Screen.Trading?.Offers.FirstOrDefault(o=>o.CommodityId==35);
Console.WriteLine($"Nantes now share {port.ForceShares.First(x=>x.ForceId==w.PlayerForceId).SharePercent}, influence {force.SeaAreaInfluence[0]}, wine quote {offer?.Price}/{offer?.Remaining} at {w.WorldTick}, cash {force.TreasuryGold}");
Check(offer?.Price==(giftRoute?460:465)&&offer.Remaining==2&&force.SeaAreaInfluence[0]==85,"normal, two wine offers after contract");
for(int i=0;i<2;i++){Send(new BuySpecialty(offer!.OfferRow));Dialogs(true);}
Send(new ConfirmTrade());Dialogs();Yes();
Console.WriteLine($"Nantes bought wine: {ship.CargoSlots.Count(x=>x.CommodityId==35)} at {w.WorldTick}, cash {force.TreasuryGold}");
Check(w.WorldTick==(giftRoute?1797u:1796u)&&force.TreasuryGold==(giftRoute?24048u:25538u)&&ship.CargoSlots.Count(c=>c.CommodityId==35)==2&&(w.Items[181].Flags&4)!=0&&(w.Items[174].Flags&4)==0,"same campaign bought wine; no second material");
if(!giftRoute)return;
Check(ship.CargoSlots.Count(x=>x.CommodityId==35)==2&&Gift()&&!Map(),"actual two wine holds; beads still carried");
if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Dialogs();}
Check(Hop(0,"倫敦",new[]{(19448,4696),(19448,4488),(19768,4456),(20056,4408),(20216,4280),(20136,4280)}),"actually docked London on return");
Check(w.WorldTick==2292&&force.TreasuryGold==23968&&ship.Water==36&&ship.Food==33&&ship.SailorCount==16&&f.Fatigue==20&&force.SeaAreaInfluence[0]==85&&w.Persons[215].TalkMark==0&&!s.PlayedEvents.Contains(287)&&!s.PlayedEvents.Contains(290),"first real London gift opportunity, no 700");
uint entryTick=w.WorldTick, entryGold=force.TreasuryGold;
int giftDialogStart=s.DialogLog.Count;
Send(new EnterFacility(4));Dialogs();
bool gifted=false;
for(int j=0;j<2&&!gifted;j++){
  uint beforeRound=force.TreasuryGold;
  Send(new SelectTavernMenu(0));Dialogs();
  Check(beforeRound-force.TreasuryGold==5,"first cup cost five gold");
  Check(s.Pending.MsgId==64,"public second cup prompt");Yes();
  Check(beforeRound-force.TreasuryGold==15,"second cup adds ten gold");
  Console.WriteLine($"Public visit drinks round {j+1}: 5 + 10 gold (one menu action, one accepted second drink).");
  if(s.Pending.MsgId==991){gifted=true;Yes();}
}
var drinks=s.DialogLog.Skip(giftDialogStart).ToArray();
Check(drinks.Count(x=>x.MsgId==58)==2&&drinks.Count(x=>x.MsgId==64&&x.Answer==true)==2&&
      drinks.Count(x=>x.MsgId==66)==2&&drinks.Count(x=>x.MsgId==991&&x.Answer==true)==1&&entryGold-force.TreasuryGold==30,
      "two rounds, four drinks and exactly one gift confirmation");
Check(gifted&&!Gift()&&!Map()&&w.Persons[215].TalkMark==2&&w.WorldTick==entryTick&&
      s.PlayedEvents.Contains(132)&&!s.PlayedEvents.Contains(287)&&!s.PlayedEvents.Contains(290)&&
      (w.Items[181].Flags&4)!=0&&(w.Items[174].Flags&4)==0&&ship.CargoSlots.Count(x=>x.CommodityId==35)==2,
      "gift completed without 700 or touching wine/maps");
Console.WriteLine($"PASS Mary publicly accepted glass beads; London t{entryTick}->{w.WorldTick}, gold {entryGold}->{force.TreasuryGold}, North influence {force.SeaAreaInfluence[0]}, #181/two wines retained, no E287/E290 or #174. {string.Join(" | ",s.DialogLog.TakeLast(6).Select(x=>x.Text))}");
if(args.Contains("london-market"))
{
  uint marketTick=w.WorldTick, marketGold=force.TreasuryGold;
  Check(marketTick==2292&&marketGold==23938&&force.SeaAreaInfluence[0]==85&&ship.CargoSlots.Count(x=>x.CommodityId==35)==2&&!Map()&&w.Persons[215].TalkMark==2,"Same London campaign; two task wines protected");
  if(s.Pending.Screen==ScreenId.TavernMenu){Send(new SelectTavernMenu(4));Dialogs();}
  Check(s.Pending.Screen==ScreenId.TownSceneView,"Public London street");
  var openTown=s.Screen.TownInfo!;
  int? visibleShare=openTown.TopForces.FirstOrDefault(x=>x.IsPlayerForce)?.SharePercent;
  int actual=w.Towns[0].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>(int)x.SharePercent);
  int holds=ship.RoomTypes.Count(x=>x==10);
  Console.WriteLine($"LONDON public market {openTown.FacilityOpen[1]}, displayed own holding {visibleShare?.ToString()??"no row"}, two wines / {holds} active holds; t{marketTick}, cash {marketGold}.");
  Check(openTown.FacilityOpen[1]&&holds==2&&actual==0,"No share and no hold to spare");
  Send(new EnterFacility(1));Dialogs();
  Check(s.Pending.Screen==ScreenId.TradeMenu,"London public trade entrance");
  int shown=s.DialogLog.Count;
  Send(new SelectTradeMenu(0));Dialogs();
  var denial=s.DialogLog.Skip(shown).ToArray();
  Check(s.Pending.Screen==ScreenId.TradeMenu&&denial.Any(x=>x.Text.Contains("先與王宮簽完合約")), "No London market rights");
  Console.WriteLine($"Trade refused: {string.Join(" | ",denial.Select(x=>x.Text))}; no inventory/price exposed.");
  Send(new SelectTradeMenu(3));Dialogs();
  Send(new EnterFacility(6));Dialogs();
  Check(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions!.Any(x=>x.Index==0),"Public contract eligibility menus");
  int audience=s.DialogLog.Count;
  Send(new ChooseMenuItem(0));Dialogs();
  var reply=s.DialogLog.Skip(audience).ToArray();
  Console.WriteLine($"London contract request: {s.Pending.Kind}/{s.Pending.Screen}, step {s.Pending.Step}; {string.Join(" | ",reply.Select(x=>x.Text))}; no payment.");
  Check(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.Step==0&&reply.Any(x=>x.Text.Contains("克利福德軍")&&x.Text.Contains("獨佔合約")),"Clifford monopoly explicitly prevents a London contract");
  Check(w.WorldTick==marketTick&&force.TreasuryGold==marketGold&&ship.CargoSlots.Count(x=>x.CommodityId==35)==2&&
        force.SeaAreaInfluence[0]==85&&!Map()&&!s.PlayedEvents.Contains(290),"No market, contract or story advance");
  Console.WriteLine("PASS fixed London market denial: no lawful London cargo staged, no departure or new map, no profit inferred.");
}
bool Gift()=>(w.Items[128].Flags&4)!=0;
bool Map()=>(w.Items[162].Flags&4)!=0;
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
