using C = Uw4.Algo.Calculators.FixedHorizonTradeComparison;

void Check(string name, int horizon, C.Route baseline, C.Route candidate, C.Result expected)
{
    var got=C.Evaluate(horizon,baseline,candidate);
    if(got!=expected) throw new Exception($"{name}: expected {expected}; got {got}");
    Console.WriteLine($"PASS {name}");
}
Check("five cargo cannot pay entry plus one-loop delay",100,new(10,9100),new(10,9610,10,3075),new(10,9,91000,83415,0,null));
Check("ten cargo delay boundary",100,new(10,13862),new(10,16942,10,3075),new(10,9,138620,149403,10,13858));
Check("twenty-five cargo delay boundary",100,new(10,21822),new(10,30141,10,3075),new(10,9,218220,268194,20,53049));
Check("cost paid even after horizon",5,new(10,100),new(10,-1,6,1),new(0,0,0,-1,null,0));
Check("negative returns can be avoided by delaying",10,new(10,0),new(2,-3,0,0),new(1,5,0,-15,10,null));
Check("exact whole loop tie",10,new(10,1),new(5,2,5,1),new(1,1,1,1,5,1));
Check("different clocks and both setup charges",12,new(5,9,2,1),new(4,11,1,8),new(2,2,17,14,0,5));
try
{
    _=C.Evaluate(10,new(0,1),new(3,2));
    throw new Exception("Expected invalid loop duration to fail");
}
catch(ArgumentOutOfRangeException){ Console.WriteLine("PASS invalid loop duration"); }
