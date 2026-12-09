using Uw4.Core;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var d=BotSession.GameData.Load(args[0]);
var stock=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_6.json"));
int Share(Uw4.Data.World w,int t)=>w.Towns[t].ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>(int)x.SharePercent);
if(stock.Forces[21].TreasuryGold!=50000||Share(stock,67)!=0||Share(stock,68)!=0)throw new Exception("Unexpected stock baseline");
var s=GameSession.StartAtTitle(d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library);
void Check(bool x,string note) { if(!x)throw new Exception($"{note}; {s.Pending.Kind}/{s.Pending.Screen}/{s.Pending.MsgId} {s.Pending.Text}; tick {s.World.WorldTick}; events {string.Join(',',s.PlayedEvents)}; last {string.Join(" | ",s.DialogLog.TakeLast(3).Select(x=>x.Text))}"); }
void Do(PlayerAction a){var r=s.Submit(a);Check(r.Accepted,r.Reason??a.ToString()!);}
void Drain(){for(int i=0;i<950&&s.Pending.Kind==PendingKind.EventDialog;i++)Do(new AdvanceDialog());}
Do(new ChooseMenuItem(1));
Do(new ChooseMenuItem(6));
Do(new ChooseMenuItem(0));
Drain();
var w=s.World;var pf=w.Forces[w.PlayerForceId];
Console.WriteLine($"Stock #6 funds={stock.Forces[21].TreasuryGold} shares #67/#68={Share(stock,67)}/{Share(stock,68)}");
Console.WriteLine($"Title opening hero={w.ProtagonistId}, events={string.Join(',',s.PlayedEvents)}, flags0={w.EventFlags[0]}, funds={pf.TreasuryGold}, shares #67/#68={Share(w,67)}/{Share(w,68)}, tick={w.WorldTick}, screen={s.Pending.Screen}");
Check(w.ProtagonistId==6&&s.PlayedEvents.Contains(30)&&!s.PlayedEvents.Contains(114)&&pf.TreasuryGold==0&&Share(w,67)==20&&Share(w,68)==20&&(w.EventFlags[0]&1)!=0,"E30 must really run before pier");
Check(s.Pending.Screen==ScreenId.TownSceneView,"normal town after E30");
Do(new EnterFacility(3));Drain();
Console.WriteLine($"First public pier E114={s.PlayedEvents.Contains(114)}, funds={pf.TreasuryGold}, shares #67/#68={Share(w,67)}/{Share(w,68)}, tick={w.WorldTick}, screen={s.Pending.Screen}; last {string.Join(" | ",s.DialogLog.TakeLast(5).Select(x=>x.Text))}");
Check(s.PlayedEvents.Contains(114)&&pf.TreasuryGold==50000&&Share(w,67)==20&&Share(w,68)==20,"E114 restores exactly 50000 on public pier before any spending");
