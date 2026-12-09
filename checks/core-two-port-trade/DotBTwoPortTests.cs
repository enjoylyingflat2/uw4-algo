using System.Text.Json;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Core.Tests.Infrastructure;
using Uw4.Data;

namespace Uw4.Core.Tests.Unit;

public sealed class DotBTwoPortTests
{
    [Fact]
    public async Task SecondCircuitKeepsFirstCircuitMarketState()
    {
        var w = WorldStore.Load(Path.Combine(RepoPaths.Saves, "london.json"));
        var yes = JsonSerializer.Deserialize<JsonElement>("true");
        var prompt = new ScriptedPrompt(Enumerable.Repeat(new PromptAnswer { Prompt = "AskYesNo", Answer = yes }, 4));
        var r = new RuleBook(new RuleContext(w, BaseWorldCache.Texts, prompt, GameOptions.RequestOnly));
        var fleet = w.Fleets[w.PlayerFleetId];
        var ship = w.Ships[fleet.ShipInstanceIds[0]];
        var force = w.Forces[w.PlayerForceId];
        ship.RoomTypes[0] = G.CargoRoomType;
        foreach (var cargo in ship.CargoSlots) cargo.CommodityId = G.NoCommodity;
        w.TradeCart.BargainDone = 1;
        for (int port = 0; port <= 1; port++)
        {
            var town = w.Towns[port];
            town.EconomyDev = 9936;
            foreach (var share in town.ForceShares) { share.ForceId = G.NoForce; share.SharePercent = 0; }
            town.ForceShares[0].ForceId = (byte)w.PlayerForceId;
            town.ForceShares[0].SharePercent = 20;
            foreach (var trend in town.TrendSlots) trend.CommodityId = G.NoCommodity;
        }
        var a = w.Towns[0].SpecialtySlots[2];
        a.Stock = 70; a.MonthlyBought = 6; a.Flags = 0; a.BaseBuyPrice = 485;
        var baseB = w.TownStatics[1].SpecialtySlots[0];
        baseB.CommodityId = 47; baseB.RequiredDev = 2000; baseB.BaseSupply = 25;
        var b = w.Towns[1].SpecialtySlots[0];
        b.Stock = 70; b.MonthlyBought = 0; b.Flags = 0; b.BaseBuyPrice = 345;

        void Open(int port)
        {
            fleet.CurrentTownId = (byte)port; // Isolate market behavior; does not simulate sailing.
            r.Cart.InitTradeCartOffers(port);
            r.Cart.InitTradeCart(port);
            r.Cart.SelectShip(0);
        }
        void Buy(int slot)
        {
            int row = Array.FindIndex(w.TradeCart.OfferRows, offer => offer.SlotIndex == (uint)slot);
            Assert.True(row >= 0);
            r.Cart.BuySpecialty(row);
            Assert.True(w.TradeCart.TotalExpense > 0, $"slot {slot}, row {row}, remains {w.TradeCart.OfferRows[row].RemainingBuyable}, price {w.TradeCart.SpecialtySlots[slot].UnitBuyPrice}, cargo rooms {ship.RoomTypes.Count(a => a == G.CargoRoomType)}, selected {w.TradeCart.SelectedShipSlot}");
        }
        void Sell(byte id)
        {
            Assert.Equal(id, ship.CargoSlots[0].CommodityId);
            r.Cart.MoveCargoToSell(0, 0);
            Assert.True(w.TradeCart.TotalIncome > 0);
        }
        async Task Settle(int port)
        {
            long expected = (long)force.TreasuryGold + w.TradeCart.TotalIncome - w.TradeCart.TotalExpense;
            Assert.Equal(0, await r.Settlement.SettleTrade(port));
            Assert.Equal(expected, (long)force.TreasuryGold);
        }
        (int, int, int) A() => ((int)a.Stock, (int)a.MonthlyBought, r.Cart.GetBuyQuota(0, 2));

        Open(0); Assert.Equal((70,6,8), A()); Buy(2); await Settle(0);
        Assert.Equal((69,7,7), A()); Assert.Equal((70,0), ((int)b.Stock, (int)b.MonthlyBought));
        Open(1); Sell(51); Buy(0); await Settle(1);
        Assert.Equal((69,7,7), A()); Assert.Equal((69,1), ((int)b.Stock, (int)b.MonthlyBought));
        Open(0); Sell(47); await Settle(0);
        Assert.Equal((69,7,7), A()); Assert.Equal(G.NoCommodity, ship.CargoSlots[0].CommodityId);
        Open(0);
        Assert.Equal((uint)r.Prices.GetBuyPrice(0, 51, r.Specialty.GetSpecialtyGrade(0, 2)), w.TradeCart.SpecialtySlots[2].UnitBuyPrice);
        Buy(2); await Settle(0);
        Assert.Equal((68,8,6), A()); Assert.Equal((69,1), ((int)b.Stock, (int)b.MonthlyBought));
        Assert.Empty(prompt.Errors); Assert.Equal(0, prompt.Remaining);
    }
}
