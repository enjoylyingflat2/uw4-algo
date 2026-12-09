using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(bool toPlayer in new[]{true,false})
{
    // Same fixed, already-arrived Seoul context, not a sail, prior battle, or successful negotiation.
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_4.json"));
    int actor=w.PlayerForceId;
    const int rival=17, sea=5, town=57;
    var fleet=w.Fleets[w.PlayerFleetId]; fleet.CurrentTownId=town; fleet.NavigationFlags&=unchecked((byte)~8);
    w.Towns[town].TownFlags|=2; w.CurrentFacilityId=13;
    var player=w.Forces[actor]; var kurushima=w.Forces[rival];
    player.CapitalTownId=49;
    if(actor!=20 || player.SeaAreaInfluence.Any(x=>x!=0)||kurushima.CapitalTownId!=59||
       w.Forces.Take(24).Where(x=>x.CapitalTownId!=98&&x!=player).Max(x=>x.SeaAreaInfluence[sea])!=531)
        throw new InvalidOperationException("Test setup needs fresh basic profiles and 531 highest rival rank.");
    player.SeaAreaInfluence[sea]=532;
    // Keep the usual alliance bit equal; only the relation the material gate actually reads changes.
    kurushima.DiplomaticStates[actor]=1;
    kurushima.OverlordForceId=(byte)(toPlayer?actor:26);
    uint tick=w.WorldTick, cash=player.TreasuryGold;
    bool Held(int i)=>(w.Items[i].Flags&4)!=0;
    if(Held(186)||Held(179)||Held(197))throw new InvalidOperationException("Pre-existing story reward.");
    var records=Enumerable.Range(1,400).Where(i=>i!=52).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    records[51]=new EventRecordState{Locked=true,Completed=true};
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,
        new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
    void Do(PlayerAction a)
    {
        var r=s.Submit(a);
        if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, UI {s.Pending.Screen}, tick {w.WorldTick}");
    }
    void Drain()
    {
        for(int i=0;i<800;i++){
            if(s.Pending.Kind!=PendingKind.EventDialog)return;
            Do(new AdvanceDialog());
        }
        throw new InvalidOperationException("Dialogue did not complete");
    }
    Drain();
    if(s.Pending.Screen!=ScreenId.TownSceneView||Held(186)||s.PlayedEvents.Contains(52))
        throw new InvalidOperationException("Street scan must still be pending.");
    Do(new EnterFacility(4));Drain();
    if(s.Pending.Screen!=ScreenId.TavernMenu||Held(186)||s.PlayedEvents.Contains(52))
        throw new InvalidOperationException("Not just from entering the tavern.");
    Do(new SelectTavernMenu(4));Drain();
    Console.WriteLine($"Seoul street, East Asia/world 532, E51 pre-completed, #17 ally in both variants, actual subordinate {toPlayer}: E52 {s.PlayedEvents.Contains(52)}, material #186 {Held(186)}, #179 {Held(179)}, E161 {s.PlayedEvents.Contains(161)}, true proof #197 {Held(197)}; time {tick}->{w.WorldTick}, treasury {cash}->{player.TreasuryGold}.");
    if(s.PlayedEvents.Contains(52)!=toPlayer||Held(186)!=toPlayer||Held(179)||Held(197)||
       s.PlayedEvents.Contains(161)||s.PlayedEvents.Contains(50)||w.WorldTick!=tick||player.TreasuryGold!=cash||s.Pending.Screen!=ScreenId.TownSceneView)
        throw new InvalidOperationException("Expected first-ranked Seoul controlled condition did not match.");
}
Console.WriteLine("PASS isolated #186 rank/true subordination vs simple alliance; no live relation change or E51 replay.");
