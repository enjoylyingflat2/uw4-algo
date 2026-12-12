using Uw4.Bot.Player;
using Uw4.Core;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// Removing a rival house (Espinosa, Clifford, Kuhn, Escante block four proofs). At war, investing in a port where we
/// hold a share squeezes the enemy's share; its capital keeps a floor equal to its active fleet count. The floor is not
/// a floor for a tavern "bad mouth" plan (−2..6 share, settles 8-12 days later), so the last points of the capital go
/// that way. A house that ends up with shares in no port is dissolved.
/// </summary>
public sealed partial class HuameiRunner
{
    private static readonly int SqzKeep = EnvInt("HM_SQZ_KEEP", 15_000);
    private int _sqzSerial = -1;
    private readonly HashSet<int> _sqzTried = new();

    private int ShareOfForce(int town, int force)
        => W.Towns[town].ForceShares.Where(s => s.ForceId == force).Select(s => (int)s.SharePercent).FirstOrDefault();

    private int ActiveFleets(int force) => W.Fleets.Count(f => (f.NavigationFlags & 1) == 0 && _nav.War.FleetForceOf(f) == force);

    private bool HouseGone(int force) => W.Forces[force].CapitalTownId == 98;

    private int CapitalFloor(int force)
        => Math.Min(ShareOfForce(W.Forces[force].CapitalTownId, force), ActiveFleets(force));

    /// <summary>Share points of <paramref name="force"/> that investment can still take at <paramref name="t"/>.</summary>
    private int Squeezable(int t, int force)
    {
        int sh = ShareOfForce(t, force);
        if (sh <= 0) return 0;
        return t == W.Forces[force].CapitalTownId ? Math.Max(0, sh - ActiveFleets(force)) : sh;
    }

