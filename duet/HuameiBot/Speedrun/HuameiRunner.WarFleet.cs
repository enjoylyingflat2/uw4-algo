using System;
using System.Collections.Generic;
using System.Linq;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

/// <summary>
/// duet: war fleet for the house hunts. Battle lab (research/battle, 30 seeds per row, battles that started):
/// 5 x type 21 galley, cannon #3 in 3 gun rooms + armor, full crew wins every battle against Espinosa's leader fleet and wipes it
/// at d0 and d500; cannon #2 wins ~85% and wipes ~60%; 5 refitted junks (t28, #2 x3) win 75% and wipe 50%.
/// Basra (38) is the one Indian Ocean yard that sells type 21 and can mount cannon #3 (military 3600 at d0).
/// The flagship stays; the four escorts are swapped for galleys (the traders wait in Basra's dock).
/// </summary>
public sealed partial class HuameiRunner
{
    private static int WarType => EnvInt("HM_WAR_TYPE", 21);
    private static int WarCannon => EnvInt("HM_WAR_CANNON", 3);
    private static int WarGuns => EnvInt("HM_WAR_GUNS", 3);
    private static int WarTown => EnvInt("HM_WAR_TOWN", 38);

    private IEnumerable<int> Escorts() => _bs.PlayerFleet.ShipInstanceIds.Skip(1).Where(id => id != Uw4Constants.NO_SHIP).Select(id => (int)id);

    private bool WarReady(int id)
    {
        Ship s = W.Ships[id];
        return s.ShipTypeId == WarType && s.CannonId >= WarCannon && s.RoomTypes.Count(r => r == 8) >= WarGuns && (s.EquipmentFlags & 4) != 0;
    }

    private bool WarFleetReady() => Escorts().Count(WarReady) >= 4 && (!WarFlag || WarReady(ShipIds().First()));
    /// <summary>HM_WAR_FLAG=1 (default): the flagship is a galley too (the lab's five-galley fleet); the junk waits in the dock.</summary>
    private static bool WarFlag => EnvInt("HM_WAR_FLAG", 1) == 1;
    private int _preWarFlagType = -1, _preWarEscType = -1;

    private byte[] WarCabins(Ship s)
    {
        byte[] rooms = s.RoomTypes.ToArray();
        int g = rooms.Count(r => r == 8);
        for (int pass = 0; pass < 2; pass++)
            for (int i = 9; i < rooms.Length && g < WarGuns; i++)
                if (rooms[i] == (pass == 0 ? 10 : 9) && !(pass == 1 && rooms.Count(x => x == 9) <= 1)) { rooms[i] = 8; g++; }
        return rooms;
    }

    private long _warVisit = -1;
    private int _warCalls;

    /// <summary>Route step: buy, swap in, refit and crew four galleys at the war yard.</summary>
    private RouteStep WarFleetStep(string name)
        => new(name, WarFleetReady, _ => WarTown, AtPort: WarFleetOrders, NeedGold: () => ShipIds().Count(id => W.Ships[id].ShipTypeId == WarType) + R.Shipyard.DockedShips(WarTown).Count(id => W.Ships[id].ShipTypeId == WarType) >= 4
            ? 0 : EnvInt("HM_WAR_NEED", 300_000)); // once bought, the refit and crew must not wait on a trade leg (galleys without crew cannot sail)

