using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

bool first19Scout=false, first19Approach=false, first19TrujilloExterior=false;
bool santoDeclareEast62=false; bool santoResume70=false; int resume70LastX=-1,resume70LastY=-1,resume70Stalled=0,resume70Close=0,resume70OldGap=-1; bool santoFinal67=false; int p67FinalX=-1,p67FinalY=-1,p67FinalStill=0; bool santoProbe67=false; int p67LastX=-1,p67LastY=-1,p67Stalled=0; bool santoBerth66After=false; bool santoProbe64From66=false; int j64LastX=-1,j64LastY=-1,j64Still=0; bool santoNorth65=false; int nn65LastX=-1,nn65LastY=-1,nn65Still=0,nn65PrevDx=-1,nn65PrevDy=-1,nn65Separate=0; bool jRepResumeEast=false; int jamaicaRepairPort=-1,jRepPX=-1,jRepPY=-1,jRepStill=0; bool merida68=false; int mStill=0,mX=-1,mY=-1; bool post64Final43=false; bool post64WetExit=false; bool post64CrossGuard=false; int post64X38=-1,post64Y38=-1,post64Dx38=-1,post64Dy38=-1; bool post64AcceptRegain=false; int truePortAfter23=-1, truePortPX=-1, truePortPY=-1, truePortStall=0; bool postThirdKnownBefore=false, postThirdDiscoverLogged=false; bool santoFirst65=false; int p65Stasis=0,p65PrevX=-1,p65PrevY=-1; bool santoProbe66=false; int p66LastX=-1,p66LastY=-1,p66Stalled=0; bool santoNorth70=false; int north70Progress=0,north70LastX=-1,north70LastY=-1; bool santoEastTip70=false; int eastOldX=-1,eastOldY=-1,eastStasis=0; bool santoSequential19=false; bool santoJuly41Approach=false; int julyPriorX=-1,julyPriorY=-1,julyStaticFrames=0; bool santoHigh62=false,santoObservedWest=false; int santoHighOldX=12296,santoHighOldY=7976,santoLastX=12296,santoLastY=7976,santoPrevX=-1,santoPrevY=-1,santoStasis=0; bool santo22Quiet62=false,santo22ObservedLeave=false; bool santo22Approach=false; bool santoJamaicaLane=false; int laneLastX=-1,laneEastTicks=0; bool santoSide1NextGuard=false; int santoStill=0,santoPriorX=-1,santoPriorY=-1; bool saekiActive=false; bool fiveIndiaActive=false; bool neutralSaintJohnStage=false; bool earlyE88SafeSail=false; bool earlySelect41=false; bool earlyHavanaVacancy=false; bool earlySanJuanWindow=false;
bool newWorldRetreatActive=false;
bool newWorldReturning=false;
var data=BotSession.GameData.Load(args[0]);
var s=GameSession.StartAtTitle(data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library);
Do(new ChooseMenuItem(1));Do(new ChooseMenuItem(5));Do(new ChooseMenuItem(0));
var w=s.World;
var fleet=w.Fleets[w.PlayerFleetId];
var gold=w.Forces[w.PlayerForceId];
if(args.Contains("--cash-rich"))
{
    Console.WriteLine($"Experiment changes only current initial treasury: {gold.TreasuryGold} -> 99990000 (no seed or other state changes).");
    gold.TreasuryGold=99990000;
}

int caribRecoveries=0;
var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
bool light=args.Contains("--neon-light");
bool neonEast=light&&args.Contains("--neon-east");
if(light)SetupLight();
else
{
Do(new OpenCrewAlloc());
int[] crew={71,80,64};
for(int i=0;i<crew.Length;i++)Do(new AdjustCrewAlloc(i,crew[i]));
Do(new ConfirmCrewAlloc());Yes();
Need(s.PlayedEvents.Contains(37)&&ships.Select(x=>(int)x.SailorCount).SequenceEqual(crew),"opening");

Do(new EnterFacility(2));
if(s.Pending.Screen==ScreenId.EventChoiceMenu)
    Do(new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text=="不，夠了。").Index));
if(args.Contains("--ship-stock")||args.Contains("--buy-26"))
{
    Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
    Console.WriteLine("Basra new hulls at t"+w.WorldTick+": "+string.Join("|",s.Screen.ShipSelect!.Rows.Select(x=>$"{x.Index}/{x.ShipTypeId}/{x.Name}/{x.PriceText}/{x.Enabled}")));
    if(args.Contains("--buy-26"))
    {
        int idx=s.Screen.ShipSelect!.Rows.Single(x=>x.ShipTypeId==26&&x.Enabled).Index;
        var time=w.WorldTick; var cash=gold.TreasuryGold;
        Do(new SelectShipSlot(idx));
        Console.WriteLine("Actual #26 quote: "+s.Pending.Text);
        Yes();Do(new ConfirmShipName("遠航戰艦"));
        if(s.Pending.Kind==PendingKind.YesNo)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
        Console.WriteLine($"Purchased #26: t{time}->{w.WorldTick}; cash {cash}->{gold.TreasuryGold}; active ships "+string.Join(",",fleet.ShipInstanceIds));
        Need(fleet.ShipInstanceIds[3]!=208,"purchased a named hull");
        Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(3));
        if(args.Contains("--battle-deck"))
        {
            foreach(var pair in new[]{(16,8),(18,8),(22,7),(23,7),(24,9),(30,9)})
            {
                for(int n=0;n<5&&s.Screen.Remodel!.Rooms[pair.Item1]!=pair.Item2;n++)Do(new RemodelAction(pair.Item1));
                Need(s.Screen.Remodel!.Rooms[pair.Item1]==pair.Item2,$"selected battle room type for slot {pair.Item1}");
            }
            var rooms=s.Screen.Remodel!.Rooms;
            Need(rooms.Count(x=>x==8)==4&&rooms.Count(x=>x==7)==4&&rooms.Count(x=>x==9)==5,"4 cannon/4 sailor/5 supply");
        }
        Do(new OpenCannonSelect());
        var options=s.Screen.Remodel?.Cannons;
        Console.WriteLine("Basra cannon options: "+string.Join("|",options?.Select(x=>$"{x.CannonId}/{x.Name}/{x.Power}")??[]));
        if(args.Contains("--fit-cannon"))
        {
            Do(new SelectCannon(3));
            var form=s.Screen.Remodel!;
            Console.WriteLine($"Commission cannon {form.CannonId}: fee {form.Cost}, days {form.Days}; rooms "+string.Join(";",form.Rooms.Select((r,i)=>$"{i}:{r}")));
            uint goldBefore=gold.TreasuryGold, tickBefore=w.WorldTick;
            Do(new ConfirmRemodel());
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
            var h=w.Ships[fleet.ShipInstanceIds[3]];
            Need(h.CannonId==3,"real cannon installed");
            Console.WriteLine($"Cannon 3 installed t{tickBefore}->{w.WorldTick}, gold {goldBefore}->{gold.TreasuryGold}, crew {h.SailorCount}.");
        }
    }
    return;
}
bool balanced=args.Contains("--third-ship-refit");
Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(balanced?2:0));
foreach(int slot in balanced?new[]{17,24}:new[]{9,10,11,16,17})
{
    for(int i=0;i<4&&s.Screen.Remodel!.Rooms[slot]!=9;i++)Do(new RemodelAction(slot));
    Need(s.Screen.Remodel!.Rooms[slot]==9,"real refit compartment");
}
Do(new ConfirmRemodel());Do(new SelectShipSlot(-1));Do(new LeaveFacility());
Console.WriteLine("Per-hull deck supply/cargo/guns: "+string.Join(" | ",ships.Select(x=>$"{x.RoomTypes.Count(r=>r==9)}/{x.RoomTypes.Count(r=>r==10)}/{x.RoomTypes.Count(r=>r==8)}")));
Need(ships.Sum(x=>x.RoomTypes.Count(r=>r==9))==(balanced?11:14),"supply rooms");

Do(new EnterFacility(3));
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
if(s.Pending.Screen==ScreenId.TownSceneView){Do(new EnterFacility(3));if(s.Pending.MsgId==54)Yes();}
if(args.Contains("--survey-route"))
{
    Do(new SelectPierMenu(3));
    Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,7));
    var panel=s.Screen.Panel as RecommendPanel;
    Console.WriteLine($"Basra survey threshold {panel?.Threshold}, candidates "+string.Join(",",panel?.Candidates.Select(x=>$"{x.PersonId}/{x.Value}")??[]));
    Need(panel!=null,"public survey panel");
    int index=Array.FindIndex(panel!.Candidates.ToArray(),x=>x.PersonId==35);
    Need(index>=0,"Hashim is actually qualified");
    Do(new PanelOp(PanelOpKind.Pick,index));Do(new DeckOp(DeckOpKind.Leave));
    Need(w.FlagshipCabinPersonIds[7]==35&&w.FlagshipCabinPersonIds[14]==5,"survey and captain posts");
    Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    Do(new SelectPierMenu(0));Do(new SelectDepartMenu(1));
    Do(new OpenRouteMapTownInfo(41));if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null)Do(new PickRouteMapOverlap(0));
    Do(new ConfirmAutoSailMove());
    for(int i=0;i<1800&&fleet.CurrentTownId!=41;i++)
    {
        Do(new SailStep(1));
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            if(s.Pending.Text?.Contains("荷姆")==true)Yes();
            else if(s.Pending.MsgId==99||s.Pending.MsgId is >=70 and <=76)Answer(false);
            else Need(false,"unexpected auto sail prompt");
        }
    }
    Need(fleet.CurrentTownId==41&&(fleet.NavigationFlags&8)==0,"auto named Hormuz berth");
    Log("Hashim survey auto to Hormuz");
    Console.WriteLine($"At berth E38={s.PlayedEvents.Contains(38)} item189={Have(189)}");
    return;
}
}
Hop(41,"荷姆",new[]{(25928,7112),(26200,7112),(26264,7000)},fromPier:true,radius:12);
Need(s.PlayedEvents.Contains(38)&&Have(189),"Hormuz E38");
Log("Hormuz E38 #189");
Hop(40,"馬斯喀特",new[]{(26344,7176),(26520,7368)});
Hop(43,"哥亞",new[]{(26744,7400),(28248,8424)});
Do(new EnterFacility(3));
Need(s.PlayedEvents.Contains(243),"Goa E243");Log("Goa E243");
if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
Invest(7,new[]{(0,20),(1,20),(1,16)});
Hop(42,"卡利亥特",new[]{(28248,8728),(28440,8853)});
Invest(6,new[]{(0,20),(1,15)});
Need(s.PlayedEvents.Contains(100),"Calicut E100");Log("Calicut E100");

Hop(44,"錫蘭",new[]{(28456,9144),(28856,9256)});
Hop(78,"馬德拉斯",new[]{(28728,9144),(28968,8728),(28936,8504)});
Hop(79,"馬斯利巴丹",new[]{(29160,8200),(29160,8136)});
Need(s.PlayedEvents.Contains(102),"Masulipatnam E102");
if(s.Pending.Screen==ScreenId.PlazaMenu)Do(new LeaveFacility());
Hop(45,"加爾各答",new[]{(29672,7816),(29768,7592)});
Do(new EnterFacility(4));Need(s.PlayedEvents.Contains(197)&&s.Pending.Kind==PendingKind.Menu,"Calcutta E197");
Do(new ChooseMenuItem(2));Log("Calcutta E197");
if(!light||fleet.Fatigue>=30)
{
Do(new EnterFacility(8));Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(1));
while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
Do(new SelectInnMenu(2));
}
Hop(79,"馬斯利巴丹",new[]{(29672,7816),(29160,8136)});
Hop(78,"馬德拉斯",new[]{(29160,8200),(28936,8504)});
Do(new EnterFacility(8));Need(Have(167)&&s.PlayedEvents.Contains(198),"Madras grants #167");Log("Madras E198 #167");
if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
Hop(42,"卡利亥特",new[]{(28968,8728),(28728,9144),(28456,9144),(28440,8853)});
for(int i=0;i<2&&s.Pending.Screen==ScreenId.TownSceneView&&(!s.PlayedEvents.Contains(224)||!Have(184));i++)Do(new EnterFacility(11));
Need(s.PlayedEvents.Contains(224)&&s.PlayedEvents.Contains(118)&&Have(184),"Calicut E224 and #184");Log("Calicut E224 #184");
Hop(44,"錫蘭",new[]{(28456,9144),(28856,9256)});
Hop(80,"阿鎮",new[]{(28856,9384),(29160,9352),(30856,9352),(30792,9400)},maneuver:true);
if(neonEast)GetEmptyShares(80);
Hop(47,"麻六甲",new[]{(30856,9352),(31224,9720),(31320,9736)},maneuver:true);
Need(Have(167)&&Have(184)&&s.PlayedEvents.Contains(243),"Malacca opening goals");
Log("Malacca reached");
if(neonEast)GetEmptyShares(47);
if(args.Contains("--malacca-ruin")){Do(new EnterFacility(11));Console.WriteLine($"Malacca ruin14={w.RuinStates[14]}, #168={Have(168)}, area={gold.SeaAreaInfluence[4]}; "+string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text)));return;}
Console.WriteLine($"SEA at Malacca: {gold.SeaAreaInfluence[4]}; ports: "+string.Join(" | ",new[]{47,48,49,50,51,80,81,82,83,84,85,86,87,93}.Select(t=>$"{t}:{w.Towns[t].EconomyDev}/{w.Towns[t].MilitaryDev} shares "+string.Join(",",w.Towns[t].ForceShares.Where(x=>x.SharePercent>0).Select(x=>$"{x.ForceId}/{x.SharePercent}")))));
Hop(81,"吉阿丁",new[]{(31400,9832),(31720,10024),(31880,9960),(31944,8840)},maneuver:true);
int previous=gold.SeaAreaInfluence[4]; uint beforeTick=w.WorldTick, beforeGold=gold.TreasuryGold;
Do(new EnterFacility(11));
Console.WriteLine($"Gia Dinh #24={(w.RuinStates[24]&1)!=0}; SEA {previous}->{gold.SeaAreaInfluence[4]}, time {beforeTick}->{w.WorldTick}, cash {beforeGold}->{gold.TreasuryGold}, events {string.Join(",",s.PlayedEvents)}; {string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text))}");


if(neonEast)
{
    GetEmptyShares(81);
    Do(new EnterFacility(1));
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    Need(s.PlayedEvents.Contains(239)&&w.Persons[21].ForceId==w.PlayerForceId,"first Gia Dinh Charlie");
    Do(new OpenDeck());Put(7,21);Do(new DeckOp(DeckOpKind.Leave));
    Log("First Gia Dinh: Charlie at survey desk");
}
bool defer=args.Contains("--defer-saeki");
if(!defer)
{
    Hop(48,"汶萊",new[]{(32440,9656)},maneuver:true);
    Do(new EnterFacility(3));
    Need(s.PlayedEvents.Contains(154),"Brunei actual E154");
    Log("Brunei E154");
}
if(args.Contains("--fund-sea"))
{
    if(defer)Hop(50,"雅加達",new[]{(31880,9960),(31960,10680)},maneuver:true);
    else
    {
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
        if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
        GetEmptyShares(48);
        Hop(50,"雅加達",new[]{(32152,9688),(31880,9960),(31960,10680)},maneuver:true);
    }
    GetEmptyShares(50);
    if(neonEast)Invest(7,new[]{(1,20),(1,20),(1,20)});
    Log("Rich SEA: Brunei and Jakarta available stakes");
    if(args.Contains("--long-haul"))
    {
        uint when=w.WorldTick, cash=gold.TreasuryGold;
        Do(new EnterFacility(2));
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
        Do(new SelectShipyardMenu(3));
        foreach(var job in new[]{(1,new[]{16,18,22,23}),(2,new[]{17,24})})
        {
            Do(new SelectShipSlot(job.Item1));
            foreach(int slot in job.Item2)
            {
                for(int i=0;i<5&&s.Screen.Remodel!.Rooms[slot]!=9;i++)Do(new RemodelAction(slot));
                Need(s.Screen.Remodel!.Rooms[slot]==9,"supply refit");
            }
            Do(new ConfirmRemodel());
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        }
        Do(new SelectShipSlot(-1));Do(new LeaveFacility());
        Console.WriteLine($"Jakarta long-haul refit {when}->{w.WorldTick}; gold {cash}->{gold.TreasuryGold}; supply per ship "+string.Join(",",ships.Select(x=>x.RoomTypes.Count(r=>r==9))));
    }
    Hop(51,"巴鄰旁",new[]{(31864,10152),(31736,10104),(31608,10152)},maneuver:true);GetEmptyShares(51);
    if(neonEast)
    {
        if(defer&&gold.SeaAreaInfluence[4]<1000)
        {
            Hop(82,"漢傑魯馬辰",new[]{(31736,10104),(31864,10152),(32328,10440),(32696,10392)},maneuver:true);GetEmptyShares(82);
            if(gold.SeaAreaInfluence[4]<1000)
            {
                Hop(84,"泗水",new[]{(32728,10808),(32552,10840)},maneuver:true);GetEmptyShares(84);
                if(gold.SeaAreaInfluence[4]<1000)
                {
                    Hop(83,"馬加撒",new[]{(32728,10808),(32728,10744),(33256,10552)},maneuver:true);GetEmptyShares(83);
                }
            }
        }
        if(Try163IfReady())MughalEastMap();
        else Console.WriteLine($"First E163 reach attempt t{w.WorldTick}: SEA {gold.SeaAreaInfluence[4]}, E154={s.PlayedEvents.Contains(154)}.");
        return;
    }
    if(args.Contains("--turn-east"))
    {
        Hop(82,"漢傑魯馬辰",new[]{(31736,10104),(31864,10152),(32328,10440),(32696,10392)},maneuver:true);
        GetEmptyShares(82);Log("Banjarmasin");
        if(!args.Contains("--east-loop"))return;
        if(Try163IfReady()){MughalEastMap();return;}
        Hop(84,"泗水",new[]{(32728,10808),(32552,10840)},maneuver:true);GetEmptyShares(84);
        if(Try163IfReady()){MughalEastMap();return;}
        Hop(83,"馬加撒",new[]{(32728,10808),(32728,10744),(33256,10552)},maneuver:true);GetEmptyShares(83);
        if(Try163IfReady()){MughalEastMap();return;}
        Hop(93,"馬納多",new[]{(33096,10456),(33272,9784),(33888,9808)},maneuver:true);GetEmptyShares(93);
        if(Try163IfReady()){MughalEastMap();return;}
        Hop(48,"汶萊",new[]{(33496,9416),(32936,9112),(32440,9656)},maneuver:true);
        if(Try163IfReady()){MughalEastMap();return;}
        Hop(81,"吉阿丁",new[]{(31944,8840)},maneuver:true);GetEmptyShares(81);
        if(Try163IfReady()){MughalEastMap();return;}
        Console.WriteLine($"Eastern loop: SEA {gold.SeaAreaInfluence[4]}, E163={s.PlayedEvents.Contains(163)} t{w.WorldTick}.");
        return;
    }
    if(args.Contains("--reverse-jakarta"))
    {
        Hop(50,"雅加達",new[]{(31736,10104),(31864,10152),(31960,10680)},maneuver:true);
        Log("Palembang alternative to Jakarta");return;
    }
    Hop(47,"麻六甲",new[]{(31720,10024),(31400,9832),(31320,9736)},maneuver:true);GetEmptyShares(47);
    Hop(80,"阿鎮",new[]{(31224,9720),(30856,9352),(30792,9400)},maneuver:true);GetEmptyShares(80);
    Console.WriteLine($"Fortune branch: SEA {gold.SeaAreaInfluence[4]}, E163 {s.PlayedEvents.Contains(163)}, at t{w.WorldTick}.");
}


void MughalEastMap()
{
    if(!args.Contains("--malacca-map"))return;
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
    Need(s.Pending.Screen==ScreenId.TownSceneView,"E163, ready for Malacca");
    if(neonEast)AutoHop(47,"麻六甲");
    else
    {
        Need(fleet.CurrentTownId==48,"Brunei manual route");
        Hop(47,"麻六甲",new[]{(32152,9688),(31720,10024),(31400,9832),(31320,9736)},maneuver:true);
    }
    Console.WriteLine($"Malacca after E163: E94={s.PlayedEvents.Contains(94)}, t{w.WorldTick}, {s.Pending.Screen}.");
    Do(new EnterFacility(4));
    Console.WriteLine("Malacca tavern: "+string.Join("|",s.Pending.MenuOptions?.Select(m=>m.Text)??[]));
    var answer=s.Pending.MenuOptions?.SingleOrDefault(m=>m.Enabled&&m.Text.Contains("青蛙"));
    Need(answer!=null&&s.PlayedEvents.Contains(164),"E164 live, Frog choice");
    Do(new ChooseMenuItem(answer!.Index));
    Need(Have(168),"Frog granted #168");
    if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
    Do(new EnterFacility(11));
    int[] ruinsChoices=args.Contains("--short-ruins")?new[]{0,0,1,0,1,0,1,1}:new[]{0,0,1,0,0,0,0,1};
    for(int i=0;i<ruinsChoices.Length&&s.Pending.Screen==ScreenId.EventChoiceMenu;i++)
    {
        var pick=s.Pending.MenuOptions!.Single(o=>o.Enabled&&o.Index==ruinsChoices[i]);
        Console.WriteLine($"E169 step {i+1}: {pick.Text}; #185={Have(185)}");
        Do(new ChooseMenuItem(pick.Index));
    }
    Need(Have(185)&&s.PlayedEvents.Contains(169),"Malacca gives #185");
    Log("Malacca after E169 choices");
    Console.WriteLine($"First SEA material #185 at t{w.WorldTick}; #168={Have(168)}, ruin14={w.RuinStates[14]}, SEA {gold.SeaAreaInfluence[4]}, cash {gold.TreasuryGold}, E154={s.PlayedEvents.Contains(154)}.");
    if(args.Contains("--fund-2k"))
    {
        RollGrowth(47,8);
        if(args.Contains("--aceh-first-growth"))
        {
            AutoHop(80,"阿鎮");RollGrowth(80,12);
            var city=w.Towns[80];
            Console.WriteLine($"Aceh current eco/mil {city.EconomyDev}/{city.MilitaryDev}, pool {city.EconomyInvestAccum}/{city.MilitaryInvestAccum}");
            if(args.Contains("--aceh-second-cycle"))
            {
                RollGrowth(80,8);
                RollGrowth(80,14,commercial:true);
                AutoHop(47,"麻六甲");
                Console.WriteLine($"After return: SEA {gold.SeaAreaInfluence[4]}, t{w.WorldTick}, Malacca {w.Towns[47].EconomyDev}/{w.Towns[47].MilitaryDev}");
                if(args.Contains("--spice-harbors")&&gold.SeaAreaInfluence[4]<2000)
                {
                    AutoHop(83,"馬加撒");
                    Hop(53,"安勃那",new[]{(33208,10584),(33208,10792),(33512,10856),(34200,10424)},maneuver:true);
                    GetEmptyShares(53);
                    if(gold.SeaAreaInfluence[4]<2000)
                    {
                        Hop(52,"德爾納特",new[]{(34088,10296),(34088,9896),(34152,9848)},maneuver:true);
                        GetEmptyShares(52);
                    }
                }
                if(gold.SeaAreaInfluence[4]>=2000)
                {
                    Do(new EnterFacility(4));Need(s.PlayedEvents.Contains(229),"actual SEA E229");
                    if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                    AutoHop(81,"吉阿丁");Do(new EnterFacility(11));
                    Need(Have(178),"actual second SEA material #178");
                    Log("Gia Dinh #178");
                    if(args.Contains("--get-first-proof"))ClaimFirstProof();

                }
            }
        }
        else
        {
            Hop(51,"巴鄰旁",new[]{(31400,9832),(31720,10024),(31608,10152)},maneuver:true);RollGrowth(51,15);
        }
        Console.WriteLine($"Mid-game year report: tick {w.WorldTick}, SEA {gold.SeaAreaInfluence[4]}, cash {gold.TreasuryGold}, #185 {Have(185)} at {fleet.CurrentTownId}.");
        return;
    }
    if(!args.Contains("--gia-dinh-charlie"))return;
    Need(s.Pending.Screen==ScreenId.TownSceneView,"after E169 back in town");
    if(args.Contains("--malacca-prepare"))PrepareMalacca();
    GetEmptyShares(47);
    Hop(81,"吉阿丁",new[]{(31400,9832),(31720,10024),(31880,9960),(31944,8840)},maneuver:true);
    GetEmptyShares(81);
    Do(new EnterFacility(1));
    Console.WriteLine($"Gia Dinh E239={s.PlayedEvents.Contains(239)}, #21 force={w.Persons[21].ForceId}, t{w.WorldTick}; {s.Pending.Screen}.");
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,7));
    var candidates=s.Screen.Panel as RecommendPanel;
    Console.WriteLine($"Gia Dinh survey threshold {candidates?.Threshold}; "+string.Join(",",candidates?.Candidates.Select(x=>$"{x.PersonId}/{x.Value}")??[]));
    if(!args.Contains("--charlie-auto"))return;
    int index=Array.FindIndex(candidates!.Candidates.ToArray(),x=>x.PersonId==21);
    Need(index>=0,"Charlie legally qualifies");
    Do(new PanelOp(PanelOpKind.Pick,index));Do(new DeckOp(DeckOpKind.Leave));
    if(args.Contains("--hire-before-auto"))
    {
        uint before=gold.TreasuryGold, tt=w.WorldTick;
        Do(new EnterFacility(4));Do(new SelectTavernMenu(1));
        if(s.Pending.Kind==PendingKind.YesNo)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        Do(new SelectTavernMenu(2));Yes();
        for(int i=0;i<8&&s.Pending.Kind==PendingKind.YesNo;i++)Answer(s.Pending.MsgId!=99&&i<5);
        Need(s.Pending.Kind==PendingKind.CrewAlloc,"recruited and ready to allocate");
        int available=s.Pending.CrewTarget;
        var desired=available>=215?new[]{71,80,64}:new[]{available*71/215,available*80/215,available-available*71/215-available*80/215};
        for(int i=0;i<desired.Length;i++)Do(new AdjustCrewAlloc(i,desired[i]));
        Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
        Do(new SelectTavernMenu(4));
        Console.WriteLine($"Rich hires at Gia Dinh: t{tt}->{w.WorldTick}, net cost {(long)before-gold.TreasuryGold}, available {available}, deployed "+string.Join("/",ships.Select(x=>x.SailorCount)));
    }
    Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    Do(new SelectPierMenu(0));Do(new SelectDepartMenu(1));Do(new OpenRouteMapTownInfo(47));
    if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null)Do(new PickRouteMapOverlap(0));
    Console.WriteLine($"Charlie #{w.FlagshipCabinPersonIds[7]}, start route at t{w.WorldTick}; crew "+string.Join("/",ships.Select(x=>x.SailorCount)));
    Do(new ConfirmAutoSailMove());
    for(int i=0;i<1800&&fleet.CurrentTownId!=47;i++)
    {
        Do(new SailStep(1));
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            if(s.Pending.Text?.Contains("麻六甲")==true)Yes();
            else if(s.Pending.MsgId==99||s.Pending.MsgId is >=70 and <=76)Answer(false);
            else Need(false,"unexpected auto sail prompt");
        }
    }
    Console.WriteLine("After auto test: "+string.Join(" | ",s.DialogLog.TakeLast(13).Select(l=>l.Text))+$"; navigation {fleet.NavigationFlags}; position {fleet.PosX}/{fleet.PosY}; crew "+string.Join("/",ships.Select(x=>x.SailorCount))+"; hull stocks "+string.Join("|",ships.Select(x=>$"{x.Water}/{x.Food}")));
    Need(fleet.CurrentTownId==47&&(fleet.NavigationFlags&8)==0,"real auto-Malacca berth");
    Log("Charlie survey auto to Malacca");
}

void ClaimFirstProof()
{
    Do(new EnterFacility(3));
    Need(s.PlayedEvents.Contains(259)&&Have(159)&&!Have(196),"E259 actually turned both materials into #159");
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
    Log("Gia Dinh E259 #159");
    AutoHop(52,"德爾納特");
    Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
    for(int i=0;i<1500;i++)
    {
        var v=s.Screen.Ocean;
        Need(v!=null&&v.Water>0&&v.Food>0,"safe sight of the #196 search coast");
        var o=v!;
        var dx=o.FleetX-33992;var dy=o.FleetY-10264;
        if(dx*dx+dy*dy<=30*30)
        {
            Do(new OpenExplore());
            Need(s.AnswerYesNo(true).Accepted,"search decision");
            int found=-1;
            for(int j=0;s.Pending.Kind==PendingKind.EventDialog&&j<150;j++)
            {
                if(s.Screen.FoundItem!=null)found=s.Screen.FoundItem.ItemId;
                Need(s.Submit(new AdvanceDialog()).Accepted,"search dialogue");
            }
            Need(Have(196)&&found==196,"real first proof 196 and discovery screen");
            Console.WriteLine($"FIRST PROOF 196: t{w.WorldTick}, cash {gold.TreasuryGold}, pos {fleet.PosX}/{fleet.PosY}, E154={s.PlayedEvents.Contains(154)}");
            if(args.Contains("--continue-china"))ChinaAfterProof();
            return;
        }
        int h=(int)Math.Round(Math.Atan2(34018-o.FleetX,-(10262-o.FleetY))*128/Math.PI)&255;
        bool turn=Math.Abs(Signed(h-o.Heading))>=12;
        if(turn!=o.HalfSail)Do(new ToggleHalfSail(turn));
        int trim=turn?64:Math.Clamp(Signed(o.WindAngle-h)/2,-40,40)/4*4;
        int sail=Signed(o.SailAngle);
        if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
        Do(new SailStep(1,Heading:h));
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            if(s.Pending.MsgId==99||s.Pending.MsgId is >=70 and <=76)Answer(false);
            else Need(false,"unexpected prompt on proof approach");
        }
    }
    Need(false,"#196 search point not reached");
}

void ChinaAfterProof()
{
    Hop(52,"德爾納特",new[]{(34152,9848)},maneuver:true,atSea:true);
    Hop(56,"澳門",new[]{(33496,9416),(33448,8696),(33208,8488),(33272,8392),(32888,7576),(32680,7544)},maneuver:true,maxTicks:4600);
    if(s.Pending.Screen!=ScreenId.EventChoiceMenu&&!s.PlayedEvents.Contains(93)&&s.Pending.Screen==ScreenId.TownSceneView)
    {
        Do(new EnterFacility(1));if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    }
    if(s.Pending.Screen==ScreenId.EventChoiceMenu)
    {
        var reply=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled&&x.Text.Contains("兩邊都不是"));
        Need(reply!=null,"actual E93 koan");
        Do(new ChooseMenuItem(reply!.Index));
    }
    Need(Have(170)&&s.PlayedEvents.Contains(93),"Quanzhou #170");
    Console.WriteLine($"East coast #170 t{w.WorldTick}, E154={s.PlayedEvents.Contains(154)}, E27={s.PlayedEvents.Contains(27)}, treasury {gold.TreasuryGold}.");
    if(!args.Contains("--gyeongseong"))return;
    if(s.Pending.Screen==ScreenId.PlazaMenu)Do(new LeaveFacility());
    if(fleet.Fatigue>=45)
    {
        Do(new EnterFacility(8));Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(1));
        while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
        Do(new SelectInnMenu(2));Log("Macau recovered");
    }
    Hop(55,"泉州",new[]{(32888,7576),(33288,7288),(33320,7176)},maneuver:true,maxTicks:4400);
    Hop(54,"杭州",new[]{(33656,6808),(33656,6600),(33560,6600),(33480,6632)},maneuver:true,maxTicks:4400);
    Hop(57,"京城",new[]{(33624,6552),(33944,6104),(34056,6008)},maneuver:true,maxTicks:4400);
    Do(new EnterFacility(11));
    foreach(var pick in new[]{(0,"戰"),(2,"人"),(1,"行"),(1,"靜")})
    {
        Need(s.Pending.MenuOptions?.Any(x=>x.Index==pick.Item1&&x.Enabled&&x.Text.Contains(pick.Item2))==true,"E162 riddle");
        Do(new ChooseMenuItem(pick.Item1));
    }
    Need(Have(186),"Gyeongseong #186");Log("East material #186");
    Do(new EnterFacility(5));Do(new SelectGuildMenu(0));
    Console.WriteLine($"Seoul #169 held {Have(169)} flags {w.Items[169].Flags} home {w.Items[169].HomeTownId}; actual Guild items: "+string.Join(",",s.Pending.ItemIds??[]));
    if(s.Pending.ItemIds?.Contains(169)==true)
    {
        Do(new SelectItemSlot(169));Do(new ConfirmItemInfo());
        var cash=gold.TreasuryGold;Yes();Need(Have(169),"Gyeongseong bought #169");
        Console.WriteLine($"East route bought #169 t{w.WorldTick}, price {cash-gold.TreasuryGold}, E154={s.PlayedEvents.Contains(154)}, E27={s.PlayedEvents.Contains(27)}.");
    }
    else
    {
        var slots=WorldRequests.Slots(w);
        var reserved=slots.Take(WorldRequests.PoolCount).Select((x,i)=>(x,i)).Where(v=>v.x.IssuerTownId==57).ToArray();
        Console.WriteLine("Seoul request pool: "+string.Join("|",reserved.Select(v=>$"{v.i}:{v.x.Kind}/{v.x.ItemId}")));
        int idx=Array.FindIndex(reserved,x=>x.x.Kind==7&&x.x.ItemId==169);
        Need(idx>=0,"#169 reserved by actual transport offer");
        Do(new CancelItemSelect());Do(new SelectGuildMenu(3));
        Do(new ChooseMenuItem(idx));
        Need(s.Screen.Panel is RequestInfoPanel ask&&ask.Info.Kind==7&&ask.Info.PoolIndex==reserved[idx].i,"actual #169 request detail");
        Console.WriteLine(((RequestInfoPanel)s.Screen.Panel!).Info.Description);
        uint tick=w.WorldTick; Do(new ChooseMenuItem(0));Yes();
        Need(Have(169)&&tick==w.WorldTick,"accepted #169 delivery without waiting");
        Console.WriteLine($"Gyeongseong borrowed #169 for delivery t{w.WorldTick}, E154={s.PlayedEvents.Contains(154)}");
    }
    if(s.Pending.Screen==ScreenId.ItemSelectView)Do(new CancelItemSelect());
    if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
    Hop(54,"杭州",new[]{(33944,6104),(33624,6552),(33480,6632)},maneuver:true,maxTicks:4400);
    Do(new EnterFacility(11));Need((w.RuinStates[16]&1)!=0,"Hangzhou ruins after #169");
    Log("Hangzhou #16, setup for further East material");
    if(args.Contains("--west-backup")){WestAfterProof();return;}
    if(args.Contains("--hangzhou-finance"))
    {
        Console.WriteLine($"East starting influence {gold.SeaAreaInfluence[5]}, town 54 E/M {w.Towns[54].EconomyDev}/{w.Towns[54].MilitaryDev}");
        GetEmptyShares(54);
        Console.WriteLine($"Hangzhou holdings {w.Towns[54].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>(int)x.SharePercent)}%; East {gold.SeaAreaInfluence[5]} t{w.WorldTick}.");
        if(args.Contains("--hangzhou-war-deck"))WarDeck54();
        if(args.Contains("--live-saeki"))LiveSaeki();
    }

}

void WestAfterProof()
{
    void RestoreEnergy()
    {
        if(fleet.Fatigue<36)return;
        Do(new EnterFacility(8)); Do(new SelectInnMenu(1)); Do(new SelectInnDaysMenu(1));
        while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
        Do(new SelectInnMenu(2));Log($"Rest at {fleet.CurrentTownId}");
    }
    void WestHop(int id,string name,(int X,int Y)[] points)
    {
        RestoreEnergy();
        Hop(id,name,points,maneuver:true,maxTicks:4700);
    }
    if(args.Contains("--combine-east-africa"))
    {
        Need(fleet.CurrentTownId==42&&Have(196)&&Have(197),"full bridge entered from actual Calicut with East and SEA proofs");
        Log("COMBINE starts Africa with both true proofs");
    }
    else
    {
    WestHop(55,"泉州",new[]{(33560,6600),(33656,6600),(33656,6808),(33320,7176)});
    WestHop(56,"澳門",new[]{(33288,7288),(32888,7576),(32680,7544)});
    WestHop(81,"吉阿丁",new[]{(32120,8840),(31944,8840)});
    AutoHop(47,"麻六甲");
    WestHop(80,"阿鎮",new[]{(31224,9720),(30856,9352),(30792,9400)});
    WestHop(44,"錫蘭",new[]{(30856,9352),(29160,9352),(28856,9384),(28856,9256)});
    WestHop(42,"卡利亥特",new[]{(28456,9144),(28440,8853)});
    }
    WestHop(37,"摩加迪休",new[]{(25928,8536),(25832,8856),(25176,9800),(25016,9800)});
    FundAfrica(37);
    if(args.Contains("--early-africa-2k"))GrowProofPort(37,34);
    WestHop(36,"莫三比克",new[]{(24552,11640)});
    FundAfrica(36);
    if(args.Contains("--early-africa-2k"))GrowProofPort(36,28);
    WestHop(34,"索法拉",new[]{(24584,11864),(24016,12792),(23912,12784),(23896,12744)});
    FundAfrica(34);
    Do(new EnterFacility(5));Do(new SelectGuildMenu(0));
    Console.WriteLine($"Sofala #166 home {w.Items[166].HomeTownId} flags {w.Items[166].Flags}; shop " + string.Join(",",s.Pending.ItemIds??[]));
    if(s.Pending.ItemIds?.Contains(166)==true)
    {
        Do(new SelectItemSlot(166));Do(new ConfirmItemInfo()); var cash=gold.TreasuryGold;
        Yes();Need(Have(166),"bought #166 at Sofala");
        Console.WriteLine($"Sofala bought #166: t{w.WorldTick}, cash {cash-gold.TreasuryGold}");
    }
    if(s.Pending.Screen==ScreenId.ItemSelectView)Do(new CancelItemSelect());
    if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
    if(Have(166))Do(new EnterFacility(9));
    Need(Have(196)&&(args.Contains("--combine-east-africa")?Have(197):Have(186)&&Have(169)),"carried East and SEA milestones into Africa");
    Console.WriteLine($"WEST CHECKPOINT t{w.WorldTick}: #166 {Have(166)}, ruin 11 {w.RuinStates[11]}, E154 {s.PlayedEvents.Contains(154)}");
    if(!args.Contains("--west-saint-george"))return;
    Need(Have(166)&&(w.RuinStates[11]&1)!=0,"Sofala checkpoint");
    WestHop(35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)});
    FundAfrica(35);
    WestHop(33,"盧安達",new[]{(21960,13832),(21160,11960),(21448,11064)});
    FundAfrica(33);
    if(args.Contains("--early-africa-2k")){
        GrowProofPort(33,36);
        if(!s.PlayedEvents.Contains(189)&&gold.SeaAreaInfluence[2]>=1000)
        {
            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(false);
            if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
        }
    }
    WestHop(73,"聖多美",new[]{(20744,9976)});
    FundAfrica(73);
    if(args.Contains("--combine-east-africa")&&!s.PlayedEvents.Contains(189))
    {
        GrowProofPort(73,12);
        if(gold.SeaAreaInfluence[2]>=1000)
        {
            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(false);
            if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
            Console.WriteLine($"COMBINED Africa E189 {s.PlayedEvents.Contains(189)} influence {gold.SeaAreaInfluence[2]} t{w.WorldTick}");
        }
    }
    WestHop(29,"聖喬治",new[]{(20440,9304)});
    FundAfrica(29);
    if(args.Contains("--fund-africa")&&s.PlayedEvents.Contains(189))
    {
        Do(new EnterFacility(5));
        if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
        if(s.Pending.Screen==ScreenId.TownSceneView&&!s.PlayedEvents.Contains(191))Do(new EnterFacility(0));
        foreach(var phrase in new[]{"深夜的薔薇","將薔薇整朵摘下","水牛仰望著候鳥"})
        {
            if(s.Pending.Screen!=ScreenId.EventChoiceMenu)break;
            var option=s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text.Contains(phrase));
            Do(new ChooseMenuItem(option.Index));
        }
        Console.WriteLine($"AFRICA CHAIN t{w.WorldTick}: inf {gold.SeaAreaInfluence[2]}, E189 {s.PlayedEvents.Contains(189)}, E190 {s.PlayedEvents.Contains(190)}, E191 {s.PlayedEvents.Contains(191)}, E154 {s.PlayedEvents.Contains(154)}.");
        Need(s.PlayedEvents.Contains(190)&&s.PlayedEvents.Contains(191),"Africa guild and plaza chain");
        if(args.Contains("--fund-africa-mask"))
        {
            if(s.Pending.Screen==ScreenId.PlazaMenu)Do(new LeaveFacility());
            WestHop(72,"希拉雷奧湟",new[]{(19864,9560),(19016,9560),(18488,9160),(18488,8968)});
            WestHop(32,"綠角",new[]{(18136,8856),(18056,8376)});
            WestHop(31,"拉斯帕馬斯",new[]{(18056,7824),(17792,7560),(18056,7288),(17792,7024),(18056,6824),(18152,6824)});
            WestHop(13,"塞爾維亞",new[]{(19304,5976)});
            Do(new EnterFacility(1));if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
            Need(s.PlayedEvents.Contains(192),"Seville market E192");
            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(false);
            if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
            if(!s.PlayedEvents.Contains(193))
            {
                Do(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
            }
            Do(new EnterFacility(1));if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
            Console.WriteLine($"MASK SEVILLE t{w.WorldTick}: E192 {s.PlayedEvents.Contains(192)}, E193 {s.PlayedEvents.Contains(193)}, E194 {s.PlayedEvents.Contains(194)}, E195 {s.PlayedEvents.Contains(195)}.");
            Need(s.PlayedEvents.Contains(195),"Seville mask acquired");
            WestHop(31,"拉斯帕馬斯",new[]{(18152,6824)});
            WestHop(32,"綠角",new[]{(18056,6824),(17792,7024),(18056,7288),(17792,7560),(18056,7824),(18056,8376)});
            WestHop(72,"希拉雷奧湟",new[]{(18136,8856),(18488,8968)});
            WestHop(29,"聖喬治",new[]{(18488,9160),(19016,9560),(19864,9560),(20440,9304)});
            Do(new EnterFacility(5));if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
            Need(s.PlayedEvents.Contains(196)&&Have(165),"Saint George mask returned and #165 received");
            Do(new EnterFacility(11));if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
            Console.WriteLine($"MASK SAINT GEORGE t{w.WorldTick}: E196 {s.PlayedEvents.Contains(196)}, #165 {Have(165)}, ruin10 {w.RuinStates[10]}, #176 {Have(176)}, E117 {s.PlayedEvents.Contains(117)}.");
            Need(Have(176),"Africa first material obtained");
            if(args.Contains("--fund-africa-proof"))
            {
                if(!args.Contains("--early-africa-2k"))GrowProofPort(29,22);
                if(args.Contains("--africa-escort"))ArmAfricaEscort();
                WestHop(73,"聖多美",new[]{(20744,9976)});GrowProofPort(73,24);
                if(args.Contains("--combine-east-africa"))WestHop(33,"盧安達",new[]{(20368,10304),(20880,11048),(21448,11064)});else WestHop(33,"盧安達",new[]{(21448,11064)});GrowProofPort(33,36);
                TriggerAfricaGate();
                if(args.Contains("--africa-escort")||args.Contains("--combine-east-africa")&&w.Towns[35].ForceShares.Any(f=>f.ForceId==w.PlayerForceId&&f.SharePercent>0))AutoHop(35,"開普敦");
                else if(args.Contains("--combine-east-africa"))
                {
                    Do(new OpenCrewAlloc()); var pane=s.Screen.CrewAlloc!;
                    var desired=pane.Rows.Select((r,i)=>Math.Min(r.Count,Math.Min(i==0?90:84,r.Capacity))).ToArray();
                    foreach(var a in pane.StepsTo(desired))Do(a);
                    Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                    Console.WriteLine("COMBINED cruise required crew "+string.Join("/",desired));
                    Hop(35,"開普敦",new[]{(21160,11960),(21592,12560),(21424,12640),(21960,13832),(22088,13832)},maneuver:true,radius:3,maxTicks:7200);
                }
                else WestHop(35,"開普敦",new[]{(21160,11960),(21960,13832),(22088,13832)});
                GrowProofPort(35,30);
                TriggerAfricaGate();
                Console.WriteLine($"CAPE pre-Sofala E124 {s.PlayedEvents.Contains(124)}; auto candidates {string.Join("/",w.FlagshipCabinPersonIds)}; Cape/Sofala shares {string.Join(";",new[]{35,34}.Select(i=>string.Join(",",w.Towns[i].ForceShares.Select(f=>$"{f.ForceId}:{f.SharePercent}"))))}"); RestoreEnergy(); Hop(34,"索法拉",new[]{(22080,14070),(22400,14150),(23048,13816),(23768,13112),(23912,12784),(23896,12744)},maneuver:true,maxTicks:6500);
                if(!s.PlayedEvents.Contains(124))
                {
                    WestHop(36,"莫三比克",new[]{(23912,12784),(24016,12792),(24584,11864),(24552,11640)});
                    GrowProofPort(36,36);
                    TriggerAfricaGate();
                    WestHop(34,"索法拉",new[]{(24584,11864),(24016,12792),(23912,12784),(23896,12744)});
                }
                Need(s.PlayedEvents.Contains(124),"current Africa 2000 E124");
                Do(new EnterFacility(9));Need(Have(183),"Sofala E221 #183");
                if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
                Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(false);
                if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                Need(Have(157)&&s.PlayedEvents.Contains(257),"Africa chart #157");
                Console.WriteLine($"AFRICA MAP t{w.WorldTick}, E221 {s.PlayedEvents.Contains(221)}, E257 {s.PlayedEvents.Contains(257)}, #157 {Have(157)}.");
                WestHop(35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)});
                if(args.Contains("--combine-east-africa"))
                    Hop(33,"盧安達",new[]{(21960,13832),(21424,12640),(21592,12560),(21160,11960),(21344,11080),(21448,11064)},maneuver:true,radius:3,maxTicks:7200);
                else WestHop(33,"盧安達",new[]{(21960,13832),(21160,11960),(21448,11064)});
                WestHop(73,"聖多美",new[]{(20744,9976)});
                WestHop(29,"聖喬治",new[]{(20440,9304)});
                WestHop(72,"希拉雷奧湟",new[]{(19864,9560),(19016,9560),(18488,9160),(18488,8968)});
                Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
                Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
                for(int n=0;n<1500;n++)
                {
                    var o=s.Screen.Ocean!;Need(o!=null&&o.Water>0&&o.Food>0,"African map coastal approach");
                    int dx=o!.FleetX-18408,dy=o.FleetY-8872;
                    if(dx*dx+dy*dy<=28*28)
                    {
                        Do(new OpenExplore());Need(s.AnswerYesNo(true).Accepted,"search Africa");
                        int found=-1;
                        for(int j=0;s.Pending.Kind==PendingKind.EventDialog&&j<150;j++)
                        {
                            if(s.Screen.FoundItem!=null)found=s.Screen.FoundItem.ItemId;
                            Need(s.Submit(new AdvanceDialog()).Accepted,"Africa search dialogue");
                        }
                        Need(Have(194)&&Have(196)&&(!args.Contains("--combine-east-africa")||Have(197))&&found==194,"Africa true proof and other true proofs retained");
                        Need(Have(196),"retained Southeast Asia proof");
                        Console.WriteLine($"AFRICA TRUE PROOF #194 t{w.WorldTick}, FoundItem {found}, owned 194={Have(194)} 196={Have(196)} 197={Have(197)}, inf {gold.SeaAreaInfluence[2]}, E154 {s.PlayedEvents.Contains(154)}");
                        if(args.Contains("--north-after-three"))NorthAfterThree();
                        return;
                    }
                    if(n%90==0)Console.WriteLine($"AFRICA SEARCH t{w.WorldTick}, {o.FleetX}/{o.FleetY}, d2={dx*dx+dy*dy}");
                    bool northern=o.FleetX<18420||o.FleetY<8945;
                    int h=(int)Math.Round(Math.Atan2(18408-o.FleetX,-((northern?8896:8975)-o.FleetY))*128/Math.PI)&255;
                    bool turn=Math.Abs(Signed(h-o.Heading))>=12;
                    if(o.HalfSail!=turn)Do(new ToggleHalfSail(turn));
                    int trim=turn?64:Math.Clamp(Signed(o.WindAngle-h)/2,-40,40)/4*4,sail=Signed(o.SailAngle);
                    if(trim!=sail)Do(new TurnSail(sail>trim?-4:4));
                    Do(new SailStep(1,Heading:h));
                    while(s.Pending.Kind==PendingKind.YesNo)Answer(false);
                }
                Need(false,"Africa coastal search timed out");
            }
            return;
        }
        if(!args.Contains("--west-alexandria"))return;
        if(s.Pending.Screen==ScreenId.PlazaMenu)Do(new LeaveFacility());
    }
    Do(new EnterFacility(11));
    Console.WriteLine($"Saint George: t{w.WorldTick}, #176 {Have(176)}, #165 {Have(165)}, E107 {s.PlayedEvents.Contains(107)}, E117 {s.PlayedEvents.Contains(117)}, Africa {gold.SeaAreaInfluence[2]}; "+string.Join("|",s.DialogLog.TakeLast(5).Select(x=>x.Text)));
    if(!args.Contains("--west-alexandria"))return;
    WestHop(72,"希拉雷奧湟",new[]{(19864,9560),(19016,9560),(18488,9160),(18488,8968)});
    WestHop(32,"綠角",new[]{(18136,8856),(18056,8376)});
    WestHop(31,"拉斯帕馬斯",new[]{(18056,7824),(17792,7560),(18056,7288),(17792,7024),(18056,6824),(18152,6824)});
    WestHop(13,"塞爾維亞",new[]{(19304,5976)});
    WestHop(12,"休達",new[]{(19248,6016),(19336,6016),(19384,6040)});
    WestHop(27,"阿爾及爾",new[]{(20328,5896)});
    PrepAlex();
    WestHop(28,"突尼斯",new[]{(20456,5800),(21160,5784),(21144,5880)});
    WestHop(17,"西拉庫薩",new[]{(21320,5848),(21656,5976),(21736,5880),(21704,5880)});
    WestHop(20,"克里特",new[]{(22360,6008),(22648,5976),(22808,6056)});
    WestHop(25,"亞力山卓",new[]{(22872,6008),(23448,6472)});
    PrepAlex();
    Do(new EnterFacility(9));
    foreach(string want in new[]{"三個全都明白","2","8","34"})
    {
        var opt=s.Pending.MenuOptions?.Where(x=>x.Enabled&&x.Text.Normalize(System.Text.NormalizationForm.FormKC).Contains(want,StringComparison.Ordinal)).ToArray();
        Need(s.Pending.Screen==ScreenId.EventChoiceMenu&&opt?.Length==1,$"Alexandria answer {want}");
        Do(new ChooseMenuItem(opt![0].Index));
    }
    Need(w.Persons[37].ForceId==w.PlayerForceId&&Have(175)&&s.PlayedEvents.Contains(254),"Alexandria #37/#175");
    Log("Alexandria #37 and #175; #166 held for Indian Ocean");
    if(args.Contains("--west-london"))
    {
        WestHop(17,"西拉庫薩",new[]{(23368,6336),(23160,6280),(21864,6280),(21768,6144),(21736,5880),(21704,5880)});
        WestHop(28,"突尼斯",new[]{(21736,5880),(21656,5976),(21320,5848),(21144,5880)});
        WestHop(27,"阿爾及爾",new[]{(21160,5784),(20456,5800),(20328,5896)});
        WestHop(12,"休達",new[]{(19384,6040)});
        WestHop(11,"里斯本",new[]{(18952,5912),(18952,5800),(19016,5752)});
        WestHop(4,"南特",new[]{(18888,5768),(18888,5144),(19864,4936)});
        if(args.Contains("--north-map"))NorthFund(4);
        WestHop(0,"倫敦",new[]{(19448,4696),(19448,4488),(19768,4456),(20056,4408),(20216,4280),(20136,4280)});
        Do(new EnterFacility(11));
        Console.WriteLine($"London: E115 {s.PlayedEvents.Contains(115)}, #174 {Have(174)}, #162 home {w.Items[162].HomeTownId}/flags {w.Items[162].Flags}; " + string.Join("|",s.DialogLog.TakeLast(5).Select(x=>x.Text)));
        if(args.Contains("--west-atlantic")&&!args.Contains("--north-map"))
        {
            WestHop(1,"布利斯特",new[]{(20216,4280),(20056,4408),(19352,4472),(19352,4296),(19624,4312)});
            RestoreEnergy();
            Hop(61,"哈瓦那",new[]{(19352,4296),(16880,5688),(16816,5680),(11560,7160),(11288,7160),(10856,7416)},maneuver:true,maxTicks:8400,azores:true);
            Log("Atlantic crossing to Havana: retains #196/#186/#166/#175");
            WestHop(65,"委拉克路斯",new[]{(10536,7352),(10104,7368),(9304,7832)});
            Do(new EnterFacility(11));
            Console.WriteLine($"Veracruz: E121 {s.PlayedEvents.Contains(121)}, #187 {Have(187)}, #173 home {w.Items[173].HomeTownId}/flags {w.Items[173].Flags}; " + string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text)));
        }

    }
    void NorthFund(int id){
        var before=w.WorldTick;var cash=gold.TreasuryGold;
        GetEmptyShares(id);
        Console.WriteLine($"NORTH BUY {id}: t{before}->{w.WorldTick} net {(long)cash-gold.TreasuryGold} North={gold.SeaAreaInfluence[0]}");
    }
    void Guild(int eventNo){
      for(int j=0;j<3&&!s.PlayedEvents.Contains(eventNo);j++){
       Do(new EnterFacility(5));
       if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
       Console.WriteLine($"North guild #{eventNo} t{w.WorldTick} played={s.PlayedEvents.Contains(eventNo)} screen={s.Pending.Screen} dialog="+string.Join(";",s.DialogLog.TakeLast(3).Select(x=>x.Text)));
      }
      Need(s.PlayedEvents.Contains(eventNo),"North guild #"+eventNo);
    }
    if(args.Contains("--north-map"))NorthFromLondon();
    void NorthAfterThree()
    {
        Need(Have(194)&&Have(196)&&Have(197)&&s.Screen.Ocean!=null,"same ocean world from three genuine proofs");
        Hop(32,"綠角",new[]{(18136,8856),(18056,8376)},maneuver:true,atSea:true,maxTicks:5000);
        WestHop(31,"拉斯帕馬斯",new[]{(18056,7824),(17792,7560),(18056,7288),(17792,7024),(18056,6824),(18152,6824)});
        WestHop(13,"塞爾維亞",new[]{(19304,5976)});
        WestHop(12,"休達",new[]{(19248,6016),(19336,6016),(19384,6040)});
        WestHop(11,"里斯本",new[]{(18952,5912),(18952,5800),(19016,5752)});
        WestHop(4,"南特",new[]{(18888,5768),(18888,5144),(19864,4936)});NorthFund(4);
        RollGrowth(4,24,true,0,1250);
        if(gold.SeaAreaInfluence[0]<1250)RollGrowth(4,24,false,0,1250);
        WestHop(0,"倫敦",new[]{(19448,4696),(19448,4488),(19768,4456),(20056,4408),(20216,4280),(20136,4280)});
        Console.WriteLine($"NORTH FROM THREE t{w.WorldTick} 194/196/197 {Have(194)}/{Have(196)}/{Have(197)}");NorthFromLondon();
    }
    void NorthFromLondon(){

    void GrowNorthOwned(int port,int budget)
    {
        var share=w.Towns[port].ForceShares.Where(f=>f.ForceId==w.PlayerForceId).Sum(f=>(int)f.SharePercent);
        Console.WriteLine($"NORTH LIVE port {port}, own {share}, E/M {w.Towns[port].EconomyDev}/{w.Towns[port].MilitaryDev}, North {gold.SeaAreaInfluence[0]}.");
        if(share<10||gold.SeaAreaInfluence[0]>=2000)return;
        RollGrowth(port,budget,true,0,2000);
        if(gold.SeaAreaInfluence[0]<2000)RollGrowth(port,budget,false,0,2000);
    }
    NorthFund(0);
    WestHop(3,"布魯日",new[]{(20216,4280),(20248,4312)}); NorthFund(3);if(args.Contains("--north-after-three"))GrowNorthOwned(3,32);
WestHop(2,"阿姆斯特丹",new[]{(20472,3992),(20712,3992),(20712,4088),(20680,4120)}); NorthFund(2);if(args.Contains("--north-after-three"))GrowNorthOwned(2,32);
WestHop(5,"漢堡",new[]{(20712,4088),(20712,3992),(20936,3992),(21016,4056)}); NorthFund(5);
    Console.WriteLine($"E170 before Hamburg {s.PlayedEvents.Contains(170)}");
    if(!s.PlayedEvents.Contains(170)){
        if(args.Contains("--north-after-three")&&gold.SeaAreaInfluence[0]<1000&&w.Towns[5].ForceShares.Any(f=>f.ForceId==w.PlayerForceId&&f.SharePercent>0))RollGrowth(5,35,true,0,1000);
        Do(new EnterFacility(0));
        if(s.Pending.Screen==ScreenId.PlazaMenu)Do(new LeaveFacility());
    }
    Need(s.PlayedEvents.Contains(170),"open E170");
    Guild(171);
    WestHop(2,"阿姆斯特丹",new[]{(20936,3992),(20712,3992),(20712,4088),(20680,4120)}); Guild(173);
WestHop(7,"斯德哥爾摩",new[]{(20696,4104),(20920,3608),(21192,3544),(21400,3784),(21400,3800),(21416,3816),(21416,3832),(21496,3912),(21704,3912),(21944,3656),(22072,3432)}); Guild(175);
WestHop(0,"倫敦",new[]{(21832,3800),(21592,3944),(21416,3848),(21416,3832),(21416,3816),(21400,3800),(21400,3784),(21144,3528),(20840,3688),(20168,4264),(20152,4280),(20136,4280)}); Guild(177);
WestHop(5,"漢堡",new[]{(20472,3992),(20936,3992),(21016,4056)}); Guild(179); Need(Have(162),"north map received");
WestHop(0,"倫敦",new[]{(20936,3992),(20472,3992),(20136,4280)}); Do(new EnterFacility(11));Need(Have(174),"London material after #162"); Log("London #174 after north map #162");

    if(args.Contains("--north-proof")||args.Contains("--north-after-three"))
    {
        void FundGrowth(int town,int rounds)
        {
            NorthFund(town);
            if(args.Contains("--north-after-three")){GrowNorthOwned(town,Math.Max(20,rounds));return;}
            if(gold.SeaAreaInfluence[0]>=2000)return;
            Do(new EnterFacility(1));Need(s.Pending.Screen==ScreenId.TradeMenu,"North commercial screen");
            long outlay=0;uint tick=w.WorldTick;
            for(int i=0;i<rounds&&gold.SeaAreaInfluence[0]<2000;i++)
            {
                Do(new SelectTradeMenu(1));
                Need(s.Pending.Kind==PendingKind.Amount,"North investment decision");
                var amount=s.Pending.MaxAmount;Do(new CommercialInvest(amount));outlay+=amount;
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
            }
            if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
            Console.WriteLine($"NORTH GROWTH {town} t{tick}->{w.WorldTick} spent {outlay}, North {gold.SeaAreaInfluence[0]}");
        }
        WestHop(8,"奧斯陸",new[]{(20152,4280),(20168,4264),(21176,3432),(21176,3416)}); FundGrowth(8,10);
        WestHop(9,"哥本哈根",new[]{(21176,3432),(21368,3752),(21400,3784),(21400,3800),(21416,3816),(21416,3832),(21416,3864),(21400,3880)}); FundGrowth(9,10);
        WestHop(7,"斯德哥爾摩",new[]{(21416,3896),(21704,3912),(21944,3656),(22072,3432)}); FundGrowth(7,8);
        Do(new EnterFacility(10));
        Console.WriteLine($"Stockholm site #3 {w.RuinStates[3]}, E123/218 {s.PlayedEvents.Contains(123)}/{s.PlayedEvents.Contains(218)}, screen {s.Pending.Screen} texts "+string.Join("|",s.DialogLog.TakeLast(5).Select(x=>x.Text)));
        if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
        if(gold.SeaAreaInfluence[0]<2000)
        {
            WestHop(6,"盧比克",new[]{(21832,3800),(21592,3944),(21464,3912),(21336,3944),(21256,3976),(21240,3992)}); FundGrowth(6,8);
            WestHop(7,"斯德哥爾摩",new[]{(21256,3976),(21448,3912),(21704,3912),(21944,3656),(22072,3432)});
        }
        if(gold.SeaAreaInfluence[0]<2000)
        {
            WestHop(10,"里加",new[]{(22536,3416),(22632,3640),(22648,3656)}); FundGrowth(10,8);
            WestHop(7,"斯德哥爾摩",new[]{(22632,3640),(22536,3416),(22072,3432)});
        }
        if(!s.PlayedEvents.Contains(218)){
          Need(s.PlayedEvents.Contains(123),"North 2k and E123 actual");
          Do(new EnterFacility(10));Need(s.PlayedEvents.Contains(218),"Stockholm E218 actual");
          if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
        }
        WestHop(5,"漢堡",new[]{(21832,3800),(21592,3944),(21416,3848),(21416,3832),(21416,3816),(21400,3800),(21400,3784),(21144,3528),(20840,3688),(20904,3992),(21016,4056)});
        Do(new EnterFacility(10));Need(Have(181)&&s.PlayedEvents.Contains(219),"Hamburg E219 actual");
        if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
        Do(new EnterFacility(3));Need(Have(155)&&s.PlayedEvents.Contains(255),"E255 actual map");
        Console.WriteLine($"NORTH #155 t{w.WorldTick} target #192 pos {w.Items[192].PosX}/{w.Items[192].PosY}");
        if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(3));
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
        Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
        var pathToProof=new[]{(20936,4008),(20520,4024),(20056,4408),(19688,4408),(19672,4392),(19656,4376)};
        for(int n=0,idx=0;n<4000;n++)
        {
            var o=s.Screen.Ocean;
            Need(o!=null&&o.Food>0&&o.Water>0,"route to north proof");
            int fx=o!.FleetX,fy=o.FleetY,dx=fx-w.Items[192].PosX,dy=fy-w.Items[192].PosY;
            if(dx*dx+dy*dy<=28*28)
            {
                Do(new OpenExplore());Need(s.Pending.Kind==PendingKind.YesNo,"north search accessible");
                Need(s.AnswerYesNo(true).Accepted,"north search");
                int found=-1;
                for(int j=0;s.Pending.Kind==PendingKind.EventDialog&&j<150;j++){
                    if(s.Screen.FoundItem!=null)found=s.Screen.FoundItem.ItemId;
                    Need(s.Submit(new AdvanceDialog()).Accepted,"north search dialog");
                }
                Need(found==192&&Have(192)&&Have(196)&&(!args.Contains("--north-after-three")||Have(194)&&Have(197)),"all live proof inventory checks");
                Console.WriteLine($"NORTH PROOF #192 t{w.WorldTick}, FoundItem {found}, owned 192={Have(192)} 194={Have(194)} 196={Have(196)} 197={Have(197)}, pos {fx}/{fy}, funds {gold.TreasuryGold}; North {gold.SeaAreaInfluence[0]}, W/F {o.Water}/{o.Food}");break;
            }
            var p=pathToProof[idx];
            if(idx+1<pathToProof.Length && Math.Abs(p.Item1-fx)<=6&&Math.Abs(p.Item2-fy)<=6)p=pathToProof[++idx];
            int h=(int)Math.Round(Math.Atan2(p.Item1-fx,-(p.Item2-fy))*128/Math.PI)&255;
            bool turn=Math.Abs(Signed(h-o.Heading))>=12;
            if(turn!=o.HalfSail)Do(new ToggleHalfSail(turn));
            int trim=turn?64:Math.Clamp(Signed(o.WindAngle-h)/2,-40,40)/4*4;
            int sail=Signed(o.SailAngle);if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
            Do(new SailStep(1,Heading:h));
            if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
            if(n%500==0)Console.WriteLine($"north sea search waypoint {idx}: {fx}/{fy} at t{w.WorldTick}");
        }
        Need(Have(192),"North proof claimed");
        if(args.Contains("--alex-after-four")){AlexAfterFour();return;}
        if(args.Contains("--atlantic-after-two")){
            Hop(1,"布利斯特",new[]{(19544,4472),(19336,4440),(19464,4312),(19576,4296),(19592,4296),(19608,4296),(19624,4312)},maneuver:true,atSea:true,maxTicks:1300);
            Need(Have(192)&&Have(196),"Bristol retains two true proofs");
            RestoreEnergy();
            Hop(61,"哈瓦那",new[]{(19352,4296),(16880,5688),(16816,5680),(11560,7160),(11288,7160),(10856,7416)},maneuver:true,maxTicks:8400,azores:true);
            Need(Have(192)&&Have(196),"Havana retains two true proofs");
            Log("Atlantic from two proofs to Havana");
            if(args.Contains("--two-proof-newworld")) {
            FundNewWorld(61,0);
                WestHop(64,"牙買加",new[]{(10840,7400),(10616,7464),(10536,7576),(11432,8072),(11464,8040),(11480,8024)});
                FundNewWorld(64,8);
                if(gold.SeaAreaInfluence[6]>=1000)Console.WriteLine($"New World threshold seen at {{fleet.CurrentTownId}} t{{w.WorldTick}}");
                WestHop(67,"波多韋羅",new[]{(11480,8040),(11096,8936),(11112,8952)});
                FundNewWorld(67,8);
                if(gold.SeaAreaInfluence[6]>=1000)Console.WriteLine($"New World threshold seen at {{fleet.CurrentTownId}} t{{w.WorldTick}}");
                WestHop(68,"馬拉開波",new[]{(11128,8936),(12088,8568),(12136,8696),(12088,8744),(12072,8760)});
                FundNewWorld(68,45);
                if(gold.SeaAreaInfluence[6]>=1000)Console.WriteLine($"New World threshold seen at {{fleet.CurrentTownId}} t{{w.WorldTick}}");
                WestHop(63,"聖約翰",new[]{(12088,8744),(12536,7880),(12648,7912),(12664,7928)});
                FundNewWorld(63,45);
                if(gold.SeaAreaInfluence[6]>=1000)Console.WriteLine($"New World threshold seen at {{fleet.CurrentTownId}} t{{w.WorldTick}}");
                WestHop(62,"聖多明尼加",new[]{(12648,7912),(12488,7928),(12344,8040),(12296,7992),(12296,7976)});
                FundNewWorld(62,8);
                if(gold.SeaAreaInfluence[6]>=1000)Console.WriteLine($"New World threshold seen at {{fleet.CurrentTownId}} t{{w.WorldTick}}");
                WestHop(61,"哈瓦那",new[]{(12280,7992),(11976,8088),(11688,7976),(11800,7736),(11224,7432),(10888,7384),(10872,7400),(10856,7416)});
                if(gold.SeaAreaInfluence[6]>=1000)Console.WriteLine($"New World threshold seen at {{fleet.CurrentTownId}} t{{w.WorldTick}}");
                WestHop(65,"委拉克路斯",new[]{(10840,7400),(9464,7752),(9320,7816),(9304,7832)});
                FundNewWorld(65,8);
                if(gold.SeaAreaInfluence[6]>=1000)Console.WriteLine($"New World threshold seen at {{fleet.CurrentTownId}} t{{w.WorldTick}}");
                Do(new EnterFacility(4));
                Console.WriteLine($"Veracruz E97 after the south loop: t{w.WorldTick}, region {gold.SeaAreaInfluence[6]}, played {s.PlayedEvents.Contains(97)}");
                if(args.Contains("--newworld-map")) {
                  Need(s.PlayedEvents.Contains(181),"Veracruz tavern E181");
                  WestHop(67,"波多韋羅",new[]{(9320,7816),(10248,7544),(10472,7672),(11096,8936),(11112,8952)}); TavernStory(183);
                  WestHop(63,"聖約翰",new[]{(11128,8936),(12600,7880),(12648,7912),(12664,7928)}); TavernStory(185);
                  WestHop(65,"委拉克路斯",new[]{(12648,7912),(11896,7704),(11640,7848),(11176,7800),(10088,7528),(9320,7816),(9304,7832)}); TavernStory(187);
                  if(args.Contains("--direct-e187-veracruz"))
            Need(Have(173) && s.PlayedEvents.Contains(187) && !s.PlayedEvents.Contains(188),"direct E187 awards #173 without E188");
        if(!Have(173)){WestHop(67,"波多韋羅",new[]{(9320,7816),(10248,7544),(10472,7672),(11096,8936),(11112,8952)}); TavernStory(188);}
                  Need(Have(173)&&Have(192)&&Have(196),"New World region map and preserved proofs");
                  Log("New World #173 map in full two-proof journey");
                  if(args.Contains("--newworld-material")) {
                    WestHop(65,"委拉克路斯",new[]{(11096,8936),(10472,7672),(10248,7544),(9320,7816),(9304,7832)});
                    Do(new EnterFacility(11));
                    Need(Have(187)&&s.PlayedEvents.Contains(121)&&Have(192)&&Have(196),"Veracruz #187, two proofs retained");
                    Log("New World #187 after map");
                    if(args.Contains("--newworld-arm")) {
                      var town=w.Towns[65];
                      Console.WriteLine($"Veracruz yard preflight E/M {town.EconomyDev}/{town.MilitaryDev}");
                      Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
                      Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
                      var rows=s.Screen.ShipSelect?.Rows;
                      Console.WriteLine("Veracruz yard hulls "+string.Join("|",rows?.Select(x=>$"{x.ShipTypeId}:{x.Index}/{x.Enabled}")??[]));
                      Do(new SelectShipSlot(-1));
                      if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
                      if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new LeaveFacility());
                      int gov=(town.FacilityBitmask & (1<<6))!=0?6:7;
                      Do(new EnterFacility(gov));uint armStart=w.WorldTick; long pay=0;
                      for(int n=0;n<42&&town.MilitaryDev<7000;n++){
                         Do(new ChooseMenuItem(1));Need(s.Pending.Kind==PendingKind.Amount,"Veracruz military quote");int amount=s.Pending.MaxAmount;
                         Do(new CommercialInvest(amount));pay+=amount;
                         if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                      }
                      Do(new ChooseMenuItem(7));Console.WriteLine($"Veracruz military t{armStart}->{w.WorldTick} spent {pay}, {town.MilitaryDev}");
                      Need(town.MilitaryDev>=7000,"strong cannons unlocked at Veracruz");
                      WarDeck54();
                      if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                      Console.WriteLine($"Veracruz armed flagship t{w.WorldTick}; {ships[0].CannonId}, {ships[0].SailorCount}, {ships[0].Durability}");
                      if(args.Contains("--newworld-escorts"))HireNewWorldEscort();
                      if(args.Contains("--newworld-contact")){
                        WestHop(67,"波多韋羅",new[]{(9320,7816),(10248,7544),(10472,7672),(11096,8936),(11112,8952)});
                        Console.WriteLine($"Contact leg finished at {fleet.CurrentTownId} t{w.WorldTick}");
                      }

                    }
                  }

                }


            }
        }

    }
    }
    void TavernStory(int ev)
    {
        Do(new EnterFacility(4));
        for(int choices=0;choices<12 && s.Pending.Screen==ScreenId.EventChoiceMenu;choices++){
            Console.WriteLine("NW OPTIONS: "+string.Join("|",s.Pending.MenuOptions!.Select(x=>x.Text))); var reply=s.Pending.MenuOptions!.FirstOrDefault(x=>x.Enabled&&x.Text=="朋友")??s.Pending.MenuOptions!.First(x=>x.Enabled);
            if(args.Contains("--direct-e187-veracruz") && ev==185)reply=s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text=="平穩和協調");
            if(args.Contains("--direct-e187-veracruz") && ev is 183 or 185 or 187)Console.WriteLine($"DIRECT E187 public E{ev} chooses {reply.Index}/{reply.Text}");
            Do(new ChooseMenuItem(reply.Index));
        }
        if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
        Console.WriteLine($"NW Tavern t{w.WorldTick} {fleet.CurrentTownId}; wanted {ev}, played {s.PlayedEvents.Contains(ev)}, #173 {Have(173)}. "+string.Join("|",s.DialogLog.TakeLast(7).Select(x=>x.Text)));
        Need(s.PlayedEvents.Contains(ev),"correct tavern story");
    }
    void FundNewWorld(int port,int actions)
    {
        Need(fleet.CurrentTownId==port&&s.Pending.Screen==ScreenId.TownSceneView,"actual Caribbean port");
        int owned()=>w.Towns[port].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>(int)x.SharePercent);
        uint before=w.WorldTick;uint money=gold.TreasuryGold;int area=gold.SeaAreaInfluence[6];
        GetEmptyShares(port);
        if(owned()>=25 && actions>0)
        {
            RollGrowth(port,actions,false,6,1000);
            RollGrowth(port,actions,true,6,1000);
        }
        Console.WriteLine($"New World {port}: t{before}->{w.WorldTick}, net gold {(long)money-gold.TreasuryGold}, influence {area}->{gold.SeaAreaInfluence[6]}, shares {owned()}%; diplomacy 18/19 {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}; E97 {s.PlayedEvents.Contains(97)}.");
    }
    void AlexAfterFour()
    {
        bool Four()=>new[]{192,194,196,197}.All(Have);
        Need(Four()&&s.Screen.Ocean!=null,"real four-proof surface state");
        Console.WriteLine($"FOUR BEFORE MED t{w.WorldTick}: E107 {s.PlayedEvents.Contains(107)}, E108 {s.PlayedEvents.Contains(108)}, #189 {Have(189)}, #175 {Have(175)}, #37 {w.Persons[37].ForceId==w.PlayerForceId}.");
        Hop(1,"布利斯特",new[]{(19544,4472),(19336,4440),(19464,4312),(19576,4296),(19592,4296),(19608,4296),(19624,4312)},maneuver:true,atSea:true,maxTicks:3000);
        Need(Four(),"four proofs maintained at Bristol");
        WestHop(4,"南特",new[]{(19352,4296),(19352,4472),(19448,4696),(19864,4936)});
        WestHop(11,"里斯本",new[]{(18888,5144),(18888,5768),(19016,5752)});
        Need(Four(),"four proofs maintained at Lisbon");
        WestHop(12,"休達",new[]{(18952,5800),(18952,5912),(19336,6024),(19384,6040)});
        WestHop(27,"阿爾及爾",new[]{(20328,5896)});PrepAlex();
        WestHop(28,"突尼斯",new[]{(20456,5800),(21160,5784),(21144,5880)});
        WestHop(17,"西拉庫薩",new[]{(21320,5848),(21656,5976),(21736,5880),(21704,5880)});
        WestHop(20,"克里特",new[]{(22360,6008),(22648,5976),(22808,6056)});
        WestHop(25,"亞力山卓",new[]{(22872,6008),(23448,6472)});PrepAlex();
        Do(new EnterFacility(9));
        foreach(string want in new[]{"三個全都明白","2","8","34"})
        {
            var opt=s.Pending.MenuOptions?.Where(x=>x.Enabled&&x.Text.Normalize(System.Text.NormalizationForm.FormKC).Contains(want,StringComparison.Ordinal)).ToArray();
            Need(s.Pending.Screen==ScreenId.EventChoiceMenu&&opt?.Length==1,$"Alexandria answer {want}");
            Do(new ChooseMenuItem(opt![0].Index));
        }
        Need(Four()&&w.Persons[37].ForceId==w.PlayerForceId&&Have(175)&&s.PlayedEvents.Contains(254),"four proofs retained, Alexandria #37/#175");
        Console.WriteLine($"FOUR ALEX t{w.WorldTick}: E107 {s.PlayedEvents.Contains(107)}, E108 {s.PlayedEvents.Contains(108)}, E253 {s.PlayedEvents.Contains(253)}, E254 {s.PlayedEvents.Contains(254)}, #37 true, #175 {Have(175)}, #182 {Have(182)}, four proofs {Four()}.");
        Log("Four proofs Alexandria");
        if(args.Contains("--med-proof-after-four"))MedAfterFour();
        void MedAfterFour()
        {
            if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
            var init=w.WorldTick;
            Do(new EnterFacility(2));
            while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
            if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
            Do(new EnterFacility(4));
            if(s.Pending.Screen==ScreenId.TavernMenu)
            {
                Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo)Yes();
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                Do(new SelectTavernMenu(2));Yes();
                for(int n=0;n<16&&s.Pending.Kind==PendingKind.YesNo;n++)Answer(s.Pending.MsgId!=99&&n<5);
                if(s.Pending.Kind==PendingKind.CrewAlloc)
                {
                    var cp=s.Screen.CrewAlloc!;
                    var count=cp.Target;
                    var plan=cp.Rows.Select(r=>Math.Min(r.Capacity,Math.Min(105,cp.Target/cp.Rows.Count))).ToArray();
                    foreach(var x in cp.StepsTo(plan))Do(x);
                    Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                }
                if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
            }
            Log($"MED preparation {init} ready");
            void Report()
            {
                Need(Four(),"previous four proofs remain through the Mediterranean");
                var scan44=string.Join("|",s.EventScans.Where(x=>x.Kind==2&&x.W3==44).Select(x=>$"{x.W2}/{x.W3}"));
                Console.WriteLine($"MED CONTACT t{w.WorldTick} E31={s.PlayedEvents.Contains(31)} E12={s.PlayedEvents.Contains(12)} #182={Have(182)} seen44results={scan44}");
            }
            WestHop(20,"克里特",new[]{(22872,6008),(22808,6056)});Report();
            if(!args.Contains("--med-65-bypass")&&fleet.CurrentTownId!=17)WestHop(17,"西拉庫薩",new[]{(22648,5976),(22360,6008),(21704,5880)});Report();
            WestHop(28,"突尼斯",new[]{(21736,5880),(21656,5976),(21320,5848),(21144,5880)});Report();
            if(!Have(182)&&!Have(156))return;
            Need(s.PlayedEvents.Contains(31)&&s.PlayedEvents.Contains(12)&&s.EventScans.Any(x=>x.Kind==2&&x.W2==0&&x.W3==44),"proper result 0 over commander44");
            Do(new EnterFacility(3));Need(s.PlayedEvents.Contains(256)&&Have(156),"real Mediterranean chart #156");
            if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(3));
            while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
            Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
            var medPath=new[]{(21264,5880),(21288,6162),(21252,6200),(21136,6216)};
            int j=0;
            for(int n=0;n<2600;n++)
            {
                var o=s.Screen.Ocean!;
                Need(o!=null&&o.Water>0&&o.Food>0,"Mediterranean real search coast");
                int dx=o!.FleetX-21112,dy=o.FleetY-6216;
                if(dx*dx+dy*dy<=28*28)
                {
                    Do(new OpenExplore());Need(s.AnswerYesNo(true).Accepted,"public search choice");
                    int seen=-1;
                    for(int k=0;s.Pending.Kind==PendingKind.EventDialog&&k<200;k++){if(s.Screen.FoundItem!=null)seen=s.Screen.FoundItem.ItemId;Need(s.Submit(new AdvanceDialog()).Accepted,"advance Mediterranean found item");}
                    Need(seen==193&&Four()&&Have(193),"same-world five true proofs");
                    Console.WriteLine($"MED TRUE PROOF t{w.WorldTick} FoundItem {seen} proofs {string.Join(",",new[]{192,193,194,196,197}.Select(x=>$"{x}:{Have(x)}"))}");
                    if(args.Contains("--india-after-five"))ContinueIndia();
                    if(args.Contains("--atlantic-after-five"))AtlanticAfterFive();
                    return;
                }
                if(n%100==0)Console.WriteLine($"MED SEARCH {n} at {o.FleetX}/{o.FleetY} leg {j}");
                var pt=medPath[j];if(j<medPath.Length-1&&Math.Abs(pt.Item1-o.FleetX)<=8&&Math.Abs(pt.Item2-o.FleetY)<=8)pt=medPath[++j];
                int h=(int)Math.Round(Math.Atan2(pt.Item1-o.FleetX,-(pt.Item2-o.FleetY))*128/Math.PI)&255;
                bool turn=Math.Abs(Signed(h-o.Heading))>=12;if(o.HalfSail!=turn)Do(new ToggleHalfSail(turn));
                int trim=turn?64:Math.Clamp(Signed(o.WindAngle-h)/2,-40,40)/4*4,sail=Signed(o.SailAngle);
                if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
                Do(new SailStep(1,Heading:h));while(s.Pending.Kind==PendingKind.YesNo)Answer(false);
            }
            Need(false,"Mediterranean chart coast search timeout");
        void ContinueIndia()
        {
            fiveIndiaActive=true;
            bool Five()=>Four()&&Have(193);
            Need(Five(),"five proof India departure");
            Need(s.PlayedEvents.Contains(223)&&s.PlayedEvents.Contains(224)&&Have(166)&&Have(167)&&Have(184),"four proof India real prerequisites");
            void IndiaLog(string tag)=>Console.WriteLine($"FIVE INDIA t{w.WorldTick} {tag} {fleet.PosX}/{fleet.PosY}, crew {ships.Sum(h=>h.SailorCount)}, proofs "+string.Join(",",new[]{192,193,194,195,196,197}.Where(Have)));
            void Bridge(int id,string name,(int X,int Y)[] points)
            {
                if(id==35&&fleet.CurrentTownId==33)
                {
                    RestoreEnergy();
                    var share=w.Towns[35].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent);
                    Console.WriteLine($"FIVE INDIA Cape approach, Cape stake {share}, measurement {w.FlagshipCabinPersonIds[7]}, diplomacy {w.Forces[12].DiplomaticStates[w.PlayerForceId]}");
                    if(share>0&&w.FlagshipCabinPersonIds[7]!=236&&args.Contains("--india-cape-auto"))AutoHop(id,name);
                    else Hop(id,name,points,maneuver:true,maxTicks:7600);
                }
                else WestHop(id,name,points);
                Need(Five()&&fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0,"4 proofs and actual port "+name);
            }
                Console.WriteLine($"INDIA early gates E223={s.PlayedEvents.Contains(223)} E224={s.PlayedEvents.Contains(224)} items map160={Have(160)}/179={Have(179)}/167={Have(167)}/184={Have(184)}");
                Hop(28,"突尼斯",new[]{(21252,6200),(21288,6162),(21272,5848),(21176,5848),(21144,5880)},maneuver:true,atSea:true,maxTicks:1800);
                Need(Five()&&fleet.CurrentTownId==28&&(fleet.NavigationFlags&8)==0,"all five proofs from live Mediterranean search coast to Tunis");
                ships=fleet.ShipInstanceIds.Where(i=>i!=208&&w.Ships[i].Durability>0).Select(i=>w.Ships[i]).ToArray();
                IndiaLog("returned Tunis from real #193 coast");
                Console.WriteLine("FIVE INDIA actual fleet at Tunis "+string.Join(" | ",ships.Select(h=>$"{h.ShipTypeId}/{h.Durability}/{h.SailorCount}/{h.RoomTypes.Count(r=>r==9)}/{h.Water}/{h.Food}")));
                if(args.Contains("--india-tunis-expedition"))
                {
                    Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                    Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(0));
                    foreach(int slot in Enumerable.Range(0,ships[0].RoomTypes.Length).Where(i=>ships[0].RoomTypes[i]==8).ToArray())
                    {
                        for(int t=0;t<10&&s.Screen.Remodel!.Rooms[slot]!=9;t++)Do(new RemodelAction(slot));
                        Need(s.Screen.Remodel!.Rooms[slot]==9,"Tunis replaces broadside with provisions");
                    }
                    Do(new ConfirmRemodel());
                    while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                    if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
                    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                    Do(new EnterFacility(4));
                    if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(4));
                    Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo)Yes();
                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                    Do(new SelectTavernMenu(2));if(s.Pending.Kind==PendingKind.YesNo)Yes();
                    for(int t=0;t<16&&s.Pending.Kind==PendingKind.YesNo;t++)Answer(s.Pending.MsgId!=99&&t<5);
                    if(s.Pending.Screen==ScreenId.CrewAllocView&&s.Screen.CrewAlloc is {} cp)
                    {
                        var plan=cp.Rows.Select((r,i)=>i==0?Math.Min(r.Capacity,Math.Min(args.Contains("--india-lean-crew")?72:104,cp.Target)):0).ToArray();
                        foreach(var x in cp.StepsTo(plan))Do(x);
                        Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                    }
                    if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                    ships=fleet.ShipInstanceIds.Where(i=>i!=208&&w.Ships[i].Durability>0).Select(i=>w.Ships[i]).ToArray();
                    Console.WriteLine("FIVE INDIA expedition fleet "+string.Join(" | ",ships.Select(h=>$"{h.ShipTypeId}/{h.Durability}/{h.SailorCount}/{h.RoomTypes.Count(r=>r==9)}")));
                    if(args.Contains("--india-lean-crew"))
                    {
                        Do(new OpenDeck());
                        var used=new HashSet<int>();
                        foreach(byte type in new byte[]{0,4,15,3,1,14})
                        {
                            int at=Array.IndexOf(ships[0].RoomTypes,type);
                            if(at<0)continue;
                            if(w.FlagshipCabinPersonIds[at]!=236){used.Add(w.FlagshipCabinPersonIds[at]);continue;}
                            Do(new DeckOp(DeckOpKind.Slot,at));
                            if(s.Screen.Panel is RecommendPanel ap)
                            {
                                var best=ap.Candidates.Select((p,i)=>(p,i)).Where(z=>!used.Contains(z.p.PersonId)).OrderByDescending(z=>z.p.Value).FirstOrDefault();
                                if(best.p!=null)
                                {
                                    used.Add(best.p.PersonId);Do(new PanelOp(PanelOpKind.Pick,best.i));Console.WriteLine($"INDIA sea role {type} -> {best.p.PersonId}/{best.p.Value}");
                                }
                            }
                        }
                            if(s.Pending.Screen==ScreenId.CabinRecommendView)Do(new PanelOp(PanelOpKind.Close));
                        Do(new DeckOp(DeckOpKind.Leave));
                    }
                    Need(Five(),"port preparation did not lose proofs");
                }

                Bridge(27,"阿爾及爾",new[]{(21160,5784),(20456,5800),(20328,5896)});
                Bridge(12,"休達",new[]{(19384,6040)});
                Bridge(13,"塞爾維亞",new[]{(19336,6016),(19248,6016),(19304,5976)});
                Bridge(31,"拉斯帕馬斯",new[]{(18152,6824)});
                Bridge(32,"綠角",new[]{(18056,6824),(17792,7024),(18056,7288),(17792,7560),(18056,7824),(18056,8376)});
                Bridge(72,"希拉雷奧湟",new[]{(18136,8856),(18488,8968)});
                Bridge(29,"聖喬治",new[]{(18488,9160),(19016,9560),(19864,9560),(20440,9304)});
                if(args.Contains("--india-cape-truce"))
                {
                    int beforeState=w.Forces[12].DiplomaticStates[w.PlayerForceId];
                    Console.WriteLine($"FIVE INDIA Cape diplomatic state {beforeState}; Cape shares "+string.Join("|",w.Towns[35].ForceShares.Select(f=>$"{f.ForceId}/{f.SharePercent}")));
                    if(beforeState==2)
                    {
                        int slot=Array.IndexOf(ships[0].RoomTypes,(byte)6);
                        if(slot>=0&&w.FlagshipCabinPersonIds[slot]==236)
                        {
                            Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,slot));
                            if(s.Screen.Panel is RecommendPanel ap&&ap.Candidates.Count>0)
                            {
                                var pick=ap.Candidates.Select((p,i)=>(p,i)).OrderByDescending(x=>x.p.Value).First();
                                Do(new PanelOp(PanelOpKind.Pick,pick.i));
                                Console.WriteLine($"FIVE INDIA truce diplomat {pick.p.PersonId}/{pick.p.Value}");
                            }
                            Do(new DeckOp(DeckOpKind.Leave));
                        }
                        Do(new EnterFacility(5));
                        if(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions!.Any(m=>m.Index==2&&m.Enabled))
                        {
                            Do(new SelectGuildMenu(2));
                            if(s.Pending.Screen==ScreenId.LetterMenu)
                            {
                                Console.WriteLine("FIVE INDIA Cape letters "+string.Join("|",s.Pending.MenuOptions!.Select(q=>$"{q.Index}/{q.Text}")));
                                if(s.Pending.MenuOptions!.Any(m=>m.Index==3&&m.Enabled))
                                {
                                    Do(new ChooseMenuItem(3));
                                    if(s.Screen.Panel is SelectListPanel li&&li.Ids.Contains(12))
                                    {
                                        Do(new ChooseMenuItem(li.Ids.ToList().IndexOf(12)));
                                        if(s.Pending.Kind==PendingKind.YesNo)Yes();
                                        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                        Console.WriteLine("FIVE INDIA sent Cape truce t"+w.WorldTick);
                                    }
                                    else if(s.Pending.Screen==ScreenId.SelectForceView)Do(new ChooseMenuItem(-1));
                                }
                                if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
                            }
                        }
                        if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
                    }
                }

                Bridge(73,"聖多美",new[]{(20744,9976)});
                Bridge(33,"盧安達",new[]{(21448,11064)});

                if(args.Contains("--india-cape-bypass")&&w.Forces[12].DiplomaticStates[w.PlayerForceId]==2)
                {
                    if(fleet.Fatigue>0)
                    {
                        Do(new EnterFacility(8));Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(1));
                        while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                        Do(new SelectInnMenu(2));Log("Cape bypass rested in Luanda");
                    }
                    bool SafePort(int po)
                    {
                        var t=w.Towns[po];
                        var owner=t.ForceShares[0];
                        return owner.SharePercent<100||owner.ForceId>=24||owner.ForceId==w.PlayerForceId||
                            w.Forces[Math.Min(owner.ForceId,w.PlayerForceId)].DiplomaticStates[Math.Max(owner.ForceId,w.PlayerForceId)]!=2;
                    }
                    Console.WriteLine("FIVE INDIA east berths "+string.Join(" | ",new[]{34,36,74,75,37,76}.Select(po=>$"{po}/{SafePort(po)}:"+string.Join(",",w.Towns[po].ForceShares.Select(r=>$"{r.ForceId}:{r.SharePercent}")))));
                    int dst=new[]{34,36,74,75,37,76}.First(SafePort);
                    var points=new List<(int,int)>{(21160,11960),(21480,12460),(21594,12560),(21555,12800),(21550,13112),(21800,14016),(22400,14112),(22960,13888),(23648,13472),(23984,13112)};
                    if(dst==34)points.AddRange(new[]{(23912,12784),(23896,12744)});
                    else
                    {
                        points.AddRange(new[]{(24384,12352),(24640,11968)});
                        if(dst==36)points.Add((24552,11640));
                        else if(dst==74)points.AddRange(new[]{(24872,11688),(25048,11752)});
                        else
                        {
                            points.AddRange(new[]{(25048,11520),(25176,10192)});
                            if(dst==37)points.AddRange(new[]{(25176,9800),(25016,9800)});
                            else if(dst==75)points.AddRange(new[]{(24440,10544),(24424,10456)});
                            else points.AddRange(new[]{(25176,9800),(25832,8856),(26088,8784),(26100,8576),(26024,8584)});
                        }
                    }
                    Hop(dst,w.TownStatics[dst].Name,points.ToArray(),maneuver:true,maxTicks:9000);
                    Need(Five()&&fleet.CurrentTownId==dst&&(fleet.NavigationFlags&8)==0,"five proof bypass hostile Cape");

                }
                else
                {
                Bridge(35,"開普敦",new[]{(21160,11960),(21480,12460),(21594,12560),(21576,12660),(21496,12984),(21624,13576),(21960,13832),(22088,13832)});
                Bridge(34,"索法拉",new[]{(22168,13912),(23048,13816),(23768,13112),(23912,12784),(23896,12744)});
                }
                if(fleet.CurrentTownId==34)Bridge(36,"莫三比克",new[]{(23912,12784),(24016,12792),(24584,11864),(24552,11640)});
                if(fleet.CurrentTownId==36)Bridge(37,"摩加迪休",new[]{(25016,9800)});
                if(fleet.CurrentTownId==37)Bridge(76,"索哥德拉",new[]{(25176,9800),(25832,8856),(26088,8784),(26100,8576),(26024,8584)});
                if(fleet.CurrentTownId==74)Bridge(76,"索哥德拉",new[]{(24920,11656),(25176,10192),(25832,8856),(26088,8784),(26100,8576),(26024,8584)});
                if(fleet.CurrentTownId==75)Bridge(76,"索哥德拉",new[]{(25040,10408),(25176,9800),(25832,8856),(26088,8784),(26100,8576),(26024,8584)});
                Bridge(40,"馬斯喀特",new[]{(26140,8550),(26920,7792),(26912,7416),(26744,7400),(26520,7368)});
                Bridge(41,"荷姆",new[]{(26344,7176),(26264,7000)});
                Bridge(38,"巴斯拉",new[]{(26200,7112),(25928,7112),(25368,6712)});
                Do(new EnterFacility(11));
                Need(s.PlayedEvents.Contains(225),"genuine E225");
                IndiaLog("INDIA E225 Basra");
                if(args.Contains("--india-stop-e225"))return;
                Console.WriteLine($"E228={s.PlayedEvents.Contains(228)} choice "+string.Join(" / ",(s.Pending.MenuOptions??[]).Select(m=>m.Index+":"+m.Text)));
                if(s.Pending.Screen==ScreenId.EventChoiceMenu)Do(new ChooseMenuItem(0));
                IndiaBetween(true);
                Do(new EnterFacility(11));
                if(s.Pending.Screen==ScreenId.EventChoiceMenu)
                {
                    var choice=s.Pending.MenuOptions!.First(x=>x.Enabled&&x.Text.Contains("知道")&&!x.Text.Contains("不"));
                    Do(new ChooseMenuItem(choice.Index));
                }
                Need(s.PlayedEvents.Contains(226),"genuine E226 with #37 active");
                IndiaLog("INDIA E226 Calicut");
                IndiaBetween(false);
                if(!Have(177))
                {
                    Do(new EnterFacility(11));
                    if(s.Pending.Screen==ScreenId.EventChoiceMenu)Do(new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text.Contains("拜託謝爾")).Index));
                }
                Need(Have(177),"genuine E228 awarded #177");
                IndiaLog("INDIA Basra #177");
                Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
                Need(Have(158)&&s.PlayedEvents.Contains(258),"genuine Indian map #158");
                IndiaLog("INDIA E258 map #158");
                if(args.Contains("--india-map-only"))return;
                if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                IndiaBetween(true);
                if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                Bridge(44,"錫蘭",new[]{(28456,9144),(28856,9384),(28856,9256)});
                Bridge(78,"馬德拉斯",new[]{(28728,9144),(28968,8728),(28936,8504)});
                Bridge(79,"馬斯利巴丹",new[]{(29160,8200),(29160,8136)});
                Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
                for(int n=0;n<700;n++)
                {
                    var o=s.Screen.Ocean;
                    Need(o!=null&&o.Water>0&&o.Food>0,"Indian proof safe approach");
                    int dx=o!.FleetX-w.Items[195].PosX,dy=o.FleetY-w.Items[195].PosY;
                    if(dx*dx+dy*dy<=33*33)
                    {
                        Do(new OpenExplore());
                        Need(s.AnswerYesNo(true).Accepted,"Indian proof search consent");
                        int found=-1;
                        for(int j=0;s.Pending.Kind==PendingKind.EventDialog&&j<150;j++)
                        {
                            if(s.Screen.FoundItem!=null)found=s.Screen.FoundItem.ItemId;
                            Need(s.Submit(new AdvanceDialog()).Accepted,"Indian proof search dialog");
                        }
                        Need(Have(195)&&found==195&&Five(),"six genuine proofs #192/193/194/195/196/197");
                        IndiaLog($"TRUE PROOF #195 at {o.FleetX}/{o.FleetY}");
                        break;
                    }
                    int h=(int)Math.Round(Math.Atan2(29246-o.FleetX,-(8066-o.FleetY))*128/Math.PI)&255;
                    bool turn=Math.Abs(Signed(h-o.Heading))>=12;
                    if(turn!=o.HalfSail)Do(new ToggleHalfSail(turn));
                    int target=turn?64:Math.Clamp(Signed(o.WindAngle-h)/2,-40,40)/4*4;
                    int sail=Signed(o.SailAngle);
                    if(sail!=target)Do(new TurnSail(sail>target?-4:4));
                    Do(new SailStep(1,Heading:h));
                    if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
                }
                Need(Have(195),"Indian #195 happened");
                void IndiaBetween(bool east)
                {
                    if(east)
                    {
                        Bridge(41,"荷姆",new[]{(25928,7112),(26200,7112),(26264,7000)});
                        Bridge(40,"馬斯喀特",new[]{(26344,7176),(26520,7368)});
                        if(Have(158)||args.Contains("--india-all-east-via-karachi"))
                        {
                            Bridge(77,"喀拉蚩",new[]{(26744,7400),(27360,7560),(27824,7744),(27880,7704)});
                            Bridge(43,"哥亞",new[]{(27880,7816),(28024,8120),(28248,8424)});
                        }
                        else
                        {
                            Bridge(43,"哥亞",new[]{(26744,7400),(28248,8424)});
                        }
                        Bridge(42,"卡利亥特",new[]{(28248,8728),(28440,8853)});
                    }
                    else
                    {
                        Bridge(43,"哥亞",new[]{(28248,8728),(28248,8424)});
                        Bridge(40,"馬斯喀特",new[]{(26744,7400),(26520,7368)});
                        Bridge(41,"荷姆",new[]{(26344,7176),(26264,7000)});
                        Bridge(38,"巴斯拉",new[]{(26200,7112),(25928,7112),(25368,6712)});
                    }
                }

        }
        }
    }

    void AtlanticAfterFive()
    {
        bool Five()=>new[]{192,193,194,196,197}.All(Have);
        Need(Five()&&s.Screen.Ocean!=null,"five-proof Mediterranean surface before westward route");
        void Status(string label)
        {
            Need(Five(),"same five true proofs still carried");
            var ids=fleet.ShipInstanceIds.Where(x=>x!=208).ToArray();
            Console.WriteLine($"FIVE ATLANTIC {label} t{w.WorldTick}, E223 {s.PlayedEvents.Contains(223)}, #37 {w.Persons[37].ForceId==w.PlayerForceId}, holds "+string.Join("|",ids.Select(x=>$"{x}:{w.Ships[x].Durability}/{w.Ships[x].SailorCount}/{w.Ships[x].Water}/{w.Ships[x].Food}")));
        }
        Status("departure Mediterranean");
        Hop(27,"阿爾及爾",new[]{(21252,6200),(21288,6162),(21264,5880),(21232,5800),(21160,5784),(20456,5800),(20328,5896)},maneuver:true,atSea:true,maxTicks:4500);
        Status("Algiers initial berth");
        Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
        if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
        WestHop(12,"休達",new[]{(19384,6040)});
        WestHop(11,"里斯本",new[]{(18952,5912),(18952,5800),(19016,5752)});
        Status("Lisbon before repairs");
        Do(new EnterFacility(2));
        while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
        if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
        RestoreEnergy();
        Status("Lisbon before Atlantic");
        uint t=w.WorldTick;
        Hop(63,"聖約翰",new[]{(18912,5752),(17064,5592),(16936,5608),(16880,5656),(16880,5688),(16880,5656),(16816,5656),(12776,7752),(12680,7864),(12664,7928)},maneuver:true,maxTicks:9000,azores:true);
        Status("St John landfall after "+(w.WorldTick-t)+" ticks, five proofs true");
        if(args.Contains("--fresh-stjohn"))
        {
            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
            if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
            Need(fleet.ShipInstanceIds.Where(x=>x!=208).All(x=>w.Ships[x].Food>100),"Saint John public resupply aboard live ship");
            RestoreEnergy();
            Status("St John ready stocked and rested");
            if(args.Contains("--nw-peace-audit"))
            {
                long points=0, upper=0, immediate=0;
                for(int id=0;id<w.Towns.Length&&id<97;id++)
                {
                    var townAudit=w.Towns[id];var d=w.TownStatics[id];
                    if(d.SeaAreaId>=w.SeaAreaPrices.Length||w.SeaAreaPrices[d.SeaAreaId].RegionIndex!=6)continue;
                    int own=townAudit.ForceShares.Where(f=>f.ForceId==w.PlayerForceId).Sum(f=>(int)f.SharePercent);
                    int vacancy=Math.Max(0,100-townAudit.ForceShares.Sum(f=>(int)f.SharePercent));
                    bool active=(townAudit.TownFlags&1)!=0,fac=(townAudit.FacilityBitmask&((1<<6)|(1<<7)))!=0;
                    if(active&&fac)
                    {
                        points+=vacancy;
                        immediate+=(townAudit.EconomyDev+townAudit.MilitaryDev+1000)*vacancy/2000;
                        upper+=(20998*vacancy+(19998-townAudit.EconomyDev-townAudit.MilitaryDev)*own)/2000;
                    }
                    Console.WriteLine($"NW CURRENT #{id} {d.Name} active {active}, contract {fac}, visited {w.KnownTownIds.Contains((byte)id)}, sea {d.SeaAreaId}/NW, open {vacancy}, owned {own}, E/M {townAudit.EconomyDev}/{townAudit.MilitaryDev}, xy {d.SeaEntryX}/{d.SeaEntryY}: "+string.Join(",",townAudit.ForceShares.Where(f=>f.SharePercent>0).Select(f=>$"{f.ForceId}:{f.SharePercent}")));
                }
                Console.WriteLine($"NW CURRENT aggregate immediate-influence upper {immediate}, vacancy points {points}, all current-active contract ports magically fully developed {upper} before real constraints, E97 {s.PlayedEvents.Contains(97)}.");
            }
            if(args.Contains("--peace-new-world-five"))PeaceNewWorldFive();
        }
    }

    void PeaceNewWorldFive()
    {
        bool Five()=>new[]{192,193,194,196,197}.All(Have);
        string Ports()=>string.Join(" | ",new[]{61,62,63,64,65,66,67,68}.Select(id=>{
            var p=w.Towns[id];return $"{id}:{p.EconomyDev}/{p.MilitaryDev} "+string.Join(",",p.ForceShares.Where(f=>f.SharePercent>0).Select(f=>$"{f.ForceId}:{f.SharePercent}"));}));
        Console.WriteLine("PEACE NEW WORLD live "+Ports());
        void Fund(int id,int days)
        {
            Need(Five(),"same five proofs in the Caribbean");
            var t=w.Towns[id];
            if(!t.ForceShares.Any(f=>f.ForceId==w.PlayerForceId&&f.SharePercent>0)&&t.ForceShares.Sum(f=>(int)f.SharePercent)>=100)return;
            if(gold.SeaAreaInfluence[6]<1000)FundNewWorld(id,days);
        }
        Fund(63,0);
        Hop(71,"卡恩內",new[]{(12696,7936),(12744,7984),(13240,8728),(14216,9384),(14104,9384)},maneuver:true,radius:6,maxTicks:6200);
        if(args.Contains("--cayenne-early")) {
            Fund(71,0);
            var town=w.Towns[71]; uint start=w.WorldTick, cash=gold.TreasuryGold;
            int invest=0, wait=0; long paid=0;
            bool liveMonth=args.Contains("--cayenne-calendar");
            bool ownsPort=fleet.CurrentTownId==71 && s.Pending.Screen==ScreenId.TownSceneView && town.ForceShares.Where(q=>q.ForceId==w.PlayerForceId).Sum(q=>(int)q.SharePercent)==100;
            Need((liveMonth?ownsPort:start==106880) && Five() && s.PlayedEvents.Contains(223),"verified Cayenne prefix, five proofs + E223");
            uint MonthEdge() {
                var c=Uw4.Core.Time.Calendar.At(w.WorldTick);
                return (uint)(c.DayIndex+Uw4.Core.Time.Calendar.MonthDays[c.MonthIndex]-c.DayInMonth)*48u;
            }
            uint edge=MonthEdge();
            void State(string label) => Console.WriteLine($"CAYENNE EARLY {label} t{w.WorldTick} NW {gold.SeaAreaInfluence[6]}, E/M {town.EconomyDev}/{town.MilitaryDev}, pools {town.EconomyInvestAccum}/{town.MilitaryInvestAccum}, investDays {invest}, lodgingDays {wait}, paid {paid}, treasury {gold.TreasuryGold}");
            void Pay(bool e,int n) {
                if(n<=0)return;
                Do(new EnterFacility(e?1:7));
                Need(s.Pending.Screen==(e?ScreenId.TradeMenu:ScreenId.PalaceMenu),"Cayenne facility");
                for(int i=0;i<n;i++){
                    if(gold.SeaAreaInfluence[6]>=1000)break;
                    if(e)Do(new SelectTradeMenu(1));else Do(new ChooseMenuItem(1));
                    Need(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step>0,"Cayenne live quote");
                    int amount=s.Pending.MaxAmount/s.Pending.Step*s.Pending.Step;
                    uint t=w.WorldTick; Do(new CommercialInvest(amount));
                    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                    Need(w.WorldTick==t+48,"one public investment day"); invest++; paid+=amount;
                }
                if(e)Do(new SelectTradeMenu(3));else Do(new ChooseMenuItem(7));
            }
            void WaitUntil(uint end){
                if(w.WorldTick>=end)return;
                Do(new EnterFacility(8)); Need(s.Pending.Screen==ScreenId.InnMenu,"Cayenne public inn");
                while(w.WorldTick<end&&gold.SeaAreaInfluence[6]<1000){
                    uint t=w.WorldTick; Do(new SelectInnMenu(0));
                    while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                    Need(w.WorldTick==t+48,"one public lodging day"); wait++;
                }
                Do(new SelectInnMenu(2));
            }
            static int Convert(int value,long pool) {
                while(pool>0&&value<9999){
                    int band=value/1000+1, unit=band*10;
                    int gain=(int)Math.Min(band*1000-value,Math.Max(1L,pool/unit));
                    value+=gain; pool-=gain*unit;
                }
                return Math.Min(9999,value);
            }
            State("start");
            Pay(true,4); Pay(false,4); State("pre-month1"); WaitUntil(liveMonth?edge:107952); edge=MonthEdge(); State("month1");
            Pay(true,6); Pay(false,8); State("pre-month2"); WaitUntil(liveMonth?edge:109440); edge=MonthEdge(); State("month2");
            int e=town.EconomyDev,m=town.MilitaryDev,inf=gold.SeaAreaInfluence[6];
            var last = (from a in Enumerable.Range(0,31) from b in Enumerable.Range(0,31-a)
                        let te=Convert(e,town.EconomyInvestAccum+a*20L*Math.Max(1,e/2))
                        let tm=Convert(m,town.MilitaryInvestAccum+b*20L*Math.Max(1,m/2))
                        let power=inf+(te+tm-e-m)/20
                        where power>=1000 orderby a+b,power descending select (a,b,power)).First();
            Console.WriteLine($"CAYENNE EARLY final predicted with fresh pools E{last.a}/M{last.b}: {last.power}");
            Pay(true,last.a); Pay(false,last.b); State("pre-month3"); WaitUntil(liveMonth?edge:110880); State("first-threshold");
            Need(Five()&&s.PlayedEvents.Contains(223)&&gold.SeaAreaInfluence[6]>=1000,"true third-month threshold with five proofs");
            Console.WriteLine($"CAYENNE EARLY SUCCESS elapsed {w.WorldTick-start}, treasury net {cash-gold.TreasuryGold}, E97 {s.PlayedEvents.Contains(97)} (not tested after leaving Cayenne)");
            if(!args.Contains("--cayenne-early-downstream"))return;
        }
        else Fund(71,35);
        for(int n=0;n<3&&gold.SeaAreaInfluence[6]<1000;n++)
        {
            if(w.Towns[71].EconomyDev<9999)RollGrowth(71,18,true,6,1000);
            if(gold.SeaAreaInfluence[6]<1000&&w.Towns[71].MilitaryDev<9999)RollGrowth(71,18,false,6,1000);
        }
        Need(Five(),"Cayenne holds five true proofs");
        Console.WriteLine($"CAYENNE LOCAL t{w.WorldTick}: shares {w.Towns[71].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent)}, region {gold.SeaAreaInfluence[6]} E97 {s.PlayedEvents.Contains(97)}.");
        if(args.Contains("--cayenne-only"))return;
        if(gold.SeaAreaInfluence[6]<1000)
        {
            WestHop(69,"伯南布哥",new[]{(14216,9384),(16184,10600),(16184,10824),(16152,10872)});Fund(69,30);
            WestHop(71,"卡恩內",new[]{(16184,10824),(16184,10600),(14216,9384),(14104,9384)});
        }
        Need(gold.SeaAreaInfluence[6]>=1000,"actual peaceful influence reached");
        WestHop(63,"聖約翰",new[]{(14216,9384),(13240,8728),(12744,7984),(12696,7936),(12664,7928)});
        WestHop(62,"聖多明尼加",new[]{(12648,7912),(12488,7928),(12344,8040),(12296,7992),(12296,7976)});
        WestHop(61,"哈瓦那",new[]{(12280,7992),(11976,8088),(11688,7976),(11800,7736),(11224,7432),(10888,7384),(10872,7400),(10856,7416)});
        var hull=w.Ships[fleet.ShipInstanceIds.First(x=>x!=208)];
        Console.WriteLine($"PEACE Havana checkpoint t{w.WorldTick} {hull.Durability}/{hull.SailorCount}/{hull.Water}/{hull.Food}, five {Five()}");
        Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
        if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
        if(args.Contains("--carib-peace-escort"))ArmAfricaEscort(61);
        WestHop(65,"委拉克路斯",new[]{(10840,7400),(9464,7752),(9320,7816),(9304,7832)});
        Fund(65,14);
        Console.WriteLine($"PEACE NEW WORLD gate t{w.WorldTick} influence {gold.SeaAreaInfluence[6]}, E97 {s.PlayedEvents.Contains(97)}, E88 {s.PlayedEvents.Contains(88)}; "+Ports());
        Need(s.PlayedEvents.Contains(97),"verified E97 in the same game after the New World influence threshold");
        Need(Five(),"five proofs retained at verified E97");
        if(args.Contains("--cayenne-early-downstream"))
        {
            Need(gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0&&!s.PlayedEvents.Contains(88),"kept New World neutral");
            Console.WriteLine($"EARLY E97 at t{w.WorldTick}, delta from standard t121994 = {(long)w.WorldTick-121994} ticks; five and E223 {Five()}/{s.PlayedEvents.Contains(223)}");
        }
        if(args.Contains("--veracruz-only"))return;
        TavernStory(181);
        WestHop(67,"波多韋羅",new[]{(9320,7816),(10248,7544),(10472,7672),(11096,8936),(11112,8952)}); TavernStory(183);
        WestHop(63,"聖約翰",new[]{(11128,8936),(12600,7880),(12648,7912),(12664,7928)}); TavernStory(185);
        Do(new EnterFacility(2));
        while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
        if(s.Pending.Screen==ScreenId.ShipyardMenu)
        {
            Do(new SelectShipyardMenu(3));
            var alive=fleet.ShipInstanceIds.Where(x=>x!=208).ToArray();
            for(int i=0;i<alive.Length;i++)
            {
                Do(new SelectShipSlot(i));var initial=s.Screen.Remodel!.Rooms.Count(x=>x==9);
                foreach(var slot in new[]{22,23,24,25,26,27,28,29,30,16,17,18})
                {
                    if(s.Screen.Remodel!.Rooms.Count(x=>x==9)>=initial+2)break;
                    int old=s.Screen.Remodel.Rooms[slot];
                    if(old is not (10 or 11 or 7))continue;
                    for(int k=0;k<9;k++)
                    {
                        Do(new RemodelAction(slot));int type=s.Screen.Remodel!.Rooms[slot];
                        if(type==9||type==old)break;
                    }
                }
                Console.WriteLine($"CARIB STJOHN refit hull {alive[i]}, stores {initial}->{s.Screen.Remodel!.Rooms.Count(x=>x==9)}, guns {s.Screen.Remodel.Rooms.Count(x=>x==8)}");
                Do(new ConfirmRemodel());while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 1467 or 99)Answer(s.Pending.MsgId==1467);
            }
            if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
            if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
        }
        WestHop(61,"哈瓦那",new[]{(12656,7920),(12648,7912),(11448,7400),(10872,7400),(10864,7408),(10856,7416)});
        Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
        if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
        WestHop(65,"委拉克路斯",new[]{(10840,7400),(9464,7752),(9320,7816),(9304,7832)});TavernStory(187);
        if(!Have(173))
        {
            WestHop(67,"波多韋羅",new[]{(9320,7816),(10248,7544),(10472,7672),(11096,8936),(11112,8952)}); TavernStory(188);
            WestHop(65,"委拉克路斯",new[]{(11096,8936),(10472,7672),(10248,7544),(9320,7816),(9304,7832)});
        }
        Need(Have(173),"New World map #173 from inn chain");
        Do(new EnterFacility(11));
        Need(Have(187)&&s.PlayedEvents.Contains(121)&&Five(),"New World half-material and same five previous proofs");
        Console.WriteLine($"PEACE #187 t{w.WorldTick}: #173={Have(173)} E97={s.PlayedEvents.Contains(97)} E121={s.PlayedEvents.Contains(121)} E88={s.PlayedEvents.Contains(88)} #180={Have(180)} E223={s.PlayedEvents.Contains(223)}, five={Five()}");
        if(args.Contains("--cayenne-early-sj-stage")){
            uint stageFrom=w.WorldTick;
            int[] Armed()=>fleet.ShipInstanceIds.Where(j=>j<100&&w.Ships[j].CannonId==5&&w.Ships[j].RoomTypes.Count(x=>x==8)>=3&&w.Ships[j].Durability>=40&&w.Ships[j].SailorCount>=65).Select(x=>(int)x).ToArray();
            string Hulls()=>string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>{var h=w.Ships[j];return $"{j}:{h.Durability}/{h.SailorCount}/{h.CannonId}/{h.RoomTypes.Count(x=>x==8)}/{h.Water}/{h.Food}";}));
            Console.WriteLine($"EARLY STAGE Veracruz t{stageFrom}, armed {Armed().Length}, hulls {Hulls()}, fatigue {fleet.Fatigue}");
            WestHop(61,"哈瓦那",new[]{(9320,7816),(9464,7752),(10840,7400),(10856,7416)});
            Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
            if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
            if(args.Contains("--john-first-havana")){
                Need(fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0&&ReadyForE88()&&s.PlayedEvents.Contains(223)&&Armed().Length==5&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0&&!s.PlayedEvents.Contains(88),"five armed hulls and proofs plus #187 neutral Havana");
                E88EarlyDeclare18();
            } else {
            neutralSaintJohnStage=true;
            WestHop(63,"聖約翰",new[]{(10864,7408),(10872,7400),(11448,7400),(12648,7912),(12664,7928)});
            neutralSaintJohnStage=false;
            RestoreEnergy();
            Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
            if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
            if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
            Need(fleet.CurrentTownId==63&&(fleet.NavigationFlags&8)==0&&Five()&&Have(187)&&s.PlayedEvents.Contains(121)&&s.PlayedEvents.Contains(223),"material/five/India prep maintained at Saint John");
            Need(gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0&&!s.PlayedEvents.Contains(88),"Saint John remains neutral");
            Console.WriteLine($"EARLY STAGE Saint John t{w.WorldTick} after {w.WorldTick-stageFrom}, armed {Armed().Length}, hulls {Hulls()}, fatigue {fleet.Fatigue}, NW {gold.SeaAreaInfluence[6]}, #187 True, relations 0/0");
            Need(Armed().Length==5,"five live cannon-5 war ships (ready >=65 crew / >=40 HP and >=3 gun rooms)");
            if(args.Contains("--e88-early-peace-market"))E88EarlyMarket();
            }
            if(args.Contains("--terminal-newworld-proof")){
                bool Gone(int id)=>w.Forces[id].CapitalTownId==98&&!w.Towns.Select((_,i)=>i).Any(i=>EnemyShare(i,id)>0)
                    &&!w.Fleets.Any(f=>(f.NavigationFlags&1)==0&&f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==id);
                bool Street67=s.Pending.Screen==ScreenId.TownSceneView&&fleet.CurrentTownId==67&&(fleet.NavigationFlags&8)==0;
                bool TrueE88=s.PlayedEvents.Contains(88)&&(w.EventFlags[50/32]&(1u<<(50%32)))!=0;
                if(Gone(18)&&Gone(19)&&Street67&&TrueE88){
                    if(args.Contains("--return-with-true-198"))RunNewWorldProofFromE88Berth(card=>AtlanticReturn(card));
                    else RunNewWorldProofFromE88Berth();
                }else Console.WriteLine($"TERMINAL deferred t{w.WorldTick}; actual #18 gone {Gone(18)}, #19 gone {Gone(19)}, street #67 {Street67}, E88/flag50 {TrueE88}");
            }
            return;
        }
        if(args.Contains("--east-return"))AtlanticReturn();
    }

    // Called only from a genuine Porto Velho street checkpoint after E88.
    // Omitting the return callback stops at the verified proof card.
    void RunNewWorldProofFromE88Berth(Action<FoundItemView>? onActualProofAtRefill = null)
    {
        if(!args.Contains("--terminal-newworld-proof"))return;
        Need(onActualProofAtRefill is null || args.Contains("--return-with-true-198"),"explicit opt-in required before attempting a full true-proof return");
        const int port=67, refill=65, proof=198;
        int[] five={192,193,194,196,197};
        bool Docked(int id)=>s.Pending.Screen==ScreenId.TownSceneView&&fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0;
        bool HasE88Flag()=>(w.EventFlags[50/32]&(1u<<(50%32)))!=0;
        bool Visible(int id,int facility)=>(w.Towns[id].FacilityBitmask&(1u<<facility))!=0;
        Need(Docked(port)&&w.Forces[18].CapitalTownId==98&&w.Forces[19].CapitalTownId==98
            &&s.PlayedEvents.Contains(88)&&HasE88Flag()
            &&new[]{18,19}.All(id=>!w.Towns.Select((_,i)=>i).Any(i=>EnemyShare(i,id)>0)&&!w.Fleets.Any(f=>(f.NavigationFlags&1)==0&&f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==id))
            &&five.All(Have)&&Have(187)&&!Have(161)&&!Have(proof),"terminal requires true Porto Velho berth, both forces gone, E88, five proofs and #187");
        Need(Visible(port,8)&&Visible(port,11)&&Visible(port,3),"terminal requires actual inn, gate and pier signs");

        Console.WriteLine($"TERMINAL E88 t{w.WorldTick} at {port}");

        if(!s.PlayedEvents.Contains(159))Do(new EnterFacility(8));
        if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
        if(!s.PlayedEvents.Contains(89)&&Docked(port)){
            Do(new EnterFacility(8));
            if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
        }
        Need(Docked(port)&&s.PlayedEvents.Contains(159)&&s.PlayedEvents.Contains(89)&&!s.PlayedEvents.Contains(90),"true E159 inn and E89 street chain");
        if(!Have(180))Do(new EnterFacility(11));
        Need(Docked(port)&&Have(180)&&Have(187),"gate grants actual #180; completion flag is not required");
        Console.WriteLine($"TERMINAL #180 t{w.WorldTick}, E161 recorded {s.PlayedEvents.Contains(161)}");
        Do(new EnterFacility(3));
        var goal=w.Items[proof];
        Need(Docked(port)&&Have(161)&&!Have(180)&&!Have(187)
            &&(goal.Flags&1)!=0&&(goal.Flags&2)==0,"E263 returned to street with #161 and #198 eligible");
        Need(goal.PosX==9192&&goal.PosY==7192,"live #198 changed location: do not follow unverified coastal route");
        Console.WriteLine($"TERMINAL E263 t{w.WorldTick} #161 held, #198 flags={goal.Flags}, pos={goal.PosX}/{goal.PosY}");

        // Re-entering the pier after E263 is essential: the event did not run PierFlow.
        var beforeSearch=args.Contains("--terminal-direct-havana-refill")
            ? new[]{(11096,8936),(11120,8896),(10488,7560),(10200,7512),(9464,7752),(9320,7816),(9304,7832)}
            : new[]{(11096,8936),(10472,7672),(10248,7544),(9320,7816),(9304,7832)};
        Hop(refill,"委拉克路斯",beforeSearch,maneuver:true,maxTicks:4700);
        Need(Docked(refill),"terminal requires actual Veracruz supply berth");
        Do(new EnterFacility(3));
        for(int n=0;s.Pending.Kind==PendingKind.YesNo&&n<8;n++){
            Need(s.Pending.MsgId is 54 or 99,"unexpected pier confirmation");
            Answer(s.Pending.MsgId==54);
        }
        Need(s.Pending.Screen==ScreenId.PierMenu,"terminal public refill at Veracruz");
        var active=fleet.ShipInstanceIds.Where(id=>id<100).Select(id=>w.Ships[id]).ToArray();
        Need(active.Length>0&&active.All(h=>h.Water>0&&h.Food>0&&h.SailorCount>0),"per-hull provisions before #198");
        Console.WriteLine($"TERMINAL departure t{w.WorldTick} fatigue {fleet.Fatigue}, stores "+string.Join("|",active.Select(h=>$"{h.Water}/{h.Food}/{h.SailorCount}")));
        Do(new SelectPierMenu(0)); Do(new SelectDepartMenu(0));
        (int X,int Y)[] route=[(9320,7816),(9300,7640),(9264,7480),(9248,7384),(9232,7248),(9220,7192)];
        int leg=0;
        static long Dist2(int x,int y,int a,int b)=>(long)(x-a)*(x-a)+(long)(y-b)*(y-b);
        for(int step=0;step<3500;step++){
            var view=s.Screen.Ocean;
            Need(s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&view!=null&&view.Water>0&&view.Food>0,
                $"terminal coastal approach interrupted at {fleet.PosX}/{fleet.PosY}, stores {view?.Water}/{view?.Food}");
            int x=fleet.PosX,y=fleet.PosY;
            if(Dist2(x,y,goal.PosX,goal.PosY)<=30*30){
                uint start=w.WorldTick;
                Do(new OpenExplore());
                int r=s.Screen.Ocean?.Scene?.SearchRadius??0;
                Need(s.Pending.Kind==PendingKind.YesNo&&r>=32&&Dist2(x,y,goal.PosX,goal.PosY)<=(long)r*r,"public search confirmation and live radius");
                for(int i=0;i<proof;i++){
                    var other=w.Items[i];
                    Need((other.Flags&3)!=1||other.PosX<0||other.PosY<0||Dist2(x,y,other.PosX,other.PosY)>(long)r*r,
                        $"eligible lower item #{i} would win this search");
                }
                Need(s.AnswerYesNo(true).Accepted,"accept real proof search");
                FoundItemView? card=null;
                for(int k=0;s.Pending.Kind==PendingKind.EventDialog&&k<180;k++){
                    if(s.Screen.FoundItem is {} found){
                        Need(found.ItemId==proof&&found.Hegemony,"actual #198 Hegemony found card");
                        card=found;
                    }
                    Need(s.Submit(new AdvanceDialog()).Accepted,"advance and close proof card");
                }
                Need(card is {ItemId:198,Hegemony:true}&&Have(proof)&&five.All(Have)&&s.Pending.Screen==ScreenId.OceanSceneView
                    &&s.Pending.Kind==PendingKind.Action&&w.WorldTick==start,"#198 retained after card, no invented award/time");
                Console.WriteLine($"TERMINAL #198 t{w.WorldTick} FoundItem {proof}, live position {x}/{y}, radius {r}, five earlier retained, India #195 {Have(195)}");
                if(onActualProofAtRefill is not null){
                    // Only after the true card; validate that the immediate start can join the surveyed wet line.
                    var coast=s.Screen.Ocean?.Chart;
                    int steps=Math.Max(1,Math.Max(Math.Abs(x-9256),Math.Abs(y-7192))/4);
                    bool direct=args.Contains("--terminal-direct-havana-refill")&&coast is not null
                        &&EnemyShare(61,w.PlayerForceId)>0
                        &&Math.Max(Math.Abs(x-9220),Math.Abs(y-7192))<=32
                        &&Enumerable.Range(0,steps+1).All(k=>coast.CellClass((x+(9256-x)*k/steps)/16,(y+(7192-y)*k/steps)/16)!=2);
                    int berth=direct?61:refill;
                    Hop(berth,direct?"哈瓦那":"委拉克路斯",direct?new[]{(9256,7192),(10792,7384),(10840,7400),(10856,7416)}
                        :new[]{(9232,7248),(9248,7384),(9264,7480),(9300,7640),(9320,7816),(9304,7832)},maneuver:true,atSea:true,maxTicks:3500);
                    Need(Docked(berth)&&Have(161)&&Have(proof)&&!Have(180)&&!Have(187)&&five.All(Have),"actual post-search refill berth before Atlantic continuation");
                    onActualProofAtRefill(card!);
                }
                return;
            }
            var p=route[leg];
            if(leg<route.Length-1&&Math.Abs(p.X-x)<=5&&Math.Abs(p.Y-y)<=5)p=route[++leg];
            int heading=(int)Math.Round(Math.Atan2(p.X-x,-(p.Y-y))*128/Math.PI)&255;
            bool turn=Math.Abs(Signed(heading-view!.Heading))>=12;
            if(view.HalfSail!=turn)Do(new ToggleHalfSail(turn));
            int trim=turn?64:Math.Clamp(Signed(view.WindAngle-heading)/2,-40,40)/4*4;
            int sail=Signed(view.SailAngle);
            if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
            Do(new SailStep(1,Heading:heading));
            while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 99 or >=70 and <=76)Answer(false);
        }
        Need(false,"no safe coastal search point before safety bound");
    }


    // The New World caller must capture the actual search result card (not a constructed value),
    // close it, and reach one of the already-supported berths by public actions before passing it here.
    void AtlanticReturn(FoundItemView? observedNewWorldProof = null)
    {
        bool trueNewWorldReturn=observedNewWorldProof is not null;
        if(trueNewWorldReturn)
        {
            Need(args.Contains("--return-with-true-198")&&observedNewWorldProof is {ItemId:198,Hegemony:true}&&Have(198)&&Have(161)&&!Have(180)&&!Have(187),"real #198 search card and retained proof, with E263 material exchange completed");
            Need(!Have(195),"this Atlantic/India continuation expects seventh proof #195 still outstanding");
            Need(new[]{"--west-africa-after-lisbon","--east-of-cape","--safe-socotra-after-cape","--india-proof-after-carib"}.All(flag=>args.Contains(flag))&&!args.Contains("--india-map-only"),"true proof handoff requires the complete previously verified Cape/India corridor flags");
            Need((fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&fleet.CurrentTownId is 61 or 63 or 65,"arrive at a supported public Atlantic berth (Havana, Saint John or Veracruz) before handoff");
            ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
            Need(ships.Length>0&&ships[0].Durability>0&&ships[0].SailorCount>0,"actual viable flagship on New World handoff");
        }
        void State(string label)
        {
            Need(new[]{192,193,194,196,197}.All(Have)&&s.PlayedEvents.Contains(223)&&(trueNewWorldReturn?Have(198):Have(187)),"retains five prior proofs, E223 and the validated New World evidence");
            var live=fleet.ShipInstanceIds.Where(x=>x!=208).Select(i=>w.Ships[i]);
            Console.WriteLine($"EAST RETURN {label} t{w.WorldTick} {fleet.PosX}/{fleet.PosY} dock {fleet.CurrentTownId} " + string.Join("|",live.Select(x=>$"{x.Durability}/{x.SailorCount}/{x.Water}/{x.Food}")));
        }
        void Service()
        {
            Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
            if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
            RestoreEnergy();
        }
        State(trueNewWorldReturn?$"verified #198 handoff at port #{fleet.CurrentTownId}":"Veracruz");
        if(s.Pending.Screen!=ScreenId.TownSceneView)
        {
            Console.WriteLine($"EAST initial screen {s.Pending.Screen} {s.Pending.Kind}");
        }
        if(!trueNewWorldReturn||fleet.CurrentTownId==65)
            WestHop(61,"哈瓦那",new[]{(9320,7816),(9464,7752),(10840,7400),(10856,7416)});
        if(!trueNewWorldReturn||fleet.CurrentTownId==61)
        {
            Service();State("Havana rested");
            WestHop(63,"聖約翰",new[]{(10864,7408),(10872,7400),(11448,7400),(12648,7912),(12656,7920),(12664,7928)});
        }
        RestoreEnergy();State("St John rested");
        Hop(11,"里斯本",new[]{(12680,7864),(12776,7752),(16816,5656),(16880,5656),(16880,5688),(16880,5656),(16936,5608),(17064,5592),(18912,5752),(19016,5752)},maneuver:true,maxTicks:14000,azores:true);
        State("Lisbon arrived");
        if(!args.Contains("--west-africa-after-lisbon"))return;
        Service();
        State("Lisbon ready for western Africa");
        WestHop(31,"拉斯帕馬斯",new[]{(18912,5752),(18152,6824)});
        State("Las Palmas");
        WestHop(32,"綠角",new[]{(18056,6824),(17792,7024),(18056,7288),(17792,7560),(18056,7824),(18056,8376)});
        State("Cape Verde");
        WestHop(72,"希拉雷奧湟",new[]{(18136,8856),(18488,8968)});
        State("Sierra Leone");
        WestHop(29,"聖喬治",new[]{(18488,9160),(19016,9560),(19864,9560),(20440,9304)});
        State("Saint George");
        if(!args.Contains("--east-of-cape"))return;
        if(args.Contains("--cape-lean"))
        {
            Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
            Need(s.Pending.Screen==ScreenId.ShipyardMenu,"Saint George public shipyard");
            int toSell=trueNewWorldReturn?fleet.ShipInstanceIds.Count(i=>i!=208)-1:4;
            if(toSell>0)Do(new SelectShipyardMenu(1));
            for(int i=0;i<toSell;i++)
            {
                Need(s.Pending.Screen==ScreenId.ShipSelectView,"sell non-flagship from public ship list");
                Do(new SelectShipSlot(0));Need(s.Pending.MsgId==933,"legal sale confirmation");Yes();
                Need(s.Pending.Screen!=ScreenId.PierCargoView,"empty holds on sales");
            }
            if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
            if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
            ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
            Need(ships.Length==1,"legal lean fleet");
            Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
            Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(0));
            foreach(int slot in Enumerable.Range(0,ships[0].RoomTypes.Length).Where(i=>ships[0].RoomTypes[i]==8).ToArray())
            {
                for(int t=0;t<10&&s.Screen.Remodel!.Rooms[slot]!=9;t++)Do(new RemodelAction(slot));
                Need(s.Screen.Remodel!.Rooms[slot]==9,"Saint George expedition replaces guns with provisions");
            }
            if(args.Contains("--cape-entertainer"))
            {
                var deck=s.Screen.Remodel!;
                Console.WriteLine("CAPE entertainment shipyard original slots "+string.Join(",",deck.Rooms.Select((r,i)=>$"{i}/{r}/{w.FlagshipCabinPersonIds[i]}")));
                if(!deck.Rooms.Contains(16))
                {
                    int chosen=Enumerable.Range(0,deck.Rooms.Count).Where(i=>i<31&&i!=4&&w.FlagshipCabinPersonIds[i]==236&&deck.Rooms[i] is 12 or 13 or 17 or 19 or 20)
                        .OrderBy(i=>deck.Rooms[i]==12?0:deck.Rooms[i]==13?1:deck.Rooms[i]==19?2:3).DefaultIfEmpty(-1).First();
                    Need(chosen>=0,"public entertainment room conversion preserves forecast and supplies");
                    for(int j=0;j<12&&s.Screen.Remodel!.Rooms[chosen]!=16;j++)Do(new RemodelAction(chosen));
                    Need(s.Screen.Remodel!.Rooms[chosen]==16,"legal type16 selected");
                }
                if(trueNewWorldReturn&&args.Contains("--santo-flex"))foreach(int extra in Enumerable.Range(0,deck.Rooms.Count).Where(i=>deck.Rooms[i] is 21 or 22).ToArray()){
                    if(s.Screen.Remodel!.Rooms.Count(r=>r==9)>=13)break;
                    for(int k=0;k<6&&s.Screen.Remodel!.Rooms[extra]!=9;k++)Do(new RemodelAction(extra));
                    Console.WriteLine($"CAPE extended slot {extra} now {s.Screen.Remodel!.Rooms[extra]}");
                }
                Need(s.Screen.Remodel!.Rooms.Count(r=>r==9)==13,"confirmed 13 provision rooms before changing room type");
            }
            Do(new ConfirmRemodel());
            while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
            if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
            Do(new OpenCrewAlloc());
            var crew=s.Screen.CrewAlloc!;
            foreach(var x in crew.StepsTo(new[]{Math.Min(crew.Rows[0].Count,72)}))Do(x);
            Do(new ConfirmCrewAlloc());
            while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            Need(ships[0].SailorCount<=72,"normal crew allocation for long sailing");
            Do(new OpenDeck());
            var filled=new HashSet<int>(w.FlagshipCabinPersonIds.Where(x=>x!=236).Select(x=>(int)x));
            foreach(byte type in new byte[]{0,4,15,3,1,14})
            {
                int at=Array.IndexOf(ships[0].RoomTypes,type);
                if(at<0||w.FlagshipCabinPersonIds[at]!=236)continue;
                Do(new DeckOp(DeckOpKind.Slot,at));
                if(s.Screen.Panel is RecommendPanel ap)
                {
                    var best=ap.Candidates.Select((q,i)=>(q,i)).Where(z=>!filled.Contains(z.q.PersonId)).OrderByDescending(z=>z.q.Value).FirstOrDefault();
                    if(best.q!=null){filled.Add(best.q.PersonId);Do(new PanelOp(PanelOpKind.Pick,best.i));}
                }
                if(s.Pending.Screen==ScreenId.CabinRecommendView)Do(new PanelOp(PanelOpKind.Close));
            }
            if(args.Contains("--cape-entertainer"))
            {
                int room=Array.IndexOf(ships[0].RoomTypes,(byte)16);
                Need(room>=0&&ships[0].RoomTypes.Count(r=>r==9)==13,"runtime installed type16 and still 13 supply rooms");
                if(w.FlagshipCabinPersonIds[room]==236)
                {
                    Do(new DeckOp(DeckOpKind.Slot,room));
                    Need(s.Screen.Panel is PersonSelectPanel,"public entertainer role with no stat threshold");
                    var picker=(PersonSelectPanel)s.Screen.Panel!;
                    var pick=picker.People.FirstOrDefault(x=>!x.Assigned&&x.PersonId!=w.ProtagonistId);
                    Need(pick!=null,"unassigned public entertainer available");
                    Do(new PanelOp(PanelOpKind.Pick,pick!.PersonId));
                }
                Need(w.FlagshipCabinPersonIds[room]!=236,"flagship entertainer staffed");
                Console.WriteLine($"CAPE entertained departure t{w.WorldTick}, room {room}, actor {w.FlagshipCabinPersonIds[room]}, crew {ships[0].SailorCount}, stores {ships[0].RoomTypes.Count(r=>r==9)}");
            }
            Do(new DeckOp(DeckOpKind.Leave));
            State("Saint George single hull");
        }
        WestHop(73,"聖多美",new[]{(20744,9976)});
        State("Sao Tome");
        WestHop(33,"盧安達",new[]{(20368,10304),(20880,11048),(21448,11064)});
        State("Luanda");
        bool SafePort(int po)
        {
            var owner=w.Towns[po].ForceShares[0];
            return owner.SharePercent<100||owner.ForceId>=24||owner.ForceId==w.PlayerForceId||
                w.Forces[Math.Min(owner.ForceId,w.PlayerForceId)].DiplomaticStates[Math.Max(owner.ForceId,w.PlayerForceId)]!=2;
        }
        Console.WriteLine("EAST RETURN east berths "+string.Join("|",new[]{34,36,74,75,37,76}.Select(po=>$"{po}/{SafePort(po)}:"+string.Join(",",w.Towns[po].ForceShares.Select(r=>$"{r.ForceId}:{r.SharePercent}")))));
        int dst=new[]{34,36,74,75,37,76}.First(SafePort);
        var points=new List<(int,int)>{(21160,11960),(21592,12560),(21424,12640),(21592,12560),(21555,12800),(21550,13112),(21800,14016),(22400,14112),(22960,13888),(23648,13472),(23984,13112)};
        if(dst==34)points.AddRange(new[]{(23912,12784),(23896,12744)});
        else
        {
            points.AddRange(new[]{(24384,12352),(24640,11968)});
            if(dst==36)points.Add((24552,11640));
            else if(dst==74)points.AddRange(new[]{(24872,11688),(25048,11752)});
            else
            {
                points.AddRange(new[]{(25048,11520),(25176,10192)});
                if(dst==37)points.AddRange(new[]{(25176,9800),(25016,9800)});
                else if(dst==75)points.AddRange(new[]{(24440,10544),(24424,10456)});
                else points.AddRange(new[]{(25176,9800),(25832,8856),(26088,8784),(26100,8576),(26024,8584)});
            }
        }
        if(fleet.Fatigue>0&&args.Contains("--cape-lean"))
        {
            Do(new EnterFacility(8));Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(1));
            while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            Do(new SelectInnMenu(2));
        }
        else RestoreEnergy();
        if(dst==74&&args.Contains("--cape-entertainer-offshore"))
        {
            int k=points.IndexOf((23648,13472));Need(k>=0,"offshore departure anchor present");
            points.RemoveRange(k+1,points.Count-k-1);
            points.AddRange(new[]{(24560,12680),(24592,12160),(24768,11740),(24872,11688),(25048,11752)});
        }
        Hop(dst,w.TownStatics[dst].Name,points.ToArray(),maneuver:true,radius:3,maxTicks:12500,karibib:true);
        State("east of Cape nonhostile berth");
        if(!args.Contains("--safe-socotra-after-cape"))return;
        Need(dst==74,"confirmed Madagascar public recovery route");
        void Recover(int po)
        {
            var hull=w.Ships[fleet.ShipInstanceIds[0]];
            bool Facility(int q)=>(w.Towns[po].FacilityBitmask & (1<<q))!=0;
            Console.WriteLine($"EAST RETURN public recovery port {po}: shipyard {Facility(2)} tavern {Facility(4)} inn {Facility(8)} crew {hull.SailorCount} durability {hull.Durability}");
            if(Facility(2)&&hull.Durability<90)
            {
                Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
            }
            if(Facility(4)&&hull.SailorCount<64)
            {
                Do(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(4));
                Need(s.Pending.Screen==ScreenId.TavernMenu,"actual crew recruitment menu");
                Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo)Yes();
                while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                int total=0;
                for(int j=0;j<4&&hull.SailorCount<64;j++)
                {
                    Do(new SelectTavernMenu(2));
                    for(int k=0;k<18&&s.Pending.Kind==PendingKind.YesNo;k++)Answer(s.Pending.MsgId!=99&&k<6);
                    if(s.Screen.CrewAlloc is not {} view)break;
                    int target=Math.Min(72,Math.Min(view.Rows[0].Capacity,view.Target));
                    foreach(var step in view.StepsTo(new[]{target}))Do(step);
                    Do(new ConfirmCrewAlloc());while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                    total=target;
                }
                Need(s.Pending.Screen==ScreenId.TavernMenu,"leaving public recruit menu");
                Do(new SelectTavernMenu(4));Console.WriteLine($"EAST RETURN actual port {po} crew allocated {total}, hull now {hull.SailorCount}");
            }
            if(args.Contains("--true198-cape-wind-trim")&&Have(198)&&Facility(8)&&fleet.Fatigue>=17&&s.Pending.Screen==ScreenId.TownSceneView){
                Do(new EnterFacility(8));
                for(int n=0;n<8&&fleet.Fatigue>=12&&s.Pending.Screen==ScreenId.InnMenu;n++){
                    uint beforeRest=w.WorldTick;
                    Do(new SelectInnMenu(0));
                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Answer(true);
                    for(int k=0;k<6&&s.Pending.Kind is PendingKind.YesNo or PendingKind.EventDialog;k++){
                      if(s.Pending.Kind==PendingKind.EventDialog)Do(new AdvanceDialog());
                      else if(s.Pending.MsgId is 99 or 376)Answer(false);
                      else break;
                    }
                    Console.WriteLine($"CAPE protected berth #{po} normal night t{beforeRest}->{w.WorldTick} fatigue {fleet.Fatigue}");
                    if(w.WorldTick<=beforeRest)break;
                }
                if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
            }
            RestoreEnergy();
            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
            Need(s.Pending.Screen==ScreenId.TownSceneView,"returned from public port supply");
            State($"after port {po} recovery");
        }
        Recover(74);
        if(args.Contains("--cape-entertainer-recovery-only"))return;
        var actual=w.Ships[fleet.ShipInstanceIds[0]];
        Need(actual.SailorCount>=60&&actual.Durability>=70&&actual.Water>=430&&actual.Food>=430&&fleet.Fatigue<20,"only attempt Socotra after sufficient true preparation");
        var dep=w.WorldTick;
        WestHop(76,"索哥德拉",new[]{(25048,11520),(25176,10192),(25832,8856),(26088,8784),(26100,8576),(26024,8584)});
        Console.WriteLine($"EAST RETURN Socotra leg ticks {w.WorldTick-dep}");
        State("Socotra before service");
        Recover(76);
        if(!args.Contains("--india-proof-after-carib"))return;
        Need(s.PlayedEvents.Contains(223)&&s.PlayedEvents.Contains(224)&&Have(166)&&Have(167)&&Have(184)&&w.Persons[37].ForceId==w.PlayerForceId,"actual Indian series prerequisites");
        fiveIndiaActive=true;
        void IndiaLog(string tag)
        {
            State(tag);
            Console.WriteLine($"EAST RETURN India material t{w.WorldTick} #195:{Have(195)} #198:{Have(198)} E113:{s.PlayedEvents.Contains(113)} E114:{s.PlayedEvents.Contains(114)}");
        }
        void Bridge(int id,string name,(int X,int Y)[] points)
        {
            WestHop(id,name,points);
            Need(fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0,"actual public berth "+name);
        }
        Bridge(40,"馬斯喀特",new[]{(26140,8550),(26920,7792),(26912,7416),(26744,7400),(26520,7368)});
        Recover(40);
        Bridge(41,"荷姆",new[]{(26344,7176),(26264,7000)});
        Bridge(38,"巴斯拉",new[]{(26200,7112),(25928,7112),(25368,6712)});
        Do(new EnterFacility(11));
        Need(s.PlayedEvents.Contains(225),"genuine E225");
        void PrepIndiaEscorts(int po)
        {
            Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
            Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(0));
            var cfg=s.Screen.Remodel!;
            var live=w.Ships[fleet.ShipInstanceIds[0]];
            var before=live.EquipmentFlags;
            Console.WriteLine($"INDIA ESCORT public armor hull UI {cfg.Hull}, flags {before}, double unlocked {cfg.DoubleArmorUnlocked}, sails {string.Join(",",cfg.Sail)}");
            if((before&4)==0)Do(new RemodelAction(98));else if(cfg.DoubleArmorUnlocked&&(before&8)==0)Do(new RemodelAction(99));
            foreach(int control in new[]{66,67,68})Do(new RemodelAction(control));
            if(po==38)
            {
                foreach(int slot in new[]{9,10})
                    for(int j=0;j<4&&s.Screen.Remodel!.Rooms[slot]!=8;j++)Do(new RemodelAction(slot));
                Need(s.Screen.Remodel!.Rooms.Count(x=>x==8)>=2&&s.Screen.Remodel.Rooms.Count(x=>x==9)>=11,"public defensive flagship retains expedition range");
            }
            Do(new ConfirmRemodel());
            while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
            Need(s.Pending.Screen==ScreenId.ShipyardMenu,"public armed expedition prep menu");
            for(int i=0;i<2;i++)
            {
                Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
                var rows=s.Screen.ShipSelect!.Rows.Where(x=>x.Enabled).ToArray();
                Console.WriteLine("INDIA ESCORT escort market "+string.Join("|",rows.Select(x=>$"{x.ShipTypeId}/{x.Name}/{x.PriceText}")));
                var row=rows.FirstOrDefault(x=>x.ShipTypeId==4)??rows.FirstOrDefault(x=>x.ShipTypeId==29)??rows.First();
                Do(new SelectShipSlot(row.Index));Yes();Do(new ConfirmShipName($"印度護航{i+1}"));
                while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
            }
            if(po==38)
            {
                Do(new SelectShipyardMenu(3));
                for(int i=1;i<=2;i++)
                {
                    Do(new SelectShipSlot(i));
                    var rc=s.Screen.Remodel!.Rooms;
                    var slots=Enumerable.Range(0,rc.Count).Where(k=>rc[k] is 7 or 10).ToArray();
                    foreach(int slot in slots.Take(1))for(int j=0;j<4&&s.Screen.Remodel!.Rooms[slot]!=8;j++)Do(new RemodelAction(slot));
                    foreach(int slot in slots.Skip(1).Take(1))for(int j=0;j<4&&s.Screen.Remodel!.Rooms[slot]!=9;j++)Do(new RemodelAction(slot));
                    Need(s.Screen.Remodel!.Rooms.Count(x=>x==8)>=1&&s.Screen.Remodel.Rooms.Count(x=>x==9)>=2,"escort enters range with stocked holds and gun deck");
                    Do(new ConfirmRemodel());while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                }
                Do(new SelectShipSlot(-1));
            }
            Do(new SelectShipyardMenu(5));
            ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
            Need(ships.Length==3,"escorts legally activated");
            Do(new EnterFacility(4));
            if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(4));
            Do(new SelectTavernMenu(1));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            Do(new SelectTavernMenu(2));for(int k=0;k<20&&s.Pending.Kind==PendingKind.YesNo;k++)Answer(s.Pending.MsgId!=99&&k<6);
            var get=s.Screen.CrewAlloc!;
            var need=get.Rows.Select((r,i)=>Math.Min(r.Capacity,i==0?90:45)).ToArray();
            Need(get.Target>=need.Sum(),"local escort crews really available");
            foreach(var op in get.StepsTo(need))Do(op);
            Do(new ConfirmCrewAlloc());while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            Do(new SelectTavernMenu(4));
            if(po==38)Recover(po);
            State($"Public escorts prepared at {po}");
        }
        IndiaLog("INDIA E225 Basra");
        if(args.Contains("--india-stop-e225"))return;
        if(args.Contains("--india-basra-escorts"))PrepIndiaEscorts(38);
        Console.WriteLine($"E228={s.PlayedEvents.Contains(228)} choice "+string.Join(" / ",(s.Pending.MenuOptions??[]).Select(m=>m.Index+":"+m.Text)));
        if(s.Pending.Screen==ScreenId.EventChoiceMenu)Do(new ChooseMenuItem(0));
        IndiaBetween(true);
        Do(new EnterFacility(11));
        if(s.Pending.Screen==ScreenId.EventChoiceMenu)
        {
            var choice=s.Pending.MenuOptions!.First(x=>x.Enabled&&x.Text.Contains("知道")&&!x.Text.Contains("不"));
            Do(new ChooseMenuItem(choice.Index));
        }
        Need(s.PlayedEvents.Contains(226),"genuine E226 with #37 active");
        IndiaLog("INDIA E226 Calicut");
        IndiaBetween(false);
        if(!Have(177))
        {
            Do(new EnterFacility(11));
            if(s.Pending.Screen==ScreenId.EventChoiceMenu)Do(new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text.Contains("拜託謝爾")).Index));
        }
        Need(Have(177),"genuine E228 awarded #177");
        IndiaLog("INDIA Basra #177");
        Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
        Need(Have(158)&&s.PlayedEvents.Contains(258),"genuine Indian map #158");
        IndiaLog("INDIA E258 map #158");
        if(args.Contains("--india-map-only"))return;
        if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
        IndiaBetween(true);
        if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
        if(args.Contains("--india-calicut-escorts")&&fleet.ShipInstanceIds.Count(x=>x!=208)==1)PrepIndiaEscorts(42);
        if(args.Contains("--india-skip-calicut-after-map")){
            Need(Have(158)&&fleet.CurrentTownId==43&&s.Pending.Screen==ScreenId.TownSceneView,"real map and actual Goa before bypassing return visit to Calicut");
            Bridge(44,"錫蘭",new[]{(28232,8440),(28072,8552),(28040,8736),(28040,9048),(28456,9144),(28856,9384),(28856,9256)});
            Bridge(78,"馬德拉斯",new[]{(28728,9144),(28968,8728),(28936,8504)});
        }
        else if(args.Contains("--india-deep-south-after-map"))
        {
            if(args.Contains("--india-map-avoid-aziza")&&Have(198)&&fleet.CurrentTownId==42&&(fleet.NavigationFlags&8)==0){
                var calicutWatchPoints=new[]{(28440,8853),(28446,8936),(28450,9016),(28456,9144)};
                (int X,int Y)? last=null;
                bool launch=false;
                for(int n=0;n<=4;n++){
                    var az=w.Fleets.FirstOrDefault(z=>z.CommanderPersonId==30&&(z.NavigationFlags&1)==0);
                    if(az==null){launch=true;break;}
                    int d=calicutWatchPoints.Min(p=>Math.Max(Math.Abs(p.Item1-az.PosX),Math.Abs(p.Item2-az.PosY)));
                    int old=last is {} v?calicutWatchPoints.Min(p=>Math.Max(Math.Abs(p.Item1-v.X),Math.Abs(p.Item2-v.Y))):-1;
                    launch=d>=460||d>=300&&old>=0&&d-old>=75;
                    Console.WriteLine($"INDIA Map Calicut safe lane t{w.WorldTick} day{n} Aziza {az.PosX}/{az.PosY} nav{az.NavigationFlags} order{az.ActionOrderMode}->{az.ActionTargetTownId} corridor d{d} prior{old} launch{launch}");
                    if(launch||n==4)break;
                    last=(az.PosX,az.PosY);
                    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)break;
                    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Answer(true);
                    for(int k=0;k<5&&s.Pending.Kind is PendingKind.EventDialog or PendingKind.YesNo;k++){
                       if(s.Pending.Kind==PendingKind.EventDialog)Do(new AdvanceDialog());
                       else if(s.Pending.MsgId is 99 or 376)Answer(false);
                       else break;
                    }
                    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
                    if(s.Pending.Screen!=ScreenId.TownSceneView)break;
                }
                Need(launch,"bounded India after-map preparation cannot see clear first lane");
            }
            Hop(78,"馬德拉斯",new[]{(28456,9144),(28512,9728),(29024,9824),(29216,9544),(29200,9144),(28968,8728),(28936,8504)},maneuver:true,maxTicks:6500);
        }
        else
        {
        Bridge(44,"錫蘭",new[]{(28456,9144),(28856,9384),(28856,9256)});
        Bridge(78,"馬德拉斯",new[]{(28728,9144),(28968,8728),(28936,8504)});
        }
        Bridge(79,"馬斯利巴丹",new[]{(29160,8200),(29160,8136)});
        Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
        Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
        for(int n=0;n<700;n++)
        {
            var o=s.Screen.Ocean;
            Need(o!=null&&o.Water>0&&o.Food>0,"Indian proof safe approach");
            int dx=o!.FleetX-w.Items[195].PosX,dy=o.FleetY-w.Items[195].PosY;
            if(dx*dx+dy*dy<=33*33)
            {
                Do(new OpenExplore());
                Need(s.AnswerYesNo(true).Accepted,"Indian proof search consent");
                int found=-1;
                for(int j=0;s.Pending.Kind==PendingKind.EventDialog&&j<150;j++)
                {
                    if(s.Screen.FoundItem!=null)found=s.Screen.FoundItem.ItemId;
                    Need(s.Submit(new AdvanceDialog()).Accepted,"Indian proof search dialog");
                }
                Need(Have(195)&&found==195&&new[]{192,193,194,196,197}.All(Have),"six genuine proofs #192/193/194/195/196/197");
                IndiaLog($"TRUE PROOF #195 FoundItem={found} at {o.FleetX}/{o.FleetY}");
                break;
            }
            int h=(int)Math.Round(Math.Atan2(29246-o.FleetX,-(8066-o.FleetY))*128/Math.PI)&255;
            bool turn=Math.Abs(Signed(h-o.Heading))>=12;
            if(turn!=o.HalfSail)Do(new ToggleHalfSail(turn));
            int target=turn?64:Math.Clamp(Signed(o.WindAngle-h)/2,-40,40)/4*4;
            int sail=Signed(o.SailAngle);
            if(sail!=target)Do(new TurnSail(sail>target?-4:4));
            Do(new SailStep(1,Heading:h));
            if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
        }
        Need(Have(195),"Indian #195 happened");
        void IndiaBetween(bool east)
        {
            if(east)
            {
                Bridge(41,"荷姆",new[]{(25928,7112),(26200,7112),(26264,7000)});
                Bridge(40,"馬斯喀特",new[]{(26344,7176),(26520,7368)});
                if((Have(158)&&!args.Contains("--india-goa-direct-after-map"))||args.Contains("--india-all-east-via-karachi"))
                {
                    Bridge(77,"喀拉蚩",new[]{(26744,7400),(27360,7560),(27824,7744),(27880,7704)});
                    Bridge(43,"哥亞",new[]{(27880,7816),(28024,8120),(28248,8424)});
                }
                else
                {
                    Bridge(43,"哥亞",new[]{(26744,7400),(28248,8424)});
                }
                if(!Have(158)||!args.Contains("--india-skip-calicut-after-map"))Bridge(42,"卡利亥特",new[]{(28248,8728),(28440,8853)});
            }
            else
            {
                if(fleet.CurrentTownId!=43)Bridge(43,"哥亞",new[]{(28248,8728),(28248,8424)});
                Bridge(40,"馬斯喀特",new[]{(26744,7400),(26520,7368)});
                Bridge(41,"荷姆",new[]{(26344,7176),(26264,7000)});
                if(args.Contains("--adaptive-hormuz-aziza"))
                {
                    Recover(41);
                    (int X,int Y)? last=null;
                    var corridor=new[]{(26264,7000),(26200,7112),(26064,7112),(25928,7112)};
                    for(int day=0;day<=7;day++)
                    {
                        var az=w.Fleets.FirstOrDefault(f=>f.CommanderPersonId==30&&(f.NavigationFlags&1)==0);
                        if(az==null){Console.WriteLine("HORMUZ ADAPT no live Aziza squad at berth");break;}
                        int x=az.PosX,y=az.PosY;
                        int d=corridor.Min(pt=>Math.Max(Math.Abs(pt.Item1-x),Math.Abs(pt.Item2-y)));
                        int? prev=last is {} q?corridor.Min(pt=>Math.Max(Math.Abs(pt.Item1-q.X),Math.Abs(pt.Item2-q.Y))):null;
                        bool clear=d>=410||d>=240&&prev is int dOld&&d-dOld>=90;
                        Console.WriteLine($"HORMUZ ADAPT t{w.WorldTick} day{day} Aziza {x}/{y} d{d} delta{(prev is int pp?d-pp:0)} clear {clear}");
                        if(clear)break;
                        Need(day<7,"bounded Aziza lane wait reached 7 public inn days");
                        last=(x,y);Do(new EnterFacility(8));Do(new SelectInnMenu(0));
                        while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                        Do(new SelectInnMenu(2));
                    }
                    Need(fleet.ShipInstanceIds.Count(x=>x!=208)==3,"keeps all three escort hulls before Gulf entry");
                }
                Bridge(38,"巴斯拉",new[]{(26200,7112),(25928,7112),(25368,6712)});
            }
        }
        if(!trueNewWorldReturn&&!args.Contains("--basra-after-six"))return;
        bool madrasReturn=trueNewWorldReturn&&args.Contains("--direct-e113-madras");
        if(madrasReturn){
            Need(s.Screen.Ocean!=null&&Enumerable.Range(192,7).All(Have)&&!s.PlayedEvents.Contains(113),"seven true at sea before Madras");
            var az=w.Fleets.FirstOrDefault(f=>f.CommanderPersonId==30&&(f.NavigationFlags&1)==0);
            Console.WriteLine($"INDIA DIRECT E113 departure t{w.WorldTick} {fleet.PosX}/{fleet.PosY} live Aziza {az?.PosX}/{az?.PosY}, order {az?.ActionTargetTownId}");
            Hop(78,"馬德拉斯",new[]{(28936,8504)},maneuver:true,atSea:true,maxTicks:1900);
        }
        else Hop(79,"馬斯利巴丹",new[]{(29160,8136)},maneuver:true,atSea:true,maxTicks:1900);
        if(trueNewWorldReturn)
        {
            Need(fleet.CurrentTownId==(madrasReturn?78:79)&&(fleet.NavigationFlags&8)==0&&Enumerable.Range(192,7).All(Have)&&s.PlayedEvents.Contains(113)&&!s.PlayedEvents.Contains(114),"seven true proofs and natural E113 at the non-Basra berth");
            Console.WriteLine($"WOODING E113 VERIFIED t{w.WorldTick}, first non-Basra berth #{fleet.CurrentTownId}");
        }
        if(!madrasReturn)Bridge(78,"馬德拉斯",new[]{(29160,8200),(28936,8504)});
        Bridge(44,"錫蘭",new[]{(28968,8728),(28728,9144),(28856,9384),(28856,9256)});
        if(args.Contains("--india-skip-calicut-after-map"))
            Bridge(43,"哥亞",new[]{(28856,9384),(28456,9144),(28040,9048),(28040,8736),(28072,8552),(28232,8440),(28248,8424)});
        else Bridge(42,"卡利亥特",new[]{(28456,9144),(28440,8853)});
        IndiaBetween(false);
        if(trueNewWorldReturn)
        {
            IndiaLog("BASRA with seven true proofs");
            Need(Enumerable.Range(192,7).All(Have),"all seven true proofs at Basra");
            Need(fleet.CurrentTownId==38&&(fleet.NavigationFlags&8)==0&&s.PlayedEvents.Contains(113)&&s.PlayedEvents.Contains(114),"natural same-session Basra E114 ending");
            Need(s.Pending.Screen==ScreenId.TitleView&&(s.ClearRecord.EndingsSeenMask&(1<<5))!=0,"actual completed Wooding ending returned to title and wrote the clear record");
            Console.WriteLine($"WOODING E114 VERIFIED t{w.WorldTick}, seven proofs, port #{fleet.CurrentTownId}, screen {s.Pending.Screen}");
        }
        else
        {
            IndiaLog("BASRA after six true proofs");
            Need(Have(195)&&!Have(198)&&!s.PlayedEvents.Contains(113)&&!s.PlayedEvents.Contains(114),"six proofs only, no fabricated ending");
        }




    }

    void PrepAlex()
    {
        if(s.PlayedEvents.Contains(253))return;
        Do(new EnterFacility(4));
        if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
        Console.WriteLine($"E253={s.PlayedEvents.Contains(253)} at {fleet.CurrentTownId} t{w.WorldTick}");
    }

}

void LiveSaeki()
{
    Need(!s.PlayedEvents.Contains(154)&&!Have(188),"start with natural E154 unopened");
    saekiActive=true;
    if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
    if(args.Contains("--arm-long"))ArmLong();
    if(args.Contains("--escort"))HireEscort();
    Hop(55,"泉州",new[]{(33560,6600),(33656,6600),(33656,6808),(33320,7176)},maneuver:true,maxTicks:3800);
    int launch=args.Contains("--manado")?93:49;
    if(s.Pending.Screen==ScreenId.TownSceneView)
    {
        if(launch==49)Hop(49,"馬尼拉",new[]{(33288,7288),(33272,8392),(33416,8392)},maneuver:true,maxTicks:4500);
        else Hop(93,"馬納多",new[]{(33288,7288),(33272,8392),(33208,8488),(33448,8696),(33496,9416),(33616,9608),(33888,9808)},maneuver:true,maxTicks:3300);
    }
    Need(fleet.CurrentTownId==launch&&(fleet.NavigationFlags&8)==0,"battle route arrives launch port unarmed story");
    for(int i=0;i<3&&s.Pending.Screen==ScreenId.TownSceneView;i++)
    {
        Do(new EnterFacility(3));
        while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId is 54 or 958 or 951 or 957);
    }
    Need(s.PlayedEvents.Contains(154)&&s.Pending.Screen==ScreenId.PierMenu,"legitimate E154 in Manila");
    var sk=w.Fleets[4];
    Console.WriteLine($"SAEKI ACTIVE @{w.WorldTick} player {fleet.PosX}/{fleet.PosY} enemy {sk.PosX}/{sk.PosY} dock {sk.CurrentTownId} nav {sk.NavigationFlags} order {sk.ActionOrderMode} target {sk.ActionTargetTownId}");
    Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
    var sea=File.ReadAllBytes(Path.Combine(data.DataDir,"world_cellclass.bin"));
    bool Clear(double x,double y)
    {
        int a=((int)x%40000+40000)%40000,b=(int)y;
        if(b is <0 or >=20000)return false;
        int tx=a/16,ty=b/16,rx=a%16,ry=b%16;
        int C(int cx,int cy)=>cy is <0 or >=1250?2:sea[cy*2500+((cx+2500)%2500)];
        int cell=C(tx,ty);
        return cell!=2&&(cell==0||(!(rx<5&&C(tx-1,ty)==2)&&!(rx>=11&&C(tx+1,ty)==2)&&!(ry<5&&C(tx,ty-1)==2)&&!(ry>=11&&C(tx,ty+1)==2)));
    }
    int Bearing(double dx,double dy)=>(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)&255;
    (double X,double Y) Ray(int head,double d)=>(d*Math.Sin(head*Math.PI/128),-d*Math.Cos(head*Math.PI/128));
    double Dist(double dx,double dy)=>Math.Sqrt(dx*dx+dy*dy);
    bool ClearAhead(double x,double y,int h)
    {
        for(int r=2;r<=24;r+=3){var (dx,dy)=Ray(h,r);if(!Clear(x+dx,y+dy))return false;}
        return true;
    }
    for(int n=0;n<1700&&s.Pending.Screen==ScreenId.OceanSceneView;n++)
    {
        var o=s.Screen.Ocean!;
        Need(o.Water>0&&o.Food>0,"hunt safety stores");
        int toward=Bearing(sk.PosX-o.FleetX,sk.PosY-o.FleetY);
        int heading=Enumerable.Range(-8,17).Select(k=>(toward+8*k)&255)
            .OrderBy(h=>Math.Abs(Signed(h-toward))).FirstOrDefault(h=>ClearAhead(o.FleetX,o.FleetY,h),toward);
        bool turn=Math.Abs(Signed(heading-o.Heading))>=12;
        if(o.HalfSail!=turn)Do(new ToggleHalfSail(turn));
        int trim=Math.Clamp(Signed(o.WindAngle-heading)/2,-48,48)/4*4;
        int sail=Signed(o.SailAngle);
        if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
        Do(new SailStep(1,Heading:heading));
        if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
        if(n%160==0)Console.WriteLine($"HUNT {n} t{w.WorldTick} {fleet.PosX}/{fleet.PosY} enemy {sk.PosX}/{sk.PosY} mode {sk.ActionOrderMode} target {sk.ActionTargetTownId}");
    }
    Need(s.Pending.Screen is ScreenId.NavalBattleView or ScreenId.BoardingView or ScreenId.DuelView,"live battle opened");
    Console.WriteLine($"LIVE BATTLE t{w.WorldTick}, E27={s.PlayedEvents.Contains(27)} "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(a=>$"{a.FleetId}/{a.MobileSlot}/{a.ShipSlot}/{a.Durability}/{a.SailorCount}/{a.FineX:F1},{a.FineY:F1}/{a.Heading}/{a.CannonName}")??[]));
    int lastHP=-1,lastMy=-1,orbitSign=0;
    for(int n=0;n<8500&&!Have(188);n++)
    {
        if(s.Pending.Kind==PendingKind.YesNo){Answer(false);continue;}
        if(s.Pending.Screen==ScreenId.BootyCargoView){Do(new CancelBootyCargo());continue;}
        if(s.Pending.Screen==ScreenId.DeckPersonnelView&&s.Screen.Panel is DeckPanel {VictoryFlash:true}){Do(new DeckOp(DeckOpKind.EventAdvance));continue;}
        if(s.Pending.Screen==ScreenId.BoardingView){Do(new ContinueBoarding());continue;}
        if(s.Pending.Screen==ScreenId.DuelView){Do(new ContinueDuel());continue;}
        if(s.Pending.Kind==PendingKind.CrewAlloc)
        {
            var ids=fleet.ShipInstanceIds.Where(k=>k!=208).ToArray();
            int count=s.Pending.CrewTarget;
            for(int j=0;j<ids.Length;j++){int amount=count/(ids.Length-j);Do(new AdjustCrewAlloc(j,amount));count-=amount;}
            Do(new ConfirmCrewAlloc());continue;
        }
        if(s.Pending.Screen!=ScreenId.NavalBattleView)break;
        var v=s.Screen.NavalBattle!;
        var me=v.Ships.First(a=>a.FleetId==w.PlayerFleetId&&a.MobileSlot==0);
        var foe=v.Ships.FirstOrDefault(a=>a.FleetId==4&&a.Side==2&&a.MobileSlot%5==0&&a.BattleState is not (4 or 5 or 6));
        Need(foe!=null,"battle target must be living Saeki flagship"); var e=foe!;
        var threats=v.Ships.Where(a=>a.Side is 2 or 3 && a.Durability>0&&a.BattleState is not (4 or 5 or 6)).ToArray();
        double range=Dist(e.FineX-me.FineX,e.FineY-me.FineY);
        int bearing=Bearing(e.FineX-me.FineX,e.FineY-me.FineY);
        double targetRange=ships[0].CannonId==5?86:args.Contains("--orbit-far")?64:52;
        int off=range>targetRange+7?36:range<targetRange-8?105:64;
        var near=threats.OrderBy(t=>Dist(t.FineX-me.FineX,t.FineY-me.FineY)).First();
        if(orbitSign==0)orbitSign=Math.Abs(Signed(bearing+off-me.Heading))<=Math.Abs(Signed(bearing-off-me.Heading))?1:-1;
        int ideal=(bearing+orbitSign*off)&255;
        if(Dist(near.FineX-me.FineX,near.FineY-me.FineY)<31)
            ideal=(Bearing(near.FineX-me.FineX,near.FineY-me.FineY)+128)&255;
        int ScoreHeading(int h)
        {
            var (dx,dy)=Ray(h,16);
            double closest=threats.Min(t=>Dist(t.FineX-me.FineX-dx,t.FineY-me.FineY-dy));
            int boardPenalty=closest<19?180:closest<31?60:0;
            return Math.Abs(Signed(h-ideal))+Math.Abs(Signed(h-me.Heading))/4+boardPenalty+(ClearAhead(me.FineX,me.FineY,h)?0:350);
        }
        if(range>140)ideal=bearing;
        int steer=Enumerable.Range(0,32).Select(i=>i*8).Append(ideal).OrderBy(ScoreHeading).First();
        if(n%90==0||me.Durability!=lastMy||e.Durability!=lastHP)
        {
            Console.WriteLine($"FIGHT {n} t{w.WorldTick} self {me.Durability}/{me.SailorCount}/{me.Heading} enemy {e.Durability}/{e.SailorCount}/{e.Heading} r {range:F1} rel {Signed(bearing-me.Heading)} steer {steer} shells {v.Shells.Count} gun {w.BattleGuns[0].ReloadCounter}/{w.BattleGuns[0].ReloadMax} flags {e.BattleFlags}; stores {ships[0].Water}/{ships[0].Food}");
            lastMy=me.Durability;lastHP=e.Durability;
        }
        var o=s.Screen.Ocean;
        if(n<2)Console.WriteLine($"FOE TRACK telemetry ocean {o!=null}; gun {w.BattleGuns[0].ReloadCounter}/{w.BattleGuns[0].ReloadMax}; speed {s.SailTrace().Speed}");
        if(o!=null)
        {
            bool anchor=args.Contains("--anchor")&&range>=32&&range<=96&&Math.Abs(Signed(bearing-me.Heading)) is >=35 and <=93
                &&Dist(near.FineX-me.FineX,near.FineY-me.FineY)>24;
            if(o.Anchored!=anchor)Do(new ToggleAnchor(anchor));
            bool half=args.Contains("--half-battle")&&Math.Abs(Signed(steer-me.Heading))>28;
            if(o.HalfSail!=half)Do(new ToggleHalfSail(half));
            if(!half)
            {
                int trim=Math.Clamp(Signed(o.WindAngle-me.Heading)/2,-48,48)/4*4;
                int sail=Signed(o.SailAngle);
                if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
            }
        }
        Do(new SailStep(1,Heading:steer,BattleFrames:1));
    }
    Console.WriteLine($"SAEKI OUTCOME t{w.WorldTick}: E27={s.PlayedEvents.Contains(27)} E6={s.PlayedEvents.Contains(6)} item188={Have(188)}; scans "+string.Join("|",s.EventScans.Where(a=>a.Kind==2).TakeLast(8).Select(a=>$"{a.W1}/{a.W2}/{a.W3}"))+"; "+string.Join("|",s.DialogLog.TakeLast(9).Select(a=>a.Text)));
    Need(Have(188)&&s.PlayedEvents.Contains(6)&&s.EventScans.Any(k=>k.Kind==2&&k.W2==0&&k.W3==4),"true result0 commander4 E6 + #188");
    if(args.Contains("--proof197"))East197();
}




void East197()
{
    void ELog(string tag)=>Console.WriteLine($"EA197 {tag}: t{w.WorldTick} {fleet.PosX}/{fleet.PosY} dock {fleet.CurrentTownId}/nav{fleet.NavigationFlags} power {gold.SeaAreaInfluence[5]}, pos/hulls "+string.Join(" | ",fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>$"{i}:{w.Ships[i].Durability}/{w.Ships[i].SailorCount}/{w.Ships[i].Water}/{w.Ships[i].Food}")));
    void Stake(int id)
    {
        var town=w.Towns[id];
        int free=100-town.ForceShares.Sum(e=>e.SharePercent);
        int owned=town.ForceShares.Where(e=>e.ForceId==w.PlayerForceId).Sum(e=>e.SharePercent);
        int facility=(town.FacilityBitmask&(1<<7))!=0?7:(town.FacilityBitmask&(1<<6))!=0?6:-1;
        if(free<=0||facility<0)return;
        Do(new EnterFacility(facility));
        if(s.Pending.Screen!=ScreenId.PalaceMenu){ELog("stake restricted");return;}
        for(int n=0;n<6;n++)
        {
            free=100-town.ForceShares.Sum(e=>e.SharePercent);
            owned=town.ForceShares.Where(e=>e.ForceId==w.PlayerForceId).Sum(e=>e.SharePercent);
            if(free<=0)break;
            Do(new ChooseMenuItem(owned==0?0:1));
            if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step==0)break;
            Do(new CommercialInvest(s.Pending.Step*Math.Min(free,s.Pending.MaxAmount/s.Pending.Step)));
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
            if(town.ForceShares.Where(e=>e.ForceId==w.PlayerForceId).Sum(e=>e.SharePercent)<=owned)break;
        }
        if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
        ELog($"stake {id} held {town.ForceShares.Where(e=>e.ForceId==w.PlayerForceId).Sum(e=>e.SharePercent)}, city {town.EconomyDev}/{town.MilitaryDev}");
    }
    void Fund(int days,bool commercial)
    {
        var town=w.Towns[fleet.CurrentTownId];
        Do(new EnterFacility(commercial?1:(town.FacilityBitmask&(1<<7))!=0?7:6));
        if(s.Pending.Screen!=(commercial?ScreenId.TradeMenu:ScreenId.PalaceMenu)){ELog("fund interrupted "+s.Pending.Screen);return;}
        for(int n=0;n<days&&gold.SeaAreaInfluence[5]<2000;n++)
        {
            if((commercial?town.EconomyDev:town.MilitaryDev)>=9999)break;
            if(commercial)Do(new SelectTradeMenu(1));else Do(new ChooseMenuItem(1));
            Need(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step>0,"East fund quote");
            Do(new CommercialInvest(s.Pending.MaxAmount));
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        }
        if(commercial&&s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
        else if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
        ELog($"fund {(commercial?"eco":"mil")} {town.EconomyDev}/{town.MilitaryDev} pool {town.EconomyInvestAccum}/{town.MilitaryInvestAccum}");
    }
    ELog("battle result");
    if(s.Pending.Screen==ScreenId.OceanSceneView&&s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
    if(s.Pending.Screen==ScreenId.OceanSceneView)
        Hop(49,"馬尼拉",new[]{(33379,8442),(33394,8425),(33410,8408),(33416,8392)},maneuver:true,radius:3,atSea:true,maxTicks:400);
    ELog("after battle dock");
    Need(fleet.CurrentTownId==49&&s.Pending.Screen==ScreenId.TownSceneView,"postwar Manila supplied");
    ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    // Retain combat fleet until a yard can fit/retire; use port resupply on short legs.
    Hop(56,"澳門",new[]{(33272,8392),(32888,7576),(32680,7544)},maneuver:true,maxTicks:2600);
    Stake(56);
    ELog("Macau stock");
    Hop(55,"泉州",new[]{(32888,7576),(33288,7288),(33320,7176)},maneuver:true,maxTicks:2600);
    Stake(55);
    Hop(54,"杭州",new[]{(33656,6808),(33656,6600),(33560,6600),(33480,6632)},maneuver:true,maxTicks:2600);
    Stake(54);
    ELog("returned Hangzhou");
    Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
    Do(new SelectShipyardMenu(5));
    Fund(13,true);
    Fund(6,false);
    if(gold.SeaAreaInfluence[5]<2000)
    {
        Hop(55,"泉州",new[]{(33560,6600),(33656,6600),(33656,6808),(33320,7176)},maneuver:true,maxTicks:2600);
        Fund(16,true); Fund(12,false);
        Hop(56,"澳門",new[]{(33288,7288),(32888,7576),(32680,7544)},maneuver:true,maxTicks:2600);
        Fund(18,true); Fund(12,false);
    }
    ELog($"gates E125={s.PlayedEvents.Contains(125)} E126={s.PlayedEvents.Contains(126)} E127={s.PlayedEvents.Contains(127)}");
    if(s.PlayedEvents.Contains(125)&&gold.SeaAreaInfluence[5]>=2000)
    {
        Hop(55,"泉州",new[]{(32888,7576),(33288,7288),(33320,7176)},maneuver:true,maxTicks:2600);
        Need(s.PlayedEvents.Contains(126),"E126 Quanzhou");
        Hop(54,"杭州",new[]{(33656,6808),(33656,6600),(33560,6600),(33480,6632)},maneuver:true,maxTicks:2600);
        Need(s.PlayedEvents.Contains(127),"E127 Hangzhou");
        if(args.Contains("--east-india-full")||args.Contains("--india-prep-before-E222"))
        {
            Do(new EnterFacility(3));
            while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
            Need(s.PlayedEvents.Contains(223),"Hangzhou E223 before map");
            ELog("INDIA E223 pre-map");
        }

        Do(new EnterFacility(11));
        foreach(int choice in new[]{0,2,1})
        {
            if(s.Pending.Screen!=ScreenId.EventChoiceMenu)break;
            Console.WriteLine("E222 Quiz "+string.Join(" / ",s.Pending.MenuOptions!.Select(m=>m.Index+":"+m.Text)));
            Do(new ChooseMenuItem(choice));
        }
        Need(Have(179)&&s.PlayedEvents.Contains(222),"E222 grants 179");
        if(s.Pending.Screen!=ScreenId.TownSceneView)Console.WriteLine($"EA after E222 {s.Pending.Screen} {s.Pending.Kind}");
        Do(new EnterFacility(8));
        Need(Have(160)&&s.PlayedEvents.Contains(261)&&!Have(197),"E261 gives map #160 only");
        if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
        ELog("E261 live map #160");
        Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
        while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 958 or 951 or 957 or 962 or 99)Answer(s.Pending.MsgId!=99&&s.Pending.MsgId!=962);
        Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
        int leg=0;
        (int X,int Y)[] path=[(33562,6602),(34032,6480),(34472,6184),(34472,5984),(34460,5762),(34355,5762),(34336,5784)];
        for(int tick=0;tick<1800;tick++)
        {
            var o=s.Screen.Ocean;
            Need(o!=null&&o.Water>0&&o.Food>0,"East proof open water and supplies");
            int dx=o!.FleetX-34312,dy=o.FleetY-5800;
            if(dx*dx+dy*dy<=31*31)
            {
                Do(new OpenExplore());
                Need(s.AnswerYesNo(true).Accepted,"East proof search consent");
                int found=-1;
                for(int j=0;s.Pending.Kind==PendingKind.EventDialog&&j<150;j++)
                {
                    if(s.Screen.FoundItem!=null)found=s.Screen.FoundItem.ItemId;
                    Need(s.Submit(new AdvanceDialog()).Accepted,"East proof search dialog");
                }
                Need(Have(197)&&found==197,"genuine #197 and discovery screen");
                ELog($"TRUE PROOF #197 at {o.FleetX}/{o.FleetY}");
                break;
            }
            var wp=path[leg];
            if(leg<path.Length-1&&Math.Abs(wp.X-o.FleetX)<=6&&Math.Abs(wp.Y-o.FleetY)<=6)wp=path[++leg];
            int heading=(int)Math.Round(Math.Atan2(wp.X-o.FleetX,-(wp.Y-o.FleetY))*128/Math.PI)&255;
            bool turning=Math.Abs(Signed(heading-o.Heading))>=12;
            if(o.HalfSail!=turning)Do(new ToggleHalfSail(turning));
            int trim=turning?64:Math.Clamp(Signed(o.WindAngle-heading)/2,-40,40)/4*4;
            int sail=Signed(o.SailAngle);
            if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
            Do(new SailStep(1,Heading:heading));
            if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
            if(tick%150==0)ELog($"search approach leg {leg}");
        }
        Need(Have(197),"East Asian proof search completed");
        if(args.Contains("--west-bridge"))
        {
            uint start=w.WorldTick;
            void Bridge(int id,string name,(int X,int Y)[] route,bool fromSea=false)
            {
                uint prev=w.WorldTick;
                if(!fromSea&&fleet.Fatigue>=30&&(w.Towns[fleet.CurrentTownId].FacilityBitmask&(1<<8))!=0)
                {
                    Do(new EnterFacility(8));Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(1));
                    while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                    Do(new SelectInnMenu(2));
                }
                Hop(id,name,route,maneuver:true,atSea:fromSea,maxTicks:4400);
                if(s.Pending.Screen==ScreenId.NavalBattleView)Console.WriteLine("West obstacle actual opposing commander "+string.Join(" / ",s.Screen.NavalBattle!.Ships.Where(x=>x.FleetId!=w.PlayerFleetId).Select(x=>w.Fleets[x.FleetId].CommanderPersonId).Distinct()));
                Need(fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0,"bridge docked "+name);
                Need(Have(196)&&Have(197),"both true proofs still held");
                ELog($"BRIDGE {name} leg {w.WorldTick-prev} from #197 {w.WorldTick-start}");
            }
            Bridge(54,"杭州",new[]{(34355,5762),(34460,5762),(34472,5984),(34472,6184),(34032,6480),(33562,6602),(33480,6632)},true);
            Bridge(55,"泉州",new[]{(33560,6600),(33656,6600),(33656,6808),(33320,7176)});
            Bridge(56,"澳門",new[]{(33288,7288),(32888,7576),(32680,7544)});
            Bridge(81,"吉阿丁",new[]{(32120,8840),(31944,8840)});
            AutoHop(47,"麻六甲");
            Need(Have(196)&&Have(197),"both proofs after Malacca berth");ELog("BRIDGE Malacca");
            Bridge(80,"阿鎮",new[]{(31224,9720),(30856,9352),(30792,9400)});
            Bridge(44,"錫蘭",new[]{(30856,9352),(29160,9352),(28856,9384),(28856,9256)});
            Bridge(42,"卡利亥特",new[]{(28456,9144),(28440,8853)});
            if(args.Contains("--combine-east-africa")){WestAfterProof();return;}
            if(args.Contains("--west-alex-full"))
            {
            Bridge(37,"摩加迪休",new[]{(25928,8536),(25832,8856),(25176,9800),(25016,9800)});
            Bridge(36,"莫三比克",new[]{(24552,11640)});
            Bridge(34,"索法拉",new[]{(24584,11864),(24016,12792),(23912,12784),(23896,12744)});
            Do(new EnterFacility(5));Do(new SelectGuildMenu(0));
            Console.WriteLine($"Sofala #166 home {w.Items[166].HomeTownId} flags {w.Items[166].Flags}; shop " + string.Join(",",s.Pending.ItemIds??[]));
            if(s.Pending.ItemIds?.Contains(166)==true)
            {
                Do(new SelectItemSlot(166));Do(new ConfirmItemInfo()); var cash=gold.TreasuryGold;
                Yes();Need(Have(166),"bought #166 at Sofala");
                Console.WriteLine($"Sofala bought #166: t{w.WorldTick}, cash {cash-gold.TreasuryGold}");
            }
            if(s.Pending.Screen==ScreenId.ItemSelectView)Do(new CancelItemSelect());
            if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
            if(Have(166))Do(new EnterFacility(9));
            Need(Have(196)&&Have(197),"carried East and SEA milestones into Africa");
            Console.WriteLine($"WEST CHECKPOINT t{w.WorldTick}: #166 {Have(166)}, ruin 11 {w.RuinStates[11]}, E154 {s.PlayedEvents.Contains(154)}");
            
            Need(Have(166)&&(w.RuinStates[11]&1)!=0,"Sofala checkpoint");
            Bridge(35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)});
            Bridge(33,"盧安達",new[]{(21960,13832),(21160,11960),(21448,11064)});
            Bridge(73,"聖多美",new[]{(20744,9976)});
            Bridge(29,"聖喬治",new[]{(20440,9304)});
            Do(new EnterFacility(11));
            Console.WriteLine($"Saint George: t{w.WorldTick}, #176 {Have(176)}, #165 {Have(165)}, E107 {s.PlayedEvents.Contains(107)}, E117 {s.PlayedEvents.Contains(117)}, Africa {gold.SeaAreaInfluence[2]}; "+string.Join("|",s.DialogLog.TakeLast(5).Select(x=>x.Text)));
            
            if(args.Contains("--alex-light"))
            {
                Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
                Do(new SelectShipyardMenu(1));
                foreach(var id in fleet.ShipInstanceIds.Where(x=>x!=208).Skip(1).ToArray())
                {
                    int index=Array.FindIndex(s.Pending.ShipChoices?.ToArray()??[],x=>x.ShipId==id&&x.Enabled);
                    Need(index>=0,"sell depleted escort before long westbound sailing");
                    Do(new SelectShipSlot(index));Yes();
                }
                if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
                Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(0));
                foreach(int slot in new[]{9,10,11,18})
                {
                    for(int n=0;n<8&&s.Screen.Remodel!.Rooms[slot]!=9;n++)Do(new RemodelAction(slot));
                    Need(s.Screen.Remodel!.Rooms[slot]==9,"make flagship broadside into supplies for westbound legs");
                }
                Do(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
                if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
                if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
                if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                ELog("reverted expedition to single supply flagship");
            }
            Do(new EnterFacility(8));Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(args.Contains("--alex-rest-30")?2:1));
            while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
            Do(new SelectInnMenu(2));Log("Saint George rest before long westbound leg");
            Bridge(72,"希拉雷奧湟",new[]{(19864,9560),(19016,9560),(18488,9160),(18488,8968)});
            Bridge(32,"綠角",new[]{(18136,8856),(18056,8376)});
            Bridge(31,"拉斯帕馬斯",new[]{(18056,7824),(17792,7560),(18056,7288),(17792,7024),(18056,6824),(18152,6824)});
            Bridge(13,"塞爾維亞",new[]{(19304,5976)});
            Bridge(12,"休達",new[]{(19248,6016),(19336,6016),(19384,6040)});
            Bridge(27,"阿爾及爾",new[]{(20328,5896)});
            PrepAlex();
            Bridge(28,"突尼斯",new[]{(20456,5800),(21160,5784),(21144,5880)});
            Bridge(17,"西拉庫薩",new[]{(21320,5848),(21656,5976),(21736,5880),(21704,5880)});
            Bridge(20,"克里特",new[]{(22360,6008),(22648,5976),(22808,6056)});
            Bridge(25,"亞力山卓",new[]{(22872,6008),(23448,6472)});
            PrepAlex();
            Do(new EnterFacility(9));
            foreach(string want in new[]{"三個全都明白","2","8","34"})
            {
                var opt=s.Pending.MenuOptions?.Where(x=>x.Enabled&&x.Text.Normalize(System.Text.NormalizationForm.FormKC).Contains(want,StringComparison.Ordinal)).ToArray();
                Need(s.Pending.Screen==ScreenId.EventChoiceMenu&&opt?.Length==1,$"Alexandria answer {want}");
                Do(new ChooseMenuItem(opt![0].Index));
            }
            Need(w.Persons[37].ForceId==w.PlayerForceId&&Have(175)&&s.PlayedEvents.Contains(254),"Alexandria #37/#175");
            Log("Alexandria #37 and #175; #166 held for Indian Ocean");
            if(args.Contains("--east-india-full"))
            {
                Console.WriteLine($"INDIA early gates E223={s.PlayedEvents.Contains(223)} E224={s.PlayedEvents.Contains(224)} items map160={Have(160)}/179={Have(179)}/167={Have(167)}/184={Have(184)}");
                Bridge(26,"的黎波里",new[]{(23424,6392),(22620,6192),(22440,6120),(21808,6144),(21592,6168),(21496,6328)});
                Bridge(28,"突尼斯",new[]{(21496,6200),(21384,5960),(21272,5848),(21144,5880)});
                Bridge(27,"阿爾及爾",new[]{(21160,5784),(20456,5800),(20328,5896)});
                Bridge(12,"休達",new[]{(19384,6040)});
                Bridge(13,"塞爾維亞",new[]{(19336,6016),(19248,6016),(19304,5976)});
                Bridge(31,"拉斯帕馬斯",new[]{(18152,6824)});
                Bridge(32,"綠角",new[]{(18056,6824),(17792,7024),(18056,7288),(17792,7560),(18056,7824),(18056,8376)});
                Bridge(72,"希拉雷奧湟",new[]{(18136,8856),(18488,8968)});
                Bridge(29,"聖喬治",new[]{(18488,9160),(19016,9560),(19864,9560),(20440,9304)});
                Bridge(73,"聖多美",new[]{(20744,9976)});
                Bridge(33,"盧安達",new[]{(21448,11064)});
                Do(new EnterFacility(8));Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(1));
                while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                Do(new SelectInnMenu(2));
                Bridge(35,"開普敦",new[]{(21160,11960),(21480,12460),(21594,12560),(21576,12660),(21496,12984),(21624,13576),(21960,13832),(22088,13832)});
                Bridge(34,"索法拉",new[]{(22168,13912),(23048,13816),(23768,13112),(23912,12784),(23896,12744)});
                Bridge(36,"莫三比克",new[]{(23912,12784),(24016,12792),(24584,11864),(24552,11640)});
                Bridge(37,"摩加迪休",new[]{(25016,9800)});
                Bridge(76,"索哥德拉",new[]{(25176,9800),(25832,8856),(26088,8784),(26100,8576),(26024,8584)});
                Bridge(40,"馬斯喀特",new[]{(26140,8550),(26920,7792),(26912,7416),(26744,7400),(26520,7368)});
                Bridge(41,"荷姆",new[]{(26344,7176),(26264,7000)});
                Bridge(38,"巴斯拉",new[]{(26200,7112),(25928,7112),(25368,6712)});
                Do(new EnterFacility(11));
                Need(s.PlayedEvents.Contains(225),"genuine E225");
                ELog("INDIA E225 Basra");
                Console.WriteLine($"E228={s.PlayedEvents.Contains(228)} choice "+string.Join(" / ",(s.Pending.MenuOptions??[]).Select(m=>m.Index+":"+m.Text)));
                if(s.Pending.Screen==ScreenId.EventChoiceMenu)Do(new ChooseMenuItem(0));
                IndiaBetween(true);
                Do(new EnterFacility(11));
                if(s.Pending.Screen==ScreenId.EventChoiceMenu)
                {
                    var choice=s.Pending.MenuOptions!.First(x=>x.Enabled&&x.Text.Contains("知道")&&!x.Text.Contains("不"));
                    Do(new ChooseMenuItem(choice.Index));
                }
                Need(s.PlayedEvents.Contains(226),"genuine E226 with #37 active");
                ELog("INDIA E226 Calicut");
                IndiaBetween(false);
                if(!Have(177))
                {
                    Do(new EnterFacility(11));
                    if(s.Pending.Screen==ScreenId.EventChoiceMenu)Do(new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text.Contains("拜託謝爾")).Index));
                }
                Need(Have(177),"genuine E228 awarded #177");
                ELog("INDIA Basra #177");
                Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
                Need(Have(158)&&s.PlayedEvents.Contains(258),"genuine Indian map #158");
                ELog("INDIA E258 map #158");
                if(args.Contains("--india-map-only"))return;
                if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                IndiaBetween(true);
                if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                Bridge(44,"錫蘭",new[]{(28456,9144),(28856,9384),(28856,9256)});
                Bridge(78,"馬德拉斯",new[]{(28728,9144),(28968,8728),(28936,8504)});
                Bridge(79,"馬斯利巴丹",new[]{(29160,8200),(29160,8136)});
                Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
                for(int n=0;n<700;n++)
                {
                    var o=s.Screen.Ocean;
                    Need(o!=null&&o.Water>0&&o.Food>0,"Indian proof safe approach");
                    int dx=o!.FleetX-w.Items[195].PosX,dy=o.FleetY-w.Items[195].PosY;
                    if(dx*dx+dy*dy<=33*33)
                    {
                        Do(new OpenExplore());
                        Need(s.AnswerYesNo(true).Accepted,"Indian proof search consent");
                        int found=-1;
                        for(int j=0;s.Pending.Kind==PendingKind.EventDialog&&j<150;j++)
                        {
                            if(s.Screen.FoundItem!=null)found=s.Screen.FoundItem.ItemId;
                            Need(s.Submit(new AdvanceDialog()).Accepted,"Indian proof search dialog");
                        }
                        Need(Have(195)&&found==195&&Have(196)&&Have(197),"genuine three proofs #195/#196/#197");
                        ELog($"TRUE PROOF #195 at {o.FleetX}/{o.FleetY}");
                        break;
                    }
                    int h=(int)Math.Round(Math.Atan2(29246-o.FleetX,-(8066-o.FleetY))*128/Math.PI)&255;
                    bool turn=Math.Abs(Signed(h-o.Heading))>=12;
                    if(turn!=o.HalfSail)Do(new ToggleHalfSail(turn));
                    int target=turn?64:Math.Clamp(Signed(o.WindAngle-h)/2,-40,40)/4*4;
                    int sail=Signed(o.SailAngle);
                    if(sail!=target)Do(new TurnSail(sail>target?-4:4));
                    Do(new SailStep(1,Heading:h));
                    if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
                }
                Need(Have(195),"Indian #195 happened");
                void IndiaBetween(bool east)
                {
                    if(east)
                    {
                        Bridge(41,"荷姆",new[]{(25928,7112),(26200,7112),(26264,7000)});
                        Bridge(40,"馬斯喀特",new[]{(26344,7176),(26520,7368)});
                        if(Have(158))
                        {
                            Do(new EnterFacility(8));
                            foreach(int stay in new[]{2,1})
                            {
                                Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(stay));
                                while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                            }
                            Do(new SelectInnMenu(2));
                            Bridge(77,"喀拉蚩",new[]{(26744,7400),(27360,7560),(27824,7744),(27880,7704)});
                            Bridge(43,"哥亞",new[]{(27880,7816),(28024,8120),(28248,8424)});
                        }
                        else
                        {
                        Bridge(43,"哥亞",new[]{(26744,7400),(28248,8424)});
                        }

                        Do(new EnterFacility(8));Do(new SelectInnMenu(1));Do(new SelectInnDaysMenu(2));
                        while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
                        Do(new SelectInnMenu(2));
                        Bridge(42,"卡利亥特",new[]{(28248,8728),(28440,8853)});
                    }
                    else
                    {
                        Bridge(43,"哥亞",new[]{(28248,8728),(28248,8424)});
                        Bridge(40,"馬斯喀特",new[]{(26744,7400),(26520,7368)});
                        Bridge(41,"荷姆",new[]{(26344,7176),(26264,7000)});
                        Bridge(38,"巴斯拉",new[]{(26200,7112),(25928,7112),(25368,6712)});
                    }
                }

            }

            void PrepAlex()
            {
                if(s.PlayedEvents.Contains(253))return;
                Do(new EnterFacility(4));
                if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                Console.WriteLine($"E253={s.PlayedEvents.Contains(253)} at {fleet.CurrentTownId} t{w.WorldTick}");
            }
            }
        }


    }
    Console.WriteLine("EA ports: "+string.Join(" | ",new[]{54,55,56,57,58,59,60,85,94}.Select(i=>$"{i}:{w.Towns[i].EconomyDev}/{w.Towns[i].MilitaryDev}/{w.Towns[i].TownFlags}: {string.Join(",",w.Towns[i].ForceShares.Where(f=>f.SharePercent>0).Select(f=>$"{f.ForceId}/{f.SharePercent}"))}")));
}

void HireEscort()
{
    uint start=w.WorldTick;
    Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
    int count=args.Contains("--four-escort")?4:3;
    for(int i=0;i<count;i++)
    {
        Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
        int idx=s.Screen.ShipSelect!.Rows.Single(x=>x.ShipTypeId==29&&x.Enabled).Index;
        Do(new SelectShipSlot(idx));Yes();Do(new ConfirmShipName($"伍丁護航{i+1}"));
        if(s.Pending.Kind==PendingKind.YesNo)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
    }
    ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    Need(ships.Length==count+1,"named new escorts activated");
    Do(new SelectShipyardMenu(3));
    for(int i=1;i<ships.Length;i++)
    {
        Do(new SelectShipSlot(i));
        foreach(var spec in new[]{(9,8),(10,8),(16,8),(18,7),(24,9),(25,9),(26,9),(30,9)})
        {
            for(int j=0;j<5&&s.Screen.Remodel!.Rooms[spec.Item1]!=spec.Item2;j++)Do(new RemodelAction(spec.Item1));
            Need(s.Screen.Remodel!.Rooms[spec.Item1]==spec.Item2,"escort room selected");
        }
        Do(new OpenCannonSelect());Do(new SelectCannon(5));Do(new RemodelAction(98));
        Do(new ConfirmRemodel());
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    Do(new SelectShipSlot(-1));Do(new LeaveFacility());
    Do(new EnterFacility(4));
    if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(4));
    Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Do(new SelectTavernMenu(2));Yes();
    int extra=0;
    for(int i=0;i<25&&s.Pending.Kind==PendingKind.YesNo;i++)
    {
        if(s.Pending.MsgId==99)Answer(false);
        else Answer(extra++<count*2);
    }
    int cap=s.Pending.CrewTarget;
    Need(s.Pending.Kind==PendingKind.CrewAlloc&&cap>=134+120*count,"public recruits for escorts");
    for(int i=0;i<ships.Length;i++)Do(new AdjustCrewAlloc(i,i==0?134:120));
    Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();Do(new SelectTavernMenu(4));
    Console.WriteLine($"FLEET READY {start}->{w.WorldTick}, "+string.Join(" | ",ships.Select(h=>$"{h.ShipTypeId}/{h.CannonId}/{h.SailorCount}/{h.RoomTypes.Count(r=>r==9)}/{h.Durability}")));
}

void ArmLong()
{
    var town=w.Towns[54];
    uint original=w.WorldTick;
    // Military investment is a normal public action; monthly development may cap.
    Do(new EnterFacility(6));Need(s.Pending.Screen==ScreenId.PalaceMenu,"Hangzhou palace");
    for(int n=0;n<17&&town.MilitaryDev<7000;n++)
    {
        Do(new ChooseMenuItem(1));
        Need(s.Pending.Kind==PendingKind.Amount&&s.Pending.MaxAmount>0,"live military quote");
        Do(new CommercialInvest(s.Pending.MaxAmount));
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    Do(new ChooseMenuItem(7));
    Need(town.MilitaryDev>=7000,"month settlement military 7000");
    Do(new EnterFacility(2));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
    Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(0));
    Do(new OpenCannonSelect());Do(new SelectCannon(5));
    // Fit the first layer of armor in the same order.
    Do(new RemodelAction(98));
    Do(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Do(new SelectShipSlot(-1));Do(new LeaveFacility());
    Need(ships[0].CannonId==5,"long gun installed legally");
    Console.WriteLine($"ARM LONG {original}->{w.WorldTick} military {town.MilitaryDev}, hull {ships[0].Durability}, cannon {ships[0].CannonId}");
}

void HireNewWorldEscort()
{
    uint start=w.WorldTick;
    Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
    int count=2;
    for(int i=0;i<count;i++)
    {
        Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
        var offers=s.Screen.ShipSelect!.Rows.Where(x=>x.Enabled).ToArray();
        Console.WriteLine("NEW WORLD esc hulls: "+string.Join("|",offers.Select(x=>$"{x.ShipTypeId}/{x.Index}")));
        int idx=offers.OrderByDescending(x=>x.ShipTypeId).First().Index;
        Do(new SelectShipSlot(idx));Yes();Do(new ConfirmShipName($"伍丁護航{i+1}"));
        if(s.Pending.Kind==PendingKind.YesNo)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
    }
    ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    Need(ships.Length==count+1,"named new escorts activated");
    Do(new SelectShipyardMenu(3));
    for(int i=1;i<ships.Length;i++)
    {
        Do(new SelectShipSlot(i));
        foreach(var spec in new[]{(9,8),(10,8),(16,8),(18,7),(24,9),(25,9),(26,9),(30,9)})
        {
            for(int j=0;j<5&&s.Screen.Remodel!.Rooms[spec.Item1]!=spec.Item2;j++)Do(new RemodelAction(spec.Item1));
            Need(s.Screen.Remodel!.Rooms[spec.Item1]==spec.Item2,"escort room selected");
        }
        Do(new OpenCannonSelect());Do(new SelectCannon(5));Do(new RemodelAction(98));
        Do(new ConfirmRemodel());
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    Do(new SelectShipSlot(-1));Do(new LeaveFacility());
    Do(new EnterFacility(4));
    if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(4));
    Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Do(new SelectTavernMenu(2));Yes();
    int extra=0;
    for(int i=0;i<25&&s.Pending.Kind==PendingKind.YesNo;i++)
    {
        if(s.Pending.MsgId==99)Answer(false);
        else Answer(extra++<count*2);
    }
    int cap=s.Pending.CrewTarget;
    Need(s.Pending.Kind==PendingKind.CrewAlloc&&cap>=134+120*count,"public recruits for escorts");
    for(int i=0;i<ships.Length;i++)Do(new AdjustCrewAlloc(i,i==0?134:120));
    Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();Do(new SelectTavernMenu(4));
    Console.WriteLine($"FLEET READY {start}->{w.WorldTick}, "+string.Join(" | ",ships.Select(h=>$"{h.ShipTypeId}/{h.CannonId}/{h.SailorCount}/{h.RoomTypes.Count(r=>r==9)}/{h.Durability}")));
}

void WarDeck54()
{
    bool veracruz=fleet.CurrentTownId==65&&args.Contains("--newworld-arm");
    var h=w.Ships[fleet.ShipInstanceIds[0]];
    uint start=w.WorldTick, before=gold.TreasuryGold;
    Do(new EnterFacility(2));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
    Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(0));
    foreach(int slot in new[]{9,10,11,18})
    {
        for(int n=0;n<5&&s.Screen.Remodel!.Rooms[slot]!=8;n++)Do(new RemodelAction(slot));
        Need(s.Screen.Remodel!.Rooms[slot]==8,"arm four broadside rooms");
    }
    Do(new OpenCannonSelect());
    var cannon=veracruz?s.Screen.Remodel!.Cannons.Single(c=>c.CannonId==5):s.Screen.Remodel!.Cannons.OrderByDescending(c=>c.Power).First();
    Do(new SelectCannon(cannon.CannonId));if(veracruz)Do(new RemodelAction(98));
    var layout=s.Screen.Remodel!;
    Console.WriteLine($"Hangzhou refit quote #{cannon.CannonId}, {layout.Days} days, fee {layout.Cost}, stores {layout.Rooms.Count(r=>r==9)}.");
    Do(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Do(new SelectShipSlot(-1));Do(new LeaveFacility());
    Do(new EnterFacility(4));
    if(s.Pending.Screen==ScreenId.TownSceneView){Console.WriteLine("Hangzhou tavern story: "+string.Join("|",s.DialogLog.TakeLast(4).Select(x=>x.Text)));Do(new EnterFacility(4));}
    Do(new SelectTavernMenu(1));
    if(s.Pending.Kind==PendingKind.YesNo)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Do(new SelectTavernMenu(2));Yes();
    int acceptedExtra=0;
    for(int j=0;j<7&&s.Pending.Kind==PendingKind.YesNo;j++)
    {
        if(s.Pending.MsgId==99)Answer(false);
        else Answer(acceptedExtra++<1);
    }
    Need(s.Pending.Kind==PendingKind.CrewAlloc&&s.Pending.CrewTarget>=134,"recruits enough for battle config");
    int available=s.Pending.CrewTarget;
    Do(new AdjustCrewAlloc(0,134));Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
    Do(new SelectTavernMenu(4));
    Do(new OpenDeck());Put(18,35);Put(8,24);Put(0,33);Put(3,veracruz?14:32);Do(new DeckOp(DeckOpKind.Leave));
    Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962)Answer(false);
    Console.WriteLine($"WAR READY t{start}->{w.WorldTick}; net {(long)before-gold.TreasuryGold}; captain {w.FlagshipCabinPersonIds[14]}, gunner {w.FlagshipCabinPersonIds[18]}, helm {w.FlagshipCabinPersonIds[8]}, navigator {w.FlagshipCabinPersonIds[7]}; crew {h.SailorCount}/{available}, cannon {h.CannonId}, water/food {h.Water}/{h.Food}; E154 {s.PlayedEvents.Contains(154)}.");
}

void TriggerAfricaGate()
{
    if(s.PlayedEvents.Contains(124)||gold.SeaAreaInfluence[2]<2000)return;
    Do(new EnterFacility(0));if(s.Pending.Screen==ScreenId.PlazaMenu)Do(new LeaveFacility());
    Console.WriteLine($"AFRICA 2K port {fleet.CurrentTownId}, t{w.WorldTick} inf {gold.SeaAreaInfluence[2]}, E124 {s.PlayedEvents.Contains(124)}.");
}
void GrowProofPort(int id,int num)
{
    var town=w.Towns[id];var t=w.WorldTick;var prior=gold.SeaAreaInfluence[2];int paid=0;
    foreach(bool eco in new[]{true,false})
    {
        if(gold.SeaAreaInfluence[2]>=2000)break;
        Do(new EnterFacility(eco?1:7));
        if(s.Pending.Screen!=(eco?ScreenId.TradeMenu:ScreenId.PalaceMenu))continue;
        for(int n=0;n<num && gold.SeaAreaInfluence[2]<2000;n++)
        {
            int d=eco?town.EconomyDev:town.MilitaryDev;
            uint p=eco?town.EconomyInvestAccum:town.MilitaryInvestAccum;
            if(d>=9999 || p>=20*(10000-d)*(d/1000+10)/2)break;
            if(eco)Do(new SelectTradeMenu(1));else Do(new ChooseMenuItem(1));
            if(s.Pending.Kind!=PendingKind.Amount)break;
            int fee=s.Pending.MaxAmount/s.Pending.Step*s.Pending.Step;
            Do(new CommercialInvest(fee));paid+=fee;
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        }
        if(eco&&s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
        else if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    }
    Console.WriteLine($"PROOF GROWTH {id} t{t}->{w.WorldTick}, paid {paid}, inf {prior}->{gold.SeaAreaInfluence[2]}, E/M {town.EconomyDev}/{town.MilitaryDev}, pools {town.EconomyInvestAccum}/{town.MilitaryInvestAccum}");
}

void FundAfrica(int id)
{
    if(!args.Contains("--fund-africa"))return;
    var town=w.Towns[id];
    int Owned()=>town.ForceShares.Where(f=>f.ForceId==w.PlayerForceId).Sum(f=>(int)f.SharePercent);
    int Before()=>gold.SeaAreaInfluence[2];
    var tick=w.WorldTick;var start=Before();var cash=gold.TreasuryGold;int publicCost=0;
    if(!s.PlayedEvents.Contains(189) && Before()<1000)
    {
        if(town.ForceShares.Sum(f=>(int)f.SharePercent)<100)
        {
            Do(new EnterFacility(7));
            if(s.Pending.Screen==ScreenId.PalaceMenu)
            {
                for(int n=0;n<6;n++)
                {
                    Do(new ChooseMenuItem(Owned()==0?0:1));
                    if(s.Pending.Kind!=PendingKind.Amount)break;
                    int spare=100-town.ForceShares.Sum(f=>(int)f.SharePercent);
                    int bags=Math.Min(spare,s.Pending.MaxAmount/s.Pending.Step);
                    publicCost+=bags*s.Pending.Step;Do(new CommercialInvest(bags*s.Pending.Step));
                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                    if(bags==0 || town.ForceShares.Sum(f=>(int)f.SharePercent)>=100)break;
                }
                if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
            }
        }
        if(Owned()>=30 && Before()<1000)
        {
            var plan=id switch {37=>18,36=>13,34=>4,33=>8,73=>24,_=>0};
            foreach(bool eco in new[]{true,false})
            {
                if(plan==0||Before()>=1000)break;
                Do(new EnterFacility(eco?1:7));
                if(s.Pending.Screen!=(eco?ScreenId.TradeMenu:ScreenId.PalaceMenu))continue;
                for(int n=0;n<plan && Before()<1000;n++)
                {
                    if(eco)Do(new SelectTradeMenu(1));else Do(new ChooseMenuItem(1));
                    if(s.Pending.Kind!=PendingKind.Amount)break;
                    var paid=s.Pending.MaxAmount/s.Pending.Step*s.Pending.Step;publicCost+=paid;Do(new CommercialInvest(paid));
                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                }
                if(eco&&s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                else if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
            }
        }
    }
    if(id!=29 && Before()>=1000 && !s.PlayedEvents.Contains(189))
    {
        Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(false);
        if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
    }
    Console.WriteLine($"AFRICA FUND {id}: t{tick}->{w.WorldTick}, cash {cash}->{gold.TreasuryGold}, paid {publicCost}, inf {start}->{Before()}, own {Owned()}, E/M {town.EconomyDev}/{town.MilitaryDev}, pools {town.EconomyInvestAccum}/{town.MilitaryInvestAccum}, E189 {s.PlayedEvents.Contains(189)}, {s.Pending.Screen}");
}

void RollGrowth(int id,int days,bool commercial=false,int area=4,int threshold=2000)
{
    var port=w.Towns[id]; int Dev()=>commercial?port.EconomyDev:port.MilitaryDev;
    uint Pool()=>commercial?port.EconomyInvestAccum:port.MilitaryInvestAccum;
    var initial=Dev();uint dt=w.WorldTick, paid=0;
    int prior=gold.SeaAreaInfluence[area];
    Do(new EnterFacility(commercial?1:area==0&&(w.Towns[id].FacilityBitmask&(1<<6))!=0?6:7));Need(s.Pending.Screen==(commercial?ScreenId.TradeMenu:ScreenId.PalaceMenu),"investment menu open");
    for(int n=0;n<days&&gold.SeaAreaInfluence[area]<threshold;n++)
    {
        if(commercial)Do(new SelectTradeMenu(1));else Do(new ChooseMenuItem(1));
        Need(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step>0,"fund quote");
        int amount=s.Pending.MaxAmount;
        if(Dev()>=9999){Do(new CommercialInvest(0));break;}
        Do(new CommercialInvest(amount)); paid+=(uint)amount;
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    if(commercial&&s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    else if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    Console.WriteLine($"Growth at {id}: t{dt}->{w.WorldTick}, paid {paid}; {(commercial?"eco":"mil")} {initial}->{Dev()}, pool {Pool()}; area {area}: {prior}->{gold.SeaAreaInfluence[area]}");
}

void AutoHop(int id,string name)
{
    uint start=w.WorldTick;
    Do(new EnterFacility(3));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    Do(new SelectPierMenu(0));Do(new SelectDepartMenu(1));
    Do(new OpenRouteMapTownInfo(id));if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null)Do(new PickRouteMapOverlap(0));
    Do(new ConfirmAutoSailMove());
    for(int i=0;i<2200&&(fleet.CurrentTownId!=id||(fleet.NavigationFlags&8)!=0);i++)
    {
        if((id==35||id==33&&args.Contains("--combine-east-africa"))&&(args.Contains("--africa-escort")||args.Contains("--combine-east-africa"))&&s.Pending.Screen==ScreenId.NavalBattleView)
        {
            if(!TryAfricaRetreat())RunAfricaBattle();
            if(fleet.CurrentTownId!=id && s.Screen.Ocean is not null)
            {
                var pts=id==33?new[]{(21448,11064)}:new[]{(21160,11960),(21960,13832),(22088,13832)};
                var ocean=s.Screen.Ocean;
                var index=ocean.FleetY>=13100?1:0;
                Hop(id,name,pts.Skip(index).ToArray(),maneuver:true,atSea:true,maxTicks:5500);
                return;
            }
        }
        Do(new SailStep(1));
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            if(s.Pending.Text?.Contains(name)==true)Yes();
            else if(s.Pending.MsgId==99||s.Pending.MsgId is >=70 and <=76)Answer(false);
            else Need(false,"unexpected auto route prompt");
        }
    }
    if(fleet.CurrentTownId!=id||(fleet.NavigationFlags&8)!=0)Console.WriteLine($"Auto stop {fleet.PosX}/{fleet.PosY} flags {fleet.NavigationFlags}; "+string.Join("|",s.DialogLog.TakeLast(7).Select(x=>x.Text)));
    Need(fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0,"named auto berth");
    Log($"Auto to {name} ({w.WorldTick-start} ticks)");
}

void SetupLight()
{
    uint start=w.WorldTick, cash=gold.TreasuryGold;
    Do(new EnterFacility(3));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Answer(false);
    if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
    Need(s.PlayedEvents.Contains(232)&&w.Persons[24].ForceId==w.PlayerForceId,"actual opening Ian E232");
    Do(new EnterFacility(2));
    if(s.Pending.Screen==ScreenId.EventChoiceMenu)
        Do(new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text=="不，夠了。").Index));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
    Do(new SelectShipyardMenu(1));
    foreach(int id in new[]{8,9})
    {
        int index=Array.FindIndex(s.Pending.ShipChoices?.ToArray()??[],x=>x.ShipId==id&&x.Enabled);
        Need(index>=0,"sell active escort");
        Do(new SelectShipSlot(index));Yes();
    }
    if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
    Need(s.Pending.Screen==ScreenId.ShipyardMenu,"back from sale");
    Console.WriteLine($"Basra escort sales: +{gold.TreasuryGold-cash} at t{w.WorldTick}");
    Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(0));
    foreach(int control in new[]{66,67,68})Do(new RemodelAction(control));
    foreach(int slot in new[]{9,10,11,16,17,18,22})
    {
        for(int i=0;i<5&&s.Screen.Remodel!.Rooms[slot]!=9;i++)Do(new RemodelAction(slot));
        Need(s.Screen.Remodel!.Rooms[slot]==9,"make all 11 holds supply");
    }
    var layout=s.Screen.Remodel!;
    Console.WriteLine($"Light refit quote {layout.Cost}, days {layout.Days}, sails {string.Join("/",layout.Sail)}, stores {layout.Rooms.Count(x=>x==9)}");
    Do(new ConfirmRemodel());
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Do(new SelectShipSlot(-1));Do(new LeaveFacility());
    ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    Need(ships.Length==1&&ships[0].RoomTypes.Count(r=>r==9)==11,"one supply-packed flagship");
    Do(new OpenCrewAlloc());Do(new AdjustCrewAlloc(0,56));Do(new ConfirmCrewAlloc());
    if(s.Pending.Kind==PendingKind.YesNo)Yes();
    Need(ships[0].SailorCount==56,"assigned 56 to flagship");
    Do(new OpenDeck());Put(8,35);Put(21,34);Put(3,33);Put(0,24);Do(new DeckOp(DeckOpKind.Leave));
    Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962)Answer(false);
    Log($"Light setup t{start}");
}
void Put(int slot,int person)
{
    Do(new DeckOp(DeckOpKind.Slot,slot));
    var panel=s.Screen.Panel as RecommendPanel;
    int i=Array.FindIndex(panel?.Candidates.ToArray()??[],x=>x.PersonId==person);
    Console.WriteLine($"Deck slot {slot}, {panel?.RoomName}/{panel?.Threshold}, candidates "+string.Join(",",panel?.Candidates.Select(x=>$"{x.PersonId}/{x.Value}")??[]));
    Need(i>=0,$"eligible #{person} in slot {slot}");
    Do(new PanelOp(PanelOpKind.Pick,i));
}

void PrepareMalacca()
{
    uint before=gold.TreasuryGold,t=w.WorldTick;
    Do(new EnterFacility(2));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
    Do(new SelectShipyardMenu(3));
    foreach(var job in new[]{(0,new[]{(9,8),(10,8),(11,8),(16,7),(17,7),(23,7),(24,9),(30,9)}),(1,new[]{(16,9),(18,9),(22,9),(23,9)}),(2,new[]{(17,9),(24,9)})})
    {
        Do(new SelectShipSlot(job.Item1));
        foreach(var change in job.Item2)
        {
            for(int i=0;i<5&&s.Screen.Remodel!.Rooms[change.Item1]!=change.Item2;i++)Do(new RemodelAction(change.Item1));
            Need(s.Screen.Remodel!.Rooms[change.Item1]==change.Item2,"actual preparation room change");
        }
        if(job.Item1==0)
        {
            Do(new OpenCannonSelect());
            var most=s.Screen.Remodel!.Cannons.OrderByDescending(o=>o.Power).First();
            Do(new SelectCannon(most.CannonId));
        }
        Do(new ConfirmRemodel());
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    Do(new SelectShipSlot(-1));Do(new LeaveFacility());
    Console.WriteLine($"Malacca prep t{t}->{w.WorldTick}, net {before-gold.TreasuryGold}; hull supply/guns/sailors "+
        string.Join("|",ships.Select(h=>$"{h.RoomTypes.Count(x=>x==9)}/{h.RoomTypes.Count(x=>x==8)}/{h.SailorCount}")));
    Do(new EnterFacility(4));Do(new SelectTavernMenu(1));
    if(s.Pending.Kind==PendingKind.YesNo)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Do(new SelectTavernMenu(2));Yes();
    for(int i=0;i<9&&s.Pending.Kind==PendingKind.YesNo;i++)Answer(s.Pending.MsgId!=99&&i<5);
    Need(s.Pending.Kind==PendingKind.CrewAlloc,"Malacca hiring");
    int available=s.Pending.CrewTarget;
    var desired=available>=275?new[]{131,80,64}:new[]{available*131/275,available*80/275,available-available*131/275-available*80/275};
    for(int i=0;i<desired.Length;i++)Do(new AdjustCrewAlloc(i,desired[i]));
    Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();Do(new SelectTavernMenu(4));
    Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,18));
    var rec=s.Screen.Panel as RecommendPanel;
    Console.WriteLine("Actual gunner options: "+string.Join("|",rec?.Candidates.Select(x=>$"{x.PersonId}/{x.Value}")??[]));
    int gunner=Array.FindIndex(rec?.Candidates.ToArray()??[],x=>x.PersonId!=w.FlagshipCabinPersonIds[14]);
    if(gunner>=0)Do(new PanelOp(PanelOpKind.Pick,gunner));
    else Do(new PanelOp(PanelOpKind.Close));
    Do(new DeckOp(DeckOpKind.Leave));
    Log("Malacca after repairs, refit and recruitment");
    Console.WriteLine($"Captain at 14: {w.FlagshipCabinPersonIds[14]}; gunner at 18: {w.FlagshipCabinPersonIds[18]}; flagship cannon {ships[0].CannonId}");
}

bool Try163IfReady()
{
    if(gold.SeaAreaInfluence[4]<1000)return false;
    Do(new EnterFacility(3));
    Console.WriteLine($"SEA checkpoint: E163={s.PlayedEvents.Contains(163)}, t{w.WorldTick}, SEA {gold.SeaAreaInfluence[4]}, dock {fleet.CurrentTownId}, cash {gold.TreasuryGold}.");
    return s.PlayedEvents.Contains(163);
}

void GetEmptyShares(int id)
{
    int spare=100-w.Towns[id].ForceShares.Sum(f=>(int)f.SharePercent);
    int start=gold.SeaAreaInfluence[4];uint paid=gold.TreasuryGold, t=w.WorldTick;
    if(id<=10&&args.Contains("--north-after-three")&&spare<=0)return;
    Do(new EnterFacility((args.Contains("--north-map")||id<=10&&args.Contains("--north-after-three")) ? ((w.Towns[id].FacilityBitmask & (1<<6))!=0?6:7) : (id is 52 or 54 or 57?6:7)));
    Need(s.Pending.Screen==ScreenId.PalaceMenu,"governor for real share buy");
    for(int j=0;j<5&&spare>0;j++)
    {
        Do(new ChooseMenuItem(j==0?0:1));
        Need(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step>0,"offer for real share buy");
        int bags=Math.Min(spare,s.Pending.MaxAmount/s.Pending.Step);
        if(bags==0){Do(new CommercialInvest(0));break;}
        Do(new CommercialInvest(bags*s.Pending.Step));
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        int remaining=100-w.Towns[id].ForceShares.Sum(f=>(int)f.SharePercent);
        if(remaining>=spare)break;
        spare=remaining;
    }
    if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    Console.WriteLine($"Funding port {id}: t{t}->{w.WorldTick}, net treasury {(long)paid-gold.TreasuryGold}; SEA {start}->{gold.SeaAreaInfluence[4]}, owned "+w.Towns[id].ForceShares.Where(f=>f.ForceId==w.PlayerForceId).Sum(f=>(int)f.SharePercent));
}

bool Have(int id)=>(w.Items[id].Flags&4)!=0;
void Need(bool condition,string tag)
{if(!condition)throw new InvalidOperationException($"{tag}: t{s.World.WorldTick}, {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}");}
void ArmAfricaEscort(int port=29)
{
    uint start=w.WorldTick;
    var town=w.Towns[port]; var money=gold.TreasuryGold;
    Do(new EnterFacility(7));
    for(int n=0;n<(port==29?40:65) && town.MilitaryDev<7000;n++)
    {
        Do(new ChooseMenuItem(1));Need(s.Pending.Kind==PendingKind.Amount,"Saint George arms quote");
        Do(new CommercialInvest(s.Pending.MaxAmount/s.Pending.Step*s.Pending.Step));
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    Do(new ChooseMenuItem(7));Need(town.MilitaryDev>=7000,"Saint George artillery development available");
    Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
    int count=5-fleet.ShipInstanceIds.Count(x=>x!=208);
    for(int i=0;i<count;i++)
    {
        Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
        int idx=s.Screen.ShipSelect!.Rows.Single(x=>x.ShipTypeId==4&&x.Enabled).Index;
        Do(new SelectShipSlot(idx));Yes();Do(new ConfirmShipName($"伍丁護航{i+1}"));
        if(s.Pending.Kind==PendingKind.YesNo)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
    }
    ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    Need(ships.Length==5,"named new escorts activated");
    Do(new SelectShipyardMenu(3));
    for(int i=0;i<ships.Length;i++)
    {
        if(i==0&&port!=29){Console.WriteLine($"NW existing flagship {ships[0].ShipTypeId}, cannon {ships[0].CannonId}, guns {ships[0].RoomTypes.Count(x=>x==8)}; layout retained");continue;}
        Do(new SelectShipSlot(i));
        if(i!=0)foreach(int control in new[]{66,67,68})Do(new RemodelAction(control));
        foreach(var spec in i==0?new[]{(9,8),(10,8),(16,8),(17,8),(18,7)}:new[]{(9,8),(10,8),(16,8),(18,7),(22,9),(23,9),(24,9),(25,9),(26,9),(30,9)})
        {
            for(int j=0;j<5&&s.Screen.Remodel!.Rooms[spec.Item1]!=spec.Item2;j++)Do(new RemodelAction(spec.Item1));
            Need(s.Screen.Remodel!.Rooms[spec.Item1]==spec.Item2,"escort room selected");
        }
        Do(new OpenCannonSelect());Do(new SelectCannon(5));Do(new RemodelAction(98));
        Do(new ConfirmRemodel());
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    Do(new SelectShipSlot(-1));Do(new LeaveFacility());
    Do(new EnterFacility(4));
    if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(4));
    Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Do(new SelectTavernMenu(2));Yes();
    int extra=0;
    for(int i=0;i<25&&s.Pending.Kind==PendingKind.YesNo;i++)
    {
        if(s.Pending.MsgId==99)Answer(false);
        else Answer(extra++<count*2);
    }
    int cap=s.Pending.CrewTarget;
    Need(s.Pending.Kind==PendingKind.CrewAlloc&&cap>=(port==29?134+120*count:220),$"public recruits for escorts: actual {cap}");
    var panel=s.Screen.CrewAlloc!;
    var allocation=panel.Rows.Select((r,i)=>Math.Min(r.Capacity,port==29?(i==0?100:90):i==0?Math.Min(112,cap/3):Math.Min(90,(cap-Math.Min(112,cap/3))/(panel.Rows.Count-1)))).ToArray();
    Console.WriteLine("AFRICA recruited " + cap + "; crew capacities " + string.Join(",",panel.Rows.Select(r=>r.Capacity))+" goals "+string.Join(",",allocation));
    foreach(var step in panel.StepsTo(allocation))Do(step);
    Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();Do(new SelectTavernMenu(4));
    Console.WriteLine($"AFRICA FLEET READY {start}->{w.WorldTick}, net {money-gold.TreasuryGold}, "+string.Join(" | ",ships.Select(h=>$"{h.ShipTypeId}/{h.CannonId}/{h.SailorCount}/{h.RoomTypes.Count(r=>r==9)}/{h.Durability}")));
}

void RunAfricaBattle()
{
    int orbit=0;var t=w.WorldTick;
    double Dist(double x,double y)=>Math.Sqrt(x*x+y*y);
    int Bearing(double x,double y)=>(int)Math.Round(Math.Atan2(x,-y)*128/Math.PI)&255;
    for(int n=0;n<8500;n++)
    {
        PlayerAction? action=null;
        if(s.Pending.Kind==PendingKind.YesNo){Answer(false);continue;}
        if(s.Pending.Screen==ScreenId.BootyCargoView)action=new CancelBootyCargo();
        else if(s.Pending.Screen==ScreenId.DeckPersonnelView&&s.Screen.Panel is DeckPanel {VictoryFlash:true})action=new DeckOp(DeckOpKind.EventAdvance);
        else if(s.Pending.Screen==ScreenId.BoardingView)action=new ContinueBoarding();
        else if(s.Pending.Screen==ScreenId.DuelView)action=new ContinueDuel();
        else if(s.Pending.Kind==PendingKind.CrewAlloc)
        {
            if(args.Contains("--carib-peace-escort")&&Have(193))
            {
                var pan=s.Screen.CrewAlloc!;
                foreach(var step in pan.StepsTo(pan.AveragePreset()))Need(s.Submit(step).Accepted,"redistribute surviving active ships");
            }
            else
            {
            var count=s.Pending.CrewTarget;
            for(int j=0;j<ships.Length;j++){int q=count/(ships.Length-j);Need(s.Submit(new AdjustCrewAlloc(j,q)).Accepted,"redistribute surviving crew");count-=q;}
            }
            action=new ConfirmCrewAlloc();
        }
        else if(s.Pending.Screen==ScreenId.NavalBattleView)
        {
            var v=s.Screen.NavalBattle!;
            var me=v.Ships.FirstOrDefault(a=>a.FleetId==w.PlayerFleetId);
            var enemies=v.Ships.Where(a=>a.Side is 2 or 3 && a.Durability>0&&a.BattleState is not(4 or 5 or 6)).ToArray();
            if(me!=null && enemies.Length!=0)
            {
                var foe=enemies.FirstOrDefault(a=>a.MobileSlot%5==0&&args.Contains("--med-proof-after-four")&&w.Fleets[a.FleetId].CommanderPersonId==44)??enemies.FirstOrDefault(a=>a.MobileSlot%5==0)??enemies[0];
                var near=enemies.MinBy(a=>Dist(a.FineX-me.FineX,a.FineY-me.FineY))!;
                var r=Dist(foe.FineX-me.FineX,foe.FineY-me.FineY);
                int b=Bearing(foe.FineX-me.FineX,foe.FineY-me.FineY), off=r>82?24:r<62?90:64;
                bool spaceFlex=args.Contains("--santo-flex") && foe.FleetId is 41 or 22 or 40 or 23 or 38 && ReadyForE88();
                if (spaceFlex || w.Fleets[foe.FleetId].CommanderPersonId==44 && args.Contains("--med-space44")) {
                    if (n%60==0) Console.WriteLine($"SPACING {foe.FleetId} t{w.WorldTick} own {me.Durability}/{me.SailorCount} foe {foe.Durability}/{foe.SailorCount} range {r:F1} nearest {Dist(near.FineX-me.FineX,near.FineY-me.FineY):F1}");
                    off = r>91?36:r<73?105:64;
                }
                if(orbit==0)orbit=Math.Abs(Signed(b+off-me.Heading))<=Math.Abs(Signed(b-off-me.Heading))?1:-1;
                int ideal=r>103?b:(b+orbit*off)&255;
                if(Dist(near.FineX-me.FineX,near.FineY-me.FineY)<(spaceFlex||args.Contains("--med-space44")&&w.Fleets[foe.FleetId].CommanderPersonId==44?45:31))ideal=(Bearing(near.FineX-me.FineX,near.FineY-me.FineY)+128)&255;
                int steer=Enumerable.Range(0,32).Select(i=>i*8).Append(ideal).MinBy(h=>{
                    double an=h*Math.PI/128,dx=16*Math.Sin(an),dy=-16*Math.Cos(an);
                    var closest=enemies.Min(a=>Dist(a.FineX-me.FineX-dx,a.FineY-me.FineY-dy));
                    return Math.Abs(Signed(h-ideal))+Math.Abs(Signed(h-me.Heading))/4+(closest<19?180:closest<31?60:0);
                });
                if(n%150==0)Console.WriteLine($"AFRICA FIGHT n{n} t{w.WorldTick}, flagship {me.Durability}/{me.SailorCount}, foe {foe.Durability}/{foe.SailorCount}, r{r:F1}");
                var o=s.Screen.Ocean;
                if(o!=null)
                {
                    if(o.HalfSail)Need(s.Submit(new ToggleHalfSail(false)).Accepted,"combat open sails");
                    int trim=Math.Clamp(Signed(o.WindAngle-me.Heading)/2,-48,48)/4*4,sail=Signed(o.SailAngle);
                    if(trim!=sail)Need(s.Submit(new TurnSail(sail>trim?-4:4)).Accepted,"combat sail trim");
                }
                action=new SailStep(1,Heading:steer,BattleFrames:1);
            } else action=new SailStep(1,BattleFrames:1);
        }
        if(action==null)break;
        var submit=s.Submit(action);Need(submit.Accepted,$"live cape battle {action}: {submit.Reason}");
        for(int j=0;s.Pending.Kind==PendingKind.EventDialog;j++)Need(j<350&&s.Submit(new AdvanceDialog()).Accepted,"live battle dialogue");
    }
    var scans=string.Join("|",s.EventScans.Where(x=>x.Kind==2).TakeLast(4).Select(x=>$"{x.W2}/{x.W3}"));
    Console.WriteLine($"AFRICA BATTLE OUTCOME {t}->{w.WorldTick}; {s.Pending.Screen}, {scans}, crew {ships.Sum(h=>h.SailorCount)}");
    Need(s.Screen.Ocean!=null&&s.Pending.Screen!=ScreenId.NavalBattleView&&s.Pending.Kind==PendingKind.Action,"battle closed and ocean available");
}

bool TryAfricaRetreat()
{
    var ww=s.World.WorldTick;
    if(!args.Contains("--fund-africa-proof")||s.Pending.Screen!=ScreenId.NavalBattleView)return false;
    if(args.Contains("--combine-east-africa"))
    {
        if(args.Contains("--porto-early-exit")&&Have(193)&&s.PlayedEvents.Contains(181)&&!s.PlayedEvents.Contains(183)&&s.Screen.NavalBattle!.Ships.Any(x=>x.Side is 2 or 3)) Console.WriteLine($"PORTO NEAR t{w.WorldTick} {fleet.PosX}/{fleet.PosY} public retreat"); else if(args.Contains("--med-exit182")&&Have(182)&&!Have(193)&&s.Screen.NavalBattle!.Ships.Any(x=>x.Side is 2 or 3))Console.WriteLine($"MED LEG ACTUAL #182 t{w.WorldTick} E12 {s.PlayedEvents.Contains(12)} withdrawing at {fleet.PosX}/{fleet.PosY}"); else if(!s.Screen.NavalBattle!.Ships.Any(x=>x.FleetId<w.Fleets.Length&&w.Fleets[x.FleetId].CommanderPersonId==197))return false;
    }
    else if(!s.PlayedEvents.Contains(124))return false;
    var start=s.Screen.NavalBattle!.Ships.First(x=>x.FleetId==w.PlayerFleetId);
    for(int frame=0;frame<3000;frame++)
    {
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
        if(s.Pending.Screen!=ScreenId.NavalBattleView)break;
        var shipsNow=s.Screen.NavalBattle!.Ships;
        var own=shipsNow.FirstOrDefault(x=>x.FleetId==w.PlayerFleetId); if(own is null){Console.WriteLine($"Retreat ends with flagship absent at {w.WorldTick}, frame {frame}");break;}
        var enemy=shipsNow.First(x=>x.Side!=own.Side);
        double dx=own.FineX-enemy.FineX,dy=own.FineY-enemy.FineY; int h=Math.Abs(dx)>Math.Abs(dy)?(dx>0?64:192):(dy>0?128:0);
        var oo=s.Screen.Ocean;
        if(oo is not null){
            if(oo.HalfSail)Need(s.Submit(new ToggleHalfSail(false)).Accepted,"open sails to withdraw");
            int target=Math.Clamp(Signed(oo.WindAngle-own.Heading)/2,-48,48)/4*4,sail=Signed(oo.SailAngle);
            if(target!=sail)Need(s.Submit(new TurnSail(sail>target?-4:4)).Accepted,"trim against visible wind");
        }
        var result=s.Submit(new SailStep(1,Heading:h,BattleFrames:1));
        Need(result.Accepted,"public retreat maneuver");
        for(int n=0;s.Pending.Kind==PendingKind.EventDialog;n++)Need(n<350&&s.Submit(new AdvanceDialog()).Accepted,"retreat dialogue");
    }
    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Console.WriteLine($"AFRICA RETREAT {ww}->{w.WorldTick}, initial crew {start.SailorCount}, now {ships.Sum(x=>x.SailorCount)}, screen {s.Pending.Screen}");
    Need(s.Screen.Ocean!=null&&s.Pending.Screen!=ScreenId.NavalBattleView&&s.Pending.Kind==PendingKind.Action,"return to ocean after retreat");
    return true;
}
void Do(PlayerAction a)
{
    if(s.World.WorldTick==17520&&a is SailStep)Console.WriteLine($"D365: position {s.World.Fleets[s.World.PlayerFleetId].PosX}/{s.World.Fleets[s.World.PlayerFleetId].PosY}; cash {s.World.Forces[s.World.PlayerForceId].TreasuryGold}; SEA {s.World.Forces[s.World.PlayerForceId].SeaAreaInfluence[4]}; items "+string.Join(",",new[]{167,178,184,185,192,193,194,195,196,197,198}.Where(i=>(s.World.Items[i].Flags&4)!=0)));
    if(args.Contains("--fund-2k")&&s.World.WorldTick>=9130&&s.Pending.Screen==ScreenId.NavalBattleView&&!saekiActive&&!newWorldRetreatActive
        &&!(newWorldReturning&&s.Screen.NavalBattle?.Ships.All(u=>u.FleetId==s.World.PlayerFleetId)==true))
    {
        Console.WriteLine("Encounter "+string.Join(" | ",s.Screen.NavalBattle?.Ships.Select(x=>$"{x.FleetId}/{s.World.Fleets[x.FleetId].CommanderPersonId}/{x.ForceName}/{x.ShipSlot}")??[])+$"; t{s.World.WorldTick}");
        Need(false,"stop at encounter to compare route");
    }
    var result=s.Submit(a);Need(result.Accepted,$"{a} {result.Reason}");
    for(int n=0;s.Pending.Kind==PendingKind.EventDialog;n++)
        Need(n<300&&s.Submit(new AdvanceDialog()).Accepted,"advance dialogue");
}
void Answer(bool yes)
{
    Need(s.Pending.Kind==PendingKind.YesNo&&s.AnswerYesNo(yes).Accepted,"answer");
    for(int n=0;s.Pending.Kind==PendingKind.EventDialog;n++)
        Need(n<300&&s.Submit(new AdvanceDialog()).Accepted,"advance dialogue");
}
void Yes()=>Answer(true);
void Log(string label)=>Console.WriteLine($"{label}: t{w.WorldTick}, {gold.TreasuryGold} gold, crew {ships.Sum(x=>x.SailorCount)}, water/food {ships.Sum(x=>x.Water)}/{ships.Sum(x=>x.Food)}, fatigue {fleet.Fatigue}");
void Invest(int facility,(int menu,int bags)[] moves)
{
    Do(new EnterFacility(facility));
    foreach(var (menu,bags) in moves)
    {
        Do(new ChooseMenuItem(menu));
        int cost=s.Pending.Step*bags;
        Need(s.Pending.Kind==PendingKind.Amount&&cost>0&&cost<=s.Pending.MaxAmount&&gold.TreasuryGold>=cost,"live investment quote");
        Do(new CommercialInvest(cost));
        if(s.Pending.MsgId==99&&s.Pending.Kind==PendingKind.YesNo)Answer(false);
    }
    Do(new ChooseMenuItem(7));
}
void RetreatIndia()
{
    uint start=w.WorldTick;bool mapNow=Have(158),proofNow=Have(195);
    Console.WriteLine($"INDIA retreat encounter t{start}, E31={s.PlayedEvents.Contains(31)}, E12={s.PlayedEvents.Contains(12)}; opponents "+string.Join("|",s.Screen.NavalBattle!.Ships.Where(x=>x.FleetId!=w.PlayerFleetId).Select(x=>$"{w.Fleets[x.FleetId].CommanderPersonId}:{x.Durability}/{x.SailorCount}")));
    for(int frame=0;frame<4500;frame++)
    {
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
        if(s.Pending.Screen!=ScreenId.NavalBattleView)break;
        var ss=s.Screen.NavalBattle!.Ships;
        var me=ss.FirstOrDefault(x=>x.FleetId==w.PlayerFleetId);
        Need(me!=null,"flagship exists before retreat");
        var near=ss.Where(x=>x.Side is 2 or 3&&x.Durability>0).OrderBy(x=>Math.Pow(me!.FineX-x.FineX,2)+Math.Pow(me.FineY-x.FineY,2)).FirstOrDefault();
        if(near==null)
        {
            Do(new SailStep(1,BattleFrames:1));
            continue;
        }
        double dx=me!.FineX-near.FineX,dy=me.FineY-near.FineY;
        int h=Math.Abs(dx)>Math.Abs(dy)?(dx>0?64:192):(dy>0?128:0);
        if(s.Screen.Ocean is {} so)
        {
            if(so.Anchored)Do(new ToggleAnchor(false));
            if(so.HalfSail)Do(new ToggleHalfSail(false));
            int trim=Math.Clamp(Signed(so.WindAngle-h)/2,-60,60)/4*4,sail=Signed(so.SailAngle);
            if(trim!=sail)Do(new TurnSail(sail>trim?-4:4));
        }
        Do(new SailStep(1,Heading:h,BattleFrames:1));
    }
    if(s.Pending.Screen==ScreenId.CrewAllocView&&s.Screen.CrewAlloc is {} ca)
    {
        int remaining=s.Pending.CrewTarget;var counts=new int[ca.Rows.Count];
        for(int i=0;i<counts.Length;i++)
        {
            counts[i]=Math.Min(remaining,Math.Min(ca.Rows[i].Capacity,i==0?85:60));
            remaining-=counts[i];
        }
        foreach(var a in ca.StepsTo(counts))Do(a);
        Do(new ConfirmCrewAlloc());
        if(s.Pending.Kind==PendingKind.YesNo)Answer(true);
    }
    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Console.WriteLine($"INDIA true retreat {start}->{w.WorldTick}, screen {s.Pending.Screen}, hull {ships[0].Durability}, fatigue {fleet.Fatigue}; "+string.Join("|",s.DialogLog.TakeLast(6).Select(q=>q.Text)));
    ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    Console.WriteLine($"INDIA battle close #182={Have(182)}, E12={s.PlayedEvents.Contains(12)}, results "+string.Join("|",s.EventScans.Where(x=>x.Kind==2).TakeLast(5).Select(x=>$"{x.W2}/{x.W3}")));

    Need((s.Pending.Screen==ScreenId.OceanSceneView||args.Contains("--hormuz-coast-rejoin")&&s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=70 and <=76)&&Have(195)==proofNow&&Have(158)==mapNow&&Have(196)&&Have(197)&&(!fiveIndiaActive||Have(192)&&Have(193)&&Have(194)),"India retreat preserved all actual proofs");
    if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
}

int EnemyShare(int town,int rival)=>town>=0&&town<w.Towns.Length?w.Towns[town].ForceShares.Where(x=>x.ForceId==rival).Sum(x=>(int)x.SharePercent):0;
int EnemyMarketFloor(int town,int rival)=>w.Forces[rival].CapitalTownId==town
    ?w.Fleets.Count(z=>z.CommanderPersonId<w.Persons.Length&&w.Persons[z.CommanderPersonId].ForceId==rival&&(z.NavigationFlags&1)==0)
    :0;

// Leaves the trade menu open for the caller. No sailing, event manipulation or implied victory.
(int Before,int After,int Floor,int Capital,int Investments,string Stop) SqueezeEnemyAtPort(int town,int rival,int maxInvestments=8)
{
    int before=EnemyShare(town,rival),count=0;
    string stop="investment limit";
    if(fleet.CurrentTownId!=town||(fleet.NavigationFlags&8)!=0)stop="not berthed at requested port";
    else if(EnemyShare(town,w.PlayerForceId)<=0)stop="no existing market stake";
    else if(gold.DiplomaticStates[rival]!=2)stop="not at war";
    else if(before<=EnemyMarketFloor(town,rival))stop="already at/below commercial floor";
    else {
        if(s.Pending.Screen!=ScreenId.TradeMenu)Do(new EnterFacility(1));
        for(;count<maxInvestments;) {
            if(s.Pending.Screen!=ScreenId.TradeMenu){stop="trade unavailable/interrupted";break;}
            if(fleet.CurrentTownId!=town||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[rival]!=2||EnemyShare(town,w.PlayerForceId)<=0){stop="port, war or share changed";break;}
            int old=EnemyShare(town,rival);
            if(old<=EnemyMarketFloor(town,rival)){stop="commercial floor reached";break;}
            Do(new SelectTradeMenu(1));
            if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0){stop="no positive quote";break;}
            Do(new CommercialInvest(s.Pending.MaxAmount));count++;
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
            int now=EnemyShare(town,rival),floor=EnemyMarketFloor(town,rival);
            Console.WriteLine($"SQUEEZE rival #{rival}, town #{town} t{w.WorldTick}: {old}->{now}, floor {floor}, capital #{w.Forces[rival].CapitalTownId}");
            if(now<=floor){stop="commercial floor reached";break;}
            if(now>=old){stop="no net reduction";break;}
        }
    }
    return (before,EnemyShare(town,rival),EnemyMarketFloor(town,rival),w.Forces[rival].CapitalTownId,count,stop);
}

bool ReadyForE88()=>Have(187)&&s.PlayedEvents.Contains(121)&&new[]{192,193,194,196,197}.All(Have);

void E88EarlyMarket()
{
    int Sh(int t,int force)=>w.Towns[t].ForceShares.Where(x=>x.ForceId==force).Sum(x=>(int)x.SharePercent);
    int Total(int t)=>w.Towns[t].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>(int)x.SharePercent);
    bool Known(int t)=>(w.Towns[t].TownFlags&2)!=0;
    bool Contract(int t)=>Known(t)&&Sh(t,w.PlayerForceId)==0&&Total(t)<100&&(w.Towns[t].FacilityBitmask&192)!=0&&w.Towns[t].ForceShares.Any(x=>x.ForceId==26);
    var rules=new Uw4.Core.Rules.ShipRules(new Uw4.Core.Rules.RuleContext(s.World,data.Texts,null!,GameOptions.Original));
    Console.WriteLine($"EARLY E88 market read t{w.WorldTick}, {s.Pending.Screen}; neutral {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
    foreach(int t in new[]{61,62,63,64,65,66,67,68,70,71})
      Console.WriteLine($"EARLY E88 portfolio {t} {w.TownStatics[t].Name}: known {Known(t)}, total {Total(t)}, ours {Sh(t,w.PlayerForceId)}, #18 {Sh(t,18)}, #19 {Sh(t,19)}, contract {Contract(t)}, mil {w.Towns[t].MilitaryDev}, facilities {w.Towns[t].FacilityBitmask}");
    foreach(int rival in new[]{18,19}){
      var foe=w.Forces[rival];
      Console.WriteLine($"EARLY E88 rivalry {rival}: capital {foe.CapitalTownId}, treasury {foe.TreasuryGold}, known-leader {w.Persons[rival==18?53:54].TalkMark}");
      foreach(var (f,id) in w.Fleets.Select((f,k)=>(f,k)).Where(x=>x.f.CommanderPersonId<w.Persons.Length&&w.Persons[x.f.CommanderPersonId].ForceId==rival&&(x.f.NavigationFlags&1)==0)){
        var es=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,rules,id);
        Console.WriteLine($"EARLY E88 fleet {rival}/{id} x/y {f.PosX}/{f.PosY} town {f.CurrentTownId}->{f.ActionTargetTownId} live {es?.IsLive}, units {es?.Count}, hp {es?.Hull}, crew {es?.Crew}");
      }
    }
    if(args.Contains("--e88-first19")){E88First19();return;}
    if(args.Contains("--e88-early-declare-18")){
      E88EarlyDeclare18();
      return;
    }
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    int target=63;
    if(!Contract(63)&&Contract(62)){
       Hop(62,"聖多明尼加",new[]{(12648,7912),(12600,7880),(12424,8008),(12296,7992),(12296,7976)},maneuver:true,maxTicks:950);
       target=62;
    }
    if(!Contract(target)||s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=target||(fleet.NavigationFlags&8)!=0){
      Console.WriteLine($"EARLY E88 no immediate peaceful contract at #{target}; no early declaration");
      return;
    }
    int facility=(w.Towns[target].FacilityBitmask&128)!=0?7:6;
    int before=Total(target);uint tick=w.WorldTick,cash=gold.TreasuryGold;
    Do(new EnterFacility(facility));
    if(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)==true){
       Do(new ChooseMenuItem(0));
       if(s.Pending.Kind==PendingKind.Amount)Do(new CommercialInvest(s.Pending.MaxAmount));
       if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    Console.WriteLine($"EARLY E88 peaceful market #{target} t{tick}->{w.WorldTick}, gross {(long)cash-gold.TreasuryGold}, total {before}->{Total(target)}, our share {Sh(target,w.PlayerForceId)}, #18 {Sh(target,18)} #19 {Sh(target,19)}; neutral {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}; all proofs {ReadyForE88()}");
}

void E88First19()
{
    if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=63||(gold.DiplomaticStates[18]!=0||gold.DiplomaticStates[19]!=0))return;
    Hop(61,"哈瓦那",new[]{(12648,7912),(11448,7400),(10872,7400),(10840,7400),(10856,7416)},maneuver:true,maxTicks:3000);
    Need(fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0,"Havana neutral letter berth");
    int room=Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)6);
    if(room<0)return;
    if(w.FlagshipCabinPersonIds[room]==236){
      Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,room));
      if(s.Screen.Panel is RecommendPanel c){
         int index=Enumerable.Range(0,c.Candidates.Count).Where(k=>c.Candidates[k].PersonId!=w.ProtagonistId).OrderByDescending(k=>c.Candidates[k].Value).DefaultIfEmpty(-1).First();
         if(index>=0)Do(new PanelOp(PanelOpKind.Pick,index));
      }
      if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
    }
    uint sent=w.WorldTick;
    Do(new EnterFacility(5));
    if(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==2&&x.Enabled)==true)Do(new SelectGuildMenu(2));
    if(s.Pending.Screen==ScreenId.LetterMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==4&&x.Enabled)==true){
      Do(new ChooseMenuItem(4));
      if(s.Pending.Screen==ScreenId.SelectForceView&&s.Screen.Panel is SelectListPanel list&&list.Ids.Contains(19)){
        Do(new ChooseMenuItem(Array.IndexOf(list.Ids.ToArray(),19)));
        if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine($"EARLY E88 letter text {s.Pending.Text}");Yes();}
      }
    }
    if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
    if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    var due=w.SchemeSlots.Where(x=>x.Kind==4&&x.ForceA==w.PlayerForceId&&x.ForceB==19).Select(x=>x.ExpireTick).DefaultIfEmpty().Min();
    Console.WriteLine($"EARLY E88 letter #19 t{sent}->{w.WorldTick}, due {due}, war {gold.DiplomaticStates[19]}, other rival {gold.DiplomaticStates[18]}, screen {s.Pending.Screen}");
    if(due==0||s.Pending.Screen!=ScreenId.TownSceneView)return;
    if(gold.DiplomaticStates[19]!=2){
       Do(new EnterFacility(8));
       for(int j=0;j<14&&gold.DiplomaticStates[19]!=2&&s.Pending.Screen==ScreenId.InnMenu;j++){
          Do(new SelectInnMenu(0));
          if(s.Pending.Kind==PendingKind.YesNo&&!s.Pending.Text!.Contains("停戰"))Answer(s.Pending.MsgId!=99);
          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
       }
       if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
    }
    Console.WriteLine($"FIRST19 war t{w.WorldTick} #19 {gold.DiplomaticStates[19]} #18 {gold.DiplomaticStates[18]}, screen {s.Pending.Screen}");
    if(gold.DiplomaticStates[19]!=2||gold.DiplomaticStates[18]!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
    foreach(int t in new[]{64,65,66,67,68,70})Console.WriteLine($"FIRST19 post-declare town {t}: known {(w.Towns[t].TownFlags&2)!=0}, military {w.Towns[t].MilitaryDev}, shares "+string.Join("|",w.Towns[t].ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}")));
    foreach(var (x,n) in w.Fleets.Select((x,n)=>(x,n)).Where(z=>z.x.CommanderPersonId<w.Persons.Length&&w.Persons[z.x.CommanderPersonId].ForceId==19&&(z.x.NavigationFlags&1)==0))
       Console.WriteLine($"FIRST19 post-declare fleet {n} at {x.PosX}/{x.PosY} {x.CurrentTownId}->{x.ActionTargetTownId} nav {x.NavigationFlags}");
    if(!args.Contains("--first19-scout"))return;
    Do(new EnterFacility(3));
    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
    if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    first19Scout=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try { Hop(66,"美利達外海",new[]{(10840,7400),(10856,7240),(10664,7256),(10240,7512),(10160,7544)},maneuver:true,maxTicks:1000); }
    finally {first19Scout=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Console.WriteLine($"FIRST19 scout t{w.WorldTick} at {fleet.PosX}/{fleet.PosY}, screen {s.Pending.Screen}, town defense {w.Towns[66].MilitaryDev}, #19 {EnemyShare(66,19)}, #18 status {gold.DiplomaticStates[18]}, all proofs {ReadyForE88()}; hull/sailor/water/food "+string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}")));

    if(!args.Contains("--first19-city")||s.Pending.Screen!=ScreenId.OceanSceneView||gold.DiplomaticStates[18]!=0||gold.DiplomaticStates[19]!=2||!ReadyForE88())return;
    int Dist(int x,int y)=>Math.Max(Math.Abs(fleet.PosX-x),Math.Abs(fleet.PosY-y));
    if(Dist(10072,7608)>180||EnemyShare(66,19)!=100||w.Towns[66].MilitaryDev>2400)return;
    void NearPort(){
        first19Approach=true;earlyE88SafeSail=true;
        try {if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false)); Hop(66,"美利達",new[]{(10088,7592),(10072,7608)},maneuver:true,atSea:true,maxTicks:340);}
        finally {first19Approach=false;earlyE88SafeSail=false;}
    }
    NearPort();
    var enemies=s.Screen.NavalBattle?.Ships.Where(x=>x.Side is 2 or 3).ToArray()??[];
    Console.WriteLine($"FIRST19 contact t{w.WorldTick} at {fleet.PosX}/{fleet.PosY}, screen {s.Pending.Screen}, under fire {w.UnderFireTownId}, opponents "+string.Join("|",enemies.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
    if(s.Pending.Screen!=ScreenId.NavalBattleView||w.UnderFireTownId!=66||enemies.Length!=0)return;
    E88SantoSiege(66,19,3600);
    if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(66,w.PlayerForceId)<=0)return;
    NearPort();
    Console.WriteLine($"FIRST19 berth t{w.WorldTick} #{fleet.CurrentTownId} nav {fleet.NavigationFlags} screen {s.Pending.Screen}, #19 {EnemyShare(66,19)}, ours {EnemyShare(66,w.PlayerForceId)}, #18 status {gold.DiplomaticStates[18]}, proofs {ReadyForE88()}.");
    if(fleet.CurrentTownId!=66||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=0)return;
    Console.WriteLine($"FIRST19 Merida normal commerce {SqueezeEnemyAtPort(66,19,5)}; t{w.WorldTick}, #18 status {gold.DiplomaticStates[18]}, proofs {ReadyForE88()}");

    if(args.Contains("--first19-next-market")) First19NextMarket();
}

void First19NextMarket()
{
    int Total19(int t)=>w.Towns[t].ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent);
    void Sample(string mark){
        foreach(int t in new[]{64,65,66,67,68,70})Console.WriteLine($"FIRST19 NEXT {mark} {t} t{w.WorldTick}: D{w.Towns[t].MilitaryDev}, known {(w.Towns[t].TownFlags&2)!=0}, total {Total19(t)}, shares "+string.Join("|",w.Towns[t].ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}")));
        foreach(var (f,k) in w.Fleets.Select((f,k)=>(f,k)).Where(z=>z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19&&(z.f.NavigationFlags&1)==0))
            Console.WriteLine($"FIRST19 NEXT {mark} fleet {k} at {f.PosX}/{f.PosY} {f.CurrentTownId}->{f.ActionTargetTownId} nav {f.NavigationFlags}");
    }
    Sample("start");
    if(gold.DiplomaticStates[18]!=0||gold.DiplomaticStates[19]!=2||EnemyShare(66,19)!=0||Total19(66)!=100||!ReadyForE88())return;
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    int target=70;
    bool ClearPort()=>!w.Fleets.Any(f=>f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==19&&(f.NavigationFlags&1)==0&&(f.CurrentTownId==target&&(f.NavigationFlags&8)==0||Math.Max(Math.Abs(f.PosX-10472),Math.Abs(f.PosY-8216))<330));
    if(!ClearPort()||EnemyShare(target,19)!=100||w.Towns[target].MilitaryDev>2350){Console.WriteLine("FIRST19 NEXT rejected #70 latest local risk/market");return;}
    Do(new EnterFacility(3));
    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
    if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    void Toward70(bool sea, (int,int)[] path, int limit){
        first19Approach=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
        try {if(sea&&s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));Hop(70,"特盧希優",path,maneuver:true,atSea:sea,maxTicks:limit);}
        finally {first19Approach=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    }
    first19TrujilloExterior=true;
    try {Toward70(false,new[]{(10088,7592),(10240,7512),(10520,7624),(10504,8000)},1100);}
    finally {first19TrujilloExterior=false;}
    Sample("exterior");
    if(s.Pending.Screen!=ScreenId.OceanSceneView||!ClearPort()||Math.Max(Math.Abs(fleet.PosX-10504),Math.Abs(fleet.PosY-8000))>40){Console.WriteLine($"FIRST19 NEXT stopped outside {fleet.PosX}/{fleet.PosY} t{w.WorldTick} {s.Pending.Screen}");return;}
    Toward70(true,new[]{(10488,8200),(10472,8216)},440);
    var foes=s.Screen.NavalBattle?.Ships.Where(x=>x.Side is 2 or 3).ToArray()??[];
    Console.WriteLine($"FIRST19 NEXT contact t{w.WorldTick}, under fire {w.UnderFireTownId}, screen {s.Pending.Screen}, actual hostiles "+string.Join("|",foes.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
    if(s.Pending.Screen==ScreenId.NavalBattleView){
        if(w.UnderFireTownId!=70||foes.Length!=0||!ClearPort()||gold.DiplomaticStates[18]!=0)return;
        E88SantoSiege(70,19,3300);
        if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(70,w.PlayerForceId)<=0)return;
        Toward70(true,new[]{(10488,8200),(10472,8216)},340);
    }
    if(fleet.CurrentTownId!=70||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=0||EnemyShare(70,w.PlayerForceId)<=0)return;
    Console.WriteLine($"FIRST19 NEXT normal commerce #70 {SqueezeEnemyAtPort(70,19,5)}; t{w.WorldTick}, #18 status {gold.DiplomaticStates[18]}, proofs {ReadyForE88()}");
    Sample("finished");
}
void E88EarlyDeclare18()
{
    if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=(args.Contains("--john-first-havana")?61:63)||gold.DiplomaticStates[18]!=0)return;
    if(!args.Contains("--john-first-havana"))Hop(61,"哈瓦那",new[]{(12648,7912),(11448,7400),(10872,7400),(10840,7400),(10856,7416)},maneuver:true,maxTicks:3000);
    Need(fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0,"Havana neutral letter berth");
    int room=Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)6);
    if(room<0)return;
    if(w.FlagshipCabinPersonIds[room]==236){
      Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,room));
      if(s.Screen.Panel is RecommendPanel c){
         int index=Enumerable.Range(0,c.Candidates.Count).Where(k=>c.Candidates[k].PersonId!=w.ProtagonistId).OrderByDescending(k=>c.Candidates[k].Value).DefaultIfEmpty(-1).First();
         if(index>=0)Do(new PanelOp(PanelOpKind.Pick,index));
      }
      if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
    }
    uint sent=w.WorldTick;
    Do(new EnterFacility(5));
    if(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==2&&x.Enabled)==true)Do(new SelectGuildMenu(2));
    if(s.Pending.Screen==ScreenId.LetterMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==4&&x.Enabled)==true){
      Do(new ChooseMenuItem(4));
      if(s.Pending.Screen==ScreenId.SelectForceView&&s.Screen.Panel is SelectListPanel list&&list.Ids.Contains(18)){
        Do(new ChooseMenuItem(Array.IndexOf(list.Ids.ToArray(),18)));
        if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine($"EARLY E88 letter text {s.Pending.Text}");Yes();}
      }
    }
    if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
    if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    var due=w.SchemeSlots.Where(x=>x.Kind==4&&x.ForceA==w.PlayerForceId&&x.ForceB==18).Select(x=>x.ExpireTick).DefaultIfEmpty().Min();
    Console.WriteLine($"EARLY E88 letter #18 t{sent}->{w.WorldTick}, due {due}, war {gold.DiplomaticStates[18]}, other rival {gold.DiplomaticStates[19]}, screen {s.Pending.Screen}");
    if(due==0||s.Pending.Screen!=ScreenId.TownSceneView)return;
    neutralSaintJohnStage=true;earlyE88SafeSail=true;
    try{Hop(63,"聖約翰",new[]{(10864,7408),(10872,7400),(11448,7400),(12648,7912),(12664,7928)},maneuver:true,maxTicks:2200);}
    finally{neutralSaintJohnStage=false;earlyE88SafeSail=false;}
    Console.WriteLine($"EARLY E88 after letter sail t{w.WorldTick}: #18 war {gold.DiplomaticStates[18]}, #19 {gold.DiplomaticStates[19]}, screen {s.Pending.Screen}, berth {fleet.CurrentTownId}/{fleet.NavigationFlags}, ours at #63 {EnemyShare(63,w.PlayerForceId)}, foe {EnemyShare(63,18)}");
    if(fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
    if(gold.DiplomaticStates[18]!=2){
       Do(new EnterFacility(8));
       for(int j=0;j<4&&gold.DiplomaticStates[18]!=2&&s.Pending.Screen==ScreenId.InnMenu;j++){
         Do(new SelectInnMenu(0));
         if(s.Pending.Kind==PendingKind.YesNo&&!s.Pending.Text!.Contains("停戰"))Answer(s.Pending.MsgId!=99);
         if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
       }
       if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
    }
    if(s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==2)Console.WriteLine($"EARLY E88 first armed market #{fleet.CurrentTownId}: {SqueezeEnemyAtPort(63,18,5)}, existing proofs {ReadyForE88()}, t{w.WorldTick}");
    if(args.Contains("--e88-early-santo")&&EnemyShare(63,18)==0)E88EarlySanto();
}

void SantoCoverOne()
{
    if((args.Contains("--john-first-havana")?s.Pending.Screen is not (ScreenId.TradeMenu or ScreenId.TownSceneView):w.WorldTick!=126435)||fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||EnemyShare(62,w.PlayerForceId)!=100||!ReadyForE88())return;
    if(args.Contains("--santo-flex")){
        string Hold(int t)=>$"#{t} known {(w.Towns[t].TownFlags&2)!=0} m{w.Towns[t].MilitaryDev} "+string.Join("/",w.Towns[t].ForceShares.Where(x=>x.ForceId!=26).Select(q=>$"{q.ForceId}:{q.SharePercent}"));
        void Trace(string label)=>Console.WriteLine($"FLEX {label} t{w.WorldTick} {fleet.PosX}/{fleet.PosY} {s.Pending.Screen} ready={ReadyForE88()} wars {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]} "+string.Join(" ",new[]{61,62,63,64}.Select(Hold))+" "+string.Join(",",new[]{22,41}.Select(i=>$"F{i}:{w.Fleets[i].PosX}/{w.Fleets[i].PosY}→{w.Fleets[i].ActionTargetTownId}")));
        Trace("base");
        if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
        if(s.Pending.Screen!=ScreenId.TownSceneView)return;
        Console.WriteLine($"FLEX facilities mask {w.Towns[62].FacilityBitmask}");
        earlyE88SafeSail=true;earlyHavanaVacancy=true;
        try{ Hop(64,"牙買加",new[]{(12296,7992),(12328,8040),(11640,8104),(11496,8040),(11480,8024)},maneuver:true,maxTicks:800); }
        finally{earlyE88SafeSail=false;earlyHavanaVacancy=false;}
        Trace("contact");
        if(s.Pending.Screen==ScreenId.NavalBattleView){
            var opp=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
            Console.WriteLine($"FLEX opponents {w.UnderFireTownId} "+string.Join("|",opp.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
            if(opp.Length>0 && opp.All(x=>x.FleetId==41||x.FleetId==22)&&opp.Select(x=>x.FleetId).Distinct().Count()==1 && w.UnderFireTownId==98){
                RunAfricaBattle();
                ships=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>w.Ships[k]).ToArray();
                Trace("post");
                int Free(int k)=>100-w.Towns[k].ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent);
                if(s.Pending.Screen!=ScreenId.OceanSceneView||!ReadyForE88()||gold.DiplomaticStates[19]!=0||Free(64)<=0||ships.Length<4)return;
                earlyE88SafeSail=true; earlyHavanaVacancy=true;
                try{if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));Hop(64,"牙買加",new[]{(11640,8104),(11496,8040),(11480,8024)},maneuver:true,maxTicks:800,atSea:true);}
                finally{earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                Trace("Jamaica");
                if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=64||(fleet.NavigationFlags&8)!=0||Free(64)<=0||gold.DiplomaticStates[19]!=0)return;
                Do(new EnterFacility((w.Towns[64].FacilityBitmask&128)!=0?7:6));
                if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)!=true)return;
                Do(new ChooseMenuItem(0));
                if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0)return;
                Do(new CommercialInvest(s.Pending.MaxAmount));
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
                Trace("contract");
                if(EnemyShare(64,w.PlayerForceId)>0&&gold.DiplomaticStates[19]==0&&s.Pending.Screen==ScreenId.TownSceneView)Console.WriteLine($"FLEX buy64 {SqueezeEnemyAtPort(64,18,4)}");
                Trace("settled");
                if(EnemyShare(64,18)!=0||gold.DiplomaticStates[19]!=0||Free(61)<=0||!ReadyForE88())return;
                if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                earlyE88SafeSail=true;earlyHavanaVacancy=true;
                try{Hop(61,"哈瓦那",new[]{(11464,8040),(11336,8072),(10776,7768),(10536,7544),(10792,7384),(10840,7400),(10856,7416)},maneuver:true,maxTicks:1450);}
                finally{earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                Trace("Havana");
                if(s.Pending.Screen==ScreenId.NavalBattleView){
                    var actual=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                    Console.WriteLine($"FLEX Havana actual {w.UnderFireTownId} "+string.Join("|",actual.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                    if(actual.Length>0&&actual.All(x=>x.FleetId==22)&&w.UnderFireTownId==98){
                        RunAfricaBattle();
                        Trace("after22");
                        if(s.Pending.Screen!=ScreenId.OceanSceneView||!ReadyForE88()||gold.DiplomaticStates[19]!=0||Free(61)<=0)return;
                        earlyE88SafeSail=true; earlyHavanaVacancy=true;
                        try{if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));Hop(61,"哈瓦那",new[]{(10944,7392),(10872,7400),(10856,7416)},maneuver:true,maxTicks:380,atSea:true);}
                        finally{earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                        Trace("Havana after combat");
                    } else return;
                }
                if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||Free(61)<=0||gold.DiplomaticStates[19]!=0)return;
                Do(new EnterFacility(7));
                if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)!=true)return;
                Do(new ChooseMenuItem(0));
                if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0)return;
                Do(new CommercialInvest(s.Pending.MaxAmount));
                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
                Trace("Havana contract");
                if(EnemyShare(61,w.PlayerForceId)>0&&gold.DiplomaticStates[19]==0&&s.Pending.Screen==ScreenId.TownSceneView)Console.WriteLine($"FLEX buy61 {SqueezeEnemyAtPort(61,18,6)}");
                Trace("Havana settled");
                Console.WriteLine($"FLEX final cap {w.Forces[18].CapitalTownId} holdings "+string.Join(",",Enumerable.Range(0,w.Towns.Length).Where(i=>EnemyShare(i,18)>0).Select(i=>$"{i}:{EnemyShare(i,18)}"))+" active "+string.Join(",",Enumerable.Range(0,w.Fleets.Length).Where(i=>(w.Fleets[i].NavigationFlags&1)==0&&w.Fleets[i].CommanderPersonId<w.Persons.Length&&w.Persons[w.Fleets[i].CommanderPersonId].ForceId==18)));
                if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                if(args.Contains("--flex-floor")) LastHavana();
                void LastHavana(){
                    const int foe=18,havana=61;
                    bool Berth(int k)=>fleet.CurrentTownId==k&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView;
                    bool Keep()=>ReadyForE88()&&s.PlayedEvents.Contains(223)&&!s.PlayedEvents.Contains(88);
                    bool Sole()=>EnemyShare(61,18)==1 && !Enumerable.Range(0,w.Towns.Length).Any(i=>i!=61&&EnemyShare(i,18)>0);
        int Sh(int t)=>EnemyShare(t,foe);
        bool Gone()=>w.Forces[foe].CapitalTownId==98&&!Enumerable.Range(0,w.Towns.Length).Any(t=>Sh(t)>0)
            &&!w.Fleets.Any(f=>(f.NavigationFlags&1)==0&&f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==foe);
        bool Night(int port){
            if(!Berth(port)||!Keep())return false;
            uint t=w.WorldTick;
            Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return false;
            Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
            if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
            return w.WorldTick==t+48&&Berth(port)&&Keep();
        }
        Uw4.Data.SchemeSlot? PendingRumor(int town,int targetForce=18)=>w.SchemeSlots.FirstOrDefault(q=>q.Kind==8&&q.ForceA==w.PlayerForceId&&q.ForceB==targetForce&&q.TargetTownId==town);
        bool Rumor(int town,int targetForce=18){
            if(s.Pending.Screen!=ScreenId.TownSceneView||!Keep()||EnemyShare(town,targetForce)<=0||PendingRumor(town,targetForce)!=null)return false;
            Do(new EnterFacility(4));if(s.Pending.Screen!=ScreenId.TavernMenu)return false;
            if(s.Pending.MenuOptions?.Any(q=>q.Index==3&&q.Enabled)!=true){Do(new SelectTavernMenu(4));return false;}
            Do(new SelectTavernMenu(3));if(s.Pending.Screen!=ScreenId.PlanMenu)return false;
            if(s.Pending.MenuOptions?.Any(q=>q.Index==8&&q.Enabled)!=true){Do(new ChooseMenuItem(10));if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));return false;}
            Do(new ChooseMenuItem(8));if(s.Screen.Panel is not SelectListPanel rs||!rs.Ids.Contains(targetForce))return false;
            Do(new ChooseMenuItem(Array.IndexOf(rs.Ids.ToArray(),targetForce)));
            if(s.Screen.Panel is not SelectListPanel ts||!ts.Ids.Contains(town))return false;
            Do(new ChooseMenuItem(Array.IndexOf(ts.Ids.ToArray(),town)));
            Console.WriteLine($"AFRICA JAMAICA18 public rumor target {town} t{w.WorldTick}, {s.Pending.MsgId}: {s.Pending.Text}");
            if(s.Pending.Kind!=PendingKind.YesNo)return false;
            Yes();if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
            var p=PendingRumor(town,targetForce);
            Console.WriteLine($"AFRICA JAMAICA18 real order {town}, due {p?.ExpireTick}, shares {EnemyShare(town,targetForce)}, cash {gold.TreasuryGold}");
            return p!=null;
        }
        bool Move(int from,int to){
            if(from<0||to<0||w.FlagshipCabinPersonIds[from]!=21||w.FlagshipCabinPersonIds[to]!=236)return false;
            Do(new OpenDeck());if(s.Screen.Panel is DeckPanel {Personnel:false})Do(new DeckOp(DeckOpKind.ToggleMode));
            Do(new DeckOp(DeckOpKind.Slot,from));
            if(s.Screen.Panel is not DeckPanel d||d.HeldPersonId!=21)return false;
            Do(new DeckOp(DeckOpKind.Slot,to));Do(new DeckOp(DeckOpKind.Leave));
            return w.FlagshipCabinPersonIds[to]==21;
        }

                    if(!Berth(61)||!Keep()||!Sole()||gold.DiplomaticStates[18]!=2)return;
                    var rc=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
                    int Skill()=>new Uw4.Core.Rules.AbilityRules(rc).GetRoleStat(2,8,0);
                    int Venue(){var c=Uw4.Core.Time.Calendar.At(w.WorldTick);var town=w.Towns[havana];return (int)((town.EconomyDev+town.MilitaryDev+havana*7+47*(w.WorldTick/(48*365)+c.MonthIndex+c.DayInMonth))%600);}
                    int nav=Array.IndexOf(w.FlagshipCabinPersonIds.ToArray(),(byte)21),office=Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)19);
                    Console.WriteLine($"FLEX staff slot {office} nav21 {nav} person {(office<0?-1:w.FlagshipCabinPersonIds[office])}, skill {Skill()}, threshold {Venue()}, flags {w.Towns[61].TownFlags}");
                    if(Skill()<150 && !Move(nav,office))return;
                    Console.WriteLine($"FLEX after staffing {Skill()}, venue {Venue()}");
                    if(Skill()<150||(w.Towns[61].TownFlags&4)!=0)return;
                    for(int night=0;night<13&&Skill()<=Venue();night++)if(!Night(61)||!Sole())return;
                    Console.WriteLine($"FLEX before order at t{w.WorldTick}, threshold {Venue()}, skill {Skill()}");
                    if(Skill()<=Venue()||!Sole()||!Berth(61)||!Rumor(61))return;
                    var due=PendingRumor(61)?.ExpireTick??0;
                    for(int d=0;d<14&&w.WorldTick<=due+48&&!Gone()&&PendingRumor(61)!=null;d++)if(!Night(61))break;
                    Trace("settlement");
                    Console.WriteLine($"FLEX completed18 t{w.WorldTick} gone={Gone()} cap={w.Forces[18].CapitalTownId} remaining={Sh(61)}, pending={PendingRumor(61)!=null}, office={office} E223={s.PlayedEvents.Contains(223)}; "+string.Join("|",s.DialogLog.TakeLast(6).Select(x=>x.Text)));
                    if(Gone()||!Berth(61)||!Sole()||!Keep()||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||w.Fleets[22].ActionTargetTownId!=64)return;
                    if(!Move(office,nav))return;
                    earlyHavanaVacancy=true;earlyE88SafeSail=true;
                    try{Hop(64,"牙買加",new[]{(10840,7400),(10792,7384),(10536,7544),(10776,7768),(11336,8072),(11464,8040),(11480,8024)},maneuver:true,maxTicks:950);}
                    finally{earlyHavanaVacancy=false;earlyE88SafeSail=false;}
                    Trace("intercept");
                    if(s.Pending.Screen!=ScreenId.NavalBattleView)return;
                    var target=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                    Console.WriteLine($"FLEX intercept force {w.UnderFireTownId} "+string.Join("|",target.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                    if(target.Length==0||target.Any(x=>x.FleetId!=22)||w.UnderFireTownId!=98)return;
                    RunAfricaBattle();
                    Trace("after intercept");
                    Console.WriteLine($"FLEX last18 t{w.WorldTick} gone={Gone()} cap={w.Forces[18].CapitalTownId} remaining={Sh(61)} E223={s.PlayedEvents.Contains(223)}; "+string.Join("|",s.DialogLog.TakeLast(6).Select(x=>x.Text)));
                    if(!Gone()||!Keep()||s.Pending.Screen!=ScreenId.OceanSceneView||gold.DiplomaticStates[19]!=0)return;
                    ships=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>w.Ships[k]).ToArray();
                    void Snap19(string msg){
                        Console.WriteLine($"FLEX19 {msg} t{w.WorldTick} screen {s.Pending.Screen} at {fleet.PosX}/{fleet.PosY} #{fleet.CurrentTownId} nav{fleet.NavigationFlags} gone18 {Gone()} war19 {gold.DiplomaticStates[19]} proofs {Keep()} "+string.Join(" ",new[]{64,65,66,67,68,70}.Select(Hold)));
                        Console.WriteLine("FLEX19 world ledger "+string.Join(",",Enumerable.Range(0,w.Towns.Length).Where(k=>EnemyShare(k,19)>0).Select(k=>$"{k}:{EnemyShare(k,19)}/{EnemyShare(k,w.PlayerForceId)}")));
                        Console.WriteLine("FLEX19 mobs "+string.Join(" ",Enumerable.Range(0,w.Fleets.Length).Where(i=>w.Fleets[i].CommanderPersonId<w.Persons.Length&&w.Persons[w.Fleets[i].CommanderPersonId].ForceId==19&&(w.Fleets[i].NavigationFlags&1)==0).Select(i=>$"{i}@{w.Fleets[i].PosX}/{w.Fleets[i].PosY}→{w.Fleets[i].ActionTargetTownId}")));
                    }
                    void Passage(int id,string name,(int,int)[] path,bool fromSea){
                        earlyHavanaVacancy=true;earlyE88SafeSail=true;
                        try{if(fromSea&&s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));Hop(id,name,path,maneuver:true,maxTicks:1100,atSea:fromSea);}
                        finally{earlyHavanaVacancy=false;earlyE88SafeSail=false;}
                    }
                    Snap19("after #18");
                    Passage(61,"哈瓦那",new[]{(11096,7864),(10776,7768),(10536,7544),(10792,7384),(10840,7400),(10856,7416)},true);
                    Snap19("guild port");
                    if(!Berth(61)||!Gone()||!Keep()||gold.DiplomaticStates[19]!=0)return;
                    Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                    if(!Berth(61)||!Gone()||!Keep()||gold.DiplomaticStates[19]!=0)return;
    uint sent19=w.WorldTick;
    Do(new EnterFacility(5));
    if(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==2&&x.Enabled)==true)Do(new SelectGuildMenu(2));
    if(s.Pending.Screen==ScreenId.LetterMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==4&&x.Enabled)==true){
      Do(new ChooseMenuItem(4));
      if(s.Pending.Screen==ScreenId.SelectForceView&&s.Screen.Panel is SelectListPanel list&&list.Ids.Contains(19)){
        Do(new ChooseMenuItem(Array.IndexOf(list.Ids.ToArray(),19)));
        if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine($"EARLY E88 letter text {s.Pending.Text}");Yes();}
      }
    }
                    for(int n=0;n<8&&s.Pending.Screen!=ScreenId.TownSceneView;n++){
                        Console.WriteLine($"FLEX19 leave {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}");
                        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                        else if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
                        else if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
                        else break;
                    }
    var due19=w.SchemeSlots.Where(x=>x.Kind==4&&x.ForceA==w.PlayerForceId&&x.ForceB==19).Select(x=>x.ExpireTick).DefaultIfEmpty().Min();
    Console.WriteLine($"EARLY E88 letter #19 t{sent19}->{w.WorldTick}, due19 {due19}, war {gold.DiplomaticStates[19]}, other rival {gold.DiplomaticStates[18]}, screen {s.Pending.Screen}");
    if(due19==0||s.Pending.Screen!=ScreenId.TownSceneView)return;

                    Passage(64,"牙買加",new[]{(10840,7400),(10792,7384),(10536,7544),(10776,7768),(11336,8072),(11464,8040),(11480,8024)},false);
                    Snap19("Jamaica reached?");
                    if(!Berth(64)||!Gone()||!Keep()||EnemyShare(64,w.PlayerForceId)<=0)return;
                    for(int k=0;k<8&&gold.DiplomaticStates[19]==0&&w.WorldTick<due19+48;k++)if(!Night(64))return;
                    if(gold.DiplomaticStates[19]==2&&Berth(64))Console.WriteLine($"FLEX19 market {SqueezeEnemyAtPort(64,19,5)}");
                    Snap19("Jamaica market");
                    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                    if(!Gone()||!Keep()||gold.DiplomaticStates[19]!=2||!Berth(64)||Sh(64)!=0||EnemyShare(64,19)>0)return;
                    Passage(70,"特盧希優",new[]{(11496,8152),(10504,8168),(10488,8200),(10472,8216)},false);
                    Snap19("Trujillo first");
                    if(s.Pending.Screen==ScreenId.NavalBattleView){
                        var actual70=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                        Console.WriteLine($"FLEX19 Trujillo opponents {w.UnderFireTownId}: "+string.Join("|",actual70.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                        if(actual70.Length==5&&actual70.All(q=>q.FleetId==40)&&w.UnderFireTownId==98){
                            RunAfricaBattle();
                            ships=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>w.Ships[k]).ToArray();
                            Snap19("40 outcome");
                            if(s.Pending.Screen!=ScreenId.OceanSceneView||!Keep()||Free(70)<=0||ships.Length<4)return;
                            Passage(70,"特盧希優",new[]{(10504,8168),(10488,8200),(10472,8216)},true);
                            Snap19("70 after40");
                            if(!Berth(70)||!Gone()||!Keep()||Free(70)<=0)return;
                            Do(new EnterFacility((w.Towns[70].FacilityBitmask&128)!=0?7:6));
                            if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)!=true)return;
                            Do(new ChooseMenuItem(0));
                            if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0)return;
                            Do(new CommercialInvest(s.Pending.MaxAmount));
                            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                            if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
                            Snap19("70 contract");
                        } else {
                        if(actual70.Length!=0||w.UnderFireTownId!=70)return;
                        E88SantoSiege(70,19,3300);
                        Snap19("Trujillo siege");
                        if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(70,w.PlayerForceId)<=0)return;
                        Passage(70,"特盧希優",new[]{(10488,8200),(10472,8216)},true);
                    }
                    }
                    if(!Berth(70)||!Gone()||!Keep()||EnemyShare(70,w.PlayerForceId)<=0)return;
                    Console.WriteLine($"FLEX19 market70 {SqueezeEnemyAtPort(70,19,6)}");
                    Snap19("Trujillo claimed");
                    bool BuyGap(int k) {
                        if(!Berth(k)||!Gone()||!Keep()||gold.DiplomaticStates[19]!=2)return false;
                        if(EnemyShare(k,w.PlayerForceId)==0&&Free(k)>0){
                            Do(new EnterFacility((w.Towns[k].FacilityBitmask&128)!=0?7:6));
                            if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)!=true)return false;
                            Do(new ChooseMenuItem(0));
                            if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0)return false;
                            Do(new CommercialInvest(s.Pending.MaxAmount));
                            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                            if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
                            Snap19($"contract {k}");
                        }
                        if(EnemyShare(k,w.PlayerForceId)<=0||!Berth(k))return false;
                        Console.WriteLine($"FLEX19 buy {k} {SqueezeEnemyAtPort(k,19,6)}");
                        if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                        Snap19($"after {k}");
                        return Berth(k)&&EnemyShare(k,19)<=EnemyMarketFloor(k,19)&&Keep();
                    }
                    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                    if(!Berth(70)||Free(66)<=0||EnemyShare(70,19)!=0)return;
                    Passage(66,"美利達",new[]{(10488,8200),(10488,8152),(10504,8000),(10520,7640),(10250,7506),(10170,7549),(10072,7608)},false);
                    Snap19("Merida");
                    if(!BuyGap(66))return;
                    if(Free(65)<=0)return;
                    Passage(65,"委拉克路斯",new[]{(10080,7599),(10170,7549),(9464,7752),(9320,7816),(9304,7832)},false);
                    Snap19("Veracruz");
                    if(!BuyGap(65))return;
                    Console.WriteLine($"FLEX19 cap floor {EnemyMarketFloor(65,19)} hulls "+string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}")));
                    if((w.Towns[65].FacilityBitmask&4)!=0){
                        Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                        if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                    }
                    Snap19("capital service");
                    if(!Berth(65)||!Keep()||!Gone()||gold.DiplomaticStates[19]!=2)return;
                    if(Free(67)<=0&&(w.Towns[67].TownFlags&2)!=0&&(w.Towns[65].TownFlags&4)==0&&Move(nav,office)){
                        int Current65(){var c=Uw4.Core.Time.Calendar.At(w.WorldTick);var t=w.Towns[65];return (int)((t.EconomyDev+t.MilitaryDev+65*7+47*(w.WorldTick/(48*365)+c.MonthIndex+c.DayInMonth))%600);}
                        Console.WriteLine($"FLEX19 skill {Skill()} venue65 {Current65()}");
                        if(Skill()>=150&&Skill()>Current65())Rumor(67,19);
                        if(!Berth(65)||!Move(office,nav))return;
                    }
                    Passage(67,"波多韋羅",new[]{(9320,7816),(9464,7752),(10200,7512),(10488,7560),(11120,8896),(11096,8936),(11112,8952)},false);
                    Snap19("Porto arrival");
                    if(s.Pending.Screen==ScreenId.NavalBattleView){
                        var f=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                        Console.WriteLine($"FLEX19 Porto actual {w.UnderFireTownId} "+string.Join("|",f.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                        return;
                    }
                    if(!Berth(67)||!Gone()||!Keep())return;
                    Console.WriteLine("FLEX19 previous order "+string.Join("|",s.DialogLog.TakeLast(12).Select(x=>x.Text)));
                    if(Free(67)>0&&!BuyGap(67))return;
                    Passage(62,"聖多明尼加",new[]{(11120,8896),(11096,8496),(11640,8104),(12328,8040),(12296,7992),(12296,7976)},false);
                    Snap19("62 relief");
                    if(s.Pending.Screen==ScreenId.NavalBattleView){
                        var enemy68=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                        Console.WriteLine($"FLEX19 relief force {w.UnderFireTownId} "+string.Join("|",enemy68.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                        if(enemy68.Length>0&&enemy68.All(q=>q.FleetId is 38 or 40)&&enemy68.Select(q=>q.FleetId).Distinct().Count()==1&&w.UnderFireTownId==98){
                            RunAfricaBattle();
                            ships=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>w.Ships[k]).ToArray();
                            Snap19("62 after relief");
                        }
                    }
                    if(s.Pending.Screen==ScreenId.OceanSceneView&&ships.Length>=4&&Free(68)>0&&Keep()&&Gone()){
                        Passage(68,"馬拉開波",new[]{(12376,8088),(12216,8568),(12136,8696),(12088,8744),(12072,8760)},true);
                        Snap19("return to vacancy");
                        if(Berth(68)&&Free(68)>0)BuyGap(68);
                        if(!Berth(68)||!Keep()||EnemyShare(68,19)!=0||EnemyShare(63,w.PlayerForceId)<=0)return;
                        Console.WriteLine("FLEX19 #68 crew before "+string.Join("|",ships.Select(v=>$"{v.Durability}/{v.SailorCount}")));
                        if(ships.Any(x=>x.SailorCount==0)){
                            Do(new OpenCrewAlloc());
                            var rebal=s.Screen.CrewAlloc!;
                            foreach(var step in rebal.StepsTo(rebal.AveragePreset()))Do(step);
                            Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                            Console.WriteLine("FLEX19 #68 crew after "+string.Join("|",ships.Select(v=>$"{v.Durability}/{v.SailorCount}")));
                            if(!Berth(68)||ships.Any(x=>x.SailorCount==0))return;
                        }
                        Passage(63,"聖約翰",new[]{(12088,8744),(12136,8696),(12216,8568),(12488,7984),(12488,7896),(12648,7912),(12664,7928)},false);
                        Snap19("John approach");
                        if(!BuyGap(63))return;
                        Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                        if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                        if(!Berth(63))return;
                        Do(new EnterFacility(4));
                        if(s.Pending.Screen==ScreenId.TavernMenu){
                            Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo)Yes();
                            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                            Do(new SelectTavernMenu(2));
                            for(int n=0;n<14&&s.Pending.Kind==PendingKind.YesNo;n++)Answer(s.Pending.MsgId!=99&&n<6);
                            if(s.Pending.Kind==PendingKind.CrewAlloc){
                                var pane=s.Screen.CrewAlloc!;
                                int budget=pane.Target;
                                var goals=pane.Rows.Select((r,k)=>Math.Min((int)r.Capacity,Math.Min(k==0?120:100,budget/pane.Rows.Count))).ToArray();
                                foreach(var a in pane.StepsTo(goals))Do(a);
                                Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                            }
                            if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                        }
                        Snap19("John repaired");
                        Console.WriteLine("FLEX19 actual team "+string.Join("|",ships.Select(v=>$"{v.Durability}/{v.SailorCount}")));
                        if(!Berth(63)||!Keep()||EnemyShare(62,w.PlayerForceId)<=0)return;
                        Passage(62,"聖多明尼加",new[]{(12648,7912),(12600,7880),(12424,8008),(12296,7992),(12296,7976)},false);
                        Snap19("Santo now");
                        if(s.Pending.Screen==ScreenId.NavalBattleView){
                            var fight=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                            Console.WriteLine($"FLEX19 Santo force {w.UnderFireTownId} "+string.Join("|",fight.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                            if(fight.Length>0&&fight.All(x=>x.FleetId==23)&&w.UnderFireTownId==98&&ships.All(x=>x.Durability>=60&&x.SailorCount>=75)){
                                RunAfricaBattle();
                                ships=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>w.Ships[k]).ToArray();
                                Snap19("Santo post");
                            }
                        }
                        if(Berth(62))BuyGap(62);
                        if(!Berth(62)||EnemyShare(62,19)>0||!Gone()||!Keep())return;
                        int VenueAt(int k){var c=Uw4.Core.Time.Calendar.At(w.WorldTick);var t=w.Towns[k];return (int)((t.EconomyDev+t.MilitaryDev+k*7+47*(w.WorldTick/(48*365)+c.MonthIndex+c.DayInMonth))%600);}
                        if(Free(67)<=0&&(w.Towns[62].TownFlags&4)==0&&Move(nav,office)){
                            Console.WriteLine($"FLEX19 venue {VenueAt(62)} skill {Skill()}");
                            if(Skill()>=150&&Skill()>VenueAt(62))Rumor(67,19);
                            if(!Berth(62)||!Move(office,nav))return;
                        }
                        Passage(70,"特盧希優",new[]{(12296,7992),(12328,8040),(11640,8104),(10504,8168),(10488,8200),(10472,8216)},false);
                        Snap19("70 return");
                        if(s.Pending.Screen==ScreenId.NavalBattleView){
                            var other=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                            Console.WriteLine($"FLEX19 retake70 {w.UnderFireTownId} "+string.Join("|",other.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                            if(other.Length>0&&other.All(x=>x.FleetId==23)&&w.UnderFireTownId==98&&ships.All(x=>x.Durability>=60&&x.SailorCount>=75)){
                                RunAfricaBattle();
                                ships=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>w.Ships[k]).ToArray();
                                Snap19("70 post");
                            }
                        }
                        if(Berth(70))BuyGap(70);
                        if(s.Pending.Screen!=ScreenId.OceanSceneView||!Keep()||!Gone()||Free(67)<=0||ships.Length<4)return;
                        Console.WriteLine($"FLEX19 new capital {w.Forces[19].CapitalTownId} floor {EnemyMarketFloor(67,19)} remaining rumor {PendingRumor(67,19)!=null}");
                        Passage(67,"波多韋羅",new[]{(10808,8240),(11096,8496),(11120,8896),(11096,8936),(11112,8952)},true);
                        Snap19("67 sprint");
                        if(s.Pending.Screen==ScreenId.NavalBattleView)Console.WriteLine($"FLEX19 sprint {w.UnderFireTownId} "+string.Join("|",s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                        if(!BuyGap(67))return;
                        Console.WriteLine($"FLEX19 capital {w.Forces[19].CapitalTownId} floor {EnemyMarketFloor(67,19)} hulls "+string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{w.Ships[j].Durability}/{w.Ships[j].SailorCount}")));
                        bool End19()=>w.Forces[19].CapitalTownId==98&&!Enumerable.Range(0,w.Towns.Length).Any(i=>EnemyShare(i,19)>0)&&!w.Fleets.Any(f=>(f.NavigationFlags&1)==0&&f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==19);
                        if(!Berth(67)||!Keep()||!Gone()||EnemyShare(70,19)<=0||EnemyShare(70,w.PlayerForceId)==0)return;
                        if((w.Towns[67].TownFlags&4)==0&&Move(nav,office)){
                            Console.WriteLine($"FLEX19 venue67 {VenueAt(67)} skill {Skill()}");
                            if(Skill()>=150&&Skill()>VenueAt(67))Rumor(67,19);
                            if(!Berth(67)||!Move(office,nav))return;
                        }
                        Passage(70,"特盧希優",new[]{(11120,8896),(11096,8496),(10808,8240),(10504,8168),(10488,8200),(10472,8216)},false);
                        Snap19("final70");
                        if(s.Pending.Screen==ScreenId.NavalBattleView){
                            var lastFoes=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                            Console.WriteLine($"FLEX19 last force {w.UnderFireTownId} "+string.Join("|",lastFoes.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                            if(lastFoes.Length>0&&lastFoes.Select(q=>q.FleetId).Distinct().Count()==1&&lastFoes.All(x=>x.FleetId is 23 or 38 or 40)&&w.UnderFireTownId==98&&ships[0].Durability>=65&&ships[0].SailorCount>=90){
                                RunAfricaBattle();
                                ships=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>w.Ships[k]).ToArray();
                                Snap19("final70 post");
                            }
                        }
                        if(s.Pending.Screen==ScreenId.OceanSceneView&&EnemyShare(70,19)>0&&EnemyShare(70,w.PlayerForceId)>0&&Gone()&&Keep()){
                            Passage(70,"特盧希優",new[]{(10504,8000),(10488,8200),(10472,8216)},true);
                            Snap19("70 berth");
                        }
                        if(Berth(70)&&!End19()&&EnemyShare(70,19)>0)BuyGap(70);
                        Console.WriteLine($"FLEX19 end probe t{w.WorldTick} gone={End19()} capital={w.Forces[19].CapitalTownId} E88={s.PlayedEvents.Contains(88)}");
                        if(Berth(70)&&!End19()&&Keep()&&Gone()&&EnemyShare(67,19)==1){
                            Passage(67,"波多韋羅",new[]{(10488,8200),(10504,8168),(10808,8240),(11096,8496),(11120,8896),(11096,8936),(11112,8952)},false);
                            Snap19("finish67");
                            if(s.Pending.Screen==ScreenId.NavalBattleView){
                                var other=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                                Console.WriteLine($"FLEX19 intercept {w.UnderFireTownId} "+string.Join("|",other.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
                                if(other.Length>0&&other.All(x=>x.FleetId==40)&&other.Length==1&&w.UnderFireTownId==98&&ships.All(x=>x.Durability>=25&&x.SailorCount>=60)){
                                    RunAfricaBattle();
                                    ships=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>w.Ships[k]).ToArray();
                                    Snap19("intercept post");
                                }
                            }
                            if(Berth(67))Console.WriteLine($"FLEX19 venue67 {VenueAt(67)} skill {Skill()}");
                            if(End19()&&Gone()&&s.Pending.Screen==ScreenId.OceanSceneView){
                                Passage(67,"波多韋羅",new[]{(10808,8240),(11096,8496),(11120,8896),(11096,8936),(11112,8952)},true);
                                Snap19("real67");
                            }
                            if(Berth(67)&&End19()&&Gone()&&!s.PlayedEvents.Contains(88)){
                                Do(new EnterFacility(8));
                                if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
                                Snap19("realE88");
                            }
                        }


                    }



                }


            }
        }
        return;
    }
    uint t=w.WorldTick, money=gold.TreasuryGold;
    var c=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var a=new Uw4.Core.Rules.AbilityRules(c);var sh=new Uw4.Core.Rules.ShipRules(c);var cr=new Uw4.Core.Rules.CrewRules(c);
    var y=new Uw4.Core.Rules.ShipyardRules(c,null!,a,sh,cr,null!);
    var q=new Uw4.Core.Rules.ProxyFleetRules(c,a,y,new Uw4.Core.Rules.TownQueries(c));
    var main=fleet.ShipInstanceIds.ToArray();
    var orig=main.Select((x,k)=>(x,k)).Where(z=>z.x<100&&z.k>0).Select(z=>z.x).First(x=>w.Ships[x].ShipTypeId==4&&w.Ships[x].CannonId==5&&w.Ships[x].RoomTypes.Count(r=>r==8)==3);
    void Sample(string mark){
        string R(int k){var f=w.Fleets[k];return $"{k}@{f.PosX}/{f.PosY}:d{Math.Max(Math.Abs(f.PosX-fleet.PosX),Math.Abs(f.PosY-fleet.PosY))} nav{f.NavigationFlags}→{f.ActionTargetTownId}";}
        Console.WriteLine($"SANTO ONE {mark} t{w.WorldTick}, {s.Pending.Screen}, berth {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, ours {EnemyShare(62,w.PlayerForceId)}, foe {EnemyShare(62,18)}, shares "+string.Join("|",w.Towns[62].ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))+$", flags {w.Towns[62].TownFlags}, actual {R(22)} {R(41)}, cost {money-gold.TreasuryGold}, #18/#19 {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}, navigator {cr.FindFlagshipRolePerson(1)}, gunner {cr.FindFlagshipRolePerson(9)}, proofs {ReadyForE88()}");
    }
    bool Local()=>fleet.CurrentTownId==62&&(fleet.NavigationFlags&8)==0&&EnemyShare(62,w.PlayerForceId)>0&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&ReadyForE88();
    Sample("before");
    if(!q.CandidateCommanders().Contains(24)||y.CaptainRefusalLine(24)!=null||q.FreeFleetSlot()!=63||gold.TreasuryGold<350000||main.Count(j=>j<100)!=5)return;
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(false);
    if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
    var beforeShips=y.DockedShips(62).ToArray();
    for(int k=0;k<1;k++){
       if(!Local()||!q.CandidateCommanders().Contains(24)||s.Pending.Screen!=ScreenId.ShipyardMenu||y.CalcCustomPrepDays(orig)!=6)return;
       Do(new SelectShipyardMenu(0));
       if(s.Pending.MenuOptions?.Any(x=>x.Index==1&&x.Enabled)!=true)return;
       Do(new SelectShipyardBuyMenu(1));
       var choice=s.Screen.ShipSelect?.Rows.FirstOrDefault(x=>x.Enabled&&x.ShipTypeId==4&&x.CannonId==5&&x.GunRooms==3&&x.Name==w.Ships[orig].Name);
       if(choice==null)return;
       Do(new SelectShipSlot(choice.Index));
       if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=948)return;
       Yes();Need(s.Pending.Kind==PendingKind.Text,"exact paid six-day clone naming");
       Do(new ConfirmShipName($"聖多明尼加支援{k+1}"));
       for(int z=0;z<8&&s.Pending.Kind==PendingKind.YesNo;z++)Answer(s.Pending.MsgId!=99&&(s.Pending.Text?.Contains("停戰")!=true));
       Sample($"cloned {k+1}");
       if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
       if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
    }
    var added=y.DockedShips(62).Except(beforeShips).ToArray();
    Need(added.Length==1&&main.SequenceEqual(fleet.ShipInstanceIds)&&w.WorldTick==t+288&&added.All(j=>w.Ships[j].RoomTypes.Count(x=>x==8)==3&&w.Ships[j].CannonId==5),"one real six-day docked clone; no change to main fleet");
    if(!Local()||!q.CandidateCommanders().Contains(24)||s.Pending.Screen!=ScreenId.ShipyardMenu)return;
    Do(new SelectShipyardMenu(4));
    Console.WriteLine("SANTO ONE dock "+s.Pending.Screen+" "+string.Join("|",s.Pending.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}:{x.Enabled}")??[]));
    if(s.Pending.Screen!=ScreenId.DockMenu||s.Pending.MenuOptions?.Any(x=>x.Index==3&&x.Enabled)!=true)return;
    Do(new SelectDockMenu(3));if(s.Pending.Kind!=PendingKind.Person||s.Pending.PersonChoices?.Contains(24)!=true)return;
    Do(new SelectPerson(24));if(s.Pending.Kind==PendingKind.YesNo)Yes();
    Need(s.Screen.DockShipSwap!=null,"actual support dock swap");
    foreach(int j in added)Do(new DockShipSwapOp("dock_to_fleet",s.Screen.DockShipSwap!.DockSlots.Single(x=>x.ShipId==j).Slot));
    Do(new ConfirmDockShipSwap());if(s.Pending.Kind==PendingKind.YesNo)Yes();
    if(s.Pending.Screen!=ScreenId.ProxyOrderMenu)return;
    Do(new ChooseMenuItem(2));
    if(s.Pending.PortChoices?.Contains(62)!=true)return;
    Do(new SelectProxyTown(62));
    if(s.Pending.Screen==ScreenId.DockMenu)Do(new SelectDockMenu(6));
    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
    var formed=w.Fleets[63];
    bool Station()=>formed.CommanderPersonId==24&&formed.CurrentTownId==62&&(formed.NavigationFlags&9)==0&&formed.ActionOrderMode==3&&formed.ActionTargetTownId==62;
    void Check(string m)=>Console.WriteLine($"SANTO ONE actual fleet {m} t{w.WorldTick}: {formed.PosX}/{formed.PosY} home {formed.CurrentTownId}/nav{formed.NavigationFlags}, order {formed.ActionOrderMode}->{formed.ActionTargetTownId}, commander {formed.CommanderPersonId}, ships "+string.Join("|",formed.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j} {w.Ships[j].Durability}/{w.Ships[j].SailorCount}(req {sh.RequiredCrew(w.Ships[j])}) {w.Ships[j].Water}/{w.Ships[j].Food}, cannon{w.Ships[j].CannonId}/rooms{w.Ships[j].RoomTypes.Count(r=>r==8)}")));
    Check("formed");
    if(!Local()||!Station()||s.Pending.Screen!=ScreenId.TownSceneView)return;
    Do(new OpenDeck());
    void Staff(int slot,int desired,string title){
      if(slot<0||w.FlagshipCabinPersonIds[slot]!=236||s.Pending.Screen!=ScreenId.DeckPersonnelView)return;
      Do(new DeckOp(DeckOpKind.Slot,slot));
      if(s.Screen.Panel is not RecommendPanel panel)return;
      Console.WriteLine($"SANTO ONE {title} candidates "+string.Join("|",panel.Candidates.Select(x=>$"{x.PersonId}/{x.Value}")));
      int idx=Enumerable.Range(0,panel.Candidates.Count).FirstOrDefault(k=>panel.Candidates[k].PersonId==desired,-1);
      if(idx>=0)Do(new PanelOp(PanelOpKind.Pick,idx));
    }
    Staff(15,32,"navigator");
    var flagship=w.Ships[main[0]];
    int gunSlot=Enumerable.Range(0,flagship.RoomTypes.Length).FirstOrDefault(k=>flagship.RoomTypes[k]==8&&w.FlagshipCabinPersonIds[k]==236,-1);
    Staff(gunSlot,21,"gunner");
    if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
    Sample("officers set");
    if(!Local()||!Station()||s.Pending.Screen!=ScreenId.TownSceneView)return;
    Do(new EnterFacility(8));if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(0));
    for(int k=0;k<12&&s.Pending.Kind==PendingKind.YesNo;k++)Answer(s.Pending.MsgId!=99&&(s.Pending.Text?.Contains("停戰")!=true));
    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
    Check("one ordinary night");Sample("ready readout");
    Console.WriteLine($"SANTO ONE outcome stationed={Station()}, main-five={main.SequenceEqual(fleet.ShipInstanceIds)}, same-shares-branch={Local()}, city clock delta={w.WorldTick-t}");
    if(args.Contains("--santo-cover-overlap")&&Station()&&Local()&&w.WorldTick==126771)SantoCoverOverlap();

}

void SantoCoverOverlap()
{
    var proxy=w.Fleets[63];var st=w.TownStatics[62];uint from=w.WorldTick;
    int Near(int x,int y,int a,int b)=>Math.Max(Math.Abs(x-a),Math.Abs(y-b));
    int PD()=>Near(proxy.PosX,proxy.PosY,fleet.PosX,fleet.PosY);
    int EnemyDist(int id)=>Near(proxy.PosX,proxy.PosY,w.Fleets[id].PosX,w.Fleets[id].PosY);
    bool Stays()=>proxy.CommanderPersonId==24&&proxy.CurrentTownId==62&&(proxy.NavigationFlags&9)==0&&proxy.ActionOrderMode==3&&EnemyShare(62,w.PlayerForceId)>0&&gold.DiplomaticStates[19]==0;
    if(!Stays()||s.Pending.Screen!=ScreenId.TownSceneView)return;
    Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
    if(s.Pending.Screen!=ScreenId.PierMenu)return;
    Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
    var chart=s.Screen.Ocean?.Chart;
    if(s.Pending.Screen!=ScreenId.OceanSceneView||chart==null)return;
    var targets=new[]{(12296,8008),(12360,8008)};
    int leg=0;
    for(int k=0;k<288&&w.WorldTick-from<288;k++){
      if(s.Pending.Kind==PendingKind.YesNo && (s.Pending.MsgId==99 || s.Pending.Text?.Contains("收支報告")==true)){
        Console.WriteLine($"SANTO OVERLAP dismiss routine {s.Pending.MsgId} {s.Pending.Text}");Answer(false);
      }
      if(s.Pending.Screen!=ScreenId.OceanSceneView||!Stays()||PD()>=96||new[]{41,22}.Any(id=>EnemyDist(id)<96))break;
      if(k%24==0)Console.WriteLine($"SANTO OVERLAP live t{w.WorldTick}: main {fleet.PosX}/{fleet.PosY} d{PD()}, #41 {w.Fleets[41].PosX}/{w.Fleets[41].PosY} to proxy {EnemyDist(41)}, #22 {w.Fleets[22].PosX}/{w.Fleets[22].PosY} to proxy {EnemyDist(22)}");
      foreach(int id in new[]{41,22}){
        var foe=w.Fleets[id];
        int d=Near(fleet.PosX,fleet.PosY,foe.PosX,foe.PosY);
        if((foe.NavigationFlags&1)!=0||d is <100 or >=192||EnemyDist(id)<108)continue;
        Do(new OpenBattleTargetSelect());
        var targetsUi=s.Screen.BattleTargets??[];
        var chosen=targetsUi.FirstOrDefault(q=>q.TargetKind=="npc_fleet"&&q.FleetId==id);
        if(chosen!=null&&targetsUi.All(q=>q.TargetKind!="npc_fleet"||q.FleetId==id)){
           Console.WriteLine($"SANTO OVERLAP select t{w.WorldTick}: #{id}, player d{d}, proxy d{PD()}, hostile↔proxy d{EnemyDist(id)}");
           Do(new SelectBattleTarget(chosen.TargetKind,chosen.TargetId));
           if(s.Pending.Screen==ScreenId.NavalBattleView){Result();return;}
           if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
        }
        if(s.Pending.Screen==ScreenId.IntoBattleView)Do(new CancelBattleTargetSelect());
        if(s.Pending.Screen!=ScreenId.OceanSceneView){Result();return;}
      }
      var o=s.Screen.Ocean!;
      if(leg<targets.Length&&Near(fleet.PosX,fleet.PosY,targets[leg].Item1,targets[leg].Item2)<=8)leg++;
      if(leg==targets.Length||(fleet.PosX>=12306&&fleet.PosY>=7988&&PD()>=70&&chart.CellClass(fleet.PosX/16,fleet.PosY/16)==0)){
         leg=targets.Length;
         if(!o.Anchored)Do(new ToggleAnchor(true));
         Do(new SailStep(1));
      }else{
         var (dx,dy)=(targets[leg].Item1-fleet.PosX,targets[leg].Item2-fleet.PosY);
         int heading=(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)&255;
         if(o.Anchored)Do(new ToggleAnchor(false));
         int trim=Math.Clamp(Signed(o.WindAngle-heading)/2,-40,40)/4*4;
         int now=Signed(o.SailAngle);if(trim!=now)Do(new TurnSail(now>trim?-4:4));
         Do(new SailStep(1,Heading:heading));
      }
    }
    Result();
    if(args.Contains("--santo-cover-win")&&s.Pending.Screen==ScreenId.NavalBattleView)SantoCoverWin();
    void Result(){
        var v=s.Screen.NavalBattle;
        Console.WriteLine($"SANTO OVERLAP end t{from}->{w.WorldTick}, actual UI {s.Pending.Screen} kind {s.Pending.Kind}, message {s.Pending.MsgId} {s.Pending.Text}, main {fleet.PosX}/{fleet.PosY} d{PD()} berth {fleet.CurrentTownId}/nav{fleet.NavigationFlags}; proxy {proxy.PosX}/{proxy.PosY}/nav{proxy.NavigationFlags}, order {proxy.ActionOrderMode}->{proxy.ActionTargetTownId}, home {proxy.CurrentTownId}; #41 {w.Fleets[41].PosX}/{w.Fleets[41].PosY} d{EnemyDist(41)}, #22 {w.Fleets[22].PosX}/{w.Fleets[22].PosY} d{EnemyDist(22)}, town ours {EnemyShare(62,w.PlayerForceId)}, #19 {gold.DiplomaticStates[19]}, target/original {w.TargetOrRetreatFleetId}/{w.PlayerFleetId}, town under fire {w.UnderFireTownId}; loaded "+string.Join("|",v?.Ships.Select(x=>$"{x.Side}:{x.FleetId}/{x.ShipSlot}/{x.Durability}/{x.SailorCount}")??[]));
    }
}
void SantoCoverWin()
{
    if(w.WorldTick!=127029||s.Pending.Screen!=ScreenId.NavalBattleView||w.TargetOrRetreatFleetId!=w.PlayerFleetId||w.UnderFireTownId!=98||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||EnemyShare(62,w.PlayerForceId)<=0)return;
    var view=s.Screen.NavalBattle!;
    var group=view.Ships.Where(q=>q.Side is 2 or 3).ToArray();
    if(group.Length!=2||group.Any(q=>q.FleetId!=41)||!view.Ships.Any(q=>q.Side==1&&q.FleetId==63&&q.Durability==70&&q.SailorCount==164))return;
    var own=w.Ships[fleet.ShipInstanceIds[0]];
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var crew=new Uw4.Core.Rules.CrewRules(ctx);
    int gunner=crew.FindFlagshipRolePerson(9),gun=new Uw4.Core.Rules.AbilityRules(ctx).GetRoleStat(9,6,0);
    int maxRange=(data.Texts.Battle.Cannon(own.CannonId)?.BaseRange??0)+(gun<=100?-12:gun<=300?gun/75:gun/30);
    if(gunner!=21||maxRange<98||!ReadyForE88())return;
    var active=w.Fleets[63];
    string LiveShips(Uw4.Data.Fleet fl)=>string.Join("|",fl.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}"));
    string TownShares()=>string.Join(" ",new[]{61,62,63,64}.Select(i=>$"{i}:"+string.Join("|",w.Towns[i].ForceShares.Select(z=>$"{z.ForceId}={z.SharePercent}"))));
    Console.WriteLine($"SANTO SIDE1 #41 actual before t{w.WorldTick}, ships {LiveShips(fleet)} aux {LiveShips(active)}; towns {TownShares()}");
    int e0=group.Sum(x=>x.Durability), hp0=own.Durability, c0=own.SailorCount, seen=s.EventScans.Count, hav0=EnemyShare(61,18);uint tick=w.WorldTick;
    var chart=s.Screen.Ocean?.Chart;
    int broad=0,fired=0,lastReload=-1,frames=0;double min=1e5;string stop="timebox";
    int horizon=1080;
    for(;frames<horizon&&s.Pending.Screen==ScreenId.NavalBattleView;frames++){
       var v=s.Screen.NavalBattle!;var me=v.Ships.First(x=>x.FleetId==w.PlayerFleetId&&x.MobileSlot==0);
       var alive=v.Ships.Where(q=>q.FleetId==41&&q.Durability>0&&q.BattleState is not(4 or 5 or 6)).ToArray();
       if(alive.Length==0)break;
       var nearest=alive.MinBy(q=>(q.FineX-me.FineX)*(q.FineX-me.FineX)+(q.FineY-me.FineY)*(q.FineY-me.FineY))!;
       double dx=nearest.FineX-me.FineX,dy=nearest.FineY-me.FineY,r=Math.Sqrt(dx*dx+dy*dy);
       min=Math.Min(r,min);
       int b=(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)&255;
       var support=v.Ships.FirstOrDefault(q=>q.Side==1&&q.FleetId==63);
       if(r<48||me.Durability<80||me.SailorCount<85||v.Ships.Count(q=>q.Side==0&&q.Durability>0&&q.BattleState is not(4 or 5 or 6))!=5
          ||support==null||support.Durability<52||support.SailorCount<115||support.BattleState is 4 or 5 or 6||v.Ships.Any(q=>(q.Side is 2 or 3)&&q.FleetId!=41)||gold.DiplomaticStates[19]!=0){
           stop=$"reserve/close-range guard self {me.Durability}/{me.SailorCount}, ally {support?.Durability}/{support?.SailorCount}, nearest {r:F1}";break;
       }
       bool aligned=Math.Abs(Signed(b-me.Heading)) is >=32 and <=96;
       if(r<=maxRange&&aligned)broad++;
       int reload=w.BattleGuns[0].ReloadCounter;
       if(lastReload>reload)fired++;
       lastReload=reload;
       int steer=Enumerable.Range(0,32).Select(x=>x*8).MaxBy(h=>{
          double theta=h*Math.PI/128,nx=me.FineX+25*Math.Sin(theta),ny=me.FineY-25*Math.Cos(theta);
          if(chart?.CellClass((int)nx/16,(int)ny/16)==2)return -1e6;
          double near=alive.Min(z=>Math.Sqrt(Math.Pow(z.FineX-nx,2)+Math.Pow(z.FineY-ny,2)));
          int turn=Math.Abs(Signed(h-me.Heading)),aspect=Math.Abs(Signed(b-h));
          return r<75?near*6-turn*.9:r>maxRange+12?(-Math.Abs(near-86)*4-turn*.55):-Math.Abs(near-88)*6-Math.Abs(aspect-78)*.5-turn*.60;
       });
       var o=s.Screen.Ocean;
       if(o!=null){
          if(o.Anchored)Do(new ToggleAnchor(false));
          if(o.HalfSail)Do(new ToggleHalfSail(false));
          int trim=Math.Clamp(Signed(o.WindAngle-me.Heading)/2,-48,48)/4*4,sail=Signed(o.SailAngle);
          if(trim!=sail)Do(new TurnSail(sail>trim?-4:4));
       }
       if(frames%45==0)Console.WriteLine($"SANTO SIDE1 #41 ranged f{frames} t{w.WorldTick}, r {r:F1}, heading {me.Heading}->{steer}, usable frames {broad}, reload resets {fired}, self {me.Durability}/{me.SailorCount}, ally {support.Durability}/{support.SailorCount}, foeHP {alive.Sum(q=>q.Durability)}");
       var a=s.Submit(new SailStep(1,Heading:steer,BattleFrames:1));Need(a.Accepted,"ranged public frame");
       for(int m=0;s.Pending.Kind==PendingKind.EventDialog;m++)Need(m<350&&s.Submit(new AdvanceDialog()).Accepted,"ranged dialog");
    }
    Console.WriteLine($"SANTO SIDE1 #41 ranged RESULT t{tick}->{w.WorldTick}, {stop}, frames {frames}, min {min:F1}, effective window {broad}, reload resets {fired}, own {hp0}/{c0}, foe initial {e0}, screen {s.Pending.Screen}, new scans "+string.Join("|",s.EventScans.Skip(seen).Where(x=>x.Kind==2).Select(x=>$"{x.W2}/{x.W3}"))+$"; Havana #18 {hav0}->{EnemyShare(61,18)}; #62 now {EnemyShare(62,18)}, #63 now {EnemyShare(63,18)}, capital #18 {w.Forces[18].CapitalTownId}; final "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")??[]));
    Console.WriteLine($"SANTO SIDE1 #41 actual after t{w.WorldTick}, ships {LiveShips(fleet)} aux {LiveShips(active)} proxy nav{active.NavigationFlags} order {active.ActionOrderMode}->{active.ActionTargetTownId}; towns {TownShares()}; #41 nav{w.Fleets[41].NavigationFlags}, #18 capital {w.Forces[18].CapitalTownId}, #19 {gold.DiplomaticStates[19]}, proofs {ReadyForE88()}");
    if(args.Contains("--santo-supported-next")&&s.Pending.Screen==ScreenId.OceanSceneView&&s.EventScans.Skip(seen).Any(x=>x.Kind==2&&x.W2==0&&x.W3==73))SantoSupportedNext();

}

void SantoSupportedNext()
{
    if(w.WorldTick!=127177||s.Pending.Screen!=ScreenId.OceanSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return;
    int Total(int k)=>w.Towns[k].ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent);
    void Sample(string label){
        var foe=w.Fleets[22];
        Console.WriteLine($"SANTO WIN NEXT {label} t{w.WorldTick}, {s.Pending.Screen} at {fleet.PosX}/{fleet.PosY} {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, #22 {foe.PosX}/{foe.PosY} nav{foe.NavigationFlags} order{foe.ActionOrderMode}→{foe.ActionTargetTownId}, #41 nav{w.Fleets[41].NavigationFlags}; "+string.Join(" ",new[]{61,62,63,64}.Select(k=>$"{k} known={(w.Towns[k].TownFlags&2)!=0} total{Total(k)} [{string.Join("|",w.Towns[k].ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))}]")));
    }
    Sample("start");
    var sj=w.TownStatics[63];var e=w.Fleets[22];
    if(EnemyShare(63,w.PlayerForceId)<=0||EnemyShare(63,18)<=0||(w.Towns[63].TownFlags&2)==0||Math.Max(Math.Abs(e.PosX-sj.SeaEntryX),Math.Abs(e.PosY-sj.SeaEntryY))<=430||(w.Fleets[41].NavigationFlags&1)==0)return;
    santoSide1NextGuard=true;earlyE88SafeSail=true;neutralSaintJohnStage=true;
    try {
       if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
       Hop(63,"聖約翰",new[]{(12600,7880),(12648,7912),(12664,7928)},maneuver:true,atSea:true,maxTicks:420);
    }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally {santoSide1NextGuard=false;earlyE88SafeSail=false;neutralSaintJohnStage=false;}
    Sample("arrival");
    if(fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[19]!=0||EnemyShare(63,w.PlayerForceId)<=0)return;
    Console.WriteLine($"SANTO WIN NEXT actual #63 commerce {SqueezeEnemyAtPort(63,18,1)}, proofs {ReadyForE88()}");
    Sample("settled");
    if(args.Contains("--santo-supported-jamaica"))SantoSupportedJamaica();
}
void SantoSupportedJamaica()
{
    if(w.WorldTick!=127333||fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0||EnemyShare(63,w.PlayerForceId)!=100||EnemyShare(62,w.PlayerForceId)!=100||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return;
    int Total(int k)=>w.Towns[k].ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent);
    bool Vacancy()=>Total(64)<100&&w.Towns[64].ForceShares.Any(z=>z.ForceId==26)&&(w.Towns[64].FacilityBitmask&192)!=0;
    var st=w.TownStatics[64];var e=w.Fleets[22];
    void Sample(string marker){Console.WriteLine($"SANTO WIN JAMAICA {marker} t{w.WorldTick}, main at {fleet.PosX}/{fleet.PosY}, screen {s.Pending.Screen}, berth {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, #22 {e.PosX}/{e.PosY} order {e.ActionOrderMode}->{e.ActionTargetTownId}, #64 known {(w.Towns[64].TownFlags&2)!=0}, total {Total(64)}, shares "+string.Join("|",w.Towns[64].ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))+$"; #18/#19 {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}, proofs {ReadyForE88()}");}
    Sample("start");
    if(!Vacancy()||Math.Max(Math.Abs(e.PosX-st.SeaEntryX),Math.Abs(e.PosY-st.SeaEntryY))<430||(w.Fleets[41].NavigationFlags&1)==0)return;
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    santoStill=0;santoPriorX=-1;santoPriorY=-1;santoSide1NextGuard=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try {Hop(64,"牙買加",new[]{(12648,7912),(12488,7928),(12328,8040),(11640,8104),(11496,8040),(11480,8024)},maneuver:true,maxTicks:850);}
    catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally {santoSide1NextGuard=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    if(args.Contains("--santo-jamaica-clearance")&&w.WorldTick==127746&&fleet.PosX==11680&&fleet.PosY==8101&&s.Pending.Screen==ScreenId.OceanSceneView&&Vacancy()&&gold.DiplomaticStates[19]==0){
        laneLastX=e.PosX;laneEastTicks=0;santoJamaicaLane=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
        try {Hop(64,"牙買加",new[]{(11688,8256),(11496,8256),(11496,8040),(11480,8024)},maneuver:true,atSea:true,maxTicks:420);}
        catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
        finally {santoJamaicaLane=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    }
    Sample("arrival");
    if(fleet.CurrentTownId!=64||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Vacancy()||gold.DiplomaticStates[19]!=0)return;
    Do(new EnterFacility((w.Towns[64].FacilityBitmask&128)!=0?7:6));
    if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(z=>z.Index==0&&z.Enabled)!=true)return;
    Do(new ChooseMenuItem(0));Console.WriteLine($"SANTO WIN JAMAICA public contract quote {s.Pending.MsgId} {s.Pending.Text}, min {s.Pending.MinAmount}, max {s.Pending.MaxAmount}, screen {s.Pending.Screen}");
    if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0)return;
    Do(new CommercialInvest(s.Pending.MaxAmount));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    Sample("contract");
    if(EnemyShare(64,w.PlayerForceId)<=0||gold.DiplomaticStates[19]!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
    Console.WriteLine($"SANTO WIN JAMAICA normal #18 squeeze {SqueezeEnemyAtPort(64,18,2)}");
    Sample("settled");
    if(args.Contains("--santo-jamaica-havana"))SantoJamaicaHavana();
}
void SantoJamaicaHavana()
{
    uint start=w.WorldTick;
    int Total(int i)=>w.Towns[i].ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent);
    string FleetRead(int i){var x=w.Fleets[i];return $"{i}@{x.PosX}/{x.PosY}, cur {x.CurrentTownId}, nav{x.NavigationFlags}, mode{x.ActionOrderMode}→{x.ActionTargetTownId}";}
    void Sample(string mark)=>Console.WriteLine($"JAMAICA HAVANA {mark} t{w.WorldTick}, main {fleet.PosX}/{fleet.PosY} #{fleet.CurrentTownId}/nav{fleet.NavigationFlags} {s.Pending.Screen}, {FleetRead(22)} {FleetRead(41)}; "+string.Join(" ",new[]{61,62,63,64}.Select(k=>$"{k} known{(w.Towns[k].TownFlags&2)!=0} total{Total(k)} "+string.Join("|",w.Towns[k].ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))))+$"; wars {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}, proofs {ReadyForE88()}");
    Sample("same-current");
    bool Allowed()=>gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&ReadyForE88()&&EnemyShare(61,w.PlayerForceId)==0&&Total(61)==98&&EnemyShare(61,18)==98&&w.Towns[61].ForceShares.Any(q=>q.ForceId==26);
    var e=w.Fleets[22];
    if(start!=128143||s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=64||(fleet.NavigationFlags&8)!=0||!Allowed()||e.CurrentTownId!=62||(e.NavigationFlags&8)!=0||e.ActionTargetTownId!=62||(w.Fleets[41].NavigationFlags&1)==0)return;
    santoStill=0;santoPriorX=-1;santoPriorY=-1;santoSide1NextGuard=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try{Hop(61,"哈瓦那",new[]{(11464,8040),(11336,8072),(10776,7768),(10536,7544),(10792,7384),(10840,7400),(10856,7416)},maneuver:true,maxTicks:1450);}
    catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally{santoSide1NextGuard=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Sample("actual arrival");
    if(fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Allowed())return;
    Do(new EnterFacility(7));
    if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)!=true)return;
    Do(new ChooseMenuItem(0));Console.WriteLine($"JAMAICA HAVANA actual public contract quote {s.Pending.MinAmount}/{s.Pending.MaxAmount} {s.Pending.Screen}");
    if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0)return;
    Do(new CommercialInvest(s.Pending.MaxAmount));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    Sample("contract");
    if(s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[19]!=0||EnemyShare(61,w.PlayerForceId)<=0)return;
    Console.WriteLine($"JAMAICA HAVANA normal commerce {SqueezeEnemyAtPort(61,18,5)}");
    Sample("settled");
    if(args.Contains("--santo-supported22")&&w.WorldTick==129450)Santo22Prep();
    if(args.Contains("--santo-havana-live-readout")&&w.WorldTick==129450)SantoHavanaLiveReadout();

}
void SantoHavanaLiveReadout()
{
    uint tick=w.WorldTick;
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var sh=new Uw4.Core.Rules.ShipRules(ctx);
    var cr=new Uw4.Core.Rules.CrewRules(ctx);
    int F(Uw4.Data.Fleet u)=>u.CommanderPersonId<w.Persons.Length?w.Persons[u.CommanderPersonId].ForceId:26;
    foreach(var (u,k) in w.Fleets.Select((u,k)=>(u,k)).Where(z=>z.k is 22 or 41 or 63 or 68||F(z.u)==18&&(z.u.NavigationFlags&1)==0)){
        var exact=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,sh,k);
        Console.WriteLine($"HAVANA READOUT t{tick} Fleet {k}, leader {u.CommanderPersonId}, force {F(u)}, XY {u.PosX}/{u.PosY}, current {u.CurrentTownId}, nav{u.NavigationFlags}, mode{u.ActionOrderMode}→{u.ActionTargetTownId}, route {u.AutoSailRouteId}, fatigue {u.Fatigue}, load exact={exact?.IsLive} {exact?.Count}/{exact?.Hull}/{exact?.Crew}, actualIds "+string.Join("|",u.ShipInstanceIds.Where(j=>j!=208))+"; dynamic "+string.Join("|",u.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}(req{sh.RequiredCrew(w.Ships[j])})/{w.Ships[j].Water}/{w.Ships[j].Food}/gun{w.Ships[j].CannonId}")));
    }
    var t=w.TownStatics[62];
    Console.WriteLine($"HAVANA READOUT t{tick} total active #18={w.Fleets.Count(z=>F(z)==18&&(z.NavigationFlags&1)==0)}, capital={w.Forces[18].CapitalTownId}, capital cash={w.Forces[18].TreasuryGold}, public target/shares at #62 {t.SeaEntryX}/{t.SeaEntryY}, facilities {w.Towns[62].FacilityBitmask}, D{w.Towns[62].MilitaryDev}; #18 holdings "+string.Join("|",w.Towns.Select((_,k)=>(k,n:EnemyShare(k,18))).Where(z=>z.n>0).Select(z=>$"{z.k}:{z.n}"))+$"; main officers {cr.FindFlagshipRolePerson(1)}/{cr.FindFlagshipRolePerson(9)}, main ships "+string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}")));
    Need(w.WorldTick==tick&&s.Pending.Screen==ScreenId.TradeMenu&&fleet.CurrentTownId==61,"pure current fleet readout");
}

void Santo22Prep()
{
    if(w.WorldTick!=129450||s.Pending.Screen!=ScreenId.TradeMenu||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return;
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var cr=new Uw4.Core.Rules.CrewRules(ctx);var sh=new Uw4.Core.Rules.ShipRules(ctx);
    var main=fleet.ShipInstanceIds.Where(j=>j<100).ToArray();
    var aux=w.Fleets[63];var foe=w.Fleets[22];
    string List()=>string.Join("|",main.Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}"));
    void Sample(string m)=>Console.WriteLine($"SANTO22 PREP {m} t{w.WorldTick} {s.Pending.Screen}, main {List()}, fatigue{fleet.Fatigue}, officers N{cr.FindFlagshipRolePerson(1)}/G{cr.FindFlagshipRolePerson(9)}, #22 {foe.PosX}/{foe.PosY} {foe.CurrentTownId}/nav{foe.NavigationFlags} mode{foe.ActionOrderMode}->{foe.ActionTargetTownId}, #41 nav{w.Fleets[41].NavigationFlags}, ally {aux.PosX}/{aux.PosY} #{aux.CurrentTownId}/nav{aux.NavigationFlags} mode{aux.ActionOrderMode}->{aux.ActionTargetTownId} ship17 {w.Ships[17].Durability}/{w.Ships[17].SailorCount}");
    bool Ally()=>aux.CommanderPersonId==24&&aux.CurrentTownId==62&&(aux.NavigationFlags&9)==0&&aux.ActionOrderMode==3&&aux.ActionTargetTownId==62&&aux.ShipInstanceIds[0]==17&&w.Ships[17].Durability>=65&&w.Ships[17].SailorCount>=sh.RequiredCrew(w.Ships[17]);
    bool FoeDock()=>foe.CurrentTownId==62&&(foe.NavigationFlags&9)==0&&foe.ActionOrderMode==3&&foe.ActionTargetTownId==62;
    var originalCash=gold.TreasuryGold;
    Sample("start");
    if(main.Length!=5||!Ally()||!FoeDock()||cr.FindFlagshipRolePerson(1)!=32||cr.FindFlagshipRolePerson(9)!=21)return;
    Do(new SelectTradeMenu(3));
    Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
    Sample("public repair");
    if(s.Pending.Screen!=ScreenId.TownSceneView||!Ally()||!FoeDock())return;
    if(fleet.Fatigue>16){
      Do(new EnterFacility(8));
      if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(0));
      for(int k=0;k<12&&s.Pending.Kind==PendingKind.YesNo;k++)Answer(s.Pending.MsgId!=99&&(s.Pending.Text?.Contains("停戰")!=true));
      if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
    }
    if(s.Pending.Screen!=ScreenId.TownSceneView||!Ally()||!FoeDock())return;
    if(main.Skip(1).Any(j=>w.Ships[j].SailorCount<68)){
      Do(new EnterFacility(4));
      if(s.Pending.Screen!=ScreenId.TavernMenu)return;
      Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
      Do(new SelectTavernMenu(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
      for(int k=0;k<8&&s.Pending.Kind==PendingKind.YesNo;k++){Console.WriteLine($"SANTO22 decline optional recruit prompt {s.Pending.MsgId}: {s.Pending.Text}");Answer(false);}
      if(s.Pending.Kind==PendingKind.CrewAlloc){
       var a=s.Screen.CrewAlloc!;
       int[] minima={109,70,70,70,70};
       if(a.Rows.Count!=5||a.Target<minima.Sum()||a.Rows.Select((q,k)=>q.Capacity>=minima[k]).Any(x=>!x)){Console.WriteLine($"SANTO22 needed >=389 crew actual {a.Target}; stop");return;}
       var plan=minima.ToArray();int left=a.Target-plan.Sum();
       for(int cycle=0;left>0&&cycle<400;cycle++)
        for(int k=0;k<5&&left>0;k++)if(plan[k]<a.Rows[k].Capacity){plan[k]++;left--;}
       if(left!=0)return;
       foreach(var op in a.StepsTo(plan))Do(op);
       Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
      }
      if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
    }
    Sample("public crew");
    if(s.Pending.Screen!=ScreenId.TownSceneView||!Ally()||!FoeDock())return;
    Do(new EnterFacility(3));
    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
    Sample("ready");
    Console.WriteLine($"SANTO22 preparation cost {originalCash-gold.TreasuryGold}");
    if(!args.Contains("--santo-supported22-approach")||s.Pending.Screen!=ScreenId.PierMenu||fleet.Fatigue>22||!Ally()||!FoeDock()||gold.DiplomaticStates[19]!=0||cr.FindFlagshipRolePerson(1)!=32||cr.FindFlagshipRolePerson(9)!=21
        ||main.Any(j=>w.Ships[j].Durability<68||w.Ships[j].SailorCount<70||w.Ships[j].Water<390||w.Ships[j].Food<390))return;
    uint here=w.WorldTick;
    santo22Approach=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try {Hop(62,"聖多明尼加",new[]{(10872,7400),(11448,7400),(12264,7728),(12456,7899),(12424,8008),(12318,8047)},maneuver:true,fromPier:true,maxTicks:1700);}
    catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally{santo22Approach=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Sample("approach stop");
    var v=s.Screen.NavalBattle;
    Console.WriteLine($"SANTO22 contact t{here}->{w.WorldTick} {s.Pending.Screen}, xy{fleet.PosX}/{fleet.PosY}, underFire{w.UnderFireTownId}, target{w.TargetOrRetreatFleetId}/{w.PlayerFleetId}, loaded "+string.Join("|",v?.Ships.Select(q=>$"{q.Side}:{q.FleetId}/{q.ShipSlot}/{q.Durability}/{q.SailorCount}")??[]));
    if(args.Contains("--santo62-after-depart")&&w.WorldTick==129888&&s.Pending.Screen==ScreenId.OceanSceneView){Santo62AfterDepart();return;}
    if(!args.Contains("--santo-supported22-combat")||v==null||s.Pending.Screen!=ScreenId.NavalBattleView||w.UnderFireTownId!=98||w.TargetOrRetreatFleetId!=w.PlayerFleetId||gold.DiplomaticStates[19]!=0)return;
    var opponents=v.Ships.Where(q=>q.Side is 2 or 3).ToArray();
    var ally=v.Ships.Where(q=>q.Side==1).ToArray();
    if(ally.Length!=1||ally[0].FleetId!=63||ally[0].ShipSlot!=17||ally[0].Durability<65||ally[0].SailorCount<130||opponents.Length!=4||opponents.Any(q=>q.FleetId!=22)||v.Ships.Count(q=>q.Side==0&&q.Durability>=68&&q.SailorCount>=68)!=5)return;
    Santo22Battle();
}

void Santo62AfterDepart()
{
    if(w.WorldTick!=129888||fleet.PosX!=11967||fleet.PosY!=7609||s.Pending.Screen!=ScreenId.OceanSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||w.Forces[18].CapitalTownId!=61||EnemyShare(62,w.PlayerForceId)!=88||EnemyShare(62,18)!=10||!ReadyForE88())return;
    var enemy=w.Fleets[22];var ally=w.Fleets[63];
    string Rows()=>string.Join(" ",new[]{61,62,63,64}.Select(k=>$"{k}:" + string.Join("|",w.Towns[k].ForceShares.Select(z=>$"{z.ForceId}={z.SharePercent}"))));
    void Sample(string status)=>Console.WriteLine($"SANTO QUIET62 {status} t{w.WorldTick}, {s.Pending.Screen}, main {fleet.PosX}/{fleet.PosY} {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, #22 {enemy.PosX}/{enemy.PosY} nav{enemy.NavigationFlags} order{enemy.ActionOrderMode}->{enemy.ActionTargetTownId}; support {ally.PosX}/{ally.PosY} nav{ally.NavigationFlags} order{ally.ActionOrderMode}->{ally.ActionTargetTownId}, ship17 {w.Ships[17].Durability}/{w.Ships[17].SailorCount}; cap18 {w.Forces[18].CapitalTownId}, #19 {gold.DiplomaticStates[19]}, five+#187 {ReadyForE88()}, shares {Rows()}");
    Sample("start");
    if(enemy.CurrentTownId!=62||(enemy.NavigationFlags&9)!=0||enemy.ActionOrderMode!=4||enemy.ActionTargetTownId!=64||ally.CurrentTownId!=62||ally.ActionOrderMode!=3||ally.CommanderPersonId!=24||ally.ShipInstanceIds[0]!=17)return;
    santo22Quiet62=true;santo22ObservedLeave=false;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try{Hop(62,"聖多明尼加",new[]{(12264,7728),(12456,7899),(12424,8008),(12296,7992),(12296,7976)},maneuver:true,atSea:true,maxTicks:560);}
    catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally{santo22Quiet62=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Sample("approach end");
    if(args.Contains("--santo62-high-berth")&&w.WorldTick==129889&&fleet.PosX==11971&&fleet.PosY==7611&&s.Pending.Screen==ScreenId.OceanSceneView){SantoHigh62();return;}

    if(!santo22ObservedLeave||fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[19]!=0||gold.DiplomaticStates[18]!=2||w.Forces[18].CapitalTownId!=61||EnemyShare(62,w.PlayerForceId)<=0||EnemyShare(62,18)<=0)return;
    if(ally.CommanderPersonId!=24||ally.CurrentTownId!=62||(ally.NavigationFlags&9)!=0||ally.ActionOrderMode!=3||ally.ShipInstanceIds[0]!=17||w.Ships[17].Durability<65||w.Ships[17].SailorCount<130)return;
    Console.WriteLine($"SANTO QUIET62 one normal commerce {SqueezeEnemyAtPort(62,18,1)}");
    Sample("settled");
}

void SantoHigh62()
{
    if(w.WorldTick!=129889||s.Pending.Screen!=ScreenId.OceanSceneView||fleet.PosX!=11971||fleet.PosY!=7611||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||w.Forces[18].CapitalTownId!=61||EnemyShare(62,w.PlayerForceId)!=88||EnemyShare(62,18)!=10||!ReadyForE88())return;
    var e=w.Fleets[22];var a=w.Fleets[63];
    string Rows()=>string.Join(" ",new[]{61,62,63,64}.Select(k=>$"{k}:" + string.Join("|",w.Towns[k].ForceShares.Select(z=>$"{z.ForceId}={z.SharePercent}"))));
    void Sample(string phase)=>Console.WriteLine($"SANTO HIGH62 {phase} t{w.WorldTick}, {s.Pending.Screen} at {fleet.PosX}/{fleet.PosY} #{fleet.CurrentTownId}/nav{fleet.NavigationFlags}, #22 {e.PosX}/{e.PosY} nav{e.NavigationFlags} mode{e.ActionOrderMode}->{e.ActionTargetTownId}, proxy {a.PosX}/{a.PosY} #{a.CurrentTownId}/nav{a.NavigationFlags} mode{a.ActionOrderMode}->{a.ActionTargetTownId}, ship17 {w.Ships[17].Durability}/{w.Ships[17].SailorCount}, #41 nav{w.Fleets[41].NavigationFlags}, #18 capital {w.Forces[18].CapitalTownId}, #19 {gold.DiplomaticStates[19]}, proofs {ReadyForE88()}, {Rows()}");
    Sample("start");
    if((e.NavigationFlags&8)==0||e.ActionOrderMode!=3||e.ActionTargetTownId!=61||a.ActionOrderMode!=6||(w.Fleets[41].NavigationFlags&1)==0)return;
    santoHigh62=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try{Hop(62,"聖多明尼加",new[]{(12128,7528),(12464,7608),(12464,7864),(12464,8032),(12336,8056),(12296,8016),(12296,7976)},maneuver:true,atSea:true,maxTicks:630);}
    catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally{santoHigh62=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Sample("arrival");
    if(!santoObservedWest||fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||w.Forces[18].CapitalTownId!=61||EnemyShare(62,w.PlayerForceId)<=0||EnemyShare(62,18)<=0)return;
    Console.WriteLine($"SANTO HIGH62 one commercial {SqueezeEnemyAtPort(62,18,1)}");
    Sample("settled");
    if(args.Contains("--santo-july-observe")&&w.WorldTick==130371)SantoJulyObserve();
    if(args.Contains("--santo-final-ready-read")&&w.WorldTick==130371)SantoFinalReadyRead();

}

void Santo22Battle(){
    var w22=s.Screen.NavalBattle!;
    var initial=w22.Ships.Where(z=>z.Side is 0 or 1).ToDictionary(z=>z.MobileSlot,z=>(z.Durability,z.SailorCount));
    int StartH(int t)=>EnemyShare(t,18);
    uint started=w.WorldTick;int seen=s.EventScans.Count, capitalBefore=StartH(61), santoBefore=StartH(62);
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var flagship=w.Ships[fleet.ShipInstanceIds[0]];
    int a=new Uw4.Core.Rules.AbilityRules(ctx).GetRoleStat(9,6,0);
    int range=(data.Texts.Battle.Cannon(flagship.CannonId)?.BaseRange??0)+(a<=100?-12:a<=300?a/75:a/30);
    var chart=s.Screen.Ocean?.Chart;
    int frames=0;double min=999;string why="bounded/no additional attempt";
    for(;frames<840&&s.Pending.Screen==ScreenId.NavalBattleView;frames++){
      var v=s.Screen.NavalBattle!;
      var me=v.Ships.FirstOrDefault(q=>q.Side==0&&q.MobileSlot==0);
      var friendly=v.Ships.Where(q=>q.Side is 0 or 1).ToArray();
      var foes=v.Ships.Where(q=>q.Side is 2 or 3&&q.Durability>0&&q.BattleState is not(4 or 5 or 6)).ToArray();
      if(me==null||friendly.Length!=6||foes.Length==0)break;
      var head=foes.MinBy(z=>z.MobileSlot)!;double Near(double x,double y)=>foes.Min(z=>Math.Sqrt(Math.Pow(z.FineX-x,2)+Math.Pow(z.FineY-y,2)));
      double r=Near(me.FineX,me.FineY);
      min=Math.Min(r,min);
      if(r<56||me.Durability<82||me.SailorCount<92||friendly.Any(q=>q.BattleState is 4 or 5 or 6||initial[q.MobileSlot].Durability-q.Durability>14||initial[q.MobileSlot].SailorCount-q.SailorCount>19)||gold.DiplomaticStates[19]!=0){
          why=$"hard stop min {r:F1}, friendly "+string.Join("|",friendly.Select(z=>$"{z.MobileSlot}:{z.Durability}/{z.SailorCount}"));break;
      }
      double dx=head.FineX-me.FineX,dy=head.FineY-me.FineY, rLead=Math.Sqrt(dx*dx+dy*dy);
      int bearing=(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)&255;
      int steer=Enumerable.Range(0,32).Select(z=>z*8).MaxBy(h=>{
         double rad=h*Math.PI/128,X=me.FineX+23*Math.Sin(rad),Y=me.FineY-23*Math.Cos(rad);
         if(chart?.CellClass((int)X/16,(int)Y/16)==2)return -1e6;
         double close=Near(X,Y), projected=Math.Sqrt(Math.Pow(head.FineX-X,2)+Math.Pow(head.FineY-Y,2));
         int arc=Math.Abs(Signed(bearing-h)), turn=Math.Abs(Signed(h-me.Heading));
         return r<70?close*7-turn*.9:-4*Math.Abs(projected-Math.Min(range-10,84))-Math.Abs(arc-72)*.8-turn*.75-Math.Max(0,70-close)*12;
      });
      var oc=s.Screen.Ocean;
      if(oc!=null){
         if(oc.Anchored)Do(new ToggleAnchor(false));if(oc.HalfSail)Do(new ToggleHalfSail(false));
         int trim=Math.Clamp(Signed(oc.WindAngle-me.Heading)/2,-48,48)/4*4,sail=Signed(oc.SailAngle);
         if(trim!=sail)Do(new TurnSail(sail>trim?-4:4));
      }
      if(frames%45==0)Console.WriteLine($"SANTO22 fight f{frames} t{w.WorldTick}, flagship {me.Durability}/{me.SailorCount} nearest {r:F1}, lead {rLead:F1}/{head.Durability} angle {Math.Abs(Signed(bearing-me.Heading))}, support "+string.Join("|",friendly.Where(q=>q.Side==1).Select(q=>$"{q.Durability}/{q.SailorCount}"))+", loaded foes "+string.Join("|",foes.Select(q=>$"{q.MobileSlot}:{q.Durability}/{q.SailorCount}")));
      Do(new SailStep(1,Heading:steer,BattleFrames:1));
    }
    Console.WriteLine($"SANTO22 RESULT t{started}->{w.WorldTick}, frames{frames}, {why}, min{min:F1}, screen{s.Pending.Screen}; scans "+string.Join("|",s.EventScans.Skip(seen).Where(x=>x.Kind==2).Select(x=>$"{x.W2}/{x.W3}"))+$"; #61 {capitalBefore}->{StartH(61)} #62 {santoBefore}->{StartH(62)}, capital #18 {w.Forces[18].CapitalTownId}, #19 {gold.DiplomaticStates[19]}, proofs {ReadyForE88()}; actual ships "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(q=>$"{q.Side}:{q.FleetId}/{q.Durability}/{q.SailorCount}")??[]));
}
void SantoFinalReadyRead()
{
    uint tick=w.WorldTick;
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var sh=new Uw4.Core.Rules.ShipRules(ctx);
    var st=w.TownStatics[61];var sc=w.TownStatics[62];var p=w.Fleets[63];var pirate=26;
    int F(Uw4.Data.Fleet z)=>z.CommanderPersonId<w.Persons.Length?w.Persons[z.CommanderPersonId].ForceId:26;
    int D(int x,int y,int rx,int ry){int dx=Math.Abs(x-rx);return Math.Max(Math.Min(dx,40000-dx),Math.Abs(y-ry));}
    Console.WriteLine($"SANTO FINAL t{tick} held #18 capital{w.Forces[18].CapitalTownId} cash{w.Forces[18].TreasuryGold}, whole holdings "+string.Join("|",w.Towns.Select((_,k)=>(k,n:EnemyShare(k,18))).Where(z=>z.n>0).Select(z=>$"{z.k}:{z.n}"))+"; main "+string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}"))+$"; scene{s.Pending.Screen}, #19 {gold.DiplomaticStates[19]}, proofs {ReadyForE88()}");
    int[] ids=w.Fleets.Select((q,k)=>(q,k)).Where(z=>z.k is 22 or 41 or 63 or 68||F(z.q)==18&&(z.q.NavigationFlags&1)==0||F(z.q)==pirate&&(z.q.NavigationFlags&1)==0&&z.q.ActionOrderMode==9&&D(z.q.PosX,z.q.PosY,st.MapX,st.MapY)<=3333).Select(z=>z.k).Distinct().ToArray();
    foreach(int id in ids){
       var z=w.Fleets[id];var est=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,sh,id);
       Console.WriteLine($"SANTO FINAL candidate #{id} force{F(z)} leader {z.CommanderPersonId}, XY {z.PosX}/{z.PosY}, town {z.CurrentTownId}, nav{z.NavigationFlags}, mode{z.ActionOrderMode}->{z.ActionTargetTownId}, route{z.AutoSailRouteId}, gapHavana {D(z.PosX,z.PosY,st.MapX,st.MapY)}, gapProxy {D(z.PosX,z.PosY,p.PosX,p.PosY)}, gapSanto {D(z.PosX,z.PosY,sc.SeaEntryX,sc.SeaEntryY)}, actualMobile={est?.IsLive} {est?.Count}/{est?.Hull}/{est?.Crew}; names "+string.Join("|",z.ShipInstanceIds.Where(j=>j!=208))+"; current real hulls "+string.Join("|",z.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}(req{sh.RequiredCrew(w.Ships[j])})/gun{w.Ships[j].CannonId}")));
    }
    Console.WriteLine($"SANTO FINAL same-state tick={w.WorldTick==tick} nearby raiders {ids.Count(i=>F(w.Fleets[i])==pirate&&w.Fleets[i].ActionOrderMode==9)}");
}
void SantoJulyObserve()
{
    if(w.WorldTick!=130371||s.Pending.Screen!=ScreenId.TradeMenu||fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||w.Forces[18].CapitalTownId!=61||!ReadyForE88())return;
    const uint firstJuly=131328;uint start=w.WorldTick;
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var sr=new Uw4.Core.Rules.ShipRules(ctx);var h=w.TownStatics[61];
    int F(Uw4.Data.Fleet z)=>z.CommanderPersonId<w.Persons.Length?w.Persons[z.CommanderPersonId].ForceId:26;
    int D(int x,int y,int rx,int ry){int dx=Math.Abs(x-rx);return Math.Max(Math.Min(dx,40000-dx),Math.Abs(y-ry));}
    string F2(int id){var q=w.Fleets[id];return $"#{id} {q.PosX}/{q.PosY},{q.CurrentTownId}/nav{q.NavigationFlags}/mode{q.ActionOrderMode}->{q.ActionTargetTownId}, route {q.AutoSailRouteId}, hull IDs "+string.Join(",",q.ShipInstanceIds.Where(j=>j!=208));}
    int[] Reopening()=>w.Towns.Select((_,i)=>i).Where(i=>i!=61&&EnemyShare(i,18)>2).ToArray();
    void Sample(string m)=>Console.WriteLine($"SANTO JULY {m} t{w.WorldTick}, date {Uw4.Core.Time.Calendar.At(w.WorldTick).Month}/{Uw4.Core.Time.Calendar.At(w.WorldTick).Day}, actual main {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, {s.Pending.Screen} msg{s.Pending.MsgId} {s.Pending.Text}; cap {w.Forces[18].CapitalTownId}, cash{w.Forces[18].TreasuryGold}, fleet #18 count {w.Fleets.Count(q=>F(q)==18&&(q.NavigationFlags&1)==0)}, holdings "+string.Join("|",w.Towns.Select((_,i)=>i).Where(i=>EnemyShare(i,18)>0).Select(i=>$"{i}:{EnemyShare(i,18)}"))+$"; {F2(41)}; {F2(22)}; #19 {gold.DiplomaticStates[19]}, main crew "+string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}")));
    bool Valid()=>fleet.CurrentTownId==62&&(fleet.NavigationFlags&8)==0&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&w.Forces[18].CapitalTownId==61&&Reopening().Length==0&&ReadyForE88();
    Sample("start");
    if(!Valid()||(w.Fleets[41].NavigationFlags&1)==0)return;
    Do(new SelectTradeMenu(3));Do(new EnterFacility(8));
    int played=s.EventScans.Count;
    for(int d=0;d<20&&w.WorldTick<firstJuly&&s.Pending.Screen==ScreenId.InnMenu&&Valid()&&(w.Fleets[41].NavigationFlags&1)!=0;d++){
        uint prev=w.WorldTick;
        Do(new SelectInnMenu(0));
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387&&s.Pending.Text?.Contains("１枚金幣")==true){Console.WriteLine($"SANTO JULY ordinary fee t{w.WorldTick} {s.Pending.Text}");Yes();}
        int p=0;
        while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99&&s.Pending.Text?.Contains("收支報告")==true&&p++<3)Answer(false);
        Sample($"night {d+1}");
        if(!Valid()||w.WorldTick-prev!=48||s.EventScans.Skip(played).Any(z=>z.Kind==2)||(w.Fleets[41].NavigationFlags&1)==0)break;
    }
    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
    Sample("stop");
    var revived=w.Fleets[41];
    if((revived.NavigationFlags&1)==0){
       var estimate=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,sr,41);
       var foe=w.Fleets[22];
       Console.WriteLine($"SANTO JULY actual #41 revival t{w.WorldTick} delta {w.WorldTick-start}, dist Havana{D(revived.PosX,revived.PosY,h.MapX,h.MapY)}, dist #22 {D(revived.PosX,revived.PosY,foe.PosX,foe.PosY)}, dist Santo {D(revived.PosX,revived.PosY,fleet.PosX,fleet.PosY)}, roster {estimate?.IsLive}/{estimate?.Count}/{estimate?.Hull}/{estimate?.Crew}, separation from #22 at W2 not tested; #19 {gold.DiplomaticStates[19]}");
    }
    if(args.Contains("--santo-july41-entry")&&w.WorldTick==131331)SantoJuly41Entry();

}

void SantoJuly41Entry()
{
    if(w.WorldTick!=131331||s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||w.Forces[18].CapitalTownId!=61||EnemyShare(61,18)!=1||!ReadyForE88())return;
    var e=w.Fleets[22];var small=w.Fleets[41];
    int Gap()=>Math.Max(Math.Abs(e.PosX-small.PosX),Math.Abs(e.PosY-small.PosY));
    void Sample(string phase)=>Console.WriteLine($"JULY41 {phase} t{w.WorldTick} {s.Pending.Screen}, main {fleet.PosX}/{fleet.PosY}/{fleet.NavigationFlags}; #41 {small.PosX}/{small.PosY} nav{small.NavigationFlags} {small.ActionOrderMode}->{small.ActionTargetTownId}; #22 {e.PosX}/{e.PosY} nav{e.NavigationFlags} {e.ActionOrderMode}->{e.ActionTargetTownId}; separation {Gap()}, cap18 {w.Forces[18].CapitalTownId}, #19 {gold.DiplomaticStates[19]}, holdings "+string.Join("|",w.Towns.Select((_,n)=>n).Where(n=>EnemyShare(n,18)>0).Select(n=>$"{n}:{EnemyShare(n,18)}")));
    bool Shares()=>gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&w.Forces[18].CapitalTownId==61&&EnemyShare(61,18)==1&&w.Towns.Select((_,n)=>n).Where(n=>n!=61).All(n=>EnemyShare(n,18)<=2)&&ReadyForE88();
    Sample("initial");
    if((e.NavigationFlags&8)==0||e.ActionTargetTownId!=64||(small.NavigationFlags&1)!=0)return;
    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
    Do(new SelectInnMenu(0));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387&&s.Pending.Text?.Contains("１枚金幣")==true)Yes();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99&&s.Pending.Text?.Contains("收支報告")==true)Answer(false);
    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
    Sample("one local course sample");
    if(!Shares()||s.Pending.Screen!=ScreenId.TownSceneView||w.WorldTick!=131379||(e.NavigationFlags&8)==0||e.ActionTargetTownId!=64||(small.NavigationFlags&1)!=0||Gap()<180)return;
    Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
    if(s.Pending.Screen!=ScreenId.PierMenu||fleet.ShipInstanceIds.Where(q=>q<100).Any(q=>w.Ships[q].Durability<68||w.Ships[q].SailorCount<74||w.Ships[q].Water<390||w.Ships[q].Food<390))return;
    santoJuly41Approach=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try {
      Hop(61,"哈瓦那",new[]{(12296,8016),(12336,8056),(12464,8032),(12464,7864),(12464,7608),(11912,7576),(11112,7400),(11016,7384),(10952,7384)},maneuver:true,fromPier:true,maxTicks:950);
    }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally{santoJuly41Approach=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Sample("end");
    var v=s.Screen.NavalBattle;
    Console.WriteLine($"JULY41 encounter t{w.WorldTick}: mode{s.Pending.Screen} target {w.TargetOrRetreatFleetId}/{w.PlayerFleetId} under fire{w.UnderFireTownId}; loaded "+string.Join("|",v?.Ships.Select(q=>$"{q.Side}:{q.FleetId}/{q.ShipSlot}/{q.Durability}/{q.SailorCount}")??[]));
    if(args.Contains("--santo-july41-fight")&&w.WorldTick==132052&&s.Pending.Screen==ScreenId.NavalBattleView)SantoJuly41Fight();

}

void SantoJuly41Fight()
{
    if(w.WorldTick!=132052||s.Pending.Screen!=ScreenId.NavalBattleView||w.TargetOrRetreatFleetId!=w.PlayerFleetId||w.UnderFireTownId!=98||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||EnemyShare(61,18)!=1||w.Forces[18].CapitalTownId!=61||!ReadyForE88())return;
    var view=s.Screen.NavalBattle!;
    var foes0=view.Ships.Where(q=>q.Side is 2 or 3).ToArray();
    var friendly0=view.Ships.Where(q=>q.Side==0).ToDictionary(q=>q.MobileSlot,q=>(q.Durability,q.SailorCount));
    if(foes0.Length!=2||foes0.Any(q=>q.FleetId!=41||q.Durability!=70||q.SailorCount!=340)||view.Ships.Any(q=>q.Side==1)||friendly0.Count!=5)return;
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var crew=new Uw4.Core.Rules.CrewRules(ctx);var gunner=crew.FindFlagshipRolePerson(9);var stat=new Uw4.Core.Rules.AbilityRules(ctx).GetRoleStat(9,6,0);
    var flagship=w.Ships[fleet.ShipInstanceIds[0]];
    int maxRange=(data.Texts.Battle.Cannon(flagship.CannonId)?.BaseRange??0)+(stat<=100?-12:stat<=300?stat/75:stat/30);
    if(gunner!=21||maxRange<98)return;
    int F(Uw4.Data.Fleet u)=>u.CommanderPersonId<w.Persons.Length?w.Persons[u.CommanderPersonId].ForceId:26;
    string Holdings()=>string.Join("|",w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,18)>0).Select(k=>$"{k}:{EnemyShare(k,18)}"));
    string Active()=>string.Join("|",w.Fleets.Select((f,k)=>(f,k)).Where(z=>F(z.f)==18&&(z.f.NavigationFlags&1)==0).Select(z=>$"{z.k}:{z.f.NavigationFlags}/{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}"));
    string Ships()=>string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}"));
    uint start=w.WorldTick;int scans=s.EventScans.Count;
    var chart=s.Screen.Ocean?.Chart;
    Console.WriteLine($"JULY41 DUEL before t{start}, gunner {gunner}/{stat}, range {maxRange}, holds {Holdings()}, active {Active()}, main {Ships()}");
    string why="finished or bounded";double min=999;int frames=0;
    for(;frames<1080&&s.Pending.Screen==ScreenId.NavalBattleView;frames++){
       var v=s.Screen.NavalBattle!;
       var me=v.Ships.FirstOrDefault(q=>q.Side==0&&q.MobileSlot==0);
       var friends=v.Ships.Where(q=>q.Side==0).ToArray();
       var enemy=v.Ships.Where(q=>q.Side is 2 or 3).ToArray();
       var alive=enemy.Where(q=>q.Durability>0&&q.BattleState is not(4 or 5 or 6)).ToArray();
       if(me==null||alive.Length==0)break;
       if(enemy.Any(q=>q.FleetId!=41)||v.Ships.Any(q=>q.Side==1)||gold.DiplomaticStates[19]!=0){why="unexpected added participant or war";break;}
       var nearest=alive.MinBy(q=>Math.Pow(q.FineX-me.FineX,2)+Math.Pow(q.FineY-me.FineY,2))!;
       double dx=nearest.FineX-me.FineX,dy=nearest.FineY-me.FineY,r=Math.Sqrt(dx*dx+dy*dy);
       min=Math.Min(r,min);
       int b=(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)&255;
       if(r<48||me.Durability<80||me.SailorCount<85||friends.Length!=5||friends.Any(q=>q.BattleState is 4 or 5 or 6||friendly0[q.MobileSlot].Durability-q.Durability>14||friendly0[q.MobileSlot].SailorCount-q.SailorCount>19)){
           why=$"reserve/close-range guard self {me.Durability}/{me.SailorCount}, near {r:F1}, friendly "+string.Join("|",friends.Select(q=>$"{q.MobileSlot}:{q.Durability}/{q.SailorCount}"));break;
       }
       int steer=Enumerable.Range(0,32).Select(x=>x*8).MaxBy(h=>{
          double theta=h*Math.PI/128,nx=me.FineX+25*Math.Sin(theta),ny=me.FineY-25*Math.Cos(theta);
          if(chart?.CellClass((int)nx/16,(int)ny/16)==2)return -1e6;
          double near=alive.Min(z=>Math.Sqrt(Math.Pow(z.FineX-nx,2)+Math.Pow(z.FineY-ny,2)));
          int turn=Math.Abs(Signed(h-me.Heading)),aspect=Math.Abs(Signed(b-h));
          return r<75?near*6-turn*.9:r>maxRange+12?(-Math.Abs(near-86)*4-turn*.55):-Math.Abs(near-88)*6-Math.Abs(aspect-78)*.5-turn*.60;
       });
       var o=s.Screen.Ocean;
       if(o!=null){
          if(o.Anchored)Do(new ToggleAnchor(false));
          if(o.HalfSail)Do(new ToggleHalfSail(false));
          int trim=Math.Clamp(Signed(o.WindAngle-me.Heading)/2,-48,48)/4*4,sail=Signed(o.SailAngle);
          if(trim!=sail)Do(new TurnSail(sail>trim?-4:4));
       }
       if(frames%45==0)Console.WriteLine($"JULY41 DUEL f{frames} t{w.WorldTick}, r {r:F1}, heading {me.Heading}->{steer}, self {me.Durability}/{me.SailorCount}, foeHP {alive.Sum(q=>q.Durability)}, all friendly "+string.Join("|",friends.Select(x=>$"{x.Durability}/{x.SailorCount}")));
       Do(new SailStep(1,Heading:steer,BattleFrames:1));
    }
    var actual=s.EventScans.Skip(scans).Where(x=>x.Kind==2).ToArray();
    Console.WriteLine($"JULY41 DUEL RESULT t{start}->{w.WorldTick}, {why}, min {min:F1}, frames {frames}, screen {s.Pending.Screen}, scans "+string.Join("|",actual.Select(x=>$"{x.W2}/{x.W3}"))+$"; Havana #18 {EnemyShare(61,18)}, capital #18 {w.Forces[18].CapitalTownId}; holds {Holdings()}, active {Active()}, #19 {gold.DiplomaticStates[19]}, proofs {ReadyForE88()}, main {Ships()}");
    if(args.Contains("--santo-sequential19")&&actual.Any(x=>x.W2==0&&x.W3==73)&&w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&Active().Length==0)SantoSequential19();

}

void SantoSequential19()
{
    if(w.WorldTick!=132245||s.Pending.Screen!=ScreenId.OceanSceneView||w.Forces[18].CapitalTownId!=98||gold.DiplomaticStates[19]!=0||!ReadyForE88())return;
    var c=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var cr=new Uw4.Core.Rules.CrewRules(c);var a=new Uw4.Core.Rules.AbilityRules(c);var shiprules=new Uw4.Core.Rules.ShipRules(c);
    int F(Uw4.Data.Fleet fl)=>fl.CommanderPersonId<w.Persons.Length?w.Persons[fl.CommanderPersonId].ForceId:26;
    bool Gone18()=>w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&!w.Fleets.Any(q=>F(q)==18&&(q.NavigationFlags&1)==0);
    string Ships()=>string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}"));
    void Sample(string phase){
        Console.WriteLine($"SEQUENTIAL19 {phase} t{w.WorldTick}, main {fleet.PosX}/{fleet.PosY} #{fleet.CurrentTownId}/nav{fleet.NavigationFlags} {s.Pending.Screen}; whole #18 gone {Gone18()}, #19 diplomacy {gold.DiplomaticStates[19]} capital {w.Forces[19].CapitalTownId}, navigator/diplomat {cr.FindFlagshipRolePerson(1)}, gunner {cr.FindFlagshipRolePerson(9)}, main {Ships()}, five+#187 {ReadyForE88()}; #19 holds "+string.Join("|",w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,19)>0).Select(k=>$"{k}:{EnemyShare(k,19)}/{EnemyShare(k,w.PlayerForceId)}")));
        foreach(var (f,k) in w.Fleets.Select((f,k)=>(f,k)).Where(q=>F(q.f)==19&&(q.f.NavigationFlags&1)==0)){
            var es=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,shiprules,k);
            Console.WriteLine($"SEQUENTIAL19 fleet #{k} {f.PosX}/{f.PosY}, port {f.CurrentTownId}, nav{f.NavigationFlags}, mode{f.ActionOrderMode}→{f.ActionTargetTownId}, loaded {es?.IsLive}/{es?.Count}/{es?.Hull}/{es?.Crew}");
        }
    }
    Sample("after genuine dissolution");
    if(!Gone18()||EnemyShare(61,w.PlayerForceId)<=0)return;
    earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try{
        if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
        Hop(61,"哈瓦那",new[]{(10872,7400),(10856,7416)},maneuver:true,atSea:true,maxTicks:330);
    }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally{earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Sample("Havana live berth");
    if(fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Gone18()||gold.DiplomaticStates[19]!=0)return;
    Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
    if(s.Pending.Screen!=ScreenId.TownSceneView||!Gone18())return;
    Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
    if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
    Sample("public ready");
    if(s.Pending.Screen!=ScreenId.TownSceneView||!Gone18()||cr.FindFlagshipRolePerson(1)==236||cr.FindFlagshipRolePerson(9)!=21||gold.DiplomaticStates[19]!=0)return;
    uint t=w.WorldTick;
    Do(new EnterFacility(5));
    if(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==2&&x.Enabled)==true)Do(new SelectGuildMenu(2));
    if(s.Pending.Screen==ScreenId.LetterMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==4&&x.Enabled)==true){
      Do(new ChooseMenuItem(4));
      if(s.Pending.Screen==ScreenId.SelectForceView&&s.Screen.Panel is SelectListPanel list&&list.Ids.Contains(19)){
        Do(new ChooseMenuItem(Array.IndexOf(list.Ids.ToArray(),19)));
        Console.WriteLine($"SEQUENTIAL19 exact public confirmation t{w.WorldTick}, {s.Pending.MsgId} {s.Pending.Text}");
        if(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.Text?.Contains("埃斯康特")==true);
      }
    }
    if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
    if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    var due=w.SchemeSlots.Where(x=>x.Kind==4&&x.ForceA==w.PlayerForceId&&x.ForceB==19).Select(x=>x.ExpireTick).DefaultIfEmpty().Min();
    Console.WriteLine($"SEQUENTIAL19 public notice t{t}->{w.WorldTick}, due {due}, relation {gold.DiplomaticStates[19]}, UI {s.Pending.Screen}");
    Sample("notice sent");
    if(args.Contains("--santo-sequential19-declare-santo")){
      if(w.WorldTick!=132488||due==0||s.Pending.Screen!=ScreenId.TownSceneView||!Gone18()||EnemyShare(62,w.PlayerForceId)!=100)return;
      var ally=w.Fleets[63];
      santoDeclareEast62=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
      try{
        Hop(62,"聖多明尼加",new[]{(10872,7400),(11016,7384),(11112,7400),(11912,7576),(12464,7608),(12464,7864),(12464,8032),(12336,8056),(12296,8016),(12296,7976)},maneuver:true,maxTicks:1260);
      }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
      finally{santoDeclareEast62=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
      Sample("declared direct Santo stop");
      Console.WriteLine($"DECLARED DIRECT SANTO #63 ally live commander{ally.CommanderPersonId} port{ally.CurrentTownId}/nav{ally.NavigationFlags} mode{ally.ActionOrderMode}->{ally.ActionTargetTownId} x/y{ally.PosX}/{ally.PosY}; hull17 {w.Ships[17].Durability}/{w.Ships[17].SailorCount}(req{shiprules.RequiredCrew(w.Ships[17])}); #62 named berth {fleet.CurrentTownId==62&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView}; current shares {EnemyShare(62,w.PlayerForceId)}/{EnemyShare(62,19)}, war19={gold.DiplomaticStates[19]}, due={due}");

      if(args.Contains("--santo-sequential19-observe-santo")&&w.WorldTick==133745&&fleet.CurrentTownId==62&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[19]==2&&Gone18()){
        int D(int x,int y,int ax,int ay)=>Math.Max(Math.Abs(x-ax),Math.Abs(y-ay));
        bool Active(int i)=>(w.Fleets[i].NavigationFlags&1)==0&&F(w.Fleets[i])==19;
        string FT(int i){var z=w.Fleets[i];var e=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,shiprules,i);return $"#{i}({z.PosX},{z.PosY}) p{z.CurrentTownId}/nav{z.NavigationFlags}/mode{z.ActionOrderMode}->{z.ActionTargetTownId}/{e?.IsLive}:{e?.Count}:{e?.Hull}:{e?.Crew}"; }
        void Observe(string m){
          Console.WriteLine($"SANTO-OBS {m} t{w.WorldTick} main {s.Pending.Screen}/{fleet.CurrentTownId}/nav{fleet.NavigationFlags} {Ships()} fatigue{fleet.Fatigue}, ally {ally.PosX}/{ally.PosY} p{ally.CurrentTownId}/nav{ally.NavigationFlags}/mode{ally.ActionOrderMode}->{ally.ActionTargetTownId} ship17 {w.Ships[17].Durability}/{w.Ships[17].SailorCount}; {FT(23)} {FT(38)} {FT(40)}");
          foreach(int id in new[]{67,68,70}){
            var z=w.Towns[id];var p=w.TownStatics[id];
            int T=z.ForceShares.Where(x=>x.ForceId!=26).Sum(x=>(int)x.SharePercent);
            Console.WriteLine($"SANTO-OBS market{id} known{(z.TownFlags&2)!=0} total{T}, own {EnemyShare(id,w.PlayerForceId)} hostile {EnemyShare(id,19)} facility{z.FacilityBitmask} arm{z.MilitaryDev} sea{p.SeaEntryX}/{p.SeaEntryY}; #19 d "+string.Join("|",new[]{23,38,40}.Where(Active).Select(i=>$"{i}={D(p.SeaEntryX,p.SeaEntryY,w.Fleets[i].PosX,w.Fleets[i].PosY)}")));
          }
        }
        bool Possible(){
          var q=w.Fleets[23];
          return Active(23)&&(ally.NavigationFlags&9)==0&&ally.CurrentTownId==62&&ally.ActionOrderMode!=6&&w.Ships[17].SailorCount>=109
             &&D(q.PosX,q.PosY,ally.PosX,ally.PosY) is >=100 and <275&&new[]{38,40}.Where(Active).All(i=>D(q.PosX,q.PosY,w.Fleets[i].PosX,w.Fleets[i].PosY)>=330);
        }
        bool Stationary()=>fleet.CurrentTownId==62&&(fleet.NavigationFlags&8)==0&&gold.DiplomaticStates[19]==2&&Gone18()&&EnemyShare(62,w.PlayerForceId)>0;
        Observe("arrival");
        Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
        if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
        Observe("repair");
        if(s.Pending.Screen!=ScreenId.TownSceneView||!Stationary())return;
        Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
        if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
        Observe("filled");
        if(s.Pending.Screen!=ScreenId.TownSceneView||!Stationary())return;
        if(!Possible())Do(new EnterFacility(8));
        for(int n=1;n<=4&&!Possible()&&Stationary()&&s.Pending.Screen==ScreenId.InnMenu;n++){
          uint tick=w.WorldTick;Do(new SelectInnMenu(0));
          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387&&s.Pending.Text?.Contains("１枚金幣")==true)Yes();
          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99&&s.Pending.Text?.Contains("收支報告")==true)Answer(false);
          Observe($"night{n}");
          if(w.WorldTick-tick!=48)break;
        }
        if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
        Console.WriteLine($"SANTO-OBS stop t{w.WorldTick}, possible current geometric overlap {Possible()}, docked {Stationary()}, no contact input");
        if(args.Contains("--santo-sequential19-santo-north70")&&w.WorldTick==133985&&s.Pending.Screen==ScreenId.TownSceneView&&Stationary()){
          int Total70()=>w.Towns[70].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>(int)x.SharePercent);
          bool Vacancy70()=>Total70()<100&&w.Towns[70].ForceShares.Any(x=>x.ForceId==26);
          if(!Vacancy70())return;
          santoNorth70=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
          try{
            Hop(70,"特盧希優",new[]{(12296,8016),(12336,8056),(12464,8032),(12464,7864),(12464,7608),(11912,7576),(11928,7592),(11928,7672),(11880,7720),(11848,7736),(11784,7800),(11768,7816),(11288,7864),(11280,7856),(10984,7904),(10504,8000),(10488,8200),(10472,8216)},maneuver:true,radius:6,maxTicks:2200);
          }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
          finally{santoNorth70=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}

          if(args.Contains("--santo-sequential19-santo-north70-resume")&&w.WorldTick==134870&&s.Pending.Screen==ScreenId.OceanSceneView&&fleet.PosX==11267&&fleet.PosY==7862&&Vacancy70()&&Gone18()){
            santoResume70=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
            try{
              Hop(70,"特盧希優",new[]{(11160,7856),(10984,7904),(10504,8000),(10488,8200),(10472,8216)},maneuver:true,atSea:true,maxTicks:830);
            }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
            finally{santoResume70=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
          }
          Observe("north70 actual stop");
          Console.WriteLine($"SANTO NORTH70 end t{w.WorldTick}, selected #70, real {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, current x/y {fleet.PosX}/{fleet.PosY}, {s.Pending.Screen}, vacancy {Vacancy70()}, whole #18 gone {Gone18()}");
          if(fleet.CurrentTownId!=70||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Vacancy70()||!Gone18()||gold.DiplomaticStates[19]!=2)return;
          int mask=(int)w.Towns[70].FacilityBitmask;
          int access=(mask&128)!=0?7:(mask&64)!=0?6:-1;
          if(access<0)return;
          Do(new EnterFacility(access));
          Console.WriteLine($"SANTO NORTH70 government {s.Pending.Screen}, options "+string.Join("|",s.Pending.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}:{x.Enabled}")??[]));
          if(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)==true){
            Do(new ChooseMenuItem(0));
            Console.WriteLine($"SANTO NORTH70 real quote t{w.WorldTick}, {s.Pending.Kind}/{s.Pending.MsgId} range {s.Pending.MinAmount}/{s.Pending.MaxAmount} {s.Pending.Text}, total{Total70()} before signing");
            if(args.Contains("--santo-sequential19-santo-north70-resume")&&s.Pending.Kind==PendingKind.Amount&&s.Pending.MaxAmount>0&&s.Pending.MaxAmount<=gold.TreasuryGold&&Vacancy70()&&EnemyShare(70,w.PlayerForceId)==0){
              Do(new CommercialInvest(s.Pending.MaxAmount));
              if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
              Console.WriteLine($"SANTO NORTH70 true contract t{w.WorldTick}, own {EnemyShare(70,w.PlayerForceId)}, enemy {EnemyShare(70,19)}, total{Total70()}, current {fleet.CurrentTownId}/nav{fleet.NavigationFlags} {s.Pending.Screen}, #18 gone {Gone18()}, #19 war {gold.DiplomaticStates[19]}, same proof5+#187 {ReadyForE88()}");
              Observe("actual after first contract only");
              if(args.Contains("--santo-sequential19-santo-north70-clear")&&w.WorldTick==135322&&fleet.CurrentTownId==70&&(fleet.NavigationFlags&8)==0&&EnemyShare(70,w.PlayerForceId)==20&&EnemyShare(70,19)==70&&Gone18()&&gold.DiplomaticStates[19]==2&&s.Pending.Screen==ScreenId.PalaceMenu){
                var st=w.TownStatics[70];
                bool SafeMarket()=>fleet.CurrentTownId==70&&(fleet.NavigationFlags&8)==0&&EnemyShare(70,w.PlayerForceId)>0&&Gone18()&&gold.DiplomaticStates[19]==2
                  &&!w.Fleets.Select((z,i)=>(z,i)).Any(x=>Active(x.i)&&D(x.z.PosX,x.z.PosY,st.SeaEntryX,st.SeaEntryY)<290);
                Do(new ChooseMenuItem(7));
                int panels=s.EventScans.Count;
                for(int k70=1;k70<=4&&EnemyShare(70,19)>0&&SafeMarket()&&s.Pending.Screen is ScreenId.TownSceneView or ScreenId.TradeMenu;k70++){
                  int old=EnemyShare(70,19), own=EnemyShare(70,w.PlayerForceId), mil=w.Towns[70].MilitaryDev;uint tick=w.WorldTick, cash=gold.TreasuryGold;
                  var result=SqueezeEnemyAtPort(70,19,1);
                  Console.WriteLine($"SANTO NORTH70 commerce #{k70} t{tick}->{w.WorldTick}, cash {cash}->{gold.TreasuryGold}, #19 {old}->{EnemyShare(70,19)}, own {own}->{EnemyShare(70,w.PlayerForceId)}, military {mil}->{w.Towns[70].MilitaryDev}, stable {SafeMarket()}, result {result}");
                  Observe($"one commercial {k70}");
                  if(result.Investments!=1||EnemyShare(70,19)>=old||EnemyShare(70,w.PlayerForceId)<own||mil!=w.Towns[70].MilitaryDev||s.EventScans.Skip(panels).Any(z=>z.Kind==2))break;
                }
                Console.WriteLine($"SANTO NORTH70 current #18 really gone {Gone18()}, #19 diplomacy {gold.DiplomaticStates[19]} capital {w.Forces[19].CapitalTownId}, treasury {w.Forces[19].TreasuryGold}, whole holdings "+string.Join("|",w.Towns.Select((_,i)=>i).Where(i=>EnemyShare(i,19)>0||i==70).Select(i=>$"{i}:ours{EnemyShare(i,w.PlayerForceId)}/rival{EnemyShare(i,19)}/total{w.Towns[i].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent)}"))+"; whole active "+string.Join("|",w.Fleets.Select((_,i)=>i).Where(Active).Select(FT)));
                foreach(int id in new[]{66,67,68}){
                  var st2=w.TownStatics[id];var c2=w.Towns[id];
                  int tt=c2.ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent);
                  Console.WriteLine($"SANTO NORTH70 next#{id} known{(c2.TownFlags&2)!=0}, own/rival/total {EnemyShare(id,w.PlayerForceId)}/{EnemyShare(id,19)}/{tt}, arm {c2.MilitaryDev}, yard{(c2.FacilityBitmask&4)!=0}, shore {st2.SeaEntryX}/{st2.SeaEntryY}, dPlayer{D(fleet.PosX,fleet.PosY,st2.SeaEntryX,st2.SeaEntryY)}; enemy distances "+string.Join("|",w.Fleets.Select((_,j)=>j).Where(Active).Select(j=>$"{j}:{D(w.Fleets[j].PosX,w.Fleets[j].PosY,st2.SeaEntryX,st2.SeaEntryY)}")));
                }
                if(args.Contains("--santo-sequential19-direct70to66")&&w.WorldTick==135514&&fleet.CurrentTownId==70&&(fleet.NavigationFlags&8)==0&&EnemyShare(70,w.PlayerForceId)==90&&EnemyShare(70,19)==0&&Gone18()&&gold.DiplomaticStates[19]==2&&(w.Towns[66].TownFlags&3)==3&&EnemyShare(66,19)==100){
                  if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                  if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                  Console.WriteLine($"DIRECT70 MERIDA66 start t{w.WorldTick}: #70 real dock 90/0, #66 known sole #19 100, no Porto visit in this continuation");
                  santoProbe66=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                  try {Hop(66,"美利達",new[]{(10488,8200),(10488,8152),(10504,8000),(10520,7640),(10250,7506),(10170,7549),(10072,7608)},maneuver:true,radius:7,maxTicks:1050);}
                  catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                  finally{santoProbe66=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                  var b66=s.Screen.NavalBattle;
                  string loaded66=string.Join("|",b66?.Ships.Select(z=>$"{z.Side}:{z.FleetId}/{z.ShipSlot}/{z.Durability}/{z.SailorCount}")??[]);
                  bool city66=s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==66&&b66!=null&&!b66.Ships.Any(z=>z.Side is 2 or 3);
                  Console.WriteLine($"DIRECT70 MERIDA66 final t{w.WorldTick}, {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}, x/y{fleet.PosX}/{fleet.PosY}, town {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, underfire{w.UnderFireTownId}, target{w.TargetOrRetreatFleetId}, cityOnly {city66}, #70 {EnemyShare(70,w.PlayerForceId)}/{EnemyShare(70,19)}, #66 {EnemyShare(66,w.PlayerForceId)}/{EnemyShare(66,19)}, #18 gone {Gone18()}, #19 war {gold.DiplomaticStates[19]}, arms66 {w.Towns[66].MilitaryDev}; loaded {loaded66}");
                  Observe("direct70 to Merida actual stop");
                  if(args.Contains("--santo-sequential19-direct70to66-win")&&city66&&w.WorldTick==135846&&Gone18()&&EnemyShare(70,w.PlayerForceId)==90&&EnemyShare(70,19)==0){
                    bool Won()=>Gone18()&&gold.DiplomaticStates[19]==2&&ReadyForE88()&&EnemyShare(70,w.PlayerForceId)==90&&EnemyShare(70,19)==0&&EnemyShare(66,w.PlayerForceId)>0;
                    string ReadHoldings()=>string.Join("|",w.Towns.Select((_,i)=>i).Where(i=>EnemyShare(i,19)>0||i is 66 or 70).Select(i=>$"{i}:{EnemyShare(i,w.PlayerForceId)}/{EnemyShare(i,19)}/total{w.Towns[i].ForceShares.Where(k=>k.ForceId!=26).Sum(k=>(int)k.SharePercent)}"));
                    void MeridaStatus(string m)=>Console.WriteLine($"DIRECT TWO-MARKET {m} t{w.WorldTick} {s.Pending.Screen}/{s.Pending.Kind}, current {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, arm66 {w.Towns[66].MilitaryDev}, ships {Ships()}; #18 gone {Gone18()}, #19 war {gold.DiplomaticStates[19]}, capital {w.Forces[19].CapitalTownId}, cap cash {w.Forces[19].TreasuryGold}; holdings {ReadHoldings()}; "+string.Join("|",w.Fleets.Select((_,i)=>i).Where(Active).Select(FT)));
                    bool won=TrySequentialMeridaSiege();
                    MeridaStatus($"siege now public foothold {won}");
                    if(!won||!Won()||s.Pending.Screen!=ScreenId.OceanSceneView)return;
                    santoBerth66After=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                    try {
                      if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
                      Hop(66,"美利達",new[]{(10080,7599),(10072,7608)},maneuver:true,atSea:true,radius:7,maxTicks:230);
                    }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                    finally{santoBerth66After=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                    MeridaStatus("named berth probe");
                    if(!Won()||fleet.CurrentTownId!=66||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
                    int mil0=w.Towns[66].MilitaryDev;
                    int scan0=s.EventScans.Count;
                    for(int k66=1;k66<=5&&EnemyShare(66,19)>0&&Won()&&fleet.CurrentTownId==66&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen is ScreenId.TownSceneView or ScreenId.TradeMenu;k66++){
                      int prev=EnemyShare(66,19), prevOwn=EnemyShare(66,w.PlayerForceId);uint cash0=gold.TreasuryGold;
                      var change=SqueezeEnemyAtPort(66,19,1);
                      MeridaStatus($"commerce {k66} {change} cash {cash0}->{gold.TreasuryGold}");
                      if(change.Investments!=1||EnemyShare(66,19)>=prev||EnemyShare(66,w.PlayerForceId)<=prevOwn||w.Towns[66].MilitaryDev!=mil0||s.EventScans.Skip(scan0).Any(z=>z.Kind==2))break;
                    }
                    MeridaStatus($"final same-world zero66&70 {Won()&&EnemyShare(66,19)==0}");
                    if(args.Contains("--santo-sequential19-direct66to64")&&w.WorldTick==136651&&fleet.CurrentTownId==66&&(fleet.NavigationFlags&8)==0&&Won()&&EnemyShare(66,19)==0&&EnemyShare(66,w.PlayerForceId)==100&&(w.Towns[64].TownFlags&3)==3&&EnemyShare(64,19)==100){
                      if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                      if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                      Console.WriteLine($"TWO-MARKET JAMAICA start t{w.WorldTick} #64 known and #19 sole100, arm {w.Towns[64].MilitaryDev}; #66 and #70 true zero, no fight planned");
                      santoProbe64From66=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                      try{Hop(64,"牙買加",new[]{(10080,7599),(10170,7549),(10250,7506),(10520,7640),(10640,7672),(10824,7672),(10984,7640),(11280,7856),(11648,7856),(11648,8056),(11512,8056),(11480,8024)},maneuver:true,radius:7,maxTicks:1450);}
                      catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                      finally{santoProbe64From66=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                      var jamView=s.Screen.NavalBattle;
                      bool isCity=s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==64&&jamView!=null&&!jamView.Ships.Any(x=>x.Side is 2 or 3);
                      Console.WriteLine($"TWO-MARKET JAMAICA actual stop t{w.WorldTick} {s.Pending.Screen}/{s.Pending.Kind} {s.Pending.MsgId} {s.Pending.Text}, underFire {w.UnderFireTownId}, target {w.TargetOrRetreatFleetId}, pos {fleet.PosX}/{fleet.PosY}, cityOnly {isCity}, #64 known {(w.Towns[64].TownFlags&3)==3} #19 share {EnemyShare(64,19)}, military {w.Towns[64].MilitaryDev}; loaded "+string.Join("|",jamView?.Ships.Select(q=>$"{q.Side}:{q.FleetId}/{q.ShipSlot}/{q.Durability}/{q.SailorCount}")??[]));
                      MeridaStatus("actual Jamaica entry / stop");
                      if(args.Contains("--santo-sequential19-isolated23-preview")&&w.WorldTick==136773&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&fleet.PosX==10319&&fleet.PosY==7536&&Won()&&EnemyShare(66,19)==0){
                        int GD(Uw4.Data.Fleet z)=>D(fleet.PosX,fleet.PosY,z.PosX,z.PosY);
                        var f23=w.Fleets[23];
                        var nearby=w.Fleets.Select((z,j)=>(z,j)).Where(x=>Active(x.j)&&GD(x.z)<192).ToArray();
                        Console.WriteLine($"ISOLATED23 public-position t{w.WorldTick}, axis gap {Math.Abs(f23.PosX-fleet.PosX)}/{Math.Abs(f23.PosY-fleet.PosY)}, current nearby "+string.Join("|",nearby.Select(x=>$"{x.j}:d{GD(x.z)}"))+$"; own live {Ships()} G{cr.FindFlagshipRolePerson(9)} N{cr.FindFlagshipRolePerson(1)}");
                        foreach(int city in new[]{64,65,67,68}){
                          var d=w.TownStatics[city];var z=w.Towns[city];
                          Console.WriteLine($"ISOLATED23 region candidate #{city}: known{(z.TownFlags&2)!=0}, open{(z.TownFlags&1)!=0}, city axes {Math.Abs(d.MapX-fleet.PosX)}/{Math.Abs(d.MapY-fleet.PosY)}, facility {z.FacilityBitmask}, shares "+string.Join("|",z.ForceShares.Select(q=>$"{q.ForceId}:{q.SharePercent}")));
                        }
                        if(nearby.Length!=1||nearby[0].j!=23||GD(f23)<=96||GD(f23)>=192)return;
                        Do(new OpenBattleTargetSelect());
                        var menu23=s.Screen.BattleTargets??[];
                        var e23=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,shiprules,23);
                        Console.WriteLine($"ISOLATED23 actual public menu t{w.WorldTick} {s.Pending.Screen}/{s.Pending.Kind} fleetCounts {e23?.IsLive}/{e23?.Count}/{e23?.Hull}/{e23?.Crew}; options "+string.Join("|",menu23.Select(q=>$"{q.TargetKind}:{q.FleetId}/{q.TargetId}")));
                        if(menu23.Count!=1||menu23[0].TargetKind!="npc_fleet"||menu23[0].FleetId!=23||e23?.IsLive!=true||e23.Count!=4)return;
                        var chosen=menu23[0];
                        Do(new SelectBattleTarget(chosen.TargetKind,chosen.TargetId));
                        var battlefield=s.Screen.NavalBattle;
                        Console.WriteLine($"ISOLATED23 loaded t{w.WorldTick} {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}; underfire {w.UnderFireTownId}, target {w.TargetOrRetreatFleetId}/{w.PlayerFleetId}; shots not sent. "+string.Join("|",battlefield?.Ships.Select(q=>$"{q.Side}:{q.FleetId}/{q.ShipSlot}/{q.Durability}/{q.SailorCount}")??[]));
                        if(battlefield!=null)Console.WriteLine($"ISOLATED23 loaded shells {battlefield.Shells.Count}, only allowed target {(battlefield.Ships.Count(q=>q.Side is 2 or 3)==4&&battlefield.Ships.Where(q=>q.Side is 2 or 3).All(q=>q.FleetId==23))}");
                        if(args.Contains("--santo-sequential19-isolated23-battle")&&w.WorldTick==136773&&battlefield!=null&&s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==98&&w.TargetOrRetreatFleetId==w.PlayerFleetId&&battlefield.Ships.Count(q=>q.Side==2&&q.FleetId==23)==4&&battlefield.Ships.All(q=>q.Side==0||(q.Side==2&&q.FleetId==23))){
                          int strikeScans=s.EventScans.Count, strikeCommander=w.Fleets[23].CommanderPersonId;
                          FightIsolated23();
                          MeridaStatus("after bounded isolated23 attempt");
                          foreach(int city in new[]{64,65,67,68}){
                            var z=w.Towns[city];
                            Console.WriteLine($"ISOLATED23 after #{city}: known{(z.TownFlags&2)!=0}, own/rival/total {EnemyShare(city,w.PlayerForceId)}/{EnemyShare(city,19)}/{z.ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent)}, raw "+string.Join("|",z.ForceShares.Select(q=>$"{q.ForceId}:{q.SharePercent}")));
                          }
                          if(args.Contains("--santo-sequential19-first-vacancy65")&&w.WorldTick==136996&&s.Pending.Screen==ScreenId.OceanSceneView&&Won()&&EnemyShare(66,19)==0&&strikeCommander==54&&s.EventScans.Skip(strikeScans).Any(q=>q.Kind==2&&q.W2==0&&q.W3==strikeCommander)){
                            int Total(int id)=>w.Towns[id].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent);
                            bool Available(int id)=>Total(id)<100&&w.Towns[id].ForceShares.Any(q=>q.ForceId==26)&&(w.Towns[id].FacilityBitmask&192)!=0;
                            var postF23=w.Fleets[23];
                            var liveChart=s.Screen.Ocean?.Chart;
                            bool ClearLink(int x,int y){
                              if(liveChart==null)return false;
                              int n=Math.Max(1,(int)Math.Ceiling(D(fleet.PosX,fleet.PosY,x,y)/4.0));
                              for(int j=0;j<=n;j++)if(liveChart.CellClass((fleet.PosX+(x-fleet.PosX)*j/n)/16,(fleet.PosY+(y-fleet.PosY)*j/n)/16)!=0)return false;
                              return true;
                            }
                            Console.WriteLine($"POST23 market plan t{w.WorldTick}, own {fleet.PosX}/{fleet.PosY}, #23 mode{postF23.ActionOrderMode}, actual commander{strikeCommander}, check market candidate distances: "+string.Join("|",new[]{64,65,67,68}.Select(id=>$"{id}:d{D(fleet.PosX,fleet.PosY,w.TownStatics[id].SeaEntryX,w.TownStatics[id].SeaEntryY)}/vacancy {Available(id)}/known{(w.Towns[id].TownFlags&2)!=0}")));
                            const int pick=65;
                            if(!Available(pick)||w.Towns[pick].TownFlags%4!=3||EnemyShare(pick,w.PlayerForceId)!=0||postF23.ActionOrderMode!=6||!ClearLink(10250,7506))return;
                            santoFirst65=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                            try{
                              if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
                              Hop(pick,"委拉克路斯",new[]{(10250,7506),(10088,7528),(9464,7752),(9320,7816),(9304,7832)},maneuver:true,atSea:true,radius:7,maxTicks:1150);
                            }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                            finally{santoFirst65=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}

                            if(args.Contains("--santo-sequential19-first-vacancy65-north")&&w.WorldTick==137346&&s.Pending.Screen==ScreenId.OceanSceneView&&fleet.PosX==9574&&fleet.PosY==7712&&postF23.PosX==9422&&postF23.PosY==7785&&Available(pick)&&Won()){
                              santoNorth65=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                              try{
                                Hop(pick,"委拉克路斯",new[]{(9592,7616),(9472,7640),(9416,7720),(9320,7816),(9304,7832)},maneuver:true,atSea:true,radius:7,maxTicks:440);
                              }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                              finally{santoNorth65=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                            }

                            if(args.Contains("--santo-sequential19-capital65-second23")&&w.WorldTick==137355&&fleet.PosX==9568&&fleet.PosY==7713&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&Available(pick)&&Won()&&EnemyShare(66,19)==0){
                              int d23=D(fleet.PosX,fleet.PosY,postF23.PosX,postF23.PosY);
                              var nearby65=w.Fleets.Select((z,j)=>(z,j)).Where(x=>Active(x.j)&&D(fleet.PosX,fleet.PosY,x.z.PosX,x.z.PosY)<192).ToArray();
                              var fs=fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>w.Ships[j]).ToArray();
                              bool ready=fs.Length==5&&fs[0].Durability>=80&&fs[0].SailorCount>=104&&fs.All(z=>z.Durability>=60&&z.SailorCount>=60&&z.Water>145&&z.Food>145&&z.CannonId==5);
                              bool northOut=ClearLink(9592,7616);
                              Console.WriteLine($"CAP65 SECOND23 preflight t{w.WorldTick}, d{d23}, range candidates "+string.Join("|",nearby65.Select(z=>z.j))+$", stocked {ready}, clear north escape {northOut}");
                              if(!ready||!northOut||nearby65.Length!=1||nearby65[0].j!=23||d23<=96||d23>=192)return;
                              Do(new OpenBattleTargetSelect());
                              var opt65=s.Screen.BattleTargets??[];
                              var e65=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,shiprules,23);
                              Console.WriteLine($"CAP65 SECOND23 menu "+string.Join("|",opt65.Select(q=>$"{q.TargetKind}:{q.FleetId}"))+$"; exact {e65?.IsLive}/{e65?.Count}/{e65?.Hull}/{e65?.Crew}");
                              if(opt65.Count!=1||opt65[0].TargetKind!="npc_fleet"||opt65[0].FleetId!=23||e65?.IsLive!=true||e65.Count!=3)return;
                              Do(new SelectBattleTarget(opt65[0].TargetKind,opt65[0].TargetId));
                              var scene65=s.Screen.NavalBattle;
                              Console.WriteLine($"CAP65 SECOND23 scene {s.Pending.Screen}, underfire {w.UnderFireTownId}, target {w.TargetOrRetreatFleetId}/{w.PlayerFleetId}; "+string.Join("|",scene65?.Ships.Select(q=>$"{q.Side}:{q.FleetId}/{q.ShipSlot}/{q.Durability}/{q.SailorCount}")??[]));
                              if(scene65==null||w.UnderFireTownId!=98||w.TargetOrRetreatFleetId!=w.PlayerFleetId||scene65.Ships.Count(q=>q.Side==2&&q.FleetId==23)!=3||scene65.Ships.Any(q=>q.Side!=0&&(q.Side!=2||q.FleetId!=23)))return;
                              int atSecond=s.EventScans.Count, opponent=postF23.CommanderPersonId;
                              FightIsolated23();
                              MeridaStatus("CAP65 actual second combat outcome");
                              bool secondWon=s.EventScans.Skip(atSecond).Any(q=>q.Kind==2&&q.W2==0&&q.W3==opponent);
                              if(!secondWon||s.Pending.Screen!=ScreenId.OceanSceneView||!Available(pick)||!Won()||EnemyShare(66,19)!=0)return;
                              var path65=ClearLink(9464,7752)?new[]{(9464,7752),(9320,7816),(9304,7832)}:
                                           ClearLink(9472,7640)?new[]{(9472,7640),(9416,7720),(9320,7816),(9304,7832)}:null;
                              Console.WriteLine($"CAP65 second victory berth choice t{w.WorldTick} {fleet.PosX}/{fleet.PosY}, port total{Total(pick)}, #23 mode{postF23.ActionOrderMode}, dark{path65==null}");
                              if(path65==null)return;
                              santoFirst65=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                              try{
                                if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
                                Hop(pick,"委拉克路斯",path65,maneuver:true,atSea:true,radius:7,maxTicks:430);
                              }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                              finally{santoFirst65=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                            }
                            MeridaStatus("first post23 vacancy approach end");
                            Console.WriteLine($"POST23 first market arrival t{w.WorldTick}, {s.Pending.Screen}/{s.Pending.Kind}, {fleet.PosX}/{fleet.PosY}, port{fleet.CurrentTownId}/nav{fleet.NavigationFlags}, selected65 available {Available(pick)}, #23 {postF23.PosX}/{postF23.PosY} nav{postF23.NavigationFlags} mode{postF23.ActionOrderMode}->{postF23.ActionTargetTownId}");
                            if(!Won()||EnemyShare(66,19)!=0||fleet.CurrentTownId!=pick||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Available(pick))return;
                            int facility=(w.Towns[pick].FacilityBitmask&128)!=0?7:6;
                            Do(new EnterFacility(facility));
                            if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(q=>q.Index==0&&q.Enabled)!=true)return;
                            Do(new ChooseMenuItem(0));
                            Console.WriteLine($"POST23 actual #65 price t{w.WorldTick}, {s.Pending.Kind} {s.Pending.MinAmount}/{s.Pending.MaxAmount} {s.Pending.Text}");
                            if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0||!Available(pick)||!Won()||EnemyShare(66,19)!=0)return;
                            uint before=gold.TreasuryGold;
                            Do(new CommercialInvest(s.Pending.MaxAmount));
                            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                            MeridaStatus($"signed #65 actual cost {before-gold.TreasuryGold}, rival capital after contract {w.Forces[19].CapitalTownId}");
                            if(args.Contains("--cap65-early-proxy")&&w.WorldTick==137788&&s.Pending.Screen==ScreenId.PalaceMenu){
                              Do(new OpenRouteMap());
                              if(s.Pending.Screen==ScreenId.RouteMapView){
                                Do(new OpenRouteMapFleetInfo(63));
                                if(s.Screen.RouteMap?.Frame?.OverlapMenu is {} ol){
                                  int ix=Array.IndexOf(ol.FleetIds?.ToArray()??[],63);
                                  if(ix>=0)Do(new PickRouteMapOverlap(ix+(ol.TownId==98?0:1)));
                                }
                                if(s.Screen.RouteMap?.Frame?.FleetInfo is {FleetId:63,CanChangeOrder:true})Do(new ChangeRouteMapFleetOrder());
                                if(s.Pending.Screen==ScreenId.ProxyOrderMenu&&s.Pending.MenuOptions?.Any(q=>q.Index==2&&q.Enabled&&q.Text.Contains("進港"))==true)Do(new ChooseMenuItem(2));
                                if(s.Pending.Screen==ScreenId.ProxyTownSelect&&s.Pending.PortChoices?.Contains(65)==true)Do(new SelectProxyTown(65));
                                if(s.Screen.RouteMap?.Frame?.FleetInfo is {FleetId:63})Do(new CloseRouteMapFleetInfo());
                                if(s.Pending.Screen==ScreenId.RouteMapView)Do(new CloseRouteMap());
                              }
                              Console.WriteLine($"CAP65 early order t{w.WorldTick} screen{s.Pending.Screen} #63 {w.Fleets[63].PosX}/{w.Fleets[63].PosY} {w.Fleets[63].ActionOrderMode}->{w.Fleets[63].ActionTargetTownId}");
                              if(s.Pending.Screen!=ScreenId.PalaceMenu||w.Fleets[63].ActionTargetTownId!=65)return;
                            }
                            Console.WriteLine($"POST23 first contract real {EnemyShare(pick,w.PlayerForceId)>0}; other real current windows "+string.Join("|",new[]{64,67,68}.Select(id=>$"{id}:total{Total(id)}/vacancy{Available(id)}")));
                            if(args.Contains("--santo-sequential19-capital65-service")&&w.WorldTick==137788&&w.Forces[19].CapitalTownId==65&&EnemyShare(65,w.PlayerForceId)==20&&EnemyShare(65,19)==80&&s.Pending.Screen==ScreenId.PalaceMenu&&Won()&&EnemyShare(66,19)==0){
                              var ids65=fleet.ShipInstanceIds.Where(k=>k<100).ToArray();
                              var rooms65=ids65.Select(k=>string.Join(",",w.Ships[k].RoomTypes)).ToArray();
                              bool CapitalSafe()=>fleet.CurrentTownId==65&&(fleet.NavigationFlags&8)==0&&w.Forces[19].CapitalTownId==65
                                &&EnemyShare(65,w.PlayerForceId)>0&&EnemyShare(65,19)>0&&Won()&&EnemyShare(66,19)==0
                                &&cr.FindFlagshipRolePerson(9)==21&&cr.FindFlagshipRolePerson(1)==32
                                &&ids65.SequenceEqual(fleet.ShipInstanceIds.Where(k=>k<100))
                                &&rooms65.SequenceEqual(ids65.Select(k=>string.Join(",",w.Ships[k].RoomTypes)));
                              void CapSample(string m){
                                MeridaStatus($"CAP65 SERVICE {m}, stores/crew/HP shown; G{cr.FindFlagshipRolePerson(9)}/N{cr.FindFlagshipRolePerson(1)}, yard{(w.Towns[65].FacilityBitmask&4)!=0}, fatigue{fleet.Fatigue}, current #23 hulls "+string.Join(",",w.Fleets[23].ShipInstanceIds.Where(j=>j!=208)));
                                foreach(int port in new[]{64,67,68}){
                                  var stat=w.TownStatics[port];var town=w.Towns[port];
                                  Console.WriteLine($"CAP65 SERVICE next{port} total{Total(port)} vacancy{Available(port)} known{(town.TownFlags&2)!=0}, shares "+string.Join("|",town.ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))+"; current enemy distances "+string.Join("|",w.Fleets.Select((_,j)=>j).Where(Active).Select(j=>$"{j}:{D(w.Fleets[j].PosX,w.Fleets[j].PosY,stat.SeaEntryX,stat.SeaEntryY)}")));
                                }
                              }
                              CapSample("start");
                              if(!CapitalSafe()||(w.Towns[65].FacilityBitmask&4)==0)return;
                              Do(new ChooseMenuItem(7));
                              if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                              Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                              if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                              CapSample("repair");
                              if(!CapitalSafe()||s.Pending.Screen!=ScreenId.TownSceneView)return;
                              if(ids65.Skip(1).Any(j=>w.Ships[j].SailorCount<70)&&(w.Towns[65].FacilityBitmask&16)!=0){
                                int[] previous=ids65.Select(i=>(int)w.Ships[i].SailorCount).ToArray();
                                Do(new EnterFacility(4));
                                if(s.Pending.Screen!=ScreenId.TavernMenu)return;
                                Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                Do(new SelectTavernMenu(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                                for(int kk=0;kk<8&&s.Pending.Kind==PendingKind.YesNo;kk++)Answer(false);
                                if(s.Pending.Kind==PendingKind.CrewAlloc&&s.Screen.CrewAlloc is {} alloc){
                                  var plan=Enumerable.Range(0,5).Select(k=>Math.Max(k==0?109:70,previous[k])).ToArray();
                                  if(alloc.Rows.Count!=5||alloc.Rows.Select((r,k)=>r.Capacity<plan[k]).Any(z=>z)||alloc.Target<plan.Sum()){CapSample($"crew allocation unable, reserve target {alloc.Target} vs {plan.Sum()}");return;}
                                  int left=alloc.Target-plan.Sum();
                                  for(int zr=0;left>0&&zr<400;zr++)for(int q=0;q<5&&left>0;q++)if(plan[q]<alloc.Rows[q].Capacity){plan[q]++;left--;}
                                  if(left!=0)return;
                                  foreach(var step in alloc.StepsTo(plan))Do(step);
                                  Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                                }
                                if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                                CapSample("single public recruitment");
                              }
                              if(!CapitalSafe()||s.Pending.Screen!=ScreenId.TownSceneView)return;
                              Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                              if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                              CapSample("restocked");
                              if(!CapitalSafe()||s.Pending.Screen!=ScreenId.TownSceneView||EnemyShare(65,19)!=80||EnemyShare(65,w.PlayerForceId)!=20)return;
                              int scans65=s.EventScans.Count, military65=w.Towns[65].MilitaryDev;
                              for(int n65=1;n65<=3&&CapitalSafe()&&EnemyShare(65,19)==100-20*n65&&s.Pending.Screen is ScreenId.TownSceneView or ScreenId.TradeMenu;n65++){
                                int old=EnemyShare(65,19);uint ts=w.WorldTick,cash=gold.TreasuryGold;
                                var changes=SqueezeEnemyAtPort(65,19,1);
                                CapSample($"commerce{n65} {changes} t{ts}->{w.WorldTick} cash {cash}->{gold.TreasuryGold}");
                                if(changes.Investments!=1||EnemyShare(65,19)!=old-20||w.Towns[65].MilitaryDev!=military65||s.EventScans.Skip(scans65).Any(z=>z.Kind==2))break;
                              }
                              CapSample("bounded final, no capital move");
                              if(args.Contains("--cap65-docked23-window"))Docked23Window();
                            }

                          }

                        }

                      }

                    }

                  }

                  return;
                }
                if(args.Contains("--santo-sequential19-probe-porto67")&&w.WorldTick==135514&&fleet.CurrentTownId==70&&(fleet.NavigationFlags&8)==0&&EnemyShare(70,w.PlayerForceId)==90&&EnemyShare(70,19)==0&&Gone18()&&gold.DiplomaticStates[19]==2){
                  var p67=w.TownStatics[67];
                  int[] threats=w.Fleets.Select((_,j)=>j).Where(Active).ToArray();
                  bool OpenToProbe()=>threats.All(j=>D(w.Fleets[j].PosX,w.Fleets[j].PosY,p67.SeaEntryX,p67.SeaEntryY)>=365&&!(w.Fleets[j].CurrentTownId==67&&(w.Fleets[j].NavigationFlags&8)==0))
                    &&threats.All(j=>w.Fleets[j].ActionTargetTownId!=67||D(w.Fleets[j].PosX,w.Fleets[j].PosY,p67.SeaEntryX,p67.SeaEntryY)>=540);
                  if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                  if(s.Pending.Screen!=ScreenId.TownSceneView||!OpenToProbe())return;
                  santoProbe67=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                  try{
                    Hop(67,"波多韋羅",new[]{(10488,8200),(10488,8152),(10808,8240),(11096,8496),(11120,8896),(11096,8936),(11112,8952)},maneuver:true,radius:7,maxTicks:950);
                  }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                  finally{santoProbe67=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}

                  if(args.Contains("--santo-sequential19-actual-porto67-berth")&&w.WorldTick==135926&&s.Pending.Screen==ScreenId.OceanSceneView&&fleet.PosX==11100&&fleet.PosY==8931&&Gone18()&&gold.DiplomaticStates[19]==2&&EnemyShare(67,19) is >0 and <100){
                    santoFinal67=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                    try {Hop(67,"波多韋羅",new[]{(11096,8936),(11112,8952)},maneuver:true,atSea:true,radius:7,maxTicks:60);}
                    catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                    finally{santoFinal67=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                  }
                  Observe("PORTO #67 actual stop");
                  Console.WriteLine($"SANTO PORTO67 final t{w.WorldTick} {s.Pending.Screen}/{s.Pending.Kind} {s.Pending.MsgId} {s.Pending.Text}, current {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, pos {fleet.PosX}/{fleet.PosY}, underfire {w.UnderFireTownId}, target {w.TargetOrRetreatFleetId}, E88 {s.PlayedEvents.Contains(88)}, #18 gone {Gone18()}, #19 war {gold.DiplomaticStates[19]}, loaded "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(x=>$"{x.Side}:{x.FleetId}/{x.ShipSlot}/{x.Durability}/{x.SailorCount}")??[]));

                  if(args.Contains("--santo-sequential19-porto-to-merida66")&&w.WorldTick==135960&&fleet.CurrentTownId==67&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&Gone18()&&gold.DiplomaticStates[19]==2&&EnemyShare(70,w.PlayerForceId)==90&&EnemyShare(70,19)==0&&(w.Towns[66].TownFlags&3)==3&&EnemyShare(66,19)==100){
                    Console.WriteLine($"PORTO TO MERIDA66 start t{w.WorldTick}, #67 true named berth, #66 known and #19 sole100, weapons {w.Towns[66].MilitaryDev}, #70 held at 90/0; no battle action planned");
                    santoProbe66=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                    try {Hop(66,"美利達",new[]{(11096,8936),(11120,8896),(11096,8496),(10808,8240),(10488,8152),(10504,8000),(10520,7640),(10250,7506),(10170,7549),(10072,7608)},maneuver:true,radius:7,maxTicks:1350);}
                    catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                    finally{santoProbe66=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                    var bs=s.Screen.NavalBattle;
                    var line=bs?.Ships.Select(z=>$"{z.Side}:{z.FleetId}/{z.ShipSlot}/{z.Durability}/{z.SailorCount}").ToArray()??[];
                    bool cityOnly=s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==66&&bs!=null&&!bs.Ships.Any(z=>z.Side is 2 or 3);
                    Console.WriteLine($"PORTO TO MERIDA66 final t{w.WorldTick}, {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}, x/y{fleet.PosX}/{fleet.PosY}, town {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, underfire{w.UnderFireTownId}, target{w.TargetOrRetreatFleetId}, cityOnly {cityOnly}, #67 berth prior, #70 {EnemyShare(70,w.PlayerForceId)}/{EnemyShare(70,19)}, #66 {EnemyShare(66,w.PlayerForceId)}/{EnemyShare(66,19)}, #18 gone {Gone18()}, #19 war {gold.DiplomaticStates[19]}; loaded "+string.Join("|",line));
                    Observe("actual Merida entry / stop");
                  }
                }
              }

            }

          }
        }

      }
      return;
    }

    if(due==0||s.Pending.Screen!=ScreenId.TownSceneView||!Gone18()||EnemyShare(64,w.PlayerForceId)!=20)return;
    santoSequential19=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try{
      Hop(64,"牙買加",new[]{(10840,7400),(10792,7384),(10536,7544),(10776,7768),(11336,8072),(11464,8040),(11480,8024)},maneuver:true,maxTicks:1380);
    }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally{santoSequential19=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Sample("strict guarded Jamaica stop");
    if(args.Contains("--santo-sequential19-market")&&w.WorldTick==133128&&fleet.CurrentTownId==64&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[19]==2&&EnemyShare(64,w.PlayerForceId)==20&&EnemyShare(64,19)==80&&Gone18())SantoSequential19Market();

}
void Docked23AfterWinMarket()
{
    int D(int x,int y,int a,int b)=>Math.Max(Math.Abs(x-a),Math.Abs(y-b));
    bool Active(int j){var z=w.Fleets[j];return (z.NavigationFlags&1)==0&&z.CommanderPersonId<w.Persons.Length&&w.Persons[z.CommanderPersonId].ForceId==19;}
    int Total(int id)=>w.Towns[id].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent);
    bool Vacancy(int id)=>Total(id)<100&&w.Towns[id].ForceShares.Any(q=>q.ForceId==26)&&(w.Towns[id].FacilityBitmask&192)!=0;
    bool resumed64=false,resumed64Final43=false;
    bool CoreStable()=>gold.DiplomaticStates[19]==2&&w.Forces[18].CapitalTownId==98&&ReadyForE88()&&fleet.ShipInstanceIds.Count(j=>j<100&&w.Ships[j].Durability>0)==5;
    bool Good()=>CoreStable()&&(resumed64||(w.Forces[19].CapitalTownId==65&&EnemyShare(65,19)>0&&EnemyShare(66,19)==0&&EnemyShare(70,19)==0));
    bool DockClear(int id,int min){
      var t=w.TownStatics[id];
      return w.Fleets.Select((_,j)=>j).Where(Active).All(j=>{
        var a=w.Fleets[j];
        return a.ActionOrderMode==6||D(a.PosX,a.PosY,t.SeaEntryX,t.SeaEntryY)>=min&&!(a.CurrentTownId==id&&(a.NavigationFlags&8)==0);
      });
    }
    void Snapshot(string label){
      Console.WriteLine($"DOCKED23 MARKET {label} t{w.WorldTick}, {s.Pending.Screen}/{s.Pending.Kind} pos {fleet.PosX}/{fleet.PosY}, actual {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, cap {w.Forces[19].CapitalTownId}, dual zero {EnemyShare(66,19)}/{EnemyShare(70,19)}, five {ReadyForE88()}, flags67/68 {w.Towns[67].TownFlags}/{w.Towns[68].TownFlags}; "+string.Join("|",new[]{64,65,67,68}.Select(id=>$"{id}:total{Total(id)}/ours{EnemyShare(id,w.PlayerForceId)}/foe{EnemyShare(id,19)}"))+"; "+string.Join("|",w.Fleets.Select((u,j)=>(u,j)).Where(z=>Active(z.j)).Select(z=>$"{z.j}@{z.u.PosX}/{z.u.PosY} nav{z.u.NavigationFlags} m{z.u.ActionOrderMode}->{z.u.ActionTargetTownId}")));
    }
    Snapshot("start");
    if(!Good()||!Vacancy(67)||!DockClear(67,420)||(w.Towns[67].TownFlags&3)!=3)return;
    int target=67;
    void Follow(int id,string name,(int X,int Y)[] path,int budget){
      truePortAfter23=id;truePortPX=truePortPY=-1;truePortStall=0;postThirdKnownBefore=(w.Towns[id].TownFlags&2)!=0;postThirdDiscoverLogged=false;
      earlyE88SafeSail=true;earlyHavanaVacancy=true;
      try{
        if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
        Hop(id,name,path,maneuver:true,atSea:true,radius:7,maxTicks:budget);
      }catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
      finally{truePortAfter23=-1;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    }
    Follow(67,"波多韋羅",new[]{(10200,7512),(10488,7560),(10808,8240),(11096,8496),(11120,8896),(11096,8936),(11112,8952)},2000);
    Snapshot("at #67 result");
    if(args.Contains("--cap65-third-win-post67-jamaica64")&&w.WorldTick==138576&&fleet.PosX==10544&&fleet.PosY==7671&&s.Pending.Screen==ScreenId.OceanSceneView&&Good()&&Total(64)==98&&Vacancy(64)&&!Vacancy(67)){
      bool ElevenAway(int j){var r=w.Fleets[j];return !Active(j)||r.ActionTargetTownId!=64&&!(r.CurrentTownId==64&&(r.NavigationFlags&8)==0);}
      Console.WriteLine($"DOCKED23 MARKET #64 split preflight t{w.WorldTick}, 38={ElevenAway(38)}, 40={ElevenAway(40)}, exact vacancy 98, current {fleet.PosX}/{fleet.PosY}");
      if(!ElevenAway(38)||!ElevenAway(40))return;
      target=64;
      var jamChart=s.Screen.Ocean?.Chart;
      bool Ring(int ax,int ay,int bx,int by){
        if(jamChart==null)return false;
        int m=Math.Max(1,(int)Math.Ceiling(D(ax,ay,bx,by)/4.0));
        for(int j=0;j<=m;j++){
          int x=(ax+(bx-ax)*j/m)/16,y=(ay+(by-ay)*j/m)/16;
          for(int dx=-1;dx<=1;dx++)for(int dy=-1;dy<=1;dy++)if(jamChart.CellClass(x+dx,y+dy)!=0)return false;
        }
        return true;
      }
      var tail64=new[]{(10640,7672),(10824,7672),(10984,7640),(11280,7856),(11648,7856),(11648,8056),(11512,8056),(11480,8024)};
      bool direct=Ring(fleet.PosX,fleet.PosY,10640,7672), connector=Ring(fleet.PosX,fleet.PosY,10520,7640)&&Ring(10520,7640,10640,7672);
      Console.WriteLine($"DOCKED23 MARKET #64 chart entry at t{w.WorldTick} direct ring {direct}, via10520 ring {connector}");
      if(!direct&&!connector)return;
      Follow(64,"牙買加",direct?tail64:new[]{(10520,7640)}.Concat(tail64).ToArray(),850);
      Snapshot("at #64 alternate short route");
      if(args.Contains("--cap65-third-win-jamaica64-accept-regain")&&w.WorldTick==138978&&fleet.PosX==11656&&fleet.PosY==7860&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&CoreStable()&&Total(64)==98&&Vacancy(64)&&ElevenAway(38)&&ElevenAway(40)){
        var c64=s.Screen.Ocean?.Chart;
        if(c64==null)return;
        int qx=11648,qy=8056;
        int seg=Math.Max(1,(int)Math.Ceiling(D(fleet.PosX,fleet.PosY,qx,qy)/4.0));
        var safeRing=Enumerable.Range(0,seg+1).All(m=>{
          int xx=(fleet.PosX+(qx-fleet.PosX)*m/seg)/16, yy=(fleet.PosY+(qy-fleet.PosY)*m/seg)/16;
          return Enumerable.Range(-1,3).All(dx=>Enumerable.Range(-1,3).All(dy=>c64.CellClass(xx+dx,yy+dy)==0));
        });
        Console.WriteLine($"POST67 ACCEPT #64 preflight t{w.WorldTick}, class0 ring to current east-turn waypoint {safeRing}, #66 true returned share {EnemyShare(66,19)}, #65 current hostile {EnemyShare(65,19)}, #70 hostile {EnemyShare(70,19)}");
        if(!safeRing)return;
        resumed64=true;post64AcceptRegain=true;
        try {Follow(64,"牙買加",new[]{(11648,8056),(11512,8056),(11480,8024)},440);}
        finally{post64AcceptRegain=false;}
        Snapshot("at #64 after accepted real #66 regain");
        if(args.Contains("--cap65-third-win-jamaica64-observe-crossing")&&w.WorldTick==139078&&fleet.PosX==11650&&fleet.PosY==8014&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&CoreStable()&&Total(64)==98&&Vacancy(64)&&ElevenAway(38)&&ElevenAway(40)){
          var seen38=w.Fleets[38];var view64=s.Screen.Ocean;
          Console.WriteLine($"JAMAICA CROSS preflight t{w.WorldTick} live own heading{view64?.Heading} wind{view64?.WindAngle}/{view64?.WindSpeed}, #38 actual {seen38.PosX}/{seen38.PosY} mode{seen38.ActionOrderMode}->#{seen38.ActionTargetTownId}, known total{Total(64)}");
          if(view64?.Chart==null)return;
          resumed64=true;post64AcceptRegain=true;post64CrossGuard=true;
          bool westRing=Ring(fleet.PosX,fleet.PosY,11512,8056);
          bool westCut=Ring(fleet.PosX,fleet.PosY,11576,8024)&&Ring(11576,8024,11512,8056);
          Console.WriteLine($"JAMAICA CROSS chart direct western ring {westRing}, west cut {westCut}");
          try{Follow(64,"牙買加",westRing?new[]{(11512,8056),(11480,8024)}:westCut?new[]{(11576,8024),(11512,8056),(11480,8024)}:new[]{(11648,8056),(11512,8056),(11480,8024)},240);}
          finally{post64CrossGuard=false;post64AcceptRegain=false;}
          Snapshot("at #64 crossing-specific actual result");
          if(args.Contains("--cap65-jamaica-isolated38-single-fight")&&w.WorldTick==139123&&fleet.PosX==11627&&fleet.PosY==8064&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&CoreStable()&&Total(64)==98&&Vacancy(64)){
            var e38=w.Fleets[38];var deck38=fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>w.Ships[j]).ToArray();var ch=s.Screen.Ocean?.Chart;
            var candidates=w.Fleets.Select((u,j)=>(u,j)).Where(y=>Active(y.j)&&D(fleet.PosX,fleet.PosY,y.u.PosX,y.u.PosY)<192).ToArray();
            bool stores=deck38.Length==5&&deck38[0].Durability>=80&&deck38[0].SailorCount>=105&&deck38.All(k=>k.Durability>=55&&k.SailorCount>=71&&k.Food>=145&&k.Water>=145&&k.CannonId==5);
            int dx=Math.Abs(fleet.PosX-e38.PosX),dy=Math.Abs(fleet.PosY-e38.PosY);
            bool Clear(double x,double y,int heading,int length){
              if(ch==null)return false;
              double aa=heading*Math.PI/128;
              for(int j=6;j<=length;j+=6){
                int xx=(int)Math.Floor((x+j*Math.Sin(aa))/16),yy=(int)Math.Floor((y-j*Math.Cos(aa))/16);
                if(ch.CellClass(xx,yy)!=0)return false;
              }
              return true;
            }
            int heading0=s.Screen.Ocean?.Heading??0;
            var ray0=Enumerable.Range(0,32).Select(j=>8*j).Where(j=>Clear(fleet.PosX,fleet.PosY,j,72)
                &&Math.Abs(Signed(j-heading0))<=96&&Math.Sqrt(Math.Pow(fleet.PosX+72*Math.Sin(j*Math.PI/128)-e38.PosX,2)+Math.Pow(fleet.PosY-72*Math.Cos(j*Math.PI/128)-e38.PosY,2))>=Math.Sqrt(dx*dx+dy*dy)+25).ToArray();
            bool finalKnown=Ring(fleet.PosX,fleet.PosY,11512,8056);
            Console.WriteLine($"JAMAICA38 preflight t{w.WorldTick}, stocks {stores}, roster "+string.Join("|",deck38.Select(k=>$"{k.Durability}/{k.SailorCount}/{k.Water}/{k.Food}"))+$"; nearby "+string.Join("|",candidates.Select(y=>y.j))+$"; axes{dx}/{dy}; current west ring {finalKnown}, outward rays {string.Join(",",ray0)}");
            if(!stores||candidates.Length!=1||candidates[0].j!=38||Math.Max(dx,dy)<=96||ray0.Length==0||!finalKnown)return;
            Do(new OpenBattleTargetSelect());
            var pick38=s.Screen.BattleTargets??[];
            var c38=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
            var est38=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,new Uw4.Core.Rules.ShipRules(c38),38);
            Console.WriteLine($"JAMAICA38 public choices "+string.Join("|",pick38.Select(y=>$"{y.TargetKind}:{y.FleetId}"))+$"; exact {est38?.IsLive}/{est38?.Count}/{est38?.Hull}/{est38?.Crew}");
            if(pick38.Count!=1||pick38[0].TargetKind!="npc_fleet"||pick38[0].FleetId!=38||est38?.IsLive!=true||est38.Count!=5)return;
            Do(new SelectBattleTarget(pick38[0].TargetKind,pick38[0].TargetId));
            var v38=s.Screen.NavalBattle;
            Console.WriteLine($"JAMAICA38 loaded t{w.WorldTick}, underfire {w.UnderFireTownId}, target {w.TargetOrRetreatFleetId}/{w.PlayerFleetId} "+string.Join("|",v38?.Ships.Select(y=>$"{y.Side}:{y.FleetId}/{y.ShipSlot}/{y.Durability}/{y.SailorCount}")??[]));
            if(v38==null||w.UnderFireTownId!=98||w.TargetOrRetreatFleetId!=w.PlayerFleetId||v38.Ships.Count(y=>y.Side==2&&y.FleetId==38)!=5||v38.Ships.Any(y=>y.Side!=0&&(y.Side!=2||y.FleetId!=38)))return;
            var main38=v38.Ships.FirstOrDefault(z=>z.Side==0&&z.MobileSlot==0);
            var group38=v38.Ships.Where(y=>y.Side==2).ToArray();
            double min38=main38==null?0:group38.Min(y=>Math.Sqrt(Math.Pow(y.FineX-main38.FineX,2)+Math.Pow(y.FineY-main38.FineY,2)));
            var retreat38=main38==null?[]:Enumerable.Range(0,32).Select(j=>8*j).Where(j=>Clear(main38.FineX,main38.FineY,j,72)&&Math.Abs(Signed(j-main38.Heading))<=100
                  &&group38.Min(y=>Math.Sqrt(Math.Pow(main38.FineX+72*Math.Sin(j*Math.PI/128)-y.FineX,2)+Math.Pow(main38.FineY-72*Math.Cos(j*Math.PI/128)-y.FineY,2)))>=min38+24).ToArray();
            Console.WriteLine($"JAMAICA38 actual combat exit rays {string.Join(",",retreat38)}, nearest {min38:F1}");
            if(retreat38.Length==0||min38<60)return;
            int begin38=s.EventScans.Count, cmd38=e38.CommanderPersonId;
            FightIsolated23(foeId:38);
            var outcome38=s.EventScans.Skip(begin38).Where(z=>z.Kind==2).ToArray();
            string scans38=string.Join("|",outcome38.Select(z=>$"{z.W2}/{z.W3}"));
            Snapshot($"#38 ordinary battle result {scans38}, commander {cmd38}, no victory assumed");
            bool trueWon38=outcome38.Any(z=>z.W2==0&&z.W3==cmd38);
            if(!trueWon38&&args.Contains("--cap65-jamaica-after38-result3")&&w.WorldTick==139559&&fleet.PosX==11721&&fleet.PosY==7940
               &&outcome38.Any(z=>z.W2==3&&z.W3==cmd38)&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&CoreStable()&&Total(64)==98&&Vacancy(64)&&ElevenAway(38)&&ElevenAway(40)){
              var supply64=fleet.ShipInstanceIds.Where(i=>i<100).Select(i=>w.Ships[i]).ToArray();
              bool enough=supply64.Length==5&&supply64.All(z=>z.Durability>0&&z.SailorCount>=50&&z.Water>=100&&z.Food>=100);
              bool connected=Ring(fleet.PosX,fleet.PosY,11648,8056);
              int d38=D(fleet.PosX,fleet.PosY,w.Fleets[38].PosX,w.Fleets[38].PosY);
              int d40=D(fleet.PosX,fleet.PosY,w.Fleets[40].PosX,w.Fleets[40].PosY);
              int d23=D(fleet.PosX,fleet.PosY,w.Fleets[23].PosX,w.Fleets[23].PosY);
              Console.WriteLine($"JAMAICA result3-only entry t{w.WorldTick} real axisD {d38}/{d40}/{d23}, ring {connected}, supplies {enough}, wind {s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}, heading{s.Screen.Ocean?.Heading}; actual stock "+string.Join("|",supply64.Select(x=>$"{x.Durability}/{x.SailorCount}/{x.Water}/{x.Food}")));
              bool useWet=args.Contains("--cap65-jamaica-result3-wet-egress");
              var wet=s.Screen.Ocean?.Chart;
              bool WetLine(int x,int y,int aa,int bb,bool ring){
                if(wet==null)return false;
                int nn=Math.Max(1,(int)Math.Ceiling(D(x,y,aa,bb)/4.0));
                for(int jj=0;jj<=nn;jj++){
                  int xx=(x+(aa-x)*jj/nn)/16,yy=(y+(bb-y)*jj/nn)/16;
                  if(!ring){if(wet.CellClass(xx,yy)==2)return false;continue;}
                  for(int ii=-1;ii<=1;ii++)for(int kk=-1;kk<=1;kk++)if(wet.CellClass(xx+ii,yy+kk)!=0)return false;
                }
                return true;
              }
              bool shortWet=WetLine(fleet.PosX,fleet.PosY,11688,7960,false)&&WetLine(11688,7960,11556,8048,true)
                 &&WetLine(11556,8048,11512,8056,true)&&WetLine(11512,8056,11480,8024,false);
              int fw64=supply64.Sum(z=>z.Water),ff64=supply64.Sum(z=>z.Food);
              bool combined=fw64>=46*8&&ff64>=46*8&&supply64.Length==5&&supply64.All(z=>z.Durability>0&&z.SailorCount>=50&&z.Water>0&&z.Food>0);
              if(useWet)Console.WriteLine($"JAMAICA last wet egress t{w.WorldTick}, actual center+ring {shortWet}, current combined stores {fw64}/{ff64}, combined adequate {combined}; using only 287px checked path");
              if((useWet?(!shortWet||!combined):(!enough||!connected))||d38<155||d40<155||d23<145)return;
              post64AcceptRegain=true;post64CrossGuard=true;post64WetExit=useWet;
              post64X38=post64Y38=post64Dx38=post64Dy38=-1;
              try{Follow(64,"牙買加",useWet?new[]{(11688,7960),(11556,8048),(11512,8056),(11480,8024)}:new[]{(11648,8056),(11512,8056),(11480,8024)},340);}
              finally{post64WetExit=false;post64CrossGuard=false;post64AcceptRegain=false;}
              Snapshot("#64 after result3-only clearance");
              if(args.Contains("--cap65-jamaica-final43-contract")&&w.WorldTick==139776&&fleet.PosX==11523&&fleet.PosY==8054&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&CoreStable()&&Total(64)==98&&Vacancy(64)){
                var to64=w.TownStatics[64];
                var activeFinal=w.Fleets.Select((v,i)=>(v,i)).Where(z=>Active(z.i)).ToArray();
                bool clearNear=activeFinal.All(z=>D(z.v.PosX,z.v.PosY,fleet.PosX,fleet.PosY)>192&&D(z.v.PosX,z.v.PosY,to64.SeaEntryX,to64.SeaEntryY)>192);
                Console.WriteLine($"JAMAICA FINAL43 t{w.WorldTick} preflight live separation {clearNear}, target total {Total(64)}, pos {fleet.PosX}/{fleet.PosY}");
                if(!clearNear)return;
                resumed64Final43=true;post64AcceptRegain=true;post64Final43=true;
                try{Follow(64,"牙買加",new[]{(11512,8056),(11480,8024)},140);}
                finally{post64Final43=false;post64AcceptRegain=false;}
                Snapshot("#64 final 43 actual result");
              }

            }else{
            if(!trueWon38||!CoreStable()||s.Pending.Screen!=ScreenId.OceanSceneView||!Vacancy(64)||!ElevenAway(40))return;
            var route38=Ring(fleet.PosX,fleet.PosY,11512,8056)?new[]{(11512,8056),(11480,8024)}:
                        Ring(fleet.PosX,fleet.PosY,11648,8056)?new[]{(11648,8056),(11512,8056),(11480,8024)}:null;
            Console.WriteLine($"JAMAICA38 after real win short-chart connected {route38!=null}, position {fleet.PosX}/{fleet.PosY}, vacancy {Total(64)}");
            if(route38==null)return;
            post64AcceptRegain=true;
            try{Follow(64,"牙買加",route38,340);}
            finally{post64AcceptRegain=false;}
            Snapshot("#64 arrival following lone #38");
            }
          }

        }

      }

    }
    var chart=s.Screen.Ocean?.Chart;
    bool NearShared68(){
      if(chart==null||D(fleet.PosX,fleet.PosY,11096,8496)>42)return false;
      int n=Math.Max(1,(int)Math.Ceiling(D(fleet.PosX,fleet.PosY,11096,8496)/4.0));
      for(int j=0;j<=n;j++)if(chart.CellClass((fleet.PosX+(11096-fleet.PosX)*j/n)/16,(fleet.PosY+(8496-fleet.PosY)*j/n)/16)!=0)return false;
      return true;
    }
    if(s.Pending.Screen==ScreenId.OceanSceneView&&target==67&&Good()&&(!Vacancy(67)||!DockClear(67,350))&&Vacancy(68)&&DockClear(68,460)&&NearShared68()){
      target=68;
      Follow(68,"馬拉開波",new[]{(11096,8496),(12168,8440),(12136,8664),(12104,8728),(12072,8760)},760);
      Snapshot("at #68 conditional branch result");
    }
    if(!Good()||fleet.CurrentTownId!=target||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Vacancy(target)||(w.Towns[target].TownFlags&3)!=3)return;
    int type=(w.Towns[target].FacilityBitmask&128)!=0?7:6;
    Do(new EnterFacility(type));
    if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(z=>z.Index==0&&z.Enabled)!=true)return;
    Do(new ChooseMenuItem(0));
    Console.WriteLine($"DOCKED23 MARKET real contract #{target} t{w.WorldTick} {s.Pending.Kind}, quote{s.Pending.MinAmount}/{s.Pending.MaxAmount}");
    if(!Good()||s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0||!Vacancy(target))return;
    uint money=gold.TreasuryGold;
    Do(new CommercialInvest(s.Pending.MaxAmount));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    Snapshot($"paid actual #{target} price {money-gold.TreasuryGold}, own {EnemyShare(target,w.PlayerForceId)}");
    if(resumed64&&target==64&&(resumed64Final43||!args.Contains("--cap65-jamaica-isolated38-single-fight"))&&EnemyShare(64,w.PlayerForceId)>0&&s.Pending.Screen==ScreenId.PalaceMenu&&Good()){
      if(resumed64Final43&&args.Contains("--cap65-jamaica-pause-at-first-contract")){
        Console.WriteLine("JAMAICA FINAL43 contract recorded, paused for live report before commerce");Console.Out.Flush();
        if(Console.ReadLine()==null)return;
      }
      Do(new ChooseMenuItem(7));
      var city64=w.TownStatics[64];
      bool MarketHealthy()=>Good()&&fleet.CurrentTownId==64&&(fleet.NavigationFlags&8)==0&&EnemyShare(64,w.PlayerForceId)>0
           &&w.Fleets.Select((z,j)=>(z,j)).Where(x=>Active(x.j)).All(x=>x.z.ActionOrderMode==6||D(x.z.PosX,x.z.PosY,city64.SeaEntryX,city64.SeaEntryY)>=152);
      int lastMarket=s.EventScans.Count;
      for(int a64=1;a64<=(resumed64Final43?5:4)&&MarketHealthy()&&EnemyShare(64,19)>0&&s.Pending.Screen is ScreenId.TownSceneView or ScreenId.TradeMenu;a64++){
        int old=EnemyShare(64,19), oldOwn=EnemyShare(64,w.PlayerForceId), arm64=w.Towns[64].MilitaryDev;uint cashBefore=gold.TreasuryGold;
        var m=SqueezeEnemyAtPort(64,19,1);
        Snapshot($"#64 commercial {a64} result {m}, actual cash spent {cashBefore-gold.TreasuryGold}");
        if(m.Investments!=1||EnemyShare(64,19)>=old||EnemyShare(64,w.PlayerForceId)<=oldOwn||w.Towns[64].MilitaryDev!=arm64||s.EventScans.Skip(lastMarket).Any(z=>z.Kind==2))break;
      }
      Snapshot($"#64 bounded market end, zero in Jamaica only asserted if current yes={EnemyShare(64,19)==0}");
      if(args.Contains("--cap65-jamaica-continue-normal-docked-market")&&w.WorldTick==139963&&fleet.CurrentTownId==64&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TradeMenu&&EnemyShare(64,w.PlayerForceId)==60&&EnemyShare(64,19)==40&&Good()){
        int seen64=s.EventScans.Count;
        for(int n=3;n<=5&&Good()&&fleet.CurrentTownId==64&&(fleet.NavigationFlags&8)==0&&EnemyShare(64,w.PlayerForceId)>0&&EnemyShare(64,19)>0&&s.Pending.Screen==ScreenId.TradeMenu;n++){
          int oldEnemy=EnemyShare(64,19),oldOwn=EnemyShare(64,w.PlayerForceId);uint oldCash=gold.TreasuryGold,told=w.WorldTick;int m0=w.Towns[64].MilitaryDev;
          var res=SqueezeEnemyAtPort(64,19,1);
          Snapshot($"ordinary docked commerce {n} t{told}->{w.WorldTick}, quote actually paid {oldCash-gold.TreasuryGold}, {res}, military {m0}->{w.Towns[64].MilitaryDev}");
          if(res.Investments!=1||EnemyShare(64,19)>=oldEnemy||EnemyShare(64,w.PlayerForceId)<=oldOwn||s.EventScans.Skip(seen64).Any(z=>z.Kind==2))break;
        }
        var sh64=new Uw4.Core.Rules.ShipRules(new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original));
        Console.WriteLine($"JAMAICA FINAL normal clearing result t{w.WorldTick}, #64 {EnemyShare(64,w.PlayerForceId)}/{EnemyShare(64,19)}, cap {w.Forces[19].CapitalTownId}, diplomats{gold.DiplomaticStates[19]}, current ship strength/store "+string.Join("|",fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}/{w.Ships[j].Water}/{w.Ships[j].Food}(req{sh64.RequiredCrew(w.Ships[j])})")));
        foreach(int port in new[]{61,62,65,66,67,68,70}){
          var t=w.Towns[port];var g=w.TownStatics[port];
          Console.WriteLine($"JAMAICA FINAL next #{port}: known{(t.TownFlags&3)==3}, shares "+string.Join("|",t.ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))+$", vacant{Vacancy(port)}, E/M{t.EconomyDev}/{t.MilitaryDev}, distance {D(fleet.PosX,fleet.PosY,g.SeaEntryX,g.SeaEntryY)}; alive enemy distance "+string.Join("|",w.Fleets.Select((z,i)=>(z,i)).Where(z=>Active(z.i)).Select(z=>$"{z.i}:{D(z.z.PosX,z.z.PosY,g.SeaEntryX,g.SeaEntryY)}")));
        }
        if(args.Contains("--cap65-jamaica-public-resupply-yard")&&w.WorldTick==140059&&Good()&&fleet.CurrentTownId==64&&(fleet.NavigationFlags&8)==0&&EnemyShare(64,w.PlayerForceId)==100&&EnemyShare(64,19)==0&&s.Pending.Screen==ScreenId.TradeMenu){
          int[] ids=fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>(int)j).ToArray();
          bool Yacht(int id)=>EnemyShare(id,w.PlayerForceId)>0&&(w.Towns[id].TownFlags&3)==3&&(w.Towns[id].FacilityBitmask&4)!=0;
          bool SafeYard(int id){
            var dst=w.TownStatics[id];
            return Active(38)?(w.Fleets[38].ActionOrderMode==6&&w.Fleets[38].ActionTargetTownId!=id)||D(w.Fleets[38].PosX,w.Fleets[38].PosY,dst.SeaEntryX,dst.SeaEntryY)>=440:true;
          }
          string Hulls()=>string.Join("|",ids.Select(i=>$"{i}:{w.Ships[i].Durability}/{w.Ships[i].SailorCount}/{w.Ships[i].Water}/{w.Ships[i].Food}"));
          var rc64=new Uw4.Core.Rules.CrewRules(new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original));
          Do(new SelectTradeMenu(3));if(s.Pending.Screen!=ScreenId.TownSceneView)return;
          Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
          Console.WriteLine($"JAMAICA SERVICE pier t{w.WorldTick}, actual {s.Pending.Screen}/{s.Pending.Kind}, equipment {Hulls()}, G{rc64.FindFlagshipRolePerson(9)}/N{rc64.FindFlagshipRolePerson(1)}, fleet fatigue {fleet.Fatigue}, #61 yard{Yacht(61)} safe{SafeYard(61)}, #62 yard{Yacht(62)} safe{SafeYard(62)}");
          if(s.Pending.Screen!=ScreenId.PierMenu||!Good()||ids.Length!=5||ids.Any(i=>w.Ships[i].Water<380||w.Ships[i].Food<380))return;
          bool monthPlan=args.Contains("--cap65-jamaica-ordinary-next-month-harbor");
          if(monthPlan){
            uint stamp=w.WorldTick,next=(w.WorldTick/48+1)*48;
            while(Uw4.Core.Time.Calendar.At(next).Day!=1)next+=48;
            uint final=stamp+(uint)(((next-stamp+47)/48+1)*48);
            bool Dock(){return fleet.CurrentTownId==64&&(fleet.NavigationFlags&8)==0&&EnemyShare(64,w.PlayerForceId)>0&&Good();}
            bool ReallyClear(){
              var st=w.TownStatics[64];
              return w.Fleets.Select((v,i)=>(v,i)).Where(q=>Active(q.i)).All(q=>q.v.ActionOrderMode==6
                       ||D(q.v.PosX,q.v.PosY,st.SeaEntryX,st.SeaEntryY)>=128&&D(q.v.PosX,q.v.PosY,fleet.PosX,fleet.PosY)>=128);
            }
            void MonthSample(string label){
              var day=Uw4.Core.Time.Calendar.At(w.WorldTick);
              Console.WriteLine($"JAMAICA MONTH {label} t{w.WorldTick} date {day.Month}/{day.Day} {day.HourTick}, fatigue {fleet.Fatigue}, actual {s.Pending.Screen}/{s.Pending.Kind} {s.Pending.MsgId} {s.Pending.Text}, dock{Dock()}, really clear{ReallyClear()}, #64 yard {Yacht(64)}, #61/#62 yard {Yacht(61)}/{Yacht(62)}, #64 shares own{EnemyShare(64,w.PlayerForceId)}/enemy{EnemyShare(64,19)}, next first {next}, hard last {final}");
              Snapshot($"JAMAICA MONTH {label}");
            }
            MonthSample("start after supplies");
            Do(new SelectPierMenu(3));
            if(s.Pending.Screen!=ScreenId.TownSceneView||!Dock())return;
            Do(new EnterFacility(8));
            while(s.Pending.Screen==ScreenId.InnMenu&&Dock()&&!ReallyClear()&&w.WorldTick<final){
              uint t=w.WorldTick;
              Do(new SelectInnMenu(0));
              if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387&&s.Pending.Text?.Contains("１枚金幣")==true)Yes();
              if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99&&s.Pending.Text?.Contains("收支報告")==true)Answer(false);
              MonthSample("one ordinary night");
              if(w.WorldTick-t!=48||!Dock())break;
            }
            if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
            MonthSample("bounded end before deciding departure");
            if(!Dock()||!ReallyClear()||s.Pending.Screen!=ScreenId.TownSceneView)return;
            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
            if(s.Pending.Screen!=ScreenId.PierMenu||!Dock()||!ReallyClear())return;
          }
          int repair=monthPlan?(Yacht(62)&&SafeYard(62)?62:Yacht(61)&&SafeYard(61)?61:-1)
              :Yacht(61)&&SafeYard(61)?61:Yacht(62)&&SafeYard(62)?62:-1;
          if(repair<0)return;
          Console.WriteLine($"JAMAICA SERVICE normal departure toward real owned yard #{repair}, #40 only current at {w.Fleets[40].PosX}/{w.Fleets[40].PosY} nav{w.Fleets[40].NavigationFlags} mode{w.Fleets[40].ActionOrderMode}");
          var seaRoute=repair==61?new[]{(11464,8040),(11336,8072),(10776,7768),(10536,7544),(10792,7384),(10840,7400),(10856,7416)}
                                 :new[]{(11512,8056),(11648,8056),(11984,8104),(12336,8056),(12296,8016),(12296,7976)};
          jamaicaRepairPort=repair;earlyE88SafeSail=true;earlyHavanaVacancy=true;
          try{Hop(repair,repair==61?"哈瓦那":"聖多明尼加",seaRoute,maneuver:true,fromPier:true,maxTicks:1550);}
          catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
          finally{jamaicaRepairPort=-1;earlyE88SafeSail=false;earlyHavanaVacancy=false;}

          if(args.Contains("--cap65-jamaica-east-santo-repair")&&w.WorldTick==140203&&fleet.PosX==11485&&fleet.PosY==8029&&fleet.CurrentTownId==64&&(fleet.NavigationFlags&8)!=0&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&repair==62&&Yacht(62)&&Good()&&w.Fleets[40].PosX==11350&&w.Fleets[40].PosY==8050&&w.Fleets[40].ActionTargetTownId==66){
            jRepResumeEast=true;jamaicaRepairPort=62;earlyE88SafeSail=true;earlyHavanaVacancy=true;
            try{Hop(62,"聖多明尼加",new[]{(11512,8056),(11648,8056),(11984,8104),(12336,8056),(12296,8016),(12296,7976)},maneuver:true,atSea:true,radius:7,maxTicks:1220);}
            catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
            finally{jRepResumeEast=false;jamaicaRepairPort=-1;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
          }
          var bat=s.Screen.NavalBattle;var o=s.Screen.Ocean;
          var own=bat?.Ships.FirstOrDefault(z=>z.Side==0&&z.MobileSlot==0);
          var enemy=bat?.Ships.Where(z=>z.Side is 2 or 3).ToArray()??[];
          string rays="";
          if(o?.Chart!=null&&own!=null&&enemy.Length>0){
            double start=enemy.Min(z=>Math.Sqrt(Math.Pow(z.FineX-own.FineX,2)+Math.Pow(z.FineY-own.FineY,2)));
            var direct=Enumerable.Range(0,32).Select(x=>x*8).Where(h=>{
              double a=h*Math.PI/128;
              bool wet=Enumerable.Range(1,12).All(i=>o.Chart.CellClass((int)(own.FineX+i*6*Math.Sin(a))/16,(int)(own.FineY-i*6*Math.Cos(a))/16)!=2);
              return wet&&enemy.Min(z=>Math.Sqrt(Math.Pow(z.FineX-own.FineX-72*Math.Sin(a),2)+Math.Pow(z.FineY-own.FineY+72*Math.Cos(a),2)))>=start+24;
            });
            rays=string.Join(",",direct);
          }
          Console.WriteLine($"JAMAICA SERVICE arrival/interrupt t{w.WorldTick}, {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId}, actual {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, x/y{fleet.PosX}/{fleet.PosY}, underfire{w.UnderFireTownId}, target{w.TargetOrRetreatFleetId}, raw escape headings (geometry only) {rays}; loaded "+string.Join("|",bat?.Ships.Select(z=>$"{z.Side}:{z.FleetId}/{z.ShipSlot}/{z.Durability}/{z.SailorCount}")??[]));
          Snapshot("post #64 service departure or actual berth");
          if(args.Contains("--cap65-jamaica-hazard-exit-santo-repair")&&w.WorldTick==140208&&fleet.PosX==11489&&fleet.PosY==8036&&repair==62&&Good()&&s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==98&&s.Screen.NavalBattle?.Ships.Count(z=>z.Side==2&&z.FleetId==62&&z.ShipSlot==204)==1){
            if(!TryJamaicaHazardExit())return;
            if(!Good()||s.Pending.Screen!=ScreenId.OceanSceneView||s.Pending.Kind!=PendingKind.Action)return;
            jamaicaRepairPort=62;earlyE88SafeSail=true;earlyHavanaVacancy=true;jRepResumeEast=true;
            jRepPX=jRepPY=-1;jRepStill=0;
            double left=Math.Sqrt(Math.Pow(fleet.PosX-11512,2)+Math.Pow(fleet.PosY-8056,2));
            var afterHazard=new[]{(11512,8056),(11648,8056),(11984,8104),(12336,8056),(12296,8016),(12296,7976)};
            if(left>220){Console.WriteLine($"JAMAICA HAZARD exit safe but beyond original chart ingress t{w.WorldTick}, pos {fleet.PosX}/{fleet.PosY}, (11512,8056) distance {left:F1}");return;}
            try{Hop(62,"聖多明尼加",afterHazard,maneuver:true,atSea:true,radius:7,maxTicks:1250);}
            catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
            finally{jRepResumeEast=false;jamaicaRepairPort=-1;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
            Snapshot("after hazard, actual Santo repair approach");
          }

          if(fleet.CurrentTownId!=repair||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Good()||!Yacht(repair))return;
          Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
          if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
          Console.WriteLine($"JAMAICA SERVICE true yard repair t{w.WorldTick} {s.Pending.Screen}, port{fleet.CurrentTownId}, ships {Hulls()}, G{rc64.FindFlagshipRolePerson(9)}/N{rc64.FindFlagshipRolePerson(1)}");
          Snapshot("after repair, no further port selected");
          if(args.Contains("--cap65-jamaica-east-santo-repair")&&repair==62&&s.Pending.Screen==ScreenId.TownSceneView&&Good()&&fleet.CurrentTownId==62&&(fleet.NavigationFlags&8)==0&&ids.All(i=>w.Ships[i].Durability>=68)){
            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
            if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
            Console.WriteLine($"SANTO SERVICE refill t{w.WorldTick} {s.Pending.Screen}, actual {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, ships {Hulls()}, fatigue{fleet.Fatigue} G{rc64.FindFlagshipRolePerson(9)}/N{rc64.FindFlagshipRolePerson(1)}");
            Snapshot("after actual Santo repair/refill");
            bool CleanPort(int id){
              var z=w.TownStatics[id];
              return w.Fleets.Select((u,i)=>(u,i)).Where(v=>Active(v.i)).All(v=>v.u.ActionOrderMode==6||D(v.u.PosX,v.u.PosY,z.SeaEntryX,z.SeaEntryY)>=460&&v.u.ActionTargetTownId!=id&&!(v.u.CurrentTownId==id&&(v.u.NavigationFlags&8)==0));
            }
            foreach(int port in new[]{66,67,68}){
              var z=w.Towns[port];var static0=w.TownStatics[port];
              Console.WriteLine($"SANTO SERVICE candidate #{port} known{(z.TownFlags&2)!=0}, total {Total(port)}, chartDistance {D(fleet.PosX,fleet.PosY,static0.SeaEntryX,static0.SeaEntryY)}, open contract {Vacancy(port)} and live clear {CleanPort(port)}; "+string.Join("|",z.ForceShares.Select(b=>$"{b.ForceId}:{b.SharePercent}")));
            }
            int key62=Vacancy(68)&&CleanPort(68)?68:Vacancy(67)&&CleanPort(67)?67:-1;
            if(key62<0||s.Pending.Screen!=ScreenId.TownSceneView||!Good()||ids.Any(i=>w.Ships[i].Water<380||w.Ships[i].Food<380))return;
            var through=key62==68?new[]{(12296,8016),(12336,8056),(12136,8664),(12104,8728),(12072,8760)}
                                 :new[]{(12296,8016),(12336,8056),(12168,8440),(11096,8496),(11120,8896),(11096,8936),(11112,8952)};
            Console.WriteLine($"SANTO SERVICE chosen next #{key62} at t{w.WorldTick} actual current market+clear, no other route tested");
            truePortAfter23=key62;post64AcceptRegain=true;truePortPX=truePortPY=-1;truePortStall=0;
            postThirdKnownBefore=(w.Towns[key62].TownFlags&2)!=0;postThirdDiscoverLogged=false;
            earlyE88SafeSail=true;earlyHavanaVacancy=true;
            try{Hop(key62,key62==68?"馬拉開波":"波多韋羅",through,maneuver:true,radius:7,maxTicks:930);}
            catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
            finally{truePortAfter23=-1;post64AcceptRegain=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
            Snapshot($"next real port #{key62} berth/safety result");
            if(fleet.CurrentTownId!=key62||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Good()||!Vacancy(key62)||(w.Towns[key62].TownFlags&3)!=3)return;
            int nt=(w.Towns[key62].FacilityBitmask&128)!=0?7:6;
            Do(new EnterFacility(nt));
            if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(z=>z.Index==0&&z.Enabled)!=true)return;
            Do(new ChooseMenuItem(0));
            Console.WriteLine($"SANTO SERVICE next #{key62} real quote t{w.WorldTick} {s.Pending.Kind} {s.Pending.MinAmount}/{s.Pending.MaxAmount}");
            if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0||!Good()||!Vacancy(key62))return;
            uint cashNext=gold.TreasuryGold;
            Do(new CommercialInvest(s.Pending.MaxAmount));
            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
            Snapshot($"next #{key62} normal contract paid {cashNext-gold.TreasuryGold}");
            if(args.Contains("--cap65-maracaibo68-normal-market")&&key62==68&&w.WorldTick==141046&&s.Pending.Screen==ScreenId.PalaceMenu&&fleet.CurrentTownId==68&&(fleet.NavigationFlags&8)==0&&Good()&&EnemyShare(68,w.PlayerForceId)==20&&EnemyShare(68,19)==67&&EnemyShare(68,21)==13){
              bool DockMarket()=>Good()&&fleet.CurrentTownId==68&&(fleet.NavigationFlags&8)==0&&EnemyShare(68,w.PlayerForceId)>0&&EnemyShare(68,21)==13;
              Do(new ChooseMenuItem(7));
              int baseScans=s.EventScans.Count;
              for(int ss=1;ss<=5&&DockMarket()&&EnemyShare(68,19)>0&&s.Pending.Screen is ScreenId.TownSceneView or ScreenId.TradeMenu;ss++){
                int beforeE=EnemyShare(68,19), beforeO=EnemyShare(68,w.PlayerForceId);uint stamp=w.WorldTick,cashM=gold.TreasuryGold;
                var result=SqueezeEnemyAtPort(68,19,1);
                Snapshot($"#68 normal market {ss} t{stamp}->{w.WorldTick}, paid{cashM-gold.TreasuryGold}, {result}, third party {EnemyShare(68,21)}, still stable {DockMarket()}");
                if(result.Investments!=1||EnemyShare(68,19)>=beforeE||EnemyShare(68,w.PlayerForceId)<=beforeO||s.EventScans.Skip(baseScans).Any(z=>z.Kind==2))break;
              }
              Snapshot($"#68 bounded end actual #19 zero {EnemyShare(68,19)==0}; Tia {EnemyShare(68,21)}");
              Console.WriteLine($"MARACAIBO68 final t{w.WorldTick} actual {s.Pending.Screen}, ships {Hulls()}, G{rc64.FindFlagshipRolePerson(9)}/N{rc64.FindFlagshipRolePerson(1)}, fatigue{fleet.Fatigue}, capital {w.Forces[19].CapitalTownId} capcash {w.Forces[19].TreasuryGold}");
              foreach(int id in new[]{65,66,67,68}){
                var t=w.Towns[id];var center=w.TownStatics[id];
                Console.WriteLine($"MARACAIBO68 final next #{id} known{(t.TownFlags&3)==3}, yards{(t.FacilityBitmask&4)!=0}, vacancy{Vacancy(id)}, E/M{t.EconomyDev}/{t.MilitaryDev}, own/hostile/total {EnemyShare(id,w.PlayerForceId)}/{EnemyShare(id,19)}/{Total(id)}, distance{D(fleet.PosX,fleet.PosY,center.SeaEntryX,center.SeaEntryY)}; enemy "+string.Join("|",w.Fleets.Select((z,i)=>(z,i)).Where(u=>Active(u.i)).Select(u=>$"{u.i}:pos{u.z.PosX}/{u.z.PosY} port{u.z.CurrentTownId} nav{u.z.NavigationFlags} m{u.z.ActionOrderMode}->{u.z.ActionTargetTownId} d{D(u.z.PosX,u.z.PosY,center.SeaEntryX,center.SeaEntryY)} hulls"+string.Join(",",u.z.ShipInstanceIds.Where(j=>j!=208)))));
              }
              if(args.Contains("--cap65-maracaibo-to-owned-merida")&&w.WorldTick==141238&&DockMarket()&&EnemyShare(68,19)==0&&EnemyShare(66,w.PlayerForceId)>0&&EnemyShare(66,19)>0&&s.Pending.Screen==ScreenId.TradeMenu){
                bool Scope66()=>ReadyForE88()&&gold.DiplomaticStates[19]==2&&w.Forces[18].CapitalTownId==98&&EnemyShare(66,w.PlayerForceId)>0&&fleet.ShipInstanceIds.Count(j=>j<100&&w.Ships[j].Durability>0)==5;
                Snapshot("#67 full and enemies western: taking existing #66 market");
                Do(new SelectTradeMenu(3));Do(new EnterFacility(3));
                while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                if(s.Pending.Screen!=ScreenId.PierMenu||!Scope66())return;
                void Go66(bool sea,(int X,int Y)[] path,int limit){
                  merida68=true;mStill=0;mX=mY=-1;earlyE88SafeSail=true;earlyHavanaVacancy=true;
                  try{
                    if(sea&&s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
                    Hop(66,"美利達",path,maneuver:true,atSea:sea,fromPier:!sea,radius:7,maxTicks:limit);}
                  catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
                  finally{merida68=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                }
                Go66(false,new[]{(12104,8728),(12136,8664),(12168,8440),(11096,8496),(10808,8240),(10488,7560),(10200,7512),(10170,7549),(10080,7599),(10072,7608)},2100);
                Snapshot("Maracaibo→Merida first actual result");
                if(s.Pending.Screen==ScreenId.NavalBattleView&&Scope66()&&w.UnderFireTownId==98&&w.TargetOrRetreatFleetId==w.PlayerFleetId){
                  var b=s.Screen.NavalBattle!;var enemies=b.Ships.Where(z=>z.Side is 2 or 3).ToArray();
                  var me=b.Ships.FirstOrDefault(z=>z.Side==0&&z.MobileSlot==0);
                  int[] groups=enemies.Select(z=>z.FleetId).Distinct().ToArray();
                  int rival=groups.Length==1?groups[0]:-1;
                  double Dist(double x,double y)=>enemies.Length==0?0:enemies.Min(z=>Math.Sqrt(Math.Pow(x-z.FineX,2)+Math.Pow(y-z.FineY,2)));
                  var mChart=s.Screen.Ocean?.Chart;
                  var mRays=me==null||mChart==null?[]:Enumerable.Range(0,32).Select(j=>j*8).Where(h=>{
                    double a=h*Math.PI/128;
                    return Math.Abs(Signed(h-me.Heading))<=104&&Enumerable.Range(1,12).All(j=>mChart.CellClass((int)(me.FineX+j*6*Math.Sin(a))/16,(int)(me.FineY-j*6*Math.Cos(a))/16)!=2)
                    &&Dist(me.FineX+72*Math.Sin(a),me.FineY-72*Math.Cos(a))>=Dist(me.FineX,me.FineY)+24;
                  }).ToArray();
                  bool ready=me is {Durability:>=78,SailorCount:>=100}&&ids.All(i=>w.Ships[i].Water>=110&&w.Ships[i].Food>=110&&w.Ships[i].CannonId==5&&w.Ships[i].SailorCount>=59);
                  Console.WriteLine($"MARACAIBO TO MERIDA real fight t{w.WorldTick}, group {rival} stocks {ready} mRays "+string.Join(",",mRays)+" actual "+string.Join("|",enemies.Select(z=>$"{z.Side}:{z.FleetId}/{z.ShipSlot}/{z.Durability}/{z.SailorCount}")));
                  if(rival is not(23 or 38 or 40)||enemies.Any(z=>z.Side!=2)||mRays.Length==0||!ready||me==null||Dist(me.FineX,me.FineY)<57)return;
                  int prior=s.EventScans.Count, commander66=w.Fleets[rival].CommanderPersonId;
                  FightIsolated23(foeId:rival);
                  var done=s.EventScans.Skip(prior).Where(z=>z.Kind==2).ToArray();
                  Snapshot("Maracaibo→Merida true one fight outcomes "+string.Join("|",done.Select(x=>$"{x.W2}/{x.W3}")));
                  if(!done.Any(z=>z.W2==0&&z.W3==commander66)||s.Pending.Screen!=ScreenId.OceanSceneView||!Scope66()||D(fleet.PosX,fleet.PosY,10072,7608)>350)return;
                  var c66=s.Screen.Ocean?.Chart;
                  bool Wet(int x,int y){
                    if(c66==null)return false;
                    int N=Math.Max(1,(int)Math.Ceiling(D(fleet.PosX,fleet.PosY,x,y)/4.0));
                    return Enumerable.Range(0,N+1).All(q=>c66.CellClass((fleet.PosX+(x-fleet.PosX)*q/N)/16,(fleet.PosY+(y-fleet.PosY)*q/N)/16)!=2);
                  }
                  var p66=Wet(10080,7599)?new[]{(10080,7599),(10072,7608)}:Wet(10170,7549)?new[]{(10170,7549),(10080,7599),(10072,7608)}:null;
                  if(p66==null)return;
                  Go66(true,p66,450);
                }
                Snapshot("Maracaibo→Merida final real berth or encounter");
                if(fleet.CurrentTownId!=66||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Scope66())return;
                int check66=s.EventScans.Count;
                for(int z=1;z<=3&&Scope66()&&fleet.CurrentTownId==66&&(fleet.NavigationFlags&8)==0&&EnemyShare(66,19)>0&&s.Pending.Screen is ScreenId.TownSceneView or ScreenId.TradeMenu;z++){
                  int old=EnemyShare(66,19);uint money66=gold.TreasuryGold;
                  var bill=SqueezeEnemyAtPort(66,19,1);
                  Snapshot($"Maracaibo→Merida actual market {z}, {bill}, cash {money66-gold.TreasuryGold}");
                  if(bill.Investments!=1||EnemyShare(66,19)>=old||s.EventScans.Skip(check66).Any(q=>q.Kind==2))break;
                }
                Snapshot($"Maracaibo→Merida final actual #66 zero {EnemyShare(66,19)==0}, fleet {Hulls()}");
                if(args.Contains("--merida66-open67")&&w.WorldTick==143016&&EnemyShare(66,19)==0&&Scope66()){
                  bool Progress()=>ReadyForE88()&&w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2;
                  Do(new SelectTradeMenu(3));Do(new EnterFacility(3));
                  while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                  Snapshot("MERIDA TO PORTO actual supplies at pier "+Hulls());
                  if(s.Pending.Screen!=ScreenId.PierMenu||!Progress()||ids.Any(i=>w.Ships[i].Water<380||w.Ships[i].Food<380))return;
                  Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
                  Snapshot("MERIDA TO PORTO actual launch");
                  if(s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action){
                    var t=w.Fleets[38];
                    int dx=Math.Abs(t.PosX-fleet.PosX),dy=Math.Abs(t.PosY-fleet.PosY);
                    if(t.ActionOrderMode!=6&&Math.Max(dx,dy)<192){
                      Do(new OpenBattleTargetSelect());
                      var selection=s.Screen.BattleTargets??[];
                      Console.WriteLine("MERIDA TO PORTO available "+string.Join("|",selection.Select(y=>$"{y.TargetKind}/{y.FleetId}")));
                      if(selection.Count()==1&&selection.First().FleetId==38)Do(new SelectBattleTarget(selection.First().TargetKind,selection.First().TargetId));
                      else return;
                    }
                  }
                  if(s.Pending.Screen==ScreenId.NavalBattleView){
                    var f=s.Screen.NavalBattle!;
                    var portoFoes=f.Ships.Where(z=>z.Side is 2 or 3).ToArray();
                    var main=f.Ships.FirstOrDefault(z=>z.Side==0&&z.MobileSlot==0);
                    var c=s.Screen.Ocean?.Chart;
                    double Near(double x,double y)=>portoFoes.Min(z=>Math.Sqrt((z.FineX-x)*(z.FineX-x)+(z.FineY-y)*(z.FineY-y)));
                    var outRay=main==null||c==null||portoFoes.Length==0?[]:Enumerable.Range(0,32).Select(j=>j*8).Where(h=>{
                      double a=h*Math.PI/128;
                      return Enumerable.Range(1,12).All(j=>c.CellClass((int)(main.FineX+j*6*Math.Sin(a))/16,(int)(main.FineY-j*6*Math.Cos(a))/16)!=2)
                        &&Near(main.FineX+72*Math.Sin(a),main.FineY-72*Math.Cos(a))>=Near(main.FineX,main.FineY)+24;
                    }).ToArray();
                    Console.WriteLine($"MERIDA TO PORTO real battle fleet {string.Join("|",f.Ships.Select(z=>$"{z.Side}:{z.FleetId}/{z.MobileSlot}:{z.Durability}/{z.SailorCount}"))}; underfire {w.UnderFireTownId} wet exits {string.Join(",",outRay)}");
                    if(main is not {Durability:>=78,SailorCount:>=100}||portoFoes.Length is <1 or >3||portoFoes.Any(z=>z.Side!=2||z.FleetId!=38)||outRay.Length==0||w.UnderFireTownId!=98||!Progress())return;
                    int seen=s.EventScans.Count,commander=w.Fleets[38].CommanderPersonId;
                    FightIsolated23(foeId:38,leadPolicy:true);
                    bool duelRun=args.Contains("--merida66-duel38")&&s.Pending.Screen==ScreenId.DuelView&&s.Pending.Kind==PendingKind.Action;
                    if(duelRun){
                      Console.WriteLine($"MERIDA DUEL before t{w.WorldTick} {s.Screen.Duel?.First} vs {s.Screen.Duel?.Second}");
                      Do(new ContinueDuel());
                      Console.WriteLine($"MERIDA DUEL result t{w.WorldTick} {s.Pending.Screen}/{s.Pending.Kind} result {s.Screen.Duel?.Report?.FirstAlive}");
                      for(int j=0;j<80&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                      Snapshot("MERIDA DUEL actual result/dialog consumed, holds "+Hulls());
                      Console.WriteLine($"MERIDA DUEL public melee {s.Screen.MeleeResult}; loaded {string.Join("|",s.Screen.NavalBattle?.Ships.Select(x=>$"{x.Side}/{x.MobileSlot}:{x.FineX:F1},{x.FineY:F1}/h{x.Heading}/{x.BattleState}/{x.Durability}/{x.SailorCount}")??[])}");
                      if(args.Contains("--merida66-duel-exit"))for(int i=0;i<520&&s.Pending.Screen==ScreenId.NavalBattleView&&s.Pending.Kind==PendingKind.Action;i++){
                        var v=s.Screen.NavalBattle!;var ocean=s.Screen.Ocean!;
                        var me=v.Ships.FirstOrDefault(x=>x.Side==0&&x.MobileSlot==0);
                        var host=v.Ships.Where(x=>x.Side is 2 or 3&&x.Durability>0&&x.BattleState is not(4 or 5 or 6)).ToArray();
                        if(me is not {Durability:>=60,SailorCount:>=80}||host.Any(x=>x.FleetId!=38))break;
                        double R(double x,double y)=>host.Length==0?192:host.Min(z=>Math.Max(Math.Abs(x-z.FineX),Math.Abs(y-z.FineY)));
                        bool Wet(int h,int n)=>Enumerable.Range(1,n/4).All(j=>{
                          double a=h*Math.PI/128;
                          return ocean.Chart.CellClass((int)(me.FineX+4*j*Math.Sin(a))/16,(int)(me.FineY-4*j*Math.Cos(a))/16)!=2;});
                        var headings=Enumerable.Range(0,32).Select(j=>j*8).Where(h=>Wet(h,64)).ToArray();
                        if(headings.Length==0)break;
                        int h=headings.MaxBy(h=>{
                          double a=h*Math.PI/128, w0=Math.Abs(Signed(ocean.WindAngle-h));
                          return R(me.FineX+48*Math.Sin(a),me.FineY-48*Math.Cos(a))*3
                            -Math.Abs(Signed(h-me.Heading))*.15-Math.Max(0,32-w0)*2;
                        });
                        if(i%24==0)Console.WriteLine($"MERIDA DUEL exit f{i} t{w.WorldTick} {me.FineX:F1}/{me.FineY:F1} h{me.Heading}->{h} axis{R(me.FineX,me.FineY):F1} hosts{host.Length} wind{ocean.WindAngle}/{ocean.WindSpeed}");
                        if(ocean.Anchored)Do(new ToggleAnchor(false));
                        if(ocean.HalfSail)Do(new ToggleHalfSail(false));
                        int trim=Math.Clamp(Signed(ocean.WindAngle-me.Heading)/2,-48,48)/4*4,sa=Signed(ocean.SailAngle);
                        if(trim!=sa)Do(new TurnSail(sa<trim?4:-4));
                        Do(new SailStep(1,Heading:h,BattleFrames:1));
                        for(int j=0;j<80&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                      }
                      if(s.Pending.Screen==ScreenId.BootyCargoView)Do(new CancelBootyCargo());
                      for(int j=0;j<100&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                      Snapshot("MERIDA DUEL post public navigation and settlement");

                    }
                    var actual=s.EventScans.Skip(seen).Where(z=>z.Kind==2).ToArray();
                    Snapshot("MERIDA TO PORTO battle real "+string.Join("|",actual.Select(z=>$"{z.W2}/{z.W3}")));
                    if(!actual.Any(z=>z.W2==0&&z.W3==commander)&&!(duelRun&&s.Pending.Screen==ScreenId.OceanSceneView))return;
                  }
                  if(s.Pending.Screen!=ScreenId.OceanSceneView||!Progress()||!Vacancy(67))return;
                  var c67=s.Screen.Ocean!.Chart;
                  bool Wet67(int x,int y){
                    int dx=x-fleet.PosX,dy=y-fleet.PosY,n=Math.Max(1,Math.Max(Math.Abs(dx),Math.Abs(dy))/4);
                    return Enumerable.Range(0,n+1).All(j=>c67.CellClass((fleet.PosX+dx*j/n)/16,(fleet.PosY+dy*j/n)/16)!=2);
                  }
                  (int,int)[] tail={(10200,7512),(10488,7560),(10808,8240),(11096,8496),(11120,8896),(11096,8936),(11112,8952)};
                  var start=Wet67(10200,7512)?tail:Wet67(10170,7549)?new[]{(10170,7549)}.Concat(tail).ToArray():null;
                  if(start==null){Snapshot("MERIDA TO PORTO no wet join to known chart");return;}
                  earlyE88SafeSail=true;earlyHavanaVacancy=true;
                  try{Hop(67,"波多韋羅",start,maneuver:true,atSea:true,radius:7,maxTicks:1800);}
                  catch(InvalidOperationException e) when(e.Message.Contains("no arrival")){Console.WriteLine(e.Message);}
                  finally{earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                  Snapshot("MERIDA TO PORTO actual arrival");
                  if(fleet.CurrentTownId!=67||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Progress()||!Vacancy(67))return;
                  Do(new EnterFacility((w.Towns[67].FacilityBitmask&128)!=0?7:6));
                  if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(z=>z.Index==0&&z.Enabled)!=true)return;
                  Do(new ChooseMenuItem(0));
                  if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0||!Vacancy(67))return;
                  uint before=gold.TreasuryGold;Do(new CommercialInvest(s.Pending.MaxAmount));
                  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                  Snapshot($"MERIDA TO PORTO actual contract paid {before-gold.TreasuryGold}");
                  if(s.Pending.Screen!=ScreenId.PalaceMenu||EnemyShare(67,w.PlayerForceId)<=0)return;
                  Do(new ChooseMenuItem(7));
                  for(int j=0;j<5&&Progress()&&fleet.CurrentTownId==67&&(fleet.NavigationFlags&8)==0&&EnemyShare(67,19)>0&&s.Pending.Screen is ScreenId.TradeMenu or ScreenId.TownSceneView;j++){
                    var inv=SqueezeEnemyAtPort(67,19,1);Snapshot($"MERIDA TO PORTO real commercial {j+1}: {inv}");
                    if(inv.Investments!=1||inv.After>=inv.Before)break;
                  }
                  if(args.Contains("--porto67-service-return66")&&w.WorldTick==144257&&EnemyShare(67,19)==0&&EnemyShare(67,21)==2&&Progress()){
                    bool Berth(int id)=>fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0&&Progress();
                    if(!Berth(67)||(w.Towns[67].FacilityBitmask&4)==0)return;
                    Do(new SelectTradeMenu(3));Do(new EnterFacility(2));
                    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                    Snapshot("PORTO67 actual yard repair "+Hulls());
                    if(s.Pending.Screen!=ScreenId.TownSceneView||!Berth(67))return;
                    if((w.Towns[67].FacilityBitmask&16)!=0&&ids.Any(i=>w.Ships[i].SailorCount<100)){
                      int[] pre=ids.Select(i=>(int)w.Ships[i].SailorCount).ToArray();
                      Do(new EnterFacility(4));
                      if(s.Pending.Screen==ScreenId.TavernMenu){
                        Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                        Do(new SelectTavernMenu(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                        for(int jj=0;jj<8&&s.Pending.Kind==PendingKind.YesNo;jj++)Answer(false);
                        if(s.Pending.Kind==PendingKind.CrewAlloc&&s.Screen.CrewAlloc is {} ac&&ac.Rows.Count==5){
                          Console.WriteLine($"PORTO67 crew allocation actual target {ac.Target}; capacities {string.Join(",",ac.Rows.Select(z=>z.Capacity))}");
                          int[] p=new int[5];
                          for(int n=0;n<ac.Target;n++){
                            int best=Enumerable.Range(0,5).Where(j=>p[j]<ac.Rows[j].Capacity).OrderBy(j=>p[j]/(j==0?1.8:1.0)).FirstOrDefault(-1);
                            if(best<0)return;p[best]++;
                          }
                          foreach(var mv in ac.StepsTo(p))Do(mv);
                          Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                        }
                        if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                      }
                    }
                    Snapshot("PORTO67 actual after tavern "+Hulls());
                    if(s.Pending.Screen!=ScreenId.TownSceneView||!Berth(67))return;
                    Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                    Snapshot("PORTO67 actual repair, crews and stores "+Hulls());
                    if(s.Pending.Screen!=ScreenId.PierMenu||!Berth(67)||ids.Any(i=>w.Ships[i].Durability<65||w.Ships[i].Water<380||w.Ships[i].Food<380))return;
                    void SailPort(int id,string name,(int,int)[] way,bool sea,int max){
                      earlyE88SafeSail=true;earlyHavanaVacancy=true;
                      try{Hop(id,name,way,maneuver:true,atSea:sea,fromPier:!sea&&s.Pending.Screen==ScreenId.PierMenu,radius:7,maxTicks:max);}
                      catch(InvalidOperationException e) when(e.Message.Contains("no arrival")){Console.WriteLine(e.Message);}
                      finally{earlyE88SafeSail=false;earlyHavanaVacancy=false;}
                    }
                    (int,int)[] p66={ (11096,8936),(11120,8896),(10488,7560),(10170,7549),(10080,7599),(10072,7608) };
                    SailPort(66,"美利達",p66,false,1600);
                    Snapshot("PORTO67 to actual #66 first stop "+Hulls());
                    if(s.Pending.Screen==ScreenId.NavalBattleView&&Progress()){
                      var v=s.Screen.NavalBattle!;var hos=v.Ships.Where(x=>x.Side is 2 or 3).ToArray();var fr=v.Ships.Where(x=>x.Side==0).ToArray(); var lead=fr.FirstOrDefault(x=>x.MobileSlot==0);
                      var c=s.Screen.Ocean?.Chart;
                      double Gap(double x,double y)=>hos.Min(z=>Math.Sqrt(Math.Pow(x-z.FineX,2)+Math.Pow(y-z.FineY,2)));
                      var portoRays=lead==null||c==null||hos.Length==0?[]:Enumerable.Range(0,32).Select(z=>z*8).Where(h=>{
                        double a=h*Math.PI/128;
                        return Enumerable.Range(1,12).All(j=>c.CellClass((int)(lead.FineX+6*j*Math.Sin(a))/16,(int)(lead.FineY-6*j*Math.Cos(a))/16)!=2)
                          &&Gap(lead.FineX+72*Math.Sin(a),lead.FineY-72*Math.Cos(a))>Gap(lead.FineX,lead.FineY)+20;
                      }).ToArray();
                      Console.WriteLine($"PORTO67 near #66 actual battle t{w.WorldTick}, underfire {w.UnderFireTownId}, portoRays {string.Join(",",portoRays)}, ships {string.Join("|",v.Ships.Select(z=>$"{z.Side}:{z.FleetId}/{z.MobileSlot}/{z.Durability}/{z.SailorCount}"))}");
                      int foe66=hos.FirstOrDefault()?.FleetId??-1;
                      if(!args.Contains("--porto67-return66-fight")||foe66 is not(23 or 40)||lead is not {Durability:>=82,SailorCount:>=105}||fr.Length!=5||fr.Any(x=>x.Durability<62||x.SailorCount<50)||hos.Any(x=>x.Side!=2||x.FleetId!=foe66)||w.UnderFireTownId!=98||portoRays.Length==0)return;
                      int seen40=s.EventScans.Count;
                      FightIsolated23(foeId:foe66,leadPolicy:foe66==40,dismissAccounting:true);
                      if(s.Pending.Screen==ScreenId.DuelView&&s.Pending.Kind==PendingKind.Action){
                        Do(new ContinueDuel());for(int j=0;j<100&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                        Console.WriteLine($"PORTO67 foe duel actual {s.Screen.MeleeResult}");
                        if(s.Pending.Screen==ScreenId.NavalBattleView&&s.Screen.Ocean is {} io&&s.Pending.Kind==PendingKind.Action)
                          Do(new SailStep(1,Heading:io.Heading,BattleFrames:1));
                      }
                      if(s.Pending.Screen==ScreenId.BootyCargoView)Do(new CancelBootyCargo());
                      for(int j=0;j<100&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                      Snapshot("PORTO67 foe results "+string.Join("|",s.EventScans.Skip(seen40).Where(z=>z.Kind==2).Select(z=>$"{z.W2}/{z.W3}")));
                      if(s.Pending.Screen!=ScreenId.OceanSceneView||!Progress()||D(fleet.PosX,fleet.PosY,10072,7608)>410)return;
                      SailPort(66,"美利達",new[]{(10170,7549),(10080,7599),(10072,7608)},true,390);
                    }
                    if(!Berth(66)||s.Pending.Screen!=ScreenId.TownSceneView||EnemyShare(66,w.PlayerForceId)<=0)return;
                    for(int j=0;j<3&&EnemyShare(66,19)>0&&Berth(66);j++){
                      var st=SqueezeEnemyAtPort(66,19,1);Snapshot($"PORTO67 actual #66 market {st}, holds "+Hulls());
                      if(st.Investments!=1||st.After>=st.Before)break;
                    }
                    if(args.Contains("--merida66-final65")&&w.WorldTick==146169&&EnemyShare(66,19)==0&&Berth(66)&&w.Forces[19].CapitalTownId==65){
                      Do(new SelectTradeMenu(3));Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                      Snapshot("#65 last capital departure full #66 stores "+Hulls());
                      if(s.Pending.Screen!=ScreenId.PierMenu||!Berth(66)||ids.Any(i=>w.Ships[i].Water<380||w.Ships[i].Food<380))return;
                      SailPort(65,"委拉克路斯",new[]{(10080,7599),(10170,7549),(9464,7752),(9320,7816),(9304,7832)},false,1100);
                      Snapshot("#65 last capital true harbor approach "+Hulls());
                      if(s.Pending.Screen==ScreenId.NavalBattleView&&s.Screen.NavalBattle is {} cb){
                        Console.WriteLine($"#65 last capital actual encounter under fire {w.UnderFireTownId}, target {w.TargetOrRetreatFleetId}, ships {string.Join("|",cb.Ships.Select(z=>$"{z.Side}:{z.FleetId}/{z.MobileSlot}/{z.Durability}/{z.SailorCount}/{z.FineX:F1},{z.FineY:F1}/h{z.Heading}"))}");

                        var ce=cb.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                        var cf=cb.Ships.FirstOrDefault(x=>x.Side==0&&x.MobileSlot==0);
                        var cc=s.Screen.Ocean?.Chart;
                        bool WetRay(int h){
                          if(cf==null||cc==null)return false;
                          double a=h*Math.PI/128;
                          return Enumerable.Range(1,12).All(j=>cc.CellClass((int)(cf.FineX+j*6*Math.Sin(a))/16,(int)(cf.FineY-j*6*Math.Cos(a))/16)!=2);
                        }
                        if(!args.Contains("--final65-fight23")||w.WorldTick!=146559||ce.Length!=4||ce.Any(x=>x.FleetId!=23||x.Side!=2)||w.UnderFireTownId!=98||cf is not {Durability:>=83,SailorCount:>=105}||!new[]{8,16,24,32,40,48,56,64,72}.Any(WetRay))return;
                        int before23=s.EventScans.Count;
                        FightIsolated23(foeId:23,dismissAccounting:true);
                        if(args.Contains("--final65-emergency-egress")&&w.WorldTick==146841){
                          bool dueled=false;
                          for(int f=0;f<460;f++){
                            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
                            if(s.Pending.Kind==PendingKind.EventDialog){Do(new AdvanceDialog());continue;}
                            if(s.Pending.Screen==ScreenId.DuelView&&s.Pending.Kind==PendingKind.Action&&!dueled){
                              dueled=true;Do(new ContinueDuel());Console.WriteLine($"CAP65 recovery forced duel {s.Screen.MeleeResult}");continue;
                            }
                            if(s.Pending.Screen!=ScreenId.NavalBattleView||s.Pending.Kind!=PendingKind.Action)break;
                            var vv=s.Screen.NavalBattle!;var oo=s.Screen.Ocean!;
                            var anchor=vv.Ships.FirstOrDefault(q=>q.Side==0&&q.MobileSlot==0);
                            var bad=vv.Ships.Where(q=>q.Side is 2 or 3&&q.Durability>0&&q.SailorCount>0&&q.BattleState is not(4 or 5 or 6)).ToArray();
                            if(anchor is null||anchor.Durability==0||anchor.SailorCount==0)break;
                            double DD(double x,double y)=>bad.Length==0?192:bad.Min(q=>Math.Sqrt(Math.Pow(q.FineX-x,2)+Math.Pow(q.FineY-y,2)));
                            var options=Enumerable.Range(0,32).Select(j=>j*8).Where(h=>{
                              var a=h*Math.PI/128;
                              return Enumerable.Range(1,16).All(j=>oo.Chart.CellClass((int)(anchor.FineX+4*j*Math.Sin(a))/16,(int)(anchor.FineY-4*j*Math.Cos(a))/16)!=2);
                            }).ToArray();
                            if(options.Length==0)break;
                            int head=options.MaxBy(h=>{
                              var a=h*Math.PI/128;int turn=Math.Abs(Signed(h-anchor.Heading)),wind=Math.Abs(Signed(oo.WindAngle-h));
                              return DD(anchor.FineX+48*Math.Sin(a),anchor.FineY-48*Math.Cos(a))*3
                                -Math.Max(0,Math.Abs(wind-96)-45)*2.2-turn*.10;
                            });
                            if(f%16==0)Console.WriteLine($"CAP65 recovery f{f} t{w.WorldTick}, own {anchor.Durability}/{anchor.SailorCount}, d{DD(anchor.FineX,anchor.FineY):F1}, h{anchor.Heading}->{head}, wind{oo.WindAngle}/{oo.WindSpeed}");
                            if(oo.Anchored)Do(new ToggleAnchor(false));
                            if(oo.HalfSail)Do(new ToggleHalfSail(false));
                            int tr=Math.Clamp(Signed(oo.WindAngle-anchor.Heading)/2,-48,48)/4*4,sail=Signed(oo.SailAngle);
                            if(tr!=sail)Do(new TurnSail(tr>sail?4:-4));
                            Do(new SailStep(1,Heading:head,BattleFrames:1));
                          }
                        }

                        if(s.Pending.Screen==ScreenId.DuelView&&s.Pending.Kind==PendingKind.Action){
                          Do(new ContinueDuel());for(int j=0;j<100&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                          Console.WriteLine($"#65 last capital duel {s.Screen.MeleeResult}");
                          if(s.Pending.Screen==ScreenId.NavalBattleView&&s.Screen.Ocean is {} io&&s.Pending.Kind==PendingKind.Action)
                            Do(new SailStep(1,Heading:io.Heading,BattleFrames:1));
                        }
                        if(s.Pending.Screen==ScreenId.BootyCargoView)Do(new CancelBootyCargo());
                        for(int j=0;j<100&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                        Snapshot("#65 last capital real fight results "+string.Join("|",s.EventScans.Skip(before23).Where(x=>x.Kind==2).Select(x=>$"{x.W2}/{x.W3}")));
                        if(s.Pending.Screen!=ScreenId.OceanSceneView||!Progress()||D(fleet.PosX,fleet.PosY,9304,7832)>480)return;
                        var postChart=s.Screen.Ocean!.Chart;
                        bool Starter(int x,int y){
                          int dx=x-fleet.PosX,dy=y-fleet.PosY,n=Math.Max(1,Math.Max(Math.Abs(dx),Math.Abs(dy))/4);
                          return Enumerable.Range(0,n+1).All(j=>postChart.CellClass((fleet.PosX+dx*j/n)/16,(fleet.PosY+dy*j/n)/16)!=2);
                        }
                        if(Starter(9320,7816))SailPort(65,"委拉克路斯",new[]{(9320,7816),(9304,7832)},true,450);
                        else if(Starter(9464,7752))SailPort(65,"委拉克路斯",new[]{(9464,7752),(9320,7816),(9304,7832)},true,520);
                        Snapshot("#65 last capital actual post-fight arrival "+Hulls());
                      }
                      if(!Berth(65)||s.Pending.Screen!=ScreenId.TownSceneView||EnemyShare(65,w.PlayerForceId)<=0)return;
                      for(int j=0;j<5&&Berth(65)&&w.Forces[19].CapitalTownId==65&&EnemyShare(65,19)>0;j++){
                        var st=SqueezeEnemyAtPort(65,19,1);Snapshot($"#65 last capital actual market {j+1} {st}");
                        if(st.Investments!=1||st.After>=st.Before||st.Floor==st.After)break;
                      }
                      void RunTownRumors(){
                                  if(args.Contains("--cap65-staff-neutral")){
                                  uint sent=w.WorldTick;
                                  void Log(string phase)=>Console.WriteLine($"CAP65 CEASEFIRE {phase}: t{w.WorldTick} war{gold.DiplomaticStates[19]} #65 {EnemyShare(65,19)} #66 {EnemyShare(66,19)} {s.Pending.Screen}/{s.Pending.MsgId} menu {string.Join("|",s.Pending.MenuOptions?.Select(q=>$"{q.Index}/{q.Enabled}")??[])}");
                                  int neutralRoom=Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)6);
                                  Console.WriteLine($"CAP65 room6={neutralRoom}; room19={Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)19)}");
                                  if(neutralRoom>=0&&w.FlagshipCabinPersonIds[neutralRoom]==236){
                                    Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,neutralRoom));
                                    if(s.Screen.Panel is RecommendPanel cc){
                                      Console.WriteLine("CAP65 diplomacy candidates "+string.Join("|",cc.Candidates.Select(q=>$"{q.PersonId}/{q.Value}")));
                                      int n=Enumerable.Range(0,cc.Candidates.Count).Where(i=>cc.Candidates[i].PersonId!=w.ProtagonistId).OrderByDescending(i=>cc.Candidates[i].Value).FirstOrDefault(-1);
                                      if(n>=0)Do(new PanelOp(PanelOpKind.Pick,n));
                                    }
                                    if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
                                  }
                                  Do(new EnterFacility(5));Log("guild");
                                  if(s.Pending.Screen!=ScreenId.GuildMenu||s.Pending.MenuOptions?.Any(q=>q.Index==2&&q.Enabled)!=true)return;
                                  Do(new SelectGuildMenu(2));Log("letters");
                                  if(s.Pending.Screen!=ScreenId.LetterMenu||s.Pending.MenuOptions?.Any(q=>q.Index==3&&q.Enabled)!=true)return;
                                  Do(new ChooseMenuItem(3));
                                  if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel li||!li.Ids.Contains(19)){Log("no target");return;}
                                  Do(new ChooseMenuItem(Array.IndexOf(li.Ids.ToArray(),19)));Log("confirm "+s.Pending.Text);
                                  if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId==99)return;
                                  Yes();
                                  if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
                                  if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
                                  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                  bool Filed()=>w.SchemeSlots.Any(q=>q.Kind==3&&q.ForceA==w.PlayerForceId&&q.ForceB==19);
                                  Log("submitted "+Filed());
                                  for(int night=0;night<13&&w.WorldTick<sent+624&&gold.DiplomaticStates[19]==2&&Filed()&&s.Pending.Screen==ScreenId.TownSceneView;night++){
                                    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)break;
                                    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
                                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
                                    Log("settlement "+Filed()+" "+s.Pending.Text);
                                  }
                                    if(gold.DiplomaticStates[19]!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
                                  }

                                  int room=Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)19);
                                  Console.WriteLine($"CAP65 BAD MOUTH room{room}; flagship {fleet.ShipInstanceIds[0]}");
                                  if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                                  Do(new OpenDeck());
                                  if(room<0){
                                    if(s.Screen.Panel is DeckPanel {Personnel:true})Do(new DeckOp(DeckOpKind.ToggleMode));
                                    if(s.Screen.Panel is DeckPanel {Personnel:false})Do(new DeckOp(DeckOpKind.Roster));
                                    if(s.Screen.Panel is PersonStatusPanel){
                                      Do(new PanelOp(PanelOpKind.SortMenu));Do(new PanelOp(PanelOpKind.Sort,10));
                                      for(int n=0;n<5;n++){
                                        Do(new PanelOp(PanelOpKind.Select,n));
                                        if(s.Screen.Panel is PersonStatusPanel per)Console.WriteLine($"CAP65 BAD MOUTH roster {per.PersonId} {per.Name} base/effective {per.BaseAbilities[8]}/{per.Abilities[8]} health {per.HealthName}");
                                      }
                                      Do(new PanelOp(PanelOpKind.Close));
                                    }
                                    if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
                                    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                                    var ship=w.Ships[fleet.ShipInstanceIds[0]];
                                    int edit=Enumerable.Range(0,ship.RoomTypes.Length).Where(q=>ship.RoomTypes[q] is 14 or 15 or 16 or 17 or 20&&w.FlagshipCabinPersonIds[q]==236).OrderByDescending(q=>ship.RoomTypes[q]==17).ThenByDescending(q=>ship.RoomTypes[q]).FirstOrDefault(-1);
                                    Console.WriteLine($"CAP65 staff cabin candidate edit{edit} type{(edit>=0?ship.RoomTypes[edit]:99)} ship {ship.Name}");
                                    if(edit<0)return;
                                    Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                                    if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
                                    Do(new SelectShipyardMenu(3));
                                    if(s.Screen.ShipSelect?.Rows.FirstOrDefault(q=>q.Enabled&&q.Name==ship.Name) is not {} editRow)return;
                                    Do(new SelectShipSlot(editRow.Index));
                                    for(int n=0;n<9&&s.Screen.Remodel is {} rr&&rr.Rooms[edit]!=19;n++)Do(new RemodelAction(edit));
                                    if(s.Screen.Remodel is not {} qq||qq.Rooms[edit]!=19||qq.Days>2){if(s.Screen.Remodel is not null)Do(new CancelRemodel());return;}
                                    Console.WriteLine($"CAP65 staff cabin public quote {qq.Cost}, days{qq.Days}, edit{edit}");
                                    Do(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
                                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                    if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
                                    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                                    room=Array.IndexOf(ship.RoomTypes.ToArray(),(byte)19);
                                    if(room<0||s.Pending.Screen!=ScreenId.TownSceneView)return;
                                    Do(new OpenDeck());
                                  }
                                  if(s.Screen.Panel is DeckPanel {Personnel:false})Do(new DeckOp(DeckOpKind.ToggleMode));
                                  Do(new DeckOp(DeckOpKind.Slot,room));
                                  if(s.Screen.Panel is RecommendPanel staff){
                                    int i=Enumerable.Range(0,staff.Candidates.Count).Where(n=>staff.Candidates[n].Value>=150&&!staff.Candidates[n].Assigned).OrderByDescending(n=>staff.Candidates[n].Value).FirstOrDefault(-1);
                                    Console.WriteLine($"CAP65 BAD MOUTH candidates "+string.Join("|",staff.Candidates.Select(q=>$"{q.PersonId}/{q.Value}/{q.Assigned}")));
                                    if(i>=0)Do(new PanelOp(PanelOpKind.Pick,i));
                                    else {
                                      int staffId=staff.Candidates.Where(q=>q.Assigned&&q.Value>=150&&q.PersonId!=w.ProtagonistId).OrderByDescending(q=>q.Value).Select(q=>q.PersonId).FirstOrDefault(236);
                                      Do(new PanelOp(PanelOpKind.Cancel));
                                      if(staffId==236||s.Pending.Screen!=ScreenId.DeckPersonnelView)return;
                                      int from=Array.IndexOf(w.FlagshipCabinPersonIds.ToArray(),(byte)staffId);
                                      if(from<0||from==room)return;
                                      Do(new DeckOp(DeckOpKind.Slot,from));
                                      if(s.Screen.Panel is not DeckPanel heldStaff||heldStaff.HeldPersonId!=staffId)return;
                                      Do(new DeckOp(DeckOpKind.Slot,room));
                                      Console.WriteLine($"CAP65 early moved public staff {staffId}: {from}->{room}; actual {w.FlagshipCabinPersonIds[room]}");
                                      if(w.FlagshipCabinPersonIds[room]!=staffId)return;
                                    }
                                  }else if(w.FlagshipCabinPersonIds[room]==236)return;
                                  if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
                                  for(int night=0;night<3&&w.WorldTick<148625&&!args.Contains("--cap65-staff-early")&&s.Pending.Screen==ScreenId.TownSceneView;night++){
                                    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
                                    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
                                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
                                  }
                                  if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                                  bool SubmitRumor(int town){
                                    if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(4));
                                    if(s.Pending.Screen!=ScreenId.TavernMenu||s.Pending.MenuOptions?.Any(q=>q.Index==3&&q.Enabled)!=true)return false;
                                    Do(new SelectTavernMenu(3));
                                    if(s.Pending.Screen!=ScreenId.PlanMenu||s.Pending.MenuOptions?.Any(q=>q.Index==8&&q.Enabled)!=true)return false;
                                    Do(new ChooseMenuItem(8));
                                    if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel forces||!forces.Ids.Contains(19))return false;
                                    Do(new ChooseMenuItem(Array.IndexOf(forces.Ids.ToArray(),19)));
                                    if(s.Pending.Screen!=ScreenId.SelectTownView||s.Screen.Panel is not SelectListPanel towns||!towns.Ids.Contains(town))return false;
                                    Do(new ChooseMenuItem(Array.IndexOf(towns.Ids.ToArray(),town)));
                                    Console.WriteLine($"CAP65 BAD MOUTH public request #{town} t{w.WorldTick} {s.Pending.Screen}/{s.Pending.MsgId}: {s.Pending.Text}");
                                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.Text?.Contains("埃斯康特")==true&&args.Contains("--cap65-staff-submit")){Yes();return true;}
                                    if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
                                    return false;
                                  }
                                  bool PendingRumor()=>w.SchemeSlots.Any(q=>q.Kind==8&&q.ForceA==w.PlayerForceId&&q.ForceB==19);
                                  if(args.Contains("--cap65-staff-campaign")){
                                    for(int day=0;day<44&&w.Forces[19].CapitalTownId!=98&&s.Pending.Screen==ScreenId.TownSceneView;day++){
                                      var slots=w.SchemeSlots.Where(q=>q.Kind==8&&q.ForceA==w.PlayerForceId&&q.ForceB==19).ToArray();
                                      int rumorTarget=Enumerable.Range(0,w.Towns.Length).Where(city=>EnemyShare(city,19)>0&&city is 65 or 66).OrderByDescending(city=>city==65&&args.Contains("--cap65-staff-early")).ThenByDescending(city=>EnemyShare(city,19)).FirstOrDefault(-1);
                                      if(rumorTarget<0)break;
                                      uint old=w.WorldTick;
                                      if(slots.Length<5)SubmitRumor(rumorTarget);
                                      if(s.Pending.Screen==ScreenId.PlanMenu)Do(new ChooseMenuItem(10));
                                      if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                                      if(s.Pending.Screen!=ScreenId.TownSceneView)break;
                                      if(w.WorldTick==old){
                                        Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)break;
                                        Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
                                        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                        if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
                                      }
                                      if(args.Contains("--cap65-staff-neutral")&&gold.DiplomaticStates[19]!=0)break;
                                      Console.WriteLine($"CAP65 campaign {day}: t{w.WorldTick} #65 {EnemyShare(65,19)} #66 {EnemyShare(66,19)} cap {w.Forces[19].CapitalTownId} war {gold.DiplomaticStates[19]} active {PendingRumor()}");
                                      if(w.WorldTick<=old)break;
                                    }
                                    if(w.Forces[19].CapitalTownId==98&&w.Forces[18].CapitalTownId==98&&s.Pending.Screen==ScreenId.TownSceneView&&ReadyForE88()){
                                      Snapshot("CAP65 rumor genuine both forces dissolved "+Hulls());
                                      Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                                      if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                                      if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                                      var toSail=fleet.ShipInstanceIds.Where(j=>j<100&&w.Ships[j].Durability>0).ToArray();
                                      Do(new EnterFacility(4));
                                      for(int step=0;step<7&&s.Pending.Screen==ScreenId.TavernMenu&&toSail.Any(j=>w.Ships[j].SailorCount<90);step++){
                                        Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                                        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                        Do(new SelectTavernMenu(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                                        for(int confirmation=0;confirmation<8&&s.Pending.Kind==PendingKind.YesNo;confirmation++){
                                          if(s.Pending.MsgId!=99)Console.WriteLine($"CAP65 replenish prompt t{w.WorldTick} {s.Pending.MsgId}: {s.Pending.Text}");
                                          Answer(false);
                                        }
                                        if(s.Pending.Kind==PendingKind.CrewAlloc&&s.Screen.CrewAlloc is {} rCrew&&rCrew.Rows.Count==toSail.Length){
                                          int[] p=new int[toSail.Length];
                                          for(int i0=0;i0<rCrew.Target;i0++){
                                            int fill=Enumerable.Range(0,p.Length).Where(j=>p[j]<rCrew.Rows[j].Capacity).OrderBy(j=>p[j]/(j==0?1.3:1.0)).FirstOrDefault(-1);
                                            if(fill<0)return;p[fill]++;
                                          }
                                          foreach(var action in rCrew.StepsTo(p))Do(action);
                                          Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                                        }
                                      }
                                      if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                                      Snapshot("CAP65 rumor terminal crew ready "+Hulls());
                                      if(s.Pending.Screen!=ScreenId.TownSceneView||toSail.Any(j=>w.Ships[j].SailorCount==0))return;

                                      Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                                      if(s.Pending.Screen!=ScreenId.PierMenu)return;
                                      SailPort(67,"波多韋羅",new[]{(9320,7816),(9464,7752),(10200,7512),(10488,7560),(11120,8896),(11096,8936),(11112,8952)},false,3000);
                                      Snapshot($"CAP65 rumor terminal #67, E88 {s.PlayedEvents.Contains(88)} #198 {Have(198)}");

                                    }
                                    return;
                                  }
                                  if(!SubmitRumor(65))return;
                                  if(args.Contains("--cap65-staff-settle")){
                                    foreach(int next in new[]{66,66})if(!SubmitRumor(next))break;
                                    if(s.Pending.Screen==ScreenId.PlanMenu)Do(new ChooseMenuItem(10));
                                    if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                                    var max=w.SchemeSlots.Where(q=>q.Kind==8&&q.ForceA==w.PlayerForceId&&q.ForceB==19).Select(q=>q.ExpireTick).DefaultIfEmpty(w.WorldTick).Max()+48;
                                    for(int night=0;night<14&&PendingRumor()&&w.WorldTick<max&&s.Pending.Screen==ScreenId.TownSceneView;night++){
                                      Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)break;
                                      Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
                                      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                      if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
                                      Console.WriteLine($"CAP65 BAD MOUTH settlement t{w.WorldTick} pending {PendingRumor()} #65 {EnemyShare(65,19)} #66 {EnemyShare(66,19)} cap {w.Forces[19].CapitalTownId} {s.Pending.Screen}");
                                    }
                                  }
                                  return;
                      }
                      if(args.Contains("--cap65-staff-early")&&w.WorldTick==147249&&Berth(65)&&EnemyShare(65,19)==2&&s.Pending.Screen==ScreenId.TradeMenu){
                        Do(new SelectTradeMenu(3));
                        if(s.Pending.Screen==ScreenId.TownSceneView)RunTownRumors();
                        return;
                      }
                      if(args.Contains("--cap65-rebuild-at-floor")&&w.WorldTick==147249&&Berth(65)&&EnemyShare(65,19)==2&&s.Pending.Screen==ScreenId.TradeMenu){
                        Do(new SelectTradeMenu(3));
                        Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                        if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                        Snapshot("#65 actual repair while enemy2: "+Hulls());
                        if(s.Pending.Screen!=ScreenId.TownSceneView||!Berth(65))return;
                        Do(new EnterFacility(4));
                        for(int day=0;day<8&&s.Pending.Screen==ScreenId.TavernMenu&&Berth(65)&&ids.Sum(j=>(int)w.Ships[j].SailorCount)<490;day++){
                          int old=ids.Sum(j=>(int)w.Ships[j].SailorCount);
                          Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                          Do(new SelectTavernMenu(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                          for(int jj=0;jj<8&&s.Pending.Kind==PendingKind.YesNo;jj++)Answer(false);
                          if(s.Pending.Kind==PendingKind.CrewAlloc&&s.Screen.CrewAlloc is {} ac&&ac.Rows.Count==5){
                            int[] p=new int[5];
                            for(int n=0;n<ac.Target;n++){
                              int best=Enumerable.Range(0,5).Where(j=>p[j]<ac.Rows[j].Capacity).OrderBy(j=>p[j]/(j==0?1.38:1.0)).FirstOrDefault(-1);
                              if(best<0)return;p[best]++;
                            }
                            foreach(var mv in ac.StepsTo(p))Do(mv);
                            Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                          }
                          Snapshot($"#65 real recruit day {day+1} {old}->{ids.Sum(j=>(int)w.Ships[j].SailorCount)}: "+Hulls());
                          if(ids.Sum(j=>(int)w.Ships[j].SailorCount)<=old)break;
                        }
                        if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                        if(s.Pending.Screen!=ScreenId.TownSceneView||!Berth(65))return;
                        Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                        Snapshot($"#65 actual floor berth ready fatigue {fleet.Fatigue}: "+Hulls());
                        if(args.Contains("--cap65-last2")&&s.Pending.Screen==ScreenId.PierMenu&&Berth(65)&&EnemyShare(65,19)==2&&w.WorldTick==147585&&ids.Sum(j=>(int)w.Ships[j].SailorCount)>=550){
                          Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
                          Snapshot("LAST2 real normal launch "+Hulls());
                          if(s.Pending.Screen!=ScreenId.NavalBattleView||s.Screen.NavalBattle is not {} actualView)return;
                          var op=actualView.Ships.Where(x=>x.Side is 2 or 3).ToArray();
                          var player=actualView.Ships.FirstOrDefault(x=>x.Side==0&&x.MobileSlot==0);
                          var c=s.Screen.Ocean?.Chart;
                          double MinD(double x,double y)=>op.Min(q=>Math.Sqrt(Math.Pow(q.FineX-x,2)+Math.Pow(q.FineY-y,2)));
                          var openR=player==null||c==null||op.Length==0?[]:new[]{0,8,16,24,32,40,48,56,64,72,80,88,96}.Where(h=>{
                            double a=h*Math.PI/128;
                            return Enumerable.Range(1,18).All(j=>c.CellClass((int)(player.FineX+4*j*Math.Sin(a))/16,(int)(player.FineY-4*j*Math.Cos(a))/16)!=2)
                              &&MinD(player.FineX+72*Math.Sin(a),player.FineY-72*Math.Cos(a))>MinD(player.FineX,player.FineY)+12;
                          }).ToArray();
                          Console.WriteLine($"LAST2 actual loaded under fire {w.UnderFireTownId}, wet exits {string.Join(",",openR)}, ships {string.Join("|",actualView.Ships.Select(z=>$"{z.Side}:{z.FleetId}/{z.MobileSlot}/{z.Durability}/{z.SailorCount}/{z.FineX:F1},{z.FineY:F1}/h{z.Heading}"))}");
                          if(args.Contains("--cap65-early-proxy"))Console.WriteLine($"CAP65 proxy arena t{w.WorldTick}: {string.Join("|",s.Screen.NavalBattle?.Ships.Select(q=>$"{q.Side}/{q.FleetId}/{q.ShipSlot}")??[])}");
                          if(!args.Contains("--cap65-last2-fight")||op.Length==0||op.Any(x=>x.Side!=2||x.FleetId!=40)||w.UnderFireTownId!=98||openR.Length==0||player is not {Durability:>=88,SailorCount:>=140})return;
                          int n0=s.EventScans.Count;
                          FightIsolated23(foeId:40,leadPolicy:true,dismissAccounting:true);
                          if(args.Contains("--cap65-last2-resume-arc")&&w.WorldTick==147773&&s.Pending.Screen==ScreenId.NavalBattleView&&s.Screen.NavalBattle is {} raised&&
                            raised.Ships.Count(z=>z.Side==0&&z.Durability>=55&&z.SailorCount>=100)==5&&raised.Ships.Where(z=>z.Side is 2 or 3).All(z=>z.FleetId==40))
                            FightIsolated23(foeId:40,leadPolicy:true,dismissAccounting:true);

                        if(args.Contains("--cap65-last2-public-recovery")&&w.WorldTick==148140){
                          bool dueled=false,boarded=false;
                          for(int f=0;f<460;f++){
                            if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
                            if(s.Pending.Kind==PendingKind.EventDialog){Do(new AdvanceDialog());continue;}
                            if(s.Pending.Screen==ScreenId.DuelView&&s.Pending.Kind==PendingKind.Action&&!dueled){
                              dueled=true;Do(new ContinueDuel());Console.WriteLine($"LAST2 recovery forced duel {s.Screen.MeleeResult}");continue;
                            }
                            if(s.Pending.Screen==ScreenId.BoardingView&&s.Pending.Kind==PendingKind.Action&&!boarded){boarded=true;Do(new ContinueBoarding());continue;}
                            if(s.Pending.Screen!=ScreenId.NavalBattleView||s.Pending.Kind!=PendingKind.Action)break;
                            var vv=s.Screen.NavalBattle!;var oo=s.Screen.Ocean!;
                            var anchor=vv.Ships.FirstOrDefault(q=>q.Side==0&&q.MobileSlot==0);
                            var bad=vv.Ships.Where(q=>q.Side is 2 or 3&&q.Durability>0&&q.SailorCount>0&&q.BattleState is not(4 or 5 or 6)).ToArray();
                            if(anchor is null||anchor.Durability==0||anchor.SailorCount==0)break;
                            double DD(double x,double y)=>bad.Length==0?192:bad.Min(q=>Math.Sqrt(Math.Pow(q.FineX-x,2)+Math.Pow(q.FineY-y,2)));
                            var options=Enumerable.Range(0,32).Select(j=>j*8).Where(h=>{
                              var a=h*Math.PI/128;
                              return Enumerable.Range(1,16).All(j=>oo.Chart.CellClass((int)(anchor.FineX+4*j*Math.Sin(a))/16,(int)(anchor.FineY-4*j*Math.Cos(a))/16)!=2);
                            }).ToArray();
                            if(options.Length==0)break;
                            int head=options.MaxBy(h=>{
                              var a=h*Math.PI/128;int turn=Math.Abs(Signed(h-anchor.Heading)),wind=Math.Abs(Signed(oo.WindAngle-h));
                              return DD(anchor.FineX+48*Math.Sin(a),anchor.FineY-48*Math.Cos(a))*3
                                -Math.Max(0,Math.Abs(wind-96)-45)*2.2-turn*.10;
                            });
                            if(f%16==0)Console.WriteLine($"LAST2 recovery f{f} t{w.WorldTick}, own {anchor.Durability}/{anchor.SailorCount}, d{DD(anchor.FineX,anchor.FineY):F1}, h{anchor.Heading}->{head}, wind{oo.WindAngle}/{oo.WindSpeed}");
                            if(oo.Anchored)Do(new ToggleAnchor(false));
                            if(oo.HalfSail)Do(new ToggleHalfSail(false));
                            int tr=Math.Clamp(Signed(oo.WindAngle-anchor.Heading)/2,-48,48)/4*4,sail=Signed(oo.SailAngle);
                            if(tr!=sail)Do(new TurnSail(tr>sail?4:-4));
                            Do(new SailStep(1,Heading:head,BattleFrames:1));
                          }
                        }

                          if(s.Pending.Screen==ScreenId.DuelView&&s.Pending.Kind==PendingKind.Action){
                            Do(new ContinueDuel());for(int j=0;j<100&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                            Console.WriteLine($"LAST2 actual compulsory duel {s.Screen.MeleeResult}");
                            if(s.Pending.Screen==ScreenId.NavalBattleView&&s.Screen.Ocean is {} ov&&s.Pending.Kind==PendingKind.Action)
                              Do(new SailStep(1,Heading:ov.Heading,BattleFrames:1));
                          }
                          if(s.Pending.Screen==ScreenId.BootyCargoView)Do(new CancelBootyCargo());
                          for(int j=0;j<100&&s.Pending.Kind==PendingKind.EventDialog;j++)Do(new AdvanceDialog());
                          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                          bool dead=w.Forces[19].CapitalTownId==98&&!w.Towns.Select((_,id)=>id).Any(id=>EnemyShare(id,19)>0)
                            &&!w.Fleets.Select((_,j)=>j).Any(j=>Active(j));
                          Snapshot("LAST2 actual result "+string.Join("|",s.EventScans.Skip(n0).Where(o=>o.Kind==2).Select(o=>$"{o.W2}/{o.W3}"))+$" dissolved {dead}, holds "+Hulls());

                          if(args.Contains("--cap65-survivors-home")&&!dead&&w.WorldTick==148141&&s.Pending.Screen==ScreenId.OceanSceneView&&s.EventScans.Skip(n0).Any(z=>z.Kind==2&&z.W2==1&&z.W3==72)){
                            var wet=s.Screen.Ocean!.Chart;
                            bool CenterWet(int x,int y){
                              int dx=x-fleet.PosX,dy=y-fleet.PosY,len=Math.Max(1,Math.Max(Math.Abs(dx),Math.Abs(dy))/4);
                              return Enumerable.Range(0,len+1).All(j=>wet.CellClass((fleet.PosX+dx*j/len)/16,(fleet.PosY+dy*j/len)/16)!=2);
                            }
                            if((w.Fleets[40].NavigationFlags&4)!=0&&CenterWet(9448,7696)){
                              SailPort(65,"委拉克路斯",new[]{(9448,7696),(9320,7816),(9304,7832)},true,900);
                              Snapshot("LAST2 real survivor return "+Hulls());
                              if(args.Contains("--cap65-survivor-yard")&&Berth(65)&&s.Pending.Screen==ScreenId.TownSceneView){
                                var left=fleet.ShipInstanceIds.Where(j=>j<100&&w.Ships[j].Durability>0).ToArray();
                                Console.WriteLine($"SURVIVOR current ships {string.Join("|",left.Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}"))} roles gun{rc64.FindFlagshipRolePerson(9)}/survey{rc64.FindFlagshipRolePerson(1)}");
                                Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                                if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                                if(s.Pending.Screen!=ScreenId.TownSceneView||!Berth(65))return;
                                Do(new EnterFacility(4));
                                for(int d0=0;d0<5&&s.Pending.Screen==ScreenId.TavernMenu&&left.Sum(j=>(int)w.Ships[j].SailorCount)<330;d0++){
                                  int old=left.Sum(j=>(int)w.Ships[j].SailorCount);
                                  Do(new SelectTavernMenu(1));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                                  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                  Do(new SelectTavernMenu(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
                                  for(int jj=0;jj<8&&s.Pending.Kind==PendingKind.YesNo;jj++)Answer(false);
                                  if(s.Pending.Kind==PendingKind.CrewAlloc&&s.Screen.CrewAlloc is {} ac&&ac.Rows.Count==left.Length){
                                    int[] p=new int[left.Length];
                                    for(int j=0;j<ac.Target;j++){
                                      int best=Enumerable.Range(0,left.Length).Where(t=>p[t]<ac.Rows[t].Capacity).OrderBy(t=>p[t]/(t==0?1.20:1.0)).FirstOrDefault(-1);
                                      if(best<0)return;p[best]++;
                                    }
                                    foreach(var mv in ac.StepsTo(p))Do(mv);
                                    Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
                                  }
                                  Console.WriteLine($"SURVIVOR recruit t{w.WorldTick}, {old}->{left.Sum(j=>(int)w.Ships[j].SailorCount)}, screen {s.Pending.Screen}, #65 foe {EnemyShare(65,19)}");
                                  if(left.Sum(j=>(int)w.Ships[j].SailorCount)<=old)break;
                                }
                                if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
                                if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                                Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                                if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                                Snapshot("SURVIVOR actual repaired and restored "+Hulls());
                                if(args.Contains("--cap65-bad-mouth")){RunTownRumors();return;}
                                if(args.Contains("--cap65-ceasefire")){
                                  if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                                  uint sent=w.WorldTick;
                                  void Log(string phase)=>Console.WriteLine($"CAP65 CEASEFIRE {phase}: t{w.WorldTick} war{gold.DiplomaticStates[19]} #65 {EnemyShare(65,19)} #66 {EnemyShare(66,19)} {s.Pending.Screen}/{s.Pending.MsgId} menu {string.Join("|",s.Pending.MenuOptions?.Select(q=>$"{q.Index}/{q.Enabled}")??[])}");
                                  int room=Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)6);
                                  Console.WriteLine($"CAP65 room6={room}; room19={Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)19)}");
                                  if(room>=0&&w.FlagshipCabinPersonIds[room]==236){
                                    Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,room));
                                    if(s.Screen.Panel is RecommendPanel cc){
                                      Console.WriteLine("CAP65 diplomacy candidates "+string.Join("|",cc.Candidates.Select(q=>$"{q.PersonId}/{q.Value}")));
                                      int n=Enumerable.Range(0,cc.Candidates.Count).Where(i=>cc.Candidates[i].PersonId!=w.ProtagonistId).OrderByDescending(i=>cc.Candidates[i].Value).FirstOrDefault(-1);
                                      if(n>=0)Do(new PanelOp(PanelOpKind.Pick,n));
                                    }
                                    if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
                                  }
                                  Do(new EnterFacility(5));Log("guild");
                                  if(s.Pending.Screen!=ScreenId.GuildMenu||s.Pending.MenuOptions?.Any(q=>q.Index==2&&q.Enabled)!=true)return;
                                  Do(new SelectGuildMenu(2));Log("letters");
                                  if(s.Pending.Screen!=ScreenId.LetterMenu||s.Pending.MenuOptions?.Any(q=>q.Index==3&&q.Enabled)!=true)return;
                                  Do(new ChooseMenuItem(3));
                                  if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel li||!li.Ids.Contains(19)){Log("no target");return;}
                                  Do(new ChooseMenuItem(Array.IndexOf(li.Ids.ToArray(),19)));Log("confirm "+s.Pending.Text);
                                  if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId==99)return;
                                  Yes();
                                  if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
                                  if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
                                  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                  bool Filed()=>w.SchemeSlots.Any(q=>q.Kind==3&&q.ForceA==w.PlayerForceId&&q.ForceB==19);
                                  Log("submitted "+Filed());
                                  for(int night=0;night<13&&w.WorldTick<sent+624&&gold.DiplomaticStates[19]==2&&Filed()&&s.Pending.Screen==ScreenId.TownSceneView;night++){
                                    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)break;
                                    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
                                    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                                    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
                                    Log("settlement "+Filed()+" "+s.Pending.Text);
                                  }
                                  if(gold.DiplomaticStates[19]==0&&s.Pending.Screen==ScreenId.TownSceneView){
                                    Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                                    if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(2));
                                    Log("departure result");
                                  }
                                  return;
                                }
                                if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                                Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                                if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
                                Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
                                Console.WriteLine("SURVIVOR shipyard true stock (no buy) "+string.Join("|",s.Screen.ShipSelect?.Rows.Select(q=>$"{q.Index}:{q.ShipTypeId}/{q.Name}/{q.PriceText}/{q.Enabled}")??[]));
                                var sc=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
                                var ab=new Uw4.Core.Rules.AbilityRules(sc);var crewS=new Uw4.Core.Rules.CrewRules(sc);var ships=new Uw4.Core.Rules.ShipRules(sc);
                                var y=new Uw4.Core.Rules.ShipyardRules(sc,null!,ab,ships,crewS,null!);
                                Console.WriteLine($"SURVIVOR public town yard economy/military {w.Towns[65].EconomyDev}/{w.Towns[65].MilitaryDev}: "+string.Join("|",y.BuildableSpecs(65,4).Select(z=>$"{z.Id}:{z.Name} basegun{z.BaseCannonId}, rooms{string.Join(",",z.DefaultCabins)}")));
                                Do(new SelectShipSlot(-1));Do(new SelectShipyardBuyMenu(2));Do(new SelectShipyardMenu(3));
                                if(s.Screen.ShipSelect?.Rows.FirstOrDefault(q=>q.Enabled) is {} row){
                                  Do(new SelectShipSlot(row.Index));Do(new OpenCannonSelect());
                                  Console.WriteLine("SURVIVOR public eligible cannons "+string.Join("|",s.Screen.Remodel?.Cannons?.Select(q=>$"{q.CannonId}:{q.Power}:{q.Name}")??[]));
                                }
                              }

                            }
                            return;
                          }
                          if(args.Contains("--cap65-dead-e88")&&dead&&s.Pending.Screen==ScreenId.OceanSceneView){
                            var ch=s.Screen.Ocean!.Chart;
                            bool Wet(int x,int y){
                              int dx=x-fleet.PosX,dy=y-fleet.PosY,nn=Math.Max(1,Math.Max(Math.Abs(dx),Math.Abs(dy))/4);
                              return Enumerable.Range(0,nn+1).All(j=>ch.CellClass((fleet.PosX+dx*j/nn)/16,(fleet.PosY+dy*j/nn)/16)!=2);
                            }
                            if(Wet(9320,7816))SailPort(65,"委拉克路斯",new[]{(9320,7816),(9304,7832)},true,700);
                            else if(Wet(9464,7752))SailPort(65,"委拉克路斯",new[]{(9464,7752),(9320,7816),(9304,7832)},true,850);
                            if(!Berth(65)||s.Pending.Screen!=ScreenId.TownSceneView)return;
                            Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                            if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                            if(s.Pending.Screen!=ScreenId.TownSceneView)return;
                            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
                            if(s.Pending.Screen!=ScreenId.PierMenu)return;
                            SailPort(67,"波多韋羅",new[]{(9320,7816),(9464,7752),(10200,7512),(10488,7560),(11120,8896),(11096,8936),(11112,8952)},false,3000);
                            Snapshot($"LAST2 real E88 berth flag {s.PlayedEvents.Contains(88)} #198 {Have(198)}, holds "+Hulls());
                            if(Berth(67)&&s.Pending.Screen==ScreenId.TownSceneView&&s.PlayedEvents.Contains(88))RunNewWorldProofFromE88Berth(card=>Snapshot($"LAST2 real #198 evidence {card.ItemId}/{card.Hegemony} returned berth "+Hulls()));
                          }

                        }

                      }

                    }

                  }

                }

              }

            }

          }

        }

      }

    }

}

bool TryJamaicaHazardExit()
{
    uint t0=w.WorldTick;
    int watched=s.EventScans.Count, moves=0, still=0;
    double lastX=-1,lastY=-1;
    var v0=s.Screen.NavalBattle;
    var hp0=v0?.Ships.Where(z=>z.Side==0).ToDictionary(z=>z.MobileSlot,z=>(z.Durability,z.SailorCount));
    if(hp0?.Count!=5)return false;
    string stop="bounded outward steering";
    for(;moves<750&&s.Pending.Screen==ScreenId.NavalBattleView;moves++){
      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
      var v=s.Screen.NavalBattle;
      var me=v?.Ships.FirstOrDefault(z=>z.Side==0&&z.MobileSlot==0);
      var foe=v?.Ships.Where(z=>z.Side is 2 or 3).ToArray()??[];
      var o=s.Screen.Ocean;
      if(v==null||me==null||o?.Chart==null||w.UnderFireTownId!=98||foe.Length!=1||foe[0].FleetId!=62||foe[0].ShipSlot!=204||s.Pending.Kind!=PendingKind.Action){stop="unexpected scene/action or enemy";break;}
      var e=foe[0];
      if(me.Durability<65||me.SailorCount<85||v.Ships.Where(z=>z.Side==0).Any(z=>z.BattleState is 4 or 5 or 6||hp0[z.MobileSlot].Durability-z.Durability>=21||hp0[z.MobileSlot].SailorCount-z.SailorCount>=24)){stop="safety reserve reached";break;}
      still=Math.Abs(me.FineX-lastX)<.01&&Math.Abs(me.FineY-lastY)<.01?still+1:0;
      lastX=me.FineX;lastY=me.FineY;
      if(still>=60){stop="no physical progress for 60 battle frames";break;}
      double R(double x,double y)=>Math.Sqrt(Math.Pow(x-e.FineX,2)+Math.Pow(y-e.FineY,2));
      bool Wet(int h,int len){
        double a=h*Math.PI/128;
        for(int i=4;i<=len;i+=4)if(o.Chart.CellClass((int)(me.FineX+i*Math.Sin(a))/16,(int)(me.FineY-i*Math.Cos(a))/16)==2)return false;
        return true;
      }
      var choices=Enumerable.Range(0,32).Select(x=>x*8).Where(h=>Wet(h,60)).ToArray();
      if(choices.Length==0){stop="no 60px wet centerline";break;}
      int dest=choices.MaxBy(h=>{
        double a=h*Math.PI/128, nx=me.FineX+32*Math.Sin(a),ny=me.FineY-32*Math.Cos(a);
        return R(nx,ny)*7-Math.Abs(Signed(h-me.Heading))*.9;
      });
      if(moves%24==0)Console.WriteLine($"JAMAICA HAZARD escape f{moves} t{w.WorldTick}, self{me.FineX:F1}/{me.FineY:F1} HP/crew{me.Durability}/{me.SailorCount}, enemy{e.FineX:F1}/{e.FineY:F1} d{R(me.FineX,me.FineY):F1}, heading {me.Heading}->{dest}, wind{o.WindAngle}/{o.WindSpeed}, stalled{still}");
      bool Send(PlayerAction act){
        var k=s.Submit(act);
        if(!k.Accepted){stop=$"action {act} rejected: {k.Reason}";return false;}
        return true;
      }
      if(o.Anchored&&!Send(new ToggleAnchor(false)))break;
      if(o.HalfSail&&!Send(new ToggleHalfSail(false)))break;
      int trim=Math.Clamp(Signed(o.WindAngle-me.Heading)/2,-48,48)/4*4,cur=Signed(o.SailAngle);
      if(trim!=cur&&!Send(new TurnSail(cur>trim?-4:4)))break;
      if(!Send(new SailStep(1,Heading:dest,BattleFrames:1)))break;
      int j0=0;
      while(s.Pending.Kind==PendingKind.EventDialog&&j0++<350){if(!Send(new AdvanceDialog()))break;}
    }
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    var scans=s.EventScans.Skip(watched).Where(z=>z.Kind==2).ToArray();
    Console.WriteLine($"JAMAICA HAZARD exit actual t{t0}->{w.WorldTick}, {moves} frames, {stop}, {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}, position{fleet.PosX}/{fleet.PosY}, scans "+string.Join("|",scans.Select(q=>$"{q.W2}/{q.W3}")));
    return s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&scans.Any(z=>z.W2 is 2 or 3)&&ReadyForE88();
}

    void RunNewWorldProofFromE88Berth(Action<FoundItemView>? onActualProofAtRefill = null)
    {
        if(!args.Contains("--terminal-newworld-proof"))return;
        Need(onActualProofAtRefill is null || args.Contains("--return-with-true-198"),"explicit opt-in required before attempting a full true-proof return");
        const int port=67, refill=65, proof=198;
        int[] five={192,193,194,196,197};
        bool Docked(int id)=>s.Pending.Screen==ScreenId.TownSceneView&&fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0;
        bool HasE88Flag()=>(w.EventFlags[50/32]&(1u<<(50%32)))!=0;
        bool Visible(int id,int facility)=>(w.Towns[id].FacilityBitmask&(1u<<facility))!=0;
        Need(Docked(port)&&w.Forces[18].CapitalTownId==98&&w.Forces[19].CapitalTownId==98
            &&s.PlayedEvents.Contains(88)&&HasE88Flag()
            &&new[]{18,19}.All(id=>!w.Towns.Select((_,i)=>i).Any(i=>EnemyShare(i,id)>0)&&!w.Fleets.Any(f=>(f.NavigationFlags&1)==0&&f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==id))
            &&five.All(Have)&&Have(187)&&!Have(161)&&!Have(proof),"terminal requires true Porto Velho berth, both forces gone, E88, five proofs and #187");
        Need(Visible(port,8)&&Visible(port,11)&&Visible(port,3),"terminal requires actual inn, gate and pier signs");

        Console.WriteLine($"TERMINAL E88 t{w.WorldTick} at {port}");

        if(!s.PlayedEvents.Contains(159))Do(new EnterFacility(8));
        if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
        if(!s.PlayedEvents.Contains(89)&&Docked(port)){
            Do(new EnterFacility(8));
            if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
        }
        Need(Docked(port)&&s.PlayedEvents.Contains(159)&&s.PlayedEvents.Contains(89)&&!s.PlayedEvents.Contains(90),"true E159 inn and E89 street chain");
        if(!Have(180))Do(new EnterFacility(11));
        Need(Docked(port)&&Have(180)&&Have(187),"gate grants actual #180; completion flag is not required");
        Console.WriteLine($"TERMINAL #180 t{w.WorldTick}, E161 recorded {s.PlayedEvents.Contains(161)}");
        Do(new EnterFacility(3));
        var goal=w.Items[proof];
        Need(Docked(port)&&Have(161)&&!Have(180)&&!Have(187)
            &&(goal.Flags&1)!=0&&(goal.Flags&2)==0,"E263 returned to street with #161 and #198 eligible");
        Need(goal.PosX==9192&&goal.PosY==7192,"live #198 changed location: do not follow unverified coastal route");
        Console.WriteLine($"TERMINAL E263 t{w.WorldTick} #161 held, #198 flags={goal.Flags}, pos={goal.PosX}/{goal.PosY}");

        // Re-entering the pier after E263 is essential: the event did not run PierFlow.
        Hop(refill,"委拉克路斯",new[]{(11096,8936),(10472,7672),(10248,7544),(9320,7816),(9304,7832)},maneuver:true,maxTicks:4700);
        Need(Docked(refill),"terminal requires actual Veracruz supply berth");
        Do(new EnterFacility(3));
        for(int n=0;s.Pending.Kind==PendingKind.YesNo&&n<8;n++){
            Need(s.Pending.MsgId is 54 or 99,"unexpected pier confirmation");
            Answer(s.Pending.MsgId==54);
        }
        Need(s.Pending.Screen==ScreenId.PierMenu,"terminal public refill at Veracruz");
        var active=fleet.ShipInstanceIds.Where(id=>id<100).Select(id=>w.Ships[id]).ToArray();
        Need(active.Length>0&&active.All(h=>h.Water>0&&h.Food>0&&h.SailorCount>0),"per-hull provisions before #198");
        Console.WriteLine($"TERMINAL departure t{w.WorldTick} fatigue {fleet.Fatigue}, stores "+string.Join("|",active.Select(h=>$"{h.Water}/{h.Food}/{h.SailorCount}")));
        Do(new SelectPierMenu(0)); Do(new SelectDepartMenu(0));
        (int X,int Y)[] route=[(9320,7816),(9300,7640),(9264,7480),(9248,7384),(9232,7248),(9220,7192)];
        int leg=0;
        static long Dist2(int x,int y,int a,int b)=>(long)(x-a)*(x-a)+(long)(y-b)*(y-b);
        for(int step=0;step<3500;step++){
            var view=s.Screen.Ocean;
            Need(s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind==PendingKind.Action&&view!=null&&view.Water>0&&view.Food>0,
                $"terminal coastal approach interrupted at {fleet.PosX}/{fleet.PosY}, stores {view?.Water}/{view?.Food}");
            int x=fleet.PosX,y=fleet.PosY;
            if(Dist2(x,y,goal.PosX,goal.PosY)<=30*30){
                uint start=w.WorldTick;
                Do(new OpenExplore());
                int r=s.Screen.Ocean?.Scene?.SearchRadius??0;
                Need(s.Pending.Kind==PendingKind.YesNo&&r>=32&&Dist2(x,y,goal.PosX,goal.PosY)<=(long)r*r,"public search confirmation and live radius");
                for(int i=0;i<proof;i++){
                    var other=w.Items[i];
                    Need((other.Flags&3)!=1||other.PosX<0||other.PosY<0||Dist2(x,y,other.PosX,other.PosY)>(long)r*r,
                        $"eligible lower item #{i} would win this search");
                }
                Need(s.AnswerYesNo(true).Accepted,"accept real proof search");
                FoundItemView? card=null;
                for(int k=0;s.Pending.Kind==PendingKind.EventDialog&&k<180;k++){
                    if(s.Screen.FoundItem is {} found){
                        Need(found.ItemId==proof&&found.Hegemony,"actual #198 Hegemony found card");
                        card=found;
                    }
                    Need(s.Submit(new AdvanceDialog()).Accepted,"advance and close proof card");
                }
                Need(card is {ItemId:198,Hegemony:true}&&Have(proof)&&five.All(Have)&&s.Pending.Screen==ScreenId.OceanSceneView
                    &&s.Pending.Kind==PendingKind.Action&&w.WorldTick==start,"#198 retained after card, no invented award/time");
                Console.WriteLine($"TERMINAL #198 t{w.WorldTick} FoundItem {proof}, live position {x}/{y}, radius {r}, five earlier retained, India #195 {Have(195)}");
                if(onActualProofAtRefill is not null){
                    // Reverse the surveyed coastal geometry; wind, clearance and arrival must be established live.
                    Hop(refill,"委拉克路斯",new[]{(9232,7248),(9248,7384),(9264,7480),(9300,7640),(9320,7816),(9304,7832)},maneuver:true,atSea:true,maxTicks:3500);
                    Need(Docked(refill)&&Have(161)&&Have(proof)&&!Have(180)&&!Have(187)&&five.All(Have),"actual post-search Veracruz berth before Atlantic continuation");
                    onActualProofAtRefill(card!);
                }
                return;
            }
            var p=route[leg];
            if(leg<route.Length-1&&Math.Abs(p.X-x)<=5&&Math.Abs(p.Y-y)<=5)p=route[++leg];
            int heading=(int)Math.Round(Math.Atan2(p.X-x,-(p.Y-y))*128/Math.PI)&255;
            bool turn=Math.Abs(Signed(heading-view!.Heading))>=12;
            if(view.HalfSail!=turn)Do(new ToggleHalfSail(turn));
            int trim=turn?64:Math.Clamp(Signed(view.WindAngle-heading)/2,-40,40)/4*4;
            int sail=Signed(view.SailAngle);
            if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
            Do(new SailStep(1,Heading:heading));
            while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 99 or >=70 and <=76)Answer(false);
        }
        Need(false,"no safe coastal search point before safety bound");
    }


void Docked23Window()
{
    var rival=w.Fleets[23];
    int FleetForce(int i)=>w.Fleets[i].CommanderPersonId<w.Persons.Length?w.Persons[w.Fleets[i].CommanderPersonId].ForceId:26;
    int D(int id)=>Math.Max(Math.Abs(w.Fleets[id].PosX-fleet.PosX),Math.Abs(w.Fleets[id].PosY-fleet.PosY));
    void Trace(string phase)=>Console.WriteLine($"DOCKED23 {phase} t{w.WorldTick} {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}, main {fleet.PosX}/{fleet.PosY} port{fleet.CurrentTownId}/nav{fleet.NavigationFlags}, 23 {rival.PosX}/{rival.PosY} port{rival.CurrentTownId}/nav{rival.NavigationFlags}/mode{rival.ActionOrderMode}→{rival.ActionTargetTownId} d{D(23)}, 38/40 distances {D(38)}/{D(40)}, underfire {w.UnderFireTownId}, #65 {EnemyShare(65,w.PlayerForceId)}/{EnemyShare(65,19)}, #66/#70 {EnemyShare(66,19)}/{EnemyShare(70,19)}, #19 dip {gold.DiplomaticStates[19]}");
    int scan=s.EventScans.Count;
    bool Good()=>EnemyShare(65,w.PlayerForceId)==80&&EnemyShare(65,19)==20&&EnemyShare(66,19)==0&&EnemyShare(70,19)==0&&gold.DiplomaticStates[19]==2&&w.Forces[18].CapitalTownId==98;
    Trace("preflight");
    if(w.WorldTick!=138028||fleet.CurrentTownId!=65||(fleet.NavigationFlags&8)!=0||rival.CurrentTownId!=65||(rival.NavigationFlags&9)!=0||FleetForce(23)!=19||!Good())return;
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 99)Answer(s.Pending.MsgId!=99);
    if(s.Pending.Screen!=ScreenId.PierMenu)return;
    Do(new SelectPierMenu(0));if(s.Pending.Screen!=ScreenId.DepartMenu)return;
    Do(new SelectDepartMenu(0));
    Trace("ordinary launch; zero SailStep");
    if(args.Contains("--cap65-docked23-fight")&&w.WorldTick==138028&&s.Pending.Screen==ScreenId.NavalBattleView&&Good()){
       var v=s.Screen.NavalBattle;
       var friends=v?.Ships.Where(z=>z.Side==0).ToArray()??[];
       var foe=v?.Ships.Where(z=>z.Side is 2 or 3).ToArray()??[];
       var ships=fleet.ShipInstanceIds.Where(i=>i<100).Select(i=>w.Ships[i]).ToArray();
       bool sole=w.UnderFireTownId==98&&foe.Length==2&&foe.All(z=>z.FleetId==23)&&friends.Length==5&&v!.Ships.Count==7;
       bool supplies=ships.Length==5&&ships[0].Durability>=90&&ships[0].SailorCount>=110&&ships.All(z=>z.Durability>=65&&z.SailorCount>=70&&z.Water>=400&&z.Food>=400&&z.CannonId==5);
       double Dist(double rx,double ry,double x,double y)=>Math.Sqrt((rx-x)*(rx-x)+(ry-y)*(ry-y));
       var lead=friends.FirstOrDefault(z=>z.MobileSlot==0);
       double min=lead==null||foe.Length==0?0:foe.Min(z=>Dist(lead.FineX,lead.FineY,z.FineX,z.FineY));
       var chart=s.Screen.Ocean?.Chart;
       bool Ray(int h,int length){
          if(lead==null||chart==null)return false;
          double a=h*Math.PI/128;
          for(int k=6;k<=length;k+=6)if(chart.CellClass((int)(lead.FineX+k*Math.Sin(a))/16,(int)(lead.FineY-k*Math.Cos(a))/16)==2)return false;
          return true;
       }
       var rays=Enumerable.Range(0,32).Select(i=>i*8).Where(h=>Ray(h,72)).ToArray();
       Console.WriteLine($"DOCKED23 AUTO preflight sole {sole}, supply {supplies}, nearest {min:F1}, chart clear 72 {string.Join(",",rays)}, target {w.TargetOrRetreatFleetId} / player {w.PlayerFleetId}, current own/enemy " + string.Join("|",v?.Ships.Select(z=>$"{z.Side}:{z.FleetId}/{z.MobileSlot}:{z.FineX:F0}/{z.FineY:F0}/h{z.Heading}:{z.Durability}/{z.SailorCount}")??[]));
       if(!sole||!supplies||rays.Length==0||lead==null||s.Pending.Kind!=PendingKind.Action)return;
       int scans=s.EventScans.Count, commander=rival.CommanderPersonId;
       FightIsolated23(forceRetreat:min<57);
       Trace("after single automatic engagement");
       var ev=s.EventScans.Skip(scans).Where(z=>z.Kind==2).ToArray();
       Console.WriteLine($"DOCKED23 AUTO true win {ev.Any(z=>z.W2==0&&z.W3==commander)} W2/W3 {string.Join("|",ev.Select(z=>$"{z.W2}/{z.W3}"))} #23 hulls {string.Join(",",rival.ShipInstanceIds.Where(x=>x!=208))}, treasury {w.Forces[19].TreasuryGold}, cap {w.Forces[19].CapitalTownId}");
       foreach(int town in new[]{64,65,66,67,68,70}){var q=w.Towns[town];Console.WriteLine($"DOCKED23 AUTO port {town} discovered {(q.TownFlags&2)!=0}, total {q.ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent)} stock {string.Join("|",q.ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))}");}
       if(args.Contains("--cap65-third-win-first-discovery-market")&&w.WorldTick==138184&&fleet.PosX==9336&&fleet.PosY==7733&&s.Pending.Screen==ScreenId.OceanSceneView&&ev.Any(z=>z.W2==0&&z.W3==commander))Docked23AfterWinMarket();

       return;
    }

    if(s.Pending.Screen!=ScreenId.OceanSceneView||s.Pending.Kind!=PendingKind.Action||!Good()||w.UnderFireTownId!=98||D(38)<192||D(40)<192||
       s.EventScans.Skip(scan).Any(z=>z.Kind==2))return;
    Do(new OpenBattleTargetSelect());
    var entries=s.Screen.BattleTargets??[];
    Trace("public menu opened");
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var e=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,new Uw4.Core.Rules.ShipRules(ctx),23);
    Console.WriteLine($"DOCKED23 public options "+string.Join("|",entries.Select(z=>$"{z.TargetKind}:{z.FleetId}/{z.TargetId}"))+$"; estimate {e?.IsLive}/{e?.Count}/{e?.Hull}/{e?.Crew}");
    if(!Good()||w.UnderFireTownId!=98||entries.Count!=1||entries[0].TargetKind!="npc_fleet"||entries[0].FleetId!=23||e?.IsLive!=true||e.Count!=2)return;
    Do(new SelectBattleTarget(entries[0].TargetKind,entries[0].TargetId));
    Trace("selected no shots");
    var scene=s.Screen.NavalBattle;
    var enemies=scene?.Ships.Where(z=>z.Side is 2 or 3).ToArray()??[];
    Console.WriteLine($"DOCKED23 uniquely loaded {scene!=null&&w.UnderFireTownId==98&&w.TargetOrRetreatFleetId==w.PlayerFleetId&&enemies.Length==2&&enemies.All(z=>z.FleetId==23)}, {string.Join("|",enemies.Select(z=>$"{z.Side}:{z.FleetId}/{z.ShipSlot}/{z.Durability}/{z.SailorCount}"))}; no steering/shots, scans {s.EventScans.Count-scan}");
}

void FightIsolated23(bool forceRetreat=false,int foeId=23,bool leadPolicy=false,bool dismissAccounting=false)
{
    var startView=s.Screen.NavalBattle!;
    var baseline=startView.Ships.Where(q=>q.Side==0).ToDictionary(q=>q.MobileSlot,q=>(q.Durability,q.SailorCount));
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var crew=new Uw4.Core.Rules.CrewRules(ctx);
    var a=new Uw4.Core.Rules.AbilityRules(ctx);
    var flagship=w.Ships[fleet.ShipInstanceIds[0]];
    int skill=a.GetRoleStat(9,6,0), maxRange=(data.Texts.Battle.Cannon(flagship.CannonId)?.BaseRange??0)+(skill<=100?-12:skill<=300?skill/75:skill/30);
    if(baseline.Count!=5||crew.FindFlagshipRolePerson(9)!=21||maxRange<98)return;
    var chart=s.Screen.Ocean?.Chart;
    int seen=s.EventScans.Count,frames=0,escapingFrames=0,lastHit=0,lastEnemyHp=startView.Ships.Where(z=>z.Side is 2 or 3).Sum(z=>z.Durability);
    uint start=w.WorldTick;int targetCommander=w.Fleets[foeId].CommanderPersonId;
    double nearestMin=999;
    bool withdrawing=forceRetreat;
    string cause=forceRetreat?"immediate observed separation too short":"none";
    static double Dist(double a,double b,double x,double y)=>Math.Sqrt((x-a)*(x-a)+(y-b)*(y-b));
    bool Ray(double x,double y,int h,int length){
      if(chart==null)return false;
      double ang=h*Math.PI/128;
      for(int j=6;j<=length;j+=6){
        int ix=(int)Math.Floor((x+j*Math.Sin(ang))/16),iy=(int)Math.Floor((y-j*Math.Cos(ang))/16);
        if(chart.CellClass(ix,iy)==2)return false;
      }
      return true;
    }
    for(;frames<1590;frames++){
      if(dismissAccounting&&s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99&&s.Pending.Text?.Contains("收支報告")==true)Answer(false);
      if(s.Pending.Screen!=ScreenId.NavalBattleView)break;
      var v=s.Screen.NavalBattle!;
      var me=v.Ships.FirstOrDefault(z=>z.Side==0&&z.MobileSlot==0);
      var friends=v.Ships.Where(z=>z.Side==0).ToArray();
      var enemies=v.Ships.Where(z=>z.Side is 2 or 3).ToArray();
      var alive=enemies.Where(z=>z.Durability>0&&z.BattleState is not(4 or 5 or 6)).ToArray();
      if(me==null||alive.Length==0||s.Screen.Ocean is not {} o)break;
      double Near(double x,double y)=>alive.Min(z=>Dist(x,y,z.FineX,z.FineY));
      double r=Near(me.FineX,me.FineY);nearestMin=Math.Min(r,nearestMin);
      var lead=alive.FirstOrDefault(z=>z.FleetId==foeId&&z.MobileSlot%5==0)??alive.MinBy(z=>Dist(me.FineX,me.FineY,z.FineX,z.FineY))!;
      double leaderRange=Dist(me.FineX,me.FineY,lead.FineX,lead.FineY);
      int bearing=(int)Math.Round(Math.Atan2(lead.FineX-me.FineX,me.FineY-lead.FineY)*128/Math.PI)&255;
      int ehp=alive.Sum(z=>z.Durability);
      if(ehp<lastEnemyHp){lastHit=frames;lastEnemyHp=ehp;}
      int ownLostHp=friends.Sum(z=>baseline.TryGetValue(z.MobileSlot,out var b)?Math.Max(0,b.Durability-z.Durability):0);
      int ownLostCrew=friends.Sum(z=>baseline.TryGetValue(z.MobileSlot,out var b)?Math.Max(0,b.SailorCount-z.SailorCount):0);
      var axes=Enumerable.Range(0,32).Select(j=>j*8).ToArray();
      var clearEscape=axes.Where(h=>Ray(me.FineX,me.FineY,h,72)).ToArray();
      if(!withdrawing){
        cause=enemies.Any(z=>z.FleetId!=foeId)||w.UnderFireTownId!=98||gold.DiplomaticStates[19]!=2?"additional participant or wrong battle":
              friends.Length!=5||friends.Any(z=>z.BattleState is 4 or 5 or 6)||ownLostHp>=(foeId==38?45:53)||ownLostCrew>=(foeId==38?54:67)?"fleet reserve":
              me.Durability<=62||me.SailorCount<=80?"flagship reserve":r<57?"nearest below 57":
              (!leadPolicy&&frames>=1020)||frames-lastHit>=(foeId==38?380:450)?"bounded no progress":clearEscape.Length==0?"no charted retreat ray":"none";
        if(cause!="none"){withdrawing=true;Console.WriteLine($"ISOLATED23 switching to normal outward steering f{frames} t{w.WorldTick}, reason {cause}, nearest{r:F1}, lead{leaderRange:F1}, flagship {me.Durability}/{me.SailorCount}, fleet loss {ownLostHp}/{ownLostCrew}");}
      }
      if(withdrawing&&(escapingFrames>=565||me.Durability<48||me.SailorCount<63||clearEscape.Length==0)){
        Console.WriteLine($"ISOLATED23 safety freeze f{frames}, escape frames{escapingFrames}, no result asserted, clear rays{clearEscape.Length}, flagship{me.Durability}/{me.SailorCount}");break;
      }
      double Score(int h){
        double angle=h*Math.PI/128,length=withdrawing?40:25;
        double nx=me.FineX+length*Math.Sin(angle),ny=me.FineY-length*Math.Cos(angle);
        double near=Near(nx,ny),leadd=Dist(nx,ny,lead.FineX,lead.FineY);
        int turn=Math.Abs(Signed(h-me.Heading)),aspect=Math.Abs(Signed(bearing-h));
        if(withdrawing)return near*7-turn*.7;
        if(r<76)return near*7-turn*.8;
        if(leadPolicy)return -Math.Abs(leadd-80)*5-Math.Abs(aspect-64)*1.5-turn*.60-(near<65?120:0);
        return -Math.Abs(leadd-89)*3-Math.Abs(near-84)*4-Math.Abs(aspect-77)*.6-turn*.65-(near<61?80:0);
      }
      var directions=withdrawing?clearEscape:axes.Where(h=>Ray(me.FineX,me.FineY,h,30)).ToArray();
      if(directions.Length==0){Console.WriteLine("ISOLATED23 no clear heading; stop without forcing");break;}
      int heading=directions.MaxBy(Score);
      if(withdrawing)escapingFrames++;
      if(o.Anchored)Do(new ToggleAnchor(false));
      if(o.HalfSail)Do(new ToggleHalfSail(false));
      int trim=Math.Clamp(Signed(o.WindAngle-me.Heading)/2,-48,48)/4*4,sail=Signed(o.SailAngle);
      if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
      if(frames%36==0)Console.WriteLine($"ISOLATED23 ordinary ranged f{frames} t{w.WorldTick}, withdraw{withdrawing}, near{r:F1}, leadD{leaderRange:F1} lead{lead.Durability}/{lead.SailorCount}, heading{me.Heading}->{heading}, own loss{ownLostHp}/{ownLostCrew}, gun range{maxRange}, wind{o.WindAngle}/{o.WindSpeed}, shots{v.Shells.Count}; friendly "+string.Join("|",friends.Select(q=>$"{q.Durability}/{q.SailorCount}"))+"; foe "+string.Join("|",enemies.Select(q=>$"{q.Durability}/{q.SailorCount}")));
      Do(new SailStep(1,Heading:heading,BattleFrames:1));
    }
    var results=s.EventScans.Skip(seen).Where(x=>x.Kind==2).ToArray();
    bool result0=results.Any(x=>x.W2==0&&x.W3==targetCommander);
    Console.WriteLine($"ISOLATED23 RESULT t{start}->{w.WorldTick} frames {frames}, min {nearestMin:F1}, retreat frames {escapingFrames}, reason {cause}, ordinary0 {result0}, {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}, distinct W2/W3 "+string.Join("|",results.Select(q=>$"{q.W2}/{q.W3}")));
}

void SantoSequential19Market()
{
    if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=64||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[19]!=2||w.Forces[18].CapitalTownId!=98||!ReadyForE88())return;
    int F(Uw4.Data.Fleet f)=>f.CommanderPersonId<w.Persons.Length?w.Persons[f.CommanderPersonId].ForceId:26;
    int Total(int i)=>w.Towns[i].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>(int)x.SharePercent);
    bool Gone()=>w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&!w.Fleets.Any(q=>F(q)==18&&(q.NavigationFlags&1)==0);
    var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);var sh=new Uw4.Core.Rules.ShipRules(ctx);
    void Report(string phase){
       foreach(int i in new[]{64,65,66,67,68,70})Console.WriteLine($"SEQUENTIAL19 MARKET {phase} t{w.WorldTick} # {i} known{(w.Towns[i].TownFlags&2)!=0}, total{Total(i)}, facilities{w.Towns[i].FacilityBitmask}, D{w.Towns[i].MilitaryDev}, shares "+string.Join("|",w.Towns[i].ForceShares.Select(q=>$"{q.ForceId}:{q.SharePercent}")));
       foreach(var (q,k) in w.Fleets.Select((q,k)=>(q,k)).Where(z=>F(z.q)==19&&(z.q.NavigationFlags&1)==0)){
           var es=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,sh,k);
           Console.WriteLine($"SEQUENTIAL19 MARKET {phase} t{w.WorldTick} fleet {k} {q.PosX}/{q.PosY} nav{q.NavigationFlags} {q.ActionOrderMode}→{q.ActionTargetTownId}, loaded {es?.IsLive}/{es?.Count}/{es?.Hull}/{es?.Crew}");
       }
    }
    if(!Gone()||EnemyShare(64,w.PlayerForceId)!=20||EnemyShare(64,19)!=80)return;
    Console.WriteLine($"SEQUENTIAL19 MARKET Jamaica actual {SqueezeEnemyAtPort(64,19,4)}, own {EnemyShare(64,w.PlayerForceId)}, rival {EnemyShare(64,19)}, whole #18 gone {Gone()}, proofs {ReadyForE88()}");
    Report("after Jamaica");
    if(!args.Contains("--santo-sequential19-next-vacancy")||EnemyShare(64,w.PlayerForceId)!=100||EnemyShare(64,19)!=0||gold.DiplomaticStates[19]!=2||!Gone())return;
    int target=70;var st=w.TownStatics[target];
    bool Vacant()=>Total(target)<100&&(w.Towns[target].FacilityBitmask&192)!=0&&w.Towns[target].ForceShares.Any(q=>q.ForceId==26);
    bool Far()=>!w.Fleets.Any(q=>F(q)==19&&(q.NavigationFlags&1)==0&&Math.Max(Math.Abs(q.PosX-st.SeaEntryX),Math.Abs(q.PosY-st.SeaEntryY))<500);
    if(!Vacant()||!Far()||EnemyShare(target,w.PlayerForceId)!=0){
        Console.WriteLine($"SEQUENTIAL19 MARKET no next safe known route: #70 vacancy {Vacant()} clearance {Far()}, #67 total {Total(67)}, #68 total {Total(68)}");return;
    }
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    santoEastTip70=true;earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try {Hop(70,"特盧希優",new[]{(11512,8056),(11648,8056),(11648,7856),(11280,7856),(10984,7904),(10504,8000),(10488,8200),(10472,8216)},maneuver:true,maxTicks:1080);}
    catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
    finally{santoEastTip70=false;earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    Report("next arrival");
    Console.WriteLine($"SEQUENTIAL19 MARKET #70 stop UI {s.Pending.Screen}, actual port{fleet.CurrentTownId}/nav{fleet.NavigationFlags} pos {fleet.PosX}/{fleet.PosY}, #18 gone {Gone()}, #19 war {gold.DiplomaticStates[19]}");
    if(!Gone()||gold.DiplomaticStates[19]!=2||fleet.CurrentTownId!=target||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||!Vacant())return;
    Do(new EnterFacility((w.Towns[target].FacilityBitmask&128)!=0?7:6));
    if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(q=>q.Index==0&&q.Enabled)!=true)return;
    Do(new ChooseMenuItem(0));
    if(s.Pending.Kind!=PendingKind.Amount||s.Pending.MaxAmount<=0)return;
    Console.WriteLine($"SEQUENTIAL19 MARKET actual #70 contract offer {s.Pending.MinAmount}/{s.Pending.MaxAmount}");
    Do(new CommercialInvest(s.Pending.MaxAmount));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    if(Gone()&&gold.DiplomaticStates[19]==2&&s.Pending.Screen==ScreenId.TownSceneView&&EnemyShare(target,w.PlayerForceId)>0)
      Console.WriteLine($"SEQUENTIAL19 MARKET #70 commerce {SqueezeEnemyAtPort(70,19,4)}, #18 gone {Gone()}, proofs {ReadyForE88()}");
    Report("settled");
}

void SantoCoverStock()
{
    if(w.WorldTick!=126435||fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||EnemyShare(62,w.PlayerForceId)!=100)return;
    uint t=w.WorldTick, money=gold.TreasuryGold;
    var c=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var a=new Uw4.Core.Rules.AbilityRules(c);var sh=new Uw4.Core.Rules.ShipRules(c);var cr=new Uw4.Core.Rules.CrewRules(c);
    var y=new Uw4.Core.Rules.ShipyardRules(c,null!,a,sh,cr,null!);
    var q=new Uw4.Core.Rules.ProxyFleetRules(c,a,y,new Uw4.Core.Rules.TownQueries(c));
    string Modes()=>string.Join("|",s.Pending.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}:{x.Enabled}")??[]);
    var town=w.Towns[62];
    Console.WriteLine($"SANTO COVER t{t}, actual own {EnemyShare(62,w.PlayerForceId)}, E/M {town.EconomyDev}/{town.MilitaryDev}, facilities {town.FacilityBitmask}, flags {town.TownFlags}, free fleet {q.FreeFleetSlot()}, navigator {cr.FindFlagshipRolePerson(1)}, gunner {cr.FindFlagshipRolePerson(9)}, #24 {q.Leadership(24)} allowed {q.CandidateCommanders().Contains(24)&&y.CaptainRefusalLine(24)==null}; docked {string.Join(",",y.DockedShips(62))}");
    Console.WriteLine("SANTO COVER local build specs "+string.Join("|",y.BuildableSpecs(62,4).Select(x=>$"{x.Id}:{x.Name}"))+"; custom candidates "+string.Join("|",y.BuyCustomCandidates(62).Select(x=>$"{x.ShipId}/type{x.ShipTypeId}/gun{w.Ships[x.ShipId].CannonId}/rooms{w.Ships[x.ShipId].RoomTypes.Count(z=>z==8)}/price{x.Price}/days{y.CalcCustomPrepDays(x.ShipId)}")));
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(false);
    Console.WriteLine($"SANTO COVER actual shipyard {s.Pending.Screen} {Modes()}");
    if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
    Do(new SelectShipyardMenu(0)); Console.WriteLine($"SANTO COVER actual buy options {s.Pending.Screen} {Modes()}");
    if(s.Pending.Screen==ScreenId.ShipyardBuyMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==1&&x.Enabled)==true)
    {
      Do(new SelectShipyardBuyMenu(1));
      Console.WriteLine("SANTO COVER actual custom panel "+string.Join("|",s.Screen.ShipSelect?.Rows.Select(x=>$"{x.Index}/{x.ShipTypeId}/{x.Name}/gun{x.CannonId}/rooms{x.GunRooms}/{x.PriceText}/{x.Enabled}")??[]));
      if(s.Screen.ShipSelect?.Rows.FirstOrDefault(x=>x.Enabled&&x.ShipTypeId==4&&x.CannonId==5&&x.GunRooms>=3) is { } candidate){
         Do(new SelectShipSlot(candidate.Index));
         Console.WriteLine($"SANTO COVER actual public nonpurchase offer {s.Pending.MsgId}: {s.Pending.Text}");
         if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
      }
      if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
      if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
    }
    if(s.Pending.Screen==ScreenId.ShipyardMenu){
      Do(new SelectShipyardMenu(4));Console.WriteLine($"SANTO COVER actual dock {s.Pending.Screen} {Modes()}");
    }
    Need(w.WorldTick==t&&gold.TreasuryGold==money&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&EnemyShare(62,w.PlayerForceId)==100,"reversible Santo peek no purchase/departure");
}

void E88EarlySanto()
{
    int Total(int t)=>w.Towns[t].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>(int)x.SharePercent);
    string Shares(int t)=>string.Join("|",w.Towns[t].ForceShares.Select(x=>$"{x.ForceId}:{x.SharePercent}"));
    void Report(string marker)=>Console.WriteLine($"EARLY E88 Santo {marker} t{w.WorldTick} cap {w.Forces[18].CapitalTownId}: #63 {Total(63)} {Shares(63)}, #62 {Total(62)} {Shares(62)}, mil {w.Towns[62].MilitaryDev}; " +string.Join("|",w.Fleets.Select((f,k)=>(f,k)).Where(x=>x.f.CommanderPersonId<w.Persons.Length&&w.Persons[x.f.CommanderPersonId].ForceId==18&&(x.f.NavigationFlags&1)==0).Select(x=>$"{x.k}@{x.f.PosX}/{x.f.PosY} to {x.f.ActionTargetTownId}"))+"; screen "+s.Pending.Screen);
    Report("preflight");
    if(Total(63)!=100||gold.DiplomaticStates[18]!=2)return;
    if(EnemyShare(62,w.PlayerForceId)==0&&Total(62)==100&&(EnemyShare(62,18)!=100||w.Towns[62].MilitaryDev>2500))return;
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    earlyE88SafeSail=true;
    try{Hop(62,"聖多明尼加",new[]{(12648,7912),(12600,7880),(12424,8008),(12296,7992),(12296,7976)},maneuver:true,maxTicks:1350);}
    finally{earlyE88SafeSail=false;}
    Report("arrival");
    if(s.Pending.Screen==ScreenId.NavalBattleView){
        var active=s.Screen.NavalBattle!.Ships.Where(z=>z.Side is 2 or 3).ToArray();
        Console.WriteLine($"EARLY E88 Santo encounter town {w.UnderFireTownId}, opponents "+string.Join("|",active.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
        if(!args.Contains("--e88-early-santo-port")||w.UnderFireTownId!=62||active.Length!=0)return;
        E88SantoSiege();
        if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(62,w.PlayerForceId)<=0)return;
        if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
        earlyE88SafeSail=true;
        try{Hop(62,"聖多明尼加",new[]{(12296,7992),(12296,7976)},maneuver:true,atSea:true,maxTicks:320);}
        finally{earlyE88SafeSail=false;}
        Report("after city route");
        if(s.Pending.Screen==ScreenId.NavalBattleView){
          var after=s.Screen.NavalBattle!.Ships.Where(x=>x.Side is 2 or 3).ToArray();
          Console.WriteLine("EARLY E88 Santo after-city gate "+string.Join("|",after.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")));
          if(!args.Contains("--e88-early-santo-retreat")||after.Length!=2||after.Any(x=>x.FleetId!=41)||w.UnderFireTownId!=98||!E88Retreat41())return;
          earlyE88SafeSail=true;
          try{
            if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
            Hop(62,"聖多明尼加",new[]{(12296,8064),(12296,7992),(12296,7976)},maneuver:true,atSea:true,maxTicks:800);
          } finally {earlyE88SafeSail=false;}
          Report("retreat berth");
        }
    }
    if(fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
    if(EnemyShare(62,w.PlayerForceId)==0&&Total(62)<100&&w.Towns[62].ForceShares.Any(x=>x.ForceId==26)){
       Do(new EnterFacility(7));
       if(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==0&&x.Enabled)==true){
         Do(new ChooseMenuItem(0));if(s.Pending.Kind==PendingKind.Amount)Do(new CommercialInvest(s.Pending.MaxAmount));
         if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
       }
       if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    }
    if(s.Pending.Screen==ScreenId.TownSceneView)Console.WriteLine($"EARLY E88 Santo actual market: {SqueezeEnemyAtPort(62,18,5)}");
    if(args.Contains("--e88-early-ranged41")&&EnemyShare(62,18)==0)E88Ranged41();
    if(args.Contains("--santo-cover-one")){SantoCoverOne();return;}
    if(args.Contains("--santo-cover-stock")){SantoCoverStock();return;}
    Report("after market");
}

bool E88Retreat41()
{
   uint start=w.WorldTick;int seen=s.EventScans.Count;
   var original=s.Screen.NavalBattle!.Ships.First(x=>x.FleetId==w.PlayerFleetId&&x.MobileSlot==0);
   int savedHulls=fleet.ShipInstanceIds.Count(i=>i<100);
   var chart=s.Screen.Ocean?.Chart;
   for(int n=0;n<1050;n++){
     if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
     if(s.Pending.Screen!=ScreenId.NavalBattleView)break;
     var me=s.Screen.NavalBattle!.Ships.First(q=>q.FleetId==w.PlayerFleetId&&q.MobileSlot==0);
     var foe=s.Screen.NavalBattle!.Ships.Where(q=>q.FleetId==41&&q.Side==2).ToArray();
     if(me.Durability<65||me.SailorCount<80||foe.Length==0)break;
     double D(double x,double y)=>foe.Min(f=>(f.FineX-x)*(f.FineX-x)+(f.FineY-y)*(f.FineY-y));
     int heading=Enumerable.Range(1,12).Select(j=>j*16).OrderByDescending(h=>{
        double a=h*Math.PI/128;int px=(int)(me.FineX+24*Math.Sin(a)),py=(int)(me.FineY-24*Math.Cos(a));
        if(chart?.CellClass(px/16,py/16)==2)return -1e8;
        return D(px,py)-Math.Abs(Signed(h-me.Heading))*65;
     }).First();
     var o=s.Screen.Ocean;
     if(o!=null){
       if(o.Anchored)Do(new ToggleAnchor(false));
       if(o.HalfSail)Do(new ToggleHalfSail(false));
       int t=Math.Clamp(Signed(o.WindAngle-me.Heading)/2,-48,48)/4*4,sail=Signed(o.SailAngle);
       if(t!=sail)Do(new TurnSail(sail>t?-4:4));
     }
     var step=s.Submit(new SailStep(1,Heading:heading,BattleFrames:1));
     Need(step.Accepted,"public escape movement");
     for(int i=0;s.Pending.Kind==PendingKind.EventDialog;i++)Need(i<350&&s.Submit(new AdvanceDialog()).Accepted,"retreat dialogue");
   }
   var scans=s.EventScans.Skip(seen).Where(x=>x.Kind==2).ToArray();
   Console.WriteLine($"EARLY E88 Santo public retreat t{start}->{w.WorldTick} xy {fleet.PosX}/{fleet.PosY}; actual {s.Pending.Screen}, scanned "+string.Join("|",scans.Select(x=>$"{x.W2}/{x.W3}"))+$"; hulls {savedHulls}->{fleet.ShipInstanceIds.Count(i=>i<100)}, flagship {original.Durability}/{original.SailorCount}.");
   return s.Pending.Screen==ScreenId.OceanSceneView&&scans.Any(x=>x.W2==2)&&ReadyForE88();
}
void E88SantoSiege(int town=62,int rival=18,int maxFrames=4200, Func<bool>? scopedGuard=null)
{
    var st=w.TownStatics[town];
    int h=st.IsMajorPort?24:16,cx=st.MapX+h,cy=st.MapY+h;
    int min=w.Towns[town].MilitaryDev, side=0; uint start=w.WorldTick;
    var chart=s.Screen.Ocean?.Chart;
    bool Clear(int x,int y)=>chart?.CellClass(x/16,y/16)!=2;
    for(int tick=0;tick<maxFrames;tick++){
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
        if(s.Pending.Screen!=ScreenId.NavalBattleView)break;
        var view=s.Screen.NavalBattle!;
        if(w.UnderFireTownId!=town||view.Ships.Any(x=>x.Side is 2 or 3))break;
        var own=view.Ships.First(x=>x.FleetId==w.PlayerFleetId&&x.MobileSlot==0);
        if(scopedGuard is not null ? !scopedGuard() : (town is 66 or 70 && (gold.DiplomaticStates[18]!=0||own.Durability<70||own.SailorCount<90||fleet.ShipInstanceIds.Where(i=>i<100).Any(i=>w.Ships[i].Water<100||w.Ships[i].Food<100)))||own.Durability<55||own.SailorCount<65){Console.WriteLine("EARLY E88 Santo stopped below safety reserve");break;}
        double dx=cx-own.FineX,dy=cy-own.FineY,r=Math.Sqrt(dx*dx+dy*dy);
        int b=(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)&255;
        int off=r>89?28:r<52?92:64;
        if(side==0){
            int TurnCost(int sign){int q=(b+sign*off)&255;double theta=q*Math.PI/128;return Math.Abs(Signed(q-own.Heading))+(Clear((int)(own.FineX+18*Math.Sin(theta)),(int)(own.FineY-18*Math.Cos(theta)))?0:260);}
            side=TurnCost(1)<=TurnCost(-1)?1:-1;
        }
        int desired=(b+side*off)&255;
        var ocean=s.Screen.Ocean;
        if(ocean!=null){
           bool hold=r>=49&&r<=88&&Math.Abs(Signed(b-own.Heading)) is >=38 and <=90;
           if(ocean.Anchored!=hold)Do(new ToggleAnchor(hold));
           if(ocean.HalfSail)Do(new ToggleHalfSail(false));
           int trim=Math.Clamp(Signed(ocean.WindAngle-own.Heading)/2,-48,48)/4*4;
           int now=Signed(ocean.SailAngle);if(trim!=now)Do(new TurnSail(now>trim?-4:4));
        }
        if(tick%120==0||w.Towns[town].MilitaryDev!=min){min=w.Towns[town].MilitaryDev;Console.WriteLine($"EARLY E88 Santo siege t{w.WorldTick}, city {min}, ship {own.Durability}/{own.SailorCount}, dist {r:F1}, align {Signed(b-own.Heading)}, shells {view.Shells.Count}");}
        var submit=s.Submit(new SailStep(1,Heading:desired,BattleFrames:1));
        Need(submit.Accepted,"only public city battle frame");
        for(int n=0;s.Pending.Kind==PendingKind.EventDialog;n++)Need(n<350&&s.Submit(new AdvanceDialog()).Accepted,"city battle dialog");
    }
    Console.WriteLine($"EARLY E88 Santo siege actual end t{start}->{w.WorldTick}, screen {s.Pending.Screen}, city strength {w.Towns[town].MilitaryDev}; our share {EnemyShare(town,w.PlayerForceId)}, hostile {EnemyShare(town,rival)}; fleet "+string.Join("|",fleet.ShipInstanceIds.Where(i=>i<100).Select(i=>$"{w.Ships[i].Durability}/{w.Ships[i].SailorCount}"))+"; "+string.Join("|",s.DialogLog.TakeLast(8).Select(x=>x.Text)));
}

// Apply only after the route has produced a real, isolated Merida town encounter.
// No existing runner automatically calls this. The old first-declaration path remains unchanged.
bool TrySequentialMeridaSiege()
{
    const int town=66, rival=19;
    int Force(Uw4.Data.Fleet q)=>q.CommanderPersonId<w.Persons.Length?w.Persons[q.CommanderPersonId].ForceId:26;
    bool MeridaBattle()=>s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==town;
    bool NoLoadedEnemy()=>s.Screen.NavalBattle is {} nv&&nv.Ships.All(q=>q.Side is not (2 or 3));
    bool Isolated()=>MeridaBattle()&&NoLoadedEnemy()&&w.Forces[18].CapitalTownId==98
        &&!w.Towns.Select((_,id)=>id).Any(id=>EnemyShare(id,18)>0)
        &&!w.Fleets.Any(q=>Force(q)==18&&(q.NavigationFlags&1)==0)
        &&gold.DiplomaticStates[rival]==2&&ReadyForE88()&&EnemyShare(70,w.PlayerForceId)==90&&EnemyShare(70,rival)==0;
    var ids=fleet.ShipInstanceIds.Where(id=>id<100).ToArray();
    BattleShipView? Flag()=>s.Screen.NavalBattle?.Ships.FirstOrDefault(q=>q.FleetId==w.PlayerFleetId&&q.MobileSlot==0);
    bool Stocked()=>ids.Length==5&&ids.All(id=>w.Ships[id].Water>100&&w.Ships[id].Food>100)
        &&ids.SequenceEqual(fleet.ShipInstanceIds.Where(id=>id<100));
    if(!Isolated()||!Stocked()||EnemyShare(town,rival)!=100||EnemyShare(town,w.PlayerForceId)!=0
        ||Flag() is not {Durability:>=90,SailorCount:>=111}||ids.Any(id=>w.Ships[id].CannonId!=5))
        return false;
    uint start=w.WorldTick;
    bool Continue()=>Isolated()&&Stocked()&&Flag() is {Durability:>=70,SailorCount:>=90}
        &&w.WorldTick-start<1100;
    E88SantoSiege(town,rival,3400,Continue);
    if(!MeridaBattle())
    {
        bool awarded=EnemyShare(town,w.PlayerForceId)>0&&EnemyShare(town,rival)<100&&ReadyForE88();
        Console.WriteLine($"MERIDA isolated siege completed t{start}->{w.WorldTick}, public foothold {awarded}, actual result {s.Pending.Screen}");
        return awarded;
    }
    if(!NoLoadedEnemy())
    {
        Console.WriteLine("MERIDA bounded siege stopped: other fleet actually loaded; no further automatic battle frames.");
        return false;
    }
    // North escape is checked at the actual location, never assumed. Only normal steering
    // can cross the siege field boundary. No additional fighting if a ship loads.
    var chart=s.Screen.Ocean?.Chart;
    const int ex=10152, ey=7384;
    bool NorthRay(double x,double y)
    {
        if(chart==null)return false;
        int steps=Math.Max(1,(int)Math.Ceiling(Math.Max(Math.Abs(ex-x),Math.Abs(ey-y))/4));
        for(int j=0;j<=steps;j++)
            if(chart.CellClass((int)(x+(ex-x)*j/steps)/16,(int)(y+(ey-y)*j/steps)/16)!=0)return false;
        return true;
    }
    for(int n=0;n<720&&MeridaBattle()&&NoLoadedEnemy();n++)
    {
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
        var own=Flag();
        if(own is null||s.Screen.Ocean is not {} o||!NorthRay(own.FineX,own.FineY)||s.Pending.Kind!=PendingKind.Action)break;
        int heading=(int)Math.Round(Math.Atan2(ex-own.FineX,own.FineY-ey)*128/Math.PI)&255;
        if(o.Anchored)Need(s.Submit(new ToggleAnchor(false)).Accepted,"public Merida break-off unanchor");
        if(o.HalfSail)Need(s.Submit(new ToggleHalfSail(false)).Accepted,"public Merida break-off full sail");
        int trim=Math.Clamp(Signed(o.WindAngle-own.Heading)/2,-48,48)/4*4, now=Signed(o.SailAngle);
        if(now!=trim)Need(s.Submit(new TurnSail(now>trim?-4:4)).Accepted,"public Merida break-off trim");
        Need(s.Submit(new SailStep(1,Heading:heading,BattleFrames:1)).Accepted,"public Merida outward steering");
        for(int j=0;s.Pending.Kind==PendingKind.EventDialog;j++)Need(j<350&&s.Submit(new AdvanceDialog()).Accepted,"public Merida withdrawal dialogue");
    }
    Console.WriteLine($"MERIDA bounded siege stopped t{start}->{w.WorldTick}; true UI {s.Pending.Screen}, no foothold asserted");
    return false;
}

void E88Ranged41()
{
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=62||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0)return;
    Do(new EnterFacility(8));
    if(s.Pending.Screen==ScreenId.InnMenu){
      Do(new SelectInnMenu(1));if(s.Pending.Screen==ScreenId.InnDaysMenu)Do(new SelectInnDaysMenu(1));
      while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 99 or >=1375 and <=1399)Answer(s.Pending.MsgId!=99);
      if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
    }
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    var ctx=new Uw4.Core.Rules.RuleContext(s.World,data.Texts,null!,GameOptions.Original);
    var crew=new Uw4.Core.Rules.CrewRules(ctx);var ab=new Uw4.Core.Rules.AbilityRules(ctx);
    var own=w.Ships[fleet.ShipInstanceIds[0]];
    if(crew.FindFlagshipRolePerson(9)==236){
      int cabin=Array.IndexOf(own.RoomTypes.ToArray(),(byte)8);
      if(cabin>=0){
        Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,cabin));
        if(s.Screen.Panel is RecommendPanel rows){
          int slot=Enumerable.Range(0,rows.Candidates.Count).Where(k=>rows.Candidates[k].PersonId!=w.ProtagonistId&&rows.Candidates[k].PersonId!=crew.FindFlagshipRolePerson(1))
            .OrderByDescending(k=>rows.Candidates[k].Value).DefaultIfEmpty(-1).First();
          if(slot>=0)Do(new PanelOp(PanelOpKind.Pick,slot));
        }
        if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
      }
    }
    int gunner=crew.FindFlagshipRolePerson(9),navigator=crew.FindFlagshipRolePerson(1),gunSkill=ab.GetRoleStat(9,6,0);
    int basic=data.Texts.Battle.Cannon(own.CannonId)?.BaseRange??0;
    int maxRange=basic+(gunSkill<=100?-12:gunSkill<=300?gunSkill/75:gunSkill/30);
    Do(new EnterFacility(3));
    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
    Console.WriteLine($"EARLY #41 ranged prep t{w.WorldTick}: navigator {navigator}, gunner {gunner}, effective {gunSkill}, gun {own.CannonId} range {basic}->{maxRange}, fatigue {fleet.Fatigue}, "+string.Join("|",fleet.ShipInstanceIds.Where(x=>x<100).Select(i=>{var sh=w.Ships[i];return $"{sh.Durability}/{sh.SailorCount}/{sh.Water}/{sh.Food}";})));
    if(s.Pending.Screen!=ScreenId.PierMenu||gunner==236||navigator==236||maxRange<95||fleet.ShipInstanceIds.Count(i=>i<100)!=5||own.Water<400||own.Food<400)return;
    earlyE88SafeSail=true;earlySelect41=true;
    try{Hop(63,"聖約翰",new[]{(12296,7992),(12424,8008),(12600,7880),(12648,7912),(12664,7928)},maneuver:true,fromPier:true,maxTicks:850);}
    finally{earlyE88SafeSail=false;earlySelect41=false;}
    Console.WriteLine($"EARLY #41 ranged approach t{w.WorldTick} at {fleet.PosX}/{fleet.PosY}, {s.Pending.Screen}, #41 {w.Fleets[41].PosX}/{w.Fleets[41].PosY}, #22 {w.Fleets[22].PosX}/{w.Fleets[22].PosY}");
    if(s.Pending.Screen!=ScreenId.NavalBattleView||w.UnderFireTownId!=98)return;
    var group=s.Screen.NavalBattle!.Ships.Where(q=>q.Side is 2 or 3).ToArray();
    if(group.Length!=2||group.Any(x=>x.FleetId!=41))return;
    int e0=group.Sum(x=>x.Durability), hp0=own.Durability, c0=own.SailorCount, seen=s.EventScans.Count, hav0=EnemyShare(61,18);uint tick=w.WorldTick;
    var chart=s.Screen.Ocean?.Chart;
    int broad=0,fired=0,lastReload=-1,frames=0;double min=1e5;string stop="timebox";
    int horizon=args.Contains("--e88-early-ranged41-finish")?1080:540;
    for(;frames<horizon&&s.Pending.Screen==ScreenId.NavalBattleView;frames++){
       var v=s.Screen.NavalBattle!;var me=v.Ships.First(x=>x.FleetId==w.PlayerFleetId&&x.MobileSlot==0);
       var alive=v.Ships.Where(q=>q.FleetId==41&&q.Durability>0&&q.BattleState is not(4 or 5 or 6)).ToArray();
       if(alive.Length==0)break;
       var nearest=alive.MinBy(q=>(q.FineX-me.FineX)*(q.FineX-me.FineX)+(q.FineY-me.FineY)*(q.FineY-me.FineY))!;
       double dx=nearest.FineX-me.FineX,dy=nearest.FineY-me.FineY,r=Math.Sqrt(dx*dx+dy*dy);
       min=Math.Min(r,min);
       int b=(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)&255;
       if(r<48||me.Durability<80||me.SailorCount<85){stop="reserve/close-range guard";break;}
       bool aligned=Math.Abs(Signed(b-me.Heading)) is >=32 and <=112;
       if(r<=maxRange&&aligned)broad++;
       int reload=w.BattleGuns[0].ReloadCounter;
       if(lastReload>reload)fired++;
       lastReload=reload;
       int steer=Enumerable.Range(0,32).Select(x=>x*8).MaxBy(h=>{
          double theta=h*Math.PI/128,nx=me.FineX+25*Math.Sin(theta),ny=me.FineY-25*Math.Cos(theta);
          if(chart?.CellClass((int)nx/16,(int)ny/16)==2)return -1e6;
          double near=alive.Min(z=>Math.Sqrt(Math.Pow(z.FineX-nx,2)+Math.Pow(z.FineY-ny,2)));
          int turn=Math.Abs(Signed(h-me.Heading)),aspect=Math.Abs(Signed(b-h));
          return r<75?near*6-turn*.9:r>maxRange+12?(-Math.Abs(near-86)*4-turn*.55):-Math.Abs(near-88)*6-Math.Abs(aspect-78)*.5-turn*.60;
       });
       var o=s.Screen.Ocean;
       if(o!=null){
          if(o.Anchored)Do(new ToggleAnchor(false));
          if(o.HalfSail)Do(new ToggleHalfSail(false));
          int trim=Math.Clamp(Signed(o.WindAngle-me.Heading)/2,-48,48)/4*4,sail=Signed(o.SailAngle);
          if(trim!=sail)Do(new TurnSail(sail>trim?-4:4));
       }
       if(frames%45==0)Console.WriteLine($"EARLY #41 ranged f{frames} t{w.WorldTick}, r {r:F1}, heading {me.Heading}->{steer}, usable frames {broad}, reload resets {fired}, self {me.Durability}/{me.SailorCount}, foeHP {alive.Sum(q=>q.Durability)}");
       var a=s.Submit(new SailStep(1,Heading:steer,BattleFrames:1));Need(a.Accepted,"ranged public frame");
       for(int m=0;s.Pending.Kind==PendingKind.EventDialog;m++)Need(m<350&&s.Submit(new AdvanceDialog()).Accepted,"ranged dialog");
    }
    Console.WriteLine($"EARLY #41 ranged RESULT t{tick}->{w.WorldTick}, {stop}, frames {frames}, min {min:F1}, effective window {broad}, reload resets {fired}, own {hp0}/{c0}, foe initial {e0}, screen {s.Pending.Screen}, new scans "+string.Join("|",s.EventScans.Skip(seen).Where(x=>x.Kind==2).Select(x=>$"{x.W2}/{x.W3}"))+$"; Havana #18 {hav0}->{EnemyShare(61,18)}; #62 now {EnemyShare(62,18)}, #63 now {EnemyShare(63,18)}, capital #18 {w.Forces[18].CapitalTownId}; final "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(x=>$"{x.FleetId}:{x.Durability}/{x.SailorCount}")??[]));
    if(s.Pending.Screen==ScreenId.OceanSceneView&&s.EventScans.Skip(seen).Any(x=>x.Kind==2&&x.W2==0)&&EnemyShare(61,18)<100){
      if(args.Contains("--e88-san-juan-before-havana"))E88SanJuanBeforeHavana();
      else if(args.Contains("--e88-early-ranged41-havana"))E88OpenHavana();
    }

}
void E88SanJuanBeforeHavana()
{
    string Shares(int id)=>string.Join("|",w.Towns[id].ForceShares.Where(q=>q.ForceId!=26&&q.SharePercent>0).Select(q=>$"{q.ForceId}:{q.SharePercent}"));
    int Total(int id)=>w.Towns[id].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent);
    var en=w.Fleets[22];var p=w.TownStatics[63];
    int Dist(int x,int y)=>Math.Max(Math.Abs(en.PosX-x),Math.Abs(en.PosY-y));
    void Report(string phase)=>Console.WriteLine($"EARLY E88 SJ-before {phase} t{w.WorldTick} pos {fleet.PosX}/{fleet.PosY} #22 {en.PosX}/{en.PosY} nav {en.NavigationFlags} order {en.ActionOrderMode}/{en.ActionTargetTownId}; #41 nav {w.Fleets[41].NavigationFlags}; shares 61 {Shares(61)}({Total(61)})/62 {Shares(62)}({Total(62)})/63 {Shares(63)}({Total(63)})/64 {Shares(64)}({Total(64)}) screen {s.Pending.Screen}");
    Report("post-victory");
    if(Dist(p.SeaEntryX,p.SeaEntryY)<230||Dist(fleet.PosX,fleet.PosY)<230||EnemyShare(63,w.PlayerForceId)==0||gold.DiplomaticStates[19]!=0)return;
    if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
    earlyE88SafeSail=true;earlySanJuanWindow=true;
    try{Hop(63,"聖約翰",new[]{(12712,7816),(12696,7864),(12672,7912),(12664,7928)},maneuver:true,atSea:true,maxTicks:250);}
    finally{earlyE88SafeSail=false;earlySanJuanWindow=false;}
    Report("berth");
    if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0)return;
    Console.WriteLine($"EARLY E88 SJ-before real market {SqueezeEnemyAtPort(63,18,2)}");
    Report("after market");
    if(!args.Contains("--e88-sj-first-then-havana")||EnemyShare(63,18)!=0||Total(63)!=100||EnemyShare(61,18)!=98||Total(61)!=98)return;
    // Sea route to existing Havana vacancy. Abort before selecting any encountered fleet.
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    if(s.Pending.Screen!=ScreenId.TownSceneView)return;
    Do(new EnterFacility(3));
    while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
    if(s.Pending.Screen!=ScreenId.PierMenu)return;
    earlyE88SafeSail=true;earlySanJuanWindow=true;earlyHavanaVacancy=true;
    try{Hop(61,"哈瓦那",new[]{(12696,7864),(12712,7816),(11464,7416),(11080,7384),(10872,7400),(10856,7416)},maneuver:true,fromPier:true,maxTicks:1900);}
    finally{earlyE88SafeSail=false;earlySanJuanWindow=false;earlyHavanaVacancy=false;}
    Report("Havana arrival");
    if(s.Pending.Screen==ScreenId.TownSceneView&&fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0)E88OpenHavana();
}
void E88OpenHavana()
{
    int Total()=>w.Towns[61].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent);
    string Shares()=>string.Join("|",w.Towns[61].ForceShares.Select(q=>$"{q.ForceId}:{q.SharePercent}"));
    int Active()=>w.Fleets.Count(f=>f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==18&&(f.NavigationFlags&1)==0);
    Console.WriteLine($"EARLY E88 Havana opening sea state t{w.WorldTick}, xy {fleet.PosX}/{fleet.PosY}, town {Total()} {Shares()}, floor {Active()}, real cap {w.Forces[18].CapitalTownId}, #41 nav {w.Fleets[41].NavigationFlags}");
    if(Total()>=100||gold.DiplomaticStates[19]!=0||gold.DiplomaticStates[18]!=2)return;
    if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0){
    if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
    earlyE88SafeSail=true;earlyHavanaVacancy=true;
    try {Hop(61,"哈瓦那",new[]{(11464,7416),(11080,7384),(10872,7400),(10856,7416)},maneuver:true,atSea:true,maxTicks:2000);}
    finally {earlyE88SafeSail=false;earlyHavanaVacancy=false;}
    }
    Console.WriteLine($"EARLY E88 Havana opening actual arrival t{w.WorldTick}, xy {fleet.PosX}/{fleet.PosY}, {s.Pending.Screen}, berth {fleet.CurrentTownId}/{fleet.NavigationFlags}, town {Total()} {Shares()}, floor {Active()}, real cap {w.Forces[18].CapitalTownId}");
    if(fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
    if(EnemyShare(61,w.PlayerForceId)==0&&Total()<100&&w.Towns[61].ForceShares.Any(q=>q.ForceId==26)){
       Do(new EnterFacility(7));
       if(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions?.Any(q=>q.Index==0&&q.Enabled)==true){
          Do(new ChooseMenuItem(0));
          if(s.Pending.Kind==PendingKind.Amount)Do(new CommercialInvest(s.Pending.MaxAmount));
          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
       }
       if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
    }
    Console.WriteLine($"EARLY E88 Havana signed t{w.WorldTick}, shares {Shares()}, floor {Active()}, cap {w.Forces[18].CapitalTownId}");
    if(s.Pending.Screen==ScreenId.TownSceneView&&EnemyShare(61,w.PlayerForceId)>0)
       Console.WriteLine($"EARLY E88 Havana actual market {SqueezeEnemyAtPort(61,18,5)}, final {Shares()}, record cap {w.Forces[18].CapitalTownId}, proof {ReadyForE88()}");
    if(args.Contains("--late-cover-havana"))LateCoverHavana();

}


void LateCoverHavana()
{
    if(w.WorldTick!=128793||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0)return;
    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
    if(s.Pending.Screen!=ScreenId.TownSceneView||EnemyShare(61,w.PlayerForceId)!=99||!ReadyForE88())return;
    var c=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
    var a=new Uw4.Core.Rules.AbilityRules(c);var sh=new Uw4.Core.Rules.ShipRules(c);var cr=new Uw4.Core.Rules.CrewRules(c);
    var y=new Uw4.Core.Rules.ShipyardRules(c,null!,a,sh,cr,null!);
    var q=new Uw4.Core.Rules.ProxyFleetRules(c,a,y,new Uw4.Core.Rules.TownQueries(c));
    uint t=w.WorldTick;
    var candidates=q.CandidateCommanders();
    string Modes()=>string.Join("|",s.Pending.MenuOptions?.Select(o=>$"{o.Index}:{o.Text}:{o.Enabled}")??[]);
    var iv=w.Fleets[68];
    Console.WriteLine($"LOCAL COVER exact t{t}, E/M={w.Towns[61].EconomyDev}/{w.Towns[61].MilitaryDev}, docked {string.Join(",",y.DockedShips(61))}, free proxy {q.FreeFleetSlot()}, canForm {q.CanForm(61)}, deposit {q.CanAffordDeposit}, eligible by Core: "+string.Join("|",candidates.Select(i=>$"{i}/{q.Leadership(i)}/refusal={y.CaptainRefusalLine(i)}")));
    Console.WriteLine("LOCAL COVER current people: "+string.Join("|",Enumerable.Range(0,w.Persons.Length).Where(i=>w.Persons[i].ForceId==w.PlayerForceId && i<39).Select(i=>$"{i}/{q.Leadership(i)}/refusal={y.CaptainRefusalLine(i)}")));
    Console.WriteLine($"LOCAL COVER Ivan actual {iv.CommanderPersonId}, loc {iv.PosX}/{iv.PosY} town {iv.CurrentTownId} nav {iv.NavigationFlags} order {iv.ActionOrderMode}->{iv.ActionTargetTownId}, ships "+string.Join("|",iv.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}")));
    Console.WriteLine("LOCAL COVER buildable current: "+string.Join("|",y.BuildableSpecs(63,4).Select(spec=>$"{spec.Id}:{spec.Name}:gun{spec.BaseCannonId}:rooms{spec.DefaultCabins.Count(x=>x==8)}")));
    Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(false);
    Console.WriteLine($"LOCAL COVER shipyard t{w.WorldTick} {s.Pending.Screen} {Modes()}");

    if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
    Console.WriteLine($"LOCAL COVER roles current helm={cr.FindFlagshipRolePerson(5)} gunner={cr.FindFlagshipRolePerson(9)} navigator={cr.FindFlagshipRolePerson(1)}; #24 appointed in "+string.Join(",",w.FlagshipCabinPersonIds.Select((p,k)=>(p,k)).Where(x=>x.p==24).Select(x=>x.k)));
    Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
    Console.WriteLine("LOCAL COVER public purchases: "+string.Join("|",s.Screen.ShipSelect?.Rows.Select(x=>$"{x.Index}/{x.ShipTypeId}/{x.Name}/{x.PriceText}/{x.Enabled}")??[]));
    Need(w.WorldTick==t&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0,"in-place reversible support inspection");
    if(!args.Contains("--late-cover-form"))return;
    if(!candidates.Contains(24)||y.CaptainRefusalLine(24)!=null||q.FreeFleetSlot()!=63||!q.CanAffordDeposit||fleet.ShipInstanceIds.Count(x=>x<100)!=5
       ||!s.Screen.ShipSelect!.Rows.Any(x=>x.Enabled&&x.ShipTypeId==6)||gold.TreasuryGold<1000000)return;
    Do(new SelectShipSlot(-1));Do(new SelectShipyardBuyMenu(2));
    Do(new SelectShipyardMenu(3));Do(new SelectShipSlot(0));Do(new OpenCannonSelect());
    Console.WriteLine("LOCAL COVER public cannon upgrade options: "+string.Join("|",s.Screen.Remodel?.Cannons?.Select(x=>$"{x.CannonId}/{x.Power}/{x.Name}")??[]));
    bool can5=s.Screen.Remodel?.Cannons?.Any(x=>x.CannonId==5)==true;
    Do(new CancelCannonSelect());Do(new CancelRemodel());Do(new SelectShipSlot(-1));
    if(!can5||s.Pending.Screen!=ScreenId.ShipyardMenu)return;
    Do(new SelectShipyardMenu(4));
    if(s.Pending.Screen!=ScreenId.DockMenu){Console.WriteLine("LOCAL COVER dock inaccessible, no purchase");return;}
    Do(new SelectDockMenu(6));
    var beforeShips=y.DockedShips(61).ToArray();uint treasury=gold.TreasuryGold;
    for(int k=0;k<3;k++){
       Do(new SelectShipyardMenu(0));Do(new SelectShipyardBuyMenu(0));
       int selected=s.Screen.ShipSelect!.Rows.Single(x=>x.Enabled&&x.ShipTypeId==6).Index;
       Do(new SelectShipSlot(selected));Yes();Do(new ConfirmShipName($"哈瓦那支援{k+1}"));
       for(int z=0;z<4&&s.Pending.Kind==PendingKind.YesNo;z++)Answer(s.Pending.MsgId!=99);
       if(s.Pending.Screen==ScreenId.ShipyardBuyMenu)Do(new SelectShipyardBuyMenu(2));
    }
    var added=y.DockedShips(61).Except(beforeShips).ToArray();
    Need(added.Length==3&&fleet.ShipInstanceIds.Count(x=>x<100)==5,"three purchases landed in dock without replacing main");
    uint prep=w.WorldTick;
    Do(new SelectShipyardMenu(3));
    foreach(int id in added){
      var row=s.Screen.ShipSelect!.Rows.Single(x=>x.Name==w.Ships[id].Name);
      Do(new SelectShipSlot(row.Index));
      for(int k=0;k<5&&s.Screen.Remodel!.Rooms[18]!=8;k++)Do(new RemodelAction(18));
      Need(s.Screen.Remodel!.Rooms[18]==8&&s.Screen.Remodel.Rooms.Count(k=>k==8)==3,"type6 gunroom refit");
      Do(new OpenCannonSelect());Do(new SelectCannon(5));
      var rem=s.Screen.Remodel!;
      Console.WriteLine($"LOCAL COVER refit proposal ship {id} cannon {rem.CannonId} guns {rem.Rooms.Count(x=>x==8)} cost {rem.Cost} days {rem.Days}");
      Need(rem.Days<=3&&rem.Cost>=0,"three-day bounded upgrade");
      Do(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
    }
    Do(new SelectShipSlot(-1));
    Need(added.All(j=>w.Ships[j].RoomTypes.Count(x=>x==8)==3&&w.Ships[j].CannonId==5)&&w.WorldTick-prep<=432,"three real armed docked hulls");
    Do(new SelectShipyardMenu(4));Console.WriteLine($"LOCAL COVER formation dock {s.Pending.Screen} {Modes()}");
    if(s.Pending.Screen!=ScreenId.DockMenu||s.Pending.MenuOptions?.Any(x=>x.Index==3&&x.Enabled)!=true)return;
    Do(new SelectDockMenu(3));
    if(s.Pending.Kind!=PendingKind.Person||s.Pending.PersonChoices?.Contains(24)!=true)return;
    Do(new SelectPerson(24));if(s.Pending.Kind==PendingKind.YesNo)Yes();
    Need(s.Screen.DockShipSwap!=null,"public formation dock swap");
    foreach(int ship in added){
      var v=s.Screen.DockShipSwap!;
      Do(new DockShipSwapOp("dock_to_fleet",v.DockSlots.Single(x=>x.ShipId==ship).Slot));
    }
    Do(new ConfirmDockShipSwap());if(s.Pending.Kind==PendingKind.YesNo)Yes();
    Need(s.Pending.Screen==ScreenId.ProxyOrderMenu,"public formation orders");
    Do(new ChooseMenuItem(2));Do(new SelectProxyTown(61));
    if(s.Pending.Screen==ScreenId.DockMenu)Do(new SelectDockMenu(6));
    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
    var formed=w.Fleets[63];
    void CheckFleet(string mark)=>Console.WriteLine($"LOCAL COVER {mark} t{w.WorldTick}, leader {formed.CommanderPersonId}, navy {formed.NavigationFlags}, order {formed.ActionOrderMode}->{formed.ActionTargetTownId}, berth {formed.CurrentTownId}, cash spent {treasury-gold.TreasuryGold}, ships "+string.Join("|",formed.ShipInstanceIds.Where(j=>j<100).Select(j=>$"{j}:{w.Ships[j].Durability}/{w.Ships[j].SailorCount}(min {sh.RequiredCrew(w.Ships[j])})/{w.Ships[j].Water}/{w.Ships[j].Food}/gun{w.Ships[j].CannonId}")));
    CheckFleet("formed");
    Need(formed.CommanderPersonId==24&&formed.CurrentTownId==61&&(formed.NavigationFlags&9)==0&&formed.ActionOrderMode==3&&formed.ActionTargetTownId==61,"real three-ship support stayed port");
    if(s.Pending.Screen==ScreenId.TownSceneView){
      Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,15));
      if(s.Screen.Panel is RecommendPanel rr){
        Console.WriteLine("LOCAL COVER navigator replacements "+string.Join("|",rr.Candidates.Select(z=>$"{z.PersonId}/{z.Value}")));
        int pick=Enumerable.Range(0,rr.Candidates.Count).Where(k=>rr.Candidates[k].PersonId is not (5 or 21 or 24)).OrderByDescending(k=>rr.Candidates[k].Value).DefaultIfEmpty(-1).First();
        if(pick>=0)Do(new PanelOp(PanelOpKind.Pick,pick));
      }
      if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
    }
    Console.WriteLine($"LOCAL COVER officers after navigator {cr.FindFlagshipRolePerson(1)}, gunner {cr.FindFlagshipRolePerson(9)}, helmsman {cr.FindFlagshipRolePerson(5)}");
    if(s.Pending.Screen==ScreenId.TownSceneView){
      Do(new EnterFacility(8));if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(0));
      for(int j=0;j<12&&s.Pending.Kind==PendingKind.YesNo;j++)Answer(s.Pending.MsgId!=99&&(s.Pending.Text?.Contains("停戰")!=true));
      if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
    }
    CheckFleet("one ordinary night");
    Console.WriteLine($"LOCAL COVER final player berth {fleet.CurrentTownId}/nav{fleet.NavigationFlags}, proofs={ReadyForE88()}, #18/#19 {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}, capital #18 {w.Forces[18].CapitalTownId}");

}

void Hop(int id,string name,(int X,int Y)[] path,bool maneuver=false,bool fromPier=false,int radius=8,bool atSea=false,int maxTicks=2200,bool azores=false,bool karibib=false)
{
    if(!atSea)
    {
        if(!fromPier){Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();}
        if(args.Contains("--med-proof-after-four")&&Have(192)&&Have(156)&&s.Pending.Screen==ScreenId.TownSceneView)
        {
            Do(new EnterFacility(3));
            while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
        }
        Need(s.Pending.Screen==ScreenId.PierMenu,"pier ready");
        Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
    }
    if(earlyE88SafeSail&&s.Pending.Screen is ScreenId.NavalBattleView or ScreenId.DuelView or ScreenId.BoardingView)return;
    if(args.Contains("--med-proof-after-four")&&Have(192)&&s.Pending.Screen==ScreenId.NavalBattleView)
    {
        Console.WriteLine($"MED FROM PIER t{w.WorldTick}, E31 {s.PlayedEvents.Contains(31)}, commanders "+string.Join(",",s.Screen.NavalBattle!.Ships.Where(x=>x.Side!=0).Select(x=>(int)w.Fleets[x.FleetId].CommanderPersonId).Distinct()));
        RunAfricaBattle();
        if(args.Contains("--med-65-bypass")&&id==20&&Have(182)&&s.EventScans.Any(z=>z.Kind==2&&z.W2==0&&z.W3==44))
        {
            Need(s.Pending.Screen==ScreenId.OceanSceneView,"actual ocean after Basha");
            Console.WriteLine($"MED65 BYPASS Basha true t{w.WorldTick} position {fleet.PosX}/{fleet.PosY} crew {fleet.ShipInstanceIds.Where(z=>z<100).Sum(z=>(int)w.Ships[z].SailorCount)}");
            Hop(17,"西拉庫薩",new[]{(23280,6280),(23120,6240),(21928,6240),(21736,5976),(21704,5880)},maneuver:true,atSea:true,maxTicks:2600);
            Need(fleet.CurrentTownId==17&&(fleet.NavigationFlags&8)==0&&(Have(182)||Have(156)),"actual Syracuse and preserved Mediterranean material");
            Console.WriteLine($"MED65 BYPASS actual Syracuse t{w.WorldTick} with no optional fight");
            return;
        }
    }
    bool watchCape=karibib&&args.Contains("--cape-entertainer");
    int idx=0;
    for(int n=0;n<maxTicks;n++)
    {
        if(santoDeclareEast62&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(Uw4.Data.Fleet f)=>Math.Max(Math.Abs(f.PosX-fleet.PosX),Math.Abs(f.PosY-fleet.PosY));
            var q=w.Fleets[23];var h=w.Fleets[38];var m=w.Fleets[40];
            var risks=new[]{q,h,m}.Where(z=>(z.NavigationFlags&1)==0).ToArray();
            bool safe=w.Forces[18].CapitalTownId==98&&EnemyShare(62,w.PlayerForceId)>0&&(gold.DiplomaticStates[19]!=2||risks.All(z=>D(z)>=188));
            if(n%72==0||!safe)Console.WriteLine($"DECLARED DIRECT SANTO sail t{w.WorldTick} leg{idx} {fleet.PosX}/{fleet.PosY}, #23 d{D(q)}, #38 d{D(h)}, #40 d{D(m)}, war19={gold.DiplomaticStates[19]}, safe {safe}");
            if(!safe)return;
        }
        if(santoResume70&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(Uw4.Data.Fleet f)=>Math.Max(Math.Abs(f.PosX-fleet.PosX),Math.Abs(f.PosY-fleet.PosY));
            var q=w.Fleets[23];var h=w.Fleets[38];var m=w.Fleets[40];
            int market=w.Towns[70].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>(int)x.SharePercent);
            resume70Stalled=fleet.PosX==resume70LastX&&fleet.PosY==resume70LastY?resume70Stalled+1:0;
            resume70LastX=fleet.PosX;resume70LastY=fleet.PosY;
            int gap=D(m);
            bool docked40=m.CurrentTownId==64&&(m.NavigationFlags&8)==0;
            if(gap<resume70OldGap)resume70Close++;else if(gap>resume70OldGap)resume70Close=0;
            resume70OldGap=gap;
            bool canTurn=(docked40&&m.PosX>=fleet.PosX+144)|| gap>=240&&resume70Close<8;
            bool earlyTurn=idx==0&&Math.Abs(fleet.PosX-11160)<=radius&&Math.Abs(fleet.PosY-7856)<=radius;
            bool safe=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&market<100&&resume70Stalled<56
                      &&((q.NavigationFlags&1)!=0||D(q)>=144)&&((h.NavigationFlags&1)!=0||D(h)>=144)&&((m.NavigationFlags&1)!=0||gap>=144)
                      &&(!earlyTurn||canTurn)&&!(resume70Close>=12&&gap<174&&idx>0);
            if(n%12==0||!safe||earlyTurn)Console.WriteLine($"SANTO RESUME70 t{w.WorldTick} leg{idx} x/y{fleet.PosX}/{fleet.PosY}, #23 {q.PosX}/{q.PosY} d{D(q)}, #38 {h.PosX}/{h.PosY} d{D(h)}, #40 {m.PosX}/{m.PosY} axes {Math.Abs(m.PosX-fleet.PosX)}/{Math.Abs(m.PosY-fleet.PosY)} d{gap}, docked64={docked40}, closing{resume70Close}; market {market}, wind {s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}, stalled{resume70Stalled}, turn {canTurn}, safe{safe}");
            if(!safe)return;
        }
        if(santoFinal67){
            if(s.Pending.Screen!=ScreenId.OceanSceneView||(s.Pending.Kind!=PendingKind.Action&&s.Pending.Kind!=PendingKind.YesNo))return;
            int D(int a,int b,int x,int y)=>Math.Max(Math.Abs(a-x),Math.Abs(b-y));
            var t=w.TownStatics[67];
            var threats=w.Fleets.Select((f,i)=>(f,i)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).ToArray();
            p67FinalStill=fleet.PosX==p67FinalX&&fleet.PosY==p67FinalY?p67FinalStill+1:0; p67FinalX=fleet.PosX;p67FinalY=fleet.PosY;
            int toPort=D(fleet.PosX,fleet.PosY,t.SeaEntryX,t.SeaEntryY);
            bool safe=gold.DiplomaticStates[19]==2&&EnemyShare(67,19) is >0 and <100&&w.Forces[18].CapitalTownId==98
               &&threats.All(z=>D(fleet.PosX,fleet.PosY,z.f.PosX,z.f.PosY)>230&&D(t.SeaEntryX,t.SeaEntryY,z.f.PosX,z.f.PosY)>230)&&p67FinalStill<24;
            Console.WriteLine($"PORTO67 FINAL GUARD t{w.WorldTick} leg{idx} x/y{fleet.PosX}/{fleet.PosY} dport{toPort}, #67share {EnemyShare(67,19)} safe{safe}; "+string.Join("|",threats.Select(z=>$"{z.i}@{z.f.PosX}/{z.f.PosY}:d{D(fleet.PosX,fleet.PosY,z.f.PosX,z.f.PosY)}/port{D(t.SeaEntryX,t.SeaEntryY,z.f.PosX,z.f.PosY)}->{z.f.ActionTargetTownId}")));
            if(!safe)return;
        }
        if(santoBerth66After&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(Uw4.Data.Fleet z)=>Math.Max(Math.Abs(z.PosX-fleet.PosX),Math.Abs(z.PosY-fleet.PosY));
            var threats=w.Fleets.Select((f,i)=>(f,i)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).ToArray();
            bool safe=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&EnemyShare(70,19)==0&&EnemyShare(66,w.PlayerForceId)>0&&EnemyShare(66,19)<100&&threats.All(z=>D(z.f)>=190);
            if(n%8==0||!safe)Console.WriteLine($"DIRECT TWO-MARKET berth guard t{w.WorldTick} {fleet.PosX}/{fleet.PosY}, safe {safe}; "+string.Join("|",threats.Select(z=>$"{z.i}:d{D(z.f)}")));
            if(!safe)return;
        }
        if(santoProbe64From66&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(int a,int b,int x,int y)=>Math.Max(Math.Abs(a-x),Math.Abs(b-y));
            var coast64=w.TownStatics[64];
            var threats=w.Fleets.Select((f,i)=>(f,i)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).ToArray();
            j64Still=fleet.PosX==j64LastX&&fleet.PosY==j64LastY?j64Still+1:0; j64LastX=fleet.PosX;j64LastY=fleet.PosY;
            int toPort=D(fleet.PosX,fleet.PosY,coast64.SeaEntryX,coast64.SeaEntryY);
            bool safe=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&EnemyShare(66,19)==0&&EnemyShare(70,19)==0
                      &&EnemyShare(64,19)==100&&(w.Towns[64].TownFlags&3)==3&&j64Still<56
                      &&threats.All(z=>D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)>=(z.i==23?155:205))
                      &&(toPort>=300||threats.All(z=>D(z.f.PosX,z.f.PosY,coast64.SeaEntryX,coast64.SeaEntryY)>=265&&!(z.f.CurrentTownId==64&&(z.f.NavigationFlags&8)==0)));
            if(n%18==0||!safe)Console.WriteLine($"TWO-MARKET JAMAICA gate t{w.WorldTick} leg{idx}, main{fleet.PosX}/{fleet.PosY} to64 {toPort}, #64 share{EnemyShare(64,19)}, wind{s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}, stalled{j64Still}, safe{safe}; "+string.Join("|",threats.Select(z=>$"{z.i}@{z.f.PosX}/{z.f.PosY}:d{D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)}/port{D(z.f.PosX,z.f.PosY,coast64.SeaEntryX,coast64.SeaEntryY)}/nav{z.f.NavigationFlags}->{z.f.ActionTargetTownId}")));
            if(!safe)return;
        }
        if(santoNorth65){
            if(s.Pending.Screen!=ScreenId.OceanSceneView||s.Pending.Kind!=PendingKind.Action)return;
            var foe=w.Fleets[23];
            int D(Uw4.Data.Fleet a)=>Math.Max(Math.Abs(fleet.PosX-a.PosX),Math.Abs(fleet.PosY-a.PosY));
            int dx=Math.Abs(foe.PosX-fleet.PosX),dy=Math.Abs(foe.PosY-fleet.PosY);
            int lagX=nn65PrevDx<0?0:Math.Max(0,nn65PrevDx-dx),lagY=nn65PrevDy<0?0:Math.Max(0,nn65PrevDy-dy);
            nn65PrevDx=dx;nn65PrevDy=dy;
            nn65Still=fleet.PosX==nn65LastX&&fleet.PosY==nn65LastY?nn65Still+1:0;nn65LastX=fleet.PosX;nn65LastY=fleet.PosY;
            int guard=Math.Max(dx-Math.Max(9,lagX+4),dy-Math.Max(9,lagY+4));
            bool wentEast=foe.PosX>=fleet.PosX+112&&foe.PosY>=fleet.PosY;
            nn65Separate=wentEast&&D(foe)>=174?nn65Separate+1:0;
            int total=w.Towns[65].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent);
            bool turnNow=idx==0&&Math.Abs(fleet.PosX-9592)<=radius&&Math.Abs(fleet.PosY-7616)<=radius;
            bool clear=gold.DiplomaticStates[19]==2&&w.Forces[18].CapitalTownId==98&&EnemyShare(66,19)==0&&EnemyShare(70,19)==0&&nn65Still<48&&total<100
                       &&D(foe)>=112&&guard>=112&&D(w.Fleets[38])>=224&&D(w.Fleets[40])>=224&&(!turnNow||nn65Separate>=5);
            if(n<30||n%14==0||!clear)Console.WriteLine($"POST23 #65 NORTH t{w.WorldTick}, leg{idx}, {fleet.PosX}/{fleet.PosY}, heading{s.Screen.Ocean?.Heading}, wind{s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}, #23 {foe.PosX}/{foe.PosY} axes{dx}/{dy} outward guard{guard}, passed for {nn65Separate} ticks, total{total}, stalled{nn65Still}, safe{clear}");
            if(!clear)return;
        }
        if(merida68&&s.Pending.Screen==ScreenId.OceanSceneView){
          var st=w.TownStatics[66];
          int D(int x,int y)=>Math.Max(Math.Abs(fleet.PosX-x),Math.Abs(fleet.PosY-y));
          var ship=fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>w.Ships[j]).ToArray();
          var threats=w.Fleets.Select((f,i)=>(f,i)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.ActionOrderMode!=6&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).ToArray();
          var close=threats.Count(z=>D(z.f.PosX,z.f.PosY)<148);
          int ww=ship.Sum(z=>z.Water),ff=ship.Sum(z=>z.Food);
          mStill=fleet.PosX==mX&&fleet.PosY==mY?mStill+1:0;mX=fleet.PosX;mY=fleet.PosY;
          bool safe=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&ReadyForE88()&&EnemyShare(66,w.PlayerForceId)>0&&Math.Min(ww,ff)>=135&&fleet.Fatigue<59&&mStill<60&&close<=1;
          if(n%30==0||!safe)Console.WriteLine($"MARACAIBO TO MERIDA t{w.WorldTick}, leg{idx}, {fleet.PosX}/{fleet.PosY} d66{D(st.SeaEntryX,st.SeaEntryY)} stocks{ww}/{ff} fatigue{fleet.Fatigue} danger count{close} stalled{mStill} go{safe}; "+string.Join("|",threats.Select(z=>$"{z.i}@{z.f.PosX}/{z.f.PosY}:d{D(z.f.PosX,z.f.PosY)}/m{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}")));
          if(!safe)return;
        }
        if(jamaicaRepairPort>=0&&s.Pending.Screen==ScreenId.OceanSceneView){
          int D(int a,int b,int x,int y)=>Math.Max(Math.Abs(a-x),Math.Abs(b-y));
          var threats=w.Fleets.Select((f,i)=>(f,i)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).ToArray();
          jRepStill=fleet.PosX==jRepPX&&fleet.PosY==jRepPY?jRepStill+1:0;jRepPX=fleet.PosX;jRepPY=fleet.PosY;
          bool safe=w.Forces[18].CapitalTownId==98&&w.Forces[19].CapitalTownId==65&&gold.DiplomaticStates[19]==2&&ReadyForE88()&&EnemyShare(jamaicaRepairPort,w.PlayerForceId)>0&&jRepStill<48
           &&threats.All(z=>z.f.ActionOrderMode==6||D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)>=(z.i==23?170:220)
                 ||jRepResumeEast&&z.i==40&&z.f.ActionTargetTownId==66&&z.f.PosX<=fleet.PosX-112&&D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)>=112);
          if(n%24==0||!safe)Console.WriteLine($"JAMAICA SERVICE sailing #{jamaicaRepairPort} t{w.WorldTick}, leg{idx}, current{fleet.PosX}/{fleet.PosY}, safe{safe}; "+string.Join("|",threats.Select(z=>$"{z.i}:d{D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)}/m{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}")));
          if(!safe)return;
        }
        if(truePortAfter23>=0&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(int x,int y,int a,int b)=>Math.Max(Math.Abs(x-a),Math.Abs(y-b));
            int mark=truePortAfter23;var dst=w.TownStatics[mark];
            int dport=D(fleet.PosX,fleet.PosY,dst.SeaEntryX,dst.SeaEntryY);
            var threats=w.Fleets.Select((f,i)=>(f,i)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).ToArray();
            int total=w.Towns[mark].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent);
            truePortStall=fleet.PosX==truePortPX&&fleet.PosY==truePortPY?truePortStall+1:0;truePortPX=fleet.PosX;truePortPY=fleet.PosY;
            if(!postThirdKnownBefore&&!postThirdDiscoverLogged&&(w.Towns[mark].TownFlags&2)!=0){postThirdDiscoverLogged=true;Console.WriteLine($"DOCKED23 MARKET actual town#{mark} discovery t{w.WorldTick}, not berth yet");}
            bool core=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&ReadyForE88()&&fleet.ShipInstanceIds.Count(j=>j<100&&w.Ships[j].Durability>0)==5;
            if(post64Final43){
              int sumW=fleet.ShipInstanceIds.Where(j=>j<100).Sum(j=>(int)w.Ships[j].Water),sumF=fleet.ShipInstanceIds.Where(j=>j<100).Sum(j=>(int)w.Ships[j].Food);
              bool clearFinal=core&&mark==64&&total==98&&truePortStall<48&&sumW>=92&&sumF>=92&&threats.All(z=>D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)>192&&D(z.f.PosX,z.f.PosY,dst.SeaEntryX,dst.SeaEntryY)>192);
              if(n%6==0||!clearFinal)Console.WriteLine($"JAMAICA FINAL43 sail t{w.WorldTick}, leg{idx}, {fleet.PosX}/{fleet.PosY}, dport{dport} total{total} stock{sumW}/{sumF}, safe{clearFinal}; "+string.Join("|",threats.Select(z=>$"{z.i}@{z.f.PosX}/{z.f.PosY}:d{D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)}/port{D(z.f.PosX,z.f.PosY,dst.SeaEntryX,dst.SeaEntryY)}/m{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}")));
              if(!clearFinal)return;
            }else if(post64CrossGuard){
              var f38=w.Fleets[38];var f40=w.Fleets[40];var f23=w.Fleets[23];
              int dx=Math.Abs(fleet.PosX-f38.PosX),dy=Math.Abs(fleet.PosY-f38.PosY);
              int mx=post64X38<0?0:f38.PosX-post64X38,my=post64Y38<0?0:f38.PosY-post64Y38;
              int cx=post64Dx38<0?0:Math.Max(0,post64Dx38-dx),cy=post64Dy38<0?0:Math.Max(0,post64Dy38-dy);
              post64X38=f38.PosX;post64Y38=f38.PosY;post64Dx38=dx;post64Dy38=dy;
              int lower=Math.Max(dx-Math.Max(10,cx+4),dy-Math.Max(10,cy+4));
              var currentS=fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>w.Ships[j]).ToArray();
              int allW=currentS.Sum(j=>j.Water),allF=currentS.Sum(j=>j.Food);
              int remainingD=idx==0?D(fleet.PosX,fleet.PosY,11688,7960)+132+44+32:
                  idx==1?D(fleet.PosX,fleet.PosY,11556,8048)+44+32:idx==2?D(fleet.PosX,fleet.PosY,11512,8056)+32:D(fleet.PosX,fleet.PosY,11480,8024);
              int midnightsBudget=(remainingD+47)/48+2;
              bool enoughNow=!post64WetExit||Math.Min(allW,allF)>=46*midnightsBudget&&fleet.Fatigue<55;
              bool can=core&&mark==64&&total==98&&truePortStall<48&&Math.Max(dx,dy)>=112&&lower>=112&&enoughNow
                &&D(f40.PosX,f40.PosY,fleet.PosX,fleet.PosY)>=155&&D(f23.PosX,f23.PosY,fleet.PosX,fleet.PosY)>=145
                &&threats.Where(z=>z.i is 38 or 40).All(z=>z.f.ActionTargetTownId!=64&&!(z.f.CurrentTownId==64&&(z.f.NavigationFlags&8)==0));
              if(n%6==0||!can)Console.WriteLine($"JAMAICA CROSS live t{w.WorldTick}, leg{idx}, {fleet.PosX}/{fleet.PosY}, heading{s.Screen.Ocean?.Heading}, wind{s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}, #38 {f38.PosX}/{f38.PosY} move{mx}/{my} axes{dx}/{dy} lower{lower}, total{total}, still{truePortStall}, stock{allW}/{allF}, remaining budget{midnightsBudget}midnights, safe{can}");
              if(!can)return;
            }else{

            bool clear=core&&(post64AcceptRegain||(w.Forces[19].CapitalTownId==65&&EnemyShare(66,19)==0&&EnemyShare(70,19)==0))&&truePortStall<48&&total<100
              &&threats.All(z=>z.f.ActionOrderMode==6||D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)>=(z.i==23?145:220))
              &&(dport>=300||threats.All(z=>z.f.ActionOrderMode==6||(D(z.f.PosX,z.f.PosY,dst.SeaEntryX,dst.SeaEntryY)>=340&&!(z.f.CurrentTownId==mark&&(z.f.NavigationFlags&8)==0))))
              &&(mark!=64||threats.Where(z=>z.i is 38 or 40).All(z=>z.f.ActionTargetTownId!=64&&!(z.f.CurrentTownId==64&&(z.f.NavigationFlags&8)==0)));
            if(n%24==0||!clear)Console.WriteLine($"DOCKED23 MARKET sailing #{mark} t{w.WorldTick} leg{idx} {fleet.PosX}/{fleet.PosY} dport{dport} total{total} wind{s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed} stalled{truePortStall} clear{clear}; "+string.Join("|",threats.Select(z=>$"{z.i}@{z.f.PosX}/{z.f.PosY}:d{D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)}/port{D(z.f.PosX,z.f.PosY,dst.SeaEntryX,dst.SeaEntryY)}/m{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}")));
            if(!clear)return;
            }
        }
        if(santoFirst65&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(int x,int y,int a,int b)=>Math.Max(Math.Abs(x-a),Math.Abs(y-b));
            var threats=w.Fleets.Select((f,i)=>(f,i)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).ToArray();
            int total=w.Towns[65].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent);
            p65Stasis=fleet.PosX==p65PrevX&&fleet.PosY==p65PrevY?p65Stasis+1:0;p65PrevX=fleet.PosX;p65PrevY=fleet.PosY;
            bool safe=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&EnemyShare(66,19)==0&&EnemyShare(70,19)==0&&total<100&&p65Stasis<56
              &&threats.All(z=>z.f.ActionOrderMode==6||D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)>=(z.i==23?158:240));
            if(n%24==0||!safe)Console.WriteLine($"POST23 #65 sail t{w.WorldTick} leg{idx} {fleet.PosX}/{fleet.PosY}, actual total{total}, safe{safe}, wind{s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}; "+string.Join("|",threats.Select(z=>$"{z.i}@{z.f.PosX}/{z.f.PosY}:d{D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)}/m{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}")));
            if(!safe)return;
        }
        if(santoProbe66&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(int a,int b,int x,int y)=>Math.Max(Math.Abs(a-x),Math.Abs(b-y));
            var coast66=w.TownStatics[66];
            var threats=w.Fleets.Select((f,i)=>(f,i)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).ToArray();
            p66Stalled=fleet.PosX==p66LastX&&fleet.PosY==p66LastY?p66Stalled+1:0; p66LastX=fleet.PosX;p66LastY=fleet.PosY;
            int toPort=D(fleet.PosX,fleet.PosY,coast66.SeaEntryX,coast66.SeaEntryY);
            bool safe=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&EnemyShare(70,w.PlayerForceId)==90&&EnemyShare(70,19)==0
                      &&EnemyShare(66,19)==100&&(w.Towns[66].TownFlags&3)==3&&p66Stalled<56
                      &&threats.All(z=>D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)>=175)
                      &&(toPort>=300||threats.All(z=>D(z.f.PosX,z.f.PosY,coast66.SeaEntryX,coast66.SeaEntryY)>=285&&!(z.f.CurrentTownId==66&&(z.f.NavigationFlags&8)==0)));
            if(n%18==0||!safe)Console.WriteLine($"MERIDA66 GUARDED t{w.WorldTick} leg{idx}, main{fleet.PosX}/{fleet.PosY} to66 {toPort}, #66 share{EnemyShare(66,19)}, wind{s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}, stalled{p66Stalled}, safe{safe}; "+string.Join("|",threats.Select(z=>$"{z.i}@{z.f.PosX}/{z.f.PosY}:d{D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)}/port{D(z.f.PosX,z.f.PosY,coast66.SeaEntryX,coast66.SeaEntryY)}/nav{z.f.NavigationFlags}->{z.f.ActionTargetTownId}")));
            if(!safe)return;
        }
        if(santoProbe67&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(int a,int b,int x,int y)=>Math.Max(Math.Abs(a-x),Math.Abs(b-y));
            var portoSt=w.TownStatics[67];
            var threats=w.Fleets.Select((f,i)=>(f,i)).Where(t=>(t.f.NavigationFlags&1)==0&&t.f.CommanderPersonId<w.Persons.Length&&w.Persons[t.f.CommanderPersonId].ForceId==19).ToArray();
            p67Stalled=fleet.PosX==p67LastX&&fleet.PosY==p67LastY?p67Stalled+1:0; p67LastX=fleet.PosX;p67LastY=fleet.PosY;
            int toPort=D(fleet.PosX,fleet.PosY,portoSt.SeaEntryX,portoSt.SeaEntryY);
            bool safe=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&EnemyShare(70,w.PlayerForceId)>0&&p67Stalled<56
                      &&threats.All(z=>D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)>=218)
                      &&(toPort>=300||threats.All(z=>D(z.f.PosX,z.f.PosY,portoSt.SeaEntryX,portoSt.SeaEntryY)>=330&&!(z.f.CurrentTownId==67&&(z.f.NavigationFlags&8)==0))
                      &&threats.All(z=>z.f.ActionTargetTownId!=67||D(z.f.PosX,z.f.PosY,portoSt.SeaEntryX,portoSt.SeaEntryY)>=495));
            if(n%18==0||!safe)Console.WriteLine($"SANTO PORTO67 t{w.WorldTick}, leg{idx} x/y{fleet.PosX}/{fleet.PosY} port d{toPort}, #67 share {EnemyShare(67,19)}, wind {s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}, stalled{p67Stalled}, safe{safe}; "+string.Join("|",threats.Select(z=>$"{z.i}@{z.f.PosX}/{z.f.PosY}:d{D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)}/portoSt{D(z.f.PosX,z.f.PosY,portoSt.SeaEntryX,portoSt.SeaEntryY)}/nav{z.f.NavigationFlags}->{z.f.ActionTargetTownId}")));
            if(!safe)return;
        }
        if(santoNorth70&&s.Pending.Screen==ScreenId.OceanSceneView){
            int D(Uw4.Data.Fleet f)=>Math.Max(Math.Abs(f.PosX-fleet.PosX),Math.Abs(f.PosY-fleet.PosY));
            var q=w.Fleets[23];var h=w.Fleets[38];var m=w.Fleets[40];
            int market=w.Towns[70].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>(int)x.SharePercent);
            north70Progress=fleet.PosX==north70LastX&&fleet.PosY==north70LastY?north70Progress+1:0;
            north70LastX=fleet.PosX;north70LastY=fleet.PosY;
            bool safe=w.Forces[18].CapitalTownId==98&&gold.DiplomaticStates[19]==2&&market<100&&north70Progress<72
                      &&((q.NavigationFlags&1)!=0||D(q)>=172)&&((h.NavigationFlags&1)!=0||D(h)>=238)&&((m.NavigationFlags&1)!=0||D(m)>=238);
            if(n%24==0||!safe)Console.WriteLine($"SANTO NORTH70 sail t{w.WorldTick} leg{idx} x/y{fleet.PosX}/{fleet.PosY}, #23 {q.PosX}/{q.PosY} d{D(q)}, #38 {h.PosX}/{h.PosY} d{D(h)}, #40 {m.PosX}/{m.PosY} d{D(m)}; market {market}, wind {s.Screen.Ocean?.WindAngle}/{s.Screen.Ocean?.WindSpeed}, stalled{north70Progress}, safe{safe}");
            if(!safe)return;
        }
        if(santoEastTip70&&s.Pending.Screen==ScreenId.OceanSceneView){
            var f23=w.Fleets[23]; var f38=w.Fleets[38]; var f40=w.Fleets[40];
            int D(Uw4.Data.Fleet f)=>Math.Max(Math.Abs(f.PosX-fleet.PosX),Math.Abs(f.PosY-fleet.PosY));
            int dx=Math.Abs(f23.PosX-fleet.PosX),dy=Math.Abs(f23.PosY-fleet.PosY);
            int Dpt(int x,int y)=>Math.Max(Math.Abs(fleet.PosX-x),Math.Abs(fleet.PosY-y));
            eastStasis=fleet.PosX==eastOldX&&fleet.PosY==eastOldY?eastStasis+1:0;
            eastOldX=fleet.PosX;eastOldY=fleet.PosY;
            bool beginsNorth=idx==1&&Dpt(11648,8056)<=10;
            bool beginsWest=idx==2&&Dpt(11648,7856)<=10;
            string read=$"t{w.WorldTick}, leg{idx}, main {fleet.PosX}/{fleet.PosY}, #23 {f23.PosX}/{f23.PosY} gap {dx}/{dy}, #38 d{D(f38)} #40 d{D(f40)}, wind {s.Screen.Ocean?.WindAngle}, tide{w.WindAngleOffset}";
            if(n%20==0||beginsNorth||beginsWest)Console.WriteLine($"SEQUENTIAL19 EAST TIP live {read}");
            if(w.Forces[18].CapitalTownId!=98||gold.DiplomaticStates[19]!=2||w.Towns[70].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent)>=100
                ||Math.Max(dx,dy)<144||((f38.NavigationFlags&1)==0&&D(f38)<335)||((f40.NavigationFlags&1)==0&&D(f40)<335)||eastStasis>=64
                ||(beginsNorth||idx==2)&&dx<160||(beginsWest||idx==3)&&dy<160){
                Console.WriteLine($"SEQUENTIAL19 EAST TIP guarded stop {read}");return;
            }
        }
        if(santoSequential19&&s.Pending.Screen==ScreenId.OceanSceneView){
            int Force(Uw4.Data.Fleet z)=>z.CommanderPersonId<w.Persons.Length?w.Persons[z.CommanderPersonId].ForceId:26;
            var near=w.Fleets.Select((f,k)=>(f,k)).Where(z=>Force(z.f)==19&&(z.f.NavigationFlags&1)==0).Select(z=>(z.k,z.f,d:Math.Max(Math.Abs(z.f.PosX-fleet.PosX),Math.Abs(z.f.PosY-fleet.PosY)))).OrderBy(z=>z.d).ToArray();
            if(n%32==0||near.Any(z=>z.d<=420)){
                Console.WriteLine($"SEQUENTIAL19 live t{w.WorldTick}, main {fleet.PosX}/{fleet.PosY}, war{gold.DiplomaticStates[19]}; "+string.Join("|",near.Select(z=>$"{z.k}@{z.f.PosX}/{z.f.PosY}:d{z.d}→{z.f.ActionTargetTownId}")));
            }
            if(id==70&&w.Towns[70].ForceShares.Where(q=>q.ForceId!=26).Sum(q=>(int)q.SharePercent)>=100){
                Console.WriteLine($"SEQUENTIAL19 #70 vacancy closed at t{w.WorldTick}");return;
            }
            if(w.Forces[18].CapitalTownId!=98||EnemyShare(64,w.PlayerForceId)<=0||near.Any(z=>z.d<(gold.DiplomaticStates[19]==2?345:240))){
                Console.WriteLine($"SEQUENTIAL19 no-combat guard t{w.WorldTick}, main {fleet.PosX}/{fleet.PosY}");return;
            }
        }
        if(santoJuly41Approach&&s.Pending.Screen==ScreenId.OceanSceneView){
            var en=w.Fleets[22];var w41=w.Fleets[41];var ht=w.TownStatics[61];
            int Dist(int x,int y,int a,int b)=>Math.Max(Math.Abs(x-a),Math.Abs(y-b));
            int ed=Dist(en.PosX,en.PosY,fleet.PosX,fleet.PosY), td=Dist(w41.PosX,w41.PosY,fleet.PosX,fleet.PosY), ft=Dist(en.PosX,en.PosY,w41.PosX,w41.PosY);
            julyStaticFrames=fleet.PosX==julyPriorX&&fleet.PosY==julyPriorY?julyStaticFrames+1:0;
            julyPriorX=fleet.PosX;julyPriorY=fleet.PosY;
            if(julyStaticFrames>=64||td<230&&(ed<325||ft<292)){
                Console.WriteLine($"JULY41 deep precontact stop t{w.WorldTick} no progress {julyStaticFrames}, d41 {td}, d22 {ed}, between {ft}");return;
            }
            if(n%24==0||td<195)Console.WriteLine($"JULY41 approach t{w.WorldTick} {fleet.PosX}/{fleet.PosY}, #22 {en.PosX}/{en.PosY} d{ed}, #41 {w41.PosX}/{w41.PosY} d{td} gap {ft}, port shares {EnemyShare(61,18)}");
            if(ed<295||(w41.NavigationFlags&1)!=0||td<110||EnemyShare(61,18)!=1||(w.Forces[18].CapitalTownId!=61)||gold.DiplomaticStates[19]!=0
                ||w.Towns.Select((_,k)=>k).Any(k=>k!=61&&EnemyShare(k,18)>2)
                ||Dist(w41.PosX,w41.PosY,ht.MapX,ht.MapY)>3150){
                 Console.WriteLine($"JULY41 guard t{w.WorldTick}, d41 {td}, d22 {ed}, between {ft}");return;
            }
            if(td is >=112 and <=175&&ed>=325&&ft>=292){
                Do(new OpenBattleTargetSelect());
                var opts=s.Screen.BattleTargets??[];
                var t=opts.FirstOrDefault(x=>x.TargetKind=="npc_fleet"&&x.FleetId==41);
                var estimator=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,new Uw4.Core.Rules.ShipRules(new Uw4.Core.Rules.RuleContext(s.World,data.Texts,null!,GameOptions.Original)),41);
                Console.WriteLine($"JULY41 public select candidate t{w.WorldTick}, actualMobile {estimator?.IsLive} {estimator?.Count}/{estimator?.Hull}/{estimator?.Crew}; choices "+string.Join("|",opts.Select(x=>$"{x.TargetKind}:{x.FleetId}")));
                if(t!=null&&estimator?.IsLive==true&&estimator.Count==2&&estimator.Hull<=140&&estimator.Crew<=680&&opts.All(x=>x.TargetKind!="npc_fleet"||x.FleetId==41)){
                    Do(new SelectBattleTarget(t.TargetKind,t.TargetId));if(s.Pending.Screen==ScreenId.NavalBattleView)return;
                    if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
                }
                if(s.Pending.Screen==ScreenId.IntoBattleView)Do(new CancelBattleTargetSelect());
                if(s.Pending.Screen!=ScreenId.OceanSceneView)return;
            }
        }
        if(santoHigh62&&s.Pending.Screen==ScreenId.OceanSceneView){
            var e=w.Fleets[22];int dx=Math.Abs(e.PosX-fleet.PosX),dy=Math.Abs(e.PosY-fleet.PosY),atDock=Math.Max(Math.Abs(e.PosX-12296),Math.Abs(e.PosY-7976));
            int prevX=santoLastX,prevY=santoLastY;
            santoLastX=e.PosX;santoLastY=e.PosY;
            santoStasis=fleet.PosX==santoPrevX&&fleet.PosY==santoPrevY?santoStasis+1:0;
            santoPrevX=fleet.PosX;santoPrevY=fleet.PosY;
            if(!santoObservedWest&&(e.NavigationFlags&8)!=0&&e.PosX<=santoHighOldX-96&&e.PosY>=santoHighOldY+60&&e.PosX<=prevX){
                santoObservedWest=true;Console.WriteLine($"SANTO HIGH62 actual west/south t{w.WorldTick}: #22 {e.PosX}/{e.PosY}, observed previous {prevX}/{prevY}, route {e.AutoSailRouteId}");
            }
            bool channel=idx>=3||(idx==2&&Math.Max(Math.Abs(fleet.PosX-12464),Math.Abs(fleet.PosY-7864))<=10);
            bool final=idx>=4||(idx==3&&Math.Max(Math.Abs(fleet.PosX-12464),Math.Abs(fleet.PosY-8032))<=10);
            string seen=$"t{w.WorldTick} leg {idx}, main {fleet.PosX}/{fleet.PosY}, foe {e.PosX}/{e.PosY} nav{e.NavigationFlags} mode{e.ActionOrderMode}->{e.ActionTargetTownId}, dx/dy {dx}/{dy}, gap to pier {atDock}, first observed leave {santoObservedWest}";
            if(n%24==0)Console.WriteLine($"SANTO HIGH62 live {seen}");
            if(Math.Max(dx,dy)<220||(w.Fleets[41].NavigationFlags&1)==0||e.ActionTargetTownId!=61||gold.DiplomaticStates[19]!=0||santoStasis>=64
               ||channel&&(!santoObservedWest||e.PosX>12200||Math.Max(dx,dy)<250)
               ||final&&atDock<=320){
               Console.WriteLine($"SANTO HIGH62 guarded stop {seen}");return;
            }
        }
        if(santo22Quiet62&&s.Pending.Screen==ScreenId.OceanSceneView){
            var e=w.Fleets[22];var a=w.Fleets[63];int ed=Math.Max(Math.Abs(e.PosX-fleet.PosX),Math.Abs(e.PosY-fleet.PosY));
            if(!santo22ObservedLeave&&(e.NavigationFlags&8)!=0&&e.ActionTargetTownId==64&&Math.Max(Math.Abs(e.PosX-12296),Math.Abs(e.PosY-7976))>=8){
                santo22ObservedLeave=true;Console.WriteLine($"SANTO QUIET62 genuine #22 departed t{w.WorldTick} {e.PosX}/{e.PosY}, nav{e.NavigationFlags}, route {e.AutoSailRouteId}, target {e.ActionTargetTownId}");
            }
            if(n%30==0)Console.WriteLine($"SANTO QUIET62 guarded live t{w.WorldTick} {fleet.PosX}/{fleet.PosY}, enemy {e.PosX}/{e.PosY} d{ed}, actual departed {santo22ObservedLeave}, ally nav/order {a.NavigationFlags}/{a.ActionOrderMode}");
            if(ed<248||!santo22ObservedLeave&&ed<300||gold.DiplomaticStates[19]!=0||w.Forces[18].CapitalTownId!=61
                ||(w.Fleets[41].NavigationFlags&1)==0||a.CurrentTownId!=62||(a.NavigationFlags&9)!=0||a.ActionOrderMode!=3||a.ShipInstanceIds[0]!=17||w.Ships[17].Durability<65||w.Ships[17].SailorCount<130){
                Console.WriteLine($"SANTO QUIET62 safety stop t{w.WorldTick}, main {fleet.PosX}/{fleet.PosY}, e {e.PosX}/{e.PosY} d{ed}, ally {a.PosX}/{a.PosY} nav/order {a.NavigationFlags}/{a.ActionOrderMode}");return;
            }
        }
        if(santo22Approach&&s.Pending.Screen==ScreenId.OceanSceneView){
            var aux=w.Fleets[63];var en=w.Fleets[22];int d=Math.Max(Math.Abs(en.PosX-fleet.PosX),Math.Abs(en.PosY-fleet.PosY));
            if(aux.CommanderPersonId!=24||aux.CurrentTownId!=62||(aux.NavigationFlags&9)!=0||aux.ActionOrderMode!=3||aux.ShipInstanceIds[0]!=17||w.Ships[17].Durability<65||w.Ships[17].SailorCount<130
                ||en.CurrentTownId!=62||(en.NavigationFlags&9)!=0||en.ActionOrderMode!=3||gold.DiplomaticStates[19]!=0||(w.Fleets[41].NavigationFlags&1)==0){
                 Console.WriteLine($"SANTO22 actual approach guard t{w.WorldTick}, {fleet.PosX}/{fleet.PosY}, target d{d}, enemy mode/nav {en.ActionOrderMode}/{en.NavigationFlags}, ally {aux.PosX}/{aux.PosY}/{aux.NavigationFlags}/{aux.ActionOrderMode}, #41nav {w.Fleets[41].NavigationFlags}");return;
            }
            if(n%48==0||d<135)Console.WriteLine($"SANTO22 approach t{w.WorldTick}, {fleet.PosX}/{fleet.PosY}, #22 d{d}, ally at {aux.PosX}/{aux.PosY}, waypoint {idx}");
        }
        if(santoJamaicaLane&&s.Pending.Screen==ScreenId.OceanSceneView){
            var foe=w.Fleets[22];var other=w.Fleets[41];
            int xgap=Math.Abs(fleet.PosX-foe.PosX),ygap=Math.Abs(fleet.PosY-foe.PosY);
            if(foe.PosX<laneLastX)laneEastTicks=0;
            else if(foe.PosX>laneLastX)laneEastTicks++;
            laneLastX=foe.PosX;
            string read=$"t{w.WorldTick}, leg {idx}, main {fleet.PosX}/{fleet.PosY}, #22 {foe.PosX}/{foe.PosY}, Δaxes {xgap}/{ygap}, east observed {laneEastTicks}, #41 {other.PosX}/{other.PosY}/nav{other.NavigationFlags}";
            if(n%16==0)Console.WriteLine($"JAMAICA CLEARANCE live {read}");
            bool otherThreat=(other.NavigationFlags&1)==0&&Math.Max(Math.Abs(fleet.PosX-other.PosX),Math.Abs(fleet.PosY-other.PosY))<144;
            bool nearWestStart=idx==0&&Math.Max(Math.Abs(fleet.PosX-11688),Math.Abs(fleet.PosY-8256))<=10;
            bool nearNorthStart=idx==1&&Math.Max(Math.Abs(fleet.PosX-11496),Math.Abs(fleet.PosY-8256))<=10;
            if(Math.Max(xgap,ygap)<144||otherThreat||gold.DiplomaticStates[19]!=0||w.Towns[64].ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent)>=100||
                (nearWestStart||idx==1)&&ygap<144||(nearNorthStart||idx>=2)&&(foe.PosX<11640||laneEastTicks<3||xgap<144)){
                Console.WriteLine($"JAMAICA CLEARANCE stop {read}");return;
            }
        }
        if(santoSide1NextGuard&&s.Pending.Screen==ScreenId.OceanSceneView){
            if(id==64&&w.Towns[64].ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent)>=100){Console.WriteLine($"SANTO WIN JAMAICA vacancy closed at sea t{w.WorldTick}");return;}

            santoStill=fleet.PosX==santoPriorX&&fleet.PosY==santoPriorY?santoStill+1:0;
            santoPriorX=fleet.PosX;santoPriorY=fleet.PosY;
            if(santoStill>=64){Console.WriteLine($"SANTO WIN NEXT stop: 64 unchanged public movement samples at {fleet.PosX}/{fleet.PosY}, t{w.WorldTick}");return;}

            int D(int k){var q=w.Fleets[k];return Math.Max(Math.Abs(q.PosX-fleet.PosX),Math.Abs(q.PosY-fleet.PosY));}
            if(((w.Fleets[22].NavigationFlags&1)==0&&D(22)<345)||((w.Fleets[41].NavigationFlags&1)==0&&D(41)<345)){
                Console.WriteLine($"SANTO WIN NEXT guarded stop at t{w.WorldTick} #{fleet.PosX}/{fleet.PosY}, #22 d{D(22)}, #41 d{D(41)}");return;
            }
        }

        if(earlySanJuanWindow&&s.Pending.Screen==ScreenId.OceanSceneView&&n%3==0){
          var en=w.Fleets[22];int d=Math.Max(Math.Abs(en.PosX-fleet.PosX),Math.Abs(en.PosY-fleet.PosY));
          if(d<160){Console.WriteLine($"EARLY E88 SJ-before safely stopped before #22 contact t{w.WorldTick} distance {d}");return;}
        }
        if(first19TrujilloExterior&&s.Pending.Screen==ScreenId.OceanSceneView&&Math.Max(Math.Abs(fleet.PosX-10504),Math.Abs(fleet.PosY-8000))<=16)return;
        if(first19Approach&&s.Pending.Screen==ScreenId.OceanSceneView){
            var near19=w.Fleets.Select((x,n0)=>(x,n0)).Where(z=>z.x.CommanderPersonId<w.Persons.Length&&w.Persons[z.x.CommanderPersonId].ForceId==19&&(z.x.NavigationFlags&1)==0).FirstOrDefault(z=>Math.Max(Math.Abs(z.x.PosX-fleet.PosX),Math.Abs(z.x.PosY-fleet.PosY))<280);
            if(near19.x!=null){Console.WriteLine($"FIRST19 approach guard t{w.WorldTick}, enemy {near19.n0} at {near19.x.PosX}/{near19.x.PosY}");return;}
        }
        if(first19Scout&&s.Pending.Screen==ScreenId.OceanSceneView){
            int d=Math.Max(Math.Abs(fleet.PosX-10072),Math.Abs(fleet.PosY-7608));
            var hostile=w.Fleets.Select((x,n0)=>(x,n0)).Where(z=>z.x.CommanderPersonId<w.Persons.Length&&w.Persons[z.x.CommanderPersonId].ForceId==19&&(z.x.NavigationFlags&1)==0).Select(z=>(z.n0,z.x.PosX,z.x.PosY,d:Math.Max(Math.Abs(z.x.PosX-fleet.PosX),Math.Abs(z.x.PosY-fleet.PosY)))).OrderBy(z=>z.d).ToArray();
            if(d<=180||hostile.Any(z=>z.d<280)){
                Console.WriteLine($"FIRST19 guarded return t{w.WorldTick}, #66 distance {d}, hostiles "+string.Join("|",hostile.Select(z=>$"{z.n0}@{z.PosX}/{z.PosY}:{z.d}")));
                return;
            }
        }
        if(earlyHavanaVacancy&&id==61&&s.Pending.Screen==ScreenId.OceanSceneView&&n%4==0){
          var port=w.TownStatics[61];
          if(Math.Max(Math.Abs(fleet.PosX-port.MapX),Math.Abs(fleet.PosY-port.MapY))<220&&EnemyShare(61,18)==100&&EnemyShare(61,w.PlayerForceId)==0){
             Console.WriteLine($"EARLY E88 Havana reopened was reoccupied, refuse coastal battle t{w.WorldTick}");
             return;
          }
        }
        if(earlySelect41&&id==63&&s.Pending.Screen==ScreenId.OceanSceneView&&n%3==0){
          var f=w.Fleets[41];int d=Math.Max(Math.Abs(f.PosX-fleet.PosX),Math.Abs(f.PosY-fleet.PosY));
          if(d is >=112 and <=175){
            Do(new OpenBattleTargetSelect());
            var opts=s.Screen.BattleTargets??[];
            var target=opts.FirstOrDefault(a=>a.TargetKind=="npc_fleet"&&a.FleetId==41);
            var ex=target==null?null:BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,new Uw4.Core.Rules.ShipRules(new Uw4.Core.Rules.RuleContext(s.World,data.Texts,null!,GameOptions.Original)),41);
            if(target!=null&&ex?.IsLive==true&&ex.Count==2&&ex.Hull<=140&&ex.Crew<=680
               &&opts.All(q=>q.TargetKind!="npc_fleet"||q.FleetId==41)){
               Console.WriteLine($"EARLY #41 ranged select t{w.WorldTick}, separation {d}, loaded {ex.Count}/{ex.Hull}/{ex.Crew}");
               Do(new SelectBattleTarget(target.TargetKind,target.TargetId));
               if(s.Pending.Screen==ScreenId.NavalBattleView)return;
            }
            if(s.Pending.Screen==ScreenId.IntoBattleView)Do(new CancelBattleTargetSelect());
          }
        }

        if((fiveIndiaActive||args.Contains("--east-india-full")&&Have(158)&&!Have(195))&&s.Pending.Screen==ScreenId.NavalBattleView)RetreatIndia();
        if(saekiActive&&s.Pending.Screen is ScreenId.NavalBattleView or ScreenId.BoardingView or ScreenId.DuelView) return;
        if(args.Contains("--proof197")&&saekiActive)while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958 or 951 or 957 or 99)Answer(s.Pending.MsgId!=99);
        if((args.Contains("--north-map")||args.Contains("--north-after-three"))&&s.Pending.Screen==ScreenId.EventChoiceMenu&&s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled&&x.Text=="脫離戰線") is {} leave)
        {
            Do(new ChooseMenuItem(leave.Index));
            Console.WriteLine($"Declined optional Gerhardt battle at {w.WorldTick}");
        }
        if(gold.DiplomaticStates[19]!=2&&id==67&&args.Contains("--newworld-contact")&&ships.Length>=3&&n%12==0&&s.Pending.Screen==ScreenId.OceanSceneView){
            Do(new OpenBattleTargetSelect());
            var options=s.Screen.BattleTargets??[];
            var target=options.FirstOrDefault(h=>h.TargetKind=="npc_fleet"&&h.FleetId>=0&&h.FleetId<w.Fleets.Length&&w.Fleets[h.FleetId].CommanderPersonId<w.Persons.Length&&w.Persons[w.Fleets[h.FleetId].CommanderPersonId].ForceId==19);
            if(target!=null){
                Console.WriteLine($"LIVE #19 target at t{w.WorldTick} fleet {target.FleetId} label {target.Label} side {target.Side} at {target.WorldX}/{target.WorldY}");
                Do(new SelectBattleTarget(target.TargetKind,target.TargetId));
                if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine("War question: "+s.Pending.Text);Yes();}
                if(s.Pending.Screen==ScreenId.NavalBattleView) {
                    Console.WriteLine("NEW WORLD BATTLE t"+w.WorldTick+" "+string.Join("|",s.Screen.NavalBattle!.Ships.Select(a=>$"{a.FleetId}/{a.MobileSlot}/{a.ShipSlot}/{a.Durability}/{a.SailorCount}/{a.FineX:F1},{a.FineY:F1}/{a.Heading}/{a.CannonName}")));
                    if(!args.Contains("--newworld-retreat"))Need(false,"live hostile contact awaiting tactical branch");
                    newWorldRetreatActive=true;
                    for(int turnNo=0;turnNo<1200&&s.Pending.Screen!=ScreenId.OceanSceneView;turnNo++){
                        if(s.Pending.Screen==ScreenId.BoardingView){Do(new ContinueBoarding());continue;}
                        if(s.Pending.Screen==ScreenId.DuelView){Do(new ContinueDuel());continue;}
                        if(s.Pending.Kind==PendingKind.YesNo){Answer(false);continue;}
                        Need(s.Pending.Screen==ScreenId.NavalBattleView,"real retreat stage");
                        var me=s.Screen.NavalBattle!.Ships.First(x=>x.MobileSlot==0);
                        var ss=s.Screen.NavalBattle.Ships.Where(x=>x.FleetId==target.FleetId&&x.Durability>0).ToArray();
                        static int Bear(double x,double y)=>(int)Math.Round(Math.Atan2(x,-y)*128/Math.PI)&255;
                        var closest=ss.MinBy(x=>Math.Pow(x.FineX-me.FineX,2)+Math.Pow(x.FineY-me.FineY,2))!;
                        int escapeHeading=Bear(me.FineX-closest.FineX,me.FineY-closest.FineY);
                        var seaView=s.Screen.Ocean!;
                        if(seaView.HalfSail)Do(new ToggleHalfSail(false));
                        int escapeTrim=Math.Clamp(Signed(seaView.WindAngle-me.Heading)/2,-48,48)/4*4;
                        int escapeSail=Signed(seaView.SailAngle);if(escapeSail!=escapeTrim)Do(new TurnSail(escapeSail>escapeTrim?-4:4));
                        if(turnNo%60==0)Console.WriteLine($"RETREAT {turnNo} t{w.WorldTick} escapeHeading {escapeHeading} pos={me.FineX}/{me.FineY} hull={me.Durability} foe {closest.FineX}/{closest.FineY}");
                        Do(new SailStep(1,Heading:escapeHeading,BattleFrames:1));
                    }
                    newWorldRetreatActive=false;
                    Need(s.Pending.Screen==ScreenId.OceanSceneView&&gold.DiplomaticStates[19]==2&&Have(192)&&Have(196),"escaped real war with two proofs");
                    Console.WriteLine($"RETREAT SUCCESS t{w.WorldTick}, {fleet.PosX}/{fleet.PosY}; scans "+string.Join("|",s.EventScans.Where(a=>a.Kind==2).TakeLast(5).Select(a=>$"{a.W2}/{a.W3}")));
                    newWorldReturning=true;
                    if(args.Contains("--newworld-closed-first")){
                      Hop(66,"美利達",new[]{(10088,7592),(10072,7608)},maneuver:true,atSea:true,maxTicks:1800);
                      Do(new EnterFacility(7));
                      Console.WriteLine($"Closed port #66 t{w.WorldTick}, shares "+string.Join("|",w.Towns[66].ForceShares.Where(x=>x.SharePercent>0).Select(x=>$"{x.ForceId}/{x.SharePercent}"))+"; menu "+string.Join("|",s.Pending.MenuOptions?.Select(q=>$"{q.Index}:{q.Enabled}:{q.Text}")??[]));

                      if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
                      uint ct=w.WorldTick,cg=gold.TreasuryGold;
                      int Opp()=>w.Towns[66].ForceShares.Where(a=>a.ForceId==19).Sum(a=>(int)a.SharePercent);
                      int co=Opp();
                      Do(new EnterFacility(1));
                      for(int j=0;j<12&&Opp()>0&&s.Pending.Screen==ScreenId.TradeMenu;j++){
                        int pre=Opp();
                        Do(new SelectTradeMenu(1));if(s.Pending.Kind!=PendingKind.Amount)break;
                        Do(new CommercialInvest(s.Pending.MaxAmount));
                        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                        if(Opp()>=pre)break;
                      }
                      Console.WriteLine($"MERIDA IMPACT #19 {co}->{Opp()}, t{ct}->{w.WorldTick}, net {(long)cg-gold.TreasuryGold}, proof {Have(192)}/{Have(196)}");

                      if(args.Contains("--merge-nw-ports")){
                        if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                        Hop(65,"委拉克路斯",new[]{(10088,7592),(9320,7816),(9304,7832)},maneuver:true,maxTicks:1800);
                        uint vt=w.WorldTick,vg=gold.TreasuryGold;
                        int V()=>w.Towns[65].ForceShares.Where(a=>a.ForceId==19).Sum(a=>(int)a.SharePercent);
                        int v0=V();
                        Do(new EnterFacility(1));
                        for(int j=0;j<12&&V()>3&&s.Pending.Screen==ScreenId.TradeMenu;j++){
                          int pre=V();
                          Do(new SelectTradeMenu(1));if(s.Pending.Kind!=PendingKind.Amount)break;
                          Do(new CommercialInvest(s.Pending.MaxAmount));
                          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                          if(V()>=pre)break;
                        }
                        Console.WriteLine($"MERGED TWO PORTS: #66 foe {Opp()}, #65 #19 {v0}->{V()}, t{vt}->{w.WorldTick}, net {(long)vg-gold.TreasuryGold}, proofs {Have(192)}/{Have(196)}, E88 {s.PlayedEvents.Contains(88)}.");
                        foreach(int rival in new[]{18,19})Console.WriteLine($"Remaining #{rival} capital {w.Forces[rival].CapitalTownId}: "+string.Join(",",w.Towns.Select((a,j)=>(a,j)).Where(z=>z.a.ForceShares.Any(q=>q.ForceId==rival&&q.SharePercent>0)).Select(z=>$"{z.j}/{z.a.ForceShares.Where(r=>r.ForceId==rival).Sum(r=>(int)r.SharePercent)}")));
                      }
                      newWorldReturning=false;
                      return;
                    }
                    if(args.Contains("--newworld-maracaibo")){
                       if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                       Hop(68,"馬拉開波",new[]{(12152,8648),(12088,8744),(12072,8760)},maneuver:true,maxTicks:4900,atSea:true);
                       int Stake(int town,int side)=>w.Towns[town].ForceShares.Where(x=>x.ForceId==side).Sum(x=>(int)x.SharePercent);
                       uint ms=w.WorldTick,mg=gold.TreasuryGold;int oldShare=Stake(68,19);
                       Do(new EnterFacility(1));for(int z=0;z<15&&Stake(68,19)>0;z++){
                          Do(new SelectTradeMenu(1));Need(s.Pending.Kind==PendingKind.Amount,"Maracaibo squeeze quote");
                          Do(new CommercialInvest(s.Pending.MaxAmount));
                          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                       }
                       Console.WriteLine($"MARACAIBO SQUEEZE t{ms}->{w.WorldTick}; net {(long)mg-gold.TreasuryGold}; #19 {oldShare}->{Stake(68,19)}, self {Stake(68,w.PlayerForceId)}; proofs {Have(192)}/{Have(196)}");
                       if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
                       newWorldReturning=false;
                      return;
                    }
                    Hop(65,"委拉克路斯",new[]{(10248,7544),(9320,7816),(9304,7832)},maneuver:true,atSea:true,maxTicks:2800);
                    newWorldReturning=false;
                    uint t0=w.WorldTick,c0=gold.TreasuryGold;
                    int Share()=>w.Towns[65].ForceShares.Where(x=>x.ForceId==19).Sum(x=>(int)x.SharePercent);
                    int start=Share();
                    Do(new EnterFacility(1));for(int invest=0;invest<18;invest++){
                       int old=Share();Do(new SelectTradeMenu(1));Need(s.Pending.Kind==PendingKind.Amount,"public war squeeze quote");
                       Do(new CommercialInvest(s.Pending.MaxAmount));
                       if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
                       Console.WriteLine($"SQUEEZE t{w.WorldTick} enemy #19 {old}->{Share()}");
                       if(Share()>=old||Share()<=3)break;
                    }
                    Console.WriteLine($"PUBLIC SQUEEZE RESULT {start}->{Share()}; from t{t0} to t{w.WorldTick} net {(long)c0-gold.TreasuryGold}, proofs {Have(192)}/{Have(196)}");
                    return;
                }
            }
            if(s.Pending.Screen==ScreenId.IntoBattleView)Do(new CancelBattleTargetSelect());
        }
        var v=s.Screen.Ocean;
        Need(v!=null&&v.Water>0&&v.Food>0,$"cannot continue to {name}, at {v?.FleetX}/{v?.FleetY}, waypoint {idx}, stores {v?.Water}/{v?.Food}");
        var o=v!; var p=path[idx];
        if(watchCape)
        {
            int idm=fleet.MobileShipIds[0];
            int living=idm<w.MobileShips.Length?w.MobileShips[idm].SailorCount:w.Ships[fleet.ShipInstanceIds[0]].SailorCount;
            if(n%240==0||living<8)Console.WriteLine($"CAPE TYPE16 wind {o.WindAngle}/{o.WindSpeed} sail {o.SailAngle} heading {o.Heading} t{w.WorldTick} {o.FleetX}/{o.FleetY} leg {idx} crew {living} fatigue {o.Fatigue} W/F{o.Water}/{o.Food}");
            Need(living>=8,"type16 Cape comparator stops before loss of voyage-capable crew");
        }
        if(karibib&&n%300==0)Console.WriteLine($"CAPE VILLAGE PROGRESS t{w.WorldTick} at {o.FleetX}/{o.FleetY} idx{idx} w/f {o.Water}/{o.Food} fatigue {fleet.Fatigue}");
        if(fiveIndiaActive&&id is 34 or 35 or 36 or 37 or 74 or 75 or 76&&n%240==0)
            Console.WriteLine($"FIVE INDIA cape progress t{w.WorldTick} {o.FleetX}/{o.FleetY} leg {idx} W/F {o.Water}/{o.Food} fatigue {fleet.Fatigue} status {w.PlayerFleetStatus}");

        if((id==56||args.Contains("--atlantic-after-five")&&Have(193)&&id is 27 or 63)&&n%300==0)Console.WriteLine($"Macau progress t{w.WorldTick}, pos {o.FleetX}/{o.FleetY}, leg {idx}, water {o.Water}/{o.Food}");
        if(idx<path.Length-1&&Math.Abs(p.X-o.FleetX)<=radius&&Math.Abs(p.Y-o.FleetY)<=radius)p=path[++idx];
        int heading=(int)Math.Round(Math.Atan2(p.X-o.FleetX,-(p.Y-o.FleetY))*128/Math.PI)&255;
        bool turning=maneuver&&Math.Abs(Signed(heading-o.Heading))>=12;
        if(maneuver&&o.HalfSail!=turning)Do(new ToggleHalfSail(turning));
        int trim=turning?64:Math.Clamp(Signed(o.WindAngle-heading)/2,-40,40)/4*4;
        bool cayenneTrim=(id==78&&atSea&&Have(195)&&args.Contains("--direct-e113-madras")&&!s.PlayedEvents.Contains(113))||(id==31&&fleet.CurrentTownId==32&&args.Contains("--canary-safe-wind"))||(saekiActive&&id==49&&args.Contains("--manila-safe-wind"))||earlyHavanaVacancy||earlySanJuanWindow||id==63&&(neutralSaintJohnStage||(args.Contains("--cayenne-fast-trim")&&Have(193)&&(w.WorldTick>=110912||args.Contains("--cayenne-calendar")&&fleet.CurrentTownId==71&&gold.SeaAreaInfluence[6]>=1000)&&!s.PlayedEvents.Contains(97)));
        bool closeCapeTrim=watchCape&&!karibib&&args.Contains("--true198-cape-wind-trim")&&Have(198);
        if(!turning&&(closeCapeTrim||cayenneTrim||(fiveIndiaActive&&id is 34 or 36 or 37 or 74 or 75 or 76&&args.Contains("--india-fresh-trim"))))
        {
            var ship=cayenneTrim||closeCapeTrim?w.Ships[fleet.ShipInstanceIds[0]]:ships[0];
            int Bit(int b)=>(ship.EquipmentFlags>>b)&1;
            int Sq(int p)=>((ship.SailConfig[p]&3)==3?7:0)+((ship.SailConfig[p]&4)!=0?3:0);
            int Tri(int p)=>((ship.SailConfig[p]&3)==1?8:0)+((ship.SailConfig[p]&8)!=0?4:0);
            int weight=4+Bit(2)+Bit(3)+2*Bit(4)+2*Bit(5);
            int front=Math.Max(0,(Sq(1)+2*Bit(0))*8-weight),main=Math.Max(0,(Sq(0)+Sq(2))*5-weight);
            int mizzen=Math.Max(0,(3*Bit(1)+Tri(1))*8-weight),lateen=Math.Max(0,(Tri(0)+Tri(2))*6-weight);
            var delta=Math.Abs(heading-o.WindAngle);
            int sq=delta<32?main*delta/32+front:main+front;
            int tri=delta<32?lateen*delta/32+mizzen:lateen+mizzen;
            int Dir(int signed)=>(int)Math.Round(256*Math.Sin(signed*Math.PI/128.0));
            long Progress(int angle)
            {
                int a=angle&255,d1=Dir(a+64),d2=Dir(a+heading-o.WindAngle+64);
                return (a>42&&a<214?(long)d1*d2*tri:((long)d1*sq+((long)tri<<7))*d2)*o.WindSpeed;
            }
            trim=Enumerable.Range(-20,41).Select(a=>a*4).OrderByDescending(Progress).ThenBy(a=>Math.Abs(a-Signed(o.SailAngle))).First();
        }

        int sail=Signed(o.SailAngle);
        if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
        Do(new SailStep(1,Heading:heading));
        if(fiveIndiaActive&&s.Pending.Screen==ScreenId.NavalBattleView)
        {
            if(!TryAfricaRetreat())RetreatIndia();
            if(args.Contains("--hormuz-coast-rejoin")&&s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=70 and <=76)
            {
                bool targetBerth=s.Pending.Text?.Contains(name,StringComparison.Ordinal)==true;
                Answer(targetBerth);
                if(targetBerth)
                {
                    Need(fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0&&new[]{192,193,194,196,197}.All(Have),"real expected berth after retreat");
                    Console.WriteLine($"INDIA expected {name} berth immediately after public retreat t{w.WorldTick}");
                    return;
                }
            }
            Need(s.Pending.Screen==ScreenId.OceanSceneView&&new[]{192,193,194,196,197}.All(Have),"five proofs preserved after genuine encounter");
            if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
            if(id==38&&args.Contains("--hormuz-coast-rejoin")&&s.Screen.Ocean is {} rejoin)
            {
                Console.WriteLine($"INDIA Hormuz after retreat t{w.WorldTick} {rejoin.FleetX}/{rejoin.FleetY}, W/F{rejoin.Water}/{rejoin.Food}");
                if(args.Contains("--adaptive-hormuz-aziza")&&rejoin.FleetX is >25784 and <25924&&rejoin.FleetY<7050)
                {
                    Hop(38,name,new[]{(25872,7064),(25784,7016),(25368,6712)},maneuver:true,atSea:true,maxTicks:2600);
                    return;
                }
                if(rejoin.FleetX is >25800 and <26125&&rejoin.FleetY<7100)
                {
                    Hop(38,name,new[]{(26048,7144),(25928,7144),(25368,6712)},maneuver:true,atSea:true,maxTicks:4200);
                    return;
                }
            }
            continue;
        }
        if(earlyE88SafeSail&&s.Pending.Screen is ScreenId.NavalBattleView or ScreenId.DuelView or ScreenId.BoardingView)return;
        bool foughtHere=s.Pending.Screen==ScreenId.NavalBattleView;
        if(watchCape&&foughtHere)
        {
            var bb=s.Screen.NavalBattle!;
            Console.WriteLine($"CAPE TYPE16 CONTACT t{w.WorldTick} {fleet.PosX}/{fleet.PosY} leg {idx} fatigue {fleet.Fatigue} own "+
                string.Join("|",bb.Ships.Where(x=>x.FleetId==w.PlayerFleetId).Select(x=>$"{x.SailorCount}/{x.Durability}"))+" enemy "+
                string.Join("|",bb.Ships.Where(x=>x.FleetId!=w.PlayerFleetId).Select(x=>$"{w.Fleets[x.FleetId].CommanderPersonId}@{w.Fleets[x.FleetId].PosX}/{w.Fleets[x.FleetId].PosY}:{x.SailorCount}/{x.Durability}")));
        }

        if(args.Contains("--med-65-bypass")&&id==17&&Have(182)&&!Have(193)){
            var f33=w.Fleets[33];
            var gap=Math.Max(Math.Abs(f33.PosX-fleet.PosX),Math.Abs(f33.PosY-fleet.PosY));
            if(n%32==0||gap<120||foughtHere)Console.WriteLine($"MED65 bypass t{w.WorldTick} leg{idx} own {fleet.PosX}/{fleet.PosY}, #33 {f33.PosX}/{f33.PosY} d{gap}, screen {s.Pending.Screen}");
            Need(!foughtHere,"Mediterranean bypass hit an optional battle and is not a successful checkpoint");
        }
        if((args.Contains("--africa-escort")||args.Contains("--combine-east-africa"))&&s.Pending.Screen==ScreenId.NavalBattleView&&(s.PlayedEvents.Contains(124)||args.Contains("--combine-east-africa")&&Have(197))){if(!args.Contains("--combine-east-africa")||!TryAfricaRetreat())RunAfricaBattle();}
        else TryAfricaRetreat();
        if (id==20 && foughtHere && args.Contains("--med-west182") && Have(182) && !Have(193) && s.Pending.Screen==ScreenId.OceanSceneView)
        {
            Console.WriteLine($"MED WEST t{w.WorldTick} #182 {Have(182)} E12 {s.PlayedEvents.Contains(12)} at {fleet.PosX}/{fleet.PosY} via Syracuse");
            Hop(17,"西拉庫薩",new[]{(23280,6280),(23120,6240),(21928,6240),(21736,5976),(21704,5880)},maneuver:true,atSea:true,maxTicks:2600);
            return;
        }
        if(!fiveIndiaActive&&foughtHere&&args.Contains("--carib-peace-escort")&&Have(193))
        {
            Need(new[]{192,193,194,196,197}.All(Have),"five proofs after Caribbean engagement");
            ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
            Need(ships.Length>0,"surviving active fleet");
            Console.WriteLine($"CARIB SURVIVORS t{w.WorldTick} {fleet.PosX}/{fleet.PosY}: "+string.Join("|",ships.Select(h=>$"{h.Durability}/{h.SailorCount}/{h.Water}/{h.Food}")));
            if(id==61&&s.PlayedEvents.Contains(185)&&fleet.PosY<7300)
            {
                Hop(61,name,new[]{(11336,7416),(10856,7416)},maneuver:true,atSea:true,radius:5,maxTicks:3200);
                return;
            }
            if(id==67&&s.PlayedEvents.Contains(181)&&!s.PlayedEvents.Contains(183)&&caribRecoveries==0&&!args.Contains("--porto-early-exit"))
            {
                caribRecoveries++;
                Hop(65,"委拉克路斯",new[]{(9552,7776),(9320,7816),(9304,7832)},maneuver:true,atSea:true,maxTicks:2300);
                Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
                if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
                Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
                if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
                Console.WriteLine($"CARIB REFILL t{w.WorldTick}: "+string.Join("|",ships.Select(h=>$"{h.Durability}/{h.SailorCount}/{h.Water}/{h.Food}")));
                Hop(id,name,path,maneuver:true,maxTicks:maxTicks);
                return;
            }
        }
        if(s.Pending.Kind!=PendingKind.YesNo)continue;
        if((id==35||fiveIndiaActive&&id is 34 or 36 or 37 or 74 or 75 or 76&&args.Contains("--india-cape-bypass"))&&(args.Contains("--east-india-full")||fiveIndiaActive)&&s.Pending.Text?.Contains("卡里比布")==true)
        {
            Yes();
            Need(s.Pending.Screen==ScreenId.VillageMenu,"real Benguela coast supply village");
            Do(new ChooseMenuItem(0));Do(new ChooseMenuItem(2));Do(new ChooseMenuItem(4));
            Log("Karibib supplies and repairs");
            continue;
        }
        if(s.Pending.Text?.Contains(name,StringComparison.Ordinal)==true)
        {
            Yes();Need(fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0,"named berth");
            Log(name);return;
        }
        if((id==35||id==33||karibib)&&args.Contains("--combine-east-africa")&&s.Pending.Text?.Contains("卡里比布",StringComparison.Ordinal)==true)
        {
            Yes();Need(s.Pending.Screen==ScreenId.VillageMenu,"Karibib public supply village");
            foreach(var text in new[]{"補給","修理船","出港"})
            {
                var m=s.Pending.MenuOptions?.FirstOrDefault(x=>x.Text==text&&x.Enabled);
                if(m!=null)Do(new ChooseMenuItem(m.Index));
            }
            Log("COMBINED Karibib public supply and repair");
            if(karibib){Console.WriteLine($"EAST RETURN Karibib refill t{w.WorldTick} at {fleet.PosX}/{fleet.PosY}, waypoint {idx}, fatigue {fleet.Fatigue}, live "+(fleet.MobileShipIds[0]<w.MobileShips.Length?w.MobileShips[fleet.MobileShipIds[0]].SailorCount:w.Ships[fleet.ShipInstanceIds[0]].SailorCount));karibib=false;if(idx<=2)idx=3;}
            else if(id==35&&idx==1||id==33&&idx==2)idx++;
            continue;
        }
        if(azores&&s.Pending.Text?.Contains("速亞群島",StringComparison.Ordinal)==true)
        {
            Yes();Need(s.Pending.Screen==ScreenId.VillageMenu,"Azores public village");
            Do(new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Text=="補給").Index));
            Log("Azores village public refill");
            Do(new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Text=="出港").Index));
            azores=false;if(id==63&&args.Contains("--atlantic-after-five"))idx=5;else if(idx==1)idx++;
            continue;
        }
        if((saekiActive&&s.Pending.Text?.Contains("馬尼拉")==true)||s.Pending.MsgId==99||s.Pending.MsgId is >=70 and <=76||id==41&&s.Pending.Text?.Contains("巴斯拉")==true)
        {Answer(false);continue;}
        Need(false,"unexpected arrival prompt");
    }
    Need(false,$"no arrival {name}; position {fleet.PosX}/{fleet.PosY}; waypoint {idx}; current W/F {s.Screen.Ocean?.Water}/{s.Screen.Ocean?.Food}");
}
static int Signed(int x)=>((x+128)&255)-128;
