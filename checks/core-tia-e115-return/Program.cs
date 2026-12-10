using Uw4.Core;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var d=BotSession.GameData.Load(args[0]);
var stock=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_6.json"));
int Share(Uw4.Data.World w,int t)=>w.Towns[t].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>(int)x.SharePercent);
if(stock.Forces[21].TreasuryGold!=50000||Share(stock,67)!=0||Share(stock,68)!=0)throw new Exception("Unexpected stock baseline");
var s=GameSession.StartAtTitle(d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library);
void Check(bool x,string note) { if(!x)throw new Exception($"{note}; {s.Pending.Kind}/{s.Pending.Screen}/{s.Pending.MsgId} {s.Pending.Text}; tick {s.World.WorldTick}; events {string.Join(',',s.PlayedEvents)}; last {string.Join(" | ",s.DialogLog.TakeLast(3).Select(x=>x.Text))}"); }
void Do(PlayerAction a){var r=s.Submit(a);Check(r.Accepted,r.Reason??a.ToString()!);}
void Drain(){for(int i=0;i<950&&s.Pending.Kind==PendingKind.EventDialog;i++)Do(new AdvanceDialog());}
Do(new ChooseMenuItem(1));
Do(new ChooseMenuItem(6));
Do(new ChooseMenuItem(0));
Drain();
var w=s.World;var pf=w.Forces[w.PlayerForceId];
Console.WriteLine($"Stock #6 funds={stock.Forces[21].TreasuryGold} shares #67/#68={Share(stock,67)}/{Share(stock,68)}");
Console.WriteLine($"Title opening hero={w.ProtagonistId}, events={string.Join(',',s.PlayedEvents)}, flags0={w.EventFlags[0]}, funds={pf.TreasuryGold}, shares #67/#68={Share(w,67)}/{Share(w,68)}, tick={w.WorldTick}, screen={s.Pending.Screen}");
Check(w.ProtagonistId==6&&s.PlayedEvents.Contains(30)&&!s.PlayedEvents.Contains(114)&&pf.TreasuryGold==0&&Share(w,67)==20&&Share(w,68)==20&&(w.EventFlags[0]&1)!=0,"E30 must really run before pier");
Check(s.Pending.Screen==ScreenId.TownSceneView,"normal town after E30");
Do(new EnterFacility(3));Drain();
Console.WriteLine($"First public pier E114={s.PlayedEvents.Contains(114)}, funds={pf.TreasuryGold}, shares #67/#68={Share(w,67)}/{Share(w,68)}, tick={w.WorldTick}, screen={s.Pending.Screen}; last {string.Join(" | ",s.DialogLog.TakeLast(5).Select(x=>x.Text))}");
Check(s.PlayedEvents.Contains(114)&&pf.TreasuryGold==50000&&Share(w,67)==20&&Share(w,68)==20,"E114 restores exactly 50000 on public pier before any spending");
(int area,int total) PublicInfluence()
{
 Do(new OpenRouteMap());Drain();
 Do(new SwitchRouteMapArea(6));Drain();
 Do(new SelectRouteMapForce(21));Drain();
 var f=s.Screen.RouteMap?.Frame?.ForceInfo;
 Check(f?.ForceId==21&&f.IsPlayer,"public own force map info");
 var result=(f!.AreaInfluence,f.TotalInfluence);
 Do(new CloseRouteMapForceInfo());Drain();
 Do(new CloseRouteMap());Drain();
 return result;
}
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(true).Accepted,"public refill");Drain();}
Check(s.Pending.Screen==ScreenId.PierMenu,"public pier after loan/refill");
Do(new SelectPierMenu(3));Drain();
Check(s.Pending.Screen==ScreenId.TownSceneView,"leave departure prep to read public own influence");
var startInf=PublicInfluence();
Console.WriteLine($"Before Jamaica: region {startInf.area} world total {startInf.total}, now {pf.TreasuryGold}.");
Do(new EnterFacility(3));Drain();
Do(new SelectPierMenu(0));Drain();
Do(new SelectDepartMenu(0));Drain();
if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine($"Departure question {s.Pending.MsgId}: {s.Pending.Text}"); Check(s.AnswerYesNo(true).Accepted,"departure confirmation");Drain();}
int stage=0;
var way=new[]{(11480,8024)};
int Signed(int n)=>((n+128)&255)-128;
for(int i=0;i<2200;i++)
{
   if(s.Pending.Kind==PendingKind.YesNo && s.Pending.Text?.Contains("牙買加")==true)
   {
     Check(s.AnswerYesNo(true).Accepted,"dock Jamaica");Drain();
     break;
   }
   if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Check(s.AnswerYesNo(false).Accepted,"month report");Drain();continue;}
   if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=70 and <=76){Check(s.AnswerYesNo(false).Accepted,"not the intended port");Drain();continue;}
   var v=s.Screen.Ocean;
   Check(v!=null&&v.Water>0&&v.Food>0&&v.Fatigue<100,"safe sailing");
   var p=way[stage];
   if(stage<way.Length-1&&Math.Abs(p.Item1-v!.FleetX)<=8&&Math.Abs(p.Item2-v.FleetY)<=8)p=way[++stage];
   int heading=(int)Math.Round(Math.Atan2(p.Item1-v!.FleetX,-(p.Item2-v.FleetY))*128/Math.PI)&255;
   bool turn=Math.Abs(Signed(heading-v.Heading))>=12;
   if(v.HalfSail!=turn)Do(new ToggleHalfSail(turn));
   int trim=turn?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
   int sail=Signed(v.SailAngle);
   if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
   Do(new SailStep(1,Heading:heading));Drain();
}
Check(w.Fleets[w.PlayerFleetId].CurrentTownId==64&&s.Pending.Screen==ScreenId.TownSceneView,"formal Jamaica arrival");
Console.WriteLine($"Jamaica t{w.WorldTick}, treasury {pf.TreasuryGold}, public E31={s.PlayedEvents.Contains(31)}, E115={s.PlayedEvents.Contains(115)}, E32={s.PlayedEvents.Contains(32)}");
Do(new EnterFacility(7));Drain();
Do(new ChooseMenuItem(0));Drain();
Check(s.Pending.Kind==PendingKind.Amount&&s.Pending.MaxAmount>=s.Pending.Step*2,"two public bags quote");
int fee=s.Pending.Step*2;
uint before=pf.TreasuryGold;
Do(new CommercialInvest(fee));Drain();
Check(Share(w,64)==2&&before-pf.TreasuryGold==fee,"two bags legal price and shares");
Do(new ChooseMenuItem(7));Drain();
var endInf=PublicInfluence();
Console.WriteLine($"Jamaica public two-bag contract paid {fee}; own share {Share(w,64)}%; region influence {startInf.area}->{endInf.area}, world total {startInf.total}->{endInf.total}; treasury {pf.TreasuryGold}; tick {w.WorldTick}; E31={s.PlayedEvents.Contains(31)}, E115={s.PlayedEvents.Contains(115)}, E32={s.PlayedEvents.Contains(32)}");
Check(endInf.area<350&&!s.PlayedEvents.Contains(32),"does not buy through 350");
Check(w.WorldTick==443&&Share(w,64)==2&&s.PlayedEvents.Contains(31)&&!s.PlayedEvents.Contains(115),"same public Jamaica prefix");
uint priorTick=w.WorldTick;
uint priorGold=pf.TreasuryGold;
Do(new EnterFacility(3));Drain();
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(true).Accepted,"public refill Jamaica");Drain();}
Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(0));Drain();
bool arrived=Leg(67,"波多韋羅",new[]{(11112,8952)});
Check(arrived&&w.Fleets[w.PlayerFleetId].CurrentTownId==67&&s.Pending.Screen==ScreenId.TownSceneView,"formal home arrival");
Console.WriteLine($"Natural return to #67 t{w.WorldTick}; travel+departure {w.WorldTick-priorTick}; operational charge {priorGold-pf.TreasuryGold}. E31={s.PlayedEvents.Contains(31)}, E115 before pier={s.PlayedEvents.Contains(115)}");
Do(new EnterFacility(3));Drain();
Check(s.PlayedEvents.Contains(115)&&s.PlayedEvents.Contains(31)&&Share(w,64)==2&&!s.PlayedEvents.Contains(32),"normal E115 with Jamaica shares and no E32");
Console.WriteLine($"Public #67 pier E115=True; tick {w.WorldTick}; {s.Pending.Kind}/{s.Pending.Screen}/{s.Pending.MsgId}; last {string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text))}");
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(false).Accepted,"decline optional refill during evidence check");Drain();}
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"decline ratio change");Drain();}
if(s.Pending.Screen==ScreenId.PierMenu){Do(new SelectPierMenu(3));Drain();}
var after=PublicInfluence();
Check(after.total==41&&after.area==41,"observable regional and world total conserved");
Console.WriteLine($"Portobelo final tick {w.WorldTick}, cash {pf.TreasuryGold}, regional/world {after.area}/{after.total}, player shares 64/67/68 = {Share(w,64)}/{Share(w,67)}/{Share(w,68)}.");
bool viaHavana=args.Contains("veracruz-via-havana");
bool veracruz=viaHavana||args.Contains("veracruz-first-gate");
bool investHome=args.Contains("portobelo-commercial20");
if(args.Contains("ruin21")||veracruz||investHome||(args.Contains("st-john")||args.Contains("st-john-live-icon")))
{
   Check(w.WorldTick==641 && pf.TreasuryGold==48908 && (w.RuinStates[21]&1)==0&&s.Pending.Screen==ScreenId.TownSceneView,"untouched real homeport fixture");
   uint tick=w.WorldTick, cash=pf.TreasuryGold;
   var attempt=s.Submit(new EnterFacility(11));Drain();
   Console.WriteLine($"Public #67 gate accepted={attempt.Accepted}, reason={attempt.Reason}, last={string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text))}");
   if(attempt.Accepted)
   {
      Check((w.RuinStates[21]&1)!=0,"real first discovery");
      var found=PublicInfluence();
      Check(found.area==71&&found.total==71&&w.WorldTick==tick&&pf.TreasuryGold==cash,"zero-cost first discovery +30");
      Check(!new[]{147,148,32}.Any(s.PlayedEvents.Contains),"did not trigger unrelated material or E32");
      Console.WriteLine($"Public #21 discovered; regional/world {after.area}/{after.total}->{found.area}/{found.total}; tick {tick}->{w.WorldTick}; gold {cash}->{pf.TreasuryGold}; E147/148/32 all false.");
      if((args.Contains("st-john")||args.Contains("st-john-live-icon")))
      {
        Do(new OpenRouteMap());Drain();
        if(s.Screen.RouteMap!.AreaId!=6){Do(new SwitchRouteMapArea(6));Drain();}
        var map=s.Screen.RouteMap!;var frame=map.Frame!;
        var route=frame.Routes.SingleOrDefault(r=>r.RouteId==157);
        bool visible=route is {Points.Count:>=2}&&route.Points.All(p=>p.X is >=16 and <624&&p.Y is >=64 and <464&&!frame.Fog.Any(z=>p.X>=z.X&&p.X<z.X+z.W&&p.Y>=z.Y&&p.Y<z.Y+z.H));
        Console.WriteLine($"Public #157 visible={visible} points={string.Join(';',route?.Points??Array.Empty<(int,int)>())}");
        Do(new CloseRouteMap());Drain();
        Check(visible,"all current public route points shown");
        var path=route!.Points.Reverse().Skip(1).Select(p=>(X:map.Left+(int)Math.Round((p.X-16+0.5)*map.Width/608),Y:map.Top+(int)Math.Round((p.Y-64+0.5)*map.Height/400))).ToArray();
        Do(new EnterFacility(3));Drain();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(true).Accepted,"normal refill");Drain();}
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"unchanged ratio");Drain();}
        Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(0));Drain();
        bool berth=Leg(63,"聖約翰",path,true,args.Contains("st-john-live-icon"));
        var f=w.Fleets[w.PlayerFleetId];var h=w.Ships[f.ShipInstanceIds[0]];
        Console.WriteLine($"#157 result berth {berth}, town {f.CurrentTownId}, t{w.WorldTick}, W/F {h.Water}/{h.Food}, C {h.SailorCount}, fatigue {f.Fatigue}, treasury {pf.TreasuryGold}; {s.Pending.Screen}, E32={s.PlayedEvents.Contains(32)}.");
        Check(!berth&&f.CurrentTownId==67&&w.WorldTick==1242&&h.Water==162&&h.Food==160&&h.SailorCount==31&&f.Fatigue==13&&pf.TreasuryGold==48884&&!s.PlayedEvents.Contains(32),"actual safe stop before Saint John, not docked");
        return;
      }
      if(investHome)
      {
         Check(s.Screen.TownInfo?.TownId==67&&s.Screen.TownInfo.EconomyDev==100&&s.Screen.TownInfo.MilitaryDev==200&&
              s.Screen.TownInfo.TopForces.Any(x=>x.IsPlayerForce&&x.SharePercent==20),"observable Portobelo market anchor");
         Do(new EnterFacility(1));Drain();
         Do(new SelectTradeMenu(1));Drain();
         Check(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step==50&&s.Pending.MaxAmount==1000,"public 20-bag commercial quote");
         Do(new CommercialInvest(1000));Drain();
         Check(s.Pending.Screen==ScreenId.TradeMenu,"commercial settlement returned to trade options");
         Do(new SelectTradeMenu(3));Drain();
         var gained=PublicInfluence();
         Check(w.WorldTick==689&&cash-pf.TreasuryGold==1000&&Share(w,67)==40&&gained.area==84&&gained.total==84,
              "one payment must produce expected exact shares, 48 ticks, and +13 regional/world points");
         Check(s.PlayedEvents.Contains(115)&&!s.PlayedEvents.Contains(32)&&!s.PlayedEvents.Contains(116)&&w.Persons[36].ForceId!=w.PlayerForceId,
              "tested growth is not a #36 recruitment or E32/E116");
         Console.WriteLine($"PASS one actual Portobelo commercial payment 1000: t{tick}->{w.WorldTick}, treasury {cash}->{pf.TreasuryGold}, shares 20->40%, region/world {found.area}/{found.total}->{gained.area}/{gained.total}; E32 false, #36 absent.");
         if(args.Contains("one-maracaibo")) ObserveAndReachMaracaibo();
      }
   }
}
if(veracruz)
{
    var atHome=PublicInfluence();
    Check(w.WorldTick==641&&pf.TreasuryGold==48908&&Share(w,64)==2&&atHome==(71,71)&&
        (w.RuinStates[21]&1)!=0&&!s.PlayedEvents.Contains(32),"same live Tia route anchor after Portobelo first discovery");
    Do(new EnterFacility(3));Drain();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(true).Accepted,"public Portobelo refill");Drain();}
    uint paid=48908-pf.TreasuryGold;
    Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(0));Drain();
    var depart=s.Screen.Ocean;
    Console.WriteLine($"Veracruz departure t{w.WorldTick}, public refill paid {paid}, stores {depart?.Water}/{depart?.Food}, fatigue {depart?.Fatigue}");
    if(viaHavana)
    {
        if(!Leg(61,"哈瓦那",new[]{(11432,8104),(10520,7704),(10536,7352),(10856,7416)}))
        {
            ReportStop("Havana voyage");
            return;
        }
        var port=s.Screen.TownInfo;
        Check(port?.TownId==61&&s.Pending.Screen==ScreenId.TownSceneView&&Share(w,64)==2,"actual Havana dock with Jamaica eligibility");
        Console.WriteLine($"Havana dock t{w.WorldTick}, gold {pf.TreasuryGold}, guild shown {port!.FacilityOpen[5]}, own share {Share(w,61)}.");
        if(!port.FacilityOpen[5]){ReportStop("Havana guild closed");return;}
        Do(new EnterFacility(5));Drain();
        Do(new SelectGuildMenu(0));Drain();
        bool sells=s.Pending.ItemIds?.Contains(173)==true;
        Console.WriteLine($"Havana shop #173 available {sells}; UI list {string.Join(',',s.Pending.ItemIds??Array.Empty<int>())}.");
        if(!sells)
        {
           Check(w.WorldTick==2328&&pf.TreasuryGold==48396&&s.Pending.Screen==ScreenId.ItemSelectView&&s.Pending.ItemIds!.SequenceEqual(new[]{13})&&
             Share(w,64)==2&&(w.Items[173].Flags&4)==0&&!s.PlayedEvents.Contains(32)&&w.Persons[36].ForceId!=w.PlayerForceId,
             "actual Havana observed stock and no payment/movement at first stop");
           Console.WriteLine("PASS Havana t2328: public shelf has only #13. No #173 quote or payment, no continued sailing to Veracruz; Jamaica remains 2%.");
           return;
        }
        Do(new SelectItemSlot(173));Drain();
        Do(new ConfirmItemInfo());Drain();
        string quote=s.Pending.Text??"";
        string normalized=quote.Normalize(System.Text.NormalizationForm.FormKC).Replace(",","");
        Console.WriteLine($"Havana #173 public quote msg {s.Pending.MsgId}: {quote}");
        if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=1260||!System.Text.RegularExpressions.Regex.IsMatch(normalized,@"(?<!\d)2000(?!\d)")||pf.TreasuryGold<2000)
        {
            if(s.Pending.Kind==PendingKind.YesNo){Check(s.AnswerYesNo(false).Accepted,"decline changed public quote");Drain();}
            ReportStop("Havana quote outside verified price");
            return;
        }
        var purchase=(w.WorldTick,pf.TreasuryGold);
        Check(s.AnswerYesNo(true).Accepted,"buy exact publicly quoted #173");Drain();
        Check(w.WorldTick==purchase.WorldTick&&purchase.TreasuryGold-pf.TreasuryGold==2000&&(w.Items[173].Flags&4)!=0,"formal #173 in holdings at exact payment");
        if(s.Pending.Screen==ScreenId.ItemSelectView){Do(new CancelItemSelect());Drain();}
        Do(new SelectGuildMenu(5));Drain();
        Console.WriteLine($"Bought actual #173 for 2000 at t{w.WorldTick}, treasury {pf.TreasuryGold}.");
        uint departureCash=pf.TreasuryGold;
        Do(new EnterFacility(3));Drain();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(true).Accepted,"public Havana refill");Drain();}
        Console.WriteLine($"Havana pier public refill {departureCash-pf.TreasuryGold}, t{w.WorldTick}.");
        Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(0));Drain();
    }
    var course=viaHavana
      ?new[]{(10536,7352),(10104,7368),(9304,7832)}
      :new[]{(11432,8104),(10520,7704),(10536,7352),(10104,7368),(9304,7832)};
    if(Leg(65,"委拉克路斯",course))
    {
        Check(w.Fleets[w.PlayerFleetId].CurrentTownId==65&&s.Pending.Screen==ScreenId.TownSceneView,"true Veracruz dock");
        uint dockedAt=w.WorldTick,cash=pf.TreasuryGold;
        var beforeGate=PublicInfluence();
        Console.WriteLine($"Veracruz Tia dock {dockedAt}, gold {cash}, shares Veracruz {Share(w,65)} Jamaica {Share(w,64)}, world {beforeGate.total}, public gate {s.Screen.TownInfo?.FacilityOpen[11]}.");
        var gate=s.Submit(new EnterFacility(11));Drain();
        Console.WriteLine($"Veracruz gate accepted {gate.Accepted}/{gate.Reason}; {string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text))}");
        var postGate=PublicInfluence();
        if(viaHavana)
        {
           Check(gate.Accepted&&s.Pending.Screen==ScreenId.TownSceneView&&
             (w.RuinStates[20]&1)!=0&&beforeGate==(71,71)&&postGate==(101,101)&&
             w.WorldTick==dockedAt&&pf.TreasuryGold==cash&&Share(w,64)==2&&
             !s.PlayedEvents.Contains(32)&&w.Persons[36].ForceId!=w.PlayerForceId,
             "actual #20 discovery from purchased map, still below E32");
           Console.WriteLine($"PASS via Havana actual Veracruz #20 discovery at {dockedAt}, local/world 71->101, gold {cash}, gate zero fee/time, E160 {s.PlayedEvents.Contains(160)}, Jamaica 2%, #36 absent.");
           return;
        }
        Check(gate.Accepted&&s.Pending.Screen==ScreenId.TownSceneView&&s.PlayedEvents.Contains(160)&&
           s.DialogLog.Any(x=>x.Text?.Contains("沒有地圖就不能繼續前進")==true)&&
           dockedAt==2640&&cash==48396&&paid==24&&w.WorldTick==dockedAt&&pf.TreasuryGold==cash&&
           (w.Items[173].Flags&4)==0&&(w.RuinStates[20]&1)==0&&beforeGate==(71,71)&&postGate==beforeGate&&
           Share(w,64)==2&&!s.PlayedEvents.Contains(32)&&w.Persons[36].ForceId!=w.PlayerForceId,
           "expected exact legal Veracruz docking and true no-map E160 boundary.");
        Console.WriteLine($"PASS actual Veracruz dock without map at {dockedAt}: name/sign visible yet E160 denied ruin #20. World {beforeGate.total}->{postGate.total}, gate fee/time zero, Jamaica 2%, #36 absent.");
    }
    else {ReportStop("Veracruz voyage"); return;}
}
void ReportStop(string label)
{
    var o=s.Screen.Ocean; var fleet=w.Fleets[w.PlayerFleetId];
    Console.WriteLine($"{label}: first stop t{w.WorldTick}, screen {s.Pending.Screen}, x/y {o?.FleetX}/{o?.FleetY}, last dock {fleet.CurrentTownId}, navigation {fleet.NavigationFlags}; stores {o?.Water}/{o?.Food}, fatigue {o?.Fatigue}, gold {pf.TreasuryGold}, Jamaica {Share(w,64)}, E32 {s.PlayedEvents.Contains(32)}");
}
bool Leg(int dest,string name,(int X,int Y)[] path,bool bounded=false,bool liveIcon=false)
{
 uint? firstIcon=null;
 int i=0, lastPhase=-1; uint bestAt=w.WorldTick; double best=double.MaxValue;
 for(int n=0;n<(dest is 61 or 65?3000:1900);n++)
 {
   if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.Text?.Contains(name)==true){Check(s.AnswerYesNo(true).Accepted,"formal dock");Drain();return true;}
   if(s.Pending.Kind==PendingKind.YesNo&&(s.Pending.MsgId is 99 or >=70 and <=76 || s.Pending.Text?.Contains("支援嗎")==true)){Check(s.AnswerYesNo(false).Accepted,"decline optional");Drain();continue;}
   if(s.Screen.Ocean is not {} v||v.Water==0||v.Food==0||v.Fatigue>=90) {Console.WriteLine($"Stop to {name}: {s.Pending.Screen}/{s.Pending.MsgId} {s.Pending.Text}, tick {w.WorldTick}.");return false;}
   var p=path[i];
   if(i<path.Length-1&&Math.Abs(p.X-v.FleetX)<=8&&Math.Abs(p.Y-v.FleetY)<=8)p=path[++i];
   if(bounded)
   {
     if(i!=lastPhase){lastPhase=i;bestAt=w.WorldTick;best=double.MaxValue;}
     double d=Math.Sqrt(Math.Pow(p.X-v.FleetX,2)+Math.Pow(p.Y-v.FleetY,2));
     if(d+16<best){best=d;bestAt=w.WorldTick;}
     if(v.Water<35||v.Food<35||v.Fatigue>=80||w.WorldTick-bestAt>=96||n>=900)
     {if(liveIcon&&firstIcon!=1143)throw new InvalidOperationException("Expected first live icon at t1143 in this mode.");Console.WriteLine($"#157 bounded stop phase {i}, stall {w.WorldTick-bestAt}, W/F{v.Water}/{v.Food}, fatigue{v.Fatigue}, first visible target icon {firstIcon}.");return false;}
   }
   if(liveIcon&&i==path.Length-1&&v.Scene is {} scene&&scene.GroundIcons.FirstOrDefault(x=>x.TownId==dest) is {} icon)
   {
       firstIcon??=w.WorldTick;
       p=scene.TexelToWorld(icon.Left+16,icon.Top+16);
   }
   int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
   bool turn=Math.Abs(Signed(heading-v.Heading))>=12;
   if(v.HalfSail!=turn)Do(new ToggleHalfSail(turn));
   int trim=turn?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
   int sail=Signed(v.SailAngle);
   if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
   Do(new SailStep(1,Heading:heading));Drain();
 }
 return false;
}

