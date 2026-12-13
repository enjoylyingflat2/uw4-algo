using Uw4.Bot.Player;
using Uw4.Core;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// The last three proofs and the ending (decoded from event_all_triggers_3 / scripts_3), appended with HM_LATE=1.
/// New World #154: Havana E63 (Charlie joins) → NW influence 2,000 → Havana guild E298 → Caribbean port entries until the
/// ghost ship (E34 spawns it, E29 when the battle ends) → Havana guild E299 → Escante (#19) gone → Veracruz governor E127 →
/// Callao village E301 #187; Veracruz guild #172 → Havana gate E296, ruin 19 → Havana E102 #180; NW dock E128 #161 → search.
/// Indian Ocean #151: Charlie + one of Jonas/Tirelli/Manuel, IO ≥ 1,000 → Basra yard E274/E275 → Basra guild E276 #184;
/// IO inn E117 (#177 + #184) #158 → search. Basra tavern E129 (Al joins) on the way.
/// South-East Asia #152: Calicut plaza E134 (Sevi, James aboard); SEA ≥ 1,000 + Sevi + Al → Malacca guild E263; leaving an
/// Indonesian port E105 spawns the shark, "feed" gives #4; #4 unlocks fin/caviar at a market; one bag to Malacca guild
/// E264/E265; Jakarta guild #168 → Malacca gate E266 #178. Kuhn (#16) gone + SEA first → SEA dock E112 → Malacca dock
/// E113 → Guam village E300 #185; SEA dock E114 #159 → search. Ending: all seven → any port E54 → Hangzhou E56.
/// </summary>
public sealed partial class HuameiRunner
{
    private const int Havana = 61, Veracruz = 65, Basra = 38, Malacca = 47, Jakarta = 50, Lisbon = 11;
    private const int Kuhn = 16, Escante = 19, IoSea = 3, SeaSea = 4, NwSea = 6, Callao = 17, Guam = 20;
    private const int Charlie = 21, Jonas = 7, Tirelli = 16, Manuel = 26, Al = 20, Sevi = 25, James = 14, Shark = 4;
    private static readonly bool Late = EnvInt("HM_LATE", 0) == 1;
    private static readonly int LateNwInf = EnvInt("HM_NW_INF", 2000);

    private bool InFleet(int person) => person < W.Persons.Length && W.Persons[person].ForceId == PF;
    private bool Has(params int[] items) => items.Any(OwnsItem);

    private int RegionPort(int here, int region, int fac)
        => TownQueries.RegionOf(W, here) == region && HasFacility(here, fac) && !Hostile(here) ? here
            : RegionTowns(region).Where(t => HasFacility(t, fac) && !Hostile(t)).OrderBy(t => _planner.Days(here, t)).DefaultIfEmpty(-1).First();

    private Action<int, List<PortOrder>> RegionEnter(int region, int fac, string what) => (here, o) =>
    {
        if (TownQueries.RegionOf(W, here) == region && HasFacility(here, fac) && !Hostile(here)) o.Add(NewOrder(here, OrderKind.EnterFacility, what, facilityId: fac));
    };

