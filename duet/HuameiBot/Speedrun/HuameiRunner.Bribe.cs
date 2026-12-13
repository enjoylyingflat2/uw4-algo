using Uw4.Bot.Player;
using Uw4.Core;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// Removing a house at peace with tavern bribes (plan 9, staff scheming ≥ 200). A success moves 1..5 of its points in the target
/// port to us for the port's eco+mil development (halved when we hold no share there), and works on a port it owns outright.
/// A negative share change has no fleet floor (TownShareRules.RecalcTownShares), so bribing each of its ports to 0 dissolves it
/// without a war: no siege, no re-squeeze, and its treasury is never spent against us.
/// </summary>
public sealed partial class HuameiRunner
{
    private static readonly bool BribeMode = EnvInt("HM_BRIBE_HOUSE", 0) == 1;
    private static int BribesPerVisit => EnvInt("HM_BRIBES", 10);
    private int _bhSerial = -1, _bhInvSerial = -1, _bhGwSerial = -1, _bhLogNext;
    private static int BhFriend => EnvInt("HM_BH_FRIEND", 35);
    /// <summary>Per house (HM_BH_FRIEND_16): Kuhn sits on a 12M treasury, so a war squeeze there only buys its points back.</summary>
    private static bool BhSafe(int force) => EnvInt($"HM_BH_SAFE_{force}", EnvInt("HM_BH_SAFE", 0)) == 1;
    private static int BhCost => EnvInt("HM_BH_COST", 5);
    private static int BhFriendOf(int force) => EnvInt($"HM_BH_FRIEND_{force}", BhFriend);
    private static int BhLetters => EnvInt("HM_BH_LETTERS", 4);
    private static long BhKeep => EnvInt("HM_BH_KEEP", 300_000);

    private int StaffSch() => Math.Max(R.Ability.GetRoleStat(2, 8, 0), R.Ability.GetPersonStat((int)W.ProtagonistId, 8, 19, 0));

    /// <summary>HM_BH_MINSCH: below this staff scheming only bad-mouth (plan 8) is open, which moves no points: squeeze instead.</summary>
    private bool BribeOn(int force) => BribeMode && !AtWar(force) && StaffSch() >= EnvInt("HM_BH_MINSCH", 0);

    /// <summary>The house's removal step: bribes while that works, else the war squeeze.</summary>
    private RouteStep BribeOrRemove(string name, int force)
    {
        var rm = RemoveHouse(name, force);
        return rm with
        {
            Dest = here => MeetDest(force, here) is int md && md >= 0 ? md : BribeOn(force) ? BribeDest(force, here) : rm.Dest(here),
            AtPort = (here, o) => { if (MeetAt(force, here, o)) return; if (BribeOn(force)) BribeAt(force, here, o); else rm.AtPort!(here, o); },
            NeedGold = () => Funded(force) ? (BribeOn(force) ? 30_000 : rm.NeedGold!()) : RmGold(force),
        };
    }

    /// <summary>Plans list only houses whose leader we have met. Unmet: treat the tavern (請喝酒) in the house's sea until a
    /// rumor names one of its fleets (that marks the leader met); the London drink did this by luck when Mary came late.</summary>
    private bool LeaderUnmet(int force) => R.Schemes.Leader(force) is int ld && ld is >= 0 and < 235 && W.GetPerson(ld).TalkMark < 1;
    private long _meetSerial = -1;
    private int MeetDest(int force, int here)
    {
        if (!LeaderUnmet(force) || EnvInt("HM_MEET", 1) == 0) return -1;
        int region = TownQueries.RegionOf(W, W.Forces[force].CapitalTownId);
        return RegionTowns(region).Where(t => HasFacility(t, FTavern) && !Hostile(t) && !(t == here && _meetSerial == _bs.ArrivalSerial))
            .OrderBy(t => t == here ? 0 : _planner.Days(here, t)).FirstOrDefault(-1);
    }
    private bool MeetAt(int force, int here, List<PortOrder> o)
    {
        if (!LeaderUnmet(force) || EnvInt("HM_MEET", 1) == 0) return false;
        int region = TownQueries.RegionOf(W, W.Forces[force].CapitalTownId);
        if (TownQueries.RegionOf(W, here) != region || !HasFacility(here, FTavern) || _meetSerial == _bs.ArrivalSerial) return false;
        _meetSerial = _bs.ArrivalSerial;
        Note($"[MEET] d{_bs.ElapsedDays} treat at {_bs.TownName(here)} to meet #{force}'s leader");
        o.Add(NewOrder(here, OrderKind.Drink, "treat for a fleet rumor", targetItemId: -2));
        return true;
    }

