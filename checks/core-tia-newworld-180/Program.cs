using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(bool complete in new[]{false,true}){
 var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json")); var own=w.Fleets[w.PlayerFleetId];
 const byte town=67; own.CurrentTownId=town;own.NavigationFlags&=247;w.CurrentFacilityId=13;w.Towns[town].TownFlags|=2;
 w.RuinStates[21]|=1; w.Items[187].Flags|=4;
 var capital=w.Forces[19].CapitalTownId;
 var snap=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=147).ToDictionary(i=>i,i=>new EventRecordState{Locked=true,Completed=i==116||i==145||i==146&&complete}));
 var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,snap,new MemorySystemSettingsStore(),resumeFromSave:true);
 void Send(PlayerAction a){var r=s.Submit(a);if(!r.Accepted)throw new Exception($"{a} rejected {r.Reason} {s.Pending.Screen}");}
 void Drain(){while(s.Pending.Kind==PendingKind.EventDialog)Send(new AdvanceDialog());}
 Drain();
 if(s.Pending.Screen!=ScreenId.TownSceneView||own.CurrentTownId!=town||w.Forces[w.PlayerForceId].OverlordForceId!=19||capital>=98||w.Forces[19].OverlordForceId!=26||!s.EventRecordState(116).Completed||s.EventRecordState(146).Completed!=complete||(w.Items[180].Flags&4)!=0)
    throw new Exception("Wrong isolated public gate prerequisites");
 var ticks=w.WorldTick;var cash=w.Forces[w.PlayerForceId].TreasuryGold;
 Send(new EnterFacility(11));Drain();
 Console.WriteLine($"E146 {complete}; played {string.Join(',',s.PlayedEvents)}, screen {s.Pending.Kind}/{s.Pending.Screen}; question {s.Pending.Text}; choices {string.Join(";",s.Pending.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}")??Array.Empty<string>())} #180 {((w.Items[180].Flags&4)!=0)}, #187 {((w.Items[187].Flags&4)!=0)}; t {ticks}->{w.WorldTick}, cash {cash}->{w.Forces[w.PlayerForceId].TreasuryGold}, #19 capital {capital}->{w.Forces[19].CapitalTownId} and player overlord {w.Forces[w.PlayerForceId].OverlordForceId}");
 if(w.WorldTick!=ticks||w.Forces[w.PlayerForceId].TreasuryGold!=cash||s.PlayedEvents.Contains(147)!=complete||((w.Items[180].Flags&4)!=0)!=complete||(w.Items[187].Flags&4)==0||w.Forces[w.PlayerForceId].OverlordForceId!=19||w.Forces[19].CapitalTownId!=capital||w.Forces[19].OverlordForceId!=26||(w.Items[198].Flags&4)!=0)
    throw new Exception("Difference was not limited to expected material gate with politics preserved.");
}
{
    // Independent fixed starting Caracas after ONLY the E128 port-activation effect, not a live E128 playthrough.
    const int town=96;
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json"));
    var f=w.Fleets[w.PlayerFleetId];
    f.CurrentTownId=town; f.NavigationFlags&=247;w.CurrentFacilityId=13;
    w.Towns[town].TownFlags|=3;
    w.Items[187].Flags|=4;
    var snap=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i is not (145 or 146)).ToDictionary(i=>i,i=>new EventRecordState{Locked=true,Completed=i==116}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,snap,new MemorySystemSettingsStore(),resumeFromSave:true);
    while(s.Pending.Kind==PendingKind.EventDialog)if(!s.Submit(new AdvanceDialog()).Accepted)throw new Exception("Inactive dialogue.");
    var card=s.Screen.TownInfo??throw new Exception("No public Caracas town card.");
    uint tick=w.WorldTick,gold=w.Forces[w.PlayerForceId].TreasuryGold;
    if(card.TownId!=town||card.EconomyDev!=200||card.MilitaryDev!=200||card.FacilityOpen[4])throw new Exception("Wrong unopened-tavern case.");
    var attempt=s.Submit(new EnterFacility(4));
    if(attempt.Accepted||s.PlayedEvents.Any()||w.WorldTick!=tick||w.Forces[w.PlayerForceId].TreasuryGold!=gold)
        throw new Exception("The port activation alone unexpectedly opened a new event or action.");
    Console.WriteLine($"Caracas active but no public tavern at 200/200: {attempt.Reason}. No E145/E146 or elapsed day.");
}