    /// <summary>Hop between the ports of one sea area (an arrival or a departure there rolls the event).</summary>
    private int HopIn(int here, int seaArea)
    {
        var ports = Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && W.TownStatics[t].SeaAreaId == seaArea && !Hostile(t) && t != here).ToList();
        return ports.Count == 0 ? -1 : ports.OrderBy(t => _planner.Days(here, t)).First();
    }

    private RouteStep BuyAt(string name, int item, Func<bool> done, int maxGold = 15_000)
    {
        int town = W.Items[item].HomeTownId;
        return new($"{(town < W.TownStatics.Length ? _bs.TownName(town) : "?")}公會買 #{item}", () => done() || OwnsItem(item), _ => town,
            (here, o) => { if (here == town) o.Add(NewOrder(here, OrderKind.GuildBuyItem, $"buy #{item}", targetItemId: item, maxGold: maxGold, reserveGold: 2_000)); },
            NeedGold: () => maxGold);
    }


    /// <summary>The cargo fleet has no gun rooms; the ghost ship (400 hull, never loses crew) only sinks to cannon fire.
    /// Each ship turns cargo rooms past what the trade needs into gun rooms (Core RemodelSession: at most 4, only in slots
    /// that size class allows) and takes the best cannon the yard sells. Set once; the econ refit then leaves the guns alone.</summary>
    private bool _keepGuns;
    private bool _gunsDone;
    // Rapid-fire #5 (range 98, needs military 7,000) out-ranges what the ghost shoots back with; else the best within reach.
    private int GunYard(int here)
    {
        var yards = Enumerable.Range(0, Uw4Constants.TOWN_COUNT)
            .Where(t => TownQueries.IsActive(W, t) && HasFacility(t, FYard) && !Hostile(t)).ToList();
        int rapid = yards.Where(t => W.Towns[t].MilitaryDev >= 7000).OrderBy(t => _planner.Days(here, t)).DefaultIfEmpty(-1).First();
        if (rapid >= 0 && _planner.Days(here, rapid) <= 75) return rapid;
        return yards.OrderBy(t => _planner.Days(here, t) - W.Towns[t].MilitaryDev / 500.0).DefaultIfEmpty(-1).First();
    }

    private static bool GunSlotOk(int size, int slot) => size switch { 0 => slot != 16, 1 => slot < 18, 2 => slot < 25, _ => false };

    private byte[] GunCabins(Ship sh)
    {
        byte[] want = (byte[])sh.RoomTypes.Clone();
        int size = R.Ships.SizeClass(sh);
        // Spare cargo first (the cargo is sold before the refit), then troops, then supply above three rooms: the ghost fight
        // lasts about 25 days on 120 hands and the hull is back to 400 next time, so the flagship keeps its stores.
        int keepCargo = EnvInt("HM_GUN_KEEPCARGO", 2), keepSupply = EnvInt("HM_GUN_KEEPSUPPLY", 3);
        int guns = EnvInt("HM_GUNS", 3); // 4 rooms cost 404k at #5 (deck multiplier 27 vs 9)
        foreach ((byte from, Func<bool> ok) in new (byte, Func<bool>)[] { (10, () => want.Count(r => r == 10) > keepCargo), (7, () => true), (9, () => want.Count(r => r == 9) > keepSupply) })
            for (int slot = 0; slot < want.Length && want.Count(r => r == 8) < guns; slot++)
                if (want[slot] == from && GunSlotOk(size, slot) && ok()) want[slot] = 8;
        return want;
    }

    private RouteStep GunRefit() => GunRefitStep("船廠改裝砲艙（打幽靈船）", () => _gunsDone, () => _gunsDone = true, GunYard, () => Played(298));

    // duet HM_SIEGE_GUNS="12,16": gun rooms for the house removal's sieges. Core: a shell takes cannon power x (3 x gun rooms + 1) / 2
    // off the port's defence and the reload shortens by one step a gun room; the trade fleet has none, so Sofala's 3,300 defence
    // lost 100 in 2,000 steps and the port held at 100% for 1,100 days. The cargo rooms come back after the removal (Econ refit).
    private readonly HashSet<int> _siegeGuns = new();
    private RouteStep SiegeGunRefit(int force, string tag) => GunRefitStep($"船廠改裝砲艙（攻{tag}的港）", () => _siegeGuns.Contains(force),
        () => _siegeGuns.Add(force), SharkYard, () => true);
    private RouteStep SiegeGunsOff(int force) => new($"撤砲艙（#{force} 滅家後）", () => !_keepGuns, _ => -1, (here, o) => { _keepGuns = false; },
        Econ: true);

    // The shark (type 36, hull 500, resets every battle) only takes cannon fire; one gun room scratched 30 hull in 1,100 steps.
    private bool _sharkGuns;
    private int SharkYard(int here) => Enumerable.Range(0, Uw4Constants.TOWN_COUNT)
        .Where(t => TownQueries.IsActive(W, t) && HasFacility(t, FYard) && !Hostile(t))
        .OrderBy(t => _planner.Days(here, t) - W.Towns[t].MilitaryDev / 1000.0).DefaultIfEmpty(-1).First();
    private RouteStep SharkGunRefit() => GunRefitStep("船廠改裝砲艙（打鯊魚）", () => _sharkGuns, () => _sharkGuns = true, SharkYard, () => Played(263), bestAll: true);

    private RouteStep GunRefitStep(string name, Func<bool> done, Action mark, Func<int, int> yard, Func<bool> ready, bool bestAll = false) => new(name, done, yard, (here, o) =>
    {
        if (!HasFacility(here, FYard) || yard(here) != here) return;
        _keepGuns = true;
        int best = R.Shipyard.AvailableCannonTypesCount(W.Towns[here].MilitaryDev) - 1;
        // Core refuses to turn a cargo room into a gun room while the goods would no longer fit: sell first.
        if (HasFacility(here, FTrade) && ShipIds().Any(id => W.Ships[id].CargoSlots.Any(c => c.CommodityId != Uw4Constants.NO_COMMODITY)))
            o.Add(NewOrder(here, OrderKind.TradeSingleVisit, "sell before the gun refit", sellOnly: true));
        // The flagship reloads in (1100 - gunnery) / 10 steps, an escort in (550 - captain) / 10: escorts get gun rooms too,
        // with the #1 curved gun they carry (range 98, cheap); the flagship also takes the best cannon.
        int n = 0;
        foreach (int sid in ShipIds().Take(EnvInt("HM_GUN_SHIPS", 5)))
        {
            Ship sh = W.Ships[sid];
            byte[] want = GunCabins(sh);
            // The shark keeps its 500 hull only within one battle (about 16 days of cannon fire): the flagship's troop rooms
            // become supply rooms so its stores last the whole fight.
            if (bestAll && n == 0)
                for (int slot = 0; slot < want.Length; slot++)
                    if (want[slot] == 7) want[slot] = 9;
            int? cannon = n++ == 0 || bestAll ? (best > sh.CannonId ? best : null) : (sh.CannonId < 1 ? 1 : null);
            if (!want.SequenceEqual(sh.RoomTypes) || cannon != null)
                o.Add(NewOrder(here, OrderKind.RemodelShip, $"gun refit #{sid} guns {want.Count(r => r == 8)} cannon {cannon?.ToString() ?? "-"}",
                    targetShipId: sid, desiredCabins: want, desiredCannonId: cannon));
        }
        Note("[GUNS] yards: " + string.Join(" ", Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && HasFacility(t, FYard))
            .OrderByDescending(t => W.Towns[t].MilitaryDev).Take(12).Select(t => $"{_bs.TownName(t)}({t}):{W.Towns[t].MilitaryDev}/{_planner.Days(here, t):F0}d{(Hostile(t) ? "/H" : "")}")));
        Note($"[GUNS] d{_bs.ElapsedDays} {_bs.TownName(here)} mil {W.Towns[here].MilitaryDev} best cannon {best} gold {_bs.Gold:N0} " + string.Join(" ", ShipIds().Select(id => $"t{W.Ships[id].ShipTypeId}/c{W.Ships[id].CannonId}/g{W.Ships[id].RoomTypes.Count(r => r == 8)}")));
        _port.GunnerFirst = true;
        if (bestAll) _port.MustSeat.UnionWith(new[] { 20, 25 }); // the cub only comes with Al #20 and Sevi #25 aboard (NavalBattleFlow.Victory.cs)
        o.Add(NewOrder(here, OrderKind.ApplyDeck, "gunner to the gun room"));
        mark();
    }, NeedGold: () => 150_000, Ready: ready);

    // ── Callao (village 17) is on the Pacific side: sail round South America by supply villages ──
    private const int RioV = 2, MontevideoV = 7, ValparaisoV = 4;
    private bool _southRefit;

    private int YardNear(int here) => HasFacility(here, FYard) && !Hostile(here) ? here
        : Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t) && !Hostile(t) && HasFacility(t, FYard))
            .OrderBy(t => _planner.Days(here, t)).First();

    /// <summary>Gun, troop and spare cargo rooms become supply rooms: water and food for the legs round Cape Horn (5 ships sailed 16 days).</summary>
    private RouteStep SouthRefit() => new("改物資艙（繞南美去喀勞）", () => _southRefit, YardNear, (here, o) =>
    {
        if (!HasFacility(here, FYard)) return;
        _keepGuns = false;
        if (HasFacility(here, FTrade) && ShipIds().Any(id => W.Ships[id].CargoSlots.Any(c => c.CommodityId != Uw4Constants.NO_COMMODITY)))
            o.Add(NewOrder(here, OrderKind.TradeSingleVisit, "sell before the supply refit", sellOnly: true));
        foreach (int sid in ShipIds())
        {
            byte[] cur = W.Ships[sid].RoomTypes, want = (byte[])cur.Clone();
            for (int k = want.Length - 1; k >= 0; k--)
                if (want[k] is 7 or 8 || want[k] == 10 && want.Count(r => r == 10) > KeepCargo) want[k] = 9;
            if (!want.SequenceEqual(cur))
                o.Add(NewOrder(here, OrderKind.RemodelShip, $"south supply refit #{sid}", targetShipId: sid, desiredCabins: want));
        }
        Note($"[SOUTH] d{_bs.ElapsedDays} {_bs.TownName(here)} supply refit, sail {_nav.SailableDays()} gold {_bs.Gold:N0} " + string.Join(" ", ShipIds().Select(id => $"#{id}:s{W.Ships[id].RoomTypes.Count(r => r == 9)}/sailors{W.Ships[id].SailorCount}")));
        _southRefit = true;
    }, NeedGold: () => 30_000);

    private bool _cargoBack;

    /// <summary>Back from Callao: supply rooms turn back into cargo rooms, or trade earns nothing (seed 29 sat at 15k gold for 400 days).</summary>
    private RouteStep CargoBack() => new("恢復貨艙（喀勞回來）", () => _cargoBack, YardNear, (here, o) =>
    {
        if (!HasFacility(here, FYard)) return;
        foreach (int sid in ShipIds())
        {
            byte[] want = CargoCabins(W.Ships[sid].RoomTypes);
            if (!want.SequenceEqual(W.Ships[sid].RoomTypes))
                o.Add(NewOrder(here, OrderKind.RemodelShip, $"cargo back #{sid}", targetShipId: sid, desiredCabins: want));
        }
        Note($"[SOUTH] d{_bs.ElapsedDays} {_bs.TownName(here)} cargo back, gold {_bs.Gold:N0}");
        _cargoBack = true;
    }, NeedGold: () => 20_000);

    private RouteStep SouthVillage(string name, int village, Func<bool> skip, Func<bool> ready)
    {
        RouteStep v = VillageStep(name, village);
        return v with { Done = () => skip() || v.Done(), Ready = ready };
    }

    private void GunnerSeat(int here, List<PortOrder> o)
    {
        if (R.Crew.FindFlagshipRolePerson(9) == Uw4Constants.NO_PERSON && R.Deck.RankCandidates(8).Any())
        {
            _port.GunnerFirst = true;
            o.Insert(0, NewOrder(here, OrderKind.ApplyDeck, "gunner to the gun room"));
        }
        Note($"[GUNNER] d{_bs.ElapsedDays} #{R.Crew.FindFlagshipRolePerson(9)} gunnery {R.Ability.GetRoleStat(9, 6, 0)} cands {string.Join(",", R.Deck.RankCandidates(8).Take(4))} flag rooms {string.Join("", W.Ships[ShipIds().First()].RoomTypes.Select(r => (char)('a' + r)))} seats {string.Join(",", W.FlagshipCabinPersonIds.Select((x, i) => (x, i)).Where(t => t.x != Uw4Constants.NO_PERSON).Select(t => $"{t.i}:{t.x}"))}");
    }

    private List<RouteStep> LateSteps()
    {
        bool got180() => Has(180, 161, 154);
        bool got187() => Has(187, 161, 154);
        bool got184() => Has(184, 158, 151);
        bool got178() => Has(178, 159, 152);
        bool got185() => Has(185, 159, 152);
        bool second() => InFleet(Jonas) || InFleet(Tirelli) || InFleet(Manuel);
        var r = new List<RouteStep>
        {
            // ── New World ──
            new("哈瓦那進港，查理加入 E63", () => InFleet(Charlie) || got184(), _ => Havana),
            BribeOrRemove("新大陸：滅埃斯康特（擠股＋壞話）", Escante) with { Done = () => HouseGone(Escante) || Played(127) || got187() },
            Campaign($"新大陸勢力 {LateNwInf}", NwSea, LateNwInf, Havana) with { Done = () => Influence(NwSea) >= LateNwInf || Played(298) || got180() },
            new("哈瓦那公會 E298 接幽靈船", () => Played(298) || got180(), _ => Havana, Enter(Havana, FGuild), Ready: () => Influence(NwSea) >= LateNwInf),
            GunRefit() with { Done = () => _gunsDone || Played(29) || got180() },
            new("加勒比海進港遇幽靈船 E29", () => Played(29) || got180(), here => HopIn(here, 19), GunnerSeat, Ready: () => Played(298)),
            new("哈瓦那公會 E299", () => Played(299) || got180(), _ => Havana, Enter(Havana, FGuild), Ready: () => Played(29)),
            BuyAt("委拉克路斯公會買 #172", 172, got180),
            new("哈瓦那城門 E296、遺跡 19", () => Flag(19) || got180() || W.Items[180].HomeTownId == Uw4Constants.NO_TOWN && OwnsItem(180), _ => Havana, Enter(Havana, FGate), Ready: () => Played(299) && OwnsItem(172)),
            new("哈瓦那 E102 拿 #180", got180, here => here == Havana ? HopIn(here, 19) : Havana),
            new("委拉克路斯總督府 E127", () => Played(127) || got187(), _ => Veracruz, Enter(Veracruz, FGov), Ready: () => HouseGone(Escante)),
            SouthRefit() with { Done = () => _southRefit || got187(), Ready = () => Played(127) },
            SouthVillage("補給村里約熱內盧（去喀勞）", RioV, got187, () => Played(127)),
            SouthVillage("補給村蒙特維多（去喀勞）", MontevideoV, got187, () => Played(127)),
            SouthVillage("補給村法耳巴拉索（去喀勞）", ValparaisoV, got187, () => Played(127)),
            VillageStep("補給村喀勞 E301 拿 #187", Callao) with { Done = got187, Ready = () => Played(127) },
            SouthVillage("補給村法耳巴拉索（回）", ValparaisoV, () => Has(161, 154), got187),
            SouthVillage("補給村蒙特維多（回）", MontevideoV, () => Has(161, 154), got187),
            SouthVillage("補給村里約熱內盧（回）", RioV, () => Has(161, 154), got187),
            CargoBack() with { Ready = () => got187() && _southRefit },
            new("新大陸碼頭 E128 合成 #161", () => Has(161, 154), here => RegionPort(here, NwSea, FDock), RegionEnter(NwSea, FDock, "E128 NW dock"), Ready: () => got180() && got187()),
            new("海上探索新大陸霸者之證 #154", () => OwnsItem(154), _ => -1, SeaPoint: () => (W.Items[154].PosX, W.Items[154].PosY), SearchItem: 154, Ready: () => OwnsItem(161)),

            // ── Indian Ocean ──
            new("第二位夥伴（曼努埃爾／鐵禮列／傑拿斯）", () => second() || got184(),
                here => Nearest(here, SaoJorge, Alexandria),
                (here, o) => { if (here is SaoJorge or Alexandria) o.Add(NewOrder(here, OrderKind.EnterFacility, "companion dock", facilityId: FDock)); }),
            Campaign("印度洋勢力 1000", IoSea, 1000, Basra) with { Done = () => Influence(IoSea) >= 1000 || Played(275) || got184() },
            new("巴斯拉造船廠 E274/E275", () => Played(275) || Flag(30) || got184(), _ => Basra, Enter(Basra, FYard),
                Ready: () => InFleet(Charlie) && second() && Influence(IoSea) >= 1000),
            new("巴斯拉公會 E276 拿 #184", got184, _ => Basra, Enter(Basra, FGuild), Ready: () => Played(275) || Flag(30)),
            new("巴斯拉酒館 E129 阿爾加入", () => InFleet(Al) || got178(), _ => Basra, Enter(Basra, FTavern)),
            new("印度洋旅館 E117 合成 #158", () => Has(158, 151), here => RegionPort(here, IoSea, FInn), RegionEnter(IoSea, FInn, "E117 IO inn"), Ready: () => OwnsItem(177) && got184()),
            new("海上探索印度洋霸者之證 #151", () => OwnsItem(151), _ => -1, SeaPoint: () => (W.Items[151].PosX, W.Items[151].PosY), SearchItem: 151, Ready: () => OwnsItem(158)),

            // ── South-East Asia ──
            new("卡利亥特廣場 E134 塞維加入", () => InFleet(Sevi) || got178(), _ => Calicut, Enter(Calicut, FPlaza), Ready: () => InFleet(James)),
            BribeOrRemove("東南亞：滅庫恩（擠股＋壞話）", Kuhn) with { Done = () => HouseGone(Kuhn) || Played(112) || got185() },
            Campaign("東南亞勢力 1000", SeaSea, 1000, Malacca) with { Done = () => Influence(SeaSea) >= 1000 || Played(263) || got178() },
            new("麻六甲公會 E263", () => Played(263) || got178(), _ => Malacca, Enter(Malacca, FGuild),
                Ready: () => InFleet(Sevi) && InFleet(Al) && Influence(SeaSea) >= 1000),
            SharkGunRefit() with { Done = () => _sharkGuns || OwnsItem(Shark) || FinOpen() || Played(264) || Played(265) || got178() },
            new("印尼出港遇鯊魚，飼養拿 #4", () => OwnsItem(Shark) || FinOpen() || Played(264) || Played(265) || got178(), here => HopIn(here, 15), Ready: () => Played(263)),
            new("交易所讓出鯊魚幼魚", () => FinOpen() || Played(264) || Played(265) || got178(), here => FinTown(here),
                (here, o) => { if (here == FinTown(here)) o.Add(NewOrder(here, OrderKind.EnterFacility, "give shark cub", facilityId: FTrade)); }, Ready: () => OwnsItem(Shark)),
            new("買魚翅或魚子醬 1 艙", () => Played(264) || Played(265) || got178() || KeepFishBag(), here => FinMarket(here),
                (here, o) =>
                {
                    if (here != FinMarket(here)) return;
                    _port.HoldCargo[FinCommodity(here)] = 1;
                    o.Add(NewOrder(here, OrderKind.TradeSingleVisit, "buy one bag of fin/caviar", destinationTownId: Malacca, reserveGold: 8_000));
                }, Ready: FinOpen),
            new("麻六甲公會 E264/E265 交魚貨", () => { bool d = Played(264) || Played(265) || got178(); if (d) { _port.HoldCargo.Remove(20); _port.HoldCargo.Remove(21); } return d; },
                _ => Malacca, Enter(Malacca, FGuild), Ready: () => Held(21) + Held(20) >= 1),
            BuyAt("雅加達公會買 #168", 168, got178),
            new("麻六甲城門 E266 拿 #178", got178, _ => Malacca, Enter(Malacca, FGate), Ready: () => (Played(264) || Played(265)) && OwnsItem(168)),
            Campaign("東南亞第一", SeaSea, 1000, Malacca) with { Done = () => IsFirst(SeaSea) || Played(112) || got185() },
            new("東南亞碼頭 E112", () => Played(112) || got185(), here => RegionPort(here, SeaSea, FDock) == Malacca ? HopIn(here, 14) : RegionPort(here, SeaSea, FDock),
                (here, o) => { if (here != Malacca) RegionEnter(SeaSea, FDock, "E112 SEA dock")(here, o); }, Ready: () => HouseGone(Kuhn) && IsFirst(SeaSea)),
            new("麻六甲碼頭 E113", () => Played(113) || got185(), _ => Malacca, Enter(Malacca, FDock), Ready: () => Played(112)),
            VillageStep("關島 E300 拿 #185", Guam) with { Done = got185, Ready = () => Played(113) },
            new("東南亞碼頭 E114 合成 #159", () => Has(159, 152), here => RegionPort(here, SeaSea, FDock), RegionEnter(SeaSea, FDock, "E114 SEA dock"), Ready: () => got178() && got185()),
            new("海上探索東南亞霸者之證 #152", () => OwnsItem(152), _ => -1, SeaPoint: () => (W.Items[152].PosX, W.Items[152].PosY), SearchItem: 152, Ready: () => OwnsItem(159)),

            // ── Ending ──
            new("七證進港 E54", () => Played(54), here => Nearest(here, Hangzhou, 55, Malacca, Basra), Ready: () => Enumerable.Range(148, 7).All(OwnsItem)),
            new("杭州 E56 結局", () => Played(56), _ => Hangzhou, Ready: () => Played(54)),
        };
        return r;
    }

    // A trade leg may buy the bag before this step does: hold whatever fin/caviar is aboard until the Malacca guild takes it.
    private bool KeepFishBag()
    {
        foreach (int c in new[] { 21, 20 })
            if (Held(c) >= 1) { _port.HoldCargo[c] = 1; return true; }
        return false;
    }

    // Fin (21) / caviar (20): markets whose locked specialty slot opens with the shark cub (#4).
    private IEnumerable<(int Town, int Commodity)> FishSlots()
    {
        foreach (int t in Enumerable.Range(0, Uw4Constants.TOWN_COUNT).Where(t => TownQueries.IsActive(W, t)))
            for (int sl = 0; sl < 5; sl++)
            {
                int c = R.Specialty.GetSpecialtyCommodity(t, sl, true);
                if (c is 20 or 21) yield return (t, c);
            }
    }

    private bool FinOpen() => FishSlots().Any(x => R.Specialty.FindSpecialtySlot(x.Town, x.Commodity) >= 0);

    private int FinTown(int here)
        => FishSlots().Select(x => x.Town).Where(t => !Hostile(t) && HasFacility(t, FTrade)).OrderBy(t => _planner.Days(here, t)).DefaultIfEmpty(-1).First();

    private int FinMarket(int here)
        => FishSlots().Where(x => R.Specialty.FindSpecialtySlot(x.Town, x.Commodity) >= 0 && !Hostile(x.Town)).Select(x => x.Town)
            .OrderBy(t => _planner.Days(here, t)).DefaultIfEmpty(-1).First();

    private int FinCommodity(int town)
        => FishSlots().Where(x => x.Town == town && R.Specialty.FindSpecialtySlot(x.Town, x.Commodity) >= 0).Select(x => x.Commodity).DefaultIfEmpty(21).First();
}
