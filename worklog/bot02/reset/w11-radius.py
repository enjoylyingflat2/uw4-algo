#!/usr/bin/env python3
"""503004 only: replace the fixed Havana outbound latitude with the actual docking circle plus one more tick."""
from pathlib import Path
import sys
assert sys.argv[4:]==["503004"] and not Path(sys.argv[3]).exists()
def adjust(stage):
    p=stage/"CampaignCaribbeanPart2.cs"
    s=p.read_text()
    key='        // 從哈瓦那港心 (10840,7452) 往北開出到 y <= 7375（確實在 40px 靠港半徑之外！）'
    mark='            if (pf.PosY <= 7375) break;'
    assert s.count(key)==1 and s.count(mark)==1
    s=s.replace(key,'''        var (hx,hy,hr)=sail.PortTarget(61);
        long? firstOutside=null;''')
    s=s.replace(mark,'''            var dxH=pf.PosX-hx; var dyH=pf.PosY-hy;
            if(dxH*dxH+dyH*dyH>hr*hr){
                if(firstOutside.HasValue && ts.Tick>firstOutside.Value){
                    Console.WriteLine($"[HAVA-OUT] start={firstOutside.Value} turn={ts.Tick} center=({hx},{hy}) r={hr} pos=({pf.PosX},{pf.PosY})");
                    break;
                }
                firstOutside??=ts.Tick;
            }else firstOutside=null;''')
    p.write_text(s)
p=Path(__file__).resolve().with_name("w11-seeds.py")
src=p.read_text()
k='    s=stage/"R2Options.cs"'
assert src.count(k)==1
src=src.replace(k,"    adjust(stage)\n"+k)
exec(compile(src,str(p),"exec"))
