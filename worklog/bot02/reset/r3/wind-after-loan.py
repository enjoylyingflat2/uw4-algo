#!/usr/bin/env python3
"""W19: wind-time A* on sixteen directions for long voyages, without new in-game actions.
Same W11 title, money/crew and actual visible steering; short and near-coast searches retain W11.
Usage: env R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 python3 wind16.py GAME OUT 56000000 --source CLEAN_SPRINT
"""
from pathlib import Path
import runpy
lab=Path(__file__).resolve().parents[1]

def change(s):
    def rep(a,b):
        nonlocal s
        if s.count(a)!=1: raise ValueError(a)
        s=s.replace(a,b)
    key='        // 快取氣候格'
    rep(key+r' (50x25) × 8 方向 的基礎速度（精細/刻），大幅加速 A*', '''        bool prefixOk = Environment.GetEnvironmentVariable("R3WIND_START")!="loan" || _ts.Session.EventRecordState(257).Completed;
        bool widen = prefixOk && useLookahead && PassMap.PixelDistance(startX,startY,goalX,goalY)>=1800;
        if(widen){
            dxs=dxs.Concat(new[]{1,2,2,1,-1,-2,-2,-1}).ToArray();
            dys=dys.Concat(new[]{-2,-1,1,2,2,1,-1,-2}).ToArray();
            dirHeadings=dxs.Zip(dys,(dx,dy)=>Sail.Atan256(dx*4096,dy*4096)).ToArray();
            stepPx=stepPx.Concat(Enumerable.Repeat(Math.Sqrt(5)*Tile,8)).ToArray();
            Console.WriteLine($"[W19] widen t={_ts.Tick} ({startX},{startY})→({goalX},{goalY})");
        }
        int dirs=dxs.Length;
        // 風時成本仍取當前已可用海況。寬方向只跨完全開闊格。''')
    rep('new double[50 * 25 * 8]', 'new double[50 * 25 * dirs]')
    rep('(cy * 50 + cx) * 8 + dirIdx','(cy * 50 + cx) * dirs + dirIdx')
    rep('for (int d = 0; d < 8; d++)\n            {\n                int nx', 'for (int d = 0; d < dirs; d++)\n            {\n                int nx')
    rep('if ((d & 1) == 1 && (Map.Level(cx + dxs[d], cy) == 0 || Map.Level(cx, cy + dys[d]) == 0))','if (d<8 && (d & 1) == 1 && (Map.Level(cx + dxs[d], cy) == 0 || Map.Level(cx, cy + dys[d]) == 0))')
    rep('                double pxpt = GetDirPxPerTick(nx, ny, d);','''                double pxpt;
                if(d>=8){
                    int sx=Math.Sign(dxs[d]),sy=Math.Sign(dys[d]);
                    int mx=cx+(Math.Abs(dxs[d])==2?sx:0),my=cy+(Math.Abs(dys[d])==2?sy:0);
                    if(lvl<2 || Map.Level(cx,cy)<2 || Map.Level(mx,my)<2 || Map.Level(cx+sx,cy+sy)<2 ||
                       Map.Level(cx+sx,cy)<2 || Map.Level(cx,cy+sy)<2) continue;
                    pxpt = 2/(1/GetDirPxPerTick(cx,cy,d)+1/GetDirPxPerTick(nx,ny,d));
                }else pxpt = GetDirPxPerTick(nx, ny, d);''')
    return s

# The parent reads original bytes to verify pinned blob, so adapt at named generation step instead.
import sys
sys.path.insert(0,str(lab))
import f19
prev=f19.f19
def apply(name,s):
    s=prev(name,s)
    return change(s) if name=='SailingEngine.cs' else s
f19.f19=apply
runpy.run_path(str(Path(__file__).with_name('india-cargo.py')),run_name='__main__')
