using System;
using System.Collections.Generic;
using System.Linq;
using Point = Uw4.Algo.Calculators.AutoSailMovementProjection.Point;

namespace Uw4.Algo.Calculators;

/// <summary>Conditional auto movement over one leg with fixed per-frame budgets and
/// supplied midnight demands. No encounters, elapsed-time pauses, manual fallback,
/// weather, fatigue, docking, or RNG are projected.</summary>
public static class FixedAutoSailLegProjection
{
    public const int TicksPerDay = 48;
    public enum Stop { ForecastEnded, MissingMidnightScenario, OutOfSupply, Arrived }
    public readonly record struct Stock(int ShipSlot, int Water, int Food);
    public readonly record struct Demand(int ShipSlot, int Water, int Food);
    public sealed record Midnight(IReadOnlyList<Demand> Demands, bool RatInfestation = false);
    public sealed record Result(Stop Reason, int WorldTick, int ElapsedTicks, Point Position,
        int? NextTargetIndex, IReadOnlyList<Stock> Stocks);

    public static Result Evaluate(int startTick, IReadOnlyList<Point> nodes, int target, Point position,
        IReadOnlyList<Stock> startingStocks, IReadOnlyList<int> budgets,
        IReadOnlyDictionary<int, Midnight> midnightByTick)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(startingStocks);
        ArgumentNullException.ThrowIfNull(budgets);
        ArgumentNullException.ThrowIfNull(midnightByTick);
        if (startTick < 0) throw new ArgumentOutOfRangeException(nameof(startTick));
        if (target < 1 || target >= nodes.Count) throw new ArgumentOutOfRangeException(nameof(target));
        var stocks = startingStocks.OrderBy(s => s.ShipSlot).ToArray();
        if (stocks.Length == 0 || stocks.DistinctBy(s => s.ShipSlot).Count() != stocks.Length ||
            stocks.Any(s => s.ShipSlot is < 0 or >= DailyProvisionProjection.FleetSlotCount ||
                s.Water is < 0 or > ushort.MaxValue || s.Food is < 0 or > ushort.MaxValue))
            throw new ArgumentException("Expected valid stock for each active hull.", nameof(startingStocks));

        int tick = startTick;
        Result Finish(Stop reason, int? next) =>
            new(reason, tick, tick - startTick, position, next, Array.AsReadOnly(stocks));
        foreach (int budget in budgets)
        {
            if (budget < AutoSailBudgetProjection.MinimumBudget)
                throw new ArgumentOutOfRangeException(nameof(budgets));
            int nextTick = checked(tick + 1);
            if (nextTick % TicksPerDay == 0)
            {
                if (!midnightByTick.TryGetValue(nextTick, out var midnight))
                    return Finish(Stop.MissingMidnightScenario, target);
                var demands = midnight.Demands.ToDictionary(d => d.ShipSlot);
                if (demands.Count != stocks.Length || stocks.Any(s => !demands.ContainsKey(s.ShipSlot)))
                    throw new ArgumentException("Midnight demands must match the active slots.", nameof(midnightByTick));
                var input = stocks.Select(s => new DailyProvisionProjection.ActiveHull(
                    s.ShipSlot, s.Water, s.Food, demands[s.ShipSlot].Water, demands[s.ShipSlot].Food)).ToArray();
                var debit = DailyProvisionProjection.Evaluate(input, atSea: true, midnight.RatInfestation);
                stocks = debit.Hulls.Select(h => new Stock(h.ShipSlot, h.WaterAfter, h.FoodAfter)).ToArray();
            }
            tick = nextTick;
            if (stocks.All(s => s.Water == 0) || stocks.All(s => s.Food == 0))
                return Finish(Stop.OutOfSupply, null);

            var move = AutoSailMovementProjection.Evaluate(nodes, target, position, budget);
            position = move.Position;
            if (move.Arrived) return Finish(Stop.Arrived, null);
            target = move.NextTargetIndex!.Value;
        }
        return Finish(Stop.ForecastEnded, target);
    }
}
