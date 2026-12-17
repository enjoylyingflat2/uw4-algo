#!/usr/bin/env python3
"""R8 on W21, with T71's normal share purchased only on the post-E29 southbound transit."""
import hashlib
from pathlib import Path
p=Path(__file__).with_name("pier-autosail.py")
b=p.read_bytes()
if hashlib.sha256(b).hexdigest()!="4ea531bb59d6ed138c6b097d266eae9000a85f77d83d70ec789672c8679328a2":
    raise SystemExit("Require read-back R8 runner @7790c1ed")
s=b.decode()
extra = '''patch("CampaignCaribbeanPart2.cs",'        var legT69a = sail.SailToPort(69, mode, 40, "哈瓦那→伯南布哥(T69)");', """        var lateStart=ts.Tick;
        if(lateStart!=19883 || !ts.Session.EventRecordState(29).Completed ||
            !ts.Session.EventRecordState(102).Completed || !Held(ts,180))
            throw new InvalidOperationException($"R8 late: change refused before original E29 / E102 / south departure t19883; actual t={lateStart}");
        LogM("[R8 late] W21 prefix through E29/E102 preserved, now divert to T71");
        var lateLeg71=sail.SailToPort(71,mode,18,"R8 late 哈瓦那→卡恩內 T71");
        LogM($"[R8 late] reached T71 hand segment={lateLeg71.Ticks}");
        if(ts.Tick-lateStart>=1024)throw new InvalidOperationException("R8 late: extra port alone exhausted the stop-loss budget");
        ts.R8RequireContract(71);
        ts.DepartManual(true,"R8 late 卡恩內回原南行");
        var legT69a = sail.SailToPort(69, mode, 40, "哈瓦那→伯南布哥(T69)");
        LogM($"[R8 late] reached T69: second leg={legT69a.Ticks}t, total={ts.Tick-lateStart}t vs direct 742");
        if(ts.Tick-lateStart>=1072)
            throw new InvalidOperationException($"R8 late: true detour plus coupon used {ts.Tick-lateStart}t (>=1072); stopped before southern loop");
""")
'''
for old,new in (
    ("eacdee21367aa44ddabf701f3bf42abcbbffcad821f072197404edc704a62d36","86267d3a78d2637e341e1f89de68be9bec578d597e324fb79ee95cb05fe74574"),
    ("fcad1a32d2d896616e3edd7f1209d9a3bd083936b0202b242518f6d6beb103ff","e3be8f34e8c869c5a156f8632cf31d80640684769ee936d7c7340d92b47a0c47"),
    ("ts.Tick!=13188 || ts.Ops!=13147104","ts.Tick!=13174 || ts.Ops!=13147066"),
    ("ts.R8RequireContract(71);\n        LogM", 'LogM("[R8 late] T71 first visit unchanged, no transaction");\n        LogM'),
    ('BOT02_MODE="x2",R6CASH=', 'BOT02_MODE="x2",R3WIND_START="loan",R6CASH='),
    ("generated W11+R4 last-mile","generated W21 wind-after-loan"),
    ("e=dict(os.environ,",extra+"e=dict(os.environ,"),
):
    if s.count(old)!=1:
        raise SystemExit("R8 runner anchor mismatch: "+old)
    s=s.replace(old,new)
exec(compile(s,str(p),"exec"),{"__file__":str(p),"__name__":"__main__"})

