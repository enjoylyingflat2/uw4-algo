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
if(args.Length==2&&(args[1] is "hangzhou-e108" or "hangzhou-truce-preview"))
{
  Check(w.WorldTick==662&&f.CurrentTownId==54&&s.PlayedEvents.Contains(142),"true Hangzhou");
  if(args[1]=="hangzhou-truce-preview")
  {
    uint cash=force.TreasuryGold; var diplomacy=force.DiplomaticStates[17];
    Send(new OpenDeck());Dialogs();var deck=s.Screen.Panel as DeckPanel??throw new Exception("No public deck");
    var room=deck.Slots.FirstOrDefault(z=>z.RoomType==6);
    Check(room is {Slot:15},"same public diplomatic room");
    if(room is null)throw new Exception("No diplomatic room.");
    Console.WriteLine($"Diplomatic room slot {room.Slot}, label {room.RoomName}, occupant {room.PersonId}");
    Send(new DeckOp(DeckOpKind.Slot,room.Slot));Dialogs();
    var rec=s.Screen.Panel as RecommendPanel??throw new Exception("No public recommendation");
    Console.WriteLine($"public recommendation: threshold {rec.Threshold}, count {rec.Candidates.Count}; {string.Join(';',rec.Candidates)}");
    int idx=Array.FindIndex(rec.Candidates.ToArray(), x=>x.PersonId==13&&!x.Assigned&&x.Value>=120);
    Check(idx>=0,"free public candidate");
    Send(new PanelOp(PanelOpKind.Pick,idx));Dialogs();Send(new DeckOp(DeckOpKind.Leave));Dialogs();
    Send(new EnterFacility(5));Dialogs();Check(s.Pending.Screen==ScreenId.GuildMenu,"live guild");
    Console.WriteLine("GUILD "+string.Join(" | ",s.Pending.MenuOptions!.Select(x=>x.Text)));
    {
      Check(s.Pending.MenuOptions!.Any(x=>x.Index==2),"public letter entry");
      Send(new SelectGuildMenu(2));Dialogs();Console.WriteLine("LETTER "+string.Join(" | ",s.Pending.MenuOptions?.Select(x=>x.Text)??Array.Empty<string>()));
      {
         Check(s.Pending.MenuOptions?.Any(x=>x.Index==3&&x.Text=="停戰")==true,"public truce option");
         Send(new ChooseMenuItem(3));Dialogs();Console.WriteLine("RECIPIENTS "+string.Join(" | ",s.Pending.MenuOptions?.Select(x=>x.Text)??Array.Empty<string>()));
         Check(s.Pending.MenuOptions?.Select(x=>x.Text).SequenceEqual(new[]{"來島家"})==true,"Kushima as the only visible recipient");
         var cancel=s.Submit(new ChooseMenuItem(-1)); Console.WriteLine($"Cancel accepted {cancel.Accepted} {cancel.Reason}"); Check(cancel.Accepted,"public cancellation");Dialogs();
      }
      if(s.Pending.Screen==ScreenId.LetterMenu){Send(new ChooseMenuItem(6));Dialogs();}
    }
    Check(w.WorldTick==662&&force.TreasuryGold==cash&&w.FlagshipCabinPersonIds[room.Slot]==13&&force.DiplomaticStates[17]==diplomacy&&diplomacy==2&&(w.Items[186].Flags&4)==0,"one assignment, no payment");
    return;
  }
  uint money=force.TreasuryGold;
  Send(new OpenRouteMap());Dialogs();
  if(s.Screen.RouteMap?.AreaId!=5){Send(new SwitchRouteMapArea(5));Dialogs();}
  var ids=s.Screen.RouteMap!.Frame!.ForceBarIds.ToArray();
  Console.WriteLine($"Public force-bar ids {string.Join(',',ids)}");
  Check(ids.SequenceEqual(new[]{17,3}),"regional bar order must show rival ahead");
  foreach(int id in ids.Distinct().Where(i=>i==3||i==17))
  {
    Send(new SelectRouteMapForce(id));Dialogs();var q=s.Screen.RouteMap!.Frame!.ForceInfo!;
    Console.WriteLine($"Force {id}, intel {q.IntelLevel}; "+(id==3||q.IntelLevel>0?$"public region score {q.AreaInfluence}, relation {q.RelationText}":"score and diplomacy not rendered"));
    Check(id==17?q.AreaInfluence==428&&q.IntelLevel==1&&q.RelationText=="交戰中":q.AreaInfluence==175,"unexpected public rival relationship or influence");
    Send(new CloseRouteMapForceInfo());Dialogs();
  }
  Send(new CloseRouteMap());Dialogs();
  int n=s.EventScans.Count;
  Send(new EnterFacility(5));Dialogs();
  Console.WriteLine($"Hangzhou t{w.WorldTick}, gold {money}->{force.TreasuryGold}; guild {s.Pending.Screen}, E108 played {s.PlayedEvents.Contains(108)}, #186 {(w.Items[186].Flags&4)!=0}; scans {string.Join(';',s.EventScans.Skip(n).Select(q=>$"{q.Kind}/{q.W1}/{q.W2}"))}");
  Check(w.WorldTick==662&&money==39196&&money==force.TreasuryGold&&s.Pending.Screen==ScreenId.GuildMenu&&!s.PlayedEvents.Contains(108)&&(w.Items[186].Flags&4)==0,"same free public facility and no #186");
  return;
}
if(!Hop(55,"泉州",new[]{(33560,6600),(33656,6600),(33656,6808),(33320,7176)}))return;
if(!Hop(49,"馬尼拉",new[]{(33288,7288),(33272,8392),(33416,8392)}))return;
int scan=s.EventScans.Count;
Send(new EnterFacility(0));Dialogs(true);
Console.WriteLine($"Indochina E141 {s.PlayedEvents.Contains(141)}, flag4 {w.EventFlags[0]&16}, UI {s.Pending.Screen}, scans {string.Join(';',s.EventScans.Skip(scan).Select(q=>$"{q.Kind}/{q.W1}/{q.W2}"))}, {string.Join(" | ",s.DialogLog.TakeLast(5).Select(l=>l.Text))}");
if(!s.PlayedEvents.Contains(141) && s.Pending.Screen==ScreenId.TownSceneView){Send(new EnterFacility(0));Dialogs(true);Console.WriteLine($"Second documented entry E141 {s.PlayedEvents.Contains(141)}, flag4 {w.EventFlags[0]&16}, events {string.Join(',',s.PlayedEvents)}, UI {s.Pending.Screen}; {string.Join(" | ",s.DialogLog.TakeLast(5).Select(l=>l.Text))}");}
bool MainFleet(int person)=>w.Persons[person].ForceId==w.PlayerForceId&&!w.Fleets.Where((x,i)=>i!=w.PlayerFleetId).Any(x=>(x.NavigationFlags&1)==0&&x.CommanderPersonId==person);
Check(w.WorldTick==1354&&f.CurrentTownId==49&&s.PlayedEvents.Contains(141)&&s.PlayedEvents.Contains(142)&&MainFleet(28),"same confirmed Manila E141");
Check(MainFleet(14)&&!MainFleet(25)&&(w.Items[178].Flags&4)==0,"James present and no Sevi/material at start");
if(args.Length==1){Console.WriteLine("PASS original Manila t1354 E141/E142, #28 retained, E134/#178 absent.");return;}
Check(args.Length==2&&args[1] is "calicut-sevi" or "basra-al" or "basra-al-e40-accept" or "osaka-sakura" or "basra-al-muscat-refit" or "hormuz-public-ui" or "basra-public-ui" or "basra-return56" or "basra-return-shares" or "malacca-control" or "malacca-contract" or "jakarta69" or "calicut-map-buy" or "calicut-map-cancel" or "calicut-socotra" or "socotra-accept" or "socotra-reject","known continuation mode");
if(s.Pending.Screen==ScreenId.PlazaMenu){Send(new LeaveFacility());Dialogs();}
if(args[1]=="osaka-sakura")
{
 Check(w.WorldTick==1354&&force.TreasuryGold==38974&&w.Persons[231].TalkMark==0&&
       !s.PlayedEvents.Contains(278)&&(w.Items[179].Flags&4)==0,"fixed real Manila anchor before the failed Osaka approach");
 bool arrived=Hop(55,"泉州",new[]{(33272,8392),(33288,7288),(33320,7176)},true);
 var sea=s.Screen.Ocean;
 Check(!arrived&&s.Pending.Screen==ScreenId.OceanSceneView&&sea?.FleetX==33286&&sea.FleetY==7459&&
       w.WorldTick==2640&&f.CurrentTownId==49&&(f.NavigationFlags&8)!=0&&
       ship.Water==9&&ship.Food==0&&ship.SailorCount==57&&f.Fatigue==35&&force.TreasuryGold==38772&&
       s.PlayedEvents.Contains(141)&&MainFleet(28)&&w.Persons[231].TalkMark==0&&!s.PlayedEvents.Contains(278)&&
       (w.Items[179].Flags&4)==0,"first verified halt offshore before Quanzhou, no Sakura, E278 or #179");
 Console.WriteLine("PASS fixed Osaka-approach negative: t2640 still offshore, no Quanzhou, Sakura, E278 or #179; not a verified Osaka route.");
 return;
}
uint baseGold=force.TreasuryGold;
Console.WriteLine($"Continuation starts t{w.WorldTick}, public gold {s.Screen.TownInfo?.TreasuryGold}; W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}; fatigue {f.Fatigue}.");
if(!Hop(48,"汶萊",new[]{(33208,8488),(32440,9656)},true))return;
if(args[1]=="jakarta69")
{
 Check(w.WorldTick==1766&&f.CurrentTownId==48&&force.TreasuryGold==38772&&(w.Items[168].Flags&4)==0,"real Brunei anchor");
 Send(new OpenRouteMap());Dialogs();Send(new SwitchRouteMapArea(4));Dialogs();
 var chart=s.Screen.RouteMap!;
 var frame=chart.Frame!;
 var r=frame.Routes.SingleOrDefault(l=>l.RouteId==69);
 bool Visible((int X,int Y) p)=>p.X is >=16 and <624&&p.Y is >=64 and <464&&
     !frame.Fog.Any(a=>p.X>=a.X&&p.X<a.X+a.W&&p.Y>=a.Y&&p.Y<a.Y+a.H);
 bool seen=r is {Points.Count:4}&&r.Points.All(Visible);
 Console.WriteLine($"JAKARTA69 public visible={seen}, chart {chart.AreaName}, points={string.Join(";",r?.Points??Array.Empty<(int,int)>())}; branches={string.Join(",",frame.Routes.Select(r=>r.RouteId))}.");
 Send(new CloseRouteMap());Dialogs();
 Check(w.WorldTick==1766&&force.TreasuryGold==38772,"read-only map check");
 Check(seen,"route 69 and all chart points are public");
 var via=r!.Points.Skip(1).Select(p=>
        (X:chart.Left+(int)Math.Round((p.X-16+0.5)*chart.Width/608),
         Y:chart.Top+(int)Math.Round((p.Y-64+0.5)*chart.Height/400))).ToArray();
 int leg=0;uint bestAt=1766;double best=double.MaxValue;
 bool arrived=Hop(50,"雅加達",via,continuation:true,stop:v=>{
     var p=via[leg];if(leg<via.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8){p=via[++leg];best=double.MaxValue;}
     double d=Math.Sqrt(Math.Pow(p.X-v.FleetX,2)+Math.Pow(p.Y-v.FleetY,2));
     if(d+16<best){best=d;bestAt=w.WorldTick;}
     return w.WorldTick-bestAt>=96||w.WorldTick-1766>960||v.Water<25||v.Food<25;
 });
 Check(!arrived&&w.WorldTick==2351&&ship.Water==81&&ship.Food==83&&ship.SailorCount==57&&f.Fatigue==16&&force.TreasuryGold==38594&&(w.Items[168].Flags&4)==0, "fixed public Jakarta attempt safely stopped offshore; no map obtained");
 Console.WriteLine("PASS known Jakarta route-69 stop, not a port closure or proof.");
 return;
}
if(!Hop(47,"麻六甲",new[]{(32152,9688),(31720,10024),(31400,9832),(31320,9736)},true))return;
if(args[1] is "malacca-control" or "malacca-contract")
{
 bool buy=args[1]=="malacca-contract";
 int shares()=>w.Towns[47].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent);
 Check(w.WorldTick==2329&&force.TreasuryGold==38594&&f.CurrentTownId==47&&(w.Items[178].Flags&4)==0,"same live Malacca anchor");
 Console.WriteLine($"Initial {s.Pending.Screen}, facilities {string.Join(",",s.Screen.TownInfo!.FacilityOpen.Select((x,i)=>x?i:-1).Where(i=>i>=0))}, own {shares()}, regional {force.SeaAreaInfluence[4]}");
 int facility=s.Screen.TownInfo!.FacilityOpen[7]?7:6;
 Send(new EnterFacility(facility)); Dialogs();
 Console.WriteLine($"Contract facility {facility}: {s.Pending.Screen} {s.Pending.Text}");
 Check(s.Pending.Screen==ScreenId.PalaceMenu,"public palace menu");
 Send(new ChooseMenuItem(0)); Dialogs();
 var pad=s.Screen.InvestmentPad;
 Console.WriteLine($"Contract quote: {s.Pending.Screen}, minimum {pad?.MinAmount}, step {pad?.Step}, max {pad?.MaxAmount}; {string.Join(" | ",s.DialogLog.TakeLast(3).Select(x=>x.Text))}");
 if(pad!=null) { Send(new CommercialInvest(buy?pad.MinAmount:0)); Dialogs(); }
 if(s.Pending.Screen==ScreenId.PalaceMenu){Send(new ChooseMenuItem(7));Dialogs();}
 for(int j=0;j<2 && s.Pending.Screen==ScreenId.TownSceneView;j++) { Send(new EnterFacility(1)); Dialogs(); Console.WriteLine($"Market entry {j+1}: {s.Pending.Screen} {s.Pending.Text}"); if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(0));Dialogs();Console.WriteLine($"Market buy list: {s.Pending.Screen} {s.Pending.Text}");} }
 Check(pad is {MinAmount:1450,Step:1450,MaxAmount:29000}&&w.WorldTick==(buy?2377:2329)&&force.TreasuryGold==(buy?37144:38594)&&shares()==(buy?1:0)&&force.SeaAreaInfluence[4]==(buy?3:0),"contract branch exact public cost and benefit");
 Console.WriteLine($"Result t{w.WorldTick}, cash {force.TreasuryGold}, own {shares()}, regional {force.SeaAreaInfluence[4]}, {s.Pending.Screen}: {s.Pending.Text}, offers {s.Screen.Trading?.Offers.Count}; {string.Join(" | ",s.DialogLog.TakeLast(4).Select(x=>x.Text))}");
 if(s.Screen.Trading!=null) foreach(var o in s.Screen.Trading.Offers) Console.WriteLine(o);
 Check(!s.PlayedEvents.Contains(263)&&(w.Items[178].Flags&4)==0,"not a proof or E263");
 return;
}
if(!Hop(80,"阿鎮",new[]{(31224,9720),(30856,9352),(30792,9400)},true))return;
if(!Hop(44,"錫蘭",new[]{(30856,9352),(29160,9352),(28856,9384),(28856,9256)},true))return;
if(!Hop(42,"卡利亥特",new[]{(28456,9144),(28440,8853)},true))return;
uint t=w.WorldTick, before=force.TreasuryGold;
Send(new EnterFacility(0));Dialogs();
Check(t==4074&&w.WorldTick==t&&before==37748&&force.TreasuryGold==before&&baseGold==38974&&s.PlayedEvents.Contains(134)&&MainFleet(25)&&MainFleet(28)&&MainFleet(14)&&
      s.PlayedEvents.Contains(141)&&s.PlayedEvents.Contains(142)&&(w.Items[178].Flags&4)==0,"actual E134 recruit Sevi, preserve opening; no #178");
