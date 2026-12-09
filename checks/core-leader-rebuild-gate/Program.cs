using System.Reflection;
using System.Text.Json;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Algo.Calculators;
using Uw4.Bot.Harness;
using Uw4.Data;
using Result = Uw4.Algo.Calculators.LeaderFleetRebuildGate.Result;
var data = BotSession.GameData.Load(args[0]);
using var fleetData=JsonDocument.Parse(File.ReadAllText(Path.Combine(data.DataDir,"scenario_fleet_templates.json")));
var templateRows=fleetData.RootElement.GetProperty("by_protagonist").GetProperty("5").EnumerateArray().ToArray();
var rulesProperty = typeof(GameSession).GetProperty("Rules", BindingFlags.Instance|BindingFlags.NonPublic)!;
var priceMethod = typeof(NavalBattleRules).GetMethod("CalcShipBaseValue",BindingFlags.Instance|BindingFlags.NonPublic)!;
int checks=0;
void Check(bool condition, string name)
{
    if(!condition) throw new InvalidOperationException(name);
    checks++;
}
Check(LeaderFleetRebuildGate.Evaluate(true, null, null, 2000, false, false)==Result.Unknown,"Unknown treasury");
Check(LeaderFleetRebuildGate.Evaluate(true, 0, 1000, null, false, false)==Result.CannotRebuild,"No money even if price unavailable");
Check(LeaderFleetRebuildGate.Evaluate(true, 0, 1000, 2000, false, null)==Result.Unknown,"Unknown donors");
Check(LeaderFleetRebuildGate.Evaluate(null, 9999, null, 2000, false, true)==Result.Unknown,"Unknown capital");
Check(LeaderFleetRebuildGate.Evaluate(true, null, null, null, true, false)==Result.CannotRebuild,"Known no template or donor");
Check(LeaderFleetRebuildGate.Evaluate(false, 9999, null, 2000, false, true)==Result.CannotRebuild,"Capital gate precedes funding");
foreach(var (forceId, fleetId, which) in new[]{(18,22,"equal"),(18,22,"plus-one"),(19,23,"donor")})
{
    // Isolated post-wipe fixtures from the checked-in initial world. No new seed and no battle simulation.
    var world=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    var session=GameSession.StartInTown(world,data.Texts,GameOptions.Original);
    var rules=(RuleBook)rulesProperty.GetValue(session)!;
    var force=world.Forces[forceId];
    var leader=world.Fleets[fleetId];
    if(leader.CommanderPersonId!=force.LeaderPersonId) throw new InvalidOperationException("Wrong leader fixture");
    uint cheapest=templateRows.Single(x=>x.GetProperty("fleet_id").GetInt32()==fleetId)
        .GetProperty("ship_instance_ids").EnumerateArray().Select(x=>x.GetInt32())
        .Where(code=>code>=100 && code!=Uw4Constants.NO_SHIP)
        .Min(code=>checked((uint)(long)priceMethod.Invoke(rules.NavalBattle,new object[]{code})!));
    bool eligible=world.Fleets.Where((_,i)=>i!=fleetId && i!=world.PlayerFleetId)
        .Any(f=>f.CommanderPersonId!=Uw4Constants.NO_PERSON && world.GetPerson(f.CommanderPersonId).ForceId==forceId && (f.NavigationFlags&1)==0 && f.ShipInstanceIds[0]!=Uw4Constants.NO_SHIP);
    if(eligible!=(which=="donor")) throw new InvalidOperationException("Unexpected donor fixture");
    force.TreasuryGold=which=="donor" ? 0 : cheapest+1000+(which=="plus-one"?1u:0u);
    uint gold=force.TreasuryGold;
    Array.Fill(leader.ShipInstanceIds,(byte)Uw4Constants.NO_SHIP);
    Array.Fill(leader.MobileShipIds,(byte)Uw4Constants.NO_MOBILE_SHIP);
    leader.NavigationFlags |= 1;
    var expected=LeaderFleetRebuildGate.Evaluate(true,gold,gold,cheapest,false,eligible);
    bool rebuilt=rules.NpcFleets.HandleFleetWiped(fleetId);
    Check(expected==(rebuilt ? Result.CanRebuild : Result.CannotRebuild) &&
        rebuilt==(which!="equal") && rebuilt==(force.CapitalTownId!=Uw4Constants.NO_TOWN),
        $"Core comparison {forceId} {which}, predicted {expected}, actual {rebuilt}");
    Console.WriteLine($"force {forceId}, cash {gold}, cheapest template {cheapest}, donor {eligible}: {expected}");
}
Console.WriteLine($"{checks} checks passed (including 3 isolated Core settlements).");
