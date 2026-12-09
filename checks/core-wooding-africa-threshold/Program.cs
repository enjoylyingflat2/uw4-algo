using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var (town,points,ruin,half,want) in new[]{
    (36,2000,true,true,true),(36,1999,true,true,false),
    (36,2000,false,true,false),(36,2000,true,false,false),
    (29,2000,true,true,false),(34,2000,true,true,false)})
{
    var w=Load(town);
    w.Forces[w.PlayerForceId].SeaAreaInfluence[2]=(ushort)points;
    if(ruin)w.RuinStates[11]|=1;
    if(half)w.Items[176].Flags|=4;
    var s=Start(w,124);
    Send(s,new EnterFacility(1)); Drain(s);
    if(s.Pending.Screen==ScreenId.TradeMenu){Send(s,new SelectTradeMenu(3)); Drain(s);}
    if(s.PlayedEvents.Contains(124)!=want||(w.Items[183].Flags&4)!=0)
        throw new InvalidOperationException($"Unexpected E124 at {town}/{points}/ruin {ruin}/half {half}; screen {s.Pending.Screen}, events {string.Join(',',s.PlayedEvents)}");
    Console.WriteLine($"Africa E124 in #{town} at {points}, Sofala ruin={ruin}, #176={half}: plays={want}; no #183 award yet.");
}
foreach(bool e124 in new[]{false,true})
{
    var w=Load(34);
    w.RuinStates[11]|=1;
    var st=Start(w,221,e124?124:-1);
    var t=w.WorldTick;
    Send(st,new EnterFacility(9));Drain(st);
    if(e124!=st.PlayedEvents.Contains(221)||((w.Items[183].Flags&4)!=0)!=e124||w.WorldTick-t!=(e124?336u:0u))
        throw new InvalidOperationException($"Unexpected E221; prior {e124}, days {w.WorldTick-t}, pending {st.Pending.Screen}");
    Console.WriteLine($"Africa E221 at Sofala ruin with prior E124={e124}: #183={e124}, ticks {w.WorldTick-t}; no trip or proof.");
}

foreach(bool invest in new[]{false,true})
{
    var w=Load(36);
    w.WorldTick=1440; // Isolated one-day comparison at the same January-to-February boundary, not a campaign date.
    var town=w.Towns[36];var force=w.Forces[w.PlayerForceId];
    for(int i=0;i<town.ForceShares.Length;i++)
    {
        town.ForceShares[i].ForceId=(byte)(i==0?w.PlayerForceId:26);
        town.ForceShares[i].SharePercent=(byte)(i==0?100:0);
    }
    town.EconomyInvestAccum=town.MilitaryInvestAccum=0;
    force.SeaAreaInfluence[2]=1564;
    force.TreasuryGold=180000;
    var s=Start(w,-1);
    int oldDev=town.EconomyDev+town.MilitaryDev;
    int paid=0;
    if(invest)
    {
        Send(s,new EnterFacility(1));Drain(s);
        Send(s,new SelectTradeMenu(1));Drain(s);
        if(s.Pending.Kind!=PendingKind.Amount)throw new InvalidOperationException("Expected commercial investment quote");
        paid=s.Pending.Step*20;
        if(paid>s.Pending.MaxAmount)throw new InvalidOperationException("Expected affordable fixed donation");
        Send(s,new CommercialInvest(paid));Drain(s);
    }
    else
    {
        Send(s,new EnterFacility(8));Drain(s);
        Send(s,new SelectInnMenu(0));Drain(s);
    }
    for(int loops=0;loops<8&&s.Pending.Kind==PendingKind.YesNo;loops++)
    {
        if(!s.AnswerYesNo(s.Pending.MsgId!=99).Accepted)throw new InvalidOperationException("Could not confirm day advance");
        Drain(s);
    }
    int development=town.EconomyDev+town.MilitaryDev-oldDev;
    int gained=force.SeaAreaInfluence[2]-1564;
    if(w.WorldTick!=1488||gained!=development/20||(invest?development<=0:development!=0))
        throw new InvalidOperationException($"Month boundary mismatch {w.WorldTick}, development {development}, influence {gained}");
    Console.WriteLine($"Africa fixed 100% Mozambique month comparison: invested {paid}, observed new dev {development}, influence {gained}, total {force.SeaAreaInfluence[2]}, game clock {w.WorldTick}.");
}

Uw4.Data.World Load(int town)
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)town;
    w.Towns[town].TownFlags|=2;
    w.CurrentFacilityId=13;
    return w;
}
GameSession Start(Uw4.Data.World w,int enable,int done=-1)
{
    var state=Enumerable.Range(1,400).Where(e=>e!=enable).ToDictionary(e=>e,_=>new EventRecordState{Locked=true});
    if(done>0)state[done]=new EventRecordState{Locked=true,Completed=true};
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(state),resumeFromSave:true);
    Drain(s); return s;
}
static void Drain(GameSession s)
{
    for(int i=0;i<600&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(s,new AdvanceDialog());
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}.");
}
