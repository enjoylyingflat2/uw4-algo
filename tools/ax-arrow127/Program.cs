using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Bot.Quest;
using Uw4.Core.Flow;
using System.Security.Cryptography;


if(args.Length!=2) throw new ArgumentException("game-root signed-tape.jsonl");
void Check(bool ok,string s){if(!ok)throw new InvalidDataException(s);}
Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[1]))).ToLowerInvariant()=="02d2b74fb387702a3153e62d502a93ec271435e4aa061cc8eb55cd72a5d184a4","wrong tape");
var src=TapeFile.Load(args[1]);
var data=BotSession.GameData.Load(args[0]);
Check(VideoTape.DataFingerprint(data.Root,3)=="8f495a4803c97ec0fa1136b9","data changed");
var s=HeadlessVideo.StartAtTitle(data,503003u);
var b=BotSession.Attach(s,data,"E127 public gate");
var d=new TrialDriver(s,new SessionExecutor(s),signEveryStep:false);
foreach(var a in src.Ops){
    var r=d.Replay(a,false);
    Check(a.Ok==r.Ok&&a.K==r.K,"divergence "+a.N);
}
bool Anchor()=>s.World.WorldTick==28157 && b.Gold==358378 && VideoTape.RuleSig(s)=="8da261b92f42e99d" && VideoTape.FlowSig(s)==src.End!.FlowSig;
Check(d.Ops==29028&&Anchor()&&s.Screen.TownInfo?.TownId==65,"bad anchor");
var st=new LiveEventState(s);
Check(st.ItemHeld(21)&&st.ItemHeld(172)&&b.World.GetPerson(21).ForceId==3,"missing requirements");
Console.WriteLine($"t={s.World.WorldTick} funds={b.Gold} E127={st.Completed(126)} E298={st.Completed(297)} crew={string.Join("/",b.PlayerShips.Select(x=>x.SailorCount))} fatigue={b.PlayerFleet.Fatigue} letters-to-F19=none(source ledger)");
void Read(PlayerAction action){
    var was=VideoTape.RuleSig(s);
    var r=d.Execute(new TrialOp(TrialOpKind.Submit,action,false,"E127","公開面板","A"));
    var now=VideoTape.RuleSig(s); if(was!=now)Console.WriteLine($"UI {action} rs={now}");
    Check(r.Ok&&r.Tick==28157&&r.Gold==358378,$"{action}: {r.Reason}");
}

Read(new OpenRouteMap());
RouteMapFrameView Frame()=>s.Screen.RouteMap!.Frame!;
Console.WriteLine($"{Frame().DateText} {Frame().GoldText}");
var ports=new List<TownInfoView>();
foreach(var id in Frame().PortSpots.Select(x=>x.TownId).Distinct().ToArray()){
    Read(new OpenRouteMapTownInfo(id));
    if(Frame().OverlapMenu!=null)Read(new PickRouteMapOverlap(0));
    var t=Frame().TownPanel!.Info;
    Check(t.TownId==id,"selection mismatch");
    if(t.IsDiscovered){
        ports.Add(t);
        Console.WriteLine($"T{id} {t.TownName} {t.EconomyDev}/{t.MilitaryDev} "+string.Join(" ",t.TopForces.Select(x=>$"F{x.ForceId}:{x.SharePercent}%"+(x.ShowCapitalFlag?$" HQ{x.FleetCount}":""))));
    }
    Read(new CloseRouteMapTownInfo());
}
string? relation=null;
for(int k=0;k<7;k++){
    if(Frame().ForceBarIds.Contains(19)){
        Read(new SelectRouteMapForce(19));
        var info=Frame().ForceInfo!;
        relation=info.IntelLevel>=1?info.RelationText:null;
        if(info.IntelLevel>=2)Console.WriteLine($"public F19 treasury={info.Gold}");
        Console.WriteLine($"F19 {info.ForceName} {relation??"unknown"} intel={info.IntelLevel} home={info.HomeTownName}");
        Read(new CloseRouteMapForceInfo());break;
    }
    if(!Frame().CanScrollForceRight)break;
    Read(new ScrollRouteMapForces(1));
}
Read(new CloseRouteMap());
Console.WriteLine($"END t={s.World.WorldTick} gold={b.Gold} rs={VideoTape.RuleSig(s)} fs={VideoTape.FlowSig(s)} unchanged={Anchor()}");
Check(Anchor(),"map inspection changed state");
Check(s.World.WorldTick==28157&&b.Gold==358378,"spend or time");
var miss=new[]{64,65,66,67,68,70}.Except(ports.Select(t=>t.TownId)).ToArray();
Console.WriteLine($"entry +7761t vs direct; reserve=80000; max={b.Gold-80000} deadline=32477(exclusive); unknown={string.Join(",",miss)}");
var hq=ports.Single(t=>t.TownId==65);
var row=hq.TopForces.FirstOrDefault(x=>x.ForceId==19&&x.ShowCapitalFlag);
if(row!=null){
    var need=Math.Max(0,100-row.FleetCount-hq.TopForces.Where(x=>x.IsPlayerForce).Sum(x=>x.SharePercent));
    var cheap=Math.Min(hq.MilitaryDev/2,hq.EconomyDev/2);
    int unit=(hq.MilitaryDev+hq.EconomyDev)/4;
    var quote=Enumerable.Range(1,Math.Min(20,need)).Select(x=>x*unit+(need-x)*cheap).DefaultIfEmpty(0).Min();
    Console.WriteLine($"Frozen full-share route HQ model {quote}; short at least {Math.Max(0L,quote+80000L-(long)b.Gold)} on HQ alone, not a floor across other tactics.");
    int contract=(hq.MilitaryDev+hq.EconomyDev)/4, military=hq.MilitaryDev/2;
    Console.WriteLine($"HQ projection (military; up to 20 initial contract shares) {need}% cost={Math.Min(20,need)*contract+Math.Max(0,need-20)*military}; flag={row.FleetCount}; not a guaranteed quote");
}
// Only a complete, observed plan may pass. This inspect-only run supplies no speculative prices.
var result=Decide(b.Gold,miss.Length,relation,null,80000,null,null,false);
Console.WriteLine(result+"; no spending. E298 credit=0.");
static string Decide(long gold,int missing,string? rel,long? sameWorldCost,long? reserve,int? portDays,int? totalTicks,bool tailDemonstrated){
    var blockers=new List<string>();
    if(missing>0||rel==null) blockers.Add("incomplete public state");
    if(sameWorldCost==null||reserve==null)blockers.Add("full route unpriced");
    else if(gold<sameWorldCost+reserve)blockers.Add("shortfall="+(sameWorldCost+reserve-gold));
    if(!tailDemonstrated)blockers.Add("no verified capital last-share removal");
    if(portDays is null or >48||totalTicks is null or >=4320)blockers.Add("48/90 budget not demonstrated");
    return blockers.Count==0?"ELIGIBLE_TO_TRIAL (not E127)":"NO_GO "+string.Join("; ",blockers);
}

