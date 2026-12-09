using System;
using System.Collections.Generic;

namespace Uw4.Algo.Calculators;

/// <summary>
/// Projects one confirmed Core-quoted manual order before the game advances time.
/// The caller must supply a legal, already staged Core cart from the same market snapshot.
/// This does not open a shop, place orders, compute prices, or apply the world's next day.
/// </summary>
public static class ManualTradeSettlement
{
    public const long MaxGold = 99_999_999;

    public enum Status
    {
        Empty,
        InsufficientFunds,
        Declined,
        Settled,
        Unsupported,
        InvalidSnapshot
    }

    /// <summary>Tell the calculator what the requested projection would need to model.</summary>
    [Flags]
    public enum UnsupportedMode
    {
        None = 0,
        Bargaining = 1,
        SpecialSaleEffects = 2,
        PostAdvanceMarket = 4
    }

    public readonly record struct Hold(
        byte ShipSlot, byte CargoSlot, byte CommodityId, byte Grade, ushort BuyPrice);

    /// <summary>RowRemaining=null means the slot has no offer row in the staged cart.</summary>
    public readonly record struct Specialty(
        byte Slot, byte Stock, byte MonthlyBought, int FullSupply, int PlayerShare,
        int? RowRemaining, int BoughtCount, bool DoublePriceFlag);

    public sealed record Input(
        long Treasury, long QuotedBuyTotal, long QuotedSellTotal, bool Confirmed,
        IReadOnlyList<Hold> BeforeCargo, IReadOnlyList<Hold> StagedCargo,
        IReadOnlyList<Specialty> Specialties, UnsupportedMode Unsupported = UnsupportedMode.None);

    public sealed record Result(
        Status Status, long Treasury, IReadOnlyList<Hold> Cargo,
        IReadOnlyList<Specialty> Specialties, int AdvanceDaysRequested, bool RequiresCoreRequote);

    public static Result Evaluate(Input input)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.BeforeCargo);
        ArgumentNullException.ThrowIfNull(input.StagedCargo);
        ArgumentNullException.ThrowIfNull(input.Specialties);

        Result Unchanged(Status status) => new(
            status, input.Treasury, Snapshot(input.BeforeCargo), Snapshot(input.Specialties), 0, false);

        if (input.Unsupported != UnsupportedMode.None)
            return Unchanged(Status.Unsupported);

        if (!ValidGold(input.Treasury) || !ValidGold(input.QuotedBuyTotal)
            || !ValidGold(input.QuotedSellTotal) || !ValidSpecialties(input.Specialties))
            return Unchanged(Status.InvalidSnapshot);

        // Core SettlementRules.SettleTrade (fixed quotes): empty, funds, then confirmation.
        if (input.QuotedBuyTotal == 0 && input.QuotedSellTotal == 0)
            return Unchanged(Status.Empty);
        if (input.Treasury < Math.Max(0, input.QuotedBuyTotal - input.QuotedSellTotal))
            return Unchanged(Status.InsufficientFunds);
        if (!input.Confirmed)
            return Unchanged(Status.Declined);

        var specialties = new Specialty[input.Specialties.Count];
        for (int i = 0; i < specialties.Length; i++)
            specialties[i] = ApplySpecialty(input.Specialties[i]);

        long treasury = Math.Clamp(input.Treasury + input.QuotedSellTotal - input.QuotedBuyTotal, 0, MaxGold);
        return new(Status.Settled, treasury, Snapshot(input.StagedCargo),
            Array.AsReadOnly(specialties), AdvanceDaysRequested: 1, RequiresCoreRequote: true);
    }

    public static int NormalBuyQuota(Specialty slot)
    {
        long limit = (long)slot.PlayerShare * slot.FullSupply / 100 - slot.MonthlyBought;
        return (int)Math.Clamp(limit, 0, slot.Stock);
    }

    private static Specialty ApplySpecialty(Specialty slot)
    {
        if (slot.RowRemaining is not int remaining)
            return slot;

        // Core SettlementRules.UpdateSpecialtyStock: the trial exception is conditional,
        // and the remaining offer quantity is not generally the new physical stock.
        bool trialNotCounted = NormalBuyQuota(slot) == 0 && !slot.DoublePriceFlag
            && (remaining > 0 || slot.Stock == 0);
        int bought = trialNotCounted ? 0 : slot.BoughtCount;
        byte stock = slot.Stock == remaining ? slot.Stock : (byte)Math.Max(0, slot.Stock - bought);
        byte monthly = (byte)Math.Min(byte.MaxValue, (long)slot.MonthlyBought + bought);
        return slot with { Stock = stock, MonthlyBought = monthly };
    }

    private static bool ValidGold(long value) => value is >= 0 and <= MaxGold;

    private static bool ValidSpecialties(IReadOnlyList<Specialty> slots)
    {
        int seen = 0;
        foreach (var slot in slots)
        {
            if (slot.Slot >= 5 || slot.FullSupply < 0 || slot.PlayerShare is < 0 or > 100
                || slot.RowRemaining is < 0 || slot.BoughtCount < 0)
                return false;
            int flag = 1 << slot.Slot;
            if ((seen & flag) != 0)
                return false;
            seen |= flag;
        }
        return true;
    }

    private static IReadOnlyList<T> Snapshot<T>(IReadOnlyList<T> values)
    {
        var copy = new T[values.Count];
        for (int i = 0; i < copy.Length; i++)
            copy[i] = values[i];
        return Array.AsReadOnly(copy);
    }
}
