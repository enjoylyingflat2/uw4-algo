using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
foreach(bool invest in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json"));
    const byte town=96;
    var f=w.Fleets[w.PlayerFleetId]; var t=w.Towns[town];var force=w.Forces[w.PlayerForceId];
    f.CurrentTownId=town;f.NavigationFlags&=unchecked((byte)~8);
    t.TownFlags|=1; t.EconomyDev=2000;t.MilitaryDev=1500;
    t.EconomyInvestAccum=0;t.MilitaryInvestAccum=0;
    w.CurrentFacilityId=13;w.WorldTick=31*48-1;
    uint initial=w.WorldTick,gold=force.TreasuryGold;
    const int tavern=4;
    bool Tavern()=>(t.FacilityBitmask&(1u<<tavern))!=0;
    if(Tavern())throw new InvalidOperationException("Fixture already open tavern.");
    var records=Enumerable.Range(1,400).ToDictionary(i=>i,i=>new EventRecordState{Locked=true,Completed=i==128});
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
    void Do(PlayerAction a){var r=s.Submit(a);if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}, {s.Pending.Text}");}
    void Drain(){for(int i=0;i<1200;i++){if(s.Pending.Kind!=PendingKind.EventDialog)return;Do(new AdvanceDialog());}throw new InvalidOperationException("Dialogue bound.");}
    void Decline(params int[] messages){for(int i=0;i<10&&s.Pending.Kind==PendingKind.YesNo&&messages.Contains(s.Pending.MsgId??-1);i++){if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("No answer.");Drain();}}
    Drain();
    if(s.Pending.Screen!=ScreenId.TownSceneView||Tavern())throw new InvalidOperationException("Unexpected pre-month state.");
    var locked=s.Submit(new EnterFacility(tavern));
    if(locked.Accepted)throw new InvalidOperationException("Public tavern not initially locked.");
    int paid=0;
    if(invest)
    {
        Do(new EnterFacility(7));Drain();
        Do(new ChooseMenuItem(1));Drain();paid=s.Pending.Step;
        if(s.Pending.Kind!=PendingKind.Amount||paid!=750)throw new InvalidOperationException($"No expected government military quote: {s.Pending.Screen}, {paid}");
        Do(new CommercialInvest(paid));Drain();Decline(99);
        if(s.Pending.Screen!=ScreenId.PalaceMenu)throw new InvalidOperationException("Cannot exit government: "+s.Pending.Screen);
        Do(new ChooseMenuItem(7));Drain();
        if(!Tavern())throw new InvalidOperationException("No post-growth tavern bit.");
        Do(new EnterFacility(tavern));Drain();
        if(s.Pending.Screen!=ScreenId.TavernMenu)throw new InvalidOperationException("Facility bit set but public tavern unreachable.");
    }
    else
    {
        Do(new EnterFacility(3));Drain();Decline(54,962);
        Do(new SelectPierMenu(0));Drain();Do(new SelectDepartMenu(0));Drain();
        if(s.Pending.Screen!=ScreenId.OceanSceneView||w.WorldTick!=initial)throw new InvalidOperationException("No ordinary pre-month departure.");
        Do(new ToggleAnchor(true));Drain();Do(new SailStep(1));Drain();Decline(99);
        if(Tavern()||t.EconomyDev!=2000||t.MilitaryDev!=1500)throw new InvalidOperationException("Control unexpectedly had growth or tavern.");
    }
    Console.WriteLine($"Caracas post-E128 threshold fixture paid={paid}; t{initial}->{w.WorldTick}, cash {gold}->{force.TreasuryGold}, dev 2000/1500->{t.EconomyDev}/{t.MilitaryDev}; pooled remainder {t.EconomyInvestAccum}/{t.MilitaryInvestAccum}, Tavern unlocked {Tavern()}, {s.Pending.Screen}");
    if(w.WorldTick<=initial||Tavern()!=invest||(invest&&t.MilitaryDev<=1500)||t.EconomyInvestAccum!=0||t.MilitaryInvestAccum!=0)throw new InvalidOperationException("Wrong month conversion.");
}
