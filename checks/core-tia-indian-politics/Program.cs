using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(bool sub in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json"));
    const int town=42, third=13;
    var f=w.Fleets[w.PlayerFleetId];
    if(w.PlayerForceId!=21||w.Forces[14].CapitalTownId==98||w.Forces[third].CapitalTownId==98||w.Forces[third].OverlordForceId!=26)throw new Exception("fixture requires living independent third");
    f.CurrentTownId=town; f.NavigationFlags&=unchecked((byte)~8);
    w.Towns[town].TownFlags|=2; w.CurrentFacilityId=13;
    w.Forces[14].OverlordForceId=(byte)(sub?third:26);
    w.Persons[36].ForceId=w.PlayerForceId;
    var player=w.Forces[w.PlayerForceId]; uint tick=w.WorldTick,cash=player.TreasuryGold;
    bool Held(int i)=>(w.Items[i].Flags&4)!=0;
    if(Held(184)||Held(195))throw new Exception("preloaded reward");
    bool expected=sub;
    var records=Enumerable.Range(1,400).Where(i=>i!=50).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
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
    if(s.Pending.Screen!=ScreenId.TownSceneView||Held(184)||s.PlayedEvents.Contains(50))
        throw new InvalidOperationException("Street scan must still be pending.");
    Do(new EnterFacility(4));Drain();
    if(s.Pending.Screen!=ScreenId.TavernMenu||Held(184)||s.PlayedEvents.Contains(50))
        throw new InvalidOperationException("Not just from entering the tavern.");
    Do(new SelectTavernMenu(4));Drain();
    Console.WriteLine($"Calicut public street: #36 force={w.Persons[36].ForceId}; #14 living capital={w.Forces[14].CapitalTownId}, overlord={w.Forces[14].OverlordForceId}; E50={s.PlayedEvents.Contains(50)} #184={Held(184)} #195={Held(195)} tick {tick}->{w.WorldTick} cash {cash}->{player.TreasuryGold}, {s.Pending.Screen}");
    if(s.PlayedEvents.Contains(50)!=expected||Held(184)!=expected||Held(195)||w.WorldTick!=tick||player.TreasuryGold!=cash||s.Pending.Screen!=ScreenId.TownSceneView)throw new Exception("fixture mismatch");
}
