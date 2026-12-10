using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(bool gift in new[]{false,true}){
 var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_0.json"));
 var f=w.Fleets[w.PlayerFleetId];f.CurrentTownId=47;f.NavigationFlags&=unchecked((byte)~8);
 w.Towns[47].TownFlags|=2;w.CurrentFacilityId=13;
 if(gift)w.Items[140].Flags|=4;
 var records=Enumerable.Range(1,400).Where(i=>i!=305&&i!=118&&i!=307).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
 var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
 bool Held(int i)=>(w.Items[i].Flags&4)!=0;
 bool Open()=> (w.Towns[47].FacilityBitmask&(1<<11))!=0;
 int Mark()=>w.Persons[227].TalkMark;
 var force=w.Forces[w.PlayerForceId];uint time=w.WorldTick,gold=force.TreasuryGold;
 void Check(bool ok,string name){if(!ok)throw new Exception($"{name}: {s.Pending.Kind}/{s.Pending.Screen} msg {s.Pending.MsgId}, Mark={Mark()}, Open={Open()}");}
 void Drain(){for(int i=0;i<1000&&s.Pending.Kind==PendingKind.EventDialog;i++)Check(s.Submit(new AdvanceDialog()).Accepted,"advance");}
 void Do(PlayerAction a){var result=s.Submit(a);Check(result.Accepted,$"{a} {result.Reason}");Drain();}
 void Yes(int msg){Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==msg,"confirm"+msg);Check(s.AnswerYesNo(true).Accepted,"yes");Drain();}
 Check(!Open()&&Mark()==0&&(w.RuinStates[14]&1)==0&&!Held(151)&&!Held(178),"natural initial gate bits");
 Do(new EnterFacility(4));Do(new SelectTavernMenu(0));Yes(64);
 Check(Mark()==1,"first drink introduced");
 Console.WriteLine($"gift={gift} first drink cash={force.TreasuryGold} time={w.WorldTick}");
 Do(new SelectTavernMenu(0));Yes(64);
 if(gift)Yes(991);
 Check(Mark()==(gift?2:1)&&!Held(140)&&!Open(),"gift accepted or absent; gate not yet opened");
 Do(new SelectTavernMenu(4));Do(new EnterFacility(4));
 Check(Open()==gift&&s.PlayedEvents.Contains(305)==gift,"E305 entry");
 if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
 var gate=s.Submit(new EnterFacility(11));Drain();
 Check(gate.Accepted==gift&&!Held(178)&&!Held(152)&&((w.RuinStates[14]&1)!=0)==gift,"public ruin only");
 Console.WriteLine($"gift={gift}; E305={s.PlayedEvents.Contains(305)} sign={Open()} gate action={gate.Accepted} reason={gate.Reason}; ruin14={(w.RuinStates[14]&1)!=0}; #178={Held(178)} #152={Held(152)}; E118={s.PlayedEvents.Contains(118)} t{time}->{w.WorldTick}; cash {gold}->{force.TreasuryGold}.");
}
