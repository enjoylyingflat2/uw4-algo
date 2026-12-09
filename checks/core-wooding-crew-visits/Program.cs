using Uw4.Core.Rules;
using System.Text;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(bool assign in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.CurrentFacilityId=13;
    var s=Start(w,false,37);
    var player=w.Forces[w.PlayerForceId];
    if(!s.PlayedEvents.Contains(37)||player.TreasuryGold!=170000||w.FlagshipCabinPersonIds[7]!=236)
        throw new InvalidOperationException($"Opening E37 not complete: gold {player.TreasuryGold}; {Info(s)}");
    foreach(int id in new[]{32,33,34,35}) if(w.Persons[id].ForceId!=w.PlayerForceId)
        throw new InvalidOperationException($"E37 missing recruit {id}");
    uint before=w.WorldTick;
    Send(s,new OpenDeck()); Drain(s);
    Send(s,new DeckOp(DeckOpKind.Slot,7)); Drain(s);
    if(s.Screen.Panel is not RecommendPanel panel)throw new InvalidOperationException($"No survey recommendations; {Info(s)}");
    var candidates=panel.Candidates.Select(p=>p.PersonId).ToArray();
    if(candidates.Length!=0)throw new InvalidOperationException($"Unexpected ready surveyor: {string.Join(',',candidates)}");
    Send(s,new PanelOp(PanelOpKind.Cancel)); Drain(s);
    if(assign)
    {
        Send(s,new DeckOp(DeckOpKind.Unassigned)); Drain(s);
        if(s.Screen.Panel is not PersonSelectPanel people || !people.People.Any(c=>c.PersonId==32))
            throw new InvalidOperationException("E37 recruit missing from unassigned roster");
        Send(s,new PanelOp(PanelOpKind.Pick,32)); Drain(s);
        Send(s,new DeckOp(DeckOpKind.Slot,7)); Drain(s);
        if(!s.DialogLog.Any(d=>d.MsgId==94))
            throw new InvalidOperationException("Expected insufficient ability message for recruit 32");
        Send(s,new DeckOp(DeckOpKind.Leave)); Drain(s); // Return held recruit before leaving.
    }
    Send(s,new DeckOp(DeckOpKind.Leave)); Drain(s);
    if(w.FlagshipCabinPersonIds[7]!=236||w.FlagshipCabinPersonIds[14]!=5||w.WorldTick!=before||player.TreasuryGold!=170000)
        throw new InvalidOperationException($"Survey assignment control mismatch: {Info(s)}");
    Console.WriteLine($"Basra E37: time {before}, gold {player.TreasuryGold}, four recruits; survey threshold {panel.Threshold}; first abilities {string.Join(',',new[]{32,33,34,35}.Select(id=>new RuleBook(new RuleContext(w,data.Texts,null!,GameOptions.Original)).Deck.AbilityIn(id,3)))}; assign attempt {assign}, slot7={w.FlagshipCabinPersonIds[7]}.");
}
foreach(var (flag,tavern) in new[]{(false,true),(true,false),(true,true)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=25;
    w.Towns[25].TownFlags|=2; w.CurrentFacilityId=13;
    if(flag)w.EventFlags[0]|=16;
    var s=Start(w,true,253,254);
    if(tavern)
    {
        Enter(s,4);
        if(s.Pending.Screen!=ScreenId.TownSceneView) {Send(s,new LeaveFacility());Drain(s);}
    }
    Enter(s,9);
    bool expected=flag&&tavern;
    if(expected)
    {
        foreach(var phrase in new[]{"三個全都明白","2","8","34"}) Pick(s,phrase);
    }
    bool joined=w.Persons[37].ForceId==w.PlayerForceId, reward=(w.Items[175].Flags&4)!=0, ruin=(w.RuinStates[9]&1)!=0;
    if(s.PlayedEvents.Contains(253)!=expected||s.PlayedEvents.Contains(254)!=expected||joined!=expected||reward!=expected||!ruin)
        throw new InvalidOperationException($"Alexandria flag={flag}, tavern={tavern}, person={joined}, item={reward}, ruin={ruin}; {Info(s)}");
    Console.WriteLine($"Alexandria flag4={flag}, tavern={tavern}: E253/E254, recruit37 and item175={expected}; ruin9={ruin}.");
}
GameSession Start(World w,bool resume,params int[] open)
{
    var e=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>!open.Contains(i)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,e,resumeFromSave:resume);
    Drain(s); return s;
}
static void Pick(GameSession s,string word)
{
    var options=s.Pending.MenuOptions??Array.Empty<Uw4.Core.Prompts.MenuChoice>();
    var found=options.Where(x=>x.Enabled&&x.Text.Normalize(NormalizationForm.FormKC).Contains(word,StringComparison.Ordinal)).ToArray();
    if(s.Pending.Screen!=ScreenId.EventChoiceMenu||found.Length!=1)throw new InvalidOperationException($"Expected choice '{word}' among {string.Join('|',options.Select(x=>x.Text))}; {Info(s)}");
    Send(s,new ChooseMenuItem(found[0].Index));Drain(s);
}
static string Info(GameSession s)=>$"screen={s.Pending.Screen}, kind={s.Pending.Kind}, events={string.Join(',',s.PlayedEvents)}";
static void Enter(GameSession s,int id){Send(s,new EnterFacility(id));Drain(s);}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {Info(s)}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<600;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog)return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
