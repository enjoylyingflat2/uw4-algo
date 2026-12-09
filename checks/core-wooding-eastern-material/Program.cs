using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;

var data=BotSession.GameData.Load(args[0]);
foreach(var (t,influence,on) in new[]{(80,999,false),(80,1000,true),(47,1000,false)})
{
    var w=AtTown(t);
    w.Forces[w.PlayerForceId].SeaAreaInfluence[4]=(ushort)influence;
    var s=Start(w,EventStateSnapshot.Fresh);
    Enter(s,3);
    if(s.PlayedEvents.Contains(163)!=on || Has(w,168))
        throw new InvalidOperationException($"E163 t={t} influence={influence}: {Dump(s)}");
    Console.WriteLine($"Pier {t}, influence {influence}: E163={on}, item168=False.");
}
foreach(bool correct in new[]{false,true})
{
    var w=AtTown(47);
    // Isolate the E164/E169 segment; E94 is a fixture precondition, not an actual voyage from Aceh.
    var f=w.Fleets[w.PlayerFleetId];
    if(f.ShipInstanceIds.Where(id=>id!=Uw4Constants.NO_SHIP).Any(id=>w.Ships[id].CargoSlots.Any(c=>c.CommodityId is 74 or 75 or 76)))
        throw new InvalidOperationException("Expected no alternate cargo");
    w.Forces[w.PlayerForceId].SeaAreaInfluence[4]=1000;
    var completed=EventStateSnapshot.Fresh.With(94,new EventRecordState{Completed=true,Locked=true});
    var s=Start(w,completed);
    Enter(s,4);
    Pick(s,correct?"青蛙":"兔子");
    if(Has(w,168)!=correct) throw new InvalidOperationException($"E164 correct={correct}; {Dump(s)}");
    if(s.Pending.Screen!=ScreenId.TownSceneView) Send(s,new LeaveFacility());
    Drain(s);
    Enter(s,11);
    if(!correct)
    {
        if(s.PlayedEvents.Contains(169)||Has(w,185)) throw new InvalidOperationException("Gate gives item without map");
        Console.WriteLine("Malacca tavern rabbit with no cargo: no map; gate cannot start E169.");
        continue;
    }
    if(!s.PlayedEvents.Contains(169) && s.Pending.Screen!=ScreenId.EventChoiceMenu)
        throw new InvalidOperationException($"E169 did not start; {Dump(s)}");
    for(int i=0;i<4;i++) Pick(s,"向右走");
    if(!Has(w,185)) throw new InvalidOperationException($"E169 missed item 185; {Dump(s)}");
    Console.WriteLine("Malacca tavern frog: map168. Four visible right turns: item185; event not certified complete.");
}
World AtTown(int t)
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)t;
    w.Towns[t].TownFlags |=2;
    w.CurrentFacilityId=13;
    return w;
}
GameSession Start(World w, EventStateSnapshot state)
{
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,state,resumeFromSave:true);
    Drain(s);
    return s;
}
static bool Has(World w,int i)=>(w.Items[i].Flags&4)!=0;
static void Enter(GameSession s,int id){Send(s,new EnterFacility(id));Drain(s);}
static string Dump(GameSession s)=>$"screen={s.Pending.Screen}, events={string.Join(',',s.PlayedEvents)}, options={string.Join('|',s.Pending.MenuOptions?.Select(x=>x.Text)??Array.Empty<string>())}";
static void Pick(GameSession s,string phrase)
{
    if(s.Pending.Screen!=ScreenId.EventChoiceMenu) throw new InvalidOperationException($"Expected {phrase}; {Dump(s)}");
    var x=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled&&x.Text.Contains(phrase,StringComparison.Ordinal));
    if(x is null) throw new InvalidOperationException($"Missing {phrase}; {Dump(s)}");
    Send(s,new ChooseMenuItem(x.Index)); Drain(s);
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted) throw new InvalidOperationException($"{a}: {r.Reason}; {Dump(s)}");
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
