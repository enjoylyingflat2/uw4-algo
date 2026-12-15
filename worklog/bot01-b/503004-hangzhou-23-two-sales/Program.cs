using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
var timer=System.Diagnostics.Stopwatch.StartNew();
void Check(bool x,string m){if(!x)throw new Exception(m);}
var data=BotSession.GameData.Load(args[0]);
Check(VideoTape.DataFingerprint(data.Root,3)=="8f495a4803c97ec0fa1136b9","fingerprint");
const uint seed=503004;
var s=HeadlessVideo.StartAtTitle(data,seed);var b=BotSession.Attach(s,data,"B #23");var w=b.World;
var d=new TrialDriver(s,new SessionExecutor(s),true);
using var tw=new TapeWriter(args[1],new TapeHead{Source="BOT01 B #23 Hangzhou, pinned Core experimental",Hero=3,Seed=503004,BotSeed=503004,Commit="e63c7e7437531c3182a439eb2e4a905b3454ca9c",DataFingerprint="8f495a4803c97ec0fa1136b9",StartRuleSig=d.SignNow(),StartFlowSig=VideoTape.FlowSig(s)});
int n=0,clicks=0;string phase="開局";
void Op(TrialOpKind k,PlayerAction? a=null,bool yes=false){
 Check(n<40000&&timer.Elapsed.TotalMinutes<8&&w.WorldTick==0,"stop limit");
 var z=d.Execute(new TrialOp(k,a,yes,"杭州#23",a?.ToString()??k.ToString(),phase,false));
 Check(z.Ok,"reject "+a+" "+z.Reason);z.Day=z.Tick/48;z.RuleSig=d.SignNow();tw.Write(z);n++;Check(w.WorldTick==0,"world tick moved");
}
void A(PlayerAction a)=>Op(TrialOpKind.Submit,a);
void Drain(){for(int i=0;i<120;i++){if(s.Pending.Kind==PendingKind.EventDialog){A(new AdvanceDialog());continue;}if(s.Screen.Dialogs.Count>0){Op(TrialOpKind.Dismiss);continue;}return;}throw new Exception("dialogs");}
uint Next(uint x)=>unchecked(x*214013u+2531011u);
int R(uint x,int n)=>(int)((x>>16)&32767)%n;
void Show(string stage)=>Console.WriteLine($"{stage} n{n} clicks{clicks} t{w.WorldTick} rng{w.RngState} sig{d.SignNow()} cash{b.Gold} #23 {w.Items[23].Flags}@{w.Items[23].HomeTownId} {VideoTape.FlowSig(s)}");
try{
 A(new ChooseMenuItem(1));A(new ChooseMenuItem(3));A(new ChooseMenuItem(0));Drain();
 Check(b.CurrentTown==54&&b.Gold==40000,"opening not Hangzhou");
 for(int cycle=0;cycle<2;cycle++){
  phase="驗收";A(new EnterFacility(0));Drain(); Check(s.Pending.Screen==ScreenId.PlazaMenu && s.Screen.Plaza?.Shops.Count>0 && w.Towns[54].TrendSlots.All(t=>t.CommodityId==106),"ordinary non-trending shop unavailable");
  int shop=s.Screen.Plaza!.Shops[0].Index;
  var pool=w.Items.Take(208).Where(z=>(z.Flags&20)==0&&z.HomeTownId==54).Select(z=>(int)z.Id).ToArray();
  Check(pool.SequenceEqual(new[]{23,94,170}),"unexpected item pool "+string.Join(',',pool));
  uint x=w.RngState; int expected=0;
  for(int i=1;i<=(40000-n-35)/2;i++){x=Next(x);if(R(x,10000)==0){x=Next(x);Check(pool[R(x,pool.Length)]==23,"prediction: unintended prize before target"); expected=i;break;}x=Next(x);}
  Show("PREDICT "+expected);Check(expected>0,"target beyond accepted-op cap before attempting");
  phase="推骰";
  for(int i=1;i<=expected;i++){uint y=Next(Next(w.RngState)); if(i==expected)y=Next(y);
   A(new ChooseMenuItem(shop)); Drain();clicks++;
   Check(w.RngState==y && (w.Items[23].HomeTownId==98)==(i==expected),"first prediction diff");
  }
  phase="驗收";Show("WON");A(new LeaveFacility());Drain();A(new EnterFacility(5));Drain();A(new SelectGuildMenu(1));Drain();A(new SelectItemSlot(23));Drain();
  Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1274,"sale quote not ordinary");var before=b.Gold;Op(TrialOpKind.YesNo,null,true);Drain();Check(b.Gold-before>=9600&&w.Items[23].Flags==8&&w.Items[23].HomeTownId==54,"sale did not redeposit");Show("SOLD");
  if(s.Pending.Screen==ScreenId.ItemSelectView){A(new SelectItemSlot(-1));Drain();}
  A(new SelectGuildMenu(5));Drain();Check(s.Pending.Screen==ScreenId.TownSceneView,"ordinary exit");
 }
 Show("SUCCESS");
}catch(Exception e){Console.WriteLine("STOP "+e);Show("STOP");Environment.ExitCode=2;}
tw.End(new TapeEnd{Ops=n,Days=0,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s),Stop="B #23 experimental endpoint; 未完賽"});
