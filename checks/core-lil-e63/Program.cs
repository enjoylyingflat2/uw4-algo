using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(var (name,miss,dead,recover,after) in new[]{("full",false,false,false,false),("missing seventh",true,false,false,false),("Clifford eliminated",false,true,false,false),("E70 same-scan blocked",false,false,true,false),("E70 separately staged post-theft return",false,false,true,true)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_2.json"));
    const byte town=2;
    var fleet=w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId=town;fleet.NavigationFlags&=unchecked((byte)~8);
    w.Towns[town].TownFlags|=2;w.CurrentFacilityId=13;
    w.EventFlags[0]|=1u<<28;
    if(dead)w.Forces[4].CapitalTownId=98;
    if(recover){ w.Forces[4].OverlordForceId=w.PlayerForceId;w.Forces[w.PlayerForceId].SeaAreaInfluence[0]=3000; }
    foreach(int i in Enumerable.Range(148,14).Append(181))w.Items[i].Flags&=unchecked((byte)~4);
    int[] full={148,156,150,158,152,160,161};
    int[] held=miss?full[..^1]:full;
    foreach(int i in held.Append(181))w.Items[i].Flags|=4;
    if(after){ foreach(int i in held)w.Items[i].Flags&=unchecked((byte)~4); w.EventFlags[0]=0x1c400000; }
    bool Held(int i)=>(w.Items[i].Flags&4)!=0;
    uint tick=w.WorldTick,cash=w.Forces[w.PlayerForceId].TreasuryGold;
    var records=Enumerable.Range(1,400).Where(i=>i!=63&&(!recover||i!=70)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    records[28]=new EventRecordState{Locked=true,Completed=true};
    if(after)records[63]=new EventRecordState{Locked=true,Completed=true};
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
    void Do(PlayerAction a){var r=s.Submit(a);if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}");}
    void Drain(){for(int i=0;i<1200;i++){if(s.Pending.Kind!=PendingKind.EventDialog)return;Do(new AdvanceDialog());}throw new InvalidOperationException("Dialogue bound.");}
    Drain();
    if(s.Pending.Screen!=ScreenId.TownSceneView||s.PlayedEvents.Contains(63))throw new InvalidOperationException("No pre-scan street boundary.");
    Do(new EnterFacility(4));Drain();
    if(s.Pending.Screen!=ScreenId.TavernMenu||s.PlayedEvents.Contains(63))throw new InvalidOperationException("Unexpected tavern entry trigger.");
    Do(new SelectTavernMenu(4));Drain();
    bool event63=s.PlayedEvents.Contains(63),event70=s.PlayedEvents.Contains(70),positive=!miss&&!dead&&!after;
    var remain=held.Where(Held).ToArray();
    var removed=held.Where(n=>!Held(n)).ToArray();
    Console.WriteLine($"{name}: public Amsterdam street, E63={event63}, E70={event70}, kept=[{string.Join(',',remain)}], removed=[{string.Join(',',removed)}], #181={Held(181)}, flag28={(w.EventFlags[0]&(1u<<28))!=0}, proof-theft flags=0x{w.EventFlags[0]:x8}; capital4={w.Forces[4].CapitalTownId}, overlord4={w.Forces[4].OverlordForceId}, t{tick}->{w.WorldTick}, cash {cash}->{w.Forces[w.PlayerForceId].TreasuryGold}, {s.Pending.Screen}");
    if(event63!=positive||event70!=after||removed.Length!=(positive?7:0)||!Held(181)||(w.EventFlags[0]&(1u<<28))==0||tick!=w.WorldTick||cash!=w.Forces[w.PlayerForceId].TreasuryGold)throw new InvalidOperationException("E63 outcome mismatch.");
}
