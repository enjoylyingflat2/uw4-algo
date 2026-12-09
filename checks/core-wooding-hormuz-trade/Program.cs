using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;

var data=BotSession.GameData.Load(args[0]);
const int cheese=8;
byte purchasedGrade=0; ushort recordedPrice=0;
foreach(bool commit in new[]{false,true})
{
    var w=AtTown(38);
    var s=OpenTrade(w);
    var g=w.Forces[w.PlayerForceId]; var hull=Hull(w);
    var offer=(s.Screen.Trading??throw new InvalidOperationException("Missing offers")).Offers.Single(o=>o.CommodityId==cheese);
    var stock=w.Towns[38].SpecialtySlots[offer.SlotIndex];
    int startStock=stock.Stock, startBought=stock.MonthlyBought; uint gold=g.TreasuryGold;
    if(offer.Price!=440 || offer.Grade!=5 || offer.DoublePrice || offer.Remaining<1)
        throw new InvalidOperationException($"Unexpected normal quote: {offer}");
    Send(s,new BuySpecialty(offer.OfferRow)); Drain(s);
    if(s.Screen.Trading?.TotalExpense!=440) throw new InvalidOperationException("Unexpected cart expense");
    Close(s,commit);
    int qty=hull.CargoSlots.Count(x=>x.CommodityId==cheese);
    if(qty!=(commit?1:0) || stock.Stock!=startStock-(commit?1:0) || stock.MonthlyBought!=startBought+(commit?1:0)
        || (commit?g.TreasuryGold>=gold:g.TreasuryGold!=gold))
        throw new InvalidOperationException($"Basra commit {commit}: gold {gold}->{g.TreasuryGold}, qty {qty}, stock {stock.Stock}, bought {stock.MonthlyBought}");
    if(commit)
    {
        var lot=hull.CargoSlots.Single(x=>x.CommodityId==cheese);
        purchasedGrade=lot.Grade; recordedPrice=lot.BuyPrice;
    }
    Console.WriteLine($"Basra commit={commit}: quote {offer.Price}, debit {gold-g.TreasuryGold}, cheese lots {qty}, stock {startStock}->{stock.Stock}.");
}
foreach(bool commit in new[]{false,true})
{
    var w=AtTown(41); // Separately constructed fixed Hormuz arrival; no voyage or save splice.
    var g=w.Forces[w.PlayerForceId]; var hull=Hull(w);
    var lot=hull.CargoSlots[0];
    lot.CommodityId=cheese; lot.Grade=purchasedGrade; lot.BuyPrice=recordedPrice;
    var s=OpenTrade(w);
    uint gold=g.TreasuryGold;
    Send(s,new MoveCargoToSell(0,0)); Drain(s);
    var quote=s.Screen.Trading?.TotalIncome;
    if(quote!=1383) throw new InvalidOperationException($"Unexpected public Hormuz quote {quote}");
    Close(s,commit);
    bool stillLoaded=hull.CargoSlots.Any(x=>x.CommodityId==cheese);
    if(stillLoaded==commit || (commit?g.TreasuryGold<=gold:g.TreasuryGold!=gold))
        throw new InvalidOperationException($"Hormuz commit {commit}: gold {gold}->{g.TreasuryGold}, cheese kept {stillLoaded}");
    Console.WriteLine($"Hormuz commit={commit}: quote {quote}, credit {g.TreasuryGold-gold}, cheese kept {stillLoaded}.");
}
World AtTown(int town)
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)town;
    w.Towns[town].TownFlags |= 2;
    w.CurrentFacilityId=13;
    return w;
}
Ship Hull(World w) => w.Ships[w.Fleets[w.PlayerFleetId].ShipInstanceIds[0]];
GameSession OpenTrade(World w)
{
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,eventState:null,resumeFromSave:true);
    Drain(s);
    Send(s,new EnterFacility(1)); Drain(s);
    Send(s,new SelectTradeMenu(0)); Drain(s);
    if(s.Pending.Screen!=ScreenId.TradingView) throw new InvalidOperationException($"Not trading: {s.Pending.Screen}");
    return s;
}
static void Close(GameSession s,bool commit)
{
    Send(s,commit?new ConfirmTrade():new CancelTrade()); Drain(s);
    if(commit)
    {
        if(s.Pending.Kind!=PendingKind.YesNo) throw new InvalidOperationException($"Missing confirmation: {s.Pending.Screen}");
        if(!s.AnswerYesNo(true).Accepted) throw new InvalidOperationException("Could not settle");
        Drain(s);
    }
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted) throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<200;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
