using Uw4.Bot.Harness;
using Uw4.Bot.Quest;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// gem01 分段 5：承接 07-africa-india (5/7 證 #149/#154/#148/#150/#151，麻六甲 T47)
/// → 買東南亞廉價空股衝至 ≥ 1,000（順保實驗 5 泗水 T84 不失守！）→ 麻六甲公會 E263（確認塞維 P25＋阿爾 P20 上艙）
/// → 雅加達(T50) 買 #168 → 雙港同步絕殺解散 F16 庫恩（確保東南亞第一！）
/// → 寄放 27 型大鷲像防咬、組砲艦出 sub15 港（泗水/雅加達）觸發 E105 鯊魚並砲沉（選「飼養」得 #4 幼魚！）→ 泗水(T84) 交幼魚解鎖並買 1 箱魚翅(#21)
/// → 返麻六甲(T47)：公會 E264(交魚翅) → 城門 E262(#168) → 遺跡 → 城門 E266 得 #178！
/// → 非麻六甲東南亞港碼頭 E112 → 麻六甲碼頭 E113 → 關島 V20 (E300 #185) → 馬尼拉(T49) 碼頭 E114(#159) + 廣場 E110/E141 → 海搜第六證 #152 (6/7)！
/// → 東亞收官（沿用實驗 2 最快 Variant A+B2 路線）：大阪 E278/E180 → 杭州投滿 → 澳門 E279/280/281 + 投滿 → 大阪 E282/E277/E96
/// → 北海道 V18 → 科爾夫 V22 (E305 #179) → 直航返杭州(T54) E108(#186)/E109(#160) → 海搜第七證 #153 (7/7) → 返杭州 E54 → E56 回標題完賽！！
/// </summary>
public static class CampaignSeaEastEnd
{
    private static readonly int[] SeaPorts = { 47, 81, 48, 49, 80, 51, 50, 84, 82, 83, 52, 53 };
    private static readonly int[] Sub15Ports = { 50, 51, 84, 80, 82, 83, 52, 53 };

    public static int RunSeg5(BotSession.GameData data, string commit, string prefixTapePath, string outDir, SailMode mode = SailMode.LookaheadDeadzoneFullCrew, bool signEveryStep = true)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine("=== gem01 分段 5：麻六甲(5/7) → 東南亞第六證 #152 (6/7) → 東亞第七證 #153 (7/7) → E54/E56 回標題完賽 ===");
        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 分段5完賽 ({mode})", commit, signEveryStep: signEveryStep);
        ts.ReplayPrefix(prefixTapePath, limitOps: null, writeToOut: true, verifyEndSig: true);
        var sail = new SailingEngine(ts);

        void LogM(string tag)
        {
            int sea3 = ts.World.Forces[3].SeaAreaInfluence[4];
            int ea3 = ts.World.Forces[3].SeaAreaInfluence[5];
            int f16Cap = ts.World.Forces[16].CapitalTownId;
            int rel16 = SchemeRules.State(ts.World, 3, 16);
            int proofs = Enumerable.Range(148, 7).Count(id => Held(ts, id));
            Console.WriteLine($"[Seg5] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} 證={proofs}/7 SEA={sea3} EA={ea3} F16(cap={f16Cap},rel={rel16})");
        }

        LogM("承接 07-africa-india 起點（麻六甲 T47）");

        // 0. 確保塞維(P25)與阿爾(P20)都在旗艦艙室裡（E263、E105 鯊魚幼魚必要條件！）
        EnsureOfficerOnFlagship(ts, 25, "塞維上旗艦準備E263/E105");
        EnsureOfficerOnFlagship(ts, 20, "阿爾上旗艦準備E263/E105");

        // 1. 東南亞開局：補東南亞勢力 ≥ 1,000 → 麻六甲公會 E263 → 實驗 5 搶占泗水(T84)＋雅加達(T50)買 #168 → 宣戰並解散 F16 庫恩！
        ts.Phase = "東南亞E263與解散F16";
        ts.Goal = "目標：衝東南亞勢力過 E263，於雅加達購 #168 並解散 F16 庫恩，保住泗水鎖定魚翅產地";

