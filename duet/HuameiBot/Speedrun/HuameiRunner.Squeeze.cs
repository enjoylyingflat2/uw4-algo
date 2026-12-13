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
            if (pick.Count == 0 && AtWar(force) && SiegeTarget(force, here) is int sg && sg >= 0) return sg;
            if (pick.Count == 0) { Note($"[SQZ] d{_bs.ElapsedDays} #{force}: no port left; towns {string.Join(",", HouseTowns(force).Select(t => $"{_bs.TownName(t)}:{ShareOfForce(t, force)}"))}"); return -1; }
            return pick[0];
        },
        (here, o) =>
        {
            int enemy = ShareOfForce(here, force);
            if (enemy <= 0 || _sqzTried.Contains(here)) return;
            if (!AtWar(force))
            {
                if (HasFacility(here, FGuild) && (!RmPeace || here == DeclTown(force, here)) && _bs.Gold >= 12_000)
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
            if (!AtWar(force) && _declDay >= 0 && _bs.ElapsedDays - _declDay > 16) { _declDay = -1; _warWait = -1; }
            if (!AtWar(force) && RmPeace && _declDay < 0 && !HouseTowns(force).Any(t => _planner.Share(t) <= 0))
            {
                // Footholds everywhere: declare where the most can be squeezed (its capital, down to the fleet floor).
                int best = DeclTown(force, here);
                if (best != here || _declSerial != _bs.ArrivalSerial) return best;
            }
            if (!AtWar(force) && RmPeace && _declDay >= 0 && _bs.ElapsedDays - _declDay <= 16)
            {
                // The declaration arrives in 8..12 days: wait in the first port to squeeze (it no longer has a fleet floor there).
                if (_warWait >= 0 && _warWait != here) { Note($"[RM] d{_bs.ElapsedDays} war letter in the post; go wait at {_bs.TownName(_warWait)}"); return _warWait; }
                var hold = HouseTowns(force).Where(t => _planner.Share(t) > 0 && t != here).OrderBy(t => _planner.Days(here, t)).ToList();
                if (hold.Count > 0) { Note($"[RM] d{_bs.ElapsedDays} war letter in the post; shuttle to {_bs.TownName(hold[0])}"); return hold[0]; }
            }
            if (!AtWar(force) && RmPeace && HouseTowns(force).Any(t => _planner.Share(t) <= 0))
            {
                var sign = HouseTowns(force).Where(t => _planner.Share(t) <= 0 && _planner.Contractable(t) && !(justSqueezed && t == here))
                    .OrderBy(t => t == here ? 0 : _planner.Days(here, t)).ToList();
                if (sign.Count > 0) return sign[0];
                // Plot from the closed port's own tavern and wait there: the room a success frees is signed before the house buys it back.
                var self = HouseTowns(force).Where(t => _planner.Share(t) <= 0 && HasFacility(t, FTavern) && HasFacility(t, FInn) && !Hostile(t))
                    .OrderBy(t => t == here ? 0 : _planner.Days(here, t)).ToList();
                if (RmSelfTav && self.Count > 0 && self[0] != here) { Note($"[RM] d{_bs.ElapsedDays} plot at {_bs.TownName(self[0])} itself"); return self[0]; }
                goto plans;
            }
            var open = HouseTowns(force).Where(t => Squeezable(t, force) > 0 && Enterable(t) && !(justSqueezed && t == here)).ToList();
            // HM_RM_CAPFIRST: at war our small foothold in a capital it owns almost outright is bought out by its monthly
            // investment within weeks, and then the port is closed (a siege). Squeeze the capital first while it is still open.
            if (RmCapFirst && AtWar(force) && open.Contains(cap) && _planner.Share(cap) > 0 && Squeezable(cap, force) > RmCapFirstAt) return cap;
            var others = open.Where(t => t != cap).OrderBy(t => t == here ? 0 : _planner.Days(here, t)).ToList();
            if (others.Count > 0) return others[0];
            if (open.Contains(cap)) return cap;
            if (AtWar(force) && SiegeTarget(force, here) is int sg && sg >= 0) return sg;
            plans:
            int pend = PendingPlans(8, force);
            if (pend < BadMouthPerVisit && !(here == cap && HasFacility(here, FTavern) && _planPortSerial == _bs.ArrivalSerial))
            {
                // The tavern only offers plans on days its town seed is below the staff's scheming: go where it is open on arrival.
                var tavs = RegionTowns(region).Where(t => HasFacility(t, FTavern) && !Hostile(t) && !(t == here && _planPortSerial == _bs.ArrivalSerial))
                    .Select(t => (t, d: t == here ? 0 : _planner.Days(here, t))).OrderBy(x => x.d).ToList();
                var openTav = tavs.Where(x => PlanOpenDays(x.t, (int)Math.Ceiling(x.d)) > 0).ToList();
                var tav = openTav.Count > 0 ? openTav[0].t : tavs[0].t;
                if (RmTavWait > 0)
                {
                    // Arrival plus the days to wait there until the tavern offers plans (we can wait at the inn).
                    var pick = tavs.Where(x => x.d <= RmTavDays).Select(x => (x.t, c: x.d + PlanOpenWait(x.t, (int)Math.Ceiling(x.d)))).OrderBy(x => x.c).FirstOrDefault((-1, 0));
                    if (pick.Item1 >= 0) tav = pick.Item1;
                }
                Note($"[RM] d{_bs.ElapsedDays} plan tavern {_bs.TownName(tav)} (open on arrival {PlanOpenDays(tav, tav == here ? 0 : (int)Math.Ceiling(_planner.Days(here, tav))) > 0}, sch {R.Ability.GetRoleStat(2, 8, 0)})");
                if (tav == here)
                {
                    var alt = RegionTowns(region).Where(t => t != here && !Hostile(t)).OrderBy(t => _planner.Days(here, t)).First();
                    return alt; // the action waits here at the inn; Dest only runs when it had nothing to do
                }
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
            if (EnvInt("HM_RMDBG", 0) == 1) Note($"[RMDBG] d{_bs.ElapsedDays} {_bs.TownName(here)} war {AtWar(force)} share {_planner.Share(here)} enemy {ShareOfForce(here, force)} sqz {Squeezable(here, force)} serial {_bs.ArrivalSerial}/{_sqzSerial}/{_declSerial} replans {_replans}");
            bool peaceFirst = false;
            if (!AtWar(force) && RmPeace && HouseTowns(force).Any(t => _planner.Share(t) <= 0))
            {
                // At peace its ports stay open to us: bad-mouth the ones it owns outright and sign a share in each before the war,
                // so no port of it is closed (a siege) once we declare.
                if (HouseTowns(force).Contains(here) && _planner.Share(here) <= 0 && _planner.Contractable(here) && _sqzSerial != _bs.ArrivalSerial
                    && _bs.Gold >= _planner.ContractFee(here) + 3_000)
                {
                    _sqzSerial = _bs.ArrivalSerial;
                    Note($"[RM] d{_bs.ElapsedDays} peace contract {_bs.TownName(here)} fee {_planner.ContractFee(here)} enemy {ShareOfForce(here, force)}");
                    o.Add(NewOrder(here, OrderKind.ContractTown, $"peace open {_bs.TownName(here)}", maxBags: ContractBags, reserveGold: 3_000));
                    return;
                }
                peaceFirst = true;
            }
            if (!AtWar(force) && RmPeace && HouseTowns(force).Contains(here) && _planner.Share(here) > 0 && _pivSerial != _bs.ArrivalSerial)
            {
                // Take the room a bad-mouth freed before the house buys it back: a bigger foothold survives longer at war.
                var pl = InvestPlan(here, Math.Max(0, (long)_bs.Gold - SqzKeep));
                if (pl.Points > 0)
                {
                    _pivSerial = _bs.ArrivalSerial;
                    Note($"[RM] d{_bs.ElapsedDays} peace invest {_bs.TownName(here)} eco {pl.Eco} mil {pl.Mil} (ours {_planner.Share(here)}, #{force} {ShareOfForce(here, force)})");
                    if (pl.Eco > 0) o.Add(NewOrder(here, OrderKind.InvestEco, $"海域投資 foothold #{force}", maxBags: pl.Eco, reserveGold: SqzKeep));
                    if (pl.Mil > 0) o.Add(NewOrder(here, OrderKind.InvestMil, $"海域投資 foothold #{force}", maxBags: pl.Mil, reserveGold: SqzKeep));
                    return;
                }
            }
            if (!AtWar(force) && RmPeace && _declDay >= 0 && _bs.ElapsedDays - _declDay <= 16 && HouseTowns(force).Contains(here) && _planner.Share(here) > 0
                && (_declSerial == _bs.ArrivalSerial || here == _warWait) && HasFacility(here, FInn))
            {
                _waitHere = true;
                Note($"[RM] d{_bs.ElapsedDays} wait at {_bs.TownName(here)} for the war letter (sent d{_declDay})");
                o.Add(NewOrder(here, OrderKind.RestAtInn, "wait for the war letter"));
                return;
            }
            if (!AtWar(force) && !peaceFirst)
            {
                // With a peace foothold, declare in one of its ports and squeeze there on the same visit: at war its monthly
                // investment pushes a small share of ours out again.
                bool foothold = RmPeace && (HouseTowns(force).Contains(here) && _planner.Share(here) > 0 || HasFacility(here, FGuild) && !HouseTowns(force).Any(t => _planner.Share(t) <= 0));
                if (HasFacility(here, FGuild) && (!RmPeace || here == DeclTown(force, here)) && _bs.Gold >= 12_000 && _sqzSerial != _bs.ArrivalSerial && _declSerial != _bs.ArrivalSerial && (!RmPeace || foothold))
                {
                    // With a peace foothold the squeeze runs on the re-plan after the letter, in the same visit.
                    if (foothold) _declSerial = _bs.ArrivalSerial; else _sqzSerial = _bs.ArrivalSerial;
                    _declDay = (int)_bs.ElapsedDays;
                    _warWait = RmPeace ? WarFirst(force) : -1;
                    if (R.Crew.FindFlagshipRolePerson(1) != (int)W.ProtagonistId) { _port.HeroRoomType = 6; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the aide's cabin (letters)")); }
                    o.Add(NewOrder(here, OrderKind.SendDeclareWar, $"declare war on #{force}", targetItemId: force));
                    Note($"[SQZ] d{_bs.ElapsedDays} declare war on #{force} at {_bs.TownName(here)}");
                }
                return;
            }
            int enemy = ShareOfForce(here, force);
            if (!peaceFirst && enemy > 0 && Squeezable(here, force) > 0 && (_sqzSerial != _bs.ArrivalSerial || RmStay && _sqzDay < (int)_bs.ElapsedDays))
            {
                if (_planner.Share(here) <= 0)
                {
                    if (!_planner.Contractable(here) || _bs.Gold < SqzKeep + _planner.ContractFee(here) + 3_000) { _sqzSerial = _bs.ArrivalSerial; Note($"[SQZ] d{_bs.ElapsedDays} cannot contract {_bs.TownName(here)}"); return; }
                    Note($"[SQZ] d{_bs.ElapsedDays} contract {_bs.TownName(here)} fee {_planner.ContractFee(here)} enemy {enemy}");
                    o.Add(NewOrder(here, OrderKind.ContractTown, $"squeeze open {_bs.TownName(here)}", maxBags: ContractBags, reserveGold: SqzKeep));
                    return;
                }
                _sqzSerial = _bs.ArrivalSerial;
                _sqzDay = (int)_bs.ElapsedDays;
                var town = W.Towns[here];
                int occ = town.ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Sum(x => (int)x.SharePercent);
                int need = Math.Max(0, 100 - occ) + Squeezable(here, force);
                var pl = InvestPlan(here, Math.Max(0, (long)_bs.Gold - SqzKeep));
                int eco = Math.Min(pl.Eco, need), mil = Math.Min(pl.Mil, need - eco);
                Note($"[SQZ] d{_bs.ElapsedDays} {_bs.TownName(here)} #{force} {enemy}% need {need} eco {eco} mil {mil} gold {_bs.Gold:N0} region me {Influence(region)}");
                if (eco > 0) o.Add(NewOrder(here, OrderKind.InvestEco, $"海域投資 squeeze #{force}", maxBags: eco, reserveGold: SqzKeep));
                if (mil > 0) o.Add(NewOrder(here, OrderKind.InvestMil, $"海域投資 squeeze #{force}", maxBags: mil, reserveGold: SqzKeep));
            }
            if (RmStay && AtWar(force) && Squeezable(here, force) > 0 && _sqzDay == (int)_bs.ElapsedDays && o.Count == 0 && HasFacility(here, FInn)
                && _bs.Gold >= SqzKeep + 20_000)
            {
                // Still squeezable after today's investment: stay in port (sailing at war meets its fleets) and invest again tomorrow.
                _waitHere = true;
                Note($"[SQZ] d{_bs.ElapsedDays} stay at {_bs.TownName(here)} to squeeze again (#{force} {ShareOfForce(here, force)}%)");
                o.Add(NewOrder(here, OrderKind.RestAtInn, "wait to squeeze again"));
                return;
            }
            // Few remnants left: bad-mouth them now (a success ignores the fleet floor), while the squeeze keeps regrowth down.
            var rem = HouseTowns(force).Where(t => !peaceFirst || (_planner.Share(t) <= 0 && !_planner.Contractable(t))).ToList();
            if (rem.Count == 0) return;
            int total = rem.Sum(t => ShareOfForce(t, force));
            // Bad-mouth once the remnants are few and small, or once nothing we can enter is left to squeeze (a port it owns outright).
            bool stuck = peaceFirst || !rem.Any(t => Squeezable(t, force) > 0 && Enterable(t));
            if ((peaceFirst || RmStay && AtWar(force) && !rem.Any(t => t != here && Squeezable(t, force) > 0 && Enterable(t))) && RmSelfTav && rem.Contains(here) && PendingPlans(8, force) > 0 && (_planPortSerial == _bs.ArrivalSerial || PlanOpenDays(here, 0) == 0 || PendingPlans(8, force) >= BadMouthPerVisit) && HasFacility(here, FInn) && _bs.Gold >= 3_000)
            {
                _waitHere = true;
                Note($"[RM] d{_bs.ElapsedDays} wait at {_bs.TownName(here)} for {PendingPlans(8, force)} plans to land");
                o.Add(NewOrder(here, OrderKind.RestAtInn, "wait for plans to land"));
                return;
            }
            if ((!stuck && (rem.Count > 3 || total > RmBadMouthAt)) || !HasFacility(here, FTavern) || _planPortSerial == _bs.ArrivalSerial) return;
            int n = Math.Min(BadMouthPerVisit - PendingPlans(8, force), PlanOpenDays(here, 0));
            if (n <= 0 && RmTavWait > 0 && BadMouthPerVisit - PendingPlans(8, force) > 0 && PlanOpenDays(here, 0) == 0 && HasFacility(here, FInn)
                && PlanOpenWait(here, 0) <= RmTavWait && _bs.Gold >= 3_000)
            {
                _waitHere = true;
                Note($"[RM] d{_bs.ElapsedDays} wait at {_bs.TownName(here)} for its tavern plans ({PlanOpenWait(here, 0)} days)");
                o.Add(NewOrder(here, OrderKind.RestAtInn, "wait for tavern plans"));
                return;
            }
            if (n <= 0 || _bs.Gold < 3_000) return;
            _planPortSerial = _bs.ArrivalSerial;
            if (R.Crew.FindFlagshipRolePerson(2) != (int)W.ProtagonistId) { _port.HeroRoomType = 19; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the staff cabin (plans)")); }
            HouseLog(force);
            // Spread the plans over the remnants by share (each success takes 2..6).
            var left = rem.ToDictionary(t => t, t => ShareOfForce(t, force));
            for (int k = 0; k < n; k++)
            {
                int t = left.OrderBy(kv => Squeezable(kv.Key, force) > 0 && Enterable(kv.Key) ? 1 : 0).ThenByDescending(kv => kv.Value).First().Key;
                left[t] -= 4;
                o.Add(NewOrder(here, OrderKind.TavernPlan, $"bad mouth #{force} at {_bs.TownName(t)}", targetItemId: force, destinationTownId: t, facilityId: 8));
            }
            Note($"[RM] d{_bs.ElapsedDays} queue {n} bad-mouth plans at {_bs.TownName(here)}; remnants {string.Join(",", rem.Select(t => _bs.TownName(t) + ":" + ShareOfForce(t, force)))}");
        },
        NeedGold: () => RmPeace && !AtWar(force) && !HouseTowns(force).Any(t => _planner.Share(t) <= 0) ? RmWarGold : SqzKeep + 5_000);

    private int _planPortSerial = -1, _declSerial = -1, _pivSerial = -1, _declDay = -1, _warWait = -1, _sqzDay = -1;
    private static readonly bool RmStay = EnvInt("HM_RM_STAY", 1) == 1;
    private static readonly bool RmCapFirst = EnvInt("HM_RM_CAPFIRST", 0) == 1;
    private static int RmCapFirstAt => EnvInt("HM_RM_CAPFIRST_AT", 20);

    /// <summary>Where to send the war letter: the guild town nearest the first port to squeeze.</summary>
    private int DeclTown(int force, int here)
    {
        int tgt = WarFirst(force);
        int region = TownQueries.RegionOf(W, W.Forces[force].CapitalTownId);
        var best = RegionTowns(region).Where(t => HasFacility(t, FGuild) && !Hostile(t)).OrderBy(t => _planner.Days(t, tgt)).ThenBy(t => t == here ? 0 : _planner.Days(here, t)).FirstOrDefault(-1);
        return best < 0 ? W.Forces[force].CapitalTownId : best;
    }

    /// <summary>The port to squeeze first once at war: a non-capital port with our foothold (no fleet floor there), else the capital.</summary>
    private int WarFirst(int force)
    {
        int cap = W.Forces[force].CapitalTownId;
        var o = HouseTowns(force).Where(t => t != cap && _planner.Share(t) > 0 && HasFacility(t, FInn)).OrderByDescending(t => ShareOfForce(t, force)).ToList();
        return EnvInt("HM_RM_FIRSTCAP", 0) == 0 && o.Count > 0 ? o[0] : cap;
    }

    /// <summary>A port we can squeeze from: we hold a share or can sign one. A port an enemy owns outright starts a siege on entry.</summary>
    private static readonly bool SqzSiege = EnvInt("HM_SQZ_SIEGE", 0) == 1;
    private readonly Dictionary<int, int> _siegeTries = new();

    /// <summary>
    /// A house left only with ports it holds outright (no contract, no squeeze): sail at one while at war so its guns start a siege;
    /// a won siege opens the port with the owner at 88 and us at 10, which investment then squeezes. Non-capital ports first.
    /// </summary>
    private List<int> SiegeCands(int force, int here)
    {
        int cap = W.Forces[force].CapitalTownId;
        return HouseTowns(force).Where(t => ShareOfForce(t, force) >= 100 && _planner.Share(t) <= 0 && t != here
                && _siegeTries.GetValueOrDefault(t) < EnvInt("HM_SIEGE_TRIES", 3))
            .OrderBy(t => t == cap ? 1 : 0).ThenBy(t => here < 0 ? 0 : _planner.Days(here, t)).ToList();
    }

    private RouteStep SiegeSweep(int force, string tag) => new($"攻港：槳帆船先打下{tag}的獨佔港",
        () => HouseGone(force) || !AtWar(force) || SiegeCands(force, -1).Count == 0 || ShipIds().All(id => W.Ships[id].ShipTypeId != WarType),
        here =>
        {
            int t = SiegeTarget(force, here);
            if (t >= 0) return t;
            // Short crew or hull: refill at the nearest friendly port of that sea, then try again.
            int region = TownQueries.RegionOf(W, W.Forces[force].CapitalTownId);
            Note($"[SIEGE] d{_bs.ElapsedDays} sweep #{force}: not ready to siege at {_bs.TownName(here)}");
            return RegionTowns(region).Where(x => x != here && !Hostile(x) && HasFacility(x, FInn)).OrderBy(x => _planner.Days(here, x)).FirstOrDefault(-1);
        }, NeedGold: () => 0);

    private int SiegeTarget(int force, int here)
    {
        _battle.AvoidSieges = !SqzSiege;
        if (!SqzSiege) return -1;
        // Only with a whole crew and hull: a siege on a short crew bleeds sailors until the fleet is lost.
        if (_bs.PlayerShips.Any(s => s.SailorCount < R.Ships.RequiredCrew(s) || s.Durability * 10 < s.MaxDurability * 7)) return -1;
        int cap = W.Forces[force].CapitalTownId;
        var mono = HouseTowns(force).Where(t => ShareOfForce(t, force) >= 100 && _planner.Share(t) <= 0 && t != here
                && _siegeTries.GetValueOrDefault(t) < EnvInt("HM_SIEGE_TRIES", 3))
            .OrderBy(t => t == cap ? 1 : 0).ThenBy(t => _planner.Days(here, t)).ToList();
        if (mono.Count == 0) return -1;
        int t0 = mono[0];
        _siegeTries[t0] = _siegeTries.GetValueOrDefault(t0) + 1;
        _battle.AvoidSieges = false; _siegeDest = t0; _siegeRetreatsSeen = _battle.SiegeRetreats;
        Note($"[SIEGE] d{_bs.ElapsedDays} #{force} sail at {_bs.TownName(t0)} (try {_siegeTries[t0]}) gold {_bs.Gold:N0} ships {ShipIds().Count()}");
        return t0;
    }

    // HM_SIEGE_REFIT=n: before a house must go by siege, turn cargo rooms (beyond HM_SIEGE_KEEPCARGO per ship) into gun rooms and fit
    // cannon n (cannons.json: 3 加農 needs a yard town at military 3,500, 4 重加農 5,000, 5 連射 7,000). Shell = power × (3×guns + 1) / 2.
    private static readonly int SiegeCannon = EnvInt("HM_SIEGE_REFIT", 0);
    private static readonly int SiegeKeepCargo = EnvInt("HM_SIEGE_KEEPCARGO", 1);
    private static readonly int[] CannonMil = { 1, 1, 2000, 3500, 5000, 7000 };

    private byte[] SiegeRooms(int sid)
    {
        byte[] want = (byte[])W.Ships[sid].RoomTypes.Clone();
        for (int k = want.Length - 1; k >= 0; k--)
            if (want[k] == 10 && want.Count(r => r == 10) > SiegeKeepCargo) want[k] = 8;
        return want;
    }

    private bool SiegeRefitDone() => ShipIds().All(i => W.Ships[i].CannonId >= SiegeCannon && W.Ships[i].RoomTypes.Count(r => r == 10) <= SiegeKeepCargo);

    private RouteStep SiegeRefit(int force) => new($"攻港整備：貨艙改砲室、換 {SiegeCannon} 號砲", () => HouseGone(force) || SiegeRefitDone(),
        here =>
        {
            bool Ok(int t) => HasFacility(t, FYard) && W.Towns[t].MilitaryDev >= CannonMil[SiegeCannon] && !Hostile(t);
            if (Ok(here) && !_refitTried.Contains(_bs.ArrivalSerial)) return here;
            return Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && t != here && Ok(t))
                .OrderBy(t => _planner.Days(here, t)).FirstOrDefault(-1);
        },
        (here, o) =>
        {
            _refitTried.Add(_bs.ArrivalSerial);
            if (!HasFacility(here, FYard) || W.Towns[here].MilitaryDev < CannonMil[SiegeCannon]) return;
            Note($"[SIEGE] d{_bs.ElapsedDays} refit at {_bs.TownName(here)} mil {W.Towns[here].MilitaryDev} gold {_bs.Gold:N0}");
            foreach (int sid in ShipIds())
            {
                byte[] want = SiegeRooms(sid);
                if (!want.SequenceEqual(W.Ships[sid].RoomTypes) || W.Ships[sid].CannonId < SiegeCannon)
                    o.Add(NewOrder(here, OrderKind.RemodelShip, $"siege refit #{sid}", targetShipId: sid, desiredCabins: want, desiredCannonId: SiegeCannon));
            }
        }, NeedGold: () => 60_000);
    private readonly HashSet<int> _refitTried = new();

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
    private static readonly bool RmPeace = EnvInt("HM_RM_PEACE", 1) == 1;
    /// <summary>Days from <paramref name="ahead"/> until the tavern offers plans (99 if not within 20).</summary>
    private int PlanOpenWait(int town, int ahead)
    {
        for (int k = 0; k < 20; k++) if (PlanOpenDays(town, ahead + k) > 0) return k;
        return 99;
    }
    private static long RmWarGold => EnvInt("HM_RM_WARGOLD", 500_000);
    private static readonly bool RmSelfTav = EnvInt("HM_RM_SELFTAV", 1) == 1;
    private static int RmTavWait => EnvInt("HM_RM_TAVWAIT", 4);
    private static int RmTavDays => EnvInt("HM_RM_TAVDAYS", 8);
    private static int RmBadMouthAt => EnvInt("HM_RM_AT", 40);
}
