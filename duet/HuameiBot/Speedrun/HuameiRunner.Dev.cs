using Uw4.Bot.Player;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// Development lever for a sea campaign once the share room is gone. Investing still works at any share (even 100%): the
/// gold goes to the town's pool, and on the 1st of the month the pool becomes development at band × step gold per point
/// (band = dev/1000 + 1, step 10 if one house holds 100%, else 20). Each house in the town then gains share% × Δdev / 2000
/// influence. In a port we own alone at dev 1,800 that is ~400-600 gold per influence point, so money buys #1 late game.
/// </summary>
public sealed partial class HuameiRunner
{
    private static readonly int DevMinShare = EnvInt("HM_DEV_MINSHARE", 50);
    private static readonly int DevVisitGold = EnvInt("HM_DEV_VISIT", 300_000);
    private static readonly bool DevOn = EnvInt("HM_DEV", 0) == 1;

    private static int DevAfterPool(int value, long pool, int step)
    {
        long amount = pool;
        while (amount > 0)
        {
            int band = value / 1000 + 1;
            long unit = (long)band * step;
            long take = Math.Max(1, amount / unit);
            long room = (long)band * 1000 - value;
            take = Math.Min(take, room);
            value += (int)take;
            amount -= take * unit;
        }
        return Math.Min(9999, value);
    }

    private int DevStep(int t) => W.Towns[t].ForceShares[0].ForceId != Uw4Constants.NO_FORCE && W.Towns[t].ForceShares[0].SharePercent == 100 ? 10 : 20;

    /// <summary>Influence we gain at the next month start from the pools already paid in this sea.</summary>
    private double DevPending(int region)
    {
        double sum = 0;
        foreach (int t in RegionTowns(region))
        {
            int sh = _planner.Share(t);
            if (sh <= 0) continue;
            var town = W.Towns[t];
            int st = DevStep(t);
            int g = DevAfterPool(town.EconomyDev, town.EconomyInvestAccum, st) - town.EconomyDev
                  + DevAfterPool(town.MilitaryDev, town.MilitaryInvestAccum, st) - town.MilitaryDev;
            sum += sh * g / 2000.0;
        }
        return sum;
    }

    /// <summary>Gold to pay into town t (eco, mil) and the influence it buys, within budget.</summary>
    private (double Gain, int EcoBags, int MilBags, long Gold) DevPlan(int t, long budget)
    {
        int sh = _planner.Share(t);
        if (sh < DevMinShare || budget <= 0 || (W.Towns[t].TownFlags & 4) != 0) return default;
        var town = W.Towns[t];
        int st = DevStep(t);
        int ecoStep = Math.Max(1, _planner.InvestStep(t));
        bool milOk = !SpeedrunGuards.IsMilitaryInvestForbidden(t) && town.MilitaryDev < 6900;
        int milStep = milOk ? Math.Max(1, R.Palace.MilitaryStep(t)) : int.MaxValue;
        int eNow = DevAfterPool(town.EconomyDev, town.EconomyInvestAccum, st);
        int mNow = DevAfterPool(town.MilitaryDev, town.MilitaryInvestAccum, st);
        long eGold = 0, mGold = 0, left = Math.Min(budget, DevVisitGold);
        // Spend on the cheaper band first, one 20-bag round at a time.
        for (int guard = 0; guard < 40 && left > 0; guard++)
        {
            long ePool = town.EconomyInvestAccum + eGold, mPool = town.MilitaryInvestAccum + mGold;
            int eDev = DevAfterPool(town.EconomyDev, ePool, st), mDev = DevAfterPool(town.MilitaryDev, mPool, st);
            long eUnit = (eDev / 1000 + 1) * (long)st, mUnit = milOk && mDev < 6900 ? (mDev / 1000 + 1) * (long)st : long.MaxValue;
            bool eco = eUnit <= mUnit;
            long round = Math.Min(left, 20L * (eco ? ecoStep : milStep));
            if (round < (eco ? ecoStep : milStep) || eDev >= 9900 && !eco) break;
            if (eco) eGold += round; else mGold += round;
            left -= round;
        }
        int eAfter = DevAfterPool(town.EconomyDev, town.EconomyInvestAccum + eGold, st);
        int mAfter = DevAfterPool(town.MilitaryDev, town.MilitaryInvestAccum + mGold, st);
        double gain = sh * ((eAfter - eNow) + (mAfter - mNow)) / 2000.0;
        return (gain, (int)(eGold / ecoStep), milOk ? (int)(mGold / milStep) : 0, eGold + mGold);
    }

    /// <summary>Best port for the development lever (influence per day of travel and menu time), or -1.</summary>
    private int DevTarget(int here, int region, long budget, int anchor, out double rate)
    {
        rate = 0;
        int best = -1;
        foreach (int t in RegionTowns(region))
        {
            if (t == here && _campTried.Contains(t) || Hostile(t)) continue;
            var pl = DevPlan(t, budget);
            if (pl.Gain <= 1) continue;
            double days = t == here ? 0 : _planner.Days(here, t);
            double back = anchor >= 0 && anchor != t ? _planner.Days(t, anchor) * CampAnchorW / 100.0 : 0;
            double r = pl.Gain / (days + 1 + (pl.EcoBags + pl.MilBags) / 20.0 + back);
            if (r > rate) { rate = r; best = t; }
        }
        return best;
    }

    /// <summary>True while the paid-in pools, once converted, still would not put us first by the margin.</summary>
    private bool DevNeedMore(int region)
        => Influence(region) + DevPending(region) < BestRival(region, out _) + CampMargin + EnvInt("HM_DEV_BUFFER", 150);
}
