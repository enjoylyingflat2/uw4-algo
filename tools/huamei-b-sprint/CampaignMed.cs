using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

public static class CampaignMed
{
    public static void ExecuteSeg1B(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
    {
        void LogM(string tag)
        {
            int med3 = ts.World.Forces[3].SeaAreaInfluence[1];
            int medMaxOther = Enumerable.Range(0, 24).Where(f => f != 3 && ts.World.Forces[f].CapitalTownId != 98).Max(f => (int)ts.World.Forces[f].SeaAreaInfluence[1]);
            Console.WriteLine($"[1B] D{ts.Day}+{ts.RemTick} (t={ts.Tick} n={ts.Ops}) {tag} | T{ts.CurrentTown} 金={ts.Gold:N0} MED={med3}(次/首={medMaxOther}) 續航={ts.Rules.Pier.SailableDays()}日");
        }

        LogM("承接 01-eagle-114 起點");

        // 1. 卡利亥特(T42) → 開普敦(T35)（略摩加迪休，不觸發 E47、F12 保持中立！若續航 < 40 日先中停索法拉 T34 防斷糧）→ 卡里比布村(V9) → 聖喬治(T29)
        ts.Phase = "非洲西行";
        ts.Goal = "目標：繞好望角赴聖喬治收曼努埃爾(P26)與買 #165，再北上馬德拉與里斯本";
        if (ts.Rules.Pier.SailableDays() < 40)
        {
            ts.SupplyAtPier("卡利亥特出發前滿補");
            if (ts.Rules.Pier.SailableDays() < 40)
            {
                ts.DepartManual(true, "續航不足40日→先靠索法拉(T34)中繼補給");
                sail.SailToPort(34, mode, 45, "卡利亥特→索法拉中繼補給");
            }
        }
        ts.DepartManual(true, "離卡利亥特→開普敦");
        var legCape = sail.SailToPort(35, mode, 60, "卡利亥特→開普敦");
        LogM($"抵開普敦(耗{legCape.Ticks}刻) F12關係={SchemeRules.State(ts.World, 3, 12)}");

        ts.DepartManual(true, "離開普敦→卡里比布V9");
        var legV9 = sail.SailToVillage(9, mode, restIfAvailable: false, repairIfAvailable: true, maxDays: 30, label: "開普敦→卡里比布V9");
        LogM($"過卡里比布 V9(耗{legV9.Ticks}刻)");

        var legSG = sail.SailToPort(29, mode, 45, "卡里比布V9→聖喬治");
        LogM($"抵聖喬治(耗{legSG.Ticks}刻)");
        // 碼頭 E140 收 P26 曼努埃爾（若有選項印出並選招募）
        ts.VisitFacilityForEvent(3, "聖喬治碼頭 E140 收曼努埃爾(P26)", opts =>
        {
            Console.WriteLine("  [E140選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
            return opts[^1].Index; // 「再考慮」或招募選項，先看印出確認
        });
        ts.BuyGuildItem(165, "非洲地圖#165");
        LogM($"聖喬治完成 E140={ts.Session.EventRecordState(140).Completed} P26={ts.Rules.Deck.CompanionPool().Contains(26)} #165={Held(ts, 165)}");

        // 2. 聖喬治(T29) → 綠角(T32 補給) → 馬德拉(T30 簽約＋軍投至 76%) → 里斯本(T11)
        ts.DepartManual(true, "離聖喬治→綠角");
        var legCV = sail.SailToPort(32, mode, 30, "聖喬治→綠角");
        LogM($"抵綠角補給(耗{legCV.Ticks}刻)");

        ts.DepartManual(true, "離綠角→馬德拉");
        var legMad = sail.SailToPort(30, mode, 30, "綠角→馬德拉");
        LogM($"抵馬德拉(耗{legMad.Ticks}刻)");

        ts.DepartManual(true, "離馬德拉→里斯本");
        var legLis = sail.SailToPort(11, mode, 25, "馬德拉→里斯本");
        LogM($"抵里斯本(耗{legLis.Ticks}刻) 日期={Uw4.Core.Time.Calendar.At(ts.Tick).MonthIndex + 1}/{Uw4.Core.Time.Calendar.At(ts.Tick).DayInMonth + 1}");
        // 里斯本：E62 收 P7 傑拿斯（碼頭或酒館/街道，進酒館/碼頭觸發）、E175 旅館拿 #83（需月中 >=15 日，若不到 15 日先繼續或等？先看抵達日期！）、公會買 #125
        ts.VisitFacilityForEvent(4, "里斯本酒館試 E62");
        if (!ts.Rules.Deck.CompanionPool().Contains(7))
            ts.VisitFacilityForEvent(3, "里斯本碼頭試 E62");
        if (!ts.Rules.Deck.CompanionPool().Contains(7))
            ts.VisitFacilityForEvent(2, "里斯本造船廠試 E62");
        if (!ts.Rules.Deck.CompanionPool().Contains(7))
            ts.VisitFacilityForEvent(0, "里斯本廣場試 E62");
        ts.VisitFacilityForEvent(8, "里斯本旅館 E175 取 #83");
        ts.BuyGuildItem(125, "六分儀#125");
        LogM($"里斯本完成 E62={ts.Session.EventRecordState(62).Completed} P7={ts.Rules.Deck.CompanionPool().Contains(7)} E175={ts.Session.EventRecordState(175).Completed} #83={Held(ts, 83)} #125={Held(ts, 125)}");

        // 3. 里斯本(T11) → 塞爾維亞(T13 E58 收 P17、買 #124) → 休達(T12 買空股卡位) → 熱那亞(T15 買 #136)
        ts.Phase = "地中海雙寶與第一證";
        ts.Goal = "目標：取 #136、開 #106/#102 雙寶變現 57 萬、和平買股登地中海第一、過休達 E93 搜 #149";
        ts.DepartManual(true, "離里斯本→塞爾維亞");
        var legSev = sail.SailToPort(13, mode, 15, "里斯本→塞爾維亞");
        LogM($"抵塞爾維亞(耗{legSev.Ticks}刻)");
        if (!ts.Rules.Deck.CompanionPool().Contains(17))
            ts.VisitFacilityForEvent(4, "塞爾維亞酒館試 E58");
        ts.BuyGuildItem(124, "測量儀#124");
        LogM($"塞爾維亞完成 E58={ts.Session.EventRecordState(58).Completed} P17={ts.Rules.Deck.CompanionPool().Contains(17)} #124={Held(ts, 124)}");

        ts.DepartManual(true, "離塞爾維亞→熱那亞");
        var legGen = sail.SailToPort(15, mode, 25, "塞爾維亞→熱那亞");
        LogM($"抵熱那亞(耗{legGen.Ticks}刻)");
        ts.BuyGuildItem(136, "天鵝絨披肩#136");
        LogM($"熱那亞買 #136={Held(ts, 136)}");
        // 若 #136 在此種子被運送委託佔用（沒有扣錢）無法贈送給內莉，順手買任何架上禮物備用！
        int backupMedGift = -1;
        if ((ts.World.Items[136].Flags & 0x20) != 0 || !Held(ts, 136))
            backupMedGift = TryBuyAnyCounterGift(ts, "熱那亞備買架上禮物");

        ts.DepartManual(true,"熱那亞直抵雅典");
        sail.SailToPort(19,mode,40,"雅典");
        ts.BuyGuildItem(164,"神殿地圖");
        ts.DepartManual(true,"雅典直抵亞力山卓");
        sail.SailToPort(25,mode,30,"亞力山卓");
        BuyAllEmptySharesCheapest(ts,25,0);
        ts.Reach(1,Math.Max(1000,Enumerable.Range(0,24).Where(f=>f!=3&&ts.World.Forces[f].CapitalTownId!=98).Max(f=>(int)ts.World.Forces[f].SeaAreaInfluence[1])+1));
        // 碼頭 E137 收 P16 鐵禮列
        ts.VisitFacilityForEvent(3, "亞力山卓碼頭 E137 收鐵禮列(P16)");
        // 酒館喝一次認識內莉，送 #136，再進酒館 E221 開遺跡 9
        ts.DrinkInTavern("亞力山卓認識內莉");
        MainCampaign.GiftItemInTavern(ts, 136, "天鵝絨披肩#136");
        ts.VisitFacilityForEvent(4, "亞力山卓酒館 E221 開金字塔");
        if (!ts.Rules.Town.IsFacilityOpen(25, 9))
        {
            // 若 #136 被運送委託佔用而無法贈送，用熱那亞備買或亞力山卓公會架上禮物（127..147）補送給內莉開 E221！
            int boughtGift = (backupMedGift > 0 && Held(ts, backupMedGift)) ? backupMedGift : TryBuyAnyCounterGift(ts, "亞力山卓補買禮物開E221");
            if (boughtGift > 0)
            {
                MainCampaign.GiftItemInTavern(ts, boughtGift, $"補買禮物#{boughtGift}");
                ts.VisitFacilityForEvent(4, "亞力山卓酒館補觸發 E221");
            }
            if (!ts.Rules.Town.IsFacilityOpen(25, 9))
            {
                ts.TreatTavern("亞力山卓請全場補好感");
                ts.VisitFacilityForEvent(4, "亞力山卓酒館再試 E221");
            }
        }
        if (ts.Rules.Town.IsFacilityOpen(25, 9))
            ts.VisitFacilityForEvent(9, "探索金字塔遺跡");
        // 街上 E89 取 #27 轉賣
        ts.ClearDialogs();
        if (Held(ts, 27)) ts.SellGuildItem(27, "#27");
        LogM($"亞力山卓變現完 P16={ts.Rules.Deck.CompanionPool().Contains(16)} E221={ts.Session.EventRecordState(221).Completed} T25股={Pct(ts.World, 25, 3)}%");

        if(!Held(ts,175))ts.VisitFacilityForEvent(9,"E120");
        ts.VisitFacilityForEvent(5, "亞力山卓公會 E121");
        LogM($"亞力山卓 E120={ts.Session.EventRecordState(120).Completed} E121={ts.Session.EventRecordState(121).Completed} #175={Held(ts, 175)}");

        // 8. 伊斯坦堡(T22)：碼頭 E130 收安傑洛(P18) → 公會 E269 → 出港 E106 → 休達(T12) E92 → 30 天內返伊斯坦堡 E93！
        ts.DepartManual(true, "離亞力山卓→伊斯坦堡");
        var legIst1 = sail.SailToPort(22, mode, 25, "亞力山卓→伊斯坦堡");
        ts.VisitFacilityForEvent(3, "伊斯坦堡碼頭 E130 收安傑洛(P18)");
        if (!ts.Session.EventRecordState(268).Completed) ts.VisitFacilityForEvent(4, "伊斯坦堡酒館 E268");
        ts.VisitFacilityForEvent(5, "伊斯坦堡公會 E195/E269");
        if (!ts.Session.EventRecordState(269).Completed) ts.VisitFacilityForEvent(5, "伊斯坦堡公會再進 E269");
        LogM($"伊斯坦堡 E269={ts.Session.EventRecordState(269).Completed} P18={ts.Rules.Deck.CompanionPool().Contains(18)}(耗{legIst1.Ticks}刻)");

        uint departIstTick = ts.Tick;
        ts.DepartManual(true, "伊斯坦堡出港觸發 E106 赴休達");
        var legCeuta = sail.SailToPort(12, mode, 25, "伊斯坦堡→休達(限時去程)");
        LogM($"抵休達 E92={ts.Session.EventRecordState(92).Completed}(去程耗{legCeuta.Ticks}刻＝{legCeuta.Ticks / 48.0:F2}天)");

        ts.DepartManual(true, "休達補給立返伊斯坦堡");
        var legIst2 = sail.SailToPort(22, mode, 30, "休達→伊斯坦堡(限時回程)");
        uint roundTicks = ts.Tick - departIstTick;
        LogM($"返抵伊斯坦堡 E93={ts.Session.EventRecordState(93).Completed} 往返總耗={roundTicks}刻({roundTicks / 48.0:F2}天，舊線1359刻＝28.31天！)");

        // 若因連續海盜攔截超過 30 天時限導致城門(11)未開，自動重試一次休達限時往返！
        if (!ts.Rules.Town.IsFacilityOpen(22, 11))
        {
            LogM($"[警告] 休達往返超時({roundTicks / 48.0:F2}天)，伊斯坦堡城門(11)未開，嘗試重跑休達限時任務！");
            ts.VisitFacilityForEvent(5, "伊斯坦堡公會重接 E269");
            ts.DepartManual(true, "重試伊斯坦堡→休達");
            sail.SailToPort(12, mode, 25, "重試伊斯坦堡→休達");
            ts.DepartManual(true, "重試休達→伊斯坦堡");
            sail.SailToPort(22, mode, 30, "重試休達→伊斯坦堡");
        }
        if (!ts.Rules.Town.IsFacilityOpen(22, 11))
            throw new InvalidOperationException($"伊斯坦堡城門(11)仍未開放！(E93={ts.Session.EventRecordState(93).Completed}, 往返={roundTicks / 48.0:F2}天)");

        // 9. 伊斯坦堡城門(11) E267 選「調查」→ 遺跡(9) → 街上 E91 得 #182 → 碼頭 E122 合 #156 → 海搜第一證 #149！
        ts.VisitFacilityForEvent(11, "伊斯坦堡城門 E267", opts =>
        {
            Console.WriteLine("  [E267選項] " + string.Join(" | ", opts.Select(o => $"{o.Index}:{o.Text}")));
            var inv = opts.FirstOrDefault(o => o.Text.Contains("調") || o.Text.Contains("查"));
            return inv?.Index ?? opts[0].Index;
        });
        if (ts.Rules.Town.IsFacilityOpen(22, 9)) ts.VisitFacilityForEvent(9, "伊斯坦堡遺跡 8");
        ts.ClearDialogs();
        ts.VisitFacilityForEvent(3, "伊斯坦堡碼頭 E122 合圖 #156");
        LogM($"伊斯坦堡 #182={Held(ts, 182)} E122={ts.Session.EventRecordState(122).Completed} #156={Held(ts, 156)}");

        ts.DepartManual(true, "離伊斯坦堡海搜 #149");
        var leg149 = sail.SailToSearchItem(149, mode, 25, "海搜第一證 #149");
        LogM($"★★★第一證 #149 入手！(舊線 D321+28 金 185,843，耗{leg149.Ticks}刻)★★★");
    }

    public static void BuyAllEmptySharesCheapest(TapeSession ts, int townId, long reserveGold)
    {
        int empty = EmptyPct(ts.World, townId);
        if (empty <= 0) return;
        if (Pct(ts.World, townId, 3) == 0)
        {
            int contractPrice = (ts.World.Towns[townId].EconomyDev + ts.World.Towns[townId].MilitaryDev) / 4;
            int qty = Math.Min(20, Math.Min(empty, (int)Math.Max(0, (ts.Gold - reserveGold) / Math.Max(1, contractPrice))));
            if (qty > 0) ts.SignContract(qty, $"T{townId} 簽約");
        }
        empty = EmptyPct(ts.World, townId);
        if (empty <= 0 || Pct(ts.World, townId, 3) == 0) return;
        int cStep = (int)ts.Rules.Investment.CalcInvestRange(townId, 0);
        int mStep = ts.Rules.Palace.MilitaryStep(townId);
        bool useMil = mStep > 0 && (cStep <= 0 || mStep <= cStep) && (ts.Rules.Town.IsFacilityOpen(townId, 6) || ts.Rules.Town.IsFacilityOpen(townId, 7));
        int step = useMil ? mStep : cStep;
        int bags = Math.Min(empty, (int)Math.Max(0, (ts.Gold - reserveGold) / Math.Max(1, step)));
        if (bags > 0)
        {
            if (useMil) ts.InvestMilitary(bags, $"T{townId} 軍事投資");
            else ts.InvestCommercial(bags, $"T{townId} 商業投資");
        }
    }

    private static bool IsMedFirst(World w)
    {
        int my = w.Forces[3].SeaAreaInfluence[1];
        for (int f = 0; f < 24; f++)
        {
            if (f == 3 || w.Forces[f].CapitalTownId == 98) continue;
            int oth = w.Forces[f].SeaAreaInfluence[1];
            if (f < 3 ? my <= oth : my < oth) return false;
        }
        return my > 0;
    }

    public static int TryBuyAnyCounterGift(TapeSession ts, string doing)
    {
        if (!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown, 5)) return -1;
        ts.Submit(new EnterFacility(5), $"{doing}：進公會");
        ts.ClearDialogs();
        ts.Submit(new SelectGuildMenu(0), $"{doing}：查買寶物清單");
        ts.ClearDialogs();
        int pick = -1;
        var items = ts.Session.Screen.ItemSelect?.Items;
        if (items != null)
        {
            // 酒館可贈送禮物編號位於 127..147（避開任務品 142 碗）
            var cand = items.FirstOrDefault(i => i.ItemId >= 127 && i.ItemId <= 147 && i.ItemId != 142);
            if (cand != null)
            {
                pick = cand.ItemId;
                ts.Submit(new SelectItemSlot(pick), $"選取禮物 #{pick}");
                ts.ClearDialogs();
                ts.Submit(new ConfirmItemInfo(), $"確認購買禮物 #{pick}");
                ts.ClearDialogs();
                if (ts.Session.Pending.Kind == PendingKind.YesNo)
                    ts.Answer(true, $"付款買禮物 #{pick}");
                ts.ClearDialogs();
            }
        }
        if (ts.Session.Pending.Screen == ScreenId.ItemSelectView)
        {
            ts.Submit(new CancelItemSelect(), "離開寶物清單");
            ts.ClearDialogs();
        }
        if (ts.Session.Pending.Screen == ScreenId.GuildMenu)
        {
            ts.Submit(new LeaveFacility(), "離開公會");
            ts.ClearDialogs();
        }
        return pick;
    }

    private static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
    private static int EmptyPct(World w, int town) => Math.Max(0, 100 - w.Towns[town].ForceShares.Where(z => z.ForceId < 26).Sum(z => (int)z.SharePercent));
    private static bool Held(TapeSession ts, int id) => (ts.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0;
}
