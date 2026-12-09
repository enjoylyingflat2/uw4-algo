using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(bool buy in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_0.json"));
    w.CurrentFacilityId=13;
    var fleet=w.Fleets[w.PlayerFleetId];
    if(fleet.CurrentTownId!=11) throw new InvalidOperationException("Not Lisbon");
    var hull=w.Ships[fleet.ShipInstanceIds[0]];
    hull.SailorCount=16;
    int survey=Array.IndexOf(hull.RoomTypes,(byte)3);
    if(survey<0)throw new InvalidOperationException("No survey cabin");
    w.FlagshipCabinPersonIds[survey]=1; // Same explicit crew preparation in both fixed fixtures.
    var gold=w.Forces[w.PlayerForceId];
    uint start=w.WorldTick, startGold=gold.TreasuryGold;
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,eventState:null,resumeFromSave:true);
    Drain(s);
    uint purchase=0, revenue=0;
    if(buy)
    {
        Trade(s);
        var offer=s.Screen.Trading!.Offers.Single(o=>o.CommodityId==82);
        Send(s,new BuySpecialty(offer.OfferRow)); Drain(s);
        uint before=gold.TreasuryGold;
        Confirm(s);
        purchase=before-gold.TreasuryGold;
        if(hull.CargoSlots.Count(c=>c.CommodityId==82)!=1) throw new InvalidOperationException("Almonds not loaded");
        Send(s,new SelectTradeMenu(3)); Drain(s);
    }
    Send(s,new EnterFacility(3)); Drain(s);
    if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54) Yes(s);
    if(s.Pending.Screen!=ScreenId.PierMenu || hull.Water==0 || hull.Food==0)
        throw new InvalidOperationException($"Supply did not settle: {Info(s)}");
    uint supply=startGold-purchase-gold.TreasuryGold;
    Send(s,new SelectPierMenu(0)); Drain(s);
    Send(s,new SelectDepartMenu(1)); Drain(s);
    if(s.Pending.Kind!=PendingKind.AutoSailTarget)throw new InvalidOperationException($"No auto sail selector: {Info(s)}");
    Send(s,new OpenRouteMapTownInfo(12));
    if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null)Send(s,new PickRouteMapOverlap(0));
    Send(s,new ConfirmAutoSailMove()); Drain(s);
    if(s.Pending.Screen!=ScreenId.OceanSceneView)throw new InvalidOperationException($"Departure failed: {Info(s)}");
    uint depart=w.WorldTick;
    for(int tick=0;tick<2000;tick++)
    {
        Send(s,new SailStep(1)); Drain(s);
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            if(s.Pending.Text?.Contains("休達",StringComparison.Ordinal)!=true)
                throw new InvalidOperationException($"Unexpected sea question: {Info(s)}");
            Yes(s); break;
        }
        if(s.Pending.Screen!=ScreenId.OceanSceneView)throw new InvalidOperationException($"Unexpected sea state: {Info(s)}");
    }
    if(fleet.CurrentTownId!=12 || (fleet.NavigationFlags&8)!=0)throw new InvalidOperationException($"No confirmed Ceuta docking: {Info(s)}");
    uint arrival=w.WorldTick, arrivalGold=gold.TreasuryGold;
    var arrivedWater=hull.Water; var arrivedFood=hull.Food; int arrivedFatigue=fleet.Fatigue;
    if(buy)
    {
        Trade(s);
        int lot=Array.FindIndex(hull.CargoSlots,c=>c.CommodityId==82);
        if(lot<0)throw new InvalidOperationException("Cargo lost en route");
        Send(s,new MoveCargoToSell(0,lot)); Drain(s);
        Confirm(s);
        revenue=gold.TreasuryGold-arrivalGold;
        if(hull.CargoSlots.Any(c=>c.CommodityId==82))throw new InvalidOperationException("Almonds not sold");
    }
    if(depart!=(buy?48u:0u)||arrival!=(buy?239u:191u)||w.WorldTick!=(buy?287u:191u)||supply!=100||gold.TreasuryGold!=(buy?30634u:29900u)) throw new InvalidOperationException($"Fixed closed leg did not replay: {Info(s)}");
    Console.WriteLine($"Lisbon→Ceuta buy={buy}: start={start}, depart={depart}, dock={arrival}, done={w.WorldTick}; buy={purchase}, resupply={supply}, sell={revenue}, treasury={gold.TreasuryGold}; dock supplies={arrivedWater}/{arrivedFood}, fatigue={arrivedFatigue}.");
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
static string Info(GameSession s)=>$"tick={s.World.WorldTick}, {s.Pending.Kind}/{s.Pending.Screen} {s.Pending.MsgId} {s.Pending.Text}";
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
