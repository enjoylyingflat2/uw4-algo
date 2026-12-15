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
        if (EmptyPct(ts.World, 32) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 32, reserveGold: 80000);
        LogM($"抵綠角 T32 買空股(耗{legCv.Ticks}刻)");

        ts.DepartManual(true, "赴聖喬治(T29)對F11宣戰衝非洲1000並交軍貨");
        var legSg = sail.SailToPort(29, mode, 25, "綠角→聖喬治(T29)");
        if (EmptyPct(ts.World, 29) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 29, reserveGold: 80000);
        LogM($"抵聖喬治 T29(耗{legSg.Ticks}刻，T29我={Pct(ts.World, 29, 3)}%/F11={Pct(ts.World, 29, 11)}%，F11非洲={ts.World.Forces[11].SeaAreaInfluence[2]})");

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

            // 戰時立刻搶光聖喬治 T29！
            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 29, 11, reserveGold: 40000);
            LogM($"戰時搶下聖喬治 T29 後：T29我={Pct(ts.World, 29, 3)}%/F11={Pct(ts.World, 29, 11)}%");

            // 順路向東／南清聖多美(T73) → 希拉雷奧湟(T72) → 盧安達(T33)，並在廉價 100% 港順手投雙池拉爆非洲勢力（避免折返）！
            if (ts.World.Forces[3].SeaAreaInfluence[2] < 1000)
            {
                foreach (int wp in new[] { 72, 73, 33 })
                {
                    if (ts.World.Forces[3].SeaAreaInfluence[2] >= 1000) break;
                    if (Pct(ts.World, wp, 11) <= 0 && EmptyPct(ts.World, wp) <= 0) continue;
                    ts.DepartManual(true, $"戰時搶西非 T{wp} 衝非洲1000");
                    sail.SailToPort(wp, mode, 25, $"搶西非→T{wp}({ts.World.TownStatics[wp].Name})");
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, wp, 11, reserveGold: 40000);
                    // 若該港開發度低（商投/軍投極便宜），順手各投 40 袋，下月初直接暴漲 +150 非洲勢力！
                    if (Pct(ts.World, wp, 3) >= 80 && ts.Gold > 120000 && ts.World.Towns[wp].EconomyDev < 2500)
                    {
                        ts.InvestCommercial(40, $"T{wp}廉價商投衝非洲1000");
                        ts.InvestMilitary(40, $"T{wp}廉價軍投衝非洲1000");
                    }
                    LogM($"戰時搶下 T{wp}({ts.World.TownStatics[wp].Name})");
                }
                if (ts.CurrentTown != 29)
                {
                    ts.DepartManual(true, "返聖喬治交12軍貨");
                    sail.SailToPort(29, mode, 25, "返聖喬治(T29)");
                }
            }
            // 若還差一點到 1,000，在聖喬治補雙池投資並跨月至達標（最多 2 個月）
            for (int mRound = 0; mRound < 2 && ts.World.Forces[3].SeaAreaInfluence[2] < 1000 && Pct(ts.World, 29, 3) > 0; mRound++)
            {
                if (ts.Gold > 60000) ts.InvestCommercial(60, $"聖喬治商投補非洲1000(第{mRound + 1}輪)");
                if (ts.Gold > 60000) ts.InvestMilitary(60, $"聖喬治軍投補非洲1000(第{mRound + 1}輪)");
                for (int d = 0; d < 32 && ts.World.Forces[3].SeaAreaInfluence[2] < 1000; d++)
                    ts.RestAtInn($"聖喬治等跨月結算非洲≥1000(現{ts.World.Forces[3].SeaAreaInfluence[2]})");
            }
        }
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
        //    和平過境避開 F12 守港艦隊直衝索法拉(T34，有公會！) 再於索法拉內宣戰絕殺解散 F12！（嚴禁靠港 T74 馬達加斯加！）
        ts.Phase = "解散F12與非洲第四證#150";
        ts.Goal = "目標：和平進駐索法拉再宣戰解散 F12 埃斯皮諾沙，達非洲第一過索法拉 E49/E119 海搜第四證 #150 (4/7)";

        if (ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 2)
        {
            for (int d = 0; d < 8 && ts.Rules.Schemes.FreePlayerSlot() < 0; d++)
                ts.RestAtInn("等空槽寄F12過境停戰信");
            ts.SwapCabinSlots(14, 15, "寄F12過境停戰信換華梅");
            ts.SendDiplomacyLetter(3, 12, 2, "對F12寄停戰信以和平進索法拉");
            ts.SwapCabinSlots(15, 14, "還原副官");
            LogM("已於聖喬治寄出 2 封 F12 過境停戰信（航行途中自動生效！）");
        }

        // 先靠盧安達(T33) 補滿 50 日續航，再直衝索法拉(T34)（若已停戰則零阻礙進港！）
        ts.DepartManual(true, "離聖喬治赴盧安達T33");
        sail.SailToPort(33, mode, 25, "聖喬治→盧安達(T33)");
        if (EmptyPct(ts.World, 33) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 33, reserveGold: 100000);
        LogM($"抵盧安達 T33 補滿 (rel12={SchemeRules.State(ts.World, 3, 12)})");

        // 若還沒停戰，在盧安達稍等停戰生效（最多 6 天），確保零阻礙直進索法拉！
        for (int d = 0; d < 8 && ts.World.Forces[12].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 12) == 2; d++)
            ts.RestAtInn("盧安達等F12過境停戰生效");

        ts.DepartManual(true, "和平直航索法拉(T34)");
        sail.SailToPort(34, mode, 45, "盧安達→和平直抵索法拉(T34)");
        LogM($"★零阻礙抵索法拉 T34！F12各港=[{string.Join(',', AllAfricaSafePorts.Where(p => Pct(ts.World, p, 12) > 0).Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");

        // 趁停戰中：若索法拉有空股先吃下，再於索法拉公會對 F12 宣戰！
        if (EmptyPct(ts.World, 34) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 34, reserveGold: 100000);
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
                    ts.RestAtInn("索法拉等對F12宣戰生效");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"索法拉對 F12 宣戰生效！(rel12={SchemeRules.State(ts.World, 3, 12)})");
        }

        // 先在索法拉把首都壓到保底！再掃其餘外港（開普敦 T35、莫三比克 T36、蒙巴薩 T75、摩加迪休 T37，絕不碰 T74！）
        if (ts.World.Forces[12].CapitalTownId != 98 && Pct(ts.World, 34, 12) > 0)
        {
            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 34, 12, reserveGold: 30000);
            LogM("索法拉 T34 首輪壓到底");
        }

        int[] initialF12Sweep = { 35, 36, 75, 37 };
        foreach (int pId in initialF12Sweep)
        {
            if (ts.World.Forces[12].CapitalTownId == 98) break;
            if (Pct(ts.World, pId, 12) <= 0) continue;
            ts.DepartManual(true, $"赴東非 T{pId} 清 F12");
            sail.SailToPort(pId, mode, 35, $"清 F12→T{pId}({ts.World.TownStatics[pId].Name})");
            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, pId, 12, reserveGold: 30000);
            LogM($"東非首掃 T{pId} 完");
        }

        // 萬用「雙港同步絕殺」解散 F12（與 F4/F19 同套路，絕不碰 T74！）
        int f12Rounds = 0;
        while (ts.World.Forces[12].CapitalTownId != 98 && f12Rounds < 14)
        {
            f12Rounds++;
            int cap = ts.World.Forces[12].CapitalTownId;
            // 列出所有仍有 F12 佔股的安全港（排除 T74）
            var enemyPorts = AllAfricaSafePorts.Where(p => Pct(ts.World, p, 12) > 0).ToList();
            if (enemyPorts.Count == 0) break;

            // 先把當前所在港壓到底
            if (Pct(ts.World, ts.CurrentTown, 12) > 0)
            {
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, ts.CurrentTown, 12, reserveGold: 15000);
                if (ts.World.Forces[12].CapitalTownId == 98) break;
            }

            // 若有其他港敵股 > 15% 且非本港，先飛過去壓股
            var bigRemote = AllAfricaSafePorts.Where(p => p != ts.CurrentTown && Pct(ts.World, p, 12) > 15)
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
                ts.DepartManual(true, $"赴 F12 港 T{bigRemote} 清股");
                sail.SailToPort(bigRemote, mode, 30, $"清 F12 港→T{bigRemote}");
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts, bigRemote, 12, reserveGold: 15000);
                LogM($"F12 第{f12Rounds}輪清 T{bigRemote} 完");
                continue;
            }

            // 所有剩餘 F12 敵股皆 <= 15%：原地由華梅坐鎮參謀室，對所有剩餘敵港發絕殺壞話並守港迎接解散！
            CampaignCaribbean.WithHuameiAsStaff(ts, () =>
            {
                for (int d = 0; d < 16 && ts.World.Forces[12].CapitalTownId != 98; d++)
                {
                    if (Pct(ts.World, ts.CurrentTown, 12) > 4 && ts.Gold > 10000)
                        CampaignCaribbean.WartimeBuyOutPort(ts, ts.CurrentTown, 12, reserveGold: 5000);
                    if (ts.World.Forces[12].CapitalTownId == 98) break;
                    var targets = AllAfricaSafePorts.Where(p => Pct(ts.World, p, 12) > 0 && (ts.World.Towns[p].TownFlags & 2) != 0)
                        .OrderBy(p => p == ts.CurrentTown ? 1 : 0)
                        .ThenByDescending(p => Pct(ts.World, p, 12)).ToList();
                    bool sentAny = false;
                    foreach (int tgt in targets)
                    {
                        int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 12 && s.Kind == 8 && s.TargetTownId == tgt);
                        int needSlots = Math.Clamp((Pct(ts.World, tgt, 12) + 3) / 4 + 1, 2, 4);
                        if (inFlight < needSlots && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                        {
                            int s = ts.SendTavernBadmouth(12, tgt, 1, $"第{f12Rounds}輪絕殺F12港T{tgt}(敵{Pct(ts.World, tgt, 12)}%)");
                            if (s > 0) { sentAny = true; break; }
                        }
                    }
                    if (sentAny) continue;
                    ts.RestAtInn("原地守港迎壞話解散F12");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            LogM($"F12 第{f12Rounds}輪結算後狀態");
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

        // 5. 印度洋和平第五證 #151 (5/7)：免宣戰 F13/F14！沿途買廉價空股衝至印度洋第一 → 巴斯拉 E274/E276(#184) → 卡利亥特 E116(#177) + 旅館 E117(#158) → 海搜 #151！
        ts.Phase = "印度洋第五證#151";
        ts.Goal = "目標：和平買股登印度洋第一，巴斯拉 E274/E276 得 #184、卡利亥特 E116/E117 合 #158 並海搜第五證 #151 (5/7)";

        // 先靠摩加迪休(T37) 補滿 50 日續航再北上阿拉伯海
        sail.SailToPort(37, mode, 25, "#150→摩加迪休(T37)補給");
        LogM("抵摩加迪休 T37 補滿，北赴阿拉伯海與巴斯拉");

        // 沿途買阿拉伯海空股（索哥德拉 T76 → 亞丁 T39 → 馬斯喀特 T40 → 荷姆玆 T41 → 巴斯拉 T38）衝印度洋 ≥ 1,000 且直指印度洋第一！
        foreach (int ip in new[] { 76, 39, 40, 41 })
        {
            if (EmptyPct(ts.World, ip) <= 0) continue;
            ts.DepartManual(true, $"赴印度洋 T{ip} 買空股");
            sail.SailToPort(ip, mode, 25, $"→T{ip}({ts.World.TownStatics[ip].Name})");
            CampaignMed.BuyAllEmptySharesCheapest(ts, ip, reserveGold: 100000);
            LogM($"T{ip}({ts.World.TownStatics[ip].Name}) 買空股完");
        }

        // 巴斯拉(T38)：確認印度洋 ≥ 1,000 → 造船廠 E274 → 公會 E276 得 #184！
        ts.DepartManual(true, "赴巴斯拉(T38) E274/E276");
        sail.SailToPort(38, mode, 25, "→巴斯拉(T38)");
        if (EmptyPct(ts.World, 38) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 38, reserveGold: 100000);
        if (ts.World.Forces[3].SeaAreaInfluence[3] < 1000)
            EnsureAreaFirst(ts, areaIdx: 3, "印度洋", minTarget: 1000);
        ts.VisitFacilityForEvent(2, "巴斯拉造船廠 E274");
        ts.VisitFacilityForEvent(5, "巴斯拉公會 E276 (#184)");
        if (!Held(ts, 184))
            throw new InvalidOperationException($"巴斯拉未取得 #184！(E274={ts.Session.EventRecordState(274).Completed}, E276={ts.Session.EventRecordState(276).Completed}, IN={ts.World.Forces[3].SeaAreaInfluence[3]})");
        LogM("★★★巴斯拉 E274/E276 完成！取得 #184 庫夏那朝的大盤！★★★");

        // 赴卡利亥特(T42)：沿途在喀拉蚩(T77)、哥亞(T43) 買空股確保印度洋第一（大於 F13/F14），若仍不夠順繞錫蘭(T44)／馬德拉斯(T78)／加爾各答(T45)！
        foreach (int ip in new[] { 77, 43 })
        {
            if (IsAreaFirst(ts, 3)) break;
            if (EmptyPct(ts.World, ip) <= 0) continue;
            ts.DepartManual(true, $"赴印度洋 T{ip} 買空股搶第一");
            sail.SailToPort(ip, mode, 25, $"→T{ip}({ts.World.TownStatics[ip].Name})");
            CampaignMed.BuyAllEmptySharesCheapest(ts, ip, reserveGold: 80000);
            LogM($"T{ip}({ts.World.TownStatics[ip].Name}) 買空股完 (第一={IsAreaFirst(ts, 3)})");
        }

        // 若還沒第一，南下錫蘭 T44 → 馬德拉斯 T78 → 馬斯利巴丹 T79 → 加爾各答 T45 掃空股
        if (!IsAreaFirst(ts, 3))
        {
            foreach (int ip in new[] { 44, 78, 79, 45, 46 })
            {
                if (IsAreaFirst(ts, 3)) break;
                if (EmptyPct(ts.World, ip) <= 0) continue;
                ts.DepartManual(true, $"赴東印度 T{ip} 買空股搶第一");
                sail.SailToPort(ip, mode, 25, $"→T{ip}({ts.World.TownStatics[ip].Name})");
                CampaignMed.BuyAllEmptySharesCheapest(ts, ip, reserveGold: 50000);
                LogM($"T{ip}({ts.World.TownStatics[ip].Name}) 買空股完 (第一={IsAreaFirst(ts, 3)})");
            }
        }

        // 抵卡利亥特(T42)：酒館 E116 (#177) → 旅館 E117 (#158 印度洋地圖)！
        if (ts.CurrentTown != 42)
        {
            ts.DepartManual(true, "赴卡利亥特(T42)過E116/E117");
            sail.SailToPort(42, mode, 30, "→卡利亥特(T42)");
        }
        EnsureAreaFirst(ts, areaIdx: 3, "印度洋");
        ts.VisitFacilityForEvent(4, "卡利亥特酒館 E116 (#177)");
        if (!Held(ts, 177))
        {
            EnsureAreaFirst(ts, areaIdx: 3, "印度洋", forceBoost: true);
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
        var leg151 = sail.SailToSearchItem(151, mode, 30, "海搜印度洋第五證 #151");
        if (!Held(ts, 151)) throw new InvalidOperationException("未取得印度洋第五證 #151！");
        LogM($"★★★第五證 #151 雷格·貝達入手！(5/7，耗{leg151.Ticks}刻)★★★");

        // 順路東行靠麻六甲(T47) 收尾本段（為分段 5 東南亞＋東亞收官就位！）
        var legMal = sail.SailToPort(47, mode, 35, "#151→麻六甲(T47)");
        LogM($"★★★分段 4 完成！抵麻六甲 T47(耗{legMal.Ticks}刻)，5/7 證 #149/#154/#148/#150/#151 在手！E42={ts.Session.EventRecordState(42).Completed}★★★");

        var (rs, fs) = ts.Finish($"gem01 分段4完成 #150/#151(5/7) D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 4 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
    }

    private static void SellExtraCargoShipsKeepFlagAndEagle(TapeSession ts)
    {
        if (ts.Bot.PlayerShips.Count() <= 2) return;
        // 先把水手調回 40/10，其餘船 0 人，再在造船廠賣掉非旗艦且未掛大鷲像的船
        ts.Submit(new EnterFacility(3), "賣運輸船前調水手：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId != 962, "碼頭補給");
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

    public static void EnsureAreaFirst(TapeSession ts, int areaIdx, string areaName, int minTarget = 0, bool forceBoost = false)
    {
        int target = Math.Max(minTarget, MaxRivalInfluence(ts, areaIdx));
        if (ts.World.Forces[3].SeaAreaInfluence[areaIdx] >= target && !forceBoost) return;
        Console.WriteLine($"  [{areaName}第一檢查] 我={ts.World.Forces[3].SeaAreaInfluence[areaIdx]} 目標={target}，於 T{ts.CurrentTown} 補股與投資...");
        if (EmptyPct(ts.World, ts.CurrentTown) > 0)
            CampaignMed.BuyAllEmptySharesCheapest(ts, ts.CurrentTown, reserveGold: 30000);
        if ((ts.World.Forces[3].SeaAreaInfluence[areaIdx] < target || forceBoost) && Pct(ts.World, ts.CurrentTown, 3) > 0)
        {
            ts.InvestCommercial(40, $"補{areaName}勢力商投");
            ts.InvestMilitary(40, $"補{areaName}勢力軍投");
            // 若還差一些，跨月結算新開發度勢力
            if (ts.World.Forces[3].SeaAreaInfluence[areaIdx] < target)
            {
                for (int d = 0; d < 32 && ts.World.Forces[3].SeaAreaInfluence[areaIdx] < target; d++)
                    ts.RestAtInn($"等跨月結算{areaName}第一");
            }
        }
    }

    private static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
    private static int EmptyPct(World w, int town) => Math.Max(0, 100 - w.Towns[town].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent));
    private static bool Held(TapeSession ts, int id) => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0;
}
