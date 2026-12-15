using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// gem01 分段 5（首條完整標題至 E56 七證通關基準線）：
/// 承接 07-africa-india (D1693+15 麻六甲 T47，5/7 證，E42=False，金 69,650)
/// 1. 和平準備期（rel16=0）：寄放 27 型大鷲像、旗艦裝甲強化(71/71) → 掃中立東南亞空股港（T47/T80/T81/T82/T48/T49）速達 SEA ≥ 1,000 → 觸發麻六甲 E263！
/// 2. 和平獵鯊期（rel16=0）：麻六甲組 5×7 型裝甲砲艦（旗艦 3 砲室＋砲手＋主帆調帆）赴阿鎮 T80 一戰擊沉 E105 鯊魚，SeaChoiceMenu 選 0「飼養」得 #4 幼魚！返麻六甲賣砲艦回收現金！
/// 3. 和平探港期（rel16=0）：順訪 F16 全部 6 港（T51/T84/T83/T52/T53/T50 購 #168）開地圖，同時蓄現金！
/// 4. 單波絕殺 F16：宣戰後掃描「全圖所有 F16 持股港」（含 T46/T48 等），由便宜到貴逐港買斷至 F16=0%（徹底封死 AI 隔月反買！），經過泗水 T84 順手交 #4 幼魚買魚翅 #21！
/// 5. 收官：F16 解散 → E112 → 返麻六甲過 E264(+50k)/E262/E266(#178)＋領回 27 型大鷲像＋E113 → 關島 V20(#185) → 馬尼拉 E114(#159)/E110/E141 → 海搜第六證 #152 (6/7) → 東亞大阪/杭州/澳門/科爾夫(#179)/杭州 E108/E109 → 第七證 #153 (7/7) → 杭州 E54→E56 回標題完賽！
/// </summary>
public static class CampaignSeaEastEnd
{
    private static readonly int[] SeaPorts = { 47, 48, 49, 50, 51, 52, 53, 80, 81, 82, 83, 84 };
    private static readonly int[] NeutralSeaPorts = { 47, 80, 81, 82, 48, 49 };

    public static int RunSeg5(
        BotSession.GameData data, string commit, string prefixTapePath, string outDir,
        SailMode mode = SailMode.LookaheadDeadzoneFullCrew, bool signEveryStep = true)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine($"=== gem01 分段 5：麻六甲(5/7) → 和平獵鯊 → 單波清F16第六證 #152 → 東亞第七證 #153 → E54/E56 回標題完賽 ===");
        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 分段5 全程完賽 ({mode})", commit, signEveryStep: signEveryStep);
        ts.ReplayPrefix(prefixTapePath, limitOps: null, writeToOut: true, verifyEndSig: true);
        var sail = new SailingEngine(ts);
        bool ok = ExecuteSeg5(ts, sail, mode, R2Options.Baseline);
        var (rs, fs) = ts.Finish($"gem01 李華梅A版全程完賽 D{ts.Day}+{ts.RemTick} (ok={ok})", compPath, stepsPath);
        Console.WriteLine($"=== 全程完賽簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return ok ? 0 : 2;
    }

    public static bool ExecuteSeg5(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        void LogM(string tag)
        {
            int pCnt = Enumerable.Range(148, 7).Count(id => Held(ts, id));
            Console.WriteLine($"[Seg5] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} 證={pCnt}/7 SEA={ts.World.Forces[3].SeaAreaInfluence[4]} EA={ts.World.Forces[3].SeaAreaInfluence[5]} F16(cap={ts.World.Forces[16].CapitalTownId},rel={SchemeRules.State(ts.World, 3, 16)})");
        }

        List<int> AllF16Ports() => Enumerable.Range(0, ts.World.Towns.Length)
            .Where(p => Pct(ts.World, p, 16) > 0)
            .ToList();

        int dockedEscortShipId = -1;
        void Dock27EscortAtMalacca()
        {
            var ships = ts.Bot.PlayerShips.ToList();
            if (ships.Count < 2) return;
            dockedEscortShipId = ts.Bot.PlayerFleet.ShipInstanceIds[1];
            ts.Submit(new EnterFacility(3), "寄放27型大鷲像僚艦：進碼頭");
            ts.ClearDialogs();
            while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
            {
                ts.Answer(ts.Session.Pending.MsgId is not (961 or 962), "碼頭補給");
                ts.ClearDialogs();
            }
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "船隻交換／水手分配");
            ts.ClearDialogs();
            ts.Submit(new OpenDockCrewAlloc(), "把27型水手併入旗艦");
            ts.ClearDialogs();
            int total = ships.Sum(s => s.SailorCount);
            int maxFlag = ts.Rules.Ships.MaxCrewCapacity(ships[0]);
            ts.Submit(new AdjustCrewAlloc(1, 0), "27型水手清0");
            ts.Submit(new AdjustCrewAlloc(0, Math.Min(maxFlag, total)), "全歸旗艦");
            ts.Submit(new ConfirmCrewAlloc(), "確認水手");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
            ts.Submit(new DockShipSwapOp("fleet_to_dock", 1), "將27型僚艦寄放麻六甲船塢");
            ts.ClearDialogs();
            ts.Submit(new ConfirmDockShipSwap(), "確認寄放");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離碼頭");
            ts.ClearDialogs();
            LogM($"★已在麻六甲船塢安全寄放 27 型僚艦 (shipId={dockedEscortShipId}，含大鷲像 #114)");
        }

