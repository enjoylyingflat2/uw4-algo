using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// gem01 分段 3：承接 05-caribbean-proof-154 (D891+34 哈瓦那 T61，#149/#154 2/7證，#63/#64 雙地方艦隊運作中)
/// → 橫渡大西洋（經亞速爾 V13 零耗時滿補）→ 倫敦(T0) E258 借出 #21 萊姆藥（30天計時）
/// → 30天等待期順跑：哥本哈根(T9) E214 → 海搜變現雙大寶 #69 (+147.6k) & #74 (+73.8k) → 漢堡(T5) E61 收 P19 → 布魯日(T3) E70 → 路過發現布利斯特(T1)
/// → 返倫敦(T0) E261 還藥(+20k+倫敦1%股) → 賣 #69/#74 → 宣戰 F4 克利福德 → 城門 E255(裝死)→遺跡→E90 得 #174
/// → 宣戰空窗對布利斯特預發壞話 → 「雙港同步絕殺」解散 F4 → 確保北海第一 → 倫敦碼頭 E124 + 買 5 洋槍(#90) & 2 大砲(#91)
/// → 阿姆斯特丹(T2) E125(#181) + E126(#155) → 路過發現奧斯陸(T8)＋哥本哈根預發奧斯陸壞話 → 波羅的海搜第三證 #148 (3/7)
/// → 返程靠奧斯陸(T8) 簽約買 5 甲冑(#93)！滿載 12 箱非洲軍貨直奔西非取第四證 #150！
/// </summary>
public static class CampaignNorthProof
{
    public static int RunSeg3(BotSession.GameData data, string commit, string prefixTapePath, string outDir, SailMode mode = SailMode.LookaheadDeadzoneFullCrew, bool signEveryStep = true)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine($"=== gem01 分段 3：D891+34 哈瓦那 → 倫敦借藥 E258/E261 → 解散 F4 → 北海第三證 #148 (3/7) + 非洲 12 軍貨 ===");
        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 分段3 ({mode})", commit, signEveryStep: signEveryStep);
        ts.ReplayPrefix(prefixTapePath, limitOps: null, writeToOut: true, verifyEndSig: true);
        var sail = new SailingEngine(ts);
        ExecuteSeg3(ts, sail, mode, R2Options.Baseline);
        var (rs, fs) = ts.Finish($"gem01 分段3完成 #148(3/7)+12軍貨 D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 3 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
    }

