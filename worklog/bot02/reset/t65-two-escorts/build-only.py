#!/usr/bin/env python3
"""Render exact adopted E113 candidate, compile and test only pure public T65 guards. Never starts a game."""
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
diff=root/'t65-two-escorts.cs.diff'
assert digest(diff)=='ca456a6eeb92f040b9ee5540dbbc4dd9a01886f86b153dc120e3d8b2767a6095'
expected={'CampaignCaribbean.cs':'232f40bf03933ba48bd706d59a62beeaebf7365fa85ad236763975852be05455',
'CampaignCaribbeanPart2.cs':'4ebaf6cc7c81da203f8c76009dfa3260d0e4652126a009994e138143d6fe7b56',
'CampaignRound2.cs':'aa77b5885078a3eab4cbafa57cf118cf2451dd1c5bf37c19658f28e0b8af3dac',
'SailingEngine.cs':'79b20b6be5658ffb78a761e61bbce499e77445f1e13385f26db58d15aa4881f9',
'VeracruzEscortProbe.cs':'65fb2172193cc0b07596bd0199ca5eecee4518987d4ba97247aeacec855665c8'}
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
    assert {f.name for f in files if (stage/f.name).read_bytes()!=f.read_bytes()}==expected.keys()-{'VeracruzEscortProbe.cs'}
    assert (stage/'VeracruzEscortProbe.cs').is_file()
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
    b=(stage/'VeracruzEscortProbe.cs').read_text().split('    // T65-PURE-BEGIN\n')
    assert len(b)==2
    helpers=b[1].split('    // T65-PURE-END\n')[0]
    tests=(root/'public-t65-tests.cs.txt').read_text()
    (unit/'Program.cs').write_text('internal static class PublicT65Tests\n{\n'+helpers+tests+'}\n')
    (unit/'PublicT65Tests.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup></Project>\n')
    report['unit_source_sha256']=digest(unit/'Program.cs')
    code=run(['dotnet','build','PublicT65Tests.csproj']+flags,unit,'unit-compiler.log')
    if code==0:
        code=run(['dotnet',str(unit/'bin/Release/net10.0/PublicT65Tests.dll')],unit,'public-unit.log')
assert not (stage/'s503003').exists()
report['end']=utc(); report['wall_s']=round(time.perf_counter()-t,6)
(out/'build-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
sys.exit(code)
