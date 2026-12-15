using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

/// <summary>
/// gem01 分段 2A：承接自家 02-med-proof-149 (D272+2 地中海海面，#149 1/7 已持、金 193,535)
/// → 塞爾維亞(T13) 買 #111 裝備＋旗艦空槽改參謀室(19)
/// → 南特(T4) 買 100% 股
/// → 倫敦(T0) 造船廠 E213 開 #95 → 海搜 #95 → 倫敦賣 #95 (+262.4k)
/// → 阿姆斯特丹(T2) 買 #162/#128 ＋投股使北海勢力 ≥ 700（若不足順路補布魯日 T3 / 漢堡 T5）
/// → 倫敦(T0) 送 #128 給瑪麗 → 碼頭 E256 → 公會 E257 開萊姆 #21 情報
/// → 綠角(T32) 補給 → 聖多美外海海搜萊姆 #21
/// → 創新路線：不回頭綠角！從聖多美 #21 滿續航直穿大西洋抵卡恩內(T71)（省 10+ 天回頭路！），酒館認 F18/F19 首領 P54！
/// </summary>
public static class CampaignNorthLime
{
    public static int RunSeg2A(BotSession.GameData data, string commit, string prefixTapePath, string outDir, SailMode mode = SailMode.LookaheadDeadzoneFullCrew, bool signEveryStep = true)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine($"=== gem01 分段 2A：D272+2 #149 → 北海前置(#95/E257) → 聖多美萊姆 #21 → 直穿大西洋抵卡恩內(T71) ===");
        using var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 分段2A ({mode})", commit, signEveryStep: signEveryStep);
        ts.ReplayPrefix(prefixTapePath, limitOps: null, writeToOut: true, verifyEndSig: true);
        var sail = new SailingEngine(ts);
        ExecuteSeg2A(ts, sail, mode, R2Options.Baseline);
        var (rs, fs) = ts.Finish($"gem01 分段2A完成 卡恩內T71+萊姆#21 D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
        Console.WriteLine($"=== 分段 2A 簽章: n={ts.Ops} D{ts.Day}+{ts.RemTick} (t={ts.Tick}) rs={rs} ===");
        ts.Dispose();
        TapeSession.GzipFile(tapePath, tapePath + ".gz");
        return 0;
    }

