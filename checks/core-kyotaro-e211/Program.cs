using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Bot.Harness;

var data = BotSession.GameData.Load(args[0]);
foreach(var (label,crew,material179,material186,expect) in new[]
{
    ("Charlie and both materials",21,true,true,true),
    ("Charlie with only #179",21,true,false,false),
    ("other FE crew #28 with both",28,true,true,false),
    ("crew #29 with both, no Charlie",29,true,true,true)
})
{
    // Fixed known Hangzhou inn context; no public voyage or recruitment is being tested here.
    var w = WorldStore.Load(Path.Combine(data.SavesDir,"newgame_4.json"));
    var fleet=w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId=54;
    fleet.NavigationFlags &= unchecked((byte)~8);
    w.Towns[54].TownFlags|=2;
    w.CurrentFacilityId=13;
    const byte held=4;
    void Mark(int id,bool acquired)
    {
       w.Items[id].Flags=(byte)(acquired?w.Items[id].Flags|held:w.Items[id].Flags&~held);
    }
    bool Has(int id)=>(w.Items[id].Flags&held)!=0;
    Mark(179,material179); Mark(186,material186); Mark(160,false); Mark(197,false);
    if(new[]{21,28,29}.Any(i=>w.Persons[i].ForceId==w.PlayerForceId))
        throw new Exception("Expected all alternative crew unassigned before isolated setup");
    w.Persons[crew].ForceId=w.PlayerForceId;
    var f=w.Forces[w.PlayerForceId];
    uint tick=w.WorldTick,gold=f.TreasuryGold;
    var locks=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=211)
        .ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,
       new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,locks,resumeFromSave:true);
    void Send(PlayerAction a)
    {
       var r=s.Submit(a);
       if(!r.Accepted) throw new InvalidOperationException($"{label}: {a} refused, {r.Reason}; {s.Pending.Screen} at {w.WorldTick}.");
    }
    void Drain()
    {
       for(int i=0;i<500;i++)
       {
          if(s.Pending.Kind!=PendingKind.EventDialog) return;
          Send(new AdvanceDialog());
       }
       throw new InvalidOperationException("Too many dialog acknowledgments.");
    }
    Drain();
    if(s.Pending.Screen!=ScreenId.TownSceneView || s.PlayedEvents.Contains(211) ||
       new[]{21,28,29}.Count(i=>w.Persons[i].ForceId==w.PlayerForceId)!=1 || w.Persons[crew].ForceId!=w.PlayerForceId)
       throw new Exception($"Invalid baseline, {label}.");
    Send(new EnterFacility(8));
    Drain();
    bool played=s.PlayedEvents.Contains(211), map=Has(160), proof=Has(197);
    Console.WriteLine($"{label}: public Hangzhou inn E211={played}; #179={Has(179)}, #186={Has(186)}, map #160={map}, true proof #197={proof}, tick {tick}->{w.WorldTick}, gold {gold}->{f.TreasuryGold}, screen {s.Pending.Screen}.");
    if(played!=expect || map!=expect || proof || Has(179)!=(material179&&!expect) ||
       Has(186)!=(material186&&!expect) || w.WorldTick!=tick || f.TreasuryGold!=gold ||
       s.Pending.Screen!=(expect?ScreenId.TownSceneView:ScreenId.InnMenu))
       throw new Exception($"Bad condition outcome, {label}.");
}
Console.WriteLine("PASS four isolated East Asian inn alternatives; no room booking, dice, sea search, or true proof.");
