using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var (has151,completed118) in new[]{(false,false),(true,false),(false,true),(true,true)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_0.json"));
    var f=w.Fleets[w.PlayerFleetId]; f.CurrentTownId=47; f.NavigationFlags&=unchecked((byte)~8);
    w.Towns[47].TownFlags|=2; w.Towns[47].FacilityBitmask|=1u<<11; w.CurrentFacilityId=13; w.RuinStates[14]|=1;
    if(has151)w.Items[151].Flags|=4;
    bool Held(int i)=>(w.Items[i].Flags&4)!=0;
    if(Held(178)||Held(152)||Held(151)!=has151)throw new Exception("bad precondition");
    var records=Enumerable.Range(1,400).Where(i=>i!=118&&i!=307).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    if(completed118) records[118]=new EventRecordState{Locked=true,Completed=true};
    uint t=w.WorldTick, cash=w.Forces[w.PlayerForceId].TreasuryGold;
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
    void Do(PlayerAction action)
    {
      var r=s.Submit(action);
      if(!r.Accepted)throw new Exception($"{action}: {r.Reason}; {s.Pending.Screen}");
      for(int i=0;i<500 && s.Pending.Kind==PendingKind.EventDialog;i++)
        if(!s.Submit(new AdvanceDialog()).Accepted)throw new Exception("dialog");
    }
    Do(new EnterFacility(4)); Do(new SelectTavernMenu(4));
    var street=s.PlayedEvents.Contains(118);
    bool materialStreet=Held(178);
    Do(new EnterFacility(11));
    var gate=s.PlayedEvents.Contains(307);
    Console.WriteLine($"#151={has151}, staged E118done={completed118}: actual E118={street} #178street={materialStreet}; E307={gate} #178final={Held(178)} #152={Held(152)} tick={t}->{w.WorldTick} cash={cash}->{w.Forces[w.PlayerForceId].TreasuryGold} screen={s.Pending.Screen}");
    if(street==completed118||materialStreet!=(has151&&!completed118)||gate!=(has151&&completed118)||Held(178)!=has151||Held(152)||w.WorldTick!=t||w.Forces[w.PlayerForceId].TreasuryGold!=cash)throw new Exception("mismatch");
}
