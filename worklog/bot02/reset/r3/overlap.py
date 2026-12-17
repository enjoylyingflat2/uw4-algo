#!/usr/bin/env python3
"""R3 overlaps F4's last K8 with T1 -> T0 return & 12 cargo days; normal resources, visible steering.
Usage: python3 overlap.py RESET_DIR R6_DIR GAME SOURCE OUT joint99
Set R3_FLIGHT to 2,3,4 (=min letters in flight before leaving T1).
Uses exactly the R5/visible.py builder and writes no files outside OUT.
"""
import sys,os
from pathlib import Path
reset=Path(sys.argv[1]).resolve()
def overlap(src):
    path=src/"CampaignNorthProof.cs"
    s=path.read_text()
    # Give the remaining K8s the return sail and shipyard interval, instead of waiting before departing
    start=s.index("        // 先清掉多餘雜貨，並在倫敦買")
    end=s.index("        // 阿姆斯特丹(T2)：酒館 E125",start)
    cargo=s[start:end]
    s=s[:start]+"        if(!cargoWrapped) CargoOnLastLeg();\n"+s[end:]
    key="        int rounds = 0;"
    assert s.count(key)==1
    s=s.replace(key,'''        bool cargoWrapped=false;
        void CargoOnLastLeg(){
'''+cargo+'''            cargoWrapped=true;
        }
        int needFlight=int.Parse(Environment.GetEnvironmentVariable("R3_FLIGHT")??"3");
        bool ReadyToLeave(){
            return !cargoWrapped && ts.CurrentTown==1 && Pct(ts.World,0,3)>=70
                && Pct(ts.World,1,4)>0 && Pct(ts.World,1,4)<=5
                && !Enumerable.Range(0,ts.World.Towns.Length).Any(t=>t!=1 && Pct(ts.World,t,4)>0)
                && ts.World.SchemeSlots.Count(s=>s.ForceA==3 && s.ForceB==4 && s.Kind==8 && s.TargetTownId==1)>=needFlight;
        }
'''+key)
    key="                    if (sentAny) continue;"
    i=s.index(key,s.index("        int rounds = 0;"))
    s=s[:i]+"                    if (ReadyToLeave())break;\n"+s[i:]
    key='            LogM($"第{rounds}輪結算後狀態");'
    assert s.count(key)==1
    s=s.replace(key,'''            if(ReadyToLeave()){
                LogM($"[R3X] depart T1 after {needFlight} K8, before settlement");
                ts.DepartManual(true,"布利斯特餘股在途，返倫敦先採購");
                var attempt=sail.SailToPort(0,mode,26,"T1→T0 同時等壞話",maxRetreats:3);
                if(attempt.AbortedByBlockade || ts.CurrentTown!=0 || !ts.IsInTownIdle())throw new Exception("R3X blocked return to T0");
                CargoOnLastLeg();
                LogM("[R3X] cargo bought during K8 settlement");
            }
'''+key)
    path.write_text(s)
v=reset/"r5"/"visible.py"
s=v.read_text()
key='ch(\'("[R5X]","★E261"'
assert s.count(key)==1
s=s.replace(key,'''ch('env=dict(os.environ,R6CASH=', 'overlap(stage)\\nenv=dict(os.environ,R6CASH=')
'''+key)
__file__=str(v)
exec(compile(s,str(v),"exec"))
