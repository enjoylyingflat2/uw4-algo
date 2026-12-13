using Uw4.Bot.Nav;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// duet: remove a house by wiping its fleets at sea (instead of squeezing every port). A house whose leader fleet is wiped and
/// that cannot rebuy any template ship (price + 1,000 &lt; treasury) and has no other active fleet to merge is dissolved at once
/// (Core NpcFleetRules.Wipe). Early in the game the treasuries are small, so two or three wins are enough. Every win also takes
/// 2 shares per slot from the house's towns within 3,333 px (no capital floor), so wins and port share drops go together.
/// The fleet positions are read from the world (AI pre-planned route); the battle is started with the player's own
/// "battle target" menu (OpenBattleTargetSelect → SelectBattleTarget, yes to the declaration of war).
/// </summary>
public sealed partial class HuameiRunner
{
    private int _huntForce = -1;

    private IEnumerable<int> ActiveHouseFleets(int force)
        => Enumerable.Range(0, W.Fleets.Length).Where(i => (W.Fleets[i].NavigationFlags & 1) == 0
            && _nav.War.FleetForceOf(W.Fleets[i]) == force
            && W.Fleets[i].ShipInstanceIds.Any(x => x != Uw4Constants.NO_SHIP));

    /// <summary>The fleet to chase: the leader fleet first (its wipe is what dissolves the house), else the nearest other one.</summary>
    private int HuntFleet(int force)
    {
        var fl = ActiveHouseFleets(force).ToList();
        if (fl.Count == 0) return -1;
        int leader = W.Forces[force].LeaderPersonId;
        (int fx, int fy) = _nav.FleetPos();
        return fl.OrderBy(i => W.Fleets[i].CommanderPersonId == leader ? 0 : 1)
                 .ThenBy(i => PassMap.PixelDistance(fx, fy, W.Fleets[i].PosX, W.Fleets[i].PosY)).First();
    }

    private (int X, int Y)? HuntPoint(int force)
    {
        int f = HuntFleet(force);
        if (f < 0) return null;
        return (W.Fleets[f].PosX, W.Fleets[f].PosY);
    }

    /// <summary>Route step: chase and fight force's fleets until the house is gone.</summary>
    private RouteStep Hunt(string name, int force, Func<bool>? ready = null)
        => new(name, () => HouseGone(force), _ => W.Forces[force].CapitalTownId,
            SeaPoint: () => HuntPoint(force), Ready: ready);

    private int _huntFiredStep = -1000;

    /// <summary>At sea, while a hunt step is current: steer at the house's fleet and, once it is within 95 px and in a battle slot,
    /// start the battle on it (same pattern as the campaign hunt: CombatIntent.BeginHunt + SelectBattleTarget).</summary>
    private bool TryStartHunt()
    {
        bool camp = Cur is RouteStep cs && !cs.Name.StartsWith("海戰滅") && _campHuntForce >= 0 && _campHuntStep == cs.Name;
        if (Cur is not RouteStep s || !s.Name.StartsWith("海戰滅") && !camp) { if (_huntForce >= 0) { _huntForce = -1; _battle.WipeFleetMode = false; _nav.SuppressAvoid = false; } return false; }
        int force = camp ? _campHuntForce : HuntForceOf(s);
        if (force < 0 || HouseGone(force)) return false;
        _huntForce = force;
        _battle.WipeFleetMode = true;
        _nav.SuppressAvoid = true;
        int target = camp ? _campHuntFleet : HuntFleet(force);
        if (target < 0) return false;
        Fleet cf = W.Fleets[target];
        (int fx, int fy) = _nav.FleetPos();
        double dist = PassMap.PixelDistance(fx, fy, cf.PosX, cf.PosY);
        if (dist <= 95 && _bs.Steps - _huntFiredStep > 35)
        {
            bool slotted = false;
            for (int k = 1; k < W.BattleParticipantSlots.Length; k++) if (W.BattleParticipantSlots[k].FleetId == target) slotted = true;
            if (slotted)
            {
                _huntFiredStep = _bs.Steps;
                _combat.BeginHunt(target, declare: true, $"hunt #{force} fleet {target}");
                Note($"[HUNT] d{_bs.ElapsedDays} #{force} fleet {target} (cmd {cf.CommanderPersonId}, leader {W.Forces[force].LeaderPersonId}) dist {dist:F0}; treasury {W.Forces[force].TreasuryGold:N0}, fleets {ActiveHouseFleets(force).Count()}, power {_nav.FleetPower(cf):F0} vs {_nav.MyPower():F0}");
                _ui.Do(new SelectBattleTarget("npc_fleet", target), "attack house fleet");
                return true;
            }
        }
        return false; // the route step's SeaPoint (HuntPoint) steers at the fleet
    }

    private int _campHuntForce = -1, _campHuntFleet = -1;
    private string _campHuntStep = "";
    private static readonly bool CampHuntOn = EnvInt("HM_CAMP_HUNT", 0) == 1;

    /// <summary>Sea campaign with a war fleet (HM_CAMP_HUNT=1): once no port has free room, sail at the nearest fleet of a house we
    /// are at war with that is in this sea and weaker than us. Each win takes 2 shares per slot from that house's ports within
    /// 3,333 px, which opens room for the next investment round (the human route: "war with the Pasha settles the Med").</summary>
    private (int X, int Y)? CampHuntPoint(string step, int region)
    {
        _campHuntForce = -1; _campHuntFleet = -1;
        if (!CampHuntOn || !_campNoPort) return null;
        double me = _nav.MyPower();
        var towns = RegionTowns(region).ToList();
        (int fx, int fy) = _nav.FleetPos();
        int bestF = -1, bestFl = -1; double bestD = double.MaxValue;
        for (int f = 0; f < Math.Min(24, W.Forces.Length); f++)
        {
            if (f == PF || !AtWar(f) || HouseGone(f)) continue;
            foreach (int fl in ActiveHouseFleets(f))
            {
                var o = W.Fleets[fl];
                if (!towns.Any(t => PassMap.PixelDistance(W.TownStatics[t].MapX, W.TownStatics[t].MapY, o.PosX, o.PosY) < 500)) continue;
                if (_nav.FleetPower(o) * CampHuntRatio > me) continue;
                double d = PassMap.PixelDistance(fx, fy, o.PosX, o.PosY);
                if (d < bestD) { bestD = d; bestF = f; bestFl = fl; }
            }
        }
        if (bestFl < 0) return null;
        _campHuntForce = bestF; _campHuntFleet = bestFl; _campHuntStep = step;
        return (W.Fleets[bestFl].PosX, W.Fleets[bestFl].PosY);
    }
    private static double CampHuntRatio => EnvInt("HM_CAMP_HUNT_RATIO", 120) / 100.0;

    private static readonly Dictionary<string, int> _huntForceByName = new();
    private int HuntForceOf(RouteStep s) => _huntForceByName.TryGetValue(s.Name, out int f) ? f : -1;
    private RouteStep HuntStep(string name, int force, Func<bool>? ready = null)
    {
        _huntForceByName[name] = force;
        return Hunt(name, force, ready);
    }

    /// <summary>Yes to the declaration of war only while hunting that house.</summary>
    private bool? HuntDecide(YesNoAsk ask)
    {
        if (_huntForce < 0) return null;
        if (ask.MsgId is >= 1730 and <= 1744 || ask.Has("宣戰")) return true;
        return null;
    }
}
