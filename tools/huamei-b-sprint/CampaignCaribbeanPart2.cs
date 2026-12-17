using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

public static class CampaignCaribbeanPart2
{
    public static void ExecuteSeg2B2(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        void LogM(string tag)
        {
            Console.WriteLine($"[2B2] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} 續航={ts.Rules.Pier.SailableDays()}日 船數={ts.Bot.PlayerShips.Count()}");
        }

        LogM("承接 04-caribbean-f19 起點（哈瓦那 T61）");
        ts.Phase = "幽靈船砲戰";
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
        int wantBuy3 = 3;
        BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: wantBuy3, $"購{wantBuy3}艘3型船(幽靈船)");
        int curFleetCnt = ts.Bot.PlayerShips.Count();
        var combatIds = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(1).Take(curFleetCnt - 1).Select(x => (int)x).ToArray();
        LogM($"{curFleetCnt - 1} 艘 3 型船買妥 ids={string.Join(',', combatIds)}");

        RemodelShipsRooms(ts, Enumerable.Range(0, curFleetCnt).ToArray(), new[] { (10, 8), (17, 8) }, $"{curFleetCnt}船改雙砲室打幽靈船");
        // ★Wave 8：若哈瓦那造船廠有售曲射砲 #1 (射程 98!) 且資金寬裕，給 5 艦換裝曲射砲，拉 64px 遠距無傷砲沉幽靈船，4 艘 3 型船 100% 存活！
        bool ghostCulverin = TryEquipCulverinAtHavana(ts, curFleetCnt);
        LogM($"{curFleetCnt}船改雙砲室完成 (曲射砲#1={ghostCulverin})");

        // 3. 酒館請全場＋募集水手至 ~320 人（留足補給費）
        RecruitToTargetCrew(ts, targetTotal: 140, "幽靈船戰前募水手");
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