    /// <summary>HM_RM_GOLD_16: trade up to this much before starting on the house, so the squeeze finishes before its
    /// month-start buy-backs undo it (Kuhn, 12M treasury: seed 29 ran dry halfway and lost the fleet).</summary>
    private static long RmGold(int force) => EnvInt($"HM_RM_GOLD_{force}", 0);
    private readonly HashSet<int> _rmFunded = new();
    private bool Funded(int force)
    {
        if (_rmFunded.Contains(force)) return true;
        if (_bs.Gold < RmGold(force) && !AtWar(force)) return false;
        _rmFunded.Add(force);
        Note($"[RM] d{_bs.ElapsedDays} #{force}: funded with {_bs.Gold:N0}");
        return true;
    }

    private int BribeDest(int force, int here)
    {
        int region = TownQueries.RegionOf(W, W.Forces[force].CapitalTownId);
        // Plans only reach ports we have discovered: call at any of its ports we have never entered first.
        var unseen = HouseTowns(force).Where(t => TownQueries.RegionOf(W, t) == region && (W.Towns[t].TownFlags & 2) == 0 && !Hostile(t))
            .OrderBy(t => _planner.Days(here, t)).ToList();
        if (unseen.Count > 0 && unseen[0] != here) { Note($"[BH] d{_bs.ElapsedDays} discover {_bs.TownName(unseen[0])}"); return unseen[0]; }
        if (Friendship(force) < BhFriendOf(force) && _bs.Gold >= 12_000)
        {
            // Each bribe success also costs its friendship (−1..5); under 20 it declares war, and at war it buys every bribed
            // point back. Goodwill letters (+2..4 each) from a guild of that sea keep it above.
            var g = RegionTowns(region).Where(t => HasFacility(t, FGuild) && !Hostile(t) && !(t == here && _bhGwSerial == _bs.ArrivalSerial))
                .OrderBy(t => t == here ? 0 : _planner.Days(here, t)).FirstOrDefault(-1);
            if (g >= 0) return g;
        }
        int pend = PendingPlans(9, force) + PendingPlans(8, force);
        if (pend >= BribesPerVisit && TownQueries.RegionOf(W, here) == region && HasFacility(here, FInn))
        {
            var near = RegionTowns(region).Where(t => t != here && !Hostile(t)).OrderBy(t => _planner.Days(here, t)).First();
            return near; // AtPort rests here; Dest only runs when it had nothing to do
        }
        var tavs = RegionTowns(region).Where(t => HasFacility(t, FTavern) && HasFacility(t, FInn) && !Hostile(t))
            .Select(t => (t, d: t == here ? 0 : _planner.Days(here, t))).ToList();
        var pick = tavs.Select(x => (x.t, c: x.d + PlanOpenWait(x.t, (int)Math.Ceiling(x.d)))).OrderBy(x => x.c).First().t;
        if (pick == here && _bhSerial == _bs.ArrivalSerial)
            return RegionTowns(region).Where(t => t != here && !Hostile(t)).OrderBy(t => _planner.Days(here, t)).First();
        return pick;
    }

