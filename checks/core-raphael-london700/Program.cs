using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var d=BotSession.GameData.Load(args[0]);
foreach(var (score, flag, want) in new[]{(699,true,false),(700,true,true),(700,false,false)})
{
 var w=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_0.json"));
 w.Fleets[w.PlayerFleetId].CurrentTownId=0;
 w.CurrentFacilityId=13; w.Towns[0].TownFlags|=2;
 w.Forces[w.PlayerForceId].SeaAreaInfluence[0]=(ushort)score;
 w.Persons[215].TalkMark=2; // Held constant: separate fixed prior acquaintance, not a played campaign.
 if(flag)w.EventFlags[0]|=1u<<4; else w.EventFlags[0]&=~(1u<<4);
 var records=Enumerable.Range(1,400).Where(n=>n is not (297 or 298)).ToDictionary(e=>e,_=>new EventRecordState{Locked=true});
 var s=GameSession.StartGame(w,d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library,new EventStateSnapshot(records),resumeFromSave:true);
 void Check(bool condition,string what){if(!condition)throw new Exception($"{what}; score={score}; flag={flag}; pending={s.Pending.Kind}/{s.Pending.Screen}/{s.Pending.MsgId}; E297={s.PlayedEvents.Contains(297)} E298={s.PlayedEvents.Contains(298)}; Messages={string.Join(" | ",s.DialogLog.TakeLast(6).Select(x=>x.Text))}");}
 void Do(PlayerAction a){var result=s.Submit(a);Check(result.Accepted,result.Reason??"Rejected");Drain();}
 void Drain(){for(int i=0;i<600&&s.Pending.Kind==PendingKind.EventDialog;i++){var result=s.Submit(new AdvanceDialog());Check(result.Accepted,result.Reason??"dialog rejected");}}
 Drain();
 Check((w.Items[162].Flags&4)==0 && (w.Towns[0].FacilityBitmask&(1u<<11))==0 && !s.PlayedEvents.Contains(297),"fixed London baseline");
 Do(new EnterFacility(3));
 Check(s.PlayedEvents.Contains(297)==want,"public pier E297 result");
 Console.WriteLine($"North Sea={score}, flag4={flag}, Mary mark2, no map: E297={want}, pending {s.Pending.Screen}");
 if(!want)continue;
 if(s.Pending.Kind==PendingKind.YesNo){Check(s.AnswerYesNo(false).Accepted,"decline optional pier refill");Drain();}
 if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"decline changing supply ratio");Drain();}
 if(s.Pending.Screen==ScreenId.PierMenu){Do(new SelectPierMenu(3));}
 Check(s.Pending.Screen==ScreenId.TownSceneView,"back to London street");
 Do(new EnterFacility(5));
 Check(s.PlayedEvents.Contains(298) && (w.Towns[0].FacilityBitmask&(1u<<11))!=0,"public guild runs E298/enables gate");
 if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
 Do(new EnterFacility(11));
 Check((w.RuinStates[0]&1)!=0 && (w.Items[162].Flags&4)==0,"public gate discovers ruin without map");
 Console.WriteLine($"Public E298 and gate discovery: ruin0={w.RuinStates[0]}, #162 absent, tick={w.WorldTick}");
}
