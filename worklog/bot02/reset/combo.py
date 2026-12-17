#!/usr/bin/env python3
"""Bot02 isolated comparison: F19 attacks with R2a, ten inn visits independently selected by a sequential 0..10 UI sweep.
Usage: python3 f19.py /path/to/uw4-game results x0,x2,y0,y2 503003
Source is read from git as run.py, or use --source=... checked against the same Git blobs.
No read or write of random state. Includes the Sprint money/exp bootstrap: research only.
"""
import run as ref
import r2
import argparse, datetime, hashlib, json, os, pathlib, re, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor
from run import replace, now, git, P
def f19(f,s):
    if f!="CampaignCaribbean.cs":return s
    a=s.index("            if(p==66||p==65) WithHuameiAsStaff")
    b=s.index("        // 2. 委拉克路斯(T65) 宣戰",a)
    s=s[:a]+"""
            var cfg = Environment.GetEnvironmentVariable("BOT02_MODE") ?? "x2";
            bool cap = p==ts.World.Forces[19].CapitalTownId;
            int maxLetters = int.Parse(cfg[1].ToString());
            bool edge99 = (cfg[0]=='x'||cfg[0]=='y') && (p is 67 or 70 or 66);
            bool scout = cfg[0]=='s' || (cfg[0]=='x'||cfg[0]=='y');
            int Flying(int t)=>ts.World.SchemeSlots.Count(i=>i.ForceA==3 && i.ForceB==19 && i.Kind==8 && i.TargetTownId==t);
            int volley=0;int capRounds=0;
            void TrySend(int r,int max){
                if(ts.CurrentTown!=p||ts.World.Forces[19].CapitalTownId==98||max<=0||Flying(r)>=max||
                    Pct(ts.World,r,19)==0||(ts.World.Towns[r].TownFlags&2)==0||
                    !ts.Rules.Town.IsFacilityOpen(p,4)||ts.Rules.Schemes.FreePlayerSlot()<0||!ts.Rules.Deck.CheckPlace(3,19).Ok)return;
                int sent=SendBadmouthAsHuamei(ts,19,r,max-Flying(r),"F19 清港預投 K8");
                if(sent>0){LogM($"[K8] {cfg} T{p}→T{r} *{sent}");volley+=sent;}
            }
            if(p is 70 or 66 or 65){
                foreach(int r in new[]{68,67,70,66,64}){
                    int left=Pct(ts.World,r,19);
                    if(r!=p&&left>0&&left<=17)TrySend(r,scout?Math.Min(4,(left+2)/3):1);
                }
            }
            if(cap){
                TrySend(p,maxLetters);
                capRounds=Flying(p);
            }
            if(edge99&&Pct(ts.World,p,3)==0&&EmptyPct(ts.World,p)>0){
                ts.SignContract(Math.Min(20,EmptyPct(ts.World,p)+Pct(ts.World,p,19)),"99邊緣搶佔");
                for(int inv=0;inv<5&&Pct(ts.World,p,19)>0&&Pct(ts.World,p,3)<99;inv++){
                    int want=Math.Min(20,99-Pct(ts.World,p,3));
                    if(ts.Rules.Town.IsFacilityOpen(p,6)||ts.Rules.Town.IsFacilityOpen(p,7))ts.InvestMilitary(want,"軍投留1");
                    else ts.InvestCommercial(want,"商投留1");
                }
                if(Pct(ts.World,p,19)>0)TrySend(p,1);
            }else{
                EnsureEmptyAndBuyOut(ts,p,19,20000);
            }
            if(cap&&capRounds<maxLetters&&Pct(ts.World,p,19)>0)TrySend(p,maxLetters);
            LogM($"逆向清港{p} [K8] {cfg} sent={volley}");
        }
"""+s[b:]
    key='            for(int i=0;i<10&&SchemeRules.State(ts.World,3,19)!=2;i++)ts.InvestCommercial(20,"同步開發哈瓦那");'
    s=replace(s,key,'            if(!Environment.GetEnvironmentVariable("BOT02_MODE")!.StartsWith("y"))\n'+key)
    key='            bool cap = p==ts.World.Forces[19].CapitalTownId;'
    s=replace(s,key,"""
            if(cfg[0]=='y' && p==64 && SchemeRules.State(ts.World,3,19)!=2){
                int empty=EmptyPct(ts.World,p);
                if(empty>0 && Pct(ts.World,p,3)==0)ts.SignContract(Math.Min(empty,20),"等待戰書同步簽約");
                for(int i=0;i<11&&SchemeRules.State(ts.World,3,19)!=2;i++)ts.RestAtInn("牙買加等戰書");
                LogM($"[K8] {cfg} 牙買加啟戰");
            }
            bool cap = p==ts.World.Forces[19].CapitalTownId;
""")
    return s
