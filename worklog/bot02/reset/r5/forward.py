#!/usr/bin/env python3
"""Run the visible controls on top of T75 forwarding. Same args as pre.py."""
from pathlib import Path
import os
os.environ.setdefault("DOTNET_GCHeapHardLimit","0x65000000")
p=Path(__file__).parent
# Compose pre.py and visible.py before the Cape generator is executed.
st=(p/"pre.py").read_text()
z=(p/"visible.py").read_text()
intro='s=Path(__file__).with_name("cape.py").read_text()'
footer='exec(compile(s,"cape.py","exec"))'
assert st.count(intro)==1 and st.count(footer)==1 and z.count(intro)==1 and z.count(footer)==1
st=st.replace('os.environ["DOTNET_GCHeapHardLimit"]="0x4A000000"','')
z=z.split(intro)[1].split(footer)[0]
z=z.replace("ch('max_workers=2','max_workers=1')","")
exec(compile(st.replace(footer,z+footer),"pre.py","exec"))
