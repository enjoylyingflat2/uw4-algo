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
        ExecuteSeg2B1(ts, sail, mode, R2Options.Baseline);
        var (rs, fs) = ts.Finish($"gem01 分段2B1完成 E127/E298 D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 2B-1 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
    }

    public static void ExecuteSeg2B1(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        int[] f19Ports = { 65, 66, 70, 67, 68, 64, 61 };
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

        var legJamSee = sail.SailToPort(64, mode, 25, "路過發現牙買加T64(不入港)", acceptDock: false);
        LogM($"路過發現牙買加 T64(耗{legJamSee.Ticks}刻) E51={ts.Session.EventRecordState(51).Completed}");

        var legT65 = sail.SailToPort(65, mode, 35, "牙買加外海→委拉克路斯(T65)");
        LogM($"首抵委拉克路斯 T65(耗{legT65.Ticks}刻) E51={ts.Session.EventRecordState(51).Completed}");

        // 2. 委拉克路斯(T65) 宣戰前空窗：賣 #83 & #54、買 #172；若開戰軍費偏低 (<270k，如未拿 #83)，趁和平先在門口花 5 天撈賣 #62/#43 (+51k) 再宣戰（零額外淨時間！）
        ts.BuyGuildItem(172, "新大陸地圖#172");
        if (Held(ts, 83)) ts.SellGuildItem(83, "#83");
        if (Held(ts, 54)) ts.SellGuildItem(54, "#54");
        // 若戰前現金 < 335,000（如未得 #83 或地中海花費偏高）：必按嚴格順序先收 #62→#43→#86→#201→#84 (+307k~403k!)，滿血 55 萬再一波滅 F19！
        if (ts.Gold < 335000 && !Held(ts, 84) && (ts.World.Items[84].Flags & 2) == 0)
        {
            LogM($"[戰前補軍費] 現金僅 {ts.Gold:N0} < 335k，趁和平按序收 #62→#43→#86→#201→#84 再一波滅 F19！");
            if (!Held(ts, 62) && (ts.World.Items[62].Flags & 2) == 0)
            {
                if ((ts.World.Items[62].Flags & 1) == 0) ts.TreatTavern("委拉克路斯戰前補軍費開 #62");
                if ((ts.World.Items[62].Flags & 1) != 0)
                {
                    ts.DepartManual(true, "戰前順撈#62補軍費");
                    sail.SailToSearchItem(62, mode, 25, "戰前海搜 #62");
                    sail.SailToPort(65, mode, 25, "#62→回委拉克路斯變現");
                    ts.SellGuildItem(62, "#62(戰前補軍費)");
                }
            }
            if (!Held(ts, 43) && (ts.World.Items[43].Flags & 2) == 0)
            {
                if ((ts.World.Items[43].Flags & 1) == 0) ts.TreatTavern("委拉克路斯戰前補軍費開 #43");
                if ((ts.World.Items[43].Flags & 1) != 0)
                {
                    ts.DepartManual(true, "戰前順撈#43補軍費");
                    sail.SailToSearchItem(43, mode, 25, "戰前海搜 #43");
                    sail.SailToPort(65, mode, 25, "#43→回委拉克路斯變現");
                    ts.SellGuildItem(43, "#43(戰前補軍費)");
                }
            }
            if (ts.Gold < 345000)
            {
                ts.DepartManual(true, "戰前和平赴哈瓦那取#86/#201/#84");
                sail.SailToPort(61, mode, 30, "委拉克路斯→哈瓦那(戰前大寶鏈)");
                if (!ts.Rules.Deck.CompanionPool().Contains(21)) ts.VisitFacilityForEvent(2, "哈瓦那造船廠試 E63 收查理(P21)");
                if (!ts.Rules.Deck.CompanionPool().Contains(21)) ts.VisitFacilityForEvent(4, "哈瓦那酒館試 E63 收查理(P21)");
                if (!ts.Rules.Deck.CompanionPool().Contains(21)) ts.VisitFacilityForEvent(0, "哈瓦那廣場試 E63 收查理(P21)");
                if ((ts.World.Items[86].Flags & 1) == 0 && !Held(ts, 86)) ts.TreatTavern("哈瓦那戰前開 #86 笛子情報");
                if ((ts.World.Items[86].Flags & 1) != 0 && !Held(ts, 86))
                {
                    ts.DepartManual(true, "戰前赴南美搜 #86");
                    if (Pct(ts.World, 71, 3) < 100 && ts.Gold > 35000)
                    {
                        sail.SailToPort(71, mode, 30, "哈瓦那→卡恩內買100%");
                        CampaignMed.BuyAllEmptySharesCheapest(ts, 71, reserveGold: 25000);
                        ts.DepartManual(true, "離卡恩內搜 #86");
                    }
                    sail.SailToSearchItem(86, mode, 30, "戰前海搜 #86 笛子");
                    sail.SailToPort(69, mode, 20, "#86→伯南布哥(T69)");
                    if ((ts.World.Items[201].Flags & 1) == 0 && !Held(ts, 201)) ts.TreatTavern("伯南布哥戰前開 #201 情報");
                    if ((ts.World.Items[201].Flags & 1) != 0 && !Held(ts, 201))
                    {
                        ts.DepartManual(true, "離伯南布哥戰前搜 #201");
                        sail.SailToSearchItem(201, mode, 60, "戰前海搜 #201");
                        sail.SailToPort(61, mode, 30, "#201→返哈瓦那變現");
                        ts.SellGuildItem(201, "#201(戰前補軍費)");
                    }
                    else
                    {
                        ts.DepartManual(true, "伯南布哥→返哈瓦那");
                        sail.SailToPort(61, mode, 55, "伯南布哥→返哈瓦那");
                    }
                }
                if (!Held(ts, 84) && (ts.World.Items[84].Flags & 2) == 0)
                {
                    bool got84Q = TryAcceptTreasureQuest(ts, 84, "哈瓦那戰前查#84尋寶委託");
                    if ((ts.World.Items[84].Flags & 1) == 0) ts.TreatTavern("哈瓦那戰前開 #84 大寶情報");
                    if ((ts.World.Items[84].Flags & 1) != 0)
                    {
                        ts.DepartManual(true, "戰前北上搜 #84 大寶");
                        sail.SailToSearchItem(84, mode, 20, "戰前海搜 #84 天佑的手鐲");
                        sail.SailToPort(61, mode, 20, "#84→返哈瓦那變現");
                        if (got84Q)
                        {
                            ts.VisitFacilityForEvent(5, "哈瓦那公會交 #84 委託 (+293k)");
                            if (Held(ts, 84)) ts.SellGuildItem(84, "#84(戰前補軍費)");
                        }
                        else ts.SellGuildItem(84, "#84(戰前補軍費)");
                    }
                }
                ts.DepartManual(true, "戰前軍費齊備返委拉克路斯宣戰F19");
                sail.SailToPort(65, mode, 25, "哈瓦那→返委拉克路斯宣戰F19");
                LogM($"[戰前補軍費完成] 滿血現金={ts.Gold:N0} 準備一波橫掃 F19！");
            }
        }
        ts.SendDiplomacyLetter(4, 19, 1, "對F19埃斯康特宣戰");
        // 收費南德 P23（委拉克路斯酒館）
        if (!ts.Rules.Deck.CompanionPool().Contains(23))
            ts.VisitFacilityForEvent(4, "委拉克路斯酒館收費南德(P23)");
        if (!ts.Rules.Deck.CompanionPool().Contains(23))
            ts.VisitFacilityForEvent(0, "委拉克路斯廣場試收費南德(P23)");

        // 趁等待宣戰生效（9 天空窗！）：把華梅(戴#111)放進參謀室(槽12)，每天檢查門值，只要 seed < 謀略就發壞話給滿股的牙買加 T64（最多 3 封，0 額外天數！）
        int jamSent = 0;
        WithHuameiAsStaff(ts, () =>
        {
            int waitWar = 0;
            while (SchemeRules.State(ts.World, 3, 19) != 2 && waitWar < 15)
            {
                if (jamSent < 3 && CanPlanToday(ts, 65) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                {
                    int s = ts.SendTavernBadmouth(19, 64, 1, $"宣戰空窗順寄牙買加T64壞話({jamSent + 1})");
                    if (s > 0) { jamSent += s; waitWar++; continue; }
                }
                ts.RestAtInn("委拉克路斯等對F19宣戰生效");
                waitWar++;
            }
            Console.WriteLine($"  [宣戰空窗] 等 {waitWar} 天，順發牙買加 T64 壞話 {jamSent} 封！");
        });
        // 出海前在參謀室留一位待命同伴（讓在途壞話結算時 StaffRole != 236！）
        SeatBestSpareInStaffRoom(ts);
        LogM($"委拉克路斯準備完 P23={ts.Rules.Deck.CompanionPool().Contains(23)} #172={Held(ts, 172)} 參謀={ts.Rules.Crew.FindFlagshipRolePerson(2)}");

        if (SchemeRules.State(ts.World, 3, 19) != 2)
            throw new InvalidOperationException($"對 F19 宣戰仍未生效！(rel={SchemeRules.State(ts.World, 3, 19)})");
        LogM($"★對 F19 正式宣戰生效！");

        // 3. 委拉克路斯 T65 壓到保底（97/3，敵3為3現役艦保底）
        WartimeBuyOutPort(ts, 65, 19, reserveGold: Math.Min(80000L, ts.Gold / 3));
        LogM("委拉克路斯 T65 首輪壓到底");

        // 4. 依序掃清陸地四外港：T66 梅利達 → T70 特盧希優 → T67 波多韋羅 → T68 馬拉開波
        // （若任何港當時敵股=0 就跳過；若滿股 0%空先在該港寄壞話開空再買！）
        int[] mainlandSweep = { 66, 70, 67, 68 };
        foreach (int pId in mainlandSweep)
        {
            if (Pct(ts.World, pId, 19) <= 0) continue;
            ts.DepartManual(true, $"離 T{ts.CurrentTown}→清 F19 外港 T{pId}");
            var leg = sail.SailToPort(pId, mode, 40, $"清 F19 外港→T{pId}({ts.World.TownStatics[pId].Name})");
            EnsureEmptyAndBuyOut(ts, pId, 19, reserveGold: 22000);
            LogM($"外港 T{pId} 清畢(耗{leg.Ticks}刻)");
        }

        // 5. 進牙買加 T64（觸發 E51 選「讓我們看看情況吧」→ 與 F18 同盟、F19 續交戰），清光 T64 的 F19 股！
        if (Pct(ts.World, 64, 19) > 0 || !ts.Session.EventRecordState(51).Completed)
        {
            ts.DepartManual(true, $"往牙買加 T64");
            var legJam = sail.SailToPort(64, mode, 40, "前往牙買加(T64)");
            // 處理 E51 若在街道或進港未自動觸發
            ts.ClearDialogs(onEventChoice: opts =>
            {
                Console.WriteLine("  [E51選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
                var wait = opts.FirstOrDefault(o => o.Text.Contains("看") || o.Text.Contains("情況"));
                return wait?.Index ?? opts[^1].Index;
            });
            EnsureEmptyAndBuyOut(ts, 64, 19, reserveGold: 20000);
            LogM($"牙買加 T64 清畢(耗{legJam.Ticks}刻) E51={ts.Session.EventRecordState(51).Completed}");
        }

        // 6. 關鍵同步戰術（牙買加 D454 起跑）：
        //    此時 T65 僅剩 3%、T67/68/64 皆 0%，只剩 T70/T66 各 10%！
        //    立刻在牙買加 T64 趁門值連發 4 封壞話瞄準首都 T65（10 天後到期！）→
        //    趁這 10 天在途期間火速掃過 T70 (100/0) → T66 (100/0) → 到 T66 時把華梅(#111)放回參謀室迎接 T65 壞話結算，
        //    在敵艦來得及反買前「T70=0、T66=0、T65=0」同步歸零，一次解散 F19！
        if (ts.World.Forces[19].CapitalTownId != 98 && Pct(ts.World, 65, 19) <= 6)
        {
            int preSent = 0;
            WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 14 && preSent < 4 && ts.World.Forces[19].CapitalTownId != 98; d++)
                {
                    if (CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int s = ts.SendTavernBadmouth(19, 65, 1, $"牙買加預發T65絕殺壞話({preSent + 1})");
                        if (s > 0) { preSent += s; continue; }
                    }
                    if (preSent >= 3) break;
                    ts.RestAtInn("等牙買加酒館門值發T65壞話");
                }
            });
            SeatBestSpareInStaffRoom(ts);
            LogM($"牙買加預發 T65 壞話 {preSent} 封完畢，立刻快掃 T70→T66 同步歸零！");
        }

        // 進入萬用「雙港同步絕殺」解散 F19 迴圈：
        //   1. 若非首都外港有 >= 2 個敵港：先清其他外港，壓縮成「首都 cap + 至多 1 個最後外港 lastOuter」
        //   2. 當只剩「首都 cap + 1 個外港 lastOuter」（或只剩首都 cap）：
        //      - 先把首都 cap 壓到保底(<=4%)，並**立刻在當前港發 4 封針對 cap 的絕殺壞話**（先不急著離開！）
        //      - 一旦 4 封針對 cap 的壞話都在途（約 10 天後到期），立刻火速飛往 lastOuter 清成 100/0，
        //        並派華梅(#111)坐鎮參謀室在 lastOuter 原地守港（若敵反買 lastOuter 當天買回 0%）迎接 cap 壞話結算！
        //      - 10 天後 cap 歸零的瞬間 lastOuter 也是 0% → 一次同步解散 F19，徹底終結乒乓！
        List<int> AllF19Ports() => Enumerable.Range(0, ts.World.Towns.Length).Where(p => Pct(ts.World, p, 19) > 0).ToList();
        int rounds = 0;
        bool f19MidWarRescued = false;
        while (ts.World.Forces[19].CapitalTownId != 98 && rounds < 22)
        {
            rounds++;
            int cap = ts.World.Forces[19].CapitalTownId;
            var allF19 = AllF19Ports();
            var dirtyOuters = allF19.Where(p => p != cap).ToList();
            int capEnemy = Pct(ts.World, cap, 19);
            int inflightToCap = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 19 && s.Kind == 8 && s.TargetTownId == cap);

            // ★戰中防破產救援：若戰中現金見底 (<38k) 且 F19 仍有 ≥2 座港或總敵股 > 15% 且 #84 尚未變現，
            //   立即赴公會港對 F19 停戰 (rel19=0) 凍結戰況 → 和平收完 #62→#43→#86→#201→#84 (+307k~403k!) → 滿血 35 萬再宣戰一波解散 F19！
            if (!f19MidWarRescued && ts.Gold < 38000 && allF19.Sum(p => Pct(ts.World, p, 19)) > 15
                && !Held(ts, 84) && (ts.World.Items[84].Flags & 2) == 0)
            {
                f19MidWarRescued = true;
                LogM($"[F19戰中防破產救援] 金={ts.Gold:N0} < 38k 且 F19 仍強，先停戰和平收大寶鏈(+300k+)再一波絕殺！");
                if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                {
                    int gp = (ts.World.Towns[61].TownFlags & 2) != 0 ? 61 : 65;
                    ts.DepartManual(true, $"赴T{gp}對F19停戰救援");
                    sail.SailToPort(gp, mode, 35, $"F19停戰救援→T{gp}");
                }
                if (ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5) && SchemeRules.State(ts.World, 3, 19) == 2 && ts.Gold >= 3000)
                {
                    for (int w = 0; w < 2 && SchemeRules.State(ts.World, 3, 19) == 2; w++)
                    {
                        for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽對F19停戰");
                        ts.SwapCabinSlots(14, 15, "寄F19停戰換華梅");
                        ts.SendDiplomacyLetter(3, 19, 4, $"對F19停戰和平補軍費(第{w + 1}波)");
                        ts.SwapCabinSlots(15, 14, "還原副官");
                        for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 19) == 2; d++) ts.RestAtInn("等F19停戰生效");
                    }
                }
                if (ts.CurrentTown != 65 && (!Held(ts, 62) && (ts.World.Items[62].Flags & 2) == 0 || !Held(ts, 43) && (ts.World.Items[43].Flags & 2) == 0))
                {
                    ts.DepartManual(true, "和平赴委拉克路斯收#62/#43");
                    sail.SailToPort(65, mode, 30, "→委拉克路斯(T65)");
                }
                if (!Held(ts, 62) && (ts.World.Items[62].Flags & 2) == 0)
                {
                    if ((ts.World.Items[62].Flags & 1) == 0) ts.TreatTavern("救援開 #62");
                    if ((ts.World.Items[62].Flags & 1) != 0) { ts.DepartManual(true, "搜#62"); sail.SailToSearchItem(62, mode, 25, "救援海搜#62"); sail.SailToPort(65, mode, 25, "#62→T65"); ts.SellGuildItem(62, "#62"); }
                }
                if (!Held(ts, 43) && (ts.World.Items[43].Flags & 2) == 0)
                {
                    if ((ts.World.Items[43].Flags & 1) == 0) ts.TreatTavern("救援開 #43");
                    if ((ts.World.Items[43].Flags & 1) != 0) { ts.DepartManual(true, "搜#43"); sail.SailToSearchItem(43, mode, 25, "救援海搜#43"); sail.SailToPort(61, mode, 25, "#43→哈瓦那"); ts.SellGuildItem(43, "#43"); }
                }
                if (ts.CurrentTown != 61) { ts.DepartManual(true, "赴哈瓦那收#86/#201/#84"); sail.SailToPort(61, mode, 30, "→哈瓦那(T61)"); }
                if (!ts.Rules.Deck.CompanionPool().Contains(21)) ts.VisitFacilityForEvent(2, "哈瓦那試E63");
                if (!ts.Rules.Deck.CompanionPool().Contains(21)) ts.VisitFacilityForEvent(4, "哈瓦那試E63");
                if (!ts.Rules.Deck.CompanionPool().Contains(21)) ts.VisitFacilityForEvent(0, "哈瓦那試E63");
                if ((ts.World.Items[86].Flags & 1) == 0 && !Held(ts, 86)) ts.TreatTavern("救援開 #86");
                if ((ts.World.Items[86].Flags & 1) != 0 && !Held(ts, 86))
                {
                    ts.DepartManual(true, "搜#86");
                    sail.SailToSearchItem(86, mode, 35, "救援海搜#86");
                    sail.SailToPort(69, mode, 35, "#86→伯南布哥(T69)");
                    if ((ts.World.Items[201].Flags & 1) == 0 && !Held(ts, 201)) ts.TreatTavern("救援開 #201");
                    if ((ts.World.Items[201].Flags & 1) != 0 && !Held(ts, 201))
                    {
                        ts.DepartManual(true, "搜#201");
                        sail.SailToSearchItem(201, mode, 60, "救援海搜#201");
                        sail.SailToPort(61, mode, 50, "#201→哈瓦那");
                        ts.SellGuildItem(201, "#201");
                    }
                    else { ts.DepartManual(true, "返哈瓦那"); sail.SailToPort(61, mode, 55, "T69→哈瓦那"); }
                }
                if (!Held(ts, 84) && (ts.World.Items[84].Flags & 2) == 0)
                {
                    bool g84 = TryAcceptTreasureQuest(ts, 84, "救援查#84委託");
                    if ((ts.World.Items[84].Flags & 1) == 0) ts.TreatTavern("救援開 #84");
                    if ((ts.World.Items[84].Flags & 1) != 0)
                    {
                        ts.DepartManual(true, "搜#84");
                        sail.SailToSearchItem(84, mode, 20, "救援海搜#84");
                        sail.SailToPort(61, mode, 20, "#84→哈瓦那");
                        if (g84) { ts.VisitFacilityForEvent(5, "交#84委託"); if (Held(ts, 84)) ts.SellGuildItem(84, "#84"); }
                        else ts.SellGuildItem(84, "#84");
                    }
                }
                if (SchemeRules.State(ts.World, 3, 19) != 2 && ts.World.Forces[19].CapitalTownId != 98)
                {
                    for (int d = 0; d < 8 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽再宣戰F19");
                    ts.SendDiplomacyLetter(4, 19, 1, "救援滿血再宣戰F19收官");
                    for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 19) != 2; d++) ts.RestAtInn("等對F19復戰生效");
                }
                LogM($"[F19戰中防破產救援完成] 滿血金={ts.Gold:N0} rel19={SchemeRules.State(ts.World, 3, 19)}，繼續一波滅 F19！");
                rounds = Math.Max(0, rounds - 6);
                continue;
            }

            // 情況 0：若有尚未探索的 F19 港（如 F19 買到 T61 哈瓦那！），無論現金多少必先航去發現（發現免錢，避免原地壞話無限跳出 0 刻空轉！）
            int unkF19 = allF19.FirstOrDefault(p => (ts.World.Towns[p].TownFlags & 2) == 0, -1);
            if (unkF19 >= 0 && ts.CurrentTown != unkF19)
            {
                ts.DepartManual(true, $"發現未探F19港 T{unkF19}");
                var legUnk = sail.SailToPort(unkF19, mode, 45, $"發現F19港→T{unkF19}", maxRetreats: 3);
                if (legUnk.AbortedByBlockade)
                {
                    int fb = new[] { 64, 70, 67, 66, 65 }.First(p => p != unkF19 && (ts.World.Towns[p].TownFlags & 2) != 0);
                    sail.SailToPort(fb, mode, 25, $"T{unkF19}封鎖改靠→T{fb}");
                }
                else if (ts.CurrentTown == unkF19 && ts.Gold >= 20000)
                {
                    EnsureEmptyAndBuyOut(ts, unkF19, 19, reserveGold: 15000);
                }
                LogM($"第{rounds}輪發現未探 F19 港 T{unkF19} 完");
                continue;
            }

            // 情況 1：還有 ≥ 2 個外港不為 0% → 先去清最大外港（絕不把 3–4 個 10–16% 港丟給壞話硬磨 28 天讓 AI 每月反買 +10% 拖乾現金！）
            bool allTinyKnown = allF19.All(p => (ts.World.Towns[p].TownFlags & 2) != 0) && dirtyOuters.Count <= 1 && allF19.Sum(p => Pct(ts.World, p, 19)) <= 12;
            if (dirtyOuters.Count >= 2 && !allTinyKnown && ts.Gold >= 20000)
            {
                int target = dirtyOuters.Contains(ts.CurrentTown) ? ts.CurrentTown : dirtyOuters.OrderByDescending(p => Pct(ts.World, p, 19)).First();
                if (ts.CurrentTown != target)
                {
                    ts.DepartManual(true, $"清多餘外港 T{target}");
                    var legOut = sail.SailToPort(target, mode, 45, $"清 F19 外港→T{target}", maxRetreats: 3);
                    if (legOut.AbortedByBlockade)
                    {
                        int fb = new[] { 66, 70, 67, 64, 61 }.First(p => p != target && (ts.World.Towns[p].TownFlags & 2) != 0);
                        sail.SailToPort(fb, mode, 25, $"T{target}封鎖改靠→T{fb}");
                        continue;
                    }
                }
                int beforeEnemy = Pct(ts.World, target, 19);
                EnsureEmptyAndBuyOut(ts, target, 19, reserveGold: 15000);
                LogM($"第{rounds}輪清外港 T{target} 完");
                if (Pct(ts.World, target, 19) < beforeEnemy) continue;
                // 若錢不夠導致 0 進展，不空轉！往下走華梅壞話融化！
            }

            // 情況 2：只剩首都 cap（以及至多 1 個外港 lastOuter）或低現金壞話模式！
            // 若首都尚未發現或敵股 > 10%（>10% 原地磨壞話常跨月導致敵人異地反買乒乓 100 天！）且現金充足，親赴壓到保底(≤4%)再 10 天一擊解散！
            if ((ts.World.Towns[cap].TownFlags & 2) == 0 || (capEnemy > 10 && ts.Gold >= 30000))
            {
                bool reachedCap = ts.CurrentTown == cap;
                if (!reachedCap)
                {
                    ts.DepartManual(true, $"赴首都 T{cap} 壓保底準備絕殺");
                    var legCap = sail.SailToPort(cap, mode, 45, $"赴 F19 首都→T{cap}", maxRetreats: 3);
                    if (legCap.AbortedByBlockade)
                    {
                        int fb = new[] { 66, 70, 67, 64, 61 }.First(p => p != cap && (ts.World.Towns[p].TownFlags & 2) != 0);
                        sail.SailToPort(fb, mode, 25, $"首都T{cap}封鎖改靠→T{fb}");
                    }
                    else reachedCap = true;
                }
                if (reachedCap)
                {
                    EnsureEmptyAndBuyOut(ts, cap, 19, reserveGold: 15000);
                    if (ts.World.Forces[19].CapitalTownId == 98) break;
                    cap = ts.World.Forces[19].CapitalTownId;
                    dirtyOuters = AllF19Ports().Where(p => p != cap).ToList();
                    if (dirtyOuters.Count >= 2) continue;
                }
            }

            if (dirtyOuters.Count == 1)
            {
                int lastOuter = dirtyOuters[0];
                bool outerKnown = (ts.World.Towns[lastOuter].TownFlags & 2) != 0;
                // 若最後外港已發現且敵股 ≤ 8%，直接留在目前安全港雙管齊下遠距壞話清零（免出港撞封鎖線！）
                if (!outerKnown || (Pct(ts.World, lastOuter, 19) > 8 && ts.Gold >= 18000))
                {
                    if (ts.CurrentTown != lastOuter)
                    {
                        ts.DepartManual(true, $"先封最後外港 T{lastOuter} 再原地絕殺首都");
                        var legLo = sail.SailToPort(lastOuter, mode, 45, $"先封最後外港→T{lastOuter}", maxRetreats: 3);
                        if (legLo.AbortedByBlockade)
                        {
                            // 優先改靠開放水域港（T64牙買加/T70特盧希優/T67波多韋羅），避免從 T61 折返 T66 撞猶加敦半島北岸沙洲！
                            int fb = new[] { 64, 70, 67, 65, 61 }
                                .Where(p => p != lastOuter && (ts.World.Towns[p].TownFlags & 2) != 0)
                                .OrderBy(p => Math.Abs(ts.Bot.PlayerFleet.PosX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.Bot.PlayerFleet.PosY - ts.World.TownStatics[p].SeaEntryY))
                                .First();
                            sail.SailToPort(fb, mode, 30, $"外港T{lastOuter}封鎖改靠→T{fb}");
                        }
                    }
                    if (ts.CurrentTown == lastOuter)
                        EnsureEmptyAndBuyOut(ts, lastOuter, 19, reserveGold: 12000);
                }
                LogM($"第{rounds}輪已處理最後外港 T{lastOuter}，原地發壞話絕殺首都 T{ts.World.Forces[19].CapitalTownId}！");
            }
            if (ts.World.Forces[19].CapitalTownId == 98) break;

            // 華梅(#111)坐鎮參謀室，在當前港（已 100/0！）對所有剩餘敵港（首都與零星反買港）集中射壞話直至 F19 徹底解散！
            WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 28 && ts.World.Forces[19].CapitalTownId != 98; d++)
                {
                    int curCap = ts.World.Forces[19].CapitalTownId;
                    if (ts.CurrentTown != curCap && Pct(ts.World, ts.CurrentTown, 19) > 0 && ts.Gold > 15000)
                        WartimeBuyOutPort(ts, ts.CurrentTown, 19, reserveGold: 12000);
                    else if (ts.CurrentTown == curCap && Pct(ts.World, curCap, 19) > 5 && ts.Gold > 15000)
                        WartimeBuyOutPort(ts, curCap, 19, reserveGold: 12000);
                    if (ts.World.Forces[19].CapitalTownId == 98) break;

                    // 若有任一其他港敵股膨脹到 > 20%（且現金充足）或未發現，跳出迴圈去實地清（確保至少推進 1 天或有行動才跳出，絕不 0 刻空轉！）
                    var allNow = AllF19Ports();
                    var bigOther = allNow.Where(p => p != ts.CurrentTown && ((ts.World.Towns[p].TownFlags & 2) == 0 || (ts.Gold >= 25000 && Pct(ts.World, p, 19) > 20))).ToList();
                    if (bigOther.Count > 0) break;

                    var remEnemy = allNow.Where(p => (ts.World.Towns[p].TownFlags & 2) != 0)
                        .OrderBy(p => p == curCap ? 0 : 1)
                        .ThenByDescending(p => Pct(ts.World, p, 19)).ToList();
                    if (remEnemy.Count == 0) break;
                    bool sent = false;
                    foreach (int tgt in remEnemy)
                    {
                        int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 19 && s.Kind == 8 && s.TargetTownId == tgt);
                        int need = Math.Clamp((Pct(ts.World, tgt, 19) + 2) / 3 + 1, 2, 4);
                        if (inF < need && ts.Gold >= 1200 && CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                        {
                            int s = ts.SendTavernBadmouth(19, tgt, 1, $"第{rounds}輪原地絕殺F19→T{tgt}({Pct(ts.World, tgt, 19)}%)");
                            if (s > 0) { sent = true; break; }
                        }
                    }
                    if (sent) continue;
                    ts.RestAtInn($"原地守港迎壞話絕殺F19(cap=T{curCap}:{Pct(ts.World, curCap, 19)}%)");
                }
            });
            SeatBestSpareInStaffRoom(ts);
            LogM($"第{rounds}輪結算完狀態");
        }

        if (ts.World.Forces[19].CapitalTownId != 98)
            throw new InvalidOperationException($"F19 尚未解散！(cap={ts.World.Forces[19].CapitalTownId})");
        LogM("★★★F19 埃斯康特軍正式解散！(舊線 D605+35)★★★");

        // 8. F19 解散後（D550）：過委拉克路斯 E127 → 完整跑完新大陸 5 件裝備寶鏈（#62 → #43 → #86笛子保留 → #201 → #84 +196.8k！）
        //    （TavernCargoRules.Rumors.cs：TryTreatEquipmentRumor 依 BonusValue 由小到大逐件給傳聞：#54(26)→#62(30)→#43(31)→#86(35)→#201(36)→#84(50)，
        //      同一海域一次只能有一件未搜傳聞，必須撈完前一件才會給下一件！）
        ts.Phase = "新大陸寶鏈與雙門";
        ts.Goal = "目標：過 E127、收查理(P21)、依序撈 #62/#43/#86(保留)/#201/#84 變現 30 萬並衝新大陸 ≥ 2,000 過 E298";

        // 8a. 先過委拉克路斯 T65 總督府 E127、補滿 T65 空股，並順手就在墨西哥灣原地開／搜近在咫尺的 #62 與 #43（比回哈瓦那來回省 ~12 天！）
        if (!ts.Session.EventRecordState(127).Completed)
        {
            if (ts.CurrentTown != 65)
            {
                ts.DepartManual(true, "前往委拉克路斯過 E127");
                sail.SailToPort(65, mode, 25, "前往委拉克路斯 E127");
            }
            ts.VisitFacilityForEvent(7, "委拉克路斯總督府 E127");
            CampaignMed.BuyAllEmptySharesCheapest(ts, 65, reserveGold: 25000);
            LogM($"委拉克路斯 E127={ts.Session.EventRecordState(127).Completed}");
        }

        // 8b. 寶鏈前兩件：#62 (Bonus=30, 墨西哥灣) 與 #43 (Bonus=31, 就在委拉克路斯門外！)
        if (!Held(ts, 62) && (ts.World.Items[62].Flags & 2) == 0)
        {
            if ((ts.World.Items[62].Flags & 1) == 0) ts.TreatTavern("委拉克路斯請全場開 #62");
            if ((ts.World.Items[62].Flags & 1) != 0)
            {
                ts.DepartManual(true, "離委拉克路斯搜 #62");
                var leg62 = sail.SailToSearchItem(62, mode, 25, "海搜 #62");
                LogM($"★取得 #62！(耗{leg62.Ticks}刻)");
                var legRet65 = sail.SailToPort(65, mode, 25, "#62→回委拉克路斯變現");
                ts.SellGuildItem(62, "#62");
                LogM($"委拉克路斯賣出 #62(耗{legRet65.Ticks}刻)");
            }
        }
        if (!Held(ts, 43) && (ts.World.Items[43].Flags & 2) == 0)
        {
            if ((ts.World.Items[43].Flags & 1) == 0) ts.TreatTavern("委拉克路斯請全場開 #43");
            if ((ts.World.Items[43].Flags & 1) != 0)
            {
                ts.DepartManual(true, "離委拉克路斯搜 #43");
                var leg43 = sail.SailToSearchItem(43, mode, 25, "海搜 #43");
                LogM($"★取得 #43！(耗{leg43.Ticks}刻)");
                var legHav43 = sail.SailToPort(61, mode, 25, "#43→赴哈瓦那變現兼收查理");
                ts.SellGuildItem(43, "#43");
                LogM($"哈瓦那賣出 #43(耗{legHav43.Ticks}刻)");
            }
        }

        // 8c. 哈瓦那 T61：收查理(P21, E63)、買空股
        if (ts.CurrentTown != 61)
        {
            ts.DepartManual(true, "前往哈瓦那收查理");
            sail.SailToPort(61, mode, 25, "前往哈瓦那");
        }
        if (!ts.Rules.Deck.CompanionPool().Contains(21))
            ts.VisitFacilityForEvent(2, "哈瓦那造船廠試 E63 收查理(P21)");
        if (!ts.Rules.Deck.CompanionPool().Contains(21))
            ts.VisitFacilityForEvent(4, "哈瓦那酒館試 E63 收查理(P21)");
        if (!ts.Rules.Deck.CompanionPool().Contains(21))
            ts.VisitFacilityForEvent(0, "哈瓦那廣場試 E63 收查理(P21)");
        CampaignMed.BuyAllEmptySharesCheapest(ts, 61, reserveGold: 20000);
        LogM($"哈瓦那收查理 P21={ts.Rules.Deck.CompanionPool().Contains(21)} T61股={Pct(ts.World, 61, 3)}%");

        // 8d. 寶鏈第三件：#86 戰士們的小鵝笛 (Bonus=35，保留不賣省 13.1k！) → 順手買卡恩內 T71(100%)、伯南布哥 T69(100%) → 開並搜 #201 (Bonus=36, +59k)！
        //     注意：即使 F19 戰中防破產已提前撈走 #86，仍必須獨立檢查 T71/T69 廉價 100% 港與 #201(+59k)，絕不可一併跳過！
        if ((ts.World.Items[86].Flags & 1) == 0 && !Held(ts, 86) && (ts.World.Items[86].Flags & 2) == 0)
            ts.TreatTavern("哈瓦那請全場開 #86 笛子情報");
        Console.WriteLine($"  [寶鏈] #86 flags={ts.World.Items[86].Flags} #201 flags={ts.World.Items[201].Flags} pos=({ts.World.Items[86].PosX},{ts.World.Items[86].PosY}) exp={(long)ts.World.PlayerPerson.SeaExp + ts.World.PlayerPerson.TradeExp}");

        bool need86 = (ts.World.Items[86].Flags & 1) != 0 && !Held(ts, 86) && (ts.World.Items[86].Flags & 2) == 0;
        bool need201 = !Held(ts, 201) && (ts.World.Items[201].Flags & 2) == 0;
        bool needSouthPorts = !opt.CaribOnlyPorts && (Pct(ts.World, 71, 3) < 100 || Pct(ts.World, 69, 3) < 100);
        if (need86 || need201 || (ts.World.Forces[3].SeaAreaInfluence[6] < 2000 && needSouthPorts))
        {
            if (need86 || (!opt.CaribOnlyPorts && Pct(ts.World, 71, 3) < 100))
            {
                ts.DepartManual(true, "前往南美卡恩內補給＋搜 #86/#201");
                var legCay = sail.SailToPort(71, mode, 35, "哈瓦那→卡恩內(T71)");
                if (!opt.CaribOnlyPorts)
                {
                    CampaignMed.BuyAllEmptySharesCheapest(ts, 71, reserveGold: 20000);
                    if (opt.Round2 && Pct(ts.World, 71, 3) >= 100 && ts.Gold > 72000)
                    {
                        int c71 = (int)ts.Rules.Investment.CalcInvestRange(71, 0);
                        int m71 = ts.Rules.Palace.MilitaryStep(71);
                        if (c71 > 0 && ts.World.Towns[71].EconomyDev < 1800 && ts.Gold > 68000 + c71)
                            ts.InvestCommercial(Math.Min(45, (int)((ts.Gold - 68000) / c71)), "R2卡恩內低檔商投預鋪NW2000");
                        if (m71 > 0 && ts.World.Towns[71].MilitaryDev < 1800 && ts.Gold > 55000 + m71)
                            ts.InvestMilitary(Math.Min(45, (int)((ts.Gold - 55000) / m71)), "R2卡恩內低檔軍投預鋪NW2000");
                    }
                }
                LogM($"卡恩內 T71 完 T71股={Pct(ts.World, 71, 3)}%(耗{legCay.Ticks}刻)");
            }
            if (need86)
            {
                ts.DepartManual(true, "離卡恩內搜 #86 笛子");
                var leg86 = sail.SailToSearchItem(86, mode, 25, "海搜 #86 笛子(+35統率，保留不賣！)");
                LogM($"★取得 #86 笛子（保留供雙隊用！）(耗{leg86.Ticks}刻)");
            }

            // 靠伯南布哥 T69 請全場開 #201 情報（CaribOnlyPorts=true 時不買 T69 股，鎖死雙隊在加勒比近海高頻印鈔！）
            if (ts.CurrentTown != 69 || ts.Session.Pending.Screen == ScreenId.OceanSceneView)
            {
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                    ts.DepartManual(true, "赴伯南布哥(T69)開#201");
                var legT69 = sail.SailToPort(69, mode, 35, "→伯南布哥(T69)");
                if (!opt.CaribOnlyPorts)
                {
                    CampaignMed.BuyAllEmptySharesCheapest(ts, 69, reserveGold: 15000);
                    if (opt.Round2 && Pct(ts.World, 69, 3) >= 100 && ts.Gold > 24000)
                    {
                        int c69 = (int)ts.Rules.Investment.CalcInvestRange(69, 0);
                        int m69 = ts.Rules.Palace.MilitaryStep(69);
                        if (c69 > 0 && ts.World.Towns[69].EconomyDev < 1800 && ts.Gold > 16000 + c69)
                            ts.InvestCommercial(Math.Min(45, (int)((ts.Gold - 16000) / c69)), "R2伯南布哥低檔商投預鋪NW2000");
                        if (m69 > 0 && ts.World.Towns[69].MilitaryDev < 1800 && ts.Gold > 12000 + m69)
                            ts.InvestMilitary(Math.Min(45, (int)((ts.Gold - 12000) / m69)), "R2伯南布哥低檔軍投預鋪NW2000");
                    }
                }
                if (need201 && (ts.World.Items[201].Flags & 1) == 0)
                    ts.TreatTavern("伯南布哥請全場開 #201 情報");
                LogM($"伯南布哥 T69 完(耗{legT69.Ticks}刻) T69股={Pct(ts.World, 69, 3)}% #201f={ts.World.Items[201].Flags}");
            }

            if (need201 && (ts.World.Items[201].Flags & 1) != 0 && !Held(ts, 201))
            {
                ts.DepartManual(true, "離伯南布哥搜 #201");
                var leg201 = sail.SailToSearchItem(201, mode, 60, "海搜 #201");
                LogM($"★取得 #201！(耗{leg201.Ticks}刻)");
                var legHav201 = sail.SailToPort(61, mode, 50, "#201→返哈瓦那");
                ts.SellGuildItem(201, "#201");
                LogM($"返哈瓦那賣 #201 完(耗{legHav201.Ticks}刻)");
            }
            else if (ts.CurrentTown != 61)
            {
                ts.DepartManual(true, "伯南布哥→返哈瓦那");
                sail.SailToPort(61, mode, 55, "伯南布哥→返哈瓦那");
            }
        }

        // 8e. 寶鏈第五件（壓軸大獎！）：#84 天佑的手鐲 (Bonus=50，就在哈瓦那北側，賣出 +196.8k / 委託 +293k！)
        if (!Held(ts, 84) && (ts.World.Items[84].Flags & 2) == 0)
        {
            bool got84Quest = TryAcceptTreasureQuest(ts, 84, "哈瓦那實驗3查#84尋寶委託");
            if ((ts.World.Items[84].Flags & 1) == 0)
                ts.TreatTavern("哈瓦那請全場開 #84 大寶情報");
            Console.WriteLine($"  [實驗3] #84 委託={got84Quest} flags={ts.World.Items[84].Flags} pos=({ts.World.Items[84].PosX},{ts.World.Items[84].PosY})");
            if ((ts.World.Items[84].Flags & 1) != 0)
            {
                ts.DepartManual(true, "離哈瓦那北上搜 #84 大寶");
                var leg84 = sail.SailToSearchItem(84, mode, 20, "海搜 #84 天佑的手鐲");
                LogM($"★取得 #84 大寶！(耗{leg84.Ticks}刻)");
                var legHav84 = sail.SailToPort(61, mode, 20, "#84→返哈瓦那變現");
                if (got84Quest)
                {
                    ts.VisitFacilityForEvent(5, "哈瓦那公會交 #84 委託 (+293k)");
                    if (Held(ts, 84)) ts.SellGuildItem(84, "#84");
                }
                else
                {
                    ts.SellGuildItem(84, "#84");
                }
                LogM($"★哈瓦那 #84 變現完成！(耗{legHav84.Ticks}刻)");
            }
        }

        // 8f. 補新大陸勢力 ≥ 2,000：
        //     ★Wave 10G：若此刻已在哈瓦那(T61)且離 2,000 僅差 ≤ 150、哈瓦那有空股且現金充裕(≥165k)，直接於哈瓦那原地買空股即時破 2,000（0 天航行，省掉 T61→T67→T61 22 天來回！）；
        //     否則精算 100% 獨佔低開發港（T67/T70/T66）單月破 2,000，留足現金讓幽靈船後當場同步開 4+4 雙地方艦隊！
        if (ts.World.Forces[3].SeaAreaInfluence[6] < 2000)
        {
            if (opt.Round2 && ts.CurrentTown == 61 && EmptyPct(ts.World, 61) > 0 && ts.Gold >= 165000)
            {
                int gapNow = 2000 - ts.World.Forces[3].SeaAreaInfluence[6];
                if (gapNow <= 150)
                {
                    int ecoMil61 = ts.World.Towns[61].EconomyDev + ts.World.Towns[61].MilitaryDev;
                    int estNeedPct = Math.Min(EmptyPct(ts.World, 61), Math.Max(1, (gapNow * 2000 + Math.Max(1, ecoMil61) - 1) / Math.Max(1, ecoMil61) + 2));
                    int shareCost61 = Math.Max(100, (ts.World.Towns[61].EconomyDev + ts.World.Towns[61].MilitaryDev) / 4);
                    // 只有花費合理（買完後留金 ≥ 190k 足夠幽靈船＋雙艦隊）才就地買空股直破 2,000！
                    if (ts.Gold - (long)estNeedPct * shareCost61 >= 190000)
                    {
                        for (int r = 0; r < 6 && ts.World.Forces[3].SeaAreaInfluence[6] < 2000 && EmptyPct(ts.World, 61) > 0 && ts.Gold >= 190000; r++)
                        {
                            int gLeft = 2000 - ts.World.Forces[3].SeaAreaInfluence[6];
                            int wantBags = Math.Clamp((gLeft * 2000 + Math.Max(1, ecoMil61) - 1) / Math.Max(1, ecoMil61) + 1, 1, Math.Min(20, EmptyPct(ts.World, 61)));
                            if (Pct(ts.World, 61, 3) == 0)
                                ts.SignContract(wantBags, $"哈瓦那原地買空股{wantBags}%零航程直破NW2000");
                            else
                            {
                                int cStep = (int)ts.Rules.Investment.CalcInvestRange(61, 0);
                                int mStep = ts.Rules.Palace.MilitaryStep(61);
                                bool useMil = mStep > 0 && (cStep <= 0 || mStep <= cStep);
                                if (useMil) ts.InvestMilitary(wantBags, $"哈瓦那原地軍投{wantBags}袋吃空股直破NW2000");
                                else ts.InvestCommercial(wantBags, $"哈瓦那原地商投{wantBags}袋吃空股直破NW2000");
                            }
                        }
                        if (ts.World.Forces[3].SeaAreaInfluence[6] >= 2000)
                            LogM($"★★★Wave10G 哈瓦那原地買空股 0 航程直破 NW={ts.World.Forces[3].SeaAreaInfluence[6]}（省 22 天來回！）★★★");
                    }
                }
            }
        }
        if (ts.World.Forces[3].SeaAreaInfluence[6] < 2000)
        {
            static int SimPoolGain(int curDev, long addedGold, bool fullOwner)
            {
                int val = curDev;
                long amt = addedGold;
                int step = fullOwner ? 10 : 20;
                while (amt > 0 && val < 9999)
                {
                    int band = val / 1000 + 1;
                    long unit = (long)band * step;
                    long take = Math.Max(1, amt / unit);
                    long room = (long)band * 1000 - val;
                    take = Math.Min(take, room);
                    val += (int)take;
                    amt -= take * unit;
                }
                return Math.Min(9999, val) - curDev;
            }

            int projectedNwGain = 0;
            int lastProjMonth = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
            int targetNwWithBuf = 2030;
            foreach (int pId in new[] { 67, 70, 66, 65, 68 })
            {
                int curM = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                if (curM != lastProjMonth) { projectedNwGain = 0; lastProjMonth = curM; }
                if (ts.World.Forces[3].SeaAreaInfluence[6] + projectedNwGain >= targetNwWithBuf) break;
                if (ts.CurrentTown != pId)
                {
                    ts.DepartManual(true, $"前往低價高倍率港 T{pId} 精算投資衝 NW2000");
                    sail.SailToPort(pId, mode, 25, $"補新大陸勢力→T{pId}");
                }
                curM = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                if (curM != lastProjMonth) { projectedNwGain = 0; lastProjMonth = curM; }
                if (ts.World.Forces[3].SeaAreaInfluence[6] + projectedNwGain >= targetNwWithBuf) break;
                // 先補滿 100% 獨佔（100% 獨佔月結換算 step=10，投資效率直接翻倍！）
                if (EmptyPct(ts.World, pId) > 0 && Pct(ts.World, pId, 3) < 100)
                    CampaignMed.BuyAllEmptySharesCheapest(ts, pId, reserveGold: 115000L);

                int needNw = targetNwWithBuf - (ts.World.Forces[3].SeaAreaInfluence[6] + projectedNwGain);
                if (needNw > 0 && Pct(ts.World, pId, 3) >= 80)
                {
                    bool full = Pct(ts.World, pId, 3) >= 100;
                    int myPct = Pct(ts.World, pId, 3);
                    long nwRes = 115000L;
                    int curEco = ts.World.Towns[pId].EconomyDev;
                    int curMil = ts.World.Towns[pId].MilitaryDev;
                    int cStep = (int)ts.Rules.Investment.CalcInvestRange(pId, 0);
                    int mStep = ts.Rules.Palace.MilitaryStep(pId);

                    // 依開發度較低者優先（先吃 band 1 的 200 金/勢力超高 CP 值！）
                    int maxBagsPerPool = pId == 66 ? 40 : 60;
                    long spentEco = 0, spentMil = 0;
                    for (int pass = 0; pass < 2 && needNw > 0; pass++)
                    {
                        bool doEco = (pass == 0) ? (curEco <= curMil) : (curEco > curMil);
                        int stepPrice = doEco ? cStep : mStep;
                        int baseDev = doEco ? curEco : curMil;
                        if (stepPrice <= 0 || ts.Gold <= nwRes + stepPrice) continue;

                        int bestBags = 0;
                        int maxAff = Math.Min(maxBagsPerPool, (int)((ts.Gold - nwRes) / stepPrice));
                        for (int b = 1; b <= maxAff; b++)
                        {
                            int dg = SimPoolGain(baseDev, (long)b * stepPrice, full);
                            int nwG = myPct * dg / 2000;
                            bestBags = b;
                            if (nwG >= needNw) break;
                        }
                        if (bestBags > 0)
                        {
                            long gBefore = ts.Gold;
                            if (doEco) ts.InvestCommercial(bestBags, $"T{pId}精算商投{bestBags}袋衝NW2000");
                            else ts.InvestMilitary(bestBags, $"T{pId}精算軍投{bestBags}袋衝NW2000");
                            int mAfter = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                            long actualSpent = Math.Max(0, gBefore - ts.Gold);
                            if (doEco) spentEco += actualSpent; else spentMil += actualSpent;
                            if (mAfter != lastProjMonth)
                            {
                                projectedNwGain = 0;
                                lastProjMonth = mAfter;
                            }
                            else
                            {
                                int dg = SimPoolGain(baseDev, actualSpent, full);
                                int nwAdd = myPct * dg / 2000;
                                projectedNwGain += nwAdd;
                            }
                            needNw = targetNwWithBuf - (ts.World.Forces[3].SeaAreaInfluence[6] + projectedNwGain);
                        }
                    }
                    Console.WriteLine($"  [精算NW2000] T{pId}({myPct}%) 商費={spentEco:N0} 軍費={spentMil:N0} 累計預估NW={ts.World.Forces[3].SeaAreaInfluence[6] + projectedNwGain} 金={ts.Gold:N0}");
                }
                LogM($"T{pId} 精算補投完");
            }
            if (ts.CurrentTown != 61)
            {
                ts.DepartManual(true, "返哈瓦那迎月結過 E298");
                sail.SailToPort(61, mode, 30, "返哈瓦那 E298");
            }
            int safeGuard = 0;
            double NwCostPerInfl(int p)
            {
                int pct = Pct(ts.World, p, 3);
                if (pct <= 0) return 1e9;
                int band = Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev) / 1000 + 1;
                return (pct >= 100 ? 10.0 : 20.0) * band * 2000.0 / pct;
            }
            while (ts.World.Forces[3].SeaAreaInfluence[6] < 2000 && safeGuard < 20)
            {
                safeGuard++;
                int gap = 2000 - ts.World.Forces[3].SeaAreaInfluence[6];
                Console.WriteLine($"  [衝NW2000] 目前={ts.World.Forces[3].SeaAreaInfluence[6]} 差={gap} 金={ts.Gold:N0} T61股={Pct(ts.World, 61, 3)}%");
                int curMonth = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                for (int d = 0; d < 32 && Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex == curMonth && ts.World.Forces[3].SeaAreaInfluence[6] < 2000; d++)
                    ts.RestAtInn("哈瓦那宿至月初結算衝NW2000");
                if (ts.World.Forces[3].SeaAreaInfluence[6] >= 2000) break;
                // 注意：絕不在此提早賣掉 #86 笛子（Seg2B2 組 #63/#64 必須靠 #86 +35 統率讓 P18 達 150！）
                // 先檢查看加勒比近港有無廉價空股可即時買（CaribOnlyPorts 時絕不買 T71/T69，除非已補 6 輪仍不足才作最後保底！）
                long emRes = safeGuard <= 2 ? 105000L : (safeGuard <= 4 ? 55000L : 8000L);
                var empPool = (opt.CaribOnlyPorts && safeGuard < 6)
                    ? new[] { 61, 64, 62, 63, 86, 66, 65, 70, 67, 68, 96 }
                    : new[] { 61, 64, 62, 63, 86, 66, 65, 70, 67, 68, 96, 71, 69 };
                int empNwPort = empPool
                    .Where(p => (ts.World.Towns[p].TownFlags & 1) != 0 && EmptyPct(ts.World, p) >= 10)
                    .OrderBy(p => p is 71 or 69 ? 1 : 0)
                    .ThenByDescending(p => EmptyPct(ts.World, p))
                    .FirstOrDefault(-1);
                if (empNwPort >= 0 && ts.Gold > emRes + 6000)
                {
                    if (ts.CurrentTown != empNwPort)
                    {
                        ts.DepartManual(true, $"赴T{empNwPort}買廉價空股即時補NW2000");
                        sail.SailToPort(empNwPort, mode, 45, $"→T{empNwPort}買空股衝NW2000");
                    }
                    CampaignMed.BuyAllEmptySharesCheapest(ts, empNwPort, reserveGold: emRes);
                    if (ts.World.Forces[3].SeaAreaInfluence[6] >= 2000)
                    {
                        if (ts.CurrentTown != 61) { ts.DepartManual(true, "NW2000達標返哈瓦那"); sail.SailToPort(61, mode, 45, "→哈瓦那E298"); }
                        break;
                    }
                }
                // 按精確每點勢力成本 NwCostPerInfl 挑新大陸最划算港補投（含 100% Band-1 的 T71/T69/T62/T63）！
                int bestNwPort = new[] { 62, 63, 86, 96, 66, 65, 70, 67, 68, 64, 61, 71, 69 }
                    .Where(p => (ts.World.Towns[p].TownFlags & 1) != 0 && Pct(ts.World, p, 3) >= 20 && (ts.World.Towns[p].TownFlags & 2) != 0)
                    .OrderBy(NwCostPerInfl)
                    .FirstOrDefault(65);
                if (ts.World.Forces[3].SeaAreaInfluence[6] < 2000 && ts.Gold > emRes + 3000 && Pct(ts.World, bestNwPort, 3) >= 20)
                {
                    if (ts.CurrentTown != bestNwPort)
                    {
                        ts.DepartManual(true, $"赴新大陸省金港T{bestNwPort}便宜補投衝NW2000");
                        sail.SailToPort(bestNwPort, mode, 45, $"→T{bestNwPort}衝NW2000");
                    }
                    int mStepB = ts.Rules.Palace.MilitaryStep(bestNwPort);
                    int cStepB = (int)ts.Rules.Investment.CalcInvestRange(bestNwPort, 0);
                    int remGap = 2025 - ts.World.Forces[3].SeaAreaInfluence[6];
                    int myPctB = Pct(ts.World, bestNwPort, 3);
                    bool fullB = myPctB >= 100;
                    for (int pass = 0; pass < 2 && remGap > 0; pass++)
                    {
                        bool doMil = (pass == 0) ? (ts.World.Towns[bestNwPort].MilitaryDev <= ts.World.Towns[bestNwPort].EconomyDev) : (ts.World.Towns[bestNwPort].MilitaryDev > ts.World.Towns[bestNwPort].EconomyDev);
                        int sp = doMil ? mStepB : cStepB;
                        int bd = doMil ? ts.World.Towns[bestNwPort].MilitaryDev : ts.World.Towns[bestNwPort].EconomyDev;
                        if (sp <= 0 || ts.Gold <= emRes + sp) continue;
                        int maxAff = Math.Min(200, (int)((ts.Gold - emRes) / sp));
                        int pickB = 0;
                        for (int b = 1; b <= maxAff; b++)
                        {
                            pickB = b;
                            if (myPctB * SimPoolGain(bd, (long)b * sp, fullB) / 2000 >= remGap) break;
                        }
                        if (pickB > 0)
                        {
                            long gb = ts.Gold;
                            if (doMil) ts.InvestMilitary(pickB, $"T{bestNwPort}精算補軍投衝NW2000");
                            else ts.InvestCommercial(pickB, $"T{bestNwPort}精算補商投衝NW2000");
                            remGap -= myPctB * SimPoolGain(bd, Math.Max(0, gb - ts.Gold), fullB) / 2000;
                        }
                    }
                    if (ts.CurrentTown != 61)
                    {
                        ts.DepartManual(true, $"T{bestNwPort}補投完返哈瓦那");
                        sail.SailToPort(61, mode, 45, $"T{bestNwPort}→哈瓦那E298");
                    }
                }
                else if (ts.Gold > emRes + 3000)
                {
                    int mStep = ts.Rules.Palace.MilitaryStep(61);
                    int cStep = (int)ts.Rules.Investment.CalcInvestRange(61, 0);
                    if (mStep > 0 && ts.Gold > emRes + mStep)
                        ts.InvestMilitary(Math.Min(40, (int)((ts.Gold - emRes) / mStep)), "哈瓦那補軍投衝NW2000");
                    if (cStep > 0 && ts.Gold > emRes + cStep)
                        ts.InvestCommercial(Math.Min(40, (int)((ts.Gold - emRes) / cStep)), "哈瓦那補商投衝NW2000");
                }
            }
        }

        // 8g. 進哈瓦那公會觸發 E298！（若前一次被其他公會事件插隊，再進一次確認）
        if (ts.CurrentTown != 61)
        {
            ts.DepartManual(true, "NW達標返哈瓦那觸發E298");
            sail.SailToPort(61, mode, 45, "→哈瓦那E298");
        }
        for (int tr = 0; tr < 2 && !ts.Session.EventRecordState(298).Completed; tr++)
            ts.VisitFacilityForEvent(5, "哈瓦那公會 E298");
        if (!ts.Session.EventRecordState(298).Completed)
            throw new InvalidOperationException($"哈瓦那 E298 未完成！(NW={ts.World.Forces[3].SeaAreaInfluence[6]}, Gold={ts.Gold})");
        LogM($"★★★分段 2B-1 完成！E127={ts.Session.EventRecordState(127).Completed} E298={ts.Session.EventRecordState(298).Completed} #86持={Held(ts, 86)} #172持={Held(ts, 172)} (舊線 D699+14 金313,610)★★★");
    }

    /// <summary>確保港有空股或我方已有股，再於戰時把目標敵國買到 0%（或首都保底）。</summary>
    public static void EnsureEmptyAndBuyOut(TapeSession ts, int townId, int enemyForceId, long reserveGold)
    {
        if (Pct(ts.World, townId, enemyForceId) <= 0) return;
        // 若我方 0% 且港 100% 滿（無空股），派華梅坐鎮參謀室等酒館門值窗口寄壞話，直到空出至少 1%！
        if (Pct(ts.World, townId, 3) == 0 && EmptyPct(ts.World, townId) == 0 && Pct(ts.World, townId, enemyForceId) > 0)
        {
            WithHuameiAsStaff(ts, () =>
            {
                int sent = 0;
                for (int d = 0; d < 30 && EmptyPct(ts.World, townId) == 0 && Pct(ts.World, townId, enemyForceId) > 0; d++)
                {
                    if (sent < 3 && CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int s = ts.SendTavernBadmouth(enemyForceId, townId, 1, $"T{townId}滿股寄壞話開空({sent + 1})");
                        if (s > 0) { sent += s; continue; }
                    }
                    ts.RestAtInn($"等T{townId}壞話窗口／開空股");
                }
            });
            SeatBestSpareInStaffRoom(ts);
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

        // 2. 戰時持續用較便宜的軍投／商投壓敵股，直到敵股歸零、達首都保底（不再下降且我股不升）或觸發資金保留
        int noProgress = 0;
        while (Pct(ts.World, townId, enemyForceId) > 0 && noProgress < 1)
        {
            int curMy = Pct(ts.World, townId, 3);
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

            int afterMy = Pct(ts.World, townId, 3);
            int afterEnemy = Pct(ts.World, townId, enemyForceId);
            if (afterMy <= curMy && afterEnemy >= curEnemy) noProgress++;
            else noProgress = 0;
        }
    }

    /// <summary>公開日曆＋可見港口商武判斷今日酒館「確定計劃」是否顯示（0 亂數）。</summary>
    public static bool CanPlanToday(TapeSession ts, int townId)
    {
        if (ts.Rules.Crew.FindFlagshipRolePerson(2) == 236) return false;
        if (ts.Gold < 1000) return false;
        if (!ts.Rules.Schemes.HasPlanRival(townId)) return false;
        var cal = Uw4.Core.Time.Calendar.At(ts.Tick);
        int years = (int)(ts.Tick / (48 * 365));
        var t = ts.World.Towns[townId];
        int seed = (t.EconomyDev + t.MilitaryDev + townId * 7 + 47 * (years + cal.MonthIndex + cal.DayInMonth)) % 600;
        return ts.Rules.Ability.GetRoleStat(2, 8, 0) > seed;
    }

    /// <summary>若華梅因遠航染病 (State≥3 致能力減半或剩 1/10)，先在旅館休養至痊癒（健康時 0 刻 0 操作）。</summary>
    public static void EnsureHuameiHealthy(TapeSession ts)
    {
        for (int heal = 0; heal < 18 && ts.World.GetPerson(3).State >= 3 && ts.IsInTownIdle(); heal++)
            ts.RestAtInn($"華梅染病休養復原能力(State={ts.World.GetPerson(3).State})");
    }

    /// <summary>暫將華梅(P3, 戴 #111) 換入參謀室執行動作，結束後換回艦長室！（若華梅染病 State=3/4 致 AbilityShort 則先在旅館休養痊癒，杜絕無法發壞話與被踢回待命區！）</summary>
    public static void WithHuameiAsStaff(TapeSession ts, Action body)
    {
        var flag = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
        int staffSlot = Array.IndexOf(flag.RoomTypes, (byte)19);
        if (staffSlot < 0) { body(); return; }
        // 若華梅因遠航疲勞染病 (State=3 能力減半 / State=4 剩 1/10) 致未達參謀室門檻，先休養至痊癒！
        for (int heal = 0; heal < 18 && !ts.Rules.Deck.CheckPlace(3, 19).Ok && ts.IsInTownIdle(); heal++)
            ts.RestAtInn($"華梅染病休養復原參謀能力(State={ts.World.GetPerson(3).State},ab={ts.Rules.Deck.AbilityIn(3, 19)})");
        int origSlot = Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)3);
        int restoreSlot = origSlot >= 0 ? origSlot : 14;
        bool moved = false;
        if (ts.World.FlagshipCabinPersonIds[staffSlot] != 3 && ts.Rules.Deck.CheckPlace(3, 19).Ok)
        {
            if (origSlot >= 0)
                ts.SwapCabinSlots(origSlot, staffSlot, "派華梅進參謀室");
            else
                MainCampaign.SeatOfficer(ts, 3, staffSlot, "自待命區派華梅進參謀室");
            moved = true;
        }
        try { body(); }
        finally
        {
            if (moved && ts.World.FlagshipCabinPersonIds[staffSlot] == 3)
                ts.SwapCabinSlots(staffSlot, restoreSlot, "華梅回艦長室");
            else if (Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)3) < 0)
                MainCampaign.SeatOfficer(ts, 3, 14, "華梅復位艦長室");
        }
    }

    /// <summary>暫將華梅(P3) 換入副官室(槽15) 寄外交文書，結束後必定歸位艦長室並還原副官！</summary>
    public static void WithHuameiAsVice(TapeSession ts, Action body)
    {
        int prevVice = ts.World.FlagshipCabinPersonIds[15];
        int origSlot = Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)3);
        int restoreSlot = origSlot >= 0 ? origSlot : 14;
        bool moved = false;
        if (ts.World.FlagshipCabinPersonIds[15] != 3)
        {
            if (origSlot >= 0)
                ts.SwapCabinSlots(origSlot, 15, "發外交信換華梅至副官");
            else
                MainCampaign.SeatOfficer(ts, 3, 15, "自待命區換華梅至副官");
            moved = true;
        }
        try { body(); }
        finally
        {
            if (moved && ts.World.FlagshipCabinPersonIds[15] == 3)
                ts.SwapCabinSlots(15, restoreSlot, "發外交信後華梅回艦長室");
            else if (Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)3) < 0)
                MainCampaign.SeatOfficer(ts, 3, 14, "華梅復位艦長室");
            if (prevVice != 236 && prevVice != 3 && ts.World.FlagshipCabinPersonIds[15] == 236 && ts.Rules.Deck.CompanionPool().Contains(prevVice))
                MainCampaign.SeatOfficer(ts, prevVice, 15, $"還原副官P{prevVice}");
        }
    }

    /// <summary>讓一位最高謀略的待命同伴站參謀室，避免在途壞話結算時參謀室無人導致失敗。</summary>
    public static void SeatBestSpareInStaffRoom(TapeSession ts)
    {
        var flag = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
        int staffSlot = Array.IndexOf(flag.RoomTypes, (byte)19);
        if (staffSlot < 0 || ts.World.FlagshipCabinPersonIds[staffSlot] != 236) return;
        var free = ts.Rules.Deck.Unassigned().Where(p => ts.Rules.Deck.CheckPlace(p, 19).Ok).ToList();
        if (free.Count == 0) return;
        int best = free.OrderByDescending(p => ts.Rules.Ability.GetPersonStat(p, 8, 19, 0)).First();
        MainCampaign.SeatOfficer(ts, best, staffSlot, $"派P{best}駐守參謀室");
    }

    /// <summary>將華梅(P3, 戴 #111) 暫換進參謀室(槽 12) 寄壞話，寄完立刻換回艦長室(槽 14)！</summary>
    public static int SendBadmouthAsHuamei(TapeSession ts, int targetForceId, int targetTownId, int count, string doing)
    {
        int sent = 0;
        WithHuameiAsStaff(ts, () =>
        {
            if (CanPlanToday(ts, ts.CurrentTown))
                sent = ts.SendTavernBadmouth(targetForceId, targetTownId, count, doing);
        });
        SeatBestSpareInStaffRoom(ts);
        return sent;
    }

    /// <summary>在當前港公會委託清單中尋找指定目標寶物(如 #84)的尋寶委託並接下。</summary>
    public static bool TryAcceptTreasureQuest(TapeSession ts, int targetItemId, string doing)
    {
        string targetName = ts.Data.Texts.ItemName(targetItemId);
        ts.Submit(new EnterFacility(5), $"{doing}：進公會");
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen != ScreenId.GuildMenu) return false;
        if (ts.Session.Pending.MenuOptions?.Any(m => m.Index == 3 && m.Enabled) != true)
        {
            // 若目前占用委託的是「已用完的舊寶物」(#124/#125/#128/#136/#142/#162/#167)，可付小額違約金中斷並重進公會刷 #84 (+96k)！
            bool hasCancel = ts.Session.Pending.MenuOptions?.Any(m => m.Index == 4 && m.Enabled) == true;
            bool obsolete = ts.ActiveDeliveryQuestItemId is 124 or 125 or 128 or 136 or 142 or 162 or 167;
            if (hasCancel && obsolete)
            {
                Console.WriteLine($"  [公會委託] 中斷已用畢舊委託 #{ts.ActiveDeliveryQuestItemId} 以騰出欄位查 #{targetItemId}！");
                ts.Submit(new SelectGuildMenu(4), $"{doing}：中斷已用畢舊委託");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認付違約金中斷舊委託"); ts.ClearDialogs(); }
                ts.ActiveDeliveryQuestItemId = null;
                if (ts.Session.Pending.Screen == ScreenId.GuildMenu) { ts.Submit(new SelectGuildMenu(5), "離公會重進刷委託"); ts.ClearDialogs(); }
                ts.Submit(new EnterFacility(5), $"{doing}：重進公會刷委託清單");
                ts.ClearDialogs();
                if (ts.Session.Pending.Screen != ScreenId.GuildMenu) return false;
            }
            if (ts.Session.Pending.MenuOptions?.Any(m => m.Index == 3 && m.Enabled) != true)
            {
                Console.WriteLine($"  [公會委託] 無可查委託（占用項=#{ts.ActiveDeliveryQuestItemId}，或本港本月無委託），略過");
                ts.Submit(new SelectGuildMenu(5), $"{doing}：離開公會");
                ts.ClearDialogs();
                return false;
            }
        }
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