def build(g,a,variant,out):
    stage=out/variant
    stage.mkdir()
    for f,sha in ref.BLOBS.items():
        b=(a.source/f).read_bytes() if a.source else git(a.repo,"show",ref.BASE+":"+ref.FOLDER+"/"+f)
        if hashlib.sha1(b"blob "+str(len(b)).encode()+b"\0"+b).hexdigest()!=sha:raise ValueError("Source mismatch: "+f)
        s=r2.lime(f,ref.adapt(f,b.decode(),"r0"),"r2a")
        if f=="R2Options.cs":
            s=replace(s,'Seed = 503003,','Seed = uint.Parse(Environment.GetEnvironmentVariable("BOT02_SEED")??"503003"),')
        s=f19(f,s)
        if 'RngState' in s:raise ValueError("no random state access: "+f)
        (stage/f).write_text(s,encoding="utf-8")
    start=time.monotonic()
    with (a.out/(variant+"-build.log")).open("wb") as w:
        subprocess.run(["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(g),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"],cwd=stage,stdout=w,stderr=subprocess.STDOUT,timeout=120,check=True)
    print(variant,"build",round(time.monotonic()-start,3),flush=True)
    return stage
def run(g,a,stage,seed,n):
    out=a.out/f"f19-{seed}-{n}"
    out.mkdir()
    evidence=dict(variant=n,seed=seed,baseline=ref.BASE,core=ref.CORE,research=True,tape=False,start=now())
    log=out/"run.log"
    started=time.monotonic()
    with log.open("wb") as w:
        try:
            res=subprocess.run(["dotnet",str(stage/"bin/Release/net10.0/Sprint.dll"),"r2",str(g),str(out),"--notape"],
                env=dict(os.environ,BOT02_SEED=str(seed),BOT02_MODE=n,BOT02_INN="10"),cwd=stage,stdout=w,stderr=subprocess.STDOUT,timeout=585)
            rc=res.returncode
        except subprocess.TimeoutExpired:
            rc=124
    evidence.update(run_sec=round(time.monotonic()-started,3),end=now(),exit_code=rc,run_sha256=hashlib.sha256(log.read_bytes()).hexdigest())
    text=log.read_text(encoding="utf-8")
    tail=re.search(r"^\[FINISH\] tick=(\d+) rs=([a-f0-9]+) seven=True E54=True E56=True title=True$",text,re.M)
    jr=re.search(r"^RESULT_JSON:(.*)$",text,re.M)
    data=json.loads(jr.group(1)) if jr else {}
    if data.get("err"):data["err"]=re.sub(r"in /.+?/(?=[^/ ]+.cs:line )","in ",data["err"])
    complete=bool(not rc and data.get("seed")==seed and data.get("ok") and tail and int(tail[1])==data["tick"] and ("commit="+ref.CORE+" data_fp="+ref.FP) in text)
    evidence.update(result=data,finished=complete,observed_sig=tail[2] if tail else None,
        proofs=re.findall(r"^\[\w+\] D(\d+\+\d+) \(t=(\d+) n=\d+\) ★★★第.證 #(\d+)",text,re.M),
        milestones=[t for t in text.splitlines() if any(s in t for s in ("F4 正式解散","幽靈船擊沉","F16 正式解散","[K8]","F19 埃斯康特軍正式解散","第2輪清外港","第1輪清外港","E127=True","[FINISH]"))])
    (out/"report.json").write_text(json.dumps(evidence,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    print(out.name,rc,evidence["run_sec"],data.get("day"),data.get("remTick"),data.get("err"),flush=True)
    return complete
def launch():
    ap=argparse.ArgumentParser()
    ap.add_argument("game",type=P)
    ap.add_argument("out",type=P)

    ap.add_argument("modes",help="c2: 2 early T65 letters; s2: + remote salvos; x2: + leave 1% at T67/70/66; y: overlap arrival at Jamaica with sending K4")
    ap.add_argument("seeds",help="start seeds, comma-separated")
    ap.add_argument("--repo",type=P,default=P.cwd())
    ap.add_argument("--source",type=P)
    a=ap.parse_args()
    g=a.game.resolve()
    a.out=a.out.resolve()
    if git(g,"rev-parse","HEAD").decode().strip()!=ref.CORE or git(g,"status","--porcelain","--untracked-files=no"):raise ValueError("Need clean pinned game")
    modes=a.modes.split(",")
    if any(not re.fullmatch(r"[csxy][0-5]",v) for v in modes):raise ValueError(modes)
    a.out.mkdir(exist_ok=False,parents=True)
    with tempfile.TemporaryDirectory(prefix="huamei_F19_") as td,ThreadPoolExecutor(max_workers=2) as pool:
        st=build(g,a,"f19",P(td))
        jobs=[pool.submit(run,g,a,st,int(seed),v) for seed in a.seeds.split(",") for v in modes]
        for j in jobs:j.result()
if __name__=="__main__":launch()
