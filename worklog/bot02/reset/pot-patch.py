#!/usr/bin/env python3
"""Create a new isolated runner with optional last-leg T83/T84 pressure.
Usage in worklog/bot02/reset: python3 pot-patch.py runner.py r4  # or P14
R2_PLAN=press  python3 runner.py r6 GAME out1 56000000 --source SPRINT
R2_PLAN=defer  python3 runner.py r6 GAME out2 56000000 --source SPRINT
"""
from pathlib import Path
import sys
p=Path(__file__).with_name("relay-pot.py").read_text()
key='    if name=="CampaignMed.cs":'
assert p.count(key)==1
which=sys.argv[2]
if which=="r4":
    extra='''    if name=="CampaignSeaEastEnd.cs":
        k="                if (nextTarget >= 0)\\n"
        s=repl(s,k,"""
                if(nextTarget>=0&&ts.IsInTownIdle()){
                    string plan=Environment.GetEnvironmentVariable("R2_PLAN")??"press";
                    int cur=ts.CurrentTown;
                    bool Has(int p)=>allEnemy.Contains(p)&&(!skipUntil.TryGetValue(p,out int sr)||f16Rounds>=sr)&&Pct(ts.World,p,16)>=30;
                    if(plan=="defer"){
                        if(cur==84&&nextTarget==83&&Has(53))nextTarget=53;
                        if(cur==52&&Has(83))nextTarget=83;
                    }
                    if(plan=="press" && (cur==53||cur==52)){
                        foreach(int p0 in new[]{83,84}){
                            int left=Pct(ts.World,p0,16);
                            if(left==0||left>18||!ts.Rules.Town.IsFacilityOpen(cur,4)||ts.Rules.Schemes.FreePlayerSlot()<0)continue;
                            int k0=CampaignCaribbean.SendBadmouthAsHuamei(ts,16,p0,Math.Min(4,(left+2)/3),"先消回購");
                            if(k0>0) LogM($"[Pot-K8] {cur}->{p0} {left}pct x{k0}");
                        }
                    }
                }
"""+k)
'''
    p=p.replace(key,extra.replace('"""',"'''")+key)
elif which=="P14":
    line='        R6Open.Cash(ts,102,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));'
    assert p.count(line)==1
    p=p.replace(line,'''        MainCampaign.SeatOfficer(ts,14,19,"主計長");
        LogM($"[POT-ACC] P{ts.World.FlagshipCabinPersonIds[19]} acc={ts.Rules.Ability.GetPersonStat(14,4,0,0)}");
'''+line+'\n        MainCampaign.SeatOfficer(ts,22,19,"恢復主計長");')
else:
    sys.exit("expected r4 or P14")
with Path(sys.argv[1]).open("x") as dest:
    dest.write(p)
