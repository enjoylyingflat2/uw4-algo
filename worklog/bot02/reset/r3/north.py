#!/usr/bin/env python3
"""Run from uw4-algo branch with run.py b6ea7bb. R3 isolates an early F4 declaration, not K9 buyout.
python3 worklog/bot02/reset/r3/north.py <game root> <new output folder> <clean Sprint folder>
The baseline Sprint RESEARCH initial conditions are NOT eligible for submission."""
import hashlib,sys,os,datetime,time,subprocess,json,re,concurrent.futures
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
import run as r

def mod(s):
    a=s.index("        while (ts.Day < e258Day + 30)")
    b=s.index("        ts.VisitFacilityForEvent(5, \"倫敦公會 E261",a)
    s=s[:a]+r'''
        // F4 waiting-window portfolio: don't buy rumors, don't sail to T1 until E261.
        // At or before expiry send K4; use remaining days for K8 against the outer garrison.
        string[] args3=(Environment.GetEnvironmentVariable("R3")??"9-0-0").Split('-');
        int lead=int.Parse(args3[0]), pressure=int.Parse(args3[1]), noTruce=int.Parse(args3[2]);
        int until=e258Day+30, sent=0;
        while (ts.Day < until-lead) ts.RestAtInn("等 F4 的宣戰報到日");
        if (lead>0 && ts.World.Forces[4].CapitalTownId!=98 && SchemeRules.State(ts.World,3,4)!=2)
        {
            CampaignCaribbean.EnsureHuameiHealthy(ts);
            ts.SendDiplomacyLetter(4,4,1,"借藥等待期先寄 F4 宣戰");
            if(pressure>0 && (ts.World.Towns[1].TownFlags & 2)!=0)
            {
                CampaignCaribbean.WithHuameiAsStaff(ts, () => {
                    for (int w=0;w<20 && ts.Day<until && sent<pressure;w++){
                        if (Pct(ts.World,1,4)<100) break;
                        if (CampaignCaribbean.CanPlanToday(ts,0) && ts.Rules.Schemes.FreePlayerSlot()>=0 &&
                            ts.SendTavernBadmouth(4,1,1,"R3提前開布利斯特")>0) sent++;
                        else ts.RestAtInn("R3在借藥窗口等可用職位");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            }
        }
        while (ts.Day < until) ts.RestAtInn("借藥等待剩餘天數");
        LogM($"R3 截止 K4提前{lead} K8={sent} 無停戰={noTruce}");
''' + s[b:]
    s=r.replace(s,'if(SchemeRules.State(ts.World,3,4)!=2)ts.SendDiplomacyLetter(4, 4, 1, "對F4克利福德宣戰");','if(lead==0 && SchemeRules.State(ts.World,3,4)!=2)ts.SendDiplomacyLetter(4,4,1,"對F4克利福德宣戰");')
    s=r.replace(s,'int preBadmouthSent = 0;','int preBadmouthSent = sent;')
    s=r.replace(s,'if (ts.World.Forces[4].CapitalTownId != 98 && nsPorts.Any(p => p != 0 && Pct(ts.World, p, 4) > 0))','if (noTruce==0 && ts.World.Forces[4].CapitalTownId != 98 && nsPorts.Any(p => p != 0 && Pct(ts.World, p, 4) > 0))')
    s=r.replace(s,'        // 倫敦城門(11) E255 選「裝死」→ 遺跡(9) → 街上 E90 得 #174！', """
        // Keep a genuine E261 foothold before the 5-day E255 passage.
        if(args3.Length>3 && args3[3]=="1" && Pct(ts.World,0,3)>0 && SchemeRules.State(ts.World,3,4)==2){
            CampaignCaribbean.WartimeBuyOutPort(ts,0,4,reserveGold:40000);
            LogM("R3 先守 E261");
        }
""")
    return s

def main():
    game,out,src=map(lambda x:Path(x).resolve(),sys.argv[1:4])
    if r.git(game,"rev-parse","HEAD").decode().strip()!=r.CORE or r.git(game,"status","--porcelain","--untracked-files=no"):raise SystemExit("Need pinned Core")
    out.mkdir(parents=True,exist_ok=False)
    for f,sha in r.BLOBS.items():
        b=(src/f).read_bytes()
        if hashlib.sha1(b"blob "+str(len(b)).encode()+b"\0"+b).hexdigest()!=sha:raise ValueError(f)
        txt=r.adapt(f,b.decode("utf-8"),"r0")
        if f=="CampaignNorthProof.cs":txt=mod(txt)
        (out/f).write_text(txt,encoding='utf-8')
    def execute(tag,args,env={}):
        start=time.monotonic()
        with (out/(tag+'.log')).open('wb') as w:
            p=subprocess.run(args,cwd=out,stdout=w,stderr=subprocess.STDOUT,env=dict(os.environ,**env),timeout=600)
        return p.returncode,round(time.monotonic()-start,3)
    rc,sec=execute("build",["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"])
    if rc:raise SystemExit((out/"build.log").read_text()[-2400:])
    def test(tag):
        start=r.now()
        try:rc,elapsed=execute(tag,["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(out/tag),"--notape"],{"R3":tag})
        except subprocess.TimeoutExpired:rc,elapsed=-1,600
        raw=(out/(tag+".log")).read_bytes()
        s=raw.decode('utf-8')
        x=re.search('^RESULT_JSON:(.*)$',s,re.M)
        d=json.loads(x[1]) if x else {}
        m=re.search(r'^\[FINISH\] tick=(\d+) rs=([a-f0-9]+) seven=True E54=True E56=True title=True$',s,re.M)
        ok=bool(m and d.get('ok') and d.get("tick")==int(m[1]) and rc==0 and ("commit="+r.CORE+" data_fp="+r.FP) in s)
        log=[l.split(" |")[0] for l in s.splitlines() if l.startswith("[Seg3]") and any(p in l for p in ["借藥完成","R3 截止","E261 還藥完成","正式解散","首輪壓到底"])]
        rec=dict(tag=tag,start=start,sec=elapsed,exit=rc,finished=ok,tick=d.get("tick"),rs=m[2] if m else None,err=d.get('err'),ops=d.get("ops"),milestones=log,proofs=re.findall(r'^\[\w+\] D(\d+\+\d+) \(t=(\d+) n=\d+\) ★★★第.證 #(\d+)',s,re.M),logSHA256=hashlib.sha256(raw).hexdigest())
        print(tag,elapsed,rec["tick"],ok,rec['rs'],rec['err'],flush=True)
        (out/(tag+'.json')).write_text(json.dumps(rec,ensure_ascii=False))
        return rec
    with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:
        results=list(pool.map(test,sys.argv[4:] or ['9-0-0','9-3-0','12-3-0','12-3-1']))
    (out/'summary.json').write_text(json.dumps(dict(base=r.BASE,core=r.CORE,seed=503003,research=True,tape=False,build_sec=sec,results=results),ensure_ascii=False,indent=2)+"\n")
if __name__=='__main__':main()
