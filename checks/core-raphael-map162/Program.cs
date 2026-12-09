using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var d=BotSession.GameData.Load(args[0]);
foreach(int port in new[]{2,0}){
 var w=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_0.json"));
 w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)port;
 w.CurrentFacilityId=13; w.Towns[port].TownFlags|=2;
 uint cash=w.Forces[w.PlayerForceId].TreasuryGold;
 var st=new EventStateSnapshot(Enumerable.Range(1,400).Where(e=>e!=298).ToDictionary(e=>e,_=>new EventRecordState{Locked=true}));
 var s=GameSession.StartGame(w,d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library,st,resumeFromSave:true);
 Drain(s); Send(s,new EnterFacility(5));Drain(s);Send(s,new SelectGuildMenu(0));Drain(s);
 if(w.Towns[port].ForceShares.Any(x=>x.ForceId==w.PlayerForceId&&x.SharePercent>0)||(w.Items[162].Flags&4)!=0)
   throw new Exception("Fixed stock scenario must begin with no share and no map");
 bool stocked=s.Pending.ItemIds?.Contains(162)==true;
 if(port==2&&!stocked)throw new Exception("Amsterdam stock missing");
 if(port==0&&stocked)throw new Exception("Unexpected London stock");
 Console.WriteLine($"town {port}, stocked {stocked}, E298 {s.PlayedEvents.Contains(298)}, screen {s.Pending.Screen}, stock count {s.Pending.ItemIds?.Count()}");
 if(stocked){
   Send(s,new SelectItemSlot(162));Drain(s);Send(s,new ConfirmItemInfo());Drain(s);
   Console.WriteLine($"quote {s.Pending.Text}");
   if(!s.AnswerYesNo(true).Accepted)throw new Exception("Purchase unavailable");
   Drain(s);
   Console.WriteLine($"own {(w.Items[162].Flags&4)!=0}, paid {cash-w.Forces[w.PlayerForceId].TreasuryGold}, tick {w.WorldTick}");
   if((w.Items[162].Flags&4)==0||cash-w.Forces[w.PlayerForceId].TreasuryGold!=500||w.WorldTick!=0||s.PlayedEvents.Contains(298)) throw new Exception("Purchase witness changed");
 }
}
// Fixed already-docked copies; E297 is deliberately isolated/pre-marked, never played here.
foreach(bool prior in new[]{false,true})
foreach(bool held in new[]{false,true}){
 var w=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_0.json"));
 w.Fleets[w.PlayerFleetId].CurrentTownId=0; w.CurrentFacilityId=13; w.Towns[0].TownFlags|=2;
 if(held)w.Items[162].Flags|=4;
 var records=Enumerable.Range(1,400).Where(e=>e!=298).ToDictionary(e=>e,_=>new EventRecordState{Locked=true});
 if(prior) records[297]=new EventRecordState{Completed=true,Locked=true};
 var s=GameSession.StartGame(w,d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library,new EventStateSnapshot(records),resumeFromSave:true);
 Drain(s);
 bool initialGate=(w.Towns[0].FacilityBitmask&(1u<<11))!=0;
 if(initialGate||s.PlayedEvents.Contains(298))throw new Exception("London baseline gate or E298 already set");
 Send(s,new EnterFacility(5));Drain(s);
 bool played=s.PlayedEvents.Contains(298), enabled=(w.Towns[0].FacilityBitmask&(1u<<11))!=0;
 Console.WriteLine($"London E297 fixture={prior}, held162={held}, E298={played}, gate enabled={enabled}, screen={s.Pending.Screen}, last={string.Join(" | ",s.DialogLog.TakeLast(4).Select(l=>l.Text))}");
 if(s.Pending.Screen==ScreenId.GuildMenu){Send(s,new SelectGuildMenu(5));Drain(s);}
 var result=s.Submit(new EnterFacility(11));Drain(s);
 Console.WriteLine($"London E297 fixture={prior}, held162={held}, gate accepted={result.Accepted}, ruin0={w.RuinStates[0]}, reason={result.Reason}, screen={s.Pending.Screen}");
 if(played!=prior||enabled!=prior||result.Accepted!=prior||(w.RuinStates[0]&1)!=(prior?1:0))throw new Exception("Unexpected E298, gate, or ruin discovery result");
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
