using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach (int influence in new[]{999,1000})
{
    // Isolated fixture only. No campaign save, travel, or influence acquisition is exercised.
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_3.json"));
    var fleet=w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId=47; fleet.NavigationFlags&=247;
    w.Towns[47].TownFlags|=3; w.CurrentFacilityId=13;
    var owner=w.Forces[w.PlayerForceId];
    foreach (int companion in new[]{20,25}){ w.Persons[companion].ForceId=w.PlayerForceId;
        if(w.Fleets.Any(f=>f!=fleet&&(f.NavigationFlags&1)==0&&f.CommanderPersonId==companion))
            throw new InvalidOperationException("Fixture companion leads another fleet");
    }
    owner.SeaAreaInfluence[4]=(ushort)influence;
    var state=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=263).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,state,resumeFromSave:true);
    void Drain(){for(int i=0;i<100&&s.Pending.Kind==PendingKind.EventDialog;i++) Send(new AdvanceDialog());}
    void Send(PlayerAction action){var r=s.Submit(action);if(!r.Accepted)throw new Exception($"{action}: {r.Reason}/{s.Pending.Screen}");}
    Drain();
    if(s.Pending.Screen!=ScreenId.TownSceneView||s.PlayedEvents.Contains(263))throw new Exception("unexpected entry");
    uint money=owner.TreasuryGold,tick=w.WorldTick;
    int first=s.DialogLog.Count;
    Send(new EnterFacility(5));Drain();
    bool ran=s.PlayedEvents.Contains(263);
    var publicLines=s.DialogLog.Skip(first).Select(x=>x.Text).Where(x=>x.Contains("魚翅")).ToArray();
    bool heard=publicLines.Any(x=>x.Contains("麻六甲的領主"));
    if(ran!=(influence==1000)||heard!=ran||owner.SeaAreaInfluence[4]!=influence||
       owner.TreasuryGold!=money||w.WorldTick!=tick||(w.Items[178].Flags&4)!=0)
        throw new Exception($"Bad result {influence}, E263={ran}, heard={heard}, tick {w.WorldTick-tick}, gold {owner.TreasuryGold}/{money}; {s.Pending.Screen}; {s.Pending.Text}. {string.Join(" | ",publicLines)}");
    Console.WriteLine($"PASS fixed Malacca #47 guild (both #20/#25 main): SEA={influence}, visible fish-fin request={heard}, E263={ran}, #178=False, +0 tick / +0 gold; {s.Pending.Screen}. {string.Join(" | ",publicLines)}");
}
