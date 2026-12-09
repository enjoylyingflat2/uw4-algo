using static Uw4.Algo.Calculators.DailyProvisionProjection;
int count = 0;
void Verify(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    count++;
    Console.WriteLine($"PASS {name}");
}
var uneven = Evaluate([new(0,0,0,2,2),new(1,6,6,2,2),new(2,6,6,2,2)], true);
Verify(uneven.Hulls.Select(h=>h.WaterAfter).SequenceEqual(new[]{0,2,4}) &&
       uneven.Hulls.Select(h=>h.FoodAfter).SequenceEqual(new[]{0,2,4}) &&
       uneven.ShortageFatigueContribution == 3 && uneven.TotalUnmetFoodDemand == 0 &&
       uneven.TotalUnmetWaterDemand == 0, "borrowed enough but local shortage fatigue applies");
var reordered = Evaluate([new(2,6,6,2,2),new(0,0,0,2,2),new(1,6,6,2,2)], true);
Verify(reordered.Hulls.SequenceEqual(uneven.Hulls), "donor stays in fleet-slot order irrespective of caller order");
var balanced = Evaluate([new(0,4,4,2,2),new(1,4,4,2,2),new(2,4,4,2,2)], true);
Verify(balanced.Hulls.All(h=>h.WaterAfter==2 && h.FoodAfter==2) && balanced.ShortageFatigueContribution==0,
       "even supply avoids local shortage");
var rats = Evaluate([new(0,0,0,0,1),new(1,0,21,0,0)], true, true);
Verify(rats.TotalFood==19 && rats.TotalRatFoodLoss==1 && rats.ShortageFatigueContribution==1 &&
       rats.TotalUnmetFoodDemand==0, "rat loss follows earlier hull's borrowing");
var dock = Evaluate([new(0,0,0,0,1),new(1,0,21,0,0)], false, true);
Verify(dock.TotalFood==21 && dock.TotalRatFoodLoss==0 && dock.ShortageFatigueContribution==0,
       "no provisions consumed in port");
var unmet = Evaluate([new(1,0,0,2,0),new(3,1,0,0,0)], true);
Verify(unmet.TotalUnmetWaterDemand==1 && unmet.TotalWater==0 && unmet.ShortageFatigueContribution==1,
       "tracks genuinely unpaid demand across empty slots");
Console.WriteLine($"Summary: {count} passed.");
