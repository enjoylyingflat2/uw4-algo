using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(var (name,dead,e63) in new[]{("dead after theft",true,true),("live vassal after theft",false,true),("dead without theft",true,false)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_2.json"));
    const byte town=2;
    var fleet=w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId=town;fleet.NavigationFlags&=unchecked((byte)~8);
    w.Towns[town].TownFlags|=2;w.CurrentFacilityId=13;
    w.EventFlags[0]=e63?0x1c400000u:0x10000000u;
    if(dead)w.Forces[4].CapitalTownId=98;
    else w.Forces[4].OverlordForceId=w.PlayerForceId;
    foreach(int i in Enumerable.Range(148,14))w.Items[i].Flags&=unchecked((byte)~4);
    w.Items[181].Flags|=4;
    bool Held(int i)=>(w.Items[i].Flags&4)!=0;
    int[] expected={148,150,152,156,158,160,161};
    uint tick=w.WorldTick,cash=w.Forces[w.PlayerForceId].TreasuryGold;
    var records=Enumerable.Range(1,400).Where(i=>i!=124).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    records[28]=new EventRecordState{Locked=true,Completed=true};
    if(e63)records[63]=new EventRecordState{Locked=true,Completed=true};
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
    void Do(PlayerAction a){var r=s.Submit(a);if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}, {s.Pending.Text}");}
    void Drain(){for(int i=0;i<1200;i++){if(s.Pending.Kind!=PendingKind.EventDialog)return;Do(new AdvanceDialog());}throw new InvalidOperationException("Dialogue bound.");}
    Drain();
    if(s.Pending.Screen!=ScreenId.TownSceneView||s.PlayedEvents.Contains(124))throw new InvalidOperationException("Unexpected town event.");
    Do(new EnterFacility(3));Drain();
    for(int i=0;i<2 && s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId is 54 or 962;i++) {
        if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Unexpected supply response.");
        Drain();
    }
    if(s.Pending.Screen!=ScreenId.PierMenu||s.PlayedEvents.Contains(124))throw new InvalidOperationException($"Unexpected pier state: {s.Pending.Screen} / {s.Pending.Text}");
    Do(new SelectPierMenu(0));Drain();
    if(s.Pending.Screen!=ScreenId.DepartMenu)throw new InvalidOperationException($"Ordinary departure unavailable: {s.Pending.Screen} / {s.Pending.Text}");
    Do(new SelectDepartMenu(0));Drain();
    bool expect=dead&&e63, actual=s.PlayedEvents.Contains(124);
    var items=Enumerable.Range(148,14).Where(Held).ToArray();
    Console.WriteLine($"{name}: E124={actual}; returned=[{string.Join(',',items)}]; flag28={(w.EventFlags[0]&(1u<<28))!=0}; #181={Held(181)}; E70={s.PlayedEvents.Contains(70)}; cash {cash}->{w.Forces[w.PlayerForceId].TreasuryGold}; tick {tick}->{w.WorldTick}; {s.Pending.Screen}; zero SailStep");
    if(actual!=expect||!items.SequenceEqual(expect?expected:Array.Empty<int>())||!Held(181)||(w.EventFlags[0]&(1u<<28))==0||s.PlayedEvents.Contains(70)||w.WorldTick!=tick||w.Forces[w.PlayerForceId].TreasuryGold!=cash||s.Pending.Screen!=ScreenId.OceanSceneView)throw new InvalidOperationException("E124 fixed public departure mismatch.");
}
