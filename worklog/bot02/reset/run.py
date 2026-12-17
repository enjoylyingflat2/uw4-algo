#!/usr/bin/env python3
"""Research only. No recording, no rank claim. Requires Python 3.10+, git, dotnet 10 and prebuilt Uw4.Bot Release."""
import argparse, datetime, hashlib, json, os, pathlib, re, subprocess, sys, tempfile, time
P = pathlib.Path
BASE="1418fa6b842810bcf05d77ae959f0a05cdea835c"
CORE="f65a9713691fa784f2ab7332ec59044dd190a08a"
FP="8f495a4803c97ec0fa1136b9"
FOLDER="tools/huamei-b-sprint"
END_LINE='        bool atTitle = ts.Session.Pending.Screen == ScreenId.TitleView;'
AUDIT='        Console.WriteLine($"[FINISH] tick={ts.Tick} rs={ts.Driver.SignNow()} seven={all7} E54={ts.Session.EventRecordState(54).Completed} E56={e56} title={atTitle}");'
def git(root,*args):
    return subprocess.check_output(["git","-C",str(root),*args])
def replace(s,old,new):
    if s.count(old)!=1: raise ValueError("Source drift: "+old)
    return s.replace(old,new)
def adapt(name,s,variant):
    if name=="CampaignSeaEastEnd.cs":
        s=replace(s,END_LINE,END_LINE+"\n"+AUDIT)
    if name=="CampaignNorthLime.cs" and variant!="r0":
        if variant=="r1":
            a=s.index('        // 2. 塞爾維亞(T13) → 南特(T4)')
            b=s.index('        if (opt.Round2 && opt.SkipDuplicateLondonStop)',a)
            s=s[:a]+'        ts.DepartManual(true,"塞爾維亞直航阿姆斯特丹");\n'+s[b:]
        elif variant=="r1b":
            a=s.index('        CampaignMed.BuyAllEmptySharesCheapest(ts, 4,')
            b=s.index('        ts.DepartManual(true,"南特直航阿姆斯特丹");',a)
            s=s[:a]+s[b:]
    return s
def now():
    return datetime.datetime.now(datetime.timezone.utc).isoformat()
def launch():
    ap=argparse.ArgumentParser()
    ap.add_argument("game",type=P)
    ap.add_argument("out",type=P)
    ap.add_argument("variant",choices=("r0","r1","r1b"))
    ap.add_argument("--repo",type=P,default=P.cwd())
    ap.add_argument("--source",type=P,help="offline pinned Sprint.csproj source folder instead of git show")
    a=ap.parse_args()
    game=a.game.resolve()
    if git(game,"rev-parse","HEAD").decode().strip()!=CORE or git(game,"status","--porcelain","--untracked-files=no"):
        raise SystemExit("Need clean pinned Core "+CORE)
    if not (game/"src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll").is_file():
        raise SystemExit("Build src/Uw4.Bot in Release first")
    out=a.out.resolve()
    out.mkdir(exist_ok=False,parents=True)
    evidence=dict(variant=a.variant,baseline=BASE,core=CORE,research=True,tape=False,start=now())
    def checkpoint():
        tmp=out/"report.tmp"
        tmp.write_text(json.dumps(evidence,indent=2,ensure_ascii=False)+"\n",encoding="utf-8")
        tmp.replace(out/"report.json")
    checkpoint()
    with tempfile.TemporaryDirectory(prefix="bot02_reset_") as td:
        stage=P(td)
        for f,sha in BLOBS.items():
            contents=(a.source/f).read_bytes() if a.source else git(a.repo,"show",BASE+":"+FOLDER+"/"+f)
            if hashlib.sha1(b"blob "+str(len(contents)).encode()+b"\0"+contents).hexdigest()!=sha:
                raise ValueError("Not the pinned source: "+f)
            (stage/f).write_text(adapt(f,contents.decode("utf-8"),a.variant),encoding="utf-8")
        env=dict(os.environ,DOTNET_NOLOGO="1",DOTNET_CLI_TELEMETRY_OPTOUT="1")
        for key,cmd in [("build",["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"]),
                ("run",["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(out),"--notape"])]:
            evidence[key+"_start"]=now()
            checkpoint()
            start=time.monotonic()
            log=out/(key+".log")
            with log.open("wb") as writer:
                res=subprocess.run(cmd,cwd=stage,stdout=writer,stderr=subprocess.STDOUT,env=env)
            evidence[key+"_sec"]=round(time.monotonic()-start,3)
            evidence[key+"_exit"]=res.returncode
            evidence[key+"_end"]=now()
            evidence[key+"_sha256"]=hashlib.sha256(log.read_bytes()).hexdigest()
            checkpoint()
            text=log.read_text(encoding="utf-8")
            if res.returncode and key=="build":
                print(text[-3000:]);return 2
        evidence["proofs"]=re.findall(r"^\[\w+\] D(\d+\+\d+) \(t=(\d+) n=\d+\) ★★★第.證 #(\d+)",text,re.M)
        tail=re.search(r"^\[FINISH\] tick=(\d+) rs=([a-f0-9]+) seven=True E54=True E56=True title=True$",text,re.M)
        jr=re.search(r"^RESULT_JSON:(.*)$",text,re.M)
        data=json.loads(jr.group(1)) if jr else {}
        complete=bool(not res.returncode and data.get("ok") and tail and int(tail[1])==data["tick"] and ("commit="+CORE+" data_fp="+FP) in text)
        evidence.update(result=data,finished=complete,observed_sig=tail[2] if tail else None)
        if a.variant=="r0":
            evidence["matches_baseline"]=bool(complete and data["tick"]==61200 and data["ops"]==1712732 and tail[2]=="700108e2ec3e50ed")
        checkpoint()
        print(json.dumps(evidence,ensure_ascii=False),flush=True)
        return 0 if complete and evidence.get("matches_baseline",True) else 3
BLOBS={
  "CampaignAfricaIndia.cs": "e075af31be8fc99271b0038e3d29f656262fcb59",
  "CampaignCaribbean.cs": "431eb26831945be86917a3583e94310a2cf3a3e4",
  "CampaignCaribbeanPart2.cs": "f76a7827291c1dde9ef8069cfc747407cb0c935a",
  "CampaignMed.cs": "88911ce02d0e44b6bb473dced06d1d099c4e6d99",
  "CampaignNorthLime.cs": "4e2d82906507044431602ab8ff8da2a081e45ffa",
  "CampaignNorthProof.cs": "e72f37900c577b3d78a5fff82bb876c24e27f6ae",
  "CampaignRound2.cs": "303beb070d7160e356299a7e2540f222f0c68ea1",
  "CampaignSeaEastEnd.cs": "208e303e5120c39f38c8372811e1b89bb2a634f1",
  "MainCampaign.cs": "e02c459e1ffb8877a572bcbd66bd1ef7c0000bcf",
  "Program.cs": "1bc269691a7577fb2289813e3899517b69bf8ef9",
  "R2Options.cs": "b92b9c49992883dabeeab5d124cd3e8da326186e",
  "ResearchReplay.cs": "e56f0d9083c5f5f956609b60e86caa943bbb44ff",
  "SailingEngine.cs": "294fd9652980f2d5d849fe4d594e98bc0ae445df",
  "Sprint.csproj": "36d1e53fb6396ecaf328db2a141951a195a5df06",
  "TapeSession.cs": "ee77fd3807beeca98168e175bd85a72474c2ccc7"
}
if __name__=="__main__":
    sys.exit(launch())
