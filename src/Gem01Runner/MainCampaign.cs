using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// gem01 自家標題全程 A 版快線（從標題 seed 503003 連續操作，絕不拼接外部世界）。
/// </summary>
public static class MainCampaign
{
    public static int RunSeg1A(BotSession.GameData data, string commit, string outDir, SailMode mode = SailMode.LookaheadDeadzoneFullCrew, bool signEveryStep = true)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine($"=== gem01 分段 1A：D0 標題 → 麻六甲換 7 型 → 卡利亥特／巴斯拉 → 大鷲像 #114 (mode={mode}) ===");

        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 分段1A ({mode})", commit, signEveryStep: signEveryStep);
        var sail = new SailingEngine(ts);
        ExecuteSeg1A(ts, sail, mode, R2Options.Baseline);
        var (rs, fs) = ts.Finish($"gem01 分段1A完成 D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 1A 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
    }

    public static void ExecuteSeg1A(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        void LogM(string tag)
        {
            Console.WriteLine($"[1A] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} 關係17={SchemeRules.State(ts.World, 3, 17)} 續航={ts.Rules.Pier.SailableDays()}日");
        }

        // 1. 標題開局 → 杭州發 4 封停戰信給來島(F17) → (R2 V4: 賣2船+旗艦28型改帆[13,13,0]+D0排艙!) → 京城買 #142 (+0天收乙鳳)
        ts.StartHuameiFromTitle();
        ts.Phase = "東亞開局";
        ts.Goal = "目標：杭州發來島停戰信，赴京城買 #142 並南下麻六甲換裝 7 型旗艦";
        ts.SwapCabinSlots(14, 15, "發信前換副官");
        ts.SendDiplomacyLetter(3, 17, 4, "對來島停戰");
        ts.SwapCabinSlots(15, 14, "發信後還原副官");

        if (opt.Round2 && opt.UseV4Opening)
        {
            // ★V4 開局大突破（實測省 15.23 天、現金反多 +1,950 金！）：
            // D0 賣第 2 艘 28 型 (+7,500g, 0天) + 旗艦 28 型改兩桅三角帆 [13,13,0] (2天, ~5,500g, 三角帆 0→68!) + D0 排艙(P15舵手/P13瞭望/P24副官/P14木工，主帆留空！)
            ts.Submit(new EnterFacility(3), "D0賣2船前調水手：進碼頭");
            ts.ClearDialogs();
            while (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "補"); ts.ClearDialogs(); }
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "船隻交換／水手分配");
            ts.ClearDialogs();
            ts.Submit(new OpenDockCrewAlloc(), "開調員");
            ts.ClearDialogs();
            ts.Submit(new AdjustCrewAlloc(1, 0), "2號28型水手歸0");
            ts.Submit(new AdjustCrewAlloc(0, 50), "旗艦28型設50人(麻六甲免募水手即40+10)");
            ts.Submit(new ConfirmCrewAlloc(), "確認配員");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "解僱餘員"); ts.ClearDialogs(); }
            ts.Submit(new ConfirmDockShipSwap(), "確認");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離碼頭");
            ts.ClearDialogs();

            ts.Submit(new EnterFacility(2), "D0賣2船兼旗艦改帆[13,13,0]：進造船廠");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(false, "不修2號船"); ts.ClearDialogs(); }
            ts.Submit(new SelectShipyardMenu(1), "選賣船");
            ts.ClearDialogs();
            ts.Submit(new SelectShipSlot(0), "賣第2艘28型(+7,500金)");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認賣出"); ts.ClearDialogs(); }
            if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退賣船"); ts.ClearDialogs(); }

            ts.Submit(new SelectShipyardMenu(3), "選改造");
            ts.ClearDialogs();
            ts.Submit(new SelectShipSlot(0), "選旗艦28型");
            ts.ClearDialogs();
            for (int mast = 0; mast < 2; mast++)
            {
                var rv = ts.Session.Screen.Remodel!;
                int cur = rv.Sail[mast];
                if ((cur & 2) != 0) ts.Submit(new RemodelAction(60 + mast), $"桅{mast}改三角帆");
                if ((cur & 4) == 0) ts.Submit(new RemodelAction(63 + mast), $"桅{mast}裝頂帆");
                if ((cur & 8) == 0) ts.Submit(new RemodelAction(66 + mast), $"桅{mast}裝大三角帆");
            }
            ts.Submit(new ConfirmRemodel(), "確認旗艦改帆[13,13,0]");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "付款改帆(2天)"); ts.ClearDialogs(); }
            ts.Submit(new SelectShipSlot(-1), "退改造");
            ts.ClearDialogs();
            ts.Submit(new SelectShipyardMenu(5), "離造船廠");
            ts.ClearDialogs();

            // D0 排艙（0 天！保留主帆槽 0,1 空置保死區）
            SeatOfficer(ts, 15, 8, "D0派行久任舵手");
            SeatOfficer(ts, 13, 3, "D0派希恩任瞭望");
            SeatOfficer(ts, 24, 15, "D0派易安任副官");
            if (ts.Rules.Deck.RoomTypeOf(13) < 21 && ts.Rules.Deck.CheckPlace(14, ts.Rules.Deck.RoomTypeOf(13)).Ok)
                SeatOfficer(ts, 14, 13, "D0派詹姆任測量/木工");
            LogM("★V4開局整備完（賣2船+改[13,13,0]+D0排艙）");
        }

        ts.DepartManual(true, "離杭州→京城");
        var legSeoul = sail.SailToPort(57, mode, 30, "杭州→京城");
        ts.BuyGuildItem(142, "青瓷碗");
        if (opt.Round2 && opt.UseV4Opening)
            ts.VisitFacilityForEvent(0, "京城廣場 0 天收 #28 乙鳳 (E142)");
        LogM($"京城買 #142 完成(耗{legSeoul.Ticks}刻，乙鳳={ts.Rules.Deck.CompanionPool().Contains(28)})");

        // 2. 京城 → (V4 跳泉州直下吉阿丁!) → 麻六甲
        if (!(opt.Round2 && opt.UseV4Opening))
        {
            ts.DepartManual(true, "離京城→泉州");
            var legQz = sail.SailToPort(55, mode, 30, "京城→泉州");
            LogM($"抵泉州補給(耗{legQz.Ticks}刻)");
        }

        ts.DepartManual(true, "離東亞→吉阿丁");
        var legGd = sail.SailToPort(81, mode, 45, "→吉阿丁");
        LogM($"抵吉阿丁補給(耗{legGd.Ticks}刻)");

        ts.DepartManual(true, "離吉阿丁→麻六甲");
        var legMal = sail.SailToPort(47, mode, 45, "吉阿丁→麻六甲");
        LogM($"抵麻六甲(耗{legMal.Ticks}刻)");

        // 3. 麻六甲：進交易所觸發 E132 得 #105（並收科魯羅 P22）→ 公會賣 #105 → 換裝 7 型＋27 型並配置艙室（保留空主帆艙維持死區！）
        ts.Phase = "麻六甲換船";
        ts.Goal = "目標：麻六甲觸發 E132 變現 #105，買 7 型改裝 [13,13,13]+首帆+4物資艙並配 27 型僚艦";
        ts.VisitFacilityForEvent(1, "麻六甲交易所 E132");
        ts.SellGuildItem(105, "#105");
        LogM($"麻六甲 E132 變現完成（同伴={string.Join(',', ts.Rules.Deck.CompanionPool())}）");

        RefitMalaccaFleet(ts, crewFlag: 36, crewEscort: 10);
        // 配置 7 型旗艦關鍵職位：槽 8 舵手=P15(行久), 槽 19 主計=P22(科魯羅), 槽 15 副官=P24(易安), 槽 3 瞭望=P13(希恩)，刻意保持主帆槽 0,1,2 留空不彈出死區！
        SeatOfficer(ts, 15, 8, "派行久任舵手");
        SeatOfficer(ts, 22, 19, "派科魯羅任主計");
        SeatOfficer(ts, 24, 15, "派易安任副官");
        SeatOfficer(ts, 13, 3, "派希恩任瞭望");
        LogM("麻六甲 7型+27型 改裝與編組完成");

        // 檢視旗艦艙位（確認是否有空主帆艙）
        var flagShip = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
        Console.WriteLine($"  [7型旗艦] type={flagShip.ShipTypeId} req={ts.Rules.Ships.RequiredCrew(flagShip)} rooms={string.Join(',', flagShip.RoomTypes)} cabins={string.Join(',', ts.World.FlagshipCabinPersonIds.Take(16))}");

        // 4. 麻六甲(T47) → 卡利亥特(T42)：送碗 E100、買 #171、廣場收塞維 P25 (E134)
        ts.Phase = "印度與大鷲像";
        ts.Goal = "目標：卡利亥特交碗收塞維、巴斯拉收阿爾買 #167、返卡利亥特取大鷲像 #114 裝僚艦";
        ts.DepartManual(true, "離麻六甲→卡利亥特");
        var legCal1 = sail.SailToPort(42, mode, 45, "麻六甲→卡利亥特");
        LogM($"首抵卡利亥特(耗{legCal1.Ticks}刻)");

        // 卡利亥特酒館：首次進酒館 E115 → 喝一杯認識委奈治爾（部分種子須喝 2 次才自我介紹！）→ 送 #142 青瓷碗觸發 E100
        ts.VisitFacilityForEvent(4, "卡利亥特酒館 E115");
        for (int tr = 0; tr < 4 && !ts.Session.EventRecordState(100).Completed; tr++)
        {
            ts.DrinkInTavern($"卡利亥特酒館認識委奈治爾(第{tr + 1}次)");
            GiftItemInTavern(ts, 142, "青瓷碗#142");
        }
        ts.BuyGuildItem(171, "印度地圖#171");
        ts.VisitFacilityForEvent(0, "卡利亥特廣場 E134 收塞維(P25)");
        LogM($"卡利亥特完成 E100={ts.Session.EventRecordState(100).Completed} E134={ts.Session.EventRecordState(134).Completed} #171={Held(ts, 171)} 同伴={string.Join(',', ts.Rules.Deck.CompanionPool())}");

        // 5. 卡利亥特(T42) → 巴斯拉(T38)：直航不繞馬斯喀特／荷姆玆！酒館 E129 收阿爾 P20、公會買 #167
        ts.DepartManual(true, "離卡利亥特→巴斯拉");
        var legBasra = sail.SailToPort(38, mode, 45, "卡利亥特→巴斯拉");
        LogM($"抵巴斯拉(耗{legBasra.Ticks}刻)");
        ts.VisitFacilityForEvent(4, "巴斯拉酒館 E129 收阿爾(P20)");
        ts.BuyGuildItem(167, "不滅的燈#167");
        LogM($"巴斯拉完成 E129={ts.Session.EventRecordState(129).Completed} #167={Held(ts, 167)} 同伴={string.Join(',', ts.Rules.Deck.CompanionPool())}");

        // 6. 巴斯拉(T38) → 返卡利亥特(T42)：城門(11) E295 選點火 → 街上 E101 得 #114 大鷲像 → 造船廠裝在 27 型僚艦！
        ts.DepartManual(true, "離巴斯拉→卡利亥特");
        var legCal2 = sail.SailToPort(42, mode, 45, "巴斯拉→卡利亥特");
        LogM($"返抵卡利亥特(耗{legCal2.Ticks}刻)");
        ts.VisitFacilityForEvent(11, "卡利亥特城門 E295 點火", opts =>
        {
            Console.WriteLine("  [E295選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
            var fire = opts.FirstOrDefault(o => o.Text.Contains("火") || o.Text.Contains("點"));
            return fire?.Index ?? opts[0].Index;
        });
        ts.ClearDialogs();
        // 進遺跡(9)一次再回街觸發 E101（若尚未觸發）
        if (!Held(ts, 114) && ts.Rules.Town.IsFacilityOpen(42, 9))
        {
            ts.VisitFacilityForEvent(9, "卡利亥特遺跡 13");
            ts.ClearDialogs();
        }
        LogM($"E295={ts.Session.EventRecordState(295).Completed} E101={ts.Session.EventRecordState(101).Completed} #114={Held(ts, 114)}");

        if (Held(ts, 114))
        {
            // 若 27 型僚艦在往返巴斯拉途中遇海盜沉沒（艦數=1），在卡利亥特補買 1 艘最便宜可掛船首像的標準船當僚艦再裝 #114（確保 Seg2B2 船塢寄放與 40/10 編組不破！）
            if (ts.Bot.PlayerShips.Count() < 2 && ts.Gold >= 12000)
            {
                var std = ts.Rules.Shipyard.StandardShipChoices(ts.CurrentTown)
                    .Where(c => c.ShipTypeId != 28 && c.Price <= ts.Gold - 5000)
                    .OrderBy(c => c.ShipTypeId == 27 ? 0 : 1)
                    .ThenBy(c => c.Price)
                    .FirstOrDefault();
                if (std != null)
                {
                    CampaignCaribbeanPart2.BuyShipsAtCurrentPort(ts, std.ShipTypeId, 1, $"卡利亥特補購僚艦(type={std.ShipTypeId})掛大鷲像#114");
                    var capCand = ts.Rules.Deck.CompanionPool()
                        .FirstOrDefault(p => p != 3 && p != 15 && p != 13 && p != 24 && ts.Rules.Shipyard.CaptainRefusalLine(p) == null, -1);
                    if (capCand >= 0)
                    {
                        CampaignSeaEastEnd.EnsureOfficerOnFlagship(ts, capCand, $"補派P{capCand}上甲板任僚艦艦長");
                        CampaignCaribbeanPart2.AppointEscortCaptains(ts, new[] { capCand }, $"任命P{capCand}為補購僚艦艦長");
                    }
                    ts.SupplyAtPier("補購僚艦後補給");
                }
            }
            int targetSlot = ts.Bot.PlayerShips.Count() >= 2 ? 1 : 0;
            EquipFigurehead(ts, shipSlot: targetSlot, itemId: 114, targetSlot == 1 ? "27型僚艦裝大鷲像#114" : "旗艦裝大鷲像#114");
            var escort = ts.Bot.PlayerShips.ElementAt(targetSlot);
            Console.WriteLine($"  [大鷲像確認] slot={targetSlot} ShipType={escort.ShipTypeId} Figurehead={ShipyardRules.FigureheadOf(escort)} SpecialFlags={escort.SpecialFlags}");
        }

        LogM($"★分段 1A 完成！(舊線 D98+17 金 92,873)");
    }

    public static void SellAllCargo(TapeSession ts, string doing)
    {
        ts.Submit(new EnterFacility(1), $"{doing}：進交易所");
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen != ScreenId.TradeMenu) return;
        ts.Submit(new SelectTradeMenu(0), $"{doing}：選交易");
        ts.ClearDialogs();
        int shipCount = ts.Bot.PlayerShips.Count();
        for (int s = 0; s < shipCount; s++)
        {
            if (ts.Session.Screen.Trading!.SelectedShipSlot != s)
                ts.Submit(new SelectShip(s), $"{doing}：選船 {s}");
            for (int k = 0; k < 8; k++)
            {
                var slot = ts.Session.Screen.Trading!.CargoSlots.FirstOrDefault(z => z.IsRoom && z.CommodityId != null);
                if (slot == null) break;
                ts.Submit(new MoveCargoToSell(s, slot.CargoSlot), $"{doing}：賣出槽 {slot.CargoSlot}");
            }
        }
        if (ts.Session.Screen.Trading!.TotalIncome > 0)
        {
            ts.Submit(new ConfirmTrade(), $"{doing}：確認成交（+{ts.Session.Screen.Trading.TotalIncome}）");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, $"{doing}：確認"); ts.ClearDialogs(); }
        }
        else
        {
            ts.Submit(new CancelTrade(), $"{doing}：無貨取消");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.TradeMenu)
        {
            ts.Submit(new SelectTradeMenu(3), $"{doing}：離開交易所");
            ts.ClearDialogs();
        }
    }

    public static void RefitMalaccaFleet(TapeSession ts, int crewFlag, int crewEscort)
    {
        ts.Submit(new EnterFacility(2), "麻六甲造船廠：進場");
        ts.ClearDialogs();
        // 若舊船受風暴損壞會問是否修理（q947），即將賣掉不修！
        if (ts.Session.Pending.Kind == PendingKind.YesNo)
        {
            ts.Answer(false, "不修即將賣出的舊船");
            ts.ClearDialogs();
        }
        // 1. 買 7 型標準船（Malacca 船廠清單 Index 1）
        ts.Submit(new SelectShipyardMenu(0), "買船");
        ts.Submit(new SelectShipyardBuyMenu(0), "標準船體");
        ts.Submit(new SelectShipSlot(1), "選購 7 型三桅帆船");
        ts.Answer(true, "確認付款 24,000 買 7 型");
        ts.Submit(new CancelTextPad(), "用預設船名");
        ts.Answer(true, "確認預設船名");
        ts.Submit(new SelectShipyardBuyMenu(2), "退出買船選單");

        // 2. 改造新買的 7 型（槽位為目前最後一艘，V4 單船開局為槽 1、原雙船為槽 2！）：[13,13,13] + 船首帆 + 4 物資艙
        int new7Slot = ts.Bot.PlayerShips.Count() - 1;
        ts.Submit(new SelectShipyardMenu(3), "改造");
        ts.ClearDialogs();
        ts.Submit(new SelectShipSlot(new7Slot), $"選擇新 7 型改造(槽{new7Slot})");
        foreach (int cid in new[] { 60, 61, 66, 67, 68, 9, 9, 9, 98 })
            ts.Submit(new RemodelAction(cid), $"7型改造 ctrl={cid}");
        ts.Submit(new ConfirmRemodel(), "確認 7 型改造");
        ts.Answer(true, "付款改造開始");
        ts.ClearDialogs();
        ts.Submit(new SelectShipSlot(-1), "退出改造選單");

        // 3. 船塢調整編組：把新 7 型設為旗艦（槽 0），其餘舊 28 型退後待售
        ts.Submit(new SelectShipyardMenu(4), "船塢");
        ts.Submit(new SelectDockMenu(2), "調整編組順序");
        ts.Submit(new DockReorderOp("fleet_to_reserve", 0), "舊旗艦移預備");
        ts.Submit(new DockReorderOp("reserve_to_fleet", new7Slot), "新 7 型設為旗艦");
        ts.Submit(new DockReorderOp("reserve_to_fleet", 0), "移回舊船待售");
        if (new7Slot == 2)
            ts.Submit(new DockReorderOp("reserve_to_fleet", 1), "移回舊船待售");
        ts.Submit(new ConfirmDockReorder(), "確認編組");
        ts.ClearDialogs();
        ts.Answer(true, "確認新旗艦");
        ts.Submit(new SelectDockMenu(6), "退出船塢");

        // 4. 賣掉所有舊 28 型船（V4 僅剩 1 艘、原線 2 艘）
        ts.Submit(new SelectShipyardMenu(1), "賣船");
        ts.ClearDialogs();
        while (ts.Bot.PlayerShips.Count() > 1)
        {
            ts.Submit(new SelectShipSlot(0), "賣舊 28 型船");
            ts.Answer(true, "確認賣出舊船");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退賣船"); ts.ClearDialogs(); }

        // 5. 買 1 艘 27 型小中國帆船當僚艦（掛大鷲像用，Index 3，1,700 金）
        ts.Submit(new SelectShipyardMenu(0), "買船");
        ts.Submit(new SelectShipyardBuyMenu(0), "標準船體");
        ts.Submit(new SelectShipSlot(3), "選購 27 型僚艦");
        ts.Answer(true, "確認付款 1,700 買 27 型");
        ts.Submit(new CancelTextPad(), "用預設船名");
        ts.Answer(true, "確認預設船名");
        ts.Submit(new SelectShipyardBuyMenu(2), "退出買船選單");

        // 6. 分配水手（旗艦 crewFlag / 僚艦 crewEscort）
        ts.Submit(new SelectShipyardMenu(4), "船塢調水手");
        ts.Submit(new SelectDockMenu(0), "船隻交換／水手分配");
        ts.Submit(new OpenDockCrewAlloc(), "開啟水手分配");
        int availCrew = ts.Session.Screen.CrewAlloc!.Target;
        int putEscort = Math.Min(crewEscort, Math.Max(0, availCrew - 14));
        int putFlag = Math.Min(crewFlag, Math.Max(0, availCrew - putEscort));
        ts.Submit(new AdjustCrewAlloc(0, putFlag), $"旗艦設 {putFlag} 水手");
        ts.Submit(new AdjustCrewAlloc(1, putEscort), $"僚艦設 {putEscort} 水手");
        ts.Submit(new ConfirmCrewAlloc(), "確認水手分配");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo)
        {
            ts.Answer(true, "確認解僱多餘水手");
            ts.ClearDialogs();
        }
        ts.Submit(new ConfirmDockShipSwap(), "確認離開船塢換船");
        ts.Submit(new SelectDockMenu(6), "退出船塢");
        ts.Submit(new SelectShipyardMenu(5), "離開造船廠");
        ts.ClearDialogs();
    }

    public static void GiftItemInTavern(TapeSession ts, int itemId, string itemName)
    {
        ts.Submit(new EnterFacility(4), $"送 {itemName}：進酒館");
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen == ScreenId.TavernMenu)
        {
            ts.Submit(new SelectTavernMenu(0), $"送 {itemName}：點酒找女郎");
            ts.ClearDialogs();
            // 最多兩道確認：付酒錢 → 問是否贈送禮物 (q991)
            for (int k = 0; k < 3 && ts.Session.Pending.Kind == PendingKind.YesNo; k++)
            {
                ts.Answer(true, $"同意（msg={ts.Session.Pending.MsgId}）");
                ts.ClearDialogs();
            }
            if (ts.Session.Pending.Screen == ScreenId.ItemSelectView)
            {
                ts.Submit(new SelectItemSlot(itemId), $"選擇贈送 #{itemId} {itemName}");
                ts.ClearDialogs();
                while (ts.Session.Pending.Kind == PendingKind.YesNo)
                {
                    ts.Answer(true, $"確認贈送 #{itemId}");
                    ts.ClearDialogs();
                }
            }
            if (ts.Session.Pending.Screen == ScreenId.TavernMenu)
            {
                ts.Submit(new LeaveFacility(), "離開酒館");
                ts.ClearDialogs();
            }
        }
    }

    public static void EquipFigurehead(TapeSession ts, int shipSlot, int itemId, string doing)
    {
        ts.Submit(new EnterFacility(2), $"{doing}：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, $"{doing}：順便修船"); ts.ClearDialogs(); }
        ts.Submit(new SelectShipyardMenu(3), $"{doing}：選改造");
        ts.ClearDialogs();
        ts.Submit(new SelectShipSlot(shipSlot), $"{doing}：選船槽 {shipSlot}");
        ts.ClearDialogs();
        if (ts.Session.Screen.Remodel?.CanEditFigurehead == true)
        {
            ts.Submit(new OpenFigureheadSelect(), $"{doing}：點船首像");
            ts.ClearDialogs();
            ts.Submit(new SelectItemSlot(itemId), $"{doing}：選 #{itemId}");
            ts.ClearDialogs();
            ts.Submit(new ConfirmRemodel(), $"{doing}：確認安裝（0金0天）");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo)
            {
                ts.Answer(true, $"{doing}：確認");
                ts.ClearDialogs();
            }
        }
        if (ts.Session.Pending.Screen == ScreenId.DeckRemodelView)
        {
            ts.Submit(new CancelRemodel(), $"{doing}：退出改造畫面");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipSelectView)
        {
            ts.Submit(new SelectShipSlot(-1), "退出改造選單");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipyardMenu)
        {
            ts.Submit(new SelectShipyardMenu(5), "離開造船廠");
            ts.ClearDialogs();
        }
    }

    public static void SeatOfficer(TapeSession ts, int personId, int slot, string doing)
    {
        if (ts.World.FlagshipCabinPersonIds[slot] == personId) return;
        int curSlot = Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)personId);
        if (curSlot >= 0)
        {
            ts.SwapCabinSlots(curSlot, slot, doing);
            return;
        }
        if (!ts.Rules.Deck.Unassigned().Contains(personId)) return;
        ts.Submit(new OpenDeck(), $"{doing}：開甲板");
        ts.ClearDeckEvents();
        ts.Submit(new DeckOp(DeckOpKind.Unassigned), $"{doing}：開待命清單");
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen == ScreenId.PersonSelectView)
        {
            ts.Submit(new PanelOp(PanelOpKind.Pick, personId), $"{doing}：選 P{personId}");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.PersonSelectView)
        {
            ts.Submit(new PanelOp(PanelOpKind.Cancel), $"{doing}：清單無 P{personId} 取消");
            ts.ClearDialogs();
        }
        else
        {
            ts.Submit(new DeckOp(DeckOpKind.Slot, slot), $"{doing}：放入槽 {slot}");
            ts.ClearDialogs();
            if (ts.World.DeckHeldPersonId != 236)
            {
                ts.Submit(new DeckOp(DeckOpKind.Unassigned), $"{doing}：原佔位者回待命區");
                ts.ClearDialogs();
            }
        }
        while (ts.Session.Pending.Screen is ScreenId.DeckPersonnelView or ScreenId.DeckView)
        {
            ts.Submit(new DeckOp(DeckOpKind.Leave), $"{doing}：離開甲板");
            ts.ClearDialogs();
        }
    }

    private static bool Held(TapeSession ts, int itemId)
        => (ts.World.Items[itemId].Flags & DeckRules.PlayerHeldFlag) != 0;
}
