using Uw4.Algo.Calculators;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Events;
using Uw4.Core.Persistence;

bool east=args.Skip(1).SequenceEqual(new[]{"e243-goa"});
string? modeArg=args.Skip(1).SingleOrDefault();
bool cargoAB=modeArg=="cargo-ab";
bool skipKarachi=modeArg=="legal-west-africa-skip";
bool skipLuandaRest=modeArg=="legal-west-george-skip-rest";
bool toLisbon=modeArg=="legal-west-lisbon";
bool battleKeep=modeArg=="legal-west-e31-keep";
bool battleBeam=modeArg=="legal-west-e31-beam";
bool battleAnchor=modeArg=="legal-west-e31-anchor";
bool battleUpgrade=modeArg=="legal-west-e31-upgrade";
bool battleRepair=modeArg=="legal-west-e31-repair";
bool prepBattle=battleUpgrade||battleRepair;
bool stagedArc=modeArg=="legal-west-e31-staged-arc";
bool holdArc=modeArg=="legal-west-e31-hold-arc";
bool gunnerTest=stagedArc||holdArc||modeArg=="legal-west-e31-gunner";
bool checkBattle=gunnerTest||prepBattle||battleAnchor||battleKeep||battleBeam;
bool checkE31=checkBattle||modeArg=="legal-west-alexandria-e31";
bool indiaE254London=modeArg=="legal-india-london-south";
bool veracruzGuildList=modeArg=="legal-west-veracruz-guild-quote";
bool veracruzContractMarket=veracruzGuildList||modeArg=="legal-west-veracruz-contract-market";
bool veracruzContractQuote=veracruzContractMarket||modeArg=="legal-west-veracruz-contract-quote";
bool veracruzIntel=modeArg=="legal-west-e254-veracruz-intel";
bool maldonadoObserve=modeArg=="legal-west-e254-veracruz-observe";
bool veracruzCanary=modeArg=="legal-west-veracruz-return-canary";
bool veracruzReturn=veracruzCanary||modeArg=="legal-west-veracruz-return-azores";
bool havanaDeclaration=modeArg=="legal-west-veracruz-havana-declaration";
bool havanaFitAttack=modeArg=="legal-west-veracruz-havana-fit-bounded";
bool havanaBounded=havanaFitAttack||modeArg=="legal-west-veracruz-havana-bounded";
bool havanaArena=havanaBounded||modeArg=="legal-west-veracruz-havana-arena";
bool havanaFit=havanaFitAttack||modeArg=="legal-west-veracruz-havana-fit";
bool havanaTarget=havanaFit||havanaArena||modeArg=="legal-west-veracruz-havana-target";
bool havanaSecondIntel=havanaTarget||modeArg=="legal-west-veracruz-havana-second-intel";
bool havanaFirstIntel=havanaSecondIntel||modeArg=="legal-west-veracruz-havana-first-intel";
bool havanaOutports=modeArg=="legal-west-veracruz-havana-known-outports";
bool havanaStaff=modeArg=="legal-west-veracruz-havana-staff";
bool havanaSighting=havanaOutports||havanaStaff||havanaFirstIntel||havanaDeclaration||modeArg=="legal-west-veracruz-havana-sighting";
bool veracruzCrewPrep=havanaSighting||modeArg=="legal-west-veracruz-boarding-prepare";
bool veracruzReadiness=veracruzCrewPrep||modeArg=="legal-west-veracruz-boarding-readiness";
bool westE254BristolRest=veracruzContractQuote||veracruzReadiness||veracruzReturn||maldonadoObserve||veracruzIntel||modeArg=="legal-west-e254-london-veracruz-rest";
bool westE254Veracruz=westE254BristolRest||modeArg=="legal-west-e254-london-veracruz";
bool quoteNorth=modeArg=="legal-west-e254-london-quote";
bool westE254London=quoteNorth||westE254Veracruz||modeArg=="legal-west-e254-london";
bool returning=modeArg is "legal-east-india-return" or "legal-west-india-return";
bool heavyFlag=modeArg=="legal-west-heavy-flag";
bool checkHeavy=heavyFlag||modeArg=="legal-west-heavy-control";
bool toAlex=westE254London||checkHeavy||modeArg=="legal-west-india-return"||checkE31||modeArg=="legal-west-alexandria";
bool cashProbe=modeArg=="cash-iberia-gate";
bool atlantic=modeArg=="legal-west-london-atlantic";
bool london=atlantic||modeArg=="legal-west-london";
bool toMed=london||cashProbe||toAlex||modeArg=="legal-west-tunis";
bool toIberia=toMed||toLisbon||modeArg=="legal-west-seville";
bool tackNorth=toIberia||modeArg=="legal-west-canary-tack";
bool fullNorth=tackNorth||modeArg=="legal-west-canary-full";
bool north=fullNorth||modeArg=="legal-west-canary";
bool georgeRefit=north||skipLuandaRest||modeArg=="legal-west-george-refit";
bool george=georgeRefit||modeArg=="legal-west-george";
bool sofala=george||modeArg=="legal-west-sofala";
bool mogadishu=sofala||modeArg=="legal-west-mogadishu";
bool continueWest=skipKarachi||mogadishu||modeArg=="legal-west-africa";
bool indiaDirect=modeArg=="legal-east-india-direct";
bool lateCanary=modeArg=="legal-east-late-e254-visible-canary";
bool lateSeville=lateCanary||modeArg=="legal-east-late-e254-visible-seville";
bool lateCeuta=lateSeville||modeArg=="legal-east-late-e254-ceuta";
bool canaryContract=modeArg=="legal-east-canary-first-contract";
bool eastDetourRecover=canaryContract||lateCeuta||modeArg=="legal-east-detour-sao-tome-recover";
bool eastDetourSaoTome=eastDetourRecover||modeArg=="legal-east-detour-sao-tome";
bool eastDetourWest=eastDetourSaoTome||modeArg=="legal-east-detour-west-anchor";
bool eastAlex=indiaE254London||eastDetourWest||modeArg=="legal-east-india-return"||modeArg=="legal-east-alexandria";
bool asiaRuinShark=modeArg=="legal-east-hangzhou-ruin-shark-separation";
bool asiaRuinCape=asiaRuinShark||modeArg=="legal-east-hangzhou-ruin-cape-stop";
bool realTrendRoute=modeArg=="legal-east-hangzhou-ruin-real-trends";
bool asiaRuinGeorge=realTrendRoute||asiaRuinCape||modeArg=="legal-east-hangzhou-ruin-saint-george";
bool eastGeorge=asiaRuinGeorge||eastAlex||modeArg=="legal-east-george";
bool eastAfrica=eastGeorge||modeArg=="legal-east-africa";
bool eastSocotra=eastAfrica||modeArg=="legal-east-socotra";
bool asiaRuinCalicut=asiaRuinGeorge||modeArg=="legal-east-hangzhou-ruin-calicut";
bool asiaReturnRest=modeArg=="legal-east-return-rest";
bool asiaReturn=asiaReturnRest||modeArg=="legal-east-return";
bool asiaRefittedIndia=asiaRuinCalicut||eastDetourWest||modeArg=="legal-east-return-refit-calicut";
bool asiaReturnRefit=asiaRefittedIndia||modeArg=="legal-east-return-refit";
bool asiaReturnIndia=modeArg=="legal-east-return-14holds-stop";
bool asiaMacau=asiaReturnRefit||asiaReturnIndia||modeArg=="legal-east-return-macau";
bool asiaSeoulGate=asiaRuinCalicut||modeArg=="legal-east-seoul-hangzhou-ruin";
bool asiaSaekiMap=modeArg=="legal-east-seoul-saeki-map";
bool asiaSeoul=asiaSaekiMap||asiaSeoulGate||asiaMacau||asiaReturn||modeArg=="legal-east-seoul";
bool asia=asiaSeoul||modeArg is "legal-east-aceh" or "legal-east-brunei";
bool asiaBrunei=asiaSeoul||modeArg=="legal-east-brunei";
bool earlyE225Recovery=modeArg=="legal-east-e225-las-palmas-recovery";
bool earlyE225Rest=earlyE225Recovery||modeArg=="legal-east-e225-alexandria-rest";
bool earlyE225Alex=earlyE225Rest||modeArg=="legal-east-e225-alexandria";
bool earlyE225=earlyE225Alex||modeArg=="legal-east-e225-socotra";
bool earlyE225Control=modeArg=="legal-east-e225-socotra-control";
bool indiaPreGate=earlyE225||earlyE225Control||asia||eastSocotra||modeArg=="legal-east-india-pregate";
bool indiaMaterial=indiaPreGate||indiaDirect||modeArg=="legal-east-india-material";
bool directIndia=indiaMaterial||modeArg=="legal-east-india-gate";
bool calicutQuote=modeArg=="legal-east-calicut-quote";
bool calicut=directIndia||calicutQuote||modeArg=="legal-east-calicut";
bool legalEast=calicut||modeArg=="legal-east";
bool legalWest=continueWest||modeArg=="legal-west"||legalEast;
bool lean=cargoAB||legalWest||modeArg is "legal-min" or "legal-min14";
bool legal=lean||modeArg is "legal" or "legal14";
bool refitOpening=modeArg is "legal14" or "legal-min14";
bool early=modeArg is "early" or "early-no-esp" or "early-no-nago";
int missingForce=modeArg=="early-no-esp"?12:modeArg=="early-no-nago"?14:-1;
bool extend=east||early||modeArg=="e243";
var data=BotSession.GameData.Load(args[0]);
var observedRoutes = new List<FixedHorizonTradeComparison.ObservedCycle>();
foreach(bool prepared in new[]{false,true})
foreach(bool buy in new[]{false,true})
{
    if(legal&&(prepared||(!cargoAB&&buy)))continue;
    if(extend&&!(prepared&&buy))continue;
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.CurrentFacilityId=13;
    if(missingForce>=0)w.Forces[missingForce].CapitalTownId=98; // Single-condition negative fixture, not an accomplished defeat.
    var fleet=w.Fleets[w.PlayerFleetId];
    if(fleet.CurrentTownId!=38) throw new InvalidOperationException("Expected a Basra starting state");
    var hull=w.Ships[fleet.ShipInstanceIds[0]];
    var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    if(prepared)
    {
        // Independent prepared fixture: use an E37 crew recruit, no change to port ownership or chart flags.
        w.FlagshipCabinPersonIds[7]=32;
        w.Persons[32].ForceId=w.PlayerForceId;
    }
    var gold=w.Forces[w.PlayerForceId];
    uint start=w.WorldTick, startGold=gold.TreasuryGold;
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,eventState:legal?new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i is not (37 or 38 or 143) && !(legalWest && i==243) && !(mogadishu && i==156) && !(sofala && i==76) && !(george && i is (107 or 117)) && !(calicut && i==118) && !(directIndia && i==100) && !(indiaMaterial && i is (101 or 102 or 197 or 103 or 198)) && !(indiaPreGate && i==224) && !((earlyE225||earlyE225Control) && i==225) && !(asia && i is (93 or 154 or 162 or 163)) && !(asiaRefittedIndia && i==229) && !((toMed||eastAlex||earlyE225Alex) && i==253) && !((eastAfrica||earlyE225Alex) && i is (156 or 76)) && !((eastGeorge||earlyE225Alex) && i is (107 or 117)) && !((toAlex||eastAlex||earlyE225Alex) && i is (254 or 108)) && !((london||westE254London||indiaE254London) && i==115) && !((atlantic||westE254Veracruz) && i==121) && !((checkE31||returning||checkHeavy||westE254London||indiaE254London||lateCeuta) && i==31) && !((checkBattle||returning||checkHeavy||westE254London||indiaE254London||lateCeuta) && i==12)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true})):extend?new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=243&&(!early||i is not (38 or 143))).ToDictionary(i=>i,_=>new EventRecordState{Locked=true})):null,resumeFromSave:!legal);
    Drain(s);
    if(legal)
    {
        if(!s.PlayedEvents.Contains(37)||gold.TreasuryGold!=170000||w.FlagshipCabinPersonIds[7]!=236)throw new InvalidOperationException($"Expected actual E37 with empty survey room; {Info(s)}");
        startGold=gold.TreasuryGold;
        if(lean)
        {
            Send(s,new OpenCrewAlloc()); Drain(s);
            int[] need={71,80,64};
            for(int i=0;i<need.Length;i++) Send(s,new AdjustCrewAlloc(i,need[i]));
            Send(s,new ConfirmCrewAlloc()); Drain(s);
            if(s.Pending.Kind!=PendingKind.YesNo || s.Pending.MsgId is <77 or >82)
                throw new InvalidOperationException($"Expected public confirmation for releasing spare sailors: {Info(s)}");
            Yes(s);
            if(!ships.Select(h=>(int)h.SailorCount).SequenceEqual(need)||w.WorldTick!=0||gold.TreasuryGold!=startGold)
                throw new InvalidOperationException("Public crew release did not settle at the three necessary levels");
        }
        if(refitOpening)
        {
            Send(s,new EnterFacility(2)); Drain(s);
            Send(s,new SelectShipyardMenu(3)); Drain(s);
            Send(s,new SelectShipSlot(0)); Drain(s);
            foreach(int room in new[]{9,10,11,16,17}) for(int i=0;i<3;i++)Send(s,new RemodelAction(room));
            Send(s,new ConfirmRemodel()); Drain(s);
            Send(s,new SelectShipSlot(-1)); Drain(s);
            Send(s,new LeaveFacility()); Drain(s);
            if(ships.Sum(h=>h.RoomTypes.Count(x=>x==9))!=14)throw new InvalidOperationException("Expected 14 supply holds");
        }
    }
    uint purchase=0, revenue=0;
    int amount=0, capacity=ships.Sum(h=>h.RoomTypes.Count(x=>x==10));
    uint lowest=startGold;
    if(cargoAB&&buy)
    {
        Trade(s);
        var quote=s.Screen.Trading!.Offers.Single(o=>o.CommodityId==8&&!o.DoublePrice);
        Console.WriteLine($"Cheese quote={quote.Price}; normal remaining={quote.Remaining}; cargo capacity={capacity}");
        for(int i=0;i<ships.Length;i++)
        {
            Send(s,new SelectShip(i)); Drain(s);
            for(int j=0;j<ships[i].RoomTypes.Count(x=>x==10);j++)
            {
                var offer=s.Screen.Trading!.Offers.FirstOrDefault(o=>o.CommodityId==8&&o.Remaining>0&&!o.DoublePrice);
                if(offer==null)break;
                Send(s,new BuySpecialty(offer.OfferRow)); Drain(s); amount++;
            }
        }
        if(amount<2)throw new Exception("No meaningful normal-price stack");
        uint before=gold.TreasuryGold;
        Confirm(s);
        purchase=before-gold.TreasuryGold;
        lowest=Math.Min(lowest,gold.TreasuryGold);
        if(ships.Sum(h=>h.CargoSlots.Count(c=>c.CommodityId==8))!=amount) throw new Exception("Stack not loaded");
        Send(s,new SelectTradeMenu(3)); Drain(s);
    }
    else if(buy)
    {
        Trade(s);
        var offer=s.Screen.Trading!.Offers.Single(o=>o.CommodityId==8);
        Send(s,new BuySpecialty(offer.OfferRow)); Drain(s);
        uint before=gold.TreasuryGold;
        Confirm(s);
        purchase=before-gold.TreasuryGold;
        if(hull.CargoSlots.Count(c=>c.CommodityId==8)!=1) throw new InvalidOperationException("Cheese not loaded");
        Send(s,new SelectTradeMenu(3)); Drain(s);
    }
    Send(s,new EnterFacility(3)); Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54) Yes(s);
    if(s.Pending.Screen!=ScreenId.PierMenu || ships.Any(h=>h.Water==0 || h.Food==0))
        throw new InvalidOperationException($"Supply did not settle: {Info(s)}");
    uint supply=startGold-purchase-gold.TreasuryGold;
    Send(s,new SelectPierMenu(0)); Drain(s);
    Send(s,new SelectDepartMenu(prepared?1:0)); Drain(s);
    if(prepared)
    {
        if(s.Pending.Kind!=PendingKind.AutoSailTarget)throw new InvalidOperationException($"No public auto sail selector: {Info(s)}");
        Send(s,new OpenRouteMapTownInfo(41));
        if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null) Send(s,new PickRouteMapOverlap(0));
        Send(s,new ConfirmAutoSailMove()); Drain(s);
    }
    if(s.Pending.Screen!=ScreenId.OceanSceneView)throw new InvalidOperationException($"Departure failed: {Info(s)}");
    (int X,int Y)[] plotted={(25928,7112),(26200,7112),(26264,7000)};
    int leg=0;
    uint depart=w.WorldTick;
    uint? e143Tick=s.PlayedEvents.Contains(143)?depart:null;
    uint? exhausted=null;
    int startingCrew=ships.Sum(h=>(int)h.SailorCount);
    for(int tick=0;tick<2000;tick++)
    {
        var v=s.Screen.Ocean??throw new InvalidOperationException($"Missing public ocean position: {Info(s)}");
        var p=plotted[leg];
        if(leg<plotted.Length-1 && Math.Abs(p.X-v.FleetX)<=12 && Math.Abs(p.Y-v.FleetY)<=12) p=plotted[++leg];
        int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
        if(legal) Trim(s,v,heading);
        Send(s,prepared?new SailStep(1):new SailStep(1,Heading:heading)); Drain(s);
        if(s.PlayedEvents.Contains(143)) e143Tick??=w.WorldTick;
        if(ships.Sum(h=>(int)h.Water)==0 || ships.Sum(h=>(int)h.Food)==0) exhausted??=w.WorldTick;
        if(legal&&exhausted!=null)
        {
            if(lean && (!refitOpening || w.WorldTick!=1680)) throw new InvalidOperationException("Unexpected lean start safety stop");
            Console.WriteLine($"Legal unprepared opening lean={lean}, refit14={refitOpening}: safety stop at {w.WorldTick}, departed {depart}, crew {ships.Sum(h=>(int)h.SailorCount)}, pos {v.FleetX}/{v.FleetY}; got E143={s.PlayedEvents.Contains(143)}. Not docked.");
            return;
        }
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            var q=s.Pending.Text??"";
            if(q.Contains("荷姆",StringComparison.Ordinal)) {Yes(s); break;}
            if(q.Contains("巴斯拉",StringComparison.Ordinal)&&s.AnswerYesNo(false).Accepted) {Drain(s);continue;}
            if(s.Pending.MsgId==99 && s.AnswerYesNo(false).Accepted) {Drain(s);continue;} // Decline reading the report; settlement still runs.
            throw new InvalidOperationException($"Unexpected sea question: {Info(s)}");
        }
        if(s.Pending.Screen!=ScreenId.OceanSceneView)throw new InvalidOperationException($"Unexpected sea state: {Info(s)}");
    }
    if(fleet.CurrentTownId!=41 || (w.Towns[41].TownFlags&2)==0 || (fleet.NavigationFlags&8)!=0)throw new InvalidOperationException($"No confirmed Hormuz docking: {Info(s)}");
    uint arrival=w.WorldTick, arrivalGold=gold.TreasuryGold;
    bool e38OnDock=s.PlayedEvents.Contains(38);
    var arrivedWater=string.Join(",",ships.Select(h=>h.Water)); var arrivedFood=string.Join(",",ships.Select(h=>h.Food)); int arrivedFatigue=fleet.Fatigue;
    if(cargoAB&&buy)
    {
        Trade(s);
        for(int i=0;i<ships.Length;i++)
          for(int j=ships[i].CargoSlots.Length-1;j>=0;j--)
            if(ships[i].CargoSlots[j].CommodityId==8){Send(s,new MoveCargoToSell(i,j));Drain(s);}
        Confirm(s);
        revenue=gold.TreasuryGold-arrivalGold;
        if(ships.Any(h=>h.CargoSlots.Any(c=>c.CommodityId==8)))throw new Exception("Stack not sold");
        Send(s,new SelectTradeMenu(3)); Drain(s);
    }
    else if(buy)
    {
        Trade(s);
        int lot=Array.FindIndex(hull.CargoSlots,c=>c.CommodityId==8);
        if(lot<0)throw new InvalidOperationException("Cargo lost en route");
        Send(s,new MoveCargoToSell(0,lot)); Drain(s);
        Confirm(s);
        revenue=gold.TreasuryGold-arrivalGold;
        if(hull.CargoSlots.Any(c=>c.CommodityId==8))throw new InvalidOperationException("Cheese not sold");
    }
    var (expectedDock,expectedDone,expectedGold,expectedExhausted,expectedCrew)=(prepared,buy) switch
    {
        (false,false)=>(1432u,1432u,68650u,(uint?)480u,457),
        (false,true)=>(1630u,1678u,78151u,(uint?)528u,265),
        (true,false)=>(338u,338u,68650u,(uint?)null,457),
        _=>(386u,434u,69593u,(uint?)null,457)
    };
    if(!early && !legal && (arrival!=expectedDock || w.WorldTick!=expectedDone || gold.TreasuryGold!=expectedGold ||
        exhausted!=expectedExhausted || ships.Sum(h=>(int)h.SailorCount)!=expectedCrew))
        throw new InvalidOperationException($"Fixed leg did not replay: {Info(s)}");
    Console.WriteLine($"Basra→Hormuz prepared={prepared} buy={buy}: start={start}, depart={depart}, dock={arrival}, done={w.WorldTick}; buy={purchase}, resupply={supply}, sell={revenue}, treasury={gold.TreasuryGold}; dock supplies={arrivedWater}/{arrivedFood}, fatigue={arrivedFatigue}; crew {startingCrew}->{ships.Sum(h=>(int)h.SailorCount)}; first exhaustion tick={exhausted}.");
    if(legal)
    {
        if(lean && (refitOpening || (!buy && arrival!=570) || ships.Sum(h=>(int)h.SailorCount)!=215)) throw new InvalidOperationException("Lean passage failed to match the fixed arrival");
        if(!e38OnDock || (w.Items[189].Flags&4)==0 || w.FlagshipCabinPersonIds[7]!=236)throw new InvalidOperationException("Legal opening failed to acquire instrument without surveyor");
        Console.WriteLine($"Legal unprepared opening lean={lean}, refit14={refitOpening}: E37→E143 tick {e143Tick}→Hormuz E38/item189 tick {arrival}; cost {supply}, water {arrivedWater}, food {arrivedFood}, fatigue {arrivedFatigue}.");
    }
    if(early)
    {
        bool ran=s.PlayedEvents.Contains(38), has=(w.Items[189].Flags&4)!=0, expected=missingForce<0;
        if((e143Tick!=null)!=expected||ran!=expected||e38OnDock!=expected||has!=expected||s.PlayedEvents.Contains(243))
            throw new InvalidOperationException($"Early chain differs; missing force {missingForce}, e143 {e143Tick}, E38 {ran}, item {has}; {Info(s)}");
        Console.WriteLine($"Early chain at Hormuz: missing force={missingForce}, E143 tick={e143Tick}, E38 on docking={e38OnDock}, item189={has}; E243 not yet.");
    }
    if(cargoAB)
    {
        lowest=Math.Min(lowest,arrivalGold);
        uint postSale=gold.TreasuryGold, saleDone=w.WorldTick;
        ManualLeg(s,40,"馬斯喀特",new[]{(26344,7176),(26520,7368)},buy?0u:722,365,366,3);
        if(!s.PlayedEvents.Contains(38)||(w.Items[189].Flags&4)==0||fleet.CurrentTownId!=40)
           throw new Exception("No true common route endpoint with #189");
        lowest=Math.Min(lowest,gold.TreasuryGold);
        Console.WriteLine($"CargoAB trade={buy} amount={amount} cargo={capacity} pay={purchase} buySupplies={supply} sell={revenue} gross={(long)revenue-purchase}; tHormuz={arrival} afterSale={postSale} saleDone={saleDone}; Muscat={w.WorldTick} gold={gold.TreasuryGold} minimum={lowest}; E38=true #189=true");
        if((arrival,w.WorldTick,gold.TreasuryGold,lowest,amount,purchase,revenue) !=
            (buy?(654u,858u,177050u,164250u,10,4400u,13830u):(570u,722u,167712u,167712u,0,0u,0u)))
            throw new Exception("Recorded cargo A/B result changed");
        observedRoutes.Add(new((int)w.WorldTick,(int)gold.TreasuryGold-(int)startGold,(int)(startGold-lowest)));
        continue;
    }
    if(legalWest) ReachLegalWest(s,legalEast,directIndia);
    if(calicut) ReachCalicut(s,calicutQuote,directIndia);
    if(directIndia)
    {
        PalaceSpend(s,6,new[]{(0,20,1675),(1,10,1350)});
        if(!s.PlayedEvents.Contains(100))throw new InvalidOperationException($"Expected public Calicut E100 after raising influence: {Info(s)}");
        var f=s.World.Forces[s.World.PlayerForceId];
        Console.WriteLine($"E100 opened in Calicut at {s.World.WorldTick}, India influence {f.SeaAreaInfluence[3]}, funds {f.TreasuryGold}; #167 not yet.");
        if(indiaMaterial)ReachIndiaMaterial(s,indiaDirect,indiaPreGate,eastSocotra&&!eastDetourWest&&!asiaRuinGeorge);
    }
    if(earlyE225||earlyE225Control) ProbeEarlyE225(s,earlyE225Control);
    if(earlyE225Alex)
    {
        try
        {
            ReachEastAfrica(s,true,true,earlyE225Alex:true,earlyE225Rest:earlyE225Rest);
        }
        catch(InvalidOperationException) when(
            !earlyE225Rest && w.WorldTick==14694 && fleet.CurrentTownId==35 && (fleet.NavigationFlags&8)==0 && s.Pending.Screen==ScreenId.TownSceneView &&
            ships is not null && ships.Sum(h=>h.SailorCount)==171 && ships.Sum(h=>h.Water)==513 && ships.Sum(h=>h.Food)==514 &&
            fleet.Fatigue==80 && gold.TreasuryGold==92143 && s.PlayedEvents.Contains(224) && s.PlayedEvents.Contains(225) &&
            (w.Items[167].Flags&4)!=0 && (w.Items[184].Flags&4)!=0 && (w.RuinStates[11]&1)!=0 &&
            !s.PlayedEvents.Contains(254) && w.Persons[37].ForceId!=w.PlayerForceId)
        {
            Console.WriteLine("PASS E225+E254 first safety stop: real Cape Town dock at t14694, 171 crew, water/food 513/514, fatigue 80, treasury 92143. E225 and both India materials retained; no #37 or E254.");
        }
        catch(InvalidOperationException) when(
            earlyE225Rest && w.WorldTick==19231 && fleet.CurrentTownId==31 && (fleet.NavigationFlags&8)==0 && s.Pending.Screen==ScreenId.TownSceneView &&
            ships is not null && ships.Sum(h=>h.SailorCount)==58 && ships.Sum(h=>h.Water)==113 && ships.Sum(h=>h.Food)==106 &&
            fleet.Fatigue==80 && gold.TreasuryGold==121740 && s.PlayedEvents.Contains(224) && s.PlayedEvents.Contains(225) &&
            new[]{167,176,184}.All(i=>(w.Items[i].Flags&4)!=0) && s.PlayedEvents.Contains(107) && s.PlayedEvents.Contains(117) &&
            !s.PlayedEvents.Contains(254) && w.Persons[37].ForceId!=w.PlayerForceId)
        {
            Console.WriteLine("PASS E225 Sofala rest first safety stop: real Las Palmas dock at t19231, 58 crew, water/food 113/106, fatigue 80, treasury 121740. E225 and #167/#176/#184 retained; no #37 or E254.");
            if(earlyE225Recovery)
            {
                Rest(s);
                if(w.WorldTick!=19711||gold.TreasuryGold!=121730||fleet.Fatigue!=0||ships.Sum(x=>x.SailorCount)!=58)
                    throw new InvalidOperationException("One public inn rest did not match real anchor.");
                Send(s,new EnterFacility(4));Drain(s);
                if(s.Pending.Screen!=ScreenId.TavernMenu)throw new InvalidOperationException("Expected public tavern.");
                Send(s,new SelectTavernMenu(2));Drain(s);
                if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=1053)throw new InvalidOperationException("Expected a single lawful crew quote.");
                Yes(s);
                if(s.Pending.Kind==PendingKind.YesNo&&s.Screen.CrewAlloc==null){if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Could not decline more recruiting.");Drain(s);}
                var alloc=s.Screen.CrewAlloc??throw new InvalidOperationException("No visible crew assignment.");
                if(alloc.Target!=72||alloc.Unassigned!=14||alloc.Rows[2].Count!=17)
                    throw new InvalidOperationException("The public count did not match the previously measured recruitment.");
                Send(s,new AdjustCrewAlloc(2,31));Drain(s);Send(s,new ConfirmCrewAlloc());Drain(s);
                if(s.Pending.Kind==PendingKind.YesNo)Yes(s);
                if(s.Pending.Screen==ScreenId.TavernMenu){Send(s,new SelectTavernMenu(4));Drain(s);}
                if(w.WorldTick!=19759||gold.TreasuryGold!=121029||!ships.Select(x=>(int)x.SailorCount).SequenceEqual(new[]{19,22,31})||
                   fleet.Fatigue!=0||ships.Sum(x=>x.Water)!=113||ships.Sum(x=>x.Food)!=106||
                   !new[]{167,176,184}.All(x=>(w.Items[x].Flags&4)!=0)||!s.PlayedEvents.Contains(225)||s.PlayedEvents.Contains(254))
                    throw new InvalidOperationException("The bounded town recovery differs from the measured state.");
                Send(s,new EnterFacility(3));Drain(s);
                if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=54||w.WorldTick!=19759||gold.TreasuryGold!=121029)
                    throw new InvalidOperationException("Expected refill quote only.");
                Console.WriteLine($"PASS recovery t19759, 72 crew, gold121029, W/F113/106, fatigue0; publicly quoted {s.Pending.Text}; no payment or departure.");
            }
        }
        catch(InvalidOperationException)
        {
            Console.WriteLine($"E225 continuation first stop: {Info(s)} last dock {fleet.CurrentTownId}, water/food {ships?.Sum(h=>h.Water)}/{ships?.Sum(h=>h.Food)}, people {ships?.Sum(h=>h.SailorCount)}, fatigue {fleet.Fatigue}, cash {gold.TreasuryGold}, E225 {s.PlayedEvents.Contains(225)}, E254 {s.PlayedEvents.Contains(254)}.");
            throw;
        }
    }
    if(asia) ReachAceh(s,asiaBrunei);
    if(asiaSeoul) ReachSeoul(s,asiaSeoulGate,asiaSaekiMap);
    if(asiaReturn) ProbeSeoulReturn(s,asiaReturnRest);
    if(asiaMacau) ProbeMacauReturn(s,asiaReturnRefit,asiaRuinCalicut);
    if(asiaReturnRefit) ProbeRefittedMalacca(s,asiaRuinCalicut);
    if(asiaRefittedIndia) ContinueRefitIndia(s,asiaRuinCalicut);
    if(realTrendRoute)ObservePublicTrend(s,42,16509);
    if(asiaReturnIndia) ProbeMalaccaStop(s);
    if(eastAfrica)
    {
        try
        {
            if(eastDetourWest||asiaRuinGeorge)
            {
                if(w.WorldTick!=(asiaRuinGeorge?16509u:17343u)||fleet.CurrentTownId!=42||(w.Items[186].Flags&4)==0||
                   (w.Items[167].Flags&4)==0||(w.Items[184].Flags&4)==0||ships.Sum(i=>i.RoomTypes.Count(x=>x==9))!=18)
                    throw new InvalidOperationException("Expected the existing active returned Calicut state: "+Info(s));
                ManualLeg(s,76,"索哥德拉",new[]{(26024,8584)},0,0,0,0,harborManeuver:true);
            }
            ReachEastAfrica(s,eastGeorge,eastAlex,eastDetourWest||asiaRuinGeorge,eastDetourSaoTome||asiaRuinGeorge,eastDetourRecover,ruinGeorge:asiaRuinGeorge,canaryContract:canaryContract);
        }
        catch(InvalidOperationException ex) when(eastDetourWest)
        {
            Console.WriteLine($"DETOUR FIRST STOP: {Info(s)}, town/last {fleet.CurrentTownId}, sea {(fleet.NavigationFlags&8)!=0}, fatigue {fleet.Fatigue}, w/f {ships.Sum(h=>h.Water)}/{ships.Sum(h=>h.Food)}, crew {ships.Sum(h=>h.SailorCount)}, cash {gold.TreasuryGold}, 167/184/186 {string.Join('/',new[]{167,184,186}.Select(n=>(w.Items[n].Flags&4)!=0))}; {ex.Message}");
            if(eastDetourRecover)throw;
            if(eastDetourSaoTome)
            {
                if(w.WorldTick!=26949||fleet.CurrentTownId!=31||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||
                   ships.Sum(h=>h.Water)!=280||ships.Sum(h=>h.Food)!=276||ships.Sum(h=>h.SailorCount)!=192||fleet.Fatigue!=80||
                   gold.TreasuryGold!=138715||!new[]{167,176,184,186}.All(n=>(w.Items[n].Flags&4)!=0)||s.PlayedEvents.Contains(254))
                    throw new InvalidOperationException("Sao Tome's actual Canary safety boundary changed",ex);
                Console.WriteLine("PASS safe-stop: legitimate Las Palmas docking but 192 crew/fatigue80; common E254 not reached.");
            }
            else if(w.WorldTick!=22416||s.Pending.Screen!=ScreenId.OceanSceneView||
               s.Screen.Ocean?.FleetX!=20467||s.Screen.Ocean?.FleetY!=9353||
               fleet.CurrentTownId!=33||ships.Sum(h=>h.Water)!=110||ships.Sum(h=>h.Food)!=0||
               ships.Sum(h=>h.SailorCount)!=215||fleet.Fatigue!=100||gold.TreasuryGold!=136458||
               s.PlayedEvents.Contains(254)||!new[]{167,184,186}.All(n=>(w.Items[n].Flags&4)!=0))
                throw new InvalidOperationException("Detour stopped at a different boundary than the fixed earlier replay",ex);
            if(!eastDetourSaoTome)Console.WriteLine("PASS fixed detour safe-stop, no common E254; three materials retained.");
        }
    }
    if(realTrendRoute)ObservePublicTrend(s,29,21695);
    if(asiaRuinCape)
    {
        if(w.WorldTick!=21695||fleet.CurrentTownId!=29||(w.Items[176].Flags&4)==0)throw new InvalidOperationException("Expected real East Saint George anchor.");
        Rest(s);
        ManualLeg(s,72,"希拉雷奧湟",new[]{(19864,9560),(19016,9560),(18488,9160),(18488,8968)},23502,296,295,56,harborManeuver:true);
        try
        {
            ManualLeg(s,32,"綠角",new[]{(18136,8856),(18056,8376)},0,0,0,0,harborManeuver:true);
            throw new InvalidOperationException("Expected stop before Cape Verde, not arrival.");
        }
        catch(InvalidOperationException) when(s.Pending.Screen==ScreenId.NavalBattleView)
        {
            if(w.WorldTick!=23856||(w.Items[176].Flags&4)==0||(w.Items[175].Flags&4)!=0||s.PlayedEvents.Contains(254)||w.Persons[37].ForceId==w.PlayerForceId)
                throw new InvalidOperationException("Expected same encounter-stop and only prior materials.");
            var b=s.Screen.NavalBattle??throw new InvalidOperationException("No visible encounter record.");
            var external=b.Ships.Where(x=>x.Side!=0).ToArray();
            if(b.Siege!=null||external.Length!=1||external[0].Name!="鯊魚"||
               !s.DialogLog.TakeLast(5).Any(line=>line.Text.Contains("提督，是鯊魚"))||
               b.Ships.Where(x=>x.Side==0).Sum(x=>x.SailorCount)!=215)
                throw new InvalidOperationException("Public encounter no longer matches expected category from prior trace.");
            Console.WriteLine($"PASS first public shark encounter at {w.WorldTick} before Cape Verde; crew215, no input after encounter, #176 held and no #175/#37.");
            if(asiaRuinShark)CheckBoundedSharkSeparation(s,b);
        }
    }
    if(lateCeuta)
    {
        if(w.WorldTick!=29366||fleet.CurrentTownId!=25||!s.PlayedEvents.Contains(254)||s.PlayedEvents.Contains(31)||s.PlayedEvents.Contains(12)||
           s.EventRecordState(31).Locked||s.EventRecordState(12).Locked)
            throw new InvalidOperationException("Late live E254 anchor and enabled encounters differ.");
        ReachLondonFromAlexandriaSouth(s,ceutaOnly:true);
        if(w.WorldTick!=30932||fleet.CurrentTownId!=12||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||
           gold.TreasuryGold!=148658||ships.Sum(h=>h.Water)!=815||ships.Sum(h=>h.Food)!=814||
           ships.Sum(h=>h.SailorCount)!=215||fleet.Fatigue!=6||s.PlayedEvents.Contains(31)||s.PlayedEvents.Contains(12)||
           w.Persons[37].ForceId!=w.PlayerForceId||!new[]{167,175,184,186}.All(n=>(w.Items[n].Flags&4)!=0))
            throw new InvalidOperationException("First real Ceuta berth or carried state changed.");
        Console.WriteLine("PASS late east E254 same-world Ceuta t30932, 215 crew, W/F815/814, no E31/E12, no India return.");
        if(lateSeville)
        {
            var course=ObserveLeg(12,13);
            if(course is null) throw new InvalidOperationException("No complete, unambiguous public route to Seville; no departure.");
            Stock(s); if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54) Yes(s);
            if(s.Pending.Screen!=ScreenId.PierMenu) throw new InvalidOperationException("No ordinary pier departure.");
            Send(s,new SelectPierMenu(0));Drain(s);Send(s,new SelectDepartMenu(0));Drain(s);
            uint route19Departure=s.World.WorldTick, lastProgress=route19Departure;
            int stage=0; int best=int.MaxValue;
            bool landed=Land(s,13,"塞爾維亞",v=>{
                if(w.WorldTick-route19Departure>=300||w.WorldTick-lastProgress>=96||v.Fatigue>=65||v.Food<100||v.Water<100||ships.Sum(h=>h.SailorCount)!=215)
                    throw new InvalidOperationException($"Bounded route #19 safety/elapsed/stall guard stage {stage}, elapsed {w.WorldTick-route19Departure}, no-progress {w.WorldTick-lastProgress}: "+Info(s));
                var target=course[stage];
                int d=Math.Abs(target.X-v.FleetX)+Math.Abs(target.Y-v.FleetY);
                if(stage<course.Length-1 && d<=16){ stage++; best=int.MaxValue; lastProgress=w.WorldTick; target=course[stage]; }
                var scene=v.Scene;
                var live=scene?.GroundIcons.FirstOrDefault(h=>h.TownId==13);
                if(stage==course.Length-1&&scene is not null&&live is not null) target=scene.TexelToWorld(live.Left+16,live.Top+16);
                d=Math.Abs(target.X-v.FleetX)+Math.Abs(target.Y-v.FleetY);
                if(d+4<=best){best=d;lastProgress=w.WorldTick;}
                int heading=(int)Math.Round(Math.Atan2(target.X-v.FleetX,-(target.Y-v.FleetY))*128/Math.PI)&255;
                int angle=((heading-v.Heading+128)&255)-128;
                bool turning=Math.Abs(angle)>=12;
                if(v.HalfSail!=turning)Send(s,new ToggleHalfSail(turning));
                if(turning){int trim=((v.SailAngle+128)&255)-128;if(trim!=64)Send(s,new TurnSail(trim>64?-4:4));}
                else Trim(s,v,heading);
                return new SailStep(1,Heading:heading);
            },stopOnEncounter:true);
            if(!landed) throw new InvalidOperationException("No named route #19 berth.");
            if(fleet.CurrentTownId!=13||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||ships.Sum(h=>h.SailorCount)!=215) throw new InvalidOperationException("Seville not confirmed: "+Info(s));
            Console.WriteLine($"Actual Seville berth t{w.WorldTick} cash {gold.TreasuryGold}, crew 215, fatigue {fleet.Fatigue}, w/f {ships.Sum(h=>h.Water)}/{ships.Sum(h=>h.Food)}.");
            var south=ObserveLeg(13,31);
            if(south?.Length!=1)throw new InvalidOperationException("Expected visible route #23 with no intermediate.");
            if(lateCanary) ProbeCanaryRoute23(s,south[0]);
            else Console.WriteLine("PASS public Seville-to-Las-Palmas chart #23 complete. No Canary departure.");
            
            (int X,int Y)[]? ObserveLeg(int a,int b)
            {
                uint tick=w.WorldTick,cash=gold.TreasuryGold;
                Send(s,new OpenRouteMap());Drain(s);
                if(s.Screen.RouteMap?.AreaId!=1){Send(s,new SwitchRouteMapArea(1));Drain(s);}
                var mp=s.Screen.RouteMap!; var frame=mp.Frame!;
                var p=frame.Ports.FirstOrDefault(x=>x.TownId==a); var q=frame.Ports.FirstOrDefault(x=>x.TownId==b);
                bool Visible(int x,int y)=>x is >=16 and <624&&y is >=64 and <464&&!frame.Fog.Any(r=>x>=r.X&&x<r.X+r.W&&y>=r.Y&&y<r.Y+r.H);
                (int X,int Y)[]? coordinates=null;
                if(p is not null&&q is not null&&Visible(p.X+8,p.Y+8)&&Visible(q.X+8,q.Y+8))
                {
                    int D((int X,int Y) pair,int x,int y)=>Math.Abs(pair.X-x)+Math.Abs(pair.Y-y);
                    var matches=frame.Routes.Where(r=>r.Points.Count>=2 &&
                        ((D(r.Points[0],p.X+8,p.Y+8)<=3&&D(r.Points[^1],q.X+8,q.Y+8)<=3)||(D(r.Points[^1],p.X+8,p.Y+8)<=3&&D(r.Points[0],q.X+8,q.Y+8)<=3))).ToArray();
                    Console.WriteLine($"Public map endpoints {a} ({p.X},{p.Y}), {b} ({q.X},{q.Y}), candidate public lines: {string.Join(';',matches.Select(r=>$"{r.RouteId}/{r.Points.Count}/{r.Points.All(z=>Visible(z.X,z.Y))}"))}");
                    if(matches.Length==1&&matches[0].RouteId==(a==12?19:23)&&matches[0].Points.All(z=>Visible(z.X,z.Y)))
                    {
                        var points=matches[0].Points.ToArray();
                        if(D(points[0],p.X+8,p.Y+8)>D(points[^1],p.X+8,p.Y+8))Array.Reverse(points);
                        coordinates=points.Skip(1).Select(z=>(mp.Left+(int)Math.Round((z.X-16+0.5)*mp.Width/608),mp.Top+(int)Math.Round((z.Y-64+0.5)*mp.Height/400))).ToArray();
                        Console.WriteLine($"Public route {matches[0].RouteId} oriented: {string.Join(';',coordinates)}");
                    }
                } else Console.WriteLine($"Incomplete public chart {a}->{b}: markers {p is not null}/{q is not null}; visible {p is not null&&Visible(p.X+8,p.Y+8)}/{q is not null&&Visible(q.X+8,q.Y+8)}");
                Send(s,new CloseRouteMap());Drain(s);
                if(w.WorldTick!=tick||gold.TreasuryGold!=cash||fleet.CurrentTownId!=a) throw new InvalidOperationException("Read-only chart changed anchor.");
                return coordinates;
            }

        }
    }
    if(continueWest) ReachSocotra(s,skipKarachi,mogadishu,sofala,george,georgeRefit,skipLuandaRest,north,fullNorth,tackNorth,toIberia,toLisbon,toMed,toAlex,cashProbe,london,atlantic);
    if(westE254London)
    {
        if(fleet.CurrentTownId!=25 || w.WorldTick!=14871 || gold.TreasuryGold!=187839 || !s.PlayedEvents.Contains(254) ||
            w.Persons[37].ForceId!=w.PlayerForceId || (w.Items[175].Flags&4)==0 || s.PlayedEvents.Contains(115) || (w.Items[174].Flags&4)!=0)
            throw new Exception("Expected same live west-first E254 anchor: "+Info(s));
        ReachLondonFromAlexandriaSouth(s);
        if(fleet.CurrentTownId!=0 || (fleet.NavigationFlags&8)!=0 || w.WorldTick!=17885 ||
            gold.TreasuryGold!=205467 || ships.Sum(h=>(int)h.Water)!=487 || ships.Sum(h=>(int)h.Food)!=482 ||
            ships.Sum(h=>(int)h.SailorCount)!=215 || fleet.Fatigue!=20 ||
            !s.PlayedEvents.Contains(115) || (w.Items[174].Flags&4)==0 ||
            s.PlayedEvents.Contains(31) || s.PlayedEvents.Contains(12) || (w.Items[182].Flags&4)!=0)
            throw new Exception("Expected real London E115 and #174 without battle or #182: "+Info(s));
        Console.WriteLine($"PASS west E254 to London E115 #174: t14871->{w.WorldTick}, treasury 187839->{gold.TreasuryGold}, 215 crew, water/food 487/482, fatigue 20; E31/E12 not played, #182 absent.");
        if(quoteNorth) InspectLondonQuotes(s);
    }
    if(westE254Veracruz) ReachVeracruzFromLondon(s,westE254BristolRest);
    if(veracruzIntel) InspectActualVeracruz(s);
    if(veracruzContractQuote) InspectVeracruzContractQuote(s,veracruzContractMarket,veracruzGuildList);
    if(veracruzReturn) ReturnVeracruzToAzores(s,veracruzCanary);
    if(maldonadoObserve) ObserveCaribbeanFleetMarkers(s);
    if(veracruzReadiness) InspectVeracruzBoardingRoster(s,veracruzCrewPrep);
    if(havanaSighting)ReturnVeracruzToAzores(s,false,havanaSighting:true,havanaDeclaration:havanaDeclaration,havanaFirstIntel:havanaFirstIntel,havanaSecondIntel:havanaSecondIntel,havanaTarget:havanaTarget,havanaArena:havanaArena,havanaBounded:havanaBounded,havanaFit:havanaFit,havanaFitAttack:havanaFitAttack,havanaStaff:havanaStaff,havanaOutports:havanaOutports);
    if(indiaE254London)
    {
        var materials = new[]{167,175,184,176};
        if(w.WorldTick!=16378 || gold.TreasuryGold!=120197 || fleet.CurrentTownId!=25 || !s.PlayedEvents.Contains(254)
            || !materials.All(i=>(w.Items[i].Flags&4)!=0) || s.PlayedEvents.Contains(115) || (w.Items[174].Flags&4)!=0)
            throw new Exception("Expected same live India-first E254 anchor: "+Info(s));
        try
        {
            ReachLondonFromAlexandriaSouth(s);
            throw new Exception("Expected safe battle stop on the same southern route");
        }
        catch(InvalidOperationException) when(s.Pending.Screen==ScreenId.NavalBattleView)
        {
            var opponents=s.Screen.NavalBattle!.Ships.Select(h=>w.Fleets[h.FleetId].CommanderPersonId).Distinct()
                .Where(id=>id!=fleet.CommanderPersonId).ToArray();
            if(w.WorldTick!=16429 || gold.TreasuryGold!=120197 || fleet.CurrentTownId!=25 ||
                !opponents.Contains((byte)44) || !s.PlayedEvents.Contains(31) || s.PlayedEvents.Contains(12) ||
                s.PlayedEvents.Contains(115) || (w.Items[174].Flags&4)!=0 || !materials.All(i=>(w.Items[i].Flags&4)!=0) ||
                ships.Sum(h=>(int)h.SailorCount)!=215 || ships.Sum(h=>(int)h.Water)!=878 || ships.Sum(h=>(int)h.Food)!=879)
                throw;
            Console.WriteLine($"PASS India E254 south: public battle at t{w.WorldTick}, opponents {string.Join(',',opponents)}; E31 played, E12/E115 unplayed, no #174, last dock Alexandria, no frames advanced.");
        }
    }
    if(returning){
        int beforeReturn=s.EventScans.Count;
        void Back(int id,string name,params (int,int)[] path)=>ManualLeg(s,id,name,path,0,0,0,0,harborManeuver:true,returnEncounter:true);
        try {
        Back(20,"克里特",(22872,6008),(22808,6056));
        Back(17,"西拉庫薩",(22648,5976),(22360,6008),(21704,5880));
        Back(28,"突尼斯",(21736,5880),(21656,5976),(21320,5848),(21144,5880));
        Back(27,"阿爾及爾",(21160,5784),(20456,5800),(20328,5896));
        Back(12,"休達",(19384,6040));
        throw new Exception("The expected unresolved encounter was not reached.");
        } catch(ReturnEncounterStop stop) {
          if(stop.Tick!=(eastAlex?16622u:15784u)||w.WorldTick!=(eastAlex?16742u:15904u)||stop.Encounters!=(eastAlex?1:2)||stop.Frames!=360||s.Screen.InNavalBattle!=true||s.PlayedEvents.Contains(12)||(w.Items[182].Flags&4)!=0)
            throw new Exception($"Return boundary changed: {Info(s)}",stop);
          if(!eastAlex) {
            var sightings=s.EventScans.Skip(beforeReturn).Where(e=>e.Kind==3&&e.W4==9).Select(e=>(e.W1,e.W3)).ToArray();
            if(sightings.Length!=2||sightings[0]!=(32,64)||sightings[1]!=(13,44)||s.PlayedEvents.Count(e=>e==31)!=1)
                throw new Exception($"West return sightings changed: {string.Join(", ",sightings)}.",stop);
            Console.WriteLine("West return: another Turkish fleet #32/64 triggered E31 once; first sight of #13/44 causes the second battle before the first dock.");
          }
          Console.WriteLine($"PASS {modeArg}: true battle unresolved, no false landing or proof. World tick {w.WorldTick}, cash {gold.TreasuryGold}.");
        }
    }
    if(checkHeavy){ if(heavyFlag)RefitHeavy(s); HitOnce(s,heavyFlag); }
    if(prepBattle) PrepareAlexBattle(s,battleUpgrade);
    if(gunnerTest) TryGunner(s);
    if(checkE31) ProbeAlexDeparture(s,prepBattle||gunnerTest);
    if(checkBattle&&s.PlayedEvents.Contains(31)) ProbeBattle(s,battleBeam,battleAnchor,prepBattle||gunnerTest,holdArc,stagedArc);
    if(extend&&missingForce<0) ReachRequiredPier(s,east,early);
}
if(cargoAB)
{
    var a=observedRoutes[0]; var b=observedRoutes[1];
    var earlyA=FixedHorizonTradeComparison.EvaluateObserved(0,722,170000,0,0,0,[a]);
    var earlyB=FixedHorizonTradeComparison.EvaluateObserved(0,722,170000,0,0,0,[b]);
    var lateA=FixedHorizonTradeComparison.EvaluateObserved(0,858,170000,0,0,0,[a]);
    var lateB=FixedHorizonTradeComparison.EvaluateObserved(0,858,170000,0,0,0,[b]);
    var floorB=FixedHorizonTradeComparison.EvaluateObserved(0,858,170000,164251,0,0,[b]);
    if(earlyA.Loops!=1 || earlyB.Stop!=FixedHorizonTradeComparison.ObservedStop.Deadline ||
       lateA.CashGold!=167712 || lateB.CashGold!=177050 || floorB.Stop!=FixedHorizonTradeComparison.ObservedStop.CashFloor)
        throw new Exception("Observed route gate comparison failed");
    Console.WriteLine("PASS observed comparison: deadline 722 only A finishes; cutoff 858 both finish, B +9338; B rejected with protected floor 164251. No second observation used.");
}
static void ProbeCanaryRoute23(GameSession s,(int X,int Y) chartTarget)
{
    var w=s.World;
    var f=w.Fleets[w.PlayerFleetId];
    var own=w.Forces[w.PlayerForceId];
    var ships=f.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    uint start=w.WorldTick,cash=own.TreasuryGold;
    if(start!=31042||cash!=148486||ships.Any(h=>h.Water<80||h.Food<80))
        throw new InvalidOperationException("Expected the real Seville anchor with reserves.");
    Send(s,new EnterFacility(3));Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54){if(!s.AnswerYesNo(false).Accepted)throw new Exception("Decline optional refill");Drain(s);}
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){if(!s.AnswerYesNo(false).Accepted)throw new Exception("Leave supply mix");Drain(s);}
    Send(s,new SelectPierMenu(0));Drain(s);Send(s,new SelectDepartMenu(1));Drain(s);
    var target=s.Screen.RouteMap?.Frame?.Picks.FirstOrDefault(x=>x.TownId==31);
    if(target is not {Enabled:false}||target.Tooltip?.Contains("拉斯帕馬斯")!=true)
        throw new InvalidOperationException("Expected named but disabled public auto target.");
    Send(s,new CloseAutoSailTarget());Drain(s);
    Send(s,new SelectPierMenu(0));Drain(s);Send(s,new SelectDepartMenu(0));Drain(s);
    if(w.WorldTick!=start||own.TreasuryGold!=cash||s.Screen.Ocean is null)throw new InvalidOperationException("Expected normal zero-time manual departure.");
    uint lastProgress=start;uint? firstIcon=null;int best=int.MaxValue;
    var crew=ships.Select(h=>h.SailorCount).ToArray();
    try
    {
        bool reached=Land(s,31,"拉斯帕馬斯",v=>{
            if(w.WorldTick-start>=950||w.WorldTick-lastProgress>=96||v.Fatigue>=65||v.Water<140||v.Food<140||
               !crew.SequenceEqual(ships.Select(h=>h.SailorCount))||ships.Any(h=>h.Water<24||h.Food<24))
                throw new InvalidOperationException("Route #23 bounded progress/safety stop.");
            var goal=chartTarget;
            var scene=v.Scene;
            var icon=scene?.GroundIcons.FirstOrDefault(i=>i.TownId==31);
            if(scene is not null&&icon is not null)
            {
                goal=scene.TexelToWorld(icon.Left+16,icon.Top+16);
                if(firstIcon is null){firstIcon=w.WorldTick;lastProgress=w.WorldTick;best=int.MaxValue;}
            }
            int d=Math.Abs(goal.X-v.FleetX)+Math.Abs(goal.Y-v.FleetY);
            if(d+4<=best){best=d;lastProgress=w.WorldTick;}
            int heading=(int)Math.Round(Math.Atan2(goal.X-v.FleetX,-(goal.Y-v.FleetY))*128/Math.PI)&255;
            Trim(s,v,heading);return new SailStep(1,Heading:heading);
        },stopOnEncounter:true);
        throw new InvalidOperationException($"Expected bounded result, not berth or unclassified end ({reached}).");
    }
    catch(InvalidOperationException ex) when(ex.Message=="Route #23 bounded progress/safety stop.")
    {
        if(w.WorldTick!=31361||firstIcon!=31256||w.WorldTick-lastProgress!=96||f.CurrentTownId!=13||s.Pending.Screen!=ScreenId.OceanSceneView||
           f.Fatigue!=8||!crew.SequenceEqual(ships.Select(h=>h.SailorCount))||ships.Min(h=>h.Water)!=44||ships.Min(h=>h.Food)!=41||
           own.TreasuryGold!=cash||s.PlayedEvents.Contains(31)||s.PlayedEvents.Contains(12))
            throw new InvalidOperationException("The public near-harbor result changed; don't continue blind.");
        Console.WriteLine("PASS #23 bounded t31361, visible port since t31256, no named berth; crew215, minimum per-hull water/food44/41, fatigue8; no spend or fight.");
    }
}
static void ReachLondonFromAlexandriaSouth(GameSession s,bool ceutaOnly=false)
{
        void Hop(int id,string name,params (int,int)[] path)=>ManualLeg(s,id,name,path,0,0,0,0,harborManeuver:true,stopOnEncounter:true);
        Hop(17,"西拉庫薩",(23368,6336),(23160,6280),(21864,6280),(21768,6144),(21736,5880),(21704,5880));
        Hop(28,"突尼斯",(21736,5880),(21656,5976),(21320,5848),(21144,5880));
        Hop(27,"阿爾及爾",(21160,5784),(20456,5800),(20328,5896));
        Hop(12,"休達",(19384,6040));
        if(ceutaOnly)return;
        Hop(11,"里斯本",(18952,5912),(18952,5800),(19016,5752));
        Hop(4,"南特",(18888,5768),(18888,5144),(19864,4936));
        Hop(0,"倫敦",(19448,4696),(19448,4488),(19768,4456),(20056,4408),(20216,4280),(20136,4280));
        Send(s,new EnterFacility(11)); Drain(s);
}
static void InspectLondonQuotes(GameSession s)
{
    var w=s.World;
    var f=w.Forces[w.PlayerForceId];
    uint tick=w.WorldTick, gold=f.TreasuryGold;
    var shares=w.Towns.SelectMany(t=>t.ForceShares.Select(x=>(x.ForceId,x.SharePercent))).ToArray();

    Send(s,new OpenRouteMap()); Drain(s);
    var map=s.Screen.RouteMap;
    if(map?.AreaId!=0||map.Frame is null)
        throw new InvalidOperationException("Expected public North Sea route map");
    var visibleForceIds=new HashSet<int>();
    while(s.Screen.RouteMap?.Frame is {} frame)
    {
        visibleForceIds.UnionWith(frame.ForceBarIds);
        if(!frame.CanScrollForceRight) break;
        Send(s,new ScrollRouteMapForces(1)); Drain(s);
    }
    if(!visibleForceIds.SetEquals(new[]{4,5,22})||visibleForceIds.Contains(w.PlayerForceId))
        throw new InvalidOperationException("North Sea's visible force list changed");
    Console.WriteLine("North Sea self influence is not on the public route map: no own force button.");

    var ports=s.Screen.RouteMap!.Frame!.PortSpots.Select(x=>x.TownId).ToArray();
    if(!ports.SequenceEqual(new[]{0,2,4,5,7}))throw new InvalidOperationException("Visible North Sea ports changed");
    foreach(int id in ports)
    {
        Send(s,new OpenRouteMapTownInfo(id)); Drain(s);
        if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null){Send(s,new PickRouteMapOverlap(0)); Drain(s);}
        var port=s.Screen.RouteMap?.Frame?.TownPanel?.Info;
        if(port?.TownId!=id || port.IsDiscovered != (id is 0 or 4))
            throw new InvalidOperationException("North Sea discovery boundary changed");
        if(id==0 && (port.EconomyDev!=4808 || port.MilitaryDev!=4000 ||
           port.TopForces.Count!=1 || port.TopForces[0].IsPlayerForce ||
           port.TopForces[0].ForceId!=4 || port.TopForces[0].SharePercent!=77))
            throw new InvalidOperationException("London public development/share display changed");
        Console.WriteLine(port.IsDiscovered
            ? $"{port.TownName}: trade/military development {port.EconomyDev}/{port.MilitaryDev}; displayed shares {string.Join(',',port.TopForces.Select(x=>$"{x.ForceId}:{x.SharePercent}"))}"
            : $"{port.TownName}: undiscovered; share and development unknown");
        Send(s,new CloseRouteMapTownInfo()); Drain(s);
    }
    Send(s,new CloseRouteMap()); Drain(s);

    void Quote(PlayerAction a,string label,int step,int cap)
    {
        Send(s,a); Drain(s);
        if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step!=step||s.Pending.MaxAmount!=cap)
            throw new InvalidOperationException($"{label} changed: {Info(s)}");
        Console.WriteLine($"London public {label} quote: {step} per bag, max {cap}; no payment.");
        Send(s,new CommercialInvest(0)); Drain(s);
    }
    Send(s,new EnterFacility(6)); Drain(s);
    Quote(new ChooseMenuItem(0),"contract",2202,44040);
    Quote(new ChooseMenuItem(1),"military",2000,40000);
    Send(s,new ChooseMenuItem(7)); Drain(s);
    Send(s,new EnterFacility(1)); Drain(s);
    Quote(new SelectTradeMenu(1),"commercial",2404,48080);
    Send(s,new SelectTradeMenu(3)); Drain(s);
    if(s.Pending.Screen!=ScreenId.TownSceneView||w.WorldTick!=tick||f.TreasuryGold!=gold||
       !w.Towns.SelectMany(t=>t.ForceShares.Select(x=>(x.ForceId,x.SharePercent))).SequenceEqual(shares))
        throw new InvalidOperationException("Quote/cancel changed time, cash, or shares");
    Console.WriteLine($"PASS public London quotes cancelled in place at tick {tick}, gold {gold}, unchanged shares in every port.");
}

