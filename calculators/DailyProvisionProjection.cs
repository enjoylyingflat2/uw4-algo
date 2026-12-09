using System;
using System.Collections.Generic;

namespace Uw4.Algo.Calculators;

/// <summary>
/// Projects only the provision debit of one Core midnight, conditional on supplied
/// per-hull demands. It neither rolls future demand nor projects final fatigue,
/// hazards, ship losses, voyage time, or sailing feasibility.
/// </summary>
public static class DailyProvisionProjection
{
    public const int FleetSlotCount = 5;

    /// <summary>
    /// Active hull's original slot and provisions, with water/food demands already
    /// resolved for this scenario. Omit empty slots and docked or towed vessels.
    /// </summary>
    public readonly record struct ActiveHull(
        int ShipSlot, int WaterBefore, int FoodBefore, int WaterDemand, int FoodDemand);

    public readonly record struct HullResult(
        int ShipSlot, int WaterAfter, int FoodAfter, int RatFoodLoss,
        bool LocalWaterShortage, bool LocalFoodShortage, int UnmetWaterDemand, int UnmetFoodDemand);

    public sealed record Result(
        IReadOnlyList<HullResult> Hulls, int TotalWater, int TotalFood, int TotalRatFoodLoss,
        bool AnyLocalWaterShortage, bool AnyLocalFoodShortage, int TotalUnmetWaterDemand,
        int TotalUnmetFoodDemand, int ShortageFatigueContribution);

    /// <summary>
    /// Result order is ascending fleet slot. At port there is no debit from this
    /// routine and no projected fatigue change. The contribution included here
    /// is only the additive at-sea penalty for local shortages, before clamping.
    /// </summary>
    public static Result Evaluate(IReadOnlyList<ActiveHull> hulls, bool atSea, bool ratInfestation = false)
    {
        ArgumentNullException.ThrowIfNull(hulls);

        var bySlot = new ActiveHull?[FleetSlotCount];
        var water = new int[FleetSlotCount];
        var food = new int[FleetSlotCount];
        foreach (var hull in hulls)
        {
            if (hull.ShipSlot is < 0 or >= FleetSlotCount || bySlot[hull.ShipSlot].HasValue
                || !ValidAmount(hull.WaterBefore) || !ValidAmount(hull.FoodBefore)
                || !ValidAmount(hull.WaterDemand) || !ValidAmount(hull.FoodDemand))
                throw new ArgumentException("Expected one valid hull with nonnegative provisions and demands per active slot.", nameof(hulls));

            bySlot[hull.ShipSlot] = hull;
            water[hull.ShipSlot] = hull.WaterBefore;
            food[hull.ShipSlot] = hull.FoodBefore;
        }

        var results = new List<HullResult>(FleetSlotCount);
        bool anyWater = false, anyFood = false;
        int totalUnmetWater = 0, totalUnmetFood = 0, totalRatFoodLoss = 0;
        if (atSea)
        {
            for (int i = 0; i < FleetSlotCount; i++)
            {
                if (bySlot[i] is not ActiveHull hull)
                    continue;

                // Rats affect this hull's current food on its own turn. Earlier
                // turns can already have borrowed from it.
                int loss = 0;
                if (ratInfestation)
                {
                    int remaining = food[i] * 95 / 100;
                    loss = food[i] - remaining;
                    food[i] = remaining;
                }

                bool localWater = water[i] < hull.WaterDemand;
                int unmetWater = Debit(water, i, hull.WaterDemand);
                bool localFood = food[i] < hull.FoodDemand;
                int unmetFood = Debit(food, i, hull.FoodDemand);

                anyWater |= localWater;
                anyFood |= localFood;
                totalUnmetWater += unmetWater;
                totalUnmetFood += unmetFood;
                totalRatFoodLoss += loss;
                // Following turns may still borrow from this hull: write final stock below.
                results.Add(new(i, 0, 0, loss, localWater, localFood, unmetWater, unmetFood));
            }
        }
        else
        {
            for (int i = 0; i < FleetSlotCount; i++)
                if (bySlot[i].HasValue)
                    results.Add(new(i, 0, 0, 0, false, false, 0, 0));
        }

        int totalWater = 0, totalFood = 0;
        for (int i = 0; i < results.Count; i++)
        {
            var hull = results[i];
            int finalWater = water[hull.ShipSlot], finalFood = food[hull.ShipSlot];
            results[i] = hull with { WaterAfter = finalWater, FoodAfter = finalFood };
            totalWater += finalWater;
            totalFood += finalFood;
        }

        return new(results.AsReadOnly(), totalWater, totalFood, totalRatFoodLoss, anyWater, anyFood,
            totalUnmetWater, totalUnmetFood, (anyWater ? 1 : 0) + (anyFood ? 1 : 0) + (anyWater && anyFood ? 1 : 0));
    }

    private static bool ValidAmount(int amount) => amount is >= 0 and <= ushort.MaxValue;

    private static int Debit(int[] stock, int self, int demand)
    {
        int deficit = Take(stock, self, demand);
        for (int donor = 0; donor < stock.Length && deficit > 0; donor++)
            if (donor != self)
                deficit = Take(stock, donor, deficit);
        return deficit;
    }

    private static int Take(int[] stock, int slot, int demand)
    {
        int taken = Math.Min(stock[slot], demand);
        stock[slot] -= taken;
        return demand - taken;
    }
}
