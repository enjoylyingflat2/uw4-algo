#!/usr/bin/env python3
"""R6.3: one-process UI-only opening wired into pinned Sprint; never submit --notape output."""
import argparse, pathlib, subprocess, time, os, sys, json, hashlib
P=pathlib.Path
from run import SOURCE, CORE, git
def apply(name,s):
    if name=="TapeSession.cs":
        s=s.replace("        ResearchInit();\n","")
        a=s.index("    private readonly HashSet<int> trained")
        b=s.index("    public void Reach(",a)
        s=s[:a]+s[b:]
        s=s.replace('        int start=Ops;uint tick=Tick;', '''        int start=Ops;uint tick=Tick;
        long beforeReach = Gold;
        Console.WriteLine($"[R62-REACH] T{CurrentTown} area={area} current={w.Forces[3].SeaAreaInfluence[area]} target={target} gold={Gold}");''')
        s=s.replace('            TreatTavern("區域勢力");','''            if(Gold<100000)throw new Exception($"R62 resource stop T{CurrentTown} area={area} got={w.Forces[3].SeaAreaInfluence[area]}/{target} spend={beforeReach-Gold}");
            TreatTavern("區域勢力");''')
        s=s.replace("        Phase = \"開局\";","        Phase = \"開局\";")
    if name=="Program.cs":
        s=s.replace('if (cmd=="verify") return ResearchReplay.Verify(data,commit,outDir,fp);','if (cmd!="r2" || !args.Contains("--notape")) throw new Exception("expected no-tape run");')
    if name=="MainCampaign.cs":
        s=s.replace("        ts.StartHuameiFromTitle();","        ts.StartHuameiFromTitle();\n        R6Open.Cash(ts,94,160000);")
        line='        ts.VisitFacilityForEvent(1, "麻六甲交易所 E132");'
        s=s.replace(line,line+'\n        R6Open.Cash(ts,105,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));')
    if name=="SailingEngine.cs":
        s=s.replace('            _ts.SeaStep(1, $"{label} ({fxNow},{fyNow})");','            R6Open.TryTrain(_ts);\n            _ts.SeaStep(1, $"{label} ({fxNow},{fyNow})");')
    if name=="CampaignSeaEastEnd.cs":
        line="        bool atTitle = ts.Session.Pending.Screen == ScreenId.TitleView;"
        s=s.replace(line,line+'\n        Console.WriteLine($"[FINISH] tick={ts.Tick} rs={ts.Driver.SignNow()} seven={all7} E54={ts.Session.EventRecordState(54).Completed} E56={e56} title={atTitle}");')
    assert "ResearchInit" not in s
    return s
def build(game,stage,src):
    for name in sorted(BLOBS):
        if name=="ResearchReplay.cs":continue
        b=(src/name).read_bytes() if src else git(P.cwd(),"show",SOURCE+":tools/huamei-b-sprint/"+name)
        if hashlib.sha1(b"blob "+str(len(b)).encode()+b"\0"+b).hexdigest()!=BLOBS[name]:raise ValueError(name)
        (stage/name).write_text(apply(name,b.decode("utf-8")),encoding="utf-8")
    (stage/"R6Open.cs").write_bytes(P(__file__).with_name("R6Relay.cs").read_bytes())
def go():
    ap=argparse.ArgumentParser()
    ap.add_argument("game",type=P)
    ap.add_argument("out",type=P)
    ap.add_argument("cash",type=int,choices=range(2000000,80000001,40000),metavar="GOLD")
    ap.add_argument("--source",type=P)
    arg=ap.parse_args()
    game=arg.game.resolve();stage=arg.out.resolve()
    if git(game,"rev-parse","HEAD").decode().strip()!=CORE or git(game,"status","--porcelain","--untracked-files=no"):sys.exit("Expected clean Core")
    stage.mkdir(parents=True,exist_ok=False)
    build(game,stage,arg.source)
    env=dict(os.environ,DOTNET_NOLOGO="1",DOTNET_CLI_TELEMETRY_OPTOUT="1",R6CASH=str(arg.cash))
    rec=dict(core=CORE,source=SOURCE,cash=arg.cash)
    for key,cmd in [("build",["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"]),("run",["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(stage),"--notape"])]:
        t=time.monotonic();log=stage/(key+".log")
        with log.open("wb") as f:
            try:ret=subprocess.run(cmd,cwd=stage,stdout=f,stderr=subprocess.STDOUT,env=env,timeout=578).returncode
            except subprocess.TimeoutExpired:ret=124
        rec[key+"_s"]=round(time.monotonic()-t,3)
        rec[key+"_exit"]=ret
        rec[key+"_sha256"]=hashlib.sha256(log.read_bytes()).hexdigest()
        (stage/"report.json").write_text(json.dumps(rec,indent=2)+"\n",encoding="utf-8")
        print(json.dumps(rec)); print(log.read_text(encoding="utf-8")[-1800:],flush=True)
        if ret:return ret
    return 0 if "seven=True E54=True E56=True title=True" in log.read_text(encoding="utf-8") else 3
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

if __name__=="__main__":sys.exit(go())

