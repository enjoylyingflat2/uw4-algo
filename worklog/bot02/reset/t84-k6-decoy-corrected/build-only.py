#!/usr/bin/env python3
"""From a recovered E113 source directory, prepare exact K6 short-probe source and compile only."""
import argparse, hashlib, json, shutil, subprocess, time
from pathlib import Path
here=Path(__file__).resolve().parent
pin="f65a9713691fa784f2ab7332ec59044dd190a08a"
fp="8f495a4803c97ec0fa1136b9"
pre="326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e"
project="Sprint.csproj"
changed={"CampaignSeaEastEnd.cs","TapeSession.cs","T84K6Probe.cs"}
def sha(b):return hashlib.sha256(b).hexdigest()
def items(d):return sorted([*d.glob("*.cs"),d/project])
def manifest(d):return ''.join(f"{sha(p.read_bytes())}  {p.name}\n" for p in items(d))
def check(flag,why):
    if not flag:raise RuntimeError(why)
def run(args,**kw):return subprocess.run(args,text=True,check=True,**kw)
def cap(args):return run(args,capture_output=True).stdout.strip()
def datapoint(g):
    h=hashlib.sha256()
    for p in sorted((p for p in (g/"data").iterdir() if p.is_file()),key=lambda p:p.name)+[g/"saves"/"newgame_3.json"]:
        h.update(p.name.encode("utf-8")+b"\0"+p.read_bytes())
    return h.digest()[:12].hex()
ap=argparse.ArgumentParser()
ap.add_argument("e113_source",type=Path)
ap.add_argument("game_root",type=Path)
ap.add_argument("out_new",type=Path)
ap.add_argument("--dotnet",type=Path,required=True)
a=ap.parse_args()
b=a.e113_source.resolve();g=a.game_root.resolve();out=a.out_new.resolve();sf=a.dotnet.resolve();delta=here/"t84-k6-decoy.cs.diff"
start=time.monotonic()
check(not out.exists(),"output already exists; use untouched isolation")
check(cap(["git","-C",str(g),"rev-parse","HEAD"])==pin,"Core pin")
check(not cap(["git","-C",str(g),"status","--porcelain","--untracked-files=no"]),"Core tracked source changed")
check(datapoint(g)==fp,"live extraction data fingerprint")
check(cap([str(sf),"--version"])=="10.0.100","pinned SDK")
check(len(items(b))==15 and sha(manifest(b).encode())==pre and (b/project).is_file(),"exact prior E113 source")
out.mkdir()
renders=[]
for key in ("render-1","render-2"):
    d=out/key;d.mkdir()
    for p in items(b):shutil.copyfile(p,d/p.name)
    proc=run(["patch","--batch","--fuzz=0","-p1","-i",str(delta)],cwd=d,capture_output=True)
    check("offset" not in proc.stdout and "fuzz" not in proc.stdout,"patch was not exact")
    check(len(items(d))==16 and {p.name for p in items(d) if not (b/p.name).exists() or p.read_bytes()!=(b/p.name).read_bytes()}==changed,"candidate source scope drift")
    check((b/project).read_bytes()==(d/project).read_bytes(),"build project source changed")
    renders.append(d)
m=manifest(renders[0]);check(m==manifest(renders[1]),"clean renders differ")
(out/"sources.sha256").write_text(m,encoding="utf-8")
expected=here/"sources.sha256"
if expected.exists():check(expected.read_text()==m,"same-tree candidate manifest mismatch")
print(f"Core={pin} actual-fp={fp} sdk=10.0.100 E113={pre} changed={','.join(sorted(changed))} two-render-sha={sha(m.encode())} project-sha={sha((b/project).read_bytes())} candidate-diff-sha={sha(delta.read_bytes())}",flush=True)
cmd=[str(sf),"build",str(renders[0]/project),"-m:1","-c","Release",f"-p:GameRoot={g}","-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"]
print("COMPILER ONLY: dotnet build Sprint.csproj -m:1 -c Release -p:GameRoot=<pinned f65> -p:NuGetAudit=false -p:UseSharedCompilation=false --disable-build-servers",flush=True)
proc=run(cmd,capture_output=True)
p=out/"compile.log"
logical=proc.stdout.replace(str(out),"<isolated>").replace(str(g),"<pinned f65>")+proc.stderr.replace(str(out),"<isolated>").replace(str(g),"<pinned f65>")
p.write_text(logical,encoding="utf-8")
print(logical,end="")
check("0 Warning(s)" in logical and "0 Error(s)" in logical,"compiler is not clean")
dll=renders[0]/"bin/Release/net10.0/Sprint.dll"
receipt={"format":"K6-preparation-build-only","core":pin,"data_fingerprint":fp,"e113_manifest":pre,"candidate_manifest":sha(m.encode()),"project_sha256":sha((b/project).read_bytes()),"delta_sha256":sha(delta.read_bytes()),"sdk":"10.0.100","dll_sha256":sha(dll.read_bytes()),"compile_log_sha256":sha(p.read_bytes()),"wall_seconds":round(time.monotonic()-start,3),"game":False,"title":False,"fixtures":False,"replay":False,"dual_render_same":True}
(out/"BUILD.json").write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
print(json.dumps(receipt),flush=True)
