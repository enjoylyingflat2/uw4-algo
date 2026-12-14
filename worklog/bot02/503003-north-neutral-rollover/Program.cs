using System.Text.Json;
using System.Security.Cryptography;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
void Check(bool ok, string why){if(!ok)throw new InvalidOperationException(why);}
var data=BotSession.GameData.Load(args[0]);var src=TapeFile.Load(args[1]);
Check(VideoTape.DataFingerprint(data.Root,3)=="8f495a4803c97ec0fa1136b9","wrong data");
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[1])))=="4ba7736577d27b23cd8b9c2f7939105e74c4f5c75bb5d391b50333dfcc4a3f61","wrong source");
var s=HeadlessVideo.StartAtTitle(data,503003u);var b=BotSession.Attach(s,data,"輕船西航里斯本");var d=new TrialDriver(s,new SessionExecutor(s),false);
using var tw=new TapeWriter(args[2],src.Head);
foreach(var x in src.Ops.Take(41380)){var r=d.Replay(x,false);Check(r.K==x.K&&x.Ok==r.Ok,"prefix");tw.Write(x);}
var w=b.World;var q=b.Queries.For(w);
int Pct(int town,int f)=>w.Towns[town].ForceShares.Where(z=>z.ForceId==f).Sum(z=>(int)z.SharePercent);
uint Tick()=>w.WorldTick;
void Gate(int n,uint t,string sig=""){
 string rs=d.SignNow();Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w,3,4)} T0={Pct(0,3)}/{Pct(0,4)} T1={Pct(1,3)}/{Pct(1,4)} {VideoTape.FlowSig(s)}");
 Check(d.Ops==n&&Tick()==t&&(sig==""||sig==rs),"gate "+n);
}
Gate(41380,40158,"7a6029ce059c2d04");
void Send(int i,int amount=0){
 var x=src.Ops[i-1];
 if(amount>0){Check(x.Act=="CommercialInvest"&&s.Pending.Step==q.Palace.MilitaryStep(1)&&amount<=s.Pending.MaxAmount,"payment");x=new TapeRecord{Act=x.Act,Args=JsonSerializer.SerializeToElement(new{Amount=amount}),Goal=x.Goal,Phase=x.Phase,Doing=new CommercialInvest(amount).ToString()};}
 var r=d.Replay(x,true);r.Day=r.Tick/48;
 Check(r.K==x.K&&r.Ok,$"action {i} rejected {r.Reason} {VideoTape.FlowSig(s)}");tw.Write(r);
 if(r.Act!="SailStep"||r.Tick%48==0)Console.WriteLine($"OP {d.Ops} cmd{i} {r.Act}/{r.K} {r.Tick} {r.Gold} {r.FlowSig}");
}
void Clear(){
 for(int j=0;j<20;j++){
 if(s.Pending.Kind==PendingKind.EventDialog){Send(41346);continue;}
 if(s.Screen.Dialogs.Count>0){Send(41343);continue;}
 return;}throw new Exception("unexpected chain");
}
void Sleep(){Send(41342);Clear();Send(41344);Check(s.Pending.MsgId==1387,"sleep");Send(41345);Clear();Send(41347);}
void Seq(int i,int j){for(;i<=j;i++)Send(i);}
void Exit(string why){
 tw.End(new TapeEnd{Stop="未完賽 早西"+why,Ops=d.Ops,Days=Tick()/48,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s)});
}
void Read(){
Console.WriteLine($"MORN {d.Ops} t{Tick()} rel{SchemeRules.State(w,3,4)} g{b.Gold} T0={Pct(0,3)}/{Pct(0,4)} T1={Pct(1,3)}/{Pct(1,4)} T3={Pct(3,3)}/{Pct(3,1)} T4={Pct(4,3)} T5={Pct(5,3)}/{Pct(5,5)} P3={q.Ability.GetPersonStat(3,8,19,0)} North={string.Join(',',new[]{1,2,3,4,5}.Select(i=>w.Forces[i].SeaAreaInfluence[0]))} F4={w.Forces[4].TreasuryGold}");
foreach(int idx in new[]{8,24,25,46}){var f=w.Fleets[idx];Console.WriteLine($"F4MOV {Tick()} {idx} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}");}
foreach(var k in w.SchemeSlots.Where(k=>k.ForceA==3&&k.ForceB==4))Console.WriteLine($"POST {Tick()} k{k.Kind} due{k.ExpireTick}");
foreach(int j in Enumerable.Range(0,w.Towns.Length).Where(y=>y<6||y==90||Pct(y,4)>0)){var t=w.Towns[j];Console.WriteLine($"NPORT {j} {t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j,0)}/{q.Palace.MilitaryStep(j)} {string.Join(',',t.ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))}");}
}
void Guard(){Read();Check(Pct(1,3)>0&&!Enumerable.Range(2,w.Towns.Length-2).Any(i=>Pct(i,4)>0),"seat or new port");}
void Buy(int qty){int step=q.Palace.MilitaryStep(1); Check(qty>0&&qty<=20&&b.Gold-qty*step>=6000,"investment cap");Seq(41627,41629);Send(41630,qty*step);Clear();Send(41632);Guard();}
void Post(){var tt=w.Towns[1];var cal=Uw4.Core.Time.Calendar.At(Tick());var v=(tt.EconomyDev+tt.MilitaryDev+7+47*((int)(Tick()/17520)+cal.MonthIndex+cal.DayInMonth))%600;
Check(v<q.Schemes.Scheming(),"scheme closed");Seq(41683,41688);
Check(s.Pending.MenuOptions.Any(m=>m.Index==2&&m.Enabled&&m.Text.Contains("克利福德")),"force");Seq(41689,41690);Check(s.Pending.MenuOptions.Any(m=>m.Index==0&&m.Enabled&&m.Text.Contains("倫敦")),"town");Seq(41691,41692);Clear();Send(41694);Guard();}
for(int i=0;i<6;i++)Sleep();Gate(41420,40446,"b6f8c797a32c0a38");
Seq(41381,41391);Clear();Seq(41397,41398);Gate(41434,40494,"35c207de5f60c233");
try{ Seq(41399,41615);Gate(41651,40651,"98cc3f1f1ff0e6a3");
var steer=new SteerWheel(29,-3); var rr=d.Execute(new TrialOp(TrialOpKind.Submit,steer,false,"華梅早西",steer.ToString(),"A"));rr.RuleSig=d.SignNow();rr.Day=rr.Tick/48;Check(rr.Ok,"steer");tw.Write(rr);
while(s.Pending.Kind!=PendingKind.YesNo&&Tick()<40703){Check(s.Pending.Screen==ScreenId.OceanSceneView,"ocean");Send(41615);Console.WriteLine($"XY {Tick()} {s.Screen.Ocean?.FleetX} {s.Screen.Ocean?.FleetY} {s.Pending.MsgId}");}
Check(s.Pending.Kind==PendingKind.YesNo&&SchemeRules.State(w,3,4)==0,"dock");Send(41616);Clear();
Check(s.Screen.TownInfo?.TownId==1,"T1");Seq(41617,41626);Guard();
int empty=100-Pct(1,3)-Pct(1,4);
if(empty>0&&empty<=5&&Tick()<40752)Buy(empty);
if(Tick()/48<850){Seq(41679,41682);while(Tick()/48<850)Post();Seq(41720,41723);}
Guard();Check(SchemeRules.State(w,3,4)==0&&Pct(4,3)==100&&Pct(3,1)+Pct(3,3)==100&&Pct(5,5)+Pct(5,3)==100&&new[]{8,24,25,46}.All(z=>w.Fleets[z].ActionOrderMode!=4),"850");
while(Tick()/48<855){Check(SchemeRules.State(w,3,4)==0,"neutral");Sleep();Guard();}
Gate(41737,41044,"aa6fe67d612749cb");
if(args.Length==3){Exit("延六夜新航程布利斯特"+Tick()/48);return;}
Check(args.Length==4&&args[3]=="--through-863","mode");
void Fund(){Check(SchemeRules.State(w,3,4)==2&&b.Gold-q.Palace.MilitaryStep(1)*(100-Pct(1,3))>=6000,"fund or relation");}
Fund();for(int i=0;i<2;i++){Buy(20);Fund();}
Seq(41679,41682);
for(int i=0;i<3;i++){Post();Fund();}
Seq(41720,41723);
for(int i=0;i<2;i++){Buy(20);Fund();}
Gate(41813,41380,"93e512db68799d4d");Buy(20);Fund();}catch(Exception e){Console.WriteLine("STOP "+e.Message);Read();}
Exit("延六夜新航程布利斯特"+Tick()/48);