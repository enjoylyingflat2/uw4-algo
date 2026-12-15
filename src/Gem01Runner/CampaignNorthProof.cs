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

        LogM("承接 05-caribbean-proof-154 起點（哈瓦那 T61）");

        // 1. 哈瓦那(T61) → 亞速爾(V13，順路 1 刻免費滿補防暴風斷糧) → 倫敦(T0)
        ts.Phase = "北海借藥與雙大寶";
        ts.Goal = "目標：橫渡大西洋抵倫敦借出萊姆藥 E258，等待期間搜雙大寶 #69/#74 並開布利斯特情報";
        ts.DepartManual(true, "離哈瓦那橫渡大西洋赴倫敦");
        var legV13 = sail.SailToVillage(13, mode, restIfAvailable: false, repairIfAvailable: true, maxDays: 35, label: "哈瓦那→亞速爾V13");
        LogM($"過亞速爾 V13(耗{legV13.Ticks}刻, 續航={ts.Rules.Pier.SailableDays()}日)");
        var legLon1 = sail.SailToPort(0, mode, 30, "亞速爾V13→倫敦(T0)");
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

        // 順路檢查是否可搜 #74 與 #69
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

        // 順路發現奧斯陸 T8（不入港，為稍後壞話開空股準備）
        if ((ts.World.Towns[8].TownFlags & 2) == 0)
        {
            sail.SailToPort(8, mode, 20, "路過發現奧斯陸T8(不入港)", acceptDock: false);
            LogM("已海上發現奧斯陸 T8");
        }

        // 漢堡(T5) E61 收格爾哈特 P19（若尚未完成）
        if (!ts.Session.EventRecordState(61).Completed)
        {
            var legHam = sail.SailToPort(5, mode, 25, "→漢堡(T5) E61");
            ts.ClearDialogs();
            if (!ts.Session.EventRecordState(61).Completed) ts.VisitFacilityForEvent(0, "漢堡廣場 E61");
            if (!Heard(ts, 69) && !Held(ts, 69)) ts.TreatTavern("漢堡酒館試開 #69");
            LogM($"漢堡完成(耗{legHam.Ticks}刻) E61={ts.Session.EventRecordState(61).Completed} 同伴數={ts.Rules.Deck.CompanionPool().Count}");
            ts.DepartManual(true, "離漢堡");
        }

        // 若剛剛在漢堡開到 #69 立刻順手撈掉
        if (Heard(ts, 69) && !Held(ts, 69))
        {
            var leg69b = sail.SailToSearchItem(69, mode, 25, "海搜 #69 艾提拉套裝(+147.6k)");
            LogM($"★取得 #69！(耗{leg69b.Ticks}刻)");
        }

        // 布魯日(T3) E70（順便若離借藥滿 30 天還有餘裕就靠港補滿）
        if (!ts.Session.EventRecordState(70).Completed)
        {
            var legBru = sail.SailToPort(3, mode, 25, "→布魯日(T3) E70");
            ts.ClearDialogs();
            if (!ts.Session.EventRecordState(70).Completed) ts.VisitFacilityForEvent(0, "布魯日廣場 E70");
            LogM($"布魯日完成(耗{legBru.Ticks}刻) E70={ts.Session.EventRecordState(70).Completed}");
            ts.DepartManual(true, "離布魯日");
        }

        // 發現所有 F4 目前佔股且未發現的港（特別是布利斯特 T1），不入港！
        foreach (int f4p in nsPorts.Where(p => p != 0 && Pct(ts.World, p, 4) > 0 && (ts.World.Towns[p].TownFlags & 2) == 0))
        {
            sail.SailToPort(f4p, mode, 20, $"路過發現F4外港T{f4p}(不入港)", acceptDock: false);
            LogM($"已海上發現 F4 外港 T{f4p}");
        }

        // 返抵倫敦(T0)
        var legLon2 = sail.SailToPort(0, mode, 25, "返倫敦還藥 E261");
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
        LogM("雙大寶變現完成");

        // 立刻發對 F4 宣戰布告（index=4），趁 9 天空窗做 E255/E90 並預發 F4 滿股外港（布利斯特 T1）壞話！
        if (SchemeRules.State(ts.World, 3, 4) != 2 && ts.World.Forces[4].CapitalTownId != 98)
            ts.SendDiplomacyLetter(4, 4, 1, "對F4克利福德宣戰");

        // 倫敦城門(11) E255 選「裝死」(index=1) → 遺跡(9) → 街上 E90 得 #174！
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

        // 宣戰 9 天空窗：派華梅進參謀室，每天檢查門值對布利斯特(T1，或任何滿股的 F4 外港)預發 4 封壞話，同時確保 E90 觸發拿到 #174！
        var f4OuterTargets = nsPorts.Where(p => p != 0 && Pct(ts.World, p, 4) > 0 && EmptyPct(ts.World, p) == 0 && Pct(ts.World, p, 3) == 0).ToList();
        int preBadmouthSent = 0;
        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
        {
            for (int d = 0; d < 16; d++)
            {
                if (!Held(ts, 174) && ts.Rules.Town.IsFacilityOpen(0, 9) && !ts.Session.EventRecordState(90).Completed)
                {
                    // 過月或回街就會觸發 E90；若過月後仍沒觸發再進一次遺跡
                }
                bool warActive = SchemeRules.State(ts.World, 3, 4) == 2;
                if (warActive && Held(ts, 174) && (f4OuterTargets.Count == 0 || preBadmouthSent >= 3)) break;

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
            // 若需過月才觸發 E90，宿到下月初（不超過 31 天）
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

        // 5. 戰時壓倫敦 T0 到保底，進入萬用「雙港同步絕殺」解散 F4！
        if (ts.World.Forces[4].CapitalTownId != 98)
        {
            CampaignCaribbean.WartimeBuyOutPort(ts, 0, 4, reserveGold: 40000);
            LogM("倫敦 T0 首輪壓到底");
        }

        int rounds = 0;
        while (ts.World.Forces[4].CapitalTownId != 98 && rounds < 14)
        {
            rounds++;
            int cap = ts.World.Forces[4].CapitalTownId;
            var dirtyOuters = nsPorts.Where(p => p != cap && Pct(ts.World, p, 4) > 0).ToList();
            int capEnemy = Pct(ts.World, cap, 4);
            int inflightToCap = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8 && s.TargetTownId == cap);

            // 若還有 >= 2 個外港未清：先清一個非首都外港
            if (dirtyOuters.Count >= 2)
            {
                int target = dirtyOuters.First();
                if (ts.CurrentTown != target)
                {
                    ts.DepartManual(true, $"清F4多餘外港T{target}");
                    sail.SailToPort(target, mode, 25, $"清 F4 外港→T{target}");
                }
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, target, 4, reserveGold: 20000);
                LogM($"第{rounds}輪清外港 T{target} 完");
                continue;
            }

            // 只剩首都 cap（以及至多 1 個外港 lastOuter）
            if (capEnemy > 8 && inflightToCap < 3)
            {
                if (ts.CurrentTown != cap)
                {
                    ts.DepartManual(true, $"赴F4首都T{cap}壓保底");
                    sail.SailToPort(cap, mode, 25, $"赴 F4 首都→T{cap}");
                }
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, cap, 4, reserveGold: 20000);
                if (ts.World.Forces[4].CapitalTownId == 98) break;
                cap = ts.World.Forces[4].CapitalTownId;
            }

            // 就地發 4～5 封瞄準首都 cap 的絕殺壞話
            inflightToCap = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8 && s.TargetTownId == cap);
            if (inflightToCap < 4)
            {
                int sentNow = 0;
                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < 16 && ts.World.Forces[4].CapitalTownId != 98; d++)
                    {
                        int curCap = ts.World.Forces[4].CapitalTownId;
                        if (ts.CurrentTown == curCap && Pct(ts.World, curCap, 4) > 8 && ts.Gold > 20000)
                            CampaignCaribbean.WartimeBuyOutPort(ts, curCap, 4, reserveGold: 15000);
                        int curIn = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8 && s.TargetTownId == curCap);
                        if (curIn >= 5 || (sentNow >= 4 && !CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown))) break;
                        if (CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                        {
                            int s = ts.SendTavernBadmouth(4, curCap, 1, $"第{rounds}輪發F4首都T{curCap}絕殺壞話({sentNow + 1})");
                            if (s > 0) { sentNow += s; continue; }
                        }
                        if (sentNow >= 4) break;
                        ts.RestAtInn($"等酒館門值對F4首都T{curCap}發壞話");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                LogM($"第{rounds}輪已發首都 T{cap} 絕殺壞話 {sentNow} 封（在途={ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8)}）");
                if (ts.World.Forces[4].CapitalTownId == 98) break;
            }

            // 趁壞話在途，飛去最後外港清 100/0 並原地守港迎接結算（若無外港就在首都守候！）
            cap = ts.World.Forces[4].CapitalTownId;
            dirtyOuters = nsPorts.Where(p => p != cap && Pct(ts.World, p, 4) > 0).ToList();
            if (dirtyOuters.Count > 0)
            {
                int lastOuter = dirtyOuters[0];
                if (ts.CurrentTown != lastOuter)
                {
                    ts.DepartManual(true, $"趁壞話在途快封F4最後外港T{lastOuter}");
                    sail.SailToPort(lastOuter, mode, 25, $"快封 F4 最後外港→T{lastOuter}");
                }
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, lastOuter, 4, reserveGold: 10000);
                LogM($"第{rounds}輪已封最後外港 T{lastOuter}，原地等壞話結算解散！");
            }
            if (ts.World.Forces[4].CapitalTownId == 98) break;

            // 華梅坐鎮參謀室原地迎壞話結算，若首都敵股回升也隨時補發壞話！
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 16 && ts.World.Forces[4].CapitalTownId != 98; d++)
                {
                    int curCap = ts.World.Forces[4].CapitalTownId;
                    if (ts.CurrentTown != curCap && Pct(ts.World, ts.CurrentTown, 4) > 0 && ts.Gold > 10000)
                        CampaignCaribbean.WartimeBuyOutPort(ts, ts.CurrentTown, 4, reserveGold: 5000);
                    else if (ts.CurrentTown == curCap && Pct(ts.World, curCap, 4) > 8 && ts.Gold > 10000)
                        CampaignCaribbean.WartimeBuyOutPort(ts, curCap, 4, reserveGold: 5000);
                    if (ts.World.Forces[4].CapitalTownId == 98) break;
                    // 若敵艦趁機反買首都且我們不在首都，邊守外港邊補發 1～2 封首都壞話！
                    int curIn = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8 && s.TargetTownId == curCap);
                    if (curIn < 4 && Pct(ts.World, curCap, 4) > 0 && Pct(ts.World, curCap, 4) <= 18
                        && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        ts.SendTavernBadmouth(4, curCap, 1, $"守港補發F4首都T{curCap}壞話");
                        continue;
                    }
                    if (!ts.World.SchemeSlots.Any(s => s.ForceA == 3 && s.ForceB == 4 && s.Kind == 8)) break;
                    ts.RestAtInn("原地守株待兔迎壞話解散F4");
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
            sail.SailToPort(0, mode, 25, "→倫敦(T0)");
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

        // 哥本哈根(T9)：補買 2 大砲(若倫敦沒買到)，並對滿股的奧斯陸(T8)預發 3 封壞話開空股（趁我們去波羅的海撈 #148 剛好 10 天結算！）
        ts.DepartManual(true, "赴哥本哈根發奧斯陸壞話並往波羅的海搜 #148");
        var legCop2 = sail.SailToPort(9, mode, 20, "→哥本哈根(T9)");
        if (CountCargo(ts, 91) < 2)
        {
            if (Pct(ts.World, 9, 3) == 0 && EmptyPct(ts.World, 9) > 0) ts.SignContract(1, "哥本哈根簽1%買大砲");
            if (Pct(ts.World, 9, 3) > 0) BuyCommodityQty(ts, 91, 2 - CountCargo(ts, 91), "哥本哈根補2大砲(#91)");
        }
        int osloOwner = DominantEnemyAt(ts.World, 8);
        if (Pct(ts.World, 8, 3) == 0 && EmptyPct(ts.World, 8) == 0 && osloOwner >= 0)
        {
            int osloSent = 0;
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 12 && osloSent < 3; d++)
                {
                    if (CampaignCaribbean.CanPlanToday(ts, 9) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                    {
                        int s = ts.SendTavernBadmouth(osloOwner, 8, 1, $"哥本哈根對奧斯陸T8(F{osloOwner})發壞話開空({osloSent + 1})");
                        if (s > 0) { osloSent += s; continue; }
                    }
                    if (osloSent >= 2) break;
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
        if (Pct(ts.World, 8, 3) == 0 && EmptyPct(ts.World, 8) > 0)
            ts.SignContract(1, "奧斯陸簽1%買甲冑");
        if (Pct(ts.World, 8, 3) > 0)
            BuyCommodityQty(ts, 93, 5 - CountCargo(ts, 93), "奧斯陸買5甲冑(#93)");

        LogM($"★★★分段 3 完成！(3/7證 #149/#154/#148，F4已滅，軍貨 甲冑={CountCargo(ts, 93)} 洋槍={CountCargo(ts, 90)} 大砲={CountCargo(ts, 91)}，耗奧斯陸{legOslo.Ticks}刻)★★★");
        var (rs, fs) = ts.Finish($"gem01 分段3完成 #148(3/7)+12軍貨 D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 3 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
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
        // 倫敦造船廠買 2 艘 3 型船（或當地可買的最多貨艙便宜船，3 型在倫敦標準船體清單裡）
        var choices = ts.Rules.Shipyard.StandardShipChoices(ts.CurrentTown).ToList();
        int shipType = choices.Any(c => c.ShipTypeId == 3) ? 3 : choices[0].ShipTypeId;
        int buyCount = 2;
        CampaignCaribbeanPart2.BuyShipsAtCurrentPort(ts, shipType, buyCount, $"購{buyCount}艘{shipType}型軍貨運輸船");
        // 若是 3 型船，把槽 11,16 改為貨艙(10)（0金2天 → 5貨2補）
        if (shipType == 3)
        {
            var newSlots = Enumerable.Range(startCount, buyCount).ToArray();
            CampaignCaribbeanPart2.RemodelShipsRooms(ts, newSlots, new[] { (11, 10), (16, 10) }, "運輸船改5貨2補");
        }
        // 配足最低需求水手（旗艦 40，27型 10，兩艘新船各 15）並指派兩位待命同伴當艦長
        int totalNow = ts.Bot.PlayerShips.Count();
        ts.Submit(new EnterFacility(3), "運輸船配員與派艦長：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId != 962, "碼頭補給");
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
            while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 962)
            {
                ts.Answer(ts.Session.Pending.MsgId != 962, "碼頭補給");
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
        int want = Math.Min(qty, offer.Remaining);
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
