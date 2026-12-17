#!/usr/bin/env python3
"""W27 only: isolated title-derived W26 prefix and first T29 cutoff."""
import hashlib,shutil,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'w27.py completed-W26-sources pinned-game isolated-new-stage'
base,game,stage=map(lambda a:Path(a).resolve(),sys.argv[1:])
assert not stage.exists()
files=sorted([*base.glob('*.cs'),base/'Sprint.csproj'],key=lambda p:p.name)
def sha(b):return hashlib.sha256(b).hexdigest()
assert sha(''.join(f'{sha(p.read_bytes())}  {p.name}\n' for p in files).encode())=='cc0ffe17a30509847a0708be8f11ce9fd993156feee0f344b81802ee3c4ff0b5'
assert subprocess.check_output(['git','-C',str(game),'rev-parse','HEAD'],text=True).strip()=='f65a9713691fa784f2ab7332ec59044dd190a08a'
assert not subprocess.check_output(['git','-C',str(game),'status','--porcelain','--untracked-files=no'])
assert (game/'src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll').is_file()
here=Path(__file__).parent
def once(x,a,b):
    assert x.count(a)==1,a
    return x.replace(a,b,1)
def adjust(stage):
    shutil.copy2(here/'W27Proxy.cs',stage/'W27Proxy.cs')
    f=stage/'CampaignMed.cs'
    s=f.read_text()
    k='                sail.SailToPort(34, mode, 45, "卡利亥特→索法拉中繼補給");'
    s=once(s,'        ts.Phase = "非洲西行";','        W27Proxy.Approach(ts);\n        ts.Phase = "非洲西行";')
    s=once(s,k,k+'\n                W27Proxy.Setup(ts);')
    k='        LogM($"抵聖喬治(耗{legSG.Ticks}刻)");'
    s=once(s,k,k+'\n        W27Proxy.Ending(ts);')
    f.write_text(s)
    f=stage/'SailingEngine.cs'
    s=f.read_text()
    k='            R6Open.TryTrain(_ts);'
    f.write_text(once(s,k,k+'\n            W27Proxy.TryTrain(_ts);'))
    f=stage/'TapeSession.cs'
    s=f.read_text()
    k='        var r = Driver.Execute(op);'
    f.write_text(once(s,k,'        W27Proxy.Before(this);\n'+k+'\n        W27Proxy.After(this);'))
    f=stage/'CampaignRound2.cs'
    s=f.read_text()
    # The scoped probe cannot continue into a full campaign even if the first T29 hook is bypassed.
    k='            CampaignMed.ExecuteSeg1B(ts, sail, mode, opt);'
    f.write_text(once(s,k,k+'\n            throw new InvalidOperationException("[W27 STOP] no early probe cutoff recorded");'))
p=here.parent/'w11-seeds.py'
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
if sys.argv[-1].endswith('-build-only'):
    s=once(s,'with concurrent.futures.ThreadPoolExecutor(max_workers=2) as p:list(p.map(go,seeds))','print("compile-only; no title or game executed")')
sys.argv[4:]=['503003']
exec(compile(s,str(p),'exec'))
