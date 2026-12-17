#!/usr/bin/env python3
"""R5 pair the last F16 letters with fitting at T47; collect fin and E112 at T84."""
from pathlib import Path
import hashlib,subprocess,sys,json,time,os,re
from end import finishSea
def rewrite(s,k,v):
    if s.count(k)!=1:raise ValueError(k)
    return s.replace(k,v)
def overlap(s):
    s=rewrite(s,"        int dockedEscortShipId = -1;",'''        bool pendingF16Handoff = false;
        int dockedEscortShipId = -1;''')
    s=rewrite(s,'                        ts.RestAtInn("原地迎壞話徹底解散F16");','''                        var remainingF16=AllF16Ports();
                        if(remainingF16.Count>0 && remainingF16.All(p=> CanBadmouthFromHere(p) &&
                           ts.World.SchemeSlots.Count(i=>i.ForceA==3&&i.ForceB==16&&i.Kind==8&&i.TargetTownId==p)*2>=Pct(ts.World,p,16)) &&
                           ts.World.Forces[3].SeaAreaInfluence[4]>=1100 && !Held(ts,178)){
                            pendingF16Handoff=true;
                            break;
                        }
                        ts.RestAtInn("原地迎壞話徹底解散F16");''')
    s=rewrite(s,'                LogM($"F16 第{f16Rounds}輪結算','''                if(pendingF16Handoff){
                    LogM($"[R5END] F16 pending K8, leave to outfit while in flight: {string.Join(',', AllF16Ports().Select(p=>$"T{p}:{Pct(ts.World,p,16)}"))}");
                    break;
                }
                LogM($"F16 第{f16Rounds}輪結算''')
    s=rewrite(s,'            if (ts.World.Forces[16].CapitalTownId != 98)\n                throw new InvalidOperationException($"F16 尚未解散！','            if (ts.World.Forces[16].CapitalTownId != 98 && !pendingF16Handoff)\n                throw new InvalidOperationException($"F16 尚未解散！')
    s=rewrite(s,'            LogM("★★★庫恩商會 F16 正式解散！！★★★");','            if(!pendingF16Handoff) LogM("★★★庫恩商會 F16 正式解散！！★★★");')
    s=rewrite(s,'        if (!ts.Session.EventRecordState(112).Completed)\n        {','        if (!ts.Session.EventRecordState(112).Completed && !pendingF16Handoff)\n        {')
    s=rewrite(s,'            if (!ts.Session.EventRecordState(264).Completed)\n                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");','''            if(pendingF16Handoff){
                if(ts.World.Forces[16].CapitalTownId!=98 || !ts.Session.EventRecordState(112).Completed)
                    throw new InvalidOperationException($"F16/E112 after 84: cap={ts.World.Forces[16].CapitalTownId}, E112={ts.Session.EventRecordState(112).Completed}, rem={string.Join(',',AllF16Ports().Select(p=>$\"T{p}:{Pct(ts.World,p,16)}\"))}");
                LogM("★★★庫恩商會 F16 正式解散！！★★★ (E112 at hunt landfall)");
            }
            if (!ts.Session.EventRecordState(264).Completed)
                ts.VisitFacilityForEvent(5, "麻六甲公會 E264 (交魚翅+50k)");''')
    s=rewrite(s,'            ts.DepartManual(true,"載魚翅直接回麻六甲");','''            if(ts.World.Forces[16].CapitalTownId==98 && !ts.Session.EventRecordState(112).Completed){
                ts.VisitFacilityForEvent(3,"泗水補齊 E112");
                Console.WriteLine($"[R5END] T84 E112={ts.Session.EventRecordState(112).Completed} D{ts.Day}+{ts.RemTick}");
            }
            ts.DepartManual(true,"載魚翅直接回麻六甲");''')
    return s
if __name__=="__main__":
    source,game,out=map(lambda x: Path(x).resolve(),sys.argv[1:4])
    variant=sys.argv[4]
    assert variant in ("hunt","overlap")
    assert subprocess.check_output(["git","-C",str(game),"rev-parse","HEAD"],text=True).strip()=="f65a9713691fa784f2ab7332ec59044dd190a08a"
    out.mkdir()
    files=sorted([*source.glob("*.cs"),*source.glob("*.csproj")])
    assert len(files)==15 and any(f.name=="R6Open.cs" for f in files)
    pins={f.name:hashlib.sha256(f.read_bytes()).hexdigest() for f in files}
    for f in files:
        s=f.read_text()
        if f.name=="CampaignSeaEastEnd.cs":
            s=finishSea(s,rewrite)
            if variant=="overlap":s=overlap(s)
        (out/f.name).write_text(s)
    env=dict(os.environ,R3WEST_CROSS="1",R3WEST_CARGO="1",R3WEST_E29="3",R3WEST_INN="0",BASRA_REST="1",BOT02_MODE="x2",R5G="mix",R5X="joint",R5CAP="joint99",R4="early",R6CASH="56000000",DOTNET_GCHeapHardLimit="68000000",DOTNET_GCConserveMemory="6")
    start=time.monotonic()
    with (out/"build.log").open("wb") as fd:
        subprocess.run(["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"],cwd=out,stdout=fd,stderr=subprocess.STDOUT,timeout=120,check=True,env=env)
    bs=round(time.monotonic()-start,3)
    st=time.monotonic()
    status=None
    with (out/"run.log").open("wb") as fd:
        try:
            status=subprocess.run(["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(out),"--notape"],cwd=out,env=env,stdout=fd,stderr=subprocess.STDOUT,timeout=578).returncode
        except subprocess.TimeoutExpired:status=124
    runtime=round(time.monotonic()-st,3)
    t=(out/"run.log").read_text()
    j=re.search(r"^RESULT_JSON:(.*)$",t,re.M)
    result=json.loads(j[1]) if j else {}
    if result.get("err"):result["err"]=re.sub(r"in /.+?/(?=[^/ ]+.cs:line )","in ",result["err"])
    finish=re.search(r"^\[FINISH\] tick=(\d+) rs=([a-f0-9]+) seven=True E54=True E56=True title=True$",t,re.M)
    report=dict(variant=variant,build_shared_sec=bs,run_wall_sec=runtime,source_sha256=pins,exit=status,result=result,finish=finish[0] if finish else None,finished=bool(finish and not status and result.get("ok")),checkpoints=[l.split("|")[0].strip() for l in t.splitlines() if any(q in l for q in ("[R5END]","第七證 #153","第六證 #152","第五證 #151","E113 完成","E263 完成","E112=True","F16 正式解散","[VISIBLE-STEER-SUMMARY]"))],run_sha256=hashlib.sha256((out/"run.log").read_bytes()).hexdigest())
    (out/"report.json").write_text(json.dumps(report,ensure_ascii=False,indent=2)+"\n")
    print(runtime,status,report["finish"],result.get("day"),result.get("remTick"),flush=True)
