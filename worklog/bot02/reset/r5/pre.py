#!/usr/bin/env python3
"""R5 × R4, pre-send schemes on approach to the final East African outer port.
python3 pre.py RESET_DIR R6_DIR GAME SOURCE OUT jpre99
"""
from pathlib import Path
import os
os.environ["DOTNET_GCHeapHardLimit"]="0x4A000000"
s=Path(__file__).with_name("cape.py").read_text()
def ch(x,y):
    global s
    assert s.count(x)==1,x
    s=s.replace(x,y)
ch('("joint","joint99","r499"', '("joint","joint99","jpre99","jguard99","jguard","r499"')
ch('opt35.EndsWith("pre");', 'opt35.EndsWith("pre")||opt35.StartsWith("jguard");')
ch('int amt=Math.Min(limit,(left+2)/3)', 'int amt=Math.Min(limit,opt35.StartsWith("jguard") && t==34 ? 3 : (left+2)/3)')
ch('if(opt35.EndsWith("pre") && pId==37) Cover(34,3);', '''if((opt35.Contains("pre")||opt35.StartsWith("jguard")) && pId==37){
                    LogM($"[R5X] T{ts.CurrentTown} T34 guard {Pct(ts.World,34,12)}% tavern={ts.Rules.Town.IsFacilityOpen(ts.CurrentTown,4)}");
                    Cover(34,3);
                }''')
ch("'max_workers=2'","'max_workers=1'")
exec(compile(s,"cape.py","exec"))
