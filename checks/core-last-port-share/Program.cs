using System.Reflection;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Bot.Harness;
using Uw4.Data;

var data=BotSession.GameData.Load(args[0]);
var rulesProperty=typeof(GameSession).GetProperty("Rules",BindingFlags.Instance|BindingFlags.NonPublic)!;
const int enemy=18, capital=61, enemyFleet=22, staff=5;
foreach(var mode in new[]{"invest","bad-mouth-success","bad-mouth-failure"})
{
    var world=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    // Isolate the endpoint of an existing campaign; no full campaign, and do not read/change the random state.
    foreach(var town in world.Towns)
        foreach(var slot in town.ForceShares.Where(s=>s.ForceId==enemy))
        { slot.ForceId=Uw4Constants.NO_FORCE; slot.SharePercent=0; }
    foreach(var slot in world.Towns[capital].ForceShares)
    { slot.ForceId=Uw4Constants.NO_FORCE; slot.SharePercent=0; }
    var rows=world.Towns[capital].ForceShares;
    rows[0].ForceId=(byte)world.PlayerForceId; rows[0].SharePercent=99;
    rows[1].ForceId=enemy; rows[1].SharePercent=1;
    world.Towns[capital].TownFlags |= 2;
    int a=Math.Min((int)world.PlayerForceId,enemy), b=Math.Max((int)world.PlayerForceId,enemy);
    world.Forces[a].DiplomaticStates[b]=2;
    var opponent=world.Forces[enemy];
    if(opponent.CapitalTownId!=capital || opponent.TreasuryGold<1000 ||
        (world.Fleets[enemyFleet].NavigationFlags&1)!=0) throw new InvalidOperationException("Wrong force fixture");
    var session=GameSession.StartInTown(world,data.Texts,GameOptions.Original);
    var rules=(RuleBook)rulesProperty.GetValue(session)!;
    if(mode=="invest")
    {
        // Same share recalculation and flags as commercial investment, not its spend/UI flow.
        rules.Shares.RecalcTownShares(capital,world.PlayerForceId,1,applyDiplo:false,applyInfluence:true);
    }
    else
    {
        var actor=world.GetPerson(staff);
        var leader=world.GetPerson(opponent.LeaderPersonId);
        actor.Stats[3]=actor.Stats[5]=(byte)(mode=="bad-mouth-success"?100:0);
        leader.Stats[3]=leader.Stats[5]=(byte)(mode=="bad-mouth-success"?0:100);
        actor.State=leader.State=0; actor.PersonType=leader.PersonType=3;
        Array.Fill(actor.EquippedItems,(byte)209);
        Array.Fill(leader.EquippedItems,(byte)209);
        var e=rules.Schemes.PlanEstimate(staff,enemy);
        if(mode=="bad-mouth-success"?e<140:e>40) throw new InvalidOperationException($"Outcome would not be certain: {e}");
        foreach(var s in world.SchemeSlots) s.Kind=SchemeRules.EmptyKind;
        var slot=world.SchemeSlots[0];
        slot.Kind=8; slot.ForceA=(byte)world.PlayerForceId; slot.ForceB=enemy;
        slot.LeaderOfForceA=staff; slot.TargetTownId=capital; slot.ExpireTick=world.WorldTick;
        await rules.Schemes.DailySettleAsync();
    }
    int beforeAfter=world.Towns[capital].ForceShares.Where(s=>s.ForceId==enemy).Sum(s=>s.SharePercent);
    bool dissolved=opponent.CapitalTownId==Uw4Constants.NO_TOWN;
    bool expected=mode=="bad-mouth-success";
    if(dissolved!=expected || beforeAfter!=(expected?0:1)) throw new InvalidOperationException($"{mode}: share={beforeAfter}, dissolved={dissolved}");
    Console.WriteLine($"{mode}: enemy share {beforeAfter}%, dissolved {dissolved}");
}
