#!/usr/bin/env python3
"""W21 tiles-only with fixed six candidate public title integers. At most 2 runs at a time.
Usage: python3 seed-block.py VERIFIED_W21_SRC DISPATCH_DIR GAME NEW_STAGE
DISPATCH_DIR contains existing w11-seeds.py; does not change either checkout."""
import hashlib,sys
from pathlib import Path
base,dispatch,game,out=map(lambda p:Path(p).resolve(),sys.argv[1:5])
assert not out.exists()
srcs=sorted([*base.glob("*.cs"),base/"Sprint.csproj"],key=lambda p:p.name)
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
d=hashlib.sha256("".join(f"{digest(p)}  {p.name}\n" for p in srcs).encode()).hexdigest()
assert d=="a2720a63a2dd70a4b0f9f18c268c11e206b6802179027132e438d40bb860416b",d
p=dispatch/"w11-seeds.py"
s=p.read_text()
mark="env=dict(os.environ,BOT02_MODE="
assert s.count(mark)==1
s=s.replace(mark,'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
for seeds in ((503007,503008),(503009,503010),(503011,503012)):
    sys.argv=[str(p),str(base),str(game),str(out),*map(str,seeds)]
    print("W21 title seeds",*seeds,flush=True)
    exec(compile(s,str(p),"exec"),{'__file__':str(p),'__name__':'__main__'})
