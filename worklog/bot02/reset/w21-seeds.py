#!/usr/bin/env python3
"""Evaluate only titles 503004 and 503005, one at a time, same W21 code/controls."""
from pathlib import Path
import hashlib,sys
assert len(sys.argv)==4 and not Path(sys.argv[3]).exists()
base=Path(sys.argv[1])
sources=sorted([*base.glob("*.cs"),base/"Sprint.csproj"],key=lambda p:p.name)
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
d=hashlib.sha256("".join(f"{digest(p)}  {p.name}\n" for p in sources).encode()).hexdigest()
assert d=="a2720a63a2dd70a4b0f9f18c268c11e206b6802179027132e438d40bb860416b",d
sys.argv[4:]=["503004","503005"]
p=Path(__file__).resolve().with_name("w11-seeds.py")
s=p.read_text()
def once(a,b):
    global s
    assert s.count(a)==1,a
    s=s.replace(a,b,1)
once('env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
once('with concurrent.futures.ThreadPoolExecutor(max_workers=2) as p:list(p.map(go,seeds))','for seed in seeds:go(seed)')
exec(compile(s,str(p),"exec"))
