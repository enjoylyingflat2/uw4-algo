namespace Uw4.Algo.Calculators;

/// <summary>Immediate reformation after full NPC leader-fleet loss; not battle odds or later reinforcement.</summary>
public static class LeaderFleetRebuildGate
{
    public enum Result { Unknown, CannotRebuild, CanRebuild }

    // Null minimum means unavailable; absence means a verified empty template list.
    public static Result Evaluate(bool? hasValidCapital, uint? goldLower, uint? goldUpper,
        uint? cheapestTemplate, bool noValidTemplates, bool? hasEligibleDonor)
    {
        if (goldLower > goldUpper || (noValidTemplates && cheapestTemplate.HasValue))
            throw new ArgumentException("Contradictory bounds or template facts.");

        if (hasValidCapital == false) return Result.CannotRebuild;
        if (hasValidCapital is null) return Result.Unknown;
        if (hasEligibleDonor == true) return Result.CanRebuild;

        if (cheapestTemplate is uint cost && goldLower is uint low && low > (ulong)cost + 1000)
            return Result.CanRebuild;

        bool cannotBuy = noValidTemplates
            || (goldUpper is uint high && high <= (ulong)(cheapestTemplate ?? 0) + 1000);
        if (cannotBuy && hasEligibleDonor == false) return Result.CannotRebuild;
        return Result.Unknown;
    }
}
