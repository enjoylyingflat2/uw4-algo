using System;
using System.Collections.Generic;
using System.Linq;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// Mediterranean proof #149 (decoded triggers): gift #136 to Nellie (#223, Alexandria tavern) → E221 opens Alexandria ruin;
/// Med #1 → ruin E120 #175 → any Med guild E121. Med ≥ 1000 → any Med tavern E268 → Istanbul guild E269 → leave Istanbul (E106),
/// Ceuta E92 (flag 17), back to Istanbul within 30 days E93 (gate opens, flag 33). Athens map #164 → Istanbul gate E267 →
/// ruin 8 → Istanbul street E91 #182. Any Med dock E122 (#175 + #182) → #156 → sea search #149.
/// </summary>
public sealed partial class HuameiRunner
{
    private const int Alexandria = 25, Istanbul = 22, Ceuta = 12, Nellie = 223, MedSea = 1;
    private static readonly bool Med = EnvInt("HM_MED", 0) == 1;
    private static readonly int MedRival = EnvInt("HM_MED_RIVAL", -1);
    private static readonly bool MedWar = EnvInt("HM_MED_WAR", 1) == 1;

    private int _campTruceSerial = -1, _campTruceSent;

    /// <summary>A guild of the sea well away from the capitals of the houses we are at war with (their port guns fire on us).</summary>
    private int TruceTown(int here)
    {
        var caps = _campDecl.Keys.Where(AtWar).Select(f => W.Forces[f].CapitalTownId).Where(c => c != Uw4Constants.NO_TOWN).ToList();
        bool safe(int t) => HasFacility(t, FGuild) && !Hostile(t) && caps.All(c => c != t && _planner.Days(t, c) >= 6);
        var c2 = RegionTowns(MedSea).Where(safe).Where(t => t != here || _campTruceSerial != _bs.ArrivalSerial).OrderBy(t => t == here ? 0 : _planner.Days(here, t)).ToList();
        if (c2.Count > 0) return c2[0];
        return Enumerable.Range(0, W.Towns.Length).Where(t => TownQueries.IsActive(W, t) && safe(t) && t != here).OrderBy(t => _planner.Days(here, t)).FirstOrDefault(-1);
    }

    private void SendCampTruces(int here, List<PortOrder> o)
    {
        if (!HasFacility(here, FGuild) || _campTruceSerial == _bs.ArrivalSerial || _bs.Gold < 8_000) return;
        _campTruceSerial = _bs.ArrivalSerial;
        foreach (int f in _campDecl.Keys.Where(AtWar))
            for (int k = 0; k < 2; k++)
            {
                _campTruceSent++;
                o.Add(NewOrder(here, OrderKind.SendTruce, $"truce to #{f} ({_campTruceSent})", targetItemId: f));
            }
        if (o.Count > 0 && R.Crew.FindFlagshipRolePerson(1) != (int)W.ProtagonistId)
        {
            _port.HeroRoomType = 6;
            o.Insert(0, NewOrder(here, OrderKind.ApplyDeck, "Huamei to the aide's cabin (letters)"));
        }
        Note($"[TRUCE] d{_bs.ElapsedDays} camp truce letters {_campTruceSent} at {_bs.TownName(here)} to {string.Join(",", _campDecl.Keys.Where(AtWar))}");
    }

    private bool _sprintModelled;
    private static Uw4.Core.Sailing.SailPower SP(byte[] s, int w)
    {
        int Sq(int k) => ((s[k] & 1) != 0 ? ((s[k] & 2) != 0 ? 7 : 0) : 0) + ((s[k] & 4) != 0 ? 3 : 0);
        int Tri(int k) => ((s[k] & 1) != 0 ? ((s[k] & 2) != 0 ? 0 : 8) : 0) + ((s[k] & 8) != 0 ? 4 : 0);
        return new Uw4.Core.Sailing.SailPower(Front: Math.Max(0, Sq(1) * 8 - w), Main: Math.Max(0, (Sq(0) + Sq(2)) * 5 - w),
            Mizzen: Math.Max(0, Tri(1) * 8 - w), Lateen: Math.Max(0, (Tri(0) + Tri(2)) * 6 - w));
    }