    public static void ExecuteSeg2A(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        void LogM(string tag)
        {
            int ns3 = ts.World.Forces[3].SeaAreaInfluence[0];
            Console.WriteLine($"[2A] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} NS={ns3} 續航={ts.Rules.Pier.SailableDays()}日");
        }

        LogM("承接 02-med-proof-149 起點（海上）");

        // 1. 海上直接航向塞爾維亞(T13)：買 #111 孫子兵法並裝給華梅(P3)，再把 7 型空唯一艙(槽 12)改為參謀室(19)（0金2天）
        ts.Phase = "北海前置與萊姆";
        ts.Goal = "目標：塞爾維亞備妥 #111 與參謀室，北海收 #95 變現並開 E257 萊姆情報，南下搜 #21 直渡大西洋抵卡恩內";
        var legSev = sail.SailToPort(13, mode, 30, "#149→塞爾維亞");
        LogM($"抵塞爾維亞(耗{legSev.Ticks}刻)");

        ts.BuyGuildItem(111, "孫子兵法#111");
        ts.EquipItemOnPerson(3, 111, "華梅裝備#111");

        // 檢視 7 型旗艦現有艙位，挑選無人佔用的唯一艙位（優先槽 12，若不在 12..20 則挑第一個空唯一艙）
        var flagShip = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
        Console.WriteLine($"  [旗艦艙室] rooms={string.Join(',', flagShip.RoomTypes)} cabins={string.Join(',', ts.World.FlagshipCabinPersonIds.Take(24))}");
        int staffCabinSlot = -1;
        for (int s = 0; s < flagShip.RoomTypes.Length; s++)
            if (flagShip.RoomTypes[s] == 19) { staffCabinSlot = s; break; }
        if (staffCabinSlot < 0)
        {
            // 優先 12（若為唯一艙 12..20 且無人），否則找任一無人且為唯一艙(12..20)且非 15(副官)/19(參謀) 的格
            if (flagShip.RoomTypes[12] is >= 12 and <= 20 && ts.World.FlagshipCabinPersonIds[12] == 236)
                staffCabinSlot = 12;
            else
            {
                for (int s = 0; s < flagShip.RoomTypes.Length; s++)
                {
                    if (flagShip.RoomTypes[s] is >= 12 and <= 20 && flagShip.RoomTypes[s] != 15 && ts.World.FlagshipCabinPersonIds[s] == 236)
                    { staffCabinSlot = s; break; }
                }
            }
            if (staffCabinSlot < 0) throw new InvalidOperationException("找不到可改裝為參謀室(19)的空唯一艙位！");
            ts.RemodelFlagshipCabin(staffCabinSlot, 19, $"旗艦槽{staffCabinSlot}改參謀室(19)");
        }
        LogM($"塞爾維亞完成 #111已裝={ts.World.GetPerson(3).EquippedItems.Contains((byte)111)} 參謀室槽={staffCabinSlot}");

        // 2. 塞爾維亞(T13) → 南特(T4)：買 100% 股（北海勢力 +260），喝一杯認 F5
        ts.DepartManual(true, "離塞爾維亞→南特");
        var legNan = sail.SailToPort(4, mode, 30, "塞爾維亞→南特");
        LogM($"抵南特(耗{legNan.Ticks}刻)");
        CampaignMed.BuyAllEmptySharesCheapest(ts, 4, reserveGold: 20000);
        ts.DrinkInTavern("南特酒館認識F5");
        LogM($"南特完成 T4股={Pct(ts.World, 4, 3)}%");

        // 3. 南特(T4) → 倫敦(T0)：造船廠 E213 開 #95 情報、酒館喝一杯、出海搜 #95 再回倫敦變現 (+262.4k)
        ts.DepartManual(true, "離南特→倫敦");
        var legLon1 = sail.SailToPort(0, mode, 35, "南特→倫敦");
        ts.VisitFacilityForEvent(2, "倫敦造船廠 E213 開 #95 情報");
        ts.DrinkInTavern("倫敦酒館認識勢力");
        LogM($"倫敦 E213={ts.Session.EventRecordState(213).Completed} #95flags={ts.World.Items[95].Flags} pos=({ts.World.Items[95].PosX},{ts.World.Items[95].PosY})(耗{legLon1.Ticks}刻)");

        ts.DepartManual(true, "離倫敦海搜 #95");
        var leg95 = sail.SailToSearchItem(95, mode, 25, "海搜北海大寶 #95");
        LogM($"★取得 #95！(耗{leg95.Ticks}刻)");

        if (opt.Round2 && opt.SkipDuplicateLondonStop)
        {
            // ★R2 省 6–8 天：海搜 #95 後直奔阿姆斯特丹(T2)賣 #95＋買 #162/#128＋投 NS≥700，省掉倫敦多餘一次停靠！
            var legAms = sail.SailToPort(2, mode, 25, "#95→直赴阿姆斯特丹變現");
            ts.SellGuildItem(95, "#95");
            ts.BuyGuildItem(162, "北海地圖#162");
            ts.BuyGuildItem(128, "瑪麗禮物#128");
            BuySharesUntilNsTarget(ts, 2, targetNs: 700, reserveGold: 120000);
            LogM($"★R2直赴阿姆斯特丹賣#95完成 T2股={Pct(ts.World, 2, 3)}% #162={Held(ts, 162)} #128={Held(ts, 128)}(耗{legAms.Ticks}刻)");
        }
        else
        {
            var legLon2 = sail.SailToPort(0, mode, 25, "#95→倫敦變現");
            ts.SellGuildItem(95, "#95");
            ts.DrinkInTavern("倫敦酒館認瑪麗/F4");
            LogM($"倫敦賣 #95 完成(耗{legLon2.Ticks}刻)");

            // 4. 倫敦(T0) → 阿姆斯特丹(T2)：買 #162/#128，投資到北海勢力 ≥ 700（若 T2 空股不夠，再補布魯日 T3 / 漢堡 T5）
            ts.DepartManual(true, "離倫敦→阿姆斯特丹");
            var legAms = sail.SailToPort(2, mode, 15, "倫敦→阿姆斯特丹");
            ts.BuyGuildItem(162, "北海地圖#162");
            ts.BuyGuildItem(128, "瑪麗禮物#128");
            BuySharesUntilNsTarget(ts, 2, targetNs: 700, reserveGold: 120000);
            LogM($"阿姆斯特丹完成 T2股={Pct(ts.World, 2, 3)}% #162={Held(ts, 162)} #128={Held(ts, 128)}(耗{legAms.Ticks}刻)");
        }

        int[] fallbackNsTowns = { 3, 5, 7 }; // 布魯日、漢堡、奧斯陸
        foreach (int fb in fallbackNsTowns)
        {
            if (ts.World.Forces[3].SeaAreaInfluence[0] >= 700) break;
            ts.DepartManual(true, $"往 T{fb} 補北海勢力至700");
            var legFb = sail.SailToPort(fb, mode, 20, $"補北海勢力→T{fb}");
            BuySharesUntilNsTarget(ts, fb, targetNs: 700, reserveGold: 100000);
            LogM($"補投 T{fb}({ts.World.TownStatics[fb].Name})完成(耗{legFb.Ticks}刻) 股={Pct(ts.World, fb, 3)}%");
        }
        if (ts.World.Forces[3].SeaAreaInfluence[0] < 700)
            throw new InvalidOperationException($"北海勢力仍不足 700（目前 {ts.World.Forces[3].SeaAreaInfluence[0]}）！");

        // 5. 返倫敦(T0)：送 #128 給瑪麗 → 碼頭 E256 → 公會 E257 開萊姆 #21 情報！
        ts.DepartManual(true, "返倫敦開 E257 萊姆情報");
        var legLon3 = sail.SailToPort(0, mode, 35, "返倫敦 E256/E257");
        // 確認已認識瑪麗並成功送出 #128（部分種子須喝 2 次才自我介紹！）
        MainCampaign.GiftItemInTavern(ts, 128, "禮物#128");
        for (int tr = 0; tr < 4 && Held(ts, 128); tr++)
        {
            ts.DrinkInTavern($"倫敦認識瑪麗(第{tr + 1}次)");
            MainCampaign.GiftItemInTavern(ts, 128, "禮物#128");
        }
        ts.VisitFacilityForEvent(3, "倫敦碼頭 E256");
        ts.VisitFacilityForEvent(5, "倫敦公會 E257 開萊姆 #21 情報");
        LogM($"倫敦 E256={ts.Session.EventRecordState(256).Completed} E257={ts.Session.EventRecordState(257).Completed} #21flags={ts.World.Items[21].Flags} pos=({ts.World.Items[21].PosX},{ts.World.Items[21].PosY})(耗{legLon3.Ticks}刻)");

        if ((ts.World.Items[21].Flags & 1) == 0)
            throw new InvalidOperationException($"E257 未開啟萊姆 #21 情報！(flags={ts.World.Items[21].Flags})");

        // 6. 倫敦(T0) → 綠角(T32 滿補) → 聖多美外海搜萊姆 #21 → 不回頭綠角，直穿大西洋抵卡恩內(T71)！
        ts.Phase = "萊姆與橫渡大西洋";
        ts.Goal = "目標：綠角滿補→聖多美海搜萊姆 #21→直穿大西洋抵卡恩內(T71)並認識 F18/F19";
        ts.DepartManual(true, "離倫敦直奔綠角");
        var legCV = sail.SailToPort(32, mode, 35, "倫敦→綠角");
        LogM($"抵綠角補給(耗{legCV.Ticks}刻)");

        ts.DepartManual(true, "離綠角搜聖多美萊姆 #21");
        var legLime = sail.SailToSearchItem(21, mode, 30, "聖多美外海搜萊姆 #21");
        LogM($"★取得萊姆 #21！(耗{legLime.Ticks}刻，剩續航={ts.Rules.Pier.SailableDays()}日，舊線 D410+9！)");

        // 確認剩餘續航：若有 ≥ 28 日直接從聖多美外海直穿大西洋到卡恩內(T71)！否則先靠綠角補給再橫渡
        if (ts.Rules.Pier.SailableDays() >= 28)
        {
            Console.WriteLine($"  [直渡決策] 聖多美外海剩餘續航 {ts.Rules.Pier.SailableDays()} 日 ≥ 28 日 → 省去回頭綠角，直奔卡恩內(T71)！");
            var legCay = sail.SailToPort(71, mode, 50, "聖多美#21→直穿大西洋→卡恩內(T71)");
            LogM($"★★★直抵卡恩內 T71！(耗{legCay.Ticks}刻＝{legCay.Ticks / 48.0:F1}天，舊線綠角出發抵 T71 為 D439+)★★★");
        }
        else
        {
            var legCV2 = sail.SailToPort(32, mode, 25, "聖多美#21→綠角補給");
            LogM($"返綠角補給(耗{legCV2.Ticks}刻)");
            ts.DepartManual(true, "離綠角橫渡大西洋→卡恩內");
            var legCay = sail.SailToPort(71, mode, 30, "綠角→卡恩內(T71)");
            LogM($"★★★抵卡恩內 T71！(耗{legCay.Ticks}刻)★★★");
        }

        // 在卡恩內酒館喝兩次認識 F18(馬爾德納德) 與 F19(埃斯康特 P54)（不進小海域 19 港，保留 #40 休眠！）
        ts.DrinkInTavern("卡恩內喝一杯認 F18");
        ts.DrinkInTavern("卡恩內喝一杯認 F19(P54)");
        ts.TreatTavern("卡恩內請全場聞 #54");
        var rivals = ts.Rules.Schemes.RegionRivals(71);
        LogM($"卡恩內完成！認識勢力={string.Join(',', rivals)} #54flags={ts.World.Items[54].Flags} E51={ts.Session.EventRecordState(51).Completed}");
    }

