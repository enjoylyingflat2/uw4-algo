using System;
using System.Collections.Generic;
using System.Linq;
using Uw4.Bot.Nav;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;
using Uw4.Core.Text;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// One route step: what counts as done, where to go next, what to do in a port, or a point at sea (search / village).
/// The route is a plain ordered list (stage "route"); every action still goes through the port executor and navigator.
/// </summary>
public sealed record RouteStep(
    string Name,
    Func<bool> Done,
    Func<int, int> Dest,
    Action<int, List<PortOrder>>? AtPort = null,
    Func<(int X, int Y)?>? SeaPoint = null,
    int Village = -1,
    int SearchItem = -1,
    Func<long>? NeedGold = null,
    Func<bool>? Ready = null,
    bool Live = false,
    bool Econ = false);

public sealed partial class HuameiRunner
{
    // facility indices
    private const int FPlaza = 0, FTrade = 1, FYard = 2, FDock = 3, FTavern = 4, FGuild = 5, FGov = 7, FInn = 8, FRuin = 9, FGate = 11;

    private List<RouteStep> _route = new();
    private int _stepIdx = -1;
    private int _replans;
    private int _replanSerial = -1;
    private int _searchTries;
    private readonly Dictionary<string, long> _stepStart = new();

    private RouteStep? Cur => _stepIdx >= 0 && _stepIdx < _route.Count ? _route[_stepIdx] : null;

    private bool Flag(int f) => f is >= 0 and < 256 && ((W.EventFlags[f / 32] >> (f % 32)) & 1) != 0;
    private int TalkMark(int pid) => W.GetPerson(pid).TalkMark;
    private string DiplomatInfo()
    {
        int d = R.Crew.FindFlagshipRolePerson(1);
        if (d == Uw4Constants.NO_PERSON) d = R.Crew.ResolveRoleSpeaker(1);
        int hero = (int)W.ProtagonistId;
        return $"actor {d} eloq {R.Ability.GetPersonStat(d, 7, 6, 0)}; hero {hero} eloq {R.Ability.GetPersonStat(hero, 7, 6, 0)}";
    }

    private int _xregDay = -999;
    /// <summary>Probe: who could be made a vassal by a 威壓 letter, and from which sea areas.</summary>
    private void XregLog()
    {
        try
        {
            int el = R.Schemes.Eloquence();
            var proofs = Enumerable.Range(148, 7).Where(OwnsItem).Select(i => (int)W.Items[i].RegionIndex).ToList();
            var parts = new List<string>();
            foreach (int f in new[] { 4, 12, 16, 17, 19 })
            {
                if (W.Forces[f].CapitalTownId == Uw4Constants.NO_TOWN) { parts.Add($"#{f} gone"); continue; }
                var regs = new SortedDictionary<int, int>();
                for (int t = 0; t < Math.Min(97, W.Towns.Length); t++)
                {
                    if (!Uw4.Core.Rules.TownQueries.IsActive(W, t)) continue;
                    int sh = W.Towns[t].ForceShares.Where(x => x.ForceId == f).Sum(x => (int)x.SharePercent);
                    if (sh > 0) { int rg = Uw4.Core.Rules.TownQueries.RegionOf(W, t); regs[rg] = regs.GetValueOrDefault(rg) + sh; }
                }
                int tot = 0; foreach (ushort v in W.Forces[f].SeaAreaInfluence) tot += v;
                parts.Add($"#{f} tot {tot} fr {Friendship(f)} ov {W.Forces[f].OverlordForceId} war {(AtWar(f) ? 1 : 0)} idx {R.Schemes.SubjugateIndex(PF, f, el)} cap r{Uw4.Core.Rules.TownQueries.RegionOf(W, (int)W.Forces[f].CapitalTownId)} regs {string.Join("/", regs.Select(kv => $"r{kv.Key}:{kv.Value}" + (proofs.Contains(kv.Key) ? "*" : "")))}");
            }
            int me = 0; foreach (ushort v in W.Forces[PF].SeaAreaInfluence) me += v;
            Note($"[XREG] d{_bs.ElapsedDays} el {el} me {me} proofsR {string.Join(",", proofs)} | {string.Join(" | ", parts)}");
        }
        catch (Exception ex) { Note($"[XREG] err {ex.Message}"); }
    }

    private int Friendship(int force)
    {
        return Uw4.Core.Rules.SchemeRules.Friendship(W, PF, force);
    }

    private bool AtWar(int force)
    {
        int me = PF, lo = Math.Min(me, force), hi = Math.Max(me, force);
        return lo != hi && hi < W.Forces[lo].DiplomaticStates.Length && W.Forces[lo].DiplomaticStates[hi] == 2;
    }

    /// <summary>Sea area #1 by Core's rule: forces 0..23 with a capital; ties go to the lower force id.</summary>
    private bool IsFirst(int sea, int margin = 0)
    {
        int mine = Influence(sea);
        for (int f = 0; f < Math.Min(24, W.Forces.Length); f++)
        {
            if (f == PF || W.Forces[f].CapitalTownId == Uw4Constants.NO_TOWN) continue;
            int v = W.Forces[f].SeaAreaInfluence[sea];
            if (v > mine - margin || (v == mine - margin && f < PF && margin == 0)) return false;
        }
        return true;
    }

    private int BestRival(int sea, out int force)
    {
        force = -1;
        int best = 0;
        for (int f = 0; f < Math.Min(24, W.Forces.Length); f++)
        {
            if (f == PF || W.Forces[f].CapitalTownId == Uw4Constants.NO_TOWN) continue;
            int v = W.Forces[f].SeaAreaInfluence[sea];
            if (v > best) { best = v; force = f; }
        }
        return best;
    }

    private int Nearest(int from, params int[] towns)
        => towns.Where(t => TownQueries.IsActive(W, t)).OrderBy(t => _planner.Days(from, t)).DefaultIfEmpty(towns[0]).First();

