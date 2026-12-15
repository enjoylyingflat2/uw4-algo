using System.Security.Cryptography;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
var sw=System.Diagnostics.Stopwatch.StartNew();
void Check(bool yes,string why){if(!yes)throw new Exception(why);}
var data=BotSession.GameData.Load(args[0]);
Check(VideoTape.DataFingerprint(data.Root,3)=="8f495a4803c97ec0fa1136b9","data mismatch");
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[1])))=="267fc46ee9f2f9822d7e985b2df77c7a077a7e312c065f5ee23d43488e7634b4","source hash mismatch");
var src=TapeFile.Load(args[1]);
Check(src.Head.Seed==503003 && src.Head.Hero==3 && src.Head.Commit=="e63c7e7437531c3182a439eb2e4a905b3454ca9c","source title");
var s=HeadlessVideo.StartAtTitle(data,503003u);var d=new TrialDriver(s,new SessionExecutor(s),true);
Check(src.Head.StartRuleSig==d.SignNow()&&src.Head.StartFlowSig==VideoTape.FlowSig(s),"title signatures");
var b=BotSession.Attach(s,data,"B T29 normal paid tavern");var w=b.World;var q=b.Queries.For(w);
const int begin=54493;
int replayed=0;
src.Head.Source="BOT01 B T29 reuse BOT02 whole title prefix n54493; unfinished";
using var wr=new TapeWriter(args[2],src.Head);
void Time(){Check(sw.Elapsed.TotalMinutes<18,"18-minute wall cap");}
foreach(var z in src.Ops.Take(begin)){
 Time();var x=d.Replay(z,true);var c=TrialDriver.Compare(z,x);
 Check(c.Detail==null&&x.Tick==z.Tick,"first diff n"+z.N+" "+c.Detail);
 wr.Write(z);replayed++;if(z.N%10000==0)Console.WriteLine($"REPLAY {z.N} {sw.Elapsed.TotalSeconds:F1}s");
}
string phase="確認酒館";
int events0=s.PlayedEvents.Count;
int region=TownQueries.RegionOf(w,29);
int AF()=>w.Forces[3].SeaAreaInfluence[region];
int C(int c)=>b.PlayerShips.Sum(z=>z.CargoSlots.Count(i=>i.CommodityId==c));
int Pct(int town,int f)=>w.Towns[town].ForceShares.Where(z=>z.ForceId==f).Sum(z=>(int)z.SharePercent);
bool Held(int id)=>(w.Items[id].Flags&4)!=0&&w.Items[id].HomeTownId==98;
void Log(string name)=>Console.WriteLine($"{name} n{d.Ops} t{w.WorldTick} D{w.WorldTick/48}+{w.WorldTick%48} rs{d.SignNow()} rng{w.RngState} T{b.CurrentTown} cash{b.Gold} AF{AF()} T29%{Pct(29,3)} #101={Held(101)} #176={Held(176)} cargo93/90/91={C(93)}/{C(90)}/{C(91)} E289/290/291/292/293/99={string.Join(',',new[]{289,290,291,292,293,99}.Select(i=>s.PlayedEvents.Contains(i)))} F12={w.Forces[12].TreasuryGold} shares={string.Join(',',Enumerable.Range(0,w.Towns.Length).Where(t=>Pct(t,12)>0).Select(t=>$"T{t}={Pct(t,12)}"))} {VideoTape.FlowSig(s)}");
int hits=0, spent=0, clicks=0;bool prize=false;
int recorded=replayed;
void Op(TrialOpKind k,PlayerAction? a=null,bool yes=false){
 Time();Check(phase!="推骰"||d.Ops-begin<15000,"15k normal input cap");
 var r=d.Execute(new TrialOp(k,a,yes,"T29 paid tavern → E99",a?.ToString()??k.ToString(),phase,false));
 r.Day=r.Tick/48;wr.Write(r);recorded++;
 Check(r.Ok,"rejected "+a+" "+r.Reason);
}
void A(PlayerAction a)=>Op(TrialOpKind.Submit,a);
void Y(bool yes)=>Op(TrialOpKind.YesNo,null,yes);
void Drain(){
 for(int i=0;i<130;i++){
  if(s.Screen.Dialogs.Any(z=>z.Line.MsgId==366))prize=true;
  if(s.Pending.Kind==PendingKind.EventDialog){A(new AdvanceDialog());continue;}
  if(s.Screen.Dialogs.Count>0){Op(TrialOpKind.Dismiss);continue;}
  return;
 }
 throw new Exception("dialog cap");
}
void Town()=>Check(b.CurrentTown==29&&s.Pending.Screen==ScreenId.TownSceneView,"not T29 street");
void Enter(int id){Town();A(new EnterFacility(id));Drain();}
uint Next(uint z)=>unchecked(z*214013u+2531011u);
bool Win(uint z)=>((z>>16)&32767)%30==0;
int Shop(){
 Check(s.Pending.Screen==ScreenId.PlazaMenu&&s.Screen.Plaza?.Shops.Count>0,"ordinary plaza shops absent");
 return s.Screen.Plaza!.Shops[0].Index;
}
void OpenAsk(){
 Enter(4);
 Check(s.Pending.Screen==ScreenId.TavernMenu,"ordinary tavern menu missing");
 A(new SelectTavernMenu(1));Drain();
 Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=1004 and <=1011,"normal pay prompt missing q"+s.Pending.MsgId);
}
bool success=false;
try{
 Log("START");
 Check(d.Ops==begin && w.WorldTick==55425 && d.SignNow()=="04b21d464fb36493"&& b.CurrentTown==29 && b.Gold==330429&&AF()==783&&Pct(29,3)==100&&C(93)==5&&C(90)==5&&C(91)==2,"anchor mismatch");
 Check(q.Town.IsFacilityOpen(29,4)&&q.Town.IsFacilityOpen(29,0)&&q.Town.IsFacilityOpen(29,5),"known shop/tavern/guild not open");
 int cost=w.Towns[29].EconomyDev/25+100;
 Console.WriteLine($"UNITS {cost}; shown entry checks before paying.");
 Check((1000-AF())<=235&&(1000-AF())*cost<=80000&&b.Gold>(1000-AF())*cost+150000+77000,"affordability bounds");
 OpenAsk();
 Console.WriteLine($"PAY_UI q{s.Pending.MsgId} {s.Screen.YesNo?.Text}; rng {w.RngState}");
 Y(false);Drain();A(new SelectTavernMenu(4));Drain();Town();
 Log("UI_VERIFIED_BEFORE_SPENDING");
 phase="推骰";
 while(AF()<1000){
  Enter(0);
  int shop=Shop();
  while(!Win(Next(Next(w.RngState)))){
   Check(Shop()==shop,"shop changed");
   var before=w.RngState;
   A(new ChooseMenuItem(shop));Drain();clicks++;
   Check(w.WorldTick==55425 && w.RngState!=before && s.PlayedEvents.Count==events0,"plaza advanced time, did not draw, or hit unrelated event");
  }
  uint preLeave=w.RngState;
  A(new LeaveFacility());Drain();Town();
  Check(w.RngState==Next(preLeave),"T29 plaza leave count differs; prepay stop");
  uint preAsk=w.RngState;
  OpenAsk();
  Check(w.RngState==preAsk && Win(Next(w.RngState)),"pay predictor failed at actual prompt; stop before spending");
  var gold=b.Gold;var old=AF();
  Check(hits<235 && spent+cost<=80000 && gold>cost+150000,"spend cap");
  Y(true);Drain();hits++;spent+=cost;
  Check(AF()==old+1&&b.Gold+cost==gold&&w.WorldTick==55425,"unexpected payment result");
  if(hits<=3||hits%25==0)Log($"HIT {hits} spent{spent} clicks{clicks} award dialog seen{prize}");
  A(new SelectTavernMenu(4));Drain();Town();
  Check(w.WorldTick==55425,"tavern visit advanced time");
 }
 Log($"TAVERN_END hits{hits} spent{spent} clicks{clicks} award dialog seen{prize}");
 phase="聖喬治軍需";
 int cash=(int)b.Gold;
 for(int i=0;i<4;i++){
  Enter(5);Log($"GUILD {i+1}");Town();
 }
 Check(new[]{290,291,292,293}.All(i=>s.PlayedEvents.Contains(i))&&C(93)+C(90)+C(91)==0,"incomplete cargo events");
 Check(b.Gold==cash+77000,"cargo gold not +77000");
 Enter(11);Log("GATE");Town();
 Check(s.PlayedEvents.Contains(99)&&Held(176),"E99 or physical #176 missing");
 success=true;
}catch(Exception e){Console.WriteLine("STOP "+e.Message);Log("STOP_STATE");Environment.ExitCode=2;}
wr.End(new TapeEnd{Ops=recorded,Days=w.WorldTick/48,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s),Stop=success?"未完賽：B T29 E99/#176":"未完賽：B T29 exact stop"});
