#!/usr/bin/env python3
"""Starting from R4 geometry3.py-generated sources, run 1 or 2 explicit title seeds in separate directories.
Usage: python3 w11-seeds.py GEOMETRY3 GAME STAGE 503006 20261124
"""
import os,sys,subprocess,concurrent.futures,hashlib,json,time,datetime,pathlib,shutil
from pathlib import Path
base,game,stage=[Path(x).resolve() for x in sys.argv[1:4]]
seeds=list(map(int,sys.argv[4:]))
assert len(seeds)==len(set(seeds)) and len(seeds) in [1,2] and all(0<=x<2**32 for x in seeds)
env=dict(os.environ,BOT02_MODE="x2",R5G="mix",R5CAP="joint99",R3WEST_INN="0",R3WEST_CROSS="1",R3WEST_CARGO="1",R3WEST_E29="3",BASRA_REST="1",R6CASH="56000000",DOTNET_GCHeapHardLimit="68000000",DOTNET_GCConserveMemory="6",DOTNET_CLI_TELEMETRY_OPTOUT="1")
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
if not stage.exists():
    stage.mkdir()
    for f in [*base.glob("*.cs"),base/"Sprint.csproj"]:shutil.copy2(f,stage/f.name)
    s=stage/"R2Options.cs"
    orig=s.read_text()
    key="Seed = 503003, Round2 = true"
    assert orig.count(key)==1
    s.write_text(orig.replace(key,'Seed = uint.Parse(Environment.GetEnvironmentVariable("BOT02_TITLE_SEED")!), Round2 = true'))
    (stage/"sources.sha256").write_text("".join(f"{digest(f)}  {f.name}\n" for f in sorted(stage.glob('*.cs'))))
    t=time.perf_counter()
    with (stage/"build.log").open('wb') as h:subprocess.run(["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"],cwd=stage,env=env,stdout=h,stderr=subprocess.STDOUT,check=True)
    print("build",round(time.perf_counter()-t,3),"source sha256",digest(stage/"sources.sha256"),flush=True)
def go(seed):
    out=stage/('s'+str(seed));out.mkdir()
    r={"seed":seed,"start":utc(),"sha_sources":digest(stage/'sources.sha256')}
    t=time.perf_counter()
    with (out/"run.log").open('wb') as h:
        code=subprocess.run(["timeout","578s","dotnet",str(stage/'bin/Release/net10.0/Sprint.dll'),"r2",str(game),str(out),"--notape"],cwd=out,env=dict(env,BOT02_TITLE_SEED=str(seed)),stdout=h,stderr=subprocess.STDOUT).returncode
    r.update(end=utc(),run_s=round(time.perf_counter()-t,3),run_exit=code,run_sha256=digest(out/'run.log'))
    (out/'report.json').write_text(json.dumps(r,indent=2)+"\n");print(r,flush=True)
    for line in (out/'run.log').read_text().splitlines():
        if line.startswith(('[FINISH]','RESULT_JSON:','[R2 ERROR]')):print(line[:250],flush=True)
with concurrent.futures.ThreadPoolExecutor(max_workers=2) as p:list(p.map(go,seeds))
