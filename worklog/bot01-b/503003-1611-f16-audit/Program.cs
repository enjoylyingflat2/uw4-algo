using System.Reflection;
using System.Security.Cryptography;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Core.Time;
var sw=System.Diagnostics.Stopwatch.StartNew();
void Check(bool result,string error){if(!result)throw new Exception(error);}
var data=BotSession.GameData.Load(args[0]);
Check(VideoTape.DataFingerprint(data.Root,3)=="8f495a4803c97ec0fa1136b9","wrong pin fingerprint");
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[1])))=="6b5739316baab14beca781366d1dd0bf5610bdc2d10180d87ab0e8e397b246a4","wrong official dualsea bytes");
var src=TapeFile.Load(args[1]);
Check(src.Head.Seed==503003&&src.Head.Hero==3&&src.Head.Commit=="e63c7e7437531c3182a439eb2e4a905b3454ca9c"&&src.End?.Ops==69348,"wrong prior head/end");
var s=HeadlessVideo.StartAtTitle(data,503003u);var d=new TrialDriver(s,new SessionExecutor(s),true);
Check(src.Head.StartRuleSig==d.SignNow()&&src.Head.StartFlowSig==VideoTape.FlowSig(s),"different title");
var b=BotSession.Attach(s,data,"B read-only feasibility");
int Pct(int k,int f)=>b.World.Towns[k].ForceShares.Where(z=>z.ForceId==f).Sum(z=>(int)z.SharePercent);
int prevMonth=-1; uint lastGold=0; uint lastTick=0;
void Evidence(TapeRecord x) {
 var u=b.World;if(u.WorldTick<74590)return;
 int mm=Calendar.At(u.WorldTick).MonthIndex;
 var f=u.Forces[16];if(prevMonth>=0&&prevMonth!=mm)Console.WriteLine($"MONTH SAMPLE n{x.N} t{lastTick}→{u.WorldTick}, F16 {lastGold}→{f.TreasuryGold}, capital T{f.CapitalTownId}; actual net change adjacent tape records, not pure income.");
 lastGold=f.TreasuryGold;lastTick=u.WorldTick;prevMonth=mm;
}
foreach(var x in src.Ops.Take(69348)){
 Check(sw.Elapsed.TotalMinutes<12,"12-minute replay cap");var actual=d.Replay(x,true);var c=TrialDriver.Compare(x,actual);
 Check(c.Detail==null && actual.Tick==x.Tick,"first diff n"+x.N+" "+c.Detail);
 if(x.N%10000==0)Console.WriteLine($"PROGRESS {x.N} {sw.Elapsed.TotalSeconds:f1}");
 Evidence(x);
}
var w=b.World;var q=b.Queries.For(w);
Check(d.Ops==69348 && w.WorldTick==77336 && d.SignNow()=="a6627817255f9824" && VideoTape.FlowSig(s)==src.End?.FlowSig,"wrong endpoint");
Console.WriteLine($"END_OPS {d.Ops} tick {w.WorldTick} sig {d.SignNow()} seconds {sw.Elapsed.TotalSeconds:f1} town T{b.CurrentTown} cash {b.Gold} E263 {s.PlayedEvents.Contains(263)} E264 {s.PlayedEvents.Contains(264)} E266 {s.PlayedEvents.Contains(266)} E112 {s.PlayedEvents.Contains(112)} #4 {w.Items[4].Flags} #178 {w.Items[178].Flags} fatigue {b.PlayerFleet.Fatigue} and regional F3/F15/F16={w.Forces[3].SeaAreaInfluence[4]}/{w.Forces[15].SeaAreaInfluence[4]}/{w.Forces[16].SeaAreaInfluence[4]}");
var ef=w.Forces[16];Console.WriteLine($"F16 capital {ef.CapitalTownId} treasury {ef.TreasuryGold} leader {ef.LeaderPersonId} rel {SchemeRules.State(w,3,16)} overlord {ef.OverlordForceId}");
var calc=typeof(NavalBattleRules).GetMethod("CalcShipBaseValue",BindingFlags.NonPublic|BindingFlags.Instance)!;
var shipData=typeof(NavalBattleRules).GetMethod("GetShipData",BindingFlags.NonPublic|BindingFlags.Instance)!;
long Value(int id)=>(long)calc.Invoke(q.NavalBattle,new object[]{id})!;
int Captain(int id){var k=shipData.Invoke(q.NavalBattle,new object[]{id})!;return Convert.ToInt32(k.GetType().GetProperty("CaptainPersonId")!.GetValue(k));}
int ForceOf(int f){var pid=w.Fleets[f].CommanderPersonId;return pid<235?w.GetPerson(pid).ForceId:26;}
foreach(int i in Enumerable.Range(0,w.Fleets.Length).Where(i=>ForceOf(i)==16||i is 20 or 35 or 36)){
 var f=w.Fleets[i]; bool donation=i!=20&&i!=w.PlayerFleetId&&ForceOf(i)==16&&(f.NavigationFlags&1)==0&&f.ShipInstanceIds[0]!=208;
 Console.WriteLine($"FLEET {i} F{ForceOf(i)} commander P{f.CommanderPersonId} flags={f.NavigationFlags} mode={f.ActionOrderMode} pos={f.PosX},{f.PosY} town=T{f.CurrentTownId} target=T{f.ActionTargetTownId} ships={string.Join(',',f.ShipInstanceIds.Where(z=>z<208).Select(z=>$"{z}:P{Captain(z)}:half{Value(z)}"))} eligibleDonate={donation}");
}
var scen=System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(Path.Combine(data.Root,"data/scenario_fleet_templates.json")));
var rec=scen.RootElement.GetProperty("by_protagonist").GetProperty("3").EnumerateArray().First(y=>y.GetProperty("fleet_id").GetInt32()==20);
long minimum=long.MaxValue;foreach(var id in rec.GetProperty("ship_instance_ids").EnumerateArray().Select(y=>y.GetInt32()).Where(z=>z is >=100 and <208)){var x=Value(id);minimum=Math.Min(minimum,x+1000);Console.WriteLine($"REBUILD slot{id} configHalf{x} cutoff{x+1000}");}Console.WriteLine($"REBUILD min no-original-purchase if treasury≤{minimum}");
foreach(int i in b.PlayerFleet.ShipInstanceIds.Where(z=>z<w.Ships.Length)){
 var sh=w.Ships[i];int cp=sh.CaptainPersonId; Console.WriteLine($"LOCAL_SHIP {i} hull{sh.ShipTypeId} cap{cp} capGun{(cp<235?q.Deck.AbilityIn(cp,8):0)} crew{sh.SailorCount} minimum{q.Ships.RequiredCrew(sh)} water{sh.Water} food{sh.Food} durability{sh.Durability} guns{sh.CannonId} flags{sh.EquipmentFlags} sail{string.Join(',',sh.SailConfig)} rooms{string.Join(',',sh.RoomTypes)}");
}
foreach(int person in Enumerable.Range(0,w.Persons.Length).Where(i=>w.GetPerson(i).ForceId==3)) {
 var pe=w.GetPerson(person);Console.WriteLine($"PERSON P{person} Sea{pe.SeaExp} Trade{pe.TradeExp} gun{q.Deck.AbilityIn(person,8)} sail{q.Deck.AbilityIn(person,2)} survey{q.Deck.AbilityIn(person,3)}");
}
Console.WriteLine($"CURRENT CABINS {string.Join(',',w.FlagshipCabinPersonIds)}");
foreach(int t in Enumerable.Range(0,w.Towns.Length).Where(t=>Pct(t,16)>0 || t is 38 or 39 or 40 or 42 or 44 or 47 or 49 or 50 or 51 or 76 or 80 or 93)){
 var a=w.Towns[t];bool yard=q.Town.IsFacilityOpen(t,2);var choices=yard?q.Shipyard.BuildableSpecs(t,-1).Select(z=>z.Id).ToArray():Array.Empty<int>();
 Console.WriteLine($"PORT T{t} {w.TownStatics[t].Name} flags{a.TownFlags} yard{yard} our{Pct(t,3)} enemy{Pct(t,16)} cap=T{ef.CapitalTownId} commercial{a.EconomyDev} military{a.MilitaryDev} build [{string.Join(',',choices)}] cannonShop {yard}");
}
foreach(int i in new[]{0,1}){var z=w.ProxyFleetRecords[i];Console.WriteLine($"PROXY {i} last {z.PrevRevenue}-{z.PrevExpense}-{z.PrevCarryoverLoss}, current {z.CurrentRevenue}-{z.CurrentExpense}-{z.CarryoverLoss}");}
