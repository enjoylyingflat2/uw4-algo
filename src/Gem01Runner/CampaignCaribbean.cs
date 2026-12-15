using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// gem01 分段 2B-1：承接 03-north-lime (D374+24 卡恩內 T71，已持 #21 萊姆、金 285,659、認識 F18/F19、E51=False)
/// → 海搜 #54 → 委拉克路斯(T65) 對 F19 宣戰、買 #172、賣 #83/#54、收費南德(P23)、對牙買加 T64 寄壞話
/// → 戰時快攻清光 F19 五外港(T66/T70/T67/T68/T64)＋壓本據 T65 至保底後壞話清零解散 F19！
/// → 哈瓦那(T61) 收查理(P21)、實驗 3（查 #84 尋寶委託 293k＋留 #86 笛子不賣省 13.1k！）
/// → 補新大陸勢力 ≥ 2,000 → 過 E127 (T65 總督府) 與 E298 (T61 公會)！
/// </summary>
public static class CampaignCaribbean
{
    public static int RunSeg2B1(BotSession.GameData data, string commit, string prefixTapePath, string outDir, SailMode mode = SailMode.LookaheadDeadzoneFullCrew, bool signEveryStep = true)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine($"=== gem01 分段 2B-1：D374+24 卡恩內 → 解散 F19 + 實驗3(#84/#86) + E127/E298 ===");
        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 分段2B1 ({mode})", commit, signEveryStep: signEveryStep);
        ts.ReplayPrefix(prefixTapePath, limitOps: null, writeToOut: true, verifyEndSig: true);
        var sail = new SailingEngine(ts);

        int[] f19Ports = { 65, 66, 70, 67, 68, 64 };
        void LogM(string tag)
        {
            int nw3 = ts.World.Forces[3].SeaAreaInfluence[6];
            int f19Cap = ts.World.Forces[19].CapitalTownId;
            int rel19 = SchemeRules.State(ts.World, 3, 19);
            string shares = string.Join(" ", f19Ports.Select(p => $"T{p}:{Pct(ts.World, p, 3)}/{Pct(ts.World, p, 19)}"));
            Console.WriteLine($"[2B1] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} NW={nw3} F19(cap={f19Cap},rel={rel19}) [{shares}]");
        }

        LogM("承接 03-north-lime 起點（卡恩內 T71）");

        // 1. 離卡恩內 → 海搜 #54 → 繞開小海域 19 港（不觸發 E51，維持 #40 休眠！）直奔委拉克路斯 T65
        ts.Phase = "加勒比早西與F19解散";
        ts.Goal = "目標：海搜 #54、委拉克路斯對 F19 宣戰並以最小傷亡清港解散 F19";
        ts.DepartManual(true, "離卡恩內搜 #54");
        var leg54 = sail.SailToSearchItem(54, mode, 25, "海搜 #54");
        LogM($"取得 #54！(耗{leg54.Ticks}刻)");

        var legT65 = sail.SailToPort(65, mode, 35, "#54→委拉克路斯(T65)");
        LogM($"首抵委拉克路斯 T65(耗{legT65.Ticks}刻) E51={ts.Session.EventRecordState(51).Completed}");

        // 2. 委拉克路斯(T65) 宣戰前空窗：寄宣戰信給 F19、買 #172、賣 #83 & #54、收 P23 費南德、查公會 #62 委託、寄 3 封壞話到牙買加 T64！
        ts.SendDiplomacyLetter(0, 19, 1, "對F19埃斯康特宣戰");
        ts.BuyGuildItem(172, "新大陸地圖#172");
        if (Held(ts, 83)) ts.SellGuildItem(83, "#83");
        if (Held(ts, 54)) ts.SellGuildItem(54, "#54");
        // 收費南德 P23（委拉克路斯酒館）
        if (!ts.Rules.Deck.CompanionPool().Contains(23))
            ts.VisitFacilityForEvent(4, "委拉克路斯酒館收費南德(P23)");
        if (!ts.Rules.Deck.CompanionPool().Contains(23))
            ts.VisitFacilityForEvent(0, "委拉克路斯廣場試收費南德(P23)");

