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

var a=new[]{new C.ObservedCycle(718,2962,1614)};
var b=new[]{new C.ObservedCycle(723,8807,5814)};
const int start=3743, gold=28026;
C.ObservedResult A(int end,int reserve=0)=>C.EvaluateObserved(start,end,gold,reserve,0,0,a);
C.ObservedResult B(int end,int reserve=0,int funds=gold)=>C.EvaluateObserved(start,end,funds,reserve,144,12500,b);
void Eq(C.ObservedResult x, int loops, long cash, int t, C.ObservedStop reason, int reserve=0)
{
 if(x!=new C.ObservedResult(loops,cash,Math.Max(0,cash-reserve),t,reason))throw new Exception(x.ToString());
 Console.WriteLine(x);
}
Eq(A(4610),1,30988,4461,C.ObservedStop.NoMoreObservations);
Eq(B(4610),1,24333,4610,C.ObservedStop.NoMoreObservations);
Eq(B(4609),0,28026,3743,C.ObservedStop.Deadline);
Eq(B(9000,9712),1,24333,4610,C.ObservedStop.NoMoreObservations,9712);
Eq(B(9000,9713),0,28026,3743,C.ObservedStop.CashFloor,9713);
Eq(B(9000,0,12499),0,12499,3743,C.ObservedStop.CashFloor);
Eq(A(9000),1,30988,4461,C.ObservedStop.NoMoreObservations);
Eq(C.EvaluateObserved(start,9000,gold,0,0,0,Array.Empty<C.ObservedCycle>()),0,28026,3743,C.ObservedStop.NoMoreObservations);

Eq(C.EvaluateObserved(10,99,20,5,0,0,new[]{new C.ObservedCycle(5,-3,3),new C.ObservedCycle(6,9,12)}),
   2,26,21,C.ObservedStop.NoMoreObservations,5);
try
{
    _=C.EvaluateObserved(10,99,20,5,0,0,new[]{new C.ObservedCycle(5,-4,3)});
    throw new Exception("Expected invalid observed draw to fail");
}
catch(ArgumentException){ Console.WriteLine("PASS invalid observed cash draw"); }
Eq(C.EvaluateObserved(10,99,20,6,0,0,new[]{new C.ObservedCycle(5,-3,3),new C.ObservedCycle(6,9,12)}),
   1,17,15,C.ObservedStop.CashFloor,6);
