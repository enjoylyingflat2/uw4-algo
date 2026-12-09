using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data = BotSession.GameData.Load(args[0]);
var s = GameSession.StartAtTitle(data.Texts, GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library);
void Require(bool ok,string what){if(!ok)throw new InvalidOperationException($"{what}: {s.Pending.Kind}/{s.Pending.Screen} {s.Pending.MsgId} {s.Pending.Text}; time={s.World.WorldTick}");}
void Send(PlayerAction a){var r=s.Submit(a);Require(r.Accepted,$"{a} rejected: {r.Reason}");}
void Drain(bool opening=false){
 for(int i=0;i<500;i++){
   if(s.Pending.Kind==PendingKind.EventDialog){
     Send(new AdvanceDialog());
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
var initialShares=initial.TopForces.Select(x=>(x.ForceId,x.SharePercent)).ToArray();
Require(s.World.WorldTick==0&&initial.Month==1&&initial.Day==1&&initial.TreasuryGold==170000&&
        initialShares.Single(x=>x.ForceId==s.World.PlayerForceId).SharePercent==65&&initial.TrendCommodities.Count==0&&
        (s.World.ProtagonistFlags&3)==0,"true opening t0, 65% shares, no current trend nor letters");
Send(new EnterFacility(1));Drain();
if(s.Pending.Screen==ScreenId.EventChoiceMenu)Console.WriteLine("Trade intro: "+string.Join("|",s.Pending.MenuOptions!.Select(x=>x.Text))+" prior: "+string.Join("|",s.DialogLog.TakeLast(6).Select(x=>x.Text)));
if(s.Pending.Screen==ScreenId.EventChoiceMenu){var skip=s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text=="不問");Send(new ChooseMenuItem(skip.Index));Drain();}
Require(s.Pending.Screen==ScreenId.TradeMenu,"public Basra trade house");
Console.WriteLine("Public trade menu: "+string.Join("|",s.Pending.MenuOptions!.Select(x=>x.Text)));
Send(new SelectTradeMenu(1));Drain();
Require(s.Pending.Kind==PendingKind.Amount,"commercial investment quote");
long step=s.Pending.Step,max=s.Pending.MaxAmount;
var cost=15*step;
Require(step==1750&&max==35000&&cost==26250,"exact public quote and calculation");
Console.WriteLine($"Public commercial investment unit {step}, maximum {max}; calculated 15 share points cost {cost}; not transacted.");
Send(new CommercialInvest(0));Drain();
Send(new SelectTradeMenu(3));Drain();
var after=s.Screen.TownInfo!;
Console.WriteLine($"Public Basra current trend count: {after.TrendCommodities.Count}; share remains {after.TopForces.Single(x=>x.ForceId==s.World.PlayerForceId).SharePercent}%.");
Require(s.World.WorldTick==0&&after.TreasuryGold==initial.TreasuryGold&&after.TownId==38&&after.TrendCommodities.Count==0&&after.TopForces.Select(x=>(x.ForceId,x.SharePercent)).SequenceEqual(initialShares)&&(s.World.ProtagonistFlags&3)==0,"no payment, no passage of time, no ownership or letter");
Console.WriteLine("PASS real title-to-Basra no-spend feasibility quote; did not acquire the letter.");
