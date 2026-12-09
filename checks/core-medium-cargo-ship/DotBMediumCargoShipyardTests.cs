using Uw4.Core.Persistence;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Core.Tests.Infrastructure;
using Uw4.Data;

namespace Uw4.Core.Tests.Unit;

public sealed class DotBMediumCargoShipyardTests
{
    [Fact]
    public async Task LisbonType21StandardQuoteRefitRefundAndCustomQuote()
    {
        const int townId = 11, medium = 21;
        var w = WorldStore.Load(Path.Combine(RepoPaths.Saves, "newgame_0.json"));
        var town = w.Towns[townId];
        town.MarketFlag = 12; // Pin a neutral ship price factor; no live forecast.
        var gold = w.Forces[w.PlayerForceId];
        Assert.Equal(30000u, gold.TreasuryGold);
        var r = new RuleBook(new RuleContext(w, BaseWorldCache.Texts, new YesNoQueuePrompt(), GameOptions.Original));
        var yard = r.Shipyard;
        Assert.DoesNotContain(yard.BuildableSpecs(townId, 1), s => s.Id == 25);
        var spec = Assert.Single(yard.BuildableSpecs(townId, 1), s => s.Id == medium);
        var standard = Assert.Single(yard.StandardShipChoices(townId), s => s.ShipTypeId == medium);
        Assert.Equal(12200L, standard.Price);
        Assert.Equal(standard.Price, yard.StandardShipChoices(townId).Where(s => yard.BuildableSpecs(townId, 1).Any(x => x.Id == s.ShipTypeId)).Min(s => s.Price));

        int shipId = yard.CreateShip(townId, spec, "DotB Standard");
        Assert.True(shipId >= 0);
        var ship = w.Ships[shipId];
        Assert.Equal(30000u, gold.TreasuryGold); // CreateShip is not the UI debit.
        Assert.DoesNotContain(w.PendingEvents, e => e.Type == "AdvanceDays");
        Assert.Equal((2, 2, 1), (ship.RoomTypes.Count(x => x == 10), ship.RoomTypes.Count(x => x == 9), ship.RoomTypes.Count(x => x == 8)));
        var session = new RemodelSession(shipId, ship.SailConfig, ship.EquipmentFlags, ship.RoomTypes,
            ship.CannonId, ship.Name, Array.Empty<int>(), sizeClass: 1);
        Assert.Equal(((byte)8, (byte)7, (byte)21), (session.Rooms[11], session.Rooms[22], session.Rooms[24]));
        foreach (int slot in new[] { 11, 22, 24 })
        {
            for (int i = 0; i < 4 && session.Rooms[slot] != 10; i++) Assert.True(session.Apply(slot));
            Assert.Equal(10, session.Rooms[slot]);
        }
        var plan = session.ToPlan();
        Assert.Equal(-1400L, yard.RemodelRawCost(townId, ship, plan));
        Assert.True(await yard.ApplyRemodel(townId, shipId, plan));
        Assert.Equal(31400u, gold.TreasuryGold);
        Assert.Equal((5, 2, 0), (ship.RoomTypes.Count(x => x == 10), ship.RoomTypes.Count(x => x == 9), ship.RoomTypes.Count(x => x == 8)));
        Assert.Equal((byte)11, ship.RoomTypes[17]);
        Assert.Equal(50, r.Ships.RequiredCrew(ship));
        Assert.Equal(2, Assert.Single(w.PendingEvents, e => e.Type == "AdvanceDays").Days);

        var cloneChoice = Assert.Single(yard.BuyCustomCandidates(townId), s => s.ShipId == shipId);
        Assert.Equal(9400L, cloneChoice.Price);
        Assert.Equal(2, yard.CalcCustomPrepDays(shipId));
        int cloneId = yard.CreateShip(townId, spec, "DotB Copy", ship);
        Assert.True(cloneId >= 0 && cloneId != shipId);
        var clone = w.Ships[cloneId];
        Assert.Equal(ship.CannonId, clone.CannonId);
        Assert.Equal(ship.RoomTypes, clone.RoomTypes);
        Assert.Equal((0, 0, 0), ((int)clone.SailorCount, (int)clone.Water, (int)clone.Food));
    }
}
