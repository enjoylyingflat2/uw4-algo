#!/usr/bin/env python3
"""Compare two already-existing stdout logs, never issue game inputs."""
import sys,re,hashlib
from pathlib import Path
assert len(sys.argv)==3,'verify-prefix.py adopted.raw.log diagnostic.raw.log'
def p(path):
    return [re.sub(r'elapsed=\d+(?:\.\d+)?s','elapsed=<wall>',x) for x in Path(path).read_text().splitlines() if not x.startswith('[F17 OBS')]
old,now=map(p,sys.argv[1:])
def digest(rows):return hashlib.sha256(('\n'.join(rows)+'\n').encode()).hexdigest()
for n,sha in [(357,'4edc8841b936a7f5f05d1abfbcb6a0730234e8e3a73aad9e774a0832c1b8c4ec'),(358,'760583ffd6d313a4704f9b9b1bf6091be7f7cad7eba2c250bfa46a9f25eec035')]:
    assert digest(old[:n])==sha,'not the exact adopted seed503003 E113 prefix'
    assert now[:n]==old[:n],f'diagnostic native prefix differs or ends before adopted stdout line {n}'
    print(f'{n} same=True sha256={sha}')