Console.WriteLine($"PASS E134 at t{t}->{w.WorldTick}: Sevi joined, entry gold {before}->{force.TreasuryGold}, route gold {baseGold}->{force.TreasuryGold}, E141/E142 retained, #178 absent; {string.Join(" | ",s.DialogLog.TakeLast(6).Select(l=>l.Text))}.");
if(args[1] is "calicut-map-buy" or "calicut-map-cancel" or "calicut-socotra" or "socotra-accept" or "socotra-reject")
{
 bool buy=args[1]!="calicut-map-cancel";
 Check(w.WorldTick==4074&&force.TreasuryGold==37748&&f.CurrentTownId==42&&(w.Items[171].Flags&4)==0&&MainFleet(25),"same live Calicut");
 if(s.Pending.Screen==ScreenId.PlazaMenu){Send(new LeaveFacility());Dialogs();}
 Send(new EnterFacility(5));Dialogs();
 Console.WriteLine($"Calicut guild {s.Pending.Screen}");
 Check(s.Pending.Screen==ScreenId.GuildMenu,"public guild");
 Send(new SelectGuildMenu(0));Dialogs();
 Console.WriteLine($"Calicut public stock {string.Join(",",s.Pending.ItemIds??Array.Empty<int>())}");
 Check(s.Pending.ItemIds?.Contains(171)==true,"#171 is actually in public stock");
 Send(new SelectItemSlot(171));Dialogs();
 Check(s.Pending.Screen==ScreenId.ItemInfoView&&s.Pending.InfoItemId==171,"public #171 info");
 Send(new ConfirmItemInfo());Dialogs();
 var lines=s.DialogLog.TakeLast(5).Select(x=>x.Text).ToArray();
 Console.WriteLine($"Calicut quote={s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}: {string.Join(" | ",lines)}");
 Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1260,"public purchase quote");
 Check(s.AnswerYesNo(buy).Accepted,"public answer");Dialogs();
 Console.WriteLine($"Calicut {(buy?"bought":"declined")}: tick {w.WorldTick}, gold {force.TreasuryGold}, owned {(w.Items[171].Flags&4)!=0}, home {w.Items[171].HomeTownId}; {string.Join(" | ",s.DialogLog.TakeLast(6).Select(x=>x.Text))}");
 Check(w.WorldTick==4074&&((w.Items[171].Flags&4)!=0)==buy&&force.TreasuryGold==(buy?34748u:37748u)&&MainFleet(25)&&(w.Items[179].Flags&4)==0,"receipt only, not material");
 if(args[1] is "calicut-socotra" or "socotra-accept" or "socotra-reject")
 {
   if(s.Pending.Kind==PendingKind.Item){Send(new CancelItemSelect());Dialogs();}
   if(s.Pending.Screen==ScreenId.GuildMenu){Send(new LeaveFacility());Dialogs();}
   Check(s.Pending.Screen==ScreenId.TownSceneView&&force.TreasuryGold==34748,"return from actual map shop");
   Send(new OpenRouteMap());Dialogs();
   if(s.Screen.RouteMap?.AreaId!=3){Send(new SwitchRouteMapArea(3));Dialogs();}
   var chart=s.Screen.RouteMap!;var frame=chart.Frame!;
   var r=frame.Routes.SingleOrDefault(l=>l.RouteId==93);
   bool Visible((int X,int Y) p)=>p.X is >=16 and <624&&p.Y is >=64 and <464&&!frame.Fog.Any(a=>p.X>=a.X&&p.X<a.X+a.W&&p.Y>=a.Y&&p.Y<a.Y+a.H);
   bool seen=r is {Points.Count:>=2}&&r.Points.All(Visible);
   Console.WriteLine($"SOCOTRA93 visible={seen} map={chart.AreaName} points={string.Join(";",r?.Points??Array.Empty<(int,int)>())}.");
   Send(new CloseRouteMap());Dialogs();
   Check(w.WorldTick==4074&&force.TreasuryGold==34748,"read-only chart");
   Check(seen,"public route 93 and every point disclosed");
   var via=r!.Points.Skip(1).Select(p=>(X:chart.Left+(int)Math.Round((p.X-16+0.5)*chart.Width/608),Y:chart.Top+(int)Math.Round((p.Y-64+0.5)*chart.Height/400))).ToArray();
   int leg=0;uint bestAt=4074;double best=double.MaxValue;string reason="normal end";
   bool arrived=Hop(76,"索哥德拉",via,continuation:true,stop:v=>{
     var p=via[leg];if(leg<via.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8){p=via[++leg];best=double.MaxValue;}
     double d=Math.Sqrt(Math.Pow(p.X-v.FleetX,2)+Math.Pow(p.Y-v.FleetY,2));
     if(d+16<best){best=d;bestAt=w.WorldTick;}
     if(v.Water<35||v.Food<35)reason="35-unit water/food reserve";
     else if(w.WorldTick-bestAt>=96)reason="96-tick stall";
     else if(w.WorldTick-4074>=960)reason="overall trial bound";
     return reason!="normal end";
   });
   Console.WriteLine($"SOCOTRA93 arrival={arrived} stop={reason}, t{w.WorldTick}, cash {force.TreasuryGold}, W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, #171 {((w.Items[171].Flags&4)!=0)}.");
   Check(arrived&&w.WorldTick==4855&&force.TreasuryGold==34488&&ship.Water==52&&ship.Food==53&&ship.SailorCount==57&&f.Fatigue==33&&(w.Items[171].Flags&4)!=0&&(w.Items[179].Flags&4)==0,
       "same-world Socotra arrival and map retained, without East Asia material");
   Check(s.Pending.Screen==ScreenId.EventChoiceMenu&&s.Pending.MenuOptions?.Select(x=>x.Text).SequenceEqual(new[]{"好啊！","我不能同意！"})==true,
       "public Wooding alliance offer before local refill");
   int dip()=>force.DiplomaticStates[13];
   int friend()=>force.DiplomaticFriendship[13];
   Check(s.Pending.Screen==ScreenId.EventChoiceMenu&&f.CurrentTownId==76&&w.WorldTick==4855&&force.TreasuryGold==34488,"same real before E40 choice");
   Check(dip()==0&&friend()==50,"same neutral public E40 anchor");
   Console.WriteLine($"Before E40 dip {dip()} friend {friend()} extra {force.AllianceExtra}");
   if(args[1]=="calicut-socotra")return;
   Send(new ChooseMenuItem(args[1]=="socotra-accept"?0:1)); Dialogs();
   Console.WriteLine($"After E40 dip {dip()} friend {friend()} extra {force.AllianceExtra}, Wooding extra {w.Forces[13].AllianceExtra}, Mark5 {w.Persons[5].TalkMark}, pending {s.Pending.Screen}.");
   Check(s.PlayedEvents.Contains(40)&&w.WorldTick==4855&&force.TreasuryGold==34488,"actual E40, no passage or payment");
   bool accepted=args[1]=="socotra-accept";
   Check(dip()==(accepted?1:2)&&friend()==(accepted?70:30)&&s.Pending.Screen==ScreenId.TownSceneView,"same E40 alliance or war choice");
   Send(new EnterFacility(3));Dialogs();
   Console.WriteLine($"Refill quote {s.Pending.MsgId} {s.Pending.Text}.");
   Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54,"same public refill prompt");
   Yes();
   Check(w.WorldTick==4855&&ship.Water==150&&ship.Food==150&&force.TreasuryGold==33708&&f.CurrentTownId==76&&(w.Items[171].Flags&4)!=0,"actual refill, still alongside");
   Console.WriteLine($"SOCOTRA93 local after public pier: t{w.WorldTick} {s.Pending.Screen}, W/F {ship.Water}/{ship.Food}, cash {force.TreasuryGold}.");
 }
 return;
}
if(args[1]=="calicut-sevi")return;
Check(w.WorldTick==4074&&MainFleet(25)&&!MainFleet(20)&&s.PlayedEvents.Contains(134)&&
      !s.PlayedEvents.Contains(129),"true Calicut anchor with Sevi but no Al");
