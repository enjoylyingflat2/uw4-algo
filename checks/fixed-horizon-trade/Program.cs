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

// Current Core's true merchant replay from the same Lisbon port. Only the second
// observed cargo loop is supplied. The inn delay is a modeled setup debit, not a loop.
const int aprilSettled = 4610, aprilGold = 24333, mayReady = 6050, mayGold = 24303, mayFinished = 6767;
const int verifiedMayCashFloor = 18673, mayEndGold = 32032;
int mayDraw = mayGold - verifiedMayCashFloor;
int mayNet = 17046 - 9275 - 42; // Actual proceeds, goods and pier charges.
var may = new[]{new C.ObservedCycle(mayFinished-mayReady,mayNet,mayDraw)};
C.ObservedResult May(int deadline,int reserve=0)
    => C.EvaluateObserved(mayReady,deadline,mayGold,reserve,0,0,may);
C.ObservedResult FromApril(int deadline,int reserve=0)
    => C.EvaluateObserved(aprilSettled,deadline,aprilGold,reserve,mayReady-aprilSettled,aprilGold-mayGold,may);

if(mayDraw!=5630||mayNet!=7729||mayFinished-aprilSettled!=2157||mayEndGold-aprilGold!=7699)
    throw new Exception("Observed second loop or observed wait accounting did not reconcile");
Eq(May(mayFinished,verifiedMayCashFloor),1,mayEndGold,mayFinished,C.ObservedStop.NoMoreObservations,verifiedMayCashFloor);
Eq(May(mayFinished,verifiedMayCashFloor+1),0,mayGold,mayReady,C.ObservedStop.CashFloor,verifiedMayCashFloor+1);
Eq(May(mayFinished-1),0,mayGold,mayReady,C.ObservedStop.Deadline);
Eq(FromApril(mayFinished,verifiedMayCashFloor),1,mayEndGold,mayFinished,C.ObservedStop.NoMoreObservations,verifiedMayCashFloor);
Eq(FromApril(mayFinished,verifiedMayCashFloor+1),0,aprilGold,aprilSettled,C.ObservedStop.CashFloor,verifiedMayCashFloor+1);
Eq(FromApril(mayFinished-1),0,aprilGold,aprilSettled,C.ObservedStop.Deadline);
Eq(FromApril(9000),1,mayEndGold,mayFinished,C.ObservedStop.NoMoreObservations);

var firstObserved = B(aprilSettled);
Eq(C.EvaluateObserved(firstObserved.CompletedTick,mayFinished,firstObserved.CashGold,0,
   mayReady-aprilSettled,aprilGold-mayGold,may),1,mayEndGold,mayFinished,C.ObservedStop.NoMoreObservations);
Console.WriteLine("PASS two observed Lisbon cycles via composed calls, no third observation; May only +7,729 gold/717 ticks; April wait plus May +7,699 gold/2,157 ticks; floor 18,673.");

// Same-task comparisons are independent, never a cross-hero ranking. First Lisbon and
// May already have their own checks above. These cases do not repeat any observed trip.
C.ObservedResult ObservedLeg(int now, int by, int cash, int floor, int t, int net, int draw)
    => C.EvaluateObserved(now, by, cash, floor, 0, 0, [new(t,net,draw)]);

// Rafael, April real common Ceuta arrival versus sale there (no wait for May).
Eq(ObservedLeg(4610,4767,24333,0,157,-30,30),1,24303,4767,C.ObservedStop.NoMoreObservations);
Eq(ObservedLeg(4610,4767,24333,0,249,237,452),0,24333,4610,C.ObservedStop.Deadline);
Eq(ObservedLeg(4610,4859,24333,23882,249,237,452),0,24333,4610,C.ObservedStop.CashFloor,23882);
Eq(ObservedLeg(4610,4859,24333,23881,249,237,452),1,24570,4859,C.ObservedStop.NoMoreObservations,23881);

// Wooding: both arrive at Muscat with #189; earliest safe stop is not the most liquid.
Eq(ObservedLeg(0,722,170000,0,722,-2288,2288),1,167712,722,C.ObservedStop.NoMoreObservations);
Eq(ObservedLeg(0,722,170000,0,858,7050,5750),0,170000,0,C.ObservedStop.Deadline);
Eq(ObservedLeg(0,858,170000,164251,858,7050,5750),0,170000,0,C.ObservedStop.CashFloor,164251);
Eq(ObservedLeg(0,858,170000,164250,858,7050,5750),1,177050,858,C.ObservedStop.NoMoreObservations,164250);

// Hedram: after the shared Amsterdam one-share payment, E138 and E46 remain complete
// in either branch; selling the nonrequired iron does not award #181.
Eq(C.EvaluateObserved(961,1009,42928,0,0,0,[]),0,42928,961,C.ObservedStop.NoMoreObservations);
Eq(ObservedLeg(961,1008,42928,0,48,4158,0),0,42928,961,C.ObservedStop.Deadline);
Eq(ObservedLeg(961,1009,42928,0,48,4158,0),1,47086,1009,C.ObservedStop.NoMoreObservations);

// Li Lu: observed monopoly blocks London commerce and both cargo holds are reserved
// for story wine. No legal observed leg is supplied; unchanged cash is not a zero-profit forecast.
Eq(C.EvaluateObserved(2292,3000,23938,0,0,0,[]),0,23938,2292,C.ObservedStop.NoMoreObservations);
Console.WriteLine("PASS independent observed role bounds: Rafael Ceuta, Wooding Muscat #189, Hedram Amsterdam, Li Lu no London offer.");
