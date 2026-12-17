#!/usr/bin/env python3
"""Research, not a B tape. Run next to combo.py, run.py and r2.py.
python3 africa.py GAME afout d2,d4,r0,r2
dN normal route, threshold of N extra capital letters before last port/revisit.
rN sail from T35 to T37 first, then T75 -> T36 -> T34 + N letters while buying out capital.
"""
import argparse,re,tempfile
from concurrent.futures import ThreadPoolExecutor
import combo
from run import replace,git,P,CORE
vanilla=combo.f19

def adapt(f,s):
    s=vanilla(f,s)
    if f!="CampaignAfricaIndia.cs":return s
    key='        ts.DepartManual(true, "直航索法拉(T34)");'
    s=replace(s,key,"""
        string am=Environment.GetEnvironmentVariable("BOT02_MODE")!;
        bool rev=am[2]=='r' && ts.CurrentTown==35 && ts.IsInTownIdle() && SchemeRules.State(ts.World,3,12)==2;
        int afN=am[3]-'0';
        var capLetters=new HashSet<int>();
        void ApplyPressure(int p){
            if(afN==0||!ts.IsInTownIdle()||!ts.Rules.Town.IsFacilityOpen(p,4)
                || ts.World.Forces[12].CapitalTownId!=34 || (ts.World.Towns[34].TownFlags&2)==0
                || Pct(ts.World,34,12)==0 || !ts.Rules.Deck.CheckPlace(3,19).Ok)return;
            int active=ts.World.SchemeSlots.Count(i=>i.ForceA==3&&i.ForceB==12&&i.Kind==8&&i.TargetTownId==34);
            if(active>=afN || capLetters.Contains(p))return;
            int sent=CampaignCaribbean.SendBadmouthAsHuamei(ts,12,34,afN-active,"索法拉戰前佈局");
            if(sent>0){capLetters.Add(p);LogM($"[AF] {am} T{p}→34 {sent} letters");}
        }
        if (rev) {
            foreach (int p in new[]{37,75,36}){
                if(Pct(ts.World,p,12)==0||Pct(ts.World,p,12)==100)continue;
                if(ts.IsInTownIdle())ts.DepartManual(true,"東非先外港");
                var lr=sail.SailToPort(p,mode,55,$"外港 T{p}",maxRetreats:3);
                if(lr.AbortedByBlockade)break;
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts,p,12,reserveGold:32000);
                LogM($"[AF] {am} T{p} now={Pct(ts.World,p,12)}");
            }
        }
        if(ts.IsInTownIdle())ts.DepartManual(true, "直航索法拉(T34)");
""")
    key='        if (EmptyPct(ts.World, 34) > 0) CampaignMed.BuyAllEmptySharesCheapest(ts, 34, reserveGold: 80000);'
    s=replace(s,key,'        if(rev)ApplyPressure(34);\n'+key)
    key='            LogM("索法拉 T34 首輪壓到底");'
    s=replace(s,key,key+'\n            if(rev)ApplyPressure(34);')
    key='            if (leg.AbortedByBlockade) return false;'
    s=replace(s,key,key+'\n            if(!rev && pId==37)ApplyPressure(37);')
    key='            LogM($"東非清港 T{pId}'
    s=replace(s,key,'            if(!rev&&pId==37)ApplyPressure(37);\n'+key)
    return s
def main():
    ap=argparse.ArgumentParser()
    ap.add_argument("game",type=P)
    ap.add_argument("out",type=P)
    ap.add_argument("modes")
    ap.add_argument("--repo",type=P,default=P.cwd())
    ap.add_argument("--source",type=P)
    a=ap.parse_args()
    g=a.game.resolve()
    a.out=a.out.resolve()
    if git(g,"rev-parse","HEAD").decode().strip()!=CORE or git(g,"status","--porcelain","--untracked-files=no"):raise ValueError("Need clean pinned game")
    modes=a.modes.split(",")
    if any(not re.fullmatch(r"[dr][0-5]",v) for v in modes):raise ValueError(modes)
    a.out.mkdir(exist_ok=False,parents=True)
    combo.f19=adapt
    with tempfile.TemporaryDirectory(prefix="huamei_AF_") as td,ThreadPoolExecutor(max_workers=2) as pool:
        st=combo.build(g,a,"af",P(td))
        jobs=[pool.submit(combo.run,g,a,st,503003,"x2"+v) for v in modes]
        for j in jobs:j.result()
if __name__=="__main__":main()