        // 趁等待宣戰生效：先對滿股的牙買加 T64 寄 3 封壞話（華梅戴 #111 進槽 12 參謀室！）
        SendBadmouthAsHuamei(ts, 19, 64, 3, "預先對牙買加T64說壞話開空股");
        LogM($"委拉克路斯準備完 P23={ts.Rules.Deck.CompanionPool().Contains(23)} #172={Held(ts, 172)}");

        // 在委拉克路斯住宿等宣戰生效（同時觀察 #40 休眠、三敵艦狀態）
        int waitWar = 0;
        while (SchemeRules.State(ts.World, 3, 19) != 2 && waitWar < 20)
        {
            ts.RestAtInn("委拉克路斯等對F19宣戰生效");
            waitWar++;
        }
        LogM($"★對 F19 正式宣戰生效！(等{waitWar}天)");

        // 3. 委拉克路斯 T65 壓到保底（97/3，敵3為3現役艦保底）
        WartimeBuyOutPort(ts, 65, 19, reserveGold: 80000);
        LogM("委拉克路斯 T65 首輪壓到底");

        // 4. 依序掃清陸地四外港：T66 梅利達 → T70 特盧希優 → T67 波多韋羅 → T68 馬拉開波
        // （若任何港當時敵股=0 就跳過；若滿股 0%空先在該港寄壞話開空再買！）
        int[] mainlandSweep = { 66, 70, 67, 68 };
        foreach (int pId in mainlandSweep)
        {
            if (Pct(ts.World, pId, 19) <= 0) continue;
            ts.DepartManual(true, $"離 T{ts.CurrentTown}→清 F19 外港 T{pId}");
            var leg = sail.SailToPort(pId, mode, 25, $"清 F19 外港→T{pId}({ts.World.TownStatics[pId].Name})");
            EnsureEmptyAndBuyOut(ts, pId, 19, reserveGold: 50000);
            LogM($"外港 T{pId} 清畢(耗{leg.Ticks}刻)");
        }

