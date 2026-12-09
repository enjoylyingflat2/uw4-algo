using static Uw4.Algo.Calculators.AutoSailBudgetProjection;
int count = 0;
void Verify(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    count++;
    Console.WriteLine($"PASS {name}");
}
var fleet = new ActiveHull[] {
    new(0,120,120,48,48,40,40,true),
    new(1,120,120,48,48,40,40,true),
    new(2,120,120,48,48,40,40)
};
var full = Evaluate(fleet,0,0,800,2,49);
Verify(full.Budget==20 && full.SquarePower==240 && full.ForeAndAftPower==96 && full.RowingBonus==2, "full crew with rowing outside the headwind band");
Verify(Evaluate(fleet,96,0,800,2,49).Budget==7 && Evaluate(fleet,160,0,800,2,49).IsHeadwind, "headwind inclusive endpoints");
Verify(!Evaluate(fleet,95,0,800,2,49).IsHeadwind && !Evaluate(fleet,161,0,800,2,49).IsHeadwind &&
       Evaluate(fleet,0,160,800,2,49).WindDifference==96, "angle convention wraps and respects edges");
var half = fleet.Select(h=>h with {CurrentCrew=20}).ToArray();
Verify(Evaluate(half,0,0,800,2,49).Budget==15 && Evaluate(half,96,0,800,2,49).Budget==5, "half crew reduction");
Verify(Evaluate(fleet,0,0,800,2,50).Budget==18 && Evaluate(fleet,0,0,800,2,50,true).Budget==20, "rowing fatigue boundary and battle context");
Verify(Evaluate(fleet,0,0,0,2,50).Budget==4 && Evaluate([],0,0,0,0,0).Budget==4, "minimum is not proof of lawful departure");
var fractions = Evaluate([new(0,1,0,0,0,1,1),new(1,0,2,0,0,1,1)],0,0,0,0,50);
Verify(fractions.SquarePower==0, "round the independent mast averages first");
Console.WriteLine($"Summary: {count} passed.");
