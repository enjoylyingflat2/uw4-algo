using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Bot.Harness;

const int sofala=34, ruin=11, region=2;
var data=BotSession.GameData.Load(args[0]);
foreach(bool angry in new[]{false,true})
{
    var world=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    world.Fleets[world.PlayerFleetId].CurrentTownId=sofala;
    world.Towns[sofala].TownFlags |= 2; // The fixture begins on the town screen after docking.
    if(angry) world.Towns[sofala].TownFlags |= 4;
    world.CurrentFacilityId=13;
    int starting=world.Forces[world.PlayerForceId].SeaAreaInfluence[region];
    if((world.RuinStates[ruin]&1)!=0 || world.Towns[sofala].ForceShares.Any(s=>s.ForceId==world.PlayerForceId&&s.SharePercent>0))
        throw new InvalidOperationException("Expected initial ruin and zero share");
    var s=GameSession.StartGame(world,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,EventStateSnapshot.Fresh);
    Drain(s);
    Send(s,new EnterFacility(9));
    Drain(s);
    bool seen=(world.RuinStates[ruin]&1)!=0;
    var gain=world.Forces[world.PlayerForceId].SeaAreaInfluence[region]-starting;
    if(seen==angry || gain!=(angry?0:10) ||
        !s.DialogLog.Any(l=>l.MsgId==(angry?141:297)) || s.PlayedEvents.Any(n=>n is 124 or 190 or 191 or 192 or 195 or 196 or 221))
        throw new InvalidOperationException($"Anger {angry}: discovered {seen}, gain {gain}; events {string.Join(',',s.PlayedEvents)}; dialog {string.Join(',',s.DialogLog.Select(l=>l.MsgId))}");
    Console.WriteLine($"Sofala angry={angry}: discovered={seen}, gained={gain}; no mask quest, no proof award.");
}
static void Send(GameSession s,PlayerAction action)
{
    var r=s.Submit(action);
    if(!r.Accepted) throw new InvalidOperationException($"{action}: {r.Reason}, {s.Pending.Screen}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<200;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
