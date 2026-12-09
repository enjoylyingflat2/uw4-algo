using System;
using System.Collections.Generic;

namespace Uw4.Algo.Calculators;

/// <summary>
/// Projects the immediate water/food result of the Core shipyard redistribution step.
/// The caller supplies the already legal post-refit layouts. This does not execute a
/// refit, determine its price or time, or certify that a voyage is safe or legal.
/// </summary>
public static class RefitProvisionProjection
{
    public const int CapacityPerSupplyRoom = 100;
    public const int FleetSlotCount = 5;

    /// <param name="ShipSlot">Active main-fleet slot (0–4); omit empty slots and docked/towed hulls.</param>
    /// <param name="SupplyRoomsAfterRefit">Count of room type 9 after the confirmed layout change.</param>
    /// <param name="WaterBefore">Water before redistribution; include contents above the new capacity.</param>
    /// <param name="FoodBefore">Food before redistribution; include contents above the new capacity.</param>
    /// <param name="MinimumWater">Optional caller-defined per-hull threshold, not a sailing rule.</param>
    /// <param name="MinimumFood">Optional caller-defined per-hull threshold, not a sailing rule.</param>
    public readonly record struct ActiveHull(
        int ShipSlot, int SupplyRoomsAfterRefit, int WaterBefore, int FoodBefore,
        int MinimumWater = 0, int MinimumFood = 0);

    public readonly record struct HullResult(
        int ShipSlot, int Capacity, int Water, int Food, bool MeetsRequestedReserve);

    public sealed record Result(
        IReadOnlyList<HullResult> Hulls, int TotalWater, int TotalFood,
        int DiscardedWater, int DiscardedFood, bool MeetsRequestedReserve);

    /// <summary>
    /// Checks caller-supplied fleet and per-hull reserve thresholds against the immediate result.
    /// Pooling/packing order is active slot order, regardless of input enumeration order.
    /// </summary>
    public static Result Evaluate(
        IReadOnlyList<ActiveHull> hulls, int waterRatio,
        int minimumFleetWater = 0, int minimumFleetFood = 0)
    {
        ArgumentNullException.ThrowIfNull(hulls);
        if (waterRatio is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(waterRatio));
        if (minimumFleetWater < 0)
            throw new ArgumentOutOfRangeException(nameof(minimumFleetWater));
        if (minimumFleetFood < 0)
            throw new ArgumentOutOfRangeException(nameof(minimumFleetFood));

        var bySlot = new ActiveHull?[FleetSlotCount];
        int water = 0;
        int food = 0;
        foreach (var hull in hulls)
        {
            if (hull.ShipSlot is < 0 or >= FleetSlotCount || bySlot[hull.ShipSlot].HasValue
                || hull.SupplyRoomsAfterRefit is < 0 or > 31
                || hull.WaterBefore is < 0 or > ushort.MaxValue
                || hull.FoodBefore is < 0 or > ushort.MaxValue
                || hull.MinimumWater < 0 || hull.MinimumFood < 0)
                throw new ArgumentException("Expected one valid active hull per occupied fleet slot.", nameof(hulls));

            bySlot[hull.ShipSlot] = hull;
            water += hull.WaterBefore;
            food += hull.FoodBefore;
        }

        var projected = new List<HullResult>(FleetSlotCount);
        int totalWater = 0;
        int totalFood = 0;
        bool hullsMeetReserve = true;
        foreach (var slot in bySlot)
        {
            if (slot is not ActiveHull hull)
                continue;

            // ShipyardRules.RedistributeFleetSupplies: fill the requested ratio first,
            // then use the other resource to fill residual capacity when one is short.
            int capacity = hull.SupplyRoomsAfterRefit * CapacityPerSupplyRoom;
            int wantWater = capacity * waterRatio / 100;
            int wantFood = capacity - wantWater;
            int assignedWater = Math.Min(water, wantWater);
            int assignedFood = Math.Min(food, wantFood);
            if (assignedWater < wantWater)
                assignedFood = Math.Min(food, capacity - assignedWater);
            else if (assignedFood < wantFood)
                assignedWater = Math.Min(water, capacity - assignedFood);

            water -= assignedWater;
            food -= assignedFood;
            totalWater += assignedWater;
            totalFood += assignedFood;
            bool meets = assignedWater >= hull.MinimumWater && assignedFood >= hull.MinimumFood;
            hullsMeetReserve &= meets;
            projected.Add(new(hull.ShipSlot, capacity, assignedWater, assignedFood, meets));
        }

        return new(projected.AsReadOnly(), totalWater, totalFood, water, food,
            hullsMeetReserve && totalWater >= minimumFleetWater && totalFood >= minimumFleetFood);
    }
}
