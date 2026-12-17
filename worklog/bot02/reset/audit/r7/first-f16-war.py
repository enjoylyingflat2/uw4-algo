
#!/usr/bin/env python3
"""W11 normal-resource, visible-steering title replay; only change first F16 approach."""
from pathlib import Path
import argparse, shutil, subprocess, os, json, hashlib
a=argparse.ArgumentParser()
a.add_argument("source",type=Path,help="generated W11 source directory")
a.add_argument("game",type=Path,help="clean f65a9713 checkout")
a.add_argument("out",type=Path,help="new isolated directory")
opt=a.parse_args()
src,game,out=(p.resolve() for p in (opt.source,opt.game,opt.out))
CORE="f65a9713691fa784f2ab7332ec59044dd190a08a"
if subprocess.check_output(["git","-C",str(game),"rev-parse","HEAD"],text=True).strip()!=CORE or subprocess.check_output(["git","-C",str(game),"status","--porcelain","--untracked-files=no"],text=True).strip():
    raise SystemExit("Expected clean pinned core")
out.mkdir(parents=True,exist_ok=False)
for f in sorted(list(src.glob("*.cs"))+[src/"Sprint.csproj"]):
    shutil.copyfile(f,out/f.name)
sf=out/"CampaignSeaEastEnd.cs"
s=sf.read_text()
def replace(old,new):
    global s
    assert s.count(old)==1,old
    s=s.replace(old,new)
replace("        bool f16First = opt.Round2",
"""        if (ts.Tick!=42354 || ts.Ops!=13936746 || ts.Gold!=15321391 || ts.CurrentTown!=47)
            throw new InvalidOperationException($"R7 stopped: W11 prefix drift at t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} gold={ts.Gold}");
        bool f16First = opt.Round2""")
replace("        if (!f16First) throw new InvalidOperationException(\"需要滿值研究局資金\");",
"""        if (!f16First) throw new InvalidOperationException("R7: insufficient recorded cash");
        bool PendingK4For16() => ts.World.SchemeSlots.Any(q=>q.ForceA==3 && q.ForceB==16 && q.Kind==4);
        if (ts.IsInTownIdle() && ts.CurrentTown==47 && SchemeRules.State(ts.World,3,16)==0
            && ts.Rules.Town.IsFacilityOpen(47,5)) {
            // True leader introductions are UI tavern output (optional at this first intended shore stage).
            for(int r7=0;r7<4 && !ts.Rules.Schemes.LetterTargets(4,47).Contains(16);r7++)
                if(ts.Rules.Town.IsFacilityOpen(47,4))ts.TreatTavern("麻六甲認識庫恩");
            if (ts.Rules.Schemes.LetterTargets(4,47).Contains(16) && ts.Rules.Schemes.FreePlayerSlot()>=0)
                ts.SendDiplomacyLetter(4,16,1,"R7 回訪麻六甲 K4，去雅加達在途");
            LogM($"[R7] T47 declarePending={PendingK4For16()} rel={SchemeRules.State(ts.World,3,16)}");
        }
""")
replace("            foreach (int pId in new[] { 51, 50, 84, 83, 93, 53, 52 })",
"""            // Mandatory #168 only. The first outer-port landings are left to the war buyout loop.
            foreach (int pId in new[] { 50 })""")
# If the letter arrives at sea, the original neutral loop is entered beforehand and still performs its mandatory item pickup.
# Its subsequent existing port decision keeps other conditions untouched.
replace('                ts.SendDiplomacyLetter(4, 16, 1, "單波總攻宣戰F16庫恩");',
'''                if(!PendingK4For16())
                    ts.SendDiplomacyLetter(4, 16, 1, "單波總攻宣戰F16庫恩");
                LogM($"[R7] T{ts.CurrentTown} declarePending={PendingK4For16()} rel={SchemeRules.State(ts.World,3,16)}");''')
sf.write_text(s)
assert "RngState" not in s and "ResearchInit" not in s
e=dict(os.environ,R5CAP="joint99",R5G="mix", BOT02_MODE="x2",R6CASH="56000000",R3WEST_E29="3",R3WEST_CROSS="1",R3WEST_INN="0",R3WEST_CARGO="1",BASRA_REST="1",DOTNET_GCHeapHardLimit="68000000",DOTNET_GCConserveMemory="6", DOTNET_CLI_HOME=str(out))
for name,cmd in [("build",["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"]),("run",["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(out),"--notape"])]:
    log=out/(name+".log")
    with log.open('wb') as z:
        ret=subprocess.run(cmd,cwd=out,env=e,stdout=z,stderr=subprocess.STDOUT,timeout=250)
    print(name,ret.returncode,hashlib.sha256(log.read_bytes()).hexdigest(),flush=True)
    if ret.returncode:
        print(log.read_text()[-3300:]);raise SystemExit(ret.returncode)
s=(out/"run.log").read_text()
print("\n".join(l for l in s.splitlines() if any(k in l for k in ("[R7]","探港完","F16 正式解散","[FINISH]","RESULT_JSON"))))
