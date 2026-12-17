#!/usr/bin/env python3
"""Bot02 isolated comparison: direct/indirect #21 vs the Sprint reference.
Usage: python3 r2.py /path/to/uw4-game results r0,r2b 503003,503004 --inn-max 12
Source is read from git as run.py, or use --source=... checked against the same Git blobs.
No read or write of random state. Includes the Sprint money/exp bootstrap: research only.
"""
import run as ref
import argparse, datetime, hashlib, json, os, pathlib, re, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor
from run import replace, now, git, P
def lime(name,s,v):
    north=v in ("r2n","r2q")
    if name=="CampaignMed.cs":
        boost="""
        ts.Reach(2,500);
        LogM($"[B2] AF={ts.World.Forces[3].SeaAreaInfluence[2]} #51flags={ts.World.Items[51].Flags} @({ts.World.Items[51].PosX},{ts.World.Items[51].PosY}) #21={ts.World.Items[21].Flags} #191={ts.World.Items[191].Flags} ready={ts.Rules.Requests.TownList(29).Count}");
"""
        key='        ts.DepartManual(true, "離綠角→馬德拉");'
        s=replace(s,key,(boost if north else '')+key+'\n        sail.SailToSearchItem(51,mode,32,"綠角北撈銀盔");\n        LogM($"[B2] 銀盔#51flags={ts.World.Items[51].Flags}");')
        if not north:
            key='        ts.DepartManual(true, "離聖喬治→綠角");'
            s=replace(s,key,boost+key)
    if name=="CampaignNorthLime.cs":
        s="using Uw4.Core.Prompts;\n"+s
        a=s.index('        // 2. 塞爾維亞(T13) → 南特(T4)')
        b=s.index('        var legLime =',a)
        s=s[:a]+"""
        ts.DepartManual(true,"T13直返聖喬治");
        sail.SailToPort(29,mode,50,"T13→聖喬治");
        var req=ts.Rules.Requests;
        int af=ts.World.Forces[3].SeaAreaInfluence[2];
        var map=ts.World.Items[191];
        var eligible=Enumerable.Range(0,Math.Min(208,ts.World.Items.Length)).Where(i=>ts.World.Items[i].RegionIndex==2 && (ts.World.Items[i].Flags&10)==0);
        var candidates=eligible.Where(i=>(ts.World.Items[i].Flags&1)!=0).ToArray();
        if(candidates.Length==0)candidates=eligible.Where(i=>af>=(ts.Data.Texts.Facilities.Items.TryGetValue(i,out var x)?x.BasePrice:0)/20).ToArray();
        LogM($"[B2] AF={af} #191 flags={map.Flags} home={map.HomeTownId} active={req.HasActive} town={req.TownList(29).Count} candidates={string.Join(',',candidates)}");
        void DoB(PlayerAction a){ts.Submit(a,"聖喬治公會委託");ts.ClearDialogs();}
        if(!candidates.Contains(21) || req.HasActive || req.TownList(29).Count!=0 || map.HomeTownId!=98 || (map.Flags&20)!=0 || (map.Flags&3)==1)throw new Exception("No legitimate #21 opening");
        int pushes=0;
        while(pushes<int.Parse(Environment.GetEnvironmentVariable("BOT02_INN")??"0")){
            DoB(new EnterFacility(8));DoB(new LeaveFacility());pushes++;
        }
        DoB(new EnterFacility(5));
        int idx=req.TownList(29).ToList().FindIndex(i=>req.Slots[i].Kind==9&&req.Slots[i].ItemId==21);
        LogM($"[B2] pushes={pushes} idx={idx} menu={string.Join(',',req.TownList(29).Select(i=>$"{req.Slots[i].Kind}:{req.Slots[i].ItemId}"))}");
        if(idx<0)throw new Exception("not found");
        DoB(new SelectGuildMenu(3));DoB(new ChooseMenuItem(idx));DoB(new ChooseMenuItem(0));
        if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"接#21");ts.ClearDialogs();}
        if(!req.HasActive || req.Active.Kind!=9 || req.Active.ItemId!=21)throw new Exception("No active #21");
        DoB(new SelectGuildMenu(4));if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"付違約金並取消#21");ts.ClearDialogs();}
        DoB(new SelectGuildMenu(5));
        LogM($"[B2] #21flags={ts.World.Items[21].Flags} active={req.HasActive}");
        if((ts.World.Items[21].Flags&1)==0 || req.HasActive)throw new Exception("Missing #21 hint");
        ts.DepartManual(true,"離聖喬治搜萊姆");
"""+s[b:]
        if v in ("r2b","r2q"):
            s=replace(s,'        if (ts.Rules.Pier.SailableDays() >= 28)','        if (ts.Rules.Pier.SailableDays() >= 23)')
    if name=="CampaignNorthProof.cs":
        key='        var legLon1 = sail.SailToPort(0, mode, 25,'
        s=replace(s,key,"""
        sail.SailToPort(2,mode,34,"T1→阿姆斯特丹");
        ts.BuyGuildItem(162,"北海地圖#162");ts.BuyGuildItem(128,"瑪麗禮物#128");
        ts.Reach(0,700);ts.DepartManual(true,"赴倫敦送禮");
"""+key)
        a=s.index("        int e258Day = ts.Day;")
        b=s.index("        // 3. 30 天等待期",a)
        s=s[:a]+"""
        MainCampaign.GiftItemInTavern(ts,128,"禮物#128");
        for(int tr=0;tr<4&&Held(ts,128);tr++){
            ts.DrinkInTavern("倫敦認識瑪麗");MainCampaign.GiftItemInTavern(ts,128,"禮物#128");
        }
        ts.VisitFacilityForEvent(3,"倫敦碼頭 E256");
        ts.VisitFacilityForEvent(5,"倫敦公會 E257");
        if(Held(ts,21))ts.VisitFacilityForEvent(5,"倫敦公會 E258");
        int e258Day=ts.Day;
        LogM($"[B2] E256={ts.Session.EventRecordState(256).Completed} E257={ts.Session.EventRecordState(257).Completed} E258={ts.Session.EventRecordState(258).Completed} held21={Held(ts,21)}");
        if(Held(ts,21))throw new Exception("Lime not loaned");
"""+s[b:]
    return s

