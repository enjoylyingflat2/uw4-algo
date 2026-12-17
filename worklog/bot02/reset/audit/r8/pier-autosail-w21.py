#!/usr/bin/env python3
"""W21 + R8 single-variable confirmation; invokes the existing pinned R8 test with W21 checkpoints."""
import hashlib
from pathlib import Path
p=Path(__file__).with_name("pier-autosail.py")
b=p.read_bytes()
if hashlib.sha256(b).hexdigest()!="4ea531bb59d6ed138c6b097d266eae9000a85f77d83d70ec789672c8679328a2":
    raise SystemExit("Require read-back R8 runner @7790c1ed")
s=b.decode()
for old,new in (
    ("eacdee21367aa44ddabf701f3bf42abcbbffcad821f072197404edc704a62d36","86267d3a78d2637e341e1f89de68be9bec578d597e324fb79ee95cb05fe74574"),
    ("fcad1a32d2d896616e3edd7f1209d9a3bd083936b0202b242518f6d6beb103ff","e3be8f34e8c869c5a156f8632cf31d80640684769ee936d7c7340d92b47a0c47"),
    ("ts.Tick!=13188 || ts.Ops!=13147104","ts.Tick!=13174 || ts.Ops!=13147066"),
    ('BOT02_MODE="x2",R6CASH=', 'BOT02_MODE="x2",R3WIND_START="loan",R6CASH='),
    ("generated W11+R4 last-mile","generated W21 wind-after-loan"),
):
    if s.count(old)!=1:
        raise SystemExit("R8 runner anchor mismatch: "+old)
    s=s.replace(old,new)
exec(compile(s,str(p),"exec"),{"__file__":str(p),"__name__":"__main__"})

