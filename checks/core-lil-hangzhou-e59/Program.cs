using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(var (name,influence,overlord,prior,expected) in new[]{
    ("first",429,1,false,true),("ties",428,1,false,true),("second",427,1,false,false),
    ("allied-only",429,26,false,false),("other-route",429,1,true,false)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_2.json"));
    if(w.PlayerForceId!=1||w.Forces[3].CapitalTownId!=54||w.Forces[17].SeaAreaInfluence[5]!=428)
        throw new InvalidOperationException("Unexpected fixed Lil snapshot");
    w.Fleets[w.PlayerFleetId].CurrentTownId=54;
    w.Towns[54].TownFlags|=2;
    w.CurrentFacilityId=13;
    w.Forces[1].SeaAreaInfluence[5]=(ushort)influence;
    w.Forces[1].DiplomaticStates[3]=1; // The same friendly diplomacy, with/without the separate overlord field.
    w.Forces[3].OverlordForceId=(byte)overlord;
    var snapshot=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=59).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    if(prior)snapshot=snapshot.With(123,new EventRecordState{Completed=true,Locked=true});
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,snapshot,resumeFromSave:true);
    Drain(s);
    if(!s.PlayedEvents.Contains(59))
    {
        Send(s,new EnterFacility(1));Drain(s);
        Send(s,new SelectTradeMenu(3));Drain(s);
    }
    bool ran=s.PlayedEvents.Contains(59), received=(w.Items[186].Flags&4)!=0;
    if(ran!=expected||received!=expected||(w.Items[179].Flags&4)!=0)
        throw new InvalidOperationException($"{name}: E59={ran}, item186={received}, screen={s.Pending.Screen}");
    Console.WriteLine($"Lil Hangzhou {name}: influence {influence}, overlord {overlord}, E123={prior}; E59 and item186={received}.");
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted) throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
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
