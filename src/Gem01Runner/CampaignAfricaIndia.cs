using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// gem01 分段 4：承接 06-north-proof-148 (3/7 證 #149/#154/#148，奧斯陸 T8 滿載 12 箱非洲軍貨：5甲冑/5洋槍/2大砲)
/// → 南下西非（綠角 T32 / 希拉雷奧湟 T72 / 聖多美 T73 / 盧安達 T33 買廉價空股衝非洲勢力 ≥ 1,000）
/// → 聖喬治(T29)：公會 E290→E291(5甲冑)→E292(5洋槍)→E293(2大砲) → 城門 E288(#165)→遺跡→街上 E99 得 #176 → 造船廠賣 2 艘臨時運輸船回復輕快雙艦！
/// → 東非（嚴禁進馬達加斯加 T74 以免觸發 E42/E44！）：開普敦 T35 → 索法拉 T34 → 莫三比克 T36 / 蒙巴薩 T75 / 摩加迪休 T37，雙港絕殺解散 F12 埃斯皮諾沙！
/// → 確保非洲第一 → 索法拉(T34) E49(#183) → 碼頭 E119(#157) → 海搜第四證 #150 (4/7)！
/// → 印度洋和平衝第一（免宣戰 F13/F14！沿途掃空股：索哥德拉/亞丁/馬斯喀特/荷姆玆/喀拉蚩/哥亞/錫蘭/馬德拉斯/加爾各答）
/// → 巴斯拉(T38) 造船廠 E274 + 公會 E276(#184) → 卡利亥特(T42) 酒館 E116(#177) + 旅館 E117(#158) → 海搜第五證 #151 (5/7)！
/// </summary>
public static class CampaignAfricaIndia
{
    private static readonly int[] WestAfricaPorts = { 32, 72, 29, 73, 33 };
    private static readonly int[] EastAfricaPorts = { 35, 34, 36, 75, 37 }; // 絕對不含 74 馬達加斯加！
    private static readonly int[] AllAfricaSafePorts = { 32, 72, 29, 73, 33, 35, 34, 36, 75, 37 };
    private static readonly int[] IndiaCoastOrder = { 76, 39, 40, 41, 38, 77, 43, 42, 44, 78, 79, 45, 46 };

    public static int RunSeg4(BotSession.GameData data, string commit, string prefixTapePath, string outDir, SailMode mode = SailMode.LookaheadDeadzoneFullCrew, bool signEveryStep = true)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine($"=== gem01 分段 4：北海奧斯陸 → 西非交12軍貨(#176) → 解散F12取非洲第四證 #150 (4/7) → 印度洋第五證 #151 (5/7) ===");
        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 分段4 ({mode})", commit, signEveryStep: signEveryStep);
        ts.ReplayPrefix(prefixTapePath, limitOps: null, writeToOut: true, verifyEndSig: true);
        var sail = new SailingEngine(ts);
        ExecuteSeg4(ts, sail, mode, R2Options.Baseline);
        var (rs, fs) = ts.Finish($"gem01 分段4完成 #150/#151(5/7) D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 4 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
    }

