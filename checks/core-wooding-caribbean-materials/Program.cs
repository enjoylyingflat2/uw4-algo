using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var (contract,angry) in new[]{(false,false),(true,false),(false,true)})
{
    const int port=65;
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=port; // After-docking isolated state; no Atlantic voyage implied.
    w.Towns[port].TownFlags|=2;
    w.CurrentFacilityId=13;
    if(angry)w.Towns[port].TownFlags|=4;
    var f=w.Forces[w.PlayerForceId];
    var buyers=w.Towns[port].ForceShares;
    int OwnShare()=>buyers.Where(a=>a.ForceId==w.PlayerForceId).Sum(a=>a.SharePercent);
    int RivalShare()=>buyers.Where(a=>a.ForceId==19).Sum(a=>a.SharePercent);
    uint tick=w.WorldTick,gold=f.TreasuryGold;
    if(OwnShare()!=0||RivalShare()!=60||(w.RuinStates[20]&1)!=0)
        throw new InvalidOperationException("Unexpected Veracruz storage, ownership, or ruins in fixture");
    var st=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=121).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,st,resumeFromSave:true);
    Drain(s);
    if(contract)
    {
        Send(s,new EnterFacility(7));Drain(s);
        Send(s,new ChooseMenuItem(0));Drain(s);
        if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step!=1200)throw new InvalidOperationException($"Unexpected Veracruz contract quote: {s.Pending.Screen}, {s.Pending.Step}");
        Send(s,new CommercialInvest(s.Pending.Step));Drain(s);
        Send(s,new ChooseMenuItem(7));Drain(s);
    }
    Send(s,new EnterFacility(11));Drain(s);
    bool expected=!angry;
    if(expected!=s.PlayedEvents.Contains(121)||expected!=((w.Items[187].Flags&4)!=0)||
        (w.Items[180].Flags&4)!=0||(w.Items[197].Flags&4)!=0||OwnShare()!=(contract?1:0)||RivalShare()!=60||
        w.WorldTick-tick!=(contract?48u:0u)||gold-f.TreasuryGold!=(contract?1200u:0u)||
        w.Forces[18].CapitalTownId==98||w.Forces[19].CapitalTownId==98)
        throw new InvalidOperationException($"Unexpected Veracruz #{port} row: {s.Pending.Screen}, share {OwnShare()}, tick {w.WorldTick}, E121 {s.PlayedEvents.Contains(121)}.");
    Console.WriteLine($"Veracruz fixed contract={contract}, angry={angry}: share {OwnShare()} at cost {gold-f.TreasuryGold}/{w.WorldTick-tick} ticks, #187={!angry}, no rival removed, no #180 or final proof.");
}
foreach(var (out18,out19) in new[]{(false,false),(true,false),(false,true),(true,true)})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=67;
    w.Towns[67].TownFlags|=2;
    w.CurrentFacilityId=13;
    if(out18)w.Forces[18].CapitalTownId=98; // Fixed dissolution sentinel; no conquest claimed.
    if(out19)w.Forces[19].CapitalTownId=98;
    var st=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i is not (88 or 89 or 159 or 161)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,st,resumeFromSave:true);
    Drain(s);
    if(s.Pending.Screen==ScreenId.TownSceneView){ Send(s,new EnterFacility(11));Drain(s); }
    if(s.Pending.Screen==ScreenId.TownSceneView){ Send(s,new EnterFacility(8));Drain(s); }
    if(s.Pending.Screen==ScreenId.InnMenu){Send(s,new SelectInnMenu(2));Drain(s);}
    if(s.Pending.Screen!=ScreenId.TownSceneView)throw new InvalidOperationException($"Unexpected staged Portobelo screen {s.Pending.Screen}");
    Send(s,new EnterFacility(11));Drain(s);
    bool expected=out18&&out19;
    if(new[]{88,89,159,161}.Any(e=>s.PlayedEvents.Contains(e)!=expected)||((w.Items[180].Flags&4)!=0)!=expected||(w.Items[197].Flags&4)!=0)
        throw new InvalidOperationException($"Portobelo gate E88→159→89→161 did not match: {s.Pending.Screen}; {string.Join(',',s.PlayedEvents)}");
    Console.WriteLine($"Portobelo fixed dissolution #18={out18}, #19={out19}: all four real events={expected}, #180={expected}, no proof.");
}

static void Drain(GameSession s)
{
    for(int i=0;i<500&&s.Pending.Kind==PendingKind.EventDialog;i++) Send(s,new AdvanceDialog());
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
}
