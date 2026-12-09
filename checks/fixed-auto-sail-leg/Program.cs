using P = Uw4.Algo.Calculators.FixedAutoSailLegProjection;
using Point = Uw4.Algo.Calculators.AutoSailMovementProjection.Point;
var nightly = new Dictionary<int, P.Midnight> { [48] = new([new(0,2,2)]) };
var noMidnight = new Dictionary<int,P.Midnight>();
int passed = 0;
void Check(string label,int water,int food,int distance,int[] budgets,
    IReadOnlyDictionary<int,P.Midnight> demand,P.Stop stop,int tick,int x,int finalWater,int finalFood,int? next)
{
    var actual=P.Evaluate(46,[new(0,0),new(distance,0)],1,new(0,0),[new(0,water,food)],budgets,demand);
    if (actual.Reason!=stop || actual.WorldTick!=tick || actual.ElapsedTicks!=tick-46 ||
        actual.Position!=new Point(x,0) || actual.NextTargetIndex!=next ||
        actual.Stocks.Single()!=new P.Stock(0,finalWater,finalFood))
        throw new Exception($"{label}: {actual}, stock {actual.Stocks.Single()}");
    Console.WriteLine($"PASS {label}");
    passed++;
}
Check("46 -> 48 debit before terminal",50,50,8,[4,4],nightly,P.Stop.Arrived,48,8,48,48,null);
Check("water zero cancels before terminal",2,50,8,[4,4],nightly,P.Stop.OutOfSupply,48,4,0,48,null);
Check("food zero cancels before terminal",50,2,8,[4,4],nightly,P.Stop.OutOfSupply,48,4,48,0,null);
Check("arrival before midnight",50,50,4,[4,4],noMidnight,P.Stop.Arrived,47,4,50,50,null);
Check("forecast exhausted",50,50,8,[4],nightly,P.Stop.ForecastEnded,47,4,50,50,1);
Check("unknown midnight demand",50,50,8,[4,4],noMidnight,P.Stop.MissingMidnightScenario,47,4,50,50,1);
Console.WriteLine($"{passed} fixed-leg checks passed.");
