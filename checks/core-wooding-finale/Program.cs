using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(var (town,proofs,prior,has113,has114) in new[]{
    (41,6,false,false,false),(41,7,false,true,false),(38,7,false,false,false),(38,7,true,false,true)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)town;
    w.Towns[town].TownFlags |= 2;
    w.CurrentFacilityId=13;
    w.IsFairSaveMode=0;
    // Synthetic independent dependency checks. Never a campaign clear or a persistent save.
    for(int i=0;i<proofs;i++) w.Items[192+i].Flags|=4;
    var done=new EventRecordState{Completed=true,Locked=true};
    var snapshot=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i is not (113 or 114)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true})); // Isolate only E113 and E114.
    if(prior) snapshot=snapshot.With(113,done);
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,snapshot,new MemorySystemSettingsStore(),resumeFromSave:true);
    Drain(s);
    Send(s,new EnterFacility(1)); Drain(s);
    Send(s,new SelectTradeMenu(3)); Drain(s);
    if(s.PlayedEvents.Contains(113)!=has113 || s.PlayedEvents.Contains(114)!=has114)
        throw new InvalidOperationException($"town={town} proofs={proofs} prior={prior}: events {string.Join(',',s.PlayedEvents)}, pending {s.Pending.Screen}");
    Console.WriteLine($"Town {town}, supplied proofs {proofs}, prior E113={prior}: new E113={has113}, E114={has114}; {s.Pending.Screen}.");
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted) throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<500;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
