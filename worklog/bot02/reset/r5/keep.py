#!/usr/bin/env python3
"""R5 keep post-shark crew rather than firing them and then rehiring."""
from pathlib import Path
src=Path(__file__).with_name("r5.py").read_text()
def patch5(old,new):
    global src
    if src.count(old)!=1: raise ValueError(old)
    src=src.replace(old,new)
patch5('["base","auto","plain"]','["keep144","keep154","keep164"]')
patch5('["base","auto","plain","combat"','["keep144","keep150","keep154","keep156","keep160","keep164","keep170","keep180","keep200","keep220","base","auto","plain","combat"')
patch5('    elif f=="CampaignSeaEastEnd.cs":','''    elif f=="CampaignSeaEastEnd.cs":
        a=s.index('        int shipCnt = ts.Bot.PlayerShips.Count();',s.index('OpenDockCrewAlloc(), "旗艦40餘船0"'))
        b=s.index('        ts.Submit(new ConfirmCrewAlloc(), "確認40/0水手");',a)
        s=s[:a]+"""
        int shipCnt = ts.Bot.PlayerShips.Count();
        var cv5=ts.Session.Screen.CrewAlloc!;
        int retain5=Math.Min(cv5.Target,Math.Min(cv5.Rows[0].Capacity,int.Parse(TapeSession.V5[4..])));
        Console.WriteLine($"[KEEP5] t={ts.Tick} total={cv5.Target} cap={cv5.Rows[0].Capacity} keep={retain5}");
        for (int k=shipCnt-1;k>=0;k--) ts.Submit(new AdjustCrewAlloc(k,k==0?retain5:0),"R5 keep sailors");
"""+s[b:]''')
exec(compile(src,"r5.py","exec"))
