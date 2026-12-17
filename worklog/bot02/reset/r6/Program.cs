using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Core.Sailing;
using Uw4.Data;
using G=Uw4.Data.Uw4Constants;

const string Pin="f65a9713691fa784f2ab7332ec59044dd190a08a", Data="8f495a4803c97ec0fa1136b9";
const int Home=54, Korea=57;
var clock=Stopwatch.StartNew();
var game=Path.GetFullPath(args[0]);
var data=BotSession.GameData.Load(game);
if(VideoTape.DataFingerprint(game,3)!=Data)throw new Exception("fingerprint");
using var ts=new Gem01Runner.TapeSession(data,503003,null,"R6 isolated legal opening",Pin,false);
var s=ts.Session;var bs=ts.Bot;var drv=ts.Driver;int reps=0;
string phase="開局";
World w()=>s.World;
RuleBook q()=>bs.Queries.For(w());
Fleet fleet()=>w().Fleets[w().PlayerFleetId];
uint t()=>w().WorldTick;
uint g()=>w().Forces[w().PlayerForceId].TreasuryGold;
string f()=>VideoTape.FlowSig(s);string r()=>drv.SignNow();
string text()=>s.Screen.Dialogs.FirstOrDefault()?.Line.ShownText??"";
void Need(bool b,string m){if(!b)throw new InvalidOperationException($"{m} n{drv.Ops} t{t()} g{g()} {f()}");}

void Note(string tag,object obj)=>Console.WriteLine(JsonSerializer.Serialize(new{tag,ms=clock.ElapsedMilliseconds,n=drv.Ops,t=t(),gold=g(),obj},VideoTape.Json));
void Send(TrialOpKind k,PlayerAction? a,bool yes,string msg,bool sign=false) {
 var rr=ts.Exec(new TrialOp(k,a,yes,ts.Goal,msg,phase,Sea:k==TrialOpKind.SeaStep),false);
 if(!rr.Ok)throw new Exception("rejected "+rr.N);
}
void A(PlayerAction a,string msg,bool sign=true)=>Send(TrialOpKind.Submit,a,false,msg,sign);
void Yes(string msg,bool sign=true)=>Send(TrialOpKind.YesNo,null,true,msg,sign);
void Dismiss(string msg,bool sign=true)=>Send(TrialOpKind.Dismiss,null,false,msg,sign);
void Ordinary(){
 for(int i=0;s.Screen.Dialogs.Count>0 && i<100;i++){
   Need(s.Pending.Kind!=PendingKind.EventDialog&&s.Pending.Kind!=PendingKind.GameOver,"先核非預期劇情");
   Dismiss("觀看對話："+text().Replace('\n',' '));
 }
 Need(s.Pending.Kind!=PendingKind.EventDialog&&s.Pending.Kind!=PendingKind.GameOver&&s.Screen.Dialogs.Count==0,"不能當普通字幕略過");
}
void Scene(ScreenId id,PendingKind k)=>Need(s.Pending.Screen==id&&s.Pending.Kind==k,$"期待 {id}/{k}");
bool InSea()=>s.Pending.Kind==PendingKind.Action&&s.Pending.Screen==ScreenId.OceanSceneView&&s.Screen.Dialogs.Count==0;
bool InTown(int id)=>s.Pending.Kind==PendingKind.Action&&s.Pending.Screen==ScreenId.TownSceneView&&s.Screen.TownInfo?.TownId==id&&s.Screen.Dialogs.Count==0;
string Menu(ScreenId id,int index,string label=""){
 Scene(id,PendingKind.Menu);
 var o=s.Pending.MenuOptions?.FirstOrDefault(x=>x.Enabled&&x.Index==index&&x.Text.Contains(label));
 Need(o!=null,$"選單不存在/不同：{id}/{index}/{label}");
 return o!.Text;
}
int[] Active()=>fleet().ShipInstanceIds.Where(x=>x!=G.NO_SHIP).Select(x=>(int)x).ToArray();
(int sid,int slot,int crew,int hp,int water,int food,int req)[] Ships(bool atSea) {
 var fl=fleet();
 return fl.ShipInstanceIds.Select((sid,slot)=>(sid,slot)).Where(x=>x.sid!=G.NO_SHIP).Select(x=>{
  var ship=w().Ships[x.sid]; var m=fl.MobileShipIds[x.slot];
  var mob=atSea&&m<w().MobileShips.Length&&w().MobileShips[m].ShipSlot!=G.NO_SHIP?w().MobileShips[m]:null;
  if(atSea)Need(mob!=null,$"沒有真行動船 {x.sid}");
  return ((int)x.sid,x.slot,(int)(mob?.SailorCount??ship.SailorCount),(int)(mob?.Durability??ship.Durability),(int)ship.Water,(int)ship.Food,q().Ships.RequiredCrew(ship));
 }).ToArray();
}
object FleetReport(bool atSea)=>new{ x=fleet().PosX,y=fleet().PosY,fat=fleet().Fatigue, o=s.Screen.Ocean is {} a ? new{a.Heading,a.Rudder,a.SailAngle,a.WindAngle,a.WindSpeed,a.Water,a.Food,a.Anchored,a.SpeedBar}:null,ships=Ships(atSea).Select(z=>new{z.sid,z.slot,z.crew,z.hp,z.water,z.food,z.req}).ToArray() };
string WaterCrew() => string.Join(";",Ships(true).Select(z=>$"{z.sid}:{z.crew}:{z.hp}:{z.water}:{z.food}"))+$"/{s.Screen.Ocean!.Water}/{s.Screen.Ocean.Food}";
void Legal(bool atSea,int minTotal) {
 var sh=Ships(atSea);
 Need(sh.Length>0&&sh.Sum(a=>a.crew)>=minTotal&&sh.All(a=>a.crew>=a.req&&a.hp>0),"真員額、船數或耐久破線");
}
void Enemy(int limit,int? tx=null,int? ty=null){
 var f0=fleet();var rb=q();
 for(int j=0;j<w().Fleets.Length;j++){
  if(j==w().PlayerFleetId)continue;var n=w().Fleets[j];
  if((n.NavigationFlags&1)!=0||n.ShipInstanceIds.All(id=>id==G.NO_SHIP))continue;
  int dd=Math.Max(Math.Abs(n.PosX-(tx??f0.PosX)),Math.Abs(n.PosY-(ty??f0.PosY)));
  if(dd<limit)Need(rb.NavalBattle.ClassifyEncounter(n)==NavalBattleRules.EncounterKind.None,$"近敵 #{j} 軸距{dd} ");
 }
}
int[] Team=[3,13,14,15,24];

