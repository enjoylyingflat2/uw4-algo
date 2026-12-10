using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(var (f28,f27,half,facility) in new[]{
    (false,false,false,4),(false,false,true,4),(true,false,false,4),
    (true,false,true,4),(true,true,false,4),(true,false,false,5)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_2.json"));
    const byte town=2;
    var fleet=w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId=town;fleet.NavigationFlags&=unchecked((byte)~8);
    w.Towns[town].TownFlags|=2;w.CurrentFacilityId=13;
    w.EventFlags[0] = (w.EventFlags[0] & ~((1u<<28)|(1u<<27))) | (f28?1u<<28:0) | (f27?1u<<27:0);
    if(half)w.Items[174].Flags|=4;else w.Items[174].Flags&=unchecked((byte)~4);
    bool Held(int i)=>(w.Items[i].Flags&4)!=0;
    if(Held(181)||Held(155)||Held(148))throw new InvalidOperationException("Preloaded reward.");
    uint tick=w.WorldTick;
    var player=w.Forces[w.PlayerForceId];
    uint cash=player.TreasuryGold;
    var records=Enumerable.Range(1,400).Where(i=>i!=132).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    var session=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
    void Do(PlayerAction a) {
        var r=session.Submit(a);
        if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, UI {session.Pending.Screen}");
    }
    void Drain(){for(int i=0;i<800;i++){if(session.Pending.Kind!=PendingKind.EventDialog)return;Do(new AdvanceDialog());}throw new InvalidOperationException("Dialogue bound.");}
    Drain();
    if(session.Pending.Screen!=ScreenId.TownSceneView||session.PlayedEvents.Contains(132)||Held(181))throw new InvalidOperationException("Unexpected street trigger.");
    Do(new EnterFacility(facility));Drain();
    bool expected=f28&&facility==4;
    Console.WriteLine($"Amsterdam f{facility}, flag28={f28}, flag27={f27}, #174={half}: E132={session.PlayedEvents.Contains(132)}, #181={Held(181)}, #155={Held(155)}, #148={Held(148)}, tick {tick}->{w.WorldTick}, cash {cash}->{player.TreasuryGold}, {session.Pending.Screen}");
    if(session.PlayedEvents.Contains(132)!=expected||Held(181)!=expected||Held(155)||Held(148)||Held(174)!=half||tick!=w.WorldTick||cash!=player.TreasuryGold||session.PlayedEvents.Contains(72))throw new InvalidOperationException("Unexpected E132 public-gate result.");
}
