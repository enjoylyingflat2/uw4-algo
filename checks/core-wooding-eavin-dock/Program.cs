using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Bot.Harness;

const int basra=38, eavinFleet=68;
var data=BotSession.GameData.Load(args[0]);
foreach(int commander in new[]{66,38})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    var p=w.Fleets[w.PlayerFleetId]; var proxy=w.Fleets[eavinFleet];
    if(p.CurrentTownId!=basra || proxy.CurrentTownId!=basra || proxy.CommanderPersonId!=66)
        throw new InvalidOperationException("Unexpected starting state");
    w.CurrentFacilityId=13; // Resumed fixture in Basra; no arrival or storyline being tested.
    w.Towns[basra].TownFlags |= 2;
    proxy.CommanderPersonId=(byte)commander; // Control only: original 66 versus ordinary 38.
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,eventState:null,resumeFromSave:true);
    Drain(s);
    Send(s,new EnterFacility(2));
    Drain(s);
    if(s.Pending.Screen!=ScreenId.ShipyardMenu) throw new InvalidOperationException($"Shipyard not entered: {s.Pending.Screen} {s.Pending.Kind}, dialogs {string.Join(',',s.DialogLog.Select(l=>l.MsgId))}");
    Send(s,new SelectShipyardMenu(4));
    Drain(s);
    if(s.Pending.Screen!=ScreenId.DockMenu) throw new InvalidOperationException("Dock not entered");
    var choices=s.Pending.MenuOptions ?? throw new InvalidOperationException("Missing dock choices");
    int[] ids=choices.Select(o=>o.Index).ToArray();
    bool ordinary=commander<39;
    if(ids.Contains(4)!=ordinary || ids.Contains(5)!=ordinary)
        throw new InvalidOperationException($"Commander {commander}: unexpected choices {string.Join(',',ids)}");
    if(ordinary)
    {
        Send(s,new SelectDockMenu(5));
        Drain(s);
        if(s.Pending.Screen!=ScreenId.SelectProxyFleetView || s.Screen.Panel is not SelectListPanel a || !a.Ids.Contains(eavinFleet))
            throw new InvalidOperationException("Ordinary control not in fleet selection");
    }
    Console.WriteLine($"Basra dock commander {commander}: choices [{string.Join(',',ids)}]; listed in dissolve selection={ordinary}");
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