    private IEnumerable<int> HouseTowns(int force)
        => Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && ShareOfForce(t, force) > 0);

    private bool SqueezeDone(int force) => HouseGone(force) || (AtWar(force) && HouseTowns(force).All(t => Squeezable(t, force) <= 0 || !Enterable(t)));

    private RouteStep Squeeze(string name, int force) => new(name,
        () => SqueezeDone(force),
        here =>
        {
            if (_sqzSerial != _bs.ArrivalSerial) { _sqzSerial = _bs.ArrivalSerial; _sqzTried.Remove(here); }
            _sqzTried.Add(here);
            int cap = W.Forces[force].CapitalTownId;
            var left = HouseTowns(force).Where(t => Squeezable(t, force) > 0 && Enterable(t) && !_sqzTried.Contains(t)).ToList();
            if (left.Count == 0) { _sqzTried.Clear(); _sqzTried.Add(here); left = HouseTowns(force).Where(t => Squeezable(t, force) > 0 && Enterable(t) && t != here).ToList(); }
            // The capital last: losing other ports first keeps it from moving.
            var pick = left.Where(t => t != cap).OrderBy(t => _planner.Days(here, t)).Concat(left.Where(t => t == cap)).ToList();
            if (pick.Count == 0) { Note($"[SQZ] d{_bs.ElapsedDays} #{force}: no port left; towns {string.Join(",", HouseTowns(force).Select(t => $"{_bs.TownName(t)}:{ShareOfForce(t, force)}"))}"); return -1; }
            return pick[0];
        },
        (here, o) =>
        {
            int enemy = ShareOfForce(here, force);
            if (enemy <= 0 || _sqzTried.Contains(here)) return;
            if (!AtWar(force))
            {
                if (HasFacility(here, FGuild) && _bs.Gold >= 12_000)
                {
                    if (R.Crew.FindFlagshipRolePerson(1) != (int)W.ProtagonistId) { _port.HeroRoomType = 6; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the aide's cabin (letters)")); }
                    o.Add(NewOrder(here, OrderKind.SendDeclareWar, $"declare war on #{force}", targetItemId: force));
                    Note($"[SQZ] d{_bs.ElapsedDays} declare war on #{force} at {_bs.TownName(here)}");
                }
                return;
            }
            if (_planner.Share(here) <= 0)
            {
                if (!_planner.Contractable(here) || _bs.Gold < SqzKeep + _planner.ContractFee(here) + 3_000) { _sqzTried.Add(here); Note($"[SQZ] d{_bs.ElapsedDays} cannot contract {_bs.TownName(here)}"); return; }
                Note($"[SQZ] d{_bs.ElapsedDays} contract {_bs.TownName(here)} fee {_planner.ContractFee(here)} enemy {enemy}");
                o.Add(NewOrder(here, OrderKind.ContractTown, $"squeeze open {_bs.TownName(here)}", maxBags: ContractBags, reserveGold: SqzKeep));
                return;
            }
            _sqzTried.Add(here);
            var town = W.Towns[here];
            int occ = town.ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Sum(x => (int)x.SharePercent);
            int need = Math.Max(0, 100 - occ) + Squeezable(here, force);
            var pl = InvestPlan(here, Math.Max(0, (long)_bs.Gold - SqzKeep));
            int eco = Math.Min(pl.Eco, need), mil = Math.Min(pl.Mil, need - eco);
            Note($"[SQZ] d{_bs.ElapsedDays} {_bs.TownName(here)} #{force} {enemy}% need {need} eco {eco} mil {mil} gold {_bs.Gold:N0} region me {Influence(TownQueries.RegionOf(W, here))}");
            if (eco > 0) o.Add(NewOrder(here, OrderKind.InvestEco, $"海域投資 squeeze #{force}", maxBags: eco, reserveGold: SqzKeep));
            if (mil > 0) o.Add(NewOrder(here, OrderKind.InvestMil, $"海域投資 squeeze #{force}", maxBags: mil, reserveGold: SqzKeep));
        },
        NeedGold: () => SqzKeep + 20_000);

    private void HouseLog(int force)
        => Note($"[HOUSE] d{_bs.ElapsedDays} #{force} gone {HouseGone(force)} own183 {OwnsItem(183)} war {AtWar(force)} fleets {ActiveFleets(force)} treasury {W.Forces[force].TreasuryGold:N0} towns {string.Join(",", HouseTowns(force).Select(t => $"{_bs.TownName(t)}:{ShareOfForce(t, force)}"))}");

    private int NearestYard(int here)
        => Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && HasFacility(t, FYard) && t != here)
            .OrderBy(t => _planner.Days(here, t)).FirstOrDefault(-1);

    private static readonly int BadMouthPerVisit = EnvInt("HM_BADMOUTH", 3);

    private int PendingPlans(int kind, int force)
        => Enumerable.Range(4, 10).Count(i => W.SchemeSlots[i].Kind == kind && W.SchemeSlots[i].ForceB == force && W.SchemeSlots[i].ForceA == PF);

    /// <summary>
    /// Last points of the capital: tavern "bad mouth" plans (staff scheming ≥ 150; Huamei with Hannibal's book is 157) from any
    /// tavern in the same sea. Each costs 1,000 and a day and settles 8-12 days later; one success (−2..6) ends a 2% floor.
    /// </summary>
    /// <summary>
    /// The whole removal in one step, since a house at war wins ports back (its fleets take +10% at ports we hold): squeeze the
    /// other ports to 0 nearest-first, the capital to its fleet floor, then bad-mouth the capital from a tavern in that sea and
    /// keep re-squeezing whatever it wins back until a plan settles with no other port left.
    /// </summary>
    private RouteStep RemoveHouse(string name, int force) => new(name,
        () => HouseGone(force),
        here =>
        {
            int cap = W.Forces[force].CapitalTownId;
            int region = TownQueries.RegionOf(W, cap);
            bool justSqueezed = _sqzSerial == _bs.ArrivalSerial;
            var open = HouseTowns(force).Where(t => Squeezable(t, force) > 0 && Enterable(t) && !(justSqueezed && t == here)).ToList();
            var others = open.Where(t => t != cap).OrderBy(t => t == here ? 0 : _planner.Days(here, t)).ToList();
            if (others.Count > 0) return others[0];
            if (open.Contains(cap)) return cap;
            int pend = PendingPlans(8, force);
            if (pend < BadMouthPerVisit && !(here == cap && HasFacility(here, FTavern) && _planPortSerial == _bs.ArrivalSerial))
            {
                // The tavern only offers plans on days its town seed is below the staff's scheming: go where it is open on arrival.
                var tavs = RegionTowns(region).Where(t => HasFacility(t, FTavern) && !Hostile(t) && !(t == here && _planPortSerial == _bs.ArrivalSerial))
                    .Select(t => (t, d: t == here ? 0 : _planner.Days(here, t))).OrderBy(x => x.d).ToList();
                var openTav = tavs.Where(x => PlanOpenDays(x.t, (int)Math.Ceiling(x.d)) > 0).ToList();
                var tav = openTav.Count > 0 ? openTav[0].t : tavs[0].t;
                Note($"[RM] d{_bs.ElapsedDays} plan tavern {_bs.TownName(tav)} (open on arrival {openTav.Count > 0}, sch {R.Ability.GetRoleStat(2, 8, 0)})");
                return tav;
            }
            // Plans pending: shuttle to the nearest other port of that sea and back (each arrival re-checks).
            var near = RegionTowns(region).Where(t => t != here && !Hostile(t)).OrderBy(t => _planner.Days(here, t)).First();
            Note($"[RM] d{_bs.ElapsedDays} wait for {pend} plans; shuttle {_bs.TownName(here)} → {_bs.TownName(near)}");
            return near;
        },
        (here, o) =>
        {
            int cap = W.Forces[force].CapitalTownId;
            int region = TownQueries.RegionOf(W, cap);
            if (TownQueries.RegionOf(W, here) != region) return;
            if (!AtWar(force))
            {
                if (HasFacility(here, FGuild) && _bs.Gold >= 12_000 && _sqzSerial != _bs.ArrivalSerial)
                {
                    _sqzSerial = _bs.ArrivalSerial;
                    if (R.Crew.FindFlagshipRolePerson(1) != (int)W.ProtagonistId) { _port.HeroRoomType = 6; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the aide's cabin (letters)")); }
                    o.Add(NewOrder(here, OrderKind.SendDeclareWar, $"declare war on #{force}", targetItemId: force));
                    Note($"[SQZ] d{_bs.ElapsedDays} declare war on #{force} at {_bs.TownName(here)}");
                }
                return;
            }
            int enemy = ShareOfForce(here, force);
            if (enemy > 0 && Squeezable(here, force) > 0 && _sqzSerial != _bs.ArrivalSerial)
            {
                if (_planner.Share(here) <= 0)
                {
                    if (!_planner.Contractable(here) || _bs.Gold < SqzKeep + _planner.ContractFee(here) + 3_000) { _sqzSerial = _bs.ArrivalSerial; Note($"[SQZ] d{_bs.ElapsedDays} cannot contract {_bs.TownName(here)}"); return; }
                    Note($"[SQZ] d{_bs.ElapsedDays} contract {_bs.TownName(here)} fee {_planner.ContractFee(here)} enemy {enemy}");
                    o.Add(NewOrder(here, OrderKind.ContractTown, $"squeeze open {_bs.TownName(here)}", maxBags: ContractBags, reserveGold: SqzKeep));
                    return;
                }
                _sqzSerial = _bs.ArrivalSerial;
                var town = W.Towns[here];
                int occ = town.ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Sum(x => (int)x.SharePercent);
                int need = Math.Max(0, 100 - occ) + Squeezable(here, force);
                var pl = InvestPlan(here, Math.Max(0, (long)_bs.Gold - SqzKeep));
                int eco = Math.Min(pl.Eco, need), mil = Math.Min(pl.Mil, need - eco);
                Note($"[SQZ] d{_bs.ElapsedDays} {_bs.TownName(here)} #{force} {enemy}% need {need} eco {eco} mil {mil} gold {_bs.Gold:N0} region me {Influence(region)}");
                if (eco > 0) o.Add(NewOrder(here, OrderKind.InvestEco, $"海域投資 squeeze #{force}", maxBags: eco, reserveGold: SqzKeep));
                if (mil > 0) o.Add(NewOrder(here, OrderKind.InvestMil, $"海域投資 squeeze #{force}", maxBags: mil, reserveGold: SqzKeep));
            }
            // Few remnants left: bad-mouth them now (a success ignores the fleet floor), while the squeeze keeps regrowth down.
            var rem = HouseTowns(force).ToList();
            int total = rem.Sum(t => ShareOfForce(t, force));
            // Bad-mouth once the remnants are few and small, or once nothing we can enter is left to squeeze (a port it owns outright).
            bool stuck = !rem.Any(t => Squeezable(t, force) > 0 && Enterable(t));
            if ((!stuck && (rem.Count > 3 || total > RmBadMouthAt)) || !HasFacility(here, FTavern) || _planPortSerial == _bs.ArrivalSerial) return;
            int n = Math.Min(BadMouthPerVisit - PendingPlans(8, force), PlanOpenDays(here, 0));
            if (n <= 0 || _bs.Gold < 3_000) return;
            _planPortSerial = _bs.ArrivalSerial;
            if (R.Crew.FindFlagshipRolePerson(2) != (int)W.ProtagonistId) { _port.HeroRoomType = 19; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the staff cabin (plans)")); }
            HouseLog(force);
            // Spread the plans over the remnants by share (each success takes 2..6).
            var left = rem.ToDictionary(t => t, t => ShareOfForce(t, force));
            for (int k = 0; k < n; k++)
            {
                int t = left.OrderByDescending(kv => kv.Value).First().Key;
                left[t] -= 4;
                o.Add(NewOrder(here, OrderKind.TavernPlan, $"bad mouth #{force} at {_bs.TownName(t)}", targetItemId: force, destinationTownId: t, facilityId: 8));
            }
            Note($"[RM] d{_bs.ElapsedDays} queue {n} bad-mouth plans at {_bs.TownName(here)}; remnants {string.Join(",", rem.Select(t => _bs.TownName(t) + ":" + ShareOfForce(t, force)))}");
        },
        NeedGold: () => SqzKeep + 5_000);

    private int _planPortSerial = -1;

    /// <summary>A port we can squeeze from: we hold a share or can sign one. A port an enemy owns outright starts a siege on entry.</summary>
    private bool Enterable(int t) => _planner.Share(t) > 0 || _planner.Contractable(t);

    /// <summary>
    /// How many days in a row, starting <paramref name="ahead"/> days from now, this town's tavern offers 確定計劃: the town seed
    /// (eco + mil + town*7 + 47*(years+month+day)) % 600 must be below the staff's scheming (TavernFlow.SchemeEnabled).
    /// </summary>
    private int PlanOpenDays(int town, int ahead)
    {
        int sch = Math.Max(R.Ability.GetRoleStat(2, 8, 0), R.Ability.GetPersonStat((int)W.ProtagonistId, 8, 19, 0)); // the hero moves to the staff cabin on arrival
        var t = W.Towns[town];
        int n = 0;
        for (int k = ahead; k < ahead + 8; k++)
        {
            uint tick = W.WorldTick + (uint)(k * 48);
            var cal = Uw4.Core.Time.Calendar.At(tick);
            int years = (int)(tick / (48 * 365));
            int seed = (t.EconomyDev + t.MilitaryDev + town * 7 + 47 * (years + cal.MonthIndex + cal.DayInMonth)) % 600;
            if (sch > seed) n++; else break;
        }
        return n;
    }
    private static int RmBadMouthAt => EnvInt("HM_RM_AT", 40);
}
