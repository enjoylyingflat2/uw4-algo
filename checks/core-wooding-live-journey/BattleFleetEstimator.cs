using System;
using System.Linq;
using System.Collections.Generic;
using Uw4.Core.Rules;
using Uw4.Data;
using Uw4.Core.Text;

public sealed record BattleShipEstimate(int ShipId, int? Hull, int? Crew, bool IsLive);
public sealed record BattleFleetEstimate(IReadOnlyList<BattleShipEstimate> Ships, bool IsLive)
{
    public int Count => Ships.Count;
    public int? Hull => Ships.All(x => x.Hull.HasValue) ? Ships.Sum(x => x.Hull!.Value) : null;
    public int? Crew => Ships.All(x => x.Crew.HasValue) ? Ships.Sum(x => x.Crew!.Value) : null;
}

public static class BattleFleetEstimator
{
    private const int Empty = 208, Slots = 5;

    // Read only. Valid for a fleet, not port-defense lottery / story replacements.
    public static BattleFleetEstimate? EstimateActualBattleFleet(World world, GameTexts texts,
        ShipRules shipRules, int fleetId)
    {
        if ((uint)fleetId >= world.Fleets.Length) return null;
        var fleet = world.Fleets[fleetId];
        var roster = fleet.ShipInstanceIds.Take(Slots).Where(id => id != Empty).ToArray();
        for (int p = 0; p < world.BattleParticipantSlots.Length; p++)
        {
            if (world.BattleParticipantSlots[p].FleetId != fleetId) continue;
            var snapshot = world.MobileShips.Skip(p*Slots).Take(Slots).ToArray();
            var live = new List<BattleShipEstimate>();
            // Slot assignment and fleet back-references both must match; empty slots
            // can retain stale MobileShip data, and template IDs can repeat.
            bool match = snapshot.Length == Slots;
            for (int k = 0; k < Slots && match; k++)
            {
                int id = fleet.ShipInstanceIds[k];
                if (id == Empty) continue;
                var m = snapshot[k];
                if (fleet.MobileShipIds[k] != p*Slots+k || m.ShipSlot != id) {match=false; break;}
                if (m.BattleState is not (4 or 5 or 6))
                    live.Add(new(id, m.Durability, m.SailorCount, true));
            }
            if (match && roster.Length > 0) return new(live, true);
        }

        return new(roster.Select(id =>
        {
            if (id < 100 && id < world.Ships.Length)
            {
                var ship = world.Ships[id];
                return new BattleShipEstimate(id, ship.Durability, ship.SailorCount, false);
            }
            int index = id - 100;
            if (index < 0 || index >= texts.Battle.NpcShips.Count)
                return new BattleShipEstimate(id, null, null, false);
            var t = texts.Battle.NpcShips[index];
            if (t.ShipTypeId >= 39 || !texts.ShipTypeStats.ContainsKey(t.ShipTypeId))
                return new BattleShipEstimate(id, null, null, false);
            var shipConfig = new Ship { ShipTypeId = t.ShipTypeId, EquipmentFlags = t.EquipmentFlags,
                SpecialFlags = 13, RoomTypes = t.RoomTypes,
                SailConfig = t.SailConfig is {Length:3} ? t.SailConfig
                    : (texts.Battle.ShipTypeSailConfigs.TryGetValue(t.ShipTypeId, out var cfg) ? cfg : new byte[3]) };
            return new BattleShipEstimate(id, shipRules.MaxDurability(shipConfig),
                shipRules.MaxCrewCapacity(shipConfig), false);
        }).ToArray(), false);
    }
}
