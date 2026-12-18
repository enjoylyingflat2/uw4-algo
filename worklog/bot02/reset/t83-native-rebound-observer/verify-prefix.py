#!/usr/bin/env python3
"""Compare existing ordinary stdout only. Reads two transcripts, sends no game input."""
import sys,re,hashlib
from pathlib import Path
if len(sys.argv)!=3:
    raise SystemExit('verify-prefix.py adopted.raw.log diagnostic.raw.log')
def projection(p):
    return [re.sub(r'elapsed=\d+(?:\.\d+)?s','elapsed=<wall>',x)
            for x in Path(p).read_text().splitlines() if not x.startswith('[T83 OBS')]
def s(xs):return hashlib.sha256(('\n'.join(xs)+'\n').encode()).hexdigest()
base,candidate=map(projection,sys.argv[1:])
for count,digest in [(302,'af044b218b65e666fe7e7999c990035aa07d05d4ec415689b06cca83cd76f0ac'),
                     (305,'b323a32c407aa07b89e11c3824882d4f660d064b42900cb55b7e5c5da2da93c9'),
                     (308,'bdc3b1b5c197015582b24583eb0ccec2f77bbf26365789812c8ad08750490265')]:
    assert s(base[:count])==digest,'not exact adopted E113 prefix'
    assert candidate[:count]==base[:count],f'diagnostic diverges before adopted stdout line {count}'
    print(f'normal stdout through {count}: same, sha256={digest}')
