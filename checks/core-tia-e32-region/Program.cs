using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var (town,total,jamaica,opens) in new[]{
   (67,350,2,true), (67,349,2,false), (64,350,2,false), (67,350,1,false)
})
{
    // Fixed point, not a natural arrival. Keep New World power at the observed 71 to distinguish all-world sum.
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json"));
    var fleet=w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId=(byte)town;
    fleet.NavigationFlags &= unchecked((byte)~8);
    w.Towns[town].TownFlags|=2;
    w.CurrentFacilityId=13;
    var force=w.Forces[w.PlayerForceId];
    Array.Clear(force.SeaAreaInfluence);
    force.SeaAreaInfluence[6]=71;
    force.SeaAreaInfluence[1]=(ushort)(total-71);
    var slot=w.Towns[64].ForceShares.First(x=>x.ForceId==26);
    slot.ForceId=w.PlayerForceId;
    slot.SharePercent=(byte)jamaica;
    // Alternate OR arms intentionally absent: no Havana share and friendship != below 45.
    int rival=18, player=w.PlayerForceId;
    w.Forces[rival].DiplomaticFriendship[player]=45;
    if(w.Towns[61].ForceShares.Any(x=>x.ForceId==player&&x.SharePercent>0)||w.Persons[36].ForceId==player)
       throw new Exception("Unexpected Havana share or pre-recruited #36.");
    var records=Enumerable.Range(1,400).Where(i=>i!=32).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    records[115]=new EventRecordState{Locked=true,Completed=true};
    var session=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
      new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
    uint tick=w.WorldTick,gold=force.TreasuryGold;
    void Do(PlayerAction a)
    {
        var r=session.Submit(a);
        if(!r.Accepted)throw new Exception($"{a} denied: {r.Reason}, {session.Pending.Screen}");
    }
    void Drain()
    {
        int n=0;
        while(session.Pending.Kind==PendingKind.EventDialog&&n++<1024) Do(new AdvanceDialog());
        if(n>1024) throw new Exception("Event did not converge.");
    }
    Drain();
    if(session.PlayedEvents.Contains(32)||session.Pending.Screen!=ScreenId.TownSceneView)throw new Exception("Fixed initial city did not wait at the public street.");
    // Leave a tavern publicly, which invokes the same generic city-street scan as docking.
    Do(new EnterFacility(4));Drain();
    if(session.Pending.Screen!=ScreenId.TavernMenu || session.PlayedEvents.Contains(32))throw new Exception("E32 is not the tavern entry itself.");
    Do(new SelectTavernMenu(4));Drain();
    bool played=session.PlayedEvents.Contains(32);
    bool recruited=w.Persons[36].ForceId==player;
    bool material=(w.Items[187].Flags&4)!=0;
    Console.WriteLine($"Town {town}, small sea {w.TownStatics[town].SeaAreaId}, New World 71, total {total}, Jamaica {jamaica}%, E115 prefilled; street E32 {played}, #36 joins {recruited}, #187 {material}; tick {tick}->{w.WorldTick}, gold {gold}->{force.TreasuryGold}, final {session.Pending.Screen}.");
    if(played!=opens||recruited!=opens||material||w.WorldTick!=tick||force.TreasuryGold!=gold||session.Pending.Screen!=ScreenId.TownSceneView)
      throw new Exception("Expected fixed E32 public street boundary not seen.");
}
Console.WriteLine("PASS four fixed town-street comparisons; world influence 350, Jamaica 2%, and SmallSeaArea 20 are tested separately, no natural voyage.");
