#!/usr/bin/env python3
"""Route test over ghost.py x2mix, with the same title and finite normal inputs."""
from pathlib import Path
src=Path(__file__).with_name("ghost.py").read_text()
def put(old,new):
    global src
    if src.count(old)!=1: raise ValueError(old)
    src=src.replace(old,new)
put('v[2:] in ("base",','v[2:] in ("pier84","pier51","light84","push84","sell84","base",')
put('R5G=v[2:]','R5G="mix",R5P=v[2:]')
put('    if "RngState" in s:raise ValueError(f)','''    if f=="CampaignSeaEastEnd.cs":
        s=repl(s,'            InstallFlagshipArmorAtMalacca();','            if(Environment.GetEnvironmentVariable("R5P")!="light84") InstallFlagshipArmorAtMalacca();')
        s=repl(s,'opt, huntPortId: 80);','opt,TryBuySharkFinAtSurabaya, huntPortId: Environment.GetEnvironmentVariable("R5P")=="pier51"?51:84);')
        s=repl(s,'R2Options opt, int huntPortId = 80)','R2Options opt, Func<bool> buyFin5, int huntPortId = 80)')
        s=repl(s,'        sail.FightSharkOnEncounter = true;',"""
        Console.WriteLine($"[E105] T{targetHuntPort} start={ts.Tick} area={ts.World.TownStatics[targetHuntPort].SeaAreaId} 263={ts.Session.EventRecordState(263).Completed} 264={ts.Session.EventRecordState(264).Completed} 265={ts.Session.EventRecordState(265).Completed}");
        if (Environment.GetEnvironmentVariable("R5P")=="push84") {
            ts.Submit(new EnterFacility(8),"T84 旅館一進");ts.ClearDialogs();
            ts.Submit(new LeaveFacility(),"T84 旅館一出");ts.ClearDialogs();
        }
        sail.FightSharkOnEncounter = true;""")
        a=s.index('        if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)',s.index('次出港仍未取得 #4 幼魚！'))
        b=s.index('        if (seatedSailSlots.Count > 0)',a)
        s=s[:a]+"""
        Console.WriteLine($"[E105] held4={ts.Tick} days={ts.Rules.Pier.SailableDays()}");
        if(ts.Session.Pending.Screen==ScreenId.OceanSceneView)
            sail.SailToPort(targetHuntPort,mode,15,"回獵鯊港直接換魚翅");
        if(ts.CurrentTown!=84){
            ts.DepartManual(true,"直接泗水換魚翅");
            sail.SailToPort(84,mode,30,"直接泗水換魚翅");
        }
        if(!buyFin5()) throw new Exception("E105 no fin @84");
        bool sellEarly5=Environment.GetEnvironmentVariable("R5P")=="sell84" && ts.Rules.Town.IsFacilityOpen(84,2);
        void To47(){
            ts.DepartManual(true,"載魚翅回麻六甲");
            sail.SailToPort(47,mode,30,"載魚翅回麻六甲");
            Console.WriteLine($"[E105] dock47={ts.Tick} fin={CampaignNorthProof.CountCargo(ts,21)} earlySell={sellEarly5}");
        }
        if(!sellEarly5) To47();
"""+s[b:]
        s=repl(s,'        ts.SupplyAtPier("獵鯊完單艦滿補");','        ts.SupplyAtPier("獵鯊完單艦滿補"); if(sellEarly5) To47();')
    if "RngState" in s:raise ValueError(f)''')
put('("[C5]","[KEEP5]",','("[E105]","泗水順路解鎖","麻六甲取得 #178","[C5]","[KEEP5]",')
exec(compile(src,"ghost.py","exec"))
