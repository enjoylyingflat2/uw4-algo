#!/usr/bin/env python3
"""Render exact adopted E113 candidate, compile and test only pure public Hangzhou allocation guards. Never starts a game."""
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
diff=root/'hangzhou-114-full.cs.diff'
assert digest(diff)=='d54d01fda111bdd60cd5413b43337ffb2a91a5eb67afe32000dcf74fd8743f10'
expected={'CampaignRound2.cs': '06bd590928dc9d55710bf660885e2e428274f816a2c6d7c9054dd7ac33040204', 'CampaignSeaEastEnd.cs': '22ec7d06347ccb708a2b62e5f58a2e8b54ea0135b8f43bfe641a371928e178a9', 'MainCampaign.cs': '7599c8c0a09c4245e659119a1f314b7b06344f8ecf68f72daa9fca4ad47decd9', 'HangzhouSailorProbe.cs': '9518f17ccf723fba48d28afe277c782364fe79fc561053b0fbfee5561919c10e'}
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
    assert {f.name for f in files if (stage/f.name).read_bytes()!=f.read_bytes()}==expected.keys()-{'HangzhouSailorProbe.cs'}
    assert (stage/'HangzhouSailorProbe.cs').is_file()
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
    b=(stage/'HangzhouSailorProbe.cs').read_text().split('    // HZ-PURE-BEGIN\n')
    assert len(b)==2
    helpers=b[1].split('    // HZ-PURE-END\n')[0]
    tests=(root/'public-hz-full-tests.cs.txt').read_text()
    (unit/'Program.cs').write_text('internal static class PublicHzTests\n{\n'+helpers+tests+'}\n')
    (unit/'PublicHzTests.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup></Project>\n')
    report['unit_source_sha256']=digest(unit/'Program.cs')
    code=run(['dotnet','build','PublicHzTests.csproj']+flags,unit,'unit-compiler.log')
    if code==0:
        code=run(['dotnet',str(unit/'bin/Release/net10.0/PublicHzTests.dll')],unit,'public-unit.log')
assert not (stage/'s503003').exists()
assert not list(out.glob('**/*.jsonl'))
report['end']=utc(); report['wall_s']=round(time.perf_counter()-t,6)
(out/'build-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
sys.exit(code)
