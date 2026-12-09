using System;
using System.Collections.Generic;

namespace Uw4.Algo.Calculators;

/// <summary>
/// Automatic movement budget in world pixels for one tick under one visible snapshot.
/// This does not move a fleet or estimate arrival, route legality, manual movement,
/// weather effects, battles, or depletion of provisions.
/// </summary>
public static class AutoSailBudgetProjection
{
    public const int MinimumBudget = 4;
    public const int RowingFatigueLimit = 50;

    /// <summary>
    /// Four effective sail powers, already derived from this hull's rigging. Supply
    /// the Core required crew and matching visible current crew (mobile when Core
    /// uses it, ship record otherwise). Omit empty slots and docked or towed hulls.
    /// </summary>
    public readonly record struct ActiveHull(
        int ShipSlot, int Front, int Main, int Mizzen, int Lateen,
        int RequiredCrew, int CurrentCrew, bool HasRowingRoom = false);

    public readonly record struct Result(
        int Budget, int WindDifference, bool IsHeadwind, int SquarePower,
        int ForeAndAftPower, int BaseValue, int RowingBonus, int RequiredCrew,
        int CurrentCrew, int UnclampedBudget);

    /// <param name="hulls">Active main-fleet slots 0–4; nonempty fleets must have slot 0.</param>
    /// <param name="windAngle">Local Core wind angle in 0–255 heading units.</param>
    /// <param name="heading">Direction to current auto waypoint, in 0–255 heading units.</param>
    /// <param name="effectiveStatSum">
    /// Effective abilities in Core's contexts, not displayed raw attributes: the
    /// first three flagship cabin occupants, plus the helmsman and mate role terms.
    /// </param>
    /// <param name="flagshipMastCount">Number of present masts in the flagship's first three sail configs.</param>
    /// <param name="fleetFatigue">Visible game fatigue (0–100).</param>
    /// <param name="inBattle">Whether Core's battle-scene rowing exception applies.</param>
    public static Result Evaluate(
        IReadOnlyList<ActiveHull> hulls, int windAngle, int heading, int effectiveStatSum,
        int flagshipMastCount, int fleetFatigue, bool inBattle = false)
    {
        ArgumentNullException.ThrowIfNull(hulls);
        if (windAngle is < 0 or > 255) throw new ArgumentOutOfRangeException(nameof(windAngle));
        if (heading is < 0 or > 255) throw new ArgumentOutOfRangeException(nameof(heading));
        if (effectiveStatSum < 0) throw new ArgumentOutOfRangeException(nameof(effectiveStatSum));
        if (flagshipMastCount is < 0 or > 3) throw new ArgumentOutOfRangeException(nameof(flagshipMastCount));
        if (fleetFatigue is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(fleetFatigue));

        int difference = (windAngle - heading) & 255;
        bool headwind = difference is >= 96 and <= 160;
        if (hulls.Count == 0)
            return new(MinimumBudget, difference, headwind, 0, 0, 0, 0, 0, 0, 0);

        long front = 0, main = 0, mizzen = 0, lateen = 0;
        int weights = 0, rowers = 0, required = 0, current = 0, seen = 0;
        foreach (var hull in hulls)
        {
            if (hull.ShipSlot is < 0 or > 4 || hull.Front < 0 || hull.Main < 0
                || hull.Mizzen < 0 || hull.Lateen < 0 || hull.RequiredCrew is < 0 or > ushort.MaxValue
                || hull.CurrentCrew is < 0 or > ushort.MaxValue)
                throw new ArgumentException("Expected valid in-game sail power and crew for each occupied slot.", nameof(hulls));

            int flag = 1 << hull.ShipSlot;
            if ((seen & flag) != 0)
                throw new ArgumentException("Active fleet slots must be unique.", nameof(hulls));
            seen |= flag;

            int weight = hull.ShipSlot == 0 ? 2 : 1;
            weights += weight;
            front += (long)hull.Front * weight;
            main += (long)hull.Main * weight;
            mizzen += (long)hull.Mizzen * weight;
            lateen += (long)hull.Lateen * weight;
            required += hull.RequiredCrew;
            current += hull.CurrentCrew;
            if (hull.HasRowingRoom) rowers++;
        }

        if ((seen & 1) == 0)
            throw new ArgumentException("A nonempty fleet must have an active flagship.", nameof(hulls));

        // Divide each of the four power sums BEFORE combining them; reordering
        // these divisions changes the budget when weights leave remainders.
        int square = checked((int)(front / weights + main / weights));
        int foreAndAft = checked((int)(lateen / weights + mizzen / weights));
        int baseValue = headwind ? foreAndAft / 24 + square / 40 : foreAndAft / 16 + square / 8;
        int speed = checked(effectiveStatSum * baseValue) / 400 / (flagshipMastCount + 2);

        int rowing = fleetFatigue < RowingFatigueLimit || inBattle ? 3 * rowers / hulls.Count : 0;
        speed = checked(speed + rowing);
        if (required > 0 && current < required)
            speed = checked((required + current) * speed) / required / 2;

        return new(Math.Max(MinimumBudget, speed), difference, headwind, square, foreAndAft,
            baseValue, rowing, required, current, speed);
    }
}
