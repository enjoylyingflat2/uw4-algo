#!/usr/bin/env python3
"""Render the exact P14 compiler correction, run dotnet build once, and never start the game."""
import ast
import datetime
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import time

GENERATOR_SHA='14d80f7ec38ca2a6e1766e527ca0d91d9f42bbc4488f212e169c7d81e84391a8'
HARNESS_SHA='d9a58417886969739ca645112e4c867176c030b38a9c2be7e199d5f69c0ef865'
CORE='f65a9713691fa784f2ab7332ec59044dd190a08a'
DATA='8f495a4803c97ec0fa1136b9'
ROOT=Path(__file__).resolve().parent
launcher=ROOT/'p14-sofala.py'
assert 4<=len(sys.argv)<=5, 'build-only.py EXACT_W29 GAME NEW_BUILD_STAGE [PINNED_W11_HARNESS]'
base,game,stage=[Path(v).resolve() for v in sys.argv[1:4]]
harness=Path(sys.argv[4]).resolve() if len(sys.argv)==5 else ROOT.parent/'w11-seeds.py'
def sha(data):return hashlib.sha256(data).hexdigest()
def digest(path):return sha(path.read_bytes())
def now():return datetime.datetime.now(datetime.timezone.utc).isoformat()
assert not stage.exists()
assert digest(launcher)==GENERATOR_SHA
assert digest(harness)==HARNESS_SHA
assert subprocess.check_output(['git','-C',str(game),'rev-parse','HEAD'],text=True).strip()==CORE
assert not subprocess.check_output(['git','-C',str(game),'status','--porcelain','--untracked-files=no'])
accept=game.parent/'acceptance'
assert f'data fingerprint {DATA} commit {CORE}' in (accept/'sample-gen.log').read_text()
assert 'PASS 5 fixtures' in (accept/'fixtures.log').read_text()
assert '6651/6651' in (accept/'sample-replay.log').read_text()
clock=time.perf_counter()
start=now()
tree=ast.parse(launcher.read_text())
i=next(i for i,n in enumerate(tree.body) if isinstance(n,ast.FunctionDef) and n.name=='adjust')
# Source-only AST prefix ends with adjust definition. Deliberately excludes the
# normal gameplay launcher's entire tail, including harness exec and seed launch.
prev=sys.argv[:]
sys.argv=[str(launcher),str(base),str(game),str(stage)]
namespace={'__file__':str(launcher)}
try: exec(compile(ast.Module(body=tree.body[:i+1],type_ignores=[]),str(launcher),'exec'),namespace)
finally: sys.argv=prev
stage.mkdir()
for p in namespace['files']:shutil.copy2(p,stage/p.name)
namespace['adjust'](stage)
assert (stage/'R2Options.cs').read_bytes()==(base/'R2Options.cs').read_bytes()
manifest=stage/'sources.sha256'
manifest.write_text(''.join(f'{digest(stage/p.name)}  {p.name}\n' for p in namespace['files']))
cmd=['dotnet','build','Sprint.csproj','-c','Release',f'-p:GameRoot={game}',
     '-p:NuGetAudit=false','-p:UseSharedCompilation=false','--disable-build-servers']
e=dict(os.environ,DOTNET_CLI_TELEMETRY_OPTOUT='1')
started=now()
print(f'[P14 BUILD-ONLY START] {started}',flush=True)
with (stage/'compiler.log').open('wb') as h:
    b=time.perf_counter()
    rc=subprocess.run(cmd,cwd=stage,env=e,stdout=h,stderr=subprocess.STDOUT).returncode
    build_s=time.perf_counter()-b
artifact=stage/'bin/Release/net10.0/Sprint.dll'
if rc==0:assert artifact.is_file()
assert not (stage/'s503003').exists()
report={'mode':'build-only','git_core':CORE,'data_fingerprint':DATA,
    'source_manifest_sha256':digest(manifest),'generator_sha256':GENERATOR_SHA,'generic_harness_sha256':HARNESS_SHA,
    'actual_command':cmd,'sdk':subprocess.check_output(['dotnet','--version'],env=e,text=True).strip(),
    'assembly_sha256':digest(artifact) if artifact.is_file() else None,'compiler_log_sha256':digest(stage/'compiler.log'),
    'started_utc':start,'build_started_utc':started,'end_utc':now(),'wall_seconds':round(time.perf_counter()-clock,6),
    'build_process_seconds':round(build_s,6),'build_exit':rc,'native_game_launched':False}
(stage/'build-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
sys.exit(rc)
