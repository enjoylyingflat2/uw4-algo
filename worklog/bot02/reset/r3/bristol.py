#!/usr/bin/env python3
"""x2mix + reverse the neutral-port pivot. First neutral passage goes to Bristol,
use E257–261 window to buy T1, open T0, then attack London before E255.
python3 bristol.py <game> <new out> <clean Sprint> [lead-k8-skiptruce-firstshare-shark-yard-ghost-earlyT2-edge99 ...]
Research only. start from a clean title on every trial."""
import os,sys
import london,north
def mod(f,b,v):
    s=london.mod(f,b,v)
    if f!="CampaignNorthProof.cs":return s
    a=s.index('        ts.Reach(0,700);')
    s=s[:a]+"""
        var out3=Environment.GetEnvironmentVariable("R3")!.Split('-');
        void Letters3(int t,int max,int maxdays){
            CampaignCaribbean.WithHuameiAsStaff(ts,()=>{
                for(int n=0,d=0;d<maxdays&&n<max&&Pct(ts.World,t,4)>0;d++){
                    if(CampaignCaribbean.CanPlanToday(ts,ts.CurrentTown)&&ts.Rules.Schemes.FreePlayerSlot()>=0&&
                       ts.SendTavernBadmouth(4,t,1,"R3先準備外港的空股")>0){n++;continue;}
                    if(d+1<maxdays) ts.RestAtInn("R3等可行酒館日");
                }
            });
            CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
        }
        if(out3[7]=="1") Letters3(1,3,5);
"""+s[a:]
    a=s.index('        if(yard3==2)')
    b=s.index('        // 4. 倫敦(T0)',a)
    s=s[:a]+"""
        if (out3[7]!="1" || (!ts.World.SchemeSlots.Any(k=>k.ForceA==3&&k.ForceB==4&&k.TargetTownId==1&&k.Kind==8)&&Pct(ts.World,1,4)==100))
            Letters3(1,3,6);
        LogM("R3 開缺T1");
        if(SchemeRules.State(ts.World,3,4)!=2)ts.SendDiplomacyLetter(4,4,1,"R3 T1航程同日預發K4");
        ts.DepartManual(true,"R3 停戰空窗直渡T1");
        var b3=sail.SailToPort(1,mode,25,"R3 正常赴布港");
        if(b3.AbortedByBlockade) throw new Exception("R3 T1遭封鎖");
        LogM("R3 抵達布港");
        for(int d=0;d<14&&SchemeRules.State(ts.World,3,4)!=2;d++) ts.RestAtInn("R3 等戰爭");
        if(SchemeRules.State(ts.World,3,4)!=2)throw new Exception("R3 未宣戰");
        if(out3[8]=="1"){
            for(int i=0;i<8&&EmptyPct(ts.World,1)==0;i++)ts.RestAtInn("R3 等外港空股");
            if(EmptyPct(ts.World,1)==0)throw new Exception("R3 T1無股");
            ts.SignContract(20,"R3 首契");
            for(int i=0;i<5&&Pct(ts.World,1,3)<99&&Pct(ts.World,1,4)>0;i++){
                int qty=Math.Min(20,99-Pct(ts.World,1,3));
                if(ts.Rules.Town.IsFacilityOpen(1,6)||ts.Rules.Town.IsFacilityOpen(1,7)) ts.InvestMilitary(qty,"R3 T1留一");
                else ts.InvestCommercial(qty,"R3 T1留一");
            }
        }else CampaignCaribbean.EnsureEmptyAndBuyOut(ts,1,4,30000);
        LogM("R3 布港買入");
        Letters3(0,3,4);
        if(Pct(ts.World,1,4)>0) Letters3(1,2,3);
        for(int d=0;d<10&&Pct(ts.World,0,4)>=100;d++){
            if(Pct(ts.World,1,4)>4)CampaignCaribbean.WartimeBuyOutPort(ts,1,4,30000);
            else ts.RestAtInn("R3 等倫敦空股");
        }
        if(Pct(ts.World,1,4)>4)CampaignCaribbean.WartimeBuyOutPort(ts,1,4,30000);
        LogM("R3 回倫敦前");
        ts.DepartManual(true,"R3 返倫敦");
        var l3=sail.SailToPort(0,mode,25,"R3 返倫敦取股");
        if(l3.AbortedByBlockade)throw new Exception("R3 T0遭封鎖");
        LogM("R3 回倫敦後");
        for(int d=0;d<12&&SchemeRules.State(ts.World,3,4)!=2;d++)ts.RestAtInn("R3 等倫敦交戰");
        if(Pct(ts.World,0,4)<100&&SchemeRules.State(ts.World,3,4)==2)
            CampaignCaribbean.WartimeBuyOutPort(ts,0,4,40000);
        if(Pct(ts.World,0,4)<11) Letters3(0,3,4);
        if(Pct(ts.World,1,4)>0) Letters3(1,3,4);
"""+s[b:]
    return s
if __name__=="__main__":
    os.environ.update(BOT02_SEED="503003",BOT02_MODE="x2",BOT02_INN="10")
    north.r.adapt=mod
    if len(sys.argv)==4:sys.argv.extend(['0-0-0-1-2-0-1-0-0','0-0-0-1-2-0-1-0-1','0-0-0-1-2-0-1-1-0','0-0-0-1-2-0-1-1-1'])
    north.main()
