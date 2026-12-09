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

    public readonly record struct ObservedCycle(int Ticks, int NetGold, int PeakCashDraw);
    public readonly record struct ObservedResult(int Loops, long CashGold, long SpendableGold, int CompletedTick, ObservedStop Stop);
    public enum ObservedStop { Deadline, CashFloor, NoMoreObservations }

    /// <summary>Only supplied sequential observations are used; no repeat or partial proceeds.
    /// PeakCashDraw is the largest observed cash decrease from that cycle's start.
    /// A setup or loop is not started if it will not complete before the deadline,
    /// or if its required cash would leave less than reserveGold. UpfrontGold is a single
    /// modeled setup debit; callers need separate evidence if setup itself temporarily draws more.</summary>
    public static ObservedResult EvaluateObserved(int startTick, int deadlineTick, long initialGold,
        int reserveGold, int setupTicks, int upfrontGold, IReadOnlyList<ObservedCycle> cycles)
    {
        ArgumentNullException.ThrowIfNull(cycles);
        if (startTick < 0 || deadlineTick < startTick || initialGold < 0 || reserveGold < 0 ||
            setupTicks < 0 || upfrontGold < 0)
            throw new ArgumentException("Invalid tick or cash inputs.");
        foreach (var c in cycles)
            if (c.Ticks <= 0 || c.PeakCashDraw < Math.Max(0L, -(long)c.NetGold))
                throw new ArgumentException("Cycle cash draw must cover at least its end loss.", nameof(cycles));

        int count = 0, tick = startTick;
        long cash = initialGold;
        foreach (var c in cycles)
        {
            long cost = count == 0 ? upfrontGold : 0;
            long neededTicks = (long)c.Ticks + (count == 0 ? setupTicks : 0);
            if (neededTicks > deadlineTick - (long)tick)
                return new(count, cash, Math.Max(0, cash - reserveGold), tick, ObservedStop.Deadline);
            if (cash < cost + reserveGold + c.PeakCashDraw)
                return new(count, cash, Math.Max(0, cash - reserveGold), tick, ObservedStop.CashFloor);
            cash = checked(cash - cost + c.NetGold);
            tick += (int)neededTicks;
            count++;
        }
        return new(count, cash, Math.Max(0, cash - reserveGold), tick, ObservedStop.NoMoreObservations);
    }

    private static void Validate(Route r, string name)
    {
        if (r.LoopDays <= 0 || r.SetupDays < 0 || r.UpfrontGold < 0)
            throw new ArgumentOutOfRangeException(name);
    }
}

