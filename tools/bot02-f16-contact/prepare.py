"""From the published tape, extract only replay prefix and two intermediate signature records used by Program.cs. Never modifies the canonical tape."""
import json, gzip, hashlib
from pathlib import Path
raw=gzip.decompress(Path('tape.jsonl.gz').read_bytes())
assert hashlib.sha256(raw).hexdigest()=='ebc986cf678c13226a6fc9b3e4ba5c53a0d5f9fad68838b2416a2d586d89ef0a'
rows=raw.splitlines(keepends=True)
for name,n in [('start',1870),('contact',2400),('quote',2418)]:
    p=json.loads(rows[n])
    assert p['n']==n
    end=dict(t='end',stop='未完賽',ops=n,days=p['day'],rs=p['rs'],fs=p['fs'])
    Path(name+'.jsonl').write_bytes(b''.join(rows[:n+1])+(json.dumps(end,ensure_ascii=False)+'\n').encode())