        void InstallFlagshipArmorAtMalacca()
        {
            var flag = ts.Bot.PlayerShips.First();
            if ((flag.EquipmentFlags & 4) != 0 && (!ts.Rules.Shipyard.DoubleArmorUnlocked || (flag.EquipmentFlags & 8) != 0)) return;
            ts.Submit(new EnterFacility(2), "開戰前強化旗艦裝甲：進造船廠");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "順便修船"); ts.ClearDialogs(); }
            ts.Submit(new SelectShipyardMenu(3), "選改造");
            ts.ClearDialogs();
            ts.Submit(new SelectShipSlot(0), "選旗艦");
            ts.ClearDialogs();
            if ((flag.EquipmentFlags & 4) == 0) ts.Submit(new RemodelAction(98), "加裝裝甲板");
            if ((flag.EquipmentFlags & 8) == 0 && ts.Rules.Shipyard.DoubleArmorUnlocked) ts.Submit(new RemodelAction(99), "加裝二層裝甲");
            ts.Submit(new ConfirmRemodel(), "確認加裝裝甲");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "付款強化裝甲"); ts.ClearDialogs(); }
            if (ts.Session.Pending.Screen == ScreenId.DeckRemodelView) { ts.Submit(new CancelRemodel(), "退出裝甲改造畫面"); ts.ClearDialogs(); }
            ts.Submit(new SelectShipSlot(-1), "退改造");
            ts.ClearDialogs();
            ts.Submit(new SelectShipyardMenu(5), "離造船廠");
            ts.ClearDialogs();
            LogM($"★旗艦裝甲強化完成！dur={flag.Durability}/{flag.MaxDurability}");
        }

        void Retrieve27EscortAtMalacca()
        {
            if (dockedEscortShipId < 0 || ts.Bot.PlayerShips.Count() >= 2) return;
            ts.Submit(new EnterFacility(3), "領回27型大鷲像僚艦：進碼頭");
            ts.ClearDialogs();
            while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
            {
                ts.Answer(ts.Session.Pending.MsgId is not (961 or 962), "碼頭補給");
                ts.ClearDialogs();
            }
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "船隻交換");
            ts.ClearDialogs();
            var card27 = ts.Session.Screen.DockShipSwap!.DockSlots.FirstOrDefault(c => c.ShipId == dockedEscortShipId);
            if (card27 != null)
            {
                ts.Submit(new DockShipSwapOp("dock_to_fleet", card27.Slot), $"領回麻六甲船塢27型(shipId={dockedEscortShipId})");
                ts.ClearDialogs();
                ts.Submit(new OpenDockCrewAlloc(), "配10名水手給27型");
                ts.ClearDialogs();
                var fleetShips = ts.Bot.PlayerShips.ToList();
                int total = fleetShips.Sum(s => s.SailorCount);
                int maxFlag = ts.Rules.Ships.MaxCrewCapacity(fleetShips[0]);
                int put1 = Math.Min(10, Math.Max(0, total - 20));
                int put0 = Math.Min(maxFlag, Math.Max(20, total - put1));
                // 必先降槽0（騰出未配水手）再調高槽1，否則瞬間總和超過 total 會被 CrewAllocView 拒絕！
                ts.Submit(new AdjustCrewAlloc(0, put0), $"旗艦留{put0}水手");
                ts.Submit(new AdjustCrewAlloc(1, put1), $"27型設{put1}人");
                ts.Submit(new ConfirmCrewAlloc(), "確認配員");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
            }
            ts.Submit(new ConfirmDockShipSwap(), "確認領回");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離碼頭");
            ts.ClearDialogs();
            ts.SupplyAtPier("領回大鷲像後滿補");
            LogM($"★已自麻六甲船塢領回 27 型大鷲像 #114！艦數={ts.Bot.PlayerShips.Count()}");
        }

        void RepairIfNeeded(string label)
        {
            var flag = ts.Bot.PlayerShips.First();
            if (flag.Durability >= flag.MaxDurability * 7 / 10) return;
            if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 2)) return;
            ts.Submit(new EnterFacility(2), $"{label}：進造船廠修船");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo)
            {
                ts.Answer(true, $"{label}：同意修船");
                ts.ClearDialogs();
            }
            if (ts.Session.Pending.Screen == ScreenId.ShipyardMenu)
            {
                ts.Submit(new SelectShipyardMenu(5), "修船完離造船廠");
                ts.ClearDialogs();
            }
        }

        bool TryBuySharkFinAtSurabaya()
        {
            if (CampaignNorthProof.CountCargo(ts, 21) >= 1 || ts.Session.EventRecordState(264).Completed) return true;
            if (ts.CurrentTown != 84 || !Held(ts, 4)) return false;
            if (Pct(ts.World, 84, 3) == 0)
            {
                if (EmptyPct(ts.World, 84) > 0) ts.SignContract(1, "泗水簽1%買魚翅");
                else return false;
            }
            if (ts.World.Towns[84].EconomyDev < 500)
            {
                int need = (500 - ts.World.Towns[84].EconomyDev + 14) / 15 + 2;
                ts.InvestCommercial(Math.Min(20, need), "補泗水商業度≥500");
            }
            // 進泗水交易所回答 q884 交出 #4 鯊魚幼魚解鎖魚翅
            ts.Submit(new EnterFacility(1), "進泗水交易所交幼魚#4解鎖魚翅");
            ts.ClearDialogs();
            while (ts.Session.Pending.Kind == PendingKind.YesNo)
            {
                ts.Answer(true, $"同意交出幼魚解鎖魚翅(q{ts.Session.Pending.MsgId})");
                ts.ClearDialogs();
            }
            if (ts.Session.Pending.Screen == ScreenId.TradeMenu)
            {
                ts.Submit(new SelectTradeMenu(3), "離交易所(解鎖完成)");
                ts.ClearDialogs();
            }
            MainCampaign.SellAllCargo(ts, "泗水空出貨艙買魚翅");
            CampaignNorthProof.BuyCommodityQty(ts, 21, 1, "泗水買1箱魚翅(#21)");
            if (CampaignNorthProof.CountCargo(ts, 21) < 1)
                CampaignNorthProof.BuyCommodityQty(ts, 21, 1, "泗水再進交易所買1箱魚翅(#21)");
            if (CampaignNorthProof.CountCargo(ts, 21) >= 1)
            {
                LogM("★★★泗水順路解鎖並買到魚翅 #21！！★★★");
                return true;
            }
            return false;
        }

        LogM("承接 07-africa-india 起點（麻六甲 T47）");
        Dock27EscortAtMalacca();
        InstallFlagshipArmorAtMalacca();

        // ════════════════════════════════════════════════════════════════════════
        // 1. R2 新收尾結構（對照 brain/15 + bot02 雙隊）：
        //    5A. 先吃最貴西側雙港 T50(雅加達) + T51(巴鄰旁) → 瞬間 SEA ≥ 1,000 觸發 E263，同時順寄 F16 停戰（與 10 天獵鯊改船完全重疊、0 浪費天！）
        //    5B. 和平期（rel16=0）花 ~105k 買 4×3型船赴 T51(巴鄰旁) 一戰獵鯊得 #4 幼魚，返麻六甲賣船回收 +42.8k！
        //    5C. 和平期（rel16=0）一趟繞香料群島（T84/T83/T52/T53）探港＋預發壞話開缺＋泗水 T84 交幼魚買魚翅 #21 → 返麻六甲過 E264(+50k)/E262/E266 先拿 #178！
        //    5D. 此時已持 #178、帶 40 萬+現金、T50/T51 已歸零且東 4 港全已探開缺 → 宣戰單波 60–80 天清光 F16 解散 → 就地 E112 → 麻六甲 E113 → 122 天閃電收東亞！
        // ════════════════════════════════════════════════════════════════════════
        ts.Phase = "東南亞先取#178與單波絕殺F16";
        ts.Goal = "目標：先取 T50/T51 破千開 E263 → 和平 4×3 型獵鯊取 #4 → 香料群島開港換魚翅返麻六甲拿 #178 → 帶 40 萬+現金一波解散 F16";
        EnsureOfficerOnFlagship(ts, 25, "塞維上旗艦過E263/E105");
        EnsureOfficerOnFlagship(ts, 20, "阿爾上旗艦過E263/E105");

        int CalcF16BuyoutCost() => AllF16Ports().Sum(p =>
        {
            int ep = Pct(ts.World, p, 16);
            int emp = EmptyPct(ts.World, p);
            int invUnit = Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev);
            int shareUnit = (ts.World.Towns[p].EconomyDev + ts.World.Towns[p].MilitaryDev) / 4;
            return ep * invUnit / 2 + emp * shareUnit;
        });

        void SendF16Truce(int count, int maxWaitDays)
        {
            if (ts.World.Forces[16].CapitalTownId == 98 || SchemeRules.State(ts.World, 3, 16) != 2) return;
            if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5)) return;
            for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F16停戰");
            ts.SwapCabinSlots(14, 15, "寄F16停戰換華梅");
            ts.SendDiplomacyLetter(3, 16, count, $"對F16寄{count}封停戰");
            ts.SwapCabinSlots(15, 14, "還原副官");
            for (int d = 0; d < maxWaitDays && SchemeRules.State(ts.World, 3, 16) == 2 && ts.World.Forces[16].CapitalTownId != 98; d++)
                ts.RestAtInn("等F16停戰生效");
        }

        if (opt.Round2)
        {
            // ── 5A. 先搶 T50 雅加達 + T51 巴鄰旁（直接衝破 SEA≥1,000 開 E263，同時拔除 F16 最貴雙港！）──
            if (ts.World.Forces[16].CapitalTownId != 98)
            {
                if ((ts.World.Towns[51].TownFlags & 2) == 0)
                {
                    ts.DepartManual(true, "順路發現巴鄰旁T51赴雅加達T50");
                    sail.SailToPort(51, mode, 15, "麻六甲→海上發現巴鄰旁(T51)", acceptDock: false);
                    sail.SailToPort(50, mode, 15, "巴鄰旁外海→雅加達(T50)");
                }
                else if (ts.CurrentTown != 50)
                {
                    ts.DepartManual(true, "赴雅加達T50");
                    sail.SailToPort(50, mode, 20, "麻六甲→雅加達(T50)");
                }
                if (!Held(ts, 168)) ts.BuyGuildItem(168, "神聖的香油#168");

                if (Pct(ts.World, 50, 16) > 0 && ts.World.Forces[16].CapitalTownId != 98)
                {
                    // 若現金尚未足夠買下 T50：趁 rel16=0 和平期邊免費壞話融化 T50/T51 邊蓄款至達標（上限 185k，避免過度枯等！）
                    int NeedFor50() => Math.Min(185000, Math.Max(140000, Pct(ts.World, 50, 16) * Math.Min(ts.World.Towns[50].EconomyDev, ts.World.Towns[50].MilitaryDev) / 2 + 45000));
                    if (ts.Gold < NeedFor50() && SchemeRules.State(ts.World, 3, 16) == 0)
                    {
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int d = 0; d < 110 && ts.Gold < NeedFor50() && Pct(ts.World, 50, 16) > 10; d++)
                            {
                                bool sent = false;
                                foreach (int bt in new[] { 50, 51 })
                                {
                                    if ((ts.World.Towns[bt].TownFlags & 2) == 0 || Pct(ts.World, bt, 16) <= 10) continue;
                                    if (CampaignCaribbean.CanPlanToday(ts, 50) && ts.Rules.Schemes.FreePlayerSlot() >= 0
                                        && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == bt) < 4)
                                    {
                                        if (ts.SendTavernBadmouth(16, bt, 1, $"5A和平削T{bt}兼蓄款") > 0) { sent = true; break; }
                                    }
                                }
                                if (sent) continue;
                                ts.RestAtInn($"雅加達5A蓄款兼融化T50/T51({ts.Gold:N0}/{NeedFor50():N0})");
                            }
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    }
                    if (SchemeRules.State(ts.World, 3, 16) != 2)
                    {
                        for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽對F16宣戰");
                        ts.SendDiplomacyLetter(4, 16, 1, "5A宣戰F16速搶T50+T51");
                    }
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 16) != 2; d++)
                        {
                            bool sent = false;
                            foreach (int tgt in new[] { 50, 51 })
                            {
                                if ((ts.World.Towns[tgt].TownFlags & 2) == 0) continue;
                                int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                                if (inF < 3 && Pct(ts.World, tgt, 16) > 20 && CampaignCaribbean.CanPlanToday(ts, 50) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                {
                                    if (ts.SendTavernBadmouth(16, tgt, 1, $"5A宣戰窗開缺→T{tgt}") > 0) { sent = true; break; }
                                }
                            }
                            if (sent) continue;
                            ts.RestAtInn("雅加達等對F16宣戰生效");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 50, 16, reserveGold: 42000);
                    LogM($"★5A 搶下雅加達 T50！我={Pct(ts.World, 50, 3)}%/F16={Pct(ts.World, 50, 16)}%");

                    for (int wave = 0; wave < 2 && SchemeRules.State(ts.World, 3, 16) == 2 && ts.World.Forces[16].CapitalTownId != 98; wave++)
                    {
                        for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F16停戰");
                        ts.SwapCabinSlots(14, 15, "5A寄F16停戰換華梅");
                        ts.SendDiplomacyLetter(3, 16, 3, $"5A對F16停戰以便和平進T51(第{wave + 1}波)");
                        ts.SwapCabinSlots(15, 14, "還原副官");
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 16) == 2 && ts.World.Forces[16].CapitalTownId != 98; d++)
                            {
                                bool sent = false;
                                if (Pct(ts.World, 50, 16) > 0 && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == 50) < 3
                                    && CampaignCaribbean.CanPlanToday(ts, 50) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                {
                                    if (ts.SendTavernBadmouth(16, 50, 1, "5A清T50保底尾股") > 0) sent = true;
                                }
                                else if (Pct(ts.World, 51, 16) >= 95 && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == 51) < 3
                                    && CampaignCaribbean.CanPlanToday(ts, 50) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                {
                                    if (ts.SendTavernBadmouth(16, 51, 1, "5A開T51空缺") > 0) sent = true;
                                }
                                if (sent) continue;
                                ts.RestAtInn("雅加達等F16停戰兼射尾股壞話");
                            }
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    }
                }

                // 僅在現金充足（≥115k）時才於 5A 順拔 T51；現金偏緊時絕不枯等 70 天，改掃便宜中立港＋1檔投資直接跨 SEA≥1,000！
                if (Pct(ts.World, 51, 16) > 0 && ts.World.Forces[16].CapitalTownId != 98 && ts.Gold >= 115000)
                {
                    // 趁中立期(rel16=0)確保有足夠現金一口氣吃滿 T51（避免只買 15% 導致 SEA<1,000 卡 E263！），同時免費壞話把 T51 融便宜！
                    int NeedFor51() => Math.Min(195000, Math.Max(110000, Pct(ts.World, 51, 16) * Math.Min(ts.World.Towns[51].EconomyDev, ts.World.Towns[51].MilitaryDev) / 2 + 45000));
                    if (SchemeRules.State(ts.World, 3, 16) == 0 && ts.Gold < NeedFor51())
                    {
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int d = 0; d < 85 && ts.Gold < NeedFor51() && Pct(ts.World, 51, 16) > 10; d++)
                            {
                                if (CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0
                                    && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == 51) < 4)
                                {
                                    if (ts.SendTavernBadmouth(16, 51, 1, "5A中立期融化T51兼蓄款") > 0) continue;
                                }
                                ts.RestAtInn($"5A等金兼融T51({ts.Gold:N0}/{NeedFor51():N0}, T51={Pct(ts.World, 51, 16)}%)");
                            }
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    }
                    if (SchemeRules.State(ts.World, 3, 16) == 0 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                    {
                        for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽再宣F16搶T51");
                        ts.SendDiplomacyLetter(4, 16, 1, "5A和平離T50前再宣戰F16搶T51");
                    }
                    ts.DepartManual(true, "和平直飛巴鄰旁T51");
                    sail.SailToPort(51, mode, 15, "雅加達→巴鄰旁(T51)");
                    if (EmptyPct(ts.World, 51) > 0 && Pct(ts.World, 51, 3) == 0)
                        ts.SignContract(Math.Min(20, EmptyPct(ts.World, 51)), "巴鄰旁T51和平先搶空股");
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 12 && SchemeRules.State(ts.World, 3, 16) != 2 && ts.World.Forces[16].CapitalTownId != 98; d++)
                        {
                            if (Pct(ts.World, 51, 3) == 0 && EmptyPct(ts.World, 51) == 0 && CampaignCaribbean.CanPlanToday(ts, 51) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                            {
                                if (ts.SendTavernBadmouth(16, 51, 1, "巴鄰旁T51開空缺") > 0) continue;
                            }
                            ts.RestAtInn("巴鄰旁等對F16復戰生效");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    if (SchemeRules.State(ts.World, 3, 16) == 2 && Pct(ts.World, 51, 16) > 0)
                        CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 51, 16, reserveGold: 30000);
                    if (EmptyPct(ts.World, 51) > 0 && ts.Gold > 40000)
                        CampaignMed.BuyAllEmptySharesCheapest(ts, 51, reserveGold: 30000);
                    if (Pct(ts.World, 51, 16) is > 0 and <= 8)
                    {
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int d = 0; d < 4 && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == 51) < 2; d++)
                            {
                                if (CampaignCaribbean.CanPlanToday(ts, 51) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                    ts.SendTavernBadmouth(16, 51, 1, "5A清T51尾股");
                                else ts.RestAtInn("等窗清T51尾股");
                            }
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    }
                    LogM($"★5A 搶下巴鄰旁 T51！我={Pct(ts.World, 51, 3)}%/F16={Pct(ts.World, 51, 16)}% SEA={ts.World.Forces[3].SeaAreaInfluence[4]}");
                }
            }

            // ── 5B. 返麻六甲(T47)：立即寄 F16 停戰（與 10 天 4×3型獵鯊改船重疊！）→ 過 E263 → 4×3型便宜獵鯊於 T51！──
            if (ts.CurrentTown != 47)
            {
                ts.DepartManual(true, "5A完成返麻六甲開E263與獵鯊");
                sail.SailToPort(47, mode, 15, "→麻六甲(T47)");
            }
            if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2)
            {
                for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F16獵鯊停戰");
                ts.SwapCabinSlots(14, 15, "5B寄F16停戰換華梅");
                ts.SendDiplomacyLetter(3, 16, 3, "5B對F16停戰(與獵鯊改船10天重疊!)");
                ts.SwapCabinSlots(15, 14, "還原副官");
            }
            if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000 && EmptyPct(ts.World, 47) > 0)
                CampaignMed.BuyAllEmptySharesCheapest(ts, 47, reserveGold: 35000);
            // 若此時離 1,000 只差一點（如 T51 買滿後已有 950+），直接小補投 1 次就過千；絕不花 99 天搶第一！
            if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000)
            {
                // 優先由近到遠掃便宜中立空股港（T80阿鎮/T81吉阿丁/T82/T48/T49/T51/T84）
                foreach (int np in new[] { 80, 81, 82, 48, 49, 51, 84 })
                {
                    if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000) break;
                    if (EmptyPct(ts.World, np) <= 10) continue;
                    for (int d = 0; d < 35 && ts.Gold < 45000; d++) ts.RestAtInn($"等月結湊款買中立港T{np}衝SEA≥1000");
                    ts.DepartManual(true, $"赴中立港T{np}買空股衝SEA≥1000");
                    sail.SailToPort(np, mode, 25, $"→中立港T{np}({ts.World.TownStatics[np].Name})");
                    CampaignMed.BuyAllEmptySharesCheapest(ts, np, reserveGold: 15000);
                    LogM($"中立港 T{np} 補股完 SEA={ts.World.Forces[3].SeaAreaInfluence[4]}");
                }
                if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000)
                {
                    int bestSeaPort = SeaPorts.Where(p => Pct(ts.World, p, 3) >= 40 && (ts.World.Towns[p].TownFlags & 2) != 0)
                        .OrderByDescending(p => Pct(ts.World, p, 3) >= 95 ? 1 : 0)
                        .ThenBy(p => Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev))
                        .FirstOrDefault(47);
                    if (ts.CurrentTown != bestSeaPort)
                    {
                        ts.DepartManual(true, $"赴低開發滿股港T{bestSeaPort}補投過SEA1000");
                        sail.SailToPort(bestSeaPort, mode, 25, $"→T{bestSeaPort}");
                    }
                    CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 4, "東南亞", minTarget: 1000, ignoreRivals: true, maxRounds: 15);
                }
                if (ts.CurrentTown != 47)
                {
                    ts.DepartManual(true, "SEA已過千返麻六甲過E263");
                    sail.SailToPort(47, mode, 25, "→麻六甲(T47)");
                }
            }

            EnsureOfficerOnFlagship(ts, 25, "塞維上旗艦過E263/E105");
            EnsureOfficerOnFlagship(ts, 20, "阿爾上旗艦過E263/E105");
            for (int g = 0; g < 3 && !ts.Session.EventRecordState(263).Completed; g++)
                ts.VisitFacilityForEvent(5, $"麻六甲公會 E263 第{g + 1}次");
            if (!ts.Session.EventRecordState(263).Completed)
                throw new InvalidOperationException($"麻六甲未觸發 E263！(SEA={ts.World.Forces[3].SeaAreaInfluence[4]})");
            LogM("★★★5B 麻六甲 E263 完成！立即組獵鯊艦隊赴阿鎮 T80（開闊海域）一戰獵鯊！★★★");

            // 阿鎮 T80 外海為開闊大洋，旗艦 7 型 + 4×3型 + 曲射砲#1(base_range=98！遠超鯊魚衝撞距離，全艦僅需 ~105k，零枯等即刻出航！)
            for (int d = 0; d < 90 && ts.Gold < 120000; d++)
                ts.RestAtInn($"麻六甲等月結湊4×3型曲射獵鯊費({ts.Gold:N0}/120,000)");
            HuntSharkAtMalaccaAndAceh(ts, sail, mode, opt, huntPortId: 80);
            LogM($"★★★5B 阿鎮獵鯊成功！#4 幼魚持有={Held(ts, 4)}，金={ts.Gold:N0}★★★");

            // ── 5C. 和平期（rel16=0）香料群島巡航：探明全部 F16 港＋雅加達買 #168＋預發壞話開缺＋泗水 T84 換魚翅 #21 → 返麻六甲先拿 #178！──
            if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2)
                SendF16Truce(3, maxWaitDays: 14);

            var spiceTour = new List<int>();
            if (!Held(ts, 168) || (ts.World.Towns[50].TownFlags & 2) == 0) spiceTour.Add(50);
            if ((ts.World.Towns[51].TownFlags & 2) == 0 && Pct(ts.World, 51, 16) > 0) spiceTour.Add(51);
            spiceTour.Add(84);
            foreach (int sp in new[] { 83, 52, 53 }.Concat(AllF16Ports()))
                if (sp != 47 && !spiceTour.Contains(sp) && (Pct(ts.World, sp, 16) > 0 || (ts.World.Towns[sp].TownFlags & 2) == 0))
                    spiceTour.Add(sp);

            foreach (int sp in spiceTour)
            {
                if (ts.CurrentTown != sp)
                {
                    ts.DepartManual(true, $"5C和平巡航香料群島→T{sp}");
                    sail.SailToPort(sp, mode, 30, $"5C香料群島→T{sp}({ts.World.TownStatics[sp].Name})");
                }
                if (sp == 50 && !Held(ts, 168))
                    ts.BuyGuildItem(168, "神聖的香油#168");
                if (sp == 84 && Held(ts, 4) && CampaignNorthProof.CountCargo(ts, 21) < 1)
                {
                    if (Pct(ts.World, 84, 3) > 0 || EmptyPct(ts.World, 84) > 0)
                        TryBuySharkFinAtSurabaya();
                }
                if (ts.World.Forces[16].CapitalTownId != 98)
                {
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        var fullPorts = AllF16Ports()
                            .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) >= 92 && Pct(ts.World, p, 3) == 0)
                            .OrderBy(p => p == 84 ? 0 : 1)
                            .ThenByDescending(p => ts.World.Towns[p].EconomyDev + ts.World.Towns[p].MilitaryDev)
                            .ToList();
                        int sentHere = 0;
                        for (int d = 0; d < 5 && sentHere < 3 && fullPorts.Count > 0; d++)
                        {
                            bool sent = false;
                            foreach (int tgt in fullPorts)
                            {
                                int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                                if (inF < 3 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                {
                                    if (ts.SendTavernBadmouth(16, tgt, 1, $"5C和平預開缺→T{tgt}") > 0) { sent = true; sentHere++; break; }
                                }
                            }
                            if (sent) continue;
                            if (sentHere >= 1) break;
                            ts.RestAtInn($"T{ts.CurrentTown}等窗預開香料港缺口");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }
            }

            if (CampaignNorthProof.CountCargo(ts, 21) < 1 && !ts.Session.EventRecordState(264).Completed)
            {
                if (ts.CurrentTown != 84)
                {
                    ts.DepartManual(true, "5C返靠泗水T84買魚翅#21");
                    sail.SailToPort(84, mode, 30, "香料群島→泗水(T84)");
                }
                if (Pct(ts.World, 84, 3) == 0 && EmptyPct(ts.World, 84) == 0)
                {
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 20 && EmptyPct(ts.World, 84) == 0 && Pct(ts.World, 84, 16) > 0; d++)
                        {
                            if (CampaignCaribbean.CanPlanToday(ts, 84) && ts.Rules.Schemes.FreePlayerSlot() >= 0
                                && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == 84) < 3)
                            {
                                if (ts.SendTavernBadmouth(16, 84, 1, "泗水T84補壞話開缺") > 0) continue;
                            }
                            ts.RestAtInn("等泗水T84壞話開缺買魚翅");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }
                if (!TryBuySharkFinAtSurabaya())
                    throw new InvalidOperationException($"5C 泗水未買到魚翅 #21！(Eco={ts.World.Towns[84].EconomyDev}, Emp={EmptyPct(ts.World, 84)}, #4Held={Held(ts, 4)})");
            }

            if (ts.CurrentTown != 47)
            {
                ts.DepartManual(true, "5C載魚翅返麻六甲拿#178");
                sail.SailToPort(47, mode, 30, "泗水→麻六甲(T47)");
            }
            if (!ts.Session.EventRecordState(264).Completed)
                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");
            if (!Held(ts, 178))
            {
                ts.VisitFacilityForEvent(11, "麻六甲城門 E262 (#168)");
                ts.ClearDialogs();
                if (ts.Rules.Town.IsFacilityOpen(47, 9)) { ts.VisitFacilityForEvent(9, "麻六甲遺跡 14"); ts.ClearDialogs(); }
                if (!Held(ts, 178)) { ts.VisitFacilityForEvent(11, "麻六甲城門二訪 E266 (#178)"); ts.ClearDialogs(); }
            }
            if (!Held(ts, 178))
                throw new InvalidOperationException($"5C 麻六甲未取得 #178！(E264={ts.Session.EventRecordState(264).Completed}, E262={ts.Session.EventRecordState(262).Completed}, E266={ts.Session.EventRecordState(266).Completed})");
            LogM($"★★★5C 先取 #178 完成！！此刻現金={ts.Gold:N0} 估餘費={CalcF16BuyoutCost():N0} F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]★★★");

            if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 0)
            {
                // 趁和平期(rel16=0)先把所有 ≥90% 的香料群島 F16 港全面融到 <88%（杜絕開戰後撞 100% 攻城戰！）兼補齊軍費，再一波順時針清光！
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < 140 && ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 0; d++)
                    {
                        int t50p = Pct(ts.World, 50, 16);
                        int curCost = CalcF16BuyoutCost();
                        bool anyNearFull = AllF16Ports().Any(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) >= 92);
                        if (!anyNearFull && t50p == 0 && ts.Gold >= Math.Min(opt.F16WarChestCap, 370000)) break;
                        if (!anyNearFull && t50p == 0 && ts.Gold >= 260000 && curCost <= (ts.Gold - 40000) * 1.15) break;

                        var bts = AllF16Ports()
                            .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0 && (p == 50 ? Pct(ts.World, p, 16) > 0 : Pct(ts.World, p, 16) > 6))
                            .OrderBy(p => (p == 50 && Pct(ts.World, 50, 16) > 0 && Pct(ts.World, 50, 16) <= 20) ? 0
                                : Pct(ts.World, p, 16) >= 92 ? 1
                                : (p == 50) ? 2 : 3)
                            .ThenByDescending(p => Pct(ts.World, p, 16) * Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev)).ToList();
                        bool sent = false;
                        foreach (int bt in bts)
                        {
                            int maxS = Pct(ts.World, bt, 16) >= 92 ? 3 : (bt == 50 || bt == 51) ? 4 : 3;
                            if (ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == bt) < maxS
                                && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                            {
                                if (ts.SendTavernBadmouth(16, bt, 1, $"5D和平融化F16→T{bt}({Pct(ts.World, bt, 16)}%)") > 0) { sent = true; break; }
                            }
                        }
                        if (sent) continue;
                        ts.RestAtInn($"5D和平融化兼補款(滿港={anyNearFull} 估={curCost:N0} 金={ts.Gold:N0})");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            }
        }
        else if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) != 2)
        {
            foreach (int pId in new[] { 51, 84, 83, 52, 53, 50 })
            {
                if (pId == 50 && Held(ts, 168) && (ts.World.Towns[pId].TownFlags & 2) != 0) continue;
                if (pId != 50 && (ts.World.Towns[pId].TownFlags & 2) != 0) continue;
                ts.DepartManual(true, $"和平探港 T{pId}");
                sail.SailToPort(pId, mode, 30, $"和平探港→T{pId}({ts.World.TownStatics[pId].Name})");
                if (pId == 50 && !Held(ts, 168))
                    ts.BuyGuildItem(168, "神聖的香油#168");
            }
            if (!Held(ts, 168))
            {
                if (ts.CurrentTown != 50)
                {
                    ts.DepartManual(true, "赴雅加達買 #168");
                    sail.SailToPort(50, mode, 25, "→雅加達(T50)");
                }
                ts.BuyGuildItem(168, "神聖的香油#168");
            }
            for (int d = 0; d < 240 && ts.Gold < 320000; d++)
                ts.RestAtInn($"雅加達和平蓄閃電戰軍費({ts.Gold:N0}/320,000)");
            LogM($"和平探港完 #168={Held(ts, 168)} 估餘費={CalcF16BuyoutCost():N0} F16港={string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}");
        }

        // ════════════════════════════════════════════════════════════════════════
        // 4. 單波絕殺 F16：宣戰後掃描「全圖所有 F16 持股港」，逐港買斷至 F16=0%（徹底鎖死 AI 反買！）
        // ════════════════════════════════════════════════════════════════════════
        if (ts.World.Forces[16].CapitalTownId != 98)
        {
            int ShareCost(int pId) => (ts.World.Towns[pId].EconomyDev + ts.World.Towns[pId].MilitaryDev) / 4;
            int BestInvCost(int pId) => Math.Min(ts.World.Towns[pId].EconomyDev, ts.World.Towns[pId].MilitaryDev);

            void EnsureAtWarAndOpenGap(IEnumerable<int> targetPorts, int maxWaitDays)
            {
                var list = targetPorts.ToList();
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < maxWaitDays && ts.World.Forces[16].CapitalTownId != 98; d++)
                    {
                        var still100 = list.Where(p => Pct(ts.World, p, 16) >= 100 && (ts.World.Towns[p].TownFlags & 2) != 0).ToList();
                        if (still100.Count == 0 && SchemeRules.State(ts.World, 3, 16) == 2) break;
                        bool sent = false;
                        foreach (int tgt in still100)
                        {
                            int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                            if (inFlight < 2 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                            {
                                int s = ts.SendTavernBadmouth(16, tgt, 1, $"F16開缺壞話→T{tgt}");
                                if (s > 0) { sent = true; break; }
                            }
                        }
                        if (sent) continue;
                        ts.RestAtInn("等F16開缺/宣戰生效");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            }

            if (SchemeRules.State(ts.World, 3, 16) != 2)
            {
                if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                {
                    ts.DepartManual(true, "赴雅加達公會宣戰F16");
                    sail.SailToPort(50, mode, 25, "→雅加達(T50)");
                }
                for (int d = 0; d < 10 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                    ts.RestAtInn("等槽宣戰F16");
                ts.SendDiplomacyLetter(4, 16, 1, "單波總攻宣戰F16庫恩");
                if (opt.Round2 && ts.CurrentTown == 47 && AllF16Ports().All(p => p != 47))
                {
                    int firstSpice = AllF16Ports()
                        .OrderBy(p => Math.Abs(ts.World.TownStatics[47].SeaEntryX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.World.TownStatics[47].SeaEntryY - ts.World.TownStatics[p].SeaEntryY))
                        .First();
                    ts.DepartManual(true, $"5D麻六甲宣戰立刻閃電赴T{firstSpice}");
                    sail.SailToPort(firstSpice, mode, 30, $"5D麻六甲→T{firstSpice}({ts.World.TownStatics[firstSpice].Name})", maxRetreats: 3);
                    if (ts.IsInTownIdle() && SchemeRules.State(ts.World, 3, 16) != 2)
                        EnsureAtWarAndOpenGap(new[] { firstSpice }, maxWaitDays: 10);
                }
                else
                {
                    int capInit = ts.World.Forces[16].CapitalTownId;
                    var cheapGapTargets = AllF16Ports()
                        .Where(p => p != capInit)
                        .OrderBy(BestInvCost)
                        .Take(4)
                        .ToList();
                    if (cheapGapTargets.Count == 0) cheapGapTargets = AllF16Ports().Take(4).ToList();
                    EnsureAtWarAndOpenGap(cheapGapTargets, maxWaitDays: 14);
                }
                LogM($"宣戰 F16 生效！(rel16={SchemeRules.State(ts.World, 3, 16)}) F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");
            }

            // ★徹底買斷至 F16=0%（100% 我股，完全封死 F16 隔月 AI 異地反買！）
            // 關鍵：保留 ≥ 35,000 金週轉金給雙地方艦隊買貨，絕不可耗乾國庫導致 #63/#64 斷鏈停擺！
            void BuyOutF16Complete(int pId, int reserveGold = 35000)
            {
                if (ts.World.Forces[16].CapitalTownId == 98) return;
                if (Pct(ts.World, pId, 3) == 0 && EmptyPct(ts.World, pId) == 0)
                {
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 14 && EmptyPct(ts.World, pId) == 0 && Pct(ts.World, pId, 16) > 0; d++)
                        {
                            if (CampaignCaribbean.CanPlanToday(ts, pId) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                ts.SendTavernBadmouth(16, pId, 1, $"T{pId}無空股開缺");
                            ts.RestAtInn($"T{pId}等開缺");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }

                for (int round = 0; round < 16 && ts.World.Forces[16].CapitalTownId != 98; round++)
                {
                    int ep = Pct(ts.World, pId, 16);
                    int emp = EmptyPct(ts.World, pId);
                    if (ep <= 0 && (pId != 84 || Pct(ts.World, 84, 3) > 0)) break;

                    if (emp > 0 && Pct(ts.World, pId, 3) == 0 && ts.Gold > reserveGold + 3000)
                    {
                        int sc = Math.Max(100, ShareCost(pId));
                        int canBuy = Math.Min(emp, (int)((ts.Gold - reserveGold) / sc));
                        if (canBuy > 0)
                        {
                            ts.SignContract(Math.Min(canBuy, 20), $"T{pId}簽約買空股");
                            continue;
                        }
                    }

                    if (ep > 0 || (emp > 0 && Pct(ts.World, pId, 3) > 0 && ts.Gold > reserveGold + BestInvCost(pId) * 2))
                    {
                        int unit = Math.Max(100, BestInvCost(pId));
                        int avail = (int)Math.Max(0, ts.Gold - reserveGold);
                        int bags = Math.Min(20, avail / unit);
                        if (bags > 0)
                        {
                            bool ecoCheaper = ts.World.Towns[pId].EconomyDev <= ts.World.Towns[pId].MilitaryDev;
                            if (ecoCheaper) ts.InvestCommercial(bags, $"買斷F16(商) T{pId}");
                            else ts.InvestMilitary(bags, $"買斷F16(軍) T{pId}");
                            continue;
                        }
                        if (ep <= 0) break;
                        // 現金不夠買斷最後一點：留在港內等月結，期間順手射壞話壓大港＆絕殺本港！
                        int needGold = Math.Min(180000, Math.Max(unit * 2, ep * unit / 2 + reserveGold));
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int d = 0; d < 65 && ts.World.Forces[16].CapitalTownId != 98; d++)
                            {
                                int curEp = Pct(ts.World, pId, 16);
                                if (curEp <= 0 || ts.Gold >= needGold) break;
                                var badTargets = AllF16Ports()
                                    .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0)
                                    .OrderBy(p => p == pId ? 0 : 1)
                                    .ThenByDescending(p => Pct(ts.World, p, 16)).ToList();
                                bool sent = false;
                                foreach (int bt in badTargets)
                                {
                                    int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == bt);
                                    if (inFlight < 3 && CampaignCaribbean.CanPlanToday(ts, pId) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                    {
                                        int s = ts.SendTavernBadmouth(16, bt, 1, $"T{pId}等金兼壓T{bt}({Pct(ts.World, bt, 16)}%)");
                                        if (s > 0) { sent = true; break; }
                                    }
                                }
                                if (sent) continue;
                                ts.RestAtInn($"T{pId}等月結買斷F16({ts.Gold:N0}/{needGold:N0})");
                            }
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    }
                    else break;
                }
                if (pId == 84) TryBuySharkFinAtSurabaya();
            }

            bool TrySailAndClearPort(int pId)
            {
                if (ts.CurrentTown != pId)
                {
                    // 先確保目標港敵股 < 100%（或已開缺），避免靠近 100% 敵港觸發攻城戰
                    if (Pct(ts.World, pId, 16) >= 100 && (ts.World.Towns[pId].TownFlags & 2) != 0 && ts.IsInTownIdle())
                    {
                        EnsureAtWarAndOpenGap(new[] { pId }, maxWaitDays: 16);
                    }
                    if (ts.IsInTownIdle())
                    {
                        RepairIfNeeded($"清F16赴T{pId}前修船");
                        ts.DepartManual(true, $"清F16赴T{pId}");
                    }
                    sail.SailToPort(pId, mode, maxDays: 35, label: $"清 F16→T{pId}({ts.World.TownStatics[pId].Name})", maxRetreats: 3);
                    if (!ts.IsInTownIdle() || ts.CurrentTown != pId) return false;
                }
                RepairIfNeeded($"抵T{pId}修船");
                BuyOutF16Complete(pId, reserveGold: 40000);
                LogM($"清港 T{pId}({ts.World.TownStatics[pId].Name}) 完 | F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");
                return true;
            }

            // 主解散迴圈：掃描全圖所有 F16 持股港，由便宜到貴逐港買斷至 0%；
            // ★關鍵突破（根絕 600 天打地鼠！）：若開戰清完數港後現金見底 (<105k) 且仍有 ≥2 個大港 (>20%)，
            //   立刻對 F16 寄停戰信切回 rel16=0（凍結 SectionAttackSoutheastAsia，F16 絕對無法反買我方 100% 港！），
            //   和平蓄款 2 個月兼每日免費壞話削弱首都 T50，滿血第二波 20 天直接收光解散！！
            int f16Rounds = 0;
            int truceWavesUsed = 0;
            var skipUntil = new Dictionary<int, int>();
            while (ts.World.Forces[16].CapitalTownId != 98 && f16Rounds < 25)
            {
                f16Rounds++;
                var allEnemy = AllF16Ports();
                if (allEnemy.Count == 0) break;

                // 若現金低於 95k 且還有 ≥3 個 >25% 的大敵港：最多觸發 1 次停戰凍港（上限 70 天），絕不重複空等！
                var bigRem = allEnemy.Where(p => Pct(ts.World, p, 16) > 25).ToList();
                if (opt.Round2 && truceWavesUsed < 1 && SchemeRules.State(ts.World, 3, 16) == 2 && ts.Gold < 95000 && bigRem.Count >= 3)
                {
                    truceWavesUsed++;
                    // 先找最近的公會港（T50/T51/T47）寄停戰信
                    if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                    {
                        int guildPort = new[] { 51, 50, 47 }
                            .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) < 100)
                            .OrderBy(p => Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryY - ts.World.TownStatics[p].SeaEntryY))
                            .FirstOrDefault(47);
                        if (ts.CurrentTown != guildPort)
                        {
                            if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) ts.DepartManual(true, $"赴公會港T{guildPort}對F16停戰凍港");
                            sail.SailToPort(guildPort, mode, 30, $"停戰凍港→T{guildPort}");
                        }
                    }
                    if (ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5) && SchemeRules.State(ts.World, 3, 16) == 2)
                    {
                        for (int w = 0; w < 2 && SchemeRules.State(ts.World, 3, 16) == 2; w++)
                        {
                            for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F16停戰凍港");
                            ts.SwapCabinSlots(14, 15, "寄F16停戰換華梅");
                            ts.SendDiplomacyLetter(3, 16, 4, $"對F16停戰凍結我方已清港口(第{truceWavesUsed}波)");
                            ts.SwapCabinSlots(15, 14, "還原副官");
                            for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 16) == 2; d++)
                                ts.RestAtInn("等F16停戰凍結生效");
                        }
                        if (SchemeRules.State(ts.World, 3, 16) == 0)
                        {
                            int rechargeTarget = 210000;
                            LogM($"★F16停戰凍港成功！(rel16=0) 和平蓄款至 {rechargeTarget:N0} 兼免費壞話削殘港！F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");
                            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                            {
                                for (int d = 0; d < 70 && ts.Gold < rechargeTarget && ts.World.Forces[16].CapitalTownId != 98; d++)
                                {
                                    int c16 = ts.World.Forces[16].CapitalTownId;
                                    var bts = AllF16Ports()
                                        .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) > 5)
                                        .OrderBy(p => p == c16 ? 0 : 1)
                                        .ThenByDescending(p => Pct(ts.World, p, 16)).ToList();
                                    bool sent = false;
                                    foreach (int bt in bts)
                                    {
                                        int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == bt);
                                        if (inF < 3 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                        {
                                            int s = ts.SendTavernBadmouth(16, bt, 1, $"和平蓄款免費削F16→T{bt}({Pct(ts.World, bt, 16)}%)");
                                            if (s > 0) { sent = true; break; }
                                        }
                                    }
                                    if (sent) continue;
                                    ts.RestAtInn($"和平蓄款迎第二波總攻F16({ts.Gold:N0}/{rechargeTarget:N0})");
                                }
                            });
                            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                            if (ts.World.Forces[16].CapitalTownId == 98) break;
                            if (SchemeRules.State(ts.World, 3, 16) != 2)
                            {
                                for (int d = 0; d < 10 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽再宣戰F16");
                                ts.SendDiplomacyLetter(4, 16, 1, "第二波滿血再宣戰F16收官");
                                var reopen = AllF16Ports().Where(p => Pct(ts.World, p, 16) >= 100).OrderBy(BestInvCost).Take(4).ToList();
                                EnsureAtWarAndOpenGap(reopen, maxWaitDays: 14);
                            }
                            LogM($"★F16第二波滿血再開戰！F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");
                            skipUntil.Clear();
                            continue;
                        }
                    }
                }

                // 只有「真正昂貴的首都（單格投資 ≥ 1800，如未削的 T50 雅加達）」才留最後靠免費壞話融化；
                // 香料群島小首都（如 T53 安勃那/T52/T83）單價便宜，順路立刻買斷絕不繞遠路！
                int cap16 = ts.World.Forces[16].CapitalTownId;
                bool expensiveCap = cap16 < ts.World.Towns.Length && BestInvCost(cap16) >= 1800 && Pct(ts.World, cap16, 16) > 25;
                if (Pct(ts.World, ts.CurrentTown, 16) > 0 && (allEnemy.Count == 1 || !expensiveCap || ts.CurrentTown != cap16))
                {
                    BuyOutF16Complete(ts.CurrentTown, reserveGold: 40000);
                    if (ts.World.Forces[16].CapitalTownId == 98) break;
                }

                allEnemy = AllF16Ports();
                cap16 = ts.World.Forces[16].CapitalTownId;
                expensiveCap = cap16 < ts.World.Towns.Length && BestInvCost(cap16) >= 1800 && Pct(ts.World, cap16, 16) > 25;
                int DistFromCur(int p) => Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryX - ts.World.TownStatics[p].SeaEntryX)
                                          + Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryY - ts.World.TownStatics[p].SeaEntryY);
                // 絕不花 14 萬去買貴港(BestInvCost≥1800，如 T50 雅加達)的 ≤25% 殘股（免費壞話 2 封即清零！）
                bool WorthSailingBuy(int p) => BestInvCost(p) >= 1800 ? Pct(ts.World, p, 16) > 25 : Pct(ts.World, p, 16) > 12;
                // ★按「地理位置最近」順時針一氣掃光所有值得開船買斷的敵港（零折返！不放過旁邊的 T53！）；僅剩小殘股時原地壞話收光！
                var nextTarget = allEnemy
                    .Where(p => p != ts.CurrentTown && WorthSailingBuy(p) && (!skipUntil.TryGetValue(p, out int sr) || f16Rounds >= sr))
                    .OrderBy(p => (expensiveCap && p == cap16) ? 1 : 0)
                    .ThenBy(DistFromCur)
                    .FirstOrDefault(-1);

                // 若剩下小殘港但尚未探索（如 T93，無法射壞話），必須親自開船過去買斷！
                if (nextTarget < 0)
                    nextTarget = allEnemy.FirstOrDefault(p => p != ts.CurrentTown && (ts.World.Towns[p].TownFlags & 2) == 0, -1);

                // 若非首都只剩 ≤10% 但本港還有 >10%，就地清光！
                if (nextTarget < 0 && Pct(ts.World, ts.CurrentTown, 16) > 10)
                {
                    BuyOutF16Complete(ts.CurrentTown, reserveGold: 40000);
                    if (ts.World.Forces[16].CapitalTownId == 98) break;
                    continue;
                }

                if (nextTarget >= 0)
                {
                    // 啟航去清便宜港前，若首都 T50 還高（>20%）且今天有空槽，順手朝首都丟 1 封壞話免費削血（省 3~4 萬買斷費！）
                    if (ts.IsInTownIdle() && cap16 < 97 && cap16 != nextTarget && Pct(ts.World, cap16, 16) > 20
                        && (ts.World.Towns[cap16].TownFlags & 2) != 0
                        && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == cap16) < 2
                        && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            if (CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                ts.SendTavernBadmouth(16, cap16, 1, $"清外港順手削F16首都T{cap16}({Pct(ts.World, cap16, 16)}%)");
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    }
                    if (!TrySailAndClearPort(nextTarget))
                    {
                        skipUntil[nextTarget] = f16Rounds + 2;
                        if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                        {
                            int fb = SeaPorts.Where(p => p != nextTarget && Pct(ts.World, p, 16) < 100)
                                .OrderBy(p => Math.Abs(ts.Bot.PlayerFleet.PosX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.Bot.PlayerFleet.PosY - ts.World.TownStatics[p].SeaEntryY)).First();
                            sail.SailToPort(fb, mode, 30, $"T{nextTarget}封鎖改靠安全港→T{fb}");
                        }
                    }
                    else continue;
                }

                // 剩餘全為已探索的 ≤16% 殘港：原地連發壞話一次收光解散 F16！
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < 16 && ts.World.Forces[16].CapitalTownId != 98; d++)
                    {
                        if (Pct(ts.World, ts.CurrentTown, 16) > 0 && ts.Gold > 42000)
                            BuyOutF16Complete(ts.CurrentTown, reserveGold: 35000);
                        if (ts.World.Forces[16].CapitalTownId == 98) break;
                        var targets = AllF16Ports()
                            .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0)
                            .OrderByDescending(p => Pct(ts.World, p, 16)).ToList();
                        bool sentAny = false;
                        foreach (int tgt in targets)
                        {
                            int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                            int needSlots = Math.Clamp((Pct(ts.World, tgt, 16) + 2) / 3 + 1, 2, 4);
                            if (inFlight < needSlots && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                            {
                                int s = ts.SendTavernBadmouth(16, tgt, 1, $"絕殺F16港T{tgt}({Pct(ts.World, tgt, 16)}%)");
                                if (s > 0) { sentAny = true; break; }
                            }
                        }
                        if (sentAny) continue;
                        ts.RestAtInn("原地迎壞話徹底解散F16");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                LogM($"F16 第{f16Rounds}輪結算 | F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");
            }
            if (ts.World.Forces[16].CapitalTownId != 98)
                throw new InvalidOperationException($"F16 尚未解散！(cap={ts.World.Forces[16].CapitalTownId}, rem={string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))})");
            LogM("★★★庫恩商會 F16 正式解散！！★★★");
        }

        // ════════════════════════════════════════════════════════════════════════
        // 3. F16 已解散（全程和平零敵艦！）：先於當前非麻六甲港過 E112 → 返麻六甲 E263 → 5×7 型獵鯊 E105 → 泗水魚翅 → 麻六甲 E264/E262/E266(#178)＋領回大鷲像＋E113！
        // ════════════════════════════════════════════════════════════════════════
        ts.Phase = "東南亞第六證#152與東亞第七證#153";
        ts.Goal = "目標：F16解散後和平過 E263/獵鯊/#178/#185/#159 海搜第六證 #152，北上東亞解鎖 #179/#186/#160 海搜第七證 #153 返杭過 E54→E56 回標題！";
        // 若剛解散 F16 後東南亞勢力還差一點沒過第一（因為 T50 雅加達靠壞話融光沒買股）：
        // 絕不在昂貴港等跨月燒 75 天！直接買廉價空股中立港（T47 麻六甲 / T80 阿鎮 / T50 空股，1 天直加 +300~500 SEA！）
        if (!CampaignAfricaIndia.IsAreaFirst(ts, 4))
        {
            if (EmptyPct(ts.World, ts.CurrentTown) > 5)
                CampaignMed.BuyAllEmptySharesCheapest(ts, ts.CurrentTown, reserveGold: 35000);
            if (!CampaignAfricaIndia.IsAreaFirst(ts, 4))
            {
                // 直赴麻六甲(T47)買廉價空股（本就必須回 T47 過 E263！）
                if (ts.CurrentTown != 47)
                {
                    ts.DepartManual(true, "赴麻六甲買廉價空股衝SEA第一");
                    sail.SailToPort(47, mode, 30, "→麻六甲(T47)");
                }
                if (EmptyPct(ts.World, 47) > 0)
                    CampaignMed.BuyAllEmptySharesCheapest(ts, 47, reserveGold: 35000);
                if (!CampaignAfricaIndia.IsAreaFirst(ts, 4) && EmptyPct(ts.World, 80) > 10)
                {
                    ts.DepartManual(true, "順赴阿鎮T80買空股補SEA第一");
                    sail.SailToPort(80, mode, 15, "→阿鎮(T80)");
                    CampaignMed.BuyAllEmptySharesCheapest(ts, 80, reserveGold: 35000);
                }
            }
        }
        CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 4, "東南亞");

        if (ts.CurrentTown != 47 && SeaPorts.Contains(ts.CurrentTown))
        {
            ts.VisitFacilityForEvent(3, $"T{ts.CurrentTown}碼頭 E112");
            LogM($"T{ts.CurrentTown} E112={ts.Session.EventRecordState(112).Completed}");
        }
        if (!ts.Session.EventRecordState(112).Completed)
        {
            int e112Port = EmptyPct(ts.World, 80) > 0 ? 80 : 51;
            if (ts.CurrentTown != e112Port)
            {
                ts.DepartManual(true, $"赴T{e112Port}觸發E112");
                sail.SailToPort(e112Port, mode, 25, $"→T{e112Port}");
            }
            if (EmptyPct(ts.World, e112Port) > 0 && !CampaignAfricaIndia.IsAreaFirst(ts, 4))
                CampaignMed.BuyAllEmptySharesCheapest(ts, e112Port, reserveGold: 35000);
            CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 4, "東南亞", forceBoost: !CampaignAfricaIndia.IsAreaFirst(ts, 4));
            ts.VisitFacilityForEvent(3, $"T{e112Port}碼頭 E112");
        }
        if (ts.CurrentTown != 47)
        {
            ts.DepartManual(true, "返麻六甲領大鷲像過E113");
            sail.SailToPort(47, mode, 30, "→麻六甲(T47)");
        }
        if (!Held(ts, 178))
        {
            EnsureOfficerOnFlagship(ts, 25, "塞維上旗艦過E263/E105");
            EnsureOfficerOnFlagship(ts, 20, "阿爾上旗艦過E263/E105");
            for (int g = 0; g < 3 && !ts.Session.EventRecordState(263).Completed; g++)
                ts.VisitFacilityForEvent(5, $"麻六甲公會 E263 第{g + 1}次");
            if (!ts.Session.EventRecordState(263).Completed)
                throw new InvalidOperationException($"麻六甲未觸發 E263！(SEA={ts.World.Forces[3].SeaAreaInfluence[4]})");
            LogM("★★★麻六甲 E263 完成（SEA 已滿且無敵艦干擾！）立即組艦獵鯊！★★★");

            int sharkMinGold = opt.Round2 ? 135000 : 260000;
            for (int d = 0; d < 380 && ts.Gold < sharkMinGold; d++)
                ts.RestAtInn($"麻六甲等月結湊獵鯊砲艦費({ts.Gold:N0}/{sharkMinGold:N0})");
            HuntSharkAtMalaccaAndAceh(ts, sail, mode, opt, huntPortId: opt.Round2 ? 51 : 80);
            LogM($"★★★和平獵鯊擊沉！#4 幼魚持有={Held(ts, 4)}，赴泗水(我100%持股)換魚翅！★★★");

            if (CampaignNorthProof.CountCargo(ts, 21) < 1 && !ts.Session.EventRecordState(264).Completed)
            {
                if (ts.CurrentTown != 84)
                {
                    ts.DepartManual(true, "赴泗水T84交幼魚買魚翅#21");
                    sail.SailToPort(84, mode, 30, "→泗水(T84)");
                }
                if (!TryBuySharkFinAtSurabaya())
                    throw new InvalidOperationException($"泗水未買到魚翅 #21！(Eco={ts.World.Towns[84].EconomyDev}, #4Held={Held(ts, 4)})");
                ts.DepartManual(true, "載魚翅返麻六甲過E264/E262/E266/E113");
                sail.SailToPort(47, mode, 30, "→麻六甲(T47)");
            }

            if (!ts.Session.EventRecordState(264).Completed)
                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");
            if (!Held(ts, 178))
            {
                ts.VisitFacilityForEvent(11, "麻六甲城門 E262 (#168)");
                ts.ClearDialogs();
                if (ts.Rules.Town.IsFacilityOpen(47, 9))
                {
                    ts.VisitFacilityForEvent(9, "麻六甲遺跡 14");
                    ts.ClearDialogs();
                }
                if (!Held(ts, 178))
                {
                    ts.VisitFacilityForEvent(11, "麻六甲城門二訪 E266 (#178)");
                    ts.ClearDialogs();
                }
            }
            if (!Held(ts, 178))
                throw new InvalidOperationException($"麻六甲未取得 #178！(E264={ts.Session.EventRecordState(264).Completed}, E262={ts.Session.EventRecordState(262).Completed}, E266={ts.Session.EventRecordState(266).Completed})");
            LogM("★★★麻六甲取得 #178 古代王國的錢幣！★★★");
        }
        else
        {
            LogM("★★★已於 5C 提前取得 #178！直接領回大鷲像並過 E113 閃電北上收官！！★★★");
        }

        Retrieve27EscortAtMalacca();
        ts.VisitFacilityForEvent(3, "麻六甲碼頭 E113");
        if (!ts.Session.EventRecordState(113).Completed)
            throw new InvalidOperationException($"麻六甲未觸發 E113！(E112={ts.Session.EventRecordState(112).Completed})");
        LogM("★麻六甲 E113 完成！啟程赴關島 V20 (#185) → 馬尼拉 E114 (#159) → 海搜第六證 #152！");

        // 關島 V20 (E300 #185) → 馬尼拉(T49) 碼頭 E114(#159) + 廣場 E110/E141 → 海搜第六證 #152 (6/7)！
        ts.DepartManual(true, "離麻六甲→關島V20");
        sail.SailToVillage(20, mode, restIfAvailable: true, repairIfAvailable: false, maxDays: 60, label: "麻六甲→關島V20(E300 #185)");
        if (!Held(ts, 185)) throw new InvalidOperationException("關島 V20 未取得 #185！");
        LogM("★關島 V20 取得 #185！");

        sail.SailToPort(49, mode, 45, "關島V20→馬尼拉(T49)");
        ts.VisitFacilityForEvent(3, "馬尼拉碼頭 E114 (#159)");
        if (!Held(ts, 159)) throw new InvalidOperationException("馬尼拉碼頭未合出 #159！");
        if (!ts.Session.EventRecordState(141).Completed) ts.VisitFacilityForEvent(0, "馬尼拉廣場 E110");
        if (!ts.Session.EventRecordState(141).Completed) ts.VisitFacilityForEvent(0, "馬尼拉廣場 E141");
        LogM($"馬尼拉完成 #159={Held(ts, 159)} E141={ts.Session.EventRecordState(141).Completed}");

        ts.DepartManual(true, "離馬尼拉海搜第六證 #152");
        var leg152 = sail.SailToSearchItem(152, mode, 25, "海搜東南亞第六證 #152");
        if (!Held(ts, 152)) throw new InvalidOperationException("未取得第六證 #152！");
        LogM($"★★★第六證 #152 庫德利之衣入手！(6/7，耗{leg152.Ticks}刻)★★★");

        // ════════════════════════════════════════════════════════════════════════
        // 6. 東亞收官：大阪 E278/E180 → 杭州投空股 → 澳門 E279/280/281 → 大阪 E282/E277/遺跡E96 → V18 → 科爾夫 V22(#179) → 直返杭州 E108/E109 → 第七證 #153 → 杭州 E54→E56 回標題！
        // ════════════════════════════════════════════════════════════════════════
        ts.Phase = "東亞第七證#153與結局E56";
        ts.Goal = "目標：大阪澳門科爾夫鏈取得 #179、東亞第一過杭州 E108/E109 海搜第七證 #153，返杭觸發 E54→E56 回標題完賽！";

        sail.SailToPort(59, mode, 45, "#152→大阪(T59)");
        ts.DrinkInTavern("大阪酒館認識櫻子");
        ts.VisitFacilityForEvent(4, "大阪酒館 E278");
        if (!ts.Session.EventRecordState(278).Completed) ts.VisitFacilityForEvent(4, "大阪酒館再進 E278");
        ts.VisitFacilityForEvent(8, "大阪旅館 E180 (#116)");
        if (Held(ts, 116)) ts.SellGuildItem(116, "虎鯨像#116");
        if (EmptyPct(ts.World, 59) > 0 && !CampaignAfricaIndia.IsAreaFirst(ts, 5))
            CampaignMed.BuyAllEmptySharesCheapest(ts, 59, reserveGold: 20000);
        LogM($"大阪首訪完 E278={ts.Session.EventRecordState(278).Completed}");

        ts.DepartManual(true, "離大阪→杭州投股");
        sail.SailToPort(54, mode, 25, "大阪→杭州(T54)");
        if (EmptyPct(ts.World, 54) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 54, reserveGold: 20000);
        LogM($"杭州投資完 T54我股={Pct(ts.World, 54, 3)}%");

        ts.DepartManual(true, "離杭州→澳門E279-281");
        sail.SailToPort(56, mode, 25, "杭州→澳門(T56)");
        ts.VisitFacilityForEvent(4, "澳門酒館 E279");
        ts.VisitFacilityForEvent(3, "澳門碼頭 E280");
        ts.VisitFacilityForEvent(ts.Rules.Town.IsFacilityOpen(56, 6) ? 6 : 7, "澳門總督府 E281");
        if (EmptyPct(ts.World, 56) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 56, reserveGold: 15000);
        LogM($"澳門完成 E279={ts.Session.EventRecordState(279).Completed} E280={ts.Session.EventRecordState(280).Completed} E281={ts.Session.EventRecordState(281).Completed}");

        ts.DepartManual(true, "離澳門→大阪二訪");
        sail.SailToPort(59, mode, 35, "澳門→大阪(T59)");
        ts.VisitFacilityForEvent(4, "大阪酒館 E282");
        ts.VisitFacilityForEvent(11, "大阪城門 E277 (磁石)", opts =>
        {
            var mag = opts.FirstOrDefault(o => o.Text.Contains("磁") || o.Text.Contains("石"));
            return mag?.Index ?? opts[0].Index;
        });
        ts.ClearDialogs();
        if (!ts.Session.EventRecordState(96).Completed && ts.Rules.Town.IsFacilityOpen(59, 9))
        {
            ts.VisitFacilityForEvent(9, "大阪遺跡開旗標34(E96)");
            ts.ClearDialogs();
        }
        LogM($"大阪二訪完 E282={ts.Session.EventRecordState(282).Completed} E277={ts.Session.EventRecordState(277).Completed} E96={ts.Session.EventRecordState(96).Completed}");

        ts.DepartManual(true, "離大阪→北海道V18");
        sail.SailToVillage(18, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 35, label: "大阪→北海道V18");
        sail.SailToVillage(22, mode, restIfAvailable: true, repairIfAvailable: false, maxDays: 45, label: "V18→科爾夫V22(E305 #179)");
        if (!Held(ts, 179)) throw new InvalidOperationException("科爾夫 V22 未取得 #179！");
        LogM("★科爾夫 V22 取得 #179！滿補直航返杭州！");

        sail.SailToPort(54, mode, 45, "科爾夫V22→直返杭州(T54)");
        if (EmptyPct(ts.World, 54) > 0 && !CampaignAfricaIndia.IsAreaFirst(ts, 5))
            CampaignMed.BuyAllEmptySharesCheapest(ts, 54, reserveGold: 10000);
        if (!CampaignAfricaIndia.IsAreaFirst(ts, 5))
        {
            foreach (int eaPort in new[] { 55, 58, 57, 59, 85, 86 })
            {
                if (CampaignAfricaIndia.IsAreaFirst(ts, 5)) break;
                if (EmptyPct(ts.World, eaPort) < 8) continue;
                ts.DepartManual(true, $"赴東亞空股港T{eaPort}補東亞第一");
                sail.SailToPort(eaPort, mode, 25, $"→T{eaPort}({ts.World.TownStatics[eaPort].Name})");
                CampaignMed.BuyAllEmptySharesCheapest(ts, eaPort, reserveGold: 10000);
            }
            if (ts.CurrentTown != 54)
            {
                ts.DepartManual(true, "返杭州E108");
                sail.SailToPort(54, mode, 25, "→杭州(T54)");
            }
            CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 5, "東亞", maxRounds: 8);
        }
        ts.VisitFacilityForEvent(5, "杭州公會 E108 (#186)");
        ts.VisitFacilityForEvent(3, "杭州碼頭 E109 (#160)");
        if (!Held(ts, 160))
            throw new InvalidOperationException($"杭州未合出 #160！(E108={ts.Session.EventRecordState(108).Completed}, E109={ts.Session.EventRecordState(109).Completed}, EA={ts.World.Forces[3].SeaAreaInfluence[5]} vs F17={ts.World.Forces[17].SeaAreaInfluence[5]})");
        LogM("★杭州 E108/E109 完成！出海搜第七證 #153！");

        ts.DepartManual(true, "離杭州海搜第七證 #153");
        var leg153 = sail.SailToSearchItem(153, mode, 25, "海搜東亞第七證 #153");
        if (!Held(ts, 153)) throw new InvalidOperationException("未取得第七證 #153！");
        LogM($"★★★第七證 #153 竹藝品的組合說明圖入手！(7/7 齊全！！耗{leg153.Ticks}刻)★★★");

        sail.SailToPort(54, mode, 25, "#153→返杭州觸發結局E54/E56");
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen != ScreenId.TitleView && ts.IsInTownIdle())
        {
            ts.VisitFacilityForEvent(5, "杭州公會觸發結局掃描");
            ts.ClearDialogs();
        }

        bool all7 = Enumerable.Range(148, 7).All(id => Held(ts, id));
        bool e56 = ts.Session.EventRecordState(56).Completed;
        bool atTitle = ts.Session.Pending.Screen == ScreenId.TitleView;
        Console.WriteLine($"\n==========================================================");
        Console.WriteLine($"  ★★★ gem01 李華梅 A 版 全程標題完賽總結 ★★★");
        Console.WriteLine($"  完賽判定: all7={all7} E56={e56} AtTitle={atTitle}");
        Console.WriteLine($"  最終成績: D{ts.Day}+{ts.RemTick} (tick={ts.Tick}, n={ts.Ops})");
        Console.WriteLine($"  終點現金: {ts.Gold:N0}｜E42={ts.Session.EventRecordState(42).Completed} E44={ts.Session.EventRecordState(44).Completed}");
        Console.WriteLine($"==========================================================");
        return all7 && e56 && atTitle;
    }

    private static void HuntSharkAtMalaccaAndAceh(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt, int huntPortId = 80)
    {
        if (Held(ts, 4)) return;
        var std = ts.Rules.Shipyard.StandardShipChoices(ts.CurrentTown).ToList();
        // R2 使用 4×3型(13.4k/艘)+曲射砲#1(射程98!)：總造價僅 ~105k（比 7型省 115k 與 65 天等待），且遠距離曲射零傷磨死鯊魚！
        int sType = (opt.Round2 && std.Any(c => c.ShipTypeId == 3)) ? 3
            : std.Any(c => c.ShipTypeId == 7) ? 7
            : std.Any(c => c.ShipTypeId == 3) ? 3
            : std.OrderByDescending(c => c.Price).First().ShipTypeId;
        int buyCount = Math.Min(4, 5 - ts.Bot.PlayerShips.Count());
        CampaignCaribbeanPart2.BuyShipsAtCurrentPort(ts, sType, buyCount, $"麻六甲購{buyCount}艘{sType}型打鯊魚");

        ts.Submit(new EnterFacility(2), "獵鯊艦隊改砲室裝甲：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "修理"); ts.ClearDialogs(); }
        ts.Submit(new SelectShipyardMenu(3), "選改造");
        ts.ClearDialogs();
        var flagGunSlots = new List<int>();
        int chosenCannonId = 1;
        for (int k = 0; k < ts.Bot.PlayerShips.Count(); k++)
        {
            ts.Submit(new SelectShipSlot(k), $"選船槽{k}改砲室");
            ts.ClearDialogs();
            var rooms = ts.Session.Screen.Remodel!.Rooms;
            var targets = new List<int>();
            int wantGuns = 3;
            foreach (int candPos in new[] { 10, 17, 11, 16, 12, 18, 9, 13 })
            {
                if (targets.Count >= wantGuns) break;
                if (candPos < rooms.Count && (rooms[candPos] == 10 || rooms[candPos] == 9))
                    targets.Add(candPos);
            }
            if (k == 0) flagGunSlots.AddRange(targets);
            foreach (int pos in targets)
            {
                for (int tr = 0; tr < 8 && ts.Session.Screen.Remodel!.Rooms[pos] != 8; tr++)
                    ts.Submit(new RemodelAction(pos), $"船{k}槽{pos}→砲室");
            }
            if (k > 0)
            {
                if ((ts.Session.Screen.Remodel!.Hull & (1 << 2)) == 0)
                    ts.Submit(new RemodelAction(98), $"船{k}裝裝甲板");
            }
            var avail = ts.Session.Screen.Remodel!.Cannons.Select(c => c.CannonId).ToHashSet();
            int origCannon = ts.Session.Screen.Remodel!.CannonId;
            int remShips = Math.Max(0, ts.Bot.PlayerShips.Count() - 1 - k);
            long reserveForOthers = remShips * (opt.Round2 ? 9000L : 24000L) + 8000L;
            // 核心物理（battle_tables.json）：曲射砲 id=1 射程 98（加農 id=2/3 僅 70！），遠離鯊魚撞擊圈無傷連射且造價低 3 倍！
            int targetCannon = opt.Round2
                ? (avail.Contains(5) && ts.Gold - reserveForOthers > 45000 ? 5 : avail.Contains(1) ? 1 : origCannon)
                : (avail.Contains(3) && ts.Gold - reserveForOthers > 22000) ? 3
                : (avail.Contains(2) && ts.Gold - reserveForOthers > 16000) ? 2
                : avail.Contains(1) ? 1 : origCannon;
            if (ts.Session.Screen.Remodel!.CannonId != targetCannon && avail.Contains(targetCannon))
            {
                ts.Submit(new OpenCannonSelect(), $"船{k}開換砲選單");
                ts.Submit(new SelectCannon(targetCannon), $"船{k}換裝大砲id={targetCannon}");
                if (ts.Session.Screen.Remodel!.Cost > ts.Gold - reserveForOthers && targetCannon != origCannon)
                {
                    int fbCannon = (targetCannon == 3 && avail.Contains(2)) ? 2 : (avail.Contains(1) ? 1 : origCannon);
                    ts.Submit(new OpenCannonSelect(), $"船{k}超支降級大砲");
                    ts.Submit(new SelectCannon(fbCannon), $"船{k}改裝大砲id={fbCannon}");
                    if (ts.Session.Screen.Remodel!.Cost > ts.Gold - reserveForOthers)
                    {
                        ts.Submit(new OpenCannonSelect(), $"船{k}仍超支退回原砲");
                        ts.Submit(new SelectCannon(origCannon), $"船{k}還原大砲id={origCannon}");
                    }
                }
            }
            if (k == 0) chosenCannonId = ts.Session.Screen.Remodel!.CannonId;
            // 安全鎖：保留 ≥ 8,000 金供出港補給（杜絕餘額不足彈出 q961！）
            if (ts.Session.Screen.Remodel!.Cost > ts.Gold - 8000)
            {
                if (ts.Session.Screen.Remodel!.CannonId != origCannon)
                {
                    ts.Submit(new OpenCannonSelect(), $"船{k}總費超支退原砲");
                    ts.Submit(new SelectCannon(origCannon), $"船{k}還原大砲id={origCannon}");
                }
            }
            if (ts.Session.Screen.Remodel!.Cost > ts.Gold - 8000)
            {
                ts.Submit(new CancelRemodel(), $"船{k}現金不足取消本次改造(費={ts.Session.Screen.Remodel!.Cost},金={ts.Gold})");
                ts.ClearDialogs();
            }
            else
            {
                ts.Submit(new ConfirmRemodel(), $"確認改造船{k}");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "付款改造"); ts.ClearDialogs(); }
                if (ts.Session.Pending.Screen == ScreenId.DeckRemodelView)
                {
                    ts.Submit(new CancelRemodel(), $"船{k}改造失敗退出");
                    ts.ClearDialogs();
                }
            }
        }
        Console.WriteLine($"  [獵鯊艦隊整備] 艦數={ts.Bot.PlayerShips.Count()} 船型={sType} 旗艦砲室數={flagGunSlots.Count} 大砲id={chosenCannonId} 餘金={ts.Gold:N0}");
        ts.Submit(new SelectShipSlot(-1), "退改造");
        ts.ClearDialogs();
        ts.Submit(new SelectShipyardMenu(5), "離造船廠");
        ts.ClearDialogs();

        // 依砲擊(stat 6)由高到低挑僚艦艦長：確保 gunnerAb > 100 觸發射程 +2 且裝填加速（僚艦裝填比旗艦快 2 倍！）
        var caps = ts.Rules.Deck.CompanionPool()
            .Where(p => p != 3 && p != 15 && p != 22 && p != 25 && p != 20 && p != 18 && p != 24)
            .Where(p => ts.Rules.Shipyard.CaptainRefusalLine(p) == null)
            .OrderByDescending(p => ts.Rules.Ability.GetPersonStat(p, 6, 0, 0))
            .Take(buyCount).ToList();
        foreach (int p in caps) EnsureOfficerOnFlagship(ts, p, $"派P{p}上甲板任獵鯊艦長");
        ts.Submit(new EnterFacility(3), "派獵鯊艦長：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId is not (961 or 962), "碼頭補給");
            ts.ClearDialogs();
        }
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(1), "任命艦長");
        ts.ClearDialogs();
        for (int i = 0; i < caps.Count; i++)
        {
            ts.Submit(new SelectShipSlot(i), $"選僚艦{i}");
            ts.ClearDialogs();
            ts.Submit(new SelectPerson(caps[i]), $"任命P{caps[i]}");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退任命"); ts.ClearDialogs(); }
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();

        ts.Submit(new EnterFacility(4), "獵鯊募水手：進酒館");
        ts.ClearDialogs();
        ts.Submit(new SelectTavernMenu(1), "請全場");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認請全場"); ts.ClearDialogs(); }
        ts.Submit(new SelectTavernMenu(2), "募水手");
        ts.ClearDialogs();
        int initCrew = ts.Bot.PlayerShips.Sum(s => s.SailorCount);
        for (int day = 0; day < 8 && ts.Session.Pending.Kind == PendingKind.YesNo; day++)
        {
            bool cont = day == 0 || (initCrew + ts.Rules.Tavern.LastRecruited < 360);
            ts.Answer(cont, cont ? "續募獵鯊水手" : "足夠停募");
            ts.ClearDialogs();
            if (!cont) break;
        }
        if (ts.Session.Pending.Screen == ScreenId.CrewAllocView)
        {
            int availCrew = ts.Session.Screen.CrewAlloc!.Target;
            var ships = ts.Bot.PlayerShips.ToList();
            int rem = availCrew;
            for (int k = 0; k < ships.Count; k++)
            {
                int cap = ts.Rules.Ships.MaxCrewCapacity(ships[k]);
                int put = Math.Min(cap, rem / (ships.Count - k));
                ts.Submit(new AdjustCrewAlloc(k, put), $"獵鯊水手船{k}={put}");
                rem -= put;
            }
            ts.Submit(new ConfirmCrewAlloc(), "確認獵鯊配員");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
        }
        if (ts.Session.Pending.Screen == ScreenId.TavernMenu) { ts.Submit(new SelectTavernMenu(4), "離酒館"); ts.ClearDialogs(); }

        var sailCrew = ts.Rules.Deck.CompanionPool()
            .Where(p => p != 3 && p != 15 && p != 22 && p != 25 && p != 20 && !caps.Contains(p))
            .Where(p => ts.Rules.Deck.CheckPlace(p, ts.Rules.Deck.RoomTypeOf(0)).Ok)
            .Take(3).ToList();
        var seatedSailSlots = new List<int>();
        for (int i = 0; i < sailCrew.Count && i < 3; i++)
        {
            if (ts.World.FlagshipCabinPersonIds[i] == 236)
            {
                MainCampaign.SeatOfficer(ts, sailCrew[i], i, $"獵鯊暫派P{sailCrew[i]}進主帆位{i}");
                seatedSailSlots.Add(i);
            }
        }
        if (flagGunSlots.Count > 0 && ts.World.FlagshipCabinPersonIds[flagGunSlots[0]] == 236)
        {
            var gunner = ts.Rules.Deck.CompanionPool()
                .Where(p => p != 3 && p != 15 && p != 22 && p != 25 && p != 20 && !caps.Contains(p) && !sailCrew.Contains(p))
                .Where(p => ts.Rules.Deck.CheckPlace(p, ts.Rules.Deck.RoomTypeOf(flagGunSlots[0])).Ok)
                .OrderByDescending(p => ts.Rules.Ability.GetPersonStat(p, 6, 0, 0))
                .FirstOrDefault();
            if (gunner > 0)
            {
                MainCampaign.SeatOfficer(ts, gunner, flagGunSlots[0], $"獵鯊暫派P{gunner}進旗艦砲室");
                seatedSailSlots.Add(flagGunSlots[0]);
            }
        }
        ts.SupplyAtPier("獵鯊滿補");

        if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2)
        {
            for (int d = 0; d < 8 && SchemeRules.State(ts.World, 3, 16) == 2; d++)
                ts.RestAtInn("等F16停戰落地再出港獵鯊");
        }
        int targetHuntPort = (ts.World.Towns[huntPortId].TownFlags & 2) != 0 ? huntPortId : 80;
        ts.DepartManual(true, $"離麻六甲赴T{targetHuntPort}觸發鯊魚E105");
        sail.SailToPort(targetHuntPort, mode, 15, $"麻六甲→T{targetHuntPort}");

        int tries = 0;
        sail.FightSharkOnEncounter = true;
        try
        {
        while (!Held(ts, 4) && tries < 60)
        {
            tries++;
            if (ts.IsInTownIdle())
                ts.DepartManual(true, $"第{tries}次出T{targetHuntPort}試觸發鯊魚E105");
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen == ScreenId.NavalBattleView && ts.Session.Screen.NavalBattle?.Ships.Any(x => x.FleetId == 62) != true)
            {
                Console.WriteLine($"  [T{targetHuntPort}外海非鯊魚遭遇] 第 {tries} 次出港 D{ts.Day}+{ts.RemTick}，撤退避戰！");
                sail.RetreatFromNavalBattle(mode >= SailMode.LookaheadDeadzoneFullCrew);
            }
            if (ts.Session.Pending.Screen == ScreenId.NavalBattleView)
            {
                Console.WriteLine($"  [鯊魚 E105 觸發!!] 第 {tries} 次出港 D{ts.Day}+{ts.RemTick} 開打！");
                FightSharkAndAdopt(ts, sail);
                if (Held(ts, 4)) break;
                // 若該次未擊沉且受損或損船，先返麻六甲修船（且若少於 5 艘則補齊艦隊！）再戰確保 100% 擊殺！
                if (ts.Session.Pending.Screen == ScreenId.OceanSceneView && (ts.Bot.PlayerShips.Count() < 5 || ts.Bot.PlayerShips.Any(s => s.Durability < s.MaxDurability * 7 / 10)))
                {
                    sail.SailToPort(47, mode, 15, "獵鯊未克返麻六甲修船");
                    CampaignCaribbeanPart2.RepairAllAtShipyard(ts, "獵鯊重整修船");
                    int lost = Math.Max(0, 5 - ts.Bot.PlayerShips.Count());
                    if (lost > 0 && ts.Gold > 85000)
                    {
                        int curCnt = ts.Bot.PlayerShips.Count();
                        CampaignCaribbeanPart2.BuyShipsAtCurrentPort(ts, sType, lost, $"麻六甲補購{lost}艘{sType}型重整獵鯊");
                        ts.Submit(new EnterFacility(2), "補購船改砲室裝甲");
                        ts.ClearDialogs();
                        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "修理"); ts.ClearDialogs(); }
                        ts.Submit(new SelectShipyardMenu(3), "選改造");
                        ts.ClearDialogs();
                        for (int k = curCnt; k < ts.Bot.PlayerShips.Count(); k++)
                        {
                            ts.Submit(new SelectShipSlot(k), $"補船{k}改砲室");
                            ts.ClearDialogs();
                            var rm = ts.Session.Screen.Remodel!.Rooms;
                            int added = 0;
                            foreach (int cp in new[] { 10, 17, 11, 16, 12, 18 })
                            {
                                if (added >= 3) break;
                                if (cp < rm.Count && (rm[cp] == 10 || rm[cp] == 9))
                                {
                                    for (int tr = 0; tr < 8 && ts.Session.Screen.Remodel!.Rooms[cp] != 8; tr++)
                                        ts.Submit(new RemodelAction(cp), $"補船{k}槽{cp}→砲室");
                                    added++;
                                }
                            }
                            if ((ts.Session.Screen.Remodel!.Hull & (1 << 2)) == 0) ts.Submit(new RemodelAction(98), $"補船{k}裝甲板");
                            var av = ts.Session.Screen.Remodel!.Cannons.Select(c => c.CannonId).ToHashSet();
                            int origC = ts.Session.Screen.Remodel!.CannonId;
                            int tc = av.Contains(3) && ts.Gold > 30000 ? 3 : av.Contains(2) ? 2 : origC;
                            if (tc != origC)
                            {
                                ts.Submit(new OpenCannonSelect(), "換砲");
                                ts.Submit(new SelectCannon(tc), $"補船{k}裝大砲{tc}");
                                if (ts.Session.Screen.Remodel!.Cost > ts.Gold - 3000)
                                {
                                    ts.Submit(new OpenCannonSelect(), "超支退原砲");
                                    ts.Submit(new SelectCannon(origC), $"補船{k}還原大砲{origC}");
                                }
                            }
                            if (ts.Session.Screen.Remodel!.Cost > ts.Gold - 2000)
                            {
                                ts.Submit(new CancelRemodel(), "補船現金不足取消改造");
                                ts.ClearDialogs();
                            }
                            else
                            {
                                ts.Submit(new ConfirmRemodel(), "確認補船改造");
                                ts.ClearDialogs();
                                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "付款"); ts.ClearDialogs(); }
                                if (ts.Session.Pending.Screen == ScreenId.DeckRemodelView) { ts.Submit(new CancelRemodel(), "補船改造失敗退出"); ts.ClearDialogs(); }
                            }
                        }
                        ts.Submit(new SelectShipSlot(-1), "退改造"); ts.ClearDialogs();
                        ts.Submit(new SelectShipyardMenu(5), "離造船廠"); ts.ClearDialogs();
                        // 補任命艦長（直接從 CaptainSelectView 實際可選清單挑選，絕不指定不在視窗內的人物！）
                        var noCapIdx = ts.Bot.PlayerShips.Select((s, idx) => (s, idx)).Where(x => x.idx > 0 && x.s.CaptainPersonId == 236).Select(x => x.idx - 1).ToList();
                        if (noCapIdx.Count > 0)
                        {
                            ts.Submit(new EnterFacility(3), "補船任命艦長"); ts.ClearDialogs();
                            while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962) { ts.Answer(ts.Session.Pending.MsgId is not (961 or 962), "補給"); ts.ClearDialogs(); }
                            ts.Submit(new SelectPierMenu(1), "進船塢"); ts.ClearDialogs();
                            ts.Submit(new SelectDockMenu(1), "任命艦長"); ts.ClearDialogs();
                            foreach (int slotIdx in noCapIdx)
                            {
                                ts.Submit(new SelectShipSlot(slotIdx), $"選補船{slotIdx}"); ts.ClearDialogs();
                                if (ts.Session.Pending.Screen == ScreenId.CaptainSelectView && ts.Session.Screen.CaptainSelect?.Rows is { Count: > 0 } persons)
                                {
                                    var pick = persons.FirstOrDefault(p => p.PersonId is not (3 or 15 or 22 or 25 or 20 or 18 or 24) && ts.Rules.Shipyard.CaptainRefusalLine(p.PersonId) == null)
                                        ?? persons.FirstOrDefault(p => p.PersonId != 3 && ts.Rules.Shipyard.CaptainRefusalLine(p.PersonId) == null);
                                    if (pick != null) ts.Submit(new SelectPerson(pick.PersonId), $"任命P{pick.PersonId}");
                                    else ts.Submit(new SelectPerson(-1), "無合適人選取消");
                                    ts.ClearDialogs();
                                }
                            }
                            if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退任命"); ts.ClearDialogs(); }
                            ts.Submit(new SelectDockMenu(6), "退船塢"); ts.ClearDialogs();
                            ts.Submit(new SelectPierMenu(3), "離碼頭"); ts.ClearDialogs();
                        }
                    }
                    ts.SupplyAtPier("獵鯊重整滿補");
                    ts.DepartManual(true, $"修船完再赴T{targetHuntPort}獵鯊");
                    sail.SailToPort(targetHuntPort, mode, 15, $"麻六甲→T{targetHuntPort}");
                    continue;
                }
            }
            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView && !Held(ts, 4))
                sail.SailToPort(targetHuntPort, mode, 10, $"未觸發鯊魚返靠T{targetHuntPort}");
        }
        }
        finally { sail.FightSharkOnEncounter = false; }
        if (!Held(ts, 4))
            throw new InvalidOperationException($"嘗試 {tries} 次出港仍未取得 #4 幼魚！");

        if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
        {
            // 若激戰消耗過多糧水（續航 < 16 日），先靠最近的獵鯊港 T{targetHuntPort} 滿補再返麻六甲，徹底杜絕 CrewGoneMenu！
            if (ts.Rules.Pier.SailableDays() < 16)
            {
                sail.SailToPort(targetHuntPort, mode, 12, $"獵鯊勝先靠T{targetHuntPort}補糧水");
                ts.DepartManual(true, "補完帶幼魚#4返麻六甲(T47)");
            }
            sail.SailToPort(47, mode, 15, "帶幼魚#4返麻六甲(T47)整編");
        }
        else if (ts.CurrentTown != 47)
        {
            ts.DepartManual(true, "帶幼魚#4返麻六甲(T47)");
            sail.SailToPort(47, mode, 15, "阿鎮→麻六甲(T47)");
        }
        if (seatedSailSlots.Count > 0)
        {
            ts.Submit(new OpenDeck(), "獵鯊完開甲板撤主帆");
            ts.ClearDeckEvents();
            foreach (int slot in seatedSailSlots)
            {
                if (ts.World.FlagshipCabinPersonIds[slot] != 236)
                {
                    ts.Submit(new DeckOp(DeckOpKind.Slot, slot), $"拿起槽位{slot}");
                    ts.ClearDialogs();
                    ts.Submit(new DeckOp(DeckOpKind.Unassigned), "放回待命區");
                    ts.ClearDialogs();
                }
            }
            while (ts.Session.Pending.Screen is ScreenId.DeckPersonnelView or ScreenId.DeckView)
            {
                ts.Submit(new DeckOp(DeckOpKind.Leave), "離開甲板");
                ts.ClearDialogs();
            }
        }
        CampaignCaribbeanPart2.RemodelShipsRooms(ts, new[] { 0 }, flagGunSlots.Select(s => (s, 10)).ToArray(), "旗艦改回貨艙退款");

        ts.Submit(new EnterFacility(3), "賣獵鯊船前調水手：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId is not (961 or 962), "碼頭補給");
            ts.ClearDialogs();
        }
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(0), "船隻交換／水手分配");
        ts.ClearDialogs();
        ts.Submit(new OpenDockCrewAlloc(), "旗艦40餘船0");
        ts.ClearDialogs();
        int shipCnt = ts.Bot.PlayerShips.Count();
        for (int k = shipCnt - 1; k >= 0; k--)
            ts.Submit(new AdjustCrewAlloc(k, k == 0 ? 40 : 0), $"船{k}設{(k == 0 ? 40 : 0)}人");
        ts.Submit(new ConfirmCrewAlloc(), "確認40/0水手");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "解僱餘員"); ts.ClearDialogs(); }
        ts.Submit(new ConfirmDockShipSwap(), "確認");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();

        ts.Submit(new EnterFacility(2), "賣獵鯊僚艦回收現金：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(false, "不修即將賣出的獵鯊船"); ts.ClearDialogs(); }
        ts.Submit(new SelectShipyardMenu(1), "選賣船");
        ts.ClearDialogs();
        while (ts.Bot.PlayerShips.Count() > 1)
        {
            ts.Submit(new SelectShipSlot(0), "賣出獵鯊僚艦");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認賣船"); ts.ClearDialogs(); }
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退賣船"); ts.ClearDialogs(); }
        if (ts.Session.Pending.Screen == ScreenId.ShipyardMenu) { ts.Submit(new SelectShipyardMenu(5), "離造船廠"); ts.ClearDialogs(); }

        if (ts.Rules.Deck.CompanionPool().Contains(15)) MainCampaign.SeatOfficer(ts, 15, 8, "復位行久舵手");
        if (ts.Rules.Deck.CompanionPool().Contains(22)) MainCampaign.SeatOfficer(ts, 22, 19, "復位科魯羅主計");
        if (ts.Rules.Deck.CompanionPool().Contains(23)) MainCampaign.SeatOfficer(ts, 23, 15, "復位費南德副官");
        if (ts.Rules.Deck.CompanionPool().Contains(13)) MainCampaign.SeatOfficer(ts, 13, 3, "復位希恩瞭望");
        ts.SupplyAtPier("獵鯊完單艦滿補");
    }

    internal static void FightSharkAndAdopt(TapeSession ts, SailingEngine sail)
    {
        int around = 0;
        int lastCmd = -999;
        var sRules = ts.Rules.Sailing;
        for (int n = 0; n < 2400; n++)
        {
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.Menu && ts.Session.Pending.Screen == ScreenId.SeaChoiceMenu)
            {
                Console.WriteLine("  [鯊魚戰後選單 SeaChoiceMenu] 選擇 0：飼養！");
                ts.Submit(new ChooseMenuItem(0), "選「飼養」取得 #4 鯊魚的幼魚");
                ts.ClearDialogs();
                break;
            }
            if (ts.Session.Pending.Screen != ScreenId.NavalBattleView || Held(ts, 4)) break;
            var nb = ts.Session.Screen.NavalBattle;
            if (nb == null) break;
            var lead = nb.Ships.FirstOrDefault(x => x.FleetId == ts.World.PlayerFleetId && x.MobileSlot == 0);
            var shark = nb.Ships.FirstOrDefault(x => x.FleetId == 62);
            if (lead == null || shark == null) break;
            if (n % 4 == 0)
            {
                int dx = (int)Math.Round(shark.FineX - lead.FineX);
                int dy = (int)Math.Round(shark.FineY - lead.FineY);
                double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
                int bearing = sRules.Atan256(dx, dy);

                int flagCannon = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]].CannonId;
                bool longRange = flagCannon is 1 or 5;
                int optDist = longRange ? 72 : 54;
                int outerPull = longRange ? 84 : 64;
                int outerDirect = longRange ? 94 : 74;
                int innerPush = longRange ? 60 : 46;
                int panicDist = longRange ? 46 : 36;

                int fx = (int)Math.Round(lead.FineX);
                int fy = (int)Math.Round(lead.FineY);
                bool Blocked(int ang)
                {
                    foreach (int p in new[] { 18, 36, 54 })
                    {
                        int tx = fx + sRules.Dir(ang) * p / 256;
                        int ty = fy - sRules.Dir((ang + 64) & 255) * p / 256;
                        if (sRules.IsBlocked(tx * 128, ty * 128)) return true;
                    }
                    return false;
                }

                // 初始或低速時挑風速較快的繞行方向，避免頂風龜速被鯊魚追咬！
                if (around == 0)
                {
                    int spdPos = sail.EstimateBattleSpeed((bearing + 64) & 255, true);
                    int spdNeg = sail.EstimateBattleSpeed((bearing - 64) & 255, true);
                    around = spdPos >= spdNeg ? 1 : -1;
                }

                int h;
                if (dist > outerDirect) h = bearing;
                else if (dist > outerPull) h = (bearing + around * 28) & 255;
                else if (dist < panicDist)
                {
                    // 緊急拉開：在正背離 ±32 範圍內選風速最快且無岸的方向全速逃離鯊魚撞擊圈！
                    int bestAway = (bearing + 128) & 255;
                    int bestSpd = -1;
                    for (int off = -32; off <= 32; off += 8)
                    {
                        int cand = (bearing + 128 + off) & 255;
                        if (Blocked(cand)) continue;
                        int spd = sail.EstimateBattleSpeed(cand, true);
                        if (spd > bestSpd) { bestSpd = spd; bestAway = cand; }
                    }
                    h = bestAway;
                }
                else if (dist < innerPush) h = (bearing + around * 112) & 255;
                else h = (bearing + around * (int)Math.Clamp(64 - 1.4 * (dist - optDist), 44, 102)) & 255;

                if (Blocked(h))
                {
                    int bestH = h;
                    int bestScore = int.MinValue;
                    for (int cand = 0; cand < 256; cand += 16)
                    {
                        if (Blocked(cand)) continue;
                        int away = Math.Abs(SailingEngine.SignedAngle(cand - bearing));
                        int spdBonus = sail.EstimateBattleSpeed(cand, true) / 16;
                        int score;
                        if (dist > outerPull)
                            score = 220 - away + spdBonus;
                        else if (dist < innerPush)
                            score = away * 2 + spdBonus;
                        else
                            score = ((away >= 36 && away <= 94) ? 100 : 0) + (128 - Math.Abs(away - 64)) + spdBonus;
                        if (score > bestScore) { bestScore = score; bestH = cand; }
                    }
                    h = bestH;
                    around = SailingEngine.SignedAngle(h - bearing) >= 0 ? 1 : -1;
                }

                if (sRules.IsHalfSail) ts.Submit(new ToggleHalfSail(false), "獵鯊全開帆", sea: true);
                if (lastCmd == -999 || Math.Abs(SailingEngine.SignedAngle(h - lastCmd)) > 6)
                {
                    int wx = (int)Math.Round(30 * Math.Sin(h * Math.PI / 128.0));
                    int wy = -(int)Math.Round(30 * Math.Cos(h * Math.PI / 128.0));
                    ts.Submit(new SteerWheel(wx, wy), $"獵鯊繞射 h={h} d={dist:F0} sharkHP={shark.Durability}", sea: true);
                    lastCmd = sRules.Atan256(wx, wy);
                }
                // 關鍵加速：海戰中同步執行 TurnSail 最佳帆角調帆，船速翻倍，徹底甩開鯊魚撞擊！
                sail.TrimBattleSails(lead.Heading, allowDeadzone: true);
                if (n % 60 == 0)
                {
                    var hps = string.Join('/', nb.Ships.Where(x => x.FleetId == ts.World.PlayerFleetId).OrderBy(x => x.MobileSlot).Select(x => x.Durability));
                    Console.WriteLine($"    [鯊魚戰] step={n} D{ts.Day}+{ts.RemTick} sharkHP={shark.Durability} myHPs=[{hps}] dist={dist:F0}");
                }
            }
            ts.SeaStep(1, "獵鯊砲戰步");
        }
        if (ts.Session.Pending.Kind == PendingKind.Menu && ts.Session.Pending.Screen == ScreenId.SeaChoiceMenu)
        {
            Console.WriteLine("  [鯊魚戰後選單 SeaChoiceMenu] 選擇 0：飼養！");
            ts.Submit(new ChooseMenuItem(0), "選「飼養」取得 #4 鯊魚的幼魚");
            ts.ClearDialogs();
        }
        ts.ClearDialogs();
    }

    public static void EnsureOfficerOnFlagship(TapeSession ts, int personId, string doing)
    {
        if (Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)personId) >= 0) return;
        if (!ts.Rules.Deck.CompanionPool().Contains(personId)) return;
        int freeSlot = Enumerable.Range(0, 31).FirstOrDefault(k =>
            ts.World.FlagshipCabinPersonIds[k] == 236
            && ts.Rules.Deck.RoomTypeOf(k) < 21
            && ts.Rules.Deck.RoomTypeOf(k) is not (0 or 7 or 9 or 10)
            && ts.Rules.Deck.CheckPlace(personId, ts.Rules.Deck.RoomTypeOf(k)).Ok, -1);
        if (freeSlot < 0)
        {
            int[] keep = { 3, 15, 22, 23, 25, 20, 21, 13 };
            freeSlot = Enumerable.Range(0, 31).FirstOrDefault(k =>
                ts.World.FlagshipCabinPersonIds[k] != 236
                && !keep.Contains(ts.World.FlagshipCabinPersonIds[k])
                && ts.Rules.Deck.RoomTypeOf(k) < 21
                && ts.Rules.Deck.RoomTypeOf(k) is not (0 or 7 or 9 or 10)
                && ts.Rules.Deck.CheckPlace(personId, ts.Rules.Deck.RoomTypeOf(k)).Ok, -1);
        }
        if (freeSlot >= 0)
            MainCampaign.SeatOfficer(ts, personId, freeSlot, doing);
    }

    private static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
    private static int EmptyPct(World w, int town) => Math.Max(0, 100 - w.Towns[town].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent));
    private static bool Held(TapeSession ts, int id) => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0;
}