        // 5. 進牙買加 T64（觸發 E51 選「讓我們看看情況吧」→ 與 F18 同盟、F19 續交戰），清光 T64 的 F19 股！
        if (Pct(ts.World, 64, 19) > 0 || !ts.Session.EventRecordState(51).Completed)
        {
            ts.DepartManual(true, $"往牙買加 T64");
            var legJam = sail.SailToPort(64, mode, 25, "前往牙買加(T64)");
            // 處理 E51 若在街道或進港未自動觸發
            ts.ClearDialogs(onEventChoice: opts =>
            {
                Console.WriteLine("  [E51選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
                var wait = opts.FirstOrDefault(o => o.Text.Contains("看") || o.Text.Contains("情況"));
                return wait?.Index ?? opts[^1].Index;
            });
            EnsureEmptyAndBuyOut(ts, 64, 19, reserveGold: 40000);
            LogM($"牙買加 T64 清畢(耗{legJam.Ticks}刻) E51={ts.Session.EventRecordState(51).Completed}");
        }

        // 6. 進哈瓦那 T61：收查理(P21, E63)、實驗 3（先查公會 #84 尋寶委託！再請全場開 #86/#84 情報）、簽滿空股！
        ts.DepartManual(true, "前往哈瓦那(T61)");
        var legHav1 = sail.SailToPort(61, mode, 20, "前往哈瓦那(T61)");
        // E63 收 P21 查理（造船廠／酒館／廣場）
        if (!ts.Rules.Deck.CompanionPool().Contains(21))
            ts.VisitFacilityForEvent(2, "哈瓦那造船廠試 E63 收查理(P21)");
        if (!ts.Rules.Deck.CompanionPool().Contains(21))
            ts.VisitFacilityForEvent(4, "哈瓦那酒館試 E63 收查理(P21)");
        if (!ts.Rules.Deck.CompanionPool().Contains(21))
            ts.VisitFacilityForEvent(0, "哈瓦那廣場試 E63 收查理(P21)");

        // 實驗 3：在請全場喝酒開傳聞之前，先檢查哈瓦那公會有沒有 #84 尋寶委託！
        bool got84Quest = TryAcceptTreasureQuest(ts, 84, "哈瓦那實驗3查#84尋寶委託");
        Console.WriteLine($"  [實驗3] 哈瓦那 #84 委託接取={got84Quest} | #84flags={ts.World.Items[84].Flags} #86flags={ts.World.Items[86].Flags}");
        // 請全場開 #86 笛子（與 #84 若未從委託開）
        for (int tr = 0; tr < 3 && ((ts.World.Items[86].Flags & 1) == 0 || (ts.World.Items[84].Flags & 1) == 0); tr++)
        {
            ts.TreatTavern($"哈瓦那請全場開#86/#84 ({tr + 1})");
        }
        CampaignMed.BuyAllEmptySharesCheapest(ts, 61, reserveGold: 40000);
        LogM($"哈瓦那首訪完(耗{legHav1.Ticks}刻) P21={ts.Rules.Deck.CompanionPool().Contains(21)} #86f={ts.World.Items[86].Flags} #84f={ts.World.Items[84].Flags}");

        // 7. 動態收尾解散 F19 迴圈：
        // 只要 F19 還沒解散（CapitalTownId != 98）：
        //   (a) 若有任何外港（T64/66/67/68/70）被敵艦反買回 > 0%，就飛過去清掉（同時順手對 T65 寄壞話）
        //   (b) 若外港全為 0% 但 T65 > 5%（超過保底），就去 T65 壓回保底
        //   (c) 若外港全為 0% 且 T65 <= 5%，就在當前安全港（如 T61 或 T66）連寄壞話至 T65 並等結算解散！
        int rounds = 0;
        while (ts.World.Forces[19].CapitalTownId != 98 && rounds < 12)
        {
            rounds++;
            int[] nonCap = { 66, 64, 70, 67, 68 };
            int dirtyPort = nonCap.FirstOrDefault(p => Pct(ts.World, p, 19) > 0);
            if (dirtyPort != 0)
            {
                // 出發前若在港內且 T65 敵股 > 0，順手寄 1 封壞話到 T65 省時間
                if (Pct(ts.World, 65, 19) > 0 && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    SendBadmouthAsHuamei(ts, 19, 65, 1, "出發清外港前順寄T65壞話");
                if (ts.CurrentTown != dirtyPort)
                {
                    ts.DepartManual(true, $"回掃被敵反買外港 T{dirtyPort}");
                    sail.SailToPort(dirtyPort, mode, 25, $"回掃 F19 外港→T{dirtyPort}");
                }
                EnsureEmptyAndBuyOut(ts, dirtyPort, 19, reserveGold: 20000);
                LogM($"第{rounds}輪清外港 T{dirtyPort} 完");
                continue;
            }

            // 外港全為 0%！檢查首都 T65 敵股
            int capEnemy = Pct(ts.World, 65, 19);
            if (capEnemy > 6)
            {
                if (ts.CurrentTown != 65)
                {
                    ts.DepartManual(true, "返T65壓首都敵股回保底");
                    sail.SailToPort(65, mode, 25, "返委拉克路斯壓保底");
                }
                EnsureEmptyAndBuyOut(ts, 65, 19, reserveGold: 20000);
                LogM($"第{rounds}輪 T65 壓回保底");
                continue;
            }

            // 外港皆 0%、首都 T65 在保底 (<=6%) → 連寄 4 封壞話給 T65 並住宿等 F19 解散！
            int sent = SendBadmouthAsHuamei(ts, 19, 65, 4, $"第{rounds}輪壞話解散F19(T65)");
            LogM($"第{rounds}輪對 T65 寄出 {sent} 封壞話，等待結算解散 F19");
            for (int d = 0; d < 12 && ts.World.Forces[19].CapitalTownId != 98; d++)
            {
                // 若等壞話期間有外港被敵反買，立刻中斷等待去清（但只要本輪還有未到期壞話瞄準 T65，先看清外港來得及嗎）
                ts.RestAtInn("等T65壞話結算解散F19");
                if (ts.World.Forces[19].CapitalTownId == 98) break;
                // 若只剩外港=0且在途壞話都到期了，跳出補寄
                bool anyPending = ts.World.SchemeSlots.Any(s => s.ForceA == 3 && s.ForceB == 19 && s.Kind == 8);
                if (!anyPending) break;
            }
            LogM($"第{rounds}輪等待後狀態");
        }

        if (ts.World.Forces[19].CapitalTownId != 98)
            throw new InvalidOperationException($"F19 尚未解散！(cap={ts.World.Forces[19].CapitalTownId})");
        LogM("★★★F19 埃斯康特軍正式解散！(舊線 D605+35)★★★");

        // 8. 過委拉克路斯 E127，海搜 #84 (若有情報)、#86 (留著不賣！)、#201，並推新大陸勢力 ≥ 2,000 → 哈瓦那 E298！
        ts.Phase = "新大陸雙門與實驗3";
        ts.Goal = "目標：過 E127、海搜 #84(交委託或賣出)/#86(保留做雙隊)，達新大陸 ≥ 2,000 過 E298";

        // 8a. 若 #84 有情報且尚未持有 → 順路海搜 #84，回哈瓦那交委託 (+293k!) 或賣出 (+196.8k)
        if ((ts.World.Items[84].Flags & 1) != 0 && !Held(ts, 84))
        {
            ts.DepartManual(true, "出海搜 #84");
            var leg84 = sail.SailToSearchItem(84, mode, 25, "海搜 #84");
            LogM($"★取得 #84！(耗{leg84.Ticks}刻)");
            // 順路回哈瓦那交委託或賣出
            var legHav84 = sail.SailToPort(61, mode, 25, "#84→哈瓦那變現");
            if (got84Quest)
            {
                ts.VisitFacilityForEvent(5, "哈瓦那公會交付 #84 尋寶委託 (+293k!)");
                if (Held(ts, 84)) ts.SellGuildItem(84, "#84");
            }
            else
            {
                // 沒接到委託前先看現在公會能否賣出
                ts.SellGuildItem(84, "#84");
            }
            LogM($"哈瓦那 #84 變現完(耗{legHav84.Ticks}刻)");
        }

        // 8b. 過委拉克路斯 T65 總督府 E127
        if (!ts.Session.EventRecordState(127).Completed)
        {
            if (ts.CurrentTown != 65)
            {
                ts.DepartManual(true, "前往委拉克路斯過 E127");
                sail.SailToPort(65, mode, 25, "前往委拉克路斯 E127");
            }
            ts.VisitFacilityForEvent(7, "委拉克路斯總督府 E127");
            // 順便補滿 T65 空股（幫新大陸衝 2,000）
            CampaignMed.BuyAllEmptySharesCheapest(ts, 65, reserveGold: 220000);
            LogM($"委拉克路斯 E127={ts.Session.EventRecordState(127).Completed}");
        }

        // 8c. 若尚未持有 #86 笛子 → 前往南美海搜 #86（保留在身上，之後直接給 P18/P24 組雙隊省 13.1k！）並順手買滿卡恩內 T71 (1萬金) & 伯南布哥 T69
        if (!Held(ts, 86) && (ts.World.Items[86].Flags & 1) != 0)
        {
            // 先檢查距離：若 #86 在南美一帶，中途可先靠 T71 卡恩內（超便宜 100% 拿勢力）
            ts.DepartManual(true, "前往卡恩內與海搜 #86");
            if (Pct(ts.World, 71, 3) < 100)
            {
                var legCay = sail.SailToPort(71, mode, 30, "往卡恩內買100%");
                CampaignMed.BuyAllEmptySharesCheapest(ts, 71, reserveGold: 150000);
                LogM($"卡恩內買滿 T71股={Pct(ts.World, 71, 3)}%(耗{legCay.Ticks}刻)");
                ts.DepartManual(true, "離卡恩內搜 #86");
            }
            var leg86 = sail.SailToSearchItem(86, mode, 25, "海搜 #86 笛子(+35統率)");
            LogM($"★取得 #86 笛子（保留不賣！）(耗{leg86.Ticks}刻)");

            // 順手靠伯南布哥 T69：補滿空股＋請全場聞 #201
            var legT69 = sail.SailToPort(69, mode, 20, "#86→伯南布哥(T69)");
            CampaignMed.BuyAllEmptySharesCheapest(ts, 69, reserveGold: 150000);
            if ((ts.World.Items[201].Flags & 1) == 0)
                ts.TreatTavern("伯南布哥請全場聞 #201");
            LogM($"伯南布哥 T69 完成(耗{legT69.Ticks}刻) T69股={Pct(ts.World, 69, 3)}% #201f={ts.World.Items[201].Flags}");

            if ((ts.World.Items[201].Flags & 1) != 0 && !Held(ts, 201))
            {
                ts.DepartManual(true, "離伯南布哥搜 #201");
                var leg201 = sail.SailToSearchItem(201, mode, 25, "海搜 #201");
                LogM($"★取得 #201！(耗{leg201.Ticks}刻)");
                var legBackHav = sail.SailToPort(61, mode, 30, "#201→返哈瓦那");
                ts.SellGuildItem(201, "#201");
                LogM($"返哈瓦那賣 #201 完成(耗{legBackHav.Ticks}刻)");
            }
            else
            {
                ts.DepartManual(true, "返哈瓦那");
                sail.SailToPort(61, mode, 30, "伯南布哥→返哈瓦那");
            }
        }
        else if (ts.CurrentTown != 61)
        {
            ts.DepartManual(true, "返哈瓦那 E298");
            sail.SailToPort(61, mode, 25, "返哈瓦那 E298");
        }

        // 8d. 若新大陸勢力尚未達 2,000，先看月結夠不夠，不夠就在當地/附近港補投或宿到跨月達 2,000
        if (ts.World.Forces[3].SeaAreaInfluence[6] < 2000)
        {
            // 在哈瓦那先補投資（商業/軍事皆可），或去 T70/T66 補滿空股＋投資衝月結
            foreach (int topPort in new[] { 61, 66, 70, 65 })
            {
                if (ts.World.Forces[3].SeaAreaInfluence[6] >= 2000) break;
                if (EmptyPct(ts.World, topPort) > 0)
                {
                    if (ts.CurrentTown != topPort)
                    {
                        ts.DepartManual(true, $"補空股→T{topPort}");
                        sail.SailToPort(topPort, mode, 20, $"補新大陸空股→T{topPort}");
                    }
                    CampaignMed.BuyAllEmptySharesCheapest(ts, topPort, reserveGold: 220000);
                }
            }
            if (ts.CurrentTown != 61)
            {
                ts.DepartManual(true, "返哈瓦那等/衝2000");
                sail.SailToPort(61, mode, 20, "返哈瓦那");
            }
            // 若仍 < 2000，在哈瓦那投商業/軍事累積投資池並宿到月初結算
            int safeGuard = 0;
            while (ts.World.Forces[3].SeaAreaInfluence[6] < 2000 && safeGuard < 3)
            {
                safeGuard++;
                int gap = 2000 - ts.World.Forces[3].SeaAreaInfluence[6];
                Console.WriteLine($"  [衝NW2000] 目前={ts.World.Forces[3].SeaAreaInfluence[6]} 差={gap} 金={ts.Gold:N0}");
                // 先在哈瓦那投 20 袋軍事/商業拉高投資池
                if (ts.Gold > 260000 && Pct(ts.World, 61, 3) > 0)
                {
                    int mStep = ts.Rules.Palace.MilitaryStep(61);
                    int cStep = (int)ts.Rules.Investment.CalcInvestRange(61, 0);
                    if (cStep > 0 && (mStep <= 0 || cStep <= mStep))
                        ts.InvestCommercial(Math.Min(20, (int)((ts.Gold - 220000) / Math.Max(1, cStep))), "哈瓦那商投衝NW2000");
                    else if (mStep > 0)
                        ts.InvestMilitary(Math.Min(20, (int)((ts.Gold - 220000) / Math.Max(1, mStep))), "哈瓦那軍投衝NW2000");
                }
                int curMonth = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                for (int d = 0; d < 32 && Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex == curMonth && ts.World.Forces[3].SeaAreaInfluence[6] < 2000; d++)
                    ts.RestAtInn("哈瓦那宿至月初結算衝NW2000");
            }
        }

        // 8e. 進哈瓦那公會觸發 E298！
        ts.VisitFacilityForEvent(5, "哈瓦那公會 E298");
        LogM($"★★★分段 2B-1 完成！E127={ts.Session.EventRecordState(127).Completed} E298={ts.Session.EventRecordState(298).Completed} #86持={Held(ts, 86)} #172持={Held(ts, 172)} (舊線 D699+14 金313,610)★★★");

        var (rs, fs) = ts.Finish($"gem01 分段2B1完成 E127/E298 D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 2B-1 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
    }

    /// <summary>確保港有空股或我方已有股，再於戰時把目標敵國買到 0%（或首都保底）。</summary>
    public static void EnsureEmptyAndBuyOut(TapeSession ts, int townId, int enemyForceId, long reserveGold)
    {
        if (Pct(ts.World, townId, enemyForceId) <= 0) return;
        // 若我方 0% 且港 100% 滿（無空股），先寄壞話給該敵國直到空出至少 1%！
        int badRounds = 0;
        while (Pct(ts.World, townId, 3) == 0 && EmptyPct(ts.World, townId) == 0 && Pct(ts.World, townId, enemyForceId) > 0 && badRounds < 4)
        {
            badRounds++;
            SendBadmouthAsHuamei(ts, enemyForceId, townId, 3, $"T{townId}滿股寄壞話開空");
            for (int d = 0; d < 11 && EmptyPct(ts.World, townId) == 0 && Pct(ts.World, townId, enemyForceId) > 0; d++)
                ts.RestAtInn($"等T{townId}壞話開空股");
        }
        WartimeBuyOutPort(ts, townId, enemyForceId, reserveGold);
    }

    /// <summary>戰時（已與 enemyForceId 交戰）買光目標港敵股（到 0% 或本據保底）。</summary>
    public static void WartimeBuyOutPort(TapeSession ts, int townId, int enemyForceId, long reserveGold)
    {
        if (Pct(ts.World, townId, enemyForceId) <= 0) return;
        // 1. 若我方 0% 且有空股，戰時直接簽 20 袋（會搶敵股！）
        if (Pct(ts.World, townId, 3) == 0 && EmptyPct(ts.World, townId) > 0)
        {
            int cPrice = (ts.World.Towns[townId].EconomyDev + ts.World.Towns[townId].MilitaryDev) / 4;
            int maxAfford = (int)Math.Max(0, (ts.Gold - reserveGold) / Math.Max(1, cPrice));
            int want = Math.Min(20, Math.Min(EmptyPct(ts.World, townId) + Pct(ts.World, townId, enemyForceId), maxAfford));
            if (want > 0) ts.SignContract(want, $"T{townId} 戰時簽約搶敵股");
        }
        if (Pct(ts.World, townId, 3) == 0) return;

        // 2. 戰時持續用較便宜的軍投／商投壓敵股，直到敵股歸零、達首都保底（不再下降）或觸發資金保留
        int prevEnemy = Pct(ts.World, townId, enemyForceId);
        int noDrop = 0;
        while (Pct(ts.World, townId, enemyForceId) > 0 && noDrop < 1)
        {
            int curEnemy = Pct(ts.World, townId, enemyForceId);
            int curEmpty = EmptyPct(ts.World, townId);
            int floor = ts.World.Forces[enemyForceId].CapitalTownId == townId
                ? ts.World.Fleets.Count(f => f.ForceId == enemyForceId && f.ShipInstanceIds[0] < ts.World.Ships.Length && (f.NavigationFlags & 0x80) == 0)
                : 0;
            int removable = Math.Max(0, curEnemy - floor) + curEmpty;
            if (removable <= 0) break;

            int cStep = (int)ts.Rules.Investment.CalcInvestRange(townId, 0);
            int mStep = ts.Rules.Palace.MilitaryStep(townId);
            bool useMil = mStep > 0 && (cStep <= 0 || mStep <= cStep) && (ts.Rules.Town.IsFacilityOpen(townId, 6) || ts.Rules.Town.IsFacilityOpen(townId, 7));
            int step = useMil ? mStep : cStep;
            if (step <= 0) break;
            int maxAfford = (int)Math.Max(0, (ts.Gold - reserveGold) / step);
            int want = Math.Min(20, Math.Min(removable, maxAfford));
            if (want <= 0) break;

            if (useMil) ts.InvestMilitary(want, $"T{townId} 戰時軍投壓F{enemyForceId}");
            else ts.InvestCommercial(want, $"T{townId} 戰時商投壓F{enemyForceId}");

            int afterEnemy = Pct(ts.World, townId, enemyForceId);
            if (afterEnemy >= curEnemy) noDrop++;
            else noDrop = 0;
            prevEnemy = afterEnemy;
        }
    }

    /// <summary>將華梅(P3, 戴 #111) 暫換進參謀室(槽 12) 寄壞話，寄完立刻換回艦長室(槽 14)！</summary>
    public static int SendBadmouthAsHuamei(TapeSession ts, int targetForceId, int targetTownId, int count, string doing)
    {
        var flag = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
        int staffSlot = Array.IndexOf(flag.RoomTypes, (byte)19);
        if (staffSlot < 0) throw new InvalidOperationException("旗艦沒有參謀室(19)！");
        int captainSlot = Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)3);
        bool swapped = false;
        if (ts.World.FlagshipCabinPersonIds[staffSlot] != 3 && captainSlot >= 0)
        {
            ts.SwapCabinSlots(captainSlot, staffSlot, "派華梅進參謀室");
            swapped = true;
        }
        int sent = ts.SendTavernBadmouth(targetForceId, targetTownId, count, doing);
        if (swapped)
            ts.SwapCabinSlots(staffSlot, captainSlot, "華梅回艦長室");
        return sent;
    }

