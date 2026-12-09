using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Data;

var data=BotSession.GameData.Load(args[0]);
foreach(uint phase in new[]{46u,47u})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_1.json"));
    var f=w.Fleets[w.PlayerFleetId];
    var hull=w.Ships[f.ShipInstanceIds.Single(id=>id!=Uw4Constants.NO_SHIP)];
    if(hull.SailorCount!=81) throw new InvalidOperationException("Expected Hedram's fixed 81 sailors");
    f.CurrentTownId=1; // Bristol is a fixture assumption, not an actual departure.
    w.WorldTick=w.WorldTick-w.WorldTick%48u+phase;
    uint start=w.WorldTick;
    w.PlayerFleetStatus=0;
    hull.Water=1; hull.Food=100;
    // Fixture setup only. No prompts are used until the public GameSession starts.
    var rules=new RuleBook(new RuleContext(w,data.Texts,null!,GameOptions.Original));
    var route=rules.Sailing.Routes.Routes.Single(x=>x.Id==161);
    rules.Sailing.MarkDeparting();
    int target=route.Waypoints.Count+1;
    var (x,y)=rules.Sailing.AutoNode(route,target);
    var (px,py)=rules.Sailing.AutoNode(route,target-1);
    f.PosX=x-Math.Sign(x-px); f.PosY=y-Math.Sign(y-py);
    rules.Sailing.DepartAuto(route);
    f.AutoSailWaypointIndex=(byte)target;
    var s=GameSession.StartInTown(w,data.Texts,GameOptions.Original);
    var response=s.Submit(new SailStep(1));
    bool early=phase==46u;
    if(!response.Accepted || w.WorldTick!=start+1 || hull.Water!=(early?1:0) ||
        f.CurrentTownId!=(early?61:1) || (f.AutoSailRouteId==161)!=early)
        throw new InvalidOperationException($"phase {phase}: {response.Reason}, tick {w.WorldTick}, port {f.CurrentTownId}, water {hull.Water}, auto {f.AutoSailRouteId}, pending {s.Pending.Screen}");
    Console.WriteLine($"Phase {phase}: tick {start}->{w.WorldTick}, town {f.CurrentTownId}, water {hull.Water}, food {hull.Food}, route {f.AutoSailRouteId}, pending {s.Pending.Screen}");
}
