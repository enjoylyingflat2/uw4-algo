#!/usr/bin/env python3
"""Read-only to original roots; this builder only copies, applies one diff, compiles and runs pure helper tests."""
import hashlib, json, subprocess, sys, time
from pathlib import Path

base, game, accept, out = [Path(x).resolve() for x in sys.argv[1:]]
pin = "f65a9713691fa784f2ab7332ec59044dd190a08a"
fp = "8f495a4803c97ec0fa1136b9"
baseline = "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e"
pkg = Path(__file__).resolve().parent
diff = pkg / "seed-portability.diff"
tests = pkg / "pure-tests.cs.txt"
assert not out.exists()
def sha(b): return hashlib.sha256(b).hexdigest()
def file_sha(p): return sha(p.read_bytes())
def manifest(files): return ''.join(f'{file_sha(p)}  {p.name}\n' for p in files)
def git(*args): return subprocess.check_output(['git','-C',str(game),*args], text=True).strip()
assert git('rev-parse','HEAD') == pin and not git('status','--porcelain','--untracked-files=no')
receipts = {
 'sample-gen.log':'3995aa0fbdc2d12c00fa2948d86c67bffd7fa50c3f5dccea2dd3b7f2e57a8bcc',
 'fixtures.log':'2419f5b09cd5d6392fda4fe7d2eb1502b11606b7353363f10e09c99ceba936d3',
 'sample-replay.log':'5e518c29b3e518d864c5aa673261e6dc578890649162f895359c7bbcb5cb47b9'
}
assert all(file_sha(accept/k) == v for k,v in receipts.items())
files = sorted([*base.glob('*.cs'),base/'Sprint.csproj'],key=lambda p:p.name)
assert len(files) == 15 and sha(manifest(files).encode()) == baseline
assert subprocess.check_output(['dotnet','--version'], text=True).strip() == '10.0.100'
out.mkdir()
stage = out/'stage'
immutable = {'SailingEngine.cs','CampaignRound2.cs','Sprint.csproj'}
for output in (stage,out/'render-repeat'):
    output.mkdir()
    for f in files: (output/f.name).write_bytes(f.read_bytes())
    subprocess.run(['patch','-p1','--fuzz=0','--batch','-i',str(diff)],cwd=output,check=True)
    expected={'Program.cs','R2Options.cs','CampaignSeaEastEnd.cs','TapeSession.cs'}
    assert {f.name for f in files if f.read_bytes() != (output/f.name).read_bytes()} == expected
    assert not expected & immutable
    m=manifest([output/f.name for f in files])
    if output==stage: first=m
    else: assert m==first
(out/'sources.sha256').write_text(first)
t=time.monotonic()
flags=['-m:1','-c','Release','-p:NuGetAudit=false','-p:UseSharedCompilation=false','--disable-build-servers']
def run(cmd,cwd,name):
    t0=time.monotonic()
    with (out/name).open('wb') as log:
        subprocess.run(cmd,cwd=cwd,stdout=log,stderr=subprocess.STDOUT,check=True)
    return {'elapsed_s':round(time.monotonic()-t0,6),'sha256':file_sha(out/name)}
cold = run(['dotnet','build','Sprint.csproj',f'-p:GameRoot={game}']+flags,stage,'compiler.log')
unit=out/'pure-unit'
unit.mkdir()
def between(p,a,b): return p.read_text().split(a+'\n')[1].split(b+'\n')[0]
scope=between(stage/'R2Options.cs','// E113-PORTABILITY-PURE-BEGIN','// E113-PORTABILITY-PURE-END')
helpers=between(stage/'TapeSession.cs','    // E113-RECEIPT-PURE-BEGIN','    // E113-RECEIPT-PURE-END')
assert helpers == between(base/'TapeSession.cs','    // E113-RECEIPT-PURE-BEGIN','    // E113-RECEIPT-PURE-END')
(unit/'Pure.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup></Project>\n')
# Compile the actual old proposal rather than duplicating the logic in the test.
# Only its existing game-rule property read is substituted with a pure test parameter.
def scoped_proposal(p):
    lines = p.read_text().splitlines()
    k = next(i for i,v in enumerate(lines) if v.strip() == 'int? msg = scoped ? Session.Pending.MsgId : null;')
    return lines[k-1].strip()
original_proposal = scoped_proposal(base/'TapeSession.cs')
assert scoped_proposal(stage/'TapeSession.cs') == original_proposal, "adopted old proposal changed"
old_function = 'private static bool SealedOldProposal(int d, int totalCur, int totalReq, int shadow) { ' + original_proposal.replace('Rules.Tavern.LastRecruited','shadow') + ' return cont; }\n'
(unit/'Program.cs').write_text(scope+'\ninternal static class PureTests\n{\n'+helpers+old_function+tests.read_text()+'}\n')
unit_build = run(['dotnet','build','Pure.csproj']+flags,unit,'unit-compiler.log')
test = run(['dotnet',str(unit/'bin/Release/net10.0/Pure.dll')],unit,'pure.log')
assert not git('status','--porcelain','--untracked-files=no')
report = {'mode':'build and pure helpers only, game_launched=false','sdk':'10.0.100','core':pin,'data_fp':fp,'base_manifest_sha256':baseline,
          'patch_sha256':file_sha(diff),'tests_sha256':file_sha(tests),'candidate_manifest_sha256':sha(first.encode()),
          'sprint_dll_sha256':file_sha(stage/'bin/Release/net10.0/Sprint.dll'),
          'sample_receipt_sha256':receipts,'compile':cold,'pure_compile':unit_build,'pure':test,
          'pure_pass_count':sum(l.startswith('PASS ') for l in (out/'pure.log').read_text().splitlines()),'elapsed_s':round(time.monotonic()-t,6)}
(out/'build-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