void Skills(string tag){
 Note(tag,new{reps,team=Team.Select(i=>{var p=w().GetPerson(i);return new{i,p.SeaExp,p.TradeExp,sea=AbilityRules.ExpLevel(p.SeaExp),trade=AbilityRules.ExpLevel(p.TradeExp),stats=p.Stats.Select(x=>(int)x).ToArray()};}),fleet=FleetReport(InSea()),rs=r()});
}
uint ReadAmount(string line) {
 var ss=line.Normalize(NormalizationForm.FormKC).Replace(",","").Replace("，","").Replace(" ","");
 var ms=Regex.Matches(ss,@"[0-9]+");
 Need(ms.Count==1&&uint.TryParse(ms[0].Value,out _),"真報價文字不唯一："+line);
 return uint.Parse(ms[0].Value);
}
void Supply(int city,bool depart,uint maxCost) {
 Need(InTown(city),"須在目標港街上");
 A(new EnterFacility(3),"進碼頭正常補糧/水");
 Ordinary();
 if(s.Pending.Kind==PendingKind.YesNo){
  Need(s.Pending.MsgId==54,"不是碼頭補給報價");uint cost=ReadAmount(s.Pending.Text??"");Need(cost<=maxCost,"真補給超出上限");
  Yes("正常付補給 "+cost);Ordinary();
 }
 if(!depart){Menu(ScreenId.PierMenu,3,"離開");A(new SelectPierMenu(3),"補完離開碼頭");Ordinary();Need(InTown(city),"碼頭退出未回街");return;}
 Menu(ScreenId.PierMenu,0,"出港");A(new SelectPierMenu(0),"選普通出港");Ordinary();
 Menu(ScreenId.DepartMenu,0,"出海");A(new SelectDepartMenu(0),"正常手動出海");Ordinary();
 Need(InSea()&&!s.Screen.Ocean!.Anchored,"實按沒進入自由手航");
 Legal(true,80); Note("DEPART",FleetReport(true));
}
// Current public wind and the pinned integer sail law; no trial futures or RNG, no held secret inputs.
int Signed(int a)=>((a+128)&255)-128;
int Speed(int heading,int sa,bool half) {
 var rb=q();var ss=Active().Select(id=>w().Ships[id]).ToArray();var ship=ss[0];
 var pow=rb.Ships.SailPower(ship);var sail=rb.Sailing;var p=sail.ConditionsAt(fleet().PosX,fleet().PosY);
 int edi=pow.Main+pow.Front, ebp=pow.Lateen+pow.Mizzen;
 int abs=Math.Abs(heading-p.WindAngle);
 if(abs<32){edi=pow.Main*abs/32+pow.Front;ebp=pow.Lateen*abs/32+pow.Mizzen;}
 int d1=sail.Dir((sa+64)&255),d2=sail.Dir((sa+heading-p.WindAngle+64)&255);
 long raw=(sa>42&&sa<214?(long)d1*d2*ebp:((long)d1*edi+((long)ebp<<7))*d2)*p.WindSpeed/131072;
 int thrust=raw<=0?96:(int)raw+ebp+192;if(half)thrust/=2;
 long term=(long)sail.Dir((p.CurrentDirection-heading+64)&255)*p.CurrentSpeed*thrust/256;
 int speed=(int)Math.Sqrt(Math.Clamp((long)thrust*thrust+(long)p.CurrentSpeed*p.CurrentSpeed+term,0,uint.MaxValue));
 if(fleet().Fatigue<50){int rowing=ship.RoomTypes.Count(i=>i==11);if(rowing>0)speed+=10*rowing/rb.Ships.RowingSize(ship);}
 if(ss.Any(x=>x.SpecialFlags==0))speed+=speed/10;
 if(ss.Any(x=>x.SpecialFlags==7))speed=speed*4/5;
 return speed;
}
bool WaterLine(int fx,int fy,int tx,int ty) {
 var sr=q().Sailing;int n=Math.Max(1,(int)Math.Ceiling(Math.Sqrt(Math.Pow((double)(tx-fx),2)+Math.Pow((double)(ty-fy),2))/64));
 for(int i=1;i<=n;i++)if(sr.IsBlocked(fx+(tx-fx)*i/n,fy+(ty-fy)*i/n))return false;
 return true;
}
void SailOne(int tx,int ty,bool narrow,bool canTack) {
 Need(InSea()&&!s.Screen.Ocean!.Anchored,"手航只在自由海面起錨時");
 Enemy(145);
 var rb=q();var m=w().MobileShips[fleet().MobileShipIds[0]];var o=s.Screen.Ocean!;
 int fx=m.FinePosX,fy=m.FinePosY;var sr=rb.Sailing;
 int hAim=sr.DirectionTo(fleet().PosX,fleet().PosY,tx,ty);
 int ff=0;
 int SailFit(int heading) {
   int cur=o.SailAngle,best=Speed(heading,cur,o.HalfSail);
   int x0=0;double score=best;
   foreach(int sign in new[]{4,-4}) {
    int a=cur;
    for(int k=1;k<=24;k++){a=SailingRules.LinkedSailAngle(a,sign);double v=Speed(heading,a,o.HalfSail)-k*2.0;if(v>score){score=v;x0=sign;}}
   }
   return x0;
 }
 bool CanHead(int h,int pixels) => WaterLine(fx,fy,fx+sr.Dir(h)*pixels/2,fy-sr.Dir((h+64)&255)*pixels/2);
 int h=hAim;
 if(canTack&&!narrow){
  double best=-1;
  foreach(int offset in new[]{0,-22,22,-33,33}) {
   int tt=(hAim+offset)&255;
   if(!CanHead(tt,offset==0?12:36))continue;
   int da=SailFit(tt);int ang=o.SailAngle;int potential=Speed(tt,ang,o.HalfSail);
   for(int i=0;da!=0&&i<10;i++){ang=SailingRules.LinkedSailAngle(ang,da);potential=Math.Max(potential,Speed(tt,ang,o.HalfSail));}
   double score=potential*Math.Cos(offset*Math.PI/128) - 4*Math.Abs(Signed(tt-o.Heading));
   if(score>best){best=score;h=tt;}
  }
 }
 int cw=Signed(h-o.Heading);int next=(o.Heading+Math.Clamp(cw,-sr.MaxTurn(),sr.MaxTurn()))&255;
 bool crewed=w().Ships[Active()[0]].RoomTypes.Select((v,i)=>(v,i)).Where(x=>x.v==0).All(x=>w().FlagshipCabinPersonIds[x.i]!=G.NO_PERSON);
 int ManualAngle(int delta) {
  int val=SailingRules.LinkedSailAngle(o.SailAngle,delta);
  if(crewed&&next!=o.Heading){
   if(o.HalfSail)return (Signed(o.WindAngle-next)/2)&255;
   return SailingRules.LinkedSailAngle(val,-Signed(next-o.Heading));
  }
  return val;
 }
 int ds=SailFit(next);
 // Check both possible resolves around the frame's clock before enabling a normal one-tick move.
 bool Fits(int a) {
  int b=ManualAngle(a);
  int sp=Math.Max(Speed(o.Heading,b,o.HalfSail),Speed(next,b,o.HalfSail))+12;
  int Hdx=sr.Dir(o.Heading),Hdy=sr.Dir((o.Heading+64)&255);
  int Ndx=sr.Dir(next),Ndy=sr.Dir((next+64)&255);
  return WaterLine(fx,fy,fx+Hdx*sp/256,fy-Hdy*sp/256)
      && WaterLine(fx,fy,fx+Ndx*sp/256,fy-Ndy*sp/256);
 }
 if(!Fits(ds)){
   var alt=new[]{0,4,-4}.Where(Fits).OrderBy(x=>Speed(o.Heading,ManualAngle(x),o.HalfSail)).ToArray();
   Need(alt.Length>0,$"下一實刻安全水線不成立（護岸停，未送刻），目標{tx},{ty}");
   ds=alt[0];
 }
 if(o.Rudder!=h) A(new SteerWheel(sr.Dir(h),-sr.Dir((h+64)&255)),"正常舵輪指向水線折點",true);
 if(ds!=0) {
  int old=s.Screen.Ocean!.SailAngle;
  A(new TurnSail(ds),"依可見船艏和風勢按正常帆角一格");
  int now=s.Screen.Ocean!.SailAngle;
  if(Math.Abs(Signed(now-old))>4 && ff==0) {Note("NORMAL_SAIL_LINK",new{old,now,delta=ds,heading=o.Heading,wind=o.WindAngle});}
 }
 uint prev=t();
 Send(TrialOpKind.SeaStep,new SailStep(1),false,"向水線折點正常前進一刻");
 Need(t()-prev<=1,"普通航行送出一刻卻跨多刻");
 if(InSea())Legal(true,80);
}
void Half(bool ok){if(s.Screen.Ocean?.HalfSail!=ok)A(new ToggleHalfSail(ok),ok?"近岸普通半帆":"開水普通全帆");}
bool DockQuestion(int city,string name) {
 if(s.Pending.Kind!=PendingKind.YesNo)return false;
 var phrase=(s.Pending.Text??"")+"/"+string.Join("/",s.Screen.Dialogs.Select(i=>i.Line.ShownText));
 Need(s.Pending.MsgId is >=72 and <=80 && phrase.Contains(name),"遇非目標真靠港問句："+phrase);
 Enemy(160); Yes("答是，正常靠泊"+name);
 for(int i=0;i<100&&s.Pending.Kind==PendingKind.EventDialog;i++){
    Need(city==Korea,"杭州返港冒出未授新劇情");
    A(new AdvanceDialog(),"京城招募的正常無選字幕："+text().Replace('\n',' '));
 }
 Ordinary(); Need(InTown(city),"靠泊後不是指定港的街");return true;
}
void ApproachOceanPoint(){
 phase="杭州首次手航";Supply(Home,true,1800);Half(true);
 int jump=0;
 while(InSea()){
  bool target=fleet().PosX is >=33504 and <=33519 && fleet().PosY is >=6608 and <=6623;
  if(target&&!q().SeaSearch.IsNearLand(fleet().PosX,fleet().PosY))break;
  Need(t()<44&&jump++<150,"D0 安全格未達或控舵過多");
  SailOne(33508,6620,true,false);
  Ordinary();
 }
 Need(InSea()&&fleet().PosX is >=33504 and <=33519&&fleet().PosY is >=6608 and <=6623&&!q().SeaSearch.IsNearLand(fleet().PosX,fleet().PosY),"未達指定五格水域");
 Need(q().SeaSearch.FindTreasure()==null,"安全格竟有寶物，不試");
 Enemy(160);Legal(true,80);A(new ToggleAnchor(true),"五格全水且無寶物，正常下錨");
 Need(InSea()&&s.Screen.Ocean!.Anchored,"未實錨");
 Skills("AT_TRAINING_POINT");

}

