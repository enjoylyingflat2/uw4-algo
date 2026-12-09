using System;
using System.Collections.Generic;
using System.Linq;

namespace Uw4.Algo.Calculators;

/// <summary>Conditional whole-fleet stock bounds, not voyage time, local borrowing, hazards or an arrival guarantee.</summary>
public static class NominalProvisionHorizon
{
    private const int TicksPerDay = 48;

    public readonly record struct Window(long Minimum, long Maximum);
    public sealed record Result(
        bool Known, long? Midnights, Window? Water, Window? Food,
        long? MinimumStartPerResourceForPositiveFleetTotal, string? Warning);

    /// <param name="proposedTicks">Caller-supplied duration to compare; never inferred by this calculator.</param>
    /// <param name="ticksSinceMidnight">Start phase 0..47. Include a midnight on the final tick, never re-count the start.</param>
    /// <param name="effectiveCrewByActiveHull">One count for each sailing ship. Omit docked or towed ships. Must stay constant for this bound.</param>
    /// <param name="crewIsReliable">False if the displayed manifest may be stale or the sailors could change.</param>
    /// <param name="nominalRulesOnly">True only for the declared normal divisor-10, no rats/extra loss/skill or food-saver modifier scenario.</param>
    public static Result Evaluate(int proposedTicks, int? ticksSinceMidnight, int water, int food,
        IReadOnlyList<int>? effectiveCrewByActiveHull, bool crewIsReliable, bool nominalRulesOnly)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(proposedTicks);
        ArgumentOutOfRangeException.ThrowIfNegative(water);
        ArgumentOutOfRangeException.ThrowIfNegative(food);
        if (ticksSinceMidnight is < 0 or >= TicksPerDay)
            throw new ArgumentOutOfRangeException(nameof(ticksSinceMidnight));
        if (effectiveCrewByActiveHull is not null &&
            (effectiveCrewByActiveHull.Count is < 1 or > 5 || effectiveCrewByActiveHull.Any(n => n < 0)))
            throw new ArgumentOutOfRangeException(nameof(effectiveCrewByActiveHull));

        long? nights = ticksSinceMidnight is int phase ? (phase + (long)proposedTicks) / TicksPerDay : null;
        if (nights is null)
            return new(false, null, null, null, null, "Midnight phase not supplied.");
        if (!crewIsReliable || effectiveCrewByActiveHull is null)
            return new(false, nights, null, null, null, "Effective per-hull sailors are unknown or may change.");
        if (!nominalRulesOnly)
            return new(false, nights, null, null, null, "Sea state, extra losses or consumption modifiers may change the debit.");

        long low = 0, high = 0;
        foreach (int crew in effectiveCrewByActiveHull)
        {
            low += crew / 10;
            high += (crew + 9L) / 10;
        }
        long minDebit = low * nights.Value, maxDebit = high * nights.Value;
        Window Stock(int initial) => new(Math.Max(0, initial - maxDebit), Math.Max(0, initial - minDebit));
        return new(true, nights, Stock(water), Stock(food), maxDebit + 1, null);
    }
}
