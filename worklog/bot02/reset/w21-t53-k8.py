#!/usr/bin/env python3
"""One guarded W21 trial: immediate T53 K8 only on first actual T83 re-buy. 503003."""
import hashlib,sys
from pathlib import Path
assert len(sys.argv)==4 and not Path(sys.argv[3]).exists()
src=Path(sys.argv[1])
files=sorted([*src.glob("*.cs"),src/"Sprint.csproj"],key=lambda p:p.name)
digest=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
assert hashlib.sha256("".join(f"{digest(p)}  {p.name}\n" for p in files).encode()).hexdigest()=="a2720a63a2dd70a4b0f9f18c268c11e206b6802179027132e438d40bb860416b"
def once(s,k,v):
    assert s.count(k)==1,k
    return s.replace(k,v,1)
def adjust(stage):
    f=stage/"CampaignSeaEastEnd.cs"
    s=f.read_text()
    k="            bool TrySailAndClearPort(int pId)"
    s=once(s,k,"            bool w21SawT83Zero=false, w21TestedInitialT53=false;\n"+k)
    k='''                BuyOutF16Complete(pId, reserveGold: 32000);
                LogM($"清港 T{pId}'''
    s=once(s,k,'''                BuyOutF16Complete(pId, reserveGold: 32000);
                if (pId==83 && Pct(ts.World,83,16)==0 && !w21SawT83Zero)
                {
                    w21SawT83Zero=true;
                    LogM($"[W21-T53] observed old T83 F16=0 t={ts.Tick} own={Pct(ts.World,83,3)}");
                }
                LogM($"清港 T{pId}''')
    k='''                if (nextTarget >= 0)
                {
                    // 啟航去清外港前：'''
    s=once(s,k,'''                if (nextTarget >= 0)
                {
                    if (ts.CurrentTown==53 && !w21TestedInitialT53)
                    {
                        w21TestedInitialT53=true;
                        uint begin=ts.Tick;
                        int e83=Pct(ts.World,83,16);
                        bool tavern=ts.Rules.Town.IsFacilityOpen(53,4);
                        int capital=ts.World.Forces[16].CapitalTownId;
                        LogM($"[W21-T53] gate t={begin} T83_before0={w21SawT83Zero} T83_rebuy={e83} T83own={Pct(ts.World,83,3)} tavern={tavern} next={nextTarget} T52enemy={Pct(ts.World,52,16)} T51enemy={Pct(ts.World,51,16)}");
                        if(!w21SawT83Zero||e83!=10||Pct(ts.World,83,3)<=0||!CanBadmouthFromHere(83)||!tavern
                          ||nextTarget!=52||Pct(ts.World,52,16)<40||Pct(ts.World,51,16)<40||capital==83
                          ||!ts.IsInTownIdle()||ts.Rules.Schemes.FreePlayerSlot()<0)
                            throw new InvalidOperationException("[W21-T53] guard not triggered: first rebound/next profitable leg/tavern not satisfied");
                        var flag=ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
                        int staffSlot=Array.IndexOf(flag.RoomTypes,(byte)19);
                        int homeSlot=Array.IndexOf(ts.World.FlagshipCabinPersonIds,(byte)3);
                        bool move=staffSlot>=0 && homeSlot>=0 && homeSlot!=staffSlot
                          && ts.World.GetPerson(3).State<3 && ts.Rules.Deck.CheckPlace(3,19).Ok;
                        int Flying()=>ts.World.SchemeSlots.Count(x=>x.ForceA==3 && x.ForceB==16 && x.Kind==8 && x.TargetTownId==83);
                        int sent=0;
                        if(move) ts.SwapCabinSlots(homeSlot,staffSlot,"T53 當日正常派華梅參謀");
                        try
                        {
                            if(ts.Tick!=begin) throw new InvalidOperationException("[W21-T53] preflight advanced time");
                            for(int attempt=0;attempt<3;attempt++)
                            {
                                if(!ts.IsInTownIdle()||!CampaignCaribbean.CanPlanToday(ts,53)
                                   ||!ts.Rules.Schemes.PlanMenu(53).Contains(8)||ts.Rules.Schemes.FreePlayerSlot()<0) break;
                                int before=Flying();
                                uint tick=ts.Tick;
                                int ack=ts.SendTavernBadmouth(16,83,1,"T83 首次回購，T53 當日直接寄再直赴 T52");
                                int delta=Flying()-before;
                                LogM($"[W21-T53] ordinary send {attempt+1}, ack={ack}, newQueued={delta}, dt={ts.Tick-tick}");
                                if(ack!=1||delta!=1||ts.Tick-tick!=48) break;
                                ++sent;
                            }
                        }finally{
                            if(move&&ts.World.FlagshipCabinPersonIds[staffSlot]==3)
                                ts.SwapCabinSlots(staffSlot,homeSlot,"T53 華梅正常歸位");
                        }
                        LogM($"[W21-T53] exit sent={sent} elapsed_ticks={ts.Tick-begin} inFlight={Flying()}");
                        if(sent==0) throw new InvalidOperationException("[W21-T53] guard not triggered: no immediate accepted K8 before T52");
                        if(ts.Tick-begin!=48*sent) throw new InvalidOperationException("[W21-T53] only accepted letter days are permitted");
                    }
                    // 啟航去清外港前：''')
    f.write_text(s)
sys.argv[4:]=["503003"]
p=Path(__file__).resolve().with_name("w11-seeds.py")
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
exec(compile(s,str(p),"exec"))
