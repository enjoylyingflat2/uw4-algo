using Uw4.Core.Prompts;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(var (role,purser) in new[]{(0,false),(5,false),(0,true),(5,true)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_0.json"));
    w.ProtagonistId=(byte)role; // Isolate the rule parameter, not a role's actual opening.
    int id=w.Fleets[w.PlayerFleetId].ShipInstanceIds[0];
    var hull=w.Ships[id];
    const int unique=12,accounting=13,cargo=8;
    var rooms=(byte[])hull.RoomTypes.Clone();
    rooms[unique]=17;rooms[accounting]=20;
    var rem=new RemodelSession(id,hull.SailConfig,hull.EquipmentFlags,rooms,hull.CannonId,hull.Name,Array.Empty<int>(),0){ProtagonistId=role};
    if(!rem.Apply(unique) || rem.Rooms[unique]!=(role==0?18:19))
        throw new InvalidOperationException($"Role {role}: remodel did not cycle to the expected next room");
    Array.Copy(rem.Rooms,hull.RoomTypes,rem.Rooms.Length);
    w.FlagshipCabinPersonIds[unique]=2;
    w.FlagshipCabinPersonIds[accounting]=purser?(byte)1:(byte)Uw4Constants.NO_PERSON;
    Array.Fill(w.Persons[1].Stats,(byte)150); // Same sufficient fixed stats in both positive promotion fixtures.
    Array.Fill(w.Persons[1].EquippedItems,(byte)Uw4Constants.NO_ITEM);
    w.AnnualStarCommodityId=cargo;
    hull.CargoSlots[0].CommodityId=cargo; hull.CargoSlots[0].Grade=1;
    int cat=w.Commodities[cargo].CategoryId;
    w.Towns[11].CategoryPriceIndex[cat]=100;
    w.CurrentFacilityId=13;
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,eventState:null,resumeFromSave:true);
    Drain(s);
    if(!s.Submit(new EnterFacility(0)).Accepted)throw new InvalidOperationException($"No plaza entry {s.Pending.Screen}");
    Drain(s);
    var plaza=s.Screen.Plaza??throw new InvalidOperationException($"No public plaza menu {s.Pending.Screen}");
    if(plaza.CanFreeTrial!=(role==0)||plaza.CanPromote!=purser)
        throw new InvalidOperationException($"Role {role} purser {purser}: trial={plaza.CanFreeTrial}, promote={plaza.CanPromote}");
    Console.WriteLine($"Role {role}, cabin {rem.Rooms[unique]}, qualifying purser {purser}: trial={plaza.CanFreeTrial}, promote={plaza.CanPromote}.");
}
static void Drain(GameSession s)
{
    for(int i=0;i<200;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        if(!s.Submit(new AdvanceDialog()).Accepted)throw new InvalidOperationException("Failed advancing dialogue");
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
