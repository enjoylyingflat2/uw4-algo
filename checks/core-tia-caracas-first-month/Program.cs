using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json"));
const byte town=96;
var f=w.Fleets[w.PlayerFleetId];var t=w.Towns[town];var player=w.Forces[w.PlayerForceId];
f.CurrentTownId=town; f.NavigationFlags&=unchecked((byte)~8);
w.CurrentFacilityId=13; w.WorldTick=26*48;
if(t.TownFlags!=0||t.EconomyDev!=200||t.MilitaryDev!=200||t.EconomyInvestAccum!=0||t.MilitaryInvestAccum!=0||t.ForceShares.Any(q=>q.SharePercent!=0)||player.TreasuryGold!=50000)
    throw new InvalidOperationException("Unexpected source opening values.");
t.TownFlags=1; // E128 script's sole world change, staged before StartGame. No additional facility, investment or money staged.
var records=Enumerable.Range(1,400).ToDictionary(i=>i,i=>new EventRecordState{Locked=true,Completed=i==128});
var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
void Do(PlayerAction a){var r=s.Submit(a);if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}, {s.Pending.Text}");}
void Drain(){for(int i=0;i<1200;i++){if(s.Pending.Kind!=PendingKind.EventDialog)return;Do(new AdvanceDialog());}throw new InvalidOperationException("Dialogue bound.");}
int Share()=>t.ForceShares.Where(x=>x.ForceId==w.PlayerForceId).Sum(x=>x.SharePercent);
bool Market()=>(t.FacilityBitmask&(1u<<1))!=0;
bool Tavern()=>(t.FacilityBitmask&(1u<<4))!=0;
Drain();
if(s.Pending.Screen!=ScreenId.TownSceneView||Market()||Tavern())throw new InvalidOperationException("Pre-month Caracas not culturally closed as expected.");
var rejected=s.Submit(new EnterFacility(1));
if(rejected.Accepted)throw new InvalidOperationException("Exchange unexpectedly enabled before growth.");
Do(new EnterFacility(7));Drain();
for(int i=0;i<5;i++)
{
    if(s.Pending.Screen!=ScreenId.PalaceMenu||!s.Pending.MenuOptions!.Any(o=>o.Index==(i==0?0:1)&&o.Enabled))
        throw new InvalidOperationException($"No expected public governor payment menu on entry {i+1}: {s.Pending.Screen}.");
    int menu=i==0?0:1, beforeShare=Share();
    uint beforeGold=player.TreasuryGold,beforeTick=w.WorldTick;
    Do(new ChooseMenuItem(menu));Drain();
    Console.WriteLine($"#{i+1} {(i==0?"contract":"military")}: {s.Pending.Kind} quote min/step/max {s.Pending.MinAmount}/{s.Pending.Step}/{s.Pending.MaxAmount}, t{beforeTick}, gold {beforeGold}, share {beforeShare}, pools {t.EconomyInvestAccum}/{t.MilitaryInvestAccum}.");
    if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step!=100||s.Pending.MaxAmount!=2000)
        throw new InvalidOperationException($"Different public quote on #{i+1}; stopped before payment.");
    Do(new CommercialInvest(2000));Drain();
    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Monthly report");Drain();}
    Console.WriteLine($"#{i+1} paid 2000 gross; t{beforeTick}->{w.WorldTick}, gold {beforeGold}->{player.TreasuryGold}, share {beforeShare}->{Share()}, pools {t.EconomyInvestAccum}/{t.MilitaryInvestAccum}, dev {t.EconomyDev}/{t.MilitaryDev}, exchange {Market()}.");
    if(Share()!=20*(i+1)||w.WorldTick!=beforeTick+48) throw new InvalidOperationException($"Different actual share gain/day on #{i+1}; no further payments.");
    if(i<4 && (player.TreasuryGold!=beforeGold-2000u||t.EconomyDev!=200||t.MilitaryDev!=200||Market()))throw new InvalidOperationException($"Unexpected state before monthly settlement after #{i+1}.");
}
if(Share()!=100||t.EconomyDev!=300||t.MilitaryDev!=1050||!Market()||Tavern()||player.TreasuryGold!=39620||w.WorldTick!=1488||t.EconomyInvestAccum!=0||t.MilitaryInvestAccum!=0)
    throw new InvalidOperationException($"Observed a different first monthly outcome; stop: t{w.WorldTick}, gold {player.TreasuryGold}, share {Share()}, dev {t.EconomyDev}/{t.MilitaryDev}, market {Market()}/tavern {Tavern()}.");
Do(new ChooseMenuItem(7));Drain();
Do(new EnterFacility(1));Drain();
if(s.Pending.Screen!=ScreenId.TradeMenu||w.WorldTick!=1488||player.TreasuryGold!=39620)throw new InvalidOperationException("Market bit did not yield public Exchange at no cost.");
Console.WriteLine("PASS first month: 5×2000 gross; 100% shares; 300/1050; 380 net monthly adjustments; public TradeMenu at tick1488/cash39620. Tavern still closed.");