    public static void ExecuteSeg3(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        int[] nsPorts = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        void LogM(string tag)
        {
            int ns3 = ts.World.Forces[3].SeaAreaInfluence[0];
            int f4Cap = ts.World.Forces[4].CapitalTownId;
            int rel4 = SchemeRules.State(ts.World, 3, 4);
            int f5Inf = ts.World.Forces[5].SeaAreaInfluence[0];
            string f4Shares = string.Join(" ", nsPorts.Where(p => Pct(ts.World, p, 4) > 0 || p is 0 or 1)
                .Select(p => $"T{p}:{Pct(ts.World, p, 3)}/{Pct(ts.World, p, 4)}"));
            Console.WriteLine($"[Seg3] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} NS={ns3}(F5={f5Inf}) F4(cap={f4Cap},rel={rel4}) [{f4Shares}]");
        }

        LogM(ts.IsInTownIdle() ? $"Seg3起點（T{ts.CurrentTown}）" : $"Seg3海上直轉起點（續航={ts.Rules.Pier.SailableDays()}日）");

        // 1. 加勒比 → 亞速爾(V13，順路 1 刻免費滿補防暴風斷糧) → 順路海上發現布利斯特(T1，0 額外繞路！) → 倫敦(T0)
        ts.Phase = "北海借藥與雙大寶";
        ts.Goal = "目標：橫渡大西洋順路發現布利斯特抵倫敦借出萊姆藥 E258，等待期間搜雙大寶 #69/#74";
        if (ts.IsInTownIdle())
            ts.DepartManual(true, "離港橫渡大西洋赴倫敦");
        else if (ts.Rules.Pier.SailableDays() < 26)
        {
            // #154 位於委內瑞拉/哥倫比亞外海 (10921,8998)：往東北順路最近港為牙買加 T64（絕不可繞西去委拉克路斯 T65！）
            int resupplyPort = new[] { 64, 68, 61 }
                .Where(p => (ts.World.Towns[p].TownFlags & 2) != 0)
                .OrderBy(p => Math.Abs(ts.Bot.PlayerFleet.PosX - ts.World.TownStatics[p].SeaEntryX)
                            + Math.Abs(ts.Bot.PlayerFleet.PosY - ts.World.TownStatics[p].SeaEntryY))
                .First();
            sail.SailToPort(resupplyPort, mode, 15, $"#154外海→順路T{resupplyPort}({ts.World.TownStatics[resupplyPort].Name})滿補");
            ts.DepartManual(true, $"離T{resupplyPort}橫渡大西洋赴倫敦");
        }
        // R2 剛在加勒比補滿 50 日續航：直飛布利斯特(T1)/倫敦(T0)僅需 ~34 日，略過極易繞圈卡岸的亞速爾小島 V13（省 15+ 天！）
        if (!opt.Round2 || ts.Rules.Pier.SailableDays() < 45)
        {
            var legV13 = sail.SailToVillage(13, mode, restIfAvailable: false, repairIfAvailable: true, maxDays: 38, label: "加勒比→亞速爾V13");
            LogM($"過亞速爾 V13(耗{legV13.Ticks}刻, 續航={ts.Rules.Pier.SailableDays()}日)");
        }
        else
        {
            LogM($"★續航充足({ts.Rules.Pier.SailableDays()}日≥45)，直渡大西洋略過亞速爾V13！");
        }
        if ((ts.World.Towns[1].TownFlags & 2) == 0)
        {
            sail.SailToPort(1, mode, 45, "大西洋→順路發現布利斯特T1(不入港)", acceptDock: false);
            LogM("已順路海上發現布利斯特 T1");
        }
        var legLon1 = sail.SailToPort(0, mode, 25, "布利斯特外海→倫敦(T0)");
        LogM($"抵倫敦 T0(耗{legLon1.Ticks}刻)");

        if (ts.Bot.PlayerShips.Any(s => s.Durability < ts.Rules.Shipyard.MaxDurabilityOf(s)))
            CampaignCaribbeanPart2.RepairAllAtShipyard(ts, "倫敦修船");

        // 2. 倫敦(T0) 公會 E258 借出 #21 萊姆藥（記錄借藥日，滿 30 天即可 E261 取回）
        int e258Day = ts.Day;
        ts.VisitFacilityForEvent(5, "倫敦公會 E258 借出萊姆藥#21");
        if (!ts.Session.EventRecordState(258).Completed)
            throw new InvalidOperationException($"倫敦公會未觸發 E258！(E257={ts.Session.EventRecordState(257).Completed}, #21Held={Held(ts, 21)})");
        e258Day = ts.Day;
        LogM($"★E258 借藥完成！(借藥日 D{e258Day}，D{e258Day + 30} 起可還藥)");

        // 3. 30 天等待期：路過發現布利斯特(T1) → 哥本哈根(T9) E214 → 發現奧斯陸(T8) → 海搜 #69 & #74 → 漢堡(T5) E61 → 布魯日(T3) E70 → 返倫敦
        ts.DepartManual(true, "離倫敦赴哥本哈根與搜寶");
        if ((ts.World.Towns[1].TownFlags & 2) == 0)
        {
            // 先順路經過布利斯特外海使其出現在計畫清單中（不入港！）
            // 其實返程從布魯日去倫敦再路過更順，先直奔哥本哈根！
        }
        var legCop = sail.SailToPort(9, mode, 25, "倫敦→哥本哈根(T9)");
        if (!ts.Session.EventRecordState(214).Completed)
            ts.VisitFacilityForEvent(3, "哥本哈根碼頭 E214 開 #74");
        // 若 #69 或 #74 還沒開情報，在哥本哈根酒館請全場開裝備寶物傳聞
        for (int tries = 0; tries < 3 && (!Heard(ts, 69) || !Heard(ts, 74)); tries++)
        {
            if (ts.Gold < 2000) break;
            ts.TreatTavern($"哥本哈根酒館開北海寶物傳聞({tries + 1})");
        }
        LogM($"哥本哈根完成(耗{legCop.Ticks}刻) E214={ts.Session.EventRecordState(214).Completed} #69flags={ts.World.Items[69].Flags} #74flags={ts.World.Items[74].Flags}");

        // 順路檢查是否可搜 #74 與 #69，撈完直返倫敦還藥（略過非必要之漢堡／布魯日，省 ~14 天！）
        ts.DepartManual(true, "離哥本哈根海搜北海大寶");
        if (Heard(ts, 74) && !Held(ts, 74))
        {
            var leg74 = sail.SailToSearchItem(74, mode, 25, "海搜 #74 魔法皮手套(+73.8k)");
            LogM($"★取得 #74！(耗{leg74.Ticks}刻)");
        }
        if (Heard(ts, 69) && !Held(ts, 69))
        {
            var leg69 = sail.SailToSearchItem(69, mode, 25, "海搜 #69 艾提拉套裝(+147.6k)");
            LogM($"★取得 #69！(耗{leg69.Ticks}刻)");
        }

        // 發現所有 F4 目前佔股且未發現的港（不入港）
        foreach (int f4p in nsPorts.Where(p => p != 0 && Pct(ts.World, p, 4) > 0 && (ts.World.Towns[p].TownFlags & 2) == 0))
        {
            sail.SailToPort(f4p, mode, 20, $"路過發現F4外港T{f4p}(不入港)", acceptDock: false);
            LogM($"已海上發現 F4 外港 T{f4p}");
        }

        // 直返倫敦(T0) 還藥 E261！
        var legLon2 = sail.SailToPort(0, mode, 25, "#69→直返倫敦還藥 E261");
        LogM($"返抵倫敦 T0(耗{legLon2.Ticks}刻，離借藥已過 {ts.Day - e258Day} 天)");

        // 4. 倫敦(T0)：等滿 30 天 → E261 還藥(+20k+T0 1%股) → 賣 #69/#74 → 宣戰 F4 → 城門 E255(裝死)→遺跡→E90 (#174)！
        ts.Phase = "解散F4克利福德";
        ts.Goal = "目標：還藥 E261、取 #174、對 F4 宣戰並以雙港同步絕殺解散克利福德軍";
        while (ts.Day < e258Day + 30)
            ts.RestAtInn($"倫敦等借藥滿30天(D{ts.Day}/D{e258Day + 30})");

        ts.VisitFacilityForEvent(5, "倫敦公會 E261 還藥取回#21與首股");
        if (!ts.Session.EventRecordState(261).Completed)
            throw new InvalidOperationException($"倫敦公會未觸發 E261！(Day={ts.Day}, e258Day={e258Day})");
        LogM($"★E261 還藥完成！倫敦我股={Pct(ts.World, 0, 3)}%");

        if (Held(ts, 69)) ts.SellGuildItem(69, "#69艾提拉套裝");
        if (Held(ts, 74)) ts.SellGuildItem(74, "#74魔法皮手套");
        CampaignCaribbean.EnsureHuameiHealthy(ts);
        LogM("雙大寶變現完成");

        // 立刻發對 F4 宣戰布告（index=4），趁 9 天空窗做 E255/E90 並預發 F4 滿股外港（布利斯特 T1）壞話！
        if (SchemeRules.State(ts.World, 3, 4) != 2 && ts.World.Forces[4].CapitalTownId != 98)
            ts.SendDiplomacyLetter(4, 4, 1, "對F4克利福德宣戰");

        // 倫敦城門(11) E255 選「裝死」→ 遺跡(9) → 街上 E90 得 #174！
        if (!ts.Session.EventRecordState(255).Completed)
        {
            ts.VisitFacilityForEvent(11, "倫敦城門 E255 選裝死", opts =>
            {
                Console.WriteLine("  [E255選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
                var dead = opts.FirstOrDefault(o => o.Text.Contains("死") || o.Text.Contains("裝"));
                return dead?.Index ?? (opts.Count > 1 ? opts[1].Index : opts[0].Index);
            });
            ts.ClearDialogs();
        }
        if (!Held(ts, 174) && ts.Rules.Town.IsFacilityOpen(0, 9))
        {
            ts.VisitFacilityForEvent(9, "倫敦巨石陣遺跡");
            ts.ClearDialogs();
        }
        LogM($"E255={ts.Session.EventRecordState(255).Completed} E90={ts.Session.EventRecordState(90).Completed} #174={Held(ts, 174)}");

        // 宣戰 9 天空窗：派華梅進參謀室（修復待命區復位！），對布利斯特(T1)預發壞話並確保拿到 #174！
        var f4OuterTargets = nsPorts.Where(p => p != 0 && Pct(ts.World, p, 4) > 0 && EmptyPct(ts.World, p) == 0 && Pct(ts.World, p, 3) == 0).ToList();
        int preBadmouthSent = 0;
        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
        {
            for (int d = 0; d < 16; d++)
            {
                bool warActive = SchemeRules.State(ts.World, 3, 4) == 2;
                if (warActive && Held(ts, 174) && (f4OuterTargets.Count == 0 || preBadmouthSent >= 2)) break;

                if (f4OuterTargets.Count > 0 && preBadmouthSent < 4 && CampaignCaribbean.CanPlanToday(ts, 0) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                {
                    int tgt = f4OuterTargets[preBadmouthSent % f4OuterTargets.Count];
                    if ((ts.World.Towns[tgt].TownFlags & 2) != 0)
                    {
                        int s = ts.SendTavernBadmouth(4, tgt, 1, $"宣戰空窗對F4外港T{tgt}預發壞話({preBadmouthSent + 1})");
                        if (s > 0) { preBadmouthSent += s; continue; }
                    }
                }
                if (warActive && Held(ts, 174)) break;
                ts.RestAtInn("倫敦等對F4宣戰生效與E90(#174)");
            }
        });
        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
        if (!Held(ts, 174))
        {
            for (int d = 0; d < 32 && !Held(ts, 174); d++)
            {
                ts.RestAtInn("倫敦等跨月觸發 E90 (#174)");
                if (!Held(ts, 174) && ts.Rules.Town.IsFacilityOpen(0, 9))
                {
                    ts.VisitFacilityForEvent(9, "再訪倫敦遺跡觸發 E90");
                    ts.ClearDialogs();
                }
            }
        }
        if (!Held(ts, 174))
            throw new InvalidOperationException($"倫敦未取得 #174！(E255={ts.Session.EventRecordState(255).Completed}, E90={ts.Session.EventRecordState(90).Completed})");
        LogM($"★★★取得 #174 老舊的羊皮紙！預發壞話={preBadmouthSent}封，F4關係={SchemeRules.State(ts.World, 3, 4)}★★★");

        // 輔助：出發前若目標港 100% 滿股，必先開缺（<100%）防攻城戰！
        void CrackF4FullPort(int targetPort, int maxDays = 18)
        {
            if (ts.World.Forces[4].CapitalTownId == 98 || Pct(ts.World, targetPort, 4) < 100 || EmptyPct(ts.World, targetPort) > 0) return;
            if ((ts.World.Towns[targetPort].TownFlags & 2) == 0) return;
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < maxDays && Pct(ts.World, targetPort, 4) >= 100 && EmptyPct(ts.World, targetPort) == 0 && ts.World.Forces[4].CapitalTownId != 98; d++)
                {
                    int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8 && s.TargetTownId == targetPort);
                    if (inF < 3 && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        if (ts.SendTavernBadmouth(4, targetPort, 1, $"開F4滿港T{targetPort}缺口") > 0) continue;
                    }
                    ts.RestAtInn($"等F4港T{targetPort}壞話開缺");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
        }

        // 5. 先壓倫敦 T0 到保底(96/4，省錢鎖死首都不讓 F4 反買成 0/100!) → 停戰(rel4==0)＋清倫敦尾股＋開布利斯特缺口 → 安全過境布利斯特！
        if (ts.World.Forces[4].CapitalTownId != 98)
        {
            CampaignCaribbean.WartimeBuyOutPort(ts, 0, 4, reserveGold: 40000);
            LogM("倫敦 T0 首輪壓到底");
        }

        if (ts.World.Forces[4].CapitalTownId != 98 && nsPorts.Any(p => p != 0 && Pct(ts.World, p, 4) > 0))
        {
            CampaignCaribbean.EnsureHuameiHealthy(ts);
            if (ts.World.FlagshipCabinPersonIds[14] != 3) MainCampaign.SeatOfficer(ts, 3, 14, "發信前復位華梅艦長");
            ts.SwapCabinSlots(14, 15, "發F4停戰信前換華梅至副官");
            ts.SendDiplomacyLetter(3, 4, 3, "對F4停戰以和平進布利斯特");
            ts.SwapCabinSlots(15, 14, "發F4停戰信後還原副官");

            int lonBadSent = 0;
            int brisBadSent = 0;
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 16 && ts.World.Forces[4].CapitalTownId != 98; d++)
                {
                    if (SchemeRules.State(ts.World, 3, 4) == 2 && Pct(ts.World, 0, 4) > 4 && ts.Gold > 30000)
                        CampaignCaribbean.WartimeBuyOutPort(ts, 0, 4, reserveGold: 25000);
                    bool canPlan = CampaignCaribbean.CanPlanToday(ts, 0) && ts.Rules.Schemes.FreePlayerSlot() >= 0;
                    if (canPlan && lonBadSent < 4 && Pct(ts.World, 0, 4) > 0)
                    {
                        int s = ts.SendTavernBadmouth(4, 0, 1, $"倫敦發本地壞話清0%({lonBadSent + 1})");
                        if (s > 0) { lonBadSent += s; continue; }
                    }
                    if (canPlan && brisBadSent < 3 && EmptyPct(ts.World, 1) == 0 && Pct(ts.World, 1, 3) == 0)
                    {
                        int s = ts.SendTavernBadmouth(4, 1, 1, $"倫敦順發布利斯特開空壞話({brisBadSent + 1})");
                        if (s > 0) { brisBadSent += s; continue; }
                    }
                    if (SchemeRules.State(ts.World, 3, 4) == 0 && (lonBadSent >= 3 || Pct(ts.World, 0, 4) == 0) && (brisBadSent >= 2 || EmptyPct(ts.World, 1) > 0)) break;
                    ts.RestAtInn("倫敦等F4停戰生效與發壞話");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"倫敦停戰過境準備完（倫敦壞話={lonBadSent}封，布利斯特壞話={brisBadSent}封，rel4={SchemeRules.State(ts.World, 3, 4)}）");

            // P0-1 缺陷 B 修正：若 F4 尚未同意停戰，補發至確實 rel4 == 0（禁止在 rel4 == 2 下盲飛布利斯特！）
            for (int tw = 0; tw < 3 && SchemeRules.State(ts.World, 3, 4) == 2 && ts.World.Forces[4].CapitalTownId != 98; tw++)
            {
                for (int d = 0; d < 6 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽補發F4停戰");
                if (ts.World.FlagshipCabinPersonIds[14] != 3) MainCampaign.SeatOfficer(ts, 3, 14, "補發前復位華梅艦長");
                ts.SwapCabinSlots(14, 15, "補發F4停戰信換華梅");
                ts.SendDiplomacyLetter(3, 4, 4, $"補發F4停戰信(第{tw + 1}波)");
                ts.SwapCabinSlots(15, 14, "補發後還原");
                for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 4) == 2 && ts.World.Forces[4].CapitalTownId != 98; d++)
                    ts.RestAtInn("等補發F4停戰生效");
            }
            if (Pct(ts.World, 0, 4) == 0 && EmptyPct(ts.World, 0) > 0)
                CampaignMed.BuyAllEmptySharesCheapest(ts, 0, reserveGold: 150000);

