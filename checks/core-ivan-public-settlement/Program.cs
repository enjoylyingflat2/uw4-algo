using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data = BotSession.GameData.Load(args[0]);
bool hear = args.Length < 2 || args[1] != "decline";
var s = GameSession.StartAtTitle(data.Texts, GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library);
void Require(bool ok,string what){if(!ok)throw new InvalidOperationException($"{what}: {s.Pending.Kind}/{s.Pending.Screen} {s.Pending.MsgId} {s.Pending.Text}; time={s.World.WorldTick}");}
void Send(PlayerAction a){var r=s.Submit(a);Require(r.Accepted,$"{a} rejected: {r.Reason}");}
void Drain(bool opening=false, bool inn=false){
 for(int i=0;i<500;i++){
   if(s.Pending.Kind==PendingKind.EventDialog){
     if(inn && s.Pending.MsgId!=1388)Console.WriteLine($"Public prompt/dialogue t{s.World.WorldTick}: {s.Pending.MsgId} {s.Pending.Text}");
     Send(new AdvanceDialog());
   }else if(inn&&s.Pending.Kind==PendingKind.YesNo){
     Console.WriteLine($"Public yes/no t{s.World.WorldTick}: {s.Pending.MsgId} {s.Pending.Text}");
     Require(s.AnswerYesNo(s.Pending.MsgId!=99||hear).Accepted,"answer");
   }else if(opening&&s.Pending.Screen==ScreenId.EventChoiceMenu) Send(new ChooseMenuItem(0));
   else return;
 }
 throw new InvalidOperationException("Dialog bound");
}
Send(new ChooseMenuItem(1));Send(new ChooseMenuItem(5));Send(new ChooseMenuItem(0));Drain(opening:true);
var town=s.Screen.TownInfo;
Require(s.World.ProtagonistId==5 && s.Pending.Screen==ScreenId.TownSceneView && town?.TownId==38,"Wooding genuine Basra");
var initial=town!;
Console.WriteLine($"Public opening {initial.DateText}, t{s.World.WorldTick}, {initial.TownName}, gold {initial.TreasuryGoldText}.");
for(int d=1;d<=35;d++){
 var pre=s.Screen.TownInfo!;
 int dialogAtStart=s.DialogLog.Count;
 Send(new EnterFacility(8)); Drain();
 Require(s.Pending.Screen==ScreenId.InnMenu,"inn entry");
 Send(new SelectInnMenu(0)); Drain(inn:true);
 Require(s.Pending.Screen==ScreenId.InnMenu,"one-night completed");
 Send(new SelectInnMenu(2)); Drain();
 var post=s.Screen.TownInfo!;
 Console.WriteLine($"Public date {pre.DateText}->{post.DateText}, t{s.World.WorldTick}: treasury {pre.TreasuryGold}->{post.TreasuryGold}, after known one-gold inn fee delta {(long)post.TreasuryGold-pre.TreasuryGold+1}.");
 if(pre.Month!=post.Month) {
   Require(s.World.WorldTick==1488 && pre.TreasuryGold==169970 && post.TreasuryGold==173846,"exact clock and public treasury at first month end");
   var recent = s.DialogLog.Skip(dialogAtStart).ToArray();
   Require(recent.Count(x=>x.MsgId==99&&x.Answer==hear)==1,"public report asked and answered once");
   var detail = recent.Where(x=>x.MsgId==2594||x.SpeakerPersonId==66).ToArray();
   Require(hear ? detail.Length==1&&detail[0].MsgId==2594&&detail[0].SpeakerPersonId==66&&
        detail[0].Text.Normalize(System.Text.NormalizationForm.FormKC).Contains("3877",StringComparison.Ordinal) :
        detail.Length==0,"Ivan public report must match speaker/ID/gain when heard; no detail when declined");
   foreach(var entry in recent.Where(x=>!string.IsNullOrWhiteSpace(x.Text)))Console.WriteLine($"Public dialogue log: {entry}");
   Console.WriteLine("PASS first month settled +3877 to spendable treasury after the one-gold inn fee, no commands or main-fleet trading.");
   return;
 }
 Require(post.TreasuryGold+1==pre.TreasuryGold,"no net treasury movement before first month close");
}

throw new InvalidOperationException("No first-month public settlement detected after 35 one-night stays.");