        if (EmptyPct(ts.World, 47) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 47, reserveGold: 100000);
        // 沿途掃廉價空股（巴鄰旁 T51 → 雅加達 T50 買 #168 並宣戰 F16 → 泗水 T84 保住實驗 5！）
        foreach (int p in new[] { 80, 51 })
        {
            if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000) break;
            if (EmptyPct(ts.World, p) <= 0) continue;
            ts.DepartManual(true, $"赴 T{p} 買空股衝東南亞1000");
            sail.SailToPort(p, mode, 20, $"→T{p}({ts.World.TownStatics[p].Name})");
            CampaignMed.BuyAllEmptySharesCheapest(ts, p, reserveGold: 100000);
            LogM($"T{p} 買空股完");
        }

        // 雅加達(T50)：買 #168 東南亞遺跡地圖 + 若 F16 存在則對 F16 宣戰（順道看所有 F16 港！）
        ts.DepartManual(true, "赴雅加達(T50)買#168與處理F16");
        sail.SailToPort(50, mode, 25, "→雅加達(T50)");
        if (!Held(ts, 168)) ts.BuyGuildItem(168, "東南亞遺跡地圖#168");
        if (EmptyPct(ts.World, 50) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 50, reserveGold: 100000);
        LogM($"雅加達 #168={Held(ts, 168)} F16港={string.Join(',', SeaPorts.Where(p => Pct(ts.World, p, 16) > 0).Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}");

        // 若 F16 未解散，立刻於雅加達對 F16 宣戰（index=4）！趁 9 天空窗先去泗水(T84) 搶佔 100% 並保實驗 5 商業 ≥ 500、再衝回麻六甲過 E263！
        if (ts.World.Forces[16].CapitalTownId != 98 && SchemeRules.State(ts.World, 3, 16) != 2)
        {
            ts.SendDiplomacyLetter(4, 16, 1, "對F16庫恩宣戰");
            LogM("已對 F16 庫恩寄出宣戰布告(9天後生效)");
        }

        // 泗水(T84，實驗 5)：搶下泗水股份（若有空股直接買滿），確保泗水商業開發 ≥ 500！
        ts.DepartManual(true, "赴泗水(T84)搶股並檢查商業度");
        sail.SailToPort(84, mode, 20, "雅加達→泗水(T84)");
        if (EmptyPct(ts.World, 84) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 84, reserveGold: 80000);
        if (Pct(ts.World, 84, 3) > 0 && ts.World.Towns[84].EconomyDev < 500)
        {
            int need = (500 - ts.World.Towns[84].EconomyDev + 14) / 15 + 2;
            ts.InvestCommercial(Math.Min(20, need), "拉高泗水商業度≥500以解鎖魚翅");
        }
        LogM($"泗水 T84 狀態：我股={Pct(ts.World, 84, 3)}% F16={Pct(ts.World, 84, 16)}% 商業={ts.World.Towns[84].EconomyDev}");

        // 若東南亞勢力仍 < 1,000，順路吃馬加撒(T83)／漢傑魯馬辰(T82) 空股
        foreach (int p in new[] { 82, 83, 48 })
        {
            if (ts.World.Forces[3].SeaAreaInfluence[4] >= 1000) break;
            if (EmptyPct(ts.World, p) <= 0) continue;
            ts.DepartManual(true, $"赴 T{p} 補東南亞勢力");
            sail.SailToPort(p, mode, 25, $"→T{p}({ts.World.TownStatics[p].Name})");
            CampaignMed.BuyAllEmptySharesCheapest(ts, p, reserveGold: 80000);
            LogM($"T{p} 買空股完");
        }

        // 返麻六甲(T47)：觸發公會 E263（開鯊魚 E105 條件！）
        ts.DepartManual(true, "返麻六甲(T47)觸發E263");
        sail.SailToPort(47, mode, 30, "→麻六甲(T47)");
        if (ts.World.Forces[3].SeaAreaInfluence[4] < 1000)
            CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 4, "東南亞", minTarget: 1000);
        ts.VisitFacilityForEvent(5, "麻六甲公會 E263 (開啟鯊魚幼魚線)");
        if (!ts.Session.EventRecordState(263).Completed)
            throw new InvalidOperationException($"麻六甲未觸發 E263！(SEA={ts.World.Forces[3].SeaAreaInfluence[4]}, P25={ts.World.FlagshipCabinPersonIds.Contains((byte)25)}, P20={ts.World.FlagshipCabinPersonIds.Contains((byte)20)})");
        LogM("★★★麻六甲 E263 完成！已解鎖鯊魚 E105 觸發條件！★★★");

        // 2. 解散 F16 庫恩（戰時清港＋雙港同步絕殺！）
        if (ts.World.Forces[16].CapitalTownId != 98)
        {
            for (int d = 0; d < 12 && SchemeRules.State(ts.World, 3, 16) != 2; d++)
                ts.RestAtInn("麻六甲等對F16宣戰生效");

            int f16Rounds = 0;
            while (ts.World.Forces[16].CapitalTownId != 98 && f16Rounds < 14)
            {
                f16Rounds++;
                int cap = ts.World.Forces[16].CapitalTownId;
                var enemyPorts = SeaPorts.Where(p => Pct(ts.World, p, 16) > 0).ToList();
                if (enemyPorts.Count == 0) break;

                if (Pct(ts.World, ts.CurrentTown, 16) > 0)
                {
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, ts.CurrentTown, 16, reserveGold: 20000);
                    if (ts.World.Forces[16].CapitalTownId == 98) break;
                }

                var bigRemote = SeaPorts.Where(p => p != ts.CurrentTown && Pct(ts.World, p, 16) > 15)
                    .OrderByDescending(p => Pct(ts.World, p, 16)).FirstOrDefault(-1);
                if (bigRemote >= 0)
                {
                    if (ts.CurrentTown == cap && Pct(ts.World, cap, 16) <= 6)
                    {
                        int pre = 0;
                        CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                        {
                            for (int d = 0; d < 12 && pre < 4 && ts.World.Forces[16].CapitalTownId != 98; d++)
                            {
                                if (CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                                {
                                    int s = ts.SendTavernBadmouth(16, cap, 1, $"F16首都T{cap}絕殺壞話({pre + 1})");
                                    if (s > 0) { pre += s; continue; }
                                }
                                if (pre >= 3) break;
                                ts.RestAtInn($"等門值發F16首都T{cap}壞話");
                            }
                        });
                        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    }
                    ts.DepartManual(true, $"赴 F16 港 T{bigRemote} 清股");
                    sail.SailToPort(bigRemote, mode, 30, $"清 F16 港→T{bigRemote}");
                    CampaignCaribbean.EnsureEmptyAndBuyOut(ts, bigRemote, 16, reserveGold: 20000);
                    LogM($"F16 第{f16Rounds}輪清 T{bigRemote} 完");
                    continue;
                }

                CampaignCaribbean.WithHuameiAsStaff(ts, () =>
                {
                    for (int d = 0; d < 16 && ts.World.Forces[16].CapitalTownId != 98; d++)
                    {
                        if (Pct(ts.World, ts.CurrentTown, 16) > 4 && ts.Gold > 10000)
                            CampaignCaribbean.WartimeBuyOutPort(ts, ts.CurrentTown, 16, reserveGold: 5000);
                        if (ts.World.Forces[16].CapitalTownId == 98) break;
                        var targets = SeaPorts.Where(p => Pct(ts.World, p, 16) > 0 && (ts.World.Towns[p].TownFlags & 2) != 0)
                            .OrderBy(p => p == ts.CurrentTown ? 1 : 0)
                            .ThenByDescending(p => Pct(ts.World, p, 16)).ToList();
                        bool sentAny = false;
                        foreach (int tgt in targets)
                        {
                            int inFlight = ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 16 && s.Kind == 8 && s.TargetTownId == tgt);
                            int needSlots = Math.Clamp((Pct(ts.World, tgt, 16) + 3) / 4 + 1, 2, 4);
                            if (inFlight < needSlots && CampaignCaribbean.CanPlanToday(ts, ts.CurrentTown) && ts.Rules.Schemes.FreePlayerSlot() >= 0)
                            {
                                int s = ts.SendTavernBadmouth(16, tgt, 1, $"第{f16Rounds}輪絕殺F16港T{tgt}(敵{Pct(ts.World, tgt, 16)}%)");
                                if (s > 0) { sentAny = true; break; }
                            }
                        }
                        if (sentAny) continue;
                        ts.RestAtInn("原地守港迎壞話解散F16");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                LogM($"F16 第{f16Rounds}輪結算後狀態");
            }
            if (ts.World.Forces[16].CapitalTownId != 98)
                throw new InvalidOperationException($"F16 尚未解散！(cap={ts.World.Forces[16].CapitalTownId})");
            LogM("★★★庫恩商會 F16 正式解散！！★★★");
        }

        // 3. 鯊魚戰 E105 取 #4 幼魚 → 泗水(T84) 換魚翅(#21) → 麻六甲 E264/E262/E266 (#178)！
        ts.Phase = "鯊魚幼魚與東南亞第六證#152";
        ts.Goal = "目標：組砲艦擊沉 E105 鯊魚領養幼魚 #4，於泗水買魚翅返麻六甲取 #178，過 E112/E113/關島/E114 海搜第六證 #152 (6/7)";

        // 到雅加達(T50) 寄放 27 型保大鷲像 #114、買 3 艘 3 型船改雙砲室（與旗艦雙砲室共 4 艦 8 砲室，鯊魚不開砲 100% 穩勝！）
        if (ts.CurrentTown != 50)
        {
            ts.DepartManual(true, "赴雅加達(T50)組砲艦打鯊魚E105");
            sail.SailToPort(50, mode, 25, "→雅加達(T50)");
        }
        HuntSharkForYoungFishAtJakarta(ts, sail, mode);
        LogM($"★★★鯊魚擊沉！#4 幼魚持有={Held(ts, 4)}★★★");

        // 赴泗水(T84)：若沒持股先買空股、確保商業 ≥ 500、清一格空艙 → 進交易所交 #4 幼魚解鎖並買 1 箱魚翅(#21)！
        ts.DepartManual(true, "載幼魚#4赴泗水(T84)解鎖並買魚翅");
        sail.SailToPort(84, mode, 20, "雅加達→泗水(T84)");
        if (Pct(ts.World, 84, 3) == 0 && EmptyPct(ts.World, 84) > 0)
            ts.SignContract(1, "泗水簽1%買魚翅");
        if (Pct(ts.World, 84, 3) > 0 && ts.World.Towns[84].EconomyDev < 500)
        {
            int need = (500 - ts.World.Towns[84].EconomyDev + 14) / 15 + 2;
            ts.InvestCommercial(Math.Min(20, need), "補泗水商業度≥500");
        }
        MainCampaign.SellAllCargo(ts, "泗水空出貨艙買魚翅");
        // 進交易所觸發交出 #4 幼魚對話並買 1 箱魚翅(21)
        CampaignNorthProof.BuyCommodityQty(ts, 21, 1, "泗水買1箱魚翅(#21)");
        if (CampaignNorthProof.CountCargo(ts, 21) < 1)
        {
            // 若第一次進交易所交出幼魚後需重進才上架，再進一次買魚翅！
            CampaignNorthProof.BuyCommodityQty(ts, 21, 1, "泗水再進交易所買1箱魚翅(#21)");
        }
        if (CampaignNorthProof.CountCargo(ts, 21) < 1)
            throw new InvalidOperationException($"泗水未買到魚翅 #21！(Eco={ts.World.Towns[84].EconomyDev}, #4Held={Held(ts, 4)})");
        LogM("★★★泗水買到魚翅 #21！！★★★");

        // 趁在泗水(非麻六甲東南亞港!)：先確保東南亞第一 → 進泗水碼頭觸發 E112（零繞路！）
        CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 4, "東南亞");
        ts.VisitFacilityForEvent(3, "泗水碼頭 E112");
        LogM($"泗水 E112={ts.Session.EventRecordState(112).Completed}");

        // 返麻六甲(T47)：公會 E264(交魚翅) → 城門 E262(#168) → 遺跡(9) → 城門 E266 (#178) → 碼頭 E113！
        ts.DepartManual(true, "載魚翅返麻六甲(T47)過E264/E262/E266/E113");
        sail.SailToPort(47, mode, 25, "泗水→麻六甲(T47)");
        ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");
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
        if (!Held(ts, 178))
            throw new InvalidOperationException($"麻六甲未取得 #178！(E264={ts.Session.EventRecordState(264).Completed}, E262={ts.Session.EventRecordState(262).Completed}, E266={ts.Session.EventRecordState(266).Completed})");
        LogM("★★★麻六甲取得 #178 古代王國的錢幣！★★★");

        // 若 E112 尚未在泗水觸發（例如剛剛補完東南亞第一），就近去巴鄰旁 T51 碼頭觸發 E112 再回麻六甲 E113
        if (!ts.Session.EventRecordState(112).Completed)
        {
            ts.DepartManual(true, "赴巴鄰旁觸發E112");
            sail.SailToPort(51, mode, 15, "麻六甲→巴鄰旁(T51)");
            CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 4, "東南亞", forceBoost: true);
            ts.VisitFacilityForEvent(3, "巴鄰旁碼頭 E112");
            ts.DepartManual(true, "返麻六甲E113");
            sail.SailToPort(47, mode, 15, "巴鄰旁→麻六甲(T47)");
        }
        ts.VisitFacilityForEvent(3, "麻六甲碼頭 E113");
        if (!ts.Session.EventRecordState(113).Completed)
            throw new InvalidOperationException($"麻六甲未觸發 E113！(E112={ts.Session.EventRecordState(112).Completed})");
        LogM("★麻六甲 E113 完成！啟程赴關島 V20 (#185) → 馬尼拉 E114 (#159) → 海搜第六證 #152！");

        // 4. 關島 V20 (E300 #185) → 馬尼拉(T49) 碼頭 E114(#159) + 廣場 E110/E141 → 海搜第六證 #152 (6/7)！
        ts.DepartManual(true, "離麻六甲→關島V20");
        sail.SailToVillage(20, mode, restIfAvailable: true, repairIfAvailable: false, maxDays: 60, label: "麻六甲→關島V20(E300 #185)");
        if (!Held(ts, 185)) throw new InvalidOperationException("關島 V20 未取得 #185！");
        LogM("★關島 V20 取得 #185！");

        sail.SailToPort(49, mode, 45, "關島V20→馬尼拉(T49)");
        ts.VisitFacilityForEvent(3, "馬尼拉碼頭 E114 (#159)");
        if (!Held(ts, 159)) throw new InvalidOperationException("馬尼拉碼頭未合出 #159！");
        // 馬尼拉廣場兩次觸發 E110 + E141（東亞大阪 E278 必要前置！）
        if (!ts.Session.EventRecordState(141).Completed) ts.VisitFacilityForEvent(0, "馬尼拉廣場 E110");
        if (!ts.Session.EventRecordState(141).Completed) ts.VisitFacilityForEvent(0, "馬尼拉廣場 E141");
        LogM($"馬尼拉完成 #159={Held(ts, 159)} E141={ts.Session.EventRecordState(141).Completed}");

        ts.DepartManual(true, "離馬尼拉海搜第六證 #152");
        var leg152 = sail.SailToSearchItem(152, mode, 25, "海搜東南亞第六證 #152");
        if (!Held(ts, 152)) throw new InvalidOperationException("未取得第六證 #152！");
        LogM($"★★★第六證 #152 庫德利之衣入手！(6/7，耗{leg152.Ticks}刻)★★★");

        // 5. 東亞收官（實驗 2 驗證最快 Variant A + B2 直航：大阪 E278/E180 → 杭州投滿 → 澳門 E279/280/281 + 投滿 → 大阪 E282/E277/E96 → V18 → 科爾夫 V22 #179 → 直返杭州 E108/E109 → 第七證 #153 → 杭州 E54→E56 回標題！）
        ts.Phase = "東亞第七證#153與結局E56";
        ts.Goal = "目標：完成大阪澳門科爾夫鏈取得 #179、東亞第一過杭州 E108/E109 海搜第七證 #153，返杭觸發 E54→E56 回標題完賽！";

        sail.SailToPort(59, mode, 45, "#152→大阪(T59)");
        ts.DrinkInTavern("大阪酒館認識櫻子");
        ts.VisitFacilityForEvent(4, "大阪酒館 E278");
        if (!ts.Session.EventRecordState(278).Completed) ts.VisitFacilityForEvent(4, "大阪酒館再進 E278");
        ts.VisitFacilityForEvent(8, "大阪旅館 E180 (#116)");
        if (Held(ts, 116)) ts.SellGuildItem(116, "虎鯨像#116");
        LogM($"大阪首訪完 E278={ts.Session.EventRecordState(278).Completed}");

        // 大阪→杭州投滿空股（絕不觸發 E44 因為 E42=False！）
        ts.DepartManual(true, "離大阪→杭州投股");
        sail.SailToPort(54, mode, 25, "大阪→杭州(T54)");
        if (EmptyPct(ts.World, 54) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 54, reserveGold: 20000);
        LogM($"杭州投資完 T54我股={Pct(ts.World, 54, 3)}%");

        // 杭州→澳門 E279/E280/E281 + 投滿空股
        ts.DepartManual(true, "離杭州→澳門E279-281");
        sail.SailToPort(56, mode, 25, "杭州→澳門(T56)");
        ts.VisitFacilityForEvent(4, "澳門酒館 E279");
        ts.VisitFacilityForEvent(3, "澳門碼頭 E280");
        ts.VisitFacilityForEvent(ts.Rules.Town.IsFacilityOpen(56, 6) ? 6 : 7, "澳門總督府 E281");
        if (EmptyPct(ts.World, 56) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 56, reserveGold: 15000);
        LogM($"澳門完成 E279={ts.Session.EventRecordState(279).Completed} E280={ts.Session.EventRecordState(280).Completed} E281={ts.Session.EventRecordState(281).Completed} T56我股={Pct(ts.World, 56, 3)}%");

        // 澳門→大阪二訪 E282 / E277 / E96
        ts.DepartManual(true, "離澳門→大阪二訪");
        sail.SailToPort(59, mode, 35, "澳門→大阪(T59)");
        ts.VisitFacilityForEvent(4, "大阪酒館 E282");
        ts.VisitFacilityForEvent(11, "大阪城門 E277 (磁石)", opts =>
        {
            var mag = opts.FirstOrDefault(o => o.Text.Contains("磁") || o.Text.Contains("石"));
            return mag?.Index ?? opts[0].Index;
        });
        ts.ClearDialogs();
        LogM($"大阪二訪完 E282={ts.Session.EventRecordState(282).Completed} E277={ts.Session.EventRecordState(277).Completed} E96={ts.Session.EventRecordState(96).Completed}");

        // 大阪 → 北海道 V18 → 科爾夫 V22 (E305 #179) → 直航返杭州(T54)（略回程 V18，實測僅 13.8 天！）
        ts.DepartManual(true, "離大阪→北海道V18");
        sail.SailToVillage(18, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 35, label: "大阪→北海道V18");
        sail.SailToVillage(22, mode, restIfAvailable: true, repairIfAvailable: false, maxDays: 45, label: "V18→科爾夫V22(E305 #179)");
        if (!Held(ts, 179)) throw new InvalidOperationException("科爾夫 V22 未取得 #179！");
        LogM("★科爾夫 V22 取得 #179！滿補直航返杭州！");

        sail.SailToPort(54, mode, 45, "科爾夫V22→直返杭州(T54)");
        // 確認東亞第一（若仍低於來島，補買杭州／泉州空股）
        if (EmptyPct(ts.World, 54) > 0 && !CampaignAfricaIndia.IsAreaFirst(ts, 5))
            CampaignMed.BuyAllEmptySharesCheapest(ts, 54, reserveGold: 10000);
        if (!CampaignAfricaIndia.IsAreaFirst(ts, 5))
        {
            if (EmptyPct(ts.World, 55) > 0)
            {
                ts.DepartManual(true, "赴泉州補東亞第一");
                sail.SailToPort(55, mode, 15, "杭州→泉州(T55)");
                CampaignMed.BuyAllEmptySharesCheapest(ts, 55, reserveGold: 10000);
                ts.DepartManual(true, "返杭州E108");
                sail.SailToPort(54, mode, 15, "泉州→杭州(T54)");
            }
            CampaignAfricaIndia.EnsureAreaFirst(ts, areaIdx: 5, "東亞");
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

        // 返杭州觸發 E54 → E56 → 結局回標題！！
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

        var (rs, fs) = ts.Finish($"gem01 李華梅A版全程完賽 D{ts.Day}+{ts.RemTick} (all7={all7}, E56={e56}, AtTitle={atTitle})", compPath, stepsPath);
        Console.WriteLine($"=== 全程完賽簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return (all7 && e56 && atTitle) ? 0 : 2;
    }

    private static void HuntSharkForYoungFishAtJakarta(TapeSession ts, SailingEngine sail, SailMode mode)
    {
        if (Held(ts, 4)) return;
        // 1. 寄放 27 型僚艦（保大鷲像 #114 防鯊魚咬掉！）
        int escortShipId = ts.Bot.PlayerFleet.ShipInstanceIds[1];
        ts.Submit(new EnterFacility(3), "打鯊魚前寄放27型：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId != 962, "碼頭補給");
            ts.ClearDialogs();
        }
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(0), "船隻交換");
        ts.ClearDialogs();
        ts.Submit(new OpenDockCrewAlloc(), "水手移旗艦");
        ts.ClearDialogs();
        int totalCrew = ts.Bot.PlayerShips.Sum(s => s.SailorCount);
        ts.Submit(new AdjustCrewAlloc(1, 0), "27型0人");
        ts.Submit(new AdjustCrewAlloc(0, Math.Min(ts.Rules.Ships.MaxCrewCapacity(ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]]), totalCrew)), "全移旗艦");
        ts.Submit(new ConfirmCrewAlloc(), "確認水手");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
        ts.Submit(new DockShipSwapOp("fleet_to_dock", 1), "寄放27型保大鷲像");
        ts.ClearDialogs();
        ts.Submit(new ConfirmDockShipSwap(), "確認寄放");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();

        // 2. 買 3 艘 3 型或 7 型船（雅加達若無 3 型優先買 7 型，否則買最大標準船），改雙砲室打鯊魚（鯊魚不開砲 100% 穩勝！）
        var std = ts.Rules.Shipyard.StandardShipChoices(ts.CurrentTown).ToList();
        int sType = std.Any(c => c.ShipTypeId == 3) ? 3
            : std.Any(c => c.ShipTypeId == 7) ? 7
            : std.OrderByDescending(c => c.Price).First().ShipTypeId;
        CampaignCaribbeanPart2.BuyShipsAtCurrentPort(ts, sType, 3, $"雅加達購3艘{sType}型打鯊魚");
        // 動態找出每艘船可改砲室(8)的 2 個艙位（優先 10,17，若船型不同則自動找兩個貨艙 10）
        ts.Submit(new EnterFacility(2), "獵鯊艦隊改雙砲室：進造船廠");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "修理"); ts.ClearDialogs(); }
        ts.Submit(new SelectShipyardMenu(3), "選改造");
        ts.ClearDialogs();
        for (int k = 0; k < ts.Bot.PlayerShips.Count(); k++)
        {
            ts.Submit(new SelectShipSlot(k), $"選船槽{k}改雙砲室");
            ts.ClearDialogs();
            var rooms = ts.Session.Screen.Remodel!.Rooms;
            var targets = new List<int>();
            foreach (int candPos in new[] { 10, 17, 11, 16, 12, 18, 9, 13 })
            {
                if (targets.Count >= 2) break;
                if (candPos < rooms.Count && (rooms[candPos] == 10 || rooms[candPos] == 9))
                    targets.Add(candPos);
            }
            foreach (int pos in targets)
            {
                for (int tr = 0; tr < 8 && ts.Session.Screen.Remodel!.Rooms[pos] != 8; tr++)
                    ts.Submit(new RemodelAction(pos), $"船{k}槽{pos}→砲室");
            }
            ts.Submit(new ConfirmRemodel(), $"確認改造船{k}");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "付款改造"); ts.ClearDialogs(); }
        }
        ts.Submit(new SelectShipSlot(-1), "退改造");
        ts.ClearDialogs();
        ts.Submit(new SelectShipyardMenu(5), "離造船廠");
        ts.ClearDialogs();
        // 派 3 位艦長（保留 P15 舵手, P22 主計, P25 塞維, P20 阿爾在旗艦！）
        var caps = ts.Rules.Deck.CompanionPool()
            .Where(p => p != 3 && p != 15 && p != 22 && p != 25 && p != 20 && p != 18 && p != 24)
            .Where(p => ts.Rules.Shipyard.CaptainRefusalLine(p) == null)
            .Take(3).ToList();
        foreach (int p in caps) EnsureOfficerOnFlagship(ts, p, $"派P{p}上甲板任獵鯊艦長");
        ts.Submit(new EnterFacility(3), "派獵鯊艦長：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId != 962, "碼頭補給");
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

        // 募水手至 240 人並均分
        ts.Submit(new EnterFacility(4), "獵鯊募水手：進酒館");
        ts.ClearDialogs();
        ts.Submit(new SelectTavernMenu(1), "請全場");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認請全場"); ts.ClearDialogs(); }
        ts.Submit(new SelectTavernMenu(2), "募水手");
        ts.ClearDialogs();
        int initCrew = ts.Bot.PlayerShips.Sum(s => s.SailorCount);
        for (int day = 0; day < 6 && ts.Session.Pending.Kind == PendingKind.YesNo; day++)
        {
            bool cont = day == 0 || (initCrew + ts.Rules.Tavern.LastRecruited < 240);
            ts.Answer(cont, cont ? "續募獵鯊水手" : "足夠停募");
            ts.ClearDialogs();
            if (!cont) break;
        }
        if (ts.Session.Pending.Screen == ScreenId.CrewAllocView)
        {
            int avail = ts.Session.Screen.CrewAlloc!.Target;
            var ships = ts.Bot.PlayerShips.ToList();
            int rem = avail;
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
        ts.SupplyAtPier("獵鯊滿補");

        // 3. 反覆從雅加達(T50，屬 sub15!) 出港觸發 E105 鯊魚（7%/次），進入海戰立刻遠距側舷砲沉並選「飼養」拿 #4 幼魚！
        int tries = 0;
        while (!Held(ts, 4) && tries < 60)
        {
            tries++;
            if (ts.IsInTownIdle())
            {
                ts.DepartManual(true, $"第{tries}次出雅加達試觸發鯊魚E105");
            }
            ts.ClearDialogs(onEventChoice: opts =>
            {
                var raise = opts.FirstOrDefault(o => o.Text.Contains("飼") || o.Text.Contains("養"));
                return raise?.Index ?? opts[0].Index;
            });
            if (ts.Session.Pending.Screen == ScreenId.NavalBattleView)
            {
                Console.WriteLine($"  [鯊魚 E105 觸發!!] 第 {tries} 次出港 D{ts.Day}+{ts.RemTick} 開打！");
                FightSharkAndAdopt(ts);
                if (Held(ts, 4)) break;
            }
            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
            {
                // 立刻回靠雅加達（幾刻而已！）再出港觸發下一次擲骰
                sail.SailToPort(50, mode, 10, "未觸發鯊魚返靠雅加達");
            }
        }
        if (!Held(ts, 4))
            throw new InvalidOperationException($"嘗試 {tries} 次出港仍未取得 #4 幼魚！");

        // 4. 返雅加達拆回旗艦貨艙退款、賣掉 3 艘獵鯊船、領回 27 型大鷲像 #114 並回復 40/10 水手與關鍵艙位！
        if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)
            sail.SailToPort(50, mode, 10, "帶幼魚#4返雅加達整編");
        CampaignCaribbeanPart2.RemodelShipsRooms(ts, new[] { 0 }, new[] { (10, 10), (17, 10) }, "旗艦改回3貨4補退款");

        ts.Submit(new EnterFacility(3), "獵鯊完取回27型：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId != 962, "碼頭補給");
            ts.ClearDialogs();
        }
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(0), "船隻交換");
        ts.ClearDialogs();
        int curCount = ts.Bot.PlayerShips.Count();
        for (int k = curCount - 1; k >= 1; k--)
        {
            ts.Submit(new DockShipSwapOp("fleet_to_dock", k), $"暫存獵鯊船槽{k}");
            ts.ClearDialogs();
        }
        var card27 = ts.Session.Screen.DockShipSwap!.DockSlots.Single(a => a.ShipId == escortShipId);
        ts.Submit(new DockShipSwapOp("dock_to_fleet", card27.Slot), "領回27型(大鷲像#114)");
        ts.ClearDialogs();
        ts.Submit(new OpenDockCrewAlloc(), "回復40/10水手");
        ts.ClearDialogs();
        ts.Submit(new AdjustCrewAlloc(0, 40), "旗艦40");
        ts.Submit(new AdjustCrewAlloc(1, 10), "27型10");
        ts.Submit(new ConfirmCrewAlloc(), "確認40/10");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "解僱餘員"); ts.ClearDialogs(); }
        ts.Submit(new ConfirmDockShipSwap(), "確認換船");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();

        // 恢復主隊關鍵艙室＋27型艦長 P26
        if (ts.Rules.Deck.CompanionPool().Contains(15)) MainCampaign.SeatOfficer(ts, 15, 8, "復位行久舵手");
        if (ts.Rules.Deck.CompanionPool().Contains(22)) MainCampaign.SeatOfficer(ts, 22, 19, "復位科魯羅主計");
        if (ts.Rules.Deck.CompanionPool().Contains(23)) MainCampaign.SeatOfficer(ts, 23, 15, "復位費南德副官");
        if (ts.Rules.Deck.CompanionPool().Contains(13)) MainCampaign.SeatOfficer(ts, 13, 3, "復位希恩瞭望");
        EnsureOfficerOnFlagship(ts, 26, "復位P26上甲板");
        ts.Submit(new EnterFacility(3), "復位27型艦長：進碼頭");
        ts.ClearDialogs();
        while (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId is 54 or 958 or 951 or 957 or 962)
        {
            ts.Answer(ts.Session.Pending.MsgId != 962, "碼頭補給");
            ts.ClearDialogs();
        }
        ts.Submit(new SelectPierMenu(1), "進船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectDockMenu(1), "任命艦長");
        ts.ClearDialogs();
        ts.Submit(new SelectShipSlot(0), "選27型");
        ts.ClearDialogs();
        ts.Submit(new SelectPerson(26), "任命P26");
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退任命"); ts.ClearDialogs(); }
        ts.Submit(new SelectDockMenu(6), "退船塢");
        ts.ClearDialogs();
        ts.Submit(new SelectPierMenu(3), "離碼頭");
        ts.ClearDialogs();
        ts.SupplyAtPier("獵鯊完輕隊滿補");
    }

    private static void FightSharkAndAdopt(TapeSession ts)
    {
        int around = 0;
        int lastCmd = -999;
        for (int n = 0; n < 1800; n++)
        {
            ts.ClearDialogs(onEventChoice: opts =>
            {
                Console.WriteLine("  [鯊魚戰後選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
                var raise = opts.FirstOrDefault(o => o.Text.Contains("飼") || o.Text.Contains("養"));
                return raise?.Index ?? opts[0].Index;
            });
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
                int bearing = ts.Rules.Sailing.Atan256(dx, dy);
                if (around == 0) around = SailingEngine.SignedAngle(lead.Heading - bearing) < 0 ? -1 : 1;
                // 保持約 55–80px 安全距離繞圈側舷砲轟（鯊魚不開砲！）
                int h = (bearing + around * (int)Math.Clamp(64 - 0.8 * (dist - 62), 20, 96)) & 255;
                if (lastCmd == -999 || Math.Abs(SailingEngine.SignedAngle(h - lastCmd)) > 6)
                {
                    int wx = (int)Math.Round(30 * Math.Sin(h * Math.PI / 128.0));
                    int wy = -(int)Math.Round(30 * Math.Cos(h * Math.PI / 128.0));
                    ts.Submit(new SteerWheel(wx, wy), $"獵鯊繞射 h={h} d={dist:F0} sharkHP={shark.Durability}", sea: true);
                    lastCmd = ts.Rules.Sailing.Atan256(wx, wy);
                }
                if (n % 60 == 0)
                    Console.WriteLine($"    [鯊魚戰] step={n} D{ts.Day}+{ts.RemTick} sharkHP={shark.Durability} leadHP={lead.Durability} dist={dist:F0}");
            }
            ts.SeaStep(1, "獵鯊砲戰步");
        }
        ts.ClearDialogs(onEventChoice: opts =>
        {
            Console.WriteLine("  [鯊魚戰後選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
            var raise = opts.FirstOrDefault(o => o.Text.Contains("飼") || o.Text.Contains("養"));
            return raise?.Index ?? opts[0].Index;
        });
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
            // 若非關鍵空艙皆已滿，暫時替換一位非核心人員（保留 3 華梅, 15 舵手, 22 主計, 23 副官, 25 塞維, 20 阿爾, 21 查理）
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
