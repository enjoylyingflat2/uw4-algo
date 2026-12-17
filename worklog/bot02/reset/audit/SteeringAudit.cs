using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Sailing;
using System.Text.Json;

namespace Gem01Runner;
internal static class SteeringAudit {
  private static readonly Dictionary<(string screen,string kind,int angle, bool anchored), (int count, int first)> totals = new();
  private static readonly Dictionary<SeaProjection,List<(int px,int py,int dx,int dy)>[]> byProjection = new();
  private static Dictionary<int,(int x,int y)>? wheel;
  private static bool PixelInShip(BattleShipView s,int x,int y) {
    if (s.BattleState is 4 or 5 or 6 || s.ScreenX is not double sx || s.ScreenY is not double sy || s.ScreenSize<=0) return false;
    float w=(float)s.ScreenSize,l=(float)(sx-s.ScreenSize*.5),t=(float)(sy-s.ScreenSize*.625);
    return x>=l && y>=t && x<l+w && y<t+w;
  }
  public static void Observe(TapeSession t, TrialOp op) {
    if(op.Action is not (SteerRudder or SteerWheel or SteerToward))return;
    var snap=t.Session.Screen; var ocean=snap.Ocean; var scene=ocean?.Scene; var sail=t.Rules.Sailing;
    bool battle=t.Session.Pending.Screen==ScreenId.NavalBattleView;
    string screen=t.Session.Pending.Screen.ToString();
    bool anchor=ocean?.Anchored==true;
    int n=t.Ops+1;
    int h=-1;
    string kind;
    (int px,int py)? hit=null;
    if(wheel==null){
      wheel=new();
      for(int y=-32;y<=32;y++)for(int x=-32;x<=32;x++){
        int q=x*x+y*y;if(q is >0 and <=1024)wheel.TryAdd(sail.Atan256(x,y),(x,y));
      }
    }
    if(op.Action is SteerWheel w){
      int d2=w.Dx*w.Dx+w.Dy*w.Dy;
      h=sail.Atan256(w.Dx,w.Dy);
      kind=d2 is >0 and <=1024?"original-wheel":"OUTSIDE-wheel";
    } else if(op.Action is SteerToward){ kind="original-toward"; }
    else {
      h=((SteerRudder)op.Action!).Heading&255;
      if((h&31)==0)kind="key";
      else if(!battle && anchor)kind="ocean-anchored-noop";
      else if(!anchor && wheel.TryGetValue(h,out var wp)) {kind="equiv-wheel";hit=(568+wp.x,384+wp.y);}
      else if(scene==null)kind="NO-scene";
      else {
        kind="NO-witness";
        if(!byProjection.TryGetValue(scene.Projection,out var grid)){
          grid=Enumerable.Range(0,256).Select(_=>new List<(int,int,int,int)>()).ToArray();
          byProjection.Add(scene.Projection,grid);
          for(int py=SeaProjection.ViewTop; py<SeaProjection.ViewBottom;py++)
            for(int px=SeaProjection.ViewLeft; px<SeaProjection.ViewRight;px++){
              if(scene.Projection.ScreenToTexelLinear(px,py) is not (double tx,double ty))continue;
              int dx=(int)Math.Floor(tx+.5)-SeaProjection.AnchorU,dy=(int)Math.Floor(ty+.5)-SeaProjection.AnchorV;
              grid[sail.Atan256(dx,dy)].Add((px,py,dx,dy));
            }
        }
        foreach(var (px,py,dx,dy) in grid[h]){
          if(!battle && (Math.Pow((px-248)/24.5,2)+Math.Pow((py-243)/23.0,2)<=1))continue;
          if(battle && snap.NavalBattle?.Ships.Any(s=>PixelInShip(s,px,py))==true)continue;
          if(scene.ScreenToWorld(px,py) is not (int wx,int wy))continue;
          if(!battle && SeaShipHitTest.ShipAt(t.World,wx,wy)!=null)continue;
          var fl=t.Bot.PlayerFleet;
          if(sail.DirectionTo(fl.PosX,fl.PosY,wx,wy)!=h)continue;
          kind="equiv-sea";hit=(px,py);break;
        }
      }
    }
    var key=(screen,kind,h,anchor);
    var was=totals.TryGetValue(key,out var found)?found:(count:0,first:n);
    totals[key]=(was.count+1,was.first);
    if (was.count==0 && (kind.StartsWith("NO-") || kind=="OUTSIDE-wheel"))
      Console.WriteLine($"[STEER-UNWITNESSED] n={n} t={t.Tick} phase={t.Phase} screen={screen} h={h} anchored={anchor} pos={t.Bot.PlayerFleet.PosX},{t.Bot.PlayerFleet.PosY} rudder={ocean?.Rudder} doing={op.Doing}");
    if (was.count==0 && kind=="equiv-sea" && hit is var sp)
      Console.WriteLine($"[STEER-WITNESS] n={n} t={t.Tick} screen={screen} h={h} at={sp}");
  }
  public static void Report() {
    var data=totals.OrderBy(k=>k.Key.screen).ThenBy(k=>k.Key.kind).ThenBy(k=>k.Key.angle).Select(k=>new {k.Key.screen,k.Key.kind,k.Key.angle,k.Key.anchored,k.Value.count,k.Value.first});
    Console.WriteLine("[STEER-SUMMARY] "+JsonSerializer.Serialize(data));
  }
}
