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


Send(new ChooseMenuItem(1));Send(new ChooseMenuItem(4));Send(new ChooseMenuItem(0)); Dialogs();
var w=s.World; var f=w.Fleets[w.PlayerFleetId]; var ship=w.Ships[f.ShipInstanceIds[0]]; var force=w.Forces[w.PlayerForceId];
Console.WriteLine($"Title hero {w.ProtagonistId}, port {f.CurrentTownId}, tick {w.WorldTick}, treasury {force.TreasuryGold}, water/food/crew {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, events {string.Join(',',s.PlayedEvents)}; {s.Pending.Screen}; visible {string.Join(" | ",s.DialogLog.TakeLast(5).Select(q=>q.Text))}");
Check(w.ProtagonistId==4 && f.CurrentTownId==49,"Kyotaro normal Manila opening");
int LiveCrew()=>f.MobileShipIds[0]<w.MobileShips.Length&&w.MobileShips[f.MobileShipIds[0]].ShipSlot==f.ShipInstanceIds[0]
  ? w.MobileShips[f.MobileShipIds[0]].SailorCount : ship.SailorCount;
if(s.Pending.Screen==ScreenId.OceanSceneView)
{
 var start=s.Screen.Ocean!;
 Console.WriteLine($"Title genuinely at sea ({start.FleetX}/{start.FleetY}), anchored {start.Anchored}, heading {start.Heading}, effective crew {LiveCrew()}, wind {start.WindAngle}/{start.WindSpeed}, publicly marked ports {string.Join(',',start.Ports.Where(x=>x.TownId==49).Select(x=>$"{x.TownId}:{x.Name}"))}.");
 if(start.Anchored){Send(new ToggleAnchor(false));Dialogs();}
 if(!Hop(49,"馬尼拉",new[]{(33416,8392)},openingLanding:true)) return;
}
Check(s.Pending.Screen==ScreenId.TownSceneView&&w.WorldTick==77&&f.CurrentTownId==49&&(f.NavigationFlags&8)==0&&ship.SailorCount==14&&
      ship.Water==0&&ship.Food==0&&f.Fatigue==36&&force.TreasuryGold==30000&&s.PlayedEvents.Contains(43)&&(w.Items[188].Flags&4)!=0,"Actual first Manila dock from the authentic opening");
