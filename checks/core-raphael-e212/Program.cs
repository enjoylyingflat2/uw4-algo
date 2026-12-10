using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(var (cash,pick) in new (uint,int)[]{(9999,2),(10000,2),(10000,0)}){
 var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_0.json"));
 var f=w.Fleets[w.PlayerFleetId];f.CurrentTownId=42;f.NavigationFlags&=unchecked((byte)~8);
 w.Towns[42].TownFlags|=2;w.CurrentFacilityId=13;
 w.Persons[24].ForceId=w.PlayerForceId;
 var force=w.Forces[w.PlayerForceId];force.TreasuryGold=cash;
 if(w.Fleets.Where((fl,n)=>n!=w.PlayerFleetId).Any(fl=>fl.CommanderPersonId==24&&(fl.NavigationFlags&1)==0))throw new Exception("member commands another fleet");
 var records=Enumerable.Range(1,400).Where(i=>i!=212).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
 var t=w.WorldTick;
 var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
 bool Held()=>(w.Items[140].Flags&4)!=0;
 void Check(bool ok,string name){if(!ok)throw new Exception($"{name}: {s.Pending.Kind}/{s.Pending.Screen} msg {s.Pending.MsgId}");}
 void Drain(){for(int i=0;i<1000&&s.Pending.Kind==PendingKind.EventDialog;i++)Check(s.Submit(new AdvanceDialog()).Accepted,"advance");}
 void Do(PlayerAction a){var result=s.Submit(a);Check(result.Accepted,$"{a} {result.Reason}");Drain();}
 Check(!Held(),"preexisting");
 Do(new EnterFacility(0));
 bool triggered=s.PlayedEvents.Contains(212);
 if(triggered){
  Console.WriteLine($"choices: {string.Join(" | ",s.Pending.MenuOptions!.Select(i=>$"{i.Index}:{i.Text}"))}");
  Check(!Held()&&force.TreasuryGold==cash,"reward or payment before confirmation");
  Do(new ChooseMenuItem(pick));
 }
 Console.WriteLine($"public Calicut plaza #42 E212={triggered}; start {cash} choice {(triggered?pick:-1)}; #140={Held()} cash {force.TreasuryGold}; ticks {t}->{w.WorldTick}; screen {s.Pending.Screen}");
 uint expected=pick==0?1500:cash;
 Check(triggered==(cash>=10000)&&Held()==triggered&&force.TreasuryGold==expected&&w.WorldTick==t,"E212 condition / resource delta");
}