    /// <summary>A port held outright by a house we are at war with: docking there starts a siege we lose.</summary>
    private int _siegeDest = -1;
    private int _siegeRetreatsSeen;
    // The siege target stays enterable until a siege on it is given up (then recover in a friendly port first).
    private bool Hostile(int t) => !(t == _siegeDest && _battle.SiegeRetreats == _siegeRetreatsSeen) && _planner.Share(t) <= 0 && (SiegedLately(t) || W.Towns[t].ForceShares.Any(x => x.ForceId != Uw4Constants.NO_FORCE && x.ForceId != PF && x.SharePercent >= 100 && AtWar(x.ForceId)));

    private readonly Dictionary<int, int> _siegeDay = new();
    /// <summary>A port that started a siege on us in the last 60 days: keep away from it (it is an enemy's outright).</summary>
    private bool SiegedLately(int t)
    {
        if (_battle.LastSiegeTown >= 0) { _siegeDay[_battle.LastSiegeTown] = (int)_bs.ElapsedDays; _battle.LastSiegeTown = -1; }
        return _siegeDay.TryGetValue(t, out int d) && _bs.ElapsedDays - d <= 60;
    }

    /// <summary>Ports never used as a stopover or market (HM_NOSTOP, default Madagascar 74: entering it after the Africa
    /// story fires E42 → E43 → E44, which takes 500,000 gold at Hangzhou and angers Tamsui).</summary>
    private static readonly HashSet<int> NoStopTowns = (Environment.GetEnvironmentVariable("HM_NOSTOP") ?? "74")
        .Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToHashSet();
    private bool NoStop(int t) => NoStopTowns.Contains(t);
    private int _treasLogNext;
    private bool _pairProbed;
    private static readonly double HopDays = EnvInt("HM_HOP_DAYS", 16);
    /// <summary>A timed leg (the Ceuta 30-day run): every port call costs a day, the supply budget is ample.</summary>
    private Func<bool> NoHop = () => false;

    /// <summary>Long legs go port to port: the farthest-forward town within one supply budget.</summary>
    private int Hop(int from, int dest)
    {
        double direct = _planner.Days(from, dest);
        if (direct <= HopDays || NoHop()) return dest;
        int best = dest;
        double bestLeft = direct;
        for (int t = 0; t < Math.Min(W.Towns.Length, Uw4Constants.TOWN_COUNT); t++)
        {
            if (t == from || t == dest || !TownQueries.IsActive(W, t) || Hostile(t) || NoStop(t)) continue;
            double leg = _planner.Days(from, t);
            if (leg > HopDays) continue;
            double left = _planner.Days(t, dest);
            if (left < bestLeft - 2) { bestLeft = left; best = t; }
        }
        if (best == dest)
        {
            // speed estimate too low for any hop inside the budget: take the shortest leg that still gets closer
            double bestLeg = double.MaxValue;
            for (int t = 0; t < Math.Min(W.Towns.Length, Uw4Constants.TOWN_COUNT); t++)
            {
                if (t == from || t == dest || !TownQueries.IsActive(W, t) || Hostile(t) || NoStop(t)) continue;
                double leg = _planner.Days(from, t), left = _planner.Days(t, dest);
                if (left < direct * 0.85 && leg < bestLeg) { bestLeg = leg; best = t; bestLeft = left; }
            }
        }
        if (best != dest) Note($"[HOP] d{_bs.ElapsedDays} {_bs.TownName(from)} → {_bs.TownName(best)} (then {bestLeft:F0}d to {_bs.TownName(dest)}; direct {direct:F0}d)");
        return best;
    }

    private Action<int, List<PortOrder>> Enter(int town, params int[] facs) => (here, o) =>
    {
        if (here != town) return;
        foreach (int f in facs) o.Add(NewOrder(here, OrderKind.EnterFacility, $"{Cur?.Name}: facility {f}", facilityId: f));
    };

    /// <summary>A guild's first kind-7 request at a town keeps that item off its shelf (InnGuildRules.ShelfItems).</summary>
    private bool ShelfReserved(int item, int town)
    {
        var slots = Uw4.Core.Persistence.WorldRequests.Slots(W);
        for (int i = 0; i < Uw4.Core.Persistence.WorldRequests.PoolCount; i++)
            if (slots[i].IssuerTownId == town && slots[i].Kind == 7) return slots[i].ItemId == item;
        return false;
    }

    private int _evSeen;
    private int _truceSent;
    private bool _waitHere, _itemProbeDone;
    private int _goodsProbeNext, _proxyProbeNext, _regionProbeNext;
    private long _lastTruceDay = -99;
    private static readonly bool TruceLate = EnvInt("HM_TRUCE_LATE", 0) == 1;
    private int _goodwillSent;
    private static readonly int TruceEarly = EnvInt("HM_TRUCE_EARLY", 8);
    private static readonly bool TruceFirst = EnvInt("HM_TRUCE_FIRST", 1) == 1;

    /// <summary>
    /// Kurushima turns its posture on us (and a truce letter loses ~100 points) once we share a port with it while at war,
    /// so before the truce we stay out of ports where it holds a share.
    /// </summary>
    private bool HoldContract(int town) => TruceFirst && _cfg.Stage == "route" && (AtWar(17) || Friendship(17) < FriendSafe)
        && W.Towns[town].ForceShares.Any(x => x.ForceId == 17 && x.SharePercent > 0);

    /// <summary>Kurushima declares war each month on any force it shares a port with while friendship is below 20.</summary>
    private static readonly int FriendSafe = EnvInt("HM_FRIEND_SAFE", 24);

    private static readonly int MaxTruce = EnvInt("HM_MAX_TRUCE", 60);
    private static readonly int TrucePerVisit = EnvInt("HM_TRUCE_PER_VISIT", 3);
    private static readonly int MaxShips = EnvInt("HM_MAX_SHIPS", 4);
    private readonly Dictionary<int, long> _villageDocked = new();

    /// <summary>Village menu during the route: note which village, rest when tired (the Korf leg is long).</summary>
    private bool RouteVillageMenu(PendingInput p)
    {
        (int fx, int fy) = _nav.FleetPos();
        var v = _bs.Data.Texts.SupplyVillages.OrderBy(x => PassMap.PixelDistance(fx, fy, x.X + 16, x.Y + 16)).First();
        if (!_villageDocked.ContainsKey(v.Id) || _villageDocked[v.Id] != _bs.ElapsedDays)
        {
            _villageDocked[v.Id] = _bs.ElapsedDays;
            _villageSerial++;
            _villageLast = v.Id;
            Note($"[VILLAGE] d{_bs.ElapsedDays} {v.Name}(#{v.Id}) fat={_bs.PlayerFleet.Fatigue} sail={_nav.SailableDays()}");
        }
        if (_bs.PlayerFleet.Fatigue >= 20 && _ui.ChooseByText(p, "住宿")) return true;
        return false;
    }
    private int _villageSerial, _villageLast = -1;

