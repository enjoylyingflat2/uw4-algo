#!/usr/bin/env python3
"""Reconstruct the exact W21 campaign sources from pinned Git, without running/compiling the game.
Usage: python3 restore-w21-source.py ALGO_GIT_CLONE NEW_RECOVERY_DIR
Beforehand: git -C ALGO_GIT_CLONE fetch origin refs/heads/codex/huamei-b-sprint
Requires Python 3.11+ with tarfile data filter (or 3.12+) and Git.
"""
from pathlib import Path
import hashlib,io,os,subprocess,sys,tarfile
assert len(sys.argv)==3
repo=Path(sys.argv[1]).resolve()
out=Path(sys.argv[2]).resolve()
out.mkdir()
def tree(commit,path,sub):
    content=subprocess.check_output(["git","-C",str(repo),"archive",f"{commit}:{path}"])
    dest=out/sub
    dest.mkdir()
    with tarfile.open(fileobj=io.BytesIO(content),mode="r:") as a:
        a.extractall(dest,filter="data")
    return dest
pinned="a06d12732a4760fd79b26e8d4b57f9ebee24b923"
sprint=tree("1418fa6b842810bcf05d77ae959f0a05cdea835c","tools/huamei-b-sprint","sprint")
render=tree(pinned,"worklog/bot02/reset","source-only")
# Override only the entry point of the scratch copy; call normal generation, never compile or run.
relay=render/"r6"/"relay.py"
s=relay.read_text()
a=s.index("def go():\n")
b=s.index("BLOBS={",a)
relay.write_text(s[:a]+'''def go():
    assert len(sys.argv)==3
    src=P(sys.argv[1]).resolve()
    stage=P(sys.argv[2]).resolve()
    stage.mkdir()
    build(None,stage,src)
    return 0
'''+s[b:])
w21=out/"w21"
subprocess.run([sys.executable,str(render/"r3"/"wind-after-loan.py"),str(sprint),str(w21)],
    cwd=repo,check=True,env=dict(os.environ,PYTHONDONTWRITEBYTECODE="1",R3WIND_START="loan",R3WEST_INN="0",
        R3WEST_CROSS="1",R3WEST_CARGO="1",R3WEST_E29="3",BASRA_REST="1",
        DOTNET_GCHeapHardLimit="68000000",DOTNET_GCConserveMemory="6"))
def hashdir():
    files=sorted([*w21.glob("*.cs"),w21/"Sprint.csproj"],key=lambda p:p.name)
    s="".join(f"{hashlib.sha256(f.read_bytes()).hexdigest()}  {f.name}\n" for f in files)
    return hashlib.sha256(s.encode()).hexdigest()
raw=hashdir()
assert raw=="61269cf19fa654ba5a7a6f0287c2fabf1aad89fa00ce0ebc734e7fd2a051b754",raw
# The original measured staging copy had one additional terminal newline in this file.
t=w21/"TapeSession.cs"
t.write_bytes(t.read_bytes()+b"\n")
sha=hashdir()
assert sha=="a2720a63a2dd70a4b0f9f18c268c11e206b6802179027132e438d40bb860416b",sha
print("W21 source-only restored:",sha,w21)
