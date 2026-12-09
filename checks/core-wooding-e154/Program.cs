using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(var (town,flag,expected) in new[]{(43,true,false),(48,false,false),(48,true,true),(49,true,true),(93,true,true)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)town; // All ports are independent fixed docked contexts.
    w.Towns[town].TownFlags|=2;
    w.CurrentFacilityId=13;
    if(flag)w.EventFlags[0]|=16;
    var saeki=w.Fleets[4]; int startTown=saeki.CurrentTownId;
    if(saeki.CommanderPersonId!=4 || (saeki.NavigationFlags&1)!=1)
        throw new InvalidOperationException("Expected the initially inactive Saeki fleet");
    // Do not replay unrelated scenes; E243 is separately tested.
    var snapshot=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=154).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,snapshot,resumeFromSave:true);
    Drain(s); Send(s,new EnterFacility(3)); Drain(s);
    bool ran=s.PlayedEvents.Contains(154),active=(saeki.NavigationFlags&1)==0;
    int ships=saeki.ShipInstanceIds.Count(i=>i!=Uw4Constants.NO_SHIP);
    if(ran!=expected || active!=expected || saeki.CurrentTownId!=startTown ||
        (expected && (saeki.ActionTargetTownId!=town || ships!=5)) || (w.Items[188].Flags&4)!=0)
        throw new InvalidOperationException($"town {town} flag {flag}: event={ran}, active={active}, actual town={saeki.CurrentTownId}, order target={saeki.ActionTargetTownId}, ships={ships}, screen={s.Pending.Screen}");
    Console.WriteLine($"Town {town}, flag4={flag}: E154={ran}, active={active}, fleet position {saeki.CurrentTownId}, order target {saeki.ActionTargetTownId}, ships {ships}; no item188.");
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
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