    private readonly Dictionary<int, int> _evDay = new();
    private int _evNoted;
    private int EvDay(int ev) => _evDay.TryGetValue(ev, out int d) ? d : int.MaxValue / 2;

    private void AdvanceRoute()
    {
        var pl = _bs.Session.PlayedEvents;
        for (; _evSeen < pl.Count; _evSeen++) _evDay.TryAdd(pl[_evSeen], (int)_bs.ElapsedDays);
        for (; _evNoted < pl.Count; _evNoted++) Note($"[EV] d{_bs.ElapsedDays} E{pl[_evNoted]} at {(_bs.CurrentTown != Uw4Constants.NO_TOWN ? _bs.TownName(_bs.CurrentTown) : "sea")}");
        int idx = _route.Count;
        for (int i = 0; i < _route.Count; i++)
        {
            if (_sticky.Contains(i)) continue;
            RouteStep st = _route[i];
            if (st.Done())
            {
                if (!st.Live) { _sticky.Add(i); Note($"[ROUTE] d{_bs.ElapsedDays} done: {st.Name} (gold {_bs.Gold:N0})"); }
                continue;
            }
            if (st.Ready != null && !st.Ready()) continue;
            idx = i;
            break;
        }
        if (idx != _stepIdx)
        {
            _stepIdx = idx;
            _searchTries = 0;
            if (Cur is RouteStep n)
            {
                Note($"[ROUTE] d{_bs.ElapsedDays} now: {n.Name} (gold {_bs.Gold:N0})");
                if (EnvInt("HM_INFLOG", 0) == 1)
                    Note("[INF] " + string.Join(" ", Enumerable.Range(0, 7).Select(sea => { int r = BestRival(sea, out int rf); return $"s{sea}:me{Influence(sea)}/#{rf}:{r}"; })));
                    if (Africa) HouseLog(12);
                if (_rec != null) { _rec.Goal = n.Name; _rec.Phase = PhaseOf(n.Name, _rec.Phase); }
            }
        }
    }

    /// <summary>Video chapter for a route step (tape `phase`), by the sea / chain the step belongs to; keeps the last one otherwise.</summary>
    private static string PhaseOf(string step, string last)
    {
        static bool Any(string s, params string[] keys) => keys.Any(s.Contains);
        if (Any(step, "E54", "E56", "七證")) return "結局";
        if (Any(step, "蓮葉", "印度洋", "巴斯拉", "卡利亥特廣場")) return "印度洋篇";
        if (Any(step, "北海道", "東亞", "大阪", "澳門", "京城", "科爾夫", "E141", "卡利亥特酒館認識", "卡利亥特酒館送", "卡利亥特公會買遺跡", "算盤")) return "東亞篇";
        if (Any(step, "地中海", "熱那亞", "亞力山卓", "伊斯坦堡", "休達", "雅典", "E108")) return "地中海篇";
        if (Any(step, "非洲", "索法拉", "聖喬治")) return "非洲篇";
        if (Any(step, "北海", "倫敦", "阿姆斯特丹", "萊姆")) return "北海篇";
        if (Any(step, "新大陸", "哈瓦那", "委拉克路斯", "加勒比", "喀勞", "補給村", "幽靈船", "繞南美")) return "新大陸篇";
        if (Any(step, "東南亞", "麻六甲", "鯊魚", "印尼", "雅加達", "關島", "庫恩", "魚翅", "魚貨")) return "東南亞篇";
        if (step.Contains("跑商")) return "跑商存錢";
        return last;
    }

    private readonly HashSet<int> _sticky = new();
    private bool _fleetProbeDone;
    private int _houseLogNext;

