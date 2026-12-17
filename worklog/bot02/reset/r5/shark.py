#!/usr/bin/env python3
"""R5 keep post-shark crew rather than firing them and then rehiring."""
from pathlib import Path
src=Path(__file__).with_name("r5.py").read_text()
def patch5(old,new):
    global src
    if src.count(old)!=1: raise ValueError(old)
    src=src.replace(old,new)
patch5('["base","auto","plain"]','["sharkC","sharkT","sharkF"]')
patch5('["base","auto","plain","combat"','["sharkC","sharkT","sharkF","keep154","keep156","keep160","keep164","keep170","keep180","keep200","keep220","base","auto","plain","combat"')
patch5('    elif f=="CampaignSeaEastEnd.cs":','''    elif f=="CampaignSeaEastEnd.cs":
        a=s.index('        int shipCnt = ts.Bot.PlayerShips.Count();',s.index('OpenDockCrewAlloc(), "旗艦40餘船0"'))
        b=s.index('        ts.Submit(new ConfirmCrewAlloc(), "確認40/0水手");',a)
        s=s[:a]+"""
        int shipCnt = ts.Bot.PlayerShips.Count();
        var cv5=ts.Session.Screen.CrewAlloc!;
        int retain5=Math.Min(cv5.Target,Math.Min(cv5.Rows[0].Capacity,150));
        Console.WriteLine($"[KEEP5] t={ts.Tick} total={cv5.Target} cap={cv5.Rows[0].Capacity} keep={retain5}");
        for (int k=shipCnt-1;k>=0;k--) ts.Submit(new AdjustCrewAlloc(k,k==0?retain5:0),"R5 keep sailors");
"""+s[b:]''')
patch5('    return s\nfor f,blob', '''    if f=="CampaignSeaEastEnd.cs":
        s=repl(s,'            if (ts.Session.Screen.Remodel!.CannonId != targetCannon && avail.Contains(targetCannon))', """
            if (TapeSession.V5=="sharkC") targetCannon = new[] {5,4,3,2,1}.FirstOrDefault(c=>avail.Contains(c),targetCannon);
            Console.WriteLine($"[CANNON5] k={k} actual={targetCannon} avail={string.Join(',',avail)}");
            if (ts.Session.Screen.Remodel!.CannonId != targetCannon && avail.Contains(targetCannon))""")
        s=repl(s,'ts.Submit(new RemodelAction(98), $"船{k}裝裝甲板");','if(TapeSession.V5!="sharkF") ts.Submit(new RemodelAction(98), $"船{k}裝裝甲板");')
        s=repl(s,'int optDist = longRange ? 60 : 52;', 'int optDist = TapeSession.V5=="sharkT" ? 55 : longRange ? 60 : 52;')
        s=repl(s,'int outerPull = longRange ? 70 : 62;', 'int outerPull = TapeSession.V5=="sharkT" ? 74 : longRange ? 70 : 62;')
        s=repl(s,'int outerDirect = longRange ? 82 : 72;', 'int outerDirect = TapeSession.V5=="sharkT" ? 88 : longRange ? 82 : 72;')
        s=repl(s,'int innerPush = longRange ? 50 : 44;', 'int innerPush = TapeSession.V5=="sharkT" ? 46 : longRange ? 50 : 44;')
    return s
for f,blob''')
patch5('report=dict(variant=v,','report=dict(shark_lines=[ln.strip() for ln in txt.splitlines() if any(k in ln for k in ("[CANNON5]","[鯊魚戰]","[獵鯊艦隊整備]","[KEEP5]","和平獵鯊擊沉"))],variant=v,')
exec(compile(src,"r5.py","exec"))
