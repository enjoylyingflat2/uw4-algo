using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(bool fleetPresent in new[]{true,false})
{
    const int town=67, enemy=19, alreadyGone=18, gov=7;
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    int player=w.PlayerForceId;
    var own=w.Fleets[w.PlayerFleetId];
    own.CurrentTownId=town; own.NavigationFlags&=247;w.CurrentFacilityId=13;
    w.Towns[town].TownFlags|=3;
    for(int i=0;i<w.Towns.Length;i++)foreach(var x in w.Towns[i].ForceShares)
       if(x.ForceId is enemy or alreadyGone){x.ForceId=26;x.SharePercent=0;}
    var rows=w.Towns[town].ForceShares;
    rows[0].ForceId=(byte)player;rows[0].SharePercent=99;
    rows[1].ForceId=enemy;rows[1].SharePercent=1;
    rows[2].ForceId=26;rows[2].SharePercent=0;
    w.Forces[enemy].CapitalTownId=town;
    w.Forces[alreadyGone].CapitalTownId=98;
    bool chosen=false;
    foreach(var fl in w.Fleets)
    {
        int f=fl.CommanderPersonId<w.Persons.Length?w.Persons[fl.CommanderPersonId].ForceId:26;
        if(f==alreadyGone)fl.NavigationFlags|=1;
        if(f!=enemy)continue;
        if(!chosen&&(fl.NavigationFlags&1)==0){chosen=true;if(fleetPresent)continue;}
        fl.NavigationFlags|=1;
    }
    if(!chosen)throw new InvalidOperationException("Base fixture had no active #19 fleet to retain.");
    w.ProtagonistFlags=(w.ProtagonistFlags&~3u)|2u;
    var lockOthers=new EventStateSnapshot(Enumerable.Range(1,399).Where(i=>i!=88).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,lockOthers,resumeFromSave:true);
    void Check(bool ok,string where){if(!ok)throw new InvalidOperationException($"{where} fleet={fleetPresent}, {s.Pending.Screen}: {s.Pending.Text}; caps {w.Forces[18].CapitalTownId}/{w.Forces[19].CapitalTownId}; t{w.WorldTick}");}
    void Send(PlayerAction a){var r=s.Submit(a);Check(r.Accepted,$"{a} rejected {r.Reason}");}
    void Drain(){for(int i=0;i<400&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(new AdvanceDialog());}
    int Share(int f)=>s.Screen.TownInfo?.TopForces.Where(q=>q.ForceId==f).Sum(q=>q.SharePercent)??-1;
    Drain();
    var before=s.Screen.TownInfo;
    Check(before?.TownId==town&&before.FacilityOpen[gov]&&Share(player)==99&&Share(enemy)==1&&
       (!fleetPresent||before.TopForces.Any(x=>x.ForceId==enemy&&x.ShowCapitalFlag&&x.FleetCount==1))&&
       !s.PlayedEvents.Contains(88)&&(w.Items[180].Flags&4)==0,"fixed legal dock with last 1%, varying only active fleet");
    Check(w.Fleets.Count(x=>(x.NavigationFlags&1)==0&&x.CommanderPersonId<w.Persons.Length&&w.Persons[x.CommanderPersonId].ForceId==enemy)==(fleetPresent?1:0),"setup Only: exact #19 active fleets; UI may hide a zero count");
    uint tick=w.WorldTick,gold=before!.TreasuryGold;
    Check(w.Forces[player].DiplomaticStates[enemy]!=2,"not at war initially");
    Send(new EnterFacility(gov));Drain();
    Check(s.Pending.Screen==ScreenId.PalaceMenu,"public governor menu");
    var use=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled&&x.Text=="使用推薦信");
    Check(use is not null,"public recommendation option");
    int log0=s.DialogLog.Count;
    Send(new ChooseMenuItem(use!.Index));Drain();
    Check(s.Pending.Screen==ScreenId.PalaceMenu,"letter completed");
    bool keeps=s.Pending.MenuOptions?.Any(x=>x.Enabled&&x.Text=="使用推薦信")==true;
    var lines=s.DialogLog.Skip(log0).Select(x=>x.Text).ToArray();
    var exit=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Text.StartsWith("離開",StringComparison.Ordinal));
    Check(exit is not null,"public exit to town");
    Send(new ChooseMenuItem(exit!.Index));Drain();
    bool announced=lines.Any(x=>x.Contains("埃斯康特軍解散了",StringComparison.Ordinal));
    Check(announced==!fleetPresent&&keeps==fleetPresent&&(w.ProtagonistFlags&3)==(fleetPresent?2u:0u)&&
       w.WorldTick-tick==(fleetPresent?0u:48u)&&w.Forces[player].DiplomaticStates[enemy]!=2&&
       (w.Fleets[w.PlayerFleetId].NavigationFlags&8)==0&&w.Fleets[w.PlayerFleetId].CurrentTownId==town&&
       s.Pending.Screen==ScreenId.TownSceneView&&s.EventRecordState(88).Completed==!fleetPresent&&
       Share(player)==(fleetPresent?99:100)&&Share(enemy)==(fleetPresent?1:0)&&s.Screen.TownInfo?.TreasuryGold==gold&&
       w.Forces[enemy].CapitalTownId==(fleetPresent?town:98)&&w.Forces[alreadyGone].CapitalTownId==98&&
       s.PlayedEvents.Contains(88)==!fleetPresent&&((w.EventFlags[1]&(1u<<18))!=0)==!fleetPresent&&
       (w.Items[180].Flags&4)==0,"public last share, dissolution, and E88 flag");
    Console.WriteLine($"PASS isolated Porto Velho: #19 active-fleet {(fleetPresent?1:0)}, player/#19 {Share(player)}/{Share(enemy)}, recommendations kept {keeps}, +{w.WorldTick-tick} ticks, #19 capital {w.Forces[enemy].CapitalTownId}, E88 {s.PlayedEvents.Contains(88)}, public dissolution {announced}, #180 not obtained; {string.Join(" | ",lines)}");
}
