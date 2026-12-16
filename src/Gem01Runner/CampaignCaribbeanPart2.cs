using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// gem01 分段 2B-2：承接 04-caribbean-f19 (D676+8 哈瓦那 T61，E127/E298 已過、#86 笛子在手、金 192,248)
/// → 哈瓦那寄放 27 型保大鷲像、買 4 艘 3 型船改雙砲室＋募水手至 ~320 人
/// → 靠港觸發幽靈船 E34 並以可見船位手航砲沉過 E29 → 哈瓦那 E299 (+65k) / E296 / E102 (#180 +24k)
/// → 五船改回貨艙退款、取回 27 型大鷲像、用保留的 #86 笛子（免回購省 13.1k！）成立第一地方艦隊 #63 (P18, 4×3型 20貨, T66)
/// → 南美繞航：伯南布哥 T69 → V2 → V7 → V4 → 喀勞 V17 (E301 #187) → 返伯南布哥 T69 (E128 #161) → 海搜第二證 #154！
/// → 順路北上 4 天回哈瓦那（#63 三個月已匯 ~18 萬金！）零等日成立第二地方艦隊 #64 (P24, 3～4×3型, T65)，滿狀態直奔北海！
/// </summary>
public static class CampaignCaribbeanPart2
{
    public static int RunSeg2B2(BotSession.GameData data, string commit, string prefixTapePath, string outDir, SailMode mode = SailMode.LookaheadDeadzoneFullCrew, bool signEveryStep = true)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine($"=== gem01 分段 2B-2：D676+8 哈瓦那 → 幽靈船 E34/E29 → #63 → 南美 #154(2/7) → #64 ===");
        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 分段2B2 ({mode})", commit, signEveryStep: signEveryStep);
        ts.ReplayPrefix(prefixTapePath, limitOps: null, writeToOut: true, verifyEndSig: true);
        var sail = new SailingEngine(ts);
        ExecuteSeg2B2(ts, sail, mode, R2Options.Baseline);
        var (rs, fs) = ts.Finish($"gem01 分段2B2完成 #154(2/7)+雙隊 D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 2B-2 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
    }

