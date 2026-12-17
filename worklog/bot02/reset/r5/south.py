#!/usr/bin/env python3
"""Standalone transform after generating a Sprint source tree; for the T38 exit only."""
def steer(s):
    key="        int lastRetreatCmd = -999;"
    assert s.count(key)==1
    s=s.replace(key,'''        // Only engage on entry into a battle at Basra's estuary, not open sea, other fights or normal sailing.
        bool south38 = _ts.Bot.PlayerFleet.PosX is >=25395 and <=25465 && _ts.Bot.PlayerFleet.PosY is >=6810 and <=6865;
        if(south38) Console.WriteLine($"[R5S] start t={_ts.Tick} ({_ts.Bot.PlayerFleet.PosX},{_ts.Bot.PlayerFleet.PosY})");
'''+key)
    key="                if (score > bestRetreatScore)"
    assert s.count(key)==1
    s=s.replace(key,'''                // Prefer the southeast outlet instead of reversing into the narrow north bank to get away from the eastern fleet.
                if(south38 && step<90 && fy<7120 && fx>=25300 && fx<=25720 && openDist>=24)
                {
                    int outlet=fy<6912 ? 112 : 100;
                    int err=Math.Abs(SignedAngle(c-outlet));
                    if(err<=28)
                       score=1e7 + Math.Min(openDist,160)*3 - 30*err + Math.Min(160,(double)spd)*2;
                }
'''+key)
    return s

if __name__=="__main__":
    from pathlib import Path
    p=Path(__file__).parent
    t=(p/"return.py").read_text()
    key='f.write_text(t)'
    assert t.count(key)==1
    t=t.replace(key,key+"""
g=stage/"SailingEngine.cs"
g.write_text(steer(g.read_text()))
""")
    exec(compile(t,"return.py","exec"))
