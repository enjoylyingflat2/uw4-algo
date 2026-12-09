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

    [Fact]
    public async Task OctoberMidnightRunsLedgerAndRequiresFreshOffer()
    {
        var w = WorldStore.Load(Path.Combine(RepoPaths.Saves, "london.json"));
        var r = new RuleBook(new RuleContext(w, BaseWorldCache.Texts, new YesNoQueuePrompt(), GameOptions.Original));
        var town = w.Towns[0];
        var slot = town.SpecialtySlots[2];
        town.EconomyDev = 9936;
        town.EconomyInvestAccum = 0;
        town.MilitaryInvestAccum = 0;
        foreach (var share in town.ForceShares) { share.ForceId = G.NoForce; share.SharePercent = 0; }
        town.ForceShares[0].ForceId = (byte)w.PlayerForceId;
        town.ForceShares[0].SharePercent = 20;
        slot.Stock = 70;
        slot.MonthlyBought = 6;
        slot.Flags = 0;
        slot.BaseBuyPrice = 485;
        town.CategoryPriceIndex[9] = 120;
        w.WorldTick = 13103; // Sep 30, last tick; end-of-month reports have already run.
        r.Cart.InitTradeCartOffers(0);
        var previous = w.TradeCart.SpecialtySlots[2].UnitBuyPrice;

        await r.Clock.AdvanceTickAsync();
        Assert.Equal(13104u, w.WorldTick);
        Assert.Equal((74, 0), ((int)slot.Stock, (int)slot.MonthlyBought));
        Assert.Equal(previous, w.TradeCart.SpecialtySlots[2].UnitBuyPrice);
        var activeShare = town.ForceShares.Where(s => s.ForceId == w.PlayerForceId).Sum(s => (int)s.SharePercent);
        Assert.Equal(activeShare * 74 / 100, r.Cart.GetBuyQuota(0, 2));

        r.Cart.InitTradeCartOffers(0);
        var charged = w.TradeCart.SpecialtySlots[2].UnitBuyPrice;
        Assert.Equal((uint)r.Prices.GetBuyPrice(0, 51, r.Specialty.GetSpecialtyGrade(0, 2)), charged);
        _output.WriteLine($"London Oct 1 tick {w.WorldTick}, stock {slot.Stock}, bought {slot.MonthlyBought}, share {activeShare}, quota {r.Cart.GetBuyQuota(0, 2)}, stale {previous}, refreshed {charged}, index {town.CategoryPriceIndex[9]}");
    }
}
