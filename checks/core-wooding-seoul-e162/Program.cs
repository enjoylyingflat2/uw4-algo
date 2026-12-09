using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(bool map in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    var f=w.Fleets[w.PlayerFleetId];
    f.CurrentTownId=57; // Seoul, an already-docked fixture, not an actual journey.
    if(w.TownStatics[57].Name!="京城") throw new InvalidOperationException("Unexpected port");
    w.Towns[57].TownFlags |=2;
    w.CurrentFacilityId=13;
    if(map)w.Items[170].Flags|=4;
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,EventStateSnapshot.Fresh,resumeFromSave:true);
    Drain(s); Send(s,new EnterFacility(11)); Drain(s);
    if(map)
    {
        foreach(var (index,word) in new[]{(0,"戰"),(2,"人"),(1,"行"),(1,"靜")})
        {
            var choices=s.Pending.MenuOptions;
            if(s.Pending.Screen!=ScreenId.EventChoiceMenu || choices?.Any(x=>x.Index==index&&x.Enabled&&x.Text.Contains(word,StringComparison.Ordinal))!=true)
                throw new InvalidOperationException($"Expected {word}; screen {s.Pending.Screen}, choices {string.Join('|',choices?.Select(x=>x.Text)??Array.Empty<string>())}");
            Send(s,new ChooseMenuItem(index)); Drain(s);
        }
    }
    bool obtained=(w.Items[186].Flags&4)!=0;
    if(obtained!=map) throw new InvalidOperationException($"Map={map}: proof material {obtained}; played {string.Join(',',s.PlayedEvents)}, {s.Pending.Screen}");
    Console.WriteLine($"Seoul gate with map170={map}: material186={obtained}; screen {s.Pending.Screen}.");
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
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
