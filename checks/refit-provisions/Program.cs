using static Uw4.Algo.Calculators.RefitProvisionProjection;
int count = 0;
void Verify(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    count++;
    Console.WriteLine($"PASS {name}");
}
var shrink = Evaluate([new(0, 2, 150, 150)], 50, 120, 120);
Verify(shrink.Hulls[0] == new HullResult(0,200,100,100,true) &&
       shrink.DiscardedWater == 50 && shrink.DiscardedFood == 50 && !shrink.MeetsRequestedReserve,
       "shrinking a hold can rule out the same reserve target");
var deficit = Evaluate([new(0,1,20,65),new(1,1,0,65)], 50);
Verify(deficit.Hulls.SequenceEqual(new HullResult[] {new(0,100,20,80,true),new(1,100,0,50,true)}) &&
       deficit.DiscardedWater == 0 && deficit.DiscardedFood == 0, "water shortage is backfilled with food");
var reordered = Evaluate([new(1,1,0,65),new(0,1,20,65)], 50);
Verify(reordered.Hulls.SequenceEqual(deficit.Hulls), "active fleet slot order is stable");
var foodDeficit = Evaluate([new(2,1,80,20)], 50);
Verify(foodDeficit.TotalWater == 80 && foodDeficit.TotalFood == 20, "food shortage is backfilled with water");
var reserve = Evaluate([new(0,1,50,50,51,0),new(2,1,50,50)], 50, 100, 100);
Verify(!reserve.Hulls[0].MeetsRequestedReserve && reserve.Hulls[1].MeetsRequestedReserve &&
       reserve.TotalWater == 100 && reserve.TotalFood == 100 && !reserve.MeetsRequestedReserve,
       "fleet total does not erase per-hull caller thresholds");
var empty = Evaluate([], 50, 1, 0);
Verify(empty.Hulls.Count == 0 && !empty.MeetsRequestedReserve && empty.TotalWater == 0, "empty active fleet");
Console.WriteLine($"Summary: {count} passed.");
