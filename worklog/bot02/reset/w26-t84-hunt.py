#!/usr/bin/env python3
"""W26: one native-seed W21 run, keep combat/crew/gear unchanged, hunt and exchange at T84 before going back to T47.
Usage: python3 w26-t84-hunt.py W21_GENERATED GAME NEW_STAGE PINNED_R5_END_PY
"""
import hashlib,runpy,shutil,subprocess,sys
from pathlib import Path
assert len(sys.argv)==5 and not Path(sys.argv[3]).exists()
base=Path(sys.argv[1]).resolve()
game=Path(sys.argv[2]).resolve()
end=Path(sys.argv[4]).resolve()
assert hashlib.sha256(end.read_bytes()).hexdigest()=="6e3b46362e2c4137dd9d037924fd4686c7903407ab0e151dbe971e54adda8fd3"
files=sorted([*base.glob("*.cs"),base/"Sprint.csproj"],key=lambda p:p.name)
h=hashlib.sha256("".join(f"{hashlib.sha256(p.read_bytes()).hexdigest()}  {p.name}\n" for p in files).encode()).hexdigest()
assert h=="a2720a63a2dd70a4b0f9f18c268c11e206b6802179027132e438d40bb860416b",h
def once(s,k,v):
    assert s.count(k)==1,k
    return s.replace(k,v,1)
def adjust(stage):
    f=stage/"CampaignSeaEastEnd.cs"
    s=runpy.run_path(str(end),run_name="w26_r5_handoff")["finishSea"](f.read_text(),once)
    k='            LogM("★★★麻六甲 E263 完成（SEA 已滿且無敵艦干擾！）立即組艦獵鯊！★★★");'
    s=once(s,k,k+r'''
            LogM($"[W26] original E263 hook t={ts.Tick} n={ts.Ops} E112={ts.Session.EventRecordState(112).Completed} E263={ts.Session.EventRecordState(263).Completed} F16cap={ts.World.Forces[16].CapitalTownId} #168={Held(ts,168)} T84Known={(ts.World.Towns[84].TownFlags&2)!=0} T84own={Pct(ts.World,84,3)} T84eco={ts.World.Towns[84].EconomyDev}");
            if(ts.CurrentTown!=47||ts.Tick!=46461||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed
               ||!ts.Session.EventRecordState(263).Completed||ts.World.Forces[16].CapitalTownId!=98
               ||new[]{149,154,148,150,151}.Any(i=>!Held(ts,i))||Held(ts,4)
               ||(ts.World.Towns[84].TownFlags&2)==0||Pct(ts.World,84,3)<=0||!ts.Rules.Town.IsFacilityOpen(84,1)
               ||ts.World.Towns[84].EconomyDev<500)
                throw new InvalidOperationException("[W26] original E263 gate or normal Surabaya shop/stock access absent");''')
    k='            Console.WriteLine($"[R5END] hunt port={targetHuntPort} rounds={tries} fin ready t={ts.Tick}");'
    s=once(s,k,'            Console.WriteLine($"[W26] #4 true, hunt port={targetHuntPort} attempts={tries} t={ts.Tick} n={ts.Ops}");')
    k='            if(!buyFin5()) throw new Exception("E105 no fin @84");'
    s=once(s,k,r'''            if(ts.CurrentTown!=84||!ts.IsInTownIdle()||!Held(ts,4)||ts.Rules.Town.GetForceShare(84,3)<=0
               ||ts.World.Towns[84].EconomyDev<500||!ts.Rules.Town.IsFacilityOpen(84,1))
                throw new InvalidOperationException("[W26] normal Surabaya exchange unavailable, do not alter port or route");
            if(!buyFin5()||CampaignNorthProof.CountCargo(ts,21)<1)
                throw new InvalidOperationException("[W26] normal Surabaya exchange did not obtain real cargo #21");
            Console.WriteLine($"[W26] actual fin cargo T84 t={ts.Tick} n={ts.Ops} cargo21={CampaignNorthProof.CountCargo(ts,21)} #4={Held(ts,4)}");''')
    k='                ts.Answer(true, $"同意交出幼魚解鎖魚翅(q{ts.Session.Pending.MsgId})");'
    s=once(s,k,'''                if(ts.Session.Pending.MsgId!=884)
                    throw new InvalidOperationException($"[W26] unexpected T84 trade prompt q{ts.Session.Pending.MsgId}; no forced confirmation");
'''+k)
    k='''                    sail.SailToPort(47, mode, 15, "獵鯊未克返麻六甲修船");'''
    s=once(s,k,'''                    if(targetHuntPort==84)
                        throw new InvalidOperationException("[W26] normal hunt needs a repair/alternate-fleet trip; no new rescue variant");
'''+k)
    k='            LogM("★★★麻六甲取得 #178 古代王國的錢幣！★★★");'
    s=once(s,k,k+'''
            LogM($"[W26] E264={ts.Session.EventRecordState(264).Completed} #178={Held(ts,178)} t={ts.Tick} n={ts.Ops}");
            if(!ts.Session.EventRecordState(264).Completed||ts.CurrentTown!=47)
                throw new InvalidOperationException("[W26] E264 proof missing");''')
    f.write_text(s)
if sys.argv[2]=="--source-only":
    dest=Path(sys.argv[3])
    dest.mkdir()
    for f in files:shutil.copy2(f,dest/f.name)
    adjust(dest)
    print("W21 exact-hash source rendered with only the T84 hunt/exchange change; no game execution")
    sys.exit(0)
if subprocess.check_output(["git","-C",str(game),"rev-parse","HEAD"],text=True).strip()!="f65a9713691fa784f2ab7332ec59044dd190a08a" or subprocess.check_output(["git","-C",str(game),"status","--porcelain","--untracked-files=no"]):
    sys.exit("Need clean pinned f65 Core")
if not (game/"src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll").is_file():
    sys.exit("Need Release Uw4.Bot")
sys.argv[4:]=["503003"]
p=Path(__file__).resolve().with_name("w11-seeds.py")
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
exec(compile(s,str(p),"exec"))

