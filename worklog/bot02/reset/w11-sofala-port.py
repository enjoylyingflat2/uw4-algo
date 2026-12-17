#!/usr/bin/env python3
"""503004, Havana zero revisits: if two close re-encounters, leave the blockade via a friendly/shelter port."""
from pathlib import Path
import sys
assert sys.argv[4:]==["port"]
p=Path(__file__).resolve().with_name("w11-sofala.py")
src=p.read_text()
src=src.replace('(["via"],["eastbias"])','(["port"],)')
k='''        if (sof.AbortedByBlockade)
            throw new InvalidOperationException("Sofala recovery did not dock inside the supply/retreat cap; stop safely.");'''
assert src.count(k)==1
src=src.replace(k,'''        if (sof.AbortedByBlockade)
        {
            int shelter=new[] {36, 74, 35, 75}
                .Where(i => Pct(ts.World,i,12)<100 && ts.Rules.Town.IsFacilityOpen(i,3))
                .OrderBy(i => {
                    var p=ts.World.TownStatics[i];
                    return Uw4.Bot.Nav.PassMap.PixelDistance(ts.Bot.PlayerFleet.PosX,ts.Bot.PlayerFleet.PosY,p.SeaEntryX,p.SeaEntryY);
                }).FirstOrDefault(-1);
            Console.WriteLine($"[SOFALA] shelter=T{shelter} t={ts.Tick} T34F12={Pct(ts.World,34,12)} T36F12={Pct(ts.World,36,12)}");
            if(shelter<0 || ts.Rules.Pier.SailableDays()<14)
                throw new InvalidOperationException("Sofala recovery: no documented nearby usable pier while away from the blockade.");
            var leg=sail.SailToPort(shelter,mode,20,"索法拉改靠補給港",sofalaRecovery:true,maxRetreats:2);
            if(leg.AbortedByBlockade || ts.CurrentTown!=shelter || !ts.IsInTownIdle())
                throw new InvalidOperationException("Sofala recovery: fallback port unavailable before safe cap.");
            int before=ts.Rules.Pier.SailableDays();
            ts.SupplyAtPier("索法拉改靠補給港補水糧及員額");
            if(!ts.IsInTownIdle()) ts.ClearDialogs();
            Console.WriteLine($"[SOFALA] sheltered T{shelter} t={ts.Tick} supplies-d={before}->{ts.Rules.Pier.SailableDays()}");
            if(Pct(ts.World,34,12)>=100)
            {
                CampaignCaribbean.WithHuameiAsStaff(ts,() => {
                    for(int d=0;d<12 && Pct(ts.World,34,12)>=100;d++){
                        bool sent=ts.Rules.Town.IsFacilityOpen(shelter,4) && CampaignCaribbean.CanPlanToday(ts,shelter)
                            && ts.Rules.Schemes.FreePlayerSlot()>=0 &&
                            ts.World.SchemeSlots.Count(s=>s.ForceA==3 && s.ForceB==12 && s.Kind==8 && s.TargetTownId==34)<2 &&
                            ts.SendTavernBadmouth(12,34,1,"備用港先為索法拉開缺")>0;
                        if(!sent) ts.RestAtInn("備用港等待索法拉開缺");
                    }
                });
                CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
                if(Pct(ts.World,34,12)>=100)
                    throw new InvalidOperationException("Sofala recovery: T34 still fully hostile, do not repeat port siege.");
            }
            ts.DepartManual(true,"由另一方向再赴索法拉");
            sof=sail.SailToPort(34,mode,30,"索法拉由備用港合規再試",sofalaRecovery:true,maxRetreats:4);
            if(sof.AbortedByBlockade || ts.CurrentTown!=34 || !ts.IsInTownIdle())
                throw new InvalidOperationException("Sofala recovery: reapproach unavailable before safe cap.");
        }''')
k='if (repeatsHere >= 2 && recoveryWp < 0)'
assert src.count(k)==1
src=src.replace(k,'if (false && repeatsHere >= 2 && recoveryWp < 0)')
k='if (retreatCount>=8 || days < 8'
assert src.count(k)==1
src=src.replace(k,'if ((label=="→索法拉(T34)" && repeatsHere>=2) || retreatCount>=8 || days < 8')
k='foe={foe?.FleetId} supplies-d='
assert src.count(k)==1
src=src.replace(k,'foe={foe?.FleetId} siege={_ts.Session.Screen.NavalBattle?.Siege?.TownName ?? "-"} T34F12={_ts.Rules.Town.GetForceShare(34,12)} supplies-d=')
exec(compile(src,str(p),"exec"))
