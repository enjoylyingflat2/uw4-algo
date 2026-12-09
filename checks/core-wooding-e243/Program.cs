using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Bot.Harness;

var data=BotSession.GameData.Load(args[0]);
foreach(var (town,expected) in new[]{(77,true),(43,true),(76,false)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)town; // Begins already docked; not an arrival or travel test.
    w.Towns[town].TownFlags |= 2;
    w.CurrentFacilityId=13;
    int person88Force=w.Persons[88].ForceId;
    if((w.EventFlags[0]&16)!=0 || w.Towns[town].ForceShares.Any(s=>s.ForceId==w.PlayerForceId&&s.SharePercent>0))
        throw new InvalidOperationException($"Unexpected start at {town}");
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,EventStateSnapshot.Fresh,resumeFromSave:true);
    Drain(s);
    Send(s,new EnterFacility(3));
    Drain(s);
    bool flag=(w.EventFlags[0]&16)!=0, played=s.PlayedEvents.Contains(243);
    if(flag!=expected || played!=expected || w.Persons[88].ForceId!=person88Force)
        throw new InvalidOperationException($"{town}: flag={flag}, played={played}, events={string.Join(',',s.PlayedEvents)}, pending={s.Pending.Screen}:{s.Pending.Text}, menu={string.Join('|',s.Pending.MenuOptions?.Select(x=>x.Text) ?? Array.Empty<string>())}");
    Console.WriteLine($"Pier {town}: E243={played}, flag4={flag}, person88 force unchanged, screen={s.Pending.Screen}.");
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
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