    private void FleetProbe()
    {
        foreach (int cid in new[] { 90, 91, 93 })
            for (int t = 0; t < W.Towns.Length; t++)
                for (int slot = 0; slot < 5; slot++)
                    if (R.Specialty.GetSpecialtyGrade(t, slot) < Uw4Constants.NO_SLOT && R.Specialty.GetSpecialtyCommodity(t, slot, true) == cid)
                        Note($"[FPROBE] sells c{cid} at {t} {_bs.TownName(t)} slot {slot} grade {R.Specialty.GetSpecialtyGrade(t, slot)} price {R.Prices.GetBuyPrice(t, cid, R.Specialty.GetSpecialtyGrade(t, slot))}");

        var wp = _nav.War;
        Note($"[FPROBE] d{_bs.ElapsedDays} my power {wp.MyPower():F0} ships {_bs.ShipCount} " + string.Join(" ", _bs.PlayerShips.Select(s => $"t{s.ShipTypeId}/c{s.CannonId}/g{s.RoomTypes.Count(r => r == 8)}/sail{s.SailorCount}/dur{s.Durability}")));
        Note($"[FPROBE] staff room19 ranking: " + string.Join(", ", R.Deck.RankCandidates(19).Take(8).Select(pid => $"#{pid} sch={R.Ability.GetPersonStat(pid, 8, 19, 0)}")) + $"; role sch={R.Schemes.Scheming()}");
        { var h = W.GetPerson((int)W.ProtagonistId); Note($"[FPROBE] hero sea {h.SeaExp} trade {h.TradeExp} lvl {Uw4.Core.Rules.AbilityRules.CompositeLevel(h)} sch {R.Ability.BasePersonStat((int)W.ProtagonistId, 8)} eloq {R.Ability.BasePersonStat((int)W.ProtagonistId, 7)}"); }
        Note($"[FPROBE] cabin: " + string.Join(" ", W.FlagshipCabinPersonIds.Where(x => x != Uw4Constants.NO_PERSON).Select(x => $"#{x}:sch{R.Ability.GetPersonStat(x, 8, 19, 0)}")));
        Note($"[FPROBE] item111 home {W.Items[111].HomeTownId} {_bs.TownName(W.Items[111].HomeTownId)} flags {W.Items[111].Flags}; item109 home {W.Items[109].HomeTownId} flags {W.Items[109].Flags}; hero room idx {Array.IndexOf(W.FlagshipCabinPersonIds, (byte)W.ProtagonistId)}");
        for (int r = 0; r < 7; r++) Note($"[FPROBE] region {r} top: " + string.Join(" ", Enumerable.Range(0, Math.Min(24, W.Forces.Length)).Where(i => W.Forces[i].CapitalTownId != 98 && W.Forces[i].SeaAreaInfluence[r] > 0).OrderByDescending(i => W.Forces[i].SeaAreaInfluence[r]).Take(4).Select(i => $"#{i}:{W.Forces[i].SeaAreaInfluence[r]}")));
        foreach (int force in new[] { 4, 12, 16, 19, 17 })
        {
            var f = W.Forces[force];
            int ld = R.Schemes.Leader(force);
            Note($"[FPROBE] force #{force} leader #{ld} sch {(ld is >= 0 and < 235 ? R.Ability.GetPersonStat(ld, 8, 19, 0) : -1)} talk {(ld is >= 0 and < 235 ? W.GetPerson(ld).TalkMark : -1)} war {Uw4.Core.Rules.SchemeRules.State(W, PF, force)} cap {f.CapitalTownId} treasury {f.TreasuryGold} inf [{string.Join(",", f.SeaAreaInfluence)}]");
            for (int i = 0; i < W.Fleets.Length; i++)
            {
                var fl = W.Fleets[i];
                if (wp.FleetForceOf(fl) != force || (fl.NavigationFlags & 1) != 0) continue;
                int n = fl.ShipInstanceIds.Count(x => x != Uw4Constants.NO_SHIP);
                if (n == 0) continue;
                Note($"[FPROBE]   fleet {i} cmd {fl.CommanderPersonId} ships {n} power {wp.FleetPower(fl):F0} pos ({fl.PosX},{fl.PosY}) town {fl.CurrentTownId} flags {fl.NavigationFlags}");
            }
        }
    }

    // ───────────────────────── port planning ─────────────────────────

    private readonly Dictionary<int, int> _leaderMark = new();

