using P = Uw4.Algo.Calculators.AutoSailMovementProjection;
using Point = Uw4.Algo.Calculators.AutoSailMovementProjection.Point;

int passed = 0;
void Check(string name, Point[] nodes, int target, Point from, int budget, Point position, int? next, bool arrived)
{
    var result = P.Evaluate(nodes, target, from, budget);
    if (result != new P.Result(position, next, arrived))
        throw new Exception($"{name}: got {result}, expected {position}, next {next}, arrived {arrived}");
    Console.WriteLine($"PASS {name}");
    passed++;
}

Point[] abc = [new(0, 0), new(10, 0), new(30, 0)];
Check("interpolate from existing position", abc, 1, new(2,0), 4, new(6,0), 1, false);
Check("exact intermediate budget rolls position back", abc, 1, new(0,0), 10, new(0,0), 2, false);
Check("next tick sees distance from previous waypoint", abc, 2, new(0,0), 10, new(30,0), null, true);
Check("nonzero residual still uses tick entry position", abc, 1, new(0,0), 11, new(21,0), 2, false);
Check("terminal exact and overshoot both snap", abc, 2, new(15,0), 23, new(30,0), null, true);
Check("multiple nodes without resetting local position",
    [new(0,0),new(4,0),new(10,0),new(30,0)],1,new(0,0),8,new(22,0),3,false);
Check("zero length intermediate still costs one",
    [new(1,2),new(1,2),new(12,2)],1,new(1,2),4,new(4,2),2,false);
Check("diagonal integer root and signed truncation",
    [new(-7,-8),new(0,0)],1,new(-7,-8),4,new(-4,-4),1,false);
Console.WriteLine($"{passed} movement checks passed.");