    public static void ExecuteSeg4(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        void LogM(string tag)
        {
            int af3 = ts.World.Forces[3].SeaAreaInfluence[2];
            int in3 = ts.World.Forces[3].SeaAreaInfluence[3];
            int f12Cap = ts.World.Forces[12].CapitalTownId;
            int rel12 = SchemeRules.State(ts.World, 3, 12);
            Console.WriteLine($"[Seg4] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} AF={af3} IN={in3} F12(cap={f12Cap},rel={rel12}) 船={ts.Bot.PlayerShips.Count()} 軍貨={CampaignNorthProof.CountCargo(ts, 93)}/{CampaignNorthProof.CountCargo(ts, 90)}/{CampaignNorthProof.CountCargo(ts, 91)}");
        }

        LogM("承接 06-north-proof-148 起點（奧斯陸 T8）");

        // 1. 奧斯陸(T8) → 綠角(T32) → 聖喬治(T29)：對西非霸主 F11 宣戰搶下聖喬治(T29)＋周邊港衝過非洲 1,000，單趟交付 12 軍貨取 #176 免走回頭路！
        ts.Phase = "非洲12軍貨與聖喬治#176";
        ts.Goal = "目標：南下西非對 F11 宣戰搶下聖喬治衝非洲勢力 ≥ 1,000，交付 12 箱軍貨過 E290–E293 與 E288/E99 取 #176";
        ts.DepartManual(true, "滿載12箱軍貨離奧斯陸南下西非");
        var legCv = sail.SailToPort(32, mode, 40, "奧斯陸→綠角(T32)");
        if (EmptyPct(ts.World, 32) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 32, reserveGold: 45000);
        if (opt.Round2 && Pct(ts.World, 32, 3) >= 40 && ts.Gold > 100000)
        {
            int cStep = (int)ts.Rules.Investment.CalcInvestRange(32, 0);
            int mStep = ts.Rules.Palace.MilitaryStep(32);
            if (cStep > 0 && ts.Gold > 65000 + cStep * 5L)
                ts.InvestCommercial(Math.Min(40, (int)((ts.Gold - 65000) / cStep)), "R2綠角便宜商投衝非洲1000");
            if (mStep > 0 && ts.Gold > 65000 + mStep * 5L)
                ts.InvestMilitary(Math.Min(40, (int)((ts.Gold - 65000) / mStep)), "R2綠角便宜軍投衝非洲1000");
        }
        LogM($"抵綠角 T32 買空股(耗{legCv.Ticks}刻)");

        ts.DepartManual(true, "赴聖喬治(T29)對F11宣戰衝非洲1000並交軍貨");
        var legSg = sail.SailToPort(29, mode, 25, "綠角→聖喬治(T29)");
        if (EmptyPct(ts.World, 29) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 29, reserveGold: 80000);
        LogM($"抵聖喬治 T29(耗{legSg.Ticks}刻，T29我={Pct(ts.World, 29, 3)}%/F11={Pct(ts.World, 29, 11)}%，F11非洲={ts.World.Forces[11].SeaAreaInfluence[2]})");

        // ★Wave 10E：先發 1 封 F11 宣戰信（佔 1 槽，0 天等待！）再同日塞入 3 封 F12 停戰信（共用剩餘 3 槽，同時飛行省 4–6 天！）
        if (ts.World.Forces[3].SeaAreaInfluence[2] < 1000 && ts.World.Forces[11].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 11) != 2)
        {
            ts.DrinkInTavern("聖喬治酒館認識F11西爾韋拉");
            for (int d = 0; d < 10 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                ts.RestAtInn("等空出文書槽對F11宣戰");
            ts.SendDiplomacyLetter(4, 11, 1, "於聖喬治優先對F11宣戰(與F12停戰併飛!)");
        }
        if (ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 2)
        {
            int freeSlots = Enumerable.Range(0, 4).Count(i => ts.World.SchemeSlots[i].Kind == SchemeRules.EmptyKind);
            if (freeSlots == 0)
            {
                for (int d = 0; d < 8 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                    ts.RestAtInn("等空槽先寄F12停戰信");
                freeSlots = Enumerable.Range(0, 4).Count(i => ts.World.SchemeSlots[i].Kind == SchemeRules.EmptyKind);
            }
            int truceCnt = Math.Clamp(freeSlots, 1, 3);
            CampaignCaribbean.EnsureHuameiHealthy(ts);
            ts.SwapCabinSlots(14, 15, "先寄F12停戰信換華梅");
            ts.SendDiplomacyLetter(3, 12, truceCnt, $"抵聖喬治同日併飛{truceCnt}封F12停戰信");
            ts.SwapCabinSlots(15, 14, "還原副官");
            LogM($"已於初抵聖喬治同日併飛 F11 宣戰＋{truceCnt} 封 F12 停戰信！");
        }

        // 若非洲勢力 < 1,000 且 F11 佔西非多數股份：先在聖喬治酒館喝一杯認識 F11，立刻對 F11 宣戰搶下聖喬治(T29)＋周邊港衝過 1,000！
        if (ts.World.Forces[3].SeaAreaInfluence[2] < 1000 && ts.World.Forces[11].CapitalTownId != 98)
        {
            if (SchemeRules.State(ts.World, 3, 11) != 2)
            {
                ts.DrinkInTavern("聖喬治酒館認識F11西爾韋拉");
                for (int d = 0; d < 10 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                    ts.RestAtInn("等空出文書槽對F11宣戰");
                ts.SendDiplomacyLetter(4, 11, 1, "於聖喬治對F11西爾韋拉宣戰搶非洲1000");
            }
            // 趁 9 天宣戰空窗：若聖喬治 T29 我方 0% 且無空股，立刻預發 3 封本地壞話開空！
            int sgBad = 0;
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 11) != 2; d++)
                {
                    if (Pct(ts.World, 29, 3) == 0 && EmptyPct(ts.World, 29) == 0 && sgBad < 3
                        && CampaignCaribbean.CanPlanToday(ts, 29) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int s = ts.SendTavernBadmouth(11, 29, 1, $"對聖喬治T29發壞話開空({sgBad + 1})");
                        if (s > 0) { sgBad += s; continue; }
                    }
                    ts.RestAtInn("聖喬治等對F11宣戰生效");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"對 F11 宣戰生效！(rel11={SchemeRules.State(ts.World, 3, 11)}，聖喬治預發壞話={sgBad}封)");

            // 戰時搶聖喬治 T29（動態保留資金：絕不可因現金 < 95k 就 0% 跳過聖喬治導致後續跨月投給 F11！）
            long sgRes = opt.Round2 ? Math.Min(65000L, Math.Max(20000L, ts.Gold / 3)) : 40000L;
            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 29, 11, reserveGold: sgRes);
            if (opt.Round2 && Pct(ts.World, 29, 3) >= 80 && ts.World.Forces[3].SeaAreaInfluence[2] < 1000 && ts.Gold > 140000)
            {
                int cStep = (int)ts.Rules.Investment.CalcInvestRange(29, 0);
                int mStep = ts.Rules.Palace.MilitaryStep(29);
                if (cStep > 0 && ts.Gold > 95000 + cStep * 5L)
                    ts.InvestCommercial(Math.Min(40, (int)((ts.Gold - 95000) / cStep)), "R2聖喬治商投(保留T73資金)");
                if (mStep > 0 && ts.Gold > 95000 + mStep * 5L)
                    ts.InvestMilitary(Math.Min(40, (int)((ts.Gold - 95000) / mStep)), "R2聖喬治軍投(保留T73資金)");
            }
            LogM($"戰時搶下聖喬治 T29 後：T29我={Pct(ts.World, 29, 3)}%/F11={Pct(ts.World, 29, 11)}%");

            // ★Wave 10E：直線南下 T29 → T73(聖多美) → T33(盧安達)，徹底消滅往西折返 T72(希拉雷奧湟 +48AF) 的 20 天大繞路與 5.7 萬金浪費！
            if (ts.World.Forces[3].SeaAreaInfluence[2] < 1000)
            {
                int[] westTargets = opt.Round2 ? new[] { 73, 33, 72 } : new[] { 72, 73, 33 };
                foreach (int wp in westTargets)
                {
                    if (ts.World.Forces[3].SeaAreaInfluence[2] >= 1000) break;
                    if (Pct(ts.World, wp, 11) <= 0 && EmptyPct(ts.World, wp) <= 0 && Pct(ts.World, wp, 3) < 80) continue;
                    ts.DepartManual(true, $"戰時搶西非 T{wp} 衝非洲1000");
                    sail.SailToPort(wp, mode, 25, $"搶西非→T{wp}({ts.World.TownStatics[wp].Name})");
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, wp, 11, reserveGold: 20000);
                    if (EmptyPct(ts.World, wp) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, wp, reserveGold: 20000);
                    // 該港開發度低（商投/軍投極便宜），直接各投足 120 袋（確保下月初穩定破 1,020，絕不因差 18 點多拖 60 天！）
                    if (Pct(ts.World, wp, 3) >= 70 && ts.Gold > 30000)
                    {
                        int cStep = (int)ts.Rules.Investment.CalcInvestRange(wp, 0);
                        int mStep = ts.Rules.Palace.MilitaryStep(wp);
                        int bags = opt.Round2 ? 120 : 40;
                        if (cStep > 0 && ts.Gold > 48000 + cStep * 5L)
                            ts.InvestCommercial(Math.Min(bags, (int)((ts.Gold - 48000) / cStep)), $"T{wp}廉價商投衝非洲1000");
                        if (mStep > 0 && ts.Gold > 48000 + mStep * 5L)
                            ts.InvestMilitary(Math.Min(bags, (int)((ts.Gold - 48000) / mStep)), $"T{wp}廉價軍投衝非洲1000");
                    }
                    LogM($"戰時搶下 T{wp}({ts.World.TownStatics[wp].Name})");
                    // R2 只要聖多美 T73 或盧安達 T33 已滿股投滿且 AF 夠下月結破千，立刻返 T29 不繞遠路去西側 T72！
                    if (opt.Round2 && wp == 73 && Pct(ts.World, 73, 3) >= 90 && ts.World.Forces[3].SeaAreaInfluence[2] >= 780) break;
                    if (opt.Round2 && wp == 33 && ts.World.Forces[3].SeaAreaInfluence[2] >= 720) break;
                }
                if (ts.CurrentTown != 29)
                {
                    ts.DepartManual(true, "返聖喬治交12軍貨");
                    sail.SailToPort(29, mode, 25, "返聖喬治(T29)");
                }
            }
            // 返聖喬治後立刻對 F11 換華梅連寄停戰信至確實停戰（否則 rel11=2 時 F11 每月狂偷回我方 T29/T72/T33 導致 AF 907→508 暴跌！）
            if (ts.World.Forces[11].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 11) == 2 && ts.World.Forces[3].SeaAreaInfluence[2] < 1000)
            {
                for (int w = 0; w < 2 && SchemeRules.State(ts.World, 3, 11) == 2 && ts.World.Forces[3].SeaAreaInfluence[2] < 1000; w++)
                {
                    for (int d = 0; d < 8 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F11停戰");
                    if (ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        ts.SwapCabinSlots(14, 15, "寄F11停戰換華梅");
                        ts.SendDiplomacyLetter(3, 11, 4, $"聖喬治寄4封F11停戰保衛西非持股(第{w + 1}波)");
                        ts.SwapCabinSlots(15, 14, "還原副官");
                    }
                    for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 11) == 2 && ts.World.Forces[3].SeaAreaInfluence[2] < 1000; d++)
                        ts.RestAtInn("等F11停戰生效鎖定西非持股");
                }
                LogM($"西非對 F11 停戰完 rel11={SchemeRules.State(ts.World, 3, 11)} AF={ts.World.Forces[3].SeaAreaInfluence[2]}");
            }
            // 1. 若還差一點到 1,000，挑我方高持股(≥70%)且最低開發度的西非港（優先 T73聖多美/T72/T33/T32，絕不在高開發 T29 燒錢 14 個月！）一次投破 1,000 再返 T29 交軍貨！
            if (ts.World.Forces[3].SeaAreaInfluence[2] < 1000)
            {
                int bestAfPort = new[] { 73, 72, 33, 32, 29 }
                    .Where(p => Pct(ts.World, p, 3) >= 70 && (ts.World.Towns[p].TownFlags & 2) != 0)
                    .OrderBy(p => Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev))
                    .FirstOrDefault(29);
                int dev29 = Math.Min(ts.World.Towns[29].EconomyDev, ts.World.Towns[29].MilitaryDev);
                int devBest = Math.Min(ts.World.Towns[bestAfPort].EconomyDev, ts.World.Towns[bestAfPort].MilitaryDev);
                if (bestAfPort != ts.CurrentTown && (Pct(ts.World, 29, 3) < 60 || devBest + 500 < dev29))
                {
                    ts.DepartManual(true, $"赴低開發高持股西非港T{bestAfPort}(dev={devBest} vs T29={dev29})衝非洲1000");
                    sail.SailToPort(bestAfPort, mode, 25, $"聖喬治→T{bestAfPort}衝AF1000");
                }
            }
            double CostPerInfl(int p)
            {
                int pct = Pct(ts.World, p, 3);
                if (pct <= 0) return 1e9;
                int band = Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev) / 1000 + 1;
                double step = pct >= 100 ? 10.0 : 20.0;
                return step * band * 2000.0 / pct;
            }
            for (int mRound = 0; mRound < 8 && ts.World.Forces[3].SeaAreaInfluence[2] < 1000; mRound++)
            {
                // 優先1：若任一西非港（T32/T72/T73/T33/T29）還有 ≥15% 廉價空股，先買空股瞬間加即時勢力（滿 100% 更讓月結倍率翻倍！）
                int empPort = new[] { 73, 72, 33, 32, 29 }
                    .Where(p => EmptyPct(ts.World, p) >= 15 && (ts.World.Towns[p].TownFlags & 2) != 0)
                    .OrderByDescending(p => Pct(ts.World, p, 3) + EmptyPct(ts.World, p) >= 100 ? 1 : 0)
                    .ThenByDescending(p => EmptyPct(ts.World, p))
                    .FirstOrDefault(-1);
                if (empPort >= 0 && ts.Gold > 65000)
                {
                    if (ts.CurrentTown != empPort)
                    {
                        ts.DepartManual(true, $"赴西非空股港T{empPort}(空{EmptyPct(ts.World, empPort)}%)速衝AF1000");
                        sail.SailToPort(empPort, mode, 25, $"T{ts.CurrentTown}→T{empPort}買空股");
                    }
                    CampaignMed.BuyAllEmptySharesCheapest(ts, empPort, reserveGold: 48000);
                    if (ts.World.Forces[3].SeaAreaInfluence[2] >= 1000) break;
                }
                // 優先2：按精確「每點勢力真實金幣成本」挑選最划算港（100%獨佔 Band1 = 200金/AF，55%非獨佔 = 727~1454金/AF！）
                int bestAfNow = new[] { 73, 72, 33, 32, 29 }
                    .Where(p => Pct(ts.World, p, 3) >= 40 && (ts.World.Towns[p].TownFlags & 2) != 0)
                    .OrderBy(CostPerInfl)
                    .FirstOrDefault(ts.CurrentTown);
                if (bestAfNow != ts.CurrentTown && CostPerInfl(bestAfNow) * 1.35 < CostPerInfl(ts.CurrentTown))
                {
                    ts.DepartManual(true, $"轉赴最省金西非港T{bestAfNow}({CostPerInfl(bestAfNow):F0} vs {CostPerInfl(ts.CurrentTown):F0}金/AF)衝AF1000");
                    sail.SailToPort(bestAfNow, mode, 25, $"T{ts.CurrentTown}→T{bestAfNow}衝AF1000");
                }
                int curT = ts.CurrentTown;
                if (EmptyPct(ts.World, curT) > 0 && ts.Gold > 55000)
                    CampaignMed.BuyAllEmptySharesCheapest(ts, curT, reserveGold: 48000);
                if (ts.World.Forces[3].SeaAreaInfluence[2] >= 1000) break;
                if (SchemeRules.State(ts.World, 3, 11) == 2 && Pct(ts.World, curT, 11) > 0 && ts.Gold > 60000)
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, curT, 11, reserveGold: 48000);
                if (Pct(ts.World, curT, 3) > 0)
                {
                    // ★雙地方艦隊鐵律：至少保留 48,000 週轉金給 #63/#64 滿艙買貨；且優先投較低 band 池！
                    long afKeep = 48000L;
                    int cStep = (int)ts.Rules.Investment.CalcInvestRange(curT, 0);
                    int mStep = ts.Rules.Palace.MilitaryStep(curT);
                    bool ecoFirst = ts.World.Towns[curT].EconomyDev <= ts.World.Towns[curT].MilitaryDev;
                    for (int pass = 0; pass < 2; pass++)
                    {
                        bool doEco = (pass == 0) ? ecoFirst : !ecoFirst;
                        int step = doEco ? cStep : mStep;
                        if (step > 0 && ts.Gold > afKeep + step)
                        {
                            int bags = Math.Min(60, (int)((ts.Gold - afKeep) / step));
                            if (doEco) ts.InvestCommercial(bags, $"T{curT}商投補非洲1000(第{mRound + 1}輪)");
                            else ts.InvestMilitary(bags, $"T{curT}軍投補非洲1000(第{mRound + 1}輪)");
                        }
                    }
                }
                for (int d = 0; d < 32 && ts.World.Forces[3].SeaAreaInfluence[2] < 1000; d++)
                    ts.RestAtInn($"T{curT}等跨月結算非洲≥1000(現{ts.World.Forces[3].SeaAreaInfluence[2]})");
            }
            if (ts.World.Forces[3].SeaAreaInfluence[2] < 1000)
                EnsureAreaFirst(ts, areaIdx: 2, "非洲", minTarget: 1000, ignoreRivals: true, maxRounds: 8);
            if (ts.CurrentTown != 29)
            {
                ts.DepartManual(true, "AF≥1000返聖喬治交軍貨");
                sail.SailToPort(29, mode, 25, "返聖喬治(T29)");
            }
        }
        if (ts.World.Forces[3].SeaAreaInfluence[2] < 1000)
            EnsureAreaFirst(ts, areaIdx: 2, "非洲", minTarget: 1000, ignoreRivals: true, maxRounds: 8);
        if (ts.World.Forces[3].SeaAreaInfluence[2] < 1000)
            throw new InvalidOperationException($"非洲勢力不足 1,000（目前 {ts.World.Forces[3].SeaAreaInfluence[2]}）！");

        // 2. 聖喬治(T29)：公會依序過 E290 → E291(5甲冑) → E292(5洋槍) → E293(2大砲) → 城門 E288 → 遺跡 → 街上 E99 得 #176！
        for (int pass = 0; pass < 6 && !ts.Session.EventRecordState(293).Completed; pass++)
        {
            ts.VisitFacilityForEvent(5, $"聖喬治公會 E290-E293 第{pass + 1}次");
            ts.ClearDialogs();
        }
        LogM($"聖喬治軍貨交付完 E290={ts.Session.EventRecordState(290).Completed} E291={ts.Session.EventRecordState(291).Completed} E292={ts.Session.EventRecordState(292).Completed} E293={ts.Session.EventRecordState(293).Completed}");
        if (!ts.Session.EventRecordState(293).Completed)
            throw new InvalidOperationException($"聖喬治未完成 E293！(軍貨餘 {CampaignNorthProof.CountCargo(ts, 93)}/{CampaignNorthProof.CountCargo(ts, 90)}/{CampaignNorthProof.CountCargo(ts, 91)})");
        if (opt.Round2 && Held(ts, 101))
        {
            ts.SellGuildItem(101, "聖喬治變現劇情寶#101(+50.8k)");
        }

        if (!Held(ts, 165))
            ts.BuyGuildItem(165, "非洲地圖#165(Seg4聖喬治補領)");
        ts.VisitFacilityForEvent(11, "聖喬治城門 E288 (#165)");
        ts.ClearDialogs();
        if (!Held(ts, 176) && ts.Rules.Town.IsFacilityOpen(29, 9))
        {
            ts.VisitFacilityForEvent(9, "聖喬治遺跡");
            ts.ClearDialogs();
        }
        if (!Held(ts, 176))
            throw new InvalidOperationException($"聖喬治未取得 #176！(E288={ts.Session.EventRecordState(288).Completed}, E99={ts.Session.EventRecordState(99).Completed})");
        LogM("★★★聖喬治取得 #176 神秘的石板上半部！！★★★");

        // 賣掉 2 艘臨時運輸船，回復輕快雙艦（旗艦 7 型 + 27 型大鷲像 #114，40/10 水手，50 日續航！）
        SellExtraCargoShipsKeepFlagAndEagle(ts);
        // 確認副官槽 15 與關鍵艙位都有人（否則公會不開文書選單 2！）
        if (ts.Rules.Crew.FindFlagshipRolePerson(1) == 236)
        {
            int vice = ts.Rules.Deck.CompanionPool().First(p => p != 3 && p != 15 && p != 22 && p != 13 && p != 18 && p != 24 && p != 26);
            MainCampaign.SeatOfficer(ts, vice, 15, $"復位P{vice}副官");
        }
        LogM($"已出售臨時運輸船，回復輕快雙艦編組 (副官=P{ts.Rules.Crew.FindFlagshipRolePerson(1)})");

        // 3. 東非：趁還在聖喬治(T29，有公會！) 先對 F12 寄 2 封停戰信（航行中自動生效、0 額外等待！），
        //    和平過境避開 F12 守港艦隊直衝索法拉(T34) 宣戰，接著順路往北搶 T36/T75/T37 再清 T35（含封鎖改道），絕不碰 T74 馬達加斯加！
        ts.Phase = "解散F12與非洲第四證#150";
        ts.Goal = "目標：和平進駐索法拉再宣戰北掃解散 F12 埃斯皮諾沙，達非洲第一過索法拉 E49/E119 海搜第四證 #150 (4/7)";

        if (ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 2)
        {
            for (int d = 0; d < 8 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                ts.RestAtInn("等空槽寄F12過境停戰信");
            ts.SwapCabinSlots(14, 15, "寄F12過境停戰信換華梅");
            ts.SendDiplomacyLetter(3, 12, 4, "對F12寄4封停戰信以和平進索法拉");
            ts.SwapCabinSlots(15, 14, "還原副官");
            LogM("已於聖喬治寄出 4 封 F12 過境停戰信（航行途中自動生效！）");
        }

        // 先靠盧安達(T33) 補滿 50 日續航，再直衝索法拉(T34)（停戰後零阻礙進港！）
        ts.DepartManual(true, "離聖喬治赴盧安達T33");
        sail.SailToPort(33, mode, 25, "聖喬治→盧安達(T33)");
        if (EmptyPct(ts.World, 33) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 33, reserveGold: 80000);
        for (int d = 0; d < 8 && ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 2; d++)
            ts.RestAtInn("盧安達等F12過境停戰生效");
        LogM($"抵盧安達 T33 補滿 (rel12={SchemeRules.State(ts.World, 3, 12)})，準備進軍東非 F12=[{string.Join(',', AllAfricaSafePorts.Where(p => Pct(ts.World, p, 12) > 0).Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");

        // 若停戰仍未落地且索法拉 100% 滿股：先靠開普敦 T35 (<100%，絕不撞攻城戰！) 搶下 T35 並發壞話開索法拉缺口再進 T34！
        if (ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 2 && Pct(ts.World, 34, 12) >= 100 && Pct(ts.World, 35, 12) < 100)
        {
            ts.DepartManual(true, "F12仍交戰且T34滿股→先靠開普敦T35開缺");
            sail.SailToPort(35, mode, 35, "盧安達→開普敦(T35)");
            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 35, 12, reserveGold: 55000);
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 14 && Pct(ts.World, 34, 12) >= 100 && ts.World.Forces[12].CapitalTownId != 98; d++)
                {
                    if ((ts.World.Towns[34].TownFlags & 2) != 0
                        && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 8 && s.TargetTownId == 34) < 3
                        && CampaignCaribbean.CanPlanToday(ts, 35) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        if (ts.SendTavernBadmouth(12, 34, 1, "開普敦發T34開缺壞話") > 0) continue;
                    }
                    ts.RestAtInn("開普敦等T34壞話開缺");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
        }
        ts.DepartManual(true, "直航索法拉(T34)");
        sail.SailToPort(34, mode, 45, "→索法拉(T34)");
        if (EmptyPct(ts.World, 34) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 34, reserveGold: 80000);
        LogM($"★零阻礙抵索法拉 T34！F12=[{string.Join(',', AllAfricaSafePorts.Where(p => Pct(ts.World, p, 12) > 0).Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");

        // 若抵索法拉時處於和平期(rel12=0)但軍費不足 (<260k) 且 F12 總持股仍高 (≥200%)：
        // 趁和平期領雙地方艦隊月收兼免費壞話把東非滿股港削到 <85%，滿血再開戰一波 50 天滅 F12（杜絕窮兵打地鼠 900 天！）
        int f12InitTotalPct = AllAfricaSafePorts.Sum(p => Pct(ts.World, p, 12));
        if (ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 0 && f12InitTotalPct >= 200 && ts.Gold < 260000)
        {
            LogM($"[東非戰前和平蓄款兼融化] 金={ts.Gold:N0} < 260k，F12總股={f12InitTotalPct}%，先於和平期蓄款兼免費壞話削東非港！");
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 95 && ts.Gold < 260000 && ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 0; d++)
                {
                    bool sent = false;
                    foreach (int bt in new[] { 34, 36, 75, 37, 35 })
                    {
                        if ((ts.World.Towns[bt].TownFlags & 2) == 0 || Pct(ts.World, bt, 12) <= 20) continue;
                        if (ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 8 && s.TargetTownId == bt) < 3
                            && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                        {
                            if (ts.SendTavernBadmouth(12, bt, 1, $"東非戰前和平削T{bt}({Pct(ts.World, bt, 12)}%)") > 0) { sent = true; break; }
                        }
                    }
                    if (sent) continue;
                    ts.RestAtInn($"索法拉和平蓄F12軍費兼融化({ts.Gold:N0}/260,000)");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"[東非戰前和平準備完] 金={ts.Gold:N0} F12=[{string.Join(',', AllAfricaSafePorts.Where(p => Pct(ts.World, p, 12) > 0).Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");
        }

        // 於索法拉公會對 F12 宣戰，趁 9 天空窗預發 3 封索法拉壞話開空，宣戰當天立刻壓到底！
        if (ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) != 2)
        {
            for (int d = 0; d < 10 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                ts.RestAtInn("索法拉等空槽對F12宣戰");
            ts.SendDiplomacyLetter(4, 12, 1, "於索法拉對F12宣戰絕殺");
            int sofBad = 0;
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 12) != 2; d++)
                {
                    if (Pct(ts.World, 34, 3) == 0 && EmptyPct(ts.World, 34) == 0 && sofBad < 3
                        && CampaignCaribbean.CanPlanToday(ts, 34) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int s = ts.SendTavernBadmouth(12, 34, 1, $"索法拉開空壞話({sofBad + 1})");
                        if (s > 0) { sofBad += s; continue; }
                    }
                    // 趁宣戰等待空窗，預先對已發現且 100% 滿股的東非港(T36/T75/T37)各發 1 封壞話開缺口，徹底杜絕戰時進港撞 100% 攻城戰！
                    bool sentPre = false;
                    foreach (int fp in new[] { 36, 75, 37 })
                    {
                        if ((ts.World.Towns[fp].TownFlags & 2) != 0 && Pct(ts.World, fp, 12) >= 100
                            && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 8 && s.TargetTownId == fp) < 2
                            && CampaignCaribbean.CanPlanToday(ts, 34) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                        {
                            if (ts.SendTavernBadmouth(12, fp, 1, $"索法拉宣戰窗預開T{fp}缺口") > 0) { sentPre = true; break; }
                        }
                    }
                    if (sentPre) continue;
                    ts.RestAtInn("索法拉等對F12宣戰生效");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"索法拉對 F12 宣戰生效！(rel12={SchemeRules.State(ts.World, 3, 12)})");
        }
        if (ts.World.Forces[12].CapitalTownId != 98 && Pct(ts.World, 34, 12) > 0)
        {
            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 34, 12, reserveGold: 55000);
            LogM("索法拉 T34 首輪壓到底");
        }

        bool TrySailAndClearF12Port(int pId, int maxDays, int maxRetreats)
        {
            // 戰時進 100% 敵港會觸發攻城戰 (status=27) 無法靠港！出發前若仍在港內且目標 100% 滿股，先發壞話開缺 (<100%) 再出發！
            if (ts.IsInTownIdle() && SchemeRules.State(ts.World, 3, 12) == 2
                && Pct(ts.World, pId, 12) >= 100 && (ts.World.Towns[pId].TownFlags & 2) != 0)
            {
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < 14 && Pct(ts.World, pId, 12) >= 100 && ts.World.Forces[12].CapitalTownId != 98; d++)
                    {
                        int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 8 && s.TargetTownId == pId);
                        if (inF < 2 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                        {
                            if (ts.SendTavernBadmouth(12, pId, 1, $"出發前開T{pId}缺口防攻城戰") > 0) continue;
                        }
                        ts.RestAtInn($"等T{pId}壞話開缺(<100%)再啟航");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            }
            if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                ts.DepartManual(true, $"赴東非 T{pId} 清 F12");
            var leg = sail.SailToPort(pId, mode, maxDays, $"清 F12→T{pId}({ts.World.TownStatics[pId].Name})", maxRetreats: maxRetreats);
            if (leg.AbortedByBlockade) return false;
            if (ts.World.Forces[12].CapitalTownId != 98 && (Pct(ts.World, pId, 12) > 0 || EmptyPct(ts.World, pId) > 0))
            {
                // 優先立刻把本港壓到底（保留 32k 給雙地方艦隊買貨週轉，確保 T36 等東非港一次清光不留 33% 尾巴！）
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, pId, 12, reserveGold: 32000);
                // 若敵股仍 > 20% 且現金真的見底，最多等 1 次月結（≤31天）補壓一次！
                if (Pct(ts.World, pId, 12) > 20 && ts.World.Forces[12].CapitalTownId != 98 && ts.Gold < 75000)
                {
                    for (int d = 0; d < 32 && ts.Gold < 85000 && ts.World.Forces[12].CapitalTownId != 98; d++)
                        ts.RestAtInn($"T{pId}等月結補壓剩餘敵股({Pct(ts.World, pId, 12)}%)");
                    if (ts.World.Forces[12].CapitalTownId != 98 && Pct(ts.World, pId, 12) > 0)
                        CampaignCaribbean.EnsureEmptyAndBuyOut(ts, pId, 12, reserveGold: 32000);
                }
            }
            LogM($"東非清港 T{pId}({ts.World.TownStatics[pId].Name}) 完 | F12=[{string.Join(',', AllAfricaSafePorts.Where(p => Pct(ts.World, p, 12) > 0).Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");
            return true;
        }

        // ★R2 救命大招：若在東非清 F12 途中現金 < 120,000 且紅海大寶 #71 (+180,400 金!) 尚未撈取，
        // 立刻趁在摩加迪休(T37) 附近花 5 天順路撈取 #71 並於亞丁(T39)/摩加迪休變現 +18 萬現金，單波碾碎 F12 絕不拉鋸 200 天！
        bool redSea71Collected = (ts.World.Items[71].Flags & 2) != 0;
        void TryEarlyCashRedSea71()
        {
            if (!opt.Round2 || redSea71Collected || Held(ts, 71)) return;
            if ((ts.World.Items[71].Flags & 2) != 0) { redSea71Collected = true; return; }
            if ((ts.World.Items[71].Flags & 1) == 0 && ts.CurrentTown == 37)
            {
                ts.TreatTavern("摩加迪休開紅海大寶#71情報");
            }
            if ((ts.World.Items[71].Flags & 1) == 0) return;
            if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                ts.DepartManual(true, "R2東非缺錢→順路5天北撈紅海#71(+18萬金!)");
            sail.SailToSearchItem(71, mode, 25, "海搜紅海大寶 #71");
            if (Held(ts, 71))
            {
                redSea71Collected = true;
                // 摩加迪休 T37 與亞丁 T39 都沒有公會！直返我方已開港的索法拉(T34，有公會!) 變現 #71 (+180,400金)！
                int sellPort = ts.Rules.Town.IsFacilityOpen(34, 5) ? 34 : 38;
                sail.SailToPort(sellPort, mode, 50, $"#71→T{sellPort}公會變現+18萬");
                if (ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                    ts.SellGuildItem(71, "紅海大寶#71(+18萬軍費!)");
                LogM($"★★★R2 提前變現紅海大寶 #71 (+180,400金) 注入東非 F12 閃電戰軍費！！(T{ts.CurrentTown})★★★");
            }
        }

        // 首輪先南下開普敦(T35，無敵艦攔阻) → 再由南往北 T36(莫三比克) → T75(蒙巴薩) → T37(摩加迪休)，不走回頭路！
        var blockadedPorts = new HashSet<int>();
        foreach (int pId in new[] { 35, 36, 75, 37 })
        {
            if (ts.World.Forces[12].CapitalTownId == 98) break;
            if (Pct(ts.World, pId, 12) <= 0 && EmptyPct(ts.World, pId) <= 0) continue;
            // 低續航護欄：連遇封鎖絕不在海上耗到斷糧觸發 CrewGoneMenu！剩餘續航 < 22 天立即強制返靠索法拉(T34)補給！
            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView && ts.Rules.Pier.SailableDays() < 22)
            {
                sail.SailToPort(34, mode, 30, "東非低續航強制返靠索法拉(T34)補給");
                ts.SupplyAtPier("東非緊急補給");
            }
            if (!TrySailAndClearF12Port(pId, maxDays: 55, maxRetreats: 3))
                blockadedPorts.Add(pId);
        }
        // 實測：紅海大寶 #71 (+180k) 保留給印度洋 T42+T38 閃電搶股最穩（東非提早變現會多繞 40 天且讓印度洋缺錢卡死！）
        if (false && ts.World.Forces[12].CapitalTownId != 98 && ts.CurrentTown == 37 && ts.Gold < 140000)
            TryEarlyCashRedSea71();
        // 若仍在海上（最後一港被封鎖），先進最近的安全港（低續航時直強制進索法拉 T34 不撤退，杜絕 CrewGoneMenu！）
        if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
        {
            if (ts.Rules.Pier.SailableDays() < 22)
            {
                sail.SailToPort(34, mode, 30, "東非低續航強制進索法拉(T34)");
            }
            else
            {
                var safeCands = new[] { 34, 37, 35, 75, 36 }
                    .OrderBy(p => Pct(ts.World, p, 12) == 0 ? 0 : 1)
                    .ThenBy(p => Math.Abs(ts.Bot.PlayerFleet.PosX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.Bot.PlayerFleet.PosY - ts.World.TownStatics[p].SeaEntryY))
                    .ToList();
                foreach (int sd in safeCands)
                {
                    if (ts.Rules.Pier.SailableDays() < 20) break;
                    var legSd = sail.SailToPort(sd, mode, 45, $"改靠安全港→T{sd}", maxRetreats: 3);
                    if (!legSd.AbortedByBlockade) break;
                }
                if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                    sail.SailToPort(34, mode, 30, "強制靠安全港→索法拉(T34)");
            }
        }

        // 萬用「雙港同步絕殺」解散 F12（支援處理 F12 遷都 T74 馬達加斯加＋缺錢停戰凍港防 800 天打地鼠！）
        List<int> AllF12Ports() => Enumerable.Range(0, ts.World.Towns.Length).Where(p => Pct(ts.World, p, 12) > 0).ToList();
        int f12Rounds = 0;
        int f12TruceWaves = 0;
        var skipUntilRound = new Dictionary<int, int>();
        while (ts.World.Forces[12].CapitalTownId != 98 && f12Rounds < 25)
        {
            f12Rounds++;
            int cap = ts.World.Forces[12].CapitalTownId;
            var enemyPorts = AllF12Ports();
            if (enemyPorts.Count == 0) break;

            // ★F12 停戰凍港防呆：若開戰清完首輪後現金見底 (<95k) 且仍有 ≥2 個 >30% 大港，立即赴索法拉(T34)寄 4 封停戰信切回 rel12=0，
            //   和平蓄款至 250k 兼免費壞話把全部已探索東非港融到 <45%，滿血第二波 30 天徹底收光解散！
            var bigF12 = enemyPorts.Where(p => Pct(ts.World, p, 12) > 30).ToList();
            if (f12TruceWaves < 2 && SchemeRules.State(ts.World, 3, 12) == 2 && ts.Gold < 95000 && bigF12.Count >= 2)
            {
                f12TruceWaves++;
                if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                {
                    if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) ts.DepartManual(true, "赴索法拉(T34)對F12停戰凍港");
                    sail.SailToPort(34, mode, 35, "F12停戰凍港→索法拉(T34)");
                }
                if (ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5) && SchemeRules.State(ts.World, 3, 12) == 2)
                {
                    for (int w = 0; w < 2 && SchemeRules.State(ts.World, 3, 12) == 2; w++)
                    {
                        for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F12停戰凍港");
                        ts.SwapCabinSlots(14, 15, "寄F12停戰換華梅");
                        ts.SendDiplomacyLetter(3, 12, 4, $"對F12停戰凍結東非持股(第{f12TruceWaves}波)");
                        ts.SwapCabinSlots(15, 14, "還原副官");
                        for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 12) == 2; d++)
                            ts.RestAtInn("等F12停戰凍結生效");
                    }
                    if (SchemeRules.State(ts.World, 3, 12) == 0)
                    {
                        int targetGold = 250000;
                        LogM($"★F12停戰凍港成功！(rel12=0) 和平蓄款至 {targetGold:N0} 兼免費壞話融化殘港！F12=[{string.Join(',', AllF12Ports().Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int d = 0; d < 105 && ts.Gold < targetGold && ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 0; d++)
                            {
                                var bts = AllF12Ports()
                                    .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 12) > 8)
                                    .OrderByDescending(p => Pct(ts.World, p, 12)).ToList();
                                bool sent = false;
                                foreach (int bt in bts)
                                {
                                    int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 8 && s.TargetTownId == bt);
                                    if (inF < 3 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                    {
                                        if (ts.SendTavernBadmouth(12, bt, 1, $"F12和平蓄款免費削T{bt}({Pct(ts.World, bt, 12)}%)") > 0) { sent = true; break; }
                                    }
                                }
                                if (sent) continue;
                                ts.RestAtInn($"索法拉和平蓄款迎F12總攻({ts.Gold:N0}/{targetGold:N0})");
                            }
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                        if (ts.World.Forces[12].CapitalTownId == 98) break;
                        if (SchemeRules.State(ts.World, 3, 12) != 2)
                        {
                            for (int d = 0; d < 8 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽再宣戰F12");
                            ts.SendDiplomacyLetter(4, 12, 1, "F12滿血再宣戰總攻收官");
                            for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 12) != 2; d++) ts.RestAtInn("等F12再宣戰生效");
                        }
                        LogM($"★F12滿血再開戰！金={ts.Gold:N0} F12=[{string.Join(',', AllF12Ports().Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");
                        skipUntilRound.Clear();
                        continue;
                    }
                }
            }

            // 若 F12 佔有 T74 馬達加斯加（或其他未探索港）且尚未發現：海上路過發現 (acceptDock:false，不進城不觸發 E42!) 即可原地壞話清零！
            var unknownEnemy = enemyPorts.Where(p => (ts.World.Towns[p].TownFlags & 2) == 0).ToList();
            if (unknownEnemy.Count > 0 && enemyPorts.All(p => p == 74 || Pct(ts.World, p, 12) <= 25))
            {
                int unk = unknownEnemy[0];
                int retPort = ts.CurrentTown is 34 or 36 or 75 ? ts.CurrentTown : 36;
                ts.DepartManual(true, $"海上發現F12殘港T{unk}(不入港免觸發E42)");
                sail.SailToPort(unk, mode, 20, $"海上發現→T{unk}(不入港)", acceptDock: false, maxRetreats: 3);
                sail.SailToPort(retPort, mode, 25, $"發現T{unk}後返安全港→T{retPort}", maxRetreats: 3);
                if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                    sail.SailToPort(34, mode, 30, "返安全港→索法拉(T34)");
                LogM($"已於海上遠距發現 T{unk}(known={(ts.World.Towns[unk].TownFlags & 2) != 0}, E42={ts.Session.EventRecordState(42).Completed})，改用壞話清零！");
            }

            // 先把當前所在港壓到底（保留 32k 營運金給兩支地方艦隊，確保 T36 等港一次買穿不磨百日！）
            if (Pct(ts.World, ts.CurrentTown, 12) > 0)
            {
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, ts.CurrentTown, 12, reserveGold: 32000);
                if (ts.World.Forces[12].CapitalTownId == 98) break;
            }

            // 若有其他未被暫時封鎖的港敵股過高且非本港，先飛過去壓股：
            // ★Wave 12B：現金充裕(≥90k)時非首都港 >15% 即直飛壓光（杜絕 T37 22% 遠距壞話磨 91 天！），首都則等到成為最後一座港再直飛壓底（防首都提早歸零跳回西非 T33！）
            int f12PortCnt = AllF12Ports().Count;
            int bigThresh = (opt.Round2 && ts.Gold >= 90000) ? 15 : 25;
            var bigRemote = AllAfricaSafePorts
                .Where(p => p != ts.CurrentTown
                    && (p != cap ? Pct(ts.World, p, 12) > bigThresh : (f12PortCnt == 1 && Pct(ts.World, p, 12) >= 10 && ts.Gold >= 100000))
                    && (!skipUntilRound.TryGetValue(p, out int sr) || f12Rounds >= sr))
                .OrderByDescending(p => Pct(ts.World, p, 12)).FirstOrDefault(-1);
            if (bigRemote >= 0)
            {
                // 若遠端是最後一個外港且本港就是首都保底(<=6%)，先就地發 4 封針對本港首都的絕殺壞話再飛過去封港！
                if (ts.CurrentTown == cap && Pct(ts.World, cap, 12) <= 6)
                {
                    int preSent = 0;
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 12 && preSent < 4 && ts.World.Forces[12].CapitalTownId != 98; d++)
                        {
                            if (CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                            {
                                int s = ts.SendTavernBadmouth(12, cap, 1, $"F12首都T{cap}絕殺壞話({preSent + 1})");
                                if (s > 0) { preSent += s; continue; }
                            }
                            if (preSent >= 3) break;
                            ts.RestAtInn($"等門值發F12首都T{cap}壞話");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }
                if (!TrySailAndClearF12Port(bigRemote, maxDays: 55, maxRetreats: 3))
                {
                    skipUntilRound[bigRemote] = f12Rounds + 2;
                    // 返靠最近未封鎖的「東非/亞丁我方安全港」(絕不繞去西非 T33 盧安達浪費 30 天！)
                    var fbCands = new[] { 34, 37, 35, 75, 39 }
                        .Where(p => p != bigRemote && (ts.World.Towns[p].TownFlags & 2) != 0)
                        .OrderBy(p => Pct(ts.World, p, 12) == 0 ? 0 : 1)
                        .ThenBy(p => Math.Abs(ts.Bot.PlayerFleet.PosX - ts.World.TownStatics[p].SeaEntryX) + Math.Abs(ts.Bot.PlayerFleet.PosY - ts.World.TownStatics[p].SeaEntryY))
                        .ToList();
                    if (!fbCands.Contains(39)) fbCands.Add(39);
                    int landedFb = fbCands[0];
                    foreach (int fb in fbCands)
                    {
                        var legFb = sail.SailToPort(fb, mode, 30, $"T{bigRemote}封鎖改靠安全港→T{fb}", maxRetreats: 3);
                        if (!legFb.AbortedByBlockade) { landedFb = fb; break; }
                    }
                    if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                    {
                        landedFb = 39; // 亞丁無 F12 巡邏艦，保底必可進港
                        sail.SailToPort(39, mode, 35, $"T{bigRemote}全港封鎖保底返亞丁→T39");
                    }
                    // 改用遠程壞話把被封鎖港的敵股磨低，兼等巡邏艦隊移開
                    LogM($"T{bigRemote} 暫遭封鎖，先改靠安全港 T{landedFb} 發遠程壞話並等敵艦離開");
                }
                else
                {
                    LogM($"F12 第{f12Rounds}輪清 T{bigRemote} 完");
                    continue;
                }
            }

            // ★F12 收官停戰鎖港：當全部殘港已探索且總敵股 ≤ 24%，若人在有公會港(如 T34/T35)且 rel12==2，
            //   零等日先發停戰信凍結 F12 月底反買 (杜絕 150 天打 T36/T74 地鼠！)，再由 4 槽壞話一次收光解散！
            {
                var rem12 = AllF12Ports();
                bool allKnown12 = rem12.All(p => (ts.World.Towns[p].TownFlags & 2) != 0);
                int sum12 = rem12.Sum(p => Pct(ts.World, p, 12));
                if (allKnown12 && sum12 <= 24 && SchemeRules.State(ts.World, 3, 12) == 2
                    && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5)
                    && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 3) == 0
                    && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                {
                    CampaignCaribbean.EnsureHuameiHealthy(ts);
                    ts.SwapCabinSlots(14, 15, "F12收官停戰鎖港換華梅");
                    int truceCnt = Math.Min(3, ts.World.SchemeSlots.Count(s => s.ForceA == 26));
                    if (truceCnt < 1) truceCnt = 1;
                    ts.SendDiplomacyLetter(3, 12, truceCnt, $"F12收官停戰鎖港防反買(餘{sum12}%)");
                    ts.SwapCabinSlots(15, 14, "還原副官");
                }
            }

            // 所有剩餘 F12 敵股皆 <= 15%（或高股港暫被封鎖）：原地由華梅坐鎮參謀室，對所有剩餘敵港發絕殺壞話並守港迎接解散！
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 14 && ts.World.Forces[12].CapitalTownId != 98; d++)
                {
                    if (Pct(ts.World, ts.CurrentTown, 12) > 4 && ts.Gold > 38000)
                        CampaignCaribbean.WartimeBuyOutPort(ts, ts.CurrentTown, 12, reserveGold: 32000);
                    if (ts.World.Forces[12].CapitalTownId == 98) break;
                    if (ts.Gold > 42000)
                    {
                        // ★Wave 12B（雙階段均分清殘港＋鎖首都防跳西非 T33！）：
                        // 只要仍有非首都殘港，若首都 ≤6% 絕不提早打死首都（避免首都跳回西非 T33 盧安達拖 50 天！）
                        int curCap12 = ts.World.Forces[12].CapitalTownId;
                        for (int burst = 0; burst < 4 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0; burst++)
                        {
                            var allKnown = AllF12Ports().Where(p => (ts.World.Towns[p].TownFlags & 2) != 0).ToList();
                            bool hasNonCap = allKnown.Any(p => p != curCap12);
                            var targets = allKnown
                                .Where(p => !(hasNonCap && p == curCap12 && Pct(ts.World, p, 12) <= 6))
                                .OrderBy(p => p == curCap12 ? 1 : 0)
                                .ThenBy(p => Pct(ts.World, p, 12) <= 10 ? 0 : 1)
                                .ThenBy(p => Pct(ts.World, p, 12)).ToList();
                            bool sentOne = false;
                            foreach (int tgt in targets)
                            {
                                int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 8 && s.TargetTownId == tgt);
                                if (inFlight < 1)
                                {
                                    int s = ts.SendTavernBadmouth(12, tgt, 1, $"第{f12Rounds}輪並行覆蓋F12港T{tgt}(敵{Pct(ts.World, tgt, 12)}%)");
                                    if (s > 0) { sentOne = true; break; }
                                }
                            }
                            if (sentOne) continue;
                            foreach (int tgt in targets)
                            {
                                int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 8 && s.TargetTownId == tgt);
                                int needSlots = Math.Clamp((Pct(ts.World, tgt, 12) + 3) / 4 + 1, 2, 4);
                                if (inFlight < needSlots)
                                {
                                    int s = ts.SendTavernBadmouth(12, tgt, 1, $"第{f12Rounds}輪絕殺加壓F12港T{tgt}(敵{Pct(ts.World, tgt, 12)}%)");
                                    if (s > 0) { sentOne = true; break; }
                                }
                            }
                            if (!sentOne) break;
                        }
                    }
                    ts.RestAtInn("原地守港迎壞話解散F12");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"F12 第{f12Rounds}輪結算後狀態 | F12=[{string.Join(',', AllF12Ports().Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");
        }
        if (ts.World.Forces[12].CapitalTownId != 98)
            throw new InvalidOperationException($"F12 尚未解散！(cap={ts.World.Forces[12].CapitalTownId})");
        LogM("★★★埃斯皮諾沙商會 F12 正式解散！！★★★");

        // 4. 確保非洲第一 → 索法拉(T34) E49 (#183) → 碼頭 E119 (#157) → 海搜第四證 #150 (4/7)！
        if (ts.CurrentTown != 34)
        {
            ts.DepartManual(true, "赴索法拉(T34)過E49與E119");
            sail.SailToPort(34, mode, 30, "→索法拉(T34)");
        }
        EnsureAreaFirst(ts, areaIdx: 2, "非洲");
        ts.ClearDialogs();
        if (!Held(ts, 183)) ts.VisitFacilityForEvent(0, "索法拉廣場 E49 (#183)");
        if (!Held(ts, 183))
        {
            EnsureAreaFirst(ts, areaIdx: 2, "非洲", forceBoost: true);
            ts.VisitFacilityForEvent(0, "補勢力後索法拉 E49 (#183)");
        }
        if (!Held(ts, 183))
            throw new InvalidOperationException($"索法拉未取得 #183！(E49={ts.Session.EventRecordState(49).Completed}, AF={ts.World.Forces[3].SeaAreaInfluence[2]})");
        ts.VisitFacilityForEvent(3, "索法拉碼頭 E119 (#157)");
        if (!Held(ts, 157))
            throw new InvalidOperationException($"索法拉未合出 #157！(E119={ts.Session.EventRecordState(119).Completed})");
        LogM("★取得 #157 非洲地圖！出海搜第四證 #150！");

        ts.DepartManual(true, "離索法拉海搜非洲第四證 #150");
        var leg150 = sail.SailToSearchItem(150, mode, 35, "海搜非洲第四證 #150");
        if (!Held(ts, 150)) throw new InvalidOperationException("未取得非洲第四證 #150！");
        LogM($"★★★第四證 #150 阿克斯姆王的金印入手！(4/7，耗{leg150.Ticks}刻)★★★");

        // 5. 印度洋極速第五證 #151 (5/7)：阿拉伯海三港戰時大反轉（零繞東印度！）
        //    摩加迪休(T37) → 卡利亥特(T42) 對 F14 宣戰搶 95%（一來一回拉開 1,400 勢力！）並立即寄 F14 停戰信＋F13 宣戰書
        //    → 順航馬斯喀特(T40)＋荷姆玆(T41) 戰時搶光 F13 兩大港（航行中宣戰自動生效、0 等待！）瞬間登頂印度洋第一！
        //    → 巴斯拉(T38) 造船廠 E274 + 公會 E276(#184) → 和平直返卡利亥特(T42) 酒館 E116(#177) + 旅館 E117(#158) → 海搜第五證 #151 (5/7)！
        ts.Phase = "印度洋第五證#151";
        ts.Goal = "目標：卡利亥特搶 F14、馬斯喀特／荷姆玆搶 F13 一口氣登頂印度洋第一，巴斯拉 E274/E276 得 #184、卡利亥特 E116/E117 合 #158 並海搜第五證 #151 (5/7)";

        // 先靠摩加迪休(T37) 補滿 50 日續航，並進酒館請全場開紅海寶物 #71 (+180,400 金大補血！若東非戰前已提前撈賣則直接跳過省 8 天！)
        sail.SailToPort(37, mode, 25, "#150→摩加迪休(T37)補給");
        if (!redSea71Collected && !Held(ts, 71) && (ts.World.Items[71].Flags & 2) == 0 && (ts.World.Items[71].Flags & 1) == 0)
        {
            ts.Submit(new EnterFacility(4), "摩加迪休酒館開#71情報");
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen == ScreenId.TavernMenu)
            {
                ts.Submit(new SelectTavernMenu(1), "摩加迪休請全場開#71");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認請全場"); ts.ClearDialogs(); }
                if (ts.Session.Pending.Screen == ScreenId.TavernMenu) { ts.Submit(new LeaveFacility(), "離酒館"); ts.ClearDialogs(); }
            }
        }
        LogM($"抵摩加迪休 T37 補滿 | #71已收={redSea71Collected} #71情報={(ts.World.Items[71].Flags & 1) != 0} F13={ts.World.Forces[13].SeaAreaInfluence[3]} F14={ts.World.Forces[14].SeaAreaInfluence[3]} MaxRival={MaxRivalInfluence(ts, 3)}");

        // 若 #71 紅海大寶已開情報且尚未撈取（僅 5 天路程、賣 180,400 金＋印度洋勢力 +130！），順路撈取後直赴亞丁/卡利亥特變現！
        if (!redSea71Collected && !Held(ts, 71) && (ts.World.Items[71].Flags & 2) == 0 && (ts.World.Items[71].Flags & 1) != 0)
        {
            ts.DepartManual(true, "北赴紅海撈取大寶 #71 (+18萬金)");
            sail.SailToSearchItem(71, mode, 25, "海搜紅海大寶 #71");
            LogM($"★紅海大寶 #71 入手={Held(ts, 71)}！轉赴亞丁(T39)補給再直衝卡利亥特(T42)");
            sail.SailToPort(39, mode, 20, "#71→亞丁(T39)補給");
            // 順路 0 天吃下亞丁(T39)廉價空股（+200~300 印度洋勢力，確保抵巴斯拉必過 IN≥1000 免卡 12 個月！）
            if (EmptyPct(ts.World, 39) > 0 && ts.Gold > 55000)
                CampaignMed.BuyAllEmptySharesCheapest(ts, 39, reserveGold: 48000);
        }

        // ★R2 單程由西向東印度洋（省 60–90 天折返！）：
        // 亞丁(T39) → 順手買阿拉伯海空股(T39/T40/T41) → 巴斯拉(T38) 賣#71(+18萬)＋必要時搶F13過 E274/E276(#184)＋停戰F13
        // → 單程東行收喀拉蚩(T77)/哥亞(T43)/卡利亥特(T42)/東印度空股登印度洋第一 → 單訪卡利亥特 E116/E117/#151 → 直抵麻六甲！
        if (opt.Round2 && opt.SinglePassIndia)
        {
            if (ts.CurrentTown == 39 && EmptyPct(ts.World, 39) > 0)
                CampaignMed.BuyAllEmptySharesCheapest(ts, 39, reserveGold: 80000);
            foreach (int ap in new[] { 40, 41 })
            {
                if (ts.World.Forces[3].SeaAreaInfluence[3] >= 1000) break;
                if (EmptyPct(ts.World, ap) > 15 && Pct(ts.World, ap, 13) == 0)
                {
                    ts.DepartManual(true, $"順路買阿拉伯港T{ap}空股");
                    sail.SailToPort(ap, mode, 25, $"→T{ap}({ts.World.TownStatics[ap].Name})");
                    CampaignMed.BuyAllEmptySharesCheapest(ts, ap, reserveGold: 60000);
                }
            }
            ts.DepartManual(true, "R2單程直入巴斯拉(T38)");
            sail.SailToPort(38, mode, 35, "亞丁→和平直抵巴斯拉(T38)");
            if (Held(ts, 71)) ts.SellGuildItem(71, "紅海大寶#71");
            LogM($"★R2單程抵巴斯拉 T38！賣#71後 金={ts.Gold:N0} IN={ts.World.Forces[3].SeaAreaInfluence[3]} F13={ts.World.Forces[13].SeaAreaInfluence[3]} F14={ts.World.Forces[14].SeaAreaInfluence[3]}");
        }
        else
        {
        // 5A. 直航卡利亥特(T42)：變現 #71 (+18萬) → 對 F14 宣戰搶光卡利亥特 (95%+) → 立即寄 2 封 F14 停戰信！
        ts.DepartManual(true, "橫渡阿拉伯海赴卡利亥特(T42)");
        sail.SailToPort(42, mode, 30, "→卡利亥特(T42)");
        if (Held(ts, 71)) ts.SellGuildItem(71, "紅海大寶#71");
        LogM($"抵卡利亥特 T42 (T42我={Pct(ts.World, 42, 3)}%/F14={Pct(ts.World, 42, 14)}%/空={EmptyPct(ts.World, 42)}%，F13={ts.World.Forces[13].SeaAreaInfluence[3]}, F14={ts.World.Forces[14].SeaAreaInfluence[3]})");

        if (Pct(ts.World, 42, 14) > 20 && ts.World.Forces[14].CapitalTownId != 98)
        {
            for (int d = 0; d < 32 && ts.Gold < 150000; d++)
                ts.RestAtInn("卡利亥特等月結資金到位");
            if (SchemeRules.State(ts.World, 3, 14) != 2)
            {
                for (int d = 0; d < 10 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                    ts.RestAtInn("等空槽對F14宣戰");
                ts.SendDiplomacyLetter(4, 14, 1, "於卡利亥特對F14宣戰搶印度洋");
            }
            int calBad = 0;
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 14) != 2; d++)
                {
                    if (Pct(ts.World, 42, 3) == 0 && EmptyPct(ts.World, 42) == 0 && calBad < 3
                        && CampaignCaribbean.CanPlanToday(ts, 42) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int s = ts.SendTavernBadmouth(14, 42, 1, $"卡利亥特開空壞話({calBad + 1})");
                        if (s > 0) { calBad += s; continue; }
                    }
                    ts.RestAtInn("卡利亥特等對F14宣戰生效");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 42, 14, reserveGold: 45000);
            LogM($"★卡利亥特 T42 搶股完！T42我={Pct(ts.World, 42, 3)}%/F14={Pct(ts.World, 42, 14)}% IN={ts.World.Forces[3].SeaAreaInfluence[3]} F14={ts.World.Forces[14].SeaAreaInfluence[3]}");

            // 立刻寄 4 封停戰給 F14（保證回卡利亥特過 E116/E117 零阻礙！）
            for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F14停戰");
            ts.SwapCabinSlots(14, 15, "寄F14停戰換華梅");
            ts.SendDiplomacyLetter(3, 14, 4, "對F14停戰以便和平返卡利亥特");
            ts.SwapCabinSlots(15, 14, "還原副官");
        }

        // ★Wave 8d（零封鎖＋零繞東印度極速印度洋！）：
        // 保持 rel13=0 和平直入波斯灣底巴斯拉(T38)（徹底杜絕荷姆茲海峽 F13 艦隊 6 連攔截沉船！）
        // 進 T38 後再宣戰買斷 T38 破 IN≥1000＋停戰 F13＋過 E274/E276(#184) → 沿直線回程只靠 T77(喀拉蚩)/T43(哥亞) 廉價空股＋單日全額投資 1 個月登頂，完全免繞錫蘭/加爾各答/安曼省 100 天！
        ts.DepartManual(true, "和平直航巴斯拉(T38)");
        // ★Wave 12（印度洋海灣快打前置）：進波斯灣必經馬斯喀特(T40)與荷姆茲(T41)，0 繞路海上發現（不靠港！）即可於巴斯拉宣戰期間預開缺口，出灣 2 天雙向翻轉 F13 登頂，狂省 45–55 天！
        if (opt.Round2 && opt.GulfIndia)
        {
            if ((ts.World.Towns[40].TownFlags & 2) == 0)
                sail.SailToPort(40, mode, 25, "和平順路海上發現馬斯喀特(T40)", acceptDock: false);
            if ((ts.World.Towns[41].TownFlags & 2) == 0)
                sail.SailToPort(41, mode, 25, "和平順路海上發現荷姆茲(T41)", acceptDock: false);
        }
        sail.SailToPort(38, mode, 35, "卡利亥特→和平直抵巴斯拉(T38)");
        LogM($"★零阻礙抵巴斯拉 T38！F13={ts.World.Forces[13].SeaAreaInfluence[3]} F14={ts.World.Forces[14].SeaAreaInfluence[3]} IN={ts.World.Forces[3].SeaAreaInfluence[3]}");
        }

        if (ts.World.Forces[13].CapitalTownId != 98 && (!IsAreaFirst(ts, 3) || ts.World.Forces[3].SeaAreaInfluence[3] < 1000))
        {
            if (SchemeRules.State(ts.World, 3, 13) != 2)
            {
                for (int d = 0; d < 10 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("巴斯拉等槽對F13宣戰");
                ts.SendDiplomacyLetter(4, 13, 1, "於巴斯拉對F13宣戰搶波斯灣");
            }
            int basBad = 0;
            int gpBad = 0;
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                int basCap = (opt.Round2 && opt.GulfIndia) ? 2 : 3;
                for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 13) != 2; d++)
                {
                    if (Pct(ts.World, 38, 3) == 0 && EmptyPct(ts.World, 38) == 0 && basBad < basCap
                        && CampaignCaribbean.CanPlanToday(ts, 38) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int s = ts.SendTavernBadmouth(13, 38, 1, $"巴斯拉開空壞話({basBad + 1})");
                        if (s > 0) { basBad += s; continue; }
                    }
                    // 順手預開荷姆茲(T41)/馬斯喀特(T40) 100% 滿港缺口，出灣 2 天直取雙向反超 F13 登印度洋第一！
                    if (opt.Round2 && opt.GulfIndia && gpBad < 2 && CampaignCaribbean.CanPlanToday(ts, 38) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int gpTgt = new[] { 41, 40 }.FirstOrDefault(p =>
                            (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 13) >= 95 && EmptyPct(ts.World, p) == 0
                            && ts.World.SchemeSlots.Count(sl => sl.ForceA == 3 && sl.ForceB == 13 && sl.Kind == 8 && sl.TargetTownId == p) == 0, -1);
                        if (gpTgt >= 0)
                        {
                            int s = ts.SendTavernBadmouth(13, gpTgt, 1, $"巴斯拉預開波斯灣鄰港T{gpTgt}缺口");
                            if (s > 0) { gpBad += s; continue; }
                        }
                    }
                    ts.RestAtInn("巴斯拉等對F13宣戰生效");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            for (int d = 0; d < 32 && ts.Gold < 130000 && Pct(ts.World, 38, 13) > 20; d++)
                ts.RestAtInn("巴斯拉等月結資金");
            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 38, 13, reserveGold: 42000);
            LogM($"★巴斯拉 T38 搶股完！我={Pct(ts.World, 38, 3)}%/F13={Pct(ts.World, 38, 13)}% IN={ts.World.Forces[3].SeaAreaInfluence[3]} F13={ts.World.Forces[13].SeaAreaInfluence[3]} F14={ts.World.Forces[14].SeaAreaInfluence[3]} 第一={IsAreaFirst(ts, 3)}");
        }

        // ★Wave 10E（印度洋 50 天神級省時＋省 10 萬金！）：
        // 巴斯拉(T38)買完若已 IN≥1,000，不等 12 天停戰，立刻原地拿 #184！
        // 接著若還不是印度洋第一且正與 F13 交戰(rel13=2)且有資金(≥110k)，直接 2 天順搶出灣必經的荷姆茲(T41)/馬斯喀特(T40)！
        // 搶一座 F13 大港造成 ±400 雙向拉距(+800 淨差)瞬間登頂印度洋第一，徹底消滅繞東印度五港(T77/T43/T44/T79/T45) 56 天大遠征！
        if (opt.Round2 && ts.CurrentTown == 38 && ts.World.Forces[3].SeaAreaInfluence[3] >= 1000 && !Held(ts, 184))
        {
            CampaignSeaEastEnd.EnsureOfficerOnFlagship(ts, 21, "查理P21上旗艦過巴斯拉E274");
            foreach (int helper in new[] { 26, 16, 7 })
                if (ts.Rules.Deck.CompanionPool().Contains(helper))
                {
                    CampaignSeaEastEnd.EnsureOfficerOnFlagship(ts, helper, $"P{helper}上旗艦過巴斯拉E274");
                    break;
                }
            ts.VisitFacilityForEvent(2, "巴斯拉造船廠 E274(戰時零等直取!)");
            if (!ts.Session.EventRecordState(274).Completed) ts.VisitFacilityForEvent(2, "巴斯拉造船廠再進 E274");
            for (int g = 0; g < 3 && !Held(ts, 184); g++)
                ts.VisitFacilityForEvent(5, $"巴斯拉公會 E276 (#184) 第{g + 1}次");
            if (Held(ts, 184))
                LogM("★★★巴斯拉零等停戰直取 #184 成功！(省 12 天！)★★★");
        }
        bool SafeIndiaFirst() => ts.World.Forces[3].SeaAreaInfluence[3] >= MaxRivalInfluence(ts, 3) + 50;
        if (opt.Round2 && opt.GulfIndia && Held(ts, 184) && !SafeIndiaFirst() && SchemeRules.State(ts.World, 3, 13) == 2 && ts.Gold >= 110000)
        {
            // 荷姆茲(T41) 順路必打；若順路的喀拉蚩(T77)已有 ≥25% 廉價空股，絕不在馬斯喀特(T40)硬花 15 萬金打 F13，留現金給麻六甲 F16First！
            var gulfTargets = EmptyPct(ts.World, 77) >= 25 ? new[] { 41 } : new[] { 41, 40 };
            foreach (int gp in gulfTargets)
            {
                if (SafeIndiaFirst()) break;
                if (Pct(ts.World, gp, 13) < 25) continue;
                // 若該波斯灣港已發現但仍 100%（壞話尚未落地），在原地補發並最多等 6 天開缺（2 天後直接海灣快打省 45 天！）
                if (ts.IsInTownIdle() && (ts.World.Towns[gp].TownFlags & 2) != 0 && Pct(ts.World, gp, 13) >= 100 && EmptyPct(ts.World, gp) == 0)
                {
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 8 && Pct(ts.World, gp, 13) >= 100 && EmptyPct(ts.World, gp) == 0; d++)
                        {
                            int inF = ts.World.SchemeSlots.Count(sl => sl.ForceA == 3 && sl.ForceB == 13 && sl.Kind == 8 && sl.TargetTownId == gp);
                            if (inF < 2 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                            {
                                if (ts.SendTavernBadmouth(13, gp, 1, $"海灣快打開T{gp}缺口") > 0) continue;
                            }
                            ts.RestAtInn($"等T{gp}壞話落地開缺");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                }
                if (Pct(ts.World, gp, 13) >= 100 && EmptyPct(ts.World, gp) == 0) continue; // 避免硬闖 100% 滿港觸發攻城戰
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                    ts.DepartManual(true, $"Wave10E出灣順搶F13大港T{gp}瞬間登印度洋第一");
                var legGp = sail.SailToPort(gp, mode, 20, $"出灣順搶→T{gp}({ts.World.TownStatics[gp].Name})", maxRetreats: 3);
                if (legGp.AbortedByBlockade) break;
                if (Pct(ts.World, gp, 13) > 0 && SchemeRules.State(ts.World, 3, 13) == 2)
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, gp, 13, reserveGold: 48000);
                LogM($"★★★Wave10E 順搶 F13 波斯灣 T{gp}({ts.World.TownStatics[gp].Name}) 完！IN={ts.World.Forces[3].SeaAreaInfluence[3]} vs F13={ts.World.Forces[13].SeaAreaInfluence[3]} 第一={IsAreaFirst(ts, 3)}★★★");
            }
            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                sail.SailToPort(77, mode, 30, "封鎖改直赴喀拉蚩(T77)");
            // 出波斯灣口離港前，無論領先幅度皆零等待補寄 F13 停戰（若有公會），讓 F13 在航行途中和平停火免於海搜 #151 遭攔截！
            if (ts.IsInTownIdle() && ts.CurrentTown != 38 && SchemeRules.State(ts.World, 3, 13) == 2
                && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
            {
                CampaignCaribbean.EnsureHuameiHealthy(ts);
                ts.SwapCabinSlots(14, 15, "出灣順手寄F13停戰換華梅");
                ts.SendDiplomacyLetter(3, 13, 3, "出灣零等待補寄F13停戰");
                ts.SwapCabinSlots(15, 14, "還原副官");
            }
        }

        // ★R2 巴斯拉買完若 IN 仍 < 1,000（通常約 665）：絕不在昂貴巴斯拉硬投資燒錢！
        // 趁正與 F13 交戰，順路 2 天南出波斯灣搶光荷姆玆(T41)／馬斯喀特(T40) 直接衝破 IN≥1,000（甚至 >1,400!），再回巴斯拉拿 #184！
        if (opt.Round2 && opt.SinglePassIndia && ts.World.Forces[3].SeaAreaInfluence[3] < 1000)
        {
            foreach (int gp in new[] { 41, 40, 77 })
            {
                if (ts.World.Forces[3].SeaAreaInfluence[3] >= 1000) break;
                if (Pct(ts.World, gp, 13) <= 0 && EmptyPct(ts.World, gp) <= 0) continue;
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                    ts.DepartManual(true, $"R2波斯灣鄰港搶F13衝IN≥1000→T{gp}");
                var legGp = sail.SailToPort(gp, mode, 20, $"波斯灣→T{gp}({ts.World.TownStatics[gp].Name})", maxRetreats: 3);
                if (legGp.AbortedByBlockade) continue;
                if (Pct(ts.World, gp, 13) > 0 && SchemeRules.State(ts.World, 3, 13) == 2)
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, gp, 13, reserveGold: 25000);
                else if (EmptyPct(ts.World, gp) > 0)
                    CampaignMed.BuyAllEmptySharesCheapest(ts, gp, reserveGold: 25000);
                LogM($"★R2波斯灣 T{gp}({ts.World.TownStatics[gp].Name}) 搶完！IN={ts.World.Forces[3].SeaAreaInfluence[3]} F13={ts.World.Forces[13].SeaAreaInfluence[3]}");
            }
            // 若全被 F13 封鎖仍 < 1,000，先就近進巴斯拉(或亞丁/喀拉蚩)並確保有進港
            if (ts.CurrentTown != 38 || ts.Session.Pending.Screen == ScreenId.OceanSceneView)
            {
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                    ts.DepartManual(true, "返巴斯拉(T38)領 #184");
                sail.SailToPort(38, mode, 25, "波斯灣→返巴斯拉(T38)");
            }
        }

        // ★必先在巴斯拉對 F13 連寄停戰信切回 rel13=0，再補投至 IN≥1,000（若已拿到 #184 只需寄 1 波 4 封、最多等 12 天，絕不空拖 27 天！）
        if (ts.CurrentTown == 38 && ts.Session.Pending.Screen != ScreenId.OceanSceneView
            && ts.World.Forces[13].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 13) == 2)
        {
            CampaignCaribbean.EnsureHuameiHealthy(ts);
            int maxWaves = 3;
            for (int wave = 0; wave < maxWaves && SchemeRules.State(ts.World, 3, 13) == 2; wave++)
            {
                for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄F13停戰");
                ts.SwapCabinSlots(14, 15, "寄F13停戰換華梅");
                ts.SendDiplomacyLetter(3, 13, wave == 0 ? 4 : 3, $"對F13停戰鎖定巴斯拉並和平離波斯灣(第{wave + 1}波)");
                ts.SwapCabinSlots(15, 14, "還原副官");
                for (int d = 0; d < 12 && SchemeRules.State(ts.World, 3, 13) == 2; d++)
                    ts.RestAtInn("巴斯拉等F13停戰生效");
            }
            LogM($"對 F13 停戰狀態 rel13={SchemeRules.State(ts.World, 3, 13)} IN={ts.World.Forces[3].SeaAreaInfluence[3]}");
        }

        // 讓查理(P21)與曼努埃爾(P26)／鐵禮列(P16)／傑拿斯(P7)確實上旗艦（E274 條件：印度洋≥1000＋P21在主隊＋P7/P16/P26任一在主隊！）
        CampaignSeaEastEnd.EnsureOfficerOnFlagship(ts, 21, "查理P21上旗艦過巴斯拉E274");
        foreach (int helper in new[] { 26, 16, 7 })
            if (ts.Rules.Deck.CompanionPool().Contains(helper))
            {
                CampaignSeaEastEnd.EnsureOfficerOnFlagship(ts, helper, $"P{helper}上旗艦過巴斯拉E274");
                break;
            }
        LogM($"巴斯拉 E274 人員就位 P21在艙={ts.World.FlagshipCabinPersonIds.Contains((byte)21)} P26/16/7在隊={ts.World.FlagshipCabinPersonIds.Contains((byte)26) || ts.World.FlagshipCabinPersonIds.Contains((byte)16) || ts.World.FlagshipCabinPersonIds.Contains((byte)7)}");

        if (ts.World.Forces[3].SeaAreaInfluence[3] < 1000)
        {
            // 若巴斯拉買完仍 IN < 1000（絕不在高開發 T38 空耗 12 個月！）：趁已停戰 F13 (rel13=0) 飛近港買空股（T41/T40/T77/T43/T39）一次衝破 1000 再返 T38！
            foreach (int ep in new[] { 41, 40, 77, 43, 39 })
            {
                if (ts.World.Forces[3].SeaAreaInfluence[3] >= 1000) break;
                if (EmptyPct(ts.World, ep) < 10) continue;
                ts.DepartManual(true, $"赴近港T{ep}買空股衝IN≥1000");
                sail.SailToPort(ep, mode, 25, $"巴斯拉→T{ep}買空股");
                CampaignMed.BuyAllEmptySharesCheapest(ts, ep, reserveGold: 48000);
            }
            if (ts.World.Forces[3].SeaAreaInfluence[3] < 1000)
            {
                int cheapIn = new[] { 39, 40, 41, 77, 43, 42, 38 }
                    .Where(p => Pct(ts.World, p, 3) >= 30 && (ts.World.Towns[p].TownFlags & 2) != 0)
                    .OrderBy(p => (Pct(ts.World, p, 3) >= 100 ? 10.0 : 20.0) * (Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev) / 1000 + 1) * 2000.0 / Math.Max(1, Pct(ts.World, p, 3)))
                    .FirstOrDefault(ts.CurrentTown);
                if (cheapIn != ts.CurrentTown)
                {
                    ts.DepartManual(true, $"赴低檔港T{cheapIn}衝IN≥1000");
                    sail.SailToPort(cheapIn, mode, 35, $"→T{cheapIn}衝IN1000");
                }
                EnsureAreaFirst(ts, areaIdx: 3, "印度洋", minTarget: 1000, ignoreRivals: true, maxRounds: 16);
            }
            if (ts.CurrentTown != 38)
            {
                ts.DepartManual(true, "IN≥1000返巴斯拉過E274/E276");
                sail.SailToPort(38, mode, 35, "→巴斯拉(T38)");
            }
        }
        if (!Held(ts, 184))
        {
            ts.VisitFacilityForEvent(2, "巴斯拉造船廠 E274");
            if (!ts.Session.EventRecordState(274).Completed) ts.VisitFacilityForEvent(2, "巴斯拉造船廠再進 E274");
            for (int g = 0; g < 3 && !Held(ts, 184); g++)
                ts.VisitFacilityForEvent(5, $"巴斯拉公會 E276 (#184) 第{g + 1}次");
            if (!Held(ts, 184))
                throw new InvalidOperationException($"巴斯拉未取得 #184！(E274={ts.Session.EventRecordState(274).Completed}, E275={ts.Session.EventRecordState(275).Completed}, E276={ts.Session.EventRecordState(276).Completed}, IN={ts.World.Forces[3].SeaAreaInfluence[3]})");
            LogM("★★★巴斯拉 E274/E276 完成！取得 #184 庫夏那朝的大盤！★★★");
        }

        // 離波斯灣一律保持 rel13=0 和平出灣（徹底杜絕荷姆茲海峽封鎖！），再由和平空股港一次補登印度洋第一！

        // ★R2 零折返由西向東：出波斯灣直接進卡利亥特(T42)！若此時未達印度洋第一，就在卡利亥特城內對 F14 宣戰搶股（一來一回拉開 1,400 勢力瞬間登頂！）立刻過 E116/E117/#151 零繞東印度！
        if (opt.Round2 && opt.SinglePassIndia)
        {
            if (ts.CurrentTown != 42)
            {
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) ts.DepartManual(true, "R2單程赴卡利亥特(T42)");
                sail.SailToPort(42, mode, 35, "巴斯拉→直抵卡利亥特(T42)");
            }
            if (!IsAreaFirst(ts, 3))
            {
                if (EmptyPct(ts.World, 42) > 0)
                    CampaignMed.BuyAllEmptySharesCheapest(ts, 42, reserveGold: 30000);
                if (!IsAreaFirst(ts, 3) && Pct(ts.World, 42, 14) > 10 && ts.World.Forces[14].CapitalTownId != 98)
                {
                    if (SchemeRules.State(ts.World, 3, 14) != 2)
                    {
                        for (int d = 0; d < 10 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("卡利亥特等槽對F14宣戰");
                        ts.SendDiplomacyLetter(4, 14, 1, "R2單程卡利亥特對F14宣戰搶登第一");
                    }
                    int calBad = 0;
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 14) != 2; d++)
                        {
                            if (Pct(ts.World, 42, 3) == 0 && EmptyPct(ts.World, 42) == 0 && calBad < 3
                                && CampaignCaribbean.CanPlanToday(ts, 42) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                            {
                                int s = ts.SendTavernBadmouth(14, 42, 1, $"卡利亥特開空壞話({calBad + 1})");
                                if (s > 0) { calBad += s; continue; }
                            }
                            ts.RestAtInn("卡利亥特等對F14宣戰生效");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    for (int d = 0; d < 32 && ts.Gold < 130000 && Pct(ts.World, 42, 14) > 20; d++)
                        ts.RestAtInn("卡利亥特等月結搶股資金");
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 42, 14, reserveGold: 25000);
                    LogM($"★R2卡利亥特搶股完！我={Pct(ts.World, 42, 3)}%/F14={Pct(ts.World, 42, 14)}% IN={ts.World.Forces[3].SeaAreaInfluence[3]} MaxRival={MaxRivalInfluence(ts, 3)} 第一={IsAreaFirst(ts, 3)}");
                }
            }
        }

        // ★Wave 8e + Wave 12：零封鎖、零折返和平掃空股登頂（若領先幅度 <120 且順路 T77 喀拉蚩有 ≥20% 空股，必先停 T77 補厚安全墊，杜絕抵 T42 時翻回第二名倒飛 25 天！）
        if (!SafeIndiaFirst())
        {
            foreach (int pId in new[] { 77, 43, 44, 78, 79, 45, 46 })
            {
                if (SafeIndiaFirst()) break;
                if (IsAreaFirst(ts, 3) && pId != 77) break;
                if (IsAreaFirst(ts, 3) && ts.Gold < 60000) break;
                if (EmptyPct(ts.World, pId) <= 15) continue;
                if (ts.Gold < 55000)
                {
                    for (int d = 0; d < 32 && ts.Gold < 75000; d++)
                        ts.RestAtInn($"等月結湊資金買印度洋空股T{pId}");
                }
                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                    ts.DepartManual(true, $"和平赴 T{pId}({ts.World.TownStatics[pId].Name})買空股登印度洋第一");
                sail.SailToPort(pId, mode, 30, $"→T{pId}({ts.World.TownStatics[pId].Name})");
                CampaignMed.BuyAllEmptySharesCheapest(ts, pId, reserveGold: 48000);
                // 若在 ≥80% 低開發港且現金充裕、差距不大，順手單日補投（航行途中自然跨月結算＝0 額外等待！）
                if (!IsAreaFirst(ts, 3) && Pct(ts.World, pId, 3) >= 80 && ts.Gold > 140000 && ts.World.Towns[pId].EconomyDev < 3000)
                {
                    int gap = MaxRivalInfluence(ts, 3) - ts.World.Forces[3].SeaAreaInfluence[3] + 60;
                    int band = Math.Min(ts.World.Towns[pId].EconomyDev, ts.World.Towns[pId].MilitaryDev) / 1000 + 1;
                    double cpi = (Pct(ts.World, pId, 3) >= 100 ? 10.0 : 20.0) * band * 2000.0 / Math.Max(1, Pct(ts.World, pId, 3));
                    long estGold = Math.Min(ts.Gold - 75000, Math.Max(40000L, (long)(gap * cpi * 1.15)));
                    int cStep = (int)ts.Rules.Investment.CalcInvestRange(pId, 0);
                    int mStep = ts.Rules.Palace.MilitaryStep(pId);
                    long half = estGold / 2;
                    if (cStep > 0 && half >= cStep)
                        ts.InvestCommercial(Math.Min(180, (int)(half / cStep)), $"印度洋T{pId}單日廉價商投");
                    if (mStep > 0 && ts.Gold > 75000 + mStep)
                        ts.InvestMilitary(Math.Min(180, (int)(Math.Min(estGold - half, ts.Gold - 75000) / mStep)), $"印度洋T{pId}單日廉價軍投");
                }
                LogM($"★和平買空股 T{pId}({ts.World.TownStatics[pId].Name}) 完！我={Pct(ts.World, pId, 3)}% IN={ts.World.Forces[3].SeaAreaInfluence[3]} MaxRival={MaxRivalInfluence(ts, 3)} 第一={IsAreaFirst(ts, 3)}");
            }
        }

        // 5D. 返卡利亥特(T42)：酒館 E116 (#177) → 旅館 E117 (#158 印度洋地圖)！
        if (ts.CurrentTown != 42)
        {
            if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) ts.DepartManual(true, "赴卡利亥特(T42)過E116/E117");
            sail.SailToPort(42, mode, 35, "→卡利亥特(T42)");
        }
        // 若尚未達印度洋第一：先檢查能否對印度洋第一對手（F14/F13）搶 1–2 座高股大港（雙向翻轉 +800~1200 差距！），再於最省金港補投！
        if (!IsAreaFirst(ts, 3))
        {
            int topRival = Enumerable.Range(0, 24)
                .Where(f => f != 3 && ts.World.Forces[f].CapitalTownId != 98)
                .OrderByDescending(f => ts.World.Forces[f].SeaAreaInfluence[3])
                .FirstOrDefault(-1);
            int gapIn = MaxRivalInfluence(ts, 3) - ts.World.Forces[3].SeaAreaInfluence[3];
            // 絕不回頭進波斯灣(T41/T40/T39) 撞 F13 封鎖！僅在印度本土/孟加拉灣鄰港搶股，且若現金 ≥ 220k 且差距 ≤ 600 直接用單日廉價投資和平登頂！
            if (topRival is 13 or 14 && gapIn > 180 && !(ts.Gold >= 220000 && gapIn <= 650))
            {
                var rivalPorts = new[] { 43, 44, 77, 78, 79, 45, 46 }
                    .Where(p => Pct(ts.World, p, topRival) >= 40)
                    .OrderByDescending(p => Pct(ts.World, p, topRival))
                    .Take(2).ToList();
                if (rivalPorts.Count > 0)
                {
                    if (SchemeRules.State(ts.World, 3, topRival) != 2 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                    {
                        for (int d = 0; d < 8 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽宣戰印度洋首敵");
                        ts.SendDiplomacyLetter(4, topRival, 1, $"對印度洋首敵F{topRival}宣戰搶港翻盤");
                        for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, topRival) != 2; d++) ts.RestAtInn("等對印度洋首敵宣戰生效");
                    }
                    foreach (int rp in rivalPorts)
                    {
                        if (IsAreaFirst(ts, 3)) break;
                        if (ts.IsInTownIdle())
                        {
                            for (int d = 0; d < 45 && ts.Gold < 130000; d++) ts.RestAtInn($"等雙隊月結湊款搶F{topRival}港T{rp}");
                        }
                        if (ts.CurrentTown != rp || !ts.IsInTownIdle())
                        {
                            if (ts.IsInTownIdle()) ts.DepartManual(true, $"赴T{rp}搶F{topRival}港登印度洋第一");
                            var legRp = sail.SailToPort(rp, mode, 45, $"搶印度洋第一→T{rp}", maxRetreats: 3);
                            if (legRp.AbortedByBlockade)
                            {
                                sail.SailToPort(42, mode, 55, $"T{rp}封鎖返卡利亥特(T42)");
                                continue;
                            }
                        }
                        if (ts.IsInTownIdle() && ts.CurrentTown == rp)
                            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, rp, topRival, reserveGold: 48000);
                        LogM($"搶 F{topRival} 港 T{rp} 完 | IN={ts.World.Forces[3].SeaAreaInfluence[3]} vs MaxRival={MaxRivalInfluence(ts, 3)}");
                    }
                    if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                        sail.SailToPort(42, mode, 55, "搶港後返卡利亥特(T42)");
                    else if (ts.CurrentTown != 42)
                    {
                        ts.DepartManual(true, "搶港完返卡利亥特(T42)");
                        sail.SailToPort(42, mode, 55, "→卡利亥特(T42)");
                    }
                    if (SchemeRules.State(ts.World, 3, topRival) == 2 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                    {
                        for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽寄印度洋首敵停戰");
                        ts.SwapCabinSlots(14, 15, "寄印度洋首敵停戰換華梅");
                        ts.SendDiplomacyLetter(3, topRival, 4, $"對F{topRival}停戰保衛印度洋第一");
                        ts.SwapCabinSlots(15, 14, "還原副官");
                    }
                }
            }
        }
        // 若尚未達印度洋第一：絕不在高開發 T42 空磨 10 個月！按精確 CostPerInfl 挑我方 100% 低開發印度洋港（T77/T43/T44/T78/T79/T45/T46）速投登頂！
        double InCostPerInfl(int p)
        {
            int pct = Pct(ts.World, p, 3);
            if (pct <= 0) return 1e9;
            int band = Math.Min(ts.World.Towns[p].EconomyDev, ts.World.Towns[p].MilitaryDev) / 1000 + 1;
            return (pct >= 100 ? 10.0 : 20.0) * band * 2000.0 / pct;
        }
        if (!IsAreaFirst(ts, 3))
        {
            int bestInPort = new[] { 77, 43, 44, 78, 79, 45, 46, 39, 40, 41, 42 }
                .Where(p => Pct(ts.World, p, 3) >= 60 && (ts.World.Towns[p].TownFlags & 2) != 0)
                .OrderBy(InCostPerInfl)
                .FirstOrDefault(42);
            if (bestInPort != 42 && InCostPerInfl(bestInPort) * 1.2 < InCostPerInfl(42))
            {
                ts.DepartManual(true, $"赴最省金印度洋港T{bestInPort}補登第一");
                sail.SailToPort(bestInPort, mode, 30, $"卡利亥特→T{bestInPort}補第一");
                EnsureAreaFirst(ts, areaIdx: 3, "印度洋", maxRounds: 10);
                ts.DepartManual(true, "印度洋登第一返卡利亥特拿#177");
                sail.SailToPort(42, mode, 30, $"T{bestInPort}→卡利亥特#177");
            }
            else
            {
                EnsureAreaFirst(ts, areaIdx: 3, "印度洋", maxRounds: 10);
            }
        }
        ts.VisitFacilityForEvent(4, "卡利亥特酒館 E116 (#177)");
        if (!Held(ts, 177))
        {
            EnsureAreaFirst(ts, areaIdx: 3, "印度洋", forceBoost: true, maxRounds: 10);
            ts.VisitFacilityForEvent(4, "補勢力後卡利亥特酒館 E116 (#177)");
        }
        if (!Held(ts, 177))
            throw new InvalidOperationException($"卡利亥特未取得 #177！(E116={ts.Session.EventRecordState(116).Completed}, IN={ts.World.Forces[3].SeaAreaInfluence[3]}, MaxRival={MaxRivalInfluence(ts, 3)})");
        ts.VisitFacilityForEvent(8, "卡利亥特旅館 E117 (#158)");
        if (!Held(ts, 158))
            throw new InvalidOperationException($"卡利亥特旅館未合出 #158！(E117={ts.Session.EventRecordState(117).Completed})");
        LogM("★卡利亥特 E116/E117 完成！取得 #158 印度洋地圖！");

        // 海搜第五證 #151 雷格·貝達！
        ts.DepartManual(true, "離卡利亥特海搜印度洋第五證 #151");
        var leg151 = sail.SailToSearchItem(151, mode, 45, "海搜印度洋第五證 #151");
        if (!Held(ts, 151)) throw new InvalidOperationException("未取得印度洋第五證 #151！");
        LogM($"★★★第五證 #151 雷格·貝達入手！(5/7，耗{leg151.Ticks}刻)★★★");

        // 順路東行靠麻六甲(T47) 收尾本段（為分段 5 東南亞＋東亞收官就位！）
        var legMal = sail.SailToPort(47, mode, 55, "#151→麻六甲(T47)");
        LogM($"★★★分段 4 完成！抵麻六甲 T47(耗{legMal.Ticks}刻)，5/7 證 #149/#154/#148/#150/#151 在手！E42={ts.Session.EventRecordState(42).Completed}★★★");
    }

    private static void SellExtraCargoShipsKeepFlagAndEagle(TapeSession ts)
    {
        if (ts.Bot.PlayerShips.Count() <= 2) return;
        // 先把水手調回 40/10，其餘船 0 人，再在造船廠賣掉非旗艦且未掛大鷲像的船
        ts.Submit(new EnterFacility(3), "賣運輸船前調水手：進碼頭");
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
        ts.Submit(new OpenDockCrewAlloc(), "開水手分配");
        ts.ClearDialogs();
        var ships = ts.Bot.PlayerShips.ToList();
        for (int k = 0; k < ships.Count; k++)
        {
            int want = k == 0 ? 40 : (ShipyardRules.FigureheadOf(ships[k]) == 114 ? 10 : 0);
            ts.Submit(new AdjustCrewAlloc(k, want), $"船{k}設{want}人");
        }
        ts.Submit(new ConfirmCrewAlloc(), "確認40/10水手");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "解僱餘員"); ts.ClearDialogs(); }
        ts.Submit(new ConfirmDockShipSwap(), "確認");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();

        ts.Submit(new EnterFacility(2), "賣臨時運輸船：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(false, "不修即將賣出的船"); ts.ClearDialogs(); }
        ts.Submit(new SelectShipyardMenu(1), "選賣船");
        ts.ClearDialogs();
        while (ts.Bot.PlayerShips.Count() > 2)
        {
            // 賣船清單只列僚艦（槽 0 對應艦隊第 1 艘僚艦）
            var escorts = ts.Bot.PlayerShips.Skip(1).ToList();
            int sellIdx = escorts.FindIndex(s => ShipyardRules.FigureheadOf(s) != 114);
            if (sellIdx < 0) break;
            ts.Submit(new SelectShipSlot(sellIdx), $"賣臨時運輸船(僚艦{sellIdx})");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認賣船"); ts.ClearDialogs(); }
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退賣船"); ts.ClearDialogs(); }
        if (ts.Session.Pending.Screen == ScreenId.ShipyardMenu) { ts.Submit(new SelectShipyardMenu(5), "離造船廠"); ts.ClearDialogs(); }
        ts.SupplyAtPier("回復雙艦滿補");
    }

    public static int MaxRivalInfluence(TapeSession ts, int areaIdx)
    {
        int maxRival = 0;
        for (int f = 0; f < 24; f++)
        {
            if (f == 3 || ts.World.Forces[f].CapitalTownId == 98) continue;
            int inf = ts.World.Forces[f].SeaAreaInfluence[areaIdx];
            if (f < 3) inf++;
            if (inf > maxRival) maxRival = inf;
        }
        return maxRival;
    }

    public static bool IsAreaFirst(TapeSession ts, int areaIdx)
        => ts.World.Forces[3].SeaAreaInfluence[areaIdx] >= MaxRivalInfluence(ts, areaIdx) && ts.World.Forces[3].SeaAreaInfluence[areaIdx] > 0;

    public static void EnsureAreaFirst(TapeSession ts, int areaIdx, string areaName, int minTarget = 0, bool forceBoost = false, bool ignoreRivals = false, int maxRounds = 3)
    {
        for (int round = 0; round < maxRounds; round++)
        {
            int target = ignoreRivals ? minTarget : Math.Max(minTarget, MaxRivalInfluence(ts, areaIdx));
            if (ts.World.Forces[3].SeaAreaInfluence[areaIdx] >= target && !(forceBoost && round == 0)) return;
            Console.WriteLine($"  [{areaName}第一檢查#{round + 1}] 我={ts.World.Forces[3].SeaAreaInfluence[areaIdx]} 目標={target} 金={ts.Gold:N0}，於 T{ts.CurrentTown} 補股與投資...");
            // 雙地方艦隊運作中（非洲/印度洋/東南亞）必留 ≥ 48,000 週轉金給 #63/#64 滿載賺月收（東亞收官階段可壓至 15k）
            long keepGold = (areaIdx is 2 or 3 or 4) ? 48000L : (areaIdx == 5 ? 15000L : 30000L);
            if (EmptyPct(ts.World, ts.CurrentTown) > 0)
                CampaignMed.BuyAllEmptySharesCheapest(ts, ts.CurrentTown, reserveGold: keepGold);
            if ((ts.World.Forces[3].SeaAreaInfluence[areaIdx] < target || (forceBoost && round == 0)) && Pct(ts.World, ts.CurrentTown, 3) > 0)
            {
                int cStep = (int)ts.Rules.Investment.CalcInvestRange(ts.CurrentTown, 0);
                int mStep = ts.Rules.Palace.MilitaryStep(ts.CurrentTown);
                int gap = Math.Max(10, target - ts.World.Forces[3].SeaAreaInfluence[areaIdx]);
                int myPct = Math.Max(1, Pct(ts.World, ts.CurrentTown, 3));
                int band = Math.Min(ts.World.Towns[ts.CurrentTown].EconomyDev, ts.World.Towns[ts.CurrentTown].MilitaryDev) / 1000 + 1;
                long estNeed = (long)(gap * ((myPct >= 100 ? 10.0 : 20.0) * band * 2000.0 / myPct) * 1.15);
                long budget = Math.Min(Math.Max(0L, ts.Gold - keepGold), Math.Max(40000L, estNeed));
                long halfB = budget / 2;
                if (cStep > 0 && halfB >= cStep)
                    ts.InvestCommercial(Math.Min(240, (int)(halfB / cStep)), $"補{areaName}勢力商投");
                if (mStep > 0 && ts.Gold > keepGold + mStep)
                    ts.InvestMilitary(Math.Min(240, (int)(Math.Min(budget - halfB, ts.Gold - keepGold) / mStep)), $"補{areaName}勢力軍投");
                // 若還差一些，跨月結算新開發度勢力
                if (ts.World.Forces[3].SeaAreaInfluence[areaIdx] < target)
                {
                    int curM = Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex;
                    for (int d = 0; d < 32 && Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex == curM && ts.World.Forces[3].SeaAreaInfluence[areaIdx] < target; d++)
                        ts.RestAtInn($"等跨月結算{areaName}第一");
                }
            }
        }
    }

    private static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
    private static int EmptyPct(World w, int town) => Math.Max(0, 100 - w.Towns[town].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent));
    private static bool Held(TapeSession ts, int id) => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0;
}
