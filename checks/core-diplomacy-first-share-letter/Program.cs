using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(bool recommend in new[]{false,true})
{
    const int town=13, incumbent=4, palace=6;
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    int player=w.PlayerForceId;
    if(!w.TownStatics[town].IsMajorPort||w.Forces[incumbent].CapitalTownId==town)throw new InvalidOperationException("The fixed port cannot be the incumbent's capital.");
    w.Fleets[w.PlayerFleetId].CurrentTownId=town;
    w.CurrentFacilityId=13;
    w.Towns[town].TownFlags|=2;
    for(int i=0;i<w.Towns[town].ForceShares.Length;i++)
    {
        w.Towns[town].ForceShares[i].ForceId=(byte)(i==0?incumbent:26);
        w.Towns[town].ForceShares[i].SharePercent=(byte)(i==0?100:0);
    }
    w.ProtagonistFlags=(w.ProtagonistFlags&~3u)|(recommend?2u:1u);
    var scene=new EventStateSnapshot(Enumerable.Range(1,399).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,scene,resumeFromSave:true);
    void Check(bool ok,string reason){if(!ok)throw new InvalidOperationException($"{reason}: {s.Pending.Kind}/{s.Pending.Screen}, {s.Pending.Text} t{w.WorldTick}");}
    void Send(PlayerAction a){var r=s.Submit(a);Check(r.Accepted,$"{a}: {r.Reason}");}
    void Drain(){for(int i=0;i<300&&s.Pending.Kind==PendingKind.EventDialog;i++) Send(new AdvanceDialog());}
    int Share(int f)=>s.Screen.TownInfo?.TopForces.Where(q=>q.ForceId==f).Sum(q=>q.SharePercent)??-1;
    Drain();
    var before=s.Screen.TownInfo;
    Check(before?.TownId==town&&before.FacilityOpen[palace]&&Share(incumbent)==100&&Share(player)==0,"legal public initial palace and monopoly");
    uint tick=w.WorldTick,gold=before!.TreasuryGold;
    byte relation=w.Forces[player].DiplomaticStates[incumbent], inverse=w.Forces[incumbent].DiplomaticStates[player];
    int events=s.PlayedEvents.Count;
    Check(relation!=2&&inverse!=2,"neither side at war before entering palace");
    Send(new EnterFacility(palace));Drain();
    Check(s.Pending.Screen==ScreenId.PalaceMenu,"public palace");
    string label=recommend?"使用推薦信":"使用介紹信";
    var choice=s.Pending.MenuOptions?.SingleOrDefault(o=>o.Enabled&&o.Text==label);
    Check(choice is not null,"disjoint public letter option");
    int d=s.DialogLog.Count;
    Send(new ChooseMenuItem(choice!.Index));Drain();
    Check(s.Pending.Screen==ScreenId.PalaceMenu,"letter action finished");
    bool keeps=s.Pending.MenuOptions?.Any(x=>x.Enabled&&x.Text==label)==true;
    var lines=s.DialogLog.Skip(d).ToArray();
    var exit=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Text.StartsWith("離開",StringComparison.Ordinal));
    Check(exit is not null,"public exit");
    Send(new ChooseMenuItem(exit!.Index));Drain();
    Check(w.WorldTick-tick==(recommend?48u:0u)&&keeps!=recommend&&
         Share(player)==(recommend?1:0)&&Share(incumbent)==(recommend?99:100)&&s.Screen.TownInfo?.TreasuryGold==gold&&
         (w.ProtagonistFlags&3)==(recommend?0u:1u)&&w.Fleets[w.PlayerFleetId].CurrentTownId==town&&
         s.Pending.Screen==ScreenId.TownSceneView&&s.PlayedEvents.Count==events&&
         w.Forces[player].DiplomaticStates[incumbent]==relation&&w.Forces[incumbent].DiplomaticStates[player]==inverse&&
         (recommend?lines.Any(x=>x.MsgId==1371):lines.Any(x=>x.MsgId==1369)),
         "expected net first share, elapsed day, useful refusal or award, and letter consumption");
    Console.WriteLine($"PASS fixed same starting dock {town}: {label}, shares incumbent/player 100/0 -> {Share(incumbent)}/{Share(player)}, +{w.WorldTick-tick} ticks, gold {gold}->{s.Screen.TownInfo!.TreasuryGold}, public letter remains {keeps}, diplomatic state unchanged {relation}/{inverse}; {string.Join(" | ",lines.Select(x=>x.Text))}");
}
