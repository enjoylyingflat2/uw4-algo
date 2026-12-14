// Reproduce the #32 → Stockholm leg from the signed North Sea proof.
// Arguments: game root, proof.jsonl (input templates), output tape, north-proof.jsonl.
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
Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(args[3])))=="5da8afc5bd9eb4ac4f8038999bc545103642f3deb36d0750113f2909f132a1e3","wrong prior");
var prior=TapeFile.Load(args[3]); foreach(var x in prior.Ops){var r=d.Replay(x,false);Check(r.K==x.K&&x.Ok==r.Ok,"prefix");tw.Write(x);}
var w=b.World;var q=b.Queries.For(w);
int Pct(int town,int f)=>w.Towns[town].ForceShares.Where(z=>z.ForceId==f).Sum(z=>(int)z.SharePercent);
uint Tick()=>w.WorldTick;
void Gate(int n,uint t,string sig=""){
 string rs=d.SignNow();Console.WriteLine($"CHECK n{d.Ops} t{Tick()} {rs} g{b.Gold} rel{SchemeRules.State(w,3,4)} T0={Pct(0,3)}/{Pct(0,4)} T1={Pct(1,3)}/{Pct(1,4)} {VideoTape.FlowSig(s)}");
 Check(d.Ops==n&&Tick()==t&&(sig==""||sig==rs),"gate "+n);
}
Gate(44596,44399,"73420c0513707c83");
// Only re-use normal UI input templates; never copy their outcome into the new tail.
void Send(int i){
 if(d.Ops>=41819&&s.Screen.Dialogs.Count>0){var line=s.Screen.Dialogs[0].Line;Console.WriteLine($"REAL {d.Ops} {Tick()} #{line.MsgId} {line.ShownText}");}
 var x=src.Ops[i-1];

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
void Exit(string why){
 tw.End(new TapeEnd{Stop="未完賽 早西"+why,Ops=d.Ops,Days=Tick()/48,RuleSig=d.SignNow(),FlowSig=VideoTape.FlowSig(s)});
}
void Read(){
Console.WriteLine($"MORN {d.Ops} t{Tick()} rel{SchemeRules.State(w,3,4)} g{b.Gold} T0={Pct(0,3)}/{Pct(0,4)} T1={Pct(1,3)}/{Pct(1,4)} T3={Pct(3,3)}/{Pct(3,1)} T4={Pct(4,3)} T5={Pct(5,3)}/{Pct(5,5)} P3={q.Ability.GetPersonStat(3,8,19,0)} North={string.Join(',',new[]{1,2,3,4,5}.Select(i=>w.Forces[i].SeaAreaInfluence[0]))} F4={w.Forces[4].TreasuryGold}");
foreach(int idx in new[]{8,24,25,46}){var f=w.Fleets[idx];Console.WriteLine($"F4MOV {Tick()} {idx} {f.PosX},{f.PosY} T{f.CurrentTownId}→{f.ActionTargetTownId} mode{f.ActionOrderMode} flags{f.NavigationFlags} fat{f.Fatigue} route{f.AutoSailRouteId}");}
foreach(var k in w.SchemeSlots.Where(k=>k.ForceA==3&&k.ForceB==4))Console.WriteLine($"POST {Tick()} k{k.Kind} due{k.ExpireTick}");
foreach(int j in Enumerable.Range(0,w.Towns.Length).Where(y=>y<6||y==90||Pct(y,4)>0)){var t=w.Towns[j];Console.WriteLine($"NPORT {j} {t.TownFlags} C{t.EconomyDev} M{t.MilitaryDev} pool{t.EconomyInvestAccum}/{t.MilitaryInvestAccum} cost{q.Investment.CalcInvestRange(j,0)}/{q.Palace.MilitaryStep(j)} {string.Join(',',t.ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"))}");}
}
var nav=new Uw4.Bot.Nav.SeaNavigator(b,b.Queries,new List<string>());
int X()=>b.PlayerFleet.PosX;int Y()=>b.PlayerFleet.PosY;
void State(){
 Console.WriteLine($"STATE n{d.Ops} t{Tick()} g{b.Gold} pos{X()},{Y()} town{b.CurrentTown} {VideoTape.FlowSig(s)} ships {string.Join(' ',b.PlayerShips.Select(sh=>$"{sh.Durability}/{sh.SailorCount}w{sh.Water}f{sh.Food}"))} items {string.Join(' ',new[]{21,111,114,148,149,155,162,174,181}.Select(id=>$"{id}:{w.Items[id].Flags}"))}");
}
void App(PlayerAction pa){
 var rr=d.Execute(new TrialOp(TrialOpKind.Submit,pa,false,"華梅北海",pa.ToString()!,"A"));rr.RuleSig=d.SignNow();rr.Day=rr.Tick/48;Check(rr.Ok,"rejected "+pa+" "+rr.Reason);tw.Write(rr);
}
int D(int v)=>((v+128)&255)-128;
void Safe(){
 Check(!q.Sailing.IsAutoSailing,"automatic");
 for(int i=0;i<w.Fleets.Length;i++){
 var f=w.Fleets[i];if(i==w.PlayerFleetId||(f.NavigationFlags&1)!=0||f.ShipInstanceIds[0]>=w.Ships.Length)continue;
 int z=Math.Max(Math.Abs(f.PosX-X()),Math.Abs(f.PosY-Y()));
 if(z<=118&&q.NavalBattle.ClassifyEncounter(f)!=NavalBattleRules.EncounterKind.None)throw new Exception("threat "+i+" "+z);
 }
 Check(b.PlayerShips.Sum(a=>a.Water)>=40&&b.PlayerShips.Sum(a=>a.Food)>=40&&b.PlayerShips.Sum(a=>a.Durability)>=85,"supply or damage");
}
// Waypoints are chart pixels, acceptance radius, narrow-water marker.
// A negative port means finish at sea. A positive port requires the ordinary docking question.
void Go(int port, int day, params (int x,int y,int range,bool slow)[] leg){
 int held=0;
 foreach(var pt in leg){
 double nearest=double.MaxValue;int bad=0;
 State();
 for(;Tick()/48<=day;){
 Clear();Safe();
 if(s.Pending.Kind==PendingKind.YesNo){
 Check(port>=0&&s.Pending.MsgId==72&&Math.Abs(w.TownStatics[port].MapX-X())<80&&Math.Abs(w.TownStatics[port].MapY-Y())<80,"unknown dock query");Send(41616);Clear();State();Check(b.CurrentTown==port,"wrong port");return;}
 Check(s.Pending.Screen==ScreenId.OceanSceneView,"non-sea");
 var o=s.Screen.Ocean!;int dx=pt.x-X(),dy=pt.y-Y();double dist=Math.Sqrt(dx*dx+dy*dy);
 if(dist<=pt.range||pt.range>=6&&nearest<pt.range+5&&dist>nearest+2)break;if(dist<nearest){nearest=dist;bad=0;}else if(++bad>22)throw new Exception("no progress");
 double scale=29.8/dist;
 int wx=(int)Math.Round(dx*scale),wy=(int)Math.Round(dy*scale);int target=q.Sailing.Atan256(wx,wy);
 bool slow=pt.slow||Math.Abs(D(target-o.Heading))>34;
 if(q.Sailing.IsHalfSail!=slow)App(new ToggleHalfSail(slow));
 if(Math.Abs(D(target-(o.Rudder??o.Heading)))>=2)App(new SteerWheel(wx,wy));
 // The pinned navigator is used only for its wind formula, not movement.
 int best=nav.BestSailAngle(Math.Abs(D(target-o.Heading))>16?target:o.Heading,X(),Y());
 int turn=D(best-w.PlayerFleetSailAngle);int delta=slow||Math.Abs(turn)<=4?0:Math.Sign(turn)*4;
 if(held!=delta){App(new HoldControls(null,delta));held=delta;}
 if(Tick()%12==0||dist<15)Console.WriteLine($"POS {d.Ops} {Tick()} {X()} {Y()} {pt.x} {pt.y} h{o.Heading} des{target} sa{o.SailAngle} wind{q.Sailing.ConditionsAt(X(),Y()).WindAngle}");
 Send(41615);
 }
 Check(Tick()/48<=day,"time");
 }
 if(port>=0)throw new Exception("unprompted port");
}
void Fill(){App(new EnterFacility(3));Clear();if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Send(41618);Clear();State();if(s.Pending.Screen==ScreenId.PierMenu)App(new SelectPierMenu(3));Clear();State();Check(b.Gold>1500,"low balance");}
void Find(int id){var tar=w.Items[id];var rr=q.SeaSearch.Radius();double dist=Math.Sqrt(Math.Pow(tar.PosX-X(),2)+Math.Pow(tar.PosY-Y(),2));Console.WriteLine($"RADIUS {id} {dist}/{rr} pos={X()},{Y()}");Check(dist<=rr,"outside");App(new OpenExplore());Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=2272 and <=2279,"explore prompt");Send(33371);Clear();State();Check((w.Items[id].Flags&4)!=0,"no find");}
try{
Go(-1,938,(22578,3536,5,false),(22580,3512,5,false),(22576,3504,4,false),(22552,3448,5,false),(22528,3416,5,false),(22280,3288,8,false),(22024,3040,6,false));Find(32);
Go(7,938,(22144,3376,9,false),(22088,3416,4,false),(22072,3432,1,false));
App(new EnterFacility(5));Clear();State();Check(s.Pending.Screen==ScreenId.GuildMenu,"guild");
App(new SelectGuildMenu(1));Clear();Check(s.Screen.ItemSelect!=null,"no shelf");foreach(var item in s.Screen.ItemSelect!.Items)Console.WriteLine($"SALE {item.ItemId} {item.Name} {item.PriceText}");
Check(s.Screen.ItemSelect.Items.Any(k=>k.ItemId==32),"no #32");App(new SelectItemSlot(32));Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1274,"sale prompt");var before=b.Gold;Send(33530);Clear();State();Check(b.Gold>before&&(w.Items[32].Flags&4)==0,"sale");if(s.Screen.ItemSelect!=null)App(new CancelItemSelect());Clear();if(s.Pending.Screen==ScreenId.GuildMenu)App(new SelectGuildMenu(5));Clear();Fill();}catch(Exception e){Console.WriteLine("STOP "+e.Message);State();Read(); throw;}
Exit("北海"+Tick()/48);