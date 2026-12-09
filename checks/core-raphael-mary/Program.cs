using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var d=BotSession.GameData.Load(args[0]);
foreach(var (port,hasGift) in new[]{(2,false),(0,false),(0,true)}){
 var w=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_0.json"));
 w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)port;
 w.CurrentFacilityId=13;w.Towns[port].TownFlags|=2;
 w.EventFlags[0]|=16; // Independent post-E50 fixture, not a replay of the trip.
 if(hasGift)w.Items[128].Flags|=4;
 var s=GameSession.StartGame(w,d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library,
 new EventStateSnapshot(Enumerable.Range(1,400).ToDictionary(i=>i,_=>new EventRecordState{Locked=true})),resumeFromSave:true);
 Drain(s); uint gold=w.Forces[w.PlayerForceId].TreasuryGold;
 bool Owned()=>(w.Items[128].Flags&4)!=0;
 void Yes(){if(!s.AnswerYesNo(true).Accepted)throw new Exception("expected Yes "+s.Pending.Screen);Drain(s);}
 if(port==2){
   Send(s,new EnterFacility(5));Drain(s);Send(s,new SelectGuildMenu(0));Drain(s);
   if(s.Pending.ItemIds?.Contains(128)!=true)throw new Exception("Item not stocked");
   Send(s,new SelectItemSlot(128));Drain(s);Send(s,new ConfirmItemInfo());Drain(s);Yes();
   if(!Owned()||gold-w.Forces[w.PlayerForceId].TreasuryGold!=1500||w.WorldTick!=0)throw new Exception("Expected 1500 purchase");
   Console.WriteLine("Amsterdam #128 bought for 1500 at tick 0");
 }else{
   if(w.Persons[215].TalkMark!=0)throw new Exception("Already acquainted");
   Send(s,new EnterFacility(4));Drain(s);
   bool offered=false;
   for(int j=0;j<2;j++){
     Send(s,new SelectTavernMenu(0));Drain(s);
     if(s.Pending.MsgId!=64)throw new Exception($"Drink prompt wanted: {s.Pending.MsgId} {s.Pending.Text}");Yes();
     if(s.Pending.MsgId==991){offered=true;Yes();}
     Console.WriteLine($"Drink {j+1} hasGift {hasGift}: mark {w.Persons[215].TalkMark}, offer {offered}, item remains {Owned()}, cost {gold-w.Forces[w.PlayerForceId].TreasuryGold}, tick {w.WorldTick}");
   }
   if(offered!=hasGift||Owned()||w.Persons[215].TalkMark!=(hasGift?2:1)||w.WorldTick!=0)throw new Exception("Unexpected gifting result");
 }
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
