#!/usr/bin/env python3
"""Render exact W29 candidate, compile and test only pure public receipt helpers. Never starts a game."""
import datetime,hashlib,json,os,shutil,subprocess,sys,time
from pathlib import Path
root=Path(__file__).resolve().parent
assert len(sys.argv)==4,'build-only.py W29_SOURCE PINNED_GAME NEW_STAGE'
base,game,out=[Path(x).resolve() for x in sys.argv[1:]]
assert not out.exists()
def sha(data):return hashlib.sha256(data).hexdigest()
def digest(path):return sha(path.read_bytes())
def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def manifest(paths):return ''.join(f'{digest(p)}  {p.name}\n' for p in paths)
core='f65a9713691fa784f2ab7332ec59044dd190a08a'; fp='8f495a4803c97ec0fa1136b9'
baseline='f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db'
diff=root/'t47-e113-receipt.cs.diff'
assert digest(diff)=='2b22ec0c2dce3480b409aad08dffbb5166891d8119e43f076dde04d8a34736e3'
expected={'CampaignSeaEastEnd.cs':'22f2bea5764cbd00278374b102a38596fa4388880ef3ee68cdc53e98ceef7e17',
          'TapeSession.cs':'2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047'}
files=sorted([*base.glob('*.cs'),base/'Sprint.csproj'],key=lambda p:p.name)
assert sha(manifest(files).encode())==baseline
assert subprocess.check_output(['git','-C',str(game),'rev-parse','HEAD'],text=True).strip()==core
assert not subprocess.check_output(['git','-C',str(game),'status','--porcelain','--untracked-files=no'])
accept=game.parent/'acceptance'
assert f'data fingerprint {fp} commit {core}' in (accept/'sample-gen.log').read_text()
assert 'PASS 5 fixtures' in (accept/'fixtures.log').read_text()
assert '6651/6651' in (accept/'sample-replay.log').read_text()
t=time.perf_counter(); report={'mode':'compile and pure helper tests only','start':utc(),'core':core,'data_fp':fp,'baseline':baseline,'diff':digest(diff),'native_game_launched':False}
out.mkdir()
for k in (1,2):
    stage=out/('stage' if k==1 else 'render-repeat')
    stage.mkdir()
    for f in files:shutil.copy2(f,stage/f.name)
    result=subprocess.run(['patch','--batch','--fuzz=0','-p1','-i',str(diff)],cwd=stage,capture_output=True,text=True,check=True)
    assert not result.stderr and sorted(result.stdout.splitlines())==['patching file CampaignSeaEastEnd.cs','patching file TapeSession.cs'],result.stdout
    assert {f.name for f in files if (stage/f.name).read_bytes()!=f.read_bytes()}==expected.keys()
    assert {n:digest(stage/n) for n in expected}==expected
    m=manifest([stage/f.name for f in files])
    if k==1: rendered=m
    else: assert rendered==m
(out/'sources.sha256').write_text(rendered)
report['rendered_sha']=sha(rendered.encode())
stage=out/'stage'
e=dict(os.environ,DOTNET_CLI_TELEMETRY_OPTOUT='1')
report['sdk']=subprocess.check_output(['dotnet','--version'],env=e,text=True).strip()
def run(cmd,cwd,log):
    st=utc(); w=time.perf_counter()
    print(f'[{log} START] {st}',flush=True)
    with (out/log).open('wb') as h:
        rc=subprocess.run(cmd,cwd=cwd,env=e,stdout=h,stderr=subprocess.STDOUT).returncode
    report[log]={'cmd':cmd,'start':st,'elapsed_s':round(time.perf_counter()-w,6),'exit':rc,'sha256':digest(out/log)}
    return rc
flags=['-c','Release','-p:NuGetAudit=false','-p:UseSharedCompilation=false','--disable-build-servers']
code=run(['dotnet','build','Sprint.csproj',f'-p:GameRoot={game}']+flags,stage,'compiler.log')
if code==0:
    report['SprintAssembly_sha256']=digest(stage/'bin/Release/net10.0/Sprint.dll')
    # The only executed managed test is independent, with no game assembly, API, world, title or fixture.
    unit=out/'public-unit-only';unit.mkdir()
    b=(stage/'TapeSession.cs').read_text().split('    // E113-RECEIPT-PURE-BEGIN\n')
    assert len(b)==2
    helpers=b[1].split('    // E113-RECEIPT-PURE-END\n')[0]
    tests=(root/'public-receipt-tests.cs.txt').read_text()
    (unit/'Program.cs').write_text('internal static class PublicReceiptTests\n{\n'+helpers+tests+'}\n')
    (unit/'PublicReceiptTests.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup></Project>\n')
    report['unit_source_sha256']=digest(unit/'Program.cs')
    code=run(['dotnet','build','PublicReceiptTests.csproj']+flags,unit,'unit-compiler.log')
    if code==0:
        code=run(['dotnet',str(unit/'bin/Release/net10.0/PublicReceiptTests.dll')],unit,'public-unit.log')
assert not (stage/'s503003').exists()
report['end']=utc(); report['wall_s']=round(time.perf_counter()-t,6)
(out/'build-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
sys.exit(code)