Console.WriteLine($"PASS TitleFlow->actual Manila dock; no procurement, no crew recruitment, no actions beyond docking. Played {string.Join(',',s.PlayedEvents)}.");
bool hangzhouRuin=args.Skip(1).Contains("hangzhou-ruin16-from-seoul");
bool seoul=hangzhouRuin||args.Skip(1).Contains("seoul-map169-stock");
bool macau=seoul||args.Skip(1).Contains("macau-e161-first-foothold");
if(args.Skip(1).Contains("gia-dinh")||macau)
{
  uint baseCash=force.TreasuryGold, baseTick=w.WorldTick;
  Send(new EnterFacility(4)); Dialogs();
  Console.WriteLine($"Tavern prompt {string.Join(" | ",s.Pending.MenuOptions?.Select(x=>x.Index+":"+x.Text)??[])}; {string.Join(" | ",s.DialogLog.TakeLast(8).Select(x=>x.Text))}");
  if(s.Pending.Screen==ScreenId.EventChoiceMenu)
  {
    var choice=s.Pending.MenuOptions!.Single(x=>x.Text.Trim()=="可以吧。");
    Send(new ChooseMenuItem(choice.Index)); Dialogs();
  }
  Console.WriteLine($"After tavern choice: {s.Pending.Screen} {s.Pending.Kind} {s.Pending.Text}; crew {ship.SailorCount}");
  if(s.Pending.Screen==ScreenId.TavernMenu){Send(new SelectTavernMenu(2));Dialogs();}
  if(s.Pending.Kind==PendingKind.YesNo)Yes();
  if(s.Pending.MsgId==1211){Console.WriteLine($"After recruiting: {s.Pending.Text}"); Check(s.AnswerYesNo(false).Accepted,"No extra recruitment"); Dialogs();}
  Check(s.Pending.Kind==PendingKind.CrewAlloc && s.Pending.CrewTarget>=20,"Public crew available");
  Send(new AdjustCrewAlloc(0,20)); Send(new ConfirmCrewAlloc()); Dialogs();
  if(s.Pending.Kind==PendingKind.YesNo)Yes();
  Check(ship.SailorCount==20&&s.Pending.Screen==ScreenId.TavernMenu,"Publicly assigned 20 sailors");
  Send(new SelectTavernMenu(4)); Dialogs();
  Console.WriteLine($"Manila crew 14->20, outlay {baseCash-force.TreasuryGold}, t{baseTick}->{w.WorldTick}, fatigue {f.Fatigue}, cash {force.TreasuryGold}, hull {ship.Durability}/{ship.MaxDurability}; {s.Pending.Screen}");
  Send(new EnterFacility(7)); Dialogs();
  if(s.Pending.Screen==ScreenId.TownSceneView) {Send(new EnterFacility(7)); Dialogs();}
  Console.WriteLine($"Contract entry {s.Pending.Screen} {string.Join(" | ",s.Pending.MenuOptions?.Select(x=>x.Index+":"+x.Text)??[])}");
  Send(new ChooseMenuItem(0)); Dialogs();
  Check(s.Pending.Kind==PendingKind.Amount && s.Pending.Step>0,"Public contract minimum");
  int contract=s.Pending.Step;
  Send(new CommercialInvest(contract)); Dialogs();
  if(s.Pending.MsgId==99){Check(s.AnswerYesNo(false).Accepted,"Month-end report"); Dialogs();}
  if(s.Pending.Screen!=ScreenId.TownSceneView){Send(new ChooseMenuItem(7)); Dialogs();}
  Console.WriteLine($"Manila contracted for {contract}, t{w.WorldTick}, cash {force.TreasuryGold}; SEA influence {force.SeaAreaInfluence[4]}; {s.Pending.Screen}");
  Check(Hop(81,"吉阿丁",new[]{(33208,8488),(32728,8752),(32120,8840),(31944,8840)}),"Public Gia Dinh docking");
  int old=s.PlayedEvents.Count;
  Console.WriteLine($"Gia Dinh before trade: Person 21 is force {w.Persons[21].ForceId}; regional and world influence {force.SeaAreaInfluence[4]}/{force.SeaAreaInfluence.Sum(x=>(long)x)}.");
  Check(w.Persons[21].ForceId!=w.PlayerForceId,"Charlie not already part of opening");
  Send(new EnterFacility(1));Dialogs();
  if(s.Pending.Screen==ScreenId.EventChoiceMenu)
  {
    var skip=s.Pending.MenuOptions!.Single(x=>x.Text.Trim()=="沒關係，我同意");
    Send(new ChooseMenuItem(skip.Index));Dialogs();
    if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Dialogs();}
    if(s.Pending.Screen==ScreenId.TownSceneView){Send(new EnterFacility(1));Dialogs();}

  }
  Console.WriteLine($"Gia Dinh trade: Person 21 force {w.Persons[21].ForceId}, our force {w.PlayerForceId}, events {string.Join(',',s.PlayedEvents.Skip(old))}, {s.Pending.Screen}; {string.Join(" | ",s.DialogLog.TakeLast(12).Select(x=>x.Text))}");
  Check(w.Persons[21].ForceId==w.PlayerForceId && (w.Items[188].Flags&4)!=0 && s.PlayedEvents.Contains(183) && !s.PlayedEvents.Contains(161) && w.WorldTick==531 && force.TreasuryGold==28935 && ship.Water==184 && ship.Food==184 && ship.SailorCount==20 && f.Fatigue==25,"Actual Charlie joins while #188 retained");
  Console.WriteLine($"PASS publicly recruited Charlie in Gia Dinh at {w.WorldTick}, spent {baseCash-force.TreasuryGold} since Manila, funds {force.TreasuryGold}, water/food/crew {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}; E161 not assumed.");
}
if(macau)
{
    if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Dialogs();}
    Check(s.Pending.Screen==ScreenId.TownSceneView&&w.WorldTick==531&&f.CurrentTownId==81&&force.TreasuryGold==28935&&
      w.Persons[21].ForceId==w.PlayerForceId,"unchanged lived Saigon anchor with Charlie");
    if(!Hop(56,"澳門",new[]{(32120,8840),(32680,7544)}))
    {
       Console.WriteLine($"Macau first stop {w.WorldTick}, last port {f.CurrentTownId}, sea={(f.NavigationFlags&8)!=0}, stores {ship.Water}/{ship.Food}, people {ship.SailorCount}, funds {force.TreasuryGold}; E161 {s.PlayedEvents.Contains(161)}.");
       return;
    }
    uint arrived=w.WorldTick,before=force.TreasuryGold;
    Check(arrived==2451&&before==28903&&s.Pending.Screen==ScreenId.TownSceneView&&f.CurrentTownId==56&&
       (f.NavigationFlags&8)==0&&ship.SailorCount==20&&ship.Water==120&&ship.Food==120&&f.Fatigue==47,
       "true Macau dock with all 20 crew");
    var town=s.Screen.TownInfo;
    Console.WriteLine($"Macau before contract: t{arrived}, treasury {before}, visible development {town?.EconomyDev}/{town?.MilitaryDev}, prior EastAsia {force.SeaAreaInfluence[5]}.");
    int beforeInfluence=force.SeaAreaInfluence[5];
    Send(new EnterFacility(7));Dialogs();
    if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)!=true)
    {
       Console.WriteLine($"No lawful Macau compact available at this public entry ({s.Pending.Screen}); no spend.");
       return;
    }
    Send(new ChooseMenuItem(0));Dialogs();
    int quote=s.Pending.Step;
    if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<quote||quote>1500||quote<=0)
    {
       if(s.Pending.Kind==PendingKind.Amount){Send(new CommercialInvest(0));Dialogs();}
       Console.WriteLine($"Macau quote refused/unsafe: {quote}; public state {s.Pending.Screen}; no payment.");
       return;
    }
    Send(new CommercialInvest(quote));Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Check(s.AnswerYesNo(false).Accepted,"monthly report");Dialogs();}
    Check(s.Pending.Screen==ScreenId.PalaceMenu,"one-bag contract settles back to governor menu");
    Send(new ChooseMenuItem(7));Dialogs();
    var afterContract=force.TreasuryGold;
    int visibleShare=s.Screen.TownInfo?.TopForces.SingleOrDefault(x=>x.IsPlayerForce)?.SharePercent??0;
    Console.WriteLine($"One true Macau contract: price {quote}, tick {arrived}->{w.WorldTick}, gold {before}->{afterContract}, public share {visibleShare}%; East Asia {beforeInfluence}->{force.SeaAreaInfluence[5]}.");
    Check(w.WorldTick==2499&&quote==1475&&afterContract==27428&&before-afterContract==quote&&visibleShare==1&&
       beforeInfluence==0&&force.SeaAreaInfluence[5]==3,
       "one paid contract produced a true legal foothold");
    Send(new OpenRouteMap());Dialogs();
    if(s.Screen.RouteMap?.AreaId!=5){Send(new SwitchRouteMapArea(5));Dialogs();}
    for(int page=0;page<6;page++){
        var frame=s.Screen.RouteMap!.Frame!;
        if(frame.ForceBarIds.Contains((int)w.PlayerForceId))break;
        if(!frame.CanScrollForceRight)throw new InvalidOperationException("Own East Asia force not visible after Macau share");
        Send(new ScrollRouteMapForces(1));Dialogs();
    }
    Send(new SelectRouteMapForce(w.PlayerForceId));Dialogs();
    var info=s.Screen.RouteMap?.Frame?.ForceInfo;
    Check(info?.ForceId==w.PlayerForceId&&info.AreaInfluence==3,"public East Asia influence after the one Macau contract");
    Console.WriteLine("Public East Asia force panel confirms 3.");
    Send(new CloseRouteMapForceInfo());Dialogs();Send(new CloseRouteMap());Dialogs();
    Send(new EnterFacility(3));Dialogs();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(false).Accepted,"No optional extra refill today");Dialogs();}
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"No supply-ratio change");Dialogs();}
    Check(s.Pending.Screen==ScreenId.PierMenu&&!s.PlayedEvents.Contains(161)&&(w.Items[179].Flags&4)==0&&
         (w.Items[186].Flags&4)==0&&(w.Items[160].Flags&4)==0&&(w.Items[197].Flags&4)==0&&
         w.Persons[21].ForceId==w.PlayerForceId&&afterContract==force.TreasuryGold&&w.WorldTick==arrived+48,
         "observed lawful pier, below E161; no map, proof, or extra cost");
    Console.WriteLine($"PASS first East Asia foothold from one continuity: Macau pier paid no extra gold; E161 still closed, #21 and #188 carried. No material #179/#186, no #160 or #197.");
}

