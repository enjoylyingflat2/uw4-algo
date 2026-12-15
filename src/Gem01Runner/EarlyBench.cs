using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Rules;

namespace Gem01Runner;

/// <summary>
/// 主人提問單 Q1/Q2/Q4 實測對照（seed 503003，D0 標題 → 抵麻六甲 T47）：
/// V0: 基準線（D0 不排艙、不改帆、不收乙鳳）
/// V1: D0 排滿關鍵非主帆艙室（P15 舵手槽8, P13 瞭望槽3, P14 測量/木工, P24 副官槽15，刻意留空主帆保死區）
/// V2: V1 + 京城廣場 0 天收 #28 乙鳳（E142）並放舵手對照 P15
/// V3: V1 + D0 賣第 2 艘 28 型(+7,000g) + 旗艦 28 型改帆 [13,13,0](2天, 6,000g)
/// V4: V3 + 京城直奔吉阿丁（跳過泉州補給）→ 麻六甲
/// </summary>
public static class EarlyBench
{
    public static int Run(BotSession.GameData data, string commit)
    {
        Console.WriteLine("=== Q1/Q2/Q4 開局實測對照（seed 503003，D0 標題 → 麻六甲 T47）===");
        var mode = SailMode.LookaheadDeadzoneFullCrew;
        RunVariant(data, commit, mode, "V0_基準線(原seg1a)", seatD0: false, recruit28: false, remodelSails: false, skipQuanzhou: false, helm28: false);
        RunVariant(data, commit, mode, "V1_D0排艙(P15舵手)", seatD0: true, recruit28: false, remodelSails: false, skipQuanzhou: false, helm28: false);
        RunVariant(data, commit, mode, "V2_V1+京城0天收乙鳳(P28換舵)", seatD0: true, recruit28: true, remodelSails: false, skipQuanzhou: false, helm28: true);
        RunVariant(data, commit, mode, "V2b_V1+京城0天收乙鳳(仍P15舵)", seatD0: true, recruit28: true, remodelSails: false, skipQuanzhou: false, helm28: false);
        RunVariant(data, commit, mode, "V3_V1+D0賣2船+改帆[13,13,0]", seatD0: true, recruit28: true, remodelSails: true, skipQuanzhou: false, helm28: false);
        RunVariant(data, commit, mode, "V4_V3+跳泉州直下吉阿丁", seatD0: true, recruit28: true, remodelSails: true, skipQuanzhou: true, helm28: false);
        return 0;
    }

    private static void RunVariant(
        BotSession.GameData data, string commit, SailMode mode, string label,
        bool seatD0, bool recruit28, bool remodelSails, bool skipQuanzhou, bool helm28)
    {
        using var ts = new TapeSession(data, 503003u, null, label, commit, signEveryStep: false);
        var sail = new SailingEngine(ts);
        ts.StartHuameiFromTitle();

        // 發 4 封來島停戰信
        ts.SwapCabinSlots(14, 15, "發信換副官");
        ts.SendDiplomacyLetter(3, 17, 4, "來島停戰");
        ts.SwapCabinSlots(15, 14, "還原副官");

        if (remodelSails)
        {
            // 先把 2 號船水手歸 0（必須先減 2 船，再加旗艦才不會超額！），再賣 2 號 28 型(+7,500g, 0天)＋旗艦 28 型改帆 [13,13,0](2天, ~6,000g)
            ts.Submit(new EnterFacility(3), "進碼頭調水手");
            ts.ClearDialogs();
            while (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "補"); ts.ClearDialogs(); }
            ts.Submit(new SelectPierMenu(1), "進船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(0), "交換/調員");
            ts.ClearDialogs();
            ts.Submit(new OpenDockCrewAlloc(), "開調員");
            ts.ClearDialogs();
            ts.Submit(new AdjustCrewAlloc(1, 0), "2船清0");
            ts.Submit(new AdjustCrewAlloc(0, 40), "旗艦設40");
            ts.Submit(new ConfirmCrewAlloc(), "確認配員");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "解僱餘員"); ts.ClearDialogs(); }
            ts.Submit(new ConfirmDockShipSwap(), "確認");
            ts.ClearDialogs();
            ts.Submit(new SelectDockMenu(6), "退船塢");
            ts.ClearDialogs();
            ts.Submit(new SelectPierMenu(3), "離碼頭");
            ts.ClearDialogs();