    public static void ExecuteSeg2B2(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        void LogM(string tag)
        {
            Console.WriteLine($"[2B2] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} 續航={ts.Rules.Pier.SailableDays()}日 船數={ts.Bot.PlayerShips.Count()}");
        }

        LogM("承接 04-caribbean-f19 起點（哈瓦那 T61）");
        ts.Phase = "幽靈船與地方艦隊#63";
        ts.Goal = "目標：哈瓦那組 5 艦擊沉幽靈船過 E29/E299/E102(#180)，成立加勒比第一地方艦隊 #63";

        // 1. 記錄原 27 型僚艦（帶大鷲像 #114）的 ShipId，調水手至旗艦後寄放哈瓦那船塢！
        int escortShipId = ts.Bot.PlayerFleet.ShipInstanceIds[1];
        if (ShipyardRules.FigureheadOf(ts.World.Ships[escortShipId]) != 114)
            throw new InvalidOperationException($"預期僚艦(id={escortShipId})掛大鷲像 #114！");

        ts.Submit(new EnterFacility(3), "寄放27型：進碼頭");
        ts.ClearDialogs();
        HandlePierSupplyPrompts(ts);
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(0), "船隻交換／水手分配");
        ts.ClearDialogs();
        ts.Submit(new OpenDockCrewAlloc(), "開啟水手分配");
        ts.ClearDialogs();
        int totalInitCrew = ts.Bot.PlayerShips.Sum(s => s.SailorCount);
        int flagMaxCrew = ts.Rules.Ships.MaxCrewCapacity(ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]]);
        ts.Submit(new AdjustCrewAlloc(1, 0), "僚艦水手歸 0");
        ts.Submit(new AdjustCrewAlloc(0, Math.Min(flagMaxCrew, totalInitCrew)), "水手全移旗艦");
        ts.Submit(new ConfirmCrewAlloc(), "確認水手分配");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認多餘水手"); ts.ClearDialogs(); }
        ts.Submit(new DockShipSwapOp("fleet_to_dock", 1), "寄放 27 型（保大鷲像 #114）");
        ts.ClearDialogs();
        ts.Submit(new ConfirmDockShipSwap(), "確認寄放");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), "退出船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離開碼頭");
        ts.ClearDialogs();
        LogM($"27 型僚艦(id={escortShipId}, #114) 已安全寄放哈瓦那船塢");

        // 2. 哈瓦那造船廠買 2–4 艘 3 型船（各 13,400 金），並將全艦槽 10、17 改裝為砲室(8)（保留 #86 笛子給 #63/#64！）
        //    若進場時現金不足買 2 艘 3 型船（28k），先等一次月底稅收湊足（避免單船打不過幽靈船且船塢無任命選項）
        for (int d = 0; d < 35 && ts.Gold < 29000; d++)
            ts.RestAtInn($"哈瓦那等月底稅收湊購3型船打幽靈船({ts.Gold:N0}/29,000)");
        int wantBuy3 = Math.Clamp((int)((ts.Gold - 15000) / 24000), 2, 4);
        BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: wantBuy3, $"購{wantBuy3}艘3型船(幽靈船+將轉#63)");
        int curFleetCnt = ts.Bot.PlayerShips.Count();
        var combatIds = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(1).Take(curFleetCnt - 1).Select(x => (int)x).ToArray();
        LogM($"{curFleetCnt - 1} 艘 3 型船買妥 ids={string.Join(',', combatIds)}");

        RemodelShipsRooms(ts, Enumerable.Range(0, curFleetCnt).ToArray(), new[] { (10, 8), (17, 8) }, $"{curFleetCnt}船改雙砲室打幽靈船");
        // ★Wave 8：若哈瓦那造船廠有售曲射砲 #1 (射程 98!) 且資金寬裕，給 5 艦換裝曲射砲，拉 64px 遠距無傷砲沉幽靈船，4 艘 3 型船 100% 存活！
        bool ghostCulverin = TryEquipCulverinAtHavana(ts, curFleetCnt);
        LogM($"{curFleetCnt}船改雙砲室完成 (曲射砲#1={ghostCulverin})");

        // 3. 酒館請全場＋募集水手至 ~320 人（留足補給費）
        RecruitToTargetCrew(ts, targetTotal: Math.Min(315, curFleetCnt * 65), "幽靈船戰前募水手");
        ts.SupplyAtPier("幽靈船戰前滿補");

        // 4. 派艦長給 1..N 號僚艦（先確保在甲板上有艙位，再進船塢任命艦長！）
        int needCaps = Math.Max(0, curFleetCnt - 1);
        var capCandidates = new[] { 24, 23, 14, 26, 21, 16, 20, 7, 17, 25, 18 };
        var appointed = new List<int>();
        ts.Submit(new OpenDeck(), "派艦長前開甲板確認艙位");
        ts.ClearDeckEvents();
        foreach (int pid in capCandidates)
        {
            if (appointed.Count >= needCaps) break;
            if (!ts.Rules.Deck.CompanionPool().Contains(pid)) continue;
            if (ts.Rules.Shipyard.CaptainRefusalLine(pid) != null) continue;
            // 若已在某非關鍵艙或待命區，只要不在槽 14(艦長)/8(舵)/19(主計)/3(瞭望) 就可派
            int curSlot = Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)pid);
            if (curSlot is 14 or 8 or 19 or 3) continue;
            if (curSlot < 0)
            {
                int freeSlot = Enumerable.Range(0, 31).FirstOrDefault(k =>
                    ts.World.FlagshipCabinPersonIds[k] == 236
                    && ts.Rules.Deck.RoomTypeOf(k) < 21
                    && ts.Rules.Deck.RoomTypeOf(k) is not (0 or 7 or 9 or 10)
                    && ts.Rules.Deck.CheckPlace(pid, ts.Rules.Deck.RoomTypeOf(k)).Ok, -1);
                if (freeSlot < 0) continue;
                ts.Submit(new DeckOp(DeckOpKind.Unassigned), $"開待命選 P{pid}");
                ts.ClearDialogs();
                ts.Submit(new PanelOp(PanelOpKind.Pick, pid), $"選 P{pid}");
                ts.Submit(new DeckOp(DeckOpKind.Slot, freeSlot), $"安插 P{pid} 至槽 {freeSlot}");
                ts.ClearDialogs();
            }
            appointed.Add(pid);
        }
        while (ts.Session.Pending.Screen is ScreenId.DeckPersonnelView or ScreenId.DeckView)
        {
            ts.Submit(new DeckOp(DeckOpKind.Leave), "離開甲板");
            ts.ClearDialogs();
        }
        if (appointed.Count < needCaps) throw new InvalidOperationException($"找不到 {needCaps} 位可任艦長的同伴（僅 {appointed.Count} 位）");

        AppointEscortCaptains(ts, appointed.ToArray(), $"任命幽靈船戰{needCaps}艦長");
        LogM($"幽靈船 {curFleetCnt} 艦編組完成（艦長={string.Join(',', appointed)}，總員={ts.Bot.PlayerShips.Sum(s => s.SailorCount)}）");

        // 5. 哈瓦那出港→離港半徑外→返靠哈瓦那觸發 E34（每次約 10% 機率）→ 砲沉幽靈船過 E29！
        int dockTries = 0;
        while (!ts.Session.PlayedEvents.Contains(29) && dockTries < 90)
        {
            dockTries++;
            if (ts.CurrentTown == 61 && ts.IsInTownIdle())
            {
                ts.DepartManual(true, $"幽靈船試觸發第{dockTries}次：出哈瓦那");
            }
            // 先往北駛離哈瓦那靠港圓（距港心 > 55px，到 (10840, 7340) 一帶）
            SailOutOfHavana(ts, sail, mode);
            // 轉回哈瓦那靠港：若進港瞬間彈出 NavalBattleView（E34！），立刻開打並砲沉幽靈船！
            bool fought = SailBackToHavanaOrFightGhost(ts, sail, mode, dockTries, ghostCulverin);
            if (fought && ts.Session.PlayedEvents.Contains(29))
            {
                LogM($"★★★幽靈船擊沉！E29 完成！(第{dockTries}次靠港觸發)★★★");
                // 回到哈瓦那靠港進城
                if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                    sail.SailToPort(61, mode, 15, "擊沉幽靈船後返哈瓦那");
                break;
            }
            // 若遭海盜撤退偏離航道仍滯留海上（未進哈瓦那），立刻用完整 A* 返靠哈瓦那（防撞古巴海岸死循環！）
            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
            {
                sail.SailToPort(61, mode, 15, "幽靈船迴圈A*歸位哈瓦那");
            }
            // 若還沒觸發或戰敗撤退，確認船隻無大損並繼續嘗試
            if (ts.CurrentTown == 61 && ts.IsInTownIdle() && ts.Bot.PlayerShips.Any(s => s.Durability < ts.Rules.Shipyard.MaxDurabilityOf(s)))
                RepairAllAtShipyard(ts, "幽靈船戰後修理");
        }
        if (!ts.Session.PlayedEvents.Contains(29))
            throw new InvalidOperationException($"嘗試 {dockTries} 次靠港仍未完成幽靈船 E29！");

        // 6. 哈瓦那劇情：公會 E299 (+65,000金) → 城門 E296 → 遺跡(9) → 街道 E102 (#180 +24,000金)！
        ts.VisitFacilityForEvent(5, "哈瓦那公會 E299 (+65k)");
        ts.VisitFacilityForEvent(11, "哈瓦那城門 E296");
        if (ts.Rules.Town.IsFacilityOpen(61, 9))
            ts.VisitFacilityForEvent(9, "哈瓦那遺跡 19");
        ts.ClearDialogs();
        if (!Held(ts, 180))
            throw new InvalidOperationException($"哈瓦那 E102 未取得 #180！(E299={ts.Session.PlayedEvents.Contains(299)}, E296={ts.Session.PlayedEvents.Contains(296)})");
        LogM($"★★★取得 #180 典禮用的小刀！E299/E296/E102 完成！★★★");

        // 7. 哈瓦那整修＋改回貨艙退款＋成立第一支加勒比地方艦隊 #63 (P18 安傑洛, 存活 3 型船改 5貨2補, 委任 T66 梅利達！)
        RepairAllAtShipyard(ts, "戰後全修艦隊");
        int aliveEscorts = ts.Bot.PlayerShips.Count() - 1;
        var aliveCombatIds = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(1).Take(aliveEscorts).Select(x => (int)x).ToArray();
        // 旗艦改回 3貨4物資（槽 10,17 → 10），存活的 3 型船改為 5貨2物資（槽 10,17,11,16 → 10），全數退砲室差價！
        RemodelShipsRooms(ts, new[] { 0 }, new[] { (10, 10), (17, 10) }, "旗艦改回貨艙退款");
        RemodelShipsRooms(ts, Enumerable.Range(1, aliveEscorts).ToArray(), new[] { (10, 10), (17, 10), (11, 10), (16, 10) }, $"{aliveEscorts}艘3型改5貨2補準備組#63");
        LogM($"{aliveEscorts + 1}艦改回貨艙退款完成 ids={string.Join(',', aliveCombatIds)}");

        // 進碼頭補給、把存活的 3 型船寄放船塢並領回 27 型大鷲像僚艦，主隊設 40/10 水手
        ts.Submit(new EnterFacility(3), "換船組#63：進碼頭");
        ts.ClearDialogs();
        HandlePierSupplyPrompts(ts);
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(0), "船隻交換");
        ts.ClearDialogs();
        for (int k = aliveEscorts; k >= 1; k--)
        {
            ts.Submit(new DockShipSwapOp("fleet_to_dock", k), $"寄放3型船槽{k}");
            ts.ClearDialogs();
        }
        var dockCard27 = ts.Session.Screen.DockShipSwap!.DockSlots.Single(a => a.ShipId == escortShipId);
        ts.Submit(new DockShipSwapOp("dock_to_fleet", dockCard27.Slot), "領回27型(帶大鷲像#114)");
        ts.ClearDialogs();
        ts.Submit(new OpenDockCrewAlloc(), "調回輕隊水手40/10");
        ts.ClearDialogs();
        ts.Submit(new AdjustCrewAlloc(0, 40), "旗艦40水手");
        ts.Submit(new AdjustCrewAlloc(1, 10), "27型10水手");
        ts.Submit(new ConfirmCrewAlloc(), "確認40/10水手");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "解僱多餘水手"); ts.ClearDialogs(); }
        ts.Submit(new ConfirmDockShipSwap(), "確認換船");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), "退出船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離開碼頭");
        ts.ClearDialogs();

        // 實驗 3 紅利：直接拿保留在身上的 #86 笛子（免 80.3k 回購、省 13.1k 淨損！）成立雙地方艦隊！
        // ★R2 大招：在哈瓦那當場同步成立 #63 + #64 雙地方艦隊（提早 4.5 個月開賺 +20 萬金，且南美拿證 #154 後直奔北海省 17.6 天！）
        // 策略：依手頭現金動態決定 #63 與 #64 船數配比（4+4 / 4+3 / 3+3 / 3+2 / 2+2），優先直接分拆幽靈船存活的 4 艘已改裝 3 型船，最低僅需 200,500 金即可零等待雙隊齊發！
        bool formed64Early = false;
        if (opt.Round2 && opt.SimultaneousDualFleets)
        {
            // 先賣已用完且可售的舊地圖（#164/#167/#172），確認精確可用現金
            if (Held(ts, 164)) ts.SellGuildItem(164, "已用完#164");
            if (Held(ts, 167)) ts.SellGuildItem(167, "已用完#167");
            if (Held(ts, 172)) ts.SellGuildItem(172, "已用完#172");
        }

        int[] idsFor63 = aliveCombatIds;
        int[] leftoverFor64 = Array.Empty<int>();
        int extraBuyFor64 = 0;
        if (opt.Round2 && opt.SimultaneousDualFleets && aliveCombatIds.Length >= 3)
        {
            long g = ts.Gold;
            int shipPrice = 13400;
            // ★Wave 8 黃金法則（對齊 bot02 4+3=35貨月入 70k–118k!）：優先給 #63 滿 4 艦，若餘金夠立即買 3–4 艘組 #64（最低 200,500+3*13,400=240,700，組完即賣 #86 +67.2k！）當場 4+3/4+4 齊發！
            if (g >= 200100 + 4 * shipPrice)
            {
                idsFor63 = aliveCombatIds; leftoverFor64 = Array.Empty<int>(); extraBuyFor64 = 4; // 4+4 (40貨!)
            }
            else if (g >= 200100 + 3 * shipPrice)
            {
                idsFor63 = aliveCombatIds; leftoverFor64 = Array.Empty<int>(); extraBuyFor64 = 3; // 4+3 (35貨!)
            }
            else if (aliveCombatIds.Length >= 4 && g >= 200100 + 2 * shipPrice)
            {
                idsFor63 = aliveCombatIds.Take(3).ToArray(); leftoverFor64 = aliveCombatIds.Skip(3).ToArray(); extraBuyFor64 = 2; // 3+3 (30貨!)
            }
            else if (aliveCombatIds.Length >= 4 && g >= 200100 + 1 * shipPrice)
            {
                idsFor63 = aliveCombatIds.Take(3).ToArray(); leftoverFor64 = aliveCombatIds.Skip(3).ToArray(); extraBuyFor64 = 1; // 3+2 (25貨!)
            }
            else if (aliveCombatIds.Length >= 4 && g >= 200100)
            {
                idsFor63 = aliveCombatIds.Take(2).ToArray(); leftoverFor64 = aliveCombatIds.Skip(2).ToArray(); extraBuyFor64 = 0; // 2+2 (20貨, 0額外造船費!)
            }
            else if (aliveCombatIds.Length == 3 && g >= 200100 + 2 * shipPrice)
            {
                idsFor63 = aliveCombatIds; leftoverFor64 = Array.Empty<int>(); extraBuyFor64 = 2; // 3+2 (25貨!)
            }
        }

        // ★Wave 11：若啟用 FiveShipFleets (--ships5=1) 且現金充足，幫 #63 補買第 5 艘 3 型船改 5 貨（20貨→25貨，+25%永久收益僅花 13.4k！）
        if (opt.Round2 && opt.FiveShipFleets && idsFor63.Length == 4 && ts.Gold >= 200100 + 5 * 13400)
        {
            BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: 1, "Wave11補購第5艘3型滿編#63(25貨!)");
            int extra5Id = ts.Bot.PlayerFleet.ShipInstanceIds[2];
            RemodelShipsRooms(ts, new[] { 2 }, new[] { (11, 10), (16, 10) }, "第5艘3型改5貨2補");
            ts.Submit(new EnterFacility(3), "寄放第5艘#63：進碼頭");
            ts.ClearDialogs();
            HandlePierSupplyPrompts(ts);
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "船隻交換");
            ts.ClearDialogs();
            ts.Submit(new DockShipSwapOp("fleet_to_dock", 2), "寄放#63第5艘");
            ts.ClearDialogs();
            ts.Submit(new ConfirmDockShipSwap(), "確認寄放第5艘");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離碼頭");
            ts.ClearDialogs();
            idsFor63 = idsFor63.Append(extra5Id).ToArray();
        }

        FormLocalFleetWithFlute(ts, commanderId: 18, shipIds: idsFor63, targetTownId: 66, $"成立加勒比第1地方艦隊#63(P18, {idsFor63.Length}×3型, T66)");
        LogM($"★★★第一地方艦隊 #63 正式啟航！({idsFor63.Length}艦，餘金={ts.Gold:N0}，預留給#64存活船={leftoverFor64.Length}，預計新購={extraBuyFor64})★★★");

        // ★Wave 8+：若剛組完 #63 餘金 ≥ 75k（等 1 次月結收 #63 匯款就能衝破 141k 立即組出 4+3=35貨雙隊、省 18 天回哈瓦那兼提前 4.5 個月印鈔！），最多等 35 天！
        if (opt.Round2 && opt.SimultaneousDualFleets && leftoverFor64.Length == 0 && extraBuyFor64 == 0 && ts.Gold >= 75000)
        {
            for (int d = 0; d < 35 && ts.Gold < 141000; d++)
                ts.RestAtInn($"哈瓦那等#63匯款提早同步開#64({ts.Gold:N0}/141,000)");
            if (ts.Gold >= 141000)
            {
                extraBuyFor64 = ts.Gold >= 156000 ? 4 : 3;
                LogM($"★等 #63 匯款到位 ({ts.Gold:N0})，立即同步成立 #64 ({extraBuyFor64}×3型)！");
            }
        }

        if (opt.Round2 && opt.SimultaneousDualFleets && (leftoverFor64.Length > 0 || extraBuyFor64 > 0))
        {
            int[] newlyBought = Array.Empty<int>();
            if (extraBuyFor64 == 4)
            {
                ts.Submit(new EnterFacility(3), "R2暫寄27型組4船#64：進碼頭");
                ts.ClearDialogs();
                HandlePierSupplyPrompts(ts);
                ts.Submit(new SelectPierMenu(1), "進船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(0), "船隻交換");
                ts.ClearDialogs();
                ts.Submit(new OpenDockCrewAlloc(), "水手移旗艦");
                ts.ClearDialogs();
                ts.Submit(new AdjustCrewAlloc(1, 0), "27型0人");
                ts.Submit(new AdjustCrewAlloc(0, 50), "旗艦50人");
                ts.Submit(new ConfirmCrewAlloc(), "確認水手");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
                ts.Submit(new DockShipSwapOp("fleet_to_dock", 1), "暫寄27型");
                ts.ClearDialogs();
                ts.Submit(new ConfirmDockShipSwap(), "確認暫寄");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(6), "退船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectPierMenu(3), "離碼頭");
                ts.ClearDialogs();

                BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: 4, "R2同步購4艘3型組#64");
                newlyBought = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(1).Take(4).Select(x => (int)x).ToArray();
                if (!opt.Fleet64NoRemodel)
                    RemodelShipsRooms(ts, new[] { 1, 2, 3, 4 }, new[] { (11, 10), (16, 10) }, "4艘3型改5貨2補");

                ts.Submit(new EnterFacility(3), "寄放#64領回27型：進碼頭");
                ts.ClearDialogs();
                HandlePierSupplyPrompts(ts);
                ts.Submit(new SelectPierMenu(1), "進船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(0), "船隻交換");
                ts.ClearDialogs();
                for (int k = 4; k >= 1; k--) { ts.Submit(new DockShipSwapOp("fleet_to_dock", k), $"寄放#64槽{k}"); ts.ClearDialogs(); }
                var card27 = ts.Session.Screen.DockShipSwap!.DockSlots.Single(a => a.ShipId == escortShipId);
                ts.Submit(new DockShipSwapOp("dock_to_fleet", card27.Slot), "領回27型(#114)");
                ts.ClearDialogs();
                ts.Submit(new OpenDockCrewAlloc(), "調回40/10水手");
                ts.ClearDialogs();
                ts.Submit(new AdjustCrewAlloc(0, 40), "旗艦40");
                ts.Submit(new AdjustCrewAlloc(1, 10), "27型10");
                ts.Submit(new ConfirmCrewAlloc(), "確認40/10");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
                ts.Submit(new ConfirmDockShipSwap(), "確認換船");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(6), "退船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectPierMenu(3), "離碼頭");
                ts.ClearDialogs();
            }
            else if (extraBuyFor64 >= 1 && extraBuyFor64 <= 3)
            {
                BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: extraBuyFor64, $"R2同步購{extraBuyFor64}艘3型組#64");
                newlyBought = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(2).Take(extraBuyFor64).Select(x => (int)x).ToArray();
                if (!opt.Fleet64NoRemodel)
                    RemodelShipsRooms(ts, Enumerable.Range(2, extraBuyFor64).ToArray(), new[] { (11, 10), (16, 10) }, $"{extraBuyFor64}艘3型改5貨2補");

                ts.Submit(new EnterFacility(3), $"寄放{extraBuyFor64}船#64：進碼頭");
                ts.ClearDialogs();
                HandlePierSupplyPrompts(ts);
                ts.Submit(new SelectPierMenu(1), "進船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(0), "船隻交換");
                ts.ClearDialogs();
                for (int k = 1 + extraBuyFor64; k >= 2; k--) { ts.Submit(new DockShipSwapOp("fleet_to_dock", k), $"寄放#64槽{k}"); ts.ClearDialogs(); }
                ts.Submit(new ConfirmDockShipSwap(), $"確認寄放{extraBuyFor64}艘");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(6), "退船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectPierMenu(3), "離碼頭");
                ts.ClearDialogs();
            }

            var ids64 = leftoverFor64.Concat(newlyBought).ToArray();
            // ★Wave 11：若啟用 FiveShipFleets 且現金足（≥114k），再補買第 5 艘 3 型船把 #64 也拉滿 5 船 25 貨！
            if (opt.Round2 && opt.FiveShipFleets && ids64.Length == 4 && ts.Gold >= 115000)
            {
                BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: 1, "Wave11補購第5艘3型滿編#64(25貨!)");
                int extra64Id = ts.Bot.PlayerFleet.ShipInstanceIds[2];
                if (!opt.Fleet64NoRemodel)
                    RemodelShipsRooms(ts, new[] { 2 }, new[] { (11, 10), (16, 10) }, "#64第5艘3型改5貨2補");
                ts.Submit(new EnterFacility(3), "寄放#64第5艘：進碼頭");
                ts.ClearDialogs();
                HandlePierSupplyPrompts(ts);
                ts.Submit(new SelectPierMenu(1), "進船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(0), "船隻交換");
                ts.ClearDialogs();
                ts.Submit(new DockShipSwapOp("fleet_to_dock", 2), "寄放#64第5艘");
                ts.ClearDialogs();
                ts.Submit(new ConfirmDockShipSwap(), "確認寄放第5艘");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(6), "退船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectPierMenu(3), "離碼頭");
                ts.ClearDialogs();
                ids64 = ids64.Append(extra64Id).ToArray();
            }
            if (ts.Gold >= 100000 && ids64.Length >= 1)
            {
                FormLocalFleetWithFlute(ts, commanderId: 24, shipIds: ids64, targetTownId: 65, $"R2同步成立第2地方艦隊#64(P24, {ids64.Length}×3型, T65)");
                formed64Early = true;
                if (opt.Sell86After64 && !opt.ThirdFleetLondon && Held(ts, 86))
                {
                    ts.SellGuildItem(86, "雙隊已齊變現#86笛子(+67.2k)");
                }
                LogM($"★★★R2 哈瓦那同步雙隊 #63({idsFor63.Length}艦)+#64({ids64.Length}艦) 啟航！！(提前4.5月收錢，#86保留={Held(ts, 86)})★★★");
            }
        }

        // 重整主隊甲板關鍵職位（保主帆槽 0,1,2 留空！）並派 P26 當 27 型僚艦艦長
        RestoreMainCrewAndEscortCaptain(ts, escortCaptainId: 26);

        // 8. 南美繞航取 #187 → 伯南布哥合 #161 → 海搜第二證 #154！
        ts.Phase = "南美與第二證#154";
        ts.Goal = "目標：南美繞航喀勞 V17 取 #187、伯南布哥 E128 合 #161、海搜新大陸第二證 #154";
        ts.DepartManual(true, "離哈瓦那赴伯南布哥");
        var legT69a = sail.SailToPort(69, mode, 40, "哈瓦那→伯南布哥(T69)");
        LogM($"抵伯南布哥補給(耗{legT69a.Ticks}刻)");

        ts.DepartManual(true, "離伯南布哥南下里約V2");
        var legV2 = sail.SailToVillage(2, mode, restIfAvailable: false, repairIfAvailable: true, maxDays: 25, label: "伯南布哥→里約V2");
        LogM($"過里約 V2(耗{legV2.Ticks}刻)");
        var legV7 = sail.SailToVillage(7, mode, restIfAvailable: false, repairIfAvailable: true, maxDays: 25, label: "里約V2→蒙特維多V7");
        LogM($"過蒙特維多 V7(耗{legV7.Ticks}刻)");
        var legV4 = sail.SailToVillage(4, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 35, label: "蒙特維多V7→法耳巴拉索V4");
        LogM($"過法耳巴拉索 V4(耗{legV4.Ticks}刻)");
        var legV17 = sail.SailToVillage(17, mode, restIfAvailable: false, repairIfAvailable: true, maxDays: 30, label: "V4→喀勞V17(E301 #187)");
        if (!Held(ts, 187)) throw new InvalidOperationException($"喀勞 V17 未取得 #187！(E301={ts.Session.PlayedEvents.Contains(301)})");
        LogM($"★喀勞 V17 E301 取得 #187 太陽圖紋的刀鞘！(耗{legV17.Ticks}刻)");

        // 返程：V17 → V4(宿+補) → V7 → V2(宿+補) → 伯南布哥 T69 (碼頭 E128 合 #161) → 海搜第二證 #154！
        var legV4b = sail.SailToVillage(4, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 30, label: "喀勞V17→返V4");
        LogM($"返 V4(耗{legV4b.Ticks}刻)");
        var legV7b = sail.SailToVillage(7, mode, restIfAvailable: false, repairIfAvailable: true, maxDays: 35, label: "V4→返V7");
        LogM($"返 V7(耗{legV7b.Ticks}刻)");
        var legV2b = sail.SailToVillage(2, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 25, label: "V7→返V2");
        LogM($"返 V2(耗{legV2b.Ticks}刻)");
        var legT69b = sail.SailToPort(69, mode, 25, "V2→返伯南布哥T69(E128)");
        ts.VisitFacilityForEvent(3, "伯南布哥碼頭 E128 合 #161");
        if (!Held(ts, 161)) throw new InvalidOperationException($"伯南布哥 E128 未取得 #161！");
        LogM($"★伯南布哥 E128 取得 #161 新大陸地圖！(耗{legT69b.Ticks}刻)");

        // 若船在南美有受風暴／暗礁微損，修滿再出發
        if (ts.Bot.PlayerShips.Any(s => s.Durability < ts.Rules.Shipyard.MaxDurabilityOf(s)))
            RepairAllAtShipyard(ts, "伯南布哥修船");

        ts.DepartManual(true, "離伯南布哥海搜第二證 #154");
        var leg154 = sail.SailToSearchItem(154, mode, 45, "海搜新大陸第二證 #154");
        if (!Held(ts, 154)) throw new InvalidOperationException("未取得第二證 #154！");
        LogM($"★★★第二證 #154 水晶頭蓋骨入手！(2/7，舊線 D886+42，耗{leg154.Ticks}刻，剩續航={ts.Rules.Pier.SailableDays()}日)★★★");

        if (formed64Early)
        {
            LogM("★★★R2 已於南美前組完 #63+#64，直接省掉 17.6 天回哈瓦那折返，海上直奔亞速爾→倫敦！！★★★");
            return;
        }

        // 9. 順路北上 4 天靠哈瓦那 T61：#63 三個月已匯款 ~18 萬金！零等日直接成立第二地方艦隊 #64 (P24 易安, 3～4×3型, T65 委拉克路斯)！
        ts.Phase = "成立第二地方艦隊#64";
        ts.Goal = "目標：順靠哈瓦那零等日成立加勒比第二地方艦隊 #64，滿資金狀態北赴倫敦取第三證 #148";
        var legHav64 = sail.SailToPort(61, mode, 20, "#154→順靠哈瓦那成立#64");
        LogM($"順靠哈瓦那 T61 準備成立 #64(耗{legHav64.Ticks}刻)");

        // ★Wave 8 雙隊保底：若返哈瓦那時尚不足 141k，最多等 1–2 次月結湊滿 141k 必開 #64（絕不單隊裸奔後半局！）
        for (int d = 0; d < 62 && ts.Gold < 141000; d++)
            ts.RestAtInn($"哈瓦那等#63匯款必組#64雙隊({ts.Gold:N0}/141,000)");

        bool formed64Fallback = false;
        // 若資金 ≥ 220,000 直接組 4 艘 3 型（20 貨！），否則組 3 艘 3 型（15 貨）
        int ships64Count = ts.Gold >= 220000 ? 4 : 3;
        // 旗艦＋27型目前佔 2 槽，只能再買最多 3 艘現役；所以若想組 4 艘先寄放 27 型，組 3 艘可直接買！
        if (ships64Count == 3 && ts.Gold >= 140500)
        {
            BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: 3, "購3艘3型組#64(15貨)");
            var ids64 = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(2).Take(3).Select(x => (int)x).ToArray();
            RemodelShipsRooms(ts, new[] { 2, 3, 4 }, new[] { (11, 10), (16, 10) }, "3艘3型改5貨2補(0金2天)");
            // 寄放這 3 艘
            ts.Submit(new EnterFacility(3), "寄放#64船：進碼頭");
            ts.ClearDialogs();
            HandlePierSupplyPrompts(ts);
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "船隻交換");
            ts.ClearDialogs();
            for (int k = 4; k >= 2; k--) { ts.Submit(new DockShipSwapOp("fleet_to_dock", k), $"寄放3型槽{k}"); ts.ClearDialogs(); }
            ts.Submit(new ConfirmDockShipSwap(), "確認寄放3艘");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退出船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離開碼頭");
            ts.ClearDialogs();

            FormLocalFleetWithFlute(ts, commanderId: 24, shipIds: ids64, targetTownId: 65, "成立加勒比第2地方艦隊#64(P24, 15貨, T65)");
            formed64Fallback = true;
            RestoreMainCrewAndEscortCaptain(ts, escortCaptainId: 26);
            LogM("★★★第二地方艦隊 #64 (3×3型 15貨, T65) 正式啟航！雙隊合體完成！★★★");
        }
        else if (ships64Count == 4)
        {
            // 先暫寄 27 型買 4 艘 3 型改 5 貨 2 補（20 貨！），寄放 4 艘再領回 27 型！
            ts.Submit(new EnterFacility(3), "暫寄27型組4船#64：進碼頭");
            ts.ClearDialogs();
            HandlePierSupplyPrompts(ts);
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "船隻交換");
            ts.ClearDialogs();
            ts.Submit(new OpenDockCrewAlloc(), "水手移旗艦");
            ts.ClearDialogs();
            ts.Submit(new AdjustCrewAlloc(1, 0), "27型0人");
            ts.Submit(new AdjustCrewAlloc(0, 50), "旗艦50人");
            ts.Submit(new ConfirmCrewAlloc(), "確認水手");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
            ts.Submit(new DockShipSwapOp("fleet_to_dock", 1), "暫寄27型");
            ts.ClearDialogs();
            ts.Submit(new ConfirmDockShipSwap(), "確認暫寄");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離碼頭");
            ts.ClearDialogs();

            BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: 4, "購4艘3型組超強#64(20貨!)");
            var ids64 = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(1).Take(4).Select(x => (int)x).ToArray();
            RemodelShipsRooms(ts, new[] { 1, 2, 3, 4 }, new[] { (11, 10), (16, 10) }, "4艘3型改5貨2補(0金2天)");

            ts.Submit(new EnterFacility(3), "寄放4船領回27型：進碼頭");
            ts.ClearDialogs();
            HandlePierSupplyPrompts(ts);
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "船隻交換");
            ts.ClearDialogs();
            for (int k = 4; k >= 1; k--) { ts.Submit(new DockShipSwapOp("fleet_to_dock", k), $"寄放#64槽{k}"); ts.ClearDialogs(); }
            var card27 = ts.Session.Screen.DockShipSwap!.DockSlots.Single(a => a.ShipId == escortShipId);
            ts.Submit(new DockShipSwapOp("dock_to_fleet", card27.Slot), "領回27型(#114)");
            ts.ClearDialogs();
            ts.Submit(new OpenDockCrewAlloc(), "調回40/10水手");
            ts.ClearDialogs();
            ts.Submit(new AdjustCrewAlloc(0, 40), "旗艦40");
            ts.Submit(new AdjustCrewAlloc(1, 10), "27型10");
            ts.Submit(new ConfirmCrewAlloc(), "確認40/10");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
            ts.Submit(new ConfirmDockShipSwap(), "確認換船");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離碼頭");
            ts.ClearDialogs();

            FormLocalFleetWithFlute(ts, commanderId: 24, shipIds: ids64, targetTownId: 65, "成立加勒比超強第2地方艦隊#64(P24, 20貨!, T65)");
            formed64Fallback = true;
            RestoreMainCrewAndEscortCaptain(ts, escortCaptainId: 26);
            LogM("★★★超強第二地方艦隊 #64 (4×3型 20貨!, T65) 正式啟航！總貨艙 40 艙(舊線35艙)！★★★");
        }

        if (Held(ts, 164)) ts.SellGuildItem(164, "已用完#164");
        if (opt.Round2 && opt.Sell86After64 && !opt.ThirdFleetLondon && Held(ts, 86) && formed64Fallback)
            ts.SellGuildItem(86, "雙隊皆成賣#86笛子(+67.2k)");

        LogM($"★★★分段 2B-2 完成！(2/7證 #149/#154，#63+#64雙隊運作中，#86保留={Held(ts, 86)}，舊線 D886+42)★★★");
    }

    private static void SailOutOfHavana(TapeSession ts, SailingEngine sail, SailMode mode)
    {
        // 從哈瓦那港心 (10840,7452) 往北開出到 y <= 7375（確實在 40px 靠港半徑之外！）
        for (int t = 0; t < 48; t++)
        {
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo)
            {
                ts.Answer(false, "出港暫不回靠");
                ts.ClearDialogs();
                continue;
            }
            if (ts.Session.Pending.Screen == ScreenId.NavalBattleView)
            {
                var nb = ts.Session.Screen.NavalBattle;
                if (nb != null && nb.Ships.Any(x => x.FleetId == 62)) return;
                sail.RetreatFromNavalBattle(mode >= SailMode.LookaheadDeadzoneFullCrew);
                continue;
            }
            if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) break;
            var pf = ts.Bot.PlayerFleet;
            if (pf.PosY <= 7375) break;
            if (ts.Rules.Sailing.IsHalfSail) ts.Submit(new ToggleHalfSail(false), "出哈瓦那全帆", sea: true);
            var ocean = ts.Session.Screen.Ocean;
            if (ocean == null) break;
            if ((ocean.Rudder ?? ocean.Heading) != 0) ts.Submit(new SteerRudder(0), "出哈瓦那向北", sea: true);
            ts.SeaStep(1, "駛離哈瓦那靠港區");
        }
    }

    private static bool TryEquipCulverinAtHavana(TapeSession ts, int curFleetCnt)
    {
        if (ts.Gold < 28000) return false;
        ts.Submit(new EnterFacility(2), "幽靈船檢視曲射砲：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "進廠修理"); ts.ClearDialogs(); }
        ts.Submit(new SelectShipyardMenu(3), "選改造裝曲射砲");
        ts.ClearDialogs();
        bool anyEquipped = false;
        for (int k = 0; k < curFleetCnt && k < ts.Bot.PlayerShips.Count(); k++)
        {
            ts.Submit(new SelectShipSlot(k), $"選船{k}裝曲射砲");
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen != ScreenId.DeckRemodelView) continue;
            var rem = ts.Session.Screen.Remodel!;
            var avail = rem.Cannons.Select(c => c.CannonId).ToHashSet();
            if (avail.Contains(1) && rem.CannonId != 1)
            {
                int orig = rem.CannonId;
                ts.Submit(new OpenCannonSelect(), $"船{k}開砲選單");
                ts.Submit(new SelectCannon(1), $"船{k}試裝曲射砲#1");
                if (ts.Session.Screen.Remodel!.Cost <= ts.Gold - 12000)
                {
                    ts.Submit(new ConfirmRemodel(), $"船{k}確認裝曲射砲#1");
                    ts.ClearDialogs();
                    if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認曲射砲付款"); ts.ClearDialogs(); }
                    anyEquipped = true;
                }
                else
                {
                    ts.Submit(new OpenCannonSelect(), "曲射砲超支退回");
                    ts.Submit(new SelectCannon(orig), "還原原砲");
                }
            }
            if (ts.Session.Pending.Screen == ScreenId.DeckRemodelView)
            {
                ts.Submit(new CancelRemodel(), $"退出船{k}改造");
                ts.ClearDialogs();
            }
        }
        ts.Submit(new SelectShipSlot(-1), "退改造選單");
        ts.ClearDialogs();
        ts.Submit(new SelectShipyardMenu(5), "離造船廠");
        ts.ClearDialogs();
        return anyEquipped;
    }

    private static bool SailBackToHavanaOrFightGhost(TapeSession ts, SailingEngine sail, SailMode mode, int attempt, bool hasCulverin = false)
    {
        var (cx, cy, _) = sail.PortTarget(61);
        for (int t = 0; t < 160; t++)
        {
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen == ScreenId.NavalBattleView)
            {
                var nb = ts.Session.Screen.NavalBattle;
                if (nb != null && nb.Ships.Any(x => x.FleetId == 62))
                {
                    Console.WriteLine($"  [幽靈船 E34 觸發!!] 第 {attempt} 次靠港 D{ts.Day}+{ts.RemTick} 進入海戰！(culverin={hasCulverin})");
                    FightGhostShip(ts, sail, hasCulverin);
                    return true;
                }
                Console.WriteLine($"  [哈瓦那外海非幽靈船遭遇] 第 {attempt} 次靠港 D{ts.Day}+{ts.RemTick}，撤退避戰！");
                sail.RetreatFromNavalBattle(mode >= SailMode.LookaheadDeadzoneFullCrew);
                continue;
            }
            if (ts.Session.Pending.Screen == ScreenId.TownSceneView && ts.CurrentTown == 61)
                return false;
            if (ts.Session.Pending.Kind == PendingKind.YesNo)
            {
                int msgId = ts.Session.Pending.MsgId ?? -1;
                if (msgId >= 70 && msgId <= 76)
                {
                    ts.Answer(true, $"第{attempt}次嘗試靠哈瓦那觸發E34");
                    ts.ClearDialogs();
                    continue;
                }
                if (msgId is 54 or 958 or 951 or 957 or 961 or 962)
                {
                    ts.Answer(msgId is not (961 or 962), "進港補給");
                    ts.ClearDialogs();
                    continue;
                }
            }
            if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
            {
                if (ts.Session.Pending.Screen == ScreenId.PierMenu) { ts.Submit(new SelectPierMenu(3), "離碼頭"); ts.ClearDialogs(); return false; }
                continue;
            }
            var pf = ts.Bot.PlayerFleet;
            int desiredH = ts.Rules.Sailing.DirectionTo(pf.PosX, pf.PosY, cx, cy);
            var ocean = ts.Session.Screen.Ocean;
            if (ocean == null) return false;
            bool half = Math.Abs(SailingEngine.SignedAngle(desiredH - ocean.Heading)) > 32;
            if (ts.Rules.Sailing.IsHalfSail != half) ts.Submit(new ToggleHalfSail(half), "回靠哈瓦那調帆", sea: true);
            if ((ocean.Rudder ?? ocean.Heading) != desiredH) ts.Submit(new SteerRudder(desiredH), "回靠哈瓦那轉舵", sea: true);
            ts.SeaStep(1, "回靠哈瓦那");
        }
        return false;
    }

    /// <summary>僅用可見海戰畫面座標 (NavalBattle.Ships) 繞圈側舷砲沉幽靈船 (FleetId=62) 直到 E29 成立。</summary>
    private static void FightGhostShip(TapeSession ts, SailingEngine sail, bool hasCulverin = false)
    {
        int around = 0;
        int lastCmd = -999;
        double targetDist = hasCulverin ? 66.0 : 58.0;
        for (int n = 0; n < 2800; n++)
        {
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen == ScreenId.BoardingView)
            {
                ts.Submit(new ContinueBoarding(), "幽靈船白兵");
                ts.ClearDialogs();
                continue;
            }
            if (ts.Session.Pending.Screen == ScreenId.DuelView)
            {
                ts.Submit(new ContinueDuel(), "幽靈船一騎討");
                ts.ClearDialogs();
                continue;
            }
            if (ts.Session.Pending.Screen != ScreenId.NavalBattleView || ts.Session.PlayedEvents.Contains(29))
                break;

            var nb = ts.Session.Screen.NavalBattle;
            if (nb == null) break;
            var lead = nb.Ships.FirstOrDefault(x => x.FleetId == ts.World.PlayerFleetId && x.MobileSlot == 0);
            var ghost = nb.Ships.FirstOrDefault(x => x.FleetId == 62);
            if (lead == null || ghost == null) break;

            if (n % 4 == 0)
            {
                int dx = (int)Math.Round(ghost.FineX - lead.FineX);
                int dy = (int)Math.Round(ghost.FineY - lead.FineY);
                double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
                int bearing = ts.Rules.Sailing.Atan256(dx, dy);
                if (around == 0) around = SailingEngine.SignedAngle(lead.Heading - bearing) < 0 ? -1 : 1;
                int h = (bearing + around * (int)Math.Clamp(66 - 0.85 * (dist - targetDist), 16, 102)) & 255;
                // 避免撞進哈瓦那南側古巴海岸（FineY > 7400）
                if (lead.FineY > 7400 && Math.Abs(SailingEngine.SignedAngle(h - 128)) < 62)
                    h = lead.FineX < ghost.FineX ? 48 : 208;
                if (lastCmd == -999 || Math.Abs(SailingEngine.SignedAngle(h - lastCmd)) > 5)
                {
                    int wx = (int)Math.Round(30 * Math.Sin(h * Math.PI / 128.0));
                    int wy = -(int)Math.Round(30 * Math.Cos(h * Math.PI / 128.0));
                    ts.Submit(new SteerWheel(wx, wy), $"幽靈船側舷繞射 h={h} d={dist:F0} ghostHP={ghost.Durability}", sea: true);
                    lastCmd = ts.Rules.Sailing.Atan256(wx, wy);
                }
                sail.TrimBattleSails(lead.Heading, allowDeadzone: false);
                if (n % 40 == 0)
                    Console.WriteLine($"    [幽靈船戰] step={n} D{ts.Day}+{ts.RemTick} ghostHP={ghost.Durability} leadHP={lead.Durability} dist={dist:F0}");
            }
            ts.SeaStep(1, "幽靈船砲戰步");
        }
        ts.ClearDialogs();
    }

    public static void BuyShipsAtCurrentPort(TapeSession ts, int shipTypeId, int count, string doing)
    {
        ts.Submit(new EnterFacility(2), $"{doing}：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "進廠修理"); ts.ClearDialogs(); }
        ts.Submit(new SelectShipyardMenu(0), $"{doing}：選買船");
        ts.ClearDialogs();
        for (int i = 0; i < count; i++)
        {
            ts.Submit(new SelectShipyardBuyMenu(0), $"{doing}：標準船體({i + 1}/{count})");
            ts.ClearDialogs();
            var list = ts.Rules.Shipyard.StandardShipChoices(ts.CurrentTown).ToList();
            int row = list.FindIndex(z => z.ShipTypeId == shipTypeId);
            if (row < 0) throw new InvalidOperationException($"{doing}：T{ts.CurrentTown} 買不到船型 {shipTypeId}");
            ts.Submit(new SelectShipSlot(row), $"{doing}：選型{shipTypeId} ({i + 1}/{count})");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind != PendingKind.YesNo)
            {
                // 現金不足無法購買：乾淨退回買船選單
                if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), $"{doing}：餘額不足取消買船"); ts.ClearDialogs(); }
                break;
            }
            ts.Answer(true, $"{doing}：確認付款買第{i + 1}艘");
            ts.ClearDialogs();
            ts.Submit(new ConfirmShipName(), $"{doing}：確認預設船名");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認船名"); ts.ClearDialogs(); }
        }
        ts.Submit(new SelectShipyardBuyMenu(2), $"{doing}：退買船選單");
        ts.ClearDialogs();
        ts.Submit(new SelectShipyardMenu(5), $"{doing}：離造船廠");
        ts.ClearDialogs();
    }

    public static void RemodelShipsRooms(TapeSession ts, int[] shipSlots, (int CabinPos, int TargetRoom)[] edits, string doing)
    {
        ts.Submit(new EnterFacility(2), $"{doing}：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "進廠修理"); ts.ClearDialogs(); }
        ts.Submit(new SelectShipyardMenu(3), $"{doing}：選改造");
        ts.ClearDialogs();
        foreach (int k in shipSlots)
        {
            if (k < 0 || k >= ts.Bot.PlayerShips.Count()) continue;
            ts.Submit(new SelectShipSlot(k), $"{doing}：選船槽{k}");
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen != ScreenId.DeckRemodelView) continue;
            bool changed = false;
            foreach (var (pos, targetRoom) in edits)
            {
                if (ts.Session.Screen.Remodel!.Rooms[pos] == targetRoom) continue;
                changed = true;
                for (int tries = 0; tries < 8 && ts.Session.Screen.Remodel!.Rooms[pos] != targetRoom; tries++)
                    ts.Submit(new RemodelAction(pos), $"{doing}：船{k}槽{pos}→{targetRoom}");
                if (ts.Session.Screen.Remodel!.Rooms[pos] != targetRoom)
                    throw new InvalidOperationException($"{doing}：船{k}槽{pos}無法改為{targetRoom}（現為{ts.Session.Screen.Remodel.Rooms[pos]}）");
            }
            if (changed)
            {
                ts.Submit(new ConfirmRemodel(), $"{doing}：確認改造船{k}");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, $"{doing}：確認改造付款"); ts.ClearDialogs(); }
            }
            // 若無實際更動或現金不足導致改造未成交仍停留在 DeckRemodelView，必須 CancelRemodel 乾淨退出！
            if (ts.Session.Pending.Screen == ScreenId.DeckRemodelView)
            {
                ts.Submit(new CancelRemodel(), $"{doing}：退出未成交改造船{k}");
                ts.ClearDialogs();
            }
        }
        ts.Submit(new SelectShipSlot(-1), $"{doing}：退改造選單");
        ts.ClearDialogs();
        ts.Submit(new SelectShipyardMenu(5), $"{doing}：離造船廠");
        ts.ClearDialogs();
    }

    public static void RepairAllAtShipyard(TapeSession ts, string doing)
    {
        ts.Submit(new EnterFacility(2), $"{doing}：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo)
        {
            ts.Answer(true, $"{doing}：確認全修");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipyardMenu)
        {
            ts.Submit(new SelectShipyardMenu(5), $"{doing}：離造船廠");
            ts.ClearDialogs();
        }
    }

    private static void RecruitToTargetCrew(TapeSession ts, int targetTotal, string doing)
    {
        ts.Submit(new EnterFacility(4), $"{doing}：進酒館");
        ts.ClearDialogs();
        ts.Submit(new SelectTavernMenu(1), $"{doing}：請全場提高募兵效率");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認請全場"); ts.ClearDialogs(); }
        ts.Submit(new SelectTavernMenu(2), $"{doing}：選募集水手");
        ts.ClearDialogs();
        int initSum = ts.Bot.PlayerShips.Sum(s => s.SailorCount);
        for (int day = 0; day < 8 && ts.Session.Pending.Kind == PendingKind.YesNo; day++)
        {
            int curTotal = initSum + ts.Rules.Tavern.LastRecruited;
            bool cont = day == 0 || curTotal < targetTotal;
            ts.Answer(cont, cont ? $"{doing}：續募(現{curTotal})" : $"{doing}：足夠停募({curTotal})");
            ts.ClearDialogs();
            if (!cont) break;
        }
        while (ts.Session.Pending.Kind == PendingKind.YesNo)
        {
            ts.Answer(false, $"{doing}：停募餘問(q{ts.Session.Pending.MsgId})");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.CrewAllocView)
        {
            int avail = ts.Session.Screen.CrewAlloc!.Target;
            var ships = ts.Bot.PlayerShips.ToList();
            var caps = ships.Select(s => ts.Rules.Ships.MaxCrewCapacity(s)).ToArray();
            var alloc = new int[ships.Count];
            int rem = avail;
            for (int k = 0; k < ships.Count; k++)
            {
                int want = k == 0 ? Math.Min(caps[k], Math.Min(80, rem)) : Math.Min(caps[k], rem / (ships.Count - k));
                alloc[k] = want;
                rem -= want;
            }
            for (int k = 0; k < ships.Count && rem > 0; k++)
            {
                int add = Math.Min(caps[k] - alloc[k], rem);
                alloc[k] += add;
                rem -= add;
            }
            for (int k = 0; k < ships.Count; k++)
                ts.Submit(new AdjustCrewAlloc(k, alloc[k]), $"配員船{k}={alloc[k]}");
            ts.Submit(new ConfirmCrewAlloc(), "確認配員");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "解僱餘員"); ts.ClearDialogs(); }
        }
        if (ts.Session.Pending.Screen == ScreenId.TavernMenu)
        {
            ts.Submit(new SelectTavernMenu(4), $"{doing}：離酒館");
            ts.ClearDialogs();
        }
    }

    public static void AppointEscortCaptains(TapeSession ts, int[] captainIds, string doing)
    {
        if (captainIds.Length == 0) return;
        ts.Submit(new EnterFacility(3), $"{doing}：進碼頭");
        ts.ClearDialogs();
        HandlePierSupplyPrompts(ts);
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(1), "選任命艦長");
        ts.ClearDialogs();
        for (int i = 0; i < captainIds.Length; i++)
        {
            ts.Submit(new SelectShipSlot(i), $"選僚艦{i}");
            ts.ClearDialogs();
            ts.Submit(new SelectPerson(captainIds[i]), $"任命 P{captainIds[i]}");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipSelectView)
        {
            ts.Submit(new SelectShipSlot(-1), "退任命艦長");
            ts.ClearDialogs();
        }
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();
    }

    /// <summary>借戴 #86 笛子（+35 統率）成立地方艦隊，派往 targetTownId 海域委任，再把 #86 卸回背包！</summary>
    public static void FormLocalFleetWithFlute(TapeSession ts, int commanderId, int[] shipIds, int targetTownId, string doing)
    {
        // 若指定提督即使借戴 #86 笛子 (+35 統率) 仍不足 150（例如提早 60 天返抵哈瓦那，P24 經驗略低），
        // 自動改挑現役非核心同伴中統率最高者（優先 24/14/28/23/17/13/22，最後備援 26/16/15），確保 100% 順利開隊！
        int EffectiveLead(int pid) => ts.Rules.Proxy.Leadership(pid) + (Held(ts, 86) ? 35 : 0);
        if (EffectiveLead(commanderId) < 150 || ts.Rules.Shipyard.CaptainRefusalLine(commanderId) != null)
        {
            var pool = ts.Rules.Deck.CompanionPool()
                .Where(p => p != 3 && p != 25 && p != 20 && p != 21 && p != 7)
                .Where(p => ts.Rules.Shipyard.CaptainRefusalLine(p) == null)
                .Where(p => !Enumerable.Range(63, 6).Any(fid => ts.Rules.Proxy.IsActive(fid) && ts.World.Fleets[fid].CommanderPersonId == p))
                .OrderByDescending(p => EffectiveLead(p) >= 150 ? 1 : 0)
                .ThenBy(p => p is 24 or 14 or 28 or 23 or 17 or 22 ? 0 : 1)
                .ThenByDescending(EffectiveLead)
                .ToList();
            if (pool.Count > 0 && EffectiveLead(pool[0]) >= 150)
            {
                Console.WriteLine($"  [提督替代] P{commanderId} 統率含笛={EffectiveLead(commanderId)}<150，改派 P{pool[0]} (含笛={EffectiveLead(pool[0])}) 任地方艦隊提督！");
                commanderId = pool[0];
            }
        }
        // 先確認該提督在甲板上有位子（部分版本要求在甲板/同伴名單且裝 #86 後統率 ≥ 150）
        if (Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)commanderId) < 0)
        {
            int freeSlot = Enumerable.Range(0, 31).FirstOrDefault(k =>
                ts.World.FlagshipCabinPersonIds[k] == 236
                && ts.Rules.Deck.RoomTypeOf(k) < 21
                && ts.Rules.Deck.RoomTypeOf(k) is not (0 or 7 or 9 or 10)
                && ts.Rules.Deck.CheckPlace(commanderId, ts.Rules.Deck.RoomTypeOf(k)).Ok, -1);
            if (freeSlot >= 0)
                MainCampaign.SeatOfficer(ts, commanderId, freeSlot, $"安排 P{commanderId} 上甲板準備任提督");
        }
        bool equippedFlute = false;
        if (ts.Rules.Proxy.Leadership(commanderId) < 150 && Held(ts, 86))
        {
            ts.EquipItemOnPerson(commanderId, 86, $"P{commanderId} 借戴 #86 笛子達統率150");
            equippedFlute = true;
        }
        if (ts.Rules.Proxy.Leadership(commanderId) < 150)
            throw new InvalidOperationException($"{doing}：P{commanderId} 統率={ts.Rules.Proxy.Leadership(commanderId)} < 150！");

        ts.Submit(new EnterFacility(3), $"{doing}：進碼頭");
        ts.ClearDialogs();
        HandlePierSupplyPrompts(ts);
        ts.Submit(new SelectPierMenu(1), $"{doing}：進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(3), $"{doing}：成立地方艦隊");
        ts.ClearDialogs();
        ts.Submit(new SelectPerson(commanderId), $"{doing}：選提督 P{commanderId}");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, $"{doing}：確認任命提督"); ts.ClearDialogs(); }
        foreach (int sid in shipIds)
        {
            var card = ts.Session.Screen.DockShipSwap!.DockSlots.Single(a => a.ShipId == sid);
            ts.Submit(new DockShipSwapOp("dock_to_fleet", card.Slot), $"{doing}：加入船 id={sid}");
            ts.ClearDialogs();
        }
        ts.Submit(new ConfirmDockShipSwap(), $"{doing}：確認艦隊編制");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, $"{doing}：確認花10萬成立"); ts.ClearDialogs(); }
        ts.Submit(new ChooseMenuItem(0), $"{doing}：選海域委任");
        ts.ClearDialogs();
        ts.Submit(new SelectProxyTown(targetTownId), $"{doing}：指定目標港 T{targetTownId}");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), $"{doing}：退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), $"{doing}：離碼頭");
        ts.ClearDialogs();

        if (equippedFlute)
            ts.UnequipItemFromPerson(commanderId, 86, $"卸回 #86 笛子（P{commanderId}仍為地方提督！）");
    }

    /// <summary>
    /// Wave 11：於倫敦(T0) F4 已滅、北海完全和平時成立第 3 支地方艦隊 #65（5×10型＝25 貨艙，專刷倫敦/布利斯特/阿姆斯特丹/南特！），
    /// 成立後順手變現保留至今的 #86 笛子 (+67.2k)，把總地方運力拉升至 75 貨艙！
    /// </summary>
    public static void FormThirdFleetAtLondon(TapeSession ts)
    {
        if (ts.CurrentTown != 0 || !ts.IsInTownIdle()) return;
        if (ts.Rules.Proxy.IsActive(65)) return;
        int minCash = Held(ts, 86) ? 147000 : 220000;
        int floorCash = Held(ts, 86) ? 132000 : 200000;
        if (ts.Gold < minCash && Held(ts, 86) && ts.Gold >= 90000)
        {
            for (int d = 0; d < 35 && ts.Gold < minCash; d++)
                ts.RestAtInn($"倫敦等月結湊#65北海印鈔隊({ts.Gold:N0}/{minCash:N0})");
        }
        if (ts.Gold < floorCash)
        {
            if (Held(ts, 86)) ts.SellGuildItem(86, "倫敦現金不足組#65先變現#86(+67.2k)");
            return;
        }

        int EffectiveLead(int pid) => ts.Rules.Proxy.Leadership(pid) + (Held(ts, 86) ? 35 : 0);
        // 優先不抽調主線核心同伴（P3華梅, P15舵手, P22主計, P25/P20東南亞E263, P21巴斯拉E274）
        int[] pref = { 24, 18, 14, 28, 17, 16, 7, 13, 23 };
        var pool = ts.Rules.Deck.CompanionPool().ToHashSet();
        int cmd = pref.FirstOrDefault(p => pool.Contains(p) && EffectiveLead(p) >= 150 && ts.Rules.Shipyard.CaptainRefusalLine(p) == null, -1);
        if (cmd < 0 && pref.Any(p => pool.Contains(p) && ts.World.Persons[p].State >= 3))
        {
            for (int d = 0; d < 10 && pref.Any(p => pool.Contains(p) && ts.World.Persons[p].State >= 3); d++)
                ts.RestAtInn("倫敦治癒候選提督傷病");
            cmd = pref.FirstOrDefault(p => pool.Contains(p) && EffectiveLead(p) >= 150 && ts.Rules.Shipyard.CaptainRefusalLine(p) == null, -1);
        }
        if (cmd < 0)
        {
            // 備援提督：若 P7 或 P16 仍在隊（巴斯拉 E274 條件仍成立）可啟用 P26；否則退而求其次啟用 P22（主計非主線必要）
            var fallback = new List<int>();
            if (pool.Contains(7) || pool.Contains(16)) fallback.Add(26);
            fallback.Add(22);
            cmd = fallback.FirstOrDefault(p => pool.Contains(p) && EffectiveLead(p) >= 150 && ts.Rules.Shipyard.CaptainRefusalLine(p) == null, -1);
        }
        if (cmd < 0)
        {
            Console.WriteLine($"  [FormThirdFleet] 倫敦無適任提督！pool={string.Join(", ", pool.Select(p => $"P{p}:L{EffectiveLead(p)}(st{ts.World.Persons[p].State})"))}");
            if (Held(ts, 86)) ts.SellGuildItem(86, "倫敦無適任提督先變現#86(+67.2k)");
            return;
        }

        var std = ts.Rules.Shipyard.StandardShipChoices(0).ToList();
        int sType = new[] { 10, 11, 12, 7 }.FirstOrDefault(t => std.Any(c => c.ShipTypeId == t), -1);
        if (sType < 0) return;

        int escortShipId = ts.Bot.PlayerShips.Count() >= 2 ? ts.Bot.PlayerFleet.ShipInstanceIds[1] : -1;
        if (escortShipId >= 0)
        {
            ts.Submit(new EnterFacility(3), "Wave11組#65暫寄27型：進碼頭");
            ts.ClearDialogs();
            HandlePierSupplyPrompts(ts);
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "船隻交換");
            ts.ClearDialogs();
            ts.Submit(new OpenDockCrewAlloc(), "水手併旗艦");
            ts.ClearDialogs();
            int tot = ts.Bot.PlayerShips.Sum(s => s.SailorCount);
            int maxF = ts.Rules.Ships.MaxCrewCapacity(ts.Bot.PlayerShips.First());
            ts.Submit(new AdjustCrewAlloc(1, 0), "27型0人");
            ts.Submit(new AdjustCrewAlloc(0, Math.Min(maxF, tot)), "水手歸旗艦");
            ts.Submit(new ConfirmCrewAlloc(), "確認水手");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
            ts.Submit(new DockShipSwapOp("fleet_to_dock", 1), "暫寄27型");
            ts.ClearDialogs();
            ts.Submit(new ConfirmDockShipSwap(), "確認暫寄");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離碼頭");
            ts.ClearDialogs();
        }

        // 買 1–4 艘 10/7 型（含改裝費，確保買改後至少留 104k 組隊費！），寄放後若餘金足再買第 5 艘滿編 25 貨！
        int shipUnitCost = sType == 7 ? 34000 : 21000;
        int maxAfford = (int)Math.Max(0, (ts.Gold - 104000) / shipUnitCost);
        int batch1 = Math.Min(4, Math.Min(5 - ts.Bot.PlayerShips.Count(), maxAfford));
        if (batch1 <= 0)
        {
            if (escortShipId >= 0)
            {
                ts.Submit(new EnterFacility(3), "現金不足放棄組#65：進碼頭領回27型");
                ts.ClearDialogs();
                HandlePierSupplyPrompts(ts);
                ts.Submit(new SelectPierMenu(1), "進船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(0), "船隻交換");
                ts.ClearDialogs();
                var card27 = ts.Session.Screen.DockShipSwap!.DockSlots.Single(a => a.ShipId == escortShipId);
                ts.Submit(new DockShipSwapOp("dock_to_fleet", card27.Slot), "領回27型(#114)");
                ts.ClearDialogs();
                ts.Submit(new ConfirmDockShipSwap(), "確認換船");
                ts.ClearDialogs();
                ts.Submit(new SelectDockMenu(6), "退船塢");
                ts.ClearDialogs();
                ts.Submit(new SelectPierMenu(3), "離碼頭");
                ts.ClearDialogs();
                RestoreMainCrewAndEscortCaptain(ts, escortCaptainId: 26);
            }
            return;
        }
        BuyShipsAtCurrentPort(ts, sType, batch1, $"Wave11倫敦購{batch1}艘{sType}型組#65");
        var ids65 = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(1).Take(batch1).Select(x => (int)x).ToList();
        var remSlots = sType == 7 ? new[] { (11, 10) } : new[] { (16, 10) };
        RemodelShipsRooms(ts, Enumerable.Range(1, batch1).ToArray(), remSlots, $"Wave11改{sType}型滿5貨");

        ts.Submit(new EnterFacility(3), "寄放4艘#65：進碼頭");
        ts.ClearDialogs();
        HandlePierSupplyPrompts(ts);
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(0), "船隻交換");
        ts.ClearDialogs();
        for (int k = batch1; k >= 1; k--)
        {
            ts.Submit(new DockShipSwapOp("fleet_to_dock", k), $"寄放#65船{k}");
            ts.ClearDialogs();
        }
        ts.Submit(new ConfirmDockShipSwap(), "確認寄放4艘");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();

        if (ids65.Count < 5 && ts.Gold >= 135000)
        {
            BuyShipsAtCurrentPort(ts, sType, 1, $"Wave11倫敦補購第5艘{sType}型滿編#65(25貨!)");
            int id5 = ts.Bot.PlayerFleet.ShipInstanceIds[1];
            RemodelShipsRooms(ts, new[] { 1 }, remSlots, "第5艘改滿5貨");
            ids65.Add(id5);
        }

        // 寄放第 5 艘並領回 27 型大鷲像
        ts.Submit(new EnterFacility(3), "領回27型：進碼頭");
        ts.ClearDialogs();
        HandlePierSupplyPrompts(ts);
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(0), "船隻交換");
        ts.ClearDialogs();
        if (ts.Bot.PlayerShips.Count() > 1)
        {
            ts.Submit(new DockShipSwapOp("fleet_to_dock", 1), "寄放#65第5艘");
            ts.ClearDialogs();
        }
        if (escortShipId >= 0)
        {
            var card27 = ts.Session.Screen.DockShipSwap!.DockSlots.Single(a => a.ShipId == escortShipId);
            ts.Submit(new DockShipSwapOp("dock_to_fleet", card27.Slot), "領回27型(#114)");
            ts.ClearDialogs();
            ts.Submit(new OpenDockCrewAlloc(), "調回40/10水手");
            ts.ClearDialogs();
            ts.Submit(new AdjustCrewAlloc(0, 40), "旗艦40");
            ts.Submit(new AdjustCrewAlloc(1, 10), "27型10");
            ts.Submit(new ConfirmCrewAlloc(), "確認40/10");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
        }
        ts.Submit(new ConfirmDockShipSwap(), "確認換船");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();

        FormLocalFleetWithFlute(ts, commanderId: cmd, shipIds: ids65.ToArray(), targetTownId: 0, $"Wave11成立北海第3地方艦隊#65(P{cmd}, {ids65.Count}×{sType}型, T0)");
        if (Held(ts, 86))
            ts.SellGuildItem(86, "三隊已齊於倫敦變現#86笛子(+67.2k)");
        RestoreMainCrewAndEscortCaptain(ts, escortCaptainId: 26);
        Console.WriteLine($"[Wave11] D{ts.Day}+{ts.RemTick} ★★★北海第 3 地方艦隊 #65 (P{cmd}, {ids65.Count}×{sType}型={ids65.Count * 5}貨!, T0) 正式啟航！餘金={ts.Gold:N0}★★★");
    }

    /// <summary>
    /// 純 A 版合規 0 天遠端喚醒（InfoFlow.cs:543–595）：
    /// 地方艦隊偶因 PortTrade.cs:168 找不到鄰港特產差價而落入 ActionOrderMode=2/3 永久停擺 (n0k)；
    /// 於任一港口開「資訊 → 艦隊資訊 → 變更命令 → 海域委任」即可 0 刻重啟全數地方艦隊 (#63..#68) 全速印鈔！
    /// </summary>
    public static void ReviveStuckLocalFleets(TapeSession ts)
    {
        if (!ts.IsInTownIdle()) return;
        var stuck = new List<(int Fid, int TargetTown)>();
        for (int fid = 63; fid < 69 && fid < ts.World.Fleets.Length; fid++)
        {
            if (ts.Rules.Proxy.IsActive(fid) && ts.World.Fleets[fid].ActionOrderMode != 1)
            {
                int curT = ts.World.Fleets[fid].CurrentTownId;
                int reg = curT < ts.World.TownStatics.Length ? ts.World.SeaAreaPrices[ts.World.TownStatics[curT].SeaAreaId].RegionIndex : 6;
                int[] cands = reg switch
                {
                    0 => new[] { 0, 1, 2, 4, 9 },
                    1 => new[] { 25, 18, 23, 24, 19, 20 },
                    2 => new[] { 34, 35, 36, 37, 29 },
                    _ => new[] { fid == 63 ? 66 : 65, 66, 65, 67, 68, 70, 61 },
                };
                int tgt = cands.FirstOrDefault(p => (ts.World.Towns[p].TownFlags & 2) != 0 && ts.Rules.Proxy.OrderTownRefusal(fid, 1, p) == null, -1);
                if (tgt < 0)
                    tgt = Enumerable.Range(0, ts.World.Towns.Length).FirstOrDefault(p => (ts.World.Towns[p].TownFlags & 2) != 0 && ts.Rules.Proxy.OrderTownRefusal(fid, 1, p) == null, -1);
                if (tgt >= 0) stuck.Add((fid, tgt));
            }
        }
        if (stuck.Count == 0) return;

        ts.Submit(new OpenInfo(), "喚醒停擺地方艦隊：開資訊選單");
        ts.ClearDialogs();
        ts.Submit(new ChooseMenuItem(4), "選艦隊資訊");
        ts.ClearDialogs();
        foreach (var (fid, tgt) in stuck)
        {
            if (ts.Session.Screen.Panel is not FleetListPanel flp) break;
            int idx = -1;
            for (int i = 0; i < flp.Fleets.Count; i++)
                if (flp.Fleets[i].FleetId == fid) { idx = i; break; }
            if (idx < 0) continue;
            ts.Submit(new PanelOp(PanelOpKind.Select, idx), $"選停擺地方艦隊#{fid}");
            ts.ClearDialogs();
            ts.Submit(new PanelOp(PanelOpKind.ChangeOrder), $"對#{fid}變更命令");
            ts.ClearDialogs();
            ts.Submit(new ChooseMenuItem(0), $"#{fid}重派海域委任");
            ts.ClearDialogs();
            ts.Submit(new SelectProxyTown(tgt), $"#{fid}重派目標港T{tgt}");
            ts.ClearDialogs();
            if (ts.Session.Screen.Panel is FleetListPanel { ShowSummary: true })
            {
                ts.Submit(new PanelOp(PanelOpKind.Close), "關艦隊摘要");
                ts.ClearDialogs();
            }
            Console.WriteLine($"  [喚醒地方艦隊] D{ts.Day}+{ts.RemTick} 已 0 刻遠端重派 #{fid} 回海域委任→T{tgt}！");
        }
        if (ts.Session.Pending.Screen == ScreenId.FleetListView)
        {
            ts.Submit(new PanelOp(PanelOpKind.Close), "關艦隊資訊");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.InfoMenu)
        {
            ts.Submit(new ChooseMenuItem(7), "離資訊選單");
            ts.ClearDialogs();
        }
    }

    private static void RestoreMainCrewAndEscortCaptain(TapeSession ts, int escortCaptainId)
    {
        // 確保關鍵艙室：槽14=P3華梅艦長, 槽8=P15舵手, 槽19=P22主計, 槽15=P23副官(若不在則P24), 槽3=P13瞭望（且主帆槽 0,1,2 保持 236 留空！）
        if (ts.World.FlagshipCabinPersonIds[14] != 3) MainCampaign.SeatOfficer(ts, 3, 14, "復位華梅艦長");
        if (ts.Rules.Deck.CompanionPool().Contains(15)) MainCampaign.SeatOfficer(ts, 15, 8, "復位行久舵手");
        if (ts.Rules.Deck.CompanionPool().Contains(22)) MainCampaign.SeatOfficer(ts, 22, 19, "復位科魯羅主計");
        int vice = ts.Rules.Deck.CompanionPool().Contains(23) ? 23 : 24;
        if (ts.Rules.Deck.CompanionPool().Contains(vice)) MainCampaign.SeatOfficer(ts, vice, 15, $"復位P{vice}副官");
        if (ts.Rules.Deck.CompanionPool().Contains(13)) MainCampaign.SeatOfficer(ts, 13, 3, "復位希恩瞭望");

        // 安排僚艦艦長（預設 P26，若已外派則挑其他可用同伴）上甲板並任命為 27 型僚艦艦長
        var curPool = ts.Rules.Deck.CompanionPool().ToHashSet();
        if (!curPool.Contains(escortCaptainId))
            escortCaptainId = new[] { 26, 21, 16, 7, 14, 17, 25, 20, 28, 13, 23 }
                .FirstOrDefault(p => curPool.Contains(p) && ts.Rules.Shipyard.CaptainRefusalLine(p) == null, -1);
        if (escortCaptainId < 0) return;
        int capSlot = Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)escortCaptainId);
        if (capSlot < 0)
        {
            int freeSlot = Enumerable.Range(0, 31).FirstOrDefault(k =>
                ts.World.FlagshipCabinPersonIds[k] == 236
                && ts.Rules.Deck.RoomTypeOf(k) < 21
                && ts.Rules.Deck.RoomTypeOf(k) is not (0 or 7 or 9 or 10)
                && ts.Rules.Deck.CheckPlace(escortCaptainId, ts.Rules.Deck.RoomTypeOf(k)).Ok, -1);
            if (freeSlot >= 0) MainCampaign.SeatOfficer(ts, escortCaptainId, freeSlot, $"派P{escortCaptainId}上甲板");
        }
        AppointEscortCaptains(ts, new[] { escortCaptainId }, $"任命P{escortCaptainId}接管27型僚艦");
    }

    private static void HandlePierSupplyPrompts(TapeSession ts)
    {
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId is not (961 or 962), $"碼頭補給(q{ts.Session.Pending.MsgId})");
            ts.ClearDialogs();
        }
    }

    private static bool Held(TapeSession ts, int id) => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0;
}