static void ReachLegalWest(GameSession s,bool east,bool directIndia)
{
    ManualLeg(s,40,"馬斯喀特",new[]{(26344,7176),(26520,7368)},722,365,366,3);
    if(s.PlayedEvents.Contains(243))throw new InvalidOperationException("Unexpected E243 at Muscat");
    if(east) ManualLeg(s,43,"哥亞",new[]{(26744,7400),(28248,8424)},1377,278,170,17);
    else ManualLeg(s,77,"喀拉蚩",new[]{(27816,7720),(27880,7704)},1216,321,234,14);
    if(s.PlayedEvents.Contains(243))throw new InvalidOperationException("Unexpected E243 before pier");
    if(directIndia)PalaceSpend(s,7,new[]{(0,20,1500),(1,20,1400),(1,13,1400)});
    int beforeForce=s.World.Persons[88].ForceId;
    Send(s,new EnterFacility(3)); Drain(s);
    if(!s.PlayedEvents.Contains(243)||(s.World.EventFlags[0]&16)==0||s.World.Persons[88].ForceId!=beforeForce||s.World.FlagshipCabinPersonIds[7]!=236 || (!directIndia && s.World.Forces[s.World.PlayerForceId].TreasuryGold!=167374))
        throw new InvalidOperationException($"Expected original-start exact E243 with no surveyor: {Info(s)}");
    Console.WriteLine($"E243 at {s.World.WorldTick}, treasury {s.World.Forces[s.World.PlayerForceId].TreasuryGold}; no commodity trade, no refit, no surveyor.");
}
static void ReachCalicut(GameSession s,bool quote,bool directIndia)
{
    ManualLeg(s,42,"卡利亥特",new[]{(28248,8728),(28440,8853)},directIndia?0u:1584u,342,344,16,true);
    if(s.PlayedEvents.Contains(118))throw new InvalidOperationException("E118 should need the first ruin visit");
    Send(s,new EnterFacility(11)); Drain(s);
    var w=s.World;
    var force=w.Forces[w.PlayerForceId];
    if(!s.PlayedEvents.Contains(118)||(w.RuinStates[13]&1)==0||(w.Items[184].Flags&4)==0||w.Towns[42].ForceShares.Any(a=>a.ForceId==w.PlayerForceId&&a.SharePercent>0))
        throw new InvalidOperationException($"Expected E118 and material #184 without any new contract: {Info(s)}");
    Console.WriteLine($"Calicut explored ruin #13, E118 and material #184 at {w.WorldTick}; India influence {force.SeaAreaInfluence[3]}, treasury {force.TreasuryGold}; no new contract.");
    if(!quote)return;
    uint tick=w.WorldTick, treasury=force.TreasuryGold;
    Send(s,new EnterFacility(6)); Drain(s);
    Send(s,new ChooseMenuItem(0)); Drain(s);
    if(s.Pending.Kind!=PendingKind.Amount)throw new InvalidOperationException($"Expected public Calicut contract quote: {Info(s)}");
    Console.WriteLine($"Calicut public contract quote bags step={s.Pending.Step}, max={s.Pending.MaxAmount}; available shares {100-w.Towns[42].ForceShares.Sum(a=>a.SharePercent)}.");
    Send(s,new CommercialInvest(0)); Drain(s);
    Send(s,new ChooseMenuItem(7)); Drain(s);
    if(w.WorldTick!=tick||force.TreasuryGold!=treasury)throw new InvalidOperationException("Quote changed time or paid out");
}
static void ReachIndiaMaterial(GameSession s,bool direct,bool pregate,bool eastSocotra)
{
    if(direct)
    {
        ManualLeg(s,79,"馬斯利巴丹",new[]{(28456,9144),(28728,9144),(28968,8728),(29160,8136)},0,0,0,0,stopAtIndia:true);
        return;
    }
    RefitSupplies(s);
    ManualLeg(s,44,"錫蘭",new[]{(28456,9144),(28856,9256)},0,0,0,0);
    ManualLeg(s,78,"馬德拉斯",new[]{(28728,9144),(28968,8728),(28936,8504)},0,0,0,0);
    if(!s.PlayedEvents.Contains(101))throw new InvalidOperationException($"Expected E101 on first Madras landing after E100: {Info(s)}");
    ManualLeg(s,79,"馬斯利巴丹",new[]{(29160,8200),(29160,8136)},0,0,0,0);
    if(!s.PlayedEvents.Contains(102))throw new InvalidOperationException($"Expected E102 on landing: {Info(s)}");
    if(s.Pending.Screen==ScreenId.PlazaMenu){Send(s,new LeaveFacility()); Drain(s);}
    Rest(s);
    ManualLeg(s,45,"加爾各答",new[]{(29672,7816),(29768,7592)},0,0,0,0);
    Send(s,new EnterFacility(4)); Drain(s);
    if(!s.PlayedEvents.Contains(197)||s.Pending.Kind!=PendingKind.Menu)throw new InvalidOperationException($"Expected E197's visible choice: {Info(s)}");
    Send(s,new ChooseMenuItem(2)); Drain(s);
    if((s.World.EventFlags[2]&256)==0 || (s.World.Items[167].Flags&4)!=0)
        throw new InvalidOperationException($"E197 must select Madras, not award #167: {Info(s)}");
    ManualLeg(s,79,"馬斯利巴丹",new[]{(29672,7816),(29160,8136)},0,0,0,0);
    ManualLeg(s,78,"馬德拉斯",new[]{(29160,8200),(28936,8504)},0,0,0,0);
    if(!s.PlayedEvents.Contains(103))throw new InvalidOperationException($"Expected Madras E103: {Info(s)}");
    if(s.PlayedEvents.Contains(198))throw new InvalidOperationException("E198 requires inn");
    uint tick=s.World.WorldTick;
    Send(s,new EnterFacility(8)); Drain(s);
    if(!s.PlayedEvents.Contains(198)||(s.World.Items[167].Flags&4)==0||s.World.WorldTick!=tick)
        throw new InvalidOperationException($"Expected #167 on inn entry without overnight fee: {Info(s)}");
    var f=s.World.Forces[s.World.PlayerForceId];
    Console.WriteLine($"Madras E198, true #167 at {s.World.WorldTick}; funds {f.TreasuryGold}; did not have to pay for room; E197 branch chosen in Calcutta.");
    if(!pregate)return;
    if(s.Pending.Screen==ScreenId.InnMenu){Send(s,new SelectInnMenu(2)); Drain(s);}
    ManualLeg(s,42,"卡利亥特",new[]{(28968,8728),(28728,9144),(28456,9144),(28440,8853)},0,0,0,0);
    uint before=f.TreasuryGold, pass=s.World.WorldTick;
    Send(s,new EnterFacility(11)); Drain(s);
    if(!s.PlayedEvents.Contains(224)||s.World.WorldTick!=pass||f.TreasuryGold!=before||(s.World.Items[167].Flags&4)==0)
        throw new InvalidOperationException($"E224 did not complete without payment at Calicut: {Info(s)}");
    Console.WriteLine($"Calicut E224 after actual #167 at {pass}; no passage of time or payment, treasury {before}, #167 still held.");
    if(eastSocotra)ManualLeg(s,76,"索哥德拉",new[]{(26024,8584)},7890,482,487,41,harborManeuver:true);

}
static void ProbeEarlyE225(GameSession s,bool direct)
{
    var w=s.World;
    var fleet=w.Fleets[w.PlayerFleetId];
    var f=w.Forces[w.PlayerForceId];
    var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    bool HoldingIndia()=> new[]{167,184}.All(i=>(w.Items[i].Flags&4)!=0);
    if(w.WorldTick!=7392||f.TreasuryGold!=76692||fleet.CurrentTownId!=42||(fleet.NavigationFlags&8)!=0||
       !s.PlayedEvents.Contains(224)||s.PlayedEvents.Contains(225)||w.Persons[37].ForceId==w.PlayerForceId||!HoldingIndia())
        throw new InvalidOperationException("Early E225 detour must share active Calicut E224 anchor.");
    Console.WriteLine($"Calicut identical anchor {w.WorldTick}; cash {f.TreasuryGold}, water/food {ships.Sum(h=>h.Water)}/{ships.Sum(h=>h.Food)}, crew {ships.Sum(h=>h.SailorCount)}, fatigue {fleet.Fatigue}");
    uint supplyPaid=0;
    void CountSupply(uint fee)=>supplyPaid+=fee;
    void Back(int id,string name,params (int,int)[] waypoints)
        => ManualLeg(s,id,name,waypoints,0,0,0,0,harborManeuver:true,onSupply:CountSupply);
    if(direct)
    {
        ManualLeg(s,76,"索哥德拉",new[]{(26024,8584)},7890,482,487,41,harborManeuver:true,onSupply:CountSupply);
        if(s.PlayedEvents.Contains(225)||!HoldingIndia()||supplyPaid!=990||f.TreasuryGold!=75702)
            throw new InvalidOperationException("Direct control changed India event/materials.");
        Console.WriteLine($"PASS Direct Socotra control {w.WorldTick}, elapsed {w.WorldTick-7392}, gold {f.TreasuryGold}, water/food {ships.Sum(h=>h.Water)}/{ships.Sum(h=>h.Food)}, fatigue {fleet.Fatigue}, crew {ships.Sum(h=>h.SailorCount)}, supply paid {supplyPaid}, E225 not played.");
        return;
    }
    Back(43,"哥亞",(28248,8728),(28248,8424));
    Back(40,"馬斯喀特",(26744,7400),(26520,7368));
    Back(41,"荷姆",(26344,7176),(26264,7000));
    Back(38,"巴斯拉",(26200,7112),(25928,7112),(25368,6712));
    var before=(w.WorldTick,f.TreasuryGold);
    Send(s,new EnterFacility(11)); Drain(s);
    if(!s.PlayedEvents.Contains(225)||!HoldingIndia()||before!=(8945u,73730u)||w.WorldTick!=before.WorldTick||f.TreasuryGold!=before.TreasuryGold||
       w.Persons[37].ForceId==w.PlayerForceId||s.PlayedEvents.Contains(226))
        throw new InvalidOperationException("E225 did not close at the Basra gate for no time/fee with both materials: "+Info(s));
    Console.WriteLine($"True Basra E225 at {w.WorldTick}, cash {f.TreasuryGold}; #167/#184 retained, #37 not aboard, no fee/time.");
    Back(41,"荷姆",(25928,7112),(26200,7112),(26264,7000));
    Back(40,"馬斯喀特",(26344,7176),(26520,7368));
    if(fleet.Fatigue>=32)Rest(s);
    ManualLeg(s,76,"索哥德拉",new[]{(26744,7400),(26744,7816),(26024,8584)},10561,376,380,30,harborManeuver:true,onSupply:CountSupply);
    if(fleet.CurrentTownId!=76||(fleet.NavigationFlags&8)!=0||f.TreasuryGold!=84765||supplyPaid!=4843||!s.PlayedEvents.Contains(225)||!HoldingIndia()||
       s.PlayedEvents.Contains(226)||s.PlayedEvents.Contains(228)||(w.Items[177].Flags&4)!=0)
        throw new InvalidOperationException("Socotra did not preserve only pre-cleared India detour: "+Info(s));
    Console.WriteLine($"PASS Early E225 same-game Socotra arrival {w.WorldTick}, elapsed {w.WorldTick-7392}, +{w.WorldTick-7890} ticks vs direct reference, gold {f.TreasuryGold}, water/food {ships.Sum(h=>h.Water)}/{ships.Sum(h=>h.Food)}, fatigue {fleet.Fatigue}, crew {ships.Sum(h=>h.SailorCount)}, supply paid {supplyPaid}, E225/#167/#184 retained.");
}
static void ReachAceh(GameSession s,bool brunei)
{
    var w=s.World;
    var fleet=w.Fleets[w.PlayerFleetId];
    if(fleet.CurrentTownId!=42 || !s.PlayedEvents.Contains(224) || (w.Items[167].Flags&4)==0 || (w.Items[184].Flags&4)==0)
        throw new InvalidOperationException("Missing real Indian preconditions: "+Info(s));
    if(s.Pending.Screen!=ScreenId.TownSceneView){Send(s,new LeaveFacility());Drain(s);}
    uint start=w.WorldTick;
    ManualLeg(s,44,"錫蘭",new[]{(28456,9144),(28856,9256)},0,0,0,0);
    ManualLeg(s,80,"阿鎮",new[]{(28856,9384),(29160,9352),(30856,9352),(30792,9400)},0,0,0,0,harborManeuver:true);
    Console.WriteLine($"PASS first NEW SEA harbor Aceh from Indian-material prefix: {start}->{w.WorldTick}; #167/#184 preserved {(w.Items[167].Flags&4)!=0}/{(w.Items[184].Flags&4)!=0}, E154 {s.PlayedEvents.Contains(154)}.");
    if(!brunei)return;
    ManualLeg(s,47,"麻六甲",new[]{(30856,9352),(31224,9720),(31320,9736)},0,0,0,0,harborManeuver:true);
    ManualLeg(s,48,"汶萊",new[]{(31400,9832),(31720,10024),(32152,9688),(32440,9656)},0,0,0,0,harborManeuver:true);
    if(s.PlayedEvents.Contains(154))throw new InvalidOperationException("E154 already opened before pier");
    uint arrived=w.WorldTick;
    Stock(s);
    if(arrived!=8589 || w.WorldTick!=arrived || !s.PlayedEvents.Contains(154) || (w.Items[188].Flags&4)!=0 || (w.Items[167].Flags&4)==0 || (w.Items[184].Flags&4)==0)
        throw new InvalidOperationException("Expected E154 on actual Brunei arrival/pier and no #188: "+Info(s));
    Console.WriteLine($"PASS first real E154 at Brunei {arrived}->{w.WorldTick}; elapsed from Indian pre-gate {w.WorldTick-start} ticks; Indian materials still held, no #188.");
}
static void ObserveSaekiMap(GameSession s,int port,uint tick)
{
    var w=s.World;
    var own=w.Forces[w.PlayerForceId];
    var relations=w.Forces.SelectMany(x=>x.DiplomaticStates).ToArray();
    var gold=own.TreasuryGold;
    var events=s.PlayedEvents.Count;
    if(w.WorldTick!=tick||s.Screen.TownInfo?.TownId!=port||!s.PlayedEvents.Contains(154)||(w.Items[188].Flags&4)!=0)
        throw new InvalidOperationException("Wrong first sea-area dock: "+Info(s));
    Send(s,new OpenRouteMap());Drain(s);
    if(s.Screen.RouteMap?.AreaId!=4){Send(s,new SwitchRouteMapArea(4));Drain(s);}
    var count=s.Screen.RouteMap?.Frame?.LocalFleets.Count;
    Console.WriteLine($"Public SEA port {port} at {tick}: {count} foreign fleet markers.");
    if(count!=0)throw new InvalidOperationException("Visible markers changed; review public details rather than assume this negative result.");
    Send(s,new CloseRouteMap());Drain(s);
    if(w.WorldTick!=tick||own.TreasuryGold!=gold||s.Screen.TownInfo?.TownId!=port||s.PlayedEvents.Count!=events||
       !s.PlayedEvents.Contains(154)||(w.Items[188].Flags&4)!=0||!relations.SequenceEqual(w.Forces.SelectMany(x=>x.DiplomaticStates)))
        throw new InvalidOperationException("Public chart changed route cost or progress: "+Info(s));
}
static void ReachSeoul(GameSession s,bool hangzhouRuin,bool saekiMap)
{
    var w=s.World; var f=w.Fleets[w.PlayerFleetId];
    uint start=w.WorldTick;
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54){Yes(s);}
    if(s.Pending.Screen==ScreenId.PierMenu){Send(s,new SelectPierMenu(3));Drain(s);}
    if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("Brunei post E154 not at town: "+Info(s));
    if(saekiMap)ObserveSaekiMap(s,48,8589);
    ManualLeg(s,49,"馬尼拉",new[]{(33208,8488),(33416,8392)},0,0,0,0,harborManeuver:true);
    if(saekiMap)ObserveSaekiMap(s,49,8890);
    ManualLeg(s,55,"泉州",new[]{(33272,8392),(33288,7288),(33320,7176)},0,0,0,0,harborManeuver:true);
    if(s.Pending.Screen!=ScreenId.EventChoiceMenu&&!s.PlayedEvents.Contains(93)){
        Send(s,new EnterFacility(1));Drain(s); Send(s,new SelectTradeMenu(3));Drain(s);
    }
    if(s.Pending.Screen==ScreenId.EventChoiceMenu)
    {
        var answer=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Text.Contains("兩邊都不是"));
        if(answer is null) throw new InvalidOperationException("Not the E93 public koan: "+Info(s));
        Send(s,new ChooseMenuItem(answer.Index));Drain(s);
    }
    if(w.WorldTick!=9165||w.Forces[w.PlayerForceId].SeaAreaInfluence[5]!=0||!s.PlayedEvents.Contains(93)||(w.Items[170].Flags&4)==0)throw new InvalidOperationException("Normal first China approach did not obtain #170: "+Info(s));
    Console.WriteLine($"PASS China Quanzhou E93 and true #170 at tick {w.WorldTick}, East influence {w.Forces[w.PlayerForceId].SeaAreaInfluence[5]}; no #188.");
    if(s.Pending.Screen==ScreenId.PlazaMenu){Send(s,new LeaveFacility());Drain(s);}
    ManualLeg(s,54,"杭州",new[]{(33656,6808),(33656,6600),(33560,6600),(33480,6632)},0,0,0,0,harborManeuver:true);
    if(hangzhouRuin)
    {
        var own=w.Forces[w.PlayerForceId];
        uint before=own.TreasuryGold;
        int messages=s.DialogLog.Count;
        if(w.WorldTick!=9410||before!=73851||w.RuinStates[16]!=0||s.Screen.TownInfo?.FacilityOpen[11]!=true)
            throw new InvalidOperationException("Expected actual first Hangzhou gate with no ruin knowledge.");
        Send(s,new EnterFacility(11));Drain(s);
        var heard=s.DialogLog.Skip(messages).Select(x=>x.Text).ToArray();
        if(w.WorldTick!=9410||before!=own.TreasuryGold||w.RuinStates[16]!=1||!heard.Any(x=>x.Contains("紫禁城")))
            throw new InvalidOperationException("Public ruin was not discovered, or changed cost/time.");
        Console.WriteLine($"PASS public Hangzhou discovery t9410, ruin16, cash {before}, {string.Join(" | ",heard)}.");
    }
    ManualLeg(s,57,"京城",new[]{(33624,6552),(33944,6104),(34056,6008)},0,0,0,0,harborManeuver:true);
    Send(s,new EnterFacility(11));Drain(s);
    foreach(var (index,word) in new[]{(0,"戰"),(2,"人"),(1,"行"),(1,"靜")})
    {
        if(s.Pending.Screen!=ScreenId.EventChoiceMenu || s.Pending.MenuOptions?.Any(x=>x.Index==index&&x.Enabled&&x.Text.Contains(word))!=true)
            throw new InvalidOperationException($"Missing E162 public choice {word}: "+Info(s));
        Send(s,new ChooseMenuItem(index));Drain(s);
    }
    if(w.WorldTick!=(hangzhouRuin?9568u:9570u)||w.Forces[w.PlayerForceId].TreasuryGold!=73593||w.Forces[w.PlayerForceId].SeaAreaInfluence[5]!=(hangzhouRuin?80:40)||w.RuinStates[16]!=(hangzhouRuin?1:0)||!s.PlayedEvents.Contains(162)||(w.Items[186].Flags&4)==0||(w.Items[188].Flags&4)!=0||(w.Items[179].Flags&4)!=0 ||
       (w.Items[167].Flags&4)==0||(w.Items[184].Flags&4)==0 || w.Forces[w.PlayerForceId].SeaAreaInfluence[5]>=2000)
        throw new InvalidOperationException("Mismatch for true #186 without #188/#179: "+Info(s));
    Console.WriteLine($"PASS actual #186 at Seoul tick {w.WorldTick}, +{w.WorldTick-start} from Brunei, East influence {w.Forces[w.PlayerForceId].SeaAreaInfluence[5]}, treasury {w.Forces[w.PlayerForceId].TreasuryGold}, #167/#184 preserved, no #188/#179.");
}
static void ProbeSeoulReturn(GameSession s,bool rest)
{
    var w=s.World; var fleet=w.Fleets[w.PlayerFleetId];
    if(fleet.CurrentTownId!=57||!s.PlayedEvents.Contains(162)||(w.Items[186].Flags&4)==0)
        throw new InvalidOperationException("Missing the actual Seoul state: "+Info(s));
    if(s.Pending.Screen==ScreenId.PlazaMenu){Send(s,new LeaveFacility());Drain(s);}
    ManualLeg(s,54,"杭州",new[]{(33944,6104),(33624,6552),(33480,6632)},0,0,0,0,harborManeuver:true);
    ManualLeg(s,55,"泉州",new[]{(33560,6600),(33656,6600),(33656,6808),(33320,7176)},11528,270,225,61,harborManeuver:true);
    if(rest)Rest(s);
    uint before=w.WorldTick;
    try
    {
        ManualLeg(s,49,"馬尼拉",new[]{(33288,7288),(33272,8392),(33416,8392)},0,0,0,0,harborManeuver:true);
    }
    catch(InvalidOperationException ex) when(s.Pending.Screen==ScreenId.CrewGoneMenu ||
          (s.Pending.Screen==ScreenId.OceanSceneView && s.Screen.Ocean?.Water==0 && s.Screen.Ocean?.Food==0))
    {
        var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
        int water=ships.Sum(h=>(int)h.Water), food=ships.Sum(h=>(int)h.Food), crew=ships.Sum(h=>(int)h.SailorCount);
        if(rest?(before!=12008||w.WorldTick!=13584||s.Pending.Screen!=ScreenId.OceanSceneView||
                 water!=0||food!=0||crew!=215||fleet.Fatigue!=86):
                (before!=11528||w.WorldTick!=13632||s.Pending.Screen!=ScreenId.CrewGoneMenu))
            throw new InvalidOperationException("Fixed safe-stop outcome changed: "+Info(s),ex);
        if(fleet.CurrentTownId==49||s.PlayedEvents.Contains(6)||(w.Items[178].Flags&4)!=0||(w.Items[185].Flags&4)!=0||(w.Items[186].Flags&4)==0)
            throw new InvalidOperationException("Incorrect landing, reward or earlier material state after the safe stop: "+Info(s));
        Console.WriteLine($"PASS guarded return (rest={rest}): {before}->{w.WorldTick}, public {s.Pending.Screen}; stores {water}/{food}, crew {crew}, fatigue {fleet.Fatigue}; no Manila landing; #186 retained. {Info(s)}");
        return;
    }
    throw new InvalidOperationException("Fixed boundary no longer stops before Manila: "+Info(s));
}
static void ProbeMacauReturn(GameSession s,bool refit,bool ruinCalicut)
{
    var w=s.World; var fleet=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId];
    if(fleet.CurrentTownId!=57||!s.PlayedEvents.Contains(162)||(w.Items[186].Flags&4)==0)
        throw new InvalidOperationException("Missing the actual Seoul state: "+Info(s));
    if(s.Pending.Screen==ScreenId.PlazaMenu){Send(s,new LeaveFacility());Drain(s);}
    uint start=w.WorldTick,cash=force.TreasuryGold;
    ManualLeg(s,54,"杭州",new[]{(33944,6104),(33624,6552),(33480,6632)},0,0,0,0,harborManeuver:true);
    ManualLeg(s,55,"泉州",new[]{(33560,6600),(33656,6600),(33656,6808),(33320,7176)},ruinCalicut?11511u:11528u,ruinCalicut?251:270,ruinCalicut?247:225,ruinCalicut?58:61,harborManeuver:true);
    uint quanzhou=force.TreasuryGold;
    Rest(s);
    Console.WriteLine($"Quanzhou rest ends with treasury {force.TreasuryGold}; net cash {((long)force.TreasuryGold-quanzhou)}.");
    ManualLeg(s,56,"澳門",new[]{(33288,7288),(32888,7576),(32680,7544)},0,0,0,0,harborManeuver:true);
    Console.WriteLine($"Macau actual dock {w.WorldTick}, treasury {force.TreasuryGold}.");
    if(refit)
    {
        if(w.WorldTick!=(ruinCalicut?12382u:12409u)||force.TreasuryGold!=(ruinCalicut?87828u:74129u))throw new InvalidOperationException("Macau comparison start changed");
        var crew=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i].SailorCount).ToArray();
        var staff=w.FlagshipCabinPersonIds.ToArray();
        int old=s.DialogLog.Count;
        RefitSupplies(s,escort:true);
        if(w.WorldTick!=(ruinCalicut?12478u:12505u)||!crew.SequenceEqual(fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i].SailorCount))||
           !staff.SequenceEqual(w.FlagshipCabinPersonIds))
            throw new InvalidOperationException("Refit changed roster or did not take two days");
        Console.WriteLine($"PASS real Macau 18 stores, same crew/cabins, treasury 74129->{force.TreasuryGold}; public messages {string.Join(',',s.DialogLog.Skip(old).Select(e=>e.MsgId))}.");
    }
    if(fleet.Fatigue>=35)Rest(s);
    ManualLeg(s,81,"吉阿丁",new[]{(32120,8840),(31944,8840)},0,0,0,0,harborManeuver:true);
    int before=force.SeaAreaInfluence[4]; uint tick=w.WorldTick,gold=force.TreasuryGold;
    if((w.RuinStates[24]&1)!=0||before>=2000)throw new InvalidOperationException("Expected unvisited Southeast ruin below 2000");
    Send(s,new EnterFacility(11));Drain(s);
    Console.WriteLine($"Ruin observations: state {w.RuinStates[24]}, influence {before}->{force.SeaAreaInfluence[4]}, cash {cash} / {gold}->{force.TreasuryGold}; inventory 178/185/186/167/184 {string.Join(',',new[]{178,185,186,167,184}.Select(i=>w.Items[i].Flags&4))}; last dialogues {string.Join(',',s.DialogLog.TakeLast(6).Select(d=>d.MsgId))}.");
    if((w.RuinStates[24]&1)==0 || (ruinCalicut&&(tick!=13081||(w.RuinStates[16]&1)==0)) || (!refit && tick!=13818) || force.SeaAreaInfluence[4]!=before+40 || w.WorldTick!=tick||force.TreasuryGold!=gold||
       (w.Items[178].Flags&4)!=0||(w.Items[185].Flags&4)!=0||(w.Items[186].Flags&4)==0 ||
       (w.Items[167].Flags&4)==0||(w.Items[184].Flags&4)==0)
        throw new InvalidOperationException("Expected free, zero-time ruin #24 without SEA materials: "+Info(s));
    Console.WriteLine($"PASS Macau route with prerequisite #24: {start}->{tick} (+{tick-start}); influence {before}->{force.SeaAreaInfluence[4]}, ruin no fee/no time, treasury {cash}->{gold}; #186/#167/#184 retained and no #178/#185.");
}
static void ProbeRefittedMalacca(GameSession s,bool ruinCalicut)
{
    var w=s.World; var fleet=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId];
    var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    if(fleet.CurrentTownId!=81||(w.RuinStates[24]&1)==0||ships.Sum(i=>i.RoomTypes.Count(r=>r==9))!=18)
        throw new InvalidOperationException("Missing true refitted Gia Dinh state: "+Info(s));
    uint inPort=w.WorldTick,gold=force.TreasuryGold;
    Rest(s); // Same ten-day rest policy as the 14-room comparison.
    uint depart=w.WorldTick;
    Console.WriteLine($"Refitted Gia Dinh rest {inPort}->{depart}, treasury {gold}->{force.TreasuryGold}.");
    ManualLeg(s,47,"麻六甲",new[]{(31880,9960),(31720,10024),(31400,9832),(31320,9736)},ruinCalicut?15205u:16036u,ruinCalicut?170:142,ruinCalicut?172:147,ruinCalicut?73:77,harborManeuver:true);
    if(depart!=(ruinCalicut?13561u:14392u)||fleet.CurrentTownId!=47||force.TreasuryGold!=(ruinCalicut?90053u:109082u)||ships.Sum(i=>(int)i.SailorCount)!=215||
       (w.Items[167].Flags&4)==0||(w.Items[184].Flags&4)==0||(w.Items[186].Flags&4)==0)
        throw new InvalidOperationException("Missing expected legal Malacca arrival or retained materials");
    Console.WriteLine($"PASS refitted to Malacca: {depart}->{w.WorldTick}, treasury {force.TreasuryGold}; #24 and #167/#184/#186 retained.");
}
static void ContinueRefitIndia(GameSession s,bool ruinCalicut)
{
    var w=s.World; var fleet=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId];
    uint start=w.WorldTick,gold=force.TreasuryGold;
    if(fleet.CurrentTownId!=47||start!=(ruinCalicut?15205u:16036u)||gold!=(ruinCalicut?90053u:109082u)||fleet.Fatigue!=(ruinCalicut?73:77)||
       (w.RuinStates[24]&1)==0||force.SeaAreaInfluence[4]!=40)
        throw new InvalidOperationException("Missing the actual refitted Malacca state: "+Info(s));
    int scans=s.EventScans.Count;
    Send(s,new EnterFacility(4));Drain(s);
    if(s.PlayedEvents.Contains(229)||!s.EventScans.Skip(scans).Any(k=>k.Kind==7&&k.W1==47&&k.W2==4)||
       s.Pending.Screen!=ScreenId.TavernMenu||start!=w.WorldTick||gold!=force.TreasuryGold)
        throw new InvalidOperationException("Expected negative E229 through the real Malacca tavern at 40: "+Info(s));
    Send(s,new SelectTavernMenu(4));Drain(s);
    Console.WriteLine($"PASS E229 negative at actual Malacca tavern {start}, SEA influence 40, #24 explored, no fee/wait.");
    void RestIfHigh()
    {
        if(fleet.Fatigue<35)return;
        uint rg=force.TreasuryGold;
        Rest(s);
        Console.WriteLine($"Rest at town {fleet.CurrentTownId}: treasury {rg}->{force.TreasuryGold}.");
    }
    RestIfHigh();
    ManualLeg(s,80,"阿鎮",new[]{(31224,9720),(30856,9352),(30792,9400)},0,0,0,0,harborManeuver:true);
    RestIfHigh();
    ManualLeg(s,44,"錫蘭",new[]{(30856,9352),(29160,9352),(28856,9384),(28856,9256)},0,0,0,0,harborManeuver:true);
    RestIfHigh();
    ManualLeg(s,42,"卡利亥特",new[]{(28456,9144),(28440,8853)},ruinCalicut?16509u:17343u,ruinCalicut?857:835,ruinCalicut?857:837,ruinCalicut?4:5,harborManeuver:true);
    if(w.WorldTick!=(ruinCalicut?16509u:17343u)||force.TreasuryGold!=(ruinCalicut?98146u:106964u)||(ruinCalicut&&((w.RuinStates[16]&1)==0||(w.RuinStates[24]&1)==0))||fleet.ShipInstanceIds.Where(i=>i!=208).Sum(i=>w.Ships[i].SailorCount)!=215||
       (w.Items[167].Flags&4)==0||(w.Items[184].Flags&4)==0||(w.Items[186].Flags&4)==0||
       !s.PlayedEvents.Contains(224)||s.PlayedEvents.Contains(225)||w.Persons[37].ForceId==w.PlayerForceId)
        throw new InvalidOperationException("Wrong carried materials or Indian story/crew after return: "+Info(s));
    Console.WriteLine($"PASS actual return to Calicut: Malacca {start}->{w.WorldTick}, treasury {gold}->{force.TreasuryGold}; retains #167/#184/#186, E224 was already complete, E225 Basra not played, #37 not in player force.");
}
static void ProbeMalaccaStop(GameSession s)
{
    var w=s.World; var fleet=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId];
    var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    uint start=w.WorldTick,cash=force.TreasuryGold;
    if(start!=13818||fleet.CurrentTownId!=81||(w.RuinStates[24]&1)==0||(w.Items[186].Flags&4)==0||cash!=86090)
        throw new InvalidOperationException("Missing the actual Gia Dinh state: "+Info(s));
    Rest(s);
    uint depart=w.WorldTick;
    if(depart!=14298||force.TreasuryGold!=86080||fleet.Fatigue!=0)
        throw new InvalidOperationException("Gia Dinh rest changed: "+Info(s));
    try
    {
        ManualLeg(s,47,"麻六甲",new[]{(31880,9960),(31720,10024),(31400,9832),(31320,9736)},0,0,0,0,harborManeuver:true);
    }
    catch(InvalidOperationException ex) when(s.Pending.Screen==ScreenId.OceanSceneView && s.Screen.Ocean?.Water==0 && s.Screen.Ocean?.Food==0)
    {
        if(w.WorldTick!=15840||fleet.CurrentTownId==47||ships.Sum(i=>(int)i.Water)!=0||ships.Sum(i=>(int)i.Food)!=0||
           ships.Sum(i=>(int)i.SailorCount)!=215||fleet.Fatigue!=82||
           s.Screen.Ocean?.FleetX!=31806||s.Screen.Ocean?.FleetY!=9992||
           (w.Items[167].Flags&4)==0 || (w.Items[184].Flags&4)==0 || (w.Items[186].Flags&4)==0 ||
           (w.RuinStates[24]&1)==0 || s.PlayedEvents.Contains(229))
            throw new InvalidOperationException("The fixed stop changed: "+Info(s),ex);
        Console.WriteLine($"PASS guarded Gia Dinh westbound {start}->{depart}->{w.WorldTick}; zero water/food, 215 crew, fatigue82; cash {cash}->{force.TreasuryGold}; no Malacca/Calicut or E229; #24 and #167/#184/#186 retained.");
        return;
    }
    throw new InvalidOperationException("Fixed departure unexpectedly reached Malacca: "+Info(s));
}
static void CheckBoundedSharkSeparation(GameSession s,NavalBattleViewState initial)
{
    var home=initial.Ships.Where(x=>x.Side==0).ToDictionary(x=>x.MobileSlot);
    var flag=home[0]; var shark=initial.Ships.Single(x=>x.Side==2);
    static double? Range(BattleShipView? x,BattleShipView? y) =>
        x?.ScreenX is double ax && x.ScreenY is double ay && y?.ScreenX is double bx && y.ScreenY is double by
        ? Math.Sqrt(Math.Pow(ax-bx,2)+Math.Pow(ay-by,2)):null;
    double before=Range(flag,shark)??throw new InvalidOperationException("No visible projections; no frames advanced.");
    int course=(int)Math.Round(Math.Atan2(flag.ScreenX!.Value-shark.ScreenX!.Value,shark.ScreenY!.Value-flag.ScreenY!.Value)*128/Math.PI)&255;
    for(int frame=1;frame<=48;frame++)
    {
        Send(s,new SailStep(1,Heading:course,BattleFrames:1));Drain(s);
        var m=s.Screen.NavalBattle;
        bool lost=m!=null&&(m.Ships.Count(x=>x.Side==0)!=home.Count||m.Ships.Any(x=>x.Side==0&&(!home.TryGetValue(x.MobileSlot,out var start)||x.Durability<start.Durability||x.SailorCount<start.SailorCount)));
        if(!lost&&s.Pending.Screen==ScreenId.NavalBattleView&&frame<48)continue;
        var after=Range(m?.Ships.FirstOrDefault(x=>x.MobileSlot==0),m?.Ships.FirstOrDefault(x=>x.Side==2));
        if(lost||frame!=48||s.World.WorldTick!=23872||s.Pending.Screen!=ScreenId.NavalBattleView||after is null||after>=before||
           !new[]{167,176,184,186}.All(id=>(s.World.Items[id].Flags&4)!=0))
            throw new InvalidOperationException("Different bounded outcome; did not sail on after stop.");
        Console.WriteLine($"PASS bounded passive stop: 48 frames before/after projected range {before:F2}/{after:F2}, t23872. No exit, no damage, materials retained.");
        return;
    }
    throw new InvalidOperationException("No result by safety limit.");
}
static void ObservePublicTrend(GameSession s,int port,uint tick)
{
    var card=s.Screen.TownInfo??throw new InvalidOperationException("No currently published town card.");
    if(card.TownId!=port||s.World.WorldTick!=tick)
        throw new InvalidOperationException("Unexpected actual trade-scouting waypoint.");
    var visible=card.TrendCommodities;
    Console.WriteLine($"TREND from public town card only: port {port}, t{tick}; {visible.Count} announcements: {string.Join(" / ",visible.Select(i=>i.Name))}.");
    int share=card.TopForces.Where(x=>x.IsPlayerForce).Sum(x=>x.SharePercent);
    Console.WriteLine($"TREND public player share at {port}: {share}%.");
    if(share==0)return; // Never buy a market seat just to inspect this trade.
    uint gold=s.World.Forces[s.World.PlayerForceId].TreasuryGold;
    Send(s,new EnterFacility(1));Drain(s);
    if(s.Pending.Screen==ScreenId.TradeMenu){Send(s,new SelectTradeMenu(0));Drain(s);}
    if(s.Screen.Trading is not {} table)throw new InvalidOperationException("Market is not yet open without further action; stop.");
    var targets=visible.Select(x=>x.CommodityId).ToHashSet();
    var matches=new List<string>();
    foreach(var ship in table.Ships.Where(x=>x.HasShip))
    {
        Send(s,new SelectShip(ship.ShipSlot));Drain(s);
        var rows=s.Screen.Trading?.CargoSlots??throw new InvalidOperationException("No public cargo layout.");
        matches.AddRange(rows.Where(x=>x.CommodityId is int item&&targets.Contains(item)).Select(x=>x.Name??"?"));
    }
    Console.WriteLine($"TREND cargo matches {matches.Count}: {string.Join(" / ",matches)}; no sale.");
    Send(s,new CancelTrade());Drain(s);
    if(s.Pending.Screen==ScreenId.TradeMenu){Send(s,new SelectTradeMenu(3));Drain(s);}
    if(s.Pending.Screen!=ScreenId.TownSceneView||s.World.WorldTick!=tick||s.World.Forces[s.World.PlayerForceId].TreasuryGold!=gold)
        throw new InvalidOperationException("Market inspection unexpectedly changed time or gold.");

}
static void ReachEastAfrica(GameSession s,bool eastGeorge,bool eastAlex,bool detour=false,bool saoTome=false,bool recoverCanary=false,bool earlyE225Alex=false,bool earlyE225Rest=false,bool ruinGeorge=false,bool canaryContract=false)
{
    var w=s.World;
    var force=w.Forces[w.PlayerForceId];
    ManualLeg(s,37,"摩加迪休",new[]{(25928,8536),(25832,8856),(25176,9800),(25016,9800)},0,0,0,0,harborManeuver:true);
    Stock(s);
    if(!s.PlayedEvents.Contains(156))throw new InvalidOperationException($"Expected E156 at Mogadishu pier: {Info(s)}");
    ManualLeg(s,36,"莫三比克",new[]{(24552,11640)},0,0,0,0,fromPier:true,ready:true,harborManeuver:true);
    if(!detour)RefitSupplies(s,escort:true);
    else Console.WriteLine($"Mozambique at {w.WorldTick} retains the 18 legal Macau holds; skip duplicate refit.");
    Rest(s);
    ManualLeg(s,34,"索法拉",new[]{(24584,11864),(24016,12792),(23912,12784),(23896,12744)},0,0,0,0,harborManeuver:true);
    Send(s,new EnterFacility(9)); Drain(s);
    if((w.RuinStates[11]&1)==0||!s.PlayedEvents.Contains(224)||(w.Items[167].Flags&4)==0||(w.Items[184].Flags&4)==0)
        throw new InvalidOperationException($"Expected East phase carried into the first African ruin: {Info(s)}");
    Console.WriteLine($"Eastern crossover at Sofala first ruin: tick {w.WorldTick}, treasury {force.TreasuryGold}; E224 and two Indian materials retained.");
    if(!eastGeorge)return;
    if(earlyE225Rest)
    {
        var fleet=w.Fleets[w.PlayerFleetId];
        if(w.WorldTick!=13848||fleet.CurrentTownId!=34||fleet.Fatigue!=78)
            throw new InvalidOperationException("Early E225 rest must share the exact Sofala anchor");
        Rest(s);
        if(w.WorldTick!=14328||fleet.Fatigue!=0)
            throw new InvalidOperationException("Sofala public recovery did not close");
    }
    ManualLeg(s,35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)},0,0,0,0,harborManeuver:true);
    if(w.Fleets[w.PlayerFleetId].Fatigue>=32)Rest(s);
    ManualLeg(s,33,"盧安達",new[]{(21960,13832),(21160,11960),(21448,11064)},0,0,0,0,harborManeuver:true);
    if(w.Fleets[w.PlayerFleetId].Fatigue>=32)Rest(s);
    if(saoTome||earlyE225Rest)
    {
        if((saoTome&&w.WorldTick!=(ruinGeorge?19821u:20594u))||w.Fleets[w.PlayerFleetId].CurrentTownId!=33)
            throw new InvalidOperationException("Sao Tome candidate must share the direct experiment's arrival in Luanda.");
        ManualLeg(s,73,"聖多美",new[]{(20744,9976)},0,0,0,0,harborManeuver:true);
        Console.WriteLine($"Sao Tome actual intermediate dock at {w.WorldTick}, cash {force.TreasuryGold}; fill through its public pier before next segment.");
    }
    ManualLeg(s,29,"聖喬治",new[]{(20440,9304)},0,0,0,0,harborManeuver:true);
    Send(s,new EnterFacility(11)); Drain(s);
    if(!s.PlayedEvents.Contains(107)||!s.PlayedEvents.Contains(117)||(w.Items[176].Flags&4)==0)
        throw new InvalidOperationException($"Eastern crossover expected #176 in Saint George: {Info(s)}");
    Console.WriteLine($"East first also acquired Saint George #176 at {w.WorldTick}, treasury {force.TreasuryGold}; retained Indian chain.");
    if(ruinGeorge)
    {
        var f=w.Fleets[w.PlayerFleetId];
        var ships=f.ShipInstanceIds.Where(id=>id!=208).Select(id=>w.Ships[id]).ToArray();
        if(w.WorldTick!=21695||force.TreasuryGold!=92675||f.CurrentTownId!=29||f.Fatigue!=48||
           ships.Sum(x=>x.SailorCount)!=215||ships.Sum(x=>x.Water)!=449||ships.Sum(x=>x.Food)!=448||
           !new[]{16,24,11}.All(id=>(w.RuinStates[id]&1)!=0)||
           !new[]{167,176,184,186}.All(id=>(w.Items[id].Flags&4)!=0))
            throw new InvalidOperationException("Expected same-world new material without splicing or lost progress.");
        Console.WriteLine("PASS Saint George from true Calicut with #16: four materials, three ruins, unchanged crew, no true proof claimed.");
    }
    if(eastAlex)ReachCanary(s,true,true,true,false,true,true,eastCase:true,eastDetour:detour,saoTome:saoTome,recoverCanary:recoverCanary,earlyE225Alex:earlyE225Alex,canaryContract:canaryContract);

}
static void PalaceSpend(GameSession s,int facility,(int menu,int bags,int expectedStep)[] moves)
{
    Send(s,new EnterFacility(facility)); Drain(s);
    var player=s.World.Forces[s.World.PlayerForceId];
    var town=s.World.Towns[s.World.Fleets[s.World.PlayerFleetId].CurrentTownId];
    foreach(var (menu,bags,expectedStep) in moves)
    {
        int share=town.ForceShares.Where(a=>a.ForceId==s.World.PlayerForceId).Sum(a=>a.SharePercent);
        int empty=100-town.ForceShares.Sum(a=>a.SharePercent);
        int previousInfluence=player.SeaAreaInfluence[3];
        Send(s,new ChooseMenuItem(menu)); Drain(s);
        int step=s.Pending.Step;
        int total=step*bags;
        if(s.Pending.Kind!=PendingKind.Amount||step!=expectedStep||total>s.Pending.MaxAmount||player.TreasuryGold<total+50000||empty<bags)
            throw new InvalidOperationException($"Stop on changed quote, shares, or reserve: {Info(s)}, menu {menu}, expected {expectedStep}, actual {step}, max {s.Pending.MaxAmount}, empty {empty}, treasury {player.TreasuryGold}");
        Send(s,new CommercialInvest(total)); Drain(s);
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)
        {
            if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException($"Monthly report: {Info(s)}");
            Drain(s);
        }
        int nextShare=town.ForceShares.Where(a=>a.ForceId==s.World.PlayerForceId).Sum(a=>a.SharePercent);
        if(nextShare-share!=bags)throw new InvalidOperationException($"Expected true empty-share gain {bags}, got {nextShare-share}: {Info(s)}");
        Console.WriteLine($"Paid {total} in menu {menu}: player share {share}->{nextShare}, India influence {previousInfluence}->{player.SeaAreaInfluence[3]}, tick {s.World.WorldTick}.");
    }
    Send(s,new ChooseMenuItem(7)); Drain(s);
}
static void ReachSocotra(GameSession s,bool skipKarachi,bool mogadishu,bool sofala,bool george,bool georgeRefit,bool skipLuandaRest,bool north,bool fullNorth,bool tackNorth,bool toIberia,bool toLisbon,bool toMed,bool toAlex,bool cashProbe=false,bool london=false,bool atlantic=false)
{
    ManualLeg(s,40,"馬斯喀特",new[]{(27816,7720),(26520,7368)},skipKarachi?0u:1891u,250,149,20,true,skipKarachi);
    if(skipKarachi)return;
    ManualLeg(s,76,"索哥德拉",new[]{(26744,7400),(26744,7816),(26024,8584)},2467,192,190,22);
    var w=s.World;
    var force=w.Forces[w.PlayerForceId];
    var ships=w.Fleets[w.PlayerFleetId].ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    uint before=force.TreasuryGold;
    if(w.Towns[76].ForceShares.Any(a=>a.ForceId==w.PlayerForceId&&a.SharePercent>0))
        throw new InvalidOperationException("Fixture unexpectedly has Socotra share");
    Stock(s);
    if(ships.Sum(h=>(int)h.Water)!=450||ships.Sum(h=>(int)h.Food)!=450)
        throw new InvalidOperationException($"Socotra did not replenish: {Info(s)}");
    Console.WriteLine($"Socotra 0% share, actual replenishment to 450/450, fee {before-force.TreasuryGold}, tick {w.WorldTick}.");
    if(mogadishu)
    {
        ManualLeg(s,37,"摩加迪休",new[]{(25928,8536),(25832,8856),(25176,9800),(25016,9800)},3084,174,172,25,true,false,true);
        if(s.PlayedEvents.Contains(156))throw new InvalidOperationException("E156 should need the pier");
        Stock(s);
        if(!s.PlayedEvents.Contains(156))throw new InvalidOperationException($"Expected E156 at Mogadishu pier: {Info(s)}");
        Console.WriteLine($"Mogadishu E156 at {w.WorldTick}, joined on actual resupply; no extra port stop.");
        if(sofala)
        {
            ManualLeg(s,36,"莫三比克",new[]{(24552,11640)},0,0,0,0,true,false,true);
            ManualLeg(s,34,"索法拉",new[]{(24584,11864),(23960,12744),(23896,12744)},0,0,0,0);
            int beforeInfluence=force.SeaAreaInfluence[2];
            Send(s,new EnterFacility(9)); Drain(s);
            if((w.RuinStates[11]&1)==0 || force.SeaAreaInfluence[2]-beforeInfluence!=10)
                throw new InvalidOperationException($"Expected Sofala first ruin exploration: {Info(s)}");
            Console.WriteLine($"Sofala first ruin #11 at {w.WorldTick}; E76 {s.PlayedEvents.Contains(76)}, influence {beforeInfluence}->{force.SeaAreaInfluence[2]}; not a proof award.");
            if(george)
            {
                if(georgeRefit)
                {
                    RefitSupplies(s);
                }
                if(!georgeRefit)
                {
                    ManualLeg(s,35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)},0,0,0,0,stopAtCape:true);
                    return;
                }
                ManualLeg(s,35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)},5485,208,205,55);
                Rest(s);
                ManualLeg(s,33,"盧安達",new[]{(21960,13832),(21160,11960),(21448,11064)},7091,207,206,37);
                if(skipLuandaRest)
                {
                    ManualLeg(s,29,"聖喬治",new[]{(20440,9304)},0,0,0,0,stopAtGeorge:true);
                    return;
                }
                Rest(s);
                ManualLeg(s,29,"聖喬治",new[]{(20440,9304)},9117,76,8,65);
                Send(s,new EnterFacility(11)); Drain(s);
                if(!s.PlayedEvents.Contains(107)||!s.PlayedEvents.Contains(117)||(w.Items[176].Flags&4)==0)
                    throw new InvalidOperationException($"Expected both events and material #176: {Info(s)}");
                Console.WriteLine($"Saint George E107/E117 and #176 acquired at {w.WorldTick}; treasury {force.TreasuryGold}, Africa influence {force.SeaAreaInfluence[2]}; no proof award.");
                if(north) ReachCanary(s,fullNorth,tackNorth,toIberia,toLisbon,toMed,toAlex,cashProbe:cashProbe,london:london,atlantic:atlantic);
            }
        }
    }
}
static void VerifyCanaryContractBranch(GameSession s)
{
    var w=s.World;
    var f=w.Fleets[w.PlayerFleetId];
    var money=w.Forces[w.PlayerForceId];
    var hulls=f.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    int OwnPublic()=>s.Screen.TownInfo?.TopForces.Where(row=>row.IsPlayerForce).Sum(row=>row.SharePercent)??-1;
    if(w.WorldTick!=27477||money.TreasuryGold!=137828||f.CurrentTownId!=31||f.Fatigue!=0||hulls.Sum(h=>h.SailorCount)!=215||OwnPublic()!=0)
        throw new InvalidOperationException("Actual recovered Las Palmas anchor changed.");
    Send(s,new EnterFacility(7));Drain(s);Send(s,new ChooseMenuItem(0));Drain(s);
    if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step!=438||s.Pending.MaxAmount<438)throw new InvalidOperationException("Different public minimum contract.");
    Send(s,new CommercialInvest(438));Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Monthly report");Drain(s);}
    Send(s,new ChooseMenuItem(7));Drain(s);
    if(w.WorldTick!=27525||money.TreasuryGold!=137390||OwnPublic()!=1||f.Fatigue>=45||hulls.Sum(h=>h.SailorCount)!=215)
        throw new InvalidOperationException("Expected public positive 1% stake after a single legal payment.");
    Console.WriteLine("PASS real #31 public first stake paid 438, to t27525, share1%.");
    ManualLeg(s,13,"塞爾維亞",new[]{(19304,5976)},28013,782,685,8,fullSail:true,stopOnEncounter:true,firstContractGuard:true);
    if(money.TreasuryGold!=157039||OwnPublic()!=0)throw new InvalidOperationException("Different genuine Seville anchor.");
    Console.WriteLine($"Seville public town shares: {string.Join(';',s.Screen.TownInfo!.TopForces.Select(q=>$"{q.ForceId}/{q.SharePercent}"))}; Seville contract quote checked after reading only this displayed card.");
    Send(s,new EnterFacility(6));Drain(s);
    if(s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled&&x.Text=="合約")!=true)throw new InvalidOperationException("No visible contract choice.");
    int start=s.DialogLog.Count;Send(s,new ChooseMenuItem(0));Drain(s);
    Console.WriteLine("Seville contract public dialogue: "+string.Join(" | ",s.DialogLog.Skip(start).Select(d=>$"{d.MsgId}/{d.Text}")));
    if(s.Pending.Kind!=PendingKind.Menu||s.Pending.Screen!=ScreenId.PalaceMenu||
       w.WorldTick!=28013||money.TreasuryGold!=157039)
        throw new InvalidOperationException("Public no-quote branch changed.");
    Console.WriteLine("PASS actual Seville no quotation at t28013, no fee or further voyage; auto not established.");
}
static void ReachCanary(GameSession s,bool fullNorth,bool tackNorth,bool toIberia,bool toLisbon,bool toMed,bool toAlex,bool eastCase=false,bool cashProbe=false,bool london=false,bool atlantic=false,bool eastDetour=false,bool saoTome=false,bool recoverCanary=false,bool earlyE225Alex=false,bool canaryContract=false)
{
    if(!eastCase||s.World.Fleets[s.World.PlayerFleetId].Fatigue>=32)Rest(s);
    ManualLeg(s,72,"希拉雷奧湟",new[]{(19864,9560),(19016,9560),(18488,9160),(18488,8968)},eastCase?0u:10377u,416,337,15,harborManeuver:eastCase);
    ManualLeg(s,32,"綠角",new[]{(18136,8856),(18056,8376)},eastCase?0u:11697u,117,125,62,harborManeuver:eastCase);
    if(s.World.Fleets[s.World.PlayerFleetId].Fatigue>=(eastCase?32:40))Rest(s);
    var way=tackNorth?new[]{(18056,7824),(17792,7560),(18056,7288),(17792,7024),(18056,6824),(18152,6824)}:new[]{(18056,6824),(18152,6824)};
    ManualLeg(s,31,"拉斯帕馬斯",way,tackNorth&&!eastCase?13118u:0u,268,271,28,stopAtCanary:!tackNorth,fullSail:fullNorth,expectedArrivalCrew:saoTome?192:215);
    if(saoTome)
    {
        if(s.World.WorldTick!=26949||s.World.Fleets[s.World.PlayerFleetId].CurrentTownId!=31||
           s.World.Fleets[s.World.PlayerFleetId].Fatigue!=80||s.Pending.Screen!=ScreenId.TownSceneView)
            throw new InvalidOperationException("Did not reproduce the observed Las Palmas boundary.");
        if(!recoverCanary)throw new InvalidOperationException("Actual Las Palmas docking confirmed; policy stops for 192 crew and fatigue 80.");
        RecoverCanaryFleet(s);
        if(canaryContract){VerifyCanaryContractBranch(s);return;}
    }
    if(!toIberia)return;
    if(toLisbon)ManualLeg(s,11,"里斯本",new[]{(19016,5752)},13529,528,530,24,fullSail:true);
    else
    {
        ManualLeg(s,13,"塞爾維亞",new[]{(19304,5976)},eastCase?0u:13469u,548,550,22,fullSail:true);
        FitCompass(s,eastCase);
        if(london){
          void North(int id,string name,params (int,int)[] path)=>ManualLeg(s,id,name,path,0,0,0,0,harborManeuver:true);
          North(11,"里斯本",(18952,5912),(18952,5800),(19016,5752));
          North(4,"南特",(18888,5768),(18888,5144),(19864,4936));
          North(0,"倫敦",(19448,4696),(19448,4488),(19768,4456),(20056,4408),(20216,4280),(20136,4280));
          Send(s,new EnterFacility(11));Drain(s);
          if(s.World.WorldTick!=15143||s.World.Forces[s.World.PlayerForceId].TreasuryGold!=190895||!s.PlayedEvents.Contains(115)||(s.World.Items[174].Flags&4)==0)throw new Exception("London arrival but no E115: "+Info(s));
          Console.WriteLine($"PASS London E115 and #174 at {s.World.WorldTick}, cash {s.World.Forces[s.World.PlayerForceId].TreasuryGold}");
          if(atlantic){
            North(1,"布利斯特",(20216,4280),(20056,4408),(19352,4472),(19352,4296),(19624,4312));
            var w=s.World;
            var hulls=w.Fleets[w.PlayerFleetId].ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
            Console.WriteLine($"Bristol with #174 {(w.Items[174].Flags&4)!=0}, {hulls.Sum(h=>h.RoomTypes.Count(r=>r==9))} supply holds at {w.WorldTick}, cash {w.Forces[w.PlayerForceId].TreasuryGold}");
            RefitSupplies(s,escort:true,minimal:true);
            if (!CrossAfterBristol(s)) throw new InvalidOperationException("The same opening did not arrive in Havana with a public Azores refill.");
            {
              Rest(s);
              North(65,"委拉克路斯",(10536,7352),(10104,7368),(9304,7832));
              Send(s,new EnterFacility(11));Drain(s);
              if(w.WorldTick!=18608||w.Forces[w.PlayerForceId].TreasuryGold!=188550||hulls.Sum(h=>(int)h.SailorCount)!=215||!s.PlayedEvents.Contains(121)||(w.Items[174].Flags&4)==0||(w.Items[187].Flags&4)==0||(w.Items[192].Flags&4)!=0||(w.Items[197].Flags&4)!=0)throw new Exception("Missing material");
              Console.WriteLine($"PASS both #174 and #187 at {w.WorldTick}, gold {w.Forces[w.PlayerForceId].TreasuryGold}, water/food {hulls.Sum(h=>(int)h.Water)}/{hulls.Sum(h=>(int)h.Food)}, fatigue {w.Fleets[w.PlayerFleetId].Fatigue}");
              var t=s.World.WorldTick;
              var cash=s.World.Forces[s.World.PlayerForceId].TreasuryGold;
              var town=s.Screen.InfoPanel;
              if(town?.TownId!=65 || !town.TopForces.Any(row=>row.ForceId==19 && row.SharePercent==68 && row.ShowCapitalFlag && row.FleetCount==3))
                 throw new Exception("Expected publicly drawn Veracruz force #19 capital row at 68% with 3 fleets");
              Console.WriteLine($"Local visible town {town.TownName}");
              foreach(var row in town?.TopForces??Array.Empty<TownForceShareView>())
              {
                 string fleets = row.ShowCapitalFlag ? row.FleetCountText : "unknown (capital fleet row not drawn)";
                 Console.WriteLine($"town row id={row.ForceId} name={row.ForceName}; share={row.SharePercent}; fleet={fleets}");
              }
              Send(s,new OpenRouteMap());Drain(s);
              Send(s,new SwitchRouteMapArea(6));Drain(s);
              Console.WriteLine($"Map sea={s.Screen.RouteMap?.Frame?.BaseMapFrame}");
              foreach(int id in new[]{18,19})
              {
                 var act=s.Submit(new SelectRouteMapForce(id));Drain(s);
                 var f=s.Screen.RouteMap?.Frame?.ForceInfo;
                 if(!act.Accepted||f?.ForceId!=id||f.IntelLevel!=0)
                     throw new Exception($"Expected public unacquainted map panel for force {id}: {act.Reason}");
                 Console.WriteLine($"Map force={id}, intel={f.IntelLevel}, name={f.ForceName}, capital={f.HomeTownName}, gold=UNKNOWN, leader=UNKNOWN");
                 Send(s,new CloseRouteMapForceInfo());Drain(s);
              }
              Send(s,new CloseRouteMap());Drain(s);
              Send(s,new EnterFacility(4));Drain(s);
              var menu=s.Pending.MenuOptions;
              Console.WriteLine($"Tavern public screen={s.Pending.Screen}; menu={string.Join('|',menu?.Select(x=>x.Text)??Array.Empty<string>())}.");
              if(s.Pending.Screen==ScreenId.TavernMenu){Send(s,new SelectTavernMenu(4));Drain(s);}
              if(s.World.WorldTick!=t||s.World.Forces[s.World.PlayerForceId].TreasuryGold!=cash)throw new Exception("Intel-only probe should not cost days or cash");

            }
          }
          return;
        }
        if(cashProbe){
          var w=s.World;
          var force=w.Forces[w.PlayerForceId];
          var town=w.Towns[13];
          int Share()=>town.ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent);
          if(Share()!=0) throw new Exception("Expected zero share");
          Send(s,new EnterFacility(1)); Drain(s);
          Send(s,new SelectTradeMenu(0)); Drain(s);
          if(s.Pending.Screen!=ScreenId.TradeMenu)throw new Exception("Expected no access");
          Console.WriteLine($"Zero-share Seville rejects trade {Info(s)}, cash {force.TreasuryGold}");
          Send(s,new SelectTradeMenu(1)); Drain(s);
          if(s.Pending.Kind!=PendingKind.Amount)throw new Exception("No investment prompt "+Info(s));
          int step=s.Pending.Step;
          uint tick=w.WorldTick, cash=force.TreasuryGold;
          Send(s,new CommercialInvest(step)); Drain(s);
          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){s.AnswerYesNo(false);Drain(s);}
          Console.WriteLine($"Trade investment step={step}, actual paid={cash-force.TreasuryGold}, share={Share()}, ticks={w.WorldTick-tick}; {Info(s)}");
          Send(s,new SelectTradeMenu(0));Drain(s);
          if(s.Pending.Screen!=ScreenId.TradeMenu)throw new Exception("Expected cached trade rejection");
          Send(s,new SelectTradeMenu(3));Drain(s);
          Send(s,new EnterFacility(1));Drain(s);
          Send(s,new SelectTradeMenu(0));Drain(s);
          if(s.Pending.Screen!=ScreenId.TradeMenu||Share()!=0||step!=2980)throw new Exception("Expected still ineligible");
          Send(s,new SelectTradeMenu(3));Drain(s);
          Send(s,new EnterFacility(6));Drain(s);
          Send(s,new ChooseMenuItem(0));Drain(s);
          Console.WriteLine($"Palace contract pending {Info(s)}, shares {string.Join(';',town.ForceShares.Select(x=>$"{x.ForceId}:{x.SharePercent}"))}");
          if(step!=2980||cash-force.TreasuryGold!=2980||Share()!=0||w.WorldTick-tick!=48||
             s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.Kind==PendingKind.Amount||
             !town.ForceShares.Any(x=>x.ForceId==7&&x.SharePercent==100))
            throw new Exception("Unexpected Seville investment or contract result");
          Console.WriteLine("PASS Seville public trade access control.");
          return;
        }
        if(toMed) ReachTunis(s,toAlex,eastCase,eastDetour,earlyE225Alex);
    }
}
static void InspectVeracruzBoardingRoster(GameSession s,bool prepare)
{
    var w=s.World;
    var f=w.Fleets[w.PlayerFleetId];
    var own=w.Forces[w.PlayerForceId];
    uint tick=w.WorldTick,cash=own.TreasuryGold;
    int plays=s.PlayedEvents.Count;
    if(tick!=22625||cash!=246209||s.Screen.TownInfo?.TownId!=65||!s.PlayedEvents.Contains(121)||
       (w.Items[187].Flags&4)==0||(w.Items[180].Flags&4)!=0)
        throw new InvalidOperationException("Expected specific live Veracruz checkpoint");
    Send(s,new OpenDeck());Drain(s);
    if(s.Screen.Panel is not DeckPanel deck)throw new InvalidOperationException("Expected public deck panel");
    var placed=deck.Slots.Where(x=>x.Slot>=4&&x.Slot<=30&&x.PersonName!=null).OrderBy(x=>x.Slot).ToArray();
    // Core boarding_crew_rules.json default excludes these named regular officers from this roster.
    var excluded=new[]{27,32,34,38}.ToHashSet();
    var counted=placed.Where(x=>!excluded.Contains(x.PersonId)).Take(20).ToArray();
    if(!counted.Select(x=>x.PersonId).SequenceEqual(new[]{35,5}))
         throw new InvalidOperationException("Exact original public 2/4 roster changed");
    var beforeCrew=f.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i].SailorCount).ToArray();
    Console.WriteLine("Public occupied flagship slots: "+string.Join(" | ",placed.Select(x=>$"{x.Slot}:{x.RoomName}:{x.PersonName}#{x.PersonId}")));
    Console.WriteLine($"Standard boarding minigame roster read from deck: {counted.Length}/4, "+string.Join(" | ",counted.Select(x=>x.PersonName))+$"; unassigned available indicator {deck.HasUnassigned}.");
    int afterCount=counted.Length;
    if(prepare)
    {
        Send(s,new DeckOp(DeckOpKind.Unassigned));Drain(s);
        if(s.Screen.Panel is not PersonSelectPanel unassigned)throw new InvalidOperationException("No public unassigned chooser");
        var free=unassigned.People.Where(x=>!x.Assigned&&!excluded.Contains(x.PersonId)).ToArray();
        Console.WriteLine("Public unassigned officers: "+string.Join(" | ",unassigned.People.Select(x=>$"#{x.PersonId}:{x.Name}, state {x.State}")));
        Send(s,new PanelOp(PanelOpKind.Cancel));Drain(s);
        if(!free.Any(x=>x.PersonId==37))throw new InvalidOperationException("Confirmed #37 is not publicly available in this fixed run.");
        if(!free.Select(x=>x.PersonId).Order().SequenceEqual(new[]{33,37}))
            throw new InvalidOperationException("Known unassigned explicitly eligible roster did not reproduce.");
        foreach(var (person,slot,type) in new[]{(37,12,12),(33,28,16)})
        {
            var current=s.Screen.Panel as DeckPanel??throw new InvalidOperationException("No public deck");
            var cabin=current.Slots.SingleOrDefault(x=>x.Slot==slot&&x.RoomType==type&&x.PersonName==null);
            if(cabin is null)
            {Console.WriteLine($"FIRST STOP selected ordinary cabin {slot} unavailable; no other seats attempted.");break;}
            Send(s,new DeckOp(DeckOpKind.Slot,slot));Drain(s);
            if(s.Screen.Panel is not PersonSelectPanel menu||!menu.People.Any(x=>x.PersonId==person&&!x.Assigned))
            {
                Console.WriteLine($"FIRST STOP #{person} not in public ordinary-cabin chooser.");
                Send(s,new PanelOp(PanelOpKind.Cancel));Drain(s);
                break;
            }
            Send(s,new PanelOp(PanelOpKind.Pick,person));Drain(s);
            var confirmed=s.Screen.Panel as DeckPanel??throw new InvalidOperationException("No public deck after placement");
            var actual=confirmed.Slots.Single(x=>x.Slot==slot);
            if(actual.PersonId!=person)throw new InvalidOperationException("Public seat did not commit selected officer.");
            Console.WriteLine($"Confirmed #{person} {actual.PersonName} placed in slot {slot} {actual.RoomName}, public state {actual.PersonState}.");
        }
        var final=s.Screen.Panel as DeckPanel??throw new InvalidOperationException("No final public deck");
        var after=final.Slots.Where(x=>x.Slot>=4&&x.Slot<=30&&x.PersonName!=null&&!excluded.Contains(x.PersonId)).Take(20).ToArray();
        afterCount=after.Length;
        if(!after.Any(x=>x.Slot==7&&x.PersonId==35)||!after.Any(x=>x.Slot==14&&x.PersonId==5))
            throw new InvalidOperationException("Pre-existing navigation officers disturbed");
        Console.WriteLine($"Resulting public boarding roster {afterCount}/4: "+string.Join(" | ",after.Select(x=>$"{x.Slot}:#{x.PersonId}:{x.PersonName}")));
    }
    Send(s,new DeckOp(DeckOpKind.Leave));Drain(s);
    if(!f.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i].SailorCount).SequenceEqual(beforeCrew)||
       w.WorldTick!=tick||own.TreasuryGold!=cash||s.PlayedEvents.Count!=plays||s.Screen.TownInfo?.TownId!=65||
       (w.Items[187].Flags&4)==0||(w.Items[180].Flags&4)!=0||(f.NavigationFlags&8)!=0)
        throw new InvalidOperationException("Viewing roster changed same live state");
    if(afterCount!=(prepare?4:2))throw new InvalidOperationException("Exact published 2/4 or 4/4 roster failed.");
    Console.WriteLine($"PASS public readiness check, roster {afterCount}/4, no combat, plot, spend, sailors or clock change. Screen readiness only; no victory or dissolution test.");
}
static void InspectActualVeracruz(GameSession s)
{
    var w=s.World; var own=w.Forces[w.PlayerForceId];
    const uint tick=22625;
    uint cash=own.TreasuryGold;
    int count=s.PlayedEvents.Count;
    if(w.WorldTick!=tick||cash!=246209||w.Fleets[w.PlayerFleetId].CurrentTownId!=65||
       s.Pending.Screen!=ScreenId.TownSceneView||!s.PlayedEvents.Contains(121)||
       (w.Items[187].Flags&4)==0||(w.Items[180].Flags&4)!=0)
        throw new InvalidOperationException("Expected true #187 checkpoint, no #180: "+Info(s));
    var local=s.Screen.InfoPanel;
    void PrintTown(TownInfoView view)
    {
        if(!view.IsDiscovered)throw new InvalidOperationException("Only print a traveled, discovered town");
        (int force,int share,int fleets,int eco,int mil) expected=view.TownId switch
        {
            61=>(18,61,1,1380,1000),
            65=>(19,73,3,2567,2500),
            _=>throw new InvalidOperationException("Unexpected port")
        };
        if(view.EconomyDev!=expected.eco||view.MilitaryDev!=expected.mil||
           !view.TopForces.Any(row=>row.ForceId==expected.force&&row.SharePercent==expected.share&&row.ShowCapitalFlag&&row.FleetCount==expected.fleets))
            throw new InvalidOperationException("Rendered town figures or capital fleet row changed");
        Console.WriteLine($"Public town {view.TownId}/{view.TownName}: trade/military {view.EconomyDev}/{view.MilitaryDev}; "+
            string.Join(';',view.TopForces.Select(row=>$"{row.ForceId}({row.ForceName}) {row.SharePercent}%"+
                 (row.ShowCapitalFlag?$", capital flag and {row.FleetCount} active fleets":"; no fleet count drawn"))));
    }
    if(local?.TownId!=65)throw new InvalidOperationException("Expected public Veracruz town panel");
    PrintTown(local);
    Send(s,new OpenRouteMap());Drain(s);
    if(s.Screen.RouteMap?.AreaId!=6){Send(s,new SwitchRouteMapArea(6));Drain(s);}
    foreach(int id in new[]{18,19})
    {
        while(s.Screen.RouteMap?.Frame is { } fr&&!fr.ForceBarIds.Contains(id)&&fr.CanScrollForceRight)
        {Send(s,new ScrollRouteMapForces(1));Drain(s);}
        if(s.Screen.RouteMap?.Frame?.ForceBarIds.Contains(id)!=true)
        throw new InvalidOperationException($"Public force {id} button not visible.");
        Send(s,new SelectRouteMapForce(id));Drain(s);
        var info=s.Screen.RouteMap?.Frame?.ForceInfo;
        if(info?.ForceId!=id||info.IntelLevel!=0||info.ForceName!="？"||info.HomeTownName!=(id==18?"哈瓦那":"委拉克路斯"))
            throw new InvalidOperationException("Public force mask or capital name changed.");
        // Rendered for all intel levels: mask name according to panel and read public 'base' text.
        // Follow RouteMapLayer.DrawForceInfo's level checks; never read its unrendered fields.
        Console.WriteLine($"Public force {id}: panel name {info.ForceName}, capital/base {info.HomeTownName??"not shown"}, intel {info.IntelLevel}.");
        if(info.IntelLevel>=1)
           Console.WriteLine($"  Rendered region/total influence {info.AreaInfluence}/{info.TotalInfluence}; relation {info.RelationText}; friendship {info.FriendlyValue?.ToString()??"—"}.");
        else Console.WriteLine("  Influence, relation, friendship, treasury and leader not shown; public panel does not list fleet count.");
        if(info.IntelLevel>=2)Console.WriteLine($"  Rendered leader={info.LeaderName}; treasury {info.Gold}.");
        Send(s,new CloseRouteMapForceInfo());Drain(s);
    }
    // These two towns were already docked on the experimental route; do not click unrevealed ports.
    foreach(int id in new[]{61,65})
    {
        if(s.Screen.RouteMap?.Frame?.PortSpots.Any(q=>q.TownId==id)!=true)
        throw new InvalidOperationException($"Previously docked town {id} has no public map marker.");
        Send(s,new OpenRouteMapTownInfo(id));Drain(s);
        if(s.Screen.RouteMap?.Frame?.OverlapMenu!=null) {Send(s,new PickRouteMapOverlap(0));Drain(s);}
        var port=s.Screen.RouteMap?.Frame?.TownPanel?.Info;
        if(port?.TownId!=id)throw new InvalidOperationException("Expected known town map marker and panel.");
        PrintTown(port);
        Send(s,new CloseRouteMapTownInfo());Drain(s);
    }
    Send(s,new CloseRouteMap());Drain(s);
    Send(s,new EnterFacility(4));Drain(s);
    if(s.Pending.Screen!=ScreenId.TavernMenu)throw new InvalidOperationException("Unexpected Veracruz tavern state: "+Info(s));
    Console.WriteLine($"Public tavern choices (not selected): {string.Join('|',s.Pending.MenuOptions!.Select(x=>x.Text))}.");
    Send(s,new SelectTavernMenu(4));Drain(s);
    if(w.WorldTick!=tick||own.TreasuryGold!=cash||s.PlayedEvents.Count!=count||
       s.Pending.Screen!=ScreenId.TownSceneView||(w.Items[180].Flags&4)!=0||(w.Items[187].Flags&4)==0)
        throw new InvalidOperationException("Intel-only actions changed tick/cash/events or materials");
    Console.WriteLine("PASS only public panels from genuine west anchor, no spend/time/events, #187 held, #180 absent.");
}
static void ObserveCaribbeanFleetMarkers(GameSession s)
{
    var w=s.World;
    uint cash=w.Forces[w.PlayerForceId].TreasuryGold, tick=w.WorldTick;
    int events=s.PlayedEvents.Count;
    if(tick!=22625 || cash!=246209 || s.Screen.TownInfo?.TownId!=65 || !s.PlayedEvents.Contains(121) ||
       (w.Items[187].Flags&4)==0 || (w.Items[180].Flags&4)!=0)
        throw new InvalidOperationException("Not the fixed real Veracruz checkpoint.");
    Send(s,new OpenRouteMap());Drain(s);
    if(s.Screen.RouteMap?.AreaId!=6){Send(s,new SwitchRouteMapArea(6));Drain(s);}
    var markers=(s.Screen.RouteMap?.Frame??throw new InvalidOperationException("No visible map")).LocalFleets.ToArray();
    Console.WriteLine($"Public New World non-player map marker count={markers.Length}.");
    if(markers.Length!=0)throw new InvalidOperationException("Public non-player fleet marker set changed from the observed baseline.");
    foreach(var marker in markers)
    {
        Console.WriteLine($"Rendered fleet tooltip: {marker.Tooltip}.");
        Send(s,new OpenRouteMapFleetInfo(marker.FleetId));Drain(s);
        var frame=s.Screen.RouteMap?.Frame??throw new InvalidOperationException("Missing public fleet panel");
        if(frame.OverlapMenu is {} ov)
        {
            int i=ov.FleetIds?.ToList().IndexOf(marker.FleetId)??-1;
            if(i<0)throw new InvalidOperationException("Marker absent from public overlap options");
            Send(s,new PickRouteMapOverlap(i));Drain(s);
            frame=s.Screen.RouteMap?.Frame??throw new InvalidOperationException("Missing post-overlap map");
        }
        var row=frame.FleetInfo;
        if(row?.FleetId!=marker.FleetId)throw new InvalidOperationException("Public marker panel didn't open");
        Console.WriteLine($"Rendered fleet detail: {row.FleetName}; admiral {row.AdmiralName}; place {row.Place}.");
        Send(s,new CloseRouteMapFleetInfo());Drain(s);
    }
    Send(s,new CloseRouteMap());Drain(s);
    if(w.WorldTick!=tick || w.Forces[w.PlayerForceId].TreasuryGold!=cash || s.PlayedEvents.Count!=events ||
       s.Screen.TownInfo?.TownId!=65 || (w.Items[187].Flags&4)==0 || (w.Items[180].Flags&4)!=0)
        throw new InvalidOperationException("Public map observation changed the fixed checkpoint.");
    Console.WriteLine("PASS public map markers observed without movement, battle, spending or plot changes.");
}
static void ReachVeracruzFromLondon(GameSession s,bool restBristol)
{
    var w=s.World; var fleet=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId];
    var hulls=fleet.ShipInstanceIds.Where(j=>j!=208).Select(j=>w.Ships[j]).ToArray();
    if(w.WorldTick!=17885||fleet.CurrentTownId!=0||!s.PlayedEvents.Contains(254)||!s.PlayedEvents.Contains(115)||
       !new[]{174,175,176}.All(i=>(w.Items[i].Flags&4)!=0)||w.Persons[37].ForceId!=w.PlayerForceId)
        throw new InvalidOperationException("The real west E254-to-London checkpoint was not reached: "+Info(s));
    try
    {
        ManualLeg(s,1,"布利斯特",new[]{(20216,4280),(20056,4408),(19352,4472),(19352,4296),(19624,4312)},0,0,0,0,harborManeuver:true);
        Console.WriteLine($"AFTER E254 London route uses actual Bristol {w.WorldTick}; cash {force.TreasuryGold}, stores {hulls.Sum(h=>h.Water)}/{hulls.Sum(h=>h.Food)}, fatigue {fleet.Fatigue}.");
        RefitSupplies(s,escort:true,minimal:true);
        if(restBristol)
        {
            uint t0=w.WorldTick, gold0=force.TreasuryGold;
            Rest(s);
            if(t0!=18655||w.WorldTick!=19135||fleet.Fatigue!=0||hulls.Sum(h=>h.RoomTypes.Count(i=>i==9))!=16)
                throw new InvalidOperationException("Public Bristol rest or legal 16-room configuration changed.");
            Console.WriteLine($"Public Bristol rest {t0}->{w.WorldTick}; cash {gold0}->{force.TreasuryGold}; fatigue {fleet.Fatigue}.");
        }
        if(!CrossAfterBristol(s,compareFixedTick:false))
        {
            if(!restBristol)
            {
                if(w.WorldTick!=20592||s.Pending.Screen!=ScreenId.OceanSceneView||
                   s.Screen.Ocean?.FleetX!=11404||s.Screen.Ocean?.FleetY!=7160||
                   fleet.CurrentTownId!=1||fleet.Fatigue!=100||hulls.Sum(h=>h.Water)!=156||hulls.Sum(h=>h.Food)!=154||
                   hulls.Sum(h=>h.SailorCount)!=215||force.TreasuryGold!=224699||
                   s.PlayedEvents.Contains(121)||(w.Items[187].Flags&4)!=0)
                    throw new InvalidOperationException("Unrested route stopped somewhere other than the verified boundary.");
                Console.WriteLine("PASS known unrepaired fatigue stop: t20592, 156/154, crew 215, no Havana/Veracruz or #187.");
            }
            else Console.WriteLine($"STOP rested E254 London follow-up: no public Havana after Azores; {Info(s)}");
            return;
        }
        if(restBristol&&(w.WorldTick!=21255||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||
           hulls.Sum(h=>h.Water)!=94||hulls.Sum(h=>h.Food)!=72||hulls.Sum(h=>h.SailorCount)!=215||fleet.Fatigue!=78))
            throw new InvalidOperationException("Rested crossing did not reproduce genuine Havana arrival.");
        Rest(s);
        ManualLeg(s,65,"委拉克路斯",new[]{(10536,7352),(10104,7368),(9304,7832)},0,0,0,0,harborManeuver:true);
        bool before=s.PlayedEvents.Contains(121);
        Console.WriteLine($"ACTUAL Veracruz arrival {w.WorldTick}, gate publicly usable {s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(11)}, E121 at docking {before}.");
        if(!before&&s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(11)==true)
        { Send(s,new EnterFacility(11));Drain(s); }
        if(!s.PlayedEvents.Contains(121)||(w.Items[187].Flags&4)==0)
        {
            Console.WriteLine($"STOP true Veracruz visit: E121/material not obtained, visible {Info(s)}.");
            return;
        }
        if(fleet.CurrentTownId!=65||(fleet.NavigationFlags&8)!=0||w.Persons[37].ForceId!=w.PlayerForceId||
           (restBristol&&(before||w.WorldTick!=22625||force.TreasuryGold!=246209||fleet.Fatigue!=26||
             hulls.Sum(h=>h.Water)!=393||hulls.Sum(h=>h.Food)!=389||hulls.Sum(h=>h.SailorCount)!=215))||
           (w.Items[182].Flags&4)!=0||
           !new[]{174,175,176,187,189}.All(i=>(w.Items[i].Flags&4)!=0)||(w.Items[192].Flags&4)!=0||(w.Items[197].Flags&4)!=0||
           s.PlayedEvents.Contains(31)||s.PlayedEvents.Contains(12))
            throw new InvalidOperationException("Incorrect retained material, landing or unwanted sequence at E121");
        Console.WriteLine($"PASS common west E254 + #174 + #187: London t17885 -> Veracruz E121 t{w.WorldTick} (+{w.WorldTick-17885}); true cash {force.TreasuryGold}; stores {hulls.Sum(h=>h.Water)}/{hulls.Sum(h=>h.Food)}, crew {hulls.Sum(h=>h.SailorCount)}, fatigue {fleet.Fatigue}; no New World proof.");
    }
    catch(InvalidOperationException ex)
    {
        Console.WriteLine($"FIRST STOP west E254 London to Veracruz: {Info(s)}; cash {force.TreasuryGold}, per ship water {string.Join('/',hulls.Select(h=>h.Water))}, food {string.Join('/',hulls.Select(h=>h.Food))}, crew {hulls.Sum(h=>h.SailorCount)}, fatigue {fleet.Fatigue}; {ex.Message}");
        throw;
    }
}
static void InspectVeracruzContractQuote(GameSession s,bool buy,bool listGuild)
{
    var w=s.World; var pf=w.Forces[w.PlayerForceId]; var f=w.Fleets[w.PlayerFleetId];
    uint t=w.WorldTick,gold=pf.TreasuryGold; int n=s.PlayedEvents.Count;
    var before=w.Towns[65].ForceShares.Select(x=>(x.ForceId,x.SharePercent)).ToArray();
    if(t!=22625||gold!=246209||f.CurrentTownId!=65||s.Screen.TownInfo?.FacilityOpen[7]!=true||
       (w.Items[187].Flags&4)==0||(w.Items[180].Flags&4)!=0)
        throw new InvalidOperationException("Expected true Veracruz after E121.");
    Send(s,new EnterFacility(7));Drain(s);
    if(s.Pending.Screen!=ScreenId.PalaceMenu)throw new InvalidOperationException($"Unexpected public governor menu: {Info(s)}");
    Send(s,new ChooseMenuItem(0));Drain(s);
    var a=s.Screen.InvestmentPad;
    Console.WriteLine($"VERACRUZ contract public: {s.Pending.Screen}, minimum {a?.MinAmount}, step {a?.Step}; {string.Join(" | ",s.DialogLog.TakeLast(2).Select(x=>x.Text))}");
    if(buy)
    {
        if(a is not { MinAmount:1266,Step:1266 })throw new InvalidOperationException("No matching staged minimum; stop.");
        Send(s,new CommercialInvest(a.MinAmount));Drain(s);
        if(s.Pending.MsgId==99&&s.Pending.Kind==PendingKind.YesNo){if(!s.AnswerYesNo(false).Accepted)throw new Exception("Monthly prompt");Drain(s);}
        var after=w.Towns[65].ForceShares.Select(x=>(x.ForceId,x.SharePercent)).ToArray();
        Console.WriteLine($"VERACRUZ bought once: t{w.WorldTick}, cash {pf.TreasuryGold}; share state {string.Join('|',after)}, quest {s.PlayedEvents.Count}/{n}, {s.Pending.Screen}.");
        if(s.Pending.Screen==ScreenId.PalaceMenu){Send(s,new ChooseMenuItem(7));Drain(s);}
        if(s.Pending.Screen==ScreenId.TownSceneView)
        {
            Send(s,new OpenRouteMap());Drain(s);
            if(s.Screen.RouteMap?.AreaId!=6){Send(s,new SwitchRouteMapArea(6));Drain(s);}
            Send(s,new OpenRouteMapTownInfo(65));Drain(s);
            if(s.Screen.RouteMap?.Frame?.OverlapMenu!=null){Send(s,new PickRouteMapOverlap(0));Drain(s);}
            var panel=s.Screen.RouteMap?.Frame?.TownPanel?.Info;
            if(panel?.TownId!=65||!panel.TopForces.Any(x=>x.IsPlayerForce&&x.SharePercent==1)||
               !panel.TopForces.Any(x=>x.ForceId==19&&x.SharePercent==73))
                throw new InvalidOperationException("Public share panel must confirm both unchanged enemy and new own share.");
            Send(s,new CloseRouteMapTownInfo());Drain(s);Send(s,new CloseRouteMap());Drain(s);
            if(listGuild){InspectVeracruzGuildList(s);return;}
            Send(s,new EnterFacility(1));Drain(s);
            if(s.Pending.Screen==ScreenId.TradeMenu){Send(s,new SelectTradeMenu(0));Drain(s);}
            Console.WriteLine($"VERACRUZ fresh market ({s.Pending.Screen}): {s.Screen.Trading?.Offers.Count??0} public offers; t{w.WorldTick}, cash {pf.TreasuryGold}, own {after.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent)}; #180={(w.Items[180].Flags&4)!=0}.");
        }
        if(w.WorldTick!=22673||pf.TreasuryGold!=244943||f.CurrentTownId!=65||s.PlayedEvents.Count!=n||
           s.Pending.Screen!=ScreenId.TradingView||s.Screen.Trading?.Offers.Count!=5||(w.Items[187].Flags&4)==0||(w.Items[180].Flags&4)!=0)
            throw new InvalidOperationException("One-day legal contract and newly entered market must match observed state.");
        return;
    }
    if(a is { MinAmount:1266,Step:1266 }){Send(s,new CommercialInvest(0));Drain(s);}
    else throw new InvalidOperationException("Did not see predicted public minimum; no paid action taken.");
    if(s.Pending.Screen!=ScreenId.PalaceMenu||w.WorldTick!=t||pf.TreasuryGold!=gold||f.CurrentTownId!=65||
       s.PlayedEvents.Count!=n||!before.SequenceEqual(w.Towns[65].ForceShares.Select(x=>(x.ForceId,x.SharePercent))))
        throw new InvalidOperationException("A read-only quote should not affect the route or share.");
    Console.WriteLine($"PASS canceled Veracruz quote, t{t}, cash {gold}; no new shares, quest or transaction.");
}
static void InspectVeracruzGuildList(GameSession s)
{
    var w=s.World; var f=w.Fleets[w.PlayerFleetId]; var pf=w.Forces[w.PlayerForceId];
    uint t=w.WorldTick,gold=pf.TreasuryGold; int n=s.PlayedEvents.Count;
    Send(s,new OpenRouteMap());Drain(s);
    if(s.Screen.RouteMap?.AreaId!=6){Send(s,new SwitchRouteMapArea(6));Drain(s);}
    Send(s,new SelectRouteMapForce(w.PlayerForceId));Drain(s);
    var force=s.Screen.RouteMap?.Frame?.ForceInfo??throw new InvalidOperationException("Missing public own total influence.");
    if(!force.IsPlayer)throw new InvalidOperationException("Expected own public force panel.");
    int total=force.TotalInfluence;
    var seen=new List<(int Kind,long Reward)>();
    Send(s,new CloseRouteMapForceInfo());Drain(s);Send(s,new CloseRouteMap());Drain(s);
    Send(s,new EnterFacility(5));Drain(s);
    Console.WriteLine($"VERACRUZ public guild t{t} cash {gold}, current total influence {total}, menu {s.Pending.Screen}: {string.Join('|',s.Pending.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}")??[])}.");
    if(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==3&&x.Enabled)==true)
    {
        Send(s,new SelectGuildMenu(3));Drain(s);
        if(s.Pending.Screen==ScreenId.GuildRequestMenu)
        {
            var opts=s.Pending.MenuOptions!.Where(x=>x.Enabled&&x.Text!="取消").Select(x=>x.Index).ToArray();
            foreach(int row in opts)
            {
                Send(s,new ChooseMenuItem(row));Drain(s);
                if(s.Pending.Panel is not RequestInfoPanel p)throw new InvalidOperationException("Only public request info, never accept.");
                seen.Add((p.Info.Kind,p.Info.Reward));
                Console.WriteLine($"VERACRUZ public request text: {p.Info.Description}");
                Console.WriteLine($"VERACRUZ public request {p.Info.Kind}/{p.Info.KindName}, reward {p.Info.Reward} at {p.Info.IssuerTownName}; meets necessary share-reward bound {p.Info.Reward/10>total}.");
                Send(s,new ChooseMenuItem(1));Drain(s);
            }
            var cancel=s.Pending.MenuOptions!.Single(x=>x.Text=="取消");
            Send(s,new ChooseMenuItem(cancel.Index));Drain(s);
        }
    }
    if(s.Pending.Screen==ScreenId.GuildMenu){Send(s,new SelectGuildMenu(5));Drain(s);}
    if(t!=22673||gold!=244943||total!=814||!seen.SequenceEqual(new[]{(0,42000L),(1,7950L)})||w.WorldTick!=t||gold!=pf.TreasuryGold||f.CurrentTownId!=65||s.PlayedEvents.Count!=n||(w.Items[180].Flags&4)!=0)
       throw new InvalidOperationException("Different public side effects. No acceptance action sent.");
    Console.WriteLine($"VERACRUZ guild listings ended: t{t}, cash {gold}; no request accepted, no settlement.");
}
static void CheckKnownHavanaOutports(GameSession s)
{
    var w=s.World; var player=w.Forces[w.PlayerForceId]; var f=w.Fleets[w.PlayerFleetId];
    uint t=w.WorldTick,gold=player.TreasuryGold; int events=s.PlayedEvents.Count;
    Send(s,new OpenRouteMap());Drain(s);
    if(s.Screen.RouteMap?.AreaId!=6){Send(s,new SwitchRouteMapArea(6));Drain(s);}
    var initial=s.Screen.RouteMap?.Frame??throw new InvalidOperationException("Missing public region");
    if(!initial.ForceBarIds.Contains(18))throw new InvalidOperationException("Havana target has no public force button");
    Send(s,new SelectRouteMapForce(18));Drain(s);
    var frame=s.Screen.RouteMap?.Frame??throw new InvalidOperationException("Missing public force map");
    var ports=frame.Ports.Where(p=>p.TownId!=255&&!string.IsNullOrEmpty(p.Tooltip)&&!p.Tooltip.StartsWith("？？？"))
        .Select(p=>(p.TownId, Marker:p.Frame, Label:p.Tooltip.Split('\n',2)[0])).ToArray();
    Console.WriteLine($"Public known ports: {string.Join('|',ports.Select(p=>$"{p.TownId}/{p.Label}, marker={p.Marker}"))}.");
    var lit=ports.Where(p=>p.Marker is 1 or 3).ToArray();
    if(!ports.Select(p=>p.TownId).Order().SequenceEqual(new[]{61,65})||lit.Length!=1||lit[0].TownId!=61)
        throw new InvalidOperationException("Exact true Havana public known-port comparison did not reproduce.");
    Console.WriteLine($"Known public #18 held ports (lit only): {string.Join('|',lit.Select(p=>p.Label))}; known non-capital={lit.Count(p=>p.TownId!=61)}.");
    Send(s,new CloseRouteMapForceInfo());Drain(s);Send(s,new CloseRouteMap());Drain(s);
    if(t!=22924||w.WorldTick!=t||player.TreasuryGold!=gold||gold!=245387||f.CurrentTownId!=61||
       s.PlayedEvents.Count!=events||s.Pending.Screen!=ScreenId.TownSceneView)
       throw new InvalidOperationException("Observation changed true Havana state.");
}
static void ObserveHavanaStaff(GameSession s)
{
    var w=s.World; var f=w.Fleets[w.PlayerFleetId]; var gold=w.Forces[w.PlayerForceId].TreasuryGold;
    uint before=w.WorldTick; int events=s.PlayedEvents.Count;
    var assignments=w.FlagshipCabinPersonIds.ToArray();
    Send(s,new OpenDeck());Drain(s);
    var deck=s.Screen.Panel as DeckPanel??throw new InvalidOperationException("No public deck panel.");
    var room=deck.Slots.SingleOrDefault(x=>x.RoomType==19);
    if(room is not {Slot:29,PersonId:236})throw new InvalidOperationException("Expected the actual empty staff room in slot 29.");
    Console.WriteLine($"Current public staff room slot {room.Slot}, {room.RoomName}, occupant none.");
    Send(s,new DeckOp(DeckOpKind.Slot,room.Slot));Drain(s);
    var rec=s.Screen.Panel as RecommendPanel??throw new InvalidOperationException("No staff recommendation panel.");
    if(rec.Threshold!=120||rec.Candidates.Count!=0)throw new InvalidOperationException("Expected public staff threshold 120 and no eligible recommendation.");
    Console.WriteLine($"Staff public threshold {rec.Threshold}; eligible count {rec.Candidates.Count}.");
    Send(s,new PanelOp(PanelOpKind.Cancel));Drain(s);
    Send(s,new DeckOp(DeckOpKind.Leave));Drain(s);
    Send(s,new OpenRouteMap());Drain(s);
    if(s.Screen.RouteMap?.AreaId!=6){Send(s,new SwitchRouteMapArea(6));Drain(s);}
    foreach(int id in new[]{61,65})
    {
        Send(s,new OpenRouteMapTownInfo(id));Drain(s);
        if(s.Screen.RouteMap?.Frame?.OverlapMenu!=null){Send(s,new PickRouteMapOverlap(0));Drain(s);}
        var view=s.Screen.RouteMap?.Frame?.TownPanel?.Info??throw new InvalidOperationException("Missing public town panel.");
        var expected=id==61?(eco:1380,mil:1000,owner:18,share:61,fleets:1):(eco:2567,mil:2500,owner:19,share:73,fleets:3);
        var actual=view.TopForces.Single();
        if(view.TownId!=id||view.EconomyDev!=expected.eco||view.MilitaryDev!=expected.mil||
           actual.ForceId!=expected.owner||actual.SharePercent!=expected.share||!actual.ShowCapitalFlag||actual.FleetCount!=expected.fleets)
            throw new InvalidOperationException("Unexpected published town share, capital, development, or fleet count.");
        Console.WriteLine($"Public {view.TownId}/{view.TownName} dev {view.EconomyDev}/{view.MilitaryDev}, shares {string.Join('|',view.TopForces.Select(x=>$"{x.ForceId}:{x.SharePercent}, capital:{x.ShowCapitalFlag}, fleets:{(x.ShowCapitalFlag?x.FleetCount.ToString():"hidden")}"))}.");
        Send(s,new CloseRouteMapTownInfo());Drain(s);
    }
    Send(s,new CloseRouteMap());Drain(s);
    if(before!=22924||w.WorldTick!=before||w.Forces[w.PlayerForceId].TreasuryGold!=gold||gold!=245387||
       f.CurrentTownId!=61||s.PlayedEvents.Count!=events||!assignments.SequenceEqual(w.FlagshipCabinPersonIds))
        throw new InvalidOperationException("Read-only public observation altered the route.");
    Console.WriteLine("PASS no duties moved, tavern drink, investment, travel, elapsed time or spending.");
}
static void ObserveHavanaFirstIntel(GameSession s,bool secondDrink)
{
    var w=s.World; var fleet=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId];
    uint tick=w.WorldTick, gold=force.TreasuryGold;
    int events=s.PlayedEvents.Count;
    var relations=w.Forces.SelectMany(x=>x.DiplomaticStates).ToArray();
    (int level,string name) PublicForce(int id, string home)
    {
        Send(s,new OpenRouteMap());Drain(s);
        if(s.Screen.RouteMap?.AreaId!=6){Send(s,new SwitchRouteMapArea(6));Drain(s);}
        while(s.Screen.RouteMap?.Frame is {} fr&&!fr.ForceBarIds.Contains(id)&&fr.CanScrollForceRight)
        {Send(s,new ScrollRouteMapForces(1));Drain(s);}
        if(s.Screen.RouteMap?.Frame?.ForceBarIds.Contains(id)!=true)throw new InvalidOperationException("No required public force entry.");
        Send(s,new SelectRouteMapForce(id));Drain(s);
        var info=s.Screen.RouteMap?.Frame?.ForceInfo??throw new InvalidOperationException("No public force panel.");
        if(info.ForceId!=id||info.HomeTownName!=home)throw new InvalidOperationException("Unexpected public force panel.");
        var result=(info.IntelLevel,info.ForceName);
        Send(s,new CloseRouteMapForceInfo());Drain(s);Send(s,new CloseRouteMap());Drain(s);
        return result;
    }
    var before=PublicForce(18,"哈瓦那");
    var otherBefore=PublicForce(19,"委拉克路斯");
    if(before!=(0,"？")||otherBefore!=(0,"？")||tick!=22924||gold!=245387)throw new InvalidOperationException("Wrong Havana baseline.");
    string[] DoDrink()
    {
        Send(s,new EnterFacility(4));Drain(s);
        if(s.Pending.Screen!=ScreenId.TavernMenu||s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled&&x.Text=="喝一杯")!=true)
            throw new InvalidOperationException("No public drink option.");
        int dialogStart=s.DialogLog.Count;
        Send(s,new SelectTavernMenu(0));
        while(s.Pending.Kind==PendingKind.EventDialog)
        {
            Send(s,new AdvanceDialog());
        }
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==64)
        {
            if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Unexpected second drink prompt.");
            Drain(s);
        }
        if(s.Pending.Screen!=ScreenId.TavernMenu)throw new InvalidOperationException("Unexpected post-drink menu.");
        Send(s,new SelectTavernMenu(4));Drain(s);
        return s.DialogLog.Skip(dialogStart).Select(x=>x.Text).ToArray();
    }
    var heard=DoDrink();
    var after=PublicForce(18,"哈瓦那");
    var otherAfter=PublicForce(19,"委拉克路斯");
    Console.WriteLine($"Havana one public drink: {string.Join(" | ",heard)}; #18 {before.name}/{before.level} -> {after.name}/{after.level}, gold {gold}->{force.TreasuryGold}, tick {tick}->{w.WorldTick}.");
    if(after!=before||otherAfter.level!=1||!otherAfter.name.Contains("埃斯康特軍")||
       !heard.Any(x=>x.Contains("委拉克路斯")&&x.Contains("埃斯康特軍")))
        throw new InvalidOperationException("Expected exactly the observed public #19 rumor and an unchanged #18 panel.");
    if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=61||tick!=w.WorldTick||force.TreasuryGold!=245382||
       s.PlayedEvents.Count!=events||!relations.SequenceEqual(w.Forces.SelectMany(x=>x.DiplomaticStates))||
       (w.Items[187].Flags&4)==0||(w.Items[180].Flags&4)!=0)
        throw new InvalidOperationException("Unexpected cost, time, plot, diplomacy, or items on Havana intel probe.");
    if(secondDrink)
    {
        var secondHeard=DoDrink();
        var second=PublicForce(18,"哈瓦那");
        var otherSecond=PublicForce(19,"委拉克路斯");
        Console.WriteLine($"Havana second public drink: {string.Join(" | ",secondHeard)}; #18 {after.name}/{after.level} -> {second.name}/{second.level}, #19 {otherSecond.level}, gold 245382->{force.TreasuryGold}, tick {tick}->{w.WorldTick}.");
        if(second.level!=1||otherSecond!=otherAfter||
           !secondHeard.Any(x=>x.Contains("哈瓦那")&&x.Contains(second.name))||
           s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=61||tick!=w.WorldTick||force.TreasuryGold!=245377||
           s.PlayedEvents.Count!=events||!relations.SequenceEqual(w.Forces.SelectMany(x=>x.DiplomaticStates))||
           (w.Items[187].Flags&4)==0||(w.Items[180].Flags&4)!=0)
            throw new InvalidOperationException("Second drink did not establish the expected independent public #18 intel at unchanged town and plot.");
        Console.WriteLine("PASS two public drinks cost 10 gold, no in-game time; force #18 and #19 at intel1; no letter, battle, or voyage.");
        return;
    }
    Console.WriteLine($"PASS Havana single drink: public #19 {otherBefore.name}/{otherBefore.level} -> {otherAfter.name}/{otherAfter.level}; #18 unchanged, not selected in Guild. No further drinks, letter, battle, or voyage.");
}
static void ReturnVeracruzToAzores(GameSession s,bool canary,bool havanaSighting=false,bool havanaDeclaration=false,bool havanaFirstIntel=false,bool havanaSecondIntel=false,bool havanaTarget=false,bool havanaArena=false,bool havanaBounded=false,bool havanaFit=false,bool havanaFitAttack=false,bool havanaStaff=false,bool havanaOutports=false)
{
    var w=s.World;
    var fleet=w.Fleets[w.PlayerFleetId];
    var own=w.Forces[w.PlayerForceId];
    var ships=fleet.ShipInstanceIds.Where(x=>x!=208).Select(x=>w.Ships[x]).ToArray();
    int Water()=>ships.Sum(x=>(int)x.Water);
    int Food()=>ships.Sum(x=>(int)x.Food);
    int Crew()=>ships.Sum(x=>(int)x.SailorCount);
    bool Kept()=>s.PlayedEvents.Contains(121)&&new[]{174,175,176,187,189}.All(i=>(w.Items[i].Flags&4)!=0)&&(w.Items[180].Flags&4)==0;
    string Evidence()=>$"t{w.WorldTick}, actual W/F {Water()}/{Food()}, crew {Crew()}, fatigue {fleet.Fatigue}, gold {own.TreasuryGold}, observed {s.Pending.Screen}/{s.Pending.Text} at {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}";
    if(w.WorldTick!=22625||fleet.CurrentTownId!=65||own.TreasuryGold!=246209||!Kept()||
        ships.Sum(x=>x.RoomTypes.Count(y=>y==9))!=16||s.Pending.Screen!=ScreenId.TownSceneView)
        throw new InvalidOperationException("Not the genuine Veracruz fixed checkpoint: "+Evidence());

    var publicHover=new HashSet<string>();
    int encounterStart=s.EventScans.Count;
    if(havanaSighting&&!(w.FlagshipCabinPersonIds[7]==35&&w.FlagshipCabinPersonIds[12]==37&&w.FlagshipCabinPersonIds[14]==5&&w.FlagshipCabinPersonIds[28]==33))
        throw new InvalidOperationException("Exact four public appointments missing.");
    bool Sail((int X,int Y)[] via,string target, bool village,int targetTown=61,bool departVillage=false)
    {
        uint before=own.TreasuryGold;
        if(departVillage)
        {
            if(s.Pending.Screen!=ScreenId.VillageMenu||Water()!=800||Food()!=800)throw new InvalidOperationException("Public village departure is not full: "+Evidence());
            Send(s,new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Text=="出港").Index));Drain(s);
        }
        else
        {
            Stock(s);
            if(Water()!=800||Food()!=800)throw new InvalidOperationException("Public pier full resupply not obtained: "+Evidence());
            Send(s,new SelectPierMenu(0));Drain(s);
            Send(s,new SelectDepartMenu(0));Drain(s);
        }
        uint departure=w.WorldTick;
        Console.WriteLine($"RETURN depart to {target} full 800/800, treasury {before}->{own.TreasuryGold}; "+Evidence());
        int stage=0;
        int Signed(int n)=>((n+128)&255)-128;
        for(int step=0;step<4500;step++)
        {
            if(havanaSighting&&s.Pending.Screen is ScreenId.NavalBattleView or ScreenId.BoardingView or ScreenId.DuelView)
            {Console.WriteLine("FIRST STOP mandatory encounter before any battle input: "+Evidence());return false;}
            if(havanaSighting&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Screen.Ocean?.Scene is {} visible)
            {
                foreach(var h in visible.HoverShips.Where(x=>x.MobileIndex>=5&&x.Size>0))
                    if(publicHover.Add(h.Tooltip))Console.WriteLine($"Public offshore foreign ship hover t{w.WorldTick}: {h.Tooltip.Replace("\n"," / ")}.");
            }
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.Text?.Contains(target,StringComparison.Ordinal)==true)
            {
                Yes(s);
                if(village)
                {
                    if(s.Pending.Screen!=ScreenId.VillageMenu||s.Pending.MenuOptions?.Any(x=>x.Text=="補給")!=true)
                        throw new InvalidOperationException("Target did not provide public village supply: "+Evidence());
                    Console.WriteLine("RETURN arrived publicly at Azores before refill: "+Evidence());
                    uint g0=own.TreasuryGold,t0=w.WorldTick;
                    var refill=s.Pending.MenuOptions!.Single(x=>x.Text=="補給");
                    Send(s,new ChooseMenuItem(refill.Index));Drain(s);
                    if(!Kept()||Water()!=800||Food()!=800||t0!=24691||w.WorldTick!=t0||g0!=252784||own.TreasuryGold!=g0||fleet.Fatigue!=54||Crew()!=215||s.Pending.Screen!=ScreenId.VillageMenu)throw new InvalidOperationException("Exact refilled Azores anchor not reached: "+Evidence());
                    Console.WriteLine($"PASS genuine return to resupply anchor Azores; fill cost {g0-own.TreasuryGold}, elapsed {w.WorldTick-t0}: "+Evidence());
                    return true;
                }
                if(fleet.CurrentTownId!=targetTown||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Kept())
                    throw new InvalidOperationException("No genuine Havana stop: "+Evidence());
                Console.WriteLine($"RETURN real {target} stop: "+Evidence());
                return true;
            }
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 99 or >=70 and <=76)
            { if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Optional sea prompt could not be declined."); Drain(s);continue;}
            var v=s.Screen.Ocean;
            if(departVillage&&v!=null&&(step==0||v.Fatigue>=100))
                Console.WriteLine($"Public return sailing t{w.WorldTick}, anchored {v.Anchored}, heading {v.Heading}, wind {v.WindAngle}/{v.WindSpeed}, speedBar {v.SpeedBar}.");
            if(s.Pending.Screen!=ScreenId.OceanSceneView||v==null||v.Water<=0||v.Food<=0||v.Fatigue>=100)
            {
                Console.WriteLine($"FIRST STOP on return to {target} phase {stage} departed t{departure}: "+Evidence());
                return false;
            }
            var p=via[stage];
            if(stage<via.Length-1&&Math.Abs(v.FleetX-p.X)<=8&&Math.Abs(v.FleetY-p.Y)<=8)p=via[++stage];
            int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
            bool slow=Math.Abs(Signed(heading-v.Heading))>=12;
            if(v.HalfSail!=slow)Send(s,new ToggleHalfSail(slow));
            int sail=Signed(v.SailAngle),trim=slow?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
            if(sail!=trim)Send(s,new TurnSail(sail>trim?-4:4));
            Send(s,new SailStep(1,Heading:heading));Drain(s);
        }
        Console.WriteLine($"FIRST STOP route bound after one attempt to {target} phase {stage} departed t{departure}: "+Evidence());
        return false;
    }
    if(!Sail(new[]{(10104,7368),(10536,7352),(10856,7416)},"哈瓦那",false))
    {
        if(havanaSighting)throw new InvalidOperationException($"Expected known single-leg public Havana stop, not an earlier encounter or failure. Last {Evidence()}.");
        return;
    }
    if(havanaSighting)
    {
        uint arrival=w.WorldTick, cash=own.TreasuryGold; int events=s.PlayedEvents.Count;
        if(arrival!=22924||cash!=245387||Water()!=670||Food()!=667||Crew()!=215||fleet.Fatigue!=18||
           fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||publicHover.Count!=0||
           s.EventScans.Skip(encounterStart).Any(x=>x.Kind is 1 or 2))
            throw new InvalidOperationException("Single leg exact dock with no public foreign sighting or battle did not reproduce: "+Evidence());
        Send(s,new OpenRouteMap());Drain(s);
        if(s.Screen.RouteMap?.AreaId!=6){Send(s,new SwitchRouteMapArea(6));Drain(s);}
        var m=s.Screen.RouteMap?.Frame??throw new InvalidOperationException("No visible New World public map.");
        var markers=m.LocalFleets.ToArray();
        foreach(var mark in markers)
        {
            Console.WriteLine($"Havana visible fleet tooltip: {mark.Tooltip}.");
            Send(s,new OpenRouteMapFleetInfo(mark.FleetId));Drain(s);
            var frame=s.Screen.RouteMap?.Frame??throw new InvalidOperationException("No fleet details");
            if(frame.OverlapMenu is {} overlap)
            {
                int n=overlap.FleetIds?.ToList().IndexOf(mark.FleetId)??-1;
                if(n<0)throw new InvalidOperationException("Public marker missing in overlap picker");
                Send(s,new PickRouteMapOverlap(n));Drain(s);
                frame=s.Screen.RouteMap?.Frame??throw new InvalidOperationException("Missing post-overlap map");
            }
            if(frame.FleetInfo is not {} row||row.FleetId!=mark.FleetId)throw new InvalidOperationException("Expected public fleet panel.");
            Console.WriteLine($"Havana shown fleet {row.FleetName}; public admiral {row.AdmiralName}; place {row.Place}.");
            Send(s,new CloseRouteMapFleetInfo());Drain(s);
        }
        if(havanaDeclaration)
        {
            const int target=18;
            while(s.Screen.RouteMap?.Frame is {} fr&&!fr.ForceBarIds.Contains(target)&&fr.CanScrollForceRight)
            {Send(s,new ScrollRouteMapForces(1));Drain(s);}
            if(s.Screen.RouteMap?.Frame?.ForceBarIds.Contains(target)!=true)throw new InvalidOperationException("No #18 public force entry.");
            Send(s,new SelectRouteMapForce(target));Drain(s);
            var intel=s.Screen.RouteMap?.Frame?.ForceInfo;
            if(intel?.ForceId!=18||intel.IntelLevel!=0||intel.ForceName!="？"||intel.HomeTownName!="哈瓦那")
                throw new InvalidOperationException("Public #18 intelligence gate changed.");
            Console.WriteLine($"Havana public #18 panel: {intel.ForceName}, base {intel.HomeTownName}, intel {intel.IntelLevel}; public fleet markers {markers.Length}.");
            Send(s,new CloseRouteMapForceInfo());Drain(s);
        }
        Send(s,new CloseRouteMap());Drain(s);
        if(havanaDeclaration)
        {
            Send(s,new EnterFacility(5));Drain(s);
            if(s.Pending.Screen!=ScreenId.GuildMenu)throw new InvalidOperationException("Havana Guild did not open: "+Evidence());
            var choices=s.Pending.MenuOptions??throw new InvalidOperationException("Havana Guild does not show public choices.");
            Console.WriteLine($"Havana Guild public menu: {string.Join('|',choices.Select(x=>x.Text))}.");
            if(!choices.Where(x=>x.Enabled).Select(x=>x.Index).SequenceEqual(new[]{0,1,3,5}))
                throw new InvalidOperationException("Havana Guild no longer matches the observed read-only offer set; this mode never sends a letter.");
            Send(s,new SelectGuildMenu(5));Drain(s);
            if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("Expected public exit to Havana town.");
            Console.WriteLine($"PASS Havana #18 not a legal public declaration target; no declaration issued or battle entered.");
        }
        if(markers.Length!=0||w.WorldTick!=arrival||own.TreasuryGold!=cash||s.PlayedEvents.Count!=events||fleet.CurrentTownId!=61||!Kept())
            throw new InvalidOperationException("Public map altered true Havana stop.");
        Console.WriteLine($"PASS one Havana leg with four boarding officers, +{arrival-22625u} ticks, public resupply fee {246209u-cash}, sea unique foreign tooltips {publicHover.Count}, harbor public foreign markers {markers.Length}; #187 retained, #180 absent; no battle action.");
        if(havanaFirstIntel)ObserveHavanaFirstIntel(s,havanaSecondIntel);
        if(havanaTarget){
            if(w.WorldTick!=22924||own.TreasuryGold!=245377||ships.Sum(x=>x.Water)!=670||ships.Sum(x=>x.Food)!=667||fleet.Fatigue!=18||ships.Sum(x=>x.SailorCount)!=215||w.Towns[61].ForceShares.Any(x=>x.ForceId==w.PlayerForceId&&x.SharePercent>0)) throw new InvalidOperationException("Wrong Havana ownership/readiness anchor.");
            Console.WriteLine($"READINESS player Havana share {w.Towns[61].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent)}; deck by active ship {string.Join(" | ",ships.Select(x=>$"{x.SailorCount} crew, {x.Durability} durability, cannon {x.CannonId}, rooms {string.Join(",",x.RoomTypes)}"))}");
            if(havanaFit){
                int h=fleet.ShipInstanceIds[2]; var original=ships[2]; uint t0=w.WorldTick,g0=own.TreasuryGold;
                var originalRooms=original.RoomTypes.ToArray(); var originalCannon=original.CannonId; var hull=original.EquipmentFlags; var sail=original.SailConfig.ToArray();
                var originalFleet=fleet.ShipInstanceIds.ToArray(); var durability=ships.Select(q=>q.Durability).ToArray();
                Send(s,new EnterFacility(2));Drain(s);
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947){Console.WriteLine("DECLINE auto repair: "+s.Pending.Text);if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Auto repair refusal");Drain(s);}
                Send(s,new SelectShipyardMenu(3));Drain(s); Send(s,new SelectShipSlot(2));Drain(s);
                if(s.Screen.Remodel?.ShipId!=h||originalRooms[10]!=7)throw new InvalidOperationException("Unexpected remodel hull/room: "+Info(s));
                Send(s,new RemodelAction(10));Drain(s);
                var v=s.Screen.Remodel??throw new InvalidOperationException("No public remodel view");
                if(v.Cost!=18000||v.Days!=2||v.Rooms[10]!=8||v.CannonId!=originalCannon||v.Hull!=hull||!v.Sail.SequenceEqual(sail.Select(z=>(int)z))||Enumerable.Range(0,originalRooms.Length).Any(i=>i!=10&&originalRooms[i]!=v.Rooms[i]))
                    throw new InvalidOperationException("Draft does not protect fleet, supply, and navigation: "+Info(s));
                Console.WriteLine($"PUBLIC FIT quote ship {h}, slot10 7→8, cannon {v.CannonId}, gold {v.Cost}, days {v.Days}, t{t0}, cash{g0}");
                Send(s,new ConfirmRemodel());Drain(s);
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467){if(!s.AnswerYesNo(true).Accepted)throw new InvalidOperationException("Cannot approve refit");Drain(s);}
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Cannot decline room assignment");Drain(s);}
                if(!fleet.ShipInstanceIds.SequenceEqual(originalFleet)||ships[2].CannonId!=originalCannon||ships[2].EquipmentFlags!=hull||!ships[2].SailConfig.SequenceEqual(sail)||
                   Enumerable.Range(0,originalRooms.Length).Any(i=>ships[2].RoomTypes[i]!=(i==10?8:originalRooms[i]))||!durability.SequenceEqual(ships.Select(q=>q.Durability))||w.WorldTick!=23020||own.TreasuryGold!=227377||Water()!=670||Food()!=667||Crew()!=215||fleet.Fatigue!=13||!Kept())
                    throw new InvalidOperationException("Settled public fit differs: "+Info(s));
                Console.WriteLine($"PUBLIC FIT settled {t0}->{w.WorldTick}, {g0}->{own.TreasuryGold}, supplies {Water()}/{Food()}, crew {Crew()} fatigue {fleet.Fatigue}; slot10 changed from boarding room to gun room.");
                if(!havanaFitAttack)return;
                Send(s,new SelectShipSlot(-1));Drain(s);Send(s,new SelectShipyardMenu(5));Drain(s);
                if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException("Expected legal exit to town "+Evidence());
            }
            var rel=w.Forces.SelectMany(x=>x.DiplomaticStates).ToArray();
            Send(s,new EnterFacility(3));Drain(s); for(int guard=0;guard<8 && s.Pending.Kind==PendingKind.YesNo;guard++){if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Decline provisioning rejected");Drain(s);} Send(s,new SelectPierMenu(0));Drain(s); Send(s,new SelectDepartMenu(0));Drain(s);
            if(s.Pending.Screen!=ScreenId.OceanSceneView) throw new InvalidOperationException("Normal Havana departure did not reach ocean: "+Evidence());
            Send(s,new OpenBattleTargetSelect());Drain(s); var targets=s.Screen.BattleTargets??throw new InvalidOperationException("No public target pane");
            Console.WriteLine("PUBLIC TARGET LIST "+string.Join(" | ",targets.Select(x=>$"{x.TargetKind}/{x.TargetId}/{x.Label}")));
            if(targets.Count!=1||targets[0].TargetKind!="town"||targets[0].TargetId!=61) throw new InvalidOperationException("Expected just the town target.");
            Send(s,new SelectBattleTarget("town",61));Drain(s);
            if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.Text?.Contains("哈瓦那")!=true)
                throw new InvalidOperationException("No public Havana attack confirmation.");
            if(!s.AnswerYesNo(havanaArena).Accepted)throw new InvalidOperationException("Attack choice rejected.");
            Drain(s);
            if(havanaArena)
            {
                var battle=s.Screen.NavalBattle??throw new InvalidOperationException("No actual arena: "+Evidence());
                if(s.Pending.Screen!=ScreenId.NavalBattleView||
                   battle.Siege is not {TownName:"哈瓦那",SharePercent:0,MilitaryDev:1000}||
                   battle.Ships.Count!=3||battle.Ships.Any(x=>x.FleetId!=w.PlayerFleetId)||
                   !battle.Ships.Select(x=>(int)x.Durability).SequenceEqual(new[]{68,67,53})||
                   w.WorldTick!=(havanaFitAttack?23020u:22924u)||own.TreasuryGold!=(havanaFitAttack?227377u:245377u)||ships.Sum(x=>x.Water)!=670||ships.Sum(x=>x.Food)!=667||
                   ships.Sum(x=>x.SailorCount)!=215||fleet.Fatigue!=(havanaFitAttack?13:18)||!rel.SequenceEqual(w.Forces.SelectMany(x=>x.DiplomaticStates))||!Kept())
                    throw new InvalidOperationException("Unexpected public arena or trial changed route state: "+Evidence());
                Console.WriteLine("PASS Havana entry only: 1000 military, three own hulls, no opposing mobile ship shown on entry; zero further clock, preserves #187, no #180 or outcome. "+Evidence());
                if(havanaBounded)
                {
                    var baseline=battle.Ships.Where(x=>x.FleetId==w.PlayerFleetId).ToDictionary(x=>x.MobileSlot);
                    var flag=baseline[0]; var port=battle.Siege!;
                    if(flag.ScreenX is not double fx||flag.ScreenY is not double fy||port.ScreenX is not double px||port.ScreenY is not double py)
                        throw new InvalidOperationException("The public battle screen has no flagship or city center.");
                    int heading=(int)Math.Round(Math.Atan2(px-fx,fy-py)*128/Math.PI)&255;
                    Console.WriteLine($"BASELINE fixed visible heading {heading}, own orig {flag.Heading} projected flag {fx:F1}/{fy:F1} port {px:F1}/{py:F1}; cap96.");
                    bool stopped=false;
                    for(int frame=1;frame<=96;frame++)
                    {
                        Send(s,new SailStep(1,Heading:heading,BattleFrames:1));Drain(s);
                        var now=s.Screen.NavalBattle;
                        var curr=now?.Ships.Where(x=>x.FleetId==w.PlayerFleetId).ToArray()??Array.Empty<BattleShipView>();
                        int defense=now?.Siege?.MilitaryDev??-1;
                        bool changed=defense>=0&&defense<1000;
                        bool loss=curr.Length!=baseline.Count||curr.Any(x=>baseline[x.MobileSlot].Durability-x.Durability>=10||x.SailorCount<baseline[x.MobileSlot].SailorCount);
                        bool unexpected=s.Pending.Screen!=ScreenId.NavalBattleView||defense<0;
                        if(changed||loss||unexpected||frame==96)
                        {
                            Console.WriteLine($"BASELINE END frame {frame}; defense {defense}, first decrease {changed}, abort hull/crew {loss}, unexpected {unexpected}, all current own slots/durability/crew {string.Join(" | ",curr.Select(x=>$"{x.MobileSlot}/{x.Durability}/{x.SailorCount}"))}, current opposition ships {(now?.Ships.Count(x=>x.FleetId!=w.PlayerFleetId)??-1)}, #187 kept {Kept()}; {Evidence()}");
                            if(heading!=160||unexpected||!Kept()||
                               (havanaFitAttack?
                                   frame!=60||defense!=990||!changed||loss||
                                   !curr.Select(x=>((int)x.Durability,(int)x.SailorCount)).SequenceEqual(new[]{(68,71),(67,80),(53,64)})||
                                   w.WorldTick!=23040||own.TreasuryGold!=227377||Water()!=649||Food()!=645||fleet.Fatigue!=15:
                                   frame!=58||defense!=1000||changed||!loss||
                                   !curr.Select(x=>((int)x.Durability,(int)x.SailorCount)).SequenceEqual(new[]{(68,71),(67,80),(51,63)})||
                                   w.WorldTick!=22943||own.TreasuryGold!=245377))
                                throw new InvalidOperationException("A different bounded result needs review, not continuation.");
                            stopped=true;
                            break;
                        }
                    }
                    if(!stopped)throw new InvalidOperationException("No bounded stop.");
                }
                return;
            }
            if(s.Screen.BattleTargets!=null){Send(s,new CancelBattleTargetSelect());Drain(s);}
            if(s.Pending.Screen!=ScreenId.OceanSceneView||s.Screen.InNavalBattle==true||w.WorldTick!=22924||own.TreasuryGold!=245377||ships.Sum(x=>x.Water)!=670||ships.Sum(x=>x.Food)!=667||ships.Sum(x=>x.SailorCount)!=215||fleet.Fatigue!=18||!rel.SequenceEqual(w.Forces.SelectMany(x=>x.DiplomaticStates))||!Kept()) throw new InvalidOperationException("Target observation altered plot or diplomacy: "+Evidence());
            Console.WriteLine("PASS legally departed, observed selectable targets without combat: "+Evidence());
        }
        if(havanaStaff)ObserveHavanaStaff(s);
        if(havanaOutports)CheckKnownHavanaOutports(s);
        return;
    }
    Rest(s);
    if(fleet.Fatigue>10||!Kept())throw new InvalidOperationException("Havana not safe for normal ocean return: "+Evidence());
    if(!Sail(new[]{(11288,7160),(11560,7160),(16816,5680),(16880,5688)},"速亞群島",true))throw new InvalidOperationException("Verified Azores return did not reproduce.");
    if(!canary)return;
    if(!Sail(new[]{(18152,6824)},"拉斯帕馬斯",false,targetTown:31,departVillage:true))
    {
        if(w.WorldTick!=25728||s.Pending.Screen!=ScreenId.OceanSceneView||s.Screen.Ocean?.FleetX!=16870||s.Screen.Ocean?.FleetY!=5690||
           Water()!=328||Food()!=325||Crew()!=215||fleet.Fatigue!=100||own.TreasuryGold!=257339||!Kept())
            throw new InvalidOperationException("Canary direct trial stopped at a different boundary: "+Evidence());
        Console.WriteLine("PASS known Canary direct no-arrival boundary; not a completed return to Africa.");
        return;
    }
    uint dockTick=w.WorldTick,dockGold=own.TreasuryGold;
    Stock(s);
    if(s.Pending.Screen!=ScreenId.PierMenu||Water()!=800||Food()!=800||!Kept()||Crew()!=215||w.WorldTick!=dockTick)
        throw new InvalidOperationException("Canary public replenishment could not be verified: "+Evidence());
    Console.WriteLine($"PASS Canary public pier filled both stores, fee {dockGold-own.TreasuryGold}: "+Evidence());
}
static bool CrossAfterBristol(GameSession s,bool compareFixedTick=true) {
    int Signed(int n)=>((n+128)&255)-128;
    var w=s.World;
    var fleet=w.Fleets[w.PlayerFleetId];
    var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    Stock(s); Send(s,new SelectPierMenu(0)); Drain(s);
    Send(s,new SelectDepartMenu(0)); Drain(s);
    const int loaded=800;
    uint depart=w.WorldTick;
    var via=new (int X,int Y)[]{(19352,4296),(16880,5688),(16816,5680),(11560,7160),(11288,7160),(10856,7416)};
    const string end="哈瓦那";
    bool resupplied=false;
    int stage=0;
    bool arrived=false;
    for(int steps=0;steps<7200;steps++)
    {
        var v=s.Screen.Ocean??throw new InvalidOperationException($"No public sailing screen: {Info(s)}");
        if(!compareFixedTick&&steps%480==0)Console.WriteLine($"Atlantic observed t{w.WorldTick} (+{w.WorldTick-depart}), {v.FleetX}/{v.FleetY}, wind {v.WindAngle}/{v.WindSpeed}, water/food {v.Water}/{v.Food}, fatigue {v.Fatigue}.");
        if(v.Water==0||v.Food==0||v.Fatigue>=100)break;
        var p=via[stage];
        if(stage<via.Length-1&&Math.Abs(v.FleetX-p.X)<=8&&Math.Abs(v.FleetY-p.Y)<=8)p=via[++stage];
        int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
        int delta=Signed(heading-v.Heading);
        bool turnSlow=Math.Abs(delta)>=12;
        if(v.HalfSail!=turnSlow)Send(s,new ToggleHalfSail(turnSlow));
        int sail=Signed(v.SailAngle);
        int target=turnSlow?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
        if(sail!=target)Send(s,new TurnSail(sail>target?-4:4));
        Send(s,new SailStep(1,Heading:heading));Drain(s);
        if(s.Pending.Kind!=PendingKind.YesNo)continue;
        if(s.Pending.Text?.Contains(end,StringComparison.Ordinal)==true)
        {
            Yes(s); arrived=fleet.CurrentTownId==61&&s.Pending.Screen==ScreenId.TownSceneView;
            if(!arrived)throw new InvalidOperationException($"Did not dock publicly: {Info(s)}");
            break;
        }
        if(!resupplied&&s.Pending.Text?.Contains("速亞群島",StringComparison.Ordinal)==true)
        {
            Yes(s);
            if(s.Pending.Screen!=ScreenId.VillageMenu)throw new InvalidOperationException($"Expected legal village menu: {Info(s)}");
            if(!compareFixedTick)
            {
                var labels=s.Pending.MenuOptions!.Select(x=>x.Text).ToArray();
                if(!labels.SequenceEqual(new[]{"補給","出港"}))throw new InvalidOperationException("Azores public menu changed");
                Console.WriteLine($"Azores public services: {string.Join('|',labels)}");
            }
            var supply=s.Pending.MenuOptions!.Single(x=>x.Text=="補給");
            Send(s,new ChooseMenuItem(supply.Index));Drain(s);
            if(ships.Sum(h=>(int)h.Water)!=loaded || ships.Sum(h=>(int)h.Food)!=loaded)throw new InvalidOperationException("Village did not fill supplies");
            var leave=s.Pending.MenuOptions!.Single(x=>x.Text=="出港");
            Send(s,new ChooseMenuItem(leave.Index));Drain(s);
            Console.WriteLine($"Natural Azores discovery and stop at {w.WorldTick}; publicly refilled, current fatigue {fleet.Fatigue}.");
            resupplied=true;
            if(stage==1)stage++;
            continue;
        }
        if(s.Pending.MsgId!=99&&s.Pending.MsgId is not (>=70 and <=76))throw new InvalidOperationException($"Unexpected sea prompt: {Info(s)}");
        if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException($"Could not decline optional prompt: {Info(s)}");
        Drain(s);
    }
    Console.WriteLine($"Atlantic continued: docked {arrived}, Azores {resupplied}, phase {stage}, time {w.WorldTick}, water/food {ships.Sum(h=>(int)h.Water)}/{ships.Sum(h=>(int)h.Food)}, fatigue {fleet.Fatigue}, crew {ships.Sum(h=>(int)h.SailorCount)}, cash {w.Forces[w.PlayerForceId].TreasuryGold}; {Info(s)}");
    return arrived&&resupplied&&(!compareFixedTick||w.WorldTick==17479);
}
static void RecoverCanaryFleet(GameSession s)
{
    var w=s.World; var fleet=w.Fleets[w.PlayerFleetId]; var force=w.Forces[w.PlayerForceId];
    var ships = fleet.ShipInstanceIds.Where(j=>j!=208).Select(j=>w.Ships[j]).ToArray();
    uint t=w.WorldTick, before=force.TreasuryGold;
    Rest(s);
    Console.WriteLine($"Canary inn {t}->{w.WorldTick}, funds {before}->{force.TreasuryGold}, actual fatigue {fleet.Fatigue}, crew [{string.Join(',',ships.Select(x=>x.SailorCount))}].");
    if(fleet.Fatigue>=35)throw new InvalidOperationException("Remaining Canary fatigue above policy after the one allowed rest: "+Info(s));
    Send(s,new EnterFacility(4));Drain(s);
    if(s.Pending.Screen!=ScreenId.TavernMenu)throw new InvalidOperationException("Canary tavern unavailable: "+Info(s));
    Send(s,new SelectTavernMenu(1));Drain(s);
    string treat=s.Pending.Text??"";
    uint cash0=force.TreasuryGold;
    Yes(s);
    Console.WriteLine($"Canary public treat quote {treat}, paid {cash0-force.TreasuryGold}.");
    Send(s,new SelectTavernMenu(2));Drain(s);
    string recruit=s.Pending.Text??"";
    cash0=force.TreasuryGold;
    Yes(s);
    if(s.Pending.Kind==PendingKind.YesNo&&s.Screen.CrewAlloc==null)
    {
        if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Cannot decline further public recruitment: "+Info(s));
        Drain(s);
    }
    Console.WriteLine($"Canary public hire quote {recruit}, paid {cash0-force.TreasuryGold}; crew allocation target {s.Screen.CrewAlloc?.Target}.");
    int[] safe={71,80,64};
    foreach(var (count,slot) in safe.Select((x,j)=>(x,j))){Send(s,new AdjustCrewAlloc(slot,count));Drain(s);}
    Send(s,new ConfirmCrewAlloc());Drain(s);if(s.Pending.Kind==PendingKind.YesNo)Yes(s);
    if(!ships.Select(x=>(int)x.SailorCount).SequenceEqual(safe)||s.Pending.Screen!=ScreenId.TavernMenu)
        throw new InvalidOperationException("Could not restore valid publicly allocated minimum crew with one hire: "+Info(s));
    Send(s,new SelectTavernMenu(4));Drain(s);
    if(w.WorldTick!=27477||force.TreasuryGold!=137828||fleet.Fatigue!=0)
        throw new InvalidOperationException("Canary recovery cost or time changed: "+Info(s));
    Console.WriteLine($"PASS actual Canary recovery: {t}->{w.WorldTick}, funds {before}->{force.TreasuryGold}; returned to [{string.Join(',',safe)}], fatigue {fleet.Fatigue}.");
}
static void ReachTunis(GameSession s,bool toAlex,bool eastCase,bool eastDetour=false,bool earlyE225Alex=false)
{
    ManualLeg(s,12,"休達",new[]{(19248,6016),(19336,6016),(19384,6040)},eastCase?0u:13578u,656,657,17,harborManeuver:true);
    ManualLeg(s,27,"阿爾及爾",new[]{(20328,5896)},eastCase?0u:13824u,573,569,16,fullSail:true);
    if(!s.PlayedEvents.Contains(253))
    {
        Send(s,new EnterFacility(4)); Drain(s);
        if(s.Pending.Screen!=ScreenId.TownSceneView){ Send(s,new LeaveFacility()); Drain(s); }
    }
    ManualLeg(s,28,"突尼斯",new[]{(20456,5800),(21160,5784),(21144,5880)},eastCase?0u:14115u,570,572,12,harborManeuver:true);
    Console.WriteLine($"Tunis confirmed, Alexandria E253 prep={s.PlayedEvents.Contains(253)}.");
    if(!toAlex)return;
    ManualLeg(s,17,"西拉庫薩",new[]{(21320,5848),(21656,5976),(21736,5880),(21704,5880)},0,0,0,0,harborManeuver:true);
    ManualLeg(s,20,"克里特",new[]{(22360,6008),(22648,5976),(22808,6056)},0,0,0,0,harborManeuver:true);
    ManualLeg(s,25,"亞力山卓",new[]{(22872,6008),(23448,6472)},0,0,0,0,harborManeuver:true);
    Stock(s);
    Send(s,new SelectPierMenu(3)); Drain(s);
    if(!s.PlayedEvents.Contains(253))
    {
        Send(s,new EnterFacility(4)); Drain(s);
        if(s.Pending.Screen!=ScreenId.TownSceneView){ Send(s,new LeaveFacility()); Drain(s); }
    }
    Send(s,new EnterFacility(9)); Drain(s);
    foreach(var word in new[]{"三個全都明白","2","8","34"})
    {
        var picks=s.Pending.MenuOptions?.Where(x=>x.Enabled&&x.Text.Normalize(System.Text.NormalizationForm.FormKC).Contains(word,StringComparison.Ordinal)).ToArray();
        if(s.Pending.Screen!=ScreenId.EventChoiceMenu||picks?.Length!=1)
            throw new InvalidOperationException($"Missing Alexandria answer {word}: {Info(s)}");
        Send(s,new ChooseMenuItem(picks[0].Index)); Drain(s);
    }
    var w=s.World;
    var f=w.Fleets[w.PlayerFleetId];
    var ships=f.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    if(!s.PlayedEvents.Contains(254)||w.Persons[37].ForceId!=w.PlayerForceId||(w.Items[175].Flags&4)==0)
        throw new InvalidOperationException($"Expected Alexandria #37 and #175: {Info(s)}");
    if((!eastDetour&&!earlyE225Alex&&(w.WorldTick!=(eastCase?16378u:14871u)||w.Forces[w.PlayerForceId].TreasuryGold!=(eastCase?120197u:187839u)))||ships.Sum(h=>(int)h.SailorCount)!=215)
        throw new InvalidOperationException($"Alexandria comparison mismatch: {Info(s)}");
    if(eastCase&&((w.Items[167].Flags&4)==0||(w.Items[184].Flags&4)==0||!s.PlayedEvents.Contains(224)))
        throw new InvalidOperationException("East route lost a verified Indian prerequisite");
    if(earlyE225Alex){
        if(f.CurrentTownId!=25||(f.NavigationFlags&8)!=0||!s.PlayedEvents.Contains(108)||!s.PlayedEvents.Contains(225)||
           s.PlayedEvents.Contains(226)||s.PlayedEvents.Contains(228)||!new[]{167,175,176,184}.All(n=>(w.Items[n].Flags&4)!=0))
            throw new InvalidOperationException("Early E225 flag or material lost before the common Alexandria anchor: "+Info(s));
        Console.WriteLine($"PASS common Alexandria E254 with earlier E225: actual tick {w.WorldTick}, +{w.WorldTick-16378} vs ordinary India-first, +{w.WorldTick-10561} since Socotra; #37, four materials, E224/E225 retained.");
    }
    if(eastDetour){
        if(w.WorldTick!=29366||w.Forces[w.PlayerForceId].TreasuryGold!=148329||
           !s.PlayedEvents.Contains(108)||!new[]{167,175,176,184,186}.All(n=>(w.Items[n].Flags&4)!=0)||
           ships.Sum(h=>h.Water)!=900||ships.Sum(h=>h.Food)!=900||f.Fatigue!=1)
            throw new InvalidOperationException("Different actual common detour checkpoint: "+Info(s));
        Console.WriteLine($"PASS common detour Alexandria E254, actual tick {w.WorldTick}, delta vs comparison t16378 {(long)w.WorldTick-16378}, west travel from same detour Calicut departure t17343 {(long)w.WorldTick-17343}; #186 and both India items retained.");
    }
    Console.WriteLine($"Alexandria E254 at {w.WorldTick}, #37 and #175, E108 {s.PlayedEvents.Contains(108)}, treasury {w.Forces[w.PlayerForceId].TreasuryGold}, water/food {ships.Sum(h=>(int)h.Water)}/{ships.Sum(h=>(int)h.Food)}, fatigue {f.Fatigue}, no proof.");
}
static void TryGunner(GameSession s)
{
    Send(s,new OpenDeck());Drain(s);
    Send(s,new DeckOp(DeckOpKind.Slot,18));Drain(s);
    if(s.Screen.Panel is not RecommendPanel panel)
        throw new InvalidOperationException($"Expected vacant flagship gun room and recommendation pane: {Info(s)}");
    var candidates=panel.Candidates.ToArray();
    int pick=Array.FindIndex(candidates,p=>p.PersonId is not (5 or 35)&&!p.Assigned);
    Console.WriteLine($"Public flagship gun room #18, required {panel.Threshold}, unassigned candidates: {string.Join(',',candidates.Where(p=>!p.Assigned).Select(p=>$"{p.PersonId}/{p.Value}"))}");
    if(pick>=0){Send(s,new PanelOp(PanelOpKind.Pick,pick));Drain(s);}
    else {Send(s,new PanelOp(PanelOpKind.Cancel));Drain(s);}
    Send(s,new DeckOp(DeckOpKind.Leave));Drain(s);
    if(s.World.FlagshipCabinPersonIds[7]!=35||s.World.FlagshipCabinPersonIds[14]!=5)
        throw new InvalidOperationException("Captains or surveyor were disturbed");
}
static void PrepareAlexBattle(GameSession s,bool upgrade)
{
    var w=s.World;
    var fleet=w.Fleets[w.PlayerFleetId];
    var hull=w.Ships[fleet.ShipInstanceIds[0]];
    var rooms=hull.RoomTypes.ToArray();
    int crew=hull.SailorCount;
    var f=w.Forces[w.PlayerForceId];
    uint t=w.WorldTick,before=f.TreasuryGold;
    Send(s,new EnterFacility(2));Drain(s);
    string repair=s.Pending.Text??"";
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947) Yes(s);
    uint repaired=f.TreasuryGold, repairedAt=w.WorldTick;
    int condition=hull.Durability;
    if(upgrade)
    {
        Send(s,new SelectShipyardMenu(3));Drain(s);
        Send(s,new SelectShipSlot(0));Drain(s);
        Send(s,new OpenCannonSelect());Drain(s);
        Send(s,new SelectCannon(2));Drain(s);
        Send(s,new ConfirmRemodel());Drain(s);
        if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=1467)throw new InvalidOperationException($"Missing cannon cost confirmation: {Info(s)}");
        Yes(s);
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)
        {
            if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException($"Monthly report: {Info(s)}");
            Drain(s);
        }
        Send(s,new SelectShipSlot(-1));Drain(s);
    }
    Send(s,new SelectShipyardMenu(5));Drain(s);
    if(!rooms.SequenceEqual(hull.RoomTypes)||crew!=hull.SailorCount||hull.Durability!=condition)
        throw new InvalidOperationException("Repair/cannon test changed room layout or crew");
    Console.WriteLine($"Alexandria prepared, upgrade {upgrade}; repair {repair}, paid {before-repaired}, repair time {repairedAt-t}; remaining cash change {(long)f.TreasuryGold-repaired}, further time {w.WorldTick-repairedAt}, durability {condition}, crew {crew}.");
}
static void ProbeAlexDeparture(GameSession s,bool prepBattle)
{
    var w=s.World;
    Stock(s);
    Send(s,new SelectPierMenu(0)); Drain(s);
    Send(s,new SelectDepartMenu(0)); Drain(s);
    uint depart=w.WorldTick;
    if(s.PlayedEvents.Contains(31))
    {
        ReportE31(s,depart,prepBattle);
        return;
    }
    for(int i=0;i<320;i++)
    {
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            if(s.Pending.MsgId!=99&&s.Pending.MsgId is not (>=70 and <=76))throw new InvalidOperationException($"Unexpected short watch question: {Info(s)}");
            if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException($"Could not decline: {Info(s)}");
            Drain(s);
        }
        var v=s.Screen.Ocean;
        if(v is null||v.Water==0||v.Food==0)throw new InvalidOperationException($"Unexpected watch state: {Info(s)}");
        int heading=(int)Math.Round(Math.Atan2(22872-v.FleetX,-(6008-v.FleetY))*128/Math.PI)&255;
        Trim(s,v,heading);
        Send(s,new SailStep(1,Heading:heading));Drain(s);
        if(s.PlayedEvents.Contains(31))
        {
            ReportE31(s,depart,prepBattle);
            return;
        }
    }
    if(!prepBattle)throw new InvalidOperationException("Expected fixed E31 encounter was not observed.");
    Console.WriteLine("Prepared branch did not reproduce E31 in 320 ticks; no battle outcome.");
}
static void ReportE31(GameSession s,uint depart,bool prepared)
{
    var w=s.World;
    var commanders=s.Screen.NavalBattle?.Ships.Select(v=>v.FleetId).Distinct().Select(i=>(int)w.Fleets[i].CommanderPersonId).ToArray();
    if((!prepared&&w.WorldTick-depart!=160)||s.Screen.InNavalBattle!=true||commanders?.Contains(44)!=true||(w.Items[182].Flags&4)!=0)
        throw new InvalidOperationException($"Expected E31 at +160 with battle commander #44, but no reward: {Info(s)}");
    Console.WriteLine($"E31 after legal departure at tick {w.WorldTick} (+{w.WorldTick-depart}), battle commanders {string.Join(',',commanders)}; no #182 or proof.");
}
static void ProbeBattle(GameSession s,bool beam,bool anchor,bool prepared,bool holdArc,bool stagedArc)
{
    var w=s.World;
    var init=s.Screen.NavalBattle??throw new InvalidOperationException("Expected legitimate E31 battle");
    int enemy=init.Ships.First(x=>w.Fleets[x.FleetId].CommanderPersonId==44).FleetId;
    int main=w.PlayerFleetId;
    BattleShipView Flag(NavalBattleViewState b,int f)=>b.Ships.Single(x=>x.FleetId==f&&x.MobileSlot%5==0);
    var own=Flag(init,main);
    int gunT0=w.BattleGuns[own.MobileSlot].ReloadMax;
    Console.WriteLine($"Forensic only, original flagship gunner slot18={w.FlagshipCabinPersonIds[18]}, reload max {gunT0}, counter {w.BattleGuns[own.MobileSlot].ReloadCounter}.");
    var theirs=Flag(init,enemy);
    const int frames=360;
    uint t0=w.WorldTick;
    int? ownFirst=null,enemyFirst=null;
    var scan0=s.EventScans.Count;
    var endOwn=own;
    BattleShipView? endEnemy=theirs;
    int enemyMin=theirs.Durability, ownMin=own.Durability;
    int? ownFlagFirst=null, enemyFlagFirst=null;
    var bearing=(int)Math.Round(Math.Atan2(theirs.FineX-own.FineX,-(theirs.FineY-own.FineY))*128/Math.PI)&255;
    int heading=holdArc?176:beam?217:own.Heading; // Preserve recorded rudder input for the comparison.
    Console.WriteLine($"E31 battle starts: own {own.Durability}/{own.SailorCount}/{own.CannonName} at {own.FineX}/{own.FineY}, heading {own.Heading}; enemy {theirs.Durability}/{theirs.SailorCount}/{theirs.CannonName} at {theirs.FineX}/{theirs.FineY}; tested heading {heading}.");
    int elapsed=0;
    if(anchor){Send(s,new ToggleAnchor(true));Drain(s);}
    if(holdArc){Send(s,new ToggleHalfSail(true));Drain(s);}
    for(int i=1;i<=frames;i++)
    {
        if(s.Pending.Screen!=ScreenId.NavalBattleView || s.Screen.InNavalBattle!=true)break;
        if(stagedArc&&i==42){Send(s,new ToggleHalfSail(true));Drain(s);heading=193;}
        if(stagedArc&&i==70){Send(s,new ToggleAnchor(true));Drain(s);}
        Send(s,new SailStep(1,Heading:heading,BattleFrames:1)); Drain(s);
        elapsed=i;
        var b=s.Screen.NavalBattle;
        if(b is null){endEnemy=null;break;}
        if(b.Ships.Any(x=>x.FleetId==main&&x.FireFx!=null))ownFirst??=i;
        if(b.Ships.Any(x=>x.FleetId==enemy&&x.FireFx!=null))enemyFirst??=i;
        endOwn=b.Ships.Single(x=>x.FleetId==main&&x.MobileSlot==own.MobileSlot);
        endEnemy=b.Ships.SingleOrDefault(x=>x.FleetId==enemy&&x.MobileSlot==theirs.MobileSlot);
        if(endOwn.FireFx!=null)ownFlagFirst??=i;
        if(endEnemy?.FireFx!=null)enemyFlagFirst??=i;
        ownMin=Math.Min(ownMin,endOwn.Durability);
        if(endEnemy!=null)enemyMin=Math.Min(enemyMin,endEnemy.Durability);
        if(i is 42 or 52 or 90 or 115 or 150)
        {
            int dx=endEnemy is null?0:(int)(endEnemy.FineX-endOwn.FineX), dy=endEnemy is null?0:(int)(endEnemy.FineY-endOwn.FineY);
            int rel=(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)-endOwn.Heading;
            Console.WriteLine($"Forensic frame {i}: reload {w.BattleGuns[own.MobileSlot].ReloadCounter}/{gunT0}; relative-angle {rel&255}, distance2 {dx*dx+dy*dy}; targetVisible {endEnemy!=null}.");
        }
        if(endOwn.Durability<own.Durability/2||endOwn.SailorCount<own.SailorCount/2)break;
    }
    var leave=string.Join(';',s.EventScans.Skip(scan0).Where(e=>e.Kind==2).Select(e=>$"{e.W2}/{e.W3}"));
    int expectedFrames=anchor?95:beam?176:360;
    if(!prepared&&(elapsed!=expectedFrames||ownFirst!=52||enemyFirst!=42||endOwn.Durability!=(anchor?33:68)||leave!=(beam?"2/44":"")||s.PlayedEvents.Contains(12)||(w.Items[182].Flags&4)!=0))
        throw new InvalidOperationException($"E31 condition A/B/C did not replay: {Info(s)}");
    Console.WriteLine($"E31 small-window beam={beam}, anchor={anchor}: frames {elapsed}, ticks {w.WorldTick-t0}, first fleet fire {ownFirst}/{enemyFirst}, first flag fire {ownFlagFirst}/{enemyFlagFirst}; own {endOwn.Durability}/{endOwn.SailorCount}, enemy {(endEnemy is null?"not visible":$"{endEnemy.Durability}/{endEnemy.SailorCount}")}, min flag durability {ownMin}/{enemyMin}; result {leave}; E12 {s.PlayedEvents.Contains(12)}, #182 {(w.Items[182].Flags&4)!=0}; {Info(s)}");
}
static void RefitHeavy(GameSession s)
{
    var w=s.World; var f=w.Forces[w.PlayerForceId]; var fleet=w.Fleets[w.PlayerFleetId];
    var h=w.Ships[fleet.ShipInstanceIds[0]];
    void status(string item)=>Console.WriteLine($"{item}: {w.WorldTick}, funds {f.TreasuryGold}, {Info(s)}");
    uint start=f.TreasuryGold; uint tick=w.WorldTick;
    Send(s,new EnterFacility(2));Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947){status("Repair quote"); Yes(s);}
    status("Repair settled");
    Send(s,new SelectShipyardMenu(3));Drain(s);
    Send(s,new SelectShipSlot(0));Drain(s);
    foreach(int slot in new[]{24,30}) { Send(s,new RemodelAction(slot));Drain(s); }
    foreach(int slot in new[]{9,10,11}) for(int i=0;i<3;i++){ Send(s,new RemodelAction(slot));Drain(s); }
    for(int i=0;i<2;i++){ Send(s,new RemodelAction(16));Drain(s); }
    Send(s,new ConfirmRemodel());Drain(s);
    status("4/4 refit quote");
    if(s.Pending.MsgId!=1467)throw new Exception(Info(s));
    Yes(s);
    if(s.Pending.MsgId==99){s.AnswerYesNo(false);Drain(s);}
    status("Refit settled");
    if(h.RoomTypes.Count(r=>r==8)!=4||h.RoomTypes.Count(r=>r==7)!=4||h.RoomTypes.Count(r=>r==9)!=5||h.CannonId!=1)
       throw new Exception("Unexpected actual layout: "+string.Join(',',h.RoomTypes));
    Send(s,new SelectShipSlot(-1));Drain(s);
    Send(s,new SelectShipyardMenu(5));Drain(s);
    Send(s,new EnterFacility(4));Drain(s);
    Send(s,new SelectTavernMenu(1));Drain(s); status("Treat quote"); Yes(s);status("Treat paid");
    Send(s,new SelectTavernMenu(2));Drain(s);status("Recruit quote");Yes(s);status("Recruited before accepting more, or allocation");
    if(s.Pending.Kind==PendingKind.YesNo){ if(!s.AnswerYesNo(false).Accepted)throw new Exception(Info(s));Drain(s); }
    Console.WriteLine($"Public allocation total={s.Screen.CrewAlloc?.Total}; initial={string.Join(',',fleet.ShipInstanceIds.Where(x=>x!=208).Select(x=>w.Ships[x].SailorCount))}");
    for(int i=0;i<3;i++){Send(s,new AdjustCrewAlloc(i,new[]{131,80,64}[i]));Drain(s);}
    Send(s,new ConfirmCrewAlloc());Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo)Yes(s);
    status("Crew allocation confirmed");
    Send(s,new SelectTavernMenu(4));Drain(s);
    TryGunner(s);
    var ids=fleet.ShipInstanceIds.Where(i=>i!=208).ToArray();
    int[] rooms={0,0,0,1,2,2,2,3,4,8,8,8,12,13,5,6,7,9,8,20,14,15,7,9,7,9,9,9,16,19,7};
    if(w.FlagshipCabinPersonIds[18]!=37 || h.CannonId!=1 || h.Durability!=70 ||
       !h.RoomTypes.Select(r=>(int)r).SequenceEqual(rooms) || ids.Sum(i=>w.Ships[i].RoomTypes.Count(x=>x==9))!=10 ||
       !ids.Select(i=>(int)w.Ships[i].SailorCount).SequenceEqual(new[]{131,80,64}) ||
       w.WorldTick-tick!=192 || start-f.TreasuryGold!=79831)
        throw new InvalidOperationException("Committed heavy configuration, price or duration changed: "+Info(s));
    Console.WriteLine($"PREPARATION COMMITTED: {w.WorldTick-tick} ticks, net cash spent {start-f.TreasuryGold}, gunner {w.FlagshipCabinPersonIds[18]}, flag {h.Durability}hp, repeated layouts {string.Join('/',h.RoomTypes)}, crew {string.Join(',',ids.Select(i=>w.Ships[i].SailorCount))}.");
}
static void HitOnce(GameSession s,bool heavy)
{
    var w=s.World; var F=w.Fleets[w.PlayerFleetId]; var ownId=w.PlayerFleetId;
    Stock(s);
    Send(s,new SelectPierMenu(0));Drain(s); Send(s,new SelectDepartMenu(0));Drain(s);
    var shipIds=F.ShipInstanceIds.Where(x=>x!=208).ToArray();
    Console.WriteLine($"DEPART heavy={heavy} tick {w.WorldTick} treasury {w.Forces[w.PlayerForceId].TreasuryGold}; crew={string.Join(',',shipIds.Select(i=>w.Ships[i].SailorCount))}; water={string.Join(',',shipIds.Select(i=>w.Ships[i].Water))}; food={string.Join(',',shipIds.Select(i=>w.Ships[i].Food))}");
    int[] targetStores=heavy?new[]{250,150,100}:new[]{450,150,100};
    int[] targetCrew=heavy?new[]{131,80,64}:new[]{71,80,64};
    if(!shipIds.Select(i=>(int)w.Ships[i].Water).SequenceEqual(targetStores)||
       !shipIds.Select(i=>(int)w.Ships[i].Food).SequenceEqual(targetStores)||
       !shipIds.Select(i=>(int)w.Ships[i].SailorCount).SequenceEqual(targetCrew) ||
       (heavy? w.WorldTick!=15063||w.Forces[w.PlayerForceId].TreasuryGold!=108008
             : w.WorldTick!=14871||w.Forces[w.PlayerForceId].TreasuryGold!=187839))
        throw new InvalidOperationException("Departure budget or setup changed: "+Info(s));
    int startScan=s.EventScans.Count, stage=0;
    var path=new[]{(22872,6008),(22808,6056)};
    for(int i=0;i<520 && s.Screen.InNavalBattle!=true;i++)
    {
        var v=s.Screen.Ocean??throw new Exception(Info(s));
        if(v.Water<=0||v.Food<=0)break;
        var p=path[stage]; if(stage==0&&Math.Abs(p.Item1-v.FleetX)<=8&&Math.Abs(p.Item2-v.FleetY)<=8)p=path[++stage];
        int heading=(int)Math.Round(Math.Atan2(p.Item1-v.FleetX,-(p.Item2-v.FleetY))*128/Math.PI)&255;
        bool turning=Math.Abs(((heading-v.Heading+128)&255)-128)>=12;
        if(v.HalfSail!=turning)Send(s,new ToggleHalfSail(turning));
        if(turning){int trim=((v.SailAngle+128)&255)-128;if(trim!=64)Send(s,new TurnSail(trim>64?-4:4));}
        else Trim(s,v,heading);
        Send(s,new SailStep(1,Heading:heading));Drain(s);
        if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine("Return prompt before battle: "+Info(s)); if(!s.AnswerYesNo(false).Accepted)throw new Exception(Info(s)); Drain(s);}
    }
    Console.WriteLine($"First-sight trace: {string.Join(';',s.EventScans.Skip(startScan).Where(e=>e.Kind==3).Select(e=>$"{e.W1}/{e.W3}/{e.W4}"))}; tick={w.WorldTick}; E31={s.PlayedEvents.Contains(31)}.");
    if(s.Screen.NavalBattle is not { } initial || w.WorldTick!=(heavy?15235u:15048u))
        throw new InvalidOperationException("No comparable encounter at the fixed boundary: "+Info(s));
    var enemy=initial.Ships.FirstOrDefault(h=>h.MobileSlot%5==0&&w.Fleets[h.FleetId].CommanderPersonId==44);
    if(enemy is null||s.PlayedEvents.Count(e=>e==31)!=1||!s.EventScans.Skip(startScan).Any(e=>e.Kind==3&&e.W3==64&&e.W4==9))
        throw new InvalidOperationException("Different E31 trigger: "+Info(s));
    var ours=initial.Ships.Single(h=>h.MobileSlot==0);
    int ownMin=ours.Durability, enemyMin=enemy.Durability, ownCrewMin=ours.SailorCount, enemyCrewMin=enemy.SailorCount, frames=0;
    int? ourFlag=null,theirFlag=null; var old=s.EventScans.Count;
    Console.WriteLine($"TRUE BATTLE tick={w.WorldTick}; ours {ours.Durability}/{ours.SailorCount} at {ours.FineX}/{ours.FineY}; #44 {enemy.Durability}/{enemy.SailorCount} at {enemy.FineX}/{enemy.FineY}; maintain initial flag heading {ours.Heading} (no sweep).");
    for(int i=1;i<=360&&s.Screen.InNavalBattle==true;i++)
    {
        Send(s,new SailStep(1,Heading:ours.Heading,BattleFrames:1));Drain(s);frames=i;
        if(s.Screen.NavalBattle is not { } b)break;
        var us=b.Ships.FirstOrDefault(h=>h.MobileSlot==0);
        var them=b.Ships.FirstOrDefault(h=>h.MobileSlot==enemy.MobileSlot&&h.FleetId==enemy.FleetId);
        if(us is not null){ownMin=Math.Min(ownMin,us.Durability);ownCrewMin=Math.Min(ownCrewMin,us.SailorCount);if(us.FireFx!=null)ourFlag??=i;}
        if(them is not null){enemyMin=Math.Min(enemyMin,them.Durability);enemyCrewMin=Math.Min(enemyCrewMin,them.SailorCount);if(them.FireFx!=null)theirFlag??=i;}
        if(ownMin<ours.Durability/2||ownCrewMin<ours.SailorCount/2)break;
    }
    if(frames!=360 || s.Screen.InNavalBattle!=true || s.EventScans.Skip(old).Any(e=>e.Kind==2) ||
       s.PlayedEvents.Contains(12) || (w.Items[182].Flags&4)!=0)
        throw new InvalidOperationException("The fixed comparison was expected to stay unresolved without E12/#182: "+Info(s));
    Console.WriteLine($"END battle frames {frames}, tick {w.WorldTick}; minimum own {ownMin}/{ownCrewMin}, #44 {enemyMin}/{enemyCrewMin}; first flags shooting {ourFlag}/{theirFlag}, E12 {s.PlayedEvents.Contains(12)}, #182 {(w.Items[182].Flags&4)!=0}; leave {string.Join(';',s.EventScans.Skip(old).Where(e=>e.Kind==2).Select(e=>$"{e.W2}/{e.W3}"))}.");
}
static void FitCompass(GameSession s,bool optional)
{
    var w=s.World;
    var force=w.Forces[w.PlayerForceId];
    var fleet=w.Fleets[w.PlayerFleetId];
    uint tick=w.WorldTick, before=force.TreasuryGold;
    if(w.Towns[13].ForceShares.Any(a=>a.ForceId==w.PlayerForceId&&a.SharePercent>0)||w.FlagshipCabinPersonIds[7]!=236)
        throw new InvalidOperationException("Expected no contract or qualified assignment yet");
    Send(s,new EnterFacility(5)); Drain(s);
    Send(s,new SelectGuildMenu(0)); Drain(s);
    if(s.Pending.ItemIds?.Contains(124)!=true)
    {
        if(!optional)throw new InvalidOperationException($"Compass absent from public stock: {Info(s)}");
        if(s.Pending.Screen==ScreenId.ItemSelectView){Send(s,new CancelItemSelect());Drain(s);}
        Send(s,new SelectGuildMenu(5));Drain(s);
        if(force.TreasuryGold!=before||w.WorldTick!=tick)throw new InvalidOperationException("Declining available stock changed time or cash");
        Console.WriteLine($"Seville compass missing from visible stock at {tick}; no purchase; continue manually.");
        return;
    }
    Send(s,new SelectItemSlot(124)); Drain(s);
    Send(s,new ConfirmItemInfo()); Drain(s);
    if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=1260)throw new InvalidOperationException($"Missing compass quote: {Info(s)}");
    string quote=s.Pending.Text??"";
    Yes(s);
    if(s.Pending.Screen==ScreenId.ItemSelectView){ Send(s,new CancelItemSelect()); Drain(s); }
    Send(s,new SelectGuildMenu(5)); Drain(s);
    if((w.Items[124].Flags&4)==0)throw new InvalidOperationException("Compass was not purchased");
    Send(s,new OpenDeck()); Drain(s);
    Send(s,new DeckOp(DeckOpKind.ToggleMode)); Drain(s);
    Send(s,new DeckOp(DeckOpKind.Roster)); Drain(s);
    Send(s,new PanelOp(PanelOpKind.Pick,35)); Drain(s);
    Send(s,new PanelOp(PanelOpKind.EquipSlot,2)); Drain(s);
    Send(s,new PanelOp(PanelOpKind.Pick,124)); Drain(s);
    Send(s,new PanelOp(PanelOpKind.Close)); Drain(s);
    if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=351)throw new InvalidOperationException($"Missing equip confirmation: {Info(s)}");
    Yes(s);
    Send(s,new PanelOp(PanelOpKind.Close)); Drain(s);
    Send(s,new DeckOp(DeckOpKind.ToggleMode)); Drain(s);
    Send(s,new DeckOp(DeckOpKind.Slot,7)); Drain(s);
    if(s.Screen.Panel is not RecommendPanel p || p.Threshold!=120)throw new InvalidOperationException($"No survey room recommendation: {Info(s)}");
    int idx=Array.FindIndex(p.Candidates.ToArray(), c=>c.PersonId==35);
    if(idx<0)throw new InvalidOperationException("Hashim did not qualify with equipment");
    int ability=p.Candidates[idx].Value;
    Send(s,new PanelOp(PanelOpKind.Pick,idx)); Drain(s);
    Send(s,new DeckOp(DeckOpKind.Leave)); Drain(s);
    if(w.FlagshipCabinPersonIds[7]!=35||w.FlagshipCabinPersonIds[14]!=5||w.WorldTick!=tick)
        throw new InvalidOperationException($"Wrong crew or time after GUILD and deck assignment: {Info(s)}");
    Console.WriteLine($"Seville compass bought without shares at {tick}, public quote {quote}; paid {before-force.TreasuryGold}; Hashim survey {ability}/{p.Threshold}, captain retained; not yet proof of automatic sailing.");
}
static void RefitSupplies(GameSession s,bool escort=false,bool minimal=false)
{
    var w=s.World;
    var force=w.Forces[w.PlayerForceId];
    var ships=w.Fleets[w.PlayerFleetId].ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    Send(s,new EnterFacility(2)); Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==947){ if(!s.AnswerYesNo(false).Accepted) throw new InvalidOperationException($"Expected repair decline: {Info(s)}"); Drain(s); }
    Send(s,new SelectShipyardMenu(3)); Drain(s);
    Send(s,new SelectShipSlot(escort?1:0)); Drain(s);
    uint refitTick=w.WorldTick, refitGold=force.TreasuryGold;
    foreach(int room in (escort?(minimal?new[]{16,18}:new[]{16,18,22,23}):new[]{9,10,11,16,17})) for(int i=0;i<3;i++)Send(s,new RemodelAction(room));
    Send(s,new ConfirmRemodel()); Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==99){ if(!s.AnswerYesNo(false).Accepted) throw new InvalidOperationException($"Expected report decline: {Info(s)}"); Drain(s); }
    Send(s,new SelectShipSlot(-1)); Drain(s);
    Send(s,new LeaveFacility()); Drain(s);
    if(ships.Sum(h=>h.RoomTypes.Count(x=>x==9))!=(escort?(minimal?16:18):14) || w.WorldTick-refitTick!=96)throw new InvalidOperationException($"Expected changed supply holds and two days: {Info(s)}");
    Console.WriteLine($"Public refit to {(escort?(minimal?16:18):14)} supply holds at port {w.Fleets[w.PlayerFleetId].CurrentTownId}; time {w.WorldTick-refitTick}, treasury change including routine settlement {(long)force.TreasuryGold-refitGold}.");
}
static void Rest(GameSession s)
{
    var fleet=s.World.Fleets[s.World.PlayerFleetId];
    byte before=fleet.Fatigue;
    uint tick=s.World.WorldTick;
    Send(s,new EnterFacility(8)); Drain(s);
    Send(s,new SelectInnMenu(1)); Drain(s);
    Send(s,new SelectInnDaysMenu(1)); Drain(s);
    for(int i=0;i<12&&s.Pending.Kind==PendingKind.YesNo;i++)
    {
        if(!s.AnswerYesNo(s.Pending.MsgId!=99).Accepted)throw new InvalidOperationException($"Rest prompt: {Info(s)}");
        Drain(s);
    }
    if(s.World.WorldTick-tick!=480||fleet.Fatigue>=before)
        throw new InvalidOperationException($"Did not complete ten-day rest: {Info(s)}");
    Send(s,new SelectInnMenu(2)); Drain(s);
    Console.WriteLine($"Ten-day inn rest: {before}->{fleet.Fatigue} fatigue, tick {tick}->{s.World.WorldTick}.");
}
static void ManualLeg(GameSession s,int port,string name,(int X,int Y)[] path,uint tick,int water,int food,int fatigue,bool fromPier=false,bool skipSupply=false,bool ready=false,bool stopAtCape=false,bool stopAtGeorge=false,bool stopAtIndia=false,bool stopAtCanary=false,bool fullSail=false,bool harborManeuver=false,bool returnEncounter=false,int expectedArrivalCrew=215,bool stopOnEncounter=false,Action<uint>? onSupply=null,bool firstContractGuard=false)
{
    var fleet=s.World.Fleets[s.World.PlayerFleetId];
    var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>s.World.Ships[i]).ToArray();
    uint before=s.World.Forces[s.World.PlayerForceId].TreasuryGold;
    if(!fromPier) Stock(s);
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54)
    {
        if(!s.AnswerYesNo(!skipSupply).Accepted) throw new InvalidOperationException($"Supply answer rejected: {Info(s)}");
        Drain(s);
    }
    else if(fromPier && !ready) throw new InvalidOperationException($"Expected Karachi supply prompt: {Info(s)}");
    if(skipSupply && s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==962){ if(!s.AnswerYesNo(false).Accepted) throw new InvalidOperationException($"Ratio answer rejected: {Info(s)}"); Drain(s); }
    onSupply?.Invoke(before-s.World.Forces[s.World.PlayerForceId].TreasuryGold);
    Console.WriteLine($"Departure stores for {name}, skip {skipSupply}: {ships.Sum(h=>(int)h.Water)}/{ships.Sum(h=>(int)h.Food)}; fee {before-s.World.Forces[s.World.PlayerForceId].TreasuryGold}.");
    if(fromPier && port==40 && !ready && before-s.World.Forces[s.World.PlayerForceId].TreasuryGold!=(skipSupply?0u:432u)) throw new InvalidOperationException("Unexpected Karachi departure charge");
    Send(s,new SelectPierMenu(0)); Drain(s);
    Send(s,new SelectDepartMenu(0)); Drain(s);
    uint depart=s.World.WorldTick;
    if(fullSail){ Send(s,new ToggleHalfSail(false)); Drain(s); if(s.Screen.Ocean?.HalfSail!=false)throw new InvalidOperationException($"Full sail failed: {Info(s)}"); }
    int stage=0;
    bool arrived=Land(s,port,name,v=>{
        if(firstContractGuard&&(s.World.WorldTick-depart>=850||v.Fatigue>=55||ships.Sum(h=>h.SailorCount)!=215||ships.Any(h=>h.Water<24||h.Food<24)))throw new InvalidOperationException("Public first-Seville safety stop: "+Info(s));
        if((stopAtCanary||fullSail) && (s.World.WorldTick-depart)%240==0)
            Console.WriteLine($"North trace: tick {s.World.WorldTick}, x/y {v.FleetX}/{v.FleetY}, heading {v.Heading}, sail {v.SailAngle}, half {v.HalfSail}, anchor {v.Anchored}, wind {v.WindAngle}/{v.WindSpeed}, current {v.CurrentDirection}/{v.CurrentSpeed}, speedbar {v.SpeedBar}, supplies {v.Water}/{v.Food}.");
        var p=path[stage];
        if(stage<path.Length-1 && Math.Abs(p.X-v.FleetX)<=8 && Math.Abs(p.Y-v.FleetY)<=8) p=path[++stage];
        int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
        if(harborManeuver)
        {
            int angle=((heading-v.Heading+128)&255)-128;
            bool turning=Math.Abs(angle)>=12;
            if(v.HalfSail!=turning)Send(s,new ToggleHalfSail(turning));
            if(turning)
            {
                int trim=(v.SailAngle+128)&255; trim-=128;
                if(trim!=64)Send(s,new TurnSail(trim>64?-4:4));
            }
            else Trim(s,v,heading);
        }
        else Trim(s,v,heading);
        return new SailStep(1,Heading:heading);
    },returnEncounter,stopOnEncounter);
    Console.WriteLine($"{name}, arrived {arrived}, depart {depart}, tick {s.World.WorldTick}; phase {stage}; water {ships.Sum(h=>(int)h.Water)}, food {ships.Sum(h=>(int)h.Food)}, crew {ships.Sum(h=>(int)h.SailorCount)}, fatigue {fleet.Fatigue}; {Info(s)}");
    if(stopAtCanary)
    {
        if(arrived||s.World.WorldTick!=(fullSail?13776u:13728u)||ships.Sum(h=>(int)h.Food)!=0||ships.Sum(h=>(int)h.Water)!=0)
            throw new InvalidOperationException($"Expected Canary direct-leg decline under observed weather: {Info(s)}");
        return;
    }
    if(stopAtIndia)
    {
        if(arrived||s.World.WorldTick!=2832||ships.Sum(h=>(int)h.Food)!=0||ships.Sum(h=>(int)h.Water)!=0)
            throw new InvalidOperationException($"Expected direct India nine-room food exhaustion: {Info(s)}");
        return;
    }
    if(stopAtGeorge)
    {
        if(arrived||s.World.WorldTick!=8688||ships.Sum(h=>(int)h.Food)!=0||ships.Sum(h=>(int)h.Water)!=23||fleet.Fatigue!=100)
            throw new InvalidOperationException($"Expected no-rest control food exhaustion: {Info(s)}");
        return;
    }
    if(stopAtCape)
    {
        if(arrived||s.World.WorldTick!=5280||ships.Sum(h=>(int)h.Water)!=0||ships.Sum(h=>(int)h.Food)!=0)
            throw new InvalidOperationException($"Expected nine-room control safety stop: {Info(s)}");
        return;
    }
    if(skipSupply)
    {
        if(arrived || s.World.WorldTick!=1728 || ships.Sum(h=>(int)h.Food)!=0 || ships.Sum(h=>(int)h.Water)!=153)
            throw new InvalidOperationException($"No-purchase control did not match expected food safety stop: {Info(s)}");
        return;
    }
    if(!arrived || ships.Sum(h=>(int)h.Water)<=0 || ships.Sum(h=>(int)h.Food)<=0 || (tick!=0 && (s.World.WorldTick!=tick || ships.Sum(h=>(int)h.Water)!=water || ships.Sum(h=>(int)h.Food)!=food || fleet.Fatigue!=fatigue)) || ships.Sum(h=>(int)h.SailorCount)!=expectedArrivalCrew)
        throw new InvalidOperationException($"Stopped before confirmed safe landing: {Info(s)}");
}
static void Trim(GameSession s,OceanViewState view,int heading)
{
    int Signed(int x)=>((x+128)&255)-128;
    int target=Math.Clamp(Signed(view.WindAngle-heading)/2,-40,40)/4*4;
    int now=Signed(view.SailAngle);
    if(now!=target) Send(s,new TurnSail(now>target?-4:4));
}
static void ReachRequiredPier(GameSession s,bool east,bool early)
{
    ExitTrade(s);
    Stock(s);
    Send(s,new SelectPierMenu(0)); Drain(s);
    Send(s,new SelectDepartMenu(1)); Drain(s);
    Send(s,new OpenRouteMapTownInfo(40));
    if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null)Send(s,new PickRouteMapOverlap(0));
    Send(s,new ConfirmAutoSailMove()); Drain(s);
    uint muscatDepart=s.World.WorldTick;
    var muscat=Land(s,40,"馬斯喀特",null);
    if(!muscat || s.PlayedEvents.Contains(243))throw new InvalidOperationException($"Muscat handoff failed: {Info(s)}");
    Console.WriteLine($"Hormuz→Muscat dock tick {s.World.WorldTick}, duration {s.World.WorldTick-muscatDepart}.");
    var gold=s.World.Forces[s.World.PlayerForceId];
    var f=s.World.Fleets[s.World.PlayerFleetId];
    uint preRefit=s.World.WorldTick, beforeGold=gold.TreasuryGold;
    Send(s,new EnterFacility(2)); Drain(s);
    Send(s,new SelectShipyardMenu(3)); Drain(s);
    foreach(var (ship,slots) in new[]{(0,new[]{9,10,11,16,17}),(1,new[]{16,18})})
    {
        Send(s,new SelectShipSlot(ship)); Drain(s);
        foreach(int slot in slots) for(int i=0;i<3;i++)Send(s,new RemodelAction(slot));
        Send(s,new ConfirmRemodel()); Drain(s);
    }
    Send(s,new SelectShipSlot(-1)); Drain(s);
    Send(s,new LeaveFacility()); Drain(s);
    if(f.ShipInstanceIds.Where(i=>i!=208).Select(i=>s.World.Ships[i]).Sum(h=>h.RoomTypes.Count(t=>t==9))!=16)
        throw new InvalidOperationException("Expected 16 supply holds");
    Console.WriteLine($"Muscat refit and any entry repair: {s.World.WorldTick-preRefit} ticks, cash delta {(long)gold.TreasuryGold-beforeGold}.");
    Stock(s);
    Send(s,new SelectPierMenu(0)); Drain(s);
    Send(s,new SelectDepartMenu(0)); Drain(s);
    uint karachiDepart=s.World.WorldTick;
    int stage=0;
    var plotted=east?new[]{(X:26744,Y:7400),(X:28248,Y:8424)}:new[]{(X:27816,Y:7720),(X:27880,Y:7704)};
    int targetPort=east?43:77; string targetName=east?"哥亞":"喀拉蚩";
    bool reached=Land(s,targetPort,targetName,view=>
    {
        var next=plotted[stage];
        if(stage==0&&Math.Abs(view.FleetX-next.X)<=14&&Math.Abs(view.FleetY-next.Y)<=14) next=plotted[++stage];
        int heading=(int)Math.Round(Math.Atan2(next.X-view.FleetX,-(next.Y-view.FleetY))*128/Math.PI)&255;
        int Signed(int x)=>((x+128)&255)-128;
        int target=Math.Clamp(Signed(view.WindAngle-heading)/2,-40,40)/4*4;
        int now=Signed(view.SailAngle);
        if(now!=target) Send(s,new TurnSail(now>target?-4:4));
        return new SailStep(1,Heading:heading);
    });
    if(!reached)
    {
        var end=s.Screen.Ocean;
        throw new InvalidOperationException($"Muscat→{targetName} safety stop: depart {karachiDepart}, tick {s.World.WorldTick}, water {end?.Water}, food {end?.Food}, at {end?.FleetX}/{end?.FleetY}; E243 not reached.");
    }
    if(s.PlayedEvents.Contains(243))throw new InvalidOperationException("E243 happened before entering the pier");
    if(s.World.Towns[targetPort].ForceShares.Any(a=>a.ForceId==s.World.PlayerForceId&&a.SharePercent>0))
        throw new InvalidOperationException("Unexpected new contract");
    int beforeForce=s.World.Persons[88].ForceId;
    Send(s,new EnterFacility(3)); Drain(s);
    if(!s.PlayedEvents.Contains(243)||(s.World.EventFlags[0]&16)==0||s.World.Persons[88].ForceId!=beforeForce)
        throw new InvalidOperationException($"E243 did not close: {Info(s)}");
    var ships=f.ShipInstanceIds.Where(i=>i!=208).Select(i=>s.World.Ships[i]).ToArray();
    Console.WriteLine($"Muscat→{targetName} E243 on same world: depart {karachiDepart}, E243 tick {s.World.WorldTick}; treasury {gold.TreasuryGold}; water/food {ships.Sum(h=>(int)h.Water)}/{ships.Sum(h=>(int)h.Food)}, crew {ships.Sum(h=>(int)h.SailorCount)}, fatigue {f.Fatigue}; no contract.");
    if(!early&&(karachiDepart!=774 || s.World.WorldTick!=(east?1425u:1269u)) || ships.Sum(h=>(int)h.Water)<=0 || ships.Sum(h=>(int)h.Food)<=0)
        throw new InvalidOperationException("E243 leg failed to replay with positive supplies");
}
static void ExitTrade(GameSession s)
{
    Send(s,new SelectTradeMenu(3)); Drain(s);
}
static void Stock(GameSession s)
{
    Send(s,new EnterFacility(3));Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes(s);
    if(s.Pending.Screen!=ScreenId.PierMenu)throw new InvalidOperationException($"No pier menu: {Info(s)}");
}
static bool Land(GameSession s,int expectedTown,string name,Func<OceanViewState,SailStep>? steer,bool returnEncounter=false,bool stopOnEncounter=false)
{
    int encounters=0;
    for(int i=0;i<2200;i++)
    {
        var o=s.Screen.Ocean??throw new InvalidOperationException($"No ocean: {Info(s)}");
        if(o.Water<=0 || o.Food<=0)return false;
        var action=steer is null?new SailStep(1):steer(o);
        Send(s,action);Drain(s);
        if(stopOnEncounter && s.Pending.Screen==ScreenId.NavalBattleView)
            throw new InvalidOperationException($"South departure entered an unresolved public battle at {s.World.WorldTick}: {Info(s)}");
        if(stopOnEncounter && s.Pending.Kind==PendingKind.YesNo && expectedTown!=20 &&
            s.Pending.Text?.Contains("克里特",StringComparison.Ordinal)==true)
        {
            if(!s.AnswerYesNo(false).Accepted) throw new InvalidOperationException(Info(s));
            Drain(s);continue;
        }
        if(returnEncounter && s.Pending.Screen==ScreenId.NavalBattleView){
          encounters++; var start=s.World.WorldTick; var frames=0; var priorScans=s.EventScans.Count; var rivals=s.Screen.NavalBattle!.Ships.Select(h=>s.World.Fleets[h.FleetId].CommanderPersonId).Distinct().ToArray();
          for(;frames<360 && s.Pending.Screen==ScreenId.NavalBattleView;frames++) {
            Send(s,new SailStep(1,Heading:217,BattleFrames:1)); Drain(s);
          }
          Console.WriteLine($"Return crossing encountered real battle {start}: frames {frames}, commanders {string.Join(',',rivals)}, result [{string.Join(';',s.EventScans.Skip(priorScans).Where(e=>e.Kind==2).TakeLast(1).Select(e=>$"{e.W2}/{e.W3}"))}], E12 {s.PlayedEvents.Contains(12)}, #182 {(s.World.Items[182].Flags&4)!=0}; {Info(s)}.");
          if(!rivals.Any(c=>c==44))throw new Exception("Expected commander 44: "+Info(s));
          if(s.Pending.Screen==ScreenId.NavalBattleView)throw new ReturnEncounterStop(start,frames,encounters);
          var result=s.EventScans.Skip(priorScans).Where(e=>e.Kind==2).Select(e=>$"{e.W2}/{e.W3}").ToArray();
          if(start!=15048 || encounters!=1 || frames!=175 || !result.SequenceEqual(new[]{"2/44"}))
            throw new Exception("Unexpected departure from encounter: "+Info(s));
          if(s.Pending.Screen!=ScreenId.OceanSceneView)throw new Exception("Unexpected state after battle: "+Info(s));
        }
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            if(s.Pending.Text?.Contains(name,StringComparison.Ordinal)==true)
            {
                Yes(s);
                var f=s.World.Fleets[s.World.PlayerFleetId];
                if(f.CurrentTownId!=expectedTown || (f.NavigationFlags&8)!=0)throw new InvalidOperationException($"Did not dock: {Info(s)}");
                return true;
            }
            if(s.Pending.MsgId==99 || (s.Pending.MsgId>=70&&s.Pending.MsgId<=76))
            {
                if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException($"Cannot decline: {Info(s)}");
                Drain(s);continue;
            }
            throw new InvalidOperationException($"Unexpected public question: {Info(s)}");
        }
        if(s.Pending.Screen!=ScreenId.OceanSceneView)throw new InvalidOperationException($"Unexpected public screen: {Info(s)}");
    }
    return false;
}

static void Trade(GameSession s)
{
    Send(s,new EnterFacility(1)); Drain(s);
    Send(s,new SelectTradeMenu(0)); Drain(s);
    if(s.Pending.Screen!=ScreenId.TradingView)throw new InvalidOperationException($"No trade: {Info(s)}");
}
static void Confirm(GameSession s){Send(s,new ConfirmTrade());Drain(s);Yes(s);}
static void Yes(GameSession s)
{
    if(s.Pending.Kind!=PendingKind.YesNo||!s.AnswerYesNo(true).Accepted)throw new InvalidOperationException($"Expected confirmation: {Info(s)}");
    Drain(s);
}
static string Info(GameSession s)=>$"tick={s.World.WorldTick}, {s.Pending.Kind}/{s.Pending.Screen} {s.Pending.MsgId} {s.Pending.Text} at {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}";
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {Info(s)}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<300;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog)return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}

sealed class ReturnEncounterStop(uint tick,int frames,int encounters): Exception {public uint Tick=>tick; public int Frames=>frames; public int Encounters=>encounters;}