if(!args.Contains("second-month"))return;

const uint month2Start=1488,month3Start=2832;
uint grossEco=0,grossMil=0;
void DeclineReport(){
    for(int i=0;i<5&&s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99;i++){
        if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException("Cannot dismiss optional report.");
        Drain();
    }
}
if(w.WorldTick!=month2Start||s.Pending.Screen!=ScreenId.TradeMenu)
    throw new InvalidOperationException("No continuous checked first-month prefix.");
for(int day=0;day<27;day++){
    if(s.Pending.Screen!=ScreenId.TradeMenu||w.WorldTick!=month2Start+48u*day||Share()!=100||t.EconomyDev!=300||t.MilitaryDev!=1050)
        throw new InvalidOperationException($"Stop at commercial day {day+1}: t{w.WorldTick} share {Share()} dev {t.EconomyDev}/{t.MilitaryDev} UI {s.Pending.Screen}.");
    Do(new SelectTradeMenu(1));Drain();
    int cost=day<18?1050:900; // Exact 27,000 across 27 lawful day advances, avoids offshore spending or synthetic clocks.
    uint tickBefore=w.WorldTick,goldBefore=player.TreasuryGold;
    if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step!=150||s.Pending.MinAmount!=150||s.Pending.MaxAmount<cost||s.Pending.MaxAmount>3000||cost%s.Pending.Step!=0||player.TreasuryGold<cost)
        throw new InvalidOperationException($"Commercial day {day+1} quote gate at t{w.WorldTick}, {s.Pending.Kind}, min/step/max {s.Pending.MinAmount}/{s.Pending.Step}/{s.Pending.MaxAmount}, gold {player.TreasuryGold}; no payment.");
    Do(new CommercialInvest(cost));Drain();DeclineReport();
    grossEco+=(uint)cost;
    Console.WriteLine($"Month2 eco day {day+1}: paid {cost}, gold {goldBefore}->{player.TreasuryGold}, t{tickBefore}->{w.WorldTick}, pool {t.EconomyInvestAccum}.");
    if(w.WorldTick!=tickBefore+48||player.TreasuryGold!=goldBefore-cost||t.EconomyInvestAccum!=grossEco||Tavern())
        throw new InvalidOperationException("Unexpected commercial settlement; no next payment.");
}
if(grossEco!=27000||w.WorldTick!=2784)throw new InvalidOperationException("Month-end spend gate changed.");
Do(new SelectTradeMenu(3));Drain();
Do(new EnterFacility(7));Drain();
Do(new ChooseMenuItem(1));Drain();
const int military=9450;
uint beforeMil=player.TreasuryGold,tickBeforeMil=w.WorldTick;
Console.WriteLine($"Month2 day 28 military public quote min/step/max {s.Pending.MinAmount}/{s.Pending.Step}/{s.Pending.MaxAmount}, t{tickBeforeMil}, gold {beforeMil}.");
if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step!=525||s.Pending.MinAmount!=525||s.Pending.MaxAmount<military||s.Pending.MaxAmount>10500||military%s.Pending.Step!=0||beforeMil<military)
    throw new InvalidOperationException("Military quote/treasury cannot fulfill exactly; no spend.");
Do(new CommercialInvest(military));Drain();DeclineReport();grossMil+=(uint)military;
Console.WriteLine($"Second-month settlement: t{tickBeforeMil}->{w.WorldTick}, shares {Share()}, dev {t.EconomyDev}/{t.MilitaryDev}, pools {t.EconomyInvestAccum}/{t.MilitaryInvestAccum}, gold {beforeMil}->{player.TreasuryGold}, gross eco/mil {grossEco}/{grossMil}, net month adjustments {(long)player.TreasuryGold-(39620-(long)grossEco-grossMil)}, Tavern {Tavern()}.");
if(w.WorldTick!=month3Start||Share()!=100||t.EconomyDev<2000||t.MilitaryDev<1500||t.EconomyInvestAccum!=0||t.MilitaryInvestAccum!=0||!Tavern())throw new InvalidOperationException("Unexpected second true monthly threshold; stop.");
Do(new ChooseMenuItem(7));Drain();
uint beforeTavernGold=player.TreasuryGold;
Do(new EnterFacility(4));Drain();
if(s.Pending.Screen!=ScreenId.TavernMenu||w.WorldTick!=month3Start||player.TreasuryGold!=beforeTavernGold)
    throw new InvalidOperationException("Second-month unlock did not yield true no-cost TavernMenu.");
Console.WriteLine($"PASS same-session post-E128 controlled prefix t1248 to Caracas TavernMenu t{w.WorldTick}; gross both months {10000+grossEco+grossMil}, gold {player.TreasuryGold}. No story successor or third month.");
