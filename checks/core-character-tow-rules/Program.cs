using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Data;

const ushort tow=0x8000;
var data=BotSession.GameData.Load(args[0]);
foreach(int role in new[]{0,1,4})
{
    // Same captured enemy record and same world; changing the hero isolates eligibility.
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_1.json"));
    w.ProtagonistId=(byte)role;
    var f=w.Fleets[w.PlayerFleetId];
    uint before=w.Forces[w.PlayerForceId].TreasuryGold;
    var empty=Enumerable.Range(8,92).First(i=>w.Ships[i].ShipTypeId==40);
    var rules=new RuleBook(new RuleContext(w,data.Texts,null!,GameOptions.Original));
    for(int i=1;i<w.BattleParticipantSlots.Length;i++) w.BattleParticipantSlots[i].Side=0;
    for(int i=5;i<w.MobileShips.Length;i++) w.MobileShips[i].ShipSlot=Uw4Constants.NO_SHIP;
    w.BattleParticipantSlots[1].Side=2;
    var captured=w.MobileShips[5];
    captured.ShipSlot=f.ShipInstanceIds[0]; // Refer to a valid ordinary ship template in the fixture.
    captured.BattleState=4; captured.BattleFlags=0; captured.Durability=45;
    bool allowed=role is 1 or 4;
    captured.BattleFlags=4;
    if(rules.NavalBattle.TowCapturedShips(emitDialog:false)!=0)
        throw new InvalidOperationException("Excluded capture should not tow");
    captured.BattleFlags=0;
    int n=rules.NavalBattle.TowCapturedShips(emitDialog:false);
    var ship=w.Ships[empty];
    if(n!=(allowed?1:0)||((ship.EquipmentFlags&tow)!=0)!=allowed)
        throw new InvalidOperationException($"Role {role}, tow count {n}");
    if(!allowed)
    {
        Console.WriteLine($"Role {role}: cannot tow the same captured enemy.");
        continue;
    }
    if(ship.DockedTownId!=Uw4Constants.NO_TOWN || f.ShipInstanceIds.Contains((byte)empty) ||
        ship.SailorCount!=0 || ship.Durability!=45 || w.Forces[w.PlayerForceId].TreasuryGold!=before)
        throw new InvalidOperationException("Towed ship counted as active or received cash");
    rules.NavalBattle.DockTowedShipsOnArrival(66);
    if((ship.EquipmentFlags&tow)==0 || ship.DockedTownId!=Uw4Constants.NO_TOWN)
        throw new InvalidOperationException("No-shipyard port unloaded the tow");
    rules.NavalBattle.DockTowedShipsOnArrival(61);
    if((ship.EquipmentFlags&tow)!=0 || ship.DockedTownId!=61 || ship.Durability!=45 ||
        w.Forces[w.PlayerForceId].TreasuryGold!=before || rules.NavalBattle.LoseTowedShipsOnDefeatOrRetreat()!=0)
        throw new InvalidOperationException("Docked tow state or cash differs");
    int second=Enumerable.Range(8,92).First(i=>w.Ships[i].ShipTypeId==40);
    if(rules.NavalBattle.TowCapturedShips(emitDialog:false)!=1 || rules.NavalBattle.LoseTowedShipsOnDefeatOrRetreat()!=1 ||
        w.Ships[second].ShipTypeId!=40 || ship.DockedTownId!=61)
        throw new InvalidOperationException("Losing an active tow should not remove the docked prize");
    Console.WriteLine($"Role {role}: tow carried, kept at port 66, docked at 61 without cash; later loss removes only the undocked tow.");
}
