using System.Collections.Generic;
using System.Linq;
using System;
using Uw4.Core.Rules;
using Uw4.Data;
using Uw4.Core.Flow;

namespace Uw4.Bot.Speedrun;

/// <summary>East Asia proof #153 (route v1): plaza E141 → Calicut map #171 → Osaka/Macau chain → gate and ruin 18 → Korf #179.</summary>
public sealed partial class HuameiRunner
{
    private const int Osaka = 59, Macau = 56, Calicut = 42, Hangzhou = 54, Korf = 22;

    private const int Hokkaido = 18;
    private static readonly int EconGold = EnvInt("HM_ECON_GOLD", 200_000);

    private int SupplyRooms(int sid) => W.Ships[sid].RoomTypes.Count(r => r == 9);
    private bool SupplyRoomsOk() => ShipIds().All(i => W.Ships[i].RoomTypes.Count(r => r == 10) <= KeepCargo);
    private static readonly int KeepCargo = EnvInt("HM_KEEP_CARGO", 1);

    private void AddSupplyRefit(int here, List<PortOrder> o)
    {
        foreach (int sid in ShipIds())
        {
            byte[] cur = W.Ships[sid].RoomTypes, want = (byte[])cur.Clone();
            for (int k = want.Length - 1; k >= 0; k--)
                if (want[k] == 10 && want.Count(r => r == 10) > KeepCargo) want[k] = 9;
            if (!want.SequenceEqual(cur) && !_origRooms.ContainsKey(sid)) _origRooms[sid] = (byte[])cur.Clone();
            if (!want.SequenceEqual(cur)) o.Add(NewOrder(here, OrderKind.RemodelShip, $"supply refit #{sid}", targetShipId: sid, desiredCabins: want));
        }
    }

    private readonly Dictionary<int, byte[]> _origRooms = new();

    private bool CargoRestored() => ShipIds().All(i => !_origRooms.TryGetValue(i, out byte[]? r) || W.Ships[i].RoomTypes.Count(x => x == 10) >= r.Count(x => x == 10));

    private void AddCargoRestore(int here, List<PortOrder> o)
    {
        foreach (int sid in ShipIds())
            if (_origRooms.TryGetValue(sid, out byte[]? r) && !W.Ships[sid].RoomTypes.SequenceEqual(r))
                o.Add(NewOrder(here, OrderKind.RemodelShip, $"cargo restore #{sid}", targetShipId: sid, desiredCabins: (byte[])r.Clone()));
    }

    private static readonly int InvestKeep = EnvInt("HM_INVEST_KEEP", 30_000);
    private int _investSerial = -1;

    /// <summary>EA first place: invest at East Asia ports where Li holds shares (one invest per visit), trade in between.</summary>
    /// <summary>
    /// Influence bought at one EA town: each share point is worth (eco + mil + 1000) / 2000 influence, and a point taken
    /// from a force at war with us also takes that much from them. Eco points cost EconomyDev/2, mil points MilitaryDev/2;
    /// the cheaper kind goes first, capped by the free plus squeezable share room.
    /// </summary>
    private (double Gain, int Eco, int Mil, int Points) InvestPlan(int t, long budget)
    {
        if (!TownQueries.IsActive(W, t) || _planner.Share(t) <= 0 || budget <= 0) return default;
        int room = _port.AvailableShareRoom(t);
        if (room <= 0) return default;
        var town = W.Towns[t];
        int occ = town.ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Sum(x => (int)x.SharePercent);
        int unocc = Math.Max(0, 100 - occ);
        double k = (town.EconomyDev + town.MilitaryDev + 1000) / 2000.0;
        int se = _planner.InvestStep(t);
        int sm = SpeedrunGuards.IsMilitaryInvestForbidden(t) || town.MilitaryDev >= 9900 ? int.MaxValue : Math.Max(1, R.Palace.MilitaryStep(t));
        int eco = 0, mil = 0;
        long left = budget;
        int free = Math.Min(room, 100);
        foreach (bool ecoFirst in se <= sm ? new[] { true, false } : new[] { false, true })
        {
            int step = ecoFirst ? se : sm;
            if (step == int.MaxValue || free <= 0) continue;
            int n = (int)Math.Min(free, left / step);
            if (n <= 0) continue;
            if (ecoFirst) eco = n; else mil = n;
            free -= n;
            left -= (long)n * step;
        }
        int pts = eco + mil;
        int squeeze = Math.Max(0, pts - unocc);
        return (k * (pts + squeeze), eco, mil, pts);
    }

    private long InvestBudget => Math.Max(0, (long)_bs.Gold - InvestKeep);

    private int BestInvestTown(int here)
    {
        int best = -1;
        double bestRate = 0;
        foreach (int t in EaTowns)
        {
            var pl = InvestPlan(t, InvestBudget);
            if (pl.Points <= 0) continue;
            double days = t == here ? 0 : _planner.Days(here, t);
            double rate = pl.Gain / (days + pl.Points / 20.0 + 2);
            if (rate > bestRate) { bestRate = rate; best = t; }
        }
        return best;
    }

    private void InvestEa(int here, List<PortOrder> o)
    {
        if (!EaTowns.Contains(here) || _investSerial == _bs.ArrivalSerial || _bs.Gold < InvestKeep + 20_000) return;
        var pl = InvestPlan(here, InvestBudget);
        BestRival(5, out int rival);
        Note($"[INVEST] d{_bs.ElapsedDays} {_bs.TownName(here)} gold {_bs.Gold:N0} EA {Influence(5)} vs #{rival} {(rival >= 0 ? W.Forces[rival].SeaAreaInfluence[5] : 0)}; plan eco {pl.Eco} mil {pl.Mil} gain {pl.Gain:F0} war17={AtWar(17)}");
        if (pl.Points <= 0) return;
        _investSerial = _bs.ArrivalSerial;
        if (pl.Eco > 0) o.Add(NewOrder(here, OrderKind.InvestEco, "東亞勢力 eco", maxBags: pl.Eco, reserveGold: InvestKeep));
        if (pl.Mil > 0) o.Add(NewOrder(here, OrderKind.InvestMil, "東亞勢力 mil", maxBags: pl.Mil, reserveGold: InvestKeep));
    }

