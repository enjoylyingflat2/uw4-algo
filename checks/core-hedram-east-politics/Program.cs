using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var (sub,relation) in new (bool,int)[]{(true,0),(true,1),(true,2),(false,1)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_1.json"));
    var f=w.Fleets[w.PlayerFleetId]; const int town=54;
    if(w.PlayerForceId!=2||w.Forces[17].CapitalTownId==98||w.Forces[3].CapitalTownId==98)throw new Exception("bad initial forces");
    f.CurrentTownId=town; f.NavigationFlags&=unchecked((byte)~8);
    w.Towns[town].TownFlags|=2; w.CurrentFacilityId=13;
    w.Forces[17].OverlordForceId=(byte)(sub?2:26);
    w.Forces[2].DiplomaticStates[3]=(byte)relation; w.Forces[3].DiplomaticStates[2]=(byte)relation;
    var player=w.Forces[2]; uint tick=w.WorldTick,cash=player.TreasuryGold;
    bool Held(int i)=>(w.Items[i].Flags&4)!=0;
    if(Held(186)||Held(197))throw new Exception("preloaded reward");
    bool expected=sub&&relation!=2;
    var records=Enumerable.Range(1,400).Where(i=>i!=75).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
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
    if(s.Pending.Screen!=ScreenId.TownSceneView||Held(186)||s.PlayedEvents.Contains(75))
        throw new InvalidOperationException("Street scan must still be pending.");
    Do(new EnterFacility(4));Drain();
    if(s.Pending.Screen!=ScreenId.TavernMenu||Held(186)||s.PlayedEvents.Contains(75))
        throw new InvalidOperationException("Not just from entering the tavern.");
    Do(new SelectTavernMenu(4));Drain();
    Console.WriteLine($"Hangzhou street: #17 alive subordinate={sub}; #3 alive diplomacy={relation}; E75={s.PlayedEvents.Contains(75)} #186={Held(186)} #197={Held(197)} tick {tick}->{w.WorldTick} cash {cash}->{player.TreasuryGold}, {s.Pending.Screen}");
    if(s.PlayedEvents.Contains(75)!=expected||Held(186)!=expected||Held(197)||w.WorldTick!=tick||player.TreasuryGold!=cash)throw new Exception("fixture mismatch");
}
