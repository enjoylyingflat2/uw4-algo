#!/usr/bin/env python3
"""R5 research, no tapes. Call with path to reset/run.py, clean pinned game, pinned Sprint folder and new output folder, then one or more variant names."""
import sys,pathlib,runpy,json,os,subprocess,time,hashlib,datetime,re,concurrent.futures
P=pathlib.Path
runner,game,source,out=[P(x).resolve() for x in sys.argv[1:5]]
variants=sys.argv[5:] or ["base","auto","plain"]
r=runpy.run_path(str(runner))
assert len(set(variants))==len(variants) and all(x in ["base","auto","plain","combat","all","north","shark","ghost","noextra","one","autoLate","autoEarly"] for x in variants)
assert r["BASE"]=="1418fa6b842810bcf05d77ae959f0a05cdea835c"
assert r["git"](game,"rev-parse","HEAD").decode().strip()==r["CORE"] and not r["git"](game,"status","--porcelain","--untracked-files=no")
out.mkdir(parents=True,exist_ok=False)
stage=out/"src";stage.mkdir()
repl=r["replace"]
def patch(f,s):
    s=r["adapt"](f,s,"r0")
    if f=="TapeSession.cs":
        fields=r'''
    public static readonly string V5=Environment.GetEnvironmentVariable("R5") ?? "base";
    public bool AutoCut => V5 is "auto" or "plain" or "all" or "one" or "noextra" || (V5=="autoLate" && Day>=800) || (V5=="autoEarly" && Day<800);
    public int Rounds5(int deficit, bool drink) {
        int cost=World.Towns[CurrentTown].EconomyDev / 5 + 500;
        int low=cost/(drink?20:50);
        return Math.Max(1,(deficit+low-1)/low);
    }
    public void Drink5() {
        uint prior=Tick; Submit(new SelectTavernMenu(1),"R5 pre-recruit drink"); ClearDialogs();
        if (Session.Pending.Kind==PendingKind.YesNo) {Answer(true,"R5 drink");ClearDialogs();}
        if (Tick!=prior||Session.Pending.Screen!=ScreenId.TavernMenu) throw new Exception("R5 drink screen/time");
    }
    int q5=-1,c5=-1,target5=-1;uint hire5;string site5="";
    void Observe5(TrialOp op,uint prior) {
        if (op.Action is SelectTavernMenu t) q5=t.Index;
        if (q5==2 && op.Action is SelectTavernMenu) {
            c5=Bot.PlayerShips.Sum(s=>s.SailorCount);target5=-1;hire5=prior;
            site5=Site5; Site5="other";
        }
        if(q5>=0 && Tick!=prior) Console.WriteLine($"[TAV5] menu={q5} t={prior} dt={Tick-prior}");
        if(q5==2 && Session.Pending.Kind==PendingKind.CrewAlloc && target5<0) target5=Session.Screen.CrewAlloc!.Target;
        if(q5==2 && (Session.Pending.Screen==ScreenId.TavernMenu && Session.Pending.Kind==PendingKind.Menu)) {
            int done=Bot.PlayerShips.Sum(s=>s.SailorCount);
            Console.WriteLine($"[CREW5] {site5} t={hire5} town={CurrentTown} shadow={Rules.Tavern.LastRecruited} before={c5} available={target5} kept={done} dt={Tick-hire5}");
        }
        if ((Session.Pending.Screen==ScreenId.TavernMenu && Session.Pending.Kind==PendingKind.Menu) || op.Action is LeaveFacility || (Session.Pending.Screen==ScreenId.TownSceneView && Session.Pending.Kind==PendingKind.Action)) q5=-1;
    }
    public string Site5="other";
'''
        s=repl(s,'    public TapeRecord Exec(TrialOp op, bool? signOverride = null)',fields+'\n    public TapeRecord Exec(TrialOp op, bool? signOverride = null)')
        s=repl(s,'        var r = Driver.Execute(op);','        uint prior5=Tick;\n        var r = Driver.Execute(op);\n        if(q5>=0||op.Action is SelectTavernMenu) Observe5(op,prior5);')
        assert s.count('Submit(new SelectTavernMenu(2), "募水手補最低需求");')==2
        for site in ['depart','supply']:
            s=s.replace('Submit(new SelectTavernMenu(2), "募水手補最低需求");',f'''Site5="{site}";
                    bool drink5=AutoCut && V5!="plain";
                    int count5=Rounds5(totalReq + (V5=="noextra" ? 4 : 12) - totalCur,drink5);
                    if(drink5) Drink5();
                    Submit(new SelectTavernMenu(2), "R5 automatic");''',1)
        s=s.replace('bool cont = d < 4 &&','bool cont = AutoCut ? d < Math.Min(4,V5=="one"?1:count5) : d < 4 &&')
    elif f=="CampaignCaribbeanPart2.cs":
        s=repl(s,"        int initSum = ts.Bot.PlayerShips.Sum(s => s.SailorCount);","        int initSum = ts.Bot.PlayerShips.Sum(s => s.SailorCount);\n        int rounds5=ts.Rounds5(targetTotal-initSum,true);")
        s=repl(s,'ts.Submit(new SelectTavernMenu(2),', 'ts.Site5="ghost"; ts.Submit(new SelectTavernMenu(2),')
        s=repl(s,"bool cont = day == 0 || curTotal < targetTotal;",'bool cont = TapeSession.V5 is "combat" or "all" or "ghost" ? day < rounds5 : day == 0 || curTotal < targetTotal;')
    elif f=="CampaignNorthProof.cs":
        s=repl(s,'ts.Submit(new SelectTavernMenu(2),','ts.Site5="north"; bool cut5=TapeSession.V5 is "north" or "all"; if(cut5) ts.Drink5(); ts.Submit(new SelectTavernMenu(2),')
        s=repl(s,"bool cont = day == 0 || (initSum +","bool cont = cut5 ? day < ts.Rounds5(minNeed-initSum,true) : day == 0 || (initSum +")
    elif f=="CampaignSeaEastEnd.cs":
        s=repl(s,'ts.Submit(new SelectTavernMenu(2),','ts.Site5="shark"; ts.Submit(new SelectTavernMenu(2),')
        s=repl(s,"bool cont = day == 0 || (initCrew +",'bool cont = TapeSession.V5 is "combat" or "all" or "shark" ? day < ts.Rounds5(260-initCrew,true) : day == 0 || (initCrew +')
    return s
