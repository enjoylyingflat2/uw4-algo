using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var (initial,other,flag,expected) in new[]{(1998,2001,true,true),(1997,1998,true,false),(1998,1999,false,false)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=7; // Fixed Stockholm town context; not a trip or a power-gain test.
    w.Towns[7].TownFlags |= 2;
    w.CurrentFacilityId=13;
    w.Forces[w.PlayerForceId].SeaAreaInfluence[0]=(ushort)initial;
    // Control the *ranking*, not the port state or any eventual campaign gain.
    for(int i=0;i<24;i++)
        if(i!=w.PlayerForceId) w.Forces[i].SeaAreaInfluence[0]=(ushort)(i==4?other:0);
    if(w.Forces[4].CapitalTownId==98)throw new InvalidOperationException("Ranking rival must still exist.");
    if(flag) w.EventFlags[0]|=16;
    var s=Start(w,EventStateSnapshot.Fresh);
    Enter(s,10);
    var after=w.Forces[w.PlayerForceId].SeaAreaInfluence[0];
    if(w.Forces[4].SeaAreaInfluence[0]!=other || after!=initial+2 || (w.RuinStates[3]&1)==0 || s.PlayedEvents.Contains(123)!=expected || s.PlayedEvents.Contains(218) || s.Pending.Screen!=ScreenId.TownSceneView)
        throw new InvalidOperationException($"Stockholm first visit initial={initial} flag4={flag}; influence={after}, events={string.Join(',',s.PlayedEvents)}, pending={s.Pending.Screen}");
    Enter(s,10);
    if(s.PlayedEvents.Contains(218)!=expected) throw new InvalidOperationException("Unexpected E218");
    Console.WriteLine($"Stockholm {initial}->{after}, rival {other}, flag4 {flag}: E123 {expected}; E218 {expected} only on a second church entry.");
}
foreach(bool e218 in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=5; // Fixed Hamburg town context.
    w.Towns[5].TownFlags |= 2;
    w.CurrentFacilityId=13;
    w.EventFlags[0]|=16;
    var snapshot=e218?EventStateSnapshot.Fresh.With(218,new EventRecordState{Completed=true,Locked=true}):EventStateSnapshot.Fresh;
    var s=Start(w,snapshot);
    bool before=(w.Items[181].Flags&4)!=0;
    Enter(s,10);
    bool after=(w.Items[181].Flags&4)!=0;
    if(before || after!=e218 || s.PlayedEvents.Contains(219)!=e218)
        throw new InvalidOperationException($"Hamburg E218={e218}: changed {before}->{after}, events={string.Join(',',s.PlayedEvents)}; pending={s.Pending.Screen}");
    Console.WriteLine($"Hamburg E218={e218}: E219/item181={after}; runtime's puzzle handling is not original parity.");
}

foreach(var (angry,visit) in new[]{(false,false),(false,true),(true,true)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=0; // Same post-docking London context, not a voyage.
    w.Towns[0].TownFlags|=2;
    if(angry)w.Towns[0].TownFlags|=4;
    w.CurrentFacilityId=13;
    var player=w.Forces[w.PlayerForceId];
    uint gold=player.TreasuryGold, tick=w.WorldTick;
    if(w.Towns[0].ForceShares.Any(a=>a.ForceId==w.PlayerForceId&&a.SharePercent>0)||player.SeaAreaInfluence[0]>=2000)
        throw new InvalidOperationException("Fixture unexpectedly has player share or threshold");
    var state=new EventStateSnapshot(Enumerable.Range(1,400).Where(e=>e!=115).ToDictionary(e=>e,_=>new EventRecordState{Locked=true}));
    var s=Start(w,state);
    if(visit)Enter(s,11);
    bool expected=visit&&!angry;
    if(s.PlayedEvents.Contains(115)!=expected||((w.Items[174].Flags&4)!=0)!=expected||((w.RuinStates[0]&1)!=0)!=expected||
        (w.Items[155].Flags&4)!=0||(w.Items[192].Flags&4)!=0||gold!=player.TreasuryGold||tick!=w.WorldTick)
        throw new InvalidOperationException($"London first gate: expected {expected}, E115={s.PlayedEvents.Contains(115)}, screen {s.Pending.Screen}");
    Console.WriteLine($"London first gate: angry {angry}, visit {visit}, actually gained #174={expected}; no cost or days, no map and no proof.");
}

GameSession Start(Uw4.Data.World w,EventStateSnapshot snapshot)
{
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,snapshot,resumeFromSave:true);
    Drain(s);
    return s;
}
static void Enter(GameSession s,int facility)
{
    Send(s,new EnterFacility(facility));
    Drain(s);
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted) throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<200;i++)
    {
        if(s.Pending.Kind==PendingKind.EventDialog) Send(s,new AdvanceDialog());
        else return;
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
