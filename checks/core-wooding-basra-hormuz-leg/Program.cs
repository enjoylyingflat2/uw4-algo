using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(bool prepared in new[]{false,true})
foreach(bool buy in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.CurrentFacilityId=13;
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
        new FileWorldSource(data.SavesDir),data.Library,eventState:null,resumeFromSave:true);
    Drain(s);
    uint purchase=0, revenue=0;
    if(buy)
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
    uint? exhausted=null;
    int startingCrew=ships.Sum(h=>(int)h.SailorCount);
    for(int tick=0;tick<2000;tick++)
    {
        var v=s.Screen.Ocean??throw new InvalidOperationException($"Missing public ocean position: {Info(s)}");
        var p=plotted[leg];
        if(leg<plotted.Length-1 && Math.Abs(p.X-v.FleetX)<=12 && Math.Abs(p.Y-v.FleetY)<=12) p=plotted[++leg];
        int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
        Send(s,prepared?new SailStep(1):new SailStep(1,Heading:heading)); Drain(s);
        if(ships.Sum(h=>(int)h.Water)==0 || ships.Sum(h=>(int)h.Food)==0) exhausted??=w.WorldTick;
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
    var arrivedWater=string.Join(",",ships.Select(h=>h.Water)); var arrivedFood=string.Join(",",ships.Select(h=>h.Food)); int arrivedFatigue=fleet.Fatigue;
    if(buy)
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
    if(arrival!=expectedDock || w.WorldTick!=expectedDone || gold.TreasuryGold!=expectedGold ||
        exhausted!=expectedExhausted || ships.Sum(h=>(int)h.SailorCount)!=expectedCrew)
        throw new InvalidOperationException($"Fixed leg did not replay: {Info(s)}");
    Console.WriteLine($"Basra→Hormuz prepared={prepared} buy={buy}: start={start}, depart={depart}, dock={arrival}, done={w.WorldTick}; buy={purchase}, resupply={supply}, sell={revenue}, treasury={gold.TreasuryGold}; dock supplies={arrivedWater}/{arrivedFood}, fatigue={arrivedFatigue}; crew {startingCrew}->{ships.Sum(h=>(int)h.SailorCount)}; first exhaustion tick={exhausted}.");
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
