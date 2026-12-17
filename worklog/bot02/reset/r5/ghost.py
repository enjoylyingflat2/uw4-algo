#!/usr/bin/env python3
"""Compare Havana combat variants on Sprint or F19 x0/x2; no tape, research only."""
import sys, pathlib, hashlib, json, re, os, time, subprocess, concurrent.futures
from pathlib import Path as P
sys.path.insert(0,str(P(__file__).resolve().parent.parent))
import run as r
game,source,out=[P(x).resolve() for x in sys.argv[1:4]]
variants=sys.argv[4:]
classic=all(v.startswith("r0") for v in variants)
assert variants and len(variants)==len(set(variants)) and all(v[:2] in (("r0",) if classic else ("x0","x2")) and v[2:] in ("base","helm","caps","both","light","heavy","keep","mix","join","pure") for v in variants)
if not classic:
    import combo as f19, r2
assert r.BASE=="1418fa6b842810bcf05d77ae959f0a05cdea835c"
assert r.git(game,"rev-parse","HEAD").decode().strip()==r.CORE and not r.git(game,"status","--porcelain","--untracked-files=no")
out.mkdir(parents=True,exist_ok=False)
stage=out/"src";stage.mkdir()
repl=r.replace
def patch(f,s):
    s=r.adapt(f,s,"r0")
    if not classic:
        s=f19.f19(f,r2.lime(f,s,"r2a"))
    if f=="CampaignCaribbeanPart2.cs":
        s=repl(s,'int wantBuy3 = 3;','int wantBuy3 = Environment.GetEnvironmentVariable("R5G") switch { "light"=>2, "heavy"=>4, _=>3 };')
        s=repl(s,'        var appointed = new List<int>();','''
        if (Environment.GetEnvironmentVariable("R5G") is "caps" or "both")
            capCandidates=capCandidates.OrderByDescending(p=>ts.Rules.Ability.GetPersonStat(p,6,0,0)).ToArray();
        Console.WriteLine($"[C5] cap={string.Join(",",capCandidates.Where(p=>ts.Rules.Deck.CompanionPool().Contains(p)).Select(p=>$"{p}:{ts.Rules.Ability.GetPersonStat(p,6,0,0)}"))}");
        var appointed = new List<int>();''')
        s=repl(s,'        double targetDist = hasCulverin ? 66.0 : 58.0;', '''
        bool steer5 = Environment.GetEnvironmentVariable("R5G") is "helm" or "both" or "light" or "heavy" or "keep" or "mix";
        double targetDist = steer5 ? 47 : hasCulverin ? 66.0 : 58.0;
        double previous5 = targetDist;''')
        s=repl(s,'                // 避免撞進哈瓦那南側古巴海岸（FineY > 7400）','''
                if(steer5) {
                    double ahead = dist + Math.Clamp((dist-previous5)*1.5,-9,9);
                    previous5=dist;
                    int turn = (int)Math.Clamp(64-1.15*(ahead-targetDist),36,93);
                    if(dist>85) turn=14;
                    if(dist<32) turn=107;
                    h=(bearing+around*turn)&255;
                }
                // 避免撞進哈瓦那南側古巴海岸（FineY > 7400）''')
    if f=="CampaignSeaEastEnd.cs":
        a=s.index('        int shipCnt = ts.Bot.PlayerShips.Count();',s.index('OpenDockCrewAlloc(), "旗艦40餘船0"'))
        b=s.index('        ts.Submit(new ConfirmCrewAlloc(), "確認40/0水手");',a)
        s=s[:a]+"""
        int shipCnt = ts.Bot.PlayerShips.Count();
        var cv5=ts.Session.Screen.CrewAlloc!;
        int retain5=Environment.GetEnvironmentVariable("R5G") is "mix" or "keep" or "join" or "pure" ? 150 : 40;
        retain5=Math.Min(cv5.Target,Math.Min(cv5.Rows[0].Capacity,retain5));
        Console.WriteLine($"[KEEP5] t={ts.Tick} total={cv5.Target} cap={cv5.Rows[0].Capacity} keep={retain5}");
        for (int k=shipCnt-1;k>=0;k--) ts.Submit(new AdjustCrewAlloc(k,k==0?retain5:0),"R5 keep sailors");
"""+s[b:]
        s=repl(s,'int optDist = longRange ? 60 : 52;', 'bool orbit5 = Environment.GetEnvironmentVariable("R5G") is "mix" or "join"; int optDist = orbit5?46:longRange ? 60 : 52;')
        s=repl(s,'int outerPull = longRange ? 70 : 62;', 'int outerPull = orbit5?65:longRange?70:62;')
        s=repl(s,'int outerDirect = longRange ? 82 : 72;', 'int outerDirect = orbit5?79:longRange?82:72;')
        s=repl(s,'int innerPush = longRange ? 50 : 44;', 'int innerPush = orbit5?37:longRange?50:44;')
        s=repl(s,'int panicDist = longRange ? 40 : 35;', 'int panicDist = orbit5?31:longRange?40:35;')
    if "RngState" in s:raise ValueError(f)
    return s
for f,blob in r.BLOBS.items():
    b=(source/f).read_bytes()
    assert hashlib.sha1(b"blob "+str(len(b)).encode()+b"\0"+b).hexdigest()==blob, f
    (stage/f).write_text(patch(f,b.decode()),encoding="utf-8")
env=dict(os.environ,DOTNET_NOLOGO="1",DOTNET_CLI_TELEMETRY_OPTOUT="1")
t=time.monotonic()
with (out/"build.log").open("wb") as s:
    subprocess.run(["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"],env=env,cwd=stage,stdout=s,stderr=subprocess.STDOUT,check=True,timeout=120)
build=round(time.monotonic()-t,3)
def launch(v):
    log=out/(v+".log")
    start=r.now();tm=time.monotonic()
    with log.open("wb") as s:
        try:
            e=subprocess.run(["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(out/v),"--notape"],env=dict(env,R5G=v[2:],BOT02_MODE=v[:2],BOT02_INN="10"),cwd=stage,stdout=s,stderr=subprocess.STDOUT,timeout=585)
            rc=e.returncode
        except subprocess.TimeoutExpired:
            rc=124
    elapsed=round(time.monotonic()-tm,3)
    txt=log.read_text()
    tail=re.search(r"^\[FINISH\] tick=(\d+) rs=([a-f0-9]+) seven=True E54=True E56=True title=True$",txt,re.M)
    j=re.search(r"^RESULT_JSON:(.*)$",txt,re.M)
    data=json.loads(j[1]) if j else {}
    if data.get("err"):data["err"]=re.sub(r"in /.+?/(?=[^/ ]+.cs:line )","in ",data["err"])
    ok=bool(not rc and data.get("ok") and data["seed"]==503003 and tail and int(tail[1])==data["tick"] and ("commit="+r.CORE+" data_fp="+r.FP) in txt)
    rows=[l.strip() for l in txt.splitlines() if any(k in l for k in ("[C5]","[KEEP5]","E127=True E298=True","艦編組完成","幽靈船 E34","幽靈船擊沉！E29","★★★第二證 #","F16 正式解散","E105 觸發","和平獵鯊擊沉"))]
    report=dict(variant=v,core=r.CORE,sprint=r.BASE,build_shared_sec=build,start=start,run_wall_sec=elapsed,exit=rc,finished=ok,finish=tail[0] if tail else None,result=data,checkpoints=rows,log_sha256=hashlib.sha256(log.read_bytes()).hexdigest())
    (out/(v+".json")).write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(v,elapsed,ok,data.get("day"),data.get("remTick"),flush=True)
with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:list(pool.map(launch,variants))
