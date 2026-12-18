#!/usr/bin/env python3
"""Render exact adopted E113 candidate, compile and test only public F17 receipt predicates. Never starts a game."""
import datetime,hashlib,json,os,shutil,subprocess,sys,time
from pathlib import Path
root=Path(__file__).resolve().parent
assert len(sys.argv)==4,'build-only.py E113_SOURCE PINNED_GAME NEW_STAGE'
base,game,out=[Path(x).resolve() for x in sys.argv[1:]]
assert not out.exists()
def sha(data):return hashlib.sha256(data).hexdigest()
def digest(path):return sha(path.read_bytes())
def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def manifest(paths):return ''.join(f'{digest(p)}  {p.name}\n' for p in paths)
core='f65a9713691fa784f2ab7332ec59044dd190a08a'; fp='8f495a4803c97ec0fa1136b9'
baseline='326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e'
diff=root/'f17-incoming-observer.cs.diff'
assert digest(diff)=='53fdc478de6c55aa02941a78af0b62f3a94b991d15aa2a1cbb88a660c1179d1d'
expected={'TapeSession.cs': 'd53b1e5965012978589e598d7aeaeccc91e258f866890d2cc5d1ef99caec0499'}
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
    assert not result.stderr and sorted(result.stdout.splitlines())==sorted('patching file '+n for n in expected),result.stdout
    assert {f.name for f in files if (stage/f.name).read_bytes()!=f.read_bytes()}==expected.keys()
    actual=(stage/'TapeSession.cs').read_text()
    assert actual.count('Driver.Execute(op)')==1
    assert actual.count('if(_f17Observe) F17After(op,r);')==1
    assert actual.index('terminal unwind refused before native input')<actual.index('Driver.Execute(op)')<actual.index('if(_f17Observe) F17After(op,r);')
    observer=actual.split('    private void F17After(',1)[1].split('    // F17-OBS-PURE-BEGIN',1)[0]
    assert not any(x in observer for x in ('Submit(', 'Answer(', 'OpenRouteMap(', 'SelectDepartMenu(', 'SchemeSlots', 'Rng', 'ActionOrderMode'))
    old=base.joinpath('TapeSession.cs').read_text()
    response='Answer(false, "拒絕敵國求和(續打至解散)");'
    assert actual.count(response)==old.count(response)==1
    assert actual.split('    private bool IsOceanCameraResetting()',1)[1]==old.split('    private bool IsOceanCameraResetting()',1)[1]
    assert {n:digest(stage/n) for n in expected}==expected
    m=manifest(sorted([*stage.glob('*.cs'),stage/'Sprint.csproj'],key=lambda p:p.name))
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
    b=(stage/'TapeSession.cs').read_text().split('    // F17-OBS-PURE-BEGIN\n')
    assert len(b)==2
    helpers=b[1].split('    // F17-OBS-PURE-END\n')[0]
    tests=(root/'public-f17-tests.cs.txt').read_text()
    (unit/'Program.cs').write_text('internal static class PublicF17Tests\n{\n'+helpers+tests+'}\n')
    (unit/'PublicF17Tests.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup></Project>\n')
    report['unit_source_sha256']=digest(unit/'Program.cs')
    code=run(['dotnet','build','PublicF17Tests.csproj']+flags,unit,'unit-compiler.log')
    if code==0:
        code=run(['dotnet',str(unit/'bin/Release/net10.0/PublicF17Tests.dll')],unit,'public-unit.log')
assert not (stage/'s503003').exists()
assert not list(out.glob('**/*.jsonl'))
report['end']=utc(); report['wall_s']=round(time.perf_counter()-t,6)
(out/'build-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
sys.exit(code)