void ObserveAndReachMaracaibo()
{
 const int origin=67, dest=68;
 uint tick=w.WorldTick,cash=pf.TreasuryGold;
 Check(tick==689&&cash==47908&&Share(w,67)==40&&Share(w,68)==20,"exact measured lawful opening anchor");
 Do(new OpenRouteMap());Drain();Do(new SwitchRouteMapArea(6));Drain();
 var map=s.Screen.RouteMap!;var ff=map.Frame!;
 var a=ff.Ports.FirstOrDefault(x=>x.TownId==origin);var b=ff.Ports.FirstOrDefault(x=>x.TownId==dest);
 var line=ff.Routes.FirstOrDefault(x=>x.RouteId==159);
 bool Visible((int X,int Y) p)=>p.X is >=16 and <624 && p.Y is >=64 and <464 && !ff.Fog.Any(r=>p.X>=r.X&&p.X<r.X+r.W&&p.Y>=r.Y&&p.Y<r.Y+r.H);
 Console.WriteLine($"Public route #159, named endpoints {a?.Tooltip} / {b?.Tooltip}; points {string.Join(';',line?.Points??Array.Empty<(int,int)>())}; share67/68 {Share(w,67)}/{Share(w,68)}.");
 bool ready=a is not null&&b is not null&&a.Tooltip.Contains("波多韋羅")&&b.Tooltip.Contains("馬拉開波")&&line is not null&&line.Points.Count>=2&&Visible((a.X+8,a.Y+8))&&Visible((b.X+8,b.Y+8))&&line.Points.All(Visible);
 var points=line?.Points.ToArray()??Array.Empty<(int X,int Y)>();
 if(ready){
    int D((int X,int Y) p,int x,int y)=>Math.Abs(p.X-x)+Math.Abs(p.Y-y);
    if(D(points[0],a!.X+8,a.Y+8)>D(points[^1],a.X+8,a.Y+8))Array.Reverse(points);
    ready=D(points[0],a.X+8,a.Y+8)<=3&&D(points[^1],b!.X+8,b.Y+8)<=3;
 }
 var path=points.Skip(1).Select(q=>(X:map.Left+(int)Math.Round((q.X-16+0.5)*map.Width/608),Y:map.Top+(int)Math.Round((q.Y-64+0.5)*map.Height/400))).ToArray();
 Do(new CloseRouteMap());Drain();
 if(!ready){Console.WriteLine("STOP read-only: previous/new named overseas harbor not both charted with route 159; no new sailing or spend.");return;}
 Check(w.WorldTick==tick&&pf.TreasuryGold==cash&&w.Fleets[w.PlayerFleetId].CurrentTownId==origin,"chart must not change state");
 Do(new EnterFacility(3));Drain();
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){Check(s.AnswerYesNo(true).Accepted,"ordinary refill");Drain();}
 Check(s.Pending.Screen==ScreenId.PierMenu,"ordinary pier departure");
 Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(0));Drain();
 var f=w.Fleets[w.PlayerFleetId];var ship=w.Ships[f.ShipInstanceIds[0]];
 uint depart=w.WorldTick, progress=depart;int best=int.MaxValue,stage=0;int crew=ship.SailorCount;
 for(int j=0;j<950;j++){
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.Text?.Contains("馬拉開波")==true){Check(s.AnswerYesNo(true).Accepted,"named Maracaibo docking");Drain();break;}
    if(s.Screen.Ocean is not {} v||s.Pending.Screen!=ScreenId.OceanSceneView||w.WorldTick-depart>=900||w.WorldTick-progress>=96||ship.SailorCount!=crew||v.Water<30||v.Food<30||v.Fatigue>=60){
      Console.WriteLine($"STOP route159 first public safety guard t{w.WorldTick}, last {f.CurrentTownId}, resources {ship.Water}/{ship.Food}, crew {ship.SailorCount}, cash {pf.TreasuryGold}, {s.Pending.Screen}; no second try.");return;
    }
    var target=path[stage];int dist=Math.Abs(target.X-v.FleetX)+Math.Abs(target.Y-v.FleetY);
    if(stage<path.Length-1&&dist<=16){stage++;best=int.MaxValue;progress=w.WorldTick;target=path[stage];}
    var mark=v.Scene?.GroundIcons.FirstOrDefault(h=>h.TownId==dest);
    if(stage==path.Length-1&&mark is not null)target=v.Scene!.TexelToWorld(mark.Left+16,mark.Top+16);
    dist=Math.Abs(target.X-v.FleetX)+Math.Abs(target.Y-v.FleetY);
    if(dist+4<=best){best=dist;progress=w.WorldTick;}
    int heading=(int)Math.Round(Math.Atan2(target.X-v.FleetX,-(target.Y-v.FleetY))*128/Math.PI)&255;
    bool turn=Math.Abs(Signed(heading-v.Heading))>=12;
    if(v.HalfSail!=turn)Do(new ToggleHalfSail(turn));
    int trim=turn?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
    int sail=Signed(v.SailAngle);if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
    Do(new SailStep(1,Heading:heading));Drain();
 }
 if(f.CurrentTownId!=dest||s.Pending.Screen!=ScreenId.TownSceneView||(f.NavigationFlags&8)!=0){Console.WriteLine("No new genuine berth.");return;}
 var infl=PublicInfluence();
 Console.WriteLine($"PASS new named Maracaibo: t{tick}->{w.WorldTick}, cash {cash}->{pf.TreasuryGold}, E32={s.PlayedEvents.Contains(32)}, world influence 84->{infl.total}, own share {Share(w,dest)}, crew {ship.SailorCount}; no new payment or onward route.");
 if(args.Contains("public-personnel"))
 {
  Check(w.WorldTick==1016&&pf.TreasuryGold==47884&&f.CurrentTownId==68&&infl.total==84&&ship.SailorCount==31,"exact current Maracaibo berth");
  const int room=7;
  uint start=w.WorldTick,c0=pf.TreasuryGold;
  var before=w.FlagshipCabinPersonIds.ToArray();
  Do(new OpenDeck());Drain();
  Do(new DeckOp(DeckOpKind.Slot,room));Drain();
  var recommendation=s.Screen.Panel as RecommendPanel;
  Console.WriteLine($"Maracaibo public slot7 recommendation shown={recommendation is not null}, UI {s.Pending.Screen}, threshold {recommendation?.Threshold}; qualified={string.Join(';',recommendation?.Candidates.Select(c=>$"{c.PersonId}/{c.Value}/{c.Assigned}")??Array.Empty<string>())}.");
  if(recommendation is not null)Do(new PanelOp(PanelOpKind.Cancel));
  else if(s.Pending.Screen!=ScreenId.DeckView)throw new InvalidOperationException($"Unknown public panel: {s.Pending.Screen}.");
  Drain();
  Do(new DeckOp(DeckOpKind.Leave));Drain();
  Check(s.Pending.Screen==ScreenId.TownSceneView&&w.FlagshipCabinPersonIds.SequenceEqual(before),"read-only captain/roster unchanged");
  Do(new EnterFacility(3));Drain();
  for(int n=0;n<3&&s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962;n++){Check(s.AnswerYesNo(false).Accepted,"decline optional resupply or ratio");Drain();}
  Check(s.Pending.Screen==ScreenId.PierMenu,"ordinary public pier");
  Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(1));Drain();
  var pick=s.Screen.RouteMap?.Frame?.Picks.FirstOrDefault(x=>x.TownId==67);
  Console.WriteLine($"#159 from #68 public auto target #67 present {pick is not null} enabled {pick?.Enabled} named {pick?.Tooltip.Contains("波多韋羅")}; existing measurement occupant {before[7]}, captain occupant {before[14]}. No target selected.");
  Do(new CloseAutoSailTarget());Drain();Check(s.Pending.Screen==ScreenId.PierMenu,"stay in pier after cancelling auto");
  Do(new SelectPierMenu(3));Drain();Check(s.Pending.Screen==ScreenId.TownSceneView,"still same town");
  if(recommendation?.Candidates.Any(c=>!c.Assigned&&c.Value>=recommendation.Threshold)!=true||pick?.Enabled!=true){
     Do(new OpenRouteMap());Drain();Do(new SwitchRouteMapArea(6));Drain();
     var ff2=s.Screen.RouteMap!.Frame!;
     var x=ff2.Ports.SingleOrDefault(v=>v.TownId==68);var y=ff2.Ports.SingleOrDefault(v=>v.TownId==71);
     var l=ff2.Routes.SingleOrDefault(v=>v.RouteId==92);
     bool V((int X,int Y) p)=>p.X is >=16 and <624&&p.Y is >=64 and <464&&!ff2.Fog.Any(r=>p.X>=r.X&&p.X<r.X+r.W&&p.Y>=r.Y&&p.Y<r.Y+r.H);
     int Dist((int X,int Y) p,int x1,int y1)=>Math.Abs(p.X-x1)+Math.Abs(p.Y-y1);
     bool centered=l is {Points.Count:>=2}&&x is not null&&y is not null&&
        ((Dist(l.Points[0],x.X+8,x.Y+8)<=3&&Dist(l.Points[^1],y.X+8,y.Y+8)<=3)||(Dist(l.Points[^1],x.X+8,x.Y+8)<=3&&Dist(l.Points[0],y.X+8,y.Y+8)<=3));
     Console.WriteLine($"Public #92 points {l?.Points.Count}, all visible {l is not null&&l.Points.All(V)}, centered endpoints {centered}, origin {x?.Tooltip}, destination {y?.Tooltip}.");
     Do(new CloseRouteMap());Drain();
  }
  Check(w.WorldTick==start&&pf.TreasuryGold==c0&&f.CurrentTownId==68&&(f.NavigationFlags&8)==0&&w.FlagshipCabinPersonIds.SequenceEqual(before),"no time/cash/travel/assignment");
  Console.WriteLine($"STOP t{w.WorldTick}, cash{pf.TreasuryGold}, crew{ship.SailorCount}, at Maracaibo; no assignment/expense/departure.");
  return;
 }
 if(!args.Contains("quote-pearl"))return;
 Check(w.WorldTick==1016&&pf.TreasuryGold==47884&&f.CurrentTownId==68&&infl.total==84&&ship.SailorCount==31,"exact current Maracaibo berth");
 uint quoteTick=w.WorldTick, quoteCash=pf.TreasuryGold;
 Do(new EnterFacility(1));Drain();Do(new SelectTradeMenu(0));Drain();
 var market=s.Screen.Trading;
 Check(s.Pending.Screen==ScreenId.TradingView&&market is not null,"normal public market");
 var pearl=market!.Offers.SingleOrDefault(x=>x.CommodityId==73);
 var slots=market.CargoSlots.Where(x=>x.IsRoom).ToArray();
 int free=slots.Count(x=>!x.CommodityId.HasValue), count=market.Ships.Count(x=>x.HasShip);
 Check(count==1,"one ship exposes all fleet slots");
 Console.WriteLine($"PUBLIC Maracaibo t{quoteTick}: pearl present {pearl is not null}, price {pearl?.Price}, grade {pearl?.Grade}, legal visible quota {pearl?.Remaining}, double {pearl?.DoublePrice}; active slots {slots.Length}, empty {free}, slot cargos {string.Join('/',slots.Select(x=>x.CommodityId?.ToString()??"empty"))}; cash {quoteCash}; hull W/F {ship.Water}/{ship.Food}, fatigue {f.Fatigue}.");
 Console.WriteLine($"Public offers: {string.Join(" | ",market.Offers.Select(o=>$"#{o.CommodityId} {o.Price}, quota {o.Remaining}"))}.");
 Check(pearl is null&&free==3,"measured offer absent despite free cargo space");
 Check(w.WorldTick==quoteTick&&pf.TreasuryGold==quoteCash&&market.TotalExpense==0&&market.TotalIncome==0,"read-only quote must change nothing");
 if(args.Contains("reverse-control")){ ObserveEmptyReturn();return; }
 Console.WriteLine("STOP public quote only; no purchase or new departure.");
}