    /// <summary>Head for the best place to buy influence once there is money to spend; otherwise trade (-1).</summary>
    private int InvestDest(int here) => _bs.Gold >= InvestKeep + InvestMinSpend ? BestInvestTown(here) : -1;
    private static readonly int InvestMinSpend = EnvInt("HM_INVEST_MIN", 40_000);

    private RouteStep VillageStep(string name, int village)
    {
        int serialAtStart = -1;
        return new RouteStep(name, () =>
            {
                if (serialAtStart < 0) serialAtStart = _villageSerial;
                return _villageSerial > serialAtStart && _villageDocked.TryGetValue(village, out long d) && d >= 0 && _villageLast == village;
            }, _ => -1, SeaPoint: () => VillagePoint(village), Village: village);
    }

    private const int Amsterdam = 2, Mary = 215, Clifford = 4, NsSea = 0;

    /// <summary>
    /// North Sea proof #148 (decoded triggers): Amsterdam guild #128 (gift) and #162 (map); London tavern meet Mary and give #128
    /// (TalkMark 215 ≥ 2); North Sea ≥ 700 → NS dock E256 → London guild E257 (lends Lime's drip #21); 30 days later London guild
    /// E261; London gate E255 (#162) → street E90 #174. Clifford (#4) gone + NS first → London dock E124 → Amsterdam tavern E125 #181.
    /// NS dock E126 (#174 + #181) → #155 → sea search #148.
    /// </summary>
    private List<RouteStep> NorthSeaSteps()
    {
        bool Got174() => OwnsItem(174) || OwnsItem(155) || OwnsItem(148);
        bool Got181() => OwnsItem(181) || OwnsItem(155) || OwnsItem(148);
        int nsDock(int here) => TownQueries.RegionOf(W, here) == NsSea && HasFacility(here, FDock) && !Hostile(here) ? here : Amsterdam;
        return new List<RouteStep>
        {
            new("阿姆斯特丹公會買 #128、#162", () => (OwnsItem(128) || TalkMark(Mary) >= 2) && (OwnsItem(162) || Got174()), _ => Amsterdam,
                (here, o) =>
                {
                    if (here != Amsterdam) return;
                    if (!OwnsItem(128) && TalkMark(Mary) < 2) o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy gift #128", targetItemId: 128, maxGold: 12_000, reserveGold: 2_000));
                    if (!OwnsItem(162) && !Got174()) o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy London map #162", targetItemId: 162, maxGold: 12_000, reserveGold: 2_000));
                }, NeedGold: () => 20_000),
            new("倫敦酒館認識瑪麗", () => TalkMark(Mary) >= 1 || Got174(), _ => London,
                (here, o) => { if (here == London) o.Add(NewOrder(here, OrderKind.Drink, "drink, meet Mary", targetItemId: -1)); }, Ready: () => !Hostile(London)),
            new("倫敦酒館送瑪麗 #128", () => TalkMark(Mary) >= 2 || Got174(), _ => London,
                (here, o) => { if (here == London) o.Add(NewOrder(here, OrderKind.Drink, "gift #128 to Mary", targetItemId: 128)); }, Ready: () => !Hostile(London) && OwnsItem(128)),
            BribeOrRemove("北海：滅克利福德（擠股＋壞話）", Clifford) with { Ready = () => TalkMark(Mary) >= 2 },
            NsInfluence(700),
            new("北海碼頭 E256", () => Played(256) || Got174(), nsDock,
                (here, o) => { if (nsDock(here) == here) o.Add(NewOrder(here, OrderKind.EnterFacility, "E256 NS dock", facilityId: FDock)); },
                Ready: () => TalkMark(Mary) >= 2 && Influence(NsSea) >= 700),
            new("倫敦公會 E257 借萊姆的滴汁", () => Played(257) || Got174(), _ => London, Enter(London, FGuild), Ready: () => Played(256) && !Hostile(London)),
            // E257 without #21 only opens its search; E258 (London guild, holding #21) records the day E261 counts 30 days from.
            new("海上探索萊姆的滴汁 #21", () => OwnsItem(21) || Played(258) || Got174(), _ => -1, SeaPoint: () => (W.Items[21].PosX, W.Items[21].PosY), SearchItem: 21,
                Ready: () => Played(257)),
            new("倫敦公會 E258 交萊姆的滴汁", () => Played(258) || Got174(), _ => London, Enter(London, FGuild), Ready: () => OwnsItem(21) && !Hostile(London)),
            new("倫敦公會 E261（交藥滿 30 天）", () => Played(261) || Got174(), _ => London, Enter(London, FGuild),
                Ready: () => Played(258) && _bs.ElapsedDays >= EvDay(258) + 30 && !Hostile(London)),
            new("倫敦城門 E255→E90 #174", Got174, _ => London, Enter(London, FGate), Ready: () => Played(261) && OwnsItem(162) && !Hostile(London)),
            Campaign("北海第一", NsSea, 700, London) with { Ready = () => !Got181() },
            new("倫敦碼頭 E124", () => Played(124) || Got181(), _ => London, Enter(London, FDock), Ready: () => HouseGone(Clifford) && IsFirst(NsSea)),
            new("阿姆斯特丹酒館 E125 #181", Got181, _ => Amsterdam, Enter(Amsterdam, FTavern), Ready: () => Played(124)),
            new("北海碼頭 E126 合成 #155", () => OwnsItem(155) || OwnsItem(148), nsDock,
                (here, o) => { if (nsDock(here) == here) o.Add(NewOrder(here, OrderKind.EnterFacility, "E126 NS dock", facilityId: FDock)); },
                Ready: () => OwnsItem(174) && OwnsItem(181)),
            new("海上探索北海霸者之證 #148", () => OwnsItem(148), _ => -1, SeaPoint: () => (W.Items[148].PosX, W.Items[148].PosY), SearchItem: 148,
                Ready: () => OwnsItem(155)),
        };
    }

