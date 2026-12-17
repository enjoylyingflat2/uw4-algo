#!/usr/bin/env python3
"""Run just 0 and 1 pre-departure inn visits on 503004; reuse w11-seeds.py's identical build and all other parameters."""
from pathlib import Path
import sys
p=Path(__file__).resolve().with_name("w11-seeds.py")
src=p.read_text()
# Treat 0/1 as visit counts, not as seeds. Reuse source bundle; reject other counts.
assert sys.argv[4:]==["0","1"]
stage=Path(sys.argv[3])
import hashlib
assert hashlib.sha256((stage/"sources.sha256").read_bytes()).hexdigest()=="f7cda591762d6236cfe3a1ce1bd5af5612382fd55d73b6ef9756b021a49c055a"
k="def go(seed):"
assert src.count(k)==1
src=src.replace(k,'''def go(visits):
    seed=503004''').replace("out=stage/('s'+str(seed))","out=stage/('s503004-v'+str(visits))").replace('r={"seed":seed,','r={"seed":seed,"HavanaVisits":visits,').replace('env=dict(env,BOT02_TITLE_SEED=str(seed))','env=dict(env,BOT02_TITLE_SEED=str(seed),R3WEST_E29=str(visits))')
exec(compile(src,str(p),"exec"))
