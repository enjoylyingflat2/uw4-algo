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
        if(CampaignNorthProof.CountCargo(ts,21)>0 && !ts.Session.EventRecordState(264).Completed)
            ts.VisitFacilityForEvent(5,"早取魚翅後先交 E264");
        if(!Held(ts,4) && !ts.Session.EventRecordState(264).Completed)
            throw new InvalidOperationException("R5 early neither shark nor E264");
        LogM($"[R5END] T47 departure #4={Held(ts,4)}, E264={ts.Session.EventRecordState(264).Completed}; begin F16");

'''+key)
    s=edit(s,'            int sharkMinGold = opt.Round2 ? 135000 : 260000;','''            if (!ts.Session.EventRecordState(264).Completed && !Held(ts,4) && CampaignNorthProof.CountCargo(ts,21)==0) {
            int sharkMinGold = opt.Round2 ? 135000 : 260000;''')
    s=edit(s,'            if (!ts.Session.EventRecordState(264).Completed)\n                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");','''            }
            if (!ts.Session.EventRecordState(264).Completed)
                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");''')
    s=edit(s,'        int targetHuntPort = (ts.World.Towns[huntPortId].TownFlags & 2) != 0 ? huntPortId : 80;',
      '        int targetHuntPort = huntPortId; // Discover T84 on normal sea approach.')
    s=edit(s,'            if(!buyFin5()) throw new Exception("E105 no fin @84");','''            if(!buyFin5()) Console.WriteLine($"[R5END] T84 after hunt: no fin yet, my={Pct(ts.World,84,3)}, empty={EmptyPct(ts.World,84)}, eco={ts.World.Towns[84].EconomyDev}; keep #4={Held(ts,4)} for war share");
''')
    s=edit(s,'            }\n            if (!ts.Session.EventRecordState(264).Completed)\n                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");','''            }
            if (Held(ts,4) && CampaignNorthProof.CountCargo(ts,21)==0 && !ts.Session.EventRecordState(264).Completed){
                ts.DepartManual(true,"回已控制的泗水買魚翅");
                sail.SailToPort(84,mode,25,"回泗水換魚翅");
                if(!TryBuySharkFinAtSurabaya()) throw new InvalidOperationException("R5 T84 cannot acquire fin after F16");
                ts.DepartManual(true,"返麻六甲交魚翅");
                sail.SailToPort(47,mode,30,"返麻六甲交魚翅");
            }
            if (!ts.Session.EventRecordState(264).Completed)
                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");''')
    # TryBuySharkFin normally signs a minimal ordinary 1% contract if the town has any free share.
    return s
st=edit(st,'("hunt","overlap")','("early",)')
st=edit(st,'if variant=="overlap":s=overlap(s)','if variant=="early":s=early(s)')

after=r"""
        if f.name=="TapeSession.cs":
            k='        Submit(new SelectGuildMenu(0), $"取得 {itemName}：查買寶物清單");'
            s=rewrite(s,k,'''        if(itemId==168){
            for(int i=0;i<3&&IsInTownIdle();i++){
                Console.WriteLine($"[R5END] retrigger T50 Guild after event t={Tick}, ops={Ops}");
                Submit(new EnterFacility(5),"雅加達劇情後重新入公會");
                ClearDialogs();
            }
        }
'''+k)
        (out/f.name).write_text(s)
"""
st=edit(st,'        (out/f.name).write_text(s)',after)
sys.argv.append("early")
exec(compile(st,"endcombo.py","exec"))
