#!/usr/bin/env python3
"""W23 paired with W22. After #174 and active F4 war, reach Bristol while the verified early 1% still exists; then clear London, not the other way round. Maintains the title prefix, normal UI and W21 wind routing."""
from pathlib import Path
import runpy,sys
lab=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(lab))
windfile=Path(__file__).with_name('wind-after-loan.py')
wt=windfile.read_text().split('# The parent reads original bytes')[0]
env={'__file__':str(windfile)}
exec(compile(wt,str(windfile),'exec'),env)
wind=env['change']

def rep(s,a,b):
    if s.count(a)!=1:raise ValueError(a)
    return s.replace(a,b)

def change(name,s):
    if name=='SailingEngine.cs':return wind(s)
    if name=='CampaignNorthLime.cs':
        k='        ts.DepartManual(true,"R3借出後直航新大陸");'
        s=rep(s,k,'''        uint w22start=ts.Tick;
        ts.DepartManual(true,"W22 借藥後先往布利斯特");
        var w22B=sail.SailToPort(1,mode,28,"W22 和平先訪布利斯特",maxRetreats:3);
        if(!w22B.AbortedByBlockade && ts.CurrentTown==1 && ts.IsInTownIdle()){
            LogM($"[W22] T1 first own={Pct(ts.World,1,3)} enemy={Pct(ts.World,1,4)} blank={EmptyPct(ts.World,1)} sail={w22B.Ticks}");
            bool facility=ts.Rules.Town.IsFacilityOpen(1,6)||ts.Rules.Town.IsFacilityOpen(1,7);
            if(facility && Pct(ts.World,1,3)==0 && EmptyPct(ts.World,1)==0 && ts.Rules.Town.IsFacilityOpen(1,4)){
                for(int k22=0;k22<2 && !ts.Rules.Schemes.RegionRivals(1).Contains(4);k22++)
                    ts.DrinkInTavern("W22 正常認識克利福德");
                if(ts.Rules.Deck.CheckPlace(3,19).Ok && ts.Rules.Schemes.RegionRivals(1).Contains(4)){
                    int sent22=0;
                    uint started=ts.Tick;
                    CampaignCaribbean.WithHuameiAsStaff(ts,()=>{
                        while(ts.Tick-started<13*48 && EmptyPct(ts.World,1)==0 && Pct(ts.World,1,3)==0){
                            if(sent22<2 && CampaignCaribbean.CanPlanToday(ts,1) && ts.Rules.Schemes.FreePlayerSlot()>=0){
                                int n22=ts.SendTavernBadmouth(4,1,1,"W22 和平開布利斯特缺口");
                                LogM($"[W22] T1 attempted K8 n={n22} day={ts.Day}");
                                if(n22>0) { sent22+=n22; continue; }
                            }
                            if(sent22==0 && ts.Tick-started>=3*48) break;
                            ts.RestAtInn("W22 等已發信到達或三天內可發");
                        }
                    });
                    CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                    LogM($"[W22] first sent={sent22} wait={ts.Tick-started} empty={EmptyPct(ts.World,1)}");
                }
            }
            if(facility && Pct(ts.World,1,3)==0 && EmptyPct(ts.World,1)>0)
                ts.SignContract(1,"W22 布利斯特和平持股");
            LogM($"[W22] T1 leave own={Pct(ts.World,1,3)} enemy={Pct(ts.World,1,4)} elapsed={ts.Tick-w22start}");
        }
        if(ts.IsInTownIdle())ts.DepartManual(true,"W22 借藥後續航新大陸");''')
    if name=='CampaignNorthProof.cs':
        z='        // 5. 先壓倫敦 T0 到保底'
        if s.count(z)!=1:raise ValueError(z)
        i=s.index(z)
        s=s[:i]+'''        bool bristolFirst23=false;
        LogM($"[W23] before London buyout T1 own={Pct(ts.World,1,3)} enemy={Pct(ts.World,1,4)} rel={SchemeRules.State(ts.World,3,4)}");
        if(ts.World.Forces[4].CapitalTownId==0 && Pct(ts.World,1,3)>0 &&
            Pct(ts.World,1,4)>0 && SchemeRules.State(ts.World,3,4)==2 && ts.CurrentTown==0){
            ts.DepartManual(true,"W23 趁持股未被擠走先清布利斯特");
            var earlyB=sail.SailToPort(1,mode,20,"W23 戰時先赴布利斯特",maxRetreats:3);
            if(!earlyB.AbortedByBlockade && ts.CurrentTown==1 && ts.IsInTownIdle()){
                LogM($"[W23] first wartime dock T1 own={Pct(ts.World,1,3)} rival={Pct(ts.World,1,4)} ticks={earlyB.Ticks}");
                if(Pct(ts.World,1,4)>0) CampaignCaribbean.EnsureEmptyAndBuyOut(ts,1,4,reserveGold:55000);
                bristolFirst23=Pct(ts.World,1,4)==0;
                LogM($"[W23] T1 cleared={bristolFirst23} rival={Pct(ts.World,1,4)} capital={ts.World.Forces[4].CapitalTownId}");
                ts.DepartManual(true,"W23 離布利斯特返回倫敦清都與補軍貨");
            }
            if(ts.Session.Pending.Screen==ScreenId.OceanSceneView)
                sail.SailToPort(0,mode,28,"W23 回倫敦");
            LogM($"[W23] back to London, T1 rival={Pct(ts.World,1,4)}, no truce={bristolFirst23}");
        }
'''+s[i:]
        k='        if (ts.World.Forces[4].CapitalTownId != 98 && nsPorts.Any(p => p != 0 && Pct(ts.World, p, 4) > 0))'
        s=rep(s,k,'''        if(bristolFirst23 && !preparedInTruce && ts.CurrentTown==0 && Pct(ts.World,0,3)>50){
            CampaignCaribbean.WithHuameiAsStaff(ts,()=>{
                if(Pct(ts.World,0,4)>0 && CampaignCaribbean.CanPlanToday(ts,0) && ts.Rules.Schemes.FreePlayerSlot()>=0)
                    LogM($"[W23] before cargo, London last K8 x{ts.SendTavernBadmouth(4,0,1,"W23 軍貨工期先寄尾股")}");
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
            PrepareLondonCargo();
        }
        bool skipTruce22 = bristolFirst23;
        LogM($"[W22] return T1 own={Pct(ts.World,1,3)} enemy={Pct(ts.World,1,4)} rel={SchemeRules.State(ts.World,3,4)}");
        if(!skipTruce22 && ts.World.Forces[4].CapitalTownId!=98 && Pct(ts.World,1,3)>0 && Pct(ts.World,1,4)>0 && SchemeRules.State(ts.World,3,4)==2){
            if(!preparedInTruce)PrepareLondonCargo();
            if(Pct(ts.World,1,3)>0){
                ts.DepartManual(true,"W22 一次宣戰離倫敦赴有股布利斯特");
                var leg22=sail.SailToPort(1,mode,28,"W22 戰時入自有布利斯特",maxRetreats:3);
                skipTruce22=(!leg22.AbortedByBlockade && ts.CurrentTown==1 && ts.IsInTownIdle());
                LogM($"[W22] return direct success={skipTruce22} ticks={leg22.Ticks} own={Pct(ts.World,1,3)}");
                if(!skipTruce22 && ts.Session.Pending.Screen==ScreenId.OceanSceneView)
                    sail.SailToPort(0,mode,28,"W22 布利斯特遭艦封返倫敦");
            }
        }
        if (!skipTruce22 && ts.World.Forces[4].CapitalTownId != 98 && nsPorts.Any(p => p != 0 && Pct(ts.World, p, 4) > 0))''')
    return s
entry=Path(__file__).with_name('india-cargo.py')
src=rep(entry.read_text(),"    return s\nf19.f19=attach","    return amend(name,s)\nf19.f19=attach")
exec(compile(src,str(entry),'exec'),{'__file__':str(entry),'__name__':'__main__','amend':change})
