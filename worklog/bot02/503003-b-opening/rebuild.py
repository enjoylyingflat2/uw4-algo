"""Rebuild the isolated seed503003 B opening from compressed complete title-prefix and its single extension."""
from argparse import ArgumentParser
from hashlib import sha256
from pathlib import Path
import gzip,json

a=ArgumentParser(description=__doc__)
a.add_argument("capital")
a.add_argument("tail")
a.add_argument("manifest")
a.add_argument("out")
x=a.parse_args()
m=json.loads(Path(x.manifest).read_text())
def read_gzip(file,gh,rawhash=None):
    comp=Path(file).read_bytes()
    assert sha256(comp).hexdigest()==gh
    raw=gzip.decompress(comp)
    if rawhash:assert sha256(raw).hexdigest()==rawhash
    return raw
pre=read_gzip(x.capital,m["capital_gzip_sha256"],m["capital_raw_sha256"])
lines=pre.splitlines(keepends=True)
old=json.loads(lines[-1])
h=json.loads(lines[0])
assert h["t"]=="head" and h["hero"]==3 and h["seed"]==503003 and h["commit"]=="e63c7e7437531c3182a439eb2e4a905b3454ca9c" and h["data"]=="8f495a4803c97ec0fa1136b9"
assert old["t"]=="end" and len(lines)==m["capital_ops"]+2 and old["ops"]==m["capital_ops"]==280399 and old["rs"]=="87839d1eeb05bcca"
ext=read_gzip(x.tail,m["tail_gzip_sha256"])
raw=b"".join(lines[:-1])+ext
assert sha256(raw).hexdigest()==m["full_raw_sha256"]
d=ext.splitlines()
e=json.loads(d[-1])
assert e["t"]=="end" and e["ops"]==m["end_ops"]==old["ops"]+len(d)-1 and e["rs"]==m["end_rule"]
n=old["ops"]
for line in d[:-1]:
    n+=1
    op=json.loads(line)
    assert op["t"]=="op" and op["n"]==n and op.get("ok") is not False and op.get("rs") and op.get("fs")
    assert op.get("act")!="SelectAutoSailTarget"
    assert "FramePhase" not in (op.get("args") or {})
out=Path(x.out)
with out.open("xb") as f:f.write(raw)
print(f"{m['end_ops']} ops, {e['rs']}, SHA-256 {m['full_raw_sha256']}")