void Train(){
 phase="推骰";uint tick=t();string before=WaterCrew();uint cash=g();
 for(int i=1;i<=30000;i++){
  A(new OpenExplore(),"海上探索");
  Need(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=2272 and <=2279,"探索問句");
  Yes("確認探索");
  Need(s.Screen.Dialogs.FirstOrDefault()?.Line.MsgId is >=2145 and <=2150,"探索結果");
  A(new AdvanceDialog(),"確認結果");
  Need(s.Screen.Dialogs.FirstOrDefault()?.Line.MsgId==327,"疲勞報告");
  A(new AdvanceDialog(),"確認疲勞");
  Need(t()==tick && InSea() && g()==cash && s.Screen.Ocean!.Anchored,"訓練變動");
  reps=i;
  if(i is 50 or 15000 or 30000){
   Need(before==WaterCrew(),"訓練消耗或傷害");Skills("TRAIN_"+i);
  }
 }
}
void ReturnHome() {
 phase="杭州返港";Need(InSea()&&s.Screen.Ocean!.Anchored,"不是同訓練錨點");
 A(new ToggleAnchor(false),"正常起錨，向杭州手航返靠");Half(true);uint last=t();
 for(int i=0;i<320;i++){
  Need(t()<95,"再一步會跨第二個午夜，停止");
  SailOne(33472,6628,true,false);
  if(t()/48>last/48){Legal(true,80);Note("ONE_MIDNIGHT",FleetReport(true));}
  last=t();
  if(DockQuestion(Home,"杭州")){Legal(false,80);Note("HANGZHOU_RETURN",FleetReport(false));return;}
  Ordinary();
 }
 Need(false,"真杭州詢港未出");
}

