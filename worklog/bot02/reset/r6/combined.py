#!/usr/bin/env python3
"""R6.7: R6.5 early Lime + X2, overlay R5 mix, single operator UI title."""
import os, combo
def repl(s,k,v):
    if s.count(k)!=1:raise ValueError(k)
    return s.replace(k,v)
def mix(f,s):
    if f=="CampaignCaribbeanPart2.cs":
        s=repl(s,'int wantBuy3 = 3;','int wantBuy3 = Environment.GetEnvironmentVariable("R5G") switch { "light"=>2, "heavy"=>4, _=>3 };')
        s=repl(s,'        var appointed = new List<int>();','''
        if (Environment.GetEnvironmentVariable("R5G") is "caps" or "both")
            capCandidates=capCandidates.OrderByDescending(p=>ts.Rules.Ability.GetPersonStat(p,6,0,0)).ToArray();
        Console.WriteLine($"[C5] cap={string.Join(",",capCandidates.Where(p=>ts.Rules.Deck.CompanionPool().Contains(p)).Select(p=>$"{p}:{ts.Rules.Ability.GetPersonStat(p,6,0,0)}"))}");
        var appointed = new List<int>();''')
        s=repl(s,'        double targetDist = hasCulverin ? 66.0 : 58.0;', '''
        bool steer5 = Environment.GetEnvironmentVariable("R5G") is "helm" or "both" or "light" or "heavy" or "keep" or "mix";
        double targetDist = steer5 ? 47 : hasCulverin ? 66.0 : 58.0;
        double previous5 = targetDist;''')
        s=repl(s,'                // 避免撞進哈瓦那南側古巴海岸（FineY > 7400）','''
                if(steer5) {
                    double ahead = dist + Math.Clamp((dist-previous5)*1.5,-9,9);
                    previous5=dist;
                    int turn = (int)Math.Clamp(64-1.15*(ahead-targetDist),36,93);
                    if(dist>85) turn=14;
                    if(dist<32) turn=107;
                    h=(bearing+around*turn)&255;
                }
                // 避免撞進哈瓦那南側古巴海岸（FineY > 7400）''')
    if f=="CampaignSeaEastEnd.cs":
        a=s.index('        int shipCnt = ts.Bot.PlayerShips.Count();',s.index('OpenDockCrewAlloc(), "旗艦40餘船0"'))
        b=s.index('        ts.Submit(new ConfirmCrewAlloc(), "確認40/0水手");',a)
        s=s[:a]+"""
        int shipCnt = ts.Bot.PlayerShips.Count();
        var cv5=ts.Session.Screen.CrewAlloc!;
        int retain5=Environment.GetEnvironmentVariable("R5G") is "mix" or "keep" or "join" or "pure" ? 150 : 40;
        retain5=Math.Min(cv5.Target,Math.Min(cv5.Rows[0].Capacity,retain5));
        Console.WriteLine($"[KEEP5] t={ts.Tick} total={cv5.Target} cap={cv5.Rows[0].Capacity} keep={retain5}");
        for (int k=shipCnt-1;k>=0;k--) ts.Submit(new AdjustCrewAlloc(k,k==0?retain5:0),"R5 keep sailors");
"""+s[b:]
        s=repl(s,'int optDist = longRange ? 60 : 52;', 'bool orbit5 = Environment.GetEnvironmentVariable("R5G") is "mix" or "join"; int optDist = orbit5?46:longRange ? 60 : 52;')
        s=repl(s,'int outerPull = longRange ? 70 : 62;', 'int outerPull = orbit5?65:longRange?70:62;')
        s=repl(s,'int outerDirect = longRange ? 82 : 72;', 'int outerDirect = orbit5?79:longRange?82:72;')
        s=repl(s,'int innerPush = longRange ? 50 : 44;', 'int innerPush = orbit5?37:longRange?50:44;')
        s=repl(s,'int panicDist = longRange ? 40 : 35;', 'int panicDist = orbit5?31:longRange?40:35;')
    if "RngState" in s:raise ValueError(f)
    return s

old=combo.apply
def apply(name,s):return mix(name,old(name,s))
combo.apply=apply
os.environ["R5G"]="mix"
os.environ.setdefault("R65_STAY","1")
if __name__=="__main__":raise SystemExit(combo.go())

