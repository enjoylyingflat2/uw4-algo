using Gem01Runner;
var cases=new (string label,uint t,int n,bool street,R64GateDecision want)[]{
    ("earlier tick/ops",29255,13433131,true,R64GateDecision.Wait),
    ("real same-tick InnMenu EventDialog; do not arm",29303,13433180,false,R64GateDecision.Wait),
    ("same tick earlier n even if in street",29303,13433193,true,R64GateDecision.Wait),
    ("exact ordered pair true T1 street",29303,13433194,true,R64GateDecision.Arm),
    ("exact pair non-street cannot arm",29303,13433194,false,R64GateDecision.WrongStreet),
    ("later tick cannot arm even if n smaller",29304,13433180,true,R64GateDecision.Rejected),
    ("later n cannot arm even when same t",29303,13433195,true,R64GateDecision.Rejected),
    ("later n cannot arm even when earlier t",29302,13433195,true,R64GateDecision.Rejected)
};
foreach(var (label,t,n,street,want) in cases){
    var r=R64ClockGate.AtStart(t,n,street);
    Console.WriteLine($"{label}: {t}/{n} street={street} result={r} expected={want} {(r==want?"PASS":"FAIL")}");
    if(r!=want)return 1;
}
foreach(var (t,n,want) in new (uint,int,bool)[]{ (30454,13433415,false),(30455,13433415,false),(30455,13433416,true),
        (30456,13433415,true),(30455,13433417,true),(30454,13433417,true) }){
    bool r=R64ClockGate.EndReachedOrPassed(t,n);
    Console.WriteLine($"end ordered pair: {t}/{n} result={r} expected={want} {(r==want?"PASS":"FAIL")}");
    if(r!=want)return 2;
}
return 0;
