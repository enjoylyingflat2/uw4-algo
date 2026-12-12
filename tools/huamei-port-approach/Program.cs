using Uw4.Bot.Nav;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using System.Text.Json;
var data=BotSession.GameData.Load(args[0]);
var s=Uw4.Bot.Video.HeadlessVideo.StartAtTitle(data,503003u);
var bs=BotSession.Attach(s,data,"title→newgame_3");int n=0;
using var outp=new StreamWriter(File.Open(args[3],FileMode.CreateNew));int nn=0;
void WriteA(PlayerAction act){outp.WriteLine(JsonSerializer.Serialize(new{t="a",n=++nn,kind=act.GetType().Name,args=(object)act,ok=true}));}
void H(){outp.WriteLine(JsonSerializer.Serialize(new{t="h",n=nn,tick=bs.World.WorldTick,hash=ActionTape.StateHash(bs)}));outp.Flush();}
void DR(){
 for(int i=0;i<200 && s.Pending.Kind==PendingKind.EventDialog;i++){
  if(!bs.TrySubmit(new AdvanceDialog())) throw new Exception(bs.LastReject);WriteA(new AdvanceDialog());
 }
 s.DismissAllDialogs();
}
void A(PlayerAction z){if(!bs.TrySubmit(z))throw new Exception($"{z}: {bs.LastReject}, {s.Pending.Screen}/{s.Pending.Kind}");WriteA(z);DR();}
void Y(bool yn){if(!bs.TryAnswer(yn))throw new Exception(bs.LastReject);outp.WriteLine(JsonSerializer.Serialize(new{t="y",n=++nn,yes=yn,ok=true}));DR();}
var types=typeof(PlayerAction).Assembly.GetTypes().Where(t=>typeof(PlayerAction).IsAssignableFrom(t)&&!t.IsAbstract).ToDictionary(t=>t.Name);
foreach(var line in File.ReadLines(args[1])){
outp.WriteLine(line);
 using var j=JsonDocument.Parse(line);var e=j.RootElement;
 string? a=e.GetProperty("t").GetString();
 if(a=="h"){if(e.GetProperty("hash").GetString()!=ActionTape.StateHash(bs))throw new Exception($"hash{n}");continue;}
 if(a=="a"? !bs.TrySubmit((PlayerAction)e.GetProperty("args").Deserialize(types[e.GetProperty("kind").GetString()!])!):!bs.TryAnswer(e.GetProperty("yes").GetBoolean()))throw new Exception($"bad{n}");
 if(s.Pending.Kind!=PendingKind.EventDialog)s.DismissAllDialogs();n++;
}
nn=n;
var w=bs.World;var r=bs.Queries.For(w);var f=bs.PlayerFleet;var nav=new SeaNavigator(bs,bs.Queries,new List<string>());
int dest=int.Parse(args[2]);var port=w.TownStatics[dest];int px=port.SeaEntryX,py=port.SeaEntryY;
if(!bs.AtSea||s.Pending.Screen!=ScreenId.OceanSceneView) throw new Exception("Not at sea");
int wind=r.Sailing.ConditionsAt(f.PosX,f.PosY).WindAngle,heading=r.Sailing.Atan256(px-f.PosX,py-f.PosY);
var pts=Approach.Choose(f.PosX,f.PosY,px,py,heading,wind,args[4] switch {"bend"=>true,"direct"=>false,"auto"=>null,_=>throw new ArgumentException()});
var t=w.WorldTick;int leg=0;
Console.WriteLine($"start={t} xy={f.PosX},{f.PosY} wind={wind} relative={(heading-wind)&255} via={string.Join(';',pts)}");
void Next()=>nav.SetDestination(leg<pts.Length?new SeaDestination(null,pts[leg].X,pts[leg].Y,"approach"):SeaDestination.Town(w,dest,port.Name));
Next();
for(int i=0;i<400 && bs.AtSea && nav.SailableDays()>2;i++){
 if(s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId is >=70 and <=76){Y(s.Pending.Text!.Contains(port.Name));continue;}
 if(s.Pending.Screen!=ScreenId.OceanSceneView)break;
 if(leg<pts.Length && Math.Pow(f.PosX-pts[leg].X,2)+Math.Pow(f.PosY-pts[leg].Y,2)<3600){leg++;Next();continue;}
 var action=nav.NextAction();
 if(action is not (TurnSail or SailStep))break;
 A(action);
}
H();bool landed=!bs.AtSea&&s.Pending.Screen==ScreenId.TownSceneView&&bs.CurrentTown==dest;
Console.WriteLine($"landed={landed} port={(landed?port.Name:"-")} tick={w.WorldTick} dt={w.WorldTick-t} crew={bs.PlayerShips.Sum(v=>v.SailorCount)} water={bs.PlayerShips.Sum(v=>v.Water)} food={bs.PlayerShips.Sum(v=>v.Food)} days={nav.SailableDays()} gold={bs.Gold}");
return landed?0:1;
