namespace Uw4.Algo.Calculators;

public static class FixedHorizonTradeComparison
{
    public readonly record struct Route(int LoopDays, int NetGoldPerLoop, int SetupDays = 0, int UpfrontGold = 0);
    public readonly record struct Result(int BaselineLoops, int CandidateLoops, long BaselineNetGold,
        long CandidateNetGold, int? MaxCandidateSetupDaysToTie, long? MaxCandidateUpfrontGoldToTie);

    /// <summary>Costs apply even with no completed loop. No partial cargo proceeds, changes in price,
    /// or working capital are modeled. Caller must supply all travel and operating costs.
    /// A null frontier means no nonnegative value can tie at the other fixed input.</summary>
    public static Result Evaluate(int horizonDays, Route baseline, Route candidate)
    {
        if (horizonDays < 0) throw new ArgumentOutOfRangeException(nameof(horizonDays));
        Validate(baseline, nameof(baseline));
        Validate(candidate, nameof(candidate));
        int Loops(Route r) => Math.Max(0, horizonDays - r.SetupDays) / r.LoopDays;
        int b = Loops(baseline), c = Loops(candidate);
        long baselineNet = (long)b * baseline.NetGoldPerLoop - baseline.UpfrontGold;
        long candidateGross = (long)c * candidate.NetGoldPerLoop;
        long threshold = baselineNet + candidate.UpfrontGold;
        int? maxDelay = null;
        if (threshold <= 0) maxDelay = horizonDays;
        else if (candidate.NetGoldPerLoop > 0)
        {
            long required = 1 + (threshold - 1) / candidate.NetGoldPerLoop;
            if (required <= horizonDays / candidate.LoopDays)
                maxDelay = horizonDays - ((int)required * candidate.LoopDays);
        }
        long cap = candidateGross - baselineNet;
        return new(b, c, baselineNet, candidateGross - candidate.UpfrontGold, maxDelay, cap >= 0 ? cap : null);
    }

    private static void Validate(Route r, string name)
    {
        if (r.LoopDays <= 0 || r.SetupDays < 0 || r.UpfrontGold < 0)
            throw new ArgumentOutOfRangeException(name);
    }
}
