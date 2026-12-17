using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

public static class CampaignCaribbean
{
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
        ts.DepartManual(true, "直取牙買加");
        sail.SailToPort(61,mode,40,"哈瓦那先發宣戰");
        ts.DrinkInTavern("哈瓦那認識對手");
        LogM("哈瓦那先行");
        if(SchemeRules.State(ts.World,3,19)!=2) {
            ts.SendDiplomacyLetter(4,19,1,"F19先宣戰");
            CampaignMed.BuyAllEmptySharesCheapest(ts,61,reserveGold:20000);
            for(int i=0;i<10&&SchemeRules.State(ts.World,3,19)!=2;i++)ts.InvestCommercial(20,"同步開發哈瓦那");
        }
        foreach(int p in new[]{64,68,67,70,66,65}){
            if(ts.CurrentTown!=p){ts.DepartManual(true,"逆向清港");sail.SailToPort(p,mode,40,"直攻T"+p);}
            if(p==66||p==65) WithHuameiAsStaff(ts,()=>{
                foreach(int r in new[]{68,67,70,66,64}) {
                    if(r==p||Pct(ts.World,r,19)<=0||Pct(ts.World,r,19)>17||!CanPlanToday(ts,p)||ts.Rules.Schemes.FreePlayerSlot()<0)continue;
                    ts.SendTavernBadmouth(19,r,1,"反買港同步壓制");
                }
            });
            EnsureEmptyAndBuyOut(ts,p,19,20000);LogM("逆向清港"+p);
        }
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
        // 收費南德 P23（委拉克路斯酒館）
        if (!ts.Rules.Deck.CompanionPool().Contains(23))
            ts.VisitFacilityForEvent(4, "委拉克路斯酒館收費南德(P23)");
        if (!ts.Rules.Deck.CompanionPool().Contains(23))
            ts.VisitFacilityForEvent(0, "委拉克路斯廣場試收費南德(P23)");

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

        for(int j=0;j<24 && !ts.Rules.Shipyard.StandardShipChoices(61).Any(x=>x.ShipTypeId==3);j++){ts.InvestCommercial(20,"哈瓦那解鎖砲艦");if(j%2==1)ts.InvestMilitary(20,"哈瓦那解鎖砲艦");}
        ts.Reach(6,2000);Console.WriteLine($"Havana {ts.World.Towns[61].EconomyDev} {ts.World.Towns[61].MilitaryDev} types="+string.Join(",",ts.Rules.Shipyard.StandardShipChoices(61).Select(x=>x.ShipTypeId)));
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