bool Held(int i)=>(w().Items[i].Flags&4)!=0;
void Cash(){
 phase="推骰";int sold=0,clicks=0;var exclude=new HashSet<int>();
 void Enter(int id){A(new EnterFacility(id),"進設施");Ordinary();}
 Enter(0);
 while(sold<49){
  Need(++clicks<=1000000&&s.Pending.Screen==ScreenId.PlazaMenu&&t()==0,"廣場");
  var shop=s.Screen.Plaza!.Shops.First(q=>!exclude.Contains(q.Index)&&s.Pending.MenuOptions!.Any(m=>m.Index==q.Index&&m.Enabled));
  A(new ChooseMenuItem(shop.Index),"與店主交談");
  if(s.Screen.Dialogs.Any(d=>d.Line.MsgId is 727 or 728 or 729 or 806 or 807 or 808 or 809 or 810))exclude.Add(shop.Index);
  if(Held(94))Need(s.Screen.Dialogs.Any(d=>d.Line.MsgId==366),"獎品對話");
  Ordinary(); if(!Held(94))continue;
  A(new LeaveFacility(),"離開廣場");Ordinary();Enter(5);Menu(ScreenId.GuildMenu,1,"賣出寶物");
  A(new SelectGuildMenu(1),"出售寶物");Ordinary();
  Need(s.Screen.ItemSelect!.Items.Any(q=>q.ItemId==94),"94不可售");
  A(new SelectItemSlot(94),"出售94");
  Need(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1274,"確認成交");
  uint b=g();Yes("交付寶物");Ordinary();
  Need(g()==b+40000&&!Held(94)&&w().Items[94].HomeTownId==54&&t()==0,"成交不符");
  if(s.Pending.Kind==PendingKind.Item){A(new CancelItemSelect(),"取消繼續出售");Ordinary();}
  Menu(ScreenId.GuildMenu,5,"離開");A(new LeaveFacility(),"離開公會");Ordinary();
  sold++;
  if(sold is 1 or 14 or 29 or 49)Note("SALE",new{sold,clicks,held23=Held(23),held170=Held(170),rs=r()});
  if(sold<49){exclude.Clear();Enter(0);}
 }
}
ts.StartHuameiFromTitle();
Need(InTown(54)&&g()==40000&&t()==0,"初始");Skills("START");Cash();
Need(InTown(54)&&g()==2000000&&t()==0,"資金");
ApproachOceanPoint();Train();ReturnHome();Skills("END");
Need(Team.All(i=>AbilityRules.CompositeLevel(w().GetPerson(i))==200),"有人未達200");