    private void PlanRoutePort(int town, List<PortOrder> orders)
    {
        if (_replanSerial != _bs.ArrivalSerial) { _replanSerial = _bs.ArrivalSerial; _replans = 0; _waitHere = false; }
        bool waited = _waitHere;
        _waitHere = false;
        _replans++;
        AdvanceRoute();
        RouteStep? s = Cur;
        if (_replans == 1)
        {
            foreach (int lf in new[] { 4, 12, 16, 19 })
            {
                int ld = R.Schemes.Leader(lf);
                int tm = ld is >= 0 and < 235 ? W.GetPerson(ld).TalkMark : -1;
                if (!_leaderMark.TryGetValue(lf, out int was) || was != tm) { _leaderMark[lf] = tm; Note($"[MET] d{_bs.ElapsedDays} force #{lf} leader #{ld} talk {tm} at {_bs.TownName(town)} step {s?.Name}"); }
            }
            Note($"[PORT] d{_bs.ElapsedDays} {_bs.TownName(town)}({town}) gold={_bs.Gold:N0} sail={_nav.SailableDays()} fat={_bs.PlayerFleet.Fatigue} step={s?.Name} eaInf={Influence(5)} war17={AtWar(17)} ships={_bs.ShipCount} dip={R.Crew.FindFlagshipRolePerson(1)} odo={_nav.OdoPx:F0} sea={_nav.SeaTicks / 48.0:F1}" + (s?.Name?.Contains("鯊魚") == true ? $" it4={W.Items[4].Flags} p25={W.GetPerson(25).ForceId}/{W.GetPerson(25).State}/{R.Crew.IsPlayerFleetMember(25)} p20={W.GetPerson(20).ForceId}/{W.GetPerson(20).State}/{R.Crew.IsPlayerFleetMember(20)} pf={W.PlayerForceId}" : ""));
            if (_bs.ElapsedDays - _xregDay >= 60) { _xregDay = (int)_bs.ElapsedDays; XregLog(); }
            Housekeeping(town, orders);
            HoldHousekeeping(town, orders);
        }
        // The fast flagship is bought, swapped in and refitted in one visit: later replans of the same visit can add the refit.
        if (FlagType > 0 && _replans > 1 && orders.Count == 0)
        {
            FastFlagOrders(town, orders);
            if (orders.Count > 0) return; // back to the street after the purchase / swap / refit, then re-plan
        }
        else if (FlagType > 0 && _replans == 1) FastFlagOrders(town, orders);
        if (_replans == 1)
        {
            if (EnvInt("HM_PAIRPROBE", 0) is int pp && pp > 0 && _bs.ElapsedDays >= pp && !_pairProbed)
            {
                _pairProbed = true;
                var rows = new List<(double Rate, string S)>();
                var towns = Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && HasFacility(t, 1)).ToList();
                foreach (int a in towns)
                {
                    var offers = _planner.OffersAt(a);
                    foreach (int b in towns)
                    {
                        if (a == b) continue;
                        double days = _planner.Days(a, b);
                        if (days <= 0 || days > 40) continue;
                        double prof = 0; int bags = 25; var what = new List<string>();
                        foreach (var x in offers.Where(o => !o.Double).Select(o => (o, m: (double)_planner.SellPrice(b, o.CommodityId, o.Grade) - o.Price)).Where(x => x.m > 0).OrderByDescending(x => x.m))
                        {
                            int n = Math.Min(bags, Math.Max(x.o.Quota, 0)); if (n <= 0) continue;
                            prof += n * x.m; bags -= n; what.Add($"c{x.o.CommodityId}x{n}@{x.m:F0}");
                            if (bags <= 0) break;
                        }
                        double mx = offers.Where(o => !o.Double).Select(o => (double)_planner.SellPrice(b, o.CommodityId, o.Grade) - o.Price).DefaultIfEmpty(0).Max();
                        rows.Add((prof / (days + 1), $"{_bs.TownName(a)}({a})→{_bs.TownName(b)}({b}) {days:F0}d quota-profit {prof:N0} /day {prof / (days + 1):N0} maxmargin {mx:N0} share {_planner.Share(a)}/{_planner.Share(b)} {string.Join(" ", what)}"));
                    }
                }
                foreach (var r in rows.OrderByDescending(r => r.Rate).Take(40)) Note("[PAIR] " + r.S);
            }
            if (EnvInt("HM_TREASLOG", 0) == 1 && _bs.ElapsedDays >= _treasLogNext)
            {
                _treasLogNext = (int)_bs.ElapsedDays + 250;
                Note($"[TREAS] d{_bs.ElapsedDays} " + string.Join(" ", Enumerable.Range(0, Math.Min(26, W.Forces.Length))
                    .Where(f => W.Forces[f].TreasuryGold > 200_000).OrderByDescending(f => W.Forces[f].TreasuryGold)
                    .Select(f => $"#{f}:{W.Forces[f].TreasuryGold / 1000}k/f{ActiveFleets(f)}{(AtWar(f) ? "W" : "")}")));
            }
            if (Africa && _bs.ElapsedDays >= _houseLogNext)
            {
                _houseLogNext = (int)_bs.ElapsedDays + 30; HouseLog(12);
                if (EnvInt("HM_GUNLOG", 0) == 1)
                    foreach (int gt in new[] { 3, 11 })
                        Note($"[GUN] d{_bs.ElapsedDays} {_bs.TownName(gt)} contractable {_planner.Contractable(gt)} eco {W.Towns[gt].EconomyDev} open {R.Specialty.FindSpecialtySlot(gt, 90)} shares {string.Join(",", W.Towns[gt].ForceShares.Select(x => $"{x.ForceId}:{x.SharePercent}"))}");
            }
            // HM_FOOT: one-bag contracts in every port of these seas we pass, so a later #1 campaign there still has a share to
            // invest from (a port the leader holds alone cannot be contracted, even at war).
            if (FootSeas.Contains(TownQueries.RegionOf(W, town)) && _planner.Share(town) <= 0 && _planner.Contractable(town)
                && _bs.Gold >= FootGold && !Hostile(town))
            {
                Note($"[FOOT] d{_bs.ElapsedDays} contract {_bs.TownName(town)} fee {_planner.ContractFee(town)} r{TownQueries.RegionOf(W, town)} me {Influence(TownQueries.RegionOf(W, town))}");
                orders.Add(NewOrder(town, OrderKind.ContractTown, $"foothold {_bs.TownName(town)}", maxBags: 1, reserveGold: 8_000));
            }
            if (!_itemProbeDone && Environment.GetEnvironmentVariable("HM_ITEMPROBE") is string ip)
            {
                _itemProbeDone = true;
                foreach (var id in ip.Split(',').Select(int.Parse))
                {
                    var it = W.Items[id];
                    int nt = Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t)).OrderBy(t => PassMap.PixelDistance(W.TownStatics[t].MapX, W.TownStatics[t].MapY, it.PosX, it.PosY)).First();
                    Note($"[ITEM] #{id} pos ({it.PosX},{it.PosY}) nearest {_bs.TownName(nt)} {PassMap.PixelDistance(W.TownStatics[nt].MapX, W.TownStatics[nt].MapY, it.PosX, it.PosY):F0}px");
                }
            }
            if (EnvInt("HM_PROXYPROBE", 0) == 1 && _bs.ElapsedDays >= _proxyProbeNext)
            {
                _proxyProbeNext = (int)_bs.ElapsedDays + 100;
                var mates = Enumerable.Range(0, W.Persons.Length).Where(p => p != (int)W.ProtagonistId && W.Persons[p].ForceId == PF).ToList();
                if (_proxyProbeNext <= 100)
                    for (int i = 0; i < W.Items.Length; i++)
                        if (W.Items[i].EquipEffectType == 5)
                            Note($"[PROXY] item #{i} +{W.Items[i].BonusValue} home {(W.Items[i].HomeTownId < W.Towns.Length ? _bs.TownName(W.Items[i].HomeTownId) : W.Items[i].HomeTownId.ToString())}");
                Note($"[PROXY] d{_bs.ElapsedDays} capital {W.Forces[PF].CapitalTownId} canForm {R.Proxy.CanForm(town)} cands {string.Join(",", R.Proxy.CandidateCommanders())} mates {string.Join(",", mates.Select(p => $"{p}:{R.Proxy.Leadership(p)}"))}");
            }
            if (Environment.GetEnvironmentVariable("HM_GOODSPROBE") is string gp && _bs.ElapsedDays >= _goodsProbeNext)
            {
                _goodsProbeNext = (int)_bs.ElapsedDays + 200;
                foreach (var c in gp.Split(',').Select(int.Parse))
                    foreach (int t in Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t)))
                        for (int sl = 0; sl < 5; sl++)
                            if (R.Specialty.GetSpecialtyCommodity(t, sl, true) == c)
                                Note($"[GOODS] d{_bs.ElapsedDays} c{c} {_bs.TownName(t)}({t}) slot {sl} grade {R.Specialty.GetSpecialtyGrade(t, sl)} open {R.Specialty.FindSpecialtySlot(t, c)} eco {W.Towns[t].EconomyDev} contractable {_planner.Contractable(t)} share {_planner.Share(t)} shares {string.Join(",", W.Towns[t].ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Select(x => $"#{x.ForceId}:{x.SharePercent}"))}");
            }
            if (EnvInt("HM_REGIONPROBE", -1) is int rp && rp >= 0 && _bs.ElapsedDays >= _regionProbeNext)
            {
                _regionProbeNext = (int)_bs.ElapsedDays + 300;
                var inf = Enumerable.Range(0, 24).Where(f => W.Forces[f].SeaAreaInfluence[rp] > 0).OrderByDescending(f => W.Forces[f].SeaAreaInfluence[rp]).Take(6);
                Note($"[REGION] d{_bs.ElapsedDays} r{rp} influence {string.Join(",", inf.Select(f => $"#{f}:{W.Forces[f].SeaAreaInfluence[rp]}"))}");
                foreach (int t in RegionTowns(rp))
                    Note($"[REGION] d{_bs.ElapsedDays} {_bs.TownName(t)}({t}) eco {W.Towns[t].EconomyDev} mil {W.Towns[t].MilitaryDev} contractable {_planner.Contractable(t)} share {_planner.Share(t)} shares {string.Join(",", W.Towns[t].ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Select(x => $"#{x.ForceId}:{x.SharePercent}"))}");
            }
            if (_fleetProbeDone == false && EnvInt("HM_FLEETPROBE", -1) is int pd && pd >= 0 && _bs.ElapsedDays >= pd) { _fleetProbeDone = true; FleetProbe(); }
        }
        if (s is { Econ: true })
        {
            if (_replans == 1) { s.AtPort?.Invoke(town, orders); PlanEconPort(town, orders); }
            else orders.Add(NewOrder(town, OrderKind.Depart, "econ leg", destinationTownId: town == 54 ? 55 : 54));
            return;
        }
        if (s == null)
        {
            // Steps left but none ready yet (a 30-day wait): trade near here. Sailing "home" to Hangzhou from the North Sea went
            // over the Arctic and broke the crew (seed 29 day 4148).
            if (_route.Where((st, i) => !_sticky.Contains(i)).Any(st => !st.Done()))
            {
                if (_replans == 1) { PlanEconLeg(town, orders); return; }
                int nb = Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => t != town && TownQueries.IsActive(W, t) && !Hostile(t)).OrderBy(t => _planner.Days(town, t)).First();
                orders.Add(NewOrder(town, OrderKind.Depart, "wait for a step: next port", destinationTownId: nb)); return;
            }
            if (_proofDays.Count(dd => dd >= 0) < 7) { _routeOut = true; return; }
            orders.Add(NewOrder(town, OrderKind.Depart, "route finished", destinationTownId: town == 54 ? 55 : 54)); return;
        }

        long need = s.NeedGold?.Invoke() ?? 0;
        if (s.AtPort != null && (_replans <= 4 || _replans <= 40 && waited) && _bs.Gold >= need)
        {
            int before = orders.Count;
            s.AtPort(town, orders);
            if (orders.Count > before) return; // come back to the street and re-plan after these
        }
        if (_bs.Gold < need)
        {
            Note($"[ROUTE] d{_bs.ElapsedDays} {s.Name}: need {need:N0}, have {_bs.Gold:N0} → trade");
            PlanEconLeg(town, orders);
            return;
        }
        _seaStage = -1;
        if (s.SeaPoint?.Invoke() is (int X, int Y) pt)
        {
            // Sail port to port to the port nearest the point first; a long open-sea leg runs out of water on the way.
            int nt = Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && !Hostile(t))
                .OrderBy(t => PassMap.PixelDistance(W.TownStatics[t].MapX, W.TownStatics[t].MapY, pt.X, pt.Y)).First();
            double dHere = PassMap.PixelDistance(W.TownStatics[town].MapX, W.TownStatics[town].MapY, pt.X, pt.Y);
            double dNear = PassMap.PixelDistance(W.TownStatics[nt].MapX, W.TownStatics[nt].MapY, pt.X, pt.Y);
            if (nt != town && dHere > dNear + 400)
            {
                int hop = Hop(town, nt);
                _seaStage = hop;
                Note($"[SEA] d{_bs.ElapsedDays} {s.Name}: first to {_bs.TownName(nt)} via {_bs.TownName(hop)} (point {dNear:F0} px from it)");
                if (_planner.Share(town) > 0)
                    orders.Add(NewOrder(town, OrderKind.TradeSingleVisit, $"trade -> {_bs.TownName(hop)}", destinationTownId: hop, reserveGold: 8_000));
                orders.Add(NewOrder(town, OrderKind.Depart, s.Name, destinationTownId: hop, allowAutoSail: true));
                return;
            }
            orders.Add(NewOrder(town, OrderKind.Depart, s.Name, destX: pt.X, destY: pt.Y, allowAutoSail: false));
            return;
        }
        _battle.AvoidSieges = EnvInt("HM_NOSIEGE", 1) == 1; _siegeDest = -1;
        int dest = s.Dest(town);
        if (dest >= 0 && dest != town) dest = Hop(town, dest);
        if (dest < 0 || dest == town)
        {
            // nothing to do here and nowhere to go: trade a leg rather than loop in port
            PlanEconLeg(town, orders);
            return;
        }
        if (_planner.Share(town) > 0)
            orders.Add(NewOrder(town, OrderKind.TradeSingleVisit, $"trade -> {_bs.TownName(dest)}", destinationTownId: dest, reserveGold: Math.Max(8_000, need)));
        orders.Add(NewOrder(town, OrderKind.Depart, s.Name, destinationTownId: dest, allowAutoSail: true));
    }

    private long _yardProbeNext;
    private static readonly int[] FootSeas = (Environment.GetEnvironmentVariable("HM_FOOT") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
    private static readonly int FootGold = EnvInt("HM_FOOT_GOLD", 50_000);
    private void Housekeeping(int town, List<PortOrder> orders)
    {
        _nav.AvoidHostilePortZones = _campDecl.Keys.Any(AtWar);
        if (_docks == 1) Probe();
        if (EnvInt("HM_YARDPROBE", 0) is int yp && yp > 0 && _bs.ElapsedDays >= _yardProbeNext)
        {
            _yardProbeNext = _bs.ElapsedDays + yp;
            int[] fast = { 4, 5, 6, 7, 14, 19, 25, 26, 29 };
            for (int t = 0; t < W.Towns.Length && t < W.TownStatics.Length; t++)
            {
                if (!HasFacility(t, FYard)) continue;
                var specs = R.Shipyard.BuildableSpecs(t, 4).Where(sp => fast.Contains(sp.Id)).Select(sp => $"t{sp.Id}").ToList();
                if (specs.Count > 0) Note($"[YARD] d{_bs.ElapsedDays} {_bs.TownName(t)}({t}) {string.Join(",", specs)}");
            }
        }
        if (_bs.PlayerFleet.Fatigue >= 35 && HasFacility(town, FInn) && _bs.Gold >= 500)
            orders.Add(NewOrder(town, OrderKind.RestAtInn, $"fatigue {_bs.PlayerFleet.Fatigue}"));
        if (HasFacility(town, FYard) && _bs.PlayerShips.Any(s => s.MaxDurability > 0 && s.Durability < s.MaxDurability * 0.88))
            orders.Add(NewOrder(town, OrderKind.RepairAll, "repair"));
        // Kurushima (#17) is at war with Li from the start; its fleets around Japan sink a two-junk fleet.
        // A truce letter: success if rand(200) (+100 when posture targets differ) < eloquence/5 + 20*ourInf/theirInf + friendship.
        if (AtWar(17) && HasFacility(town, FGuild) && _bs.Gold >= 12_000 && _truceSent < MaxTruce && (!TruceLate || IsFirst(5) || Cur?.Name == "來島停戰"))
        {
            int per = W.Forces[17].StrategicPosture[1] == PF ? TrucePerVisit : TruceEarly;
            for (int k = 0; k < per && _truceSent < MaxTruce; k++)
            {
                _truceSent++;
                orders.Add(NewOrder(town, OrderKind.SendTruce, $"truce to Kurushima #{_truceSent}", targetItemId: 17));
            }
            if (R.Crew.FindFlagshipRolePerson(1) != (int)W.ProtagonistId)
            {
                _port.HeroRoomType = 6;
                orders.Insert(0, NewOrder(town, OrderKind.ApplyDeck, "Huamei to the aide's cabin (letters)"));
            }
            Note($"[TRUCE] d{_bs.ElapsedDays} letters to #{_truceSent} at {_bs.TownName(town)}; inf {W.Forces[PF].SeaAreaInfluence.Sum(x => (int)x)} vs {W.Forces[17].SeaAreaInfluence.Sum(x => (int)x)}; posture {W.Forces[PF].StrategicPosture[1]} vs {W.Forces[17].StrategicPosture[1]}; friend {Friendship(17)}; eloq {R.Schemes.Eloquence()}; {DiplomatInfo()}");
        }
        // After the truce, goodwill letters lift friendship past 20 so a shared port does not restart the war.
        if (TruceFirst && !AtWar(17) && Friendship(17) < FriendSafe && HasFacility(town, FGuild) && _bs.Gold >= 12_000 && _goodwillSent < 30)
        {
            for (int k = 0; k < 3; k++)
            {
                _goodwillSent++;
                orders.Add(NewOrder(town, OrderKind.SendGoodwill, $"goodwill to Kurushima #{_goodwillSent}", targetItemId: 17));
            }
            if (R.Crew.FindFlagshipRolePerson(1) != (int)W.ProtagonistId)
            {
                _port.HeroRoomType = 6;
                orders.Insert(0, NewOrder(town, OrderKind.ApplyDeck, "Huamei to the aide's cabin (letters)"));
            }
            Note($"[GOODWILL] d{_bs.ElapsedDays} letters to #{_goodwillSent} at {_bs.TownName(town)}; friend {Friendship(17)}");
        }
        if (Abacus && _port.Wears(13, 112) && ShipIds().FirstOrDefault(-1) is int fl && fl >= 0 && W.Ships[fl].RoomTypes.Contains((byte)20)
            && R.Crew.FindFlagshipRolePerson(3) != 13)
        {
            orders.Insert(0, NewOrder(town, OrderKind.ApplyDeck, "#13 to the purser's cabin (overbuy)"));
            Note($"[PURSER] d{_bs.ElapsedDays} deck #13 acc={R.Ability.CalcAccountingCap(13)}");
        }
        // More junks while trading for East Asia first place: income scales with cargo rooms.
        if (Cur?.Name.StartsWith("跑商存錢") == true && HasFacility(town, FYard) && _bs.ShipCount < MaxShips && !FlagSlotReserved() && _bs.Gold >= BuyShipGold)
            orders.Add(NewOrder(town, OrderKind.BuyCustomShip, $"copy junk #{JunkTemplate()}", targetShipId: JunkTemplate(), reserveGold: BuyShipReserve));
        if (_bs.PlayerShips.Any(s => s.SailorCount < R.Ships.RequiredCrew(s)) && HasFacility(town, FTavern))
        {
            orders.Add(NewOrder(town, OrderKind.RecruitSailors, "crew", allowTreatAll: false));
            orders.Add(NewOrder(town, OrderKind.CrewAlloc, "crew alloc"));
        }
    }

    /// <summary>One trade leg in the current sea area (the econ stage's choice).</summary>
    private int _seaStage = -1;

    private void PlanEconLeg(int town, List<PortOrder> orders)
    {
        bool contracting = false;
        if ((EaTowns.Contains(town) || _planner.Share(town) <= 0) && _planner.Contractable(town) && _bs.Gold >= 10_000)
        {
            contracting = true;
            orders.Add(NewOrder(town, OrderKind.ContractTown, $"open {_bs.TownName(town)}", maxBags: ContractBags, reserveGold: 8_000));
        }
        var markets = EaTowns.Where(t => TownQueries.IsActive(W, t) && MarketOpen(t) && (_planner.Share(t) > 0 || t == town && contracting)).ToList();
        // Away from East Asia, trade among our ports nearby: the old fallback sailed for Hangzhou across the Arctic.
        if (!EaTowns.Contains(town))
        {
            var near = Enumerable.Range(0, Uw4Constants.TOWN_COUNT)
                .Where(t => TownQueries.IsActive(W, t) && (MarketOpen(t) || t == town) && (_planner.Share(t) > 0 || t == town || _planner.Contractable(t)) && !Hostile(t) && (t == town || _planner.Days(town, t) <= 25)).ToList();
            if (near.Count(t => t != town) > 0) markets = near;
        }
        int d = TradePort(town, markets) ?? (EaTowns.Contains(town) || markets.All(t => t == town) ? (town == 54 ? 55 : 54)
            : markets.Where(t => t != town).OrderBy(t => _planner.Days(town, t)).First());
        Note($"[ECON] d{_bs.ElapsedDays} {_bs.TownName(town)} trade leg -> {_bs.TownName(d)} ({markets.Count} markets)");
        orders.Add(NewOrder(town, OrderKind.TradeSingleVisit, $"trade -> {_bs.TownName(d)}", destinationTownId: d, reserveGold: 8_000));
        orders.Add(NewOrder(town, OrderKind.Depart, $"trade leg to {_bs.TownName(d)}", destinationTownId: d, allowAutoSail: true));
    }

    // ───────────────────────── at sea ─────────────────────────

    private void StepRouteOcean()
    {
        AdvanceRoute();
        if (TryStartHunt()) return;
        RouteStep? s = Cur;
        (int fx, int fy) = _nav.FleetPos();
        if (s != null && s.SearchItem >= 0 && !OwnsItem(s.SearchItem))
        {
            Item it = W.Items[s.SearchItem];
            double d = PassMap.PixelDistance(fx, fy, it.PosX, it.PosY);
            if (d <= Math.Max(20, R.SeaSearch.Radius() - 2) && _searchTries < 5)
            {
                _searchTries++;
                Note($"[SEARCH] d{_bs.ElapsedDays} ({fx},{fy}) #{s.SearchItem} dist {d:F0} radius {R.SeaSearch.Radius()}");
                _ui.Do(new OpenExplore(), $"search #{s.SearchItem}");
                return;
            }
        }
        // a finished sea goal with nothing after it: stop circling the search point, head for the nearest friendly port
        if (s == null && _nav.Destination is { TownId: null } dz && !dz.Why.StartsWith("緊急") && !_nav.VillageDetourActive)
        {
            int nb = Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && !Hostile(t))
                .OrderBy(t => PassMap.PixelDistance(W.TownStatics[t].MapX, W.TownStatics[t].MapY, fx, fy)).First();
            _nav.SetDestination(SeaDestination.Town(W, nb, "route idle: nearest port"));
        }
        // keep the navigator pointed at the current step's goal (a finished sea goal hands over to the next step's port)
        if (s != null)
        {
            if (_seaStage >= 0)
            {
                if (_nav.Destination == null || _nav.Destination.TownId != _seaStage)
                    if (!(_nav.Destination?.Why.StartsWith("緊急") ?? false) && !_nav.VillageDetourActive)
                        _nav.SetDestination(SeaDestination.Town(W, _seaStage, s.Name));
            }
            else if (s.SeaPoint?.Invoke() is (int X, int Y) pt)
            {
                if (_nav.Destination == null || _nav.Destination.TownId != null || _nav.Destination.X != pt.X || _nav.Destination.Y != pt.Y)
                    if (!(_nav.Destination?.Why.StartsWith("緊急") ?? false) && !_nav.VillageDetourActive)
                        _nav.SetDestination(new SeaDestination(null, pt.X, pt.Y, s.Name));
            }
            else if (_nav.Destination is { TownId: int to } && Hostile(to) && !_nav.VillageDetourActive)
            {
                // The port went hostile (war landed, a siege started): pick the step's destination again from here.
                int near = _nav.NearestKnownTown(fx, fy);
                _battle.AvoidSieges = EnvInt("HM_NOSIEGE", 1) == 1; _siegeDest = -1;
                int dest = s.Dest(near);
                if (dest >= 0 && Hostile(dest)) dest = -1;
                if (dest < 0) dest = Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && !Hostile(t) && t != to)
                    .OrderBy(t => PassMap.PixelDistance(W.TownStatics[t].MapX, W.TownStatics[t].MapY, fx, fy)).First();
                Note($"[NAV] d{_bs.ElapsedDays} {_bs.TownName(to)} is hostile now; re-route to {_bs.TownName(dest)}");
                _nav.SetDestination(SeaDestination.Town(W, dest, s.Name));
            }
            else if (_nav.Destination == null || _nav.Destination.TownId == null && !_nav.VillageDetourActive)
            {
                _battle.AvoidSieges = EnvInt("HM_NOSIEGE", 1) == 1; _siegeDest = -1;
                int dest = s.Dest(_nav.NearestKnownTown(fx, fy));
                if (dest >= 0) _nav.SetDestination(SeaDestination.Town(W, dest, s.Name));
            }
        }
        _ui.Do(_nav.NextAction(), "sail");
    }

    private bool WantVillage()
    {
        if (Cur is not RouteStep s || s.Village < 0) return false;
        SupplyVillage? v = _bs.Data.Texts.SupplyVillages.FirstOrDefault(x => x.Id == s.Village);
        if (v == null) return false;
        (int fx, int fy) = _nav.FleetPos();
        return PassMap.PixelDistance(fx, fy, v.X, v.Y) < 200;
    }

    private (int X, int Y)? VillagePoint(int id)
    {
        SupplyVillage? v = _bs.Data.Texts.SupplyVillages.FirstOrDefault(x => x.Id == id);
        return v == null ? null : (v.X, v.Y);
    }

    /// <summary>Story choices that the route cares about (by option text); otherwise the first option.</summary>
    private static readonly string[] PreferredChoices = { "依靠磁石" };

    private bool ChooseRouteOption(PendingInput p)
    {
        var opts = p.MenuOptions ?? Array.Empty<MenuChoice>();
        foreach (string want in PreferredChoices)
            if (opts.FirstOrDefault(o => o.Enabled && o.Text.Contains(want, StringComparison.Ordinal)) is MenuChoice c)
            {
                Note($"[CHOICE] d{_bs.ElapsedDays} {c.Text.Trim()} of [{string.Join(" | ", opts.Select(o => o.Text.Trim()))}]");
                return _ui.Do(new ChooseMenuItem(c.Index), $"choice {c.Text.Trim()}");
            }
        Note($"[CHOICE] d{_bs.ElapsedDays} first of [{string.Join(" | ", opts.Select(o => o.Text.Trim()))}]");
        return _ui.ChooseFirst(p);
    }

    private int? MatchTown(string text)
    {
        int? best = null;
        int len = 0;
        for (int t = 0; t < Uw4Constants.TOWN_COUNT && t < W.TownStatics.Length; t++)
        {
            string name = W.TownStatics[t].Name;
            if (name.Length > len && text.Contains(name, StringComparison.Ordinal)) { best = t; len = name.Length; }
        }
        return best;
    }
}
