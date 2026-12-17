#!/usr/bin/env python3
"""Combine validated x2 F19 route with optional early K4/K8 and optional R5 chase.
python3 x2.py <game> <new out> <clean sprint> [lead-k8-skiptruce-firstshare-tactic ...]
tactic 0=stock, 1=keep150, 2=keep+46, 3=keep+55, 4=keep+50. No RNG inspection. Research only."""
import sys,os
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
import north,r2,combo as runf19e
original=north.r.adapt

def overlay(f,b,variant):
    s=runf19e.f19(f,r2.lime(f,original(f,b,variant),"r2a"))
    if f=="CampaignSeaEastEnd.cs":
        a=s.index('        int shipCnt = ts.Bot.PlayerShips.Count();',s.index('OpenDockCrewAlloc(), "旗艦40餘船0"'))
        b=s.index('        ts.Submit(new ConfirmCrewAlloc(), "確認40/0水手");',a)
        s=s[:a]+"""
        if(int.Parse(Environment.GetEnvironmentVariable("R3")!.Split('-')[4])==0){
"""+s[a:b]+"""
        }else{
            int n=ts.Bot.PlayerShips.Count();
            var cap3=ts.Session.Screen.CrewAlloc!;
            int keep=Math.Min(cap3.Target,Math.Min(cap3.Rows[0].Capacity,150));
            Console.WriteLine($"[R3-KEEP] t={ts.Tick} available={cap3.Target} keep={keep}");
            for(int k=n-1;k>=0;k--) ts.Submit(new AdjustCrewAlloc(k,k==0?keep:0),"R5 retain");
        }
"""+s[b:]
        for key,old,offset in [('optDist','longRange ? 60 : 52',''),('outerPull','longRange ? 70 : 62','+19'),('outerDirect','longRange ? 82 : 72','+33'),('innerPush','longRange ? 50 : 44','-9'),('panicDist','longRange ? 40 : 35','-15')]:
            extra='int plan3=int.Parse(Environment.GetEnvironmentVariable("R3")!.Split(\'-\')[4]); int aim3=plan3 switch {2=>46,3=>55,4=>50,_=>0}; ' if key=='optDist' else ''
            s=north.r.replace(s,f'int {key} = {old};',extra+f'int {key} = aim3>0 ? aim3{offset} : {old};')
    return s

if __name__=="__main__":
    os.environ.update(BOT02_SEED='503003',BOT02_MODE='x2',BOT02_INN='10')
    north.r.adapt=overlay
    if len(sys.argv)==4:sys.argv.extend(['0-0-0-0-0','0-0-0-0-2','0-0-0-0-1','0-0-0-0-3','16-3-0-1-0','12-3-0-0-0'])
    north.main()
