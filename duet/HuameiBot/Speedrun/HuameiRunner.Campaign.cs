using Uw4.Bot.Player;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// Sea campaigns: buy a region's #1 (and an influence floor) by spreading investment over the ports that give the most
/// influence per gold. Influence per share point is (eco+mil+1000)/2000 and a point costs dev/2, so small undeveloped
/// ports pay 3-5x more per gold than the big ones; each port caps at its share room.
/// </summary>
public sealed partial class HuameiRunner
{
    private static readonly int CampKeep = EnvInt("HM_CAMP_KEEP", 25_000);
    private static readonly int CampMargin = EnvInt("HM_CAMP_MARGIN", 30);
    private int _campSerial = -1, _campHereAsked;
    private static readonly int CampAnchorW = EnvInt("HM_CAMP_ANCHOR", 50);
    private readonly HashSet<int> _campTried = new();

    private IEnumerable<int> RegionTowns(int region)
        => Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && TownQueries.RegionOf(W, t) == region);

    private bool CampaignDone(int region, int floor) => Influence(region) >= floor && IsFirst(region, CampMargin);

    /// <summary>Influence the next visit to <paramref name="t"/> would buy, per day of travel and menu time.</summary>
    private double CampaignRate(int here, int t, long budget, int anchor)
    {
        if (budget <= 0 || _campTried.Contains(t)) return 0;
        double gain;
        int pts;
        if (_planner.Share(t) > 0)
        {
            var pl = InvestPlan(t, budget);
            gain = pl.Gain; pts = pl.Points;
        }
        else if (_planner.Contractable(t))
        {
            var town = W.Towns[t];
            int occ = town.ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Sum(x => (int)x.SharePercent);
            pts = (int)Math.Min(Math.Max(5, 100 - occ), (budget - _planner.ContractFee(t)) / Math.Max(1, _planner.InvestStep(t)));
            gain = pts <= 0 ? 0 : (town.EconomyDev + town.MilitaryDev + 1000) / 2000.0 * pts;
        }
        else return 0;
        if (gain <= 0) return 0;
        double days = t == here ? 0 : _planner.Days(here, t);
        // Every port visited has to be sailed back from: weigh the distance to where the step ends.
        double back = anchor >= 0 && anchor != t ? _planner.Days(t, anchor) * CampAnchorW / 100.0 : 0;
        return gain / (days + 1 + pts / 20.0 + back);
    }

    private bool _campNoPort;
    private long _campDumpNext;
    private readonly Dictionary<int, long> _campDecl = new();

    /// <summary>The region's top house once the free room has run out, if we may still declare war on it (letter not in the post).</summary>
    private int CampWarTarget(int region)
    {
        if (!_campNoPort) return -1;
        BestRival(region, out int top);
        if (top < 0 || W.Forces[top].SeaAreaInfluence[region] < Influence(region)) return -1;
        // A war letter takes 8-12 days to land: a declaration still in the post counts as a war.
        if (_campDecl.Count(kv => AtWar(kv.Key) || _bs.ElapsedDays - kv.Value <= 16) >= CampMaxWar) return -1;
        // A war that never ends (truce letters fail while the enemy targets us): never on a house whose capital guns
        // cover a port the route still needs (Seville's 128px range swallows Ceuta).
        int best = -1, bestInf = 300;
        for (int f = 0; f < Math.Min(24, W.Forces.Length); f++)
        {
            if (f == PF || AtWar(f) || W.Forces[f].SeaAreaInfluence[region] <= bestInf) continue;
            if (_campDecl.TryGetValue(f, out long d) && _bs.ElapsedDays - d <= 16) continue;
            int cap = W.Forces[f].CapitalTownId;
            if (cap == Uw4Constants.NO_TOWN || cap >= W.TownStatics.Length) continue;
            var safe = _campSafeBy.TryGetValue(region, out var sb) ? sb : _campSafe;
            if (EnvInt("HM_CAMP_ANYWAR", 0) == 0 && safe.Any(t => PortGap(cap, t) < 220)) continue;
            best = f; bestInf = W.Forces[f].SeaAreaInfluence[region];
        }
        return best;
    }

    private static readonly int CampMaxWar = EnvInt("HM_CAMP_MAXWAR", 1);
    private int[] _campSafe = Array.Empty<int>();
    /// <summary>Per-sea override of the ports a war must not cover (capital at least 220px away).</summary>
    private readonly Dictionary<int, int[]> _campSafeBy = new();
    private double PortGap(int a, int b)
    {
        var x = W.TownStatics[a]; var y = W.TownStatics[b];
        return Math.Sqrt(Math.Pow(x.MapX - y.MapX, 2) + Math.Pow(x.MapY - y.MapY, 2));
    }

    private RouteStep Campaign(string name, int region, int floor, int anchor = -1, bool war = false) => new(name,
        () => CampaignDone(region, floor),
        here =>
        {
            if (_campSerial != _bs.ArrivalSerial) { _campSerial = _bs.ArrivalSerial; _campTried.Remove(here); _campHereAsked = 0; }
            long budget = Math.Max(0, (long)_bs.Gold - CampKeep);
            // Dest is asked only once this port's own orders are done (or its menu turns have run out): never stay.
            _campTried.Add(here);
            int best = -1;
            double bestRate = 0;
            foreach (int t in RegionTowns(region))
            {
                double r = CampaignRate(here, t, budget, anchor);
                if (r > bestRate) { bestRate = r; best = t; }
            }
            if (best < 0) Note($"[CAMP] d{_bs.ElapsedDays} no port left in r{region} (gold {_bs.Gold:N0}, me {Influence(region)}) forces "
                + string.Join(" ", Enumerable.Range(0, Math.Min(24, W.Forces.Length)).Where(f => W.Forces[f].SeaAreaInfluence[region] > 200)
                    .OrderByDescending(f => W.Forces[f].SeaAreaInfluence[region]).Select(f => $"#{f}:{W.Forces[f].SeaAreaInfluence[region]}{(AtWar(f) ? "W" : "")}cap{W.Forces[f].CapitalTownId}")));
            if (best < 0 && _bs.ElapsedDays >= _campDumpNext)
            {
                _campDumpNext = _bs.ElapsedDays + 200;
                foreach (int t in RegionTowns(region))
                    Note($"[CAMP]   r{region} {_bs.TownName(t)}({t}) eco {W.Towns[t].EconomyDev} mil {W.Towns[t].MilitaryDev} flags {W.Towns[t].TownFlags} contractable {_planner.Contractable(t)} shares "
                        + string.Join(",", W.Towns[t].ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Select(x => $"#{x.ForceId}:{x.SharePercent}")));
            }
            _campNoPort = best < 0;
            if (DevOn && best < 0 && (!war || CampWarTarget(region) < 0 && !_campDecl.Any(kv => !AtWar(kv.Key) && _bs.ElapsedDays - kv.Value <= 16)))
            {
                // No share room and no war to fight: buy development where we hold most; wait out the month in port.
                if (DevNeedMore(region) && DevTarget(here, region, budget, anchor, out _) is int dt && dt >= 0) return dt;
                return anchor >= 0 && !Hostile(anchor) ? anchor : here;
            }
            if (war && best < 0 && CampWarTarget(region) >= 0)
            {
                // Free room is gone: declare war on the leader at a guild of this sea; investing then squeezes it (twice the swing).
                var g = RegionTowns(region).Where(t => HasFacility(t, FGuild) && !Hostile(t) && t != here).OrderBy(t => _planner.Days(here, t)).FirstOrDefault(-1);
                return g;
            }
            return best;
        },
        (here, o) =>
        {
            // Peace-time dev lever: a port revisited is a new visit (the dest hook only clears it after these orders).
            if (DevOn && (!war || EnvInt("HM_CAMP_REVISIT", 0) == 1) && _campSerial != _bs.ArrivalSerial) { _campSerial = _bs.ArrivalSerial; _campTried.Remove(here); _campHereAsked = 0; }
            if (war && TownQueries.RegionOf(W, here) == region && HasFacility(here, FGuild) && CampWarTarget(region) is int wf && wf >= 0 && _bs.Gold >= 12_000)
            {
                if (R.Crew.FindFlagshipRolePerson(1) != (int)W.ProtagonistId) { _port.HeroRoomType = 6; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the aide's cabin (letters)")); }
                o.Add(NewOrder(here, OrderKind.SendDeclareWar, $"declare war on #{wf}", targetItemId: wf));
                _campDecl[wf] = _bs.ElapsedDays;
                Note($"[CAMP] d{_bs.ElapsedDays} r{region} room gone (me {Influence(region)} vs #{wf} {W.Forces[wf].SeaAreaInfluence[region]}): declare war at {_bs.TownName(here)}");
                _campTried.Clear();
                return;
            }
            if (TownQueries.RegionOf(W, here) != region || _campTried.Contains(here)) return;
            if (DevOn && _campNoPort && !(war && _campDecl.Any(kv => !AtWar(kv.Key) && _bs.ElapsedDays - kv.Value <= 16)) && _planner.Share(here) >= DevMinShare && InvestPlan(here, Math.Max(0, (long)_bs.Gold - CampKeep)).Points <= 0)
            {
                if (!DevNeedMore(region)) { _campTried.Add(here); return; }
                var dp = DevPlan(here, Math.Max(0, (long)_bs.Gold - CampKeep));
                _campTried.Add(here);
                if (dp.Gain <= 1) { if (EnvInt("HM_DEV_DEBUG", 0) == 1) Note($"[DEVX] d{_bs.ElapsedDays} {_bs.TownName(here)} share {_planner.Share(here)} eco {W.Towns[here].EconomyDev}+{W.Towns[here].EconomyInvestAccum} mil {W.Towns[here].MilitaryDev}+{W.Towns[here].MilitaryInvestAccum} flags {W.Towns[here].TownFlags} gain {dp.Gain:F1}"); return; }
                Note($"[DEV] d{_bs.ElapsedDays} {_bs.TownName(here)} r{region} me {Influence(region)} pending {DevPending(region):F0} rival {BestRival(region, out int drf)}(#{drf}) eco {dp.EcoBags} mil {dp.MilBags} gold {dp.Gold:N0} gain {dp.Gain:F0}");
                if (dp.EcoBags > 0) o.Add(NewOrder(here, OrderKind.InvestEco, $"海域投資 衝發展 camp r{region}", maxBags: dp.EcoBags, reserveGold: CampKeep));
                if (dp.MilBags > 0) o.Add(NewOrder(here, OrderKind.InvestMil, $"海域投資 camp dev r{region}", maxBags: dp.MilBags, reserveGold: CampKeep));
                return;
            }
            if (_planner.Share(here) <= 0)
            {
                if (!_planner.Contractable(here) || _bs.Gold < CampKeep + _planner.ContractFee(here) + 5_000) { _campTried.Add(here); return; }
                Note($"[CAMP] d{_bs.ElapsedDays} contract {_bs.TownName(here)} fee {_planner.ContractFee(here)} r{region} me {Influence(region)} rival {BestRival(region, out _)}");
                o.Add(NewOrder(here, OrderKind.ContractTown, $"camp open {_bs.TownName(here)}", maxBags: ContractBags, reserveGold: CampKeep));
                return;
            }
            _campTried.Add(here);
            var pl = InvestPlan(here, Math.Max(0, (long)_bs.Gold - CampKeep));
            Note($"[CAMP] d{_bs.ElapsedDays} {_bs.TownName(here)} r{region} me {Influence(region)} rival {BestRival(region, out int rf)}(#{rf}) eco {pl.Eco} mil {pl.Mil} gain {pl.Gain:F0} gold {_bs.Gold:N0}");
            if (pl.Eco > 0) o.Add(NewOrder(here, OrderKind.InvestEco, $"海域投資 camp r{region}", maxBags: pl.Eco, reserveGold: CampKeep));
            if (pl.Mil > 0) o.Add(NewOrder(here, OrderKind.InvestMil, $"海域投資 camp r{region}", maxBags: pl.Mil, reserveGold: CampKeep));
        },
        NeedGold: () => CampKeep + 30_000,
        SeaPoint: war ? () => CampHuntPoint(name, region) : null);
}