            // 只有在確實停戰 (rel4 == 0) 時才離港赴布利斯特！先確保布利斯特有在途壞話或已開缺，且航程帶 maxRetreats:3 防極端逆風！
            if (SchemeRules.State(ts.World, 3, 4) == 0 && ts.World.Forces[4].CapitalTownId != 98)
            {
                for (int d = 0; d < 12 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                    ts.RestAtInn("倫敦等空出文書槽以寄再宣戰信");
                if (ts.Rules.Crew.FindFlagshipRolePerson(1) == 236)
                    MainCampaign.SeatOfficer(ts, ts.Rules.Deck.CompanionPool().Contains(23) ? 23 : 13, 15, "確認副官在位");
                ts.SendDiplomacyLetter(4, 4, 1, "離倫敦前先寄對F4再宣戰(9天後在布利斯特生效!)");

                ts.DepartManual(true, "停戰和平過境倫敦→布利斯特T1");
                var legBris = sail.SailToPort(1, mode, 35, "和平過境倫敦→布利斯特(T1)");
                if (legBris.AbortedByBlockade)
                {
                    sail.SailToPort(0, mode, 25, "布利斯特遇阻返倫敦(T0)");
                    LogM("布利斯特過境遇阻已安全返倫敦，交由主迴圈處理");
                }
                else
                {
                    LogM($"★零阻礙抵布利斯特 T1！(耗{legBris.Ticks}刻)");
                    CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                    {
                        for (int d = 0; d < 28 && ts.World.Forces[4].CapitalTownId != 98; d++)
                        {
                            if (Pct(ts.World, 1, 3) == 0 && EmptyPct(ts.World, 1) > 0)
                                CampaignMed.BuyAllEmptySharesCheapest(ts, 1, reserveGold: 150000);
                            if (SchemeRules.State(ts.World, 3, 4) == 2 && (Pct(ts.World, 1, 3) > 0 || EmptyPct(ts.World, 1) > 0)) break;
                            bool canPlan = CampaignCaribbean.CanPlanToday(ts, 1) && ts.Rules.Schemes.FreePlayerSlot() >= 0;
                            if (canPlan && Pct(ts.World, 1, 3) == 0 && EmptyPct(ts.World, 1) == 0
                                && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8 && s.TargetTownId == 1) < 3)
                            {
                                if (ts.SendTavernBadmouth(4, 1, 1, "布利斯特補發本地壞話開空") > 0) continue;
                            }
                            if (canPlan && Pct(ts.World, 0, 4) > 0
                                && ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8 && s.TargetTownId == 0) < 3)
                            {
                                if (ts.SendTavernBadmouth(4, 0, 1, "布利斯特空窗補倫敦壞話") > 0) continue;
                            }
                            ts.RestAtInn("布利斯特等開空簽約與對F4再宣戰生效");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    LogM($"布利斯特再宣戰完成 rel4={SchemeRules.State(ts.World, 3, 4)}");
                }
            }
        }

