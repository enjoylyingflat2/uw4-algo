#!/usr/bin/env python3
"""Isolated legal opening test; NOT a submission. Build Uw4.Bot Release first."""
import argparse, hashlib, json, os, pathlib, subprocess, sys, tempfile, time
P=pathlib.Path
SOURCE="1418fa6b842810bcf05d77ae959f0a05cdea835c"
CORE="f65a9713691fa784f2ab7332ec59044dd190a08a"
FILES={"TapeSession.cs":"ee77fd3807beeca98168e175bd85a72474c2ccc7","Sprint.csproj":"36d1e53fb6396ecaf328db2a141951a195a5df06"}
def git(p,*args):
    return subprocess.check_output(["git","-C",str(p),*args])
def main():
    ap=argparse.ArgumentParser()
    ap.add_argument("game",type=P)
    ap.add_argument("out",type=P)
    ap.add_argument("--repo",type=P,default=P.cwd())
    ap.add_argument("--source",type=P,help="Offline pinned tools/huamei-b-sprint source directory")
    args=ap.parse_args(); game=args.game.resolve(); out=args.out.resolve()
    if git(game,"rev-parse","HEAD").decode().strip()!=CORE or git(game,"status","--porcelain","--untracked-files=no"):
        sys.exit("Expected clean f65 release")
    if not (game/"src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll").is_file():sys.exit("Build Uw4.Bot Release first")
    out.mkdir(parents=True,exist_ok=False)
    with tempfile.TemporaryDirectory(prefix="r6_bot02_") as td:
        stage=P(td)
        for name,sha in FILES.items():
            b=(args.source/name).read_bytes() if args.source else git(args.repo,"show",SOURCE+":tools/huamei-b-sprint/"+name)
            if hashlib.sha1(b"blob "+str(len(b)).encode()+b"\0"+b).hexdigest()!=sha:raise ValueError("wrong blob: "+name)
            s=b.decode("utf-8")
            if name=="TapeSession.cs":
                # Keep only the standard title/submit/dialog wrapper, not the research campaign.
                s=s[:s.index("    private readonly HashSet<int> trained")] + s[s.index("    public void StartHuameiFromTitle()"):s.index("    public void SwapCabinSlots")] + s[s.index("    public void Dispose()"):]
                s=s.replace("        ResearchInit();\n","")
                if "ResearchInit" in s or "TreasuryGold=" in s or "TradeExp=" in s:raise ValueError("unexpected initialization")
            (stage/name).write_text(s,encoding="utf-8")
        (stage/"Program.cs").write_bytes(P(__file__).with_name("Program.cs").read_bytes())
        evidence=dict(core=CORE,source=SOURCE,seed=503003,hero=3,recorded=False,finish=False)
        env=dict(os.environ,DOTNET_NOLOGO="1",DOTNET_CLI_TELEMETRY_OPTOUT="1")
        for key,cmd in [("build",["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"]),("run",["dotnet","bin/Release/net10.0/Sprint.dll",str(game)])]:
            t=time.monotonic(); log=out/(key+".log")
            with log.open("wb") as f:
                result=subprocess.run(cmd,cwd=stage,stdout=f,stderr=subprocess.STDOUT,env=env,timeout=580)
            evidence[key+"_s"]=round(time.monotonic()-t,3)
            evidence[key+"_exit"]=result.returncode
            evidence[key+"_sha256"]=hashlib.sha256(log.read_bytes()).hexdigest()
            (out/"report.json").write_text(json.dumps(evidence,indent=2)+"\n",encoding="utf-8")
            if result.returncode:
                print(log.read_text(encoding="utf-8")[-1800:]);return 2
        lines=[json.loads(x) for x in log.read_text(encoding="utf-8").splitlines() if x.startswith("{")]
        sales=[x for x in lines if x["tag"]=="SALE"];data={x["tag"]:x for x in lines}
        first=data["START"];cash=sales[-1];tr=data["TRAIN_30000"]; end=data["END"]
        check=(first["t"]==0 and first["gold"]==40000 and cash["t"]==0 and cash["gold"]==2000000 and cash["obj"]["sold"]==49
            and data["AT_TRAINING_POINT"]["t"]==data["TRAIN_15000"]["t"]==tr["t"]==21 and len(tr["obj"]["team"])==5
            and all(p["sea"]==p["trade"]==100 and p["stats"]==[100]*6 for p in tr["obj"]["team"])
            and end["n"]==1146549 and end["t"]==69 and end["gold"]==1999400 and end["obj"]["rs"]=="9fd9ff597318a2d6")
        evidence.update(matches_opening=check,final=end)
        (out/"report.json").write_text(json.dumps(evidence,indent=2)+"\n",encoding="utf-8")
        print(json.dumps(evidence));return 0 if check else 3
if __name__=="__main__": sys.exit(main())
