using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var (hero,ev,town,first,second,map,proof,addSecond,expected) in new[]{
        (0,144,0,174,181,155,148,true,true),
        (1,140,0,174,181,155,148,true,true),
        (0,144,0,174,181,155,148,false,false),
        (1,140,0,174,181,155,148,false,false)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,$"newgame_{hero}.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)town; // Stationary tests, not real campaign arrivals.
    w.Towns[town].TownFlags|=2;
    w.CurrentFacilityId=13;
    w.Items[first].Flags|=4; // Isolate merge rules, not proof that source material was won.
    if(addSecond)w.Items[second].Flags|=4;
    var state=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=ev).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,state,resumeFromSave:true);
    Drain(s);
    Send(s,new EnterFacility(3));Drain(s);
    if(s.PlayedEvents.Contains(ev)!=expected||Owned(map)!=expected||Owned(first)==expected||
       Owned(second)!=(addSecond&&!expected)||Owned(proof))
        throw new InvalidOperationException($"Map merge E{ev} not as expected: on={expected}; got {s.PlayedEvents.Contains(ev)}.");
    Console.WriteLine($"E{ev} fixed town #{town} with second piece {addSecond}: map #{map} produced={expected}; no proof #{proof}.");
    if(!expected)continue;
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)
    {
        if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Could not leave supplies unchanged");
        Drain(s);
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){s.AnswerYesNo(false);Drain(s);}
    }
    if(s.Pending.Screen==ScreenId.PierMenu){Send(s,new SelectPierMenu(3));Drain(s);}
    Send(s,new OpenInfo());Drain(s);
    Send(s,new ChooseMenuItem(5));Drain(s);
    Send(s,new PanelOp(PanelOpKind.Tab,5));Drain(s);
    Send(s,new PanelOp(PanelOpKind.Pick,map));Drain(s);
    if(s.Screen.Panel is not ItemDetailPanel detail||!detail.CanUse||detail.Item.ItemId!=map)
        throw new InvalidOperationException($"Map #{map} detail absent or use not visible");
    int messageCount=s.DialogLog.Count;
    uint tick=w.WorldTick, cash=w.Forces[w.PlayerForceId].TreasuryGold;
    Send(s,new PanelOp(PanelOpKind.UseItem));Drain(s);
    var lines=s.DialogLog.Skip(messageCount).Select(l=>l.MsgId).ToArray();
    if(!lines.SequenceEqual(new int?[]{2518})||s.Screen.Panel is not ItemDetailPanel after||after.Item.ItemId!=map||!Owned(map)||Owned(proof)||tick!=w.WorldTick||cash!=w.Forces[w.PlayerForceId].TreasuryGold)
        throw new InvalidOperationException($"Map #{map} no-new-view control differs: {s.Pending.Screen}, lines {string.Join(',',lines)}");
    Console.WriteLine($"Map #{map} public detail Use returns to the same item detail, no map view; messages {string.Join(',',lines)}, no cost/day and not consumed.");
    int usageStart=s.DialogLog.Count;
    Send(s,new PanelOp(PanelOpKind.ItemUsage));Drain(s);
    var usage=s.DialogLog.Skip(usageStart).ToArray();
    if(!usage.Select(l=>l.MsgId).SequenceEqual(new int?[]{3877}) ||
       s.Screen.Panel is not ItemDetailPanel usageDetail||usageDetail.Item.ItemId!=map||
       !Owned(map)||Owned(proof)||tick!=w.WorldTick||cash!=w.Forces[w.PlayerForceId].TreasuryGold)
        throw new InvalidOperationException("The map icon did not preserve its public detail/legend behavior.");
    Console.WriteLine($"Icon legend only: {string.Join(" | ",usage.Select(l=>l.DisplayText??l.Text))}");


    bool Owned(int item)=>(w.Items[item].Flags&4)!=0;
}
static void Drain(GameSession s)
{
    int i=0;
    for(;i<600&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(s,new AdvanceDialog());
    if(i==600)throw new InvalidOperationException("Too many dialogs");
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}");
}
