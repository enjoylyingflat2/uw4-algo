using System.Text.Json;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(bool retain in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    var snapshot=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i is not (107 or 117 or 125)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var f=w.Fleets[w.PlayerFleetId];
    f.CurrentTownId=29; w.Towns[29].TownFlags|=2; w.CurrentFacilityId=13;
    var instrument=w.Items[189]; instrument.Flags|=4;
    string initial=JsonSerializer.Serialize(instrument);
    var a=Start(w,snapshot);
    Enter(a,11);
    var played=a.EventRecordState(107);
    if(!played.Completed||!a.EventRecordState(117).Completed||JsonSerializer.Serialize(instrument)!=initial)
        throw new InvalidOperationException("St George did not finish both events with item189 intact");
    // Isolate a second scene. Keep the same instrument and the actual completed bits; not a simulated voyage.
    f.CurrentTownId=54; w.Towns[54].TownFlags|=2; w.CurrentFacilityId=13;
    w.Items[188].Flags|=4; w.RuinStates[16]|=1; w.Forces[w.PlayerForceId].SeaAreaInfluence[5]=2000;
    if(!retain)instrument.Flags&=unchecked((byte)~4);
    string beforeHangzhou=JsonSerializer.Serialize(instrument);
    var b=Start(w,snapshot.With(107,played).With(117,a.EventRecordState(117)));
    if(!b.PlayedEvents.Contains(125))
    {
        Enter(b,1); Send(b,new SelectTradeMenu(3)); Drain(b);
    }
    bool lit=b.PlayedEvents.Contains(125);
    if(!b.EventRecordState(107).Completed || lit!=retain || JsonSerializer.Serialize(instrument)!=beforeHangzhou || (w.Items[179].Flags&4)!=0)
        throw new InvalidOperationException($"Hangzhou reuse retain={retain}: E125={lit}, events {string.Join(',',b.PlayedEvents)}");
    Console.WriteLine($"St George E107→Hangzhou fixed context: item189 retained={retain}; E125={lit}; same record through both public checks.");
}
GameSession Start(World w,EventStateSnapshot snapshot)
{
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,snapshot,resumeFromSave:true);
    Drain(s); return s;
}
static void Enter(GameSession s,int id){Send(s,new EnterFacility(id));Drain(s);}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<300;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog)return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
