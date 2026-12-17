#!/usr/bin/env python3
"""Overlap London shipyard purchase with the 30-day #21 loan, no memory reads of rolls/claims.
usage: python3 worklog/bot02/reset/r3/london.py <game> <new out> <clean sprint>
Tags = K4Lead-K8Count-NoTruce-EarlyShare-SharkOption-ShipyardTiming-Ghost47.
0=no early shipyard; 1=after T9; 2=immediately after E257; 3=in lieu of T9."""
import sys,os
import x2,north
def mod(f,b,v):
    s=x2.overlay(f,b,v)
    if f=="CampaignCaribbeanPart2.cs":
        s=north.r.replace(s,"        double targetDist = hasCulverin ? 66.0 : 58.0;", """
        bool steer5 = Environment.GetEnvironmentVariable("R3")!.Split('-')[6]=="1";
        double targetDist = steer5 ? 47 : hasCulverin ? 66.0 : 58.0;
        double previous5 = targetDist;""")
        mark="                // 避免撞進哈瓦那南側古巴海岸（FineY > 7400）"
        s=north.r.replace(s,mark,"""
                if(steer5) {
                    double ahead = dist + Math.Clamp((dist-previous5)*1.5,-9,9);
                    previous5=dist;
                    int turn = (int)Math.Clamp(64-1.15*(ahead-targetDist),36,93);
                    if(dist>85) turn=14;
                    if(dist<32) turn=107;
                    h=(bearing+around*turn)&255;
                }
"""+mark)
    if f=="CampaignNorthProof.cs":
        part="""        MainCampaign.SellAllCargo(ts, "倫敦清艙準備載非洲軍貨");
        EnsureCargoCapacityFor12MilitaryGoods(ts);"""
        s=north.r.replace(s,part,part.splitlines()[0]+'\n        if (yard3==0){ PrepNorth3(); }')
        a=s.index('        // 3. 30 天等待期')
        b=s.index('        // 4. 倫敦(T0)',a)
        s=s[:a]+"""
        int yard3=int.Parse(Environment.GetEnvironmentVariable("R3")!.Split('-')[5]);
        void PrepNorth3() {
            LogM("R3 借藥窗口試軍貨船");
"""+part.splitlines()[1]+"""
            LogM("R3 軍貨船就位");
        }
        if(yard3==2) PrepNorth3();
        if(yard3!=3){
"""+s[a:b]+"""
        }
        if(yard3==1 || yard3==3) PrepNorth3();
"""+s[b:]
    return s

if __name__=="__main__":
    os.environ.update(BOT02_SEED="503003",BOT02_MODE="x2",BOT02_INN="10")
    north.r.adapt=mod
    if len(sys.argv)==4:sys.argv.extend(['0-0-0-0-2-1-1','0-0-0-0-2-0-1','0-0-0-0-2-3-1','0-0-0-0-2-2-1','0-0-0-0-3-1-0','0-0-0-0-3-3-0'])
    north.main()
