using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(var (town,name) in new[]{(67,"波多韋羅"),(96,"卡拉卡斯"),(65,"委拉克路斯")})
{
 var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json"));
 var f=w.Fleets[w.PlayerFleetId];var port=w.TownStatics[town];
 // Synthetic approach at an already known harbor plus explicit E80 prerequisites.
 w.Towns[town].TownFlags|=2;
 if(town==96) w.Towns[town].TownFlags|=1; // Stage documented result of E128 for the eligible late-game port.
 f.NavigationFlags|=8; f.CurrentTownId=98; w.CurrentFacilityId=13;w.IsFairSaveMode=0;
 f.PosX=(ushort)(port.MapX+(port.IsMajorPort?24:16)); f.PosY=(ushort)(port.MapY+(port.IsMajorPort?24:16));
 for(int i=192;i<=198;i++)w.Items[i].Flags|=4;
 w.Persons[36].ForceId=w.PlayerForceId; w.Forces[w.PlayerForceId].OverlordForceId=26; w.Forces[19].OverlordForceId=w.PlayerForceId; // Explicit fixture: avoid a mutual overlord cycle.
 var snap=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i is not (80 or 81)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
 var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,snap,new MemorySystemSettingsStore(),resumeFromSave:true);
 void Send(PlayerAction action){var r=s.Submit(action);if(!r.Accepted)throw new Exception($"{action}: {r.Reason}, {s.Pending.Screen}, town{town}");}
 void Drain(){for(int i=0;i<1200&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(new AdvanceDialog());}
 Drain();Console.WriteLine($"Start {town} {s.Pending.Screen} x{f.PosX} y{f.PosY}");
 if(s.PlayedEvents.Any())throw new Exception("Not clean");
 for(int i=0;i<3&&s.Pending.Screen==ScreenId.OceanSceneView;i++){Send(new SailStep(1));Drain();}
 Console.WriteLine($"Prompt {s.Pending.Screen} {s.Pending.Kind} {s.Pending.MsgId} {s.Pending.Text}");
 if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.Text?.Contains(name)!=true)throw new Exception("no named berth");
 if(!s.AnswerYesNo(true).Accepted)throw new Exception("unable to accept berth");
 Drain();
 Console.WriteLine($"Final town {f.CurrentTownId}, scans {string.Join(";",s.EventScans.Select(q=>$"{q.Kind}/{q.W1}"))}, events {string.Join(',',s.PlayedEvents)}, screen {s.Pending.Screen}");
 var expected=town==65?new[]{80}:new[]{80,81};
 if(f.CurrentTownId!=town||!s.PlayedEvents.SequenceEqual(expected)||s.EventScans.Count(q=>q.Kind==5&&q.W1==town)!=1||((s.Pending.Screen==ScreenId.TitleView)!=(town!=65)))throw new Exception("unexpected gate outcome");
}