if(seoul)
{
    Check(w.WorldTick==2499&&f.CurrentTownId==56&&force.TreasuryGold==27428&&
      s.Pending.Screen==ScreenId.PierMenu&&w.Persons[21].ForceId==w.PlayerForceId&&(w.Items[188].Flags&4)!=0,
      "same live post-contract Macau pier anchor");
    Send(new SelectPierMenu(3));Dialogs();
    bool holding()=>(w.Items[169].Flags&4)!=0;
    bool North(int town,string name,params (int,int)[] path)
    {
      bool docked=Hop(town,name,path);
      if(!docked) Console.WriteLine($"First uncompleted leg to {name}, t{w.WorldTick}; last town {f.CurrentTownId}, navigation bit {(f.NavigationFlags&8)!=0}, water/food {ship.Water}/{ship.Food}, crew {ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}; map already held={holding()}.");
      return docked;
    }
    if(!North(55,"泉州",(32888,7576),(33288,7288),(33320,7176)))return;
    Check(w.WorldTick==2837&&force.TreasuryGold==27268&&f.CurrentTownId==55,"fixed actual Quanzhou anchor");
    if(!North(54,"杭州",(33656,6808),(33656,6600),(33560,6600),(33480,6632)))return;
    Check(w.WorldTick==3390&&force.TreasuryGold==27240&&f.CurrentTownId==54,"fixed actual Hangzhou anchor");
    if(!North(57,"京城",(33624,6552),(33944,6104),(34056,6008)))return;
    Check(s.Pending.Screen==ScreenId.TownSceneView&&f.CurrentTownId==57&&(f.NavigationFlags&8)==0&&
       ship.SailorCount==20&&ship.Water>0&&ship.Food>0&&w.Persons[21].ForceId==w.PlayerForceId&&
       (w.Items[188].Flags&4)!=0&&!holding(),"genuine Seoul TownScene, retained prior crew/material, no preexisting map");
    uint tick=w.WorldTick,gold=force.TreasuryGold;
    Check(tick==3694&&gold==27196&&ship.Water==188&&ship.Food==188&&f.Fatigue==28,
       "fixed same-world Seoul time, state and paid supply total");
    Console.WriteLine($"Seoul after Macau: true dock t{tick}, gold {gold}, t travel {tick-2499}, treasury delta {(long)gold-27428}, supplies {ship.Water}/{ship.Food}, crew {ship.SailorCount}, fatigue {f.Fatigue}.");
    if(s.Screen.TownInfo?.FacilityOpen[5]!=true){Console.WriteLine("First stop: guild not visibly open, no quote or purchase.");return;}
    Send(new EnterFacility(5));Dialogs();
    if(s.Pending.Screen!=ScreenId.GuildMenu){Console.WriteLine($"First stop: guild entry {s.Pending.Screen}/{s.Pending.MsgId}; no shelf or price verified.");return;}
    Send(new SelectGuildMenu(0));Dialogs();
    var stock=(s.Pending.ItemIds??Array.Empty<int>()).ToArray();
    Console.WriteLine($"Seoul live public guild listing: {string.Join(',',stock)}; #169 on shelf {stock.Contains(169)}.");
    Check(stock.SequenceEqual(new[]{18,169}),"fixed public Seoul shelf includes actual #169");
    if(stock.Contains(169))
    {
       Send(new SelectItemSlot(169));Dialogs();
       Send(new ConfirmItemInfo());Dialogs();
       Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1260&&s.Pending.Text?.Contains("１０００")==true,
          "real public 1000 quote for map #169");
       Console.WriteLine($"Seoul public #169 quote: {s.Pending.Text}");
       Check(s.AnswerYesNo(hangzhouRuin).Accepted,hangzhouRuin?"pay the true 1,000-gold quote":"decline quoted map");
       Dialogs();
    }
    if(s.Pending.Screen==ScreenId.ItemSelectView){Send(new CancelItemSelect());Dialogs();}
    if(s.Pending.Screen==ScreenId.GuildMenu){Send(new SelectGuildMenu(5));Dialogs();}
    if(hangzhouRuin)
    {
       Check(s.Pending.Screen==ScreenId.TownSceneView&&w.WorldTick==3694&&force.TreasuryGold==26196&&holding()&&
          (w.RuinStates[16]&1)==0&&w.Persons[21].ForceId==w.PlayerForceId&&(w.Items[188].Flags&4)!=0,
         "true public Seoul purchase at 1000 and no time, #169 held and Hangzhou ruin unexplored");
       Console.WriteLine($"Actual map #169 purchase at Seoul, t{w.WorldTick}, treasury {gold}->{force.TreasuryGold}, map in bag.");
       if(!North(54,"杭州",(33944,6104),(33624,6552),(33560,6600),(33480,6632)))return;
       uint arrived=w.WorldTick, cash=force.TreasuryGold;
       int influence=force.SeaAreaInfluence[5];
       Check(arrived==3867&&cash==26172&&influence==3&&s.Pending.Screen==ScreenId.TownSceneView&&
          f.CurrentTownId==54&&(f.NavigationFlags&8)==0&&ship.SailorCount==20&&ship.Water==192&&ship.Food==192&&f.Fatigue==22&&holding(),
          "actual same-journey Hangzhou return with map, 173 ticks, 24 gold refill");
       var attempt=s.Submit(new EnterFacility(11));Dialogs();
       Console.WriteLine($"Hangzhou gate t{w.WorldTick}, public accepted={attempt.Accepted}, reason={attempt.Reason}, E153={s.PlayedEvents.Contains(153)}, ruin16={(w.RuinStates[16]&1)!=0}, map169={holding()}, influence {influence}->{force.SeaAreaInfluence[5]}, cash {cash}->{force.TreasuryGold}; {string.Join("|",s.DialogLog.TakeLast(5).Select(x=>x.Text))}.");
       if(!attempt.Accepted||(w.RuinStates[16]&1)==0){Console.WriteLine("First stop: real Hangzhou returned to gate but ruin16 not explored.");return;}
       Check(w.WorldTick==arrived&&force.TreasuryGold==cash&&w.Persons[21].ForceId==w.PlayerForceId&&(w.Items[188].Flags&4)!=0&&
          s.PlayedEvents.Contains(153)&&holding()&&force.SeaAreaInfluence[5]==43&&
          !new[]{161,51,52,85,162,163}.Any(s.PlayedEvents.Contains)&&
          new[]{179,186,160,197}.All(i=>(w.Items[i].Flags&4)==0),
          "first Hangzhou ruin only: no other gate nor requested material has been completed");
       Send(new OpenRouteMap());Dialogs();
       if(s.Screen.RouteMap?.AreaId!=5){Send(new SwitchRouteMapArea(5));Dialogs();}
       var seen=new Dictionary<int,(int Score,string? Relation)>();
       for(int page=0;page<30;page++){
         var frame=s.Screen.RouteMap!.Frame!;
         foreach(int id in frame.ForceBarIds.ToArray()) if(!seen.ContainsKey(id)){
           Send(new SelectRouteMapForce(id));Dialogs();
           var info=s.Screen.RouteMap!.Frame!.ForceInfo!;
           seen.Add(id,(info.AreaInfluence,info.RelationText));
           Console.WriteLine($"PUBLIC EA id={info.ForceId} {info.ForceName}: influence={info.AreaInfluence}, relation={info.RelationText}, intel={info.IntelLevel}, friendly={info.FriendlyValue}");
           Send(new CloseRouteMapForceInfo());Dialogs();
         }
         if(!s.Screen.RouteMap!.Frame!.CanScrollForceRight)break;
         Send(new ScrollRouteMapForces(1));Dialogs();
       }
       Check(seen.Count==4&&seen[17]==(536,"普通")&&seen[23].Score==245&&seen[20].Score==43&&seen[15].Score==0&&!s.PlayedEvents.Contains(51)&&!s.PlayedEvents.Contains(52),"same public East ranking and unplayed gates");
       Console.WriteLine($"PUBLIC #17 visible={seen.ContainsKey(17)}; E51={s.PlayedEvents.Contains(51)}, E52={s.PlayedEvents.Contains(52)}");
       Send(new CloseRouteMap());Dialogs();
       Check(w.WorldTick==arrived&&force.TreasuryGold==cash&&s.Pending.Screen==ScreenId.TownSceneView,"public audit and ruin had no time/fees");
       Console.WriteLine($"PASS actual Seoul purchase and Hangzhou #16 at {w.WorldTick}, 1,000 map + {26196-cash} resupply, zero gate fee/time, influence {influence}->{force.SeaAreaInfluence[5]}; #21/#188 retained; no #179/#186/#160/#197.");
    }
    else
    {
      Check(s.Pending.Screen==ScreenId.TownSceneView&&w.WorldTick==tick&&force.TreasuryGold==gold&&!holding()&&
         !new[]{161,51,52,85,162,163}.Any(s.PlayedEvents.Contains),
         "actual guild inspection only changed view, no map purchase/closing a material event");
      Console.WriteLine($"PASS Seoul actual public shelf investigation #169={stock.Contains(169)}; no spending, action time, map acquisition or material.");
    }
}
bool Hop(int id,string name,(int X,int Y)[] via,bool openingLanding=false){
 if(s.Pending.Screen!=ScreenId.OceanSceneView){
 Send(new EnterFacility(3));Dialogs();
 if(s.Pending.Screen==ScreenId.TownSceneView){Console.WriteLine($"Pier first-entry story: {string.Join(" | ",s.DialogLog.TakeLast(8).Select(x=>x.Text))}"); Send(new EnterFacility(3));Dialogs();}
 if(s.Pending.Screen==ScreenId.EventChoiceMenu) Console.WriteLine($"Pier options: {string.Join(" | ",s.Pending.MenuOptions?.Select(x=>x.Index+":"+x.Text)??[])}");
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
 if(s.Pending.Screen!=ScreenId.PierMenu){Console.WriteLine($"STOP before sailing: {s.Pending.Screen}, {s.Pending.Text}; stock {ship.Water}/{ship.Food}, sailors {ship.SailorCount}");return false;}
 Console.WriteLine($"Dep {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");
 Send(new SelectPierMenu(0));Dialogs();
 if(s.Pending.Screen!=ScreenId.DepartMenu){Console.WriteLine($"STOP departure mode {s.Pending.Screen}, text {s.Pending.Text}; {string.Join(" | ",s.DialogLog.TakeLast(8).Select(d=>d.Text))}");return false;}
 Send(new SelectDepartMenu(0));Dialogs(); }
 int stage=0, scan0=s.EventScans.Count, dialog0=s.DialogLog.Count;
 var played0=s.PlayedEvents.Count;
 int previousLive=LiveCrew();
 int Signed(int n)=>((n+128)&255)-128;
 for(int i=0;i<2500;i++){
  var v=s.Screen.Ocean;
  if(openingLanding&&v!=null&&previousLive!=LiveCrew()){
   Console.WriteLine($"EFFECTIVE SEA CREW change tick {w.WorldTick}: {previousLive}->{LiveCrew()}, ship register still {ship.SailorCount}, fatigue {f.Fatigue}");
   previousLive=LiveCrew();
  }
  if(s.Pending.Screen is ScreenId.NavalBattleView or ScreenId.BoardingView or ScreenId.DuelView) {
   Console.WriteLine($"STOP on first public fight screen {s.Pending.Screen} while heading to {name}, tick {w.WorldTick}, resources W/F/C {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, treasury {force.TreasuryGold}; {s.Screen.Duel}; events since depart {string.Join(',',s.PlayedEvents.Skip(played0))}; scans {string.Join(';',s.EventScans.Skip(scan0).Where(x=>x.Kind is 1 or 2 or 3).TakeLast(12).Select(x=>$"{x.Kind}/{x.W1}/{x.W2}/{x.W3}/{x.W4}"))}; latest visible {string.Join(" | ",s.DialogLog.Skip(dialog0).TakeLast(12).Select(d=>d.Text))}");
   return false;
  }
  if(v==null||v.Fatigue>=100||(openingLanding?(w.WorldTick>=144||ship.SailorCount<31):v.Water==0||v.Food==0))break;
  var p=via[stage];
  if(stage<via.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)p=via[++stage];
  int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
  bool slow=Math.Abs(Signed(heading-v.Heading))>=12;
  if(v.HalfSail!=slow)Send(new ToggleHalfSail(slow));
  int sail=Signed(v.SailAngle), target=slow?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
  if(sail!=target)Send(new TurnSail(sail>target?-4:4));
  Send(new SailStep(1,Heading:heading));Dialogs();
  if(s.Pending.Kind==PendingKind.YesNo){
   if(s.Pending.Text?.Contains(name)==true){
     int beforeDialogs=s.DialogLog.Count, beforeEvents=s.PlayedEvents.Count, beforeScans=s.EventScans.Count;
     Console.WriteLine($"BEFORE ACCEPT DOCK {name} t{w.WorldTick}, water/food {ship.Water}/{ship.Food}, registered crew {ship.SailorCount}, effective sea crew {LiveCrew()}, fatigue {f.Fatigue}, cash {force.TreasuryGold}; {s.Pending.Text}; events {string.Join(',',s.PlayedEvents)}");
     if(openingLanding)Check(w.WorldTick==77&&ship.SailorCount==31&&LiveCrew()==14,"Record/effective crew match verified before docking");
     Yes();
     Console.WriteLine($"ON DOCK {name}: new events {string.Join(',',s.PlayedEvents.Skip(beforeEvents))}; scans {string.Join(';',s.EventScans.Skip(beforeScans).Select(k=>$"{k.Kind}/{k.W1}/{k.W2}"))}; dialogues {string.Join(" | ",s.DialogLog.Skip(beforeDialogs).Select(x=>x.Text))}.");
     if(f.CurrentTownId!=id||(f.NavigationFlags&8)!=0)throw new Exception("Not docked");
     Console.WriteLine($"Dock {name} tick {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}");return true;}
   if(s.Pending.MsgId is 99 or >=70 and <=76){Check(s.AnswerYesNo(false).Accepted,"Decline");Dialogs();continue;}
   break;
  }
 }
 Console.WriteLine($"STOP going {name}, phase {stage}, {w.WorldTick}, {ship.Water}/{ship.Food}/{ship.SailorCount}, fatigue {f.Fatigue}, gold {force.TreasuryGold}; {s.Pending.Screen} {s.Pending.Text}, {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}");
 return false;
}