if(s.Pending.Screen==ScreenId.PlazaMenu){Send(new LeaveFacility());Dialogs();}
uint startCash=force.TreasuryGold;
if(!Hop(43,"哥亞",new[]{(28248,8728),(28248,8424)},true))return;
if(!Hop(40,"馬斯喀特",new[]{(26744,7400),(26520,7368)},true))return;
if(s.Pending.Screen==ScreenId.EventChoiceMenu)
{
 Check(w.WorldTick==5484&&f.CurrentTownId==40&&(f.NavigationFlags&8)==0&&force.TreasuryGold==37240&&
       ship.Water==41&&ship.Food==43&&ship.SailorCount==57&&f.Fatigue==38&&
       MainFleet(25)&&MainFleet(28)&&!MainFleet(20)&&s.PlayedEvents.Contains(134)&&s.PlayedEvents.Contains(141)&&
       !s.PlayedEvents.Contains(129)&&(w.Items[178].Flags&4)==0,"first unresolved Muscat choice at the actual safe port");
 Console.WriteLine($"PASS first genuine stop in Muscat, E129/#20/#178 not reached. Public choice [{string.Join(" | ",s.Pending.MenuOptions?.Select(q=>q.Text)??[])}]; dialog: {string.Join(" | ",s.DialogLog.TakeLast(8).Select(l=>l.Text))}.");
 if(args[1]=="basra-al")return;
 var choice=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled&&x.Text=="好啊！");
 Check(choice is not null,"Public accepting option for E40");
 Send(new ChooseMenuItem(choice!.Index));Dialogs();
 Check(w.WorldTick==5484&&force.TreasuryGold==37240&&s.PlayedEvents.Contains(40)&&
       force.DiplomaticStates[13]==1&&s.Pending.Screen==ScreenId.TownSceneView&&MainFleet(25)&&!MainFleet(20),
       "accepted E40 alliance; same port/date, no resource charge, no Al yet");
 Console.WriteLine($"E40 accepted explicitly once at t{w.WorldTick}; Wooding diplomacy now allied (1), gold remains {force.TreasuryGold}; not a mandatory policy claim.");
}
Check(args[1] is "basra-al-e40-accept" or "basra-al-muscat-refit" or "hormuz-public-ui" or "basra-public-ui" or "basra-return56" or "basra-return-shares"&&s.PlayedEvents.Contains(40),"unique accept continuation");
if(args[1] is "hormuz-public-ui" or "basra-public-ui" or "basra-return56" or "basra-return-shares")
{
    Check(RefitMuscat(),"existing Muscat refit");
    Send(new EnterFacility(3));Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    Check(s.Pending.Screen==ScreenId.PierMenu,"public pier predeparture");
    Send(new SelectPierMenu(0));Dialogs();Send(new SelectDepartMenu(0));Dialogs();
    int Sign(int h)=>((h+128)&255)-128;
    uint? firstHormuzIcon=null;
    uint hormuzDepart=w.WorldTick;
    for(int i=0;i<1500;i++)
    {
        var v=s.Screen.Ocean;
        if(v==null||s.Pending.Screen!=ScreenId.OceanSceneView||v.Water<=3||v.Food<=3||v.Fatigue>=90)break;
        var sc=v.Scene;
        var icon=sc?.GroundIcons.FirstOrDefault(x=>x.TownId==41);
        if(icon!=null)firstHormuzIcon??=w.WorldTick;
        int heading=228; // NW sea chart approach; no hard-coded target coordinate.
        if(sc!=null&&icon!=null){
          var p=sc.TexelToWorld(icon.Left+16,icon.Top+16);
          heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
        }
        bool slow=Math.Abs(Sign(heading-v.Heading))>=12;
        if(v.HalfSail!=slow)Send(new ToggleHalfSail(slow));
        int sail=Sign(v.SailAngle), target=slow?64:Math.Clamp(Sign(v.WindAngle-heading)/2,-40,40)/4*4;
        if(sail!=target)Send(new TurnSail(sail>target?-4:4));
        if(i%96==0)Console.WriteLine($"PUBLIC approach {i} t{w.WorldTick} {v.FleetX}/{v.FleetY} heading {heading}, icon {(icon!=null)}, W/F {v.Water}/{v.Food}.");
        Send(new SailStep(1,Heading:heading));Dialogs();
        if(s.Pending.Kind==PendingKind.YesNo){
            Console.WriteLine($"PUBLIC prompt at t{w.WorldTick}: {s.Pending.MsgId} {s.Pending.Text}");
            if(s.Pending.MsgId is >=70 and <=76 && s.Pending.Text?.Contains("荷姆玆",StringComparison.Ordinal)==true)
            {
                uint promptTick=w.WorldTick;
                Yes(); Check(f.CurrentTownId==41&&(f.NavigationFlags&8)==0,"real #41 arrival");
                Console.WriteLine($"BERTH41 departure {hormuzDepart}; first live icon {firstHormuzIcon?.ToString()??"not observed"}; named prompt {promptTick}; committed {w.WorldTick}.");
                Console.WriteLine($"PASS #41 real berth t{w.WorldTick}, W/F {ship.Water}/{ship.Food}, fatigue {f.Fatigue}, cash {force.TreasuryGold}");
                Send(new EnterFacility(3));Dialogs();
                Console.WriteLine($"PUBLIC #41 pier refuel at t{w.WorldTick}: {s.Pending.Screen}/{s.Pending.MsgId}/{s.Pending.Text}");
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){var cost=force.TreasuryGold;Yes(); Console.WriteLine($"PUBLIC #41 replenished {ship.Water}/{ship.Food}, paid {cost-force.TreasuryGold}");}
                if(args[1] is "basra-public-ui" or "basra-return56" or "basra-return-shares") ContinueBasra();
                return;
            }
            if(s.Pending.MsgId is 99 or >=70 and <=76){Check(s.AnswerYesNo(false).Accepted,"decline non-target offer");Dialogs();continue;}
            break;
        }
    }
    Console.WriteLine($"SAFE STOP no #41, t{w.WorldTick}, W/F {ship.Water}/{ship.Food}; {s.Pending.Screen}, {s.Pending.Text}");
    return;
}
if(args[1]=="basra-al-muscat-refit")
{
 Check(RefitMuscat(),"public single-room refit executed");
 bool arrived=Hop(41,"荷姆茲",new[]{(26344,7176),(26264,7000)},true);
 var sea=s.Screen.Ocean;
 Check(!arrived&&w.WorldTick==7056&&f.CurrentTownId==40&&(f.NavigationFlags&8)!=0&&s.Pending.Screen==ScreenId.OceanSceneView&&
       sea?.FleetX==26264&&sea.FleetY==6999&&ship.Water==0&&ship.Food==0&&ship.SailorCount==57&&f.Fatigue==79&&
       force.TreasuryGold==36170&&MainFleet(25)&&MainFleet(28)&&!MainFleet(20)&&!s.PlayedEvents.Contains(129)&&
       (w.Items[178].Flags&4)==0,"exact true offshore stop after one-room refit");
 Console.WriteLine("PASS known refit negative: t7056 offshore, never docked Hormuz, no Al or #178; departure +96 ticks, not a capacity-only comparison.");
 return;
}
if(!Hop(41,"荷姆茲",new[]{(26344,7176),(26264,7000)},true))return;
if(!Hop(38,"巴斯拉",new[]{(26200,7112),(25928,7112),(25368,6712)},true))return;
uint basraTick=w.WorldTick, basraGold=force.TreasuryGold;
Check(!MainFleet(20)&&!s.PlayedEvents.Contains(129),"Al not yet met before tavern");
Send(new EnterFacility(4));Dialogs();
Check(s.PlayedEvents.Contains(129)&&MainFleet(20)&&MainFleet(25)&&MainFleet(28)&&s.PlayedEvents.Contains(141)&&
      s.PlayedEvents.Contains(134)&&w.WorldTick==basraTick&&force.TreasuryGold==basraGold&&(w.Items[178].Flags&4)==0,"E129 accepted Al to main fleet, prior prerequisites preserved, no material");
