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

int[] sailors = [71, 80, 64];
var h14 = Uw4.Algo.Calculators.NominalProvisionHorizon.Evaluate(1542, 14298 % 48, 700,700,sailors,true,true);
var h18 = Uw4.Algo.Calculators.NominalProvisionHorizon.Evaluate(1644, 14392 % 48, 900,900,sailors,true,true);
Verify(h14.Known && h14.Midnights==33 && h14.Water?.Minimum==0 && h14.Water?.Maximum==7 &&
      h14.MinimumStartPerResourceForPositiveFleetTotal==760,"14-room exact historical phase: 33 nights, 0..7, floor for guaranteed positive 760");
Verify(h18.Known && h18.Midnights==35 && h18.Food?.Minimum==95 && h18.Food?.Maximum==165 &&
      h18.MinimumStartPerResourceForPositiveFleetTotal==806,"18-room exact historical phase: 35 nights, 95..165, floor for guaranteed positive 806");
var beforeMidnight=Uw4.Algo.Calculators.NominalProvisionHorizon.Evaluate(1,46,23,23,sailors,true,true);
var onMidnight=Uw4.Algo.Calculators.NominalProvisionHorizon.Evaluate(1,47,23,23,sailors,true,true);
Verify(beforeMidnight.Midnights==0 && beforeMidnight.Water?.Minimum==23 &&
      onMidnight.Midnights==1 && onMidnight.Water?.Minimum==0 && onMidnight.Water?.Maximum==2 &&
      onMidnight.MinimumStartPerResourceForPositiveFleetTotal==24,"One tick and one phase apart: only the second ends on the midnight");
var stale=Uw4.Algo.Calculators.NominalProvisionHorizon.Evaluate(1644,40,900,900,sailors,false,true);
var hazard=Uw4.Algo.Calculators.NominalProvisionHorizon.Evaluate(1644,40,900,900,sailors,true,false);
var phaseUnknown=Uw4.Algo.Calculators.NominalProvisionHorizon.Evaluate(1644,null,900,900,sailors,true,true);
Verify(!stale.Known && stale.Water==null && !hazard.Known && hazard.Food==null &&
      !phaseUnknown.Known && phaseUnknown.Midnights==null,"Stale crew, abnormal consumption, or missing phase stays unknown");
Console.WriteLine($"Summary: {count} passed.");
