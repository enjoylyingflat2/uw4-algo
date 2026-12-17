#!/usr/bin/env python3
"""W25 only: move the original flagship's three days of fitting into W21's final Veracruz K8 wait.
Usage:
  python3 w25-veracruz-flag.py W21_GENERATED --source-only NEW_PATCHED_DIR
  python3 w25-veracruz-flag.py W21_GENERATED PINNED_GAME NEW_RUN_DIR
"""
import hashlib
from pathlib import Path
import shutil
import subprocess
import sys
assert len(sys.argv)==4 and not Path(sys.argv[3]).exists()
source=Path(sys.argv[1]).resolve()
files=sorted([*source.glob("*.cs"),source/"Sprint.csproj"],key=lambda p:p.name)
def digest(f):return hashlib.sha256(f.read_bytes()).hexdigest()
tree=hashlib.sha256("".join(f"{digest(p)}  {p.name}\n" for p in files).encode()).hexdigest()
assert tree=="a2720a63a2dd70a4b0f9f18c268c11e206b6802179027132e438d40bb860416b",tree
def once(s,k,v):
    assert s.count(k)==1,k
    return s.replace(k,v,1)
def adjust(stage):
    f=stage/"CampaignCaribbean.cs"
    s=f.read_text()
    k='        int rounds = 0;'
    s=once(s,k,r'''        var beforeFit=ts.Tick;
        var lateK8=ts.World.SchemeSlots.Count(i=>i.Kind==8 && i.ForceA==3 && i.ForceB==19 && i.TargetTownId==65);
        LogM($"[W25] preflight t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} F19cap={ts.World.Forces[19].CapitalTownId} T65F19={Pct(ts.World,65,19)} pendingK8={lateK8} enemyPorts={string.Join(',',AllF19Ports())}");
        if(ts.Tick!=17482||ts.Ops!=13152243||!Held(ts,172)||ts.CurrentTown!=65||!ts.IsInTownIdle()
           ||ts.World.Forces[19].CapitalTownId!=65||SchemeRules.State(ts.World,3,19)!=2
           ||lateK8!=2||Pct(ts.World,65,19)!=6||AllF19Ports().Any(t=>t!=65))
            throw new InvalidOperationException("[W25] exact last Veracruz letter window absent; no changes");
        CampaignCaribbeanPart2.W25FitFlagshipAtVeracruz(ts);
        if(ts.Tick-beforeFit!=144)
            throw new InvalidOperationException("[W25] fitting was not exactly 2 days chambers plus 1 day cannon");
        LogM($"[W25] fit inside original letter window: +{ts.Tick-beforeFit} ticks, still T{ts.CurrentTown}, phase unchanged");
        void W25UnchangedF19Corridor(){
            int newCap=ts.World.Forces[19].CapitalTownId;
            if(newCap!=98&&(newCap!=65||AllF19Ports().Any(t=>t!=65&&Pct(ts.World,t,19)>12)))
                throw new InvalidOperationException("[W25] changed F19 capital or large outside rebound; no rescue variant");
        }
        W25UnchangedF19Corridor();
''' +k)
    k='''        while (ts.World.Forces[19].CapitalTownId != 98 && rounds < 22)
        {
            rounds++;'''
    s=once(s,k,k+'\n            W25UnchangedF19Corridor();')
    k='''                for (int d = 0; d < 28 && ts.World.Forces[19].CapitalTownId != 98; d++)
                {
                    int curCap'''
    s=once(s,k,k.replace('                    int curCap','                    W25UnchangedF19Corridor();\n                    int curCap'))
    f.write_text(s)
    f=stage/"CampaignCaribbeanPart2.cs"
    s=f.read_text()
    k='    private static bool TryEquipCulverinAtHavana(TapeSession ts, int curFleetCnt)'
    helper=r'''
    private static int W25FlagshipPrepared = -1;

    internal static void W25FitFlagshipAtVeracruz(TapeSession ts)
    {
        if(ts.CurrentTown!=65||!ts.IsInTownIdle()||!ts.Rules.Town.IsFacilityOpen(65,2)||ts.Bot.PlayerShips.Count()!=2)
            throw new InvalidOperationException("[W25] exact two-ship Veracruz shipyard unavailable");
        var pf=ts.Bot.PlayerFleet;
        int shipId=pf.ShipInstanceIds[0], escortId=pf.ShipInstanceIds[1];
        var flag=ts.World.Ships[shipId];
        var escort=ts.World.Ships[escortId];
        if(ShipyardRules.FigureheadOf(escort)!=114||flag.CannonId==1||flag.RoomTypes[10]==8||flag.RoomTypes[17]==8
           ||ts.Bot.PlayerShips.Any(sh=>ts.Rules.Ships.NeedsRepair(sh)))
            throw new InvalidOperationException("[W25] original flag / eagle positions or repair-free port guard failed");
        int huamei=Array.IndexOf(ts.World.FlagshipCabinPersonIds,(byte)3);
        if(huamei!=14)
            throw new InvalidOperationException($"[W25] Huamei not restored to original captain slot after K8: {huamei}");
        string Manning()=>string.Join(",",ts.Bot.PlayerShips.Select(sh=>$"{sh.SailorCount}/{ts.Rules.Ships.RequiredCrew(sh)}/{ts.Rules.Ships.MaxCrewCapacity(sh)}"));
        int oldRequired=ts.Rules.Ships.RequiredCrew(flag);
        int oldCap=ts.Rules.Ships.MaxCrewCapacity(flag);
        int projectedFlagCrew=Math.Max(0,Math.Min((int)flag.SailorCount,oldCap-80));
        int projectedFlagNeed=oldRequired+40;
        int escortNeed=ts.Rules.Ships.RequiredCrew(escort);
        Console.WriteLine($"[W25] manning before={Manning()} (crew/need/cap); no-new-crew projection flag={projectedFlagCrew}/{projectedFlagNeed}/{oldCap-80}");
        if(ts.AutoRepairBeforeDepart&&ts.Rules.Town.IsFacilityOpen(65,4)&&
           (projectedFlagCrew<projectedFlagNeed||escort.SailorCount<escortNeed||
            projectedFlagCrew+escort.SailorCount<projectedFlagNeed+escortNeed+4))
            throw new InvalidOperationException("[W25] early dual rooms would trigger extra normal recruitment at Veracruz; no refit applied");
        var old=flag.RoomTypes.ToArray();
        uint start=ts.Tick;
        RemodelShipsRooms(ts,new[]{0},new[]{(10,8),(17,8)},"W25 委拉克路斯以原造船廠趁尾信改旗艦雙砲室");
        if(ts.Tick-start!=96||flag.RoomTypes[10]!=8||flag.RoomTypes[17]!=8)
            throw new InvalidOperationException($"[W25] ordinary flagship chambers absent or not two days: dt={ts.Tick-start}");
        if(!TryEquipCulverinAtHavana(ts,1)||ts.Tick-start!=144||flag.CannonId!=1)
            throw new InvalidOperationException($"[W25] Veracruz normal cannon #1 unavailable or not one day: dt={ts.Tick-start}");
        if(!old.Select((room,i)=>i==10||i==17||room==flag.RoomTypes[i]).All(b=>b)
           ||Array.IndexOf(ts.World.FlagshipCabinPersonIds,(byte)3)!=huamei
           ||pf.ShipInstanceIds[0]!=shipId||pf.ShipInstanceIds[1]!=escortId||ts.Bot.PlayerShips.Count()!=2)
            throw new InvalidOperationException("[W25] unplanned room, staff or ship changes");
        W25FlagshipPrepared=shipId;
        Console.WriteLine($"[W25] fitted normal flag={shipId} rooms={flag.RoomTypes[10]}/{flag.RoomTypes[17]} cannon={flag.CannonId} #114 escort={escortId} t={ts.Tick} n={ts.Ops} crew/need/cap={Manning()}");
    }

'''
    s=once(s,k,helper+k[:-1]+", int firstShip=0)")
    k='        for (int k = 0; k < curFleetCnt && k < ts.Bot.PlayerShips.Count(); k++)'
    s=once(s,k,k.replace("k = 0","k = firstShip"))
    k='''        RemodelShipsRooms(ts, Enumerable.Range(0, curFleetCnt).ToArray(), new[] { (10, 8), (17, 8) }, $"{curFleetCnt}船改雙砲室打幽靈船");'''
    s=once(s,k,r'''        var w25flagId=(int)ts.Bot.PlayerFleet.ShipInstanceIds[0];
        var w25flag=ts.World.Ships[w25flagId];
        if(w25flagId!=W25FlagshipPrepared||w25flag.RoomTypes[10]!=8||w25flag.RoomTypes[17]!=8||w25flag.CannonId!=1
           ||ts.CurrentTown!=61||!ts.Session.EventRecordState(127).Completed||!ts.Session.EventRecordState(298).Completed)
            throw new InvalidOperationException("[W25] Havana handoff did not preserve exact fit and event gates");
        LogM($"[W25] T61 original plot gates intact; retain fitted flag {w25flagId}, all regular crew/fittings on other hulls");
        RemodelShipsRooms(ts, Enumerable.Range(1, curFleetCnt-1).ToArray(), new[] { (10, 8), (17, 8) }, $"{curFleetCnt}船改雙砲室打幽靈船");''')
    s=once(s,'        bool ghostCulverin = TryEquipCulverinAtHavana(ts, curFleetCnt);',
        '        bool ghostCulverin = TryEquipCulverinAtHavana(ts, curFleetCnt, firstShip:1) || w25flag.CannonId==1;')
    f.write_text(s)
if sys.argv[2]=="--source-only":
    out=Path(sys.argv[3])
    out.mkdir()
    for f in files:shutil.copy2(f,out/f.name)
    adjust(out)
    print("W21 SHA256",tree,"rendered W25 sources only; no compile or game run")
    sys.exit(0)
game=Path(sys.argv[2]).resolve()
if subprocess.check_output(["git","-C",str(game),"rev-parse","HEAD"],text=True).strip()!="f65a9713691fa784f2ab7332ec59044dd190a08a" or subprocess.check_output(["git","-C",str(game),"status","--porcelain","--untracked-files=no"]):
    sys.exit("Need clean pinned Core f65a9713691fa784f2ab7332ec59044dd190a08a")
if not (game/"src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll").is_file():
    sys.exit("Build src/Uw4.Bot in Release first.")
sys.argv[4:]=["503003"]
p=Path(__file__).resolve().with_name("w11-seeds.py")
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
exec(compile(s,str(p),"exec"))