    private void SprintProbe(int here)
    {
        if (here != Istanbul && here != Ceuta) return;
        int to = here == Istanbul ? Ceuta : Istanbul;
        _nav.ManualFaster(here, to, out double a, out double m);
        if (!_sprintModelled)
        {
            _sprintModelled = true;
            var hulls = new (string N, Uw4.Core.Sailing.SailPower P)[]
            {
                ("flag", R.Ships.SailPower(W.Ships[_bs.PlayerFleet.ShipInstanceIds[0]])),
                ("junk28", SP(new byte[] { 3, 1, 0 }, 4)), ("spain5", SP(new byte[] { 7, 7, 5 }, 4)), ("mast12", SP(new byte[] { 15, 15, 0 }, 4)),
                ("convoy14", SP(new byte[] { 15, 15, 5 }, 4)), ("lateen3", SP(new byte[] { 7, 5, 0 }, 4)), ("eng10", SP(new byte[] { 5, 5, 0 }, 4)),
                ("arab25", SP(new byte[] { 1, 1, 1 }, 4)), ("tri1", SP(new byte[] { 1, 1, 0 }, 0)), ("bigsp6", SP(new byte[] { 7, 7, 5 }, 10)),
            };
            var flagShip = W.Ships[_bs.PlayerFleet.ShipInstanceIds[0]];
            byte[] orig = (byte[])flagShip.SailConfig.Clone();
            Note($"[SPRINT-MODEL] flag sails [{string.Join(",", orig)}] eq {flagShip.EquipmentFlags}");
            int[] opt = { 1, 3, 5, 7 };
            var rigs = new List<(string, Uw4.Core.Sailing.SailPower)>();
            foreach (int ra in opt) foreach (int rb in opt) foreach (int rc in opt)
            {
                byte[] cfg = { (byte)((orig[0] & 1) != 0 ? (orig[0] & 8) | ra : orig[0]), (byte)((orig[1] & 1) != 0 ? (orig[1] & 8) | rb : orig[1]), (byte)((orig[2] & 1) != 0 ? (orig[2] & 8) | rc : orig[2]) };
                if (rigs.Any(r => r.Item1 == string.Join(",", cfg))) continue;
                Array.Copy(cfg, flagShip.SailConfig, 3);
                rigs.Add((string.Join(",", cfg), R.Ships.SailPower(flagShip)));
            }
            Array.Copy(orig, flagShip.SailConfig, 3);
            foreach (var (n, p) in rigs)
                Note($"[SPRINT-RIG] [{n}] F{p.Front} M{p.Main} Mz{p.Mizzen} L{p.Lateen}: Jan-Jun {_nav.SprintDays(Istanbul, Ceuta, p, 0):F1}+{_nav.SprintDays(Ceuta, Istanbul, p, 0):F1}d, Jul-Dec {_nav.SprintDays(Istanbul, Ceuta, p, 1):F1}+{_nav.SprintDays(Ceuta, Istanbul, p, 1):F1}d");
            // Every hull a Med/North Sea yard builds, every legal rig (type, topsail 4, extra 8 on each existing mast), sail-boosting
            // hull bits 0 and 1 on: best (out Jul-Dec + back Jan-Jun) per hull.
            var types = new (int Id, int[] Rig, int W)[] { (3, new[] { 7, 5, 0 }, 4), (4, new[] { 7, 7, 5 }, 10), (5, new[] { 7, 7, 5 }, 4), (6, new[] { 7, 7, 5 }, 10),
                (7, new[] { 7, 7, 5 }, 4), (10, new[] { 5, 5, 0 }, 4), (11, new[] { 15, 5, 0 }, 4), (12, new[] { 15, 15, 0 }, 4), (14, new[] { 15, 15, 5 }, 4),
                (19, new[] { 15, 15, 15 }, 10), (25, new[] { 1, 1, 1 }, 4), (26, new[] { 1, 1, 1 }, 10), (28, new[] { 3, 1, 0 }, 4), (1, new[] { 1, 1, 0 }, 0) };
            int[] all = { 1, 3, 5, 7, 9, 11, 13, 15 };
            foreach (var (id, rig, w) in types)
            {
                double bestSum = 1e9; string bestTxt = "";
                foreach (int ra in all) foreach (int rb in all) foreach (int rc in all)
                {
                    int[] cfg = { rig[0] == 0 ? 0 : ra, rig[1] == 0 ? 0 : rb, rig[2] == 0 ? 0 : rc };
                    if ((rig[0] == 0 && ra != 1) || (rig[1] == 0 && rb != 1) || (rig[2] == 0 && rc != 1)) continue;
                    int Sq(int k) => ((cfg[k] & 1) != 0 ? ((cfg[k] & 2) != 0 ? 7 : 0) : 0) + ((cfg[k] & 4) != 0 ? 3 : 0);
                    int Tri(int k) => ((cfg[k] & 1) != 0 ? ((cfg[k] & 2) != 0 ? 0 : 8) : 0) + ((cfg[k] & 8) != 0 ? 4 : 0);
                    var p = new Uw4.Core.Sailing.SailPower(Front: Math.Max(0, (Sq(1) + (w > 0 ? 2 : 0)) * 8 - w), Main: Math.Max(0, (Sq(0) + Sq(2)) * 5 - w),
                        Mizzen: Math.Max(0, ((w >= 10 ? 3 : 0) + Tri(1)) * 8 - w), Lateen: Math.Max(0, (Tri(0) + Tri(2)) * 6 - w));
                    double o1 = _nav.SprintDays(Istanbul, Ceuta, p, 1), b0 = _nav.SprintDays(Ceuta, Istanbul, p, 0);
                    double o0 = _nav.SprintDays(Istanbul, Ceuta, p, 0), b1 = _nav.SprintDays(Ceuta, Istanbul, p, 1);
                    double sum = Math.Min(o1 + b0, Math.Min(o0 + b0, o1 + b1));
                    if (sum < bestSum) { bestSum = sum; bestTxt = $"[{string.Join(",", cfg)}] F{p.Front} M{p.Main} Mz{p.Mizzen} L{p.Lateen} out0 {o0:F1} out1 {o1:F1} back0 {b0:F1} back1 {b1:F1}"; }
                }
                Note($"[SPRINT-HULL] t{id} best {bestSum:F1}d {bestTxt}");
            }
            foreach (var (n, p) in hulls)
                Note($"[SPRINT-MODEL] {n} F{p.Front} M{p.Main} Mz{p.Mizzen} L{p.Lateen}: Jan-Jun {_nav.SprintDays(Istanbul, Ceuta, p, 0):F1}+{_nav.SprintDays(Ceuta, Istanbul, p, 0):F1}d, Jul-Dec {_nav.SprintDays(Istanbul, Ceuta, p, 1):F1}+{_nav.SprintDays(Ceuta, Istanbul, p, 1):F1}d");
        }
        Note($"[SPRINT] d{_bs.ElapsedDays} {_bs.TownName(here)}→{_bs.TownName(to)} est auto {a:F1}d manual {m:F1}d share {_planner.Share(here)}/{_planner.Share(to)} fat {_bs.PlayerFleet.Fatigue} ships " + string.Join(" ", _bs.PlayerShips.Select(s => $"t{s.ShipTypeId}/f{s.SpecialFlags}/sail{s.SailorCount}/{R.Ships.RequiredCrew(s)}")));
    }

