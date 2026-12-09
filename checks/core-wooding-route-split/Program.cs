using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(bool instrument in new[]{false,true})
{
    var w=AtTown(29);
    if(instrument)w.Items[189].Flags|=4;
    var s=Start(w,107,117);
    Enter(s,11);
    bool applied=s.PlayedEvents.Contains(107), gave=s.PlayedEvents.Contains(117)&&(w.Items[176].Flags&4)!=0;
    if((w.RuinStates[10]&1)==0 || applied!=instrument || !gave ||
        (instrument&&!s.PlayedEvents.Where(e=>e==107||e==117).SequenceEqual(new[]{107,117})))
        throw new InvalidOperationException($"St George instrument={instrument}; {Info(s)}");
    Console.WriteLine($"St George first gate instrument189={instrument}: E107={applied}, E117/item176={gave}.");
}
foreach(bool pay in new[]{false,true})
{
    var w=AtTown(80);
    w.WorldTick=5u*48u; // No month boundary in this one-day isolated investment.
    w.Towns[80].ForceShares[1].ForceId=w.PlayerForceId;
    w.Towns[80].ForceShares[1].SharePercent=1;
    var f=w.Forces[w.PlayerForceId];
    f.SeaAreaInfluence[4]=999;
    uint gold=f.TreasuryGold, start=w.WorldTick;
    var s=Start(w,163);
    if(pay)
    {
        Enter(s,1);
        Send(s,new SelectTradeMenu(1)); Drain(s);
        if(s.Pending.Kind!=PendingKind.Amount || s.Pending.MinAmount!=450)
            throw new InvalidOperationException($"Unexpected Aceh investment quote: {Info(s)}");
        Send(s,new CommercialInvest(450)); Drain(s);
        Send(s,new SelectTradeMenu(3)); Drain(s);
    }
    bool purchased=f.TreasuryGold==gold-450 && w.WorldTick==start+48u;
    if(f.SeaAreaInfluence[4]!=(pay?1000:999)||purchased!=pay||
        w.Towns[80].ForceShares.Sum(q=>q.ForceId==w.PlayerForceId?q.SharePercent:0)!=(pay?2:1))
        throw new InvalidOperationException($"Aceh before pier pay={pay}, influence {f.SeaAreaInfluence[4]}, gold {gold}->{f.TreasuryGold}; {Info(s)}");
    Enter(s,3);
    if(s.PlayedEvents.Contains(163)!=pay || (w.Items[168].Flags&4)!=0)
        throw new InvalidOperationException($"Aceh pier pay={pay}: {Info(s)}");
    Console.WriteLine($"Aceh pay={pay}: influence {f.SeaAreaInfluence[4]}, cost {gold-f.TreasuryGold}, elapsed {w.WorldTick-start}; E163={pay}, no item168.");
}
World AtTown(int town)
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    w.Fleets[w.PlayerFleetId].CurrentTownId=(byte)town;
    w.Towns[town].TownFlags|=2;
    w.CurrentFacilityId=13;
    return w;
}
GameSession Start(World w,params int[] allowed)
{
    var snapshot=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>!allowed.Contains(i)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,snapshot,resumeFromSave:true);
    Drain(s); return s;
}
static string Info(GameSession s)=>$"tick {s.World.WorldTick}, screen {s.Pending.Screen}, events {string.Join(',',s.PlayedEvents)}";
static void Enter(GameSession s,int id){Send(s,new EnterFacility(id));Drain(s);}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {Info(s)}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<300;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog)return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
