using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Core.Tests.Infrastructure;
using Uw4.Data;

namespace Uw4.Core.Tests.Unit;

public sealed class DotBPublicAutoSailMidnightTests
{
    private readonly ITestOutputHelper _output;
    public DotBPublicAutoSailMidnightTests(ITestOutputHelper output) => _output = output;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DebitsMidnightBeforePublicArrival(bool exhaustWater)
    {
        var w = WorldStore.Load(Path.Combine(RepoPaths.Saves, "feat_midgame_deck_autosail.json"));
        var f = w.Fleets[w.PlayerFleetId];
        var rules = new RuleBook(new RuleContext(w, BaseWorldCache.Texts, new YesNoQueuePrompt(), GameOptions.Original));
        var route = rules.Sailing.Routes.Routes.First(r => r.StartTownId != r.EndTownId && (r.StartTownId == f.CurrentTownId || r.EndTownId == f.CurrentTownId));
        var hulls = f.ShipInstanceIds.Select(id => w.Ships[id]).ToArray();
        Assert.Equal(5, hulls.Length);
        foreach (var s in hulls) { s.Water = exhaustWater ? (ushort)1 : (ushort)100; s.Food = 100; }
        w.WorldTick = w.WorldTick - w.WorldTick % 48u + 47u;
        var start = w.WorldTick;
        var origin = f.CurrentTownId;
        w.PlayerFleetStatus = 0;
        rules.Sailing.MarkDeparting();
        var target = route.Waypoints.Count + 1;
        var (x, y) = rules.Sailing.AutoNode(route, target);
        var (px, py) = rules.Sailing.AutoNode(route, target - 1);
        f.PosX = x - Math.Sign(x - px);
        f.PosY = y - Math.Sign(y - py);
        rules.Sailing.DepartAuto(route);
        f.AutoSailWaypointIndex = (byte)target;
        var expectedTown = rules.Sailing.AutoSailLegEnd(route);

        var session = GameSession.StartInTown(w, BaseWorldCache.Texts, GameOptions.Original);
        Assert.True(session.Submit(new SailStep(1)).Accepted);
        Assert.Equal(start + 1u, w.WorldTick);
        _output.WriteLine($"exhaustWater={exhaustWater} worldtick {start}->{w.WorldTick}, route {route.Id}, port {origin}->{f.CurrentTownId}, water {hulls.Sum(s=>(int)s.Water)}, food {hulls.Sum(s=>(int)s.Food)}, state {session.Pending.Kind}, position ({f.PosX},{f.PosY}), target ({x},{y}), auto route {f.AutoSailRouteId}");
        Assert.True(hulls.Sum(s => (int)s.Food) < hulls.Length * 100);
        Assert.NotEqual(0, f.NavigationFlags & 8);
        if (exhaustWater)
        {
            Assert.Equal(0, hulls.Sum(s => (int)s.Water));
            Assert.Equal(origin, f.CurrentTownId);
        }
        else
        {
            Assert.InRange(hulls.Sum(s => (int)s.Water), 1, hulls.Length * 100 - 1);
            Assert.Equal((x,y), (f.PosX,f.PosY));
            Assert.Equal((byte)expectedTown, f.CurrentTownId);
            Assert.Equal(PendingKind.YesNo, session.Pending.Kind);
        }
    }
}
