#!/usr/bin/env python3
"""R5 cargo on R6 UI-only x2mix 56M: python3 cargo.py RESET_DIR R6_DIR GAME SOURCE OUT early hull joint"""
from pathlib import Path
import concurrent.futures,os,sys,hashlib,json,re,subprocess,time,datetime
reset,r6,game,source,out=[Path(x).resolve() for x in sys.argv[1:6]]
cases=sys.argv[6:]
assert len(set(cases))==len(cases) and all(k in ("early","hull","joint","base") for k in cases)
sys.path.insert(0,str(reset))
sys.argv=[sys.argv[0],str(r6)]
runner=(reset/"relay-x2-mix.py").read_text()
assert runner.count("sys.exit(ui.go())")==1
exec(compile(runner.replace("sys.exit(ui.go())",""),str(reset/"relay-x2-mix.py"),"exec"))
assert ui.CORE=="f65a9713691fa784f2ab7332ec59044dd190a08a" and ui.git(game,"rev-parse","HEAD").decode().strip()==ui.CORE and not ui.git(game,"status","--porcelain","--untracked-files=no")
def cargo(f,s):
    s=apply(f,s)
    if f=="CampaignNorthProof.cs":
        a=s.index("        // 3. 30 天等待期")
        b=s.index("        // 發現所有 F4",a)
        s=s[:a]+'''
        var r5=Environment.GetEnvironmentVariable("R5X");
        LogM($"[R5X] after E258 holds={ts.Bot.PlayerShips.Sum(s=>s.RoomTypes.Count(r=>r==10))} T8 free={EmptyPct(ts.World,8)}");
        if(r5 is "early" or "hull"){
            if(r5=="hull") EnsureCargoCapacityFor12MilitaryGoods(ts);
            ts.DepartManual(true,"借藥期間採購甲冑");
            sail.SailToPort(8,mode,23,"直抵奧斯陸");
            if(Pct(ts.World,8,3)==0 && EmptyPct(ts.World,8)>0)
                ts.SignContract(Math.Min(20,EmptyPct(ts.World,8)),"採購甲冑取得合約");
            if(Pct(ts.World,8,3)>0){
                MainCampaign.SellAllCargo(ts,"清艙備軍貨");
                BuyCommodityQty(ts,93,5,"倫敦候藥先購五甲冑");
                if(CountCargo(ts,93)<5 && EmptyPct(ts.World,8)>0){
                    CampaignMed.BuyAllEmptySharesCheapest(ts,8,80000);
                    BuyCommodityQty(ts,93,5-CountCargo(ts,93),"增持後購足甲冑");
                }
            }
            LogM($"[R5X] early #93={CountCargo(ts,93)} T8 share={Pct(ts.World,8,3)} since={ts.Day-e258Day}");
            ts.DepartManual(true,"返倫敦還藥");
        } else {
'''+s[a:b]+'''
        }
'''+s[b:]
        s=repl(s,'        MainCampaign.SellAllCargo(ts, "倫敦清艙準備載非洲軍貨");','        if(CountCargo(ts,93)==0) MainCampaign.SellAllCargo(ts, "倫敦清艙準備載非洲軍貨");')
        a=s.index("        // 哥本哈根(T9)：補買")
        b=s.index("        var leg148 =",a)
        s=s[:a]+'''
        if(r5=="joint" && CountCargo(ts,93)<5){
            ts.DepartManual(true,"北海地圖後先至奧斯陸");
            sail.SailToPort(8,mode,22,"取得甲冑");
            if(Pct(ts.World,8,3)==0 && EmptyPct(ts.World,8)>0)
                ts.SignContract(Math.Min(20,EmptyPct(ts.World,8)),"採購甲冑取得合約");
            if(Pct(ts.World,8,3)>0) BuyCommodityQty(ts,93,5-CountCargo(ts,93),"購足甲冑");
        }
        bool complete5=CountCargo(ts,93)>=5 && CountCargo(ts,90)>=5 && CountCargo(ts,91)>=2;
        LogM($"[R5X] before #148, full={complete5}, #93={CountCargo(ts,93)}");
        if(complete5){
            ts.DepartManual(true,"軍貨已滿直搜#148");
        }else{
'''+s[a:b]+'''
        }
'''+s[b:]
        s=repl(s,'        // 返程順靠奧斯陸(T8) 買 5 甲冑(#93)！','''        if(complete5){
            LogM($"[R5X] Sea #148 → T32, endurance={ts.Rules.Pier.SailableDays()}");
            return;
        }
        // 返程順靠奧斯陸(T8) 買 5 甲冑(#93)！''')
    if f=="CampaignAfricaIndia.cs":
        s=repl(s,'        ts.DepartManual(true, "滿載12箱軍貨離奧斯陸南下西非");','''        if(ts.Session.Pending.Screen!=ScreenId.OceanSceneView)ts.DepartManual(true, "滿載12箱軍貨離奧斯陸南下西非");
        else if(ts.Rules.Pier.SailableDays()<34){
            sail.SailToPort(8,mode,25,"奧斯陸補給");
            ts.DepartManual(true,"南下西非");
        }''')
    return s
ui.apply=cargo
out.mkdir(exist_ok=False,parents=True)
stage=out/"src";stage.mkdir()
ui.build(game,stage,source)
env=dict(os.environ,R6CASH="56000000",BASRA_REST="0",DOTNET_NOLOGO="1",DOTNET_CLI_TELEMETRY_OPTOUT="1")
started=time.monotonic()
with (out/"build.log").open("wb") as log:
    subprocess.run(["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"],cwd=stage,stdout=log,stderr=subprocess.STDOUT,env=env,timeout=120,check=True)
build=round(time.monotonic()-started,3)
def launch(v):
    log=out/(v+".log")
    tm=time.monotonic();start=datetime.datetime.now(datetime.timezone.utc).isoformat()
    with log.open("wb") as s:
        try:
            e=subprocess.run(["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(out/v),"--notape"],env=dict(env,R5X=v),cwd=stage,stdout=s,stderr=subprocess.STDOUT,timeout=578)
            rc=e.returncode
        except subprocess.TimeoutExpired:rc=124
    elapsed=round(time.monotonic()-tm,3)
    txt=log.read_text()
    tail=re.search(r"^\[FINISH\] tick=(\d+) rs=([a-f0-9]+) seven=True E54=True E56=True title=True$",txt,re.M)
    j=re.search(r"^RESULT_JSON:(.*)$",txt,re.M)
    data=json.loads(j[1]) if j else {}
    if data.get("err"):data["err"]=re.sub(r"in /.+?/(?=[^/ ]+.cs:line )","in ",data["err"])
    ok=bool(not rc and data.get("ok") and data["seed"]==503003 and tail and int(tail[1])==data["tick"] and ("commit="+ui.CORE+" data_fp=8f495a4803c97ec0fa1136b9") in txt)
    rows=[l.strip() for l in txt.splitlines() if any(k in l for k in ("[R5X]","★E261","F4 正式解散","★★★第","聖喬治軍貨交付完","F12 正式解散","F16 正式解散","抵聖喬治 T29"))]
    report=dict(variant=v,core=ui.CORE,sprint=ui.SOURCE,build_shared_sec=build,start=start,run_wall_sec=elapsed,exit=rc,finished=ok,finish=tail[0] if tail else None,result=data,checkpoints=rows,log_sha256=hashlib.sha256(log.read_bytes()).hexdigest())
    (out/(v+".json")).write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(v,elapsed,ok,data.get("day"),data.get("remTick"),flush=True)
with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:list(pool.map(launch,cases))