    /// <summary>在當前港公會委託清單中尋找指定目標寶物(如 #84)的尋寶委託並接下。</summary>
    public static bool TryAcceptTreasureQuest(TapeSession ts, int targetItemId, string doing)
    {
        string targetName = ts.Data.Texts.ItemName(targetItemId);
        ts.Submit(new EnterFacility(5), $"{doing}：進公會");
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen != ScreenId.GuildMenu) return false;
        ts.Submit(new SelectGuildMenu(3), $"{doing}：查委託清單");
        ts.ClearDialogs();
        bool accepted = false;
        if (ts.Session.Pending.Screen == ScreenId.GuildRequestMenu && ts.Session.Pending.MenuOptions != null)
        {
            var opts = ts.Session.Pending.MenuOptions.Where(o => o.Enabled && o.Index >= 0 && !o.Text.Contains("取消") && !o.Text.Contains("離開")).ToList();
            foreach (var opt in opts)
            {
                ts.Submit(new ChooseMenuItem(opt.Index), $"{doing}：看委託 {opt.Index}:{opt.Text}");
                ts.ClearDialogs();
                var panel = ts.Session.Screen.Panel as RequestInfoPanel;
                string desc = panel?.Info.ToString() ?? "";
                Console.WriteLine($"  [公會委託] {opt.Index}:{opt.Text} => {desc.Replace('\n', ' ')}");
                if (!string.IsNullOrEmpty(targetName) && desc.Contains(targetName))
                {
                    ts.Submit(new ChooseMenuItem(0), $"{doing}：接受 {targetName} 委託");
                    ts.ClearDialogs();
                    if (ts.Session.Pending.Kind == PendingKind.YesNo)
                    {
                        ts.Answer(true, $"{doing}：確認接受 {targetName} 委託");
                        ts.ClearDialogs();
                    }
                    accepted = true;
                    break;
                }
                if (ts.Session.Pending.Screen == ScreenId.RequestInfoView)
                {
                    ts.Submit(new ChooseMenuItem(1), $"{doing}：取消此委託視窗");
                    ts.ClearDialogs();
                }
            }
            if (ts.Session.Pending.Screen == ScreenId.GuildRequestMenu)
            {
                var cancelOpt = ts.Session.Pending.MenuOptions?.LastOrDefault(o => o.Enabled);
                ts.Submit(new ChooseMenuItem(cancelOpt?.Index ?? -1), $"{doing}：退出委託清單");
                ts.ClearDialogs();
            }
        }
        if (ts.Session.Pending.Screen == ScreenId.GuildMenu)
        {
            ts.Submit(new SelectGuildMenu(5), $"{doing}：離開公會");
            ts.ClearDialogs();
        }
        return accepted;
    }

    private static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
    private static int EmptyPct(World w, int town) => Math.Max(0, 100 - w.Towns[town].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent));
    private static bool Held(TapeSession ts, int id) => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0;
}
