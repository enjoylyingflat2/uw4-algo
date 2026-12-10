using System.Text;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
// Explicit stationary controls, never whole campaign or a claim that the ship sailed between ports.
Run(38,225,224,false,true,false,0,Array.Empty<string>());
Run(38,225,224,false,false,false,0,Array.Empty<string>());
Run(42,226,225,true,true,false,0,new[]{"不知道"});
Run(42,226,225,false,true,false,0,Array.Empty<string>());
Run(42,226,225,true,false,false,0,Array.Empty<string>());
Run(38,228,226,true,true,true,0,new[]{"自己做","20","29","53","85","98"});
Run(38,228,226,true,true,true,100000,new[]{"拜託謝爾"});
Run(38,228,226,true,false,false,0,Array.Empty<string>(),e225:true);
Run(38,228,226,false,false,false,0,Array.Empty<string>(),e225:true);
Run(38,228,226,false,true,true,0,new[]{"20","29","53","85","98"},e225:true);
Run(38,228,226,true,true,true,0,new[]{"自己做","20","29","53","85","98"},e225:true);

void Run(int town,int eventNum,int prior,bool with37,bool priorDone,bool givesItem,int pay,string[] answers,bool e225=false)
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)town;
    w.Towns[town].TownFlags|=2;
    w.CurrentFacilityId=13;
    if(with37)w.Persons[37].ForceId=w.PlayerForceId; // One-variable test of a previously earned companion.
    var f=w.Forces[w.PlayerForceId];
    f.TreasuryGold=(uint)(pay==0?60000:140000); // Budget fixture, not proceeds from actual play.
    var initial=f.TreasuryGold;
    uint tick=w.WorldTick;
    bool merge=eventNum==228&&pay==0&&givesItem;
    if(merge)w.Items[184].Flags|=4; // Explicit companion material fixture, earned separately during real sailing.
    var state=Enumerable.Range(1,400).Where(i=>i!=eventNum&&(!merge||i!=258)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    if(e225)state[225]=new EventRecordState{Locked=true,Completed=true};
    if(priorDone)state[prior]=new EventRecordState{Locked=true,Completed=true};
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(state),resumeFromSave:true);
    Drain(s);
    Send(s,new EnterFacility(11)); Drain(s);
    foreach(var answer in answers)
    {
        var options=s.Pending.MenuOptions?.Where(x=>x.Enabled&&x.Text.Normalize(NormalizationForm.FormKC).Trim()==answer).ToArray();
        if(s.Pending.Screen!=ScreenId.EventChoiceMenu||options?.Length!=1) throw new InvalidOperationException($"Missing exact answer {answer}; {s.Pending.Screen}, choices {string.Join('|',s.Pending.MenuOptions?.Select(q=>q.Text)??Array.Empty<string>())}");
        Send(s,new ChooseMenuItem(options[0].Index)); Drain(s);
    }
    bool expect=priorDone&&(eventNum!=226||with37);
    if(s.PlayedEvents.Contains(eventNum)!=expect||w.WorldTick!=tick||initial-f.TreasuryGold!=pay||((w.Items[177].Flags&4)!=0)!=givesItem)
        throw new InvalidOperationException($"E{eventNum} expected {expect}, got {s.PlayedEvents.Contains(eventNum)}; state {s.Pending.Screen}; expense {(long)initial-f.TreasuryGold}, item {(w.Items[177].Flags&4)!=0}");
    Console.WriteLine($"E{eventNum}: prior E{prior}={priorDone}, person37={with37}, extra staged E225={e225}, played={expect}, cost={pay}, time=0, item177={givesItem}.");
    if(merge)
    {
        Send(s,new EnterFacility(3)); Drain(s);
        if(!s.PlayedEvents.Contains(258)||(w.Items[158].Flags&4)==0||(w.Items[177].Flags&4)!=0||(w.Items[184].Flags&4)!=0||(w.Items[195].Flags&4)!=0)
            throw new InvalidOperationException("Expected map only after public pier, not a sea proof");
        Console.WriteLine("Public E258 on the same positive stationary test combines both halves into map #158; proof #195 not awarded.");
    }
}
static void Drain(GameSession s)
{
    for(int i=0;i<600 && s.Pending.Kind==PendingKind.EventDialog;i++) Send(s,new AdvanceDialog());
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
}
