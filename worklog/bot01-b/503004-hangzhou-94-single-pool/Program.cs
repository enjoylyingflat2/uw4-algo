using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
var timer=System.Diagnostics.Stopwatch.StartNew();
void Check(bool x,string m){if(!x)throw new Exception(m);}
var data=BotSession.GameData.Load(args[0]);
Check(VideoTape.DataFingerprint(data.Root,3)=="8f495a4803c97ec0fa1136b9","fingerprint");
const uint seed=503004;
var s=HeadlessVideo.StartAtTitle(data,seed);var b=BotSession.Attach(s,data,"B #94");var w=b.World;
var d=new TrialDriver(s,new SessionExecutor(s),true);
using var tw=new TapeWriter(args[1],new TapeHead{Source="BOT01 B #94 Hangzhou, pinned Core experimental",Hero=3,Seed=503004,BotSeed=503004,Commit="e63c7e7437531c3182a439eb2e4a905b3454ca9c",DataFingerprint="8f495a4803c97ec0fa1136b9",StartRuleSig=d.SignNow(),StartFlowSig=VideoTape.FlowSig(s)});
int n=0,clicks=0;string phase="開局";
void Op(TrialOpKind k,PlayerAction? a=null,bool yes=false){
 Check(n<34000&&timer.Elapsed.TotalMinutes<20&&w.WorldTick==0,"stop limit");
 var z=d.Execute(new TrialOp(k,a,yes,"杭州#94",a?.ToString()??k.ToString(),phase,false));
 Check(z.Ok,"reject "+a+" "+z.Reason);z.Day=z.Tick/48;z.RuleSig=d.SignNow();tw.Write(z);n++;Check(w.WorldTick==0,"world tick moved");
}
void A(PlayerAction a)=>Op(TrialOpKind.Submit,a);
void Drain(){for(int i=0;i<120;i++){if(s.Pending.Kind==PendingKind.EventDialog){A(new AdvanceDialog());continue;}if(s.Screen.Dialogs.Count>0){Op(TrialOpKind.Dismiss);continue;}return;}throw new Exception("dialogs");}
uint Next(uint x)=>unchecked(x*214013u+2531011u);
int R(uint x,int n)=>(int)((x>>16)&32767)%n;
void Show(string stage)=>Console.WriteLine($"{stage} n{n} clicks{clicks} t{w.WorldTick} rng{w.RngState} sig{d.SignNow()} cash{b.Gold} #23 {w.Items[94].Flags}@{w.Items[94].HomeTownId} {VideoTape.FlowSig(s)}");
try{
 A(new ChooseMenuItem(1));A(new ChooseMenuItem(3));A(new ChooseMenuItem(0));Drain();
 Check(b.CurrentTown==54&&b.Gold==40000,"opening not Hangzhou");
 int sold=0;
 while(sold<2){
  phase="驗收"; if(s.Pending.Screen==ScreenId.TownSceneView){A(new EnterFacility(0));Drain();}
  Check(s.Pending.Screen==ScreenId.PlazaMenu&&s.Screen.Plaza?.Shops.Count>0&&w.Towns[54].TrendSlots.All(t=>t.CommodityId==106),"ordinary no-trend shop missing");
  int shop=s.Screen.Plaza!.Shops[0].Index; var pool=w.Items.Take(208).Where(z=>(z.Flags&20)==0&&z.HomeTownId==54).Select(z=>(int)z.Id).ToArray();
  Check(pool.Length>0&&pool.All(i=>i is 23 or 94 or 170)&&pool.Contains(94),"unexpected pool"); Console.WriteLine("pool "+string.Join(',',pool));
  uint x=w.RngState;int expected=0,item=-1;
  for(int k=1;k<=(34000-n-35)/2;k++){x=Next(x);if(R(x,10000)==0){x=Next(x);item=pool[R(x,pool.Length)];expected=k;break;}x=Next(x);}
  Show($"PREDICT {expected} item{item}"); if(expected==0){Check(sold>=1,"could not afford first cycle");break;}
  phase="推骰";for(int k=1;k<=expected;k++){uint y=Next(Next(w.RngState));if(k==expected)y=Next(y);A(new ChooseMenuItem(shop));Drain();clicks++;Check(w.RngState==y && (w.Items[item].HomeTownId==98)==(k==expected),"first RNG/ownership difference");}
  phase="驗收";Show("WON "+item);if(item!=94){Check(w.Items[item].Flags==12,"ordinary hold flags");continue;}
  A(new LeaveFacility());Drain();A(new EnterFacility(5));Drain();A(new SelectGuildMenu(1));Drain();A(new SelectItemSlot(94));Drain();
  Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1274,"ordinary quote missing");
  Console.WriteLine("QUOTE "+s.Screen.YesNo?.Text);Check(s.Screen.YesNo?.Text.Contains("40000")==true || s.Screen.YesNo?.Text.Contains("４００００")==true || s.Screen.YesNo?.Text.Contains("40,000")==true || s.Screen.YesNo?.Text.Contains("４０，０００")==true || s.Screen.YesNo?.Text.Contains("四萬")==true,"quote format unexpected");
  var before=b.Gold;Op(TrialOpKind.YesNo,null,true);Drain();Check(b.Gold-before==40000&&w.Items[94].Flags==8&&w.Items[94].HomeTownId==54,"sale price/redeposit differed"); sold++;Show("SOLD "+sold);
  if(s.Pending.Screen==ScreenId.ItemSelectView){A(new CancelItemSelect());Drain();}
  A(new SelectGuildMenu(5));Drain();Check(s.Pending.Screen==ScreenId.TownSceneView,"ordinary exit");
  A(new EnterFacility(0));Drain();Show("REENTER "+sold);
  Check(s.Pending.Screen==ScreenId.PlazaMenu&&w.Items[23].Flags==12&&w.Items[23].HomeTownId==98,"retain #23 and reentry");
 }
 Show("SUCCESS");
}catch(Exception e){Console.WriteLine("STOP "+e);Show("STOP");Environment.ExitCode=2;}
tw.End(new TapeEnd{Ops=n,Days=0,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s),Stop="B #94 experimental endpoint; 未完賽"});
