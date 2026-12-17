#!/usr/bin/env python3
"""W21 with the previously completed west07 low-command resource prefix, no changes after first loan."""
from pathlib import Path
p=Path(__file__).resolve().with_name("w21-cash.py")
s=p.read_text()
assert s.count("2350000")==1
s=s.replace("2350000","5650000")
i=s.index("    s=once(s,'''  if(prize is 105 or 102){'''")
j=s.index("    f.write_text(s)",i)
s=s[:i]+s[j:]
k='a=once(a,\'env=dict(os.environ,BOT02_MODE=\', \'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=\')'
assert s.count(k)==1
s=s.replace(k,k+'\na=once(a,\\\'R3WEST_INN="0"\\\',\\\'R3WEST_INN="1"\\\')'.replace("\\'","'"))
exec(compile(s,str(p),"exec"))
