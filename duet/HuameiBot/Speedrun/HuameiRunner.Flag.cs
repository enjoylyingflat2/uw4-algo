using Uw4.Bot.Speedrun;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// duet: a faster flagship. Fleet speed is the flagship's alone, and a three-mast hull rigged all-lateen [13,13,13] with the bow
/// (and, on large hulls, stern) sail is about 30% faster than the two-mast junk [13,13,0] (SprintDays model, Istanbul-Ceuta).
/// HM_FLAGTYPE picks the hull (29 = large junk, built in East Asia). One is bought as the fifth ship, made flagship at a shipyard
/// (dock → 任命艦長 → the hero), then refitted.
/// </summary>
public sealed partial class HuameiRunner
{
    private static readonly int FlagType = EnvInt("HM_FLAGTYPE", 0);
    private static readonly int FlagGold = EnvInt("HM_FLAG_GOLD", 60_000);
    /// <summary>Buy only once gold reaches this (default: after the econ target), so the junk trade keeps all five holds.</summary>
    private static readonly int FlagBuyGold = EnvInt("HM_FLAG_BUYGOLD", 1_000_000);
    /// <summary>Yard town for the purchase (a bought ship waits in that town's dock when the fleet is full). Default Hangzhou (E108).</summary>
    private static readonly int FlagTown = EnvInt("HM_FLAG_TOWN", 54);
    /// <summary>Buy only after this event has played (e.g. 269: just before the Ceuta sprint); -1 = no condition.</summary>
    private static readonly int FlagAfterEvent = EnvInt("HM_FLAG_AFTER", -1);
    private static readonly bool FlagSlot = EnvInt("HM_FLAG_SLOT", 0) == 1;
    private static readonly int[] LargeHulls = { 4, 6, 19, 26, 29 };

    private int OwnedFlagTypeShip() => FlagType > 0 ? ShipIds().FirstOrDefault(id => W.Ships[id].ShipTypeId == FlagType, -1) : -1;

    /// <summary>Copy template for cargo ships: the first junk, never the fast flagship.</summary>
    private int JunkTemplate() => ShipIds().FirstOrDefault(id => W.Ships[id].ShipTypeId == 28, ShipIds().First());

    /// <summary>Hold the last fleet slot for the fast flagship until it is bought.</summary>
    private bool FlagSlotReserved() => FlagSlot && FlagType > 0 && OwnedFlagTypeShip() < 0 && _bs.ShipCount >= 4;
    private int _flagBought = -1;

    /// <summary>The new hull comes with no sailors and the docked junk keeps its own: recruit (a large junk needs about 70) and redistribute.</summary>
    private void CrewAfterSwap(int town, List<PortOrder> orders)
    {
        if (!HasFacility(town, FTavern)) return;
        orders.Add(NewOrder(town, OrderKind.RecruitSailors, "crew for the new flagship", allowTreatAll: true));
        orders.Add(NewOrder(town, OrderKind.CrewAlloc, "crew alloc (new flagship)"));
    }

    private void FastFlagOrders(int town, List<PortOrder> orders)
    {
        if (FlagType <= 0 || !HasFacility(town, FYard)) return;
        if (_flagVisit != _bs.ArrivalSerial) { _flagVisit = _bs.ArrivalSerial; _flagCalls = 0; }
        if (++_flagCalls > 3) return; // buy+swap, then the refit: never loop on a refused step
        int flag = ShipIds().FirstOrDefault(-1);
        if (flag < 0) return;
        int have = OwnedFlagTypeShip();
        if (have < 0)
        {
            // Bought with a full fleet, it waits in this town's dock: swap it in for the flagship junk (the swap makes it flagship).
            int docked = R.Shipyard.DockedShips(town).FirstOrDefault(id => W.Ships[id].ShipTypeId == FlagType, -1);
            if (docked >= 0)
            {
                Note($"[FLAG] d{_bs.ElapsedDays} swap docked #{docked} in for flagship #{flag} at {_bs.TownName(town)}");
                orders.Insert(0, NewOrder(town, OrderKind.SwapInFlagship, $"swap in #{docked}", targetItemId: FlagType));
                CrewAfterSwap(town, orders);
                return;
            }
            // Default: after the econ stage's gold target (the junks keep trading at full cargo until then).
            bool econDone = _cfg.Stage == "route" && Cur != null && !Cur.Name.StartsWith("跑商存錢");
            if (_flagBought >= 0 || !(FlagSlot || econDone || _bs.Gold >= FlagBuyGold)) return;
            if (FlagTown >= 0 && town != FlagTown) return;
            if (FlagAfterEvent >= 0 && !Played(FlagAfterEvent)) return;
            var c = R.Shipyard.StandardShipChoices(town).FirstOrDefault(x => x.ShipTypeId == FlagType && x.Enabled);
            if (c == null || _bs.Gold < c.Price + FlagGold) return;
            _flagBought = (int)_bs.ElapsedDays;
            Note($"[FLAG] d{_bs.ElapsedDays} buy t{FlagType} at {_bs.TownName(town)} for {c.Price} (gold {_bs.Gold})");
            orders.Add(NewOrder(town, OrderKind.BuyNewShip, $"fast flagship t{FlagType}", targetShipId: FlagType, reserveGold: FlagGold));
            if (_bs.ShipCount >= 5)
            {
                orders.Add(NewOrder(town, OrderKind.SwapInFlagship, $"swap in new t{FlagType}", targetItemId: FlagType));
                CrewAfterSwap(town, orders);
            }
            return;
        }
        if (have != flag)
        {
            Note($"[FLAG] d{_bs.ElapsedDays} make #{have} flagship at {_bs.TownName(town)}");
            orders.Insert(0, NewOrder(town, OrderKind.SetFlagship, $"flagship #{have}", targetShipId: have));
            return;
        }
        var s = W.Ships[flag];
        if (s.ShipTypeId != FlagType || _bs.Gold < 15_000) return;
        byte[] wantSails = s.SailConfig.Select(b => (b & 1) != 0 ? (byte)13 : b).ToArray();
        const int bowMask = (1 << 0) | (1 << 6) | (1 << 8), sternMask = (1 << 1) | (1 << 7);
        int wantHull = (s.EquipmentFlags & ~bowMask) | 1;
        if (LargeHulls.Contains(FlagType)) wantHull = (wantHull & ~sternMask) | 2;
        if ((!wantSails.SequenceEqual(s.SailConfig) || wantHull != s.EquipmentFlags) && _flagRigSerial != _bs.ArrivalSerial)
        {
            _flagRigSerial = _bs.ArrivalSerial;
            Note($"[FLAG] d{_bs.ElapsedDays} refit #{flag} sails [{string.Join(",", wantSails)}] hull {wantHull} at {_bs.TownName(town)} (call {_flagCalls})");
            orders.Add(NewOrder(town, OrderKind.RemodelShip, $"fast rig #{flag}", targetShipId: flag, desiredSails: wantSails, desiredHullFlags: wantHull));
        }
    }
    private long _flagRigSerial = -1, _flagVisit = -1;
    private int _flagCalls;
}
