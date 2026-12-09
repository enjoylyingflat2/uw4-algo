using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(var (saeki,escaped,want,awarded) in new[]{(true,false,0,true),(true,true,3,false),(false,false,0,false)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"battle_s4.json"));
    if(w.ProtagonistId!=5||w.BattleParticipantSlots[1].FleetId!=61||w.Fleets[61].CommanderPersonId!=201)
        throw new InvalidOperationException("Expected the fixed Woodin battle save");
    w.Items[188].Flags &= unchecked((byte)~4); // The bundled battle save already owns it; reset only the fixture under test.
    if(saeki)
        (w.Fleets[61].CommanderPersonId,w.Fleets[4].CommanderPersonId)=(w.Fleets[4].CommanderPersonId,w.Fleets[61].CommanderPersonId);
    int commander=w.Fleets[61].CommanderPersonId;
    if(commander!=(saeki?4:201))throw new InvalidOperationException("Unexpected commander");
    var home=w.MobileShips[0];
    for(int i=5;i<10;i++)
    {
        var enemy=w.MobileShips[i];
        enemy.FinePosX=home.FinePosX; enemy.FinePosY=home.FinePosY+64*128;
        enemy.BattleState=5; enemy.Durability=0; enemy.BattleFlags=0;
    }
    if(escaped)
    {
        var enemy=w.MobileShips[5];
        enemy.FinePosY=home.FinePosY+260*128;
        enemy.BattleState=0; enemy.BattleFlags=1;
        enemy.Durability=50; enemy.SailorCount=50;
    }
    var snapshot=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=6).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,snapshot,resumeFromSave:true);
    Drain(s);
    if(s.Pending.Screen is not (ScreenId.NavalBattleView or ScreenId.OceanSceneView))
        throw new InvalidOperationException($"Did not resume battle: {s.Pending.Screen}");
    var action=s.Submit(new SailStep(1,BattleFrames:1));
    if(!action.Accepted)throw new InvalidOperationException(action.Reason);
    Drain(s);
    bool received=(w.Items[188].Flags&4)!=0;
    if(!s.EventScans.Any(k=>k.Kind==2&&k.W2==want&&k.W3==commander)||received!=awarded||
        s.EventRecordState(6).Completed!=awarded)
        throw new InvalidOperationException($"commander {commander} wanted {want}; got {string.Join('|',s.EventScans)}; item188={received}; screen={s.Pending.Screen}.");
    Console.WriteLine($"Public battle conclusion commander={commander}, result={want}, E6/item188={received}.");
}
static void Drain(GameSession s)
{
    for(int i=0;i<500;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog)return;
        if(!s.Submit(new AdvanceDialog()).Accepted)throw new InvalidOperationException("Could not advance dialog");
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