    private RouteStep NsInfluence(int floor) => Campaign($"北海勢力 {floor}", NsSea, floor, London) with { Done = () => Influence(NsSea) >= floor || Played(256) };

    private List<RouteStep> BuildRoute()
    {
        List<RouteStep>? afSteps = null;
        var r = new List<RouteStep>
        {
            new($"跑商存錢到 {EconGold:N0}", () => _bs.Gold >= EconGold, _ => -1, Econ: true),
            new("跑商、投資到東亞第一", () => IsFirst(5) || OwnsItem(186) || OwnsItem(160) || OwnsItem(153), InvestDest, InvestEa, Live: true, Econ: !SmartInvest),
            new("來島停戰", () => !AtWar(17) || OwnsItem(186) || OwnsItem(160) || OwnsItem(153), _ => -1, Live: true, Econ: true),
            new("E108 杭州公會拿 #186", () => OwnsItem(186) || OwnsItem(160) || OwnsItem(153), _ => Hangzhou, Enter(Hangzhou, FGuild)),
            new("E141 南洋廣場", () => Played(141),
                here => Nearest(here, 81, 49, 47, 48),
                (here, o) => { if (here is 81 or 49 or 47 or 48) o.Add(NewOrder(here, OrderKind.EnterFacility, "E141 plaza", facilityId: FPlaza)); }),
            new("卡利亥特公會買遺跡地圖 #171", () => OwnsItem(171) || Played(277) || Flag(34),
                _ => Calicut,
                (here, o) =>
                {
                    if (here != Calicut) return;
                    o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy #171", targetItemId: 171, maxGold: 6_000, reserveGold: 2_000));
                },
                NeedGold: () => 6_000, Ready: () => !ShelfReserved(171, Calicut)),
            new("大阪酒館認識櫻子", () => TalkMark(231) != 0 || Played(278),
                _ => Osaka,
                (here, o) => { if (here == Osaka) o.Add(NewOrder(here, OrderKind.Drink, "drink, meet Sakurako", targetItemId: -1)); }),
            new("E278 大阪酒館", () => Played(278), _ => Osaka, Enter(Osaka, FTavern)),
            new("E279 澳門酒館", () => Played(279), _ => Macau, Enter(Macau, FTavern), NeedGold: () => 2_500),
            new("E280 澳門碼頭", () => Played(280), _ => Macau, Enter(Macau, FDock)),
            new("E281 澳門總督府", () => Played(281), _ => Macau, Enter(Macau, FGov)),
            new("E282 大阪酒館", () => Played(282), _ => Osaka, Enter(Osaka, FTavern)),
            new("E277 大阪城門、遺跡 18、E96", () => Flag(34) || Played(96), _ => Osaka, Enter(Osaka, FGate), Ready: () => OwnsItem(171)),
            new("大阪改物資艙（去科爾夫）", () => SupplyRoomsOk(), _ => Osaka,
                (here, o) => { if (HasFacility(here, FYard)) AddSupplyRefit(here, o); }, Ready: () => Flag(34)),
            VillageStep("北海道補給（去）", Hokkaido) with { Ready = () => Flag(34) },
            new("科爾夫 E305 拿 #179", () => OwnsItem(179) || Played(305), _ => -1,
                SeaPoint: () => VillagePoint(Korf), Village: Korf, Ready: () => Flag(34)),
            VillageStep("北海道補給（回）", Hokkaido) with { Ready = () => OwnsItem(179) },
            new("恢復貨艙", () => CargoRestored(), here => HasFacility(here, FYard) ? here : Hangzhou,
                (here, o) => { if (HasFacility(here, FYard)) AddCargoRestore(here, o); }, Ready: () => OwnsItem(179)),
            new("E109 東亞碼頭合成竹地圖 #160", () => OwnsItem(160) || OwnsItem(153), here => EaTowns.Contains(here) ? here : Hangzhou,
                (here, o) => { if (EaTowns.Contains(here)) o.Add(NewOrder(here, OrderKind.EnterFacility, "E109 dock", facilityId: FDock)); }),
            new("海上探索東亞霸者之證 #153", () => OwnsItem(153), _ => -1, SeaPoint: () => (W.Items[153].PosX, W.Items[153].PosY), SearchItem: 153),
        };
        if (Abacus)
        {
            // Money v2: Kinokuniya abacus (#112, Osaka guild, accounting +39) on #13 → purser ≥160 → overbuy at double price.
            r.InsertRange(0, new List<RouteStep>
            {
                new($"跑商存錢到 {AbacusGold:N0}（買算盤前）", () => _bs.Gold >= AbacusGold || OwnsItem(112) || _port.Wears(13, 112), _ => -1, Econ: true),
                new("大阪公會買算盤 #112", () => OwnsItem(112) || _port.Wears(13, 112), _ => Osaka,
                    (here, o) => { if (here == Osaka) o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy abacus #112", targetItemId: 112, maxGold: 22_000, reserveGold: 3_000)); },
                    NeedGold: () => 22_000),
                new("#13 裝上算盤", () => _port.Wears(13, 112), here => here,
                    (here, o) => { Note($"[ABACUS] d{_bs.ElapsedDays} equip; wears={_port.Wears(13, 112)} acc={R.Ability.CalcAccountingCap(13)}"); o.Add(NewOrder(here, OrderKind.EquipItem, "equip abacus on #13", targetItemId: 112, facilityId: 13)); }),
            });
        }
        if (Lotus)
        {
            // Indian Ocean half 1 (lotus #177) on the same trip as the Kinkakuji map: bowl #142 from its home guild,
            // meet Venaicher (#226) and give the bowl at the Calicut tavern, then enter the tavern as Indian Ocean #1.
            int bowlTown = W.Items[142].HomeTownId;
            bool LotusDone() => OwnsItem(177);
            _campSafeBy[3] = new[] { Calicut, 43, 44 };
            int at = r.FindIndex(x => x.Name.StartsWith("E141"));
            r.InsertRange(at, new List<RouteStep>
            {
                new($"{_bs.TownName(bowlTown)}公會買黑琉璃碗 #142", () => OwnsItem(142) || TalkMark(226) >= 2 || LotusDone(), _ => bowlTown,
                    (here, o) => { if (here == bowlTown) o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy bowl #142", targetItemId: 142, maxGold: 12_000, reserveGold: 2_000)); },
                    NeedGold: () => 12_000),
            });
            int map = r.FindIndex(x => x.Name.StartsWith("卡利亥特公會買遺跡地圖"));
            r.InsertRange(map + 1, new List<RouteStep>
            {
                new("卡利亥特酒館認識委奈治爾", () => TalkMark(226) >= 1 || LotusDone(), _ => Calicut,
                    (here, o) => { if (here == Calicut) o.Add(NewOrder(here, OrderKind.Drink, "drink, meet Venaicher", targetItemId: -1)); }),
                new("卡利亥特酒館送黑琉璃碗", () => TalkMark(226) >= 2 || LotusDone(), _ => Calicut,
                    (here, o) => { if (here == Calicut) o.Add(NewOrder(here, OrderKind.Drink, "gift bowl #142", targetItemId: 142)); },
                    Ready: () => OwnsItem(142)),
                new($"跑商存錢到 {IoGold:N0}（印度洋第一前）", () => IoGold <= 0 || _bs.Gold >= IoGold || IsFirst(3) || LotusDone(), _ => -1, Econ: true),
                Campaign("印度洋第一（投資小港）", 3, LotusFloor, Calicut, war: IoWar) with { Ready = () => !LotusDone() },
                new("卡利亥特酒館拿不枯萎的蓮葉 #177", LotusDone, _ => Calicut, Enter(Calicut, FTavern),
                    Ready: () => TalkMark(226) >= 2 && IsFirst(3)),
            });
            if (Environment.GetEnvironmentVariable("HM_IO_AFTER") is string ioAfter && ioAfter.Length > 0)
            {
                // Save-up, campaign and lotus later in the run (e.g. after the East Asia proof), when money comes faster.
                int s0 = r.FindIndex(x => x.Name.StartsWith("跑商存錢到") && x.Name.Contains("印度洋第一前"));
                var moved = r.GetRange(s0, 3);
                r.RemoveRange(s0, 3);
                int after = r.FindIndex(x => x.Name.StartsWith(ioAfter));
                r.InsertRange(after < 0 ? r.Count : after + 1, moved);
            }
        }
        {
            if (Africa)
            {
                int lotus = r.FindIndex(x => x.Name.StartsWith("卡利亥特酒館拿不枯萎的蓮葉"));
                if (lotus < 0) lotus = r.FindIndex(x => x.Name.StartsWith("卡利亥特公會買遺跡地圖")); // no lotus: right after the Calicut map
                var af = new List<RouteStep>();
                if (AfricaBook)
                {
                    int sev = W.Items[111].HomeTownId;
                    af.Add(new($"{_bs.TownName(sev)}公會買漢尼拔戰記 #111", () => OwnsItem(111) || (AfricaFirst && HouseGone(12) && !BookKeep), _ => sev,
                        (here, o) => { if (here == sev) o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy Hannibal #111", targetItemId: 111, maxGold: 15_000, reserveGold: 2_000)); },
                        NeedGold: () => 15_000));
                    af.Add(new("華梅裝上漢尼拔戰記", () => _port.Wears((int)W.ProtagonistId, 111) || (AfricaFirst && HouseGone(12) && !BookKeep), here => here,
                        (here, o) => { Note($"[BOOK] d{_bs.ElapsedDays} hero items {string.Join(",", W.Persons[(int)W.ProtagonistId].EquippedItems)} owner flags {W.Items[111].Flags} wearer {R.Deck.WearerOf(111)} slots {string.Join("|", Enumerable.Range(0, 5).Select(sl => string.Join(",", R.Deck.EquippableItems(sl, (int)W.ProtagonistId))))}"); o.Add(NewOrder(here, OrderKind.EquipItem, "equip Hannibal on Huamei", targetItemId: 111, facilityId: (int)W.ProtagonistId)); }));
                    af.Add(new("旗艦改出參謀室", () => (AfricaFirst && HouseGone(12) && !BookKeep) || ShipIds().FirstOrDefault(-1) is int f0 && f0 >= 0 && W.Ships[f0].RoomTypes.Contains((byte)19),
                        here => HasFacility(here, FYard) ? here : NearestYard(here),
                        (here, o) =>
                        {
                            if (!HasFacility(here, FYard)) return;
                            int fl = ShipIds().First();
                            byte[] want = W.Ships[fl].RoomTypes.ToArray();
                            int e = -1;
                            foreach (byte u in new byte[] { 12, 16, 17, 18, 13, 15, 14 })
                                if ((e = Array.IndexOf(want, u)) >= 0) break;
                            if (e >= 0) { want[e] = 19; o.Add(NewOrder(here, OrderKind.RemodelShip, "staff room 19", targetShipId: fl, desiredCabins: want)); }
                        }, NeedGold: () => 20_000));
                }
                // HM_AF_FIRST: E47 starts the war on the first Africa port, so remove the house right then (no book) instead of
                // letting it run while we sail to Europe; then Sofala E49, and only then Europe for the delivery cargo.
                // HM_AF_FIRST=2: squeeze as far as investment goes right when the war starts, then fetch the book and the cargo in
                // Europe, then bad-mouth what is left.
                if (AfricaSqueezeFirst) af.Insert(0, Squeeze("非洲：先擠光埃斯皮諾沙能擠的股", 12));
                if (EnvInt("HM_AF_GOLD", 0) is int afGold && afGold > 0)
                    af.Insert(0, new($"跑商存錢到 {afGold:N0}（非洲前）", () => _bs.Gold >= afGold || HouseGone(12) || OwnsItem(150), _ => -1, Econ: true));
                else if (AfricaFirst)
                {
                    var room = af.First(x => x.Name == "旗艦改出參謀室");
                    af.Remove(room);
                    af.Insert(0, room with { Done = () => ShipIds().FirstOrDefault(-1) is int f1 && f1 >= 0 && W.Ships[f1].RoomTypes.Contains((byte)19) });
                    af.Insert(1, RemoveHouse("非洲：滅埃斯皮諾沙（擠股＋壞話）", 12));
                    if (AfricaFull) af.Insert(2, new("索法拉 E49 拿石板下半部 #183", () => OwnsItem(183) || OwnsItem(157) || OwnsItem(150), _ => Sofala));
                }
                if (AfricaFull)
                {
                    int sev = W.Items[111].HomeTownId;
                    af.Add(new("買聖喬治交件貨：甲冑 5、洋槍 5（塞維亞）、大砲 2（倫敦）", () => { if (Played(293)) return true; HoldForSaoJorge(); return HoldMissing() == 0; },
                        HoldTown, BrugesGuns, NeedGold: () => 40_000));
                }
                if (!AfricaFirst || AfricaSqueezeFirst) af.Add(AfricaBook ? RemoveHouse("非洲：滅埃斯皮諾沙（擠股＋壞話）", 12) : Squeeze("非洲：擠光埃斯皮諾沙的港", 12));
                if (AfricaFull && (!AfricaFirst || AfricaSqueezeFirst))
                {
                    af.Add(new("索法拉 E49 拿石板下半部 #183", () => OwnsItem(183) || OwnsItem(157) || OwnsItem(150), _ => Sofala));
                }
                if (AfricaFull)
                {
                    af.Add(new("聖喬治公會交件 E290–E293", () => Played(293), _ => SaoJorge, Enter(SaoJorge, FGuild, FGuild, FGuild, FGuild),
                        Ready: () => Influence(2) >= 1000));
                    int mapTown = W.Items[165].HomeTownId;
                    af.Add(new($"{_bs.TownName(mapTown)}公會買撒哈拉地圖 #165", () => OwnsItem(165) || OwnsItem(176) || OwnsItem(157) || OwnsItem(150), _ => mapTown,
                        (here, o) => { _port.HoldCargo.Clear(); if (here == mapTown) o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy Sahara map #165", targetItemId: 165, maxGold: 8_000, reserveGold: 2_000)); },
                        NeedGold: () => 8_000));
                    af.Add(new("聖喬治城門 E288→E99 拿石板上半部 #176", () => OwnsItem(176) || OwnsItem(157) || OwnsItem(150), _ => SaoJorge, Enter(SaoJorge, FGate)));
                    af.Add(new("非洲碼頭 E119 合成 #157", () => OwnsItem(157) || OwnsItem(150), here => TownQueries.RegionOf(W, here) == 2 ? here : SaoJorge,
                        (here, o) => { if (TownQueries.RegionOf(W, here) == 2) o.Add(NewOrder(here, OrderKind.EnterFacility, "E119 dock", facilityId: FDock)); }));
                    if (NorthSea) af.AddRange(NorthSeaSteps());
                    af.Add(new("海上探索非洲霸者之證 #150", () => OwnsItem(150), _ => -1, SeaPoint: () => (W.Items[150].PosX, W.Items[150].PosY), SearchItem: 150));
                }
                r.InsertRange(lotus + 1, af);
                afSteps = af;
            }
        }
        if (EaFirst)
        {
            // East Asia proof first (d452 alone), then the Indian Ocean lotus and Africa on one westbound trip.
            // HM_EA_FIRST=2: keep the Indian Ocean lotus before EA (its #1 race gets harder later); move only Africa on.
            int from = EaFirstMode == 2 ? r.FindIndex(x => x.Name.StartsWith("卡利亥特酒館拿不枯萎的蓮葉")) + 1
                                        : r.FindIndex(x => x.Name.StartsWith("卡利亥特酒館認識委奈治爾"));
            int to = r.FindIndex(x => x.Name.StartsWith("大阪酒館認識櫻子"));
            if (from >= 0 && to > from)
            {
                var west = r.GetRange(from, to - from);
                r.RemoveRange(from, to - from);
                r.AddRange(west);
            }
            // By the time an EA-first route reaches Europe the gun towns are full; meeting Mary (E123 meets Clifford) lets the
            // tavern bad-mouth London's holder so a contract opens there. Do it before the São Jorge cargo.
            MaryBeforeGuns(r);
        }
        if (Med)
        {
            // HM_MED_AT: insert the Mediterranean chain after the step whose name starts with this (default: at the end).
            string? at = Environment.GetEnvironmentVariable("HM_MED_AT");
            int i = string.IsNullOrEmpty(at) ? -1 : r.FindIndex(x => x.Name.StartsWith(at));
            if (i >= 0) r.InsertRange(i + 1, MedSteps()); else r.AddRange(MedSteps());
        }
        // HM_AF_AT: move the first HM_AF_HEAD Africa steps (default all) to after the step whose name starts with HM_AF_AT;
        // HM_AF_REST_AT: the remaining Africa steps go after that step instead (default: stay where they were).
        if (afSteps != null && Environment.GetEnvironmentVariable("HM_AF_AT") is string afAt && afAt.Length > 0)
        {
            int head = Math.Min(afSteps.Count, EnvInt("HM_AF_HEAD", afSteps.Count));
            var first = afSteps.Take(head).ToList();
            var rest = afSteps.Skip(head).ToList();
            foreach (var x in first) r.Remove(x);
            int a = r.FindIndex(x => x.Name.StartsWith(afAt));
            r.InsertRange(a < 0 ? r.Count : a + 1, first);
            if (Environment.GetEnvironmentVariable("HM_AF_REST_AT") is string restAt && restAt.Length > 0 && rest.Count > 0)
            {
                foreach (var x in rest) r.Remove(x);
                int b = r.FindIndex(x => x.Name.StartsWith(restAt));
                r.InsertRange(b < 0 ? r.Count : b + 1, rest);
            }
        }
        if (SiegeCannon > 0 && SqzSiege)
        {
            // Refit for sieges just before the Africa removal (where Africa runs late, its ports are all held outright by then).
            int rm = r.FindIndex(x => x.Name.StartsWith("非洲：滅埃斯皮諾沙"));
            if (rm >= 0) r.Insert(rm, SiegeRefit(12));
        }
        if (!EaFirst && EnvInt("HM_MARY", 0) == 1) MaryBeforeGuns(r);
        // HM_MOVE="A>B;C>D": move the first step whose name starts with A to just after the first step starting with B, in order.
        if (Environment.GetEnvironmentVariable("HM_MOVE") is string mv && mv.Length > 0)
            foreach (var pair in mv.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                var ab = pair.Split('>');
                if (ab.Length != 2) continue;
                int i = r.FindIndex(x => x.Name.StartsWith(ab[0]));
                if (i < 0) continue;
                var st = r[i]; r.RemoveAt(i);
                int j = r.FindIndex(x => x.Name.StartsWith(ab[1]));
                r.Insert(j < 0 ? r.Count : j + 1, st);
            }
        if (Late)
        {
            // The late chain starts once the rest is done (a not-ready step would otherwise hand the turn to a late one).
            // Base goal: NS, Med, Africa, EA proofs and the IO lotus (step Done() checks can turn false again later).
            bool baseDone() => _lateOn || (_lateOn = new[] { 148, 149, 150, 153, 177 }.All(OwnsItem));
            r.AddRange(LateSteps().Select(l => l with { Ready = () => baseDone() && (l.Ready == null || l.Ready()) }));
        }
        // HM_HUNT="12,19": replace the squeeze-and-bad-mouth removal of these houses with wiping their fleets at sea.
        if (Environment.GetEnvironmentVariable("HM_HUNT") is string hunt && hunt.Length > 0)
            foreach (int hf in hunt.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse))
            {
                string tag = hf switch { 12 => "埃斯皮諾沙", 16 => "庫恩", 19 => "埃斯康特", 4 => "克利福德", _ => $"#{hf}" };
                int i = r.FindIndex(x => x.Name.Contains("滅" + tag));
                var st = HuntStep($"海戰滅{tag}", hf);
                // HM_HUNT_AT=<step name part>: hunt right before that step (default: where the house's removal step was).
                string ha = Environment.GetEnvironmentVariable("HM_HUNT_AT") ?? "";
                int at = ha.Length > 0 ? r.FindIndex(x => x.Name.Contains(ha)) : -1;
                if (at >= 0) { if (i >= 0) r.RemoveAt(i); at = r.FindIndex(x => x.Name.Contains(ha)); r.Insert(at, st); }
                else if (i >= 0) r[i] = st; else r.Add(st);
                if (EnvInt("HM_WARFLEET", 0) == 1 && !r.Any(x => x.Name.StartsWith("備戰")))
                {
                    r.Insert(r.IndexOf(st), WarFleetStep("備戰：巴斯拉槳帆船艦隊"));
                    if (EnvInt("HM_DEMOB", 1) == 1) r.Insert(r.IndexOf(st) + 1, DemobStep("解編：巴斯拉換回商船"));
                    // HM_HUNT_SAVE=<gold>: trade back up after the hunt (the war fleet costs ~300k; Med squeezes need the cash).
                    if (EnvInt("HM_HUNT_SAVE", 0) is int hs && hs > 0)
                        r.Insert(r.IndexOf(st) + (EnvInt("HM_DEMOB", 1) == 1 ? 2 : 1), new($"跑商存錢到 {hs:N0}（滅家後）", () => _bs.Gold >= hs, _ => -1, Econ: true));
                }
            }
        // duet HM_SIEGE_WAR="12": take the Basra galley fleet into this house's removal (the trade fleet's sieges, power ~390
        // with 58 sailors a ship, cut a 3,000 port defence by 100 in 2,000 steps: Sofala held at 100% for 1,100 days).
        if (Environment.GetEnvironmentVariable("HM_SIEGE_WAR") is string sw && sw.Length > 0 && !r.Any(x => x.Name.StartsWith("備戰")))
            foreach (int hf in sw.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse))
            {
                string tag = hf switch { 12 => "埃斯皮諾沙", 16 => "庫恩", 19 => "埃斯康特", 4 => "克利福德", _ => $"#{hf}" };
                int i = r.FindIndex(x => x.Name.Contains("滅" + tag));
                if (i < 0) continue;
                r.Insert(i, WarFleetStep("備戰：巴斯拉槳帆船艦隊"));
                int k = i + 1;
                // HM_SIEGE_SWEEP=1: the galleys only siege every port the house owns outright, then go home before the squeeze
                // (galleys carry no cargo, so a squeeze waiting on gold would trade forever).
                if (EnvInt("HM_SIEGE_SWEEP", 0) == 1)
                {
                    r.Insert(k, SiegeSweep(hf, tag)); k++;
                    if (EnvInt("HM_DEMOB", 1) == 1) { r.Insert(k, DemobStep("解編：巴斯拉換回商船")); k++; }
                }
                else if (EnvInt("HM_DEMOB", 1) == 1) r.Insert(k + 1, DemobStep("解編：巴斯拉換回商船"));
                break;
            }
        if (Environment.GetEnvironmentVariable("HM_SIEGE_GUNS") is string sg && sg.Length > 0)
            foreach (int hf in sg.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse))
            {
                string tag = hf switch { 12 => "埃斯皮諾沙", 16 => "庫恩", 19 => "埃斯康特", 4 => "克利福德", _ => $"#{hf}" };
                int i = r.FindIndex(x => x.Name.Contains("滅" + tag));
                if (i < 0) continue;
                r.Insert(i, SiegeGunRefit(hf, tag));
                r.Insert(i + 2, SiegeGunsOff(hf));
            }
        if (InvestLast)
        {
            // Story chain first (trading on every hop), then invest, truce and E108 just before E109.
            var mid = r.Skip(1).Take(3).ToList();
            r.RemoveRange(1, 3);
            int e109 = r.FindIndex(x => x.Name.StartsWith("E109"));
            r.InsertRange(e109, mid);
        }
        return r;
    }

    private bool _lateOn;
    private static readonly bool Lotus = EnvInt("HM_LOTUS", 0) == 1;
    /// <summary>Gun towns in Europe fill up after ~d600: meeting Mary (E123 meets Clifford) lets the tavern bad-mouth London's holder.</summary>
    private void MaryBeforeGuns(List<RouteStep> r)
    {
        int cargo = r.FindIndex(x => x.Name.StartsWith("買聖喬治交件貨"));
        if (cargo < 0 || !NorthSea) return;
        var mary = r.Where(x => x.Name.StartsWith("阿姆斯特丹公會買 #128") || x.Name.StartsWith("倫敦酒館認識瑪麗") || x.Name.StartsWith("倫敦酒館送瑪麗")).ToList();
        foreach (var m in mary) r.Remove(m);
        r.InsertRange(r.FindIndex(x => x.Name.StartsWith("買聖喬治交件貨")),
            mary.Select(m => m with { Ready = () => (m.Ready == null || m.Ready()) && (Played(293) || Held(93) >= 5 && Held(91) >= 2) }));
    }

    /// <summary>HM_BOOK_KEEP=1: still buy and wear Hannibal (+24 scheming) after Africa, for the North Sea bribes (plan 9 needs 200).</summary>
    private static readonly bool BookKeep = EnvInt("HM_BOOK_KEEP", 0) == 1;
    private static readonly bool Africa = EnvInt("HM_AFRICA", 0) >= 1;
    private static readonly bool AfricaBook = EnvInt("HM_AFRICA", 0) >= 2;
    private static readonly bool AfricaFull = EnvInt("HM_AFRICA", 0) >= 3;
    private static readonly bool AfricaFirst = EnvInt("HM_AF_FIRST", 0) >= 1;
    private static readonly bool NorthSea = EnvInt("HM_NS", 0) == 1;
    private static readonly int EaFirstMode = EnvInt("HM_EA_FIRST", 0);
    private static readonly bool EaFirst = EaFirstMode >= 1;
    private static readonly bool AfricaSqueezeFirst = EnvInt("HM_AF_FIRST", 0) == 2;
    private const int London = 0, SaoJorge = 29, Sofala = 34;
    private int Held(int cid) => _planner.HeldCargo().Count(c => c.Cid == cid);
    private void HoldForSaoJorge() { if (_port.HoldCargo.Count == 0 && !Played(293)) { _port.HoldCargo[93] = 5; _port.HoldCargo[90] = 5; _port.HoldCargo[91] = 2; } }
    private int HoldMissing(params int[] only) => _port.HoldCargo.Where(kv => only.Length == 0 || only.Contains(kv.Key)).Sum(kv => Math.Max(0, kv.Value - Held(kv.Key)));

    private bool SellsMissing(int town) => _port.HoldCargo.Any(kv => Held(kv.Key) < kv.Value && Enumerable.Range(0, 5).Any(sl =>
        R.Specialty.GetSpecialtyGrade(town, sl) < Uw4Constants.NO_SLOT && R.Specialty.GetSpecialtyCommodity(town, sl, true) == kv.Key));

    /// <summary>Nearest town that sells a held commodity still missing and where we can trade (share, or a contract to sign).</summary>
    private int HoldTown(int here)
    {
        HoldForSaoJorge();
        var c = Enumerable.Range(0, W.Towns.Length).Where(t => TownQueries.IsActive(W, t) && SellsMissing(t) && (_planner.Share(t) > 0 || _planner.Contractable(t))
            && !(t == here && _holdTradeSerial == _bs.ArrivalSerial)).OrderBy(t => t == here ? 0 : _planner.Days(here, t)).ToList();
        if (c.Count > 0) return c[0];
        if (GunBribeTown(here) is int bt && bt >= 0) return bt;
        // Guns (c90) only at London/Lisbon/Sevilla, which fill to 100% by mid-game: open Bruges' gun slot (eco dev 4000) instead.
        if (Held(90) < 5 && !BrugesGunsOpen && BrugesGunGold() > 0) return Bruges;
        return here == Bruges ? London : Bruges; // wait for the month start that turns the pool into dev
    }
    private const int Bruges = 3;
    private long _brugesInvestDay = -1;
    private bool BrugesGunsOpen => R.Specialty.FindSpecialtySlot(Bruges, 90) != Uw4Constants.NO_SLOT;

    /// <summary>At Bruges with its gun slot shut: contract, then invest the gold the pool needs to lift eco dev to 4,000.</summary>
    private void BrugesGuns(int here, List<PortOrder> o)
    {
        if (GunBribeTown(here) is int bt && bt >= 0) { GunBribe(here, bt, o); return; }
        if (here != Bruges || BrugesGunsOpen || Held(90) >= 5 || BrugesGunGold() <= 0) return;
        if (_planner.Share(here) <= 0)
        {
            int n = o.Count;
            ContractIfNeeded(here, o);
            if (o.Count == n) Note($"[HOLD] d{_bs.ElapsedDays} Bruges no contract: contractable {_planner.Contractable(here)} fee {_planner.ContractFee(here)} shares {string.Join(",", W.Towns[here].ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE).Select(x => $"#{x.ForceId}:{x.SharePercent}"))}");
            return;
        }
        int eco = W.Towns[Bruges].EconomyDev;
        long gold = BrugesGunGold() + 3_000;
        int step = _planner.InvestStep(Bruges);
        int bags = (int)Math.Max(1, (gold + step - 1) / step); // money past the share room still feeds the pool
        Note($"[HOLD] d{_bs.ElapsedDays} Bruges eco {eco} invest {bags} bags x {step} for {gold:N0} (room {AvailableShareRoomOf(Bruges)})");
        _brugesInvestDay = _bs.ElapsedDays;
        if (bags > 0) o.Add(NewOrder(here, OrderKind.InvestEco, "布魯日投資開特產（洋槍）", maxBags: bags, reserveGold: 20_000));
    }
    /// <summary>Gold the Bruges pool still needs before the next month start lifts eco dev to 4,000 (20 per point per band).</summary>
    private long BrugesGunGold()
    {
        int eco = W.Towns[Bruges].EconomyDev;
        if (eco >= 4000) return 0;
        return (long)(4000 - eco) * (eco / 1000 + 1) * 20 - W.Towns[Bruges].EconomyInvestAccum;
    }
    /// <summary>
    /// Guns (c90) sell only at London, Lisbon and Sevilla; by the time an East-Asia-first route reaches Europe all three (and
    /// Bruges) are full. A tavern bribe (plan 9) moves 1..5 of the holder's points to us at peace, which opens the market.
    /// </summary>
    private int GunBribeTown(int here)
    {
        if (!GunBribeOn || Held(90) >= 5) return -1;
        if (Enumerable.Range(0, W.Towns.Length).Any(t => TownQueries.IsActive(W, t) && _planner.Share(t) > 0 && R.Specialty.FindSpecialtySlot(t, 90) != Uw4Constants.NO_SLOT)) return -1;
        if (_planner.Share(Bruges) > 0 || _planner.Contractable(Bruges)) return -1;
        if (new[] { London, 11, 13 }.Any(t => _planner.Contractable(t))) return -1;
        return new[] { London, 11, 13 }.Where(t => HasFacility(t, FTavern) && !Hostile(t)).OrderBy(t => t == here ? 0 : _planner.Days(here, t)).FirstOrDefault(-1);
    }
    private static readonly bool GunBribeOn = EnvInt("HM_GUN_BRIBE", 1) == 1;
    private int _bribeSerial = -1;
    private void GunBribe(int here, int target, List<PortOrder> o)
    {
        if (here != target) return;
        int force = W.Towns[target].ForceShares.Where(x => x.ForceId != Uw4Constants.NO_FORCE && x.ForceId != PF).OrderByDescending(x => x.SharePercent).Select(x => (int)x.ForceId).FirstOrDefault(-1);
        if (force < 0) return;
        int pend = PendingPlans(8, force); // bribe (9) needs scheming 200; bad mouth (8) frees room so a contract opens
        int open = PlanOpenDays(here, 0);
        if (pend < GunBribes && open > 0 && _bribeSerial != _bs.ArrivalSerial && _bs.Gold >= 20_000)
        {
            _bribeSerial = _bs.ArrivalSerial;
            if (R.Crew.FindFlagshipRolePerson(2) != (int)W.ProtagonistId) { _port.HeroRoomType = 19; o.Add(NewOrder(here, OrderKind.ApplyDeck, "Huamei to the staff cabin (plans)")); }
            int n = Math.Min(GunBribes - pend, open);
            for (int k = 0; k < n; k++)
                o.Add(NewOrder(here, OrderKind.TavernPlan, $"bad mouth #{force} at {_bs.TownName(target)} for guns", targetItemId: force, destinationTownId: target, facilityId: 8));
            Note($"[BRIBE] d{_bs.ElapsedDays} queue {n} bribes of #{force} at {_bs.TownName(target)} (pending {pend}, open {open}, gold {_bs.Gold:N0})");
            return;
        }
        if (HasFacility(here, FInn) && _bs.Gold >= 3_000 && (pend > 0 || PlanOpenWait(here, 0) <= 14))
        {
            _waitHere = true;
            Note($"[BRIBE] d{_bs.ElapsedDays} wait at {_bs.TownName(here)} (pending {pend}, plans open in {PlanOpenWait(here, 0)}d)");
            o.Add(NewOrder(here, OrderKind.RestAtInn, "wait for bribe plans"));
        }
    }
    private static int GunBribes => EnvInt("HM_GUN_BRIBES", 4);
    private int AvailableShareRoomOf(int t) => _planner.FreeSharePoints(t);
    private int _holdTradeSerial = -1;

    /// <summary>First plan of a visit: a town that sells a held commodity still missing gets a contract so the trade window opens.</summary>
    private void HoldHousekeeping(int town, List<PortOrder> o)
    {
        if (AfricaFull && OwnsItem(111) && !Played(293)) HoldForSaoJorge();
        if (_port.HoldCargo.Count > 0 && HoldMissing() > 0)
            Note($"[HOLD] d{_bs.ElapsedDays} {_bs.TownName(town)} eco {W.Towns[town].EconomyDev} pool {W.Towns[town].EconomyInvestAccum} share {_planner.Share(town)} missing {string.Join(",", _port.HoldCargo.Select(kv => $"c{kv.Key}:{Held(kv.Key)}/{kv.Value}"))} offers {string.Join(",", _planner.OffersAt(town).Select(of => $"c{of.CommodityId}x{of.Quota}@{of.Price}"))}");
        if (_port.HoldCargo.Count == 0 || HoldMissing() == 0 || !SellsMissing(town)) return;
        _holdTradeSerial = _bs.ArrivalSerial;
        if (_planner.Share(town) > 0) return; // the leg's own trade order buys it
        int n = o.Count;
        ContractIfNeeded(town, o);
        Note($"[HOLD] d{_bs.ElapsedDays} contract {_bs.TownName(town)} added {o.Count - n} contractable {_planner.Contractable(town)} fee {_planner.ContractFee(town)}");
        if (o.Count > n) o.Add(NewOrder(town, OrderKind.TradeSingleVisit, "buy held cargo", destinationTownId: town == London ? 13 : London, reserveGold: 10_000));
    }
    private void ContractIfNeeded(int here, List<PortOrder> o)
    {
        if (_planner.Share(here) > 0 || !_planner.Contractable(here) || _bs.Gold < _planner.ContractFee(here) + 10_000) return;
        o.Add(NewOrder(here, OrderKind.ContractTown, $"contract {_bs.TownName(here)} to trade", maxBags: ContractBags, reserveGold: 10_000));
    }
    private static readonly int LotusFloor = EnvInt("HM_LOTUS_FLOOR", 0);
    // HM_IO_GOLD: save up before the Indian Ocean #1 campaign; HM_IO_WAR=1: once the free room is gone, war on the top house
    // whose capital is far from Calicut, Goa and Ceylon, so investing squeezes it.
    private static readonly int IoGold = EnvInt("HM_IO_GOLD", 0);
    private static readonly bool IoWar = EnvInt("HM_IO_WAR", 0) == 1;
    private static readonly int AbacusGold = EnvInt("HM_ABACUS_GOLD", 60_000);
    private static readonly bool SmartInvest = EnvInt("HM_SMART_INVEST", 1) == 1;
    private static readonly bool InvestLast = EnvInt("HM_INVEST_LAST", 0) == 1;
}
