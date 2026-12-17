#!/usr/bin/env python3
"""Wind steering experiment. Build and run as for north.py; mode is starting gate and planner.
0=title,1=#151,2=F16 extinct,3=#152,4=#153,5=#179,6=#178,7=#4; 0=R5 shark46 alone, 1=A* price,2=steer,3=both.
Optional -d: bypass Hokkaido if endurance at least 25d. Existing R0 max cash and XP remain research-only, never submitted as B."""
import hashlib,sys,os,datetime,time,subprocess,json,re,concurrent.futures
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
import run as r


def mod(s):
    s=r.replace(s,'    private List<(int X, int Y)> SmoothPath',r'''
    private readonly string[] vm=(Environment.GetEnvironmentVariable("R3")??"0-3").Split('-');
    private bool Active(int mask) => ((vm[1][0]-'0')&mask)!=0 && (vm[0][0] switch {
        '0'=>true, '1'=>(W.Items[151].Flags&4)!=0, '2'=>W.Forces[16].CapitalTownId==98,
        '3'=>(W.Items[152].Flags&4)!=0, '4'=>(W.Items[153].Flags&4)!=0, '5'=>(W.Items[179].Flags&4)!=0, '6'=>(W.Items[178].Flags&4)!=0, '7'=>(W.Items[4].Flags&4)!=0, _=>false });
    // Optimal mean forward speed with zero lateral velocity under a fixed wind.
    // Enumerate two opposite tacks; crossing the direct bearing every frame is expensive.
    private (double v,int head) Mix(int h,int cur,int t, Ship ship,SailPower power,
            SeaConditions sea,int fatigue,bool eagle,bool devil){
        double best=FindBestSailAngle(ship,power,h,sea,fatigue,eagle,devil,false,0).BestSpeed;
        int chosen=h;
        const int N=8;
        Span<double> x=stackalloc double[2*N];
        Span<double> y=stackalloc double[2*N];
        for(int k=0;k<2*N;k++){
            int a=(1+k%N)*7;
            int dir=(h+(k<N?a:-a))&255;
            int raw=FindBestSailAngle(ship,power,dir,sea,fatigue,eagle,devil,false,0).BestSpeed;
            x[k]=raw*Math.Cos(a*Math.PI/128);
            y[k]=raw*Math.Sin(a*Math.PI/128);
        }
        for(int i=0;i<N;i++)for(int j=N;j<2*N;j++){
            double p=y[j]/(y[i]+y[j]);
            double v=p*x[i]+(1-p)*x[j];
            int plus=(h+(i+1)*7)&255, minus=(h-(j-N+1)*7)&255;
            int d1=Math.Abs(SignedAngle(plus-cur)), d2=Math.Abs(SignedAngle(minus-cur));
            int cand=(p<0.18?minus:p>0.82?plus:d1<=d2?plus:minus);
            double score=v-t*Math.Abs(SignedAngle(cand-cur));
            if(score>best){best=score;chosen=cand;}
        }
        return(best,chosen);
    }
    private List<(int X, int Y)> SmoothPath''')
    s=r.replace(s,'            speedCache[key] = pxpt;',r'''            if (Active(1)) pxpt=Math.Max(pxpt, Mix(h,h,0,ship,power,sea,fatigue,hasEagle,hasDevil).v/FineScale);
            speedCache[key] = pxpt;''')
    s=r.replace(s,'        bool openSea = Map.LevelAtPixel(pxNow, pyNow) >= 2 && wpDist > 110;',r'''        bool openSea = Map.LevelAtPixel(pxNow, pyNow) >= 2 && wpDist > 110;
        if(Active(2) && wpDist>70 && Map.LevelAtPixel(pxNow,pyNow)>=2){
            var mix=Mix(desiredH,curH,1,ship,power,sea,fatigue,hasEagle,hasDevil);
            if(mix.head!=desiredH && SimulateClear(fineX,fineY,curH,mix.head,maxTurn,ship,power,sea,fatigue,hasEagle,hasDevil,false,false,6))return(mix.head,false);
        }''')
    return s