def build(g,a,variant,out):
    stage=out/variant
    stage.mkdir()
    for f,sha in ref.BLOBS.items():
        b=(a.source/f).read_bytes() if a.source else git(a.repo,"show",ref.BASE+":"+ref.FOLDER+"/"+f)
        if hashlib.sha1(b"blob "+str(len(b)).encode()+b"\0"+b).hexdigest()!=sha:raise ValueError("Source mismatch: "+f)
        s=ref.adapt(f,b.decode(),"r0")
        if f=="R2Options.cs":
            s=replace(s,'Seed = 503003,','Seed = uint.Parse(Environment.GetEnvironmentVariable("BOT02_SEED")??"503003"),')
        if variant!="r0":s=lime(f,s,variant)
        if 'RngState' in s:raise ValueError("no random state access: "+f)
        (stage/f).write_text(s,encoding="utf-8")
    start=time.monotonic()
    with (a.out/(variant+"-build.log")).open("wb") as w:
        subprocess.run(["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(g),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"],cwd=stage,stdout=w,stderr=subprocess.STDOUT,timeout=120,check=True)
    print(variant,"build",round(time.monotonic()-start,3),flush=True)
    return stage
def run(g,a,stage,seed,n):
    out=a.out/f"{stage.name}-{seed}-{n}"
    out.mkdir()
    evidence=dict(variant=stage.name,seed=seed,inn=n,baseline=ref.BASE,core=ref.CORE,research=True,tape=False,start=now())
    log=out/"run.log"
    started=time.monotonic()
    with log.open("wb") as w:
        try:
            res=subprocess.run(["dotnet",str(stage/"bin/Release/net10.0/Sprint.dll"),"r2",str(g),str(out),"--notape"],
                env=dict(os.environ,BOT02_SEED=str(seed),BOT02_INN=str(n)),cwd=stage,stdout=w,stderr=subprocess.STDOUT,timeout=585)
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
        milestones=[t for t in text.splitlines() if any(s in t for s in ("[B2]","取得萊姆","抵卡恩內","[FINISH]"))])
    (out/"report.json").write_text(json.dumps(evidence,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    print(out.name,rc,evidence["run_sec"],data.get("day"),data.get("remTick"),data.get("err"),flush=True)
    return "[B2] pushes=" in text and "idx=-1" in text
def launch():
    ap=argparse.ArgumentParser()
    ap.add_argument("game",type=P)
    ap.add_argument("out",type=P)
    ap.add_argument("variants",help="r0,r2a,r2b,r2n,r2q separated by commas")
    ap.add_argument("seeds",help="initial game seeds separated by commas")
    ap.add_argument("--inn-max",type=int,default=0,help="test 0,1,...N from title, stop on first matching #21")
    ap.add_argument("--repo",type=P,default=P.cwd())
    ap.add_argument("--source",type=P)
    a=ap.parse_args()
    g=a.game.resolve()
    a.out=a.out.resolve()
    if git(g,"rev-parse","HEAD").decode().strip()!=ref.CORE or git(g,"status","--porcelain","--untracked-files=no"):raise ValueError("Need clean pinned game")
    variants=a.variants.split(",")
    if not set(variants)<={"r0","r2a","r2b","r2n","r2q"}:raise ValueError(variants)
    a.out.mkdir(exist_ok=False,parents=True)
    def sweep(st,seed):
        for n in range(a.inn_max+1):
            if not run(g,a,st,seed,n):break
    with tempfile.TemporaryDirectory(prefix="huamei_B2_") as td,ThreadPoolExecutor(max_workers=2) as pool:
        stages=[f.result() for f in [pool.submit(build,g,a,v,P(td)) for v in variants]]
        jobs=[pool.submit(sweep,st,int(seed)) for seed in a.seeds.split(",") for st in stages]
        for j in jobs:j.result()
if __name__=="__main__":launch()
