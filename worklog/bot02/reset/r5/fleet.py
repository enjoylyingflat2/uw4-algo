#!/usr/bin/env python3
"""Test full-fleet X2mix travel across all oceans by ordinary helm/sail inputs."""
from pathlib import Path
src=Path(__file__).with_name("ghost.py").read_text()
def put(old,new):
    global src
    if src.count(old)!=1: raise ValueError(old)
    src=src.replace(old,new)
put('v[2:] in ("base",','v[2:] in ("lateTrim","lateMax","lateFour","trim","max","four","base",')
put('R5G=v[2:]','R5G="mix",R5M=v[2:]')
put('    if "RngState" in s:raise ValueError(f)','''    if f=="SailingEngine.cs":
        s=repl(s,'        int reqGain = steps <= 2 ? Math.Min(minGain, 6) : minGain;',"""
        int reqGain = steps <= 2 ? Math.Min(minGain, 6) : minGain;
        if (tag=="調帆" && Speed5 is "trim" or "max") reqGain=0;
""")
        s=repl(s,'                if (spd > bestSpd + 2 ||','                if (spd > bestSpd + (Speed5=="max" ? 0 : 2) ||')
        s=repl(s,'    public int ExactRawSpeed(', '    static readonly string? State5 = Environment.GetEnvironmentVariable("R5M"); string? Speed5 => State5 switch { "lateTrim" => (W.Items[21].Flags & 3)!=0?"trim":null, "lateMax" => (W.Items[21].Flags & 3)!=0?"max":null, "lateFour" => (W.Items[21].Flags & 3)!=0?"four":null, _=>State5 };\\n    public int ExactRawSpeed(')
        s=repl(s,'            double score = spd * cosProj - turnPenalty;',"""
            double score = spd * cosProj - turnPenalty;
            if(Speed5=="four"){
                double along=0;
                int h=curH;
                for(int j=0;j<4;j++){
                    h=(h+Math.Clamp(SignedAngle(candH-h),-maxTurn,maxTurn))&255;
                    var (_,fv)=FindBestSailAngle(ship,power,h,sea,fatigue,hasEagle,hasDevil,allowDeadzone,0);
                    along+=fv*Math.Cos(SignedAngle(h-desiredH)*Math.PI/128);
                }
                score=0.6*score+0.1*along;
            }""")
        s=repl(s,'        if (foundClearFull) return (bestCmd, false);',"""
        if (foundClearFull) return (bestCmd, false);
        if(openSea && Speed5=="max")
            foreach(int off in candidates){
                int ch=(desiredH+off)&255;
                if(SimulateClear(fineX,fineY,curH,ch,maxTurn,ship,power,sea,fatigue,hasEagle,hasDevil,allowDeadzone,false,3)) return(ch,false);
            }
""")
    if "RngState" in s:raise ValueError(f)''')
put('("[C5]","[KEEP5]",','("抵塞爾維亞","pushes=10","fleet 29/70","E295=True","大鷲像確認","抵聖喬治(","抵休達","★★★第","[C5]","[KEEP5]",')
exec(compile(src,"ghost.py","exec"))