def main():
    game,out,src=map(lambda x:Path(x).resolve(),sys.argv[1:4])
    if r.git(game,"rev-parse","HEAD").decode().strip()!=r.CORE or r.git(game,"status","--porcelain","--untracked-files=no"):raise SystemExit("Need pinned Core")
    out.mkdir(parents=True,exist_ok=False)
    for f,sha in r.BLOBS.items():
        b=(src/f).read_bytes()
        if hashlib.sha1(b"blob "+str(len(b)).encode()+b"\0"+b).hexdigest()!=sha:raise ValueError(f)
        txt=r.adapt(f,b.decode("utf-8"),"r0")
        if f=="SailingEngine.cs":txt=mod(txt)
        if f=="CampaignSeaEastEnd.cs":
            for old,new in [('int optDist = longRange ? 60 : 52;','int optDist = 46;'), ('int outerPull = longRange ? 70 : 62;','int outerPull = 65;'),('int outerDirect = longRange ? 82 : 72;','int outerDirect = 79;'),('int innerPush = longRange ? 50 : 44;','int innerPush = 37;'), ('int panicDist = longRange ? 40 : 35;','int panicDist = 31;')]:
                txt=r.replace(txt,old,new)
            txt=r.replace(txt,'        sail.SailToVillage(18, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 35, label: "大阪→北海道V18");','''        if(Environment.GetEnvironmentVariable("R3")!.EndsWith("-d") && ts.Rules.Pier.SailableDays()>=25)
            Console.WriteLine($"[DIRECT] Osaka→V22 endurance={ts.Rules.Pier.SailableDays()}");
        else sail.SailToVillage(18, mode, restIfAvailable: true, repairIfAvailable: true, maxDays: 35, label: "大阪→北海道V18");''')
            a=txt.index('        int shipCnt = ts.Bot.PlayerShips.Count();',txt.index('OpenDockCrewAlloc(), "旗艦40餘船0"'))
            b=txt.index('        ts.Submit(new ConfirmCrewAlloc(), "確認40/0水手");',a)
            txt=txt[:a]+"""
        int shipCnt = ts.Bot.PlayerShips.Count();
        var cv=ts.Session.Screen.CrewAlloc!;
        int retain=Math.Min(cv.Target,Math.Min(cv.Rows[0].Capacity,150));
        Console.WriteLine($"[KEEP] t={ts.Tick} total={cv.Target} cap={cv.Rows[0].Capacity} keep={retain}");
        for (int k=shipCnt-1;k>=0;k--) ts.Submit(new AdjustCrewAlloc(k,k==0?retain:0),"R5 keep sailors");
"""+txt[b:]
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
        log=[l.split(" |")[0] for l in s.splitlines() if l.startswith("[Seg3]") and any(p in l for p in ["正式解散","首輪壓到底"])]
        rec=dict(tag=tag,start=start,sec=elapsed,exit=rc,finished=ok,tick=d.get("tick"),rs=m[2] if m else None,err=d.get('err'),ops=d.get("ops"),milestones=log,proofs=re.findall(r'^\[\w+\] D(\d+\+\d+) \(t=(\d+) n=\d+\) ★★★第.證 #(\d+)',s,re.M),logSHA256=hashlib.sha256(raw).hexdigest())
        print(tag,elapsed,rec["tick"],ok,rec['rs'],rec['err'],flush=True)
        (out/(tag+'.json')).write_text(json.dumps(rec,ensure_ascii=False))
        return rec
    with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:
        results=list(pool.map(test,sys.argv[4:] or ['3-0','3-0-d','4-2','3-2-d']))
    (out/'summary.json').write_text(json.dumps(dict(base=r.BASE,core=r.CORE,seed=503003,research=True,tape=False,build_sec=sec,results=results),ensure_ascii=False,indent=2)+"\n")
if __name__=='__main__':main()
