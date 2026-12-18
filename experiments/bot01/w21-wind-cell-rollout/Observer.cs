using System.Security.Cryptography;
using System.Text.Json;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;

const string pin="f65a9713691fa784f2ab7332ec59044dd190a08a", fp="8f495a4803c97ec0fa1136b9";
var root=args[0]; var data=BotSession.GameData.Load(root);
void Need(bool b,string why){if(!b)throw new InvalidOperationException(why);}
foreach(var (name,path,sha,lo,hi,endSig) in new[]{
 ("Seoul",args[1],"b9a9ef5c802f57d97a3373f0e1cbff678ae1a21081bf579e4d00162d8b21c9e2",16146,16217,"735382fc"),
 ("Osaka",args[2],"e0fb5e3852f095bb8fdbd1cdd434f6c153733341f09d90ba6fa02888ed74a8b8",67577,67820,"aadfdc55")
}){
 Need(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).Equals(sha,StringComparison.OrdinalIgnoreCase),"archive bytes");
 var tape=TapeFile.Load(path);
 var s=HeadlessVideo.StartAtTitle(data,tape.Head.Seed);
 Need(tape.Head.Commit==pin&&tape.Head.Hero==3&&tape.Head.Seed==503004&&VideoTape.DataFingerprint(root,3)==fp&&tape.Head.DataFingerprint==fp&&
   tape.Head.StartRuleSig==VideoTape.RuleSig(s)&&tape.Head.StartFlowSig==VideoTape.FlowSig(s),"title/pin/starting signatures");
 var bs=BotSession.Attach(s,data,"passive wind observer"); var driver=new TrialDriver(s,new SessionExecutor(s));
 using var wr=new StreamWriter(name+".jsonl");
 object? Observe(){
   var w=s.World; var o=s.Screen.Ocean;
   if(o is null)return null;
   var id=w.Fleets[w.PlayerFleetId].MobileShipIds[0]; var sh=w.MobileShips[id];
   int x=sh.FinePosX,y=sh.FinePosY;
   var c=bs.Queries.For(w).Sailing.ConditionsAt(x/128,y/128);
   return new {t=w.WorldTick,x,y,cx=x/(128*800),cy=y/(128*800),heading=o.Heading,rudder=o.Rudder,sail=o.SailAngle,half=o.HalfSail,
               wa=c.WindAngle,ws=c.WindSpeed,ca=c.CurrentDirection,cs=c.CurrentSpeed,offset=w.WindAngleOffset,gust=w.WindGustFlag};
 }
 foreach(var src in tape.Ops){
   var capture=src.N>=lo&&src.N<=hi; var before=capture?Observe():null;
   var op=driver.Replay(src); bs.ObserveExternal(op.Act??op.K,op.Ok,op.Reason);
   Need(src.N==op.N&&src.K==op.K&&src.Ok==op.Ok&&src.Tick==op.Tick&&src.Gold==op.Gold&&src.RuleSig==op.RuleSig&&src.FlowSig==op.FlowSig,$"{name} first replay difference at {src.N}");
   if(capture)wr.WriteLine(JsonSerializer.Serialize(new {n=src.N,k=src.K,act=src.Act,rs=op.RuleSig,fs=op.FlowSig,before,after=Observe()}));
 }
 var end=tape.End??throw new InvalidOperationException("missing ending record");
 Need(end.Ops==driver.Ops&&end.Ops==tape.Ops.Count&&end.RuleSig.StartsWith(endSig)&&end.RuleSig==VideoTape.RuleSig(s)&&end.FlowSig==VideoTape.FlowSig(s),$"{name} terminal mismatch");
 Console.WriteLine($"{name} PASS {driver.Ops}/{tape.Ops.Count} end={end.RuleSig}/{end.FlowSig}");
}
