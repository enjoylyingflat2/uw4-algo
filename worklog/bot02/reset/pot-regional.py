#!/usr/bin/env python3
"""From reset/: python3 med-probe.py visible.py visible
BASRA_REST=1 DOTNET_GCHeapHardLimit=0x4A000000 python3 pot-regional.py GAME out 34000000 --source SPRINT
"""
from pathlib import Path
import os
root=Path(__file__).resolve().parent
p=root/"pot-west.py"
s=p.read_text().replace("west4.py","west-cape.py").replace("101f8ae146cf8033577cbdb42972ecaf3f5fb839732ad22988969656d82e7e20","a664c1c23b66373f28cbc9cd09a0c2e994dc08d30c46ab6c58b14f6f28a0f976")
k="j=s.index('    return s"
assert s.count(k)==1
s=s.replace(k,"j=s.index('    if name==\"CampaignAfricaIndia.cs\":',i) # "+k)
for k,v in dict(R2_EARLY="2350000",R3WEST_INN="1",R3WEST_CROSS="1",BASRA_REST="1").items():
    os.environ.setdefault(k,v)
k='src=base.read_text()'
assert s.count(k)==1
s=s.replace(k,k+"""
step='    t=stage/"TapeSession.cs"'
assert src.count(step)==1
src=src.replace(step,step+'\\n    from meter import extra\\n    extra(stage)')
""")
from pathlib import Path
import os
def extra(stage):
    t=stage/"TapeSession.cs"
    s=t.read_text().replace('        long beforeReach = Gold;', '        int fee=World.Towns[CurrentTown].EconomyDev/25+100; int inf0=World.Forces[3].SeaAreaInfluence[area]; int drinks=0; long beforeReach = Gold;')
    s=s.replace('            TreatTavern("區域勢力");','            TreatTavern("區域勢力");drinks++;')
    s=s.replace('        Phase=savedPhase;Console.WriteLine($"BOOST area=', '''        Console.WriteLine($"[TREAT] area={area} T{CurrentTown} fee={fee} start={inf0} end={w.Forces[3].SeaAreaInfluence[area]} spent={beforeReach-Gold} drinks={drinks} ops={Ops-start} tick={Tick} alternatives={string.Join(',',Enumerable.Range(0,97).Where(z=>Rules.Tavern.RegionOf(z)==area && Rules.Town.IsFacilityOpen(z,4)).OrderBy(z=>w.Towns[z].EconomyDev).Select(z=>$"{z}:{w.Towns[z].EconomyDev/25+100}"))}");
        Phase=savedPhase;Console.WriteLine($"BOOST area=''')
    if os.environ.get('SHORT_BARS','1')=='1':
        s=s.replace('            TreatTavern("區域勢力");drinks++;','''            for(int visit=0;visit<4 && IsInTownIdle();visit++){Submit(new EnterFacility(4),"進酒館");ClearDialogs();}
            if(Session.Pending.Screen!=ScreenId.TavernMenu)throw new Exception("pub unavailable");
            Submit(new SelectTavernMenu(1),"請全場");ClearDialogs();
            while(Session.Pending.Kind==PendingKind.YesNo){Answer(true,"確認");ClearDialogs();}
            drinks++;''')
        s=s.replace('        Console.WriteLine($"[TREAT]', '''        if(drinks!=0&&Session.Pending.Screen==ScreenId.TavernMenu){Submit(new LeaveFacility(),"離開酒館");ClearDialogs();}
        Console.WriteLine($"[TREAT]''')
    anchor='        Submit(new SelectGuildMenu(0), $"取得 {itemName}：查買寶物清單");'
    assert s.count(anchor)==1
    s=s.replace(anchor,'''        if(IsInTownIdle()){
            Console.WriteLine($"[R66] T{CurrentTown} back to town, retry guild once");
            Submit(new EnterFacility(5),"事件後再入公會");
            ClearDialogs();
        }
        if(Session.Pending.Screen!=ScreenId.GuildMenu) throw new Exception("No guild after event");
'''+anchor)
    t.write_text(s)
    for name,anchor,ext in [
        ('CampaignMed','        ts.DepartManual(true,"雅典直抵亞力山卓");','        if(refill==19) ts.Reach(1,1390); else if(refill==22) {ts.DepartManual(true,"低價港");sail.SailToPort(21,mode,15,"T21 低價酒館");ts.Reach(1,1390);}'),
        ('CampaignNorthLime','        LogM($"南特完成','        ts.Reach(0,700);'),
        ('CampaignCaribbean','            LogM($"逆向清港','            if(p==67)ts.Reach(6,1175);'),
        ('CampaignAfricaIndia','        ts.DepartManual(true, "赴聖喬治(T29)','        ts.Reach(2,975);'),
        ('CampaignAfricaIndia','            sail.SailToPort(38, mode, 35, "亞丁→和平直抵巴斯拉(T38)");','''            sail.SailToPort(41,mode,35,"荷姆玆補給");
            ts.Reach(3,MaxRivalInfluence(ts,3)+65);
            ts.DepartManual(true,"出荷姆玆");'''),
        ('CampaignSeaEastEnd','        sail.SailToPort(59, mode, 75, "#152→大阪(T59)");','''        sail.SailToPort(60,mode,40,"先靠那霸");
        ts.Reach(5,CampaignAfricaIndia.MaxRivalInfluence(ts,5)+75);
        ts.DepartManual(true,"那霸→大阪");''')
    ]:
        f=stage/(name+'.cs');src=f.read_text()
        assert src.count(anchor)==1, (name,anchor)
        f.write_text(src.replace(anchor,ext+'\n'+anchor))
    f=stage/'R6Open.cs';src=f.read_text()
    src=src.replace('  int attempts=0,sold=0;','''  int old=Array.IndexOf(ts.World.FlagshipCabinPersonIds,(byte)14); int oldPurser=ts.World.FlagshipCabinPersonIds[19];
  if(prize!=94) MainCampaign.SeatOfficer(ts,14,19,"任主計");
  int attempts=0,sold=0;''')
    src=src.replace('  string phase=ts.Phase;', '''  Console.WriteLine($"[PURSE] old={old} now={ts.World.FlagshipCabinPersonIds[19]} T{port} gold={ts.Gold}");
  string phase=ts.Phase;''')
    src=src.replace('ts.Phase=phase;', 'ts.Phase=phase;if(prize!=94&&old>=0) MainCampaign.SeatOfficer(ts,14,old,"復原"); else if(prize!=94&&oldPurser!=236) MainCampaign.SeatOfficer(ts,oldPurser,19,"復原原主計");')
    f.write_text(src)

import sys
if __name__=="__main__": sys.modules["meter"]=sys.modules[__name__]
exec(compile(s,str(p),"exec"),{"__file__":str(p),"__name__":"__main__"})