void ObserveEmptyReturn()
{
 const int origin=68,dest=67;const uint cashFloor=45000;
 Check(w.WorldTick==1016&&pf.TreasuryGold==47884&&s.Pending.Screen==ScreenId.TradingView,"same baseline");
 // Normal public view captures quotes; no counterpart quote from destination before sailing.
 var offer=s.Screen.Trading!.Offers.SingleOrDefault(x=>x.CommodityId==7);
 Check(offer is {Price:440,Remaining:4,DoublePrice:false},"known single unit legal quote");
 var f=w.Fleets[w.PlayerFleetId];var ship=w.Ships[f.ShipInstanceIds[0]];
 Do(new CancelTrade());Drain();Do(new SelectTradeMenu(3));Drain();
 Do(new OpenRouteMap());Drain();Do(new SwitchRouteMapArea(6));Drain();
 var map=s.Screen.RouteMap!;var frame=map.Frame!;
 var a=frame.Ports.SingleOrDefault(x=>x.TownId==origin);var b=frame.Ports.SingleOrDefault(x=>x.TownId==dest);var line=frame.Routes.SingleOrDefault(x=>x.RouteId==159);
 bool Visible((int X,int Y) p)=>p.X is >=16 and <624&&p.Y is >=64 and <464&&!frame.Fog.Any(r=>p.X>=r.X&&p.X<r.X+r.W&&p.Y>=r.Y&&p.Y<r.Y+r.H);
 Check(a is not null&&b is not null&&a.Tooltip.Contains("馬拉開波")&&b.Tooltip.Contains("波多韋羅")&&line is not null&&line.Points.Count>=2&&line.Points.All(Visible)&&Visible((a.X+8,a.Y+8))&&Visible((b.X+8,b.Y+8)),"complete current chart #159 no hidden route");
 int D((int X,int Y) p,int x,int y)=>Math.Abs(p.X-x)+Math.Abs(p.Y-y);
 var points=line!.Points.ToArray();if(D(points[0],a!.X+8,a.Y+8)>D(points[^1],a.X+8,a.Y+8))Array.Reverse(points);
 Check(D(points[0],a.X+8,a.Y+8)<=3&&D(points[^1],b!.X+8,b.Y+8)<=3,"lawful named chart anchors");
 var path=points.Skip(1).Select(q=>(X:map.Left+(int)Math.Round((q.X-16+0.5)*map.Width/608),Y:map.Top+(int)Math.Round((q.Y-64+0.5)*map.Height/400))).ToArray();
 Do(new CloseRouteMap());Drain();
 uint beforeSail=pf.TreasuryGold;
 Do(new EnterFacility(3));Drain();
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){
   Check(s.AnswerYesNo(false).Accepted,"decline unnecessary refill (179/177)");Drain();
 }
 if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"maintain current ratios");Drain();}
 Check(s.Pending.Screen==ScreenId.PierMenu&&pf.TreasuryGold>=cashFloor&&ship.Water>=140&&ship.Food>=140,"known safe reserves before departure");
 Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(0));Drain();
 uint start=w.WorldTick,progress=start;int top=int.MaxValue,k=0,crew=ship.SailorCount;
 for(int step=0;step<900;step++){
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.Text?.Contains("波多韋羅")==true){Check(s.AnswerYesNo(true).Accepted,"true event dock");Drain();break;}
    if(s.Screen.Ocean is not {} v||s.Pending.Screen!=ScreenId.OceanSceneView||w.WorldTick-start>=900||w.WorldTick-progress>=96||ship.SailorCount!=crew||v.Water<30||v.Food<30||v.Fatigue>=60||pf.TreasuryGold<cashFloor){
      Console.WriteLine($"STOP reverse #159 first guard (no purchase), stage={k}, at t{w.WorldTick}, last {f.CurrentTownId}, state {s.Pending.Screen}, weather/read only; no retry.");break;
    }
    var q=path[k];int dist=D(q,v.FleetX,v.FleetY);
    if(k<path.Length-1&&dist<=16){k++;top=int.MaxValue;progress=w.WorldTick;q=path[k];}
    var icon=v.Scene?.GroundIcons.FirstOrDefault(z=>z.TownId==dest);
    if(k==path.Length-1&&icon is not null)q=v.Scene!.TexelToWorld(icon.Left+16,icon.Top+16);
    dist=D(q,v.FleetX,v.FleetY);if(dist+4<=top){top=dist;progress=w.WorldTick;}
    int head=(int)Math.Round(Math.Atan2(q.X-v.FleetX,-(q.Y-v.FleetY))*128/Math.PI)&255;
    bool turn=Math.Abs(Signed(head-v.Heading))>=12;if(v.HalfSail!=turn)Do(new ToggleHalfSail(turn));
    int trim=turn?64:Math.Clamp(Signed(v.WindAngle-head)/2,-40,40)/4*4;
    int sail=Signed(v.SailAngle);if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
    Do(new SailStep(1,Heading:head));Drain();
 }
 bool dock=f.CurrentTownId==dest&&(f.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView;
 Console.WriteLine($"REVERSE RESULT (no purchase), dock={dock}, depart t{start}, endpoint t{w.WorldTick}, cash {beforeSail}->{pf.TreasuryGold}, hull W/F {ship.Water}/{ship.Food}, crew {ship.SailorCount}, fatigue {f.Fatigue}, state {s.Pending.Screen}.");
 Check(!dock&&w.WorldTick==1550&&pf.TreasuryGold==47406&&ship.SailorCount==31,
        "known no-purchase stop, not a complete return");
}
