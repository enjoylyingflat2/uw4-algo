namespace Uw4.Algo.Calculators;

/// <summary>Single-port player capture settlement only, pinned to Core 64abc277ad89.
/// No battle, capital, dissolution, influence, diplomacy or future-state prediction.</summary>
public static class ObservedPortSurrender
{
    // ForceId 26 is a known empty slot (the residual SharePercent is irrelevant).
    public readonly record struct Slot(int ForceId, int SharePercent);
    public readonly record struct Result(int LossPerOccupiedSlot, int PlayerGain,
        IReadOnlyDictionary<int, int> PositiveShares);

    /// <summary>Null means not determined from the supplied observations. Supply all three
    /// slots with visible owners, including known empty or occupied zero-share slots.</summary>
    public static Result? AfterConfirmedPlayerCapture(bool confirmedCapture, int playerForceId,
        IReadOnlyList<Slot>? allKnownSlots)
    {
        const int empty = 26;
        if (!confirmedCapture || playerForceId is < 0 or >= 24 || allKnownSlots?.Count != 3)
            return null;
        var owners = allKnownSlots.Where(s => s.ForceId != empty).ToArray();
        if (owners.Any(s => s.ForceId is < 0 or >= 24 || s.SharePercent is < 0 or > 100) ||
            owners.Select(s => s.ForceId).Distinct().Count() != owners.Length ||
            owners.Sum(s => s.SharePercent) > 100)
            return null;

        int loss = owners.Length == 0 ? 0 : 12 / owners.Length;
        var next = owners.Where(s => s.SharePercent > loss)
            .ToDictionary(s => s.ForceId, s => s.SharePercent - loss);
        // Losing our own positive slot can invoke the hidden last-port rescue/game-over flow.
        if (owners.Any(s => s.ForceId == playerForceId && s.SharePercent > 0 && s.SharePercent <= loss))
            return null;
        int gain = 0;
        if (next.Count < 3)
        {
            // With three valid, unique slots totaling <=100 and a <=2-slot remainder,
            // the 12/n deductions guarantee at least 10 vacancies. No hostile squeeze.
            if (100 - next.Values.Sum() < 10) return null;
            next[playerForceId] = next.GetValueOrDefault(playerForceId) + 10;
            gain = 10;
        }
        return new(loss, gain, next);
    }
}
