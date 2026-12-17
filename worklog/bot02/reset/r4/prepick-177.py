from pathlib import Path
import hashlib, shutil, sys
from_path,out = map(Path,sys.argv[1:3])
pins = {
    "MainCampaign.cs":"d58525691b808ab0aa57464c1195dd42b9def2806294c49bffd9b8b70e1b4ebd",
    "CampaignAfricaIndia.cs":"b0ae19208d84a5bc36ee61133c85333bb174a85db49021c35fbd6f8b4c7aaefa",
}
for f,h in pins.items():
    if hashlib.sha256((from_path/f).read_bytes()).hexdigest()!=h:
        raise ValueError("Not the measured W9 source: "+f)
out.mkdir(parents=True,exist_ok=False)
for f in [*from_path.glob("*.cs"),*from_path.glob("*.csproj")]: shutil.copy(f,out/f.name)
def replace(path,a,b):
 f=out/path
 s=f.read_text(encoding="utf-8")
 assert s.count(a)==1,(path,a)
 f.write_text(s.replace(a,b),encoding="utf-8")
key='        LogM($"★分段 1A 完成！(舊線 D98+17 金 92,873)");'
replace('MainCampaign.cs',key,
'''        int rival = ts.World.Forces.Take(24).Where((f,i)=>i!=3 && f.CapitalTownId!=98).Max(f=>f.SeaAreaInfluence[3]);
        ts.Reach(3,rival+80);
        ts.VisitFacilityForEvent(4, "R4 T42 初訪 E116 #177");
        if (!Held(ts,177)) throw new Exception("R4 first Calicut E116#177 missing");
        LogM($"[R4 IN] E116 #177 at first Calicut INR={ts.World.Forces[3].SeaAreaInfluence[3]}, rival={rival}, tick={ts.Tick}");
'''+key)
f=out/'CampaignAfricaIndia.cs'
s=f.read_text(encoding="utf-8")
a=s.index('        // 離波斯灣一律保持 rel13=0')
b=s.index('        if (!Held(ts, 158))',a)
s=s[:a]+'''        // First Calicut already got #177. E117 can trigger in any Indian Ocean inn.
        if (ts.CurrentTown!=38 || !Held(ts,177) || !Held(ts,184))
            throw new InvalidOperationException("R4 E117 at Basra needs T38 and #177+#184");
        ts.VisitFacilityForEvent(8, "R4 巴斯拉旅館 E117 (#158)");
'''+s[b:]
s=s.replace('★卡利亥特 E116/E117 完成！取得 #158 印度洋地圖！','[R4 IN] ★在巴斯拉完成 E117，合成 #158 印度洋地圖！',1)
s=s.replace('ts.DepartManual(true, "離卡利亥特海搜印度洋第五證 #151");','''for(int j=0;j<int.Parse(Environment.GetEnvironmentVariable("BASRA_REST")??"0");j++)
            ts.RestAtInn("避開灣口海戰");
        ts.DepartManual(true, "R4 離巴斯拉直接海搜印度洋第五證 #151");''',1)
f.write_text(s,encoding="utf-8")
