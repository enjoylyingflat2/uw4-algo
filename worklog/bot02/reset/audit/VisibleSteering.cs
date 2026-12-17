
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Sailing;
using System.Text.Json;

namespace Gem01Runner;
internal static class VisibleSteering {
 private static Dictionary<int,(int x,int y)>? wheels;
 private static readonly Dictionary<SeaProjection,List<(int x,int y)>[]> pixels = new();
 private static readonly Dictionary<(string,int),int> stats = new();

 static int Diff(int a,int b) => Math.Abs(((a-b+128)&255)-128);
 static void Stat(string mode,int delta) {
   var k=(mode,delta);stats[k]=stats.GetValueOrDefault(k)+1;
 }
 static bool Covered(BattleShipView s,int x,int y) {
   if(s.BattleState is 4 or 5 or 6 || s.ScreenX is not double sx || s.ScreenY is not double sy || s.ScreenSize<=0)return false;
   float z=(float)s.ScreenSize,l=(float)(sx-s.ScreenSize*.5),u=(float)(sy-s.ScreenSize*.625);
   return x>=l&&y>=u&&x<l+z&&y<u+z;
 }
 public static TrialOp Map(TapeSession ts,TrialOp op) {
   if(op.Action is SteerWheel orig) {
     int rr=orig.Dx*orig.Dx+orig.Dy*orig.Dy;
     if(rr is <=0 or >1024)throw new InvalidOperationException($"壓盤越界 n={ts.Ops+1}");
     Stat("original-wheel",0);return op;
   }
   if(op.Action is SteerToward)throw new InvalidOperationException($"尚未驗證外部提供的海面點擊 n={ts.Ops+1}");
   if(op.Action is not SteerRudder r)return op;
   int requested=r.Heading&255;
   if((requested&31)==0){Stat("original-key",0);return op;}
   var rules=ts.Rules.Sailing;
   var screen=ts.Session.Screen;
   var ocean=screen.Ocean ?? throw new InvalidOperationException($"無操舵畫面 n={ts.Ops+1}");
   var scene=ocean.Scene;
   bool battle=ts.Session.Pending.Screen==ScreenId.NavalBattleView;
   if(!battle&&ocean.Anchored){
      Stat("anchored-noop",0);
      return op with{Action=new SteerRudder(0),Doing=op.Doing+"（下錨中按8無效）"};
   }
   if(wheels==null){
     wheels=new();
     for(int y=-32;y<=32;y++)for(int x=-32;x<=32;x++){
       int q=x*x+y*y;if(q is >0 and <=1024)wheels.TryAdd(rules.Atan256(x,y),(x,y));
     }
   }
   if(scene!=null&&!pixels.ContainsKey(scene.Projection)){
     var pix=Enumerable.Range(0,256).Select(_=>new List<(int,int)>()).ToArray();
     pixels.Add(scene.Projection,pix);
     for(int y=SeaProjection.ViewTop;y<SeaProjection.ViewBottom;y++)
      for(int x=SeaProjection.ViewLeft;x<SeaProjection.ViewRight;x++){
       if(scene.Projection.ScreenToTexelLinear(x,y) is not (double tx,double ty))continue;
       int dx=(int)Math.Floor(tx+.5)-SeaProjection.AnchorU,dy=(int)Math.Floor(ty+.5)-SeaProjection.AnchorV;
       pix[rules.Atan256(dx,dy)].Add((x,y));
      }
   }
   for(int d=0;d<=128;d++){
     int p=(requested+d)&255,m=(requested-d)&255;
     // If tied, prefer the heading closer to the actual last rudder to avoid useless steering reversals.
     if(ocean.Rudder is int old&&Diff(m,old)<Diff(p,old))(p,m)=(m,p);
     for(int hix=0;hix<(p==m?1:2);hix++){
       int h=hix==0?p:m;
       PlayerAction? action=null;string mode="";
       if((h&31)==0){action=new SteerRudder(h);mode="key";}
       else if(!ocean.Anchored&&wheels.TryGetValue(h,out var t)){action=new SteerWheel(t.x,t.y);mode="wheel";}
       else if(scene!=null){
         foreach(var (px,py)in pixels[scene.Projection][h]){
           if(!battle&&(Math.Pow((px-248)/24.5,2)+Math.Pow((py-243)/23.0,2)<=1))continue;
           if(battle && screen.NavalBattle?.Ships.Any(s=>Covered(s,px,py))==true)continue;
           if(scene.ScreenToWorld(px,py) is not (int wx,int wy))continue;
           if(!battle&&SeaShipHitTest.ShipAt(ts.World,wx,wy)!=null)continue;
           var fl=ts.Bot.PlayerFleet;
           if(rules.DirectionTo(fl.PosX,fl.PosY,wx,wy)!=h)continue;
           action=new SteerToward(wx,wy);mode="sea-pixel";
           break;
         }
       }
       if(action!=null){
         if(d>0 && !stats.ContainsKey((mode,d)))Console.WriteLine($"[VISIBLE-STEER-FIRST-DELTA] n={ts.Ops+1} t={ts.Tick} request={requested} genuine={h} mode={mode}");
         Stat(mode,d);
         return op with{Action=action,Doing=$"{op.Doing} [UI {mode}, {h}]"};
       }
     }
   }
   throw new InvalidOperationException($"未找到當下可用的舵角 n={ts.Ops+1}");
 }
 public static void Report() => Console.WriteLine("[VISIBLE-STEER-SUMMARY] "+JsonSerializer.Serialize(stats.OrderBy(k=>k.Key.Item1).ThenBy(k=>k.Key.Item2).Select(k=>new{mode=k.Key.Item1,delta=k.Key.Item2,count=k.Value})));
}
