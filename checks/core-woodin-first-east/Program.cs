using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Bot.Harness;

var data=BotSession.GameData.Load(args[0]);
foreach(var (influence,explored,expected) in new[]{(1000,true,false),(1999,true,false),(2000,false,false),(2000,true,true)})
{
    var s=Start(48,influence,explored);
    Enter(s,4); // Brunei tavern, a non-#81 Southeast Asia town.
    Check(s.PlayedEvents.Contains(229)==expected,s,$"E229 at influence {influence}, ruin {explored}");
    Console.WriteLine($"E229 at influence {influence}, ruin {explored}: {expected}");
}
var half=Start(47,1000,true);
half.World.Items[168].Flags |= 4; // Fixture: E164 material already legally obtained on this visit.
Enter(half,11);
Check(half.PlayedEvents.Contains(169) && half.Pending.Screen==ScreenId.EventChoiceMenu,half,
    "E169 opens its minigame from #168 even at 1000");
foreach(var both in new[]{false,true})
{
    var pier=Start(48,1000,true);
    pier.World.Items[185].Flags |= 4;
    if(both) pier.World.Items[178].Flags |= 4;
    Enter(pier,3);
    Check(pier.PlayedEvents.Contains(259)==both,pier,$"E259 requires both materials; both={both}");
}
Console.WriteLine("At 1000, E169 opens from #168. E259 stays closed with #185 alone, opens with both materials. Seven fixture comparisons passed.");

GameSession Start(byte town,int influence,bool explored)
{
    // Only arrange a fixed regional visit in a local in-memory copy; no seed change or sailing.
    var world=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    world.Fleets[world.PlayerFleetId].CurrentTownId=town;
    world.Towns[town].TownFlags |= 2;
    world.CurrentFacilityId=13;
    world.Forces[world.PlayerForceId].SeaAreaInfluence[4]=(ushort)influence;
    world.RuinStates[24]=(byte)(explored?1:0);
    return GameSession.StartGame(world,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,EventStateSnapshot.Fresh);
}
void Enter(GameSession s,int facility)
{
    Drain(s);
    Check(s.Pending.Screen==ScreenId.TownSceneView,s,"Town fixture");
    var result=s.Submit(new EnterFacility(facility));
    Check(result.Accepted,s,$"Facility {facility}: {result.Reason}");
    Drain(s);
}
void Drain(GameSession s)
{
    for(int i=0;i<200;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        Check(s.Submit(new AdvanceDialog()).Accepted,s,"Advance fixed dialogue");
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
void Check(bool pass,GameSession s,string label)
{
    if(!pass) throw new InvalidOperationException($"{label}: {s.Pending.Kind}/{s.Pending.Screen} event(s) {string.Join(',',s.PlayedEvents)}");
}
