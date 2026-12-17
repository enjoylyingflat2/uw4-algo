#!/usr/bin/env python3
"""From reset/: python3 med-probe.py visible.py visible
BASRA_REST=1 DOTNET_GCHeapHardLimit=0x4A000000 python3 pot-fin.py GAME out 56000000 --source SPRINT
"""
from pathlib import Path
import os
root=Path(__file__).resolve().parent
p=root/"pot-west.py"
s=p.read_text().replace("west4.py","west-cape.py").replace("101f8ae146cf8033577cbdb42972ecaf3f5fb839732ad22988969656d82e7e20","a664c1c23b66373f28cbc9cd09a0c2e994dc08d30c46ab6c58b14f6f28a0f976")
k="j=s.index('    return s"
assert s.count(k)==1
s=s.replace(k,"j=s.index('    if name==\"CampaignAfricaIndia.cs\":',i) # "+k)
for k,v in dict(R2_EARLY="5650000",R3WEST_INN="1",R3WEST_CROSS="1",BASRA_REST="1").items():
    os.environ.setdefault(k,v)
k='src=base.read_text()'
assert s.count(k)==1
s=s.replace(k,k+"""
step='    f=stage/"CampaignSeaEastEnd.cs"'
assert src.count(step)==1
src=src.replace(step,step+'\\n    from r5.end import finishSea\\n    f.write_text(finishSea(f.read_text(),repl))')
""")
exec(compile(s,str(p),"exec"),{"__file__":str(p),"__name__":"__main__"})