    private void BribeAt(int force, int here, List<PortOrder> o)
    {
        int region = TownQueries.RegionOf(W, W.Forces[force].CapitalTownId);
        if (TownQueries.RegionOf(W, here) != region || !HasFacility(here, FTavern)) return;
        var towns = HouseTowns(force).Where(t => TownQueries.RegionOf(W, t) == region && (W.Towns[t].TownFlags & 2) != 0).ToList();
        if (_bs.ElapsedDays >= _bhLogNext)
        {
            _bhLogNext = (int)_bs.ElapsedDays + 30;
            Note($"[BH] d{_bs.ElapsedDays} #{force} {string.Join(",", towns.Select(t => $"{_bs.TownName(t)}:{ShareOfForce(t, force)}/ours {_planner.Share(t)} dev {W.Towns[t].EconomyDev + W.Towns[t].MilitaryDev}"))} treasury {W.Forces[force].TreasuryGold:N0} gold {_bs.Gold:N0} sch {StaffSch()} (staff #{R.Crew.FindFlagshipRolePerson(2)} hero base {R.Ability.BasePersonStat((int)W.ProtagonistId, 8)} items {string.Join(",", W.Persons[(int)W.ProtagonistId].EquippedItems)} lvl {Uw4.Core.Rules.AbilityRules.CompositeLevel(W.GetPerson((int)W.ProtagonistId))}) friend {Friendship(force)} pending {PendingPlans(9, force)}");
        }
        if (towns.Count == 0) return;
        if (Friendship(force) < BhFriendOf(force) && HasFacility(here, FGuild) && _bhGwSerial != _bs.ArrivalSerial && _bs.Gold >= 12_000)
        {
            _bhGwSerial = _bs.ArrivalSerial;
            if (R.Crew.FindFlagshipRolePerson(1) != (int)W.ProtagonistId) { _port.HeroRoomType = 6; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the aide's cabin (letters)")); }
            for (int k = 0; k < BhLetters; k++) o.Add(NewOrder(here, OrderKind.SendGoodwill, $"goodwill to #{force}", targetItemId: force));
            Note($"[BH] d{_bs.ElapsedDays} {BhLetters} goodwill letters to #{force} at {_bs.TownName(here)}; friend {Friendship(force)}");
            return;
        }
        int pend = 0;
        int open = PlanOpenDays(here, 0);
        long cost = towns.Max(t => (long)(W.Towns[t].EconomyDev + W.Towns[t].MilitaryDev)) + 1_000;
        // Scheming dips under 200 while the staff is unwell (x0.95): bad-mouth (8) then, and buy the room it frees before the
        // house does (at peace it can only refill unoccupied room).
        int kind = StaffSch() >= 200 ? 9 : 8;
        if (towns.Contains(here) && _planner.Share(here) > 0 && _bhInvSerial != _bs.ArrivalSerial)
        {
            var pl = InvestPlan(here, Math.Max(0, (long)_bs.Gold - BhKeep));
            if (pl.Points > 0)
            {
                _bhInvSerial = _bs.ArrivalSerial;
                Note($"[BH] d{_bs.ElapsedDays} take freed room at {_bs.TownName(here)}: eco {pl.Eco} mil {pl.Mil}");
                if (pl.Eco > 0) o.Add(NewOrder(here, OrderKind.InvestEco, $"海域投資 freed room #{force}", maxBags: pl.Eco, reserveGold: BhKeep));
                if (pl.Mil > 0) o.Add(NewOrder(here, OrderKind.InvestMil, $"海域投資 freed room #{force}", maxBags: pl.Mil, reserveGold: BhKeep));
                return;
            }
        }
        pend = PendingPlans(9, force) + PendingPlans(8, force);
        if (pend < BribesPerVisit && open > 0 && _bhSerial != _bs.ArrivalSerial && _bs.Gold >= cost * (pend + 2) + 5_000)
        {
            _bhSerial = _bs.ArrivalSerial;
            if (R.Crew.FindFlagshipRolePerson(2) != (int)W.ProtagonistId) { _port.HeroRoomType = 19; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the staff cabin (plans)")); }
            int n = Math.Min(BribesPerVisit - pend, open);
            // HM_BH_SAFE: each success can cost up to 5 friendship and under 20 the house declares war (Escante sank us at
            // d5118): queue only as many as keep the worst case above 20; the letters above lift it again.
            if (BhSafe(force)) n = Math.Min(n, (Friendship(force) - 21 - BhCost * pend) / BhCost);
            if (n <= 0) { _bhSerial = -1; Note($"[BH] d{_bs.ElapsedDays} hold bribes vs #{force}: friend {Friendship(force)}"); return; }
            var left = towns.ToDictionary(t => t, t => ShareOfForce(t, force) - 3 * Enumerable.Range(4, 10)
                .Count(i => W.SchemeSlots[i].Kind == 9 && W.SchemeSlots[i].ForceB == force && W.SchemeSlots[i].ForceA == PF && W.SchemeSlots[i].TargetTownId == t));
            for (int k = 0; k < n; k++)
            {
                int t = left.OrderByDescending(kv => kv.Value).First().Key;
                left[t] -= 3;
                o.Add(NewOrder(here, OrderKind.TavernPlan, $"{(kind == 9 ? "bribe" : "bad mouth")} #{force} at {_bs.TownName(t)}", targetItemId: force, destinationTownId: t, facilityId: kind));
            }
            Note($"[BH] d{_bs.ElapsedDays} queue {n} bribes at {_bs.TownName(here)} (pending {pend}, open {open}, gold {_bs.Gold:N0})");
            return;
        }
        if (HasFacility(here, FInn) && _bs.Gold >= 3_000 && (pend >= BribesPerVisit || PlanOpenWait(here, 0) <= RmTavWait))
        {
            _waitHere = true;
            o.Add(NewOrder(here, OrderKind.RestAtInn, "wait for bribes"));
        }
    }
}
