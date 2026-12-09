using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var mode in new[]{"free","alliance","vassal","eliminated"}){
 var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_2.json"));
 w.Fleets[w.PlayerFleetId].CurrentTownId=15; w.CurrentFacilityId=13;w.Towns[15].TownFlags|=2;
 switch(mode){
   case "alliance": w.Forces[w.PlayerForceId].DiplomaticStates[10]=1; break;
   case "vassal": w.Forces[10].OverlordForceId=w.PlayerForceId; break;
   case "eliminated": w.Forces[10].CapitalTownId=98; break;
 }
 var st=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=47).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
 var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,st,resumeFromSave:true);
 Drain(s); Send(s,new EnterFacility(4));Drain(s);
 Send(s,new SelectTavernMenu(4));Drain(s);
 bool got=(w.Items[175].Flags&4)!=0;
 Console.WriteLine($"{mode}: E47 {s.PlayedEvents.Contains(47)}, #175 {got}, time {w.WorldTick}, cash {w.Forces[w.PlayerForceId].TreasuryGold}; scans {string.Join(';',s.EventScans.Select(x=>$"{x.Kind}/{x.W1}/{x.W2}"))}");
 bool expected=mode is "vassal" or "eliminated";
 if(s.PlayedEvents.Contains(47)!=expected||got!=expected||(w.Items[149].Flags&4)!=0||w.WorldTick!=0||w.Forces[w.PlayerForceId].TreasuryGold!=35000)throw new Exception("E47 fixture changed");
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
