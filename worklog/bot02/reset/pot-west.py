#!/usr/bin/env python3
"""Run from worklog/bot02/reset, after python3 med-probe.py visible.py visible
DOTNET_GCHeapHardLimit=0x4A000000 python3 pot-west.py GAME out 56000000 --source SPRINT
Defaults: old E120 gate, AF500 via T32, early lime, armor T8, 5.6M Malacca. 
"""
import os, sys
from pathlib import Path
from hashlib import sha256
root=Path(__file__).resolve().parent
def combine():
    p=root/"r3"/"west4.py"
    assert sha256(p.read_bytes().rstrip()+b'\n').hexdigest()=="101f8ae146cf8033577cbdb42972ecaf3f5fb839732ad22988969656d82e7e20"
    s=p.read_text()
    i=s.index('    if name=="TapeSession.cs":\n        key="        var r = Driver.Execute(op);"')
    j=s.index('    return s\nf19.f19=attach',i)
    # Steering already mapped in visible.py. Only install WEST stage edits.
    s=s[:i]+s[j:s.index('sys.argv.insert(',j)]
    exec(compile(s,str(p),"exec"),{"__file__":str(p)})
combine()
for k,v in dict(R3WEST_CARGO="1",R2_PLAN="defer",R2_EARLY="5600000").items():
    os.environ.setdefault(k,v)
sys.argv.insert(1,str(root/'r6'))
base=root/'visible.py'
src=base.read_text()
if os.environ.get("POT_ALT","1")=="1":
    mark='        int refill=CanBoost(19)?19:25;'
    assert src.count(mark)==1
    src=src.replace(mark,r"""        int refill=CanBoost(19)?19:25;
        if(refill==25&&!CanBoost(25)){
            var alternate=new[]{22,20,21,17,24,23,18};
            int nextMarket=alternate.FirstOrDefault(i=>ts.Rules.Town.IsFacilityOpen(i,5)&&CanBoost(i));
            LogM($"[POT ALT] serviceable={string.Join(',',alternate.Where(i=>ts.Rules.Town.IsFacilityOpen(i,5)&&CanBoost(i)))}");
            if(nextMarket>0){
                ts.DepartManual(true,"雅典與亞歷山大流行，轉資改鄰近港");
                sail.SailToPort(nextMarket,mode,25,"普通商店");
                if(CanBoost(nextMarket)){
                    if(nextMarket==22)ts.VisitFacilityForEvent(5,"伊斯坦堡 E195");
                    refill=nextMarket;
                }
            }
        }
""")
    src=src.replace('if(refill==19) R6Open.Cash','if(refill!=25) R6Open.Cash').replace("port is 19 or 25","port is >= 17 and <= 25")
exec(compile(src,str(base),"exec"),{"__file__":str(base),"__name__":"__main__"})