for f,blob in r["BLOBS"].items():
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
    start=r["now"]();tm=time.monotonic()
    with log.open("wb") as s:
        e=subprocess.run(["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(out/v),"--notape"],env=dict(env,R5=v),cwd=stage,stdout=s,stderr=subprocess.STDOUT,timeout=585)
    elapsed=round(time.monotonic()-tm,3)
    txt=log.read_text()
    tail=re.search(r"^\[FINISH\] tick=(\d+) rs=([a-f0-9]+) seven=True E54=True E56=True title=True$",txt,re.M)
    j=re.search(r"^RESULT_JSON:(.*)$",txt,re.M)
    data=json.loads(j[1]) if j else {}
    ok=bool(not e.returncode and data.get("ok") and tail and int(tail[1])==data["tick"] and ("commit="+r["CORE"]+" data_fp="+r["FP"]) in txt)
    crew=re.findall(r"^\[CREW5\] (.*)$",txt,re.M)
    tav={i:sum(map(int,re.findall(r"^\[TAV5\] menu="+str(i)+r" t=\d+ dt=(\d+)",txt,re.M))) for i in range(5)}
    report=dict(variant=v,core=r["CORE"],sprint=r["BASE"],build_shared_sec=build,start=start,run_wall_sec=elapsed,exit=e.returncode,finished=ok,finish=tail[0] if tail else None,result=data,crew_rows=crew,tavern_ticks=tav,log_sha256=hashlib.sha256(log.read_bytes()).hexdigest())
    (out/(v+".json")).write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(v,elapsed,ok,data.get("day"),data.get("remTick"),tav,len(crew),flush=True)
with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:list(pool.map(launch,variants))
