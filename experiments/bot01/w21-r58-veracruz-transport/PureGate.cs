using System.Text.Json;
var a = new {tick=17887u,n=13163283,sig="fixture-equals"};
var b = new {tick=17887u,n=13163283,sig="fixture-equals"};
void Test(string name,bool pass)
{
    Console.WriteLine($"{name}: {(pass?"PASS":"FAIL")}");
    if(!pass) Environment.Exit(2);
}
Test("two independent equal snapshots pass", !ReferenceEquals(a,b)&&a.Equals(b));
Test("tick alone changed rejects", !a.Equals(new{tick=17888u,n=13163283,sig="fixture-equals"}));
Test("operation count alone changed rejects", !a.Equals(new{tick=17887u,n=13163284,sig="fixture-equals"}));
Test("rule signature alone changed rejects", !a.Equals(new{tick=17887u,n=13163283,sig="fixture-other"}));
var row=File.ReadLines(args[0]).Single(s=>s.StartsWith("[R57] t=17887 n=13163283 first normal K8 / shipyard gate "));
using var doc=JsonDocument.Parse(row[row.IndexOf('{')..]);
var x=doc.RootElement;
int N(JsonElement e,string k)=>e.GetProperty(k).GetInt32();
bool B(JsonElement e,string k)=>e.GetProperty(k).GetBoolean();
var ks=x.GetProperty("k8").EnumerateArray().Select(e=>(N(e,"slot"),N(e,"p"),N(e,"actor"),N(e,"expire"),N(e,"due"),N(e,"estimate"))).ToArray();
Test("archived four native K8 slots match exact expected fork",ks.SequenceEqual(new[]{(5,70,3,17887,17904,360),(6,65,3,17983,18000,360),(7,66,3,17935,17952,360),(8,65,3,17983,18000,360)}));
var ports=x.GetProperty("shares").EnumerateArray().Select(e=>(N(e,"p"),N(e,"us"),N(e,"f19"),N(e,"flags"))).ToArray();
Test("archived T65/T66/T70 canonical shares and war match",ports.SequenceEqual(new[]{(65,96,4,3),(66,99,1,3),(70,97,3,3)})&&N(x,"cap")==65&&N(x,"rel")==2);
Test("one native 96-tick construction before due; two reach due",N(x,"latest")==18000&&17887+96<N(x,"latest")&&17887+192>=N(x,"latest")&&N(x,"count")==2);
var ss=x.GetProperty("ships").EnumerateArray().ToArray();
Test("native 94 crew can allocate 74/8/6/6 without changing necessary crewing",N(ss[0],"sid")==9&&N(ss[1],"sid")==8&&N(ss[0],"req")==74&&N(ss[1],"req")==6&&N(ss[1],"fig")==114&&N(ss[0],"crew")==84&&N(ss[1],"crew")==10&&74+8+6+6==84+10);
Test("archived 3-type offer, harbour, material and spend gates",B(x,"fit")&&B(x,"dock")&&N(x.GetProperty("offer"),"Price")==13400&&N(x,"days")==2&&N(x,"freeSlots")>=2&&N(x,"water")>=28&&N(x,"fatigue")<80&&N(x,"gold")>N(x,"maxOutlay")+320000);
using var specs=JsonDocument.Parse(File.ReadAllText(args[1]));
var stock=specs.RootElement.GetProperty("ship_build_specs").EnumerateArray().Single(s=>N(s,"id")==3);
Test("pinned stock cannon 1 and two ordinary changeable room positions",N(stock,"base_cannon_id")==1&&stock.GetProperty("default_cabins")[10].GetInt32()==10&&stock.GetProperty("default_cabins")[17].GetInt32()==10);
Console.WriteLine("No game assembly, assets runtime, or game process used by this unit.");