    private List<RouteStep> MedSteps()
    {
        bool Got175() => OwnsItem(175) || OwnsItem(156) || OwnsItem(149);
        bool Got182() => OwnsItem(182) || OwnsItem(156) || OwnsItem(149);
        bool Got156() => OwnsItem(156) || OwnsItem(149);
        int medPort(int here, int fac) => TownQueries.RegionOf(W, here) == MedSea && HasFacility(here, fac) && !Hostile(here) ? here : Nearest(here, 15, 19, 22, 25, 13, 11);
        Action<int, List<PortOrder>> medEnter(int fac, string what) => (here, o) =>
        {
            if (TownQueries.RegionOf(W, here) == MedSea && HasFacility(here, fac) && !Hostile(here)) o.Add(NewOrder(here, OrderKind.EnterFacility, what, facilityId: fac));
        };
        int giftTown = W.Items[136].HomeTownId, mapTown = W.Items[164].HomeTownId;
        _campSafe = new[] { Ceuta, Istanbul, Alexandria, mapTown, 11 };
        // HM_MED_SAFE: override (comma list of towns); e.g. drop Ceuta to allow war on Seville's house.
        if (Environment.GetEnvironmentVariable("HM_MED_SAFE") is string ms && ms.Length > 0)
            _campSafe = ms.Split(',').Select(x => x == "map" ? mapTown : int.Parse(x)).ToArray();
        NoHop = () => Played(269) && !Flag(33) && !Got182();
        return new List<RouteStep>
        {
            new($"{_bs.TownName(giftTown)}公會買禮物 #136", () => OwnsItem(136) || TalkMark(Nellie) >= 2 || Got175(), _ => giftTown,
                (here, o) => { if (here == giftTown) o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy gift #136", targetItemId: 136, maxGold: 12_000, reserveGold: 2_000)); },
                NeedGold: () => 12_000),
            new("亞力山卓酒館認識內莉", () => TalkMark(Nellie) >= 1 || Got175(), _ => Alexandria,
                (here, o) => { if (here == Alexandria) o.Add(NewOrder(here, OrderKind.Drink, "drink, meet Nellie", targetItemId: -1)); }, Ready: () => !Hostile(Alexandria)),
            new("亞力山卓酒館送內莉 #136", () => TalkMark(Nellie) >= 2 || Got175(), _ => Alexandria,
                (here, o) => { if (here == Alexandria) o.Add(NewOrder(here, OrderKind.Drink, "gift #136 to Nellie", targetItemId: 136)); },
                Ready: () => OwnsItem(136) && !Hostile(Alexandria)),
            new("亞力山卓酒館 E221（開遺跡）", () => Played(221) || Got175(), _ => Alexandria, Enter(Alexandria, FTavern), Ready: () => TalkMark(Nellie) >= 2),
            // Med is full by mid-game (five houses, #9 ≈ 2,900): war on the leader, open its ports with bad-mouthing and squeeze;
            // every point taken from #9 counts twice in the race.
            RemoveHouse($"地中海：對 #{MedRival} 宣戰擠股", MedRival) with { Done = () => Got175() || CampaignDone(MedSea, 1000), Ready = () => MedRival >= 0 && !Got175() },
            Campaign("地中海第一、勢力 1000", MedSea, 1000, Istanbul, war: MedWar) with { Ready = () => !Got175() },
            new("亞力山卓遺跡 E120 #175", Got175, _ => Alexandria, Enter(Alexandria, FRuin), Ready: () => Played(221) && IsFirst(MedSea)),
            new("地中海公會 E121", () => Played(121) || Got156(), here => medPort(here, FGuild), medEnter(FGuild, "E121 Med guild"), Ready: () => OwnsItem(175)),
            new("地中海酒館 E268", () => Played(268) || Got182(), here => medPort(here, FTavern), medEnter(FTavern, "E268 Med tavern"), Ready: () => Influence(MedSea) >= 1000),
            new("伊斯坦堡公會 E269", () => Played(269) || Got182(), _ => Istanbul, Enter(Istanbul, FGuild), Ready: () => Played(268)),
            // E106 starts the 30-day clock when we leave Istanbul; Ceuta E92 sets flag 17; E93 back at Istanbul either opens
            // the gate (flag 33) or clears flag 17 for another try.
            new RouteStep("休達 E92（30 天內來回）", () => Flag(17) || Flag(33) || Got182(), _ => Ceuta, (here, o) => SprintProbe(here), Ready: () => Played(269)) with { Live = true },
            new("回伊斯坦堡 E93 開城門", () => Flag(33) || Got182(), _ => Istanbul, (here, o) => SprintProbe(here), Ready: () => Flag(17)),
            new($"{_bs.TownName(mapTown)}公會買地圖 #164", () => OwnsItem(164) || Got182(), _ => mapTown,
                (here, o) => { if (here == mapTown) o.Add(NewOrder(here, OrderKind.GuildBuyItem, "buy map #164", targetItemId: 164, maxGold: 12_000, reserveGold: 2_000)); },
                NeedGold: () => 12_000),
            new("伊斯坦堡城門 E267、遺跡 8、E91 #182", Got182, _ => Istanbul, Enter(Istanbul, FGate), Ready: () => Flag(33) && OwnsItem(164)),
            new("地中海碼頭 E122 合成 #156", Got156, here => medPort(here, FDock), medEnter(FDock, "E122 Med dock"), Ready: () => Played(121) && OwnsItem(175) && OwnsItem(182)),
            new("海上探索地中海霸者之證 #149", () => OwnsItem(149), _ => -1, SeaPoint: () => (W.Items[149].PosX, W.Items[149].PosY), SearchItem: 149,
                Ready: () => OwnsItem(156)),
        };
    }
}
