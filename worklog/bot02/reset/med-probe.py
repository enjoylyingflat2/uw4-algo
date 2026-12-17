#!/usr/bin/env python3
"""In worklog/bot02/reset: python3 med-probe.py runner.py {order|visible|visible-order}
R2_PLAN=defer DOTNET_GCHeapHardLimit=0x4A000000 python3 runner.py r6 GAME out 56000000 --source SPRINT
Only 'visible' and 'visible-order' use audit/VisibleSteering.cs and the extra #105 sale. 
Use R2_EARLY=1000000 for exact initial 13-sale control.
"""
from pathlib import Path
from hashlib import sha256
import subprocess, sys, tempfile
dest,variant=sys.argv[1:]
assert variant in ("order","visible","visible-order")
base=Path(__file__).resolve().parent
with tempfile.TemporaryDirectory() as root:
    tmp=Path(root)/"runner.py"
    subprocess.run([sys.executable,base/"pot-patch.py",str(tmp),"r4"],check=True)
    s=tmp.read_text()
if variant.endswith("order"):
    key="    return s\norigBuild=ui.build"
    assert s.count(key)==1
    s=s.replace(key,r"""        athens=s.index('        ts.DepartManual(true,"雅典直抵亞力山卓");')
        ist=s.index('        // 8. 伊斯坦堡(T22)：')
        join=s.index('        ts.VisitFacilityForEvent(3, "伊斯坦堡碼頭 E122 合圖 #156");')
        early=s[ist:join].replace("亞力山卓→伊斯坦堡","雅典→伊斯坦堡")
        late=s[athens:ist].replace("雅典直抵亞力山卓","伊斯坦堡直抵亞力山卓")
        s=s[:athens]+early+'        LogM($"[MED] before T25 #182={Held(ts,182)}");\n'+late+s[join:].replace("伊斯坦堡碼頭 E122","亞力山卓碼頭 E122").replace("伊斯坦堡 #182=","亞力山卓 #182=").replace("離伊斯坦堡海搜","離亞力山卓海搜")
"""+key)
if variant.startswith("visible"):
    assert sha256((base/"audit"/"VisibleSteering.cs").read_bytes()).hexdigest()=="e0b9a262dce46b9a71fb287bc6e24d6f6c6c968ce480347aac68fa8c3f77db69"
    key='    target=stage/"R6Open.cs"'
    assert s.count(key)==1
    s=s.replace(key,r"""    import shutil
    shutil.copyfile(Path(__file__).parent/"audit"/"VisibleSteering.cs",stage/"VisibleSteering.cs")
    t=stage/"TapeSession.cs"
    t.write_text(repl(t.read_text(),"        var r = Driver.Execute(op);","        op=VisibleSteering.Map(this,op);\n        var r = Driver.Execute(op);"))
    f=stage/"CampaignSeaEastEnd.cs"
    f.write_text(repl(f.read_text(),'        Console.WriteLine($"[FINISH]', '        VisibleSteering.Report();\n        Console.WriteLine($"[FINISH]'))
"""+key)
    old="        R6Open.Cash(ts,102,int.Parse(Environment.GetEnvironmentVariable(\"R6CASH\")!));\n''')\n"
    assert s.count(old)==1
    s=s.replace(old,r"""        bool CanBoost(int port) => new PlazaRules(ts.Rules).Shops(port).Any(shop => shop.CommodityId==106 || !ts.World.Towns[port].TrendSlots.Any(x=>x.CommodityId!=106 && ts.World.Commodities[x.CommodityId].CategoryId==ts.World.Commodities[shop.CommodityId].CategoryId));
        int refill=CanBoost(19)?19:25;
        LogM($"[POT] #102 unblocked T{refill}");
        if(refill==19) R6Open.Cash(ts,102,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));
''')
        s=repl(s,'        BuyAllEmptySharesCheapest(ts,25,0);','''        if(refill==25) {
            for(int d=0;d<3&&!CanBoost(25);d++) ts.RestAtInn("等廣場換貨");
            if(!CanBoost(25))throw new InvalidOperationException("無普通店舖");
            R6Open.Cash(ts,102,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));
        }
        BuyAllEmptySharesCheapest(ts,25,0);''')
""").replace('port!=(prize==105?47:19)','!(prize==105?port==47:port is 19 or 25)').replace('"1000000"','"1100000"')
if variant=="visible-order":
    key='        if(refill==19) R6Open.Cash(ts,102,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));'
    assert s.count(key)==1
    s=s.replace(key,key+'\n        if(refill!=19)throw new InvalidOperationException("T19 無法轉資");\n        ts.Reach(1,1000);\n        ts.VisitFacilityForEvent(4,"E268");\n        LogM($"[MED] T19 E268={ts.Session.EventRecordState(268).Completed}");')
with Path(dest).open("x") as f:
    f.write(s)