    private static void BuySharesUntilNsTarget(TapeSession ts, int townId, int targetNs, long reserveGold)
    {
        if (ts.World.Forces[3].SeaAreaInfluence[0] >= targetNs) return;
        int empty = EmptyPct(ts.World, townId);
        if (empty <= 0) return;

        var t = ts.World.Towns[townId];
        double inflPerPct = (t.EconomyDev + t.MilitaryDev + 1000) / 2000.0;
        int needPts = targetNs - ts.World.Forces[3].SeaAreaInfluence[0];
        int needPct = Math.Min(empty, Math.Max(1, (int)Math.Ceiling(needPts / Math.Max(0.5, inflPerPct)) + 2));

        if (Pct(ts.World, townId, 3) == 0 && needPct > 0)
        {
            int cPrice = (t.EconomyDev + t.MilitaryDev) / 4;
            int qty = Math.Min(20, Math.Min(needPct, (int)Math.Max(0, (ts.Gold - reserveGold) / Math.Max(1, cPrice))));
            if (qty > 0) ts.SignContract(qty, $"T{townId} 簽約補北海勢力");
        }
        while (ts.World.Forces[3].SeaAreaInfluence[0] < targetNs && EmptyPct(ts.World, townId) > 0)
        {
            int remPts = targetNs - ts.World.Forces[3].SeaAreaInfluence[0];
            int remEmpty = EmptyPct(ts.World, townId);
            int wantPct = Math.Min(remEmpty, Math.Min(20, Math.Max(1, (int)Math.Ceiling(remPts / Math.Max(0.5, inflPerPct)))));
            int cStep = (int)ts.Rules.Investment.CalcInvestRange(townId, 0);
            int mStep = ts.Rules.Palace.MilitaryStep(townId);
            bool useMil = mStep > 0 && (cStep <= 0 || mStep <= cStep) && (ts.Rules.Town.IsFacilityOpen(townId, 6) || ts.Rules.Town.IsFacilityOpen(townId, 7));
            int step = useMil ? mStep : cStep;
            int bags = Math.Min(wantPct, (int)Math.Max(0, (ts.Gold - reserveGold) / Math.Max(1, step)));
            if (bags <= 0) break;
            if (useMil) ts.InvestMilitary(bags, $"T{townId} 軍投補北海");
            else ts.InvestCommercial(bags, $"T{townId} 商投補北海");
        }
    }

    public static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
    public static int EmptyPct(World w, int town) => Math.Max(0, 100 - w.Towns[town].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent));

    private static bool Held(TapeSession ts, int itemId)
        => (ts.World.Items[itemId].Flags & DeckRules.PlayerHeldFlag) != 0;
}