Console.WriteLine($"PASS Basra tavern E129 t{basraTick}, route gold {startCash}->{force.TreasuryGold}, recruitment free/same tick, #20/#25/#28 main fleet, #178 absent; {string.Join(" | ",s.DialogLog.TakeLast(8).Select(l=>l.Text))}");
bool RefitMuscat()
{
 Check(w.WorldTick==5484&&f.CurrentTownId==40&&s.Pending.Screen==ScreenId.TownSceneView&&MainFleet(25)&&MainFleet(28),"exact allied Muscat checkpoint");
 if(s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(2)!=true)
 {Console.WriteLine("FIRST STOP Muscat has no public shipyard in current world.");return false;}
 var rooms=ship.RoomTypes.ToArray(); var seats=w.FlagshipCabinPersonIds.ToArray();
 int crew=ship.SailorCount; uint tick=w.WorldTick,gold=force.TreasuryGold;
 Send(new EnterFacility(2));Dialogs();
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947){Check(s.AnswerYesNo(false).Accepted,"decline unrelated repair");Dialogs();}
 if(s.Pending.Screen!=ScreenId.ShipyardMenu||s.Pending.MenuOptions?.Any(x=>x.Index==3&&x.Enabled)!=true)
 {Console.WriteLine($"FIRST STOP no legal remodel choice at Muscat: {s.Pending.Screen} {s.Pending.Text}");return false;}
 Send(new SelectShipyardMenu(3));Dialogs();
 Send(new SelectShipSlot(0));Dialogs();
 var before=s.Screen.Remodel;
 if(before?.ShipId!=f.ShipInstanceIds[0]||before.Rooms[24]!=21)
 {Console.WriteLine("FIRST STOP flagship original public extra room unavailable; no other room tested.");return false;}
 for(int action=0;action<3&&s.Screen.Remodel?.Rooms[24]!=9;action++){Send(new RemodelAction(24));Dialogs();}
 var quote=s.Screen.Remodel;
 if(quote==null||quote.Rooms[24]!=9||quote.Rooms.Where((q,k)=>q!=before.Rooms[k]).Count()!=1||quote.Cost!=0||quote.Days!=2)
 {Console.WriteLine("FIRST STOP no safe quoted one-storage-room change; changed nothing.");return false;}
 Console.WriteLine($"Public Muscat quote for slot24 extra→supply: cost {quote.Cost}, work {quote.Days} days, date tick {tick}; no sail, turret, cargo, or role change requested.");
 Send(new ConfirmRemodel());Dialogs();
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Check(s.AnswerYesNo(false).Accepted,"decline monthly report");Dialogs();}
 Check(tick==5484&&w.WorldTick==5580&&w.WorldTick==tick+48*quote.Days&&gold==37240&&force.TreasuryGold==gold&&w.FlagshipCabinPersonIds.SequenceEqual(seats)&&ship.SailorCount==crew&&
       MainFleet(25)&&MainFleet(28)&&w.Fleets[w.PlayerFleetId].CurrentTownId==40&&ship.RoomTypes[24]==9&&
       ship.RoomTypes.Where((x,k)=>x!=rooms[k]).Count()==1,"honored quoted change, seats and ship crew unchanged");
 Send(new SelectShipSlot(-1));Dialogs();Send(new LeaveFacility());Dialogs();
 Check(s.Pending.Screen==ScreenId.TownSceneView,"returned safely to city");
 Console.WriteLine($"PASS legal Muscat refit tick {tick}->{w.WorldTick}, gold {gold}->{force.TreasuryGold}, crew {crew}, supply holds {rooms.Count(x=>x==9)}->{ship.RoomTypes.Count(x=>x==9)}; #25/#28 still main fleet.");
 return true;
}
bool Hop(int id,string name,(int X,int Y)[] via,bool continuation=false,Func<OceanViewState,bool>? stop=null){
 if(s.Pending.Screen!=ScreenId.OceanSceneView){
 if(continuation&&s.Pending.Screen!=ScreenId.TownSceneView)
 {Console.WriteLine($"FIRST STOP before departing towards {name}: actual {f.CurrentTownId} t{w.WorldTick}; W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}; fatigue {f.Fatigue}, gold {force.TreasuryGold}; {s.Pending.Screen} {s.Pending.Text}.");return false;}
 Send(new EnterFacility(3));Dialogs(!continuation);
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
 if (args.Contains("basra-al-muscat-refit")&&id==41)
    Check(w.WorldTick==5580&&ship.Water==200&&ship.Food==200&&ship.SailorCount==57&&f.Fatigue==26&&
          force.TreasuryGold==36170,"actual public full resupply 200/200 cost 1070");
 Console.WriteLine($"Dep {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");
 if (continuation && s.Pending.Screen!=ScreenId.PierMenu) {Console.WriteLine($"FIRST STOP in port for {name}: {s.Pending.Screen} {s.Pending.Text} at t{w.WorldTick}");return false;}
 Send(new SelectPierMenu(0));Dialogs();Send(new SelectDepartMenu(0));Dialogs(!continuation); }
 int stage=0;
 int Signed(int n)=>((n+128)&255)-128;
 for(int i=0;i<2500;i++){
  var v=s.Screen.Ocean;
  if(s.Pending.Screen!=ScreenId.OceanSceneView||v==null||v.Water<=3||v.Food<=3||v.Fatigue>=100||stop?.Invoke(v)==true)break;
  var p=via[stage];
  if(stage<via.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)p=via[++stage];
  int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
  bool slow=Math.Abs(Signed(heading-v.Heading))>=12;
  if(v.HalfSail!=slow)Send(new ToggleHalfSail(slow));
  int sail=Signed(v.SailAngle), target=slow?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
  if(sail!=target)Send(new TurnSail(sail>target?-4:4));
  Send(new SailStep(1,Heading:heading));Dialogs(!continuation);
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

void ContinueBasra()
{
    Check(s.Pending.Screen==ScreenId.PierMenu,"Hormuz public pier menu");
    Send(new SelectPierMenu(0));Dialogs();Send(new SelectDepartMenu(0));Dialogs();
    var initial=s.Screen.Ocean!;
    int stage=0, x=initial.FleetX, y=initial.FleetY;
    uint? firstBasraIcon=null, finalApproach=null;
    int Sign(int h)=>((h+128)&255)-128;
    for(int i=0;i<1600;i++)
    {
        var v=s.Screen.Ocean;
        if(v==null||s.Pending.Screen!=ScreenId.OceanSceneView||v.Water<=3||v.Food<=3||v.Fatigue>=90)break;
        if(stage==0 && v.FleetY-y>=105){stage=1; x=v.FleetX;}
        if(stage==1 && x-v.FleetX>=250){stage=2; finalApproach=w.WorldTick;}
        var sc=v.Scene;
        var icon=sc?.GroundIcons.FirstOrDefault(a=>a.TownId==38);
        if(icon!=null)firstBasraIcon??=w.WorldTick;
        int heading=stage==0?149:stage==1?192:218;
        if(sc!=null&&icon!=null){
          var p=sc.TexelToWorld(icon.Left+40,icon.Top+56);
          heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
        }
        bool slow=Math.Abs(Sign(heading-v.Heading))>=12;
        if(v.HalfSail!=slow)Send(new ToggleHalfSail(slow));
        int sail=Sign(v.SailAngle), target=slow?64:Math.Clamp(Sign(v.WindAngle-heading)/2,-40,40)/4*4;
        if(sail!=target)Send(new TurnSail(sail>target?-4:4));
        if(i%96==0)Console.WriteLine($"BASRA public approach {stage}/{i} t{w.WorldTick} {v.FleetX}/{v.FleetY} heading {heading}, icon {(icon!=null)}, W/F {v.Water}/{v.Food}.");
        Send(new SailStep(1,Heading:heading));Dialogs();
        if(s.Pending.Kind==PendingKind.YesNo){
            Console.WriteLine($"BASRA public prompt at t{w.WorldTick}: {s.Pending.MsgId} {s.Pending.Text}");
            if(s.Pending.MsgId is >=70 and <=76 && s.Pending.Text?.Contains("巴斯拉",StringComparison.Ordinal)==true){
                 uint promptTick=w.WorldTick;
                 Yes();Check(f.CurrentTownId==38&&(f.NavigationFlags&8)==0,"Basra actual berth");
                 Console.WriteLine($"BERTH38 last approach {finalApproach?.ToString()??"not observed"}; first live icon {firstBasraIcon?.ToString()??"not observed"}; named prompt {promptTick}; committed {w.WorldTick}.");
                 Console.WriteLine($"BASRA PASS true berth t{w.WorldTick}, W/F {ship.Water}/{ship.Food}, cash {force.TreasuryGold}, fatigue {f.Fatigue}.");
                 if(s.Pending.Screen==ScreenId.TownSceneView){Send(new EnterFacility(4));Dialogs();}
                 Console.WriteLine($"BASRA readout E129={s.PlayedEvents.Contains(129)}, #20={MainFleet(20)}, #178={(w.Items[178].Flags&4)!=0}.");
                 if(args[1]=="basra-return56") TryReturn56();
                 if(args[1]=="basra-return-shares") ReadReturnShares();
                 return;
            }
            if(s.Pending.MsgId is 99 or >=70 and <=76){Check(s.AnswerYesNo(false).Accepted,"decline non-target");Dialogs();continue;}
            break;
        }
    }
    Console.WriteLine($"BASRA SAFE STOP t{w.WorldTick}, W/F {ship.Water}/{ship.Food}; {s.Pending.Screen}, {s.Pending.Text}");
}

void TryReturn56()
{
    Check(w.WorldTick==6617&&f.CurrentTownId==38&&MainFleet(20)&&MainFleet(25),"True Basra starting state");
    if(s.Pending.Screen==ScreenId.TavernMenu){Send(new SelectTavernMenu(4));Dialogs();}
    uint start=w.WorldTick, gold=force.TreasuryGold;
    Send(new OpenRouteMap());Dialogs();
    Send(new SwitchRouteMapArea(3));Dialogs();
    var chart=s.Screen.RouteMap!;
    var frame=chart.Frame!;
    var r=frame.Routes.SingleOrDefault(l=>l.RouteId==56);
    bool Visible((int X,int Y) p)=>p.X is >=16 and <624&&p.Y is >=64 and <464&&
       !frame.Fog.Any(a=>p.X>=a.X&&p.X<a.X+a.W&&p.Y>=a.Y&&p.Y<a.Y+a.H);
    bool seen=r is { Points.Count:4 }&&r.Points.All(Visible);
    Console.WriteLine($"RETURN56 public {chart.AreaName}, route visible={seen}, t{start}, cash {gold}.");
    Send(new CloseRouteMap());Dialogs();
    Check(w.WorldTick==start&&force.TreasuryGold==gold,"Read-only public map");
    if(!seen)return;
    var via=r!.Points.Skip(1).Select(p=>
        (X:chart.Left+(int)Math.Round((p.X-16+0.5)*chart.Width/608),
         Y:chart.Top+(int)Math.Round((p.Y-64+0.5)*chart.Height/400))).ToArray();
    int leg=0; uint at=start; double credit=double.PositiveInfinity; string reason="none";
    bool arrived=Hop(41,"荷姆玆",via,continuation:true,stop:ShouldStop);
    Console.WriteLine($"RETURN56 result arrived={arrived}, reason={reason}, t{w.WorldTick}, cash {force.TreasuryGold}, W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}.");
    Check(MainFleet(20)&&MainFleet(25)&&(w.Items[178].Flags&4)==0,"Same quest state, no false material");
    Check(!arrived&&reason=="96-tick stall"&&w.WorldTick==7077&&force.TreasuryGold==35311&&ship.Water==142&&ship.Food==143&&ship.SailorCount==57&&f.Fatigue==31&&s.Pending.Screen==ScreenId.OceanSceneView,"Exact first route reverse safety stop; no berth");
    bool ShouldStop(OceanViewState ov)
    {
       uint t=w.WorldTick;
       var p=via[leg];
       if(leg<via.Length-1&&Math.Abs(p.X-ov.FleetX)<=8&&Math.Abs(p.Y-ov.FleetY)<=8)
       {p=via[++leg];credit=double.PositiveInfinity;at=t;}
       double dx=p.X-ov.FleetX,dy=p.Y-ov.FleetY,d=Math.Sqrt(dx*dx+dy*dy);
       if(credit-d>=16){credit=d;at=t;}
       if(t-at>=96)reason="96-tick stall";
       else if(t-start>=950)reason="duration";
       else if(ov.Water<=12||ov.Food<=12||ov.Fatigue>=80)reason="resources";
       return reason!="none";
    }
}

void ReadReturnShares()
{
    if(s.Pending.Screen==ScreenId.TavernMenu){Send(new SelectTavernMenu(4));Dialogs();}
    uint t=w.WorldTick,gold=force.TreasuryGold;
    Send(new OpenRouteMap());Dialogs();Send(new SwitchRouteMapArea(3));Dialogs();
    foreach(int id in new[]{38,41})
    {
        Send(new OpenRouteMapTownInfo(id));Dialogs();
        if(s.Screen.RouteMap?.Frame?.OverlapMenu!=null){Send(new PickRouteMapOverlap(0));Dialogs();}
        var info=s.Screen.RouteMap?.Frame?.TownPanel?.Info;
        if(info==null||info.TownId!=id||!info.IsDiscovered)
            throw new InvalidOperationException("Publicly known berth and map panel required");
        if(info.TopForces.Count!=1||info.TopForces[0].ForceId!=13||info.TopForces[0].SharePercent!=(id==38?73:51)||info.TopForces.Any(x=>x.IsPlayerForce))
           throw new InvalidOperationException("Expected no current personal holdings in both legal relay ports");
        Console.WriteLine($"RETURN SHARES {info.TownId} {info.TownName}; holdings {string.Join('|',info.TopForces.Select(x=>$"{x.ForceId}:{x.SharePercent}/{x.IsPlayerForce}"))}; visible own {info.TopForces.Where(x=>x.IsPlayerForce).Sum(x=>x.SharePercent)}.");
        Send(new CloseRouteMapTownInfo());Dialogs();
    }
    Send(new CloseRouteMap());Dialogs();
    Check(t==6617&&gold==35580&&w.WorldTick==t&&force.TreasuryGold==gold&&f.CurrentTownId==38&&
          MainFleet(20)&&MainFleet(25)&&s.PlayedEvents.Contains(129),"Hua Mei public read only; no voyage, wages, contract or quest.");
}
