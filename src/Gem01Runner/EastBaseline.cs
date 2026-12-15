using Uw4.Bot.Harness;
using Uw4.Bot.Quest;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// 實驗 2：獨立東亞研究基準（承接 W2/dual-spice n76459 D1796+24，嚴格標註為獨立研究，不併入 gem01 標題帶）。
/// 目的：在 D1796+24 實測跑完麻六甲 E113 → 關島 V20 → 合圖拿 #152 → 東亞拿 #153 → E54 → 杭州 E56 回標題，
/// 精確量出雙隊東亞真實最低現金需求、純等款天數、E44 觸發實況與 V22 科爾夫返杭方案。
/// </summary>
public static class EastBaseline
{
    public static int Inspect(BotSession.GameData data, string commit, string dualSpicePath)
    {
        Console.WriteLine($"=== 實驗 2 盤面檢視：重播 {dualSpicePath} 至 n76459 ===");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        using var ts = new TapeSession(data, 503003u, null, "east-inspect", commit, signEveryStep: false);
        ts.ReplayPrefix(dualSpicePath, limitOps: null, writeToOut: false, verifyEndSig: true);
        Console.WriteLine($"重播完成 ({sw.Elapsed.TotalSeconds:F1}s): n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) T{ts.CurrentTown}({ts.World.TownStatics[ts.CurrentTown].Name}) 金={ts.Gold}");

        var w = ts.World;
        var q = ts.Rules;

        // 1. 船隊與水手／續航
        Console.WriteLine("\n--- 玩家船隊 ---");
        foreach (var sh in ts.Bot.PlayerShips)
        {
            int idx = Array.IndexOf(w.Ships, sh);
            int stores = sh.RoomTypes.Count(r => r == 9);
            int cargo = sh.RoomTypes.Count(r => r == 10);
            int req = q.Ships.RequiredCrew(sh);
            int maxC = q.Ships.MaxCrewCapacity(sh);
            Console.WriteLine($"  Ship#{idx} type={sh.ShipTypeId} cap=P{sh.CaptainPersonId} dur={sh.Durability}/{sh.MaxDurability} crew={sh.SailorCount}(req={req},max={maxC}) stores={stores}({stores * 100}) water={sh.Water} food={sh.Food} fig={ShipyardRules.FigureheadOf(sh)} cargo={cargo}");
        }
        Console.WriteLine($"  FlagshipCabins={string.Join(',', w.FlagshipCabinPersonIds)}");
        Console.WriteLine($"  SailableDays={q.Pier.SailableDays()}");

        // 2. 關鍵事件與道具
        Console.WriteLine("\n--- 關鍵事件狀態 ---");
        int[] evs = { 42, 43, 44, 45, 47, 52, 54, 56, 96, 108, 109, 110, 112, 113, 114, 141, 180, 277, 278, 279, 280, 281, 282, 300, 305 };
        Console.WriteLine("  " + string.Join(" ", evs.Select(e => $"E{e}:{(ts.Session.EventRecordState(e).Completed ? "1" : "0")}")));

        Console.WriteLine("\n--- 七證與關鍵物品 ---");
        int[] items = { 148, 149, 150, 151, 152, 153, 154, 159, 160, 171, 178, 179, 185, 186, 114, 116 };
        foreach (int id in items)
        {
            var it = w.Items[id];
            bool held = (it.Flags & DeckRules.PlayerHeldFlag) != 0;
            Console.WriteLine($"  #{id} flags={it.Flags} held={held} pos=({it.PosX},{it.PosY})");
        }

        // 3. 勢力與外交（東亞 index 5、東南亞 index 4）
        Console.WriteLine("\n--- 勢力與東亞／東南亞影響力 ---");
        for (int f = 0; f < w.Forces.Length; f++)
        {
            var fo = w.Forces[f];
            if (fo.CapitalTownId == 98) continue;
            if (f == 3 || fo.SeaAreaInfluence[4] > 0 || fo.SeaAreaInfluence[5] > 0)
            {
                Console.WriteLine($"  F{f} cap=T{fo.CapitalTownId} gold={fo.TreasuryGold} rel={SchemeRules.State(w, 3, f)} friend={SchemeRules.Friendship(w, f, 3)} SEA={fo.SeaAreaInfluence[4]} EA={fo.SeaAreaInfluence[5]}");
            }
        }

        // 4. 東亞所有港與東南亞關鍵港股份與價位
        Console.WriteLine("\n--- 東亞港口盤面 ---");
        int[] eaTowns = { 54, 55, 56, 57, 58, 59, 60, 85, 89, 94, 95 };
        foreach (int tId in eaTowns)
        {
            var t = w.Towns[tId];
            var st = w.TownStatics[tId];
            var shares = string.Join(",", t.ForceShares.Where(s => s.ForceId < 26 && s.SharePercent > 0).Select(s => $"F{s.ForceId}:{s.SharePercent}%"));
            int sumPct = t.ForceShares.Where(s => s.ForceId < 26).Sum(s => (int)s.SharePercent);
            var cStep = q.Investment.CalcInvestRange(tId, 0);
            int mStep = q.Palace.MilitaryStep(tId);
            Console.WriteLine($"  T{tId}({st.Name}) active={TownQueries.IsActive(w, tId)} flags={t.TownFlags} C={t.EconomyDev} M={t.MilitaryDev} empty={100 - sumPct}% cRange={cStep} mStep={mStep} shares=[{shares}]");
        }

        // 5. 補給村 V18, V20, V22 狀態
        Console.WriteLine("\n--- 關鍵補給村 ---");
        foreach (int v in new[] { 18, 20, 22 })
        {
            var sv = q.Villages.Village(v)!;
            Console.WriteLine($"  V{v}({sv.Name}) pos=({sv.X},{sv.Y}) center=({sv.X + 16},{sv.Y + 16}) disc={q.Villages.IsDiscovered(v)}");
        }

        // 6. 地方艦隊狀態
        Console.WriteLine("\n--- 地方艦隊 ---");
        foreach (int pf in new[] { 63, 64 })
        {
            var f = w.Fleets[pf];
            var rec = w.ProxyFleetRecords[pf - 63];
            Console.WriteLine($"  #{pf} cmd=P{f.CommanderPersonId} mode={f.ActionOrderMode} pos=({f.PosX},{f.PosY}) T{f.CurrentTownId}->{f.ActionTargetTownId} cur={rec.CurrentRevenue}-{rec.CurrentExpense}-{rec.CarryoverLoss} prev={rec.PrevRevenue}-{rec.PrevExpense}-{rec.PrevCarryoverLoss}");
        }

        // 7. 櫻子等酒館女郎狀態與伴侶名單
        Console.WriteLine($"\n--- 同伴名單 ---");
        Console.WriteLine("  CompanionPool=" + string.Join(",", q.Deck.CompanionPool()));
        Console.WriteLine($"  Barmaid(T59 Osaka) / Waitresses check: P25={w.GetPerson(25).TalkMark}");
        return 0;
    }

