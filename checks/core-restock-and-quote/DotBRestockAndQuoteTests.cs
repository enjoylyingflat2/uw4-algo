using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Core.Tests.Infrastructure;
using Uw4.Data;

namespace Uw4.Core.Tests.Unit;

public sealed class DotBRestockAndQuoteTests
{
    private readonly ITestOutputHelper _output;
    public DotBRestockAndQuoteTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void LondonQuotaAndQuoteAreSeparateFromRestock()
    {
        var w = WorldStore.Load(Path.Combine(RepoPaths.Saves, "london.json"));
        var r = new RuleBook(new RuleContext(w, BaseWorldCache.Texts, new YesNoQueuePrompt(), GameOptions.Original));
        var town = w.Towns[0];
        var slot = town.SpecialtySlots[2];
        town.EconomyDev = 9936;
        foreach (var share in town.ForceShares) { share.ForceId = G.NoForce; share.SharePercent = 0; }
        town.ForceShares[0].ForceId = (byte)w.PlayerForceId;
        town.ForceShares[0].SharePercent = 20;
        slot.Stock = 70;
        slot.MonthlyBought = 6;
        slot.Flags = 0;
        slot.BaseBuyPrice = 485;
        town.CategoryPriceIndex[9] = 100;
        Assert.Equal(51, r.Specialty.GetSpecialtyCommodity(0, 2, true));

        uint Quote()
        {
            r.Cart.InitTradeCartOffers(0);
            return (uint)w.TradeCart.SpecialtySlots[2].UnitBuyPrice;
        }
        var old = Quote();
        r.TownEconomy.RestockTownSpecialties(0, 2);
        Assert.Equal((70, 6, 8), ((int)slot.Stock, (int)slot.MonthlyBought, r.Cart.GetBuyQuota(0, 2)));
        Assert.Equal(old, Quote());

        r.TownEconomy.RestockTownSpecialties(0, 9);
        Assert.Equal((74, 0, 14), ((int)slot.Stock, (int)slot.MonthlyBought, r.Cart.GetBuyQuota(0, 2)));
        Assert.Equal(old, Quote());

        town.CategoryPriceIndex[9] = 120;
        Assert.Equal(old, (uint)w.TradeCart.SpecialtySlots[2].UnitBuyPrice);
        var fresh = Quote();
        Assert.Equal((uint)r.Prices.GetBuyPrice(0, 51, r.Specialty.GetSpecialtyGrade(0, 2)), fresh);
        Assert.True(fresh > old);
        _output.WriteLine($"London true restock stock/bought/quota 70/6/8 -> 74/0/14; quote {old}; index 100->120 refreshed quote {fresh}");
    }
}
