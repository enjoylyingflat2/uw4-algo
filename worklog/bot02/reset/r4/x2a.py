"""R4 second direction. Requires run.py, r2.py and combo.py from the same Bot02 reset experiment. Only alter SEG5; x2a, x2b, x2c have identical x2 before that."""
from pathlib import Path
from run import replace
import combo as engine
original=engine.f19
def f16(f,s):
    s=original(f,s)
    if f!="CampaignSeaEastEnd.cs":return s
    tag='        if (!f16First) throw'
    s=replace(s,tag,'''        string sea = Environment.GetEnvironmentVariable("BOT02_MODE")?.Substring(2)??"";
        if(sea.Length>0) LogM($"R4 {sea} 開局：#20={ts.World.Fleets[20].PosX}:{ts.World.Fleets[20].PosY} F16={string.Join(',',AllF16Ports().Select(p=>$"T{p}:{Pct(ts.World,p,16)}%"))}");
'''+tag)
    tag='                if (nextTarget >= 0)\n'
    s=replace(s,tag,'''                if(sea is "b" or "c"){
                    int[] seq = sea=="c"?[51,52,53,83,84,50]:[84,83,53,52,51,50];
                    int pick=seq.FirstOrDefault(p=>p!=ts.CurrentTown && allEnemy.Contains(p) && WorthSailingBuy(p) && (!skipUntil.TryGetValue(p,out int r)||f16Rounds>=r),-1);
                    if(pick>=0) nextTarget=pick;
                }
                if(sea.Length>0 && nextTarget>=0 && ts.World.Forces[16].CapitalTownId!=98){
                    foreach(int p in allEnemy.Where(p=>p!=nextTarget && CanBadmouthFromHere(p) && Pct(ts.World,p,16)<=18).OrderBy(p=>p==cap16?0:1)){
                        int remain=Pct(ts.World,p,16);
                        int inF=ts.World.SchemeSlots.Count(s=>s.ForceA==3&&s.ForceB==16&&s.Kind==8&&s.TargetTownId==p);
                        int salvo=Math.Min(4,(remain+2)/3+1)-inF;
                        if(salvo<=0 || !ts.Rules.Town.IsFacilityOpen(ts.CurrentTown,4) || !CampaignCaribbean.CanPlanToday(ts,ts.CurrentTown) || ts.Rules.Schemes.FreePlayerSlot()<0) continue;
                        int n=CampaignCaribbean.SendBadmouthAsHuamei(ts,16,p,salvo,"R4 預融反買");
                        if(n>0) LogM($"R4 {sea} K8 T{ts.CurrentTown}→{p} {remain}%*{n}");
                    }
                }
'''+tag)
    a=s.index('            foreach (int pId in new[] { 51, 50, 84, 83, 93, 53, 52 })')
    s=s[:a]+s[a:].replace('foreach (int pId in new[] { 51, 50, 84, 83, 93, 53, 52 })','foreach (int pId in sea=="b"?new[]{51,50}:sea=="c"?new[]{52,53,83,84,50}:new[]{51,50,84,83,93,53,52})',1)
    return s
engine.f19=f16
import argparse,tempfile,re
from concurrent.futures import ThreadPoolExecutor
from run import P,git
import run as ref
def launch():
    ap=argparse.ArgumentParser()
    ap.add_argument("game",type=P)
    ap.add_argument("out",type=P)

    ap.add_argument("modes",help="x2=control, x2a=pre-salvo, x2b=reduced scouting, x2c=reverse scouting")
    ap.add_argument("seeds",help="start seeds, comma-separated")
    ap.add_argument("--repo",type=P,default=P.cwd())
    ap.add_argument("--source",type=P)
    a=ap.parse_args()
    g=a.game.resolve()
    a.out=a.out.resolve()
    if git(g,"rev-parse","HEAD").decode().strip()!=ref.CORE or git(g,"status","--porcelain","--untracked-files=no"):raise ValueError("Need clean pinned game")
    modes=a.modes.split(",")
    if any(not re.fullmatch(r"x2[abc]?",v) for v in modes):raise ValueError(modes)
    a.out.mkdir(exist_ok=False,parents=True)
    with tempfile.TemporaryDirectory(prefix="huamei_F19_") as td,ThreadPoolExecutor(max_workers=3) as pool:
        st=engine.build(g,a,"f19",P(td))
        jobs=[pool.submit(engine.run,g,a,st,int(seed),v) for seed in a.seeds.split(",") for v in modes]
        for j in jobs:j.result()
if __name__=="__main__":launch()