    /// <summary>
    /// 實驗 2 實跑：從 W2/dual-spice D1796+24 (T83 馬加撒, E112 已完成) 一路跑到 E56 回標題。
    /// variant="B"：V22 科爾夫返航後才到杭州拿 E108 (#186)＋合圖 E109 (#160)＋搜 #153＋回杭州 E54→E56。
    /// variant="A"：大阪↔澳門途中先在杭州投 80%＋澳門投 100%＋泉州補點拿 E108，再跑 V22→澳門合圖搜 #153→回杭州 E54→E56。
    /// </summary>
    public static int RunToEnding(BotSession.GameData data, string commit, string dualSpicePath, string outDir, string variant)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, $"east_baseline_{variant}.tape.jsonl");
        Console.WriteLine($"=== 實驗 2（獨立研究基準）Variant {variant}：D1796+24 → E56 回標題 ===");

        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 實驗2獨立基準(W2 D1796→E56, variant {variant})", commit, signEveryStep: false);
        ts.ReplayPrefix(dualSpicePath, limitOps: null, writeToOut: true, verifyEndSig: true);
        var sail = new SailingEngine(ts);
        var mode = SailMode.LookaheadDeadzoneFullCrew;

        long minCash = ts.Gold;
        int cashWaitDays = 0;
        void LogMilestone(string tag)
        {
            if (ts.Gold < minCash) minCash = ts.Gold;
            int ea3 = ts.World.Forces[3].SeaAreaInfluence[5];
            int ea17 = ts.World.Forces[17].SeaAreaInfluence[5];
            int proofs = Enumerable.Range(148, 7).Count(id => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0);
            Console.WriteLine($"[M] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} 證={proofs}/7 EA={ea3}vs{ea17} 關係17={SchemeRules.State(ts.World, 3, 17)} E43={ts.Session.EventRecordState(43).Completed} E44={ts.Session.EventRecordState(44).Completed} 續航={ts.Rules.Pier.SailableDays()}日");
        }

        LogMilestone("起點(W2 D1796+24)");

        // 1. 馬加撒(T83) → 麻六甲(T47) 碼頭觸發 E113
        ts.Phase = "東南亞收尾";
        ts.Goal = "目標：回麻六甲觸發 E113 並赴關島 V20 拿 #185、馬尼拉合圖搜第六證 #152";
        ts.DepartManual(true, "離馬加撒→麻六甲");
        var legMalacca = sail.SailToPort(47, mode, 60, "馬加撒→麻六甲");
        LogMilestone($"抵麻六甲(耗{legMalacca.Ticks}刻)");

        // 進碼頭直接觸發 E113（若觸發事件回街道，再進碼頭出港）
        ts.VisitFacilityForEvent(3, "麻六甲碼頭 E113");
        LogMilestone($"麻六甲 E113={ts.Session.EventRecordState(113).Completed}");

        // 2. 麻六甲(T47) → 關島(V20) E300 得 #185
        ts.DepartManual(true, "離麻六甲→關島V20");
        var legGuam = sail.SailToVillage(20, mode, restIfAvailable: true, repairIfAvailable: false, maxDays: 90, label: "麻六甲→關島V20");
        LogMilestone($"關島 V20 完成(耗{legGuam.Ticks}刻) E300={ts.Session.EventRecordState(300).Completed} #185={((ts.World.Items[185].Flags & DeckRules.PlayerHeldFlag) != 0)}");

        // 3. 關島(V20) → 馬尼拉(T49) 碼頭 E114 合圖得 #159
        var legManila = sail.SailToPort(49, mode, 60, "關島V20→馬尼拉");
        LogMilestone($"抵馬尼拉(耗{legManila.Ticks}刻)");
        ts.VisitFacilityForEvent(3, "馬尼拉碼頭 E114 合圖");
        LogMilestone($"馬尼拉 E114={ts.Session.EventRecordState(114).Completed} #159={((ts.World.Items[159].Flags & DeckRules.PlayerHeldFlag) != 0)}");

        // 4. 馬尼拉(T49) → 海搜 #152 (33736,8456)
        ts.DepartManual(true, "離馬尼拉搜 #152");
        var leg152 = sail.SailToSearchItem(152, mode, 20, "海搜第六證 #152");
        LogMilestone($"★第六證 #152 入手！(耗{leg152.Ticks}刻)");

        // 5. 海搜點 → 大阪(T59) 認識櫻子＋E278（順便看 E180 旅館拿 #116 賣 4 萬）
        ts.Phase = "東亞收尾";
        ts.Goal = "目標：大阪澳門劇情→科爾夫 #179→東亞第一杭州 #186→合圖搜 #153→E54→E56 回標題";
        var legOsaka1 = sail.SailToPort(59, mode, 60, "#152→大阪");
        LogMilestone($"首抵大阪(耗{legOsaka1.Ticks}刻)");
        // 進酒館喝一次認識櫻子，再進酒館觸發 E278
        ts.DrinkInTavern("大阪酒館認識櫻子");
        ts.VisitFacilityForEvent(4, "大阪酒館觸發 E278");
        if (!ts.Session.EventRecordState(278).Completed)
        {
            // 若第一次進酒館先播別的或需再進一次
            ts.VisitFacilityForEvent(4, "大阪酒館再進觸發 E278");
        }
        // 順便進大阪旅館觸發 E180（詹姆 P14 在隊可得 #116 虎鯨像，值 40,000 金！）
        ts.VisitFacilityForEvent(8, "大阪旅館試 E180");
        if ((ts.World.Items[116].Flags & DeckRules.PlayerHeldFlag) != 0)
        {
            ts.SellGuildItem(116, "虎鯨像#116");
        }
        LogMilestone($"大阪 E278={ts.Session.EventRecordState(278).Completed} E180={ts.Session.EventRecordState(180).Completed}");

        if (variant == "A")
        {
            // Variant A：大阪→杭州先投資 80%（壓現金 <51萬防 E44！）→澳門 E279/280/281＋投資 100%→必要時泉州補點→杭州 E108
            ts.DepartManual(true, "離大阪→杭州(A)");
            var legHz1 = sail.SailToPort(54, mode, 30, "大阪→杭州(A)");
            HandlePostDockQ54(ts);
            LogMilestone($"抵杭州(A,耗{legHz1.Ticks}刻)");
            // 杭州商業投資至滿股（只要錢夠就盡量買，同時消耗現金防 E44）
            int hzEmpty = 100 - ts.World.Towns[54].ForceShares.Where(s => s.ForceId < 26).Sum(s => (int)s.SharePercent);
            if (hzEmpty > 0)
            {
                int canBuy = (int)Math.Min(hzEmpty, Math.Max(0, (ts.Gold - 15000) / 1800));
                if (canBuy > 0) ts.InvestCommercial(canBuy, "杭州商業投資");
            }
            LogMilestone($"杭州投資完(A) T54我股={Pct(ts.World, 54, 3)}%");

            ts.DepartManual(true, "離杭州→澳門(A)");
            var legMac = sail.SailToPort(56, mode, 30, "杭州→澳門(A)");
            LogMilestone($"抵澳門(A,耗{legMac.Ticks}刻)");
        }
        else
        {
            // Variant B：大阪→澳門（直接去澳門做 E279/280/281 並投資澳門 100%！）
            ts.DepartManual(true, "離大阪→澳門(B)");
            var legMac = sail.SailToPort(56, mode, 45, "大阪→澳門(B)");
            LogMilestone($"抵澳門(B,耗{legMac.Ticks}刻)");
        }

        // 澳門劇情鏈：酒館 E279 → 碼頭 E280 → 總督府/王宮 E281
        ts.VisitFacilityForEvent(4, "澳門酒館 E279");
        ts.VisitFacilityForEvent(3, "澳門碼頭 E280");
        int macPalace = ts.Rules.Town.IsFacilityOpen(56, 6) ? 6 : 7;
        ts.VisitFacilityForEvent(macPalace, "澳門總督府 E281");
        LogMilestone($"澳門劇情 E279={ts.Session.EventRecordState(279).Completed} E280={ts.Session.EventRecordState(280).Completed} E281={ts.Session.EventRecordState(281).Completed}");

        // 在澳門簽約＋軍投至盡量 100%（單價 1500，比商業 1600 便宜！）
        if (Pct(ts.World, 56, 3) == 0 && ts.Gold > 40000)
        {
            ts.SignContract(20, "澳門簽約 20%");
        }
        int macEmpty = 100 - ts.World.Towns[56].ForceShares.Where(s => s.ForceId < 26).Sum(s => (int)s.SharePercent);
        if (macEmpty > 0 && ts.Gold > 20000)
        {
            int mStep = ts.Rules.Palace.MilitaryStep(56);
            int canBuy = (int)Math.Min(macEmpty, Math.Max(0, (ts.Gold - 15000) / Math.Max(1, mStep)));
            if (canBuy > 0) ts.InvestMilitary(canBuy, "澳門軍事投資");
        }
        LogMilestone($"澳門投資完 T56我股={Pct(ts.World, 56, 3)}%");

        // 回大阪完成 E282（酒館）、E277（城門 11 選磁石）、E96（街上）
        ts.DepartManual(true, "離澳門→大阪(二訪)");
        var legOsaka2 = sail.SailToPort(59, mode, 45, "澳門→大阪(二訪)");
        LogMilestone($"二抵大阪(耗{legOsaka2.Ticks}刻)");
        ts.VisitFacilityForEvent(4, "大阪酒館 E282");
        // E277 在城門(11)，若有選項選磁石（通常為選項 0，先列印所有選項）
        ts.VisitFacilityForEvent(11, "大阪城門 E277", opts =>
        {
            Console.WriteLine("  [E277選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
            var mag = opts.FirstOrDefault(o => o.Text.Contains("磁") || o.Text.Contains("石"));
            return mag?.Index ?? opts[0].Index;
        });
        ts.ClearDialogs();
        LogMilestone($"大阪完成 E282={ts.Session.EventRecordState(282).Completed} E277={ts.Session.EventRecordState(277).Completed} E96={ts.Session.EventRecordState(96).Completed}");

        // 大阪 → 北海道 V18（補滿清疲勞）→ 科爾夫 V22（E305 得 #179＋免費住宿補給）→ 北海道 V18（免費住宿補給）→ 杭州 T54
        ts.DepartManual(true, "離大阪→北海道V18");
        var legV18a = sail.SailToVillage(18, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 45, label: "大阪→北海道V18");
        LogMilestone($"抵 V18 北海道(耗{legV18a.Ticks}刻)");

        var legV22 = sail.SailToVillage(22, mode, restIfAvailable: true, repairIfAvailable: false, maxDays: 60, label: "V18→科爾夫V22");
        LogMilestone($"抵 V22 科爾夫(耗{legV22.Ticks}刻) E305={ts.Session.EventRecordState(305).Completed} #179={((ts.World.Items[179].Flags & DeckRules.PlayerHeldFlag) != 0)}");

        if (variant != "B2")
        {
            var legV18b = sail.SailToVillage(18, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 60, label: "科爾夫V22→北海道V18");
            LogMilestone($"返 V18 北海道(耗{legV18b.Ticks}刻)");
        }

        var legHzFinal = sail.SailToPort(54, mode, 60, variant == "B2" ? "科爾夫V22→杭州(直航)" : "北海道V18→杭州");
        HandlePostDockQ54(ts);
        LogMilestone($"返抵杭州(耗{legHzFinal.Ticks}刻)");

        // 檢查東亞勢力：只買剛好足以成為東亞第一（>= 來島）的杭州空股，省投資天數與現金！
        int hzLeft = 100 - ts.World.Towns[54].ForceShares.Where(s => s.ForceId < 26).Sum(s => (int)s.SharePercent);
        int needNow = ts.World.Forces[17].SeaAreaInfluence[5] - ts.World.Forces[3].SeaAreaInfluence[5];
        if (hzLeft > 0 && needNow > 0)
        {
            int cStep = (int)ts.Rules.Investment.CalcInvestRange(54, 0);
            var hzT = ts.World.Towns[54];
            double inflPerPct = (hzT.EconomyDev + hzT.MilitaryDev + 1000) / 2000.0;
            int needPct = Math.Min(hzLeft, (int)Math.Ceiling((needNow + 4) / Math.Max(1.0, inflPerPct)));
            int canBuy = (int)Math.Min(needPct, Math.Max(0, (ts.Gold - 10000) / Math.Max(1, cStep)));
            if (canBuy > 0) ts.InvestCommercial(canBuy, "杭州商業投資爭東亞第一");
        }
        LogMilestone($"杭州補投後 T54我股={Pct(ts.World, 54, 3)}%");

        // 如果仍小於來島，檢查是否缺錢還是只需要去泉州買空股
        while (ts.World.Forces[3].SeaAreaInfluence[5] < ts.World.Forces[17].SeaAreaInfluence[5])
        {
            int needInfl = ts.World.Forces[17].SeaAreaInfluence[5] - ts.World.Forces[3].SeaAreaInfluence[5];
            int hzEmptyNow = 100 - ts.World.Towns[54].ForceShares.Where(s => s.ForceId < 26).Sum(s => (int)s.SharePercent);
            int qzEmptyNow = 100 - ts.World.Towns[55].ForceShares.Where(s => s.ForceId < 26).Sum(s => (int)s.SharePercent);
            Console.WriteLine($"  [東亞第一差額] 尚差 {needInfl} 勢力（金={ts.Gold:N0}，杭州空={hzEmptyNow}%，泉州空={qzEmptyNow}%）");

            if (hzEmptyNow > 0 && ts.Gold >= 15000)
            {
                int cStep = (int)ts.Rules.Investment.CalcInvestRange(54, 0);
                int buy = Math.Min(hzEmptyNow, (int)((ts.Gold - 5000) / Math.Max(1, cStep)));
                if (buy > 0) { ts.InvestCommercial(buy, "杭州再投"); continue; }
            }
            if (qzEmptyNow > 0 && ts.Gold >= 30000 && ts.CurrentTown == 54)
            {
                // 去泉州買空股（距離僅約 2-3 天！）
                ts.DepartManual(true, "離杭州→泉州補勢力");
                var legQz = sail.SailToPort(55, mode, 20, "杭州→泉州補勢力");
                LogMilestone($"抵泉州補股(耗{legQz.Ticks}刻)");
                int mStep = ts.Rules.Palace.MilitaryStep(55);
                int buy = Math.Min(qzEmptyNow, (int)((ts.Gold - 5000) / Math.Max(1, mStep)));
                if (buy > 0) ts.InvestMilitary(buy, "泉州軍事投資");
                LogMilestone($"泉州投完 T55我股={Pct(ts.World, 55, 3)}%");
                if (ts.World.Forces[3].SeaAreaInfluence[5] >= ts.World.Forces[17].SeaAreaInfluence[5])
                {
                    // 回杭州領 E108
                    ts.DepartManual(true, "離泉州→杭州領 E108");
                    sail.SailToPort(54, mode, 20, "泉州→杭州");
                    break;
                }
            }
            // 若真沒錢，住宿等月結入帳並精確記「純等款天數」
            ts.RestAtInn("等月結入帳");
            cashWaitDays++;
            if (cashWaitDays > 180) throw new Exception("東亞等款超過 180 天！");
        }

        if (ts.CurrentTown != 54)
        {
            ts.DepartManual(true, "回杭州拿 E108");
            sail.SailToPort(54, mode, 20, "返杭州");
        }

        // 杭州公會 E108 得 #186
        ts.VisitFacilityForEvent(5, "杭州公會 E108 取 #186");
        LogMilestone($"杭州 E108={ts.Session.EventRecordState(108).Completed} #186={((ts.World.Items[186].Flags & DeckRules.PlayerHeldFlag) != 0)}");

        // 杭州碼頭 E109 合圖得 #160
        ts.VisitFacilityForEvent(3, "杭州碼頭 E109 合圖");
        LogMilestone($"杭州 E109={ts.Session.EventRecordState(109).Completed} #160={((ts.World.Items[160].Flags & DeckRules.PlayerHeldFlag) != 0)}");

        // 出航搜第七證 #153 (32328,7784)
        ts.DepartManual(true, "離杭州搜 #153");
        var leg153 = sail.SailToSearchItem(153, mode, 30, "海搜第七證 #153");
        LogMilestone($"★第七證 #153 入手！(耗{leg153.Ticks}刻)");

        // 返杭州觸發 E54 → E56 → 回標題！
        var legEnd = sail.SailToPort(54, mode, 30, "#153→杭州結局");
        LogMilestone($"抵杭州結局(耗{legEnd.Ticks}刻) E54={ts.Session.EventRecordState(54).Completed} E56={ts.Session.EventRecordState(56).Completed} screen={ts.Session.Pending.Screen}");

        // 若 E54/E56 還沒進標題，試清對話或進設施掃描
        ts.ClearDialogs();
        if (ts.Session.Pending.Screen != ScreenId.TitleView && ts.IsInTownIdle())
        {
            ts.VisitFacilityForEvent(5, "杭州進公會觸發結局掃描");
            ts.ClearDialogs();
        }

        bool all7 = Enumerable.Range(148, 7).All(id => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0);
        bool e56 = ts.Session.EventRecordState(56).Completed;
        bool endReq = new LiveEventState(ts.Session).EndingRequested;
        bool atTitle = ts.Session.Pending.Screen == ScreenId.TitleView;
        Console.WriteLine($"\n=== 實驗 2 (Variant {variant}) 總結 ===");
        Console.WriteLine($"  完賽判定: all7={all7} E56={e56} EndingRequested={endReq} AtTitle={atTitle}");
        Console.WriteLine($"  總天數: D{ts.Day}+{ts.RemTick} (tick={ts.Tick}, n={ts.Ops})");
        Console.WriteLine($"  現金低點: {minCash:N0}｜終點現金: {ts.Gold:N0}｜純等款天數: {cashWaitDays} 天");
        ts.Finish($"east-baseline-{variant} D{ts.Day}+{ts.RemTick}");
        return 0;
    }

    private static void HandlePostDockQ54(TapeSession ts)
    {
        if (ts.Session.Pending.Kind == PendingKind.YesNo && ts.Session.Pending.MsgId == 54)
        {
            ts.Answer(true, "事件後確認補給");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.PierMenu)
        {
            ts.Submit(new SelectPierMenu(3), "退出碼頭回街道");
            ts.ClearDialogs();
        }
    }

    private static int Pct(World w, int town, int forceId)
        => w.Towns[town].ForceShares.Where(z => z.ForceId == forceId).Sum(z => (int)z.SharePercent);
}
