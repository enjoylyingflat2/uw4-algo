#!/usr/bin/env python3
"""Two bounded recovery controls for 503004's observed repeated T35→T34 encounters (Havana 0)."""
from pathlib import Path
import sys
assert sys.argv[4:] in (["via"],["eastbias"]) and not Path(sys.argv[3]).exists()
variant=sys.argv[4]
def edit(s,k,v):
    assert s.count(k)==1,k
    return s.replace(k,v,1)
def adjust(stage):
    p=stage/"CampaignAfricaIndia.cs"
    s=p.read_text()
    s=edit(s,'sail.SailToPort(34, mode, 45, "→索法拉(T34)");\n        if (EmptyPct', '''var sof = sail.SailToPort(34, mode, 45, "→索法拉(T34)", sofalaRecovery: true);
        if (sof.AbortedByBlockade)
            throw new InvalidOperationException("Sofala recovery did not dock inside the supply/retreat cap; stop safely.");
        if (EmptyPct''')
    p.write_text(s)
    p=stage/"SailingEngine.cs"
    s=p.read_text()
    a=s.index("    public LegStats SailToPort(")
    b=s.index("    public LegStats SailToVillage(",a)
    u=s[a:b]
    u=edit(u,"int maxRetreats = 0)",'int maxRetreats = 0, bool sofalaRecovery = false)')
    u=edit(u,"        int retreatCount = 0;",'''        int retreatCount = 0;
        int repeatsHere = 0;
        int? lastEncounterX = null;
        int lastEncounterY = 0;
        var sofalaWaypoints = new[] {(X:24216,Y:13032), (X:24256,Y:12696)};
        int recoveryWp = -1;
        void PlanSofala(int x, int y)
        {
            var g = recoveryWp >= 0 && recoveryWp < sofalaWaypoints.Length ? sofalaWaypoints[recoveryWp] : (goalX,goalY);
            path = FindWindOptimalPath(x, y, g.Item1, g.Item2, useLookahead);
            wpIdx = path.Count > 1 ? 1 : 0;
        }''')
    u=edit(u,"                RetreatFromNavalBattle(allowDeadzone);",'''                if (sofalaRecovery)
                {
                    var fp = _ts.Bot.PlayerFleet;
                    repeatsHere = lastEncounterX.HasValue && PassMap.PixelDistance(fp.PosX, fp.PosY, lastEncounterX.Value, lastEncounterY) <= 176 ? repeatsHere + 1 : 1;
                    lastEncounterX = fp.PosX; lastEncounterY = fp.PosY;
                    var foe = _ts.Session.Screen.NavalBattle?.Ships.FirstOrDefault(x => x.Side == 2 && x.Durability>0);
                    Console.WriteLine($"[SOFALA] meet #{retreatCount+1} same={repeatsHere} t={_ts.Tick} ({fp.PosX},{fp.PosY}) foe={foe?.FleetId} supplies-d={_ts.Rules.Pier.SailableDays()} crew={string.Join(',',_ts.Bot.PlayerShips.Select(x=>x.SailorCount))}");
                    if (repeatsHere >= 2 && recoveryWp < 0)
                    {
                        if (sofalaWaypoints.Any(x => Map.LevelAtPixel(x.X,x.Y)<2)) throw new InvalidOperationException("Sofala recovery needs two open sea waypoints.");
                        recoveryWp=0;
                        Console.WriteLine($"[SOFALA] route-change t={_ts.Tick} via {string.Join(" then ",sofalaWaypoints)}");
                    }
                }
                RetreatFromNavalBattle(allowDeadzone, sofalaRecovery && recoveryWp>=0 && __BIAS__);'''.replace("__BIAS__","true" if variant=="eastbias" else "false"))
    u=edit(u,"                    path = FindWindOptimalPath(pfAfter.PosX, pfAfter.PosY, goalX, goalY, useLookahead);\n                    wpIdx = path.Count > 1 ? 1 : 0;",'''                    PlanSofala(pfAfter.PosX,pfAfter.PosY);''')
    u=edit(u,'''            var fleet = _ts.Bot.PlayerFleet;
            var flag = W.MobileShips[fleet.MobileShipIds[0]];
            int fxNow = fleet.PosX, fyNow = fleet.PosY;''','''            var fleet = _ts.Bot.PlayerFleet;
            var flag = W.MobileShips[fleet.MobileShipIds[0]];
            int fxNow = fleet.PosX, fyNow = fleet.PosY;
            if (sofalaRecovery)
            {
                int days = _ts.Rules.Pier.SailableDays();
                if (retreatCount>=8 || days < 8 || _ts.Bot.PlayerShips.Any(x=>x.SailorCount<5 || x.Durability<10))
                {
                    Console.WriteLine($"[SOFALA] safety-stop t={_ts.Tick} ({fxNow},{fyNow}) encounters={retreatCount} supplies-d={days} crew={string.Join(',',_ts.Bot.PlayerShips.Select(x=>x.SailorCount))}");
                    return new LegStats(label, mode, startTick, (int)_ts.Tick, (int)_ts.Tick-startTick, blockedTicks, halfSailTicks, turnSailOps, deadzoneTicks, startX,startY,fxNow,fyNow,AbortedByBlockade:true);
                }
                if(recoveryWp>=0 && recoveryWp<sofalaWaypoints.Length &&
                    PassMap.PixelDistance(fxNow,fyNow,sofalaWaypoints[recoveryWp].X,sofalaWaypoints[recoveryWp].Y)<=36)
                {
                    Console.WriteLine($"[SOFALA] gate={recoveryWp+1} t={_ts.Tick} ({fxNow},{fyNow}) supplies-d={days}");
                    ++recoveryWp;
                    PlanSofala(fxNow,fyNow);
                    noProgTicks=0;
                    bestWpDist=double.MaxValue;
                }
            }
            bool recovering = recoveryWp>=0 && recoveryWp<sofalaWaypoints.Length;''')
    u=edit(u,"                path = FindWindOptimalPath(fxNow, fyNow, goalX, goalY, useLookahead);\n                wpIdx = path.Count > 1 ? 1 : 0;",'''                PlanSofala(fxNow,fyNow);''')
    u=edit(u,"            if (wpIdx == path.Count - 1 &&", "            if (!recovering && wpIdx == path.Count - 1 &&")
    u=edit(u,"                    if (suppressAvoidTicks == 0 && curGoalDist > dockR + 120)","                    if (suppressAvoidTicks == 0 && (recovering || curGoalDist > dockR + 120))")
    s=s[:a]+u+s[b:]
    s=edit(s,"internal void RetreatFromNavalBattle(bool allowDeadzone)","internal void RetreatFromNavalBattle(bool allowDeadzone, bool preferEast = false)")
    k="                double score = spd * awayFactor * openBonus;"
    s=edit(s,k,k+'''
                if (preferEast && openDist>=96 && cosAway>=0 && step<80)
                    score *= 0.65 + 0.85*Math.Max(0,Sail.Dir(c)/256.0);''')
    p.write_text(s)
sys.argv[4:] = ["503004"]
p=Path(__file__).resolve().with_name("w11-seeds.py")
src=p.read_text()
k='    s=stage/"R2Options.cs"'
src=edit(src,k,"    adjust(stage)\n"+k)
src=edit(src,'R3WEST_E29="3"','R3WEST_E29="0"')
exec(compile(src,str(p),"exec"))
