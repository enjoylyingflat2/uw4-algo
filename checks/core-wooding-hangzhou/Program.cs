using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(var omitted in new[]{"none","coin188","dish189","influence","ruin"})
{
    var w=AtHangzhou();
    w.Forces[w.PlayerForceId].SeaAreaInfluence[5]=(ushort)(omitted=="influence"?1999:2000);
    if(omitted!="ruin") w.RuinStates[16]|=1;
    if(omitted!="coin188") w.Items[188].Flags|=4;
    if(omitted!="dish189") w.Items[189].Flags|=4;
    var s=Start(w,Only(125));
    if(!s.PlayedEvents.Contains(125))
    {
        Send(s,new EnterFacility(1)); Drain(s);
        Send(s,new SelectTradeMenu(3)); Drain(s); // Scan the town without discovering a ruin.
    }
    bool ran=s.PlayedEvents.Contains(125);
    if(ran!=(omitted=="none") || Has(w,179) || s.EventRecordState(125).Completed!=ran)
        throw new InvalidOperationException($"E125 omit {omitted}: event {ran}; item {Has(w,179)}; {Dump(s)}");
    Console.WriteLine($"Hangzhou E125 omit {omitted}: E125={ran}, item179=False.");
}
foreach(bool prior in new[]{false,true})
{
    var w=AtHangzhou(); w.RuinStates[16]|=1; w.Items[188].Flags|=4; w.Items[189].Flags|=4;
    var snapshot=Only(222);
    if(prior) snapshot=snapshot.With(127,new EventRecordState{Completed=true,Locked=true});
    var s=Start(w,snapshot);
    Send(s,new EnterFacility(11)); Drain(s);
    if(prior) foreach(var (index,word) in new[]{(0,"周"),(2,"唐"),(1,"秦")}) Pick(s,index,word);
    if(Has(w,179)!=prior) throw new InvalidOperationException($"E222 prior {prior}; {Dump(s)}");
    Console.WriteLine($"Hangzhou gate with supplied E127={prior}: item179={Has(w,179)}.");
}
World AtHangzhou()
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=54; // Independently fixed at Hangzhou, no voyage.
    w.Towns[54].TownFlags|=2;
    w.CurrentFacilityId=13;
    return w;
}
static EventStateSnapshot Only(int id)=>new(Enumerable.Range(1,400).Where(i=>i!=id).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
GameSession Start(World w,EventStateSnapshot snapshot)
{
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,snapshot,resumeFromSave:true);
    Drain(s); return s;
}
static bool Has(World w,int i)=>(w.Items[i].Flags&4)!=0;
static string Dump(GameSession s)=>$"{s.Pending.Screen}; events={string.Join(',',s.PlayedEvents)}; choices={string.Join('|',s.Pending.MenuOptions?.Select(x=>x.Text)??Array.Empty<string>())}";
static void Pick(GameSession s,int index,string word)
{
    if(s.Pending.Screen!=ScreenId.EventChoiceMenu || s.Pending.MenuOptions?.Any(x=>x.Index==index&&x.Enabled&&x.Text.Contains(word,StringComparison.Ordinal))!=true)
        throw new InvalidOperationException($"Expected {word}; {Dump(s)}");
    Send(s,new ChooseMenuItem(index)); Drain(s);
}
static void Send(GameSession s, PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {Dump(s)}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<300;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
