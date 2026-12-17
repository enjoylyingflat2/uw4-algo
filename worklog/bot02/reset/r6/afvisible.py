#!/usr/bin/env python3
"""R6.10: heading quantized to player inputs, T29/T32 reinforcement & #51. Optional noncombat transit."""
from pathlib import Path
import hashlib, os, preaf
base=preaf.base
orig=base.apply
oldBuild=base.build
def apply(name,s):
    direct=os.getenv("R610_DIRECT")=="1"
    s=preaf.old(name,s) if direct else orig(name,s)
    if name=="TapeSession.cs":
        key="        var r = Driver.Execute(op);"
        s=base.replace(s,key,'        op = VisibleSteering.Map(this, op);\n'+key)
    if name=="CampaignRound2.cs":
        key='        Console.WriteLine("RESULT_JSON:"'
        s=base.replace(s,key,'        VisibleSteering.Report();\n'+key)
    if name=="CampaignMed.cs":
        if not direct:
            key='        Cover12(5);'
            s=base.replace(s,key,"""
        void TopUp(){
            for(int d=0;d<=5 && ts.World.Forces[12].CapitalTownId!=98;d++){
                bool eligible=ts.Rules.Schemes.PlanTowns(12,ts.CurrentTown).Any(p=>Pct(ts.World,p,12)>0 && Pct(ts.World,p,12)<=22 &&
                    ts.World.SchemeSlots.Count(x=>x.Kind==8&&x.ForceA==3&&x.ForceB==12&&x.TargetTownId==p)<Math.Clamp((Pct(ts.World,p,12)+3)/4+1,1,4));
                if(!eligible || !ts.Rules.Town.IsFacilityOpen(ts.CurrentTown,4))break;
                uint t=ts.Tick;
                Cover12(5);
                if(t!=ts.Tick)break;
                if(d<5)ts.RestAtInn("等東非最後殘股寄信窗口");
            }
        }
        TopUp();
        for(int a=0;a<1024 && (ts.World.Items[51].Flags&3)==0;a++)ts.TreatTavern("開銀盔消息");
""")
            s=base.replace(s,'        Cover12(4);','        TopUp();')
        else:
            a=s.index('        if (ts.Rules.Pier.SailableDays() < 40)')
            b=s.index('        var legV9 =',a)
            s=s[:a]+"""
        ts.SupplyAtPier("卡利亥特補滿直航");
        ts.DepartManual(true,"直越好望角不附帶東非操作");
"""+s[b:]
            s=s.replace('label: "開普敦→卡里比布V9"','label: "T42→卡里比布V9"')
            s=s.replace('maxDays: 30, label: "T42→卡里比布V9"','maxDays: 41, label: "T42→卡里比布V9"')
    return s
def build(game,stage,src):
    oldBuild(game,stage,src)
    srcPath=Path(os.getenv("R610_STEER") or Path(__file__).resolve().parents[1]/"audit"/"VisibleSteering.cs")
    b=srcPath.read_bytes()
    if hashlib.sha256(b).hexdigest()!="e0b9a262dce46b9a71fb287bc6e24d6f6c6c968ce480347aac68fa8c3f77db69":raise ValueError("expected VisibleSteering.cs from 6a1d93e")
    (stage/"VisibleSteering.cs").write_bytes(b)
base.apply=apply
base.build=build
if __name__=="__main__":raise SystemExit(base.go())