        // 進入萬用「雙港同步絕殺」解散 F4 迴圈（全面移植東非 F12 抗封鎖防呆：出發前開缺 + maxRetreats:3 + 撤退安全港！）
        int rounds = 0;
        var f4SkipUntil = new Dictionary<int, int>();
        while (ts.World.Forces[4].CapitalTownId != 98 && rounds < 16)
        {
            rounds++;
            int cap = ts.World.Forces[4].CapitalTownId;

            // 先把當前所在港壓到底（保留 35k 雙隊週轉金，防餓死 #63/#64！）
            if (Pct(ts.World, ts.CurrentTown, 4) > 0)
            {
                if (SchemeRules.State(ts.World, 3, 4) != 2 && ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5))
                {
                    for (int d = 0; d < 8 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++) ts.RestAtInn("等槽宣戰F4");
                    ts.SendDiplomacyLetter(4, 4, 1, "補對F4宣戰");
                    for (int d = 0; d < 14 && SchemeRules.State(ts.World, 3, 4) != 2; d++) ts.RestAtInn("等F4宣戰生效");
                }
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, ts.CurrentTown, 4, reserveGold: 35000);
                if (ts.World.Forces[4].CapitalTownId == 98) break;
            }

            // 檢查目前全圖所有 F4 敵股港（含 T3/T4 等 1% 孤島殘股！）
            cap = ts.World.Forces[4].CapitalTownId;
            var allEnemyPorts = Enumerable.Range(0, ts.World.Towns.Length).Where(p => Pct(ts.World, p, 4) > 0).ToList();
            if (allEnemyPorts.Count == 0) break;

            // 若有其他未被暫時封鎖的港敵股 > 18%（壞話一次打不完），才過去清（出發前必開 100% 缺口＋maxRetreats:3！）
            var bigRemote = allEnemyPorts.FirstOrDefault(p => p != ts.CurrentTown && Pct(ts.World, p, 4) > 18
                && (ts.World.Towns[p].TownFlags & 2) != 0 && (!f4SkipUntil.TryGetValue(p, out int sr) || rounds >= sr), -1);
            if (bigRemote >= 0)
            {
                if (SchemeRules.State(ts.World, 3, 4) == 2 && Pct(ts.World, bigRemote, 4) >= 100)
                    CrackF4FullPort(bigRemote, maxDays: 18);
                if (Pct(ts.World, bigRemote, 4) < 100 || SchemeRules.State(ts.World, 3, 4) != 2)
                {
                    int prevPort = ts.CurrentTown;
                    ts.DepartManual(true, $"赴 F4 大股港 T{bigRemote} 壓股");
                    var legRem = sail.SailToPort(bigRemote, mode, 25, $"清 F4 港→T{bigRemote}", maxRetreats: 3);
                    if (legRem.AbortedByBlockade)
                    {
                        f4SkipUntil[bigRemote] = rounds + 2;
                        int fb = new[] { 2, 0, 3, 9 }.First(p => p != bigRemote && (ts.World.Towns[p].TownFlags & 2) != 0 && Pct(ts.World, p, 4) < 100);
                        sail.SailToPort(fb, mode, 25, $"T{bigRemote}封鎖改靠安全港→T{fb}", maxRetreats: 3);
                        if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                            sail.SailToPort(2, mode, 25, "封鎖保底靠阿姆斯特丹(T2)");
                        LogM($"T{bigRemote} 遭 F4 封鎖，改靠 T{ts.CurrentTown} 以壞話磨低");
                    }
                    else
                    {
                        CampaignCaribbean.EnsureEmptyAndBuyOut(ts, bigRemote, 4, reserveGold: 35000);
                        LogM($"第{rounds}輪清 T{bigRemote} 完");
                        continue;
                    }
                }
            }

            // 原地（倫敦或布利斯特）由華梅坐鎮參謀室：對本港＋所有剩餘敵港發絕殺壞話（優先清 ≤10% 孤島殘港如 T3:1%！）
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 16 && ts.World.Forces[4].CapitalTownId != 98; d++)
                {
                    if (SchemeRules.State(ts.World, 3, 4) == 2 && Pct(ts.World, ts.CurrentTown, 4) > 4 && ts.Gold > 42000)
                        CampaignCaribbean.WartimeBuyOutPort(ts, ts.CurrentTown, 4, reserveGold: 35000);
                    if (ts.World.Forces[4].CapitalTownId == 98) break;

                    var targets = Enumerable.Range(0, ts.World.Towns.Length)
                        .Where(p => Pct(ts.World, p, 4) > 0 && (ts.World.Towns[p].TownFlags & 2) != 0)
                        .OrderBy(p => Pct(ts.World, p, 4) <= 10 ? 0 : (p == ts.CurrentTown ? 2 : 1))
                        .ThenByDescending(p => Pct(ts.World, p, 4))
                        .ToList();
                    bool sentAny = false;
                    foreach (int tgt in targets)
                    {
                        int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8 && s.TargetTownId == tgt);
                        int needSlots = Math.Clamp((Pct(ts.World, tgt, 4) + 3) / 4 + 1, 2, 4);
                        if (inFlight < needSlots && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                        {
                            int s = ts.SendTavernBadmouth(4, tgt, 1, $"第{rounds}輪絕殺F4港T{tgt}(敵{Pct(ts.World, tgt, 4)}%)");
                            if (s > 0) { sentAny = true; break; }
                        }
                    }
                    if (sentAny) continue;
                    ts.RestAtInn($"第{rounds}輪原地守港迎壞話解散F4");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"第{rounds}輪結算後狀態");
        }

        if (ts.World.Forces[4].CapitalTownId != 98)
            throw new InvalidOperationException($"F4 尚未解散！(cap={ts.World.Forces[4].CapitalTownId})");
        LogM("★★★克利福德軍 F4 正式解散！！★★★");

        // 6. 確保北海第一 → 倫敦碼頭 E124 + 買 5 洋槍(#90) & 2 大砲(#91) → 阿姆斯特丹 E125/E126 → 哥本哈根發奧斯陸壞話 → 海搜第三證 #148 → 奧斯陸買 5 甲冑(#93)！
        ts.Phase = "北海第三證#148與非洲軍貨";
        ts.Goal = "目標：過 E124/E125/E126 海搜北海第三證 #148 (3/7)，並購齊非洲所需 12 箱軍貨（5甲冑/5洋槍/2大砲）";

        // 回到倫敦 T0
        if (ts.CurrentTown != 0)
        {
            ts.DepartManual(true, "返倫敦過E124與購洋槍大砲");
            sail.SailToPort(0, mode, 45, "→倫敦(T0)");
        }
        // 確保北海第一（大於 F5 等所有活躍勢力）
        EnsureNorthSeaFirst(ts);
        ts.VisitFacilityForEvent(3, "倫敦碼頭 E124");
        if (!ts.Session.EventRecordState(124).Completed)
        {
            // 若因月初勢力剛結算需確認第一，補投倫敦並重訪碼頭
            EnsureNorthSeaFirst(ts, forceBoost: true);
            ts.VisitFacilityForEvent(3, "補勢力後倫敦碼頭 E124");
        }
        if (!ts.Session.EventRecordState(124).Completed)
            throw new InvalidOperationException($"倫敦碼頭未觸發 E124！(NS3={ts.World.Forces[3].SeaAreaInfluence[0]}, F5={ts.World.Forces[5].SeaAreaInfluence[0]})");
        LogM("★倫敦碼頭 E124 完成！");

        if (opt.Round2 && opt.ThirdFleetLondon)
            CampaignCaribbeanPart2.FormThirdFleetAtLondon(ts);

        // 先清掉多餘雜貨，並在倫敦買 2 艘 3 型船改 5 貨 2 補（+10 貨艙，連同原 4 貨艙共 14 貨艙！）以一趟裝滿 12 箱非洲軍貨（5甲冑+5洋槍+2大砲，不影響旗艦航速！）
        MainCampaign.SellAllCargo(ts, "倫敦清艙準備載非洲軍貨");
        EnsureCargoCapacityFor12MilitaryGoods(ts);
        // 倫敦需商業開發 ≥ 4000 才解鎖 #90 洋槍（3500 解鎖 #91 大砲）
        if (ts.World.Towns[0].EconomyDev < 4000 && Pct(ts.World, 0, 3) > 0)
        {
            int needDev = 4000 - ts.World.Towns[0].EconomyDev;
            int bags = Math.Min(40, (needDev + 14) / 15 + 2);
            ts.InvestCommercial(bags, "補倫敦商業度至4000解鎖洋槍");
        }
        int boughtGuns = BuyCommodityQty(ts, 90, 5, "倫敦買5洋槍(#90)");
        int boughtCannons = BuyCommodityQty(ts, 91, 2, "倫敦買2大砲(#91)");
        LogM($"倫敦購軍貨完：洋槍(90)={CountCargo(ts, 90)} 大砲(91)={CountCargo(ts, 91)} (剛買 {boughtGuns}/{boughtCannons})");

        // 阿姆斯特丹(T2)：酒館 E125 (#181) → 碼頭 E126 (#155)
        ts.DepartManual(true, "離倫敦→阿姆斯特丹 E125/E126");
        var legAms = sail.SailToPort(2, mode, 15, "倫敦→阿姆斯特丹(T2)");
        ts.VisitFacilityForEvent(4, "阿姆斯特丹酒館 E125 (#181)");
        ts.VisitFacilityForEvent(3, "阿姆斯特丹碼頭 E126 (#155)");
        if (!Held(ts, 155))
            throw new InvalidOperationException($"阿姆斯特丹未合出 #155！(E125={ts.Session.EventRecordState(125).Completed}, E126={ts.Session.EventRecordState(126).Completed})");
        LogM($"★阿姆斯特丹 E125/E126 完成！取得 #155 北海地圖！(耗{legAms.Ticks}刻)");

        // 若還沒買到 5 洋槍，順路查布魯日(T3)
        if (CountCargo(ts, 90) < 5)
        {
            ts.DepartManual(true, "往布魯日補洋槍");
            sail.SailToPort(3, mode, 15, "阿姆斯特丹→布魯日(T3)");
            if (Pct(ts.World, 3, 3) == 0 && EmptyPct(ts.World, 3) > 0) ts.SignContract(1, "布魯日簽1%買洋槍");
            if (Pct(ts.World, 3, 3) > 0) BuyCommodityQty(ts, 90, 5 - CountCargo(ts, 90), "布魯日補洋槍(#90)");
            LogM($"布魯日補洋槍後：洋槍(90)={CountCargo(ts, 90)}");
        }

        // 哥本哈根(T9)：補買 2 大砲(若倫敦沒買到)，先順路海上發現奧斯陸 T8（若未發現），再對滿股的奧斯陸(T8)預發 3 封壞話開空股（趁我們去波羅的海撈 #148 剛好 10 天結算！）
        ts.DepartManual(true, "赴哥本哈根發奧斯陸壞話並往波羅的海搜 #148");
        if ((ts.World.Towns[8].TownFlags & 2) == 0)
        {
            sail.SailToPort(8, mode, 20, "順路海上發現奧斯陸T8(不入港)", acceptDock: false);
            LogM("已海上發現奧斯陸 T8");
        }
        var legCop2 = sail.SailToPort(9, mode, 20, "→哥本哈根(T9)");
        if (CountCargo(ts, 91) < 2)
        {
            if (Pct(ts.World, 9, 3) == 0 && EmptyPct(ts.World, 9) > 0) ts.SignContract(1, "哥本哈根簽1%買大砲");
            if (Pct(ts.World, 9, 3) > 0) BuyCommodityQty(ts, 91, 2 - CountCargo(ts, 91), "哥本哈根補2大砲(#91)");
        }
        int osloOwner = DominantEnemyAt(ts.World, 8);
        if (Pct(ts.World, 8, 3) < 16 && EmptyPct(ts.World, 8) < 16 && osloOwner >= 0)
        {
            int osloSent = 0;
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 14 && osloSent < 5; d++)
                {
                    if (CampaignCaribbean.CanPlanToday(ts, 9) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int s = ts.SendTavernBadmouth(osloOwner, 8, 1, $"哥本哈根對奧斯陸T8(F{osloOwner})發壞話開16%空({osloSent + 1})");
                        if (s > 0) { osloSent += s; continue; }
                    }
                    if (osloSent >= 4) break;
                    ts.RestAtInn("等哥本哈根門值發奧斯陸壞話");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"哥本哈根已對奧斯陸 T8(F{osloOwner}) 預發 {osloSent} 封壞話(耗{legCop2.Ticks}刻)");
        }

        // 海搜北海第三證 #148 狩獵神烏爾的弓箭！
        ts.DepartManual(true, "離哥本哈根進波羅的海搜第三證 #148");
        var leg148 = sail.SailToSearchItem(148, mode, 30, "海搜北海第三證 #148");
        if (!Held(ts, 148)) throw new InvalidOperationException("未取得北海第三證 #148！");
        LogM($"★★★第三證 #148 狩獵神烏爾的弓箭入手！(3/7，舊線 D1071+31，耗{leg148.Ticks}刻)★★★");

        // 返程順靠奧斯陸(T8) 買 5 甲冑(#93)！
        var legOslo = sail.SailToPort(8, mode, 25, "#148→順靠奧斯陸(T8)買5甲冑");
        // 若預發壞話還沒結算，就地宿幾天（最多 10 天）等開空股！
        if (Pct(ts.World, 8, 3) == 0 && EmptyPct(ts.World, 8) == 0)
        {
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 14 && EmptyPct(ts.World, 8) == 0; d++)
                {
                    int owner = DominantEnemyAt(ts.World, 8);
                    if (!ts.World.SchemeSlots.Any(s => s.ForceA == 3 && s.TargetTownId == 8 && s.Kind == 8)
                        && owner >= 0 && CampaignCaribbean.CanPlanToday(ts, 8) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        ts.SendTavernBadmouth(owner, 8, 1, "奧斯陸補發壞話開空");
                        continue;
                    }
                    ts.RestAtInn("奧斯陸等壞話結算開空股買甲冑");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
        }
        // 在奧斯陸買滿可用空股（需約 ≥16% 佔有率才夠當月正常配額買齊 5 箱甲冑！），若還差幾箱則就地補發壞話加股立刻解鎖配額！
        if (EmptyPct(ts.World, 8) > 0)
            CampaignMed.BuyAllEmptySharesCheapest(ts, 8, reserveGold: 80000);
        if (Pct(ts.World, 8, 3) > 0)
            BuyCommodityQty(ts, 93, 5 - CountCargo(ts, 93), "奧斯陸買甲冑(#93)");
        if (CountCargo(ts, 93) < 5)
        {
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 25 && CountCargo(ts, 93) < 5; d++)
                {
                    if (EmptyPct(ts.World, 8) > 0)
                    {
                        CampaignMed.BuyAllEmptySharesCheapest(ts, 8, reserveGold: 50000);
                        BuyCommodityQty(ts, 93, 5 - CountCargo(ts, 93), "奧斯陸增股後補買甲冑(#93)");
                        if (CountCargo(ts, 93) >= 5) break;
                    }
                    int owner = DominantEnemyAt(ts.World, 8);
                    int inF = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.TargetTownId == 8 && s.Kind == 8);
                    if (inF < 3 && owner >= 0 && CampaignCaribbean.CanPlanToday(ts, 8) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        ts.SendTavernBadmouth(owner, 8, 1, "奧斯陸補發壞話拉高佔有率解鎖5甲冑");
                        continue;
                    }
                    ts.RestAtInn($"奧斯陸等壞話結算增股買齊5甲冑(現{CountCargo(ts, 93)}/5,股{Pct(ts.World, 8, 3)}%)");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
        }
        if (CountCargo(ts, 93) < 5)
            throw new InvalidOperationException($"奧斯陸僅買到 {CountCargo(ts, 93)}/5 甲冑！(我股={Pct(ts.World, 8, 3)}%)");

        LogM($"★★★分段 3 完成！(3/7證 #149/#154/#148，F4已滅，軍貨 甲冑={CountCargo(ts, 93)} 洋槍={CountCargo(ts, 90)} 大砲={CountCargo(ts, 91)}，耗奧斯陸{legOslo.Ticks}刻)★★★");
    }

    private static void EnsureNorthSeaFirst(TapeSession ts, bool forceBoost = false)
    {
        int myInf = ts.World.Forces[3].SeaAreaInfluence[0];
        int maxRival = 0;
        for (int f = 0; f < 24; f++)
        {
            if (f == 3 || ts.World.Forces[f].CapitalTownId == 98) continue;
            int inf = ts.World.Forces[f].SeaAreaInfluence[0];
            if (f < 3) inf++; // 嚴格大於 0..2 號
            if (inf > maxRival) maxRival = inf;
        }
        if (myInf >= maxRival && !forceBoost) return;
        Console.WriteLine($"  [北海第一檢查] 我={myInf} 對手最高={maxRival}，在 T{ts.CurrentTown} 補買空股／投資...");
        int empty = EmptyPct(ts.World, ts.CurrentTown);
        if (empty > 0)
            CampaignMed.BuyAllEmptySharesCheapest(ts, ts.CurrentTown, reserveGold: 30000);
        // 若仍不足，對當前港補商投＋軍投並等下月初勢力重算
        if (ts.World.Forces[3].SeaAreaInfluence[0] < maxRival && Pct(ts.World, ts.CurrentTown, 3) > 0)
        {
            ts.InvestCommercial(20, "補北海勢力商投");
            ts.InvestMilitary(20, "補北海勢力軍投");
        }
    }

    /// <summary>確保艦隊總貨艙數 ≥ 12（以 1 艘 7 型 + 1 艘 27 型 = 4 貨艙，加買 2 艘 3 型船改 5 貨 2 補 = +10 貨艙共 14 貨艙，不減旗艦航速！）。</summary>
    private static void EnsureCargoCapacityFor12MilitaryGoods(TapeSession ts)
    {
        int curHolds = ts.Bot.PlayerShips.Sum(s => s.RoomTypes.Count(r => r == 10));
        if (curHolds >= 12) return;
        int startCount = ts.Bot.PlayerShips.Count();
        // 挑選當地可買、預設貨艙數最多（≥4 貨艙免改裝省天數！）的船型（優先 10/11/12/7/4/3），買到艦隊總貨艙 ≥ 12！
        var choices = ts.Rules.Shipyard.StandardShipChoices(ts.CurrentTown).ToList();
        int[] preferTypes = { 10, 11, 12, 7, 4, 8, 3, 5, 6 };
        int shipType = preferTypes.FirstOrDefault(t => choices.Any(c => c.ShipTypeId == t), choices[0].ShipTypeId);
        int perShipCargo = shipType switch { 10 or 11 or 12 or 7 or 4 or 8 => 4, 3 or 5 or 6 => 3, _ => 2 };
        int buyCount = Math.Min(5 - startCount, Math.Max(2, (12 - curHolds + perShipCargo - 1) / perShipCargo));
        Console.WriteLine($"  [軍貨選船] 倫敦清單=[{string.Join(',', choices.Select(c => c.ShipTypeId))}] 選型={shipType}(每艘{perShipCargo}貨)×{buyCount}艘");
        CampaignCaribbeanPart2.BuyShipsAtCurrentPort(ts, shipType, buyCount, $"購{buyCount}艘{shipType}型軍貨運輸船");
        // 若買完後總貨艙仍 < 12，把新船的物資艙/砲室改為貨艙(10)
        int holdsAfterBuy = ts.Bot.PlayerShips.Sum(s => s.RoomTypes.Count(r => r == 10));
        if (holdsAfterBuy < 12 && shipType is 3 or 10 or 11 or 12)
        {
            var newSlots = Enumerable.Range(startCount, buyCount).ToArray();
            CampaignCaribbeanPart2.RemodelShipsRooms(ts, newSlots, new[] { (16, 10) }, "運輸船補改貨艙");
        }
        // 配足最低需求水手（旗艦 40，27型 10，兩艘新船各 15）並指派兩位待命同伴當艦長
        int totalNow = ts.Bot.PlayerShips.Count();
        ts.Submit(new EnterFacility(3), "運輸船配員與派艦長：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId is not (961 or 962), "碼頭補給");
            ts.ClearDialogs();
        }
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        // 先任命艦長給新僚艦（槽 startCount-1 .. totalNow-2 在僚艦清單裡）
        var spareCaps = ts.Rules.Deck.CompanionPool()
            .Where(p => p != 3 && p != 15 && p != 22 && p != 23 && p != 13 && p != 26 && p != 18 && p != 24)
            .Where(p => ts.Rules.Shipyard.CaptainRefusalLine(p) == null)
            .Take(buyCount).ToList();
        // 確保這些艦長在甲板上有艙位
        if (spareCaps.Any(p => Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)p) < 0))
        {
            ts.Submit(new SelectDockMenu(6), "暫退船塢先安插艦長上甲板");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "暫離碼頭");
            ts.ClearDialogs();
            foreach (int pid in spareCaps)
            {
                if (Array.IndexOf(ts.World.FlagshipCabinPersonIds, (byte)pid) >= 0) continue;
                int freeSlot = Enumerable.Range(0, 31).FirstOrDefault(k =>
                    ts.World.FlagshipCabinPersonIds[k] == 236
                    && ts.Rules.Deck.RoomTypeOf(k) < 21
                    && ts.Rules.Deck.RoomTypeOf(k) is not (0 or 7 or 9 or 10)
                    && ts.Rules.Deck.CheckPlace(pid, ts.Rules.Deck.RoomTypeOf(k)).Ok, -1);
                if (freeSlot >= 0) MainCampaign.SeatOfficer(ts, pid, freeSlot, $"派P{pid}上甲板準備任運輸船長");
            }
            ts.Submit(new EnterFacility(3), "回碼頭派艦長");
            ts.ClearDialogs();
            while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
            {
                ts.Answer(ts.Session.Pending.MsgId is not (961 or 962), "碼頭補給");
                ts.ClearDialogs();
            }
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
        }
        ts.Submit(new SelectDockMenu(1), "選任命艦長");
        ts.ClearDialogs();
        for (int i = 0; i < spareCaps.Count; i++)
        {
            int escortIdx = (startCount - 1) + i;
            ts.Submit(new SelectShipSlot(escortIdx), $"選運輸船僚艦槽{escortIdx}");
            ts.ClearDialogs();
            ts.Submit(new SelectPerson(spareCaps[i]), $"任命P{spareCaps[i]}為運輸船長");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退任命艦長"); ts.ClearDialogs(); }
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();
        // 若總水手不足最低需求，酒館募一點水手並分配（每艘 3 型最低需求約 10 人）
        int minNeed = ts.Bot.PlayerShips.Sum(s => Math.Max(10, ts.Rules.Ships.RequiredCrew(s))) + 15;
        if (ts.Bot.PlayerShips.Sum(s => s.SailorCount) < minNeed)
        {
            ts.Submit(new EnterFacility(4), "酒館補運輸船水手");
            ts.ClearDialogs();
            ts.Submit(new SelectTavernMenu(2), "募水手");
            ts.ClearDialogs();
            int initSum = ts.Bot.PlayerShips.Sum(s => s.SailorCount);
            for (int day = 0; day < 4 && ts.Session.Pending.Kind == PendingKind.YesNo; day++)
            {
                bool cont = day == 0 || (initSum + ts.Rules.Tavern.LastRecruited < minNeed);
                ts.Answer(cont, cont ? "續募水手" : "足夠停募");
                ts.ClearDialogs();
                if (!cont) break;
            }
            if (ts.Session.Pending.Screen == ScreenId.CrewAllocView)
            {
                int avail = ts.Session.Screen.CrewAlloc!.Target;
                var ships = ts.Bot.PlayerShips.ToList();
                var reqs = ships.Select((s, idx) => idx == 0 ? 40 : Math.Max(10, ts.Rules.Ships.RequiredCrew(s))).ToArray();
                int rem = avail;
                for (int k = 0; k < ships.Count; k++)
                {
                    int put = Math.Min(ts.Rules.Ships.MaxCrewCapacity(ships[k]), Math.Min(reqs[k], rem));
                    ts.Submit(new AdjustCrewAlloc(k, put), $"配水手船{k}={put}");
                    rem -= put;
                }
                ts.Submit(new ConfirmCrewAlloc(), "確認配員");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
            }
            if (ts.Session.Pending.Screen == ScreenId.TavernMenu) { ts.Submit(new SelectTavernMenu(4), "離酒館"); ts.ClearDialogs(); }
        }
        ts.SupplyAtPier("運輸船滿補");
        Console.WriteLine($"  [軍貨運輸編組] 總船數={ts.Bot.PlayerShips.Count()} 總貨艙={ts.Bot.PlayerShips.Sum(s => s.RoomTypes.Count(r => r == 10))} 續航={ts.Rules.Pier.SailableDays()}日");
    }

    /// <summary>在當前港交易所購買指定商品 qty 箱（支援分次買進並回傳實購箱數）。</summary>
    public static int BuyCommodityQty(TapeSession ts, int commodityId, int qty, string doing)
    {
        if (qty <= 0) return 0;
        int before = CountCargo(ts, commodityId);
        ts.Submit(new EnterFacility(1), $"{doing}：進交易所");
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen != ScreenId.TradeMenu) return 0;
        ts.Submit(new SelectTradeMenu(0), $"{doing}：選交易");
        ts.ClearDialogs();
        var offer = ts.Session.Screen.Trading?.Offers.FirstOrDefault(o => o.CommodityId == commodityId);
        if (offer == null || offer.Remaining <= 0)
        {
            Console.WriteLine($"  [買貨] T{ts.CurrentTown} 無商品 #{commodityId} 庫存（offers={string.Join(',', ts.Session.Screen.Trading?.Offers.Select(o => $"{o.CommodityId}:{o.Remaining}") ?? [])}）");
            ts.Submit(new CancelTrade(), $"{doing}：無貨取消");
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen == ScreenId.TradeMenu) { ts.Submit(new SelectTradeMenu(3), $"{doing}：離交易所"); ts.ClearDialogs(); }
            return 0;
        }
        // 注意：不要預先用 offer.Remaining 截斷 want，因為買滿正常配額後會自動切換雙倍價並解鎖 OverbuyAllowance！
        int want = qty;
        int shipCount = ts.Bot.PlayerShips.Count();
        int bought = 0;
        for (int s = 0; s < shipCount && bought < want; s++)
        {
            if (ts.Session.Screen.Trading!.SelectedShipSlot != s)
                ts.Submit(new SelectShip(s), $"{doing}：選船{s}");
            while (bought < want)
            {
                var curOffer = ts.Session.Screen.Trading!.Offers.FirstOrDefault(o => o.CommodityId == commodityId);
                if (curOffer == null || curOffer.Remaining <= 0) break;
                var freeSlot = ts.Session.Screen.Trading!.CargoSlots.FirstOrDefault(z => z.IsRoom && z.CommodityId == null);
                if (freeSlot == null) break;
                uint beforeExp = ts.Session.Screen.Trading!.TotalExpense;
                int beforeRem = curOffer.Remaining;
                ts.Submit(new BuySpecialty(curOffer.OfferRow), $"{doing}：買#{commodityId}({bought + 1}/{want})");
                var afterOffer = ts.Session.Screen.Trading!.Offers.FirstOrDefault(o => o.OfferRow == curOffer.OfferRow);
                if (ts.Session.Screen.Trading!.TotalExpense == beforeExp && (afterOffer == null || afterOffer.Remaining == beforeRem))
                    break;
                bought++;
            }
        }
        if (bought > 0)
        {
            ts.Submit(new ConfirmTrade(), $"{doing}：確認成交({bought}箱)");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, $"{doing}：確認"); ts.ClearDialogs(); }
        }
        else
        {
            ts.Submit(new CancelTrade(), $"{doing}：取消");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.TradeMenu)
        {
            ts.Submit(new SelectTradeMenu(3), $"{doing}：離交易所");
            ts.ClearDialogs();
        }
        return CountCargo(ts, commodityId) - before;
    }

    public static int CountCargo(TapeSession ts, int commodityId)
        => ts.Bot.PlayerShips.Sum(ship => ship.CargoSlots.Count(s => s.CommodityId == commodityId));

    private static int DominantEnemyAt(World w, int town)
    {
        int bestF = -1, bestP = 0;
        foreach (var fs in w.Towns[town].ForceShares)
        {
            if (fs.ForceId >= 24 || fs.ForceId == 3) continue;
            if (fs.SharePercent > bestP) { bestP = fs.SharePercent; bestF = fs.ForceId; }
        }
        return bestF;
    }

    private static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
    private static int EmptyPct(World w, int town) => Math.Max(0, 100 - w.Towns[town].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent));
    private static bool Held(TapeSession ts, int id) => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0;
    private static bool Heard(TapeSession ts, int id) => (ts.World.Items[id].Flags & 1) != 0;
}