            ts.Submit(new EnterFacility(2), "進造船廠賣2船改旗艦帆");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(false, "不修"); ts.ClearDialogs(); }
            ts.Submit(new SelectShipyardMenu(1), "賣船");
            ts.ClearDialogs();
            ts.Submit(new SelectShipSlot(0), "賣2號28型");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認賣"); ts.ClearDialogs(); }
            if (ts.Session.Pending.Screen == ScreenId.ShipSelectView) { ts.Submit(new SelectShipSlot(-1), "退賣船"); ts.ClearDialogs(); }

            // 改造旗艦 28 型帆裝 → [13,13,0]（只改兩根桅桿：2天、~6,000金）
            ts.Submit(new SelectShipyardMenu(3), "選改造");
            ts.ClearDialogs();
            ts.Submit(new SelectShipSlot(0), "選旗艦");
            ts.ClearDialogs();
            for (int mast = 0; mast < 2; mast++)
            {
                var rv = ts.Session.Screen.Remodel!;
                int cur = rv.Sail[mast];
                // 目標 13 = bit0(1) | bit2(4,頂帆) | bit3(8,三角帆) -> bit1(2)關(ctrl 60+m), bit2(4)開(ctrl 63+m), bit3(8)開(ctrl 66+m)
                if ((cur & 2) != 0) ts.Submit(new RemodelAction(60 + mast), $"桅{mast}改三角");
                if ((cur & 4) == 0) ts.Submit(new RemodelAction(63 + mast), $"桅{mast}裝頂帆");
                if ((cur & 8) == 0) ts.Submit(new RemodelAction(66 + mast), $"桅{mast}裝大三角");
            }
            ts.Submit(new ConfirmRemodel(), "確認改帆");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "付款改帆"); ts.ClearDialogs(); }
            ts.Submit(new SelectShipSlot(-1), "退改造");
            ts.ClearDialogs();
            ts.Submit(new SelectShipyardMenu(5), "離造船廠");
            ts.ClearDialogs();
        }

        if (seatD0)
        {
            // D0 排艙：舵手(8)=P15 行久、瞭望(3)=P13 希恩、副官(15)=P24 易安、測量/木工=P14 詹姆；主帆槽(0,1)保持空！
            SeatIfValid(ts, 15, 8);
            SeatIfValid(ts, 13, 3);
            SeatIfValid(ts, 24, 15);
            SeatIfValid(ts, 14, 13);
        }

        var flag = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
        var sp = ts.Rules.Ships.SailPower(flag);
        int helmId = ts.World.FlagshipCabinPersonIds[8];
        int maxTurn = helmId;

        ts.DepartManual(true, "離杭州→京城");
        var legSeoul = sail.SailToPort(57, mode, 30, "杭州→京城");
        ts.BuyGuildItem(142, "青瓷碗");
        if (recruit28)
        {
            ts.VisitFacilityForEvent(0, "京城廣場 E142 收乙鳳");
            if (helm28 && ts.Rules.Deck.CompanionPool().Contains(28))
                SeatIfValid(ts, 28, 8);
        }
        uint tSeoul = ts.Tick;

        uint tQz = tSeoul;
        if (!skipQuanzhou)
        {
            ts.DepartManual(true, "離京城→泉州");
            sail.SailToPort(55, mode, 30, "京城→泉州");
            tQz = ts.Tick;
        }

        ts.DepartManual(true, "→吉阿丁");
        sail.SailToPort(81, mode, 45, "→吉阿丁");
        uint tGd = ts.Tick;

        ts.DepartManual(true, "→麻六甲");
        sail.SailToPort(47, mode, 45, "→麻六甲");
        uint tMal = ts.Tick;

        Console.WriteLine(
            $"  {label,-28} | 帆=[{string.Join(',', flag.SailConfig)}] Lat={sp.Lateen} MaxTurn={maxTurn} | " +
            $"抵京城 D{tSeoul / 48}+{tSeoul % 48,-2} | 抵泉州 D{tQz / 48}+{tQz % 48,-2} | 抵吉阿丁 D{tGd / 48}+{tGd % 48,-2} | " +
            $"抵麻六甲 D{tMal / 48}+{tMal % 48,-2} ({tMal}刻) 金={ts.Gold:N0} 乙鳳={ts.Rules.Deck.CompanionPool().Contains(28)}");
    }

    private static void SeatIfValid(TapeSession ts, int personId, int slot)
    {
        if (!ts.Rules.Deck.CompanionPool().Contains(personId)) return;
        int rt = ts.Rules.Deck.RoomTypeOf(slot);
        if (rt >= 21 || !ts.Rules.Deck.CheckPlace(personId, rt).Ok) return;
        MainCampaign.SeatOfficer(ts, personId, slot, $"D0排P{personId}→槽{slot}");
    }
}
