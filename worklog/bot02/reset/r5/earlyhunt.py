#!/usr/bin/env python3
"""W9 variant: do Malacca guild E263 and the Surabaya hunt/fin before clearing Kuyn. Same three path args as endcombo.py."""
from pathlib import Path
import sys
st=Path(__file__).with_name("endcombo.py").read_text()
def edit(s,k,v):
    if s.count(k)!=1:raise ValueError(k)
    return s.replace(k,v)
def early(s):
    key='        // ★Wave 8f'
    s=edit(s,key,'''
        if (ts.CurrentTown!=47 || !ts.IsInTownIdle() || ts.Gold<7000000)
            throw new InvalidOperationException("R5 early hunt requires W9-ready T47");
        ts.Reach(4,1000);
        for(int g=0;g<3&&!ts.Session.EventRecordState(263).Completed;g++)
            ts.VisitFacilityForEvent(5,"早期E263");
        if(!ts.Session.EventRecordState(263).Completed)
            throw new InvalidOperationException($"R5 E263 missing prewar with influence={ts.World.Forces[3].SeaAreaInfluence[4]} and #168={Held(ts,168)}");
        LogM($"[R5END] T47 prewar E263 #168={Held(ts,168)}");
        Dock27EscortAtMalacca();
        InstallFlagshipArmorAtMalacca();
        HuntSharkAtMalaccaAndAceh(ts,sail,mode,opt,TryBuySharkFinAtSurabaya,huntPortId:84);
        Retrieve27EscortAtMalacca();
        if(!ts.Session.EventRecordState(264).Completed)
            ts.VisitFacilityForEvent(5,"回麻六甲交魚翅 E264");
        if(!ts.Session.EventRecordState(264).Completed)
            throw new InvalidOperationException("R5 early E264 still missing");
        LogM("[R5END] T47 E264 done; begin F16");

'''+key)
    s=edit(s,'            int sharkMinGold = opt.Round2 ? 135000 : 260000;','''            if (!ts.Session.EventRecordState(264).Completed) {
            int sharkMinGold = opt.Round2 ? 135000 : 260000;''')
    s=edit(s,'            if (!ts.Session.EventRecordState(264).Completed)\n                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");','''            }
            if (!ts.Session.EventRecordState(264).Completed)
                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");''')
    s=edit(s,'        int targetHuntPort = (ts.World.Towns[huntPortId].TownFlags & 2) != 0 ? huntPortId : 80;',
      '        int targetHuntPort = huntPortId; // Discover T84 on normal sea approach.')
    # TryBuySharkFin normally signs a minimal ordinary 1% contract if the town has any free share.
    return s
st=edit(st,'("hunt","overlap")','("early",)')
st=edit(st,'if variant=="overlap":s=overlap(s)','if variant=="early":s=early(s)')
sys.argv.append("early")
exec(compile(st,"endcombo.py","exec"))
