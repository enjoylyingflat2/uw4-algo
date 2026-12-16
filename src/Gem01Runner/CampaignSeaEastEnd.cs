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
            string PfStat(int fid)
            {
                bool act = ts.Rules.Proxy.IsActive(fid);
                int sc = ts.World.Fleets[fid].ShipInstanceIds.Count(id => id != 208);
                var rec = ts.World.ProxyFleetRecords[fid - 63];
                return $"#{fid}:{(act ? $"T{ts.World.Fleets[fid].CurrentTownId}/s{sc}/n{(rec.PrevRevenue - rec.PrevExpense - rec.PrevCarryoverLoss) / 1000}k" : "OFF")}";
            }
            Console.WriteLine($"[Seg5] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} 證={pCnt}/7 SEA={ts.World.Forces[3].SeaAreaInfluence[4]} EA={ts.World.Forces[3].SeaAreaInfluence[5]} F16(cap={ts.World.Forces[16].CapitalTownId},rel={SchemeRules.State(ts.World, 3, 16)}) [{PfStat(63)} {PfStat(64)}{(ts.Rules.Proxy.IsActive(65) ? " " + PfStat(65) : "")}]");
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
                int total = ts.Session.Screen.CrewAlloc?.Target ?? fleetShips.Sum(s => s.SailorCount);
                int maxFlag = ts.Rules.Ships.MaxCrewCapacity(fleetShips[0]);
                int maxEsc = fleetShips.Count > 1 ? ts.Rules.Ships.MaxCrewCapacity(fleetShips[1]) : 10;
                int put1 = Math.Min(maxEsc, Math.Min(10, Math.Max(0, total - 20)));
                int put0 = Math.Min(maxFlag, Math.Max(0, total - put1));
                // 必先全部歸零（避免任何瞬間總和超過 CrewAlloc.Target 被拒絕），再依序設槽 0 與槽 1！
                for (int k = fleetShips.Count - 1; k >= 0; k--)
                    ts.Submit(new AdjustCrewAlloc(k, 0), $"領回歸零槽{k}");
                ts.Submit(new AdjustCrewAlloc(0, put0), $"旗艦留{put0}水手");
                if (fleetShips.Count > 1) ts.Submit(new AdjustCrewAlloc(1, put1), $"27型設{put1}人");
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
            if (!ts.Bot.PlayerShips.Any(s => s.Durability < s.MaxDurability * 7 / 10)) return;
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
        bool f16First = opt.Round2 && opt.F16First && (ts.Gold >= 450000 || (ts.Gold >= 210000 && ts.Rules.Proxy.IsActive(65)));

        // ════════════════════════════════════════════════════════════════════════
        // 1. 動態資金雙軌制（P0-2）：
        //    - 富豪軌（f16First=true，現金≥550k 或 ≥480k+三隊）：保留大鷲像→探港→一波直滅F16→無敵艦和平曲射獵鯊→#178（最快 257 天）
        //    - 精省軌（f16First=false，現金偏緊）：bot02/5A-5D 路線→先破千 E263→和平獵鯊→泗水1股魚翅→先拿 #178 (+50k+蓄款)→一波清 F16
        // ════════════════════════════════════════════════════════════════════════
        ts.Phase = f16First ? "東南亞富豪閃電滅F16與#178" : "東南亞先取#178與單波絕殺F16";
        ts.Goal = f16First
            ? "目標：保留大鷲像和平探港開缺 → 百萬現金一波閃電解散 F16 → 和平無敵艦曲射獵鯊取 #4 → 泗水魚翅返麻六甲取 #178"
            : "目標：先取 T50/T51 破千開 E263 → 和平 4×3 型獵鯊取 #4 → 香料群島開港換魚翅返麻六甲拿 #178 → 帶 40 萬+現金一波解散 F16";
        EnsureOfficerOnFlagship(ts, 25, "塞維上旗艦過E263/E105");
        EnsureOfficerOnFlagship(ts, 20, "阿爾上旗艦過E263/E105");

        // ★Wave 8f（依據 Uw4.Core TownShareRules.cs:309）：買斷敵港必先吃光空股(emp)才擠敵股(ep)！
        // 因此我股=0%且敵股≤35%的港（將由壞話免費融光）買斷費計 0；其餘要開船買斷的港須精算 (ep + emp) 真實全額，絕不被假低價騙去過早開戰！
        int CalcF16BuyoutCost() => AllF16Ports().Sum(p =>
        {
            int ep = Pct(ts.World, p, 16);
            int emp = EmptyPct(ts.World, p);
            int our = Pct(ts.World, p, 3);
            if (our == 0 && ep <= 35 && (ts.World.Towns[p].TownFlags & 2) != 0) return 0;
            int invUnit = Math.Max(1, Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev) / 2);
            int shareUnit = Math.Max(1, (ts.World.Towns[p].EconomyDev + ts.World.Towns[p].MilitaryDev) / 4);
            if (our == 0)
            {
                int signBags = Math.Min(20, Math.Max(1, emp));
                int restBags = Math.Max(0, (ep + emp) - signBags);
                return signBags * shareUnit + restBags * invUnit;
            }
            return (ep + emp) * invUnit;
        });

        void SendF16Truce(int count, int maxWaitDays)
        {
            if (ts.World.Forces[16].CapitalTownId == 98 || SchemeRules.State(ts.World, 3, 16) != 2) return;
            if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5)) return;
            for (int d = 0; d < 32 && ts.Gold < count * 1000 + 500; d++) ts.RestAtInn("等月結湊停戰信郵資");
            if (ts.Gold < 1500) return;
            for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F16停戰");
            ts.SwapCabinSlots(14, 15, "寄F16停戰換華梅");
            ts.SendDiplomacyLetter(3, 16, Math.Min(count, (int)(ts.Gold / 1000)), $"對F16寄{count}封停戰");
            ts.SwapCabinSlots(15, 14, "還原副官");
            for (int d = 0; d < maxWaitDays && SchemeRules.State(ts.World, 3, 16) == 2 && ts.World.Forces[16].CapitalTownId != 98; d++)
                ts.RestAtInn("等F16停戰生效");
        }

        if (opt.Round2 && !f16First)
        {
            // ── 5A（雙計費閃電破千 + 和平停戰重疊）：
            //    先在和平期買 T47 空股並赴 T50(雅加達) 買 #168；若 SEA < 1,000 且 F16 尚存，
            //    直接就地宣戰吃 T50 → T51 → T83/T84（每一元投資同時推高 SEA 破千＋永久削半 F16 總買斷費，0 跨月等待！），
            //    達 SEA ≥ 1,000 立刻寄 4 封停戰信（航行回麻六甲與停戰送達重疊 = 0 浪費天！）切回和平獵鯊！
            //    並保留中立空股＋單日全額投資防呆，確保任何極端種子 100% 穩過 E263！──
            double SeaCostPerInfl(int p)
            {
                int pct = Pct(ts.World, p, 3);
                if (pct <= 0) return 1e9;
                int band = Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev) / 1000 + 1;
                return (pct >= 100 ? 10.0 : 20.0) * band * 2000.0 / pct;
            }

            if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000 && EmptyPct(ts.World, 47) > 0)
                CampaignMed.BuyAllEmptySharesCheapest(ts, 47, reserveGold: 48000);

            bool megaPeace5A = opt.Peace5A;
            if (!megaPeace5A && ts.World.Forces[3].SeaAreaInfluence[4] < 1000 && ts.World.Forces[16].CapitalTownId != 98)
            {
                // 若現金極低 (<75k) 才於麻六甲等月結；有 ≥75k 立刻直航 T51→T50，讓航行與下一次月結重疊，徹底消滅雙重空等 30 天！
                for (int d = 0; d < 32 && ts.Gold < 75000; d++)
                    ts.RestAtInn($"麻六甲等月結湊5A首波軍費({ts.Gold:N0}/75,000)");

                // 順路先在和平期探開 T51(巴鄰旁，就在麻六甲→雅加達直線航道上，0 額外繞路！) 並預開缺防戰時攻城戰！
                if ((ts.World.Towns[51].TownFlags & 2) == 0 && Pct(ts.World, 51, 16) > 0)
                {
                    ts.DepartManual(true, "5A和平順路探開巴鄰旁T51");
                    sail.SailToPort(51, mode, 20, "5A和平→巴鄰旁(T51)");
                    if (EmptyPct(ts.World, 51) > 0 && ts.Gold > 140000)
                        CampaignMed.BuyAllEmptySharesCheapest(ts, 51, reserveGold: 130000);
                }

                // 和平赴 T50(雅加達) 零阻礙買 #168
                if (ts.CurrentTown != 50)
                {
                    ts.DepartManual(true, "5A和平赴雅加達T50買#168並破SEA1000");
                    sail.SailToPort(50, mode, 25, "5A→雅加達(T50)");
                }
                if (!Held(ts, 168))
                    ts.BuyGuildItem(168, "神聖的香油#168");
                if (EmptyPct(ts.World, 50) > 0 && ts.Gold > 55000)
                    CampaignMed.BuyAllEmptySharesCheapest(ts, 50, reserveGold: 48000);

                // ★Wave 9f+12：若抵 T50 時現金尚不足 130k，最多等 1 次月結（≤32天）湊足 T50 軍費立刻開戰吃 T50+T51！
                if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000 && ts.World.Forces[16].CapitalTownId != 98 && ts.Gold < 130000)
                {
                    for (int d = 0; d < 32 && ts.Gold < 130000; d++)
                        ts.RestAtInn($"5A雅加達等雙隊月結湊款吃T50+T51({ts.Gold:N0}/130,000)");
                }
                if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000 && ts.World.Forces[16].CapitalTownId != 98 && ts.Gold >= 115000)
                {
                    // 趁宣戰前先對 100% 滿股的 T51 預發 2 封壞話，確保拿下 T50 後北上 T51 絕不觸發攻城戰！
                    if ((ts.World.Towns[51].TownFlags & 2) != 0 && Pct(ts.World, 51, 16) >= 95 && Pct(ts.World, 51, 3) == 0)
                    {
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int k = 0; k < 2 && CampaignCaribbean.CanPlanToday(ts, 50) && ts.Rules.Schemes.FreePlayerSlot() >= 0; k++)
                                ts.SendTavernBadmouth(16, 51, 1, "5A宣戰前預開T51缺口防攻城戰");
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    }
                    if (SchemeRules.State(ts.World, 3, 16) != 2 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                    {
                        for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽宣戰F16(5A)");
                        ts.SendDiplomacyLetter(4, 16, 1, "5A對F16宣戰吃西側港衝SEA≥1000");
                        for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 16) != 2 && ts.World.Forces[16].CapitalTownId != 98; d++)
                            ts.RestAtInn("等5A對F16宣戰生效");
                    }
                    if (SchemeRules.State(ts.World, 3, 16) == 2 && Pct(ts.World, 50, 16) > 0)
                    {
                        CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 50, 16, reserveGold: 35000);
                        LogM($"5A 搶下雅加達 T50 完！SEA={ts.World.Forces[3].SeaAreaInfluence[4]} F16(T50)={Pct(ts.World, 50, 16)}%");
                    }

                    // 若 SEA 仍 < 1000，僅順路吃西側近鄰 T51/T47/T84（絕不在 5A 跨海 79 天遠征 T52/T53！SEA≥750 時回麻六甲/阿鎮買廉價空股 4 天即破千！）
                    foreach (int fp in new[] { 51, 47, 84 })
                    {
                        if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000 || ts.World.Forces[16].CapitalTownId == 98) break;
                        if (fp == 84 && ts.World.Forces[3].SeaAreaInfluence[4] >= 800) break;
                        if (Pct(ts.World, fp, 16) <= 10 && EmptyPct(ts.World, fp) <= 15) continue;
                        // 未探索且敵股 100% 時不可戰時硬闖（無法發壞話開缺），跳過改由和平/保底處理
                        if ((ts.World.Towns[fp].TownFlags & 2) == 0 && Pct(ts.World, fp, 16) >= 100) continue;
                        if (ts.Gold < 80000)
                        {
                            // 36 天確保完整跨過任何 31 天月結，同時並發對 T{fp} 射壞話保持 <100%（避免等完月結 T51 又漲回 100% 錯失 500 SEA 浪費 200 天！）
                            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                            {
                                for (int d = 0; d < 36 && ts.Gold < 95000 && ts.World.Forces[16].CapitalTownId != 98; d++)
                                {
                                    if ((ts.World.Towns[fp].TownFlags & 2) != 0 && Pct(ts.World, fp, 16) >= 92 && ts.Gold > 40000)
                                    {
                                        int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == fp);
                                        if (inF < 2 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                        {
                                            if (ts.SendTavernBadmouth(16, fp, 1, $"5A等金兼維持T{fp}缺口") > 0) continue;
                                        }
                                    }
                                    ts.RestAtInn($"5A等月結湊款吃T{fp}破SEA1000({ts.Gold:N0})");
                                }
                            });
                            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                            if (ts.Gold < 60000) break;
                        }
                        if (ts.IsInTownIdle() && SchemeRules.State(ts.World, 3, 16) == 2
                            && Pct(ts.World, fp, 16) >= 100 && (ts.World.Towns[fp].TownFlags & 2) != 0)
                        {
                            int maxCrack = fp == 51 ? 22 : 14;
                            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                            {
                                for (int d = 0; d < maxCrack && Pct(ts.World, fp, 16) >= 100 && ts.World.Forces[16].CapitalTownId != 98; d++)
                                {
                                    int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == fp);
                                    if (inF < 3 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                    {
                                        if (ts.SendTavernBadmouth(16, fp, 1, $"5A開T{fp}缺口防攻城戰") > 0) continue;
                                    }
                                    ts.RestAtInn($"5A等T{fp}開缺");
                                }
                            });
                            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                            if (Pct(ts.World, fp, 16) >= 100) continue;
                        }
                        int prevSafePort = ts.CurrentTown;
                        if (ts.CurrentTown != fp)
                        {
                            ts.DepartManual(true, $"5A順吃F16港T{fp}衝SEA≥1000");
                            var legFp = sail.SailToPort(fp, mode, 25, $"5A→T{fp}({ts.World.TownStatics[fp].Name})", maxRetreats: 3);
                            if (legFp.AbortedByBlockade)
                            {
                                // 遇封鎖改返剛離開的安全港（如 T50 雅加達，有公會可直接寄停戰！），絕不穿過敵封鎖區硬闖 T47！
                                int retreatPort = Pct(ts.World, prevSafePort, 16) < 100 ? prevSafePort : 50;
                                sail.SailToPort(retreatPort, mode, 25, $"5A T{fp}封鎖改返安全港T{retreatPort}");
                                break;
                            }
                        }
                        if (ts.CurrentTown == fp)
                        {
                            if (SchemeRules.State(ts.World, 3, 16) == 2 && Pct(ts.World, fp, 16) > 0)
                                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, fp, 16, reserveGold: 35000);
                            else if (EmptyPct(ts.World, fp) > 0)
                                CampaignMed.BuyAllEmptySharesCheapest(ts, fp, reserveGold: 35000);
                            LogM($"5A 搶下 T{fp} 完！SEA={ts.World.Forces[3].SeaAreaInfluence[4]} F16(T{fp})={Pct(ts.World, fp, 16)}%");
                            // ★Wave 12Q：若在 T51 巴鄰旁買到一半缺金 (<1000 SEA 且 F16 仍 >10%)，絕不半途飛去遠東 T52/T80 浪費 106 天！
                            // 原地等 1 次月結 (≤32 天，通常僅 5-15 天) 直接買光 T51 瞬間破 SEA≥1000！
                            if (fp == 51 && ts.World.Forces[3].SeaAreaInfluence[4] < 1000
                                && SchemeRules.State(ts.World, 3, 16) == 2 && Pct(ts.World, 51, 16) > 10)
                            {
                                for (int d = 0; d < 32 && ts.Gold < 95000 && ts.World.Forces[16].CapitalTownId != 98; d++)
                                    ts.RestAtInn($"5A在T51等月結買完破SEA1000({ts.Gold:N0})");
                                if (ts.Gold >= 55000 && SchemeRules.State(ts.World, 3, 16) == 2 && Pct(ts.World, 51, 16) > 0)
                                {
                                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 51, 16, reserveGold: 35000);
                                    LogM($"5A 補買完 T51！SEA={ts.World.Forces[3].SeaAreaInfluence[4]} F16(T51)={Pct(ts.World, 51, 16)}%");
                                }
                            }
                        }
                    }

                    // 立刻在當前港（若有公會）寄出 4 封停戰信：若 F16 封鎖海峽則直接等到 rel16==0 再安心北返麻六甲！
                    if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                        SendF16Truce(4, maxWaitDays: 12);
                }
            }

            // 保底：返麻六甲並切回和平；若極端種子 SEA 仍 < 1,000，掃空股並「單日全額投入」一次跨月破千！
            if (ts.CurrentTown != 47)
            {
                ts.DepartManual(true, "5A返麻六甲");
                sail.SailToPort(47, mode, 45, "5A→麻六甲(T47)");
            }
            for (int tw = 0; tw < 3 && ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2; tw++)
                SendF16Truce(4, maxWaitDays: 14);

            if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000)
            {
                int r5aKeep = opt.Peace5A ? 48000 : (ts.World.Forces[3].SeaAreaInfluence[4] >= 800 ? 12000 : 35000);
                // ★Wave 11B 富豪單月破千（抵麻六甲有 ≥45 萬金時，零開戰、直接買 100% 空股低檔港 T82/T49 並各單日重投 22 萬金，單一月結 35 天直接衝破 SEA 1,100+，狂省 140 天！）：
                if (megaPeace5A && ts.Gold >= 350000)
                {
                    foreach (int cheapEmpty in new[] { 82, 49, 80, 47, 81, 48 })
                    {
                        if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000) break;
                        if (EmptyPct(ts.World, cheapEmpty) < 50 && Pct(ts.World, cheapEmpty, 3) < 80) continue;
                        if (ts.CurrentTown != cheapEmpty)
                        {
                            ts.DepartManual(true, $"Wave11B富豪和平單月破千→T{cheapEmpty}");
                            sail.SailToPort(cheapEmpty, mode, 30, $"Wave11B→T{cheapEmpty}");
                        }
                        if (EmptyPct(ts.World, cheapEmpty) > 0)
                            CampaignMed.BuyAllEmptySharesCheapest(ts, cheapEmpty, reserveGold: 80000);
                        if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000) break;
                        if (Pct(ts.World, cheapEmpty, 3) >= 95 && ts.Gold >= 180000)
                        {
                            long dump = Math.Min(240000L, ts.Gold - 140000L);
                            long halfD = dump / 2;
                            int cS = (int)ts.Rules.Investment.CalcInvestRange(cheapEmpty, 0);
                            int mS = ts.Rules.Palace.MilitaryStep(cheapEmpty);
                            if (cS > 0 && halfD >= cS)
                                ts.InvestCommercial(Math.Min(260, (int)(halfD / cS)), $"Wave11B T{cheapEmpty}單日商投重倉衝SEA1000");
                            if (mS > 0 && ts.Gold > 140000 + mS)
                                ts.InvestMilitary(Math.Min(260, (int)(Math.Min(dump - halfD, ts.Gold - 140000) / mS)), $"Wave11B T{cheapEmpty}單日軍投重倉衝SEA1000");
                            LogM($"Wave11B 富豪重投 T{cheapEmpty} 完（投約 {dump:N0} 金，等月結直破 SEA 1,000！）");
                        }
                        if (ts.Gold < 260000) break;
                    }
                    if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000)
                    {
                        int cm0 = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                        for (int d = 0; d < 32 && Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex == cm0 && ts.World.Forces[3].SeaAreaInfluence[4] < 1000; d++)
                            ts.RestAtInn($"Wave11B等單月結算直破SEA1000(現{ts.World.Forces[3].SeaAreaInfluence[4]})");
                    }
                }
                foreach (int np in new[] { 47, 80, 81, 82, 48, 49, 83, 84 })
                {
                    if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000) break;
                    if (EmptyPct(ts.World, np) <= 0) continue;
                    if (ts.CurrentTown != np)
                    {
                        ts.DepartManual(true, $"5A保底赴T{np}買空股");
                        sail.SailToPort(np, mode, 25, $"5A保底→T{np}");
                    }
                    CampaignMed.BuyAllEmptySharesCheapest(ts, np, reserveGold: r5aKeep);
                    LogM($"5A 保底空股 T{np} 完 SEA={ts.World.Forces[3].SeaAreaInfluence[4]}");
                }
                for (int r = 0; r < 20 && ts.World.Forces[3].SeaAreaInfluence[4] < 1000; r++)
                {
                    // ★Wave 10J 防呆：若 F16 在 5A 保底期中途重新宣戰(rel16=2)，立即赴有公會的 T50(雅加達)或 T47 停戰切回 rel16=0，
                    //   杜絕 F16 戰時每月偷光 SEA 拖 600 天、並避免返航麻六甲時在新加坡海峽被敵艦永久卡死！
                    if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2)
                    {
                        if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                        {
                            int gp = (Pct(ts.World, 50, 16) < 100 && (ts.World.Towns[50].TownFlags & 2) != 0) ? 50 : 47;
                            ts.DepartManual(true, $"5A途中F16重宣戰→赴T{gp}停戰");
                            sail.SailToPort(gp, mode, 45, $"5A重停戰→T{gp}", maxRetreats: 3);
                        }
                        if (ts.IsInTownIdle() && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                        {
                            for (int tw = 0; tw < 2 && SchemeRules.State(ts.World, 3, 16) == 2; tw++)
                                SendF16Truce(4, maxWaitDays: 14);
                        }
                    }
                    int bestSeaPort = SeaPorts
                        .Where(p => Pct(ts.World, p, 3) >= 1 && (ts.World.Towns[p].TownFlags & 2) != 0)
                        .OrderBy(SeaCostPerInfl)
                        .FirstOrDefault(-1);
                    if (bestSeaPort < 0 && ts.World.Forces[16].CapitalTownId != 98)
                    {
                        // 所有東南亞港皆無我股且無空股：直接赴 T50 宣戰搶股破冰！
                        for (int d = 0; d < 45 && ts.Gold < 185000; d++) ts.RestAtInn($"等月結湊款搶T50破冰({ts.Gold:N0})");
                        if (ts.CurrentTown != 50) { ts.DepartManual(true, "5A零股保底赴T50搶股"); sail.SailToPort(50, mode, 25, "→雅加達(T50)"); }
                        if (SchemeRules.State(ts.World, 3, 16) != 2 && ts.Rules.Town.IsFacilityOpen(50, 5))
                        {
                            for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽宣戰F16");
                            ts.SendDiplomacyLetter(4, 16, 1, "5A保底宣戰F16搶T50");
                            for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 16) != 2; d++) ts.RestAtInn("等宣戰生效");
                        }
                        if (SchemeRules.State(ts.World, 3, 16) == 2 && Pct(ts.World, 50, 16) > 0)
                            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 50, 16, reserveGold: 48000);
                        SendF16Truce(4, maxWaitDays: 14);
                        bestSeaPort = 50;
                    }
                    if (bestSeaPort < 0) bestSeaPort = 47;
                    if (ts.CurrentTown != bestSeaPort)
                    {
                        ts.DepartManual(true, $"5A保底赴最省金港T{bestSeaPort}補投");
                        sail.SailToPort(bestSeaPort, mode, 25, $"→T{bestSeaPort}");
                    }
                    if (EmptyPct(ts.World, bestSeaPort) > 0 && ts.Gold > r5aKeep + 7000)
                        CampaignMed.BuyAllEmptySharesCheapest(ts, bestSeaPort, reserveGold: r5aKeep);
                    if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000) break;
                    if (Pct(ts.World, bestSeaPort, 3) > 0)
                    {
                        long seaKeep = r5aKeep;
                        int gap = 1015 - ts.World.Forces[3].SeaAreaInfluence[4];
                        // 精算尚需投入總額（ConvertPool 跨 1000/2000 檔位單價翻倍，乘 2.2 保證 1 個月直接破千不拖兩月！）
                        long estNeedGold = (long)(gap * SeaCostPerInfl(bestSeaPort) * 2.2);
                        long budget = Math.Min(Math.Max(0, ts.Gold - seaKeep), Math.Max(45000L, estNeedGold));
                        int cS = (int)ts.Rules.Investment.CalcInvestRange(bestSeaPort, 0);
                        int mS = ts.Rules.Palace.MilitaryStep(bestSeaPort);
                        long halfB = budget / 2;
                        if (cS > 0 && halfB >= cS)
                            ts.InvestCommercial(Math.Min(260, (int)(halfB / cS)), $"T{bestSeaPort}單日商投衝SEA1000");
                        if (mS > 0 && ts.Gold > seaKeep + mS)
                            ts.InvestMilitary(Math.Min(260, (int)(Math.Min(budget - halfB, ts.Gold - seaKeep) / mS)), $"T{bestSeaPort}單日軍投衝SEA1000");
                    }
                    int cm = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                    for (int d = 0; d < 32 && Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex == cm && ts.World.Forces[3].SeaAreaInfluence[4] < 1000; d++)
                        ts.RestAtInn($"T{bestSeaPort}等月結破SEA1000(現{ts.World.Forces[3].SeaAreaInfluence[4]})");
                }
                if (ts.CurrentTown != 47)
                {
                    // 若仍與 F16 交戰，先赴 T50 雅加達(有公會且不經新加坡海峽!)停戰，再和平返麻六甲避免海峽封鎖死循環！
                    if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2 && Pct(ts.World, 50, 16) < 100)
                    {
                        if (ts.CurrentTown != 50)
                        {
                            ts.DepartManual(true, "返麻六甲前先赴T50停戰F16防海峽封鎖");
                            sail.SailToPort(50, mode, 45, "→雅加達(T50)停戰", maxRetreats: 3);
                        }
                        if (ts.IsInTownIdle() && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                        {
                            for (int tw = 0; tw < 2 && SchemeRules.State(ts.World, 3, 16) == 2; tw++)
                                SendF16Truce(4, maxWaitDays: 14);
                        }
                    }
                    if (ts.IsInTownIdle() && ts.CurrentTown != 47)
                        ts.DepartManual(true, "SEA已破千返麻六甲過E263");
                    if (ts.CurrentTown != 47)
                        sail.SailToPort(47, mode, 45, "→麻六甲(T47)");
                }
            }

            // 防呆：若返麻六甲停戰途中遭 F16 偷掉少許 SEA 跌破 1000，先確保和平並原地補買/補投麻六甲至破千再過 E263！
            if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000)
            {
                for (int tw = 0; tw < 2 && ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2; tw++)
                    SendF16Truce(4, maxWaitDays: 14);
                for (int r = 0; r < 6 && ts.World.Forces[3].SeaAreaInfluence[4] < 1000; r++)
                {
                    if (EmptyPct(ts.World, 47) > 0 && ts.Gold > 38000)
                        CampaignMed.BuyAllEmptySharesCheapest(ts, 47, reserveGold: 35000);
                    if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000) break;
                    if (Pct(ts.World, 47, 3) > 0 && ts.Gold > 55000)
                    {
                        long budget = Math.Min(120000L, ts.Gold - 40000L);
                        int cS = (int)ts.Rules.Investment.CalcInvestRange(47, 0);
                        int mS = ts.Rules.Palace.MilitaryStep(47);
                        long halfB = budget / 2;
                        if (cS > 0 && halfB >= cS)
                            ts.InvestCommercial(Math.Min(200, (int)(halfB / cS)), "麻六甲補商投破SEA1000");
                        if (mS > 0 && ts.Gold > 40000 + mS)
                            ts.InvestMilitary(Math.Min(200, (int)(Math.Min(budget - halfB, ts.Gold - 40000) / mS)), "麻六甲補軍投破SEA1000");
                    }
                    int cm = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                    for (int d = 0; d < 32 && Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex == cm && ts.World.Forces[3].SeaAreaInfluence[4] < 1000; d++)
                        ts.RestAtInn($"麻六甲補破SEA1000({ts.World.Forces[3].SeaAreaInfluence[4]})");
                }
            }

            EnsureOfficerOnFlagship(ts, 25, "塞維上旗艦過E263/E105");
            EnsureOfficerOnFlagship(ts, 20, "阿爾上旗艦過E263/E105");
            for (int g = 0; g < 3 && !ts.Session.EventRecordState(263).Completed; g++)
                ts.VisitFacilityForEvent(5, $"麻六甲公會 E263 第{g + 1}次");
            if (!ts.Session.EventRecordState(263).Completed)
                throw new InvalidOperationException($"麻六甲未觸發 E263！(SEA={ts.World.Forces[3].SeaAreaInfluence[4]})");
            LogM("★★★5B 和平期麻六甲 E263 完成！立即組 4×3型曲射砲#1 赴阿鎮 T80 無傷獵鯊！★★★");

            // ★Wave 2W：過 E263 後若 F16 仍處交戰(rel16=2，如剛在 5A 尾段重宣戰)，立刻趁在麻六甲公會先停戰切回 rel16=0！
            // 與下方湊獵鯊費等待完全重疊（0 額外天數），徹底防止 5B/5C 期間 F16 反買 T50/T51/T82（實省 20 萬軍費＋30 天封鎖）！
            if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
            {
                for (int tw = 0; tw < 2 && SchemeRules.State(ts.World, 3, 16) == 2; tw++)
                    SendF16Truce(4, maxWaitDays: 14);
            }

            // 5B：僅於阿鎮獵鯊前才暫寄 27 型大鷲像 #114（讓 5A/5C/5D 全程保留 +25% 航速！），獵完立刻領回！
            for (int d = 0; d < 90 && ts.Gold < 125000; d++)
                ts.RestAtInn($"麻六甲等月結湊4×3型曲射獵鯊費({ts.Gold:N0}/125,000)");
            Dock27EscortAtMalacca();
            InstallFlagshipArmorAtMalacca();
            HuntSharkAtMalaccaAndAceh(ts, sail, mode, opt, huntPortId: 80);
            Retrieve27EscortAtMalacca();
            LogM($"★★★5B 阿鎮獵鯊成功並即刻領回大鷲像 #114！#4 幼魚持有={Held(ts, 4)}，金={ts.Gold:N0}★★★");

            // ── 5C. 和平期（rel16=0）閃電直奔泗水 T84 買魚翅 #21 → 返麻六甲先拿 #178！（僅順探真正未發現港，徹底消滅 73 天香料群島空繞！）──
            if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2)
                SendF16Truce(4, maxWaitDays: 14);

            // 若泗水 T84 已發現且為 F16 100% 滿股，出發前先於麻六甲順寄 2 封 T84 壞話（航行重疊＝0 額外等待！）
            if (ts.World.Forces[16].CapitalTownId != 98 && (ts.World.Towns[84].TownFlags & 2) != 0
                && Pct(ts.World, 84, 3) == 0 && EmptyPct(ts.World, 84) == 0)
            {
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int k = 0; k < 2 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0; k++)
                        ts.SendTavernBadmouth(16, 84, 1, "5C離麻六甲前預開泗水T84缺口買魚翅");
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            }

            var spiceTour = new List<int>();
            if (!Held(ts, 168) || (ts.World.Towns[50].TownFlags & 2) == 0) spiceTour.Add(50);
            spiceTour.Add(84);
            // 僅追加真正「尚未發現 (TownFlags&2==0)」的 F16 持股港，已發現的 T51/T52/T53/T83 絕不浪費 55 天重複空繞！
            foreach (int sp in new[] { 83, 52, 53 }.Concat(AllF16Ports()))
                if (sp != 47 && !spiceTour.Contains(sp) && (ts.World.Towns[sp].TownFlags & 2) == 0 && Pct(ts.World, sp, 16) > 0)
                    spiceTour.Add(sp);

            foreach (int sp in spiceTour)
            {
                // ★P0-1 防封鎖：若 5C 期間 F16 重新宣戰 (rel16=2)，絕不交戰中硬闖 100% 敵港！先返公會港停戰再探！
                if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2)
                {
                    if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                    {
                        int gp = new[] { 50, 47 }.FirstOrDefault(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) < 100, 47);
                        if (ts.CurrentTown != gp)
                        {
                            if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) ts.DepartManual(true, $"5C遭F16宣戰返公會港T{gp}停戰");
                            sail.SailToPort(gp, mode, 35, $"5C返公會港→T{gp}");
                        }
                    }
                    for (int tw = 0; tw < 2 && SchemeRules.State(ts.World, 3, 16) == 2; tw++)
                        SendF16Truce(4, maxWaitDays: 14);
                }
                if (ts.CurrentTown != sp)
                {
                    if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                        ts.DepartManual(true, $"5C和平直航→T{sp}");
                    bool needDock = sp == 50 || sp == 84;
                    var legSp = sail.SailToPort(sp, mode, 45, $"5C→T{sp}({ts.World.TownStatics[sp].Name})", acceptDock: needDock, maxRetreats: 3);
                    if (legSp.AbortedByBlockade)
                    {
                        int gp = new[] { 50, 47 }.FirstOrDefault(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) < 100, 47);
                        sail.SailToPort(gp, mode, 35, $"5C T{sp}封鎖返公會港→T{gp}");
                        for (int tw = 0; tw < 2 && SchemeRules.State(ts.World, 3, 16) == 2; tw++)
                            SendF16Truce(4, maxWaitDays: 14);
                        if (ts.CurrentTown != sp && (needDock || (ts.World.Towns[sp].TownFlags & 2) == 0))
                        {
                            ts.DepartManual(true, $"5C停戰後重航→T{sp}");
                            sail.SailToPort(sp, mode, 45, $"5C停戰後→T{sp}", acceptDock: needDock);
                        }
                    }
                }
                if (sp == 50 && !Held(ts, 168))
                    ts.BuyGuildItem(168, "神聖的香油#168");
                if (sp == 84 && Held(ts, 4) && CampaignNorthProof.CountCargo(ts, 21) < 1)
                {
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
                    if (Pct(ts.World, 84, 3) > 0 || EmptyPct(ts.World, 84) > 0)
                        TryBuySharkFinAtSurabaya();
                }
                // 僅在進港狀態且當日有門值時順手發 1–2 封壞話開 100% 滿港缺口，絕不在每港空宿 5 天！
                if (ts.IsInTownIdle() && ts.World.Forces[16].CapitalTownId != 98 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown))
                {
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        var fullPorts = AllF16Ports()
                            .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) >= 95 && Pct(ts.World, p, 3) == 0)
                            .OrderByDescending(p => ts.World.Towns[p].EconomyDev + ts.World.Towns[p].MilitaryDev)
                            .ToList();
                        foreach (int tgt in fullPorts)
                        {
                            int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                            if (inF < 2 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                ts.SendTavernBadmouth(16, tgt, 1, $"5C順手預開缺→T{tgt}");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }
            }

            if (CampaignNorthProof.CountCargo(ts, 21) < 1 && !ts.Session.EventRecordState(264).Completed)
            {
                if (ts.Session.Pending.Screen == ScreenId.OceanSceneView || ts.CurrentTown != 84)
                {
                    if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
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

            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView || ts.CurrentTown != 47)
            {
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                    ts.DepartManual(true, "5C載魚翅返麻六甲拿#178");
                sail.SailToPort(47, mode, 45, "泗水→麻六甲(T47)");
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

            // 5D（Wave 8f 對齊 brain/15 + TownShareRules:309）：
            // 絕不平均撒壞話把 5 港全磨到 50%（買斷仍得付 100% 空+敵股！）：
            // ① 先對所有 ≥98% 港各發 1 封開缺防攻城戰；② 其餘和平壞話「集中火力」把最貴單港（或已低於 40% 的港）徹底融到 0%，實省 15 萬+！
            // ★Wave 2W 防呆：若 5C 拿完 #178 回到麻六甲時 F16 恰好剛重宣戰(rel16=2)且我方軍費不足一波清光，
            // 先於麻六甲公會停戰凍港切回 rel16=0 再進和平蓄款兼集火融港，絕不窮兵帶傷進 5D 打地鼠 250 天！
            if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 2
                && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
            {
                int need5d = Math.Min(opt.F16WarChestCap, Math.Max(opt.F16WarChestMin, (int)(CalcF16BuyoutCost() * opt.F16CostFactor) + 30000));
                if (ts.Gold < need5d)
                {
                    for (int tw = 0; tw < 2 && SchemeRules.State(ts.World, 3, 16) == 2; tw++)
                        SendF16Truce(4, maxWaitDays: 14);
                }
            }
            if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 0)
            {
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < 240 && ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) == 0; d++)
                    {
                        int curCost = CalcF16BuyoutCost();
                        int wantChest = Math.Min(opt.F16WarChestCap, Math.Max(opt.F16WarChestMin, (int)(curCost * opt.F16CostFactor) + 45000));
                        // ★Wave 9a：不再被 !anyNearFull 死鎖白等 120 天（開戰後清港前自會開缺，且泗水 T84 已持我股必可和平靠港）！
                        bool hasEntryPort = AllF16Ports().Any(p => Pct(ts.World, p, 16) < 100);
                        if (ts.Gold >= wantChest && (hasEntryPort || d >= 10)) break;

                        bool sent = false;
                        if (ts.Gold > 60000)
                        {
                            // ① 優先給任何同海域 ≥98% 且尚無在途壞話的港點 1 封開缺
                            int curReg = ts.World.SeaAreaPrices[ts.World.TownStatics[ts.CurrentTown].SeaAreaId].RegionIndex;
                            var needCrack = AllF16Ports()
                                .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0
                                    && ts.World.SeaAreaPrices[ts.World.TownStatics[p].SeaAreaId].RegionIndex == curReg
                                    && Pct(ts.World, p, 16) >= 98
                                    && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == p) < 1)
                                .ToList();
                            foreach (int bt in needCrack)
                            {
                                if (CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                {
                                    if (ts.SendTavernBadmouth(16, bt, 1, $"5D開缺防攻城→T{bt}({Pct(ts.World, bt, 16)}%)") > 0) { sent = true; break; }
                                }
                            }
                            // ② 集中火力把「小殘港 (≤35%)」或「單價最貴的一座大港」一路融光到 0%！
                            if (!sent)
                            {
                                var focusList = AllF16Ports()
                                    .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0
                                        && ts.World.SeaAreaPrices[ts.World.TownStatics[p].SeaAreaId].RegionIndex == curReg
                                        && Pct(ts.World, p, 16) > 0)
                                    .OrderBy(p => Pct(ts.World, p, 16) <= 35 ? 0 : 1)
                                    .ThenByDescending(p => Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev))
                                    .Take(2)
                                    .ToList();
                                foreach (int bt in focusList)
                                {
                                    int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == bt);
                                    int maxS = Pct(ts.World, bt, 16) <= 15 ? 2 : 4;
                                    if (inF < maxS && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                    {
                                        if (ts.SendTavernBadmouth(16, bt, 1, $"5D集火融光→T{bt}({Pct(ts.World, bt, 16)}%)") > 0) { sent = true; break; }
                                    }
                                }
                            }
                        }
                        if (sent) continue;
                        ts.RestAtInn($"5D和平蓄款集火融港(真估={curCost:N0} 標={wantChest:N0} 金={ts.Gold:N0})");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            }
        }
        else if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) != 2)
        {
            // ★Wave 11E+12H 百萬富豪「保留大鷲像 #114 +25% 航速 → 一氣滅 F16 → 再無敵艦和平獵鯊拿 #178」神速線（零 5A、零停戰、零等待！）：
            // 按地理順路 T51 → T50(買#168) → T84 → T83 → T53 → T52 → (T93若F16有股)，消除 T50↔T51 折返且沿途進港預開 100% 滿港缺口＋免費融殘港！
            foreach (int pId in new[] { 50, 51, 84, 83, 93, 52, 53 })
            {
                if (pId == 93 && Pct(ts.World, 93, 16) <= 0) continue;
                if (pId == 50 && Held(ts, 168) && (ts.World.Towns[pId].TownFlags & 2) != 0) continue;
                if (pId != 50 && (ts.World.Towns[pId].TownFlags & 2) != 0) continue;
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                    ts.DepartManual(true, $"和平探港 T{pId}");
                sail.SailToPort(pId, mode, 35, $"和平探港→T{pId}({ts.World.TownStatics[pId].Name})");
                if (pId == 50 && !Held(ts, 168))
                    ts.BuyGuildItem(168, "神聖的香油#168");
                if (CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                {
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        var preTargets = AllF16Ports()
                            .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0
                                && (Pct(ts.World, p, 16) >= 98 || Pct(ts.World, p, 16) <= 15))
                            .OrderBy(p => p == 50 ? 0 : Pct(ts.World, p, 16) <= 15 ? 1 : 2)
                            .ToList();
                        foreach (int fp in preTargets)
                        {
                            int maxS = Pct(ts.World, fp, 16) <= 15 ? 2 : 1;
                            int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == fp);
                            if (inF < maxS && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                ts.SendTavernBadmouth(16, fp, 1, $"探港順手開缺/融殘→T{fp}({Pct(ts.World, fp, 16)}%)");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }
            }
            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView || !Held(ts, 168) || !ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
            {
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView && ts.CurrentTown != 50)
                    ts.DepartManual(true, "返雅加達公會宣戰 F16");
                if (ts.Session.Pending.Screen == ScreenId.OceanSceneView || ts.CurrentTown != 50)
                    sail.SailToPort(50, mode, 25, "→雅加達(T50)");
                if (!Held(ts, 168))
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

            void CrackUpcomingFullPorts(int? priorityPort = null)
            {
                if (!ts.IsInTownIdle() || ts.World.Forces[16].CapitalTownId == 98 || ts.Gold < 40000) return;
                if (!CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) || ts.Rules.Schemes.FreePlayerSlot() < 0) return;
                int reg = ts.World.SeaAreaPrices[ts.World.TownStatics[ts.CurrentTown].SeaAreaId].RegionIndex;
                var fulls = AllF16Ports()
                    .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0
                        && ts.World.SeaAreaPrices[ts.World.TownStatics[p].SeaAreaId].RegionIndex == reg
                        && Pct(ts.World, p, 16) >= 99)
                    .OrderBy(p => priorityPort == p ? 0 : 1)
                    .ThenBy(p => Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryX - ts.World.TownStatics[p].SeaEntryX)
                               + Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryY - ts.World.TownStatics[p].SeaEntryY))
                    .ToList();
                if (fulls.Count == 0) return;
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    // Pass 1: 每個 100% 滿港先各射 1 封（4 槽並發開缺，徹底消滅逐港傻等 64 天！）
                    foreach (int tgt in fulls)
                    {
                        if (!CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) || ts.Rules.Schemes.FreePlayerSlot() < 0) break;
                        int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                        if (inF < 1) ts.SendTavernBadmouth(16, tgt, 1, $"並發開缺→T{tgt}");
                    }
                    // Pass 2: 還有空槽就幫 priorityPort 或最近滿港補第 2 封防失手！
                    foreach (int tgt in fulls)
                    {
                        if (!CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) || ts.Rules.Schemes.FreePlayerSlot() < 0) break;
                        int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                        if (inF < 2) ts.SendTavernBadmouth(16, tgt, 1, $"並發補開缺→T{tgt}");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            }

            void EnsureAtWarAndOpenGap(IEnumerable<int> targetPorts, int maxWaitDays)
            {
                var list = targetPorts.ToList();
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < maxWaitDays && ts.World.Forces[16].CapitalTownId != 98; d++)
                    {
                        var still100 = list.Where(p => Pct(ts.World, p, 16) >= 100 && (ts.World.Towns[p].TownFlags & 2) != 0).ToList();
                        if (still100.Count == 0 && SchemeRules.State(ts.World, 3, 16) == 2) break;
                        // 單日塞滿全部空槽（不只針對 list，也順手幫其餘 100% 滿港並發開缺！）
                        int reg = ts.World.SeaAreaPrices[ts.World.TownStatics[ts.CurrentTown].SeaAreaId].RegionIndex;
                        var allFull = still100.Concat(AllF16Ports().Where(p => !still100.Contains(p)
                            && (ts.World.Towns[p].TownFlags & 2) != 0
                            && ts.World.SeaAreaPrices[ts.World.TownStatics[p].SeaAreaId].RegionIndex == reg
                            && Pct(ts.World, p, 16) >= 99)).ToList();
                        for (int burst = 0; burst < 4 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0; burst++)
                        {
                            bool sentOne = false;
                            foreach (int tgt in allFull)
                            {
                                int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                                int capS = still100.Contains(tgt) ? 2 : 1;
                                if (inFlight < capS)
                                {
                                    int s = ts.SendTavernBadmouth(16, tgt, 1, $"F16並發開缺壞話→T{tgt}");
                                    if (s > 0) { sentOne = true; break; }
                                }
                            }
                            if (!sentOne) break;
                        }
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
                    var realTargets = AllF16Ports()
                        .Where(p => Pct(ts.World, p, 3) == 0 ? Pct(ts.World, p, 16) > 38 : Pct(ts.World, p, 16) > 26)
                        .ToList();
                    if (realTargets.Count == 0) realTargets = AllF16Ports();
                    int firstSpice = realTargets
                        .OrderBy(p => Math.Abs(ts.World.TownStatics[47].SeaEntryX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.World.TownStatics[47].SeaEntryY - ts.World.TownStatics[p].SeaEntryY))
                        .First();
                    ts.DepartManual(true, $"5D麻六甲宣戰立刻閃電赴T{firstSpice}");
                    sail.SailToPort(firstSpice, mode, 30, $"5D麻六甲→T{firstSpice}({ts.World.TownStatics[firstSpice].Name})", maxRetreats: 3);
                    if (ts.IsInTownIdle() && SchemeRules.State(ts.World, 3, 16) != 2)
                        EnsureAtWarAndOpenGap(new[] { firstSpice }, maxWaitDays: 10);
                }
                else
                {
                    // ★Wave 12D：把當前港 (T50) 排第 1、最近下一港 (T84) 排第 2 順位並發開缺，免於清完 T50 後白等 12 天開 T84 缺口！
                    var gapTargets = AllF16Ports()
                        .OrderBy(p => p == ts.CurrentTown ? 0 : 1)
                        .ThenBy(p => Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryX - ts.World.TownStatics[p].SeaEntryX)
                                   + Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryY - ts.World.TownStatics[p].SeaEntryY))
                        .Take(7)
                        .ToList();
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 14 && ts.World.Forces[16].CapitalTownId != 98; d++)
                        {
                            bool curReady = Pct(ts.World, ts.CurrentTown, 16) < 100 || EmptyPct(ts.World, ts.CurrentTown) > 0;
                            if (SchemeRules.State(ts.World, 3, 16) == 2 && curReady) break;
                            bool sent = false;
                            foreach (int tgt in gapTargets)
                            {
                                if (Pct(ts.World, tgt, 16) < 96 || (ts.World.Towns[tgt].TownFlags & 2) == 0) continue;
                                int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                                int capS = (tgt == ts.CurrentTown || tgt == 84) ? 2 : 1;
                                if (inFlight < capS && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                {
                                    int s = ts.SendTavernBadmouth(16, tgt, 1, $"宣戰期開缺→T{tgt}");
                                    if (s > 0) { sent = true; break; }
                                }
                            }
                            if (sent) continue;
                            ts.RestAtInn("等F16宣戰生效/開缺");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }
                LogM($"宣戰 F16 生效！(rel16={SchemeRules.State(ts.World, 3, 16)}) F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");
            }

            // ★徹底買斷至 F16=0%（100% 我股，完全封死 F16 隔月 AI 異地反買！）
            // 關鍵：保留 ≥ 48,000 金週轉金給雙地方艦隊買貨，絕不可耗乾國庫（含發壞話！）導致 #63/#64 斷鏈破產！
            void BuyOutF16Complete(int pId, int reserveGold = 48000)
            {
                if (ts.World.Forces[16].CapitalTownId == 98) return;
                if (Pct(ts.World, pId, 3) == 0 && EmptyPct(ts.World, pId) == 0)
                {
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 14 && EmptyPct(ts.World, pId) == 0 && Pct(ts.World, pId, 16) > 0; d++)
                        {
                            if (ts.Gold > 2000 && CampaignCaribbean.CanPlanToday(ts, pId) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                ts.SendTavernBadmouth(16, pId, 1, $"T{pId}無空股開缺");
                            ts.RestAtInn($"T{pId}等開缺");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }

                int waitsUsed = 0;
                for (int round = 0; round < 30 && ts.World.Forces[16].CapitalTownId != 98; round++)
                {
                    // ★Wave 11F：每次投資過日都順手並發開後續所有 100% 滿港缺口（與買股 6 天完全重疊＝0 額外等待！）
                    CrackUpcomingFullPorts();
                    int ep = Pct(ts.World, pId, 16);
                    int emp = EmptyPct(ts.World, pId);
                    if (ep <= 0 && (pId != 84 || Pct(ts.World, 84, 3) > 0)) break;

                    // 精算首都艦隊保底與真正可擠佔的份額（絕不對 3% 殘股或首都鎖股無腦砸 20 袋燒掉 10 萬金！！）
                    int floor = ts.World.Forces[16].CapitalTownId == pId
                        ? ts.World.Fleets.Count(f => f.ForceId == 16 && f.ShipInstanceIds[0] < ts.World.Ships.Length && (f.NavigationFlags & 0x80) == 0)
                        : 0;
                    int removable = Math.Max(0, ep - floor) + emp;

                    if (emp > 0 && Pct(ts.World, pId, 3) == 0 && ts.Gold > reserveGold + 3000)
                    {
                        int sc = Math.Max(100, ShareCost(pId));
                        int canBuy = (int)Math.Max(0, (ts.Gold - reserveGold) / sc);
                        int wantC = Math.Min(20, Math.Min(Math.Max(emp, removable), canBuy));
                        if (wantC > 0)
                        {
                            ts.SignContract(wantC, $"T{pId}簽約買股({wantC}袋)");
                            continue;
                        }
                    }

                    if (removable <= 0) break;

                    if (ep > floor || (emp > 0 && Pct(ts.World, pId, 3) > 0))
                    {
                        int cStep = (int)ts.Rules.Investment.CalcInvestRange(pId, 0);
                        int mStep = ts.Rules.Palace.MilitaryStep(pId);
                        bool useMil = mStep > 0 && (cStep <= 0 || mStep <= cStep) && (ts.Rules.Town.IsFacilityOpen(pId, 6) || ts.Rules.Town.IsFacilityOpen(pId, 7));
                        int step = Math.Max(1, useMil ? mStep : cStep);
                        int avail = (int)Math.Max(0, ts.Gold - reserveGold);
                        int bags = Math.Min(20, Math.Min(removable, avail / step));
                        if (bags > 0)
                        {
                            if (useMil) ts.InvestMilitary(bags, $"精算買斷F16(軍{bags}袋) T{pId}");
                            else ts.InvestCommercial(bags, $"精算買斷F16(商{bags}袋) T{pId}");
                            // 僅於「已處首都底限 (≤6% 且無空股)」且投入後敵股毫無下降時才跳出，避免空轉 16 輪也絕不誤判敵艦加股！
                            if (pId == ts.World.Forces[16].CapitalTownId && ep <= 6 && emp == 0 && Pct(ts.World, pId, 16) >= ep) break;
                            continue;
                        }
                        if (ep <= floor) break;
                        // 單次造訪最多等 1 次月結（絕不可在單一港口連等 16 次＝500 天讓 F16 反買全圖！缺錢立刻退出交由外層觸發停戰凍港！）
                        if (waitsUsed >= 1) break;
                        waitsUsed++;
                        int needGold = Math.Min(160000, Math.Max(step * 2 + reserveGold, (ep - floor) * step + reserveGold));
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int d = 0; d < 32 && ts.World.Forces[16].CapitalTownId != 98; d++)
                            {
                                int curEp = Pct(ts.World, pId, 16);
                                if (curEp <= floor || ts.Gold >= needGold) break;
                                bool sent = false;
                                if (ts.Gold > reserveGold + 3000)
                                {
                                    var badTargets = AllF16Ports()
                                        .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0)
                                        .OrderBy(p => p == pId ? 0 : 1)
                                        .ThenByDescending(p => Pct(ts.World, p, 16)).ToList();
                                    foreach (int bt in badTargets)
                                    {
                                        int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == bt);
                                        if (inFlight < 3 && CampaignCaribbean.CanPlanToday(ts, pId) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                        {
                                            int s = ts.SendTavernBadmouth(16, bt, 1, $"T{pId}等金兼壓T{bt}({Pct(ts.World, bt, 16)}%)");
                                            if (s > 0) { sent = true; break; }
                                        }
                                    }
                                }
                                if (sent) continue;
                                ts.RestAtInn($"T{pId}等月結買斷F16({ts.Gold:N0}/{needGold:N0})");
                            }
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                        if (ts.Gold < reserveGold + step) break;
                    }
                    else break;
                }
                if (pId == 84) TryBuySharkFinAtSurabaya();
            }

            bool TrySailAndClearPort(int pId)
            {
                if (ts.CurrentTown != pId)
                {
                    // 啟航前先把所有還沒開缺的 100% 敵港並發塞滿 4 槽（目標港 pId 優先！）
                    CrackUpcomingFullPorts(priorityPort: pId);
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
                BuyOutF16Complete(pId, reserveGold: 32000);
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

                // 若現金低於 95k 且還有至少 2 個大敵港(>38%)，不要拿空錢包到處打地鼠，直接停戰凍港蓄款一波長驅直入！
                var bigRem = allEnemy.Where(p => Pct(ts.World, p, 16) > 38).ToList();
                if (opt.Round2 && truceWavesUsed < 3 && SchemeRules.State(ts.World, 3, 16) == 2 && ts.Gold < 95000 && bigRem.Count >= 2)
                {
                    // 先找真正有公會(facility 5)的東南亞安全港（只有 T50 雅加達與 T47 麻六甲有公會！T51 沒有公會！）
                    if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                    {
                        int guildPort = new[] { 50, 47 }
                            .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) < 100 && ts.Rules.Town.IsFacilityOpen(p, 5))
                            .OrderBy(p => Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryY - ts.World.TownStatics[p].SeaEntryY))
                            .FirstOrDefault(47);
                        if (ts.CurrentTown != guildPort)
                        {
                            if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) ts.DepartManual(true, $"赴公會港T{guildPort}對F16停戰凍港");
                            sail.SailToPort(guildPort, mode, 35, $"停戰凍港→T{guildPort}");
                        }
                    }
                    // 若航赴公會港途中月結已進帳（現金 ≥140k），直接繼續單波強推，絕不白白停戰！
                    if (ts.Gold < 140000 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5) && SchemeRules.State(ts.World, 3, 16) == 2)
                    {
                        for (int w = 0; w < 2 && SchemeRules.State(ts.World, 3, 16) == 2; w++)
                            SendF16Truce(4, maxWaitDays: 14);
                        if (SchemeRules.State(ts.World, 3, 16) == 0)
                        {
                            truceWavesUsed++;
                            double f16Factor = ts.Rules.Proxy.IsActive(65) ? 0.65 : 0.90;
                            int f16Buf = ts.Rules.Proxy.IsActive(65) ? 32000 : 48000;
                            int f16Floor = ts.Rules.Proxy.IsActive(65) ? 185000 : 200000;
                            int rechargeTarget = Math.Min(opt.F16WarChestCap, Math.Max(f16Floor, (int)(CalcF16BuyoutCost() * f16Factor) + f16Buf));
                            LogM($"★F16停戰凍港成功！(rel16=0) 和平蓄款至 {rechargeTarget:N0} 兼免費壞話削殘港！F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");
                            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                            {
                                for (int d = 0; d < 180 && ts.World.Forces[16].CapitalTownId != 98; d++)
                                {
                                    int dynTarget = Math.Min(opt.F16WarChestCap, Math.Max(f16Floor, (int)(CalcF16BuyoutCost() * f16Factor) + f16Buf));
                                    if (ts.Gold >= dynTarget) break;
                                    int c16 = ts.World.Forces[16].CapitalTownId;
                                    var bts = AllF16Ports()
                                        .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) > 0)
                                        .OrderBy(p => Pct(ts.World, p, 16) <= 38 ? 0 : 1)
                                        .ThenByDescending(p => Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev))
                                        .Take(2).ToList();
                                    bool sent = false;
                                    if (ts.Gold > 60000)
                                    {
                                        foreach (int bt in bts)
                                        {
                                            int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == bt);
                                            if (inF < 3 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                            {
                                                int s = ts.SendTavernBadmouth(16, bt, 1, $"和平蓄款免費削F16→T{bt}({Pct(ts.World, bt, 16)}%)");
                                                if (s > 0) { sent = true; break; }
                                            }
                                        }
                                    }
                                    if (sent) continue;
                                    ts.RestAtInn($"和平蓄款迎第二波總攻F16({ts.Gold:N0}/{dynTarget:N0})");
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
                bool megaRich = ts.Gold >= 250000;
                bool expensiveCap = !megaRich && cap16 < ts.World.Towns.Length && BestInvCost(cap16) >= 1800 && Pct(ts.World, cap16, 16) > 25;
                bool atCapFloor = ts.CurrentTown == cap16 && Pct(ts.World, cap16, 16) <= 5 && EmptyPct(ts.World, cap16) == 0;
                if (Pct(ts.World, ts.CurrentTown, 16) > 0 && !atCapFloor && (allEnemy.Count == 1 || !expensiveCap || ts.CurrentTown != cap16))
                {
                    BuyOutF16Complete(ts.CurrentTown, reserveGold: 32000);
                    if (ts.World.Forces[16].CapitalTownId == 98) break;
                }

                allEnemy = AllF16Ports();
                cap16 = ts.World.Forces[16].CapitalTownId;
                megaRich = ts.Gold >= 250000;
                expensiveCap = !megaRich && cap16 < ts.World.Towns.Length && BestInvCost(cap16) >= 1800 && Pct(ts.World, cap16, 16) > 25;
                int DistFromCur(int p) => Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryX - ts.World.TownStatics[p].SeaEntryX)
                                          + Math.Abs(ts.World.TownStatics[ts.CurrentTown].SeaEntryY - ts.World.TownStatics[p].SeaEntryY);
                // ★Wave 9b + Wave 11E（精準雙軌收口＋百萬富豪極速清港）：
                int curRegion = ts.World.SeaAreaPrices[ts.World.TownStatics[ts.CurrentTown].SeaAreaId].RegionIndex;
                bool CanBadmouthFromHere(int p) => (ts.World.Towns[p].TownFlags & 2) != 0
                    && ts.World.SeaAreaPrices[ts.World.TownStatics[p].SeaAreaId].RegionIndex == curRegion;
                bool allReachable = allEnemy.All(CanBadmouthFromHere);
                int totalF16Pct = allEnemy.Sum(p => Pct(ts.World, p, 16));
                bool richBlitz = ts.Gold >= 90000;
                int sailThreshOur = richBlitz ? 12 : 26;
                int sailThreshZero = megaRich ? 25 : 38;
                bool allTinyDiscovered = allReachable && (
                    (!richBlitz && allEnemy.Count <= 3 && totalF16Pct <= 45)
                    || allEnemy.All(p => Pct(ts.World, p, 3) == 0 ? Pct(ts.World, p, 16) <= sailThreshZero : Pct(ts.World, p, 16) <= sailThreshOur));
                bool WorthSailingBuy(int p) => !CanBadmouthFromHere(p) || (!allTinyDiscovered && (
                    Pct(ts.World, p, 3) == 0
                        ? Pct(ts.World, p, 16) > sailThreshZero
                        : Pct(ts.World, p, 16) > sailThreshOur));
                // ★Wave 11D 絕不回頭打地鼠！先一氣順時針掃清所有大港 (≥40%)，再清無法本地壞話的孤島港，最後才補小殘港；僅剩小殘港時原地 4 槽齊發壞話收光！
                var nextTarget = allEnemy
                    .Where(p => p != ts.CurrentTown && WorthSailingBuy(p) && (!skipUntil.TryGetValue(p, out int sr) || f16Rounds >= sr))
                    .OrderBy(p => (expensiveCap && p == cap16) ? 3
                        : Pct(ts.World, p, 16) >= 40 ? 0
                        : !CanBadmouthFromHere(p) ? 1
                        : 2)
                    .ThenBy(DistFromCur)
                    .FirstOrDefault(-1);

                // 若剩下小殘港但尚未探索或跨海區（如 T93 / 東亞 T56，無法於當地射壞話），必須親自開船過去買斷！
                if (nextTarget < 0)
                    nextTarget = allEnemy.FirstOrDefault(p => p != ts.CurrentTown && !CanBadmouthFromHere(p), -1);

                // 若非首都只剩 ≤10% 但本港還有 >10%，就地清光！
                if (nextTarget < 0 && Pct(ts.World, ts.CurrentTown, 16) > 10)
                {
                    BuyOutF16Complete(ts.CurrentTown, reserveGold: 32000);
                    if (ts.World.Forces[16].CapitalTownId == 98) break;
                    continue;
                }

                // 若已透過收官停戰鎖港切回和平(rel16=0)且殘港均已探索(≤30%)，原地安心壞話融光絕不出海！
                if (SchemeRules.State(ts.World, 3, 16) == 0 && allReachable && totalF16Pct <= 30)
                    nextTarget = -1;

                if (nextTarget >= 0)
                {
                    // 啟航去清外港前：① 若首都只剩底限 (≤8%) 且只剩 2 港（正要去清最後一座外港），把全部 4 槽先射滿首都絕殺壞話（到港清完外港同步解散，省 30 天！）；
                    // ② 否則若首都 >20% 順手射 1 封削血！
                    if (ts.IsInTownIdle() && cap16 < 97 && cap16 != nextTarget
                        && (ts.World.Towns[cap16].TownFlags & 2) != 0
                        && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        bool finalCapKill = allEnemy.Count == 2 && Pct(ts.World, cap16, 16) <= 8 && CanBadmouthFromHere(cap16);
                        if (finalCapKill)
                        {
                            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                            {
                                for (int k = 0; k < 4 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0; k++)
                                {
                                    int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == cap16);
                                    if (inF >= 4) break;
                                    ts.SendTavernBadmouth(16, cap16, 1, $"清最後外港T{nextTarget}前預射F16首都T{cap16}絕殺壞話");
                                }
                            });
                            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                        }
                        else if (Pct(ts.World, cap16, 16) > 20
                            && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == cap16) < 2)
                        {
                            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                            {
                                if (CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                    ts.SendTavernBadmouth(16, cap16, 1, $"清外港順手削F16首都T{cap16}({Pct(ts.World, cap16, 16)}%)");
                            });
                            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                        }
                    }
                    if (!TrySailAndClearPort(nextTarget))
                    {
                        skipUntil[nextTarget] = f16Rounds + 2;
                        if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                        {
                            var fbCands = SeaPorts
                                .Where(p => p != nextTarget && (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 16) < 100)
                                .OrderBy(p => Pct(ts.World, p, 16) == 0 ? 0 : 1)
                                .ThenBy(p => Math.Abs(ts.Bot.PlayerFleet.PosX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.Bot.PlayerFleet.PosY - ts.World.TownStatics[p].SeaEntryY))
                                .ToList();
                            if (!fbCands.Contains(47)) fbCands.Add(47);
                            foreach (int fb in fbCands)
                            {
                                var legFb = sail.SailToPort(fb, mode, 35, $"T{nextTarget}封鎖改靠安全港→T{fb}", maxRetreats: 3);
                                if (!legFb.AbortedByBlockade || ts.Session.Pending.Screen != ScreenId.OceanSceneView) break;
                            }
                            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                                sail.SailToPort(47, mode, 45, $"T{nextTarget}全港封鎖保底返麻六甲→T47");
                        }
                    }
                    else continue;
                }

                // ★Wave 2U 收官停戰鎖港：若已進入「全已探索殘港壞話收尾」且總敵股 ≤ 24%，
                //   此刻若人就在有公會港(T50/T47)且 rel16==2，零等日順手併發 2 封停戰信凍結 F16 月底反買 (SectionAttackSoutheastAsia)，
                //   其餘空槽照常發壞話，7 天後停戰生效即徹底鎖死 F16 直到解散，根絕 150 天打地鼠！！
                if (allTinyDiscovered && totalF16Pct <= 24 && SchemeRules.State(ts.World, 3, 16) == 2
                    && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5)
                    && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 3) == 0
                    && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                {
                    CampaignCaribbean.EnsureHuameiHealthy(ts);
                    ts.SwapCabinSlots(14, 15, "收官停戰鎖港換華梅");
                    int truceCnt = Math.Min(3, ts.World.SchemeSlots.Count(s => s.ForceA == 26));
                    if (truceCnt < 1) truceCnt = 1;
                    ts.SendDiplomacyLetter(3, 16, truceCnt, $"收官停戰鎖港防反買(餘{totalF16Pct}%)");
                    ts.SwapCabinSlots(15, 14, "還原副官");
                }

                // 剩餘全為已探索殘港：原地當日把全部空槽一次塞滿壞話（絕不每發一封就扣 d++ 少等天數！），連轟 14 天收光解散 F16！
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < 14 && ts.World.Forces[16].CapitalTownId != 98; d++)
                    {
                        int curCap = ts.World.Forces[16].CapitalTownId;
                        bool curAtFloor = ts.CurrentTown == curCap && Pct(ts.World, curCap, 16) <= 5 && EmptyPct(ts.World, curCap) == 0;
                        if (Pct(ts.World, ts.CurrentTown, 16) > 0 && !curAtFloor && ts.Gold > 42000)
                            BuyOutF16Complete(ts.CurrentTown, reserveGold: 35000);
                        if (ts.World.Forces[16].CapitalTownId == 98) break;
                        if (!allTinyDiscovered && ts.Gold >= 90000 && AllF16Ports().Any(p => p != ts.CurrentTown && Pct(ts.World, p, 3) > 0 && Pct(ts.World, p, 16) > sailThreshOur))
                            break;
                        // ★Wave 11E：單日內把全部空槽先均分給所有非首都小殘港（杜絕首都佔滿槽、外港漏發多拖 30 天！），再補發首都與大港！
                        for (int burst = 0; burst < 4 && ts.Rules.Schemes.FreePlayerSlot() >= 0 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown); burst++)
                        {
                            var targets = AllF16Ports()
                                .Where(CanBadmouthFromHere)
                                .OrderBy(p => p == curCap ? 1 : 0)
                                .ThenBy(p => Pct(ts.World, p, 16) <= 10 ? 0 : 1)
                                .ThenBy(p => Pct(ts.World, p, 16)).ToList();
                            bool sentOne = false;
                            // Pass 1: 每個殘港至少先覆蓋 1 封（非首都優先）
                            foreach (int tgt in targets)
                            {
                                int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                                if (inFlight < 1)
                                {
                                    int s = ts.SendTavernBadmouth(16, tgt, 1, $"絕殺覆蓋F16港T{tgt}({Pct(ts.World, tgt, 16)}%)");
                                    if (s > 0) { sentOne = true; break; }
                                }
                            }
                            if (sentOne) continue;
                            // Pass 2: 依股數補到 needSlots
                            foreach (int tgt in targets)
                            {
                                int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                                int needSlots = Math.Clamp((Pct(ts.World, tgt, 16) + 2) / 3 + 1, 2, 4);
                                if (inFlight < needSlots)
                                {
                                    int s = ts.SendTavernBadmouth(16, tgt, 1, $"絕殺加壓F16港T{tgt}({Pct(ts.World, tgt, 16)}%)");
                                    if (s > 0) { sentOne = true; break; }
                                }
                            }
                            if (!sentOne) break;
                        }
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
                    sail.SailToPort(47, mode, 45, "→麻六甲(T47)");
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
            sail.SailToPort(47, mode, 45, "→麻六甲(T47)");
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
            Dock27EscortAtMalacca();
            InstallFlagshipArmorAtMalacca();
            HuntSharkAtMalaccaAndAceh(ts, sail, mode, opt, huntPortId: 80);
            Retrieve27EscortAtMalacca();
            LogM($"★★★和平獵鯊擊沉並即刻領回大鷲像 #114！#4 幼魚持有={Held(ts, 4)}，赴泗水(我100%持股)換魚翅！★★★");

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
                sail.SailToPort(47, mode, 45, "→麻六甲(T47)");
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
        // 防呆：若東亞 F17(來島家) 在長期外海遠征期間重新宣戰(rel17=2)，於麻六甲離港前順寄 4 封停戰信（航行關島/馬尼拉/#152 30 天重疊＝0 額外等待，徹底杜絕大阪 T59 100% 攻城戰斷糧！）
        if (ts.World.Forces[17].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 17) == 2 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5) && ts.Gold > 6000)
        {
            for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F17停戰");
            ts.SwapCabinSlots(14, 15, "寄F17停戰換華梅");
            ts.SendDiplomacyLetter(3, 17, 4, "北上東亞前預寄4封F17停戰防大阪攻城戰");
            ts.SwapCabinSlots(15, 14, "還原副官");
            LogM("★已於麻六甲預寄 4 封 F17(來島家) 停戰信，零等待重疊關島/馬尼拉航程！");
        }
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

        // 若 F17(來島家) 仍處於交戰(rel17=2)且佔大阪 T59，先靠我方杭州 T54 公會停戰，絕不硬闖 100% 敵港大阪斷糧！
        if (ts.World.Forces[17].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 17) == 2 && Pct(ts.World, 59, 17) >= 95)
        {
            sail.SailToPort(54, mode, 45, "#152→先赴杭州(T54)停戰F17");
            for (int tw = 0; tw < 3 && SchemeRules.State(ts.World, 3, 17) == 2; tw++)
            {
                for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F17停戰");
                ts.SwapCabinSlots(14, 15, "杭州寄F17停戰換華梅");
                ts.SendDiplomacyLetter(3, 17, 4, "杭州對F17停戰以便和平進大阪");
                ts.SwapCabinSlots(15, 14, "還原副官");
                for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 17) == 2; d++) ts.RestAtInn("杭州等F17停戰生效");
            }
            ts.DepartManual(true, "F17已停戰赴大阪(T59)");
        }
        sail.SailToPort(59, mode, 75, "#152→大阪(T59)");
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
        if (EmptyPct(ts.World, 54) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 54, reserveGold: 2000);
        LogM($"杭州投資完 T54我股={Pct(ts.World, 54, 3)}%");

        ts.DepartManual(true, "離杭州→澳門E279-281");
        sail.SailToPort(56, mode, 25, "杭州→澳門(T56)");
        ts.VisitFacilityForEvent(4, "澳門酒館 E279");
        ts.VisitFacilityForEvent(3, "澳門碼頭 E280");
        ts.VisitFacilityForEvent(ts.Rules.Town.IsFacilityOpen(56, 6) ? 6 : 7, "澳門總督府 E281");
        if (EmptyPct(ts.World, 56) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 56, reserveGold: 2000);
        LogM($"澳門完成 E279={ts.Session.EventRecordState(279).Completed} E280={ts.Session.EventRecordState(280).Completed} E281={ts.Session.EventRecordState(281).Completed}");

        ts.DepartManual(true, "離澳門→大阪二訪");
        sail.SailToPort(59, mode, 55, "澳門→大阪(T59)");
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

        // 若自科爾夫返航時東亞尚未登頂且長崎(T58)有廉價空股（正處科爾夫→杭州直線航路上，0 繞路！），順靠買空股省掉抵杭後繞泉州 11 天！
        if (!CampaignAfricaIndia.IsAreaFirst(ts, 5) && (ts.World.Towns[58].TownFlags & 1) != 0 && EmptyPct(ts.World, 58) >= 10 && ts.Gold >= 20000)
        {
            sail.SailToPort(58, mode, 45, "科爾夫V22→順靠長崎(T58)補東亞第一");
            CampaignMed.BuyAllEmptySharesCheapest(ts, 58, reserveGold: 2000);
            ts.DepartManual(true, "離長崎→直返杭州(T54)");
        }
        sail.SailToPort(54, mode, 45, "科爾夫V22→直返杭州(T54)");
        if (EmptyPct(ts.World, 54) > 0 && !CampaignAfricaIndia.IsAreaFirst(ts, 5))
            CampaignMed.BuyAllEmptySharesCheapest(ts, 54, reserveGold: 10000);
        if (!CampaignAfricaIndia.IsAreaFirst(ts, 5))
        {
            // 若抵達杭州現金不足 40k，先等 1 次月結再掃鄰近東亞空股港（T55 泉州 / T58 長崎 / T57 京城 / T85 那霸），一次買 100% 獨佔港遠比在非獨佔杭州磨 10 個月快 250 天！
            if (ts.Gold < 40000)
            {
                int cmEa = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                for (int d = 0; d < 32 && Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex == cmEa && ts.Gold < 45000; d++)
                    ts.RestAtInn("杭州等月結湊款掃東亞空股港");
            }
            foreach (int eaPort in new[] { 55, 60, 89, 58, 57, 59, 85, 94, 95 })
            {
                if (CampaignAfricaIndia.IsAreaFirst(ts, 5)) break;
                if ((ts.World.Towns[eaPort].TownFlags & 1) == 0 || EmptyPct(ts.World, eaPort) < 12) continue;
                if (ts.Gold < 22000) break;
                ts.DepartManual(true, $"赴東亞空股港T{eaPort}補東亞第一");
                sail.SailToPort(eaPort, mode, 25, $"→T{eaPort}({ts.World.TownStatics[eaPort].Name})");
                CampaignMed.BuyAllEmptySharesCheapest(ts, eaPort, reserveGold: 15000);
            }
            // 若仍不足東亞第一：挑我方 100% 獨佔（或最省金 CostPerInfl）的東亞港補投，絕不在 81% 非獨佔杭州空磨 8 個月！
            if (!CampaignAfricaIndia.IsAreaFirst(ts, 5))
            {
                double EaCostPerInfl(int p)
                {
                    int pct = Pct(ts.World, p, 3);
                    if (pct <= 0) return 1e9;
                    int band = Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev) / 1000 + 1;
                    return (pct >= 100 ? 10.0 : 20.0) * band * 2000.0 / pct;
                }
                int bestEa = new[] { 54, 55, 56, 57, 58, 59, 85 }
                    .Where(p => Pct(ts.World, p, 3) >= 40 && (ts.World.Towns[p].TownFlags & 2) != 0)
                    .OrderBy(EaCostPerInfl)
                    .FirstOrDefault(54);
                if (bestEa != ts.CurrentTown && EaCostPerInfl(bestEa) * 1.25 < EaCostPerInfl(54))
                {
                    ts.DepartManual(true, $"赴最省金東亞港T{bestEa}補登東亞第一");
                    sail.SailToPort(bestEa, mode, 25, $"→T{bestEa}補東亞第一");
                }
                else if (ts.CurrentTown != 54)
                {
                    ts.DepartManual(true, "返杭州補東亞第一");
                    sail.SailToPort(54, mode, 25, "→杭州(T54)");
                }
                CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 5, "東亞", maxRounds: 16);
                if (ts.CurrentTown != 54)
                {
                    ts.DepartManual(true, "東亞登第一返杭州E108");
                    sail.SailToPort(54, mode, 25, "→杭州(T54)");
                }
            }
            else if (ts.CurrentTown != 54)
            {
                ts.DepartManual(true, "返杭州E108");
                sail.SailToPort(54, mode, 25, "→杭州(T54)");
            }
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
        // 以改造確認後的旗艦實際艙室為準（避免現金不足 CancelRemodel 後對非砲室呼叫 SeatOfficer 崩潰！）
        foreach (int candPos in new[] { 10, 17, 11, 16, 12, 18, 9, 13 })
            if (ts.Rules.Deck.RoomTypeOf(candPos) == 8) flagGunSlots.Add(candPos);
        Console.WriteLine($"  [獵鯊艦隊整備] 艦數={ts.Bot.PlayerShips.Count()} 船型={sType} 旗艦砲室數={flagGunSlots.Count} 大砲id={chosenCannonId} 餘金={ts.Gold:N0}");
        ts.Submit(new SelectShipSlot(-1), "退改造");
        ts.ClearDialogs();
        ts.Submit(new SelectShipyardMenu(5), "離造船廠");
        ts.ClearDialogs();

        // 依砲擊(stat 6)由高到低挑僚艦艦長：進入 CaptainSelectView 後直接從實際可選清單 Rows 挑選，絕不指定不在視窗內的人物（如已任副官的 P16）！
        var prefCaps = ts.Rules.Deck.CompanionPool()
            .Where(p => p != 3 && p != 15 && p != 22 && p != 25 && p != 20 && p != 18 && p != 24)
            .Where(p => ts.Rules.Shipyard.CaptainRefusalLine(p) == null)
            .OrderByDescending(p => ts.Rules.Ability.GetPersonStat(p, 6, 0, 0))
            .Take(buyCount + 2).ToList();
        foreach (int p in prefCaps) EnsureOfficerOnFlagship(ts, p, $"派P{p}上甲板備選獵鯊艦長");
        var caps = new List<int>();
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
        int escortCnt = Math.Max(0, ts.Bot.PlayerShips.Count() - 1);
        for (int i = 0; i < escortCnt; i++)
        {
            ts.Submit(new SelectShipSlot(i), $"選僚艦{i}");
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen == ScreenId.CaptainSelectView && ts.Session.Screen.CaptainSelect?.Rows is { Count: > 0 } rows)
            {
                var pick = rows
                    .Where(r => r.PersonId is not (3 or 15 or 22 or 25 or 20 or 18 or 24) && ts.Rules.Shipyard.CaptainRefusalLine(r.PersonId) == null)
                    .OrderByDescending(r => ts.Rules.Ability.GetPersonStat(r.PersonId, 6, 0, 0))
                    .FirstOrDefault()
                    ?? rows
                    .Where(r => r.PersonId != 3 && ts.Rules.Shipyard.CaptainRefusalLine(r.PersonId) == null)
                    .OrderByDescending(r => ts.Rules.Ability.GetPersonStat(r.PersonId, 6, 0, 0))
                    .FirstOrDefault();
                if (pick != null)
                {
                    caps.Add(pick.PersonId);
                    ts.Submit(new SelectPerson(pick.PersonId), $"任命P{pick.PersonId}");
                }
                else
                {
                    ts.Submit(new SelectPerson(-1), "無可用艦長取消");
                }
                ts.ClearDialogs();
            }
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
            // 水手 260 人已遠超 5 艘船最低操船需求（砲擊依砲室與砲手能力而非水手數），可把續航從 ~48 日拉高至 ~68 日，徹底杜絕激戰後斷糧 CrewGoneMenu！
            bool cont = day == 0 || (initCrew + ts.Rules.Tavern.LastRecruited < 260);
            ts.Answer(cont, cont ? "續募獵鯊水手" : "足夠停募");
            ts.ClearDialogs();
            if (!cont) break;
        }
        if (ts.Session.Pending.Screen == ScreenId.CrewAllocView)
        {
            int availCrew = ts.Session.Screen.CrewAlloc!.Target;
            var ships = ts.Bot.PlayerShips.ToList();
            for (int k = ships.Count - 1; k >= 0; k--)
                ts.Submit(new AdjustCrewAlloc(k, 0), $"獵鯊水手歸零船{k}");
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
            // 若激戰消耗過多糧水（續航 < 24 日），先靠最近的獵鯊港 T{targetHuntPort} 滿補再返麻六甲，徹底杜絕 CrewGoneMenu！
            if (ts.Rules.Pier.SailableDays() < 24)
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
                // 曲射砲#1 距離 60 保持最佳舷側射界與零傷（壓到 50 反而頻繁轉向拖慢擊殺導致斷糧！）
                int optDist = longRange ? 60 : 52;
                int outerPull = longRange ? 70 : 62;
                int outerDirect = longRange ? 82 : 72;
                int innerPush = longRange ? 50 : 44;
                int panicDist = longRange ? 40 : 35;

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
                    int spdPos = sail.EstimateBattleSpeed((bearing + 64) & 255, false);
                    int spdNeg = sail.EstimateBattleSpeed((bearing - 64) & 255, false);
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
                        int spd = sail.EstimateBattleSpeed(cand, false);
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
                        int spdBonus = sail.EstimateBattleSpeed(cand, false) / 16;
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
                // 關鍵加速：海戰中同步執行 TurnSail 合法最佳帆角調帆（無死區）
                sail.TrimBattleSails(lead.Heading, allowDeadzone: false);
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
