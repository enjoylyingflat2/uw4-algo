#!/usr/bin/env python3
"""R6.9: first Africa pass follows the coast south, using wartime shares & in-transit K8."""
import economy, os
base=economy.combo
old=base.apply
def apply(f,s):
    s=old(f,s)
    if f=='CampaignMed.cs':
        a=s.index('        if (ts.Rules.Pier.SailableDays() < 40)')
        b=s.index('        ts.DepartManual(true, "離開普敦',a)
        s=s[:a]+"""
        var coasts=new[]{37,75,36,34,35,74,33,73,29,72,32};
        string Left12()=>string.Join(",",coasts.Where(p=>Pct(ts.World,p,12)>0).Select(p=>$"{p}:{Pct(ts.World,p,12)}"));
        void Cover12(int max){
            int from=ts.CurrentTown,sent=0;
            if(!ts.IsInTownIdle()||!ts.Rules.Town.IsFacilityOpen(from,4)||!ts.Rules.Deck.CheckPlace(3,19).Ok||ts.World.Forces[12].CapitalTownId==98)return;
            CampaignCaribbean.WithHuameiAsStaff(ts,()=>{
                for(int k=0;k<max&&CampaignCaribbean.CanPlanToday(ts,from)&&ts.Rules.Schemes.FreePlayerSlot()>=0;k++){
                    int Flying(int p)=>ts.World.SchemeSlots.Count(x=>x.Kind==8&&x.ForceA==3&&x.ForceB==12&&x.TargetTownId==p);
                    var targets=ts.Rules.Schemes.PlanTowns(12,from)
                        .Where(p=>Pct(ts.World,p,12)>0&&Pct(ts.World,p,12)<=22&&Flying(p)<Math.Clamp((Pct(ts.World,p,12)+3)/4+1,1,4))
                        .OrderBy(p=>Flying(p)).ThenBy(p=>p==ts.World.Forces[12].CapitalTownId?1:0).ToArray();
                    if(targets.Length==0)break;
                    int target=targets[0];
                    int n=ts.SendTavernBadmouth(12,target,1,"東非在途消股");
                    if(n==0)break;
                    sent+=n; LogM($"[R69] K8 T{from}→T{target} post={Flying(target)}");
                }
            });
            LogM($"[R69] F12 cap={ts.World.Forces[12].CapitalTownId} remain={Left12()} sent={sent}");
        }
        // Replace the usual T13 cabin refit rather than add a second refit.
        ts.RemodelFlagshipCabin(12,19,"出印度前預裝參謀");
        foreach(var p in new[]{37,75,36,34,35}){
            if(ts.World.Forces[12].CapitalTownId==98 && p!=35)continue;
            if(ts.Session.Pending.Screen!=ScreenId.OceanSceneView)ts.DepartManual(true,"沿東非南下");
            var leg=sail.SailToPort(p,mode,45,"首趟東非T"+p,maxRetreats:p==35?15:3);
            LogM($"[R69] T{p} aborted={leg.AbortedByBlockade} F12rel={SchemeRules.State(ts.World,3,12)} remain={Left12()}");
            if(leg.AbortedByBlockade){if(p==35)throw new Exception("Cape blocked");continue;}
            if(ts.World.Forces[12].CapitalTownId==98)continue;
            if(SchemeRules.State(ts.World,3,12)==2 && Pct(ts.World,p,12)>0){
                CampaignCaribbean.EnsureEmptyAndBuyOut(ts,p,12,20000);
            }
            Cover12(p==34||p==35?4:2);
        }
        if(ts.CurrentTown!=35||!ts.IsInTownIdle())throw new Exception("No Cape");
"""+s[b:]
        needle='        ts.Reach(2,500);'
        s=base.replace(s,needle,'        Cover12(5);\n'+needle)
        needle='        LogM($"抵綠角補給(耗{legCV.Ticks}刻)");'
        s=base.replace(s,needle,needle+'\n        Cover12(4);')
    if f=='CampaignAfricaIndia.cs':
        needle='        ts.Reach(2,1000);'
        s=base.replace(s,needle,needle+'\n        LogM($"[R69] second pass cap={ts.World.Forces[12].CapitalTownId} left={string.Join(\',\',AllAfricaSafePorts.Where(z=>Pct(ts.World,z,12)>0).Select(z=>$\\"{z}:{Pct(ts.World,z,12)}\\"))}");'.replace('\\"','"'))
    return s
base.apply=apply
os.environ.setdefault("R65_STAY","1")
if __name__=='__main__':raise SystemExit(base.go())
