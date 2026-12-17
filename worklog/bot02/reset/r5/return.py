#!/usr/bin/env python3
"""R5 visible.py args. Travel T37 -> T34 instead of waiting at T37 when only T34 remains and letters are in flight."""
from pathlib import Path
s=Path(__file__).with_name("visible.py").read_text()
key='exec(compile(s,"cargo.py","exec"))"""'
patch=r"""
ch('ui.build(game,stage,source)', '''
ui.build(game,stage,source)
f=stage/"CampaignAfricaIndia.cs"
t=f.read_text()
t=repl(t,"// 所有剩餘 F12 敵股皆", "bool sail35=false; // 所有剩餘 F12 敵股皆")
k='ts.RestAtInn("原地守港迎壞話解散F12");'
t=repl(t,k,r\'''if(ts.CurrentTown==37 && ts.World.Forces[12].CapitalTownId==34 && Pct(ts.World,34,12) is >0 and <=10
                      && AllF12Ports().Count==1 && ts.World.SchemeSlots.Any(i=>i.ForceA==3 && i.ForceB==12 && i.Kind==8 && i.TargetTownId==34)){
                         sail35=true;
                         break;
                    }
                    \'''+k)
k='LogM($"F12 第{f12Rounds}輪結算後狀態'
t=repl(t,k,r\'''if(sail35){
                LogM($"[R5X] T37→T34 邊走邊等餘{Pct(ts.World,34,12)}%");
                ts.DepartManual(true,"T34 壞話在途，順勢回索法拉");
                sail.SailToPort(34,mode,30,"索法拉等最後壞話");
            }
            \'''+k)
f.write_text(t)
''')
"""
assert s.count(key)==1
exec(compile(s.replace(key,patch+key),"visible.py","exec"))