    private void WarFleetOrders(int town, List<PortOrder> orders)
    {
        if (town != WarTown) return;
        if (_warVisit != _bs.ArrivalSerial) { _warVisit = _bs.ArrivalSerial; _warCalls = 0; }
        if (++_warCalls > 4) return;
        int inFleet = Escorts().Count(id => W.Ships[id].ShipTypeId == WarType);
        int docked = R.Shipyard.DockedShips(town).Count(id => W.Ships[id].ShipTypeId == WarType);
        int flagT = W.Ships[ShipIds().First()].ShipTypeId;
        if (_preWarFlagType < 0)
        {
            _preWarFlagType = flagT;
            _preWarEscType = Escorts().GroupBy(id => (int)W.Ships[id].ShipTypeId).OrderByDescending(g => g.Count()).Select(g => g.Key).DefaultIfEmpty(flagT).First();
            Note($"[WAR] pre-war fleet: flag t{_preWarFlagType}, escorts {string.Join(",", Escorts().Select(id => $"#{id}t{W.Ships[id].ShipTypeId}"))}");
        }
        int need = WarFlag ? 5 : 4;
        int buy = Math.Max(0, need - inFleet - docked - (flagT == WarType ? 1 : 0));
        if (buy > 0)
        {
            for (int k = 0; k < buy; k++)
                orders.Add(NewOrder(town, OrderKind.BuyNewShip, $"war galley t{WarType} {k + 1}/{buy}", targetShipId: WarType, reserveGold: 20_000));
            Note($"[WAR] d{_bs.ElapsedDays} {_bs.TownName(town)}: buy {buy} t{WarType} (fleet {inFleet}, dock {docked}, gold {_bs.Gold:N0})");
            return;
        }
        // Flagship first, while the dock holds only galleys (the swap screen shows five dock rows from the top).
        if (WarFlag && flagT != WarType && docked > 0)
        {
            orders.Add(NewOrder(town, OrderKind.SwapInFlagship, "galley flagship", targetItemId: WarType));
            Note($"[WAR] d{_bs.ElapsedDays} galley in as flagship");
            return;
        }
        if (docked > 0 && inFleet < 4)
        {
            orders.Add(NewOrder(town, OrderKind.SwapFleet, $"escorts -> t{WarType}", targetItemId: WarType));
            Note($"[WAR] d{_bs.ElapsedDays} escorts -> t{WarType}");
            return;
        }
        foreach (int id in ShipIds().Where(id => W.Ships[id].ShipTypeId == WarType && !WarReady(id)))
        {
            Ship s = W.Ships[id];
            orders.Add(NewOrder(town, OrderKind.RemodelShip, $"war refit #{id}", targetShipId: id, desiredCabins: WarCabins(s),
                desiredCannonId: Math.Max((int)s.CannonId, WarCannon), desiredHullFlags: s.EquipmentFlags | 4));
        }
        if (orders.Count > 0) Note($"[WAR] d{_bs.ElapsedDays} refit {orders.Count} galleys: #{WarCannon} x{WarGuns} + armor (gold {_bs.Gold:N0})");
        orders.Add(NewOrder(town, OrderKind.RecruitSailors, "war crew", allowTreatAll: true, crewFactor: WarCrew));
        orders.Add(NewOrder(town, OrderKind.CrewAlloc, "war crew alloc"));
    }
    private static double WarCrew => EnvInt("HM_WAR_CREW", 250) / 100.0;

    /// <summary>After the hunts: back at the war yard, the traders that waited in its dock come back (flagship first).</summary>
    private RouteStep DemobStep(string name)
        => new(name, () => _preWarFlagType < 0 || ShipIds().All(id => W.Ships[id].ShipTypeId != WarType)
                           || R.Shipyard.DockedShips(WarTown).All(id => W.Ships[id].ShipTypeId == WarType),
            _ => WarTown, AtPort: DemobOrders);

    private long _demobVisit = -1;
    private int _demobCalls;
    private void DemobOrders(int town, List<PortOrder> orders)
    {
        if (town != WarTown) return;
        if (_demobVisit != _bs.ArrivalSerial) { _demobVisit = _bs.ArrivalSerial; _demobCalls = 0; }
        if (++_demobCalls > 3) return;
        if (W.Ships[ShipIds().First()].ShipTypeId == WarType && R.Shipyard.DockedShips(town).Any(id => W.Ships[id].ShipTypeId == _preWarFlagType))
        {
            orders.Add(NewOrder(town, OrderKind.SwapInFlagship, "trader flagship back", targetItemId: _preWarFlagType));
            Note($"[WAR] d{_bs.ElapsedDays} demob: t{_preWarFlagType} flagship back");
            return;
        }
        orders.Add(NewOrder(town, OrderKind.SwapFleet, "traders back", targetItemId: _preWarEscType));
        orders.Add(NewOrder(town, OrderKind.RecruitSailors, "crew traders", allowTreatAll: true));
        orders.Add(NewOrder(town, OrderKind.CrewAlloc, "crew alloc traders"));
        Note($"[WAR] d{_bs.ElapsedDays} demob: escorts back to t{_preWarEscType}");
    }
}
