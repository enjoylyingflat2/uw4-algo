#!/usr/bin/env python3
"""W32: one W29 title run, first three same-port windows original; optional ordinary short return."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'w32-surabaya.py exact-W29 pinned-game new-isolated-stage'
base,game,stage=[Path(x).resolve() for x in sys.argv[1:]]
assert not stage.exists()
files=sorted([*base.glob('*.cs'),base/'Sprint.csproj'],key=lambda p:p.name)
def sha(b): return hashlib.sha256(b).hexdigest()
assert sha(''.join(f'{sha(p.read_bytes())}  {p.name}\n' for p in files).encode())=='f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db'
assert sha((base/'SailingEngine.cs').read_bytes())=='47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2'
assert sha((base/'CampaignSeaEastEnd.cs').read_bytes())=='47ac3845e128df8b060d077187afa1097e1670cca9395b5888d8fa2e01d1c4d4'
assert subprocess.check_output(['git','-C',str(game),'rev-parse','HEAD'],text=True).strip()=='f65a9713691fa784f2ab7332ec59044dd190a08a'
assert not subprocess.check_output(['git','-C',str(game),'status','--porcelain','--untracked-files=no'])
assert (game/'src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll').is_file()
here=Path(__file__).parent
def once(x,a,b):
    assert x.count(a)==1,a
    return x.replace(a,b,1)
def edit_sail(s):
    s=once(s,'/// <summary>\n/// gem01 升級版',r'''// Passive evidence on the old return, also used to fence W32's own return. Not world state.
public sealed class W32DockWatch
{
    public int Attempt;
    public bool Tight;
    public bool SawBattle, Interrupted, NativeT84;
    public int Retreats, DockMsg, DockX, DockY, SupplyQuestions;
    public uint DockBefore, DockAfter;
    public int OpsBefore, OpsAfter;
}
public enum W32OutsideResult { NotStarted, OutsideScanned, NativeShark }

/// <summary>
/// gem01 升級版''')
    anchor='    /// <summary>\n    /// 航行到指定港口並靠港（或抵達海面座標 targetTownId == null）。'
    p=r'''    // Read only the native sea screen for the one new short outward segment.
    internal OceanViewState? W32OrdinaryOcean()
    {
        if(_ts.Session.Pending.Screen!=ScreenId.OceanSceneView||_ts.Session.Pending.Kind!=PendingKind.Action)
            return null;
        var sc=_ts.Session.Screen;
        var o=sc.Ocean;
        return sc.TopScreen==ScreenId.OceanSceneView&&sc.Event==null&&sc.Dialogs.Count==0
            &&sc.InNavalBattle!=true&&o is {IsPlaceholderData:false,Anchored:false,AutoSailTargetTownId:null}
            &&o.FleetStatus==Uw4Constants.FLEET_STATUS_NORMAL&&!Sail.IsAutoSailing&&o.SailableDays>=2
            ? o : null;
    }

    internal W32OutsideResult W32ExitNativeT84Circle(int attempt)
    {
        // Use native T84 circle and original release point; if not identical do not issue any input.
        var (cx,cy,r)=PortTarget(84);
        var begin=W32OrdinaryOcean();
        if((cx,cy,r)!=(32528,10832,32)
            ||(W.TownStatics[84].SeaEntryX,W.TownStatics[84].SeaEntryY)!=(32552,10840)
            ||begin==null||(begin.FleetX,begin.FleetY)!=(32552,10840)
            ||(W.Towns[84].TownFlags&2)==0)
            return W32OutsideResult.NotStarted;
        long Ring(int x,int y) { long dx=PassMap.WrapDx(x-cx),dy=y-cy; return dx*dx+dy*dy; }
        uint initialTime=_ts.Tick;
        int initialOps=_ts.Ops, initialEvents=_ts.Session.PlayedEvents.Count;
        bool touched=false;
        int steerOps=0;
        var origin=(begin.FleetX,begin.FleetY);
        var target=(from x in Enumerable.Range(origin.FleetX-16,33)
                    from y in Enumerable.Range(origin.FleetY-16,33)
                    let radius=Ring(x,y)
                    where radius>r*r&&radius<=(r+8)*(r+8)
                        &&Map.LevelAtPixel(x,y)>0&&!Sail.IsBlocked(x*FineScale,y*FineScale)
                        &&LineClearStrict(origin.FleetX,origin.FleetY,x,y)
                    let cost=(x-origin.FleetX)*(x-origin.FleetX)+(y-origin.FleetY)*(y-origin.FleetY)
                    orderby cost,x,y
                    select ((int X,int Y)?)(x,y)).FirstOrDefault();
        if(target==null)return W32OutsideResult.NotStarted;
        void Stop(string reason)=>
            throw new InvalidOperationException($"[W32 STOP] attempt={attempt} outward mutated={touched} t={_ts.Tick} n={_ts.Ops} screen={_ts.Session.Pending.Screen}: {reason}");
        for(int step=1;step<=12;step++)
        {
            var o=W32OrdinaryOcean();
            if(o==null||_ts.Session.PlayedEvents.Count!=initialEvents)
            {
                if(!touched)return W32OutsideResult.NotStarted;
                Stop("unproven normal visible ocean, safe supplies, clock or scene");
            }
            var hud=o!;
            if(Ring(hud.FleetX,hud.FleetY)>r*r)
                Stop("initial step or command left the measured circle without an observed post-move scan");
            var fleet=_ts.Bot.PlayerFleet;
            var flag=W.MobileShips[fleet.MobileShipIds[0]];
            var ship=W.Ships[fleet.ShipInstanceIds[0]];
            var power=_ts.Rules.Ships.SailPower(ship);
            var sea=new SeaConditions(hud.WindAngle,hud.WindSpeed,hud.CurrentDirection,hud.CurrentSpeed);
            bool eagle=_ts.Bot.PlayerShips.Any(v=>v.SpecialFlags==0);
            bool devil=_ts.Bot.PlayerShips.Any(v=>v.SpecialFlags==7);
            int desired=Sail.DirectionTo(hud.FleetX,hud.FleetY,target.Value.X,target.Value.Y);
            var (cmd,half)=ChooseSteerAndHalfSail(flag.FinePosX,flag.FinePosY,hud.Heading,desired,
                target.Value.X,target.Value.Y,ship,power,sea,fleet.Fatigue,eagle,devil,false,allowThreatAvoid:false);
            if(!SimulateClear(flag.FinePosX,flag.FinePosY,hud.Heading,cmd,Sail.MaxTurn(),
                ship,power,sea,fleet.Fatigue,eagle,devil,false,half,1))
            {
                if(!touched)return W32OutsideResult.NotStarted;
                Stop("cannot clear even the next normal seaward tick safely");
            }
            uint pre=_ts.Tick;
            touched=true;
            if(hud.HalfSail!=half)_ts.Submit(new ToggleHalfSail(half),"W32 只調原生半帆",sea:true);
            if((hud.Rudder??hud.Heading)!=cmd)_ts.Submit(new SteerRudder(cmd),"W32 短弧正常可見轉舵",sea:true);
            int oldSpeed=ExactRawSpeed(ship,power,hud.Heading,hud.SailAngle,half,sea,fleet.Fatigue,eagle,devil);
            TrimSailToBest(ship,power,hud.Heading,sea,fleet.Fatigue,eagle,devil,half,
                burst:true,minGain:Math.Max(10,oldSpeed/100),ref steerOps,"W32 短弧正常調帆");
            var prepared=W32OrdinaryOcean();
            if(_ts.Tick!=pre||prepared==null||_ts.Session.PlayedEvents.Count!=initialEvents
                ||(prepared.FleetX,prepared.FleetY)!=(hud.FleetX,hud.FleetY))
                Stop("an original visible control changed clock/position or produced a dialog");
            int v=ExactRawSpeed(ship,power,prepared!.Heading,prepared.SailAngle,prepared.HalfSail,
                sea,fleet.Fatigue,eagle,devil);
            var (nx,ny)=SimStep(flag.FinePosX,flag.FinePosY,prepared.Heading,v);
            if(Sail.IsBlocked(nx,ny)||Ring(nx/FineScale,ny/FineScale)>48*48)
                Stop("actual trimmed visible course fails near-shore safety or local bound");
            var record=_ts.SeaStep(1,"W32 泗水近岸只走一正常刻");
            if(_ts.Session.Pending.Screen==ScreenId.NavalBattleView&&
                _ts.Session.Screen.NavalBattle?.Ships.Any(q=>q.FleetId==62)==true)
            {
                Console.WriteLine($"[W32] n={_ts.Ops} t={_ts.Tick} #{attempt} shark on actual outward input; hand to unchanged battle");
                return W32OutsideResult.NativeShark;
            }
            var after=W32OrdinaryOcean();
            if(!record.Ok||_ts.Tick!=pre+1||after==null||_ts.Session.PlayedEvents.Count!=initialEvents)
                Stop("normal single step interrupted by battle, anchor, visibility, or event; no fall-through");
            long rad=Ring(after!.FleetX,after.FleetY);
            Console.WriteLine($"[W32] #{attempt} outward step={step} t={pre}->{_ts.Tick} n={_ts.Ops} pos=({after.FleetX},{after.FleetY}) radial2={rad} goal={target.Value}");
            if(rad>48*48)Stop("native post-step point crossed fixed local safety envelope");
            if(rad>r*r)
            {
                // f65 OceanFlow awaits DockCheck after moving when a normal one-frame action completes.
                // Normal, unanchored HUD + no pending prompt + actual outside location excludes a suspended scan.
                // ScanNearbyPort is game-driven only; never call it nor change LastAskedPort here.
                bool otherPort=after.Ports.Any(p=>p.TownId!=84&&p.Discovered
                    &&PassMap.PixelDistance(after.FleetX,after.FleetY,PortTarget(p.TownId).Cx,PortTarget(p.TownId).Cy)
                      <=PortTarget(p.TownId).DockR);
                if(otherPort)Stop("another discovered port could occupy the outside scan; not equivalent");
                Console.WriteLine($"[W32] #{attempt} genuine state outside T84 ring after completed native scan: t={initialTime}->{_ts.Tick} n={initialOps}->{_ts.Ops} no extra frame");
                return W32OutsideResult.OutsideScanned;
            }
        }
        Stop("exact outward limit 12 normal frames exhausted, do not add an alternative");
        return W32OutsideResult.NotStarted;
    }

'''
    s=once(s,anchor,p+anchor)
    s=once(s,'        int maxRetreats = 0)\n    {\n        var (cx, cy, dockR) = PortTarget(targetTownId);', '''        int maxRetreats = 0,
        W32DockWatch? w32 = null)
    {
        if(w32!=null&&(targetTownId!=84||!acceptDock))
            throw new InvalidOperationException("[W32 STOP] instrumentation only authorized for native accepted T84 return");
        var (cx, cy, dockR) = PortTarget(targetTownId);''')
    s=once(s,'''        uint deadlineTick = _ts.Tick + (uint)(maxDays * 48);

        while (_ts.Tick <= deadlineTick)
        {
            _ts.ClearDialogs();

            // 靠港詢問處理''',r'''        uint deadlineTick = _ts.Tick + (uint)(maxDays * 48);
        uint w32Cutoff=_ts.Tick+96;
        int w32Events=w32==null ? 0 : _ts.Session.PlayedEvents.Count;

        while (_ts.Tick <= deadlineTick)
        {
            if(w32!=null)
            {
                var pending=_ts.Session.Pending;
                bool shark=pending.Screen==ScreenId.NavalBattleView&&
                    _ts.Session.Screen.NavalBattle?.Ships.Any(q=>q.FleetId==62)==true;
                if(pending.Screen==ScreenId.NavalBattleView)w32.SawBattle=true;
                bool special=pending.Kind==PendingKind.EventDialog||_ts.Session.PlayedEvents.Count!=w32Events
                    ||pending.Screen!=ScreenId.OceanSceneView&&pending.Screen!=ScreenId.NavalBattleView;
                if(special)w32.Interrupted=true;
                if(w32.Tight&&!shark)
                {
                    var sc=_ts.Session.Screen;
                    bool ownDock=pending.Kind==PendingKind.YesNo&&pending.MsgId is >=70 and <=76
                        &&(sc.YesNo?.Text.Contains(portName,StringComparison.Ordinal)??false)
                        &&sc.Ocean is { } nearby&&PassMap.PixelDistance(nearby.FleetX,nearby.FleetY,cx,cy)<=dockR;
                    if(special||w32.SawBattle||_ts.Tick>=w32Cutoff&&!ownDock
                        ||!ownDock&&(W32OrdinaryOcean() is not { } safe||
                            PassMap.PixelDistance(safe.FleetX,safe.FleetY,cx,cy)>80))
                        throw new InvalidOperationException($"[W32 STOP] changed short return #{w32.Attempt}; native {pending.Screen}/{pending.Kind} msg={pending.MsgId} t={_ts.Tick} n={_ts.Ops} not local/ordinary/target or max 96 ticks");
                }
            }
            _ts.ClearDialogs();

            // 靠港詢問處理''')
    s=once(s,'''                    if (dPort <= dockR + 12 && txt.Contains(portName))
                    {
                        _ts.Answer(acceptDock, acceptDock ? $"靠港 {portName}" : $"路過不靠 {portName}");''',r'''                    if (dPort <= dockR + 12 && txt.Contains(portName))
                    {
                        if(w32!=null)
                        {
                            w32.DockBefore=_ts.Tick;
                            w32.OpsBefore=_ts.Ops;
                            w32.DockMsg=msgId;
                            w32.DockX=fx; w32.DockY=fy;
                        }
                        _ts.Answer(acceptDock, acceptDock ? $"靠港 {portName}" : $"路過不靠 {portName}");''')
    s=once(s,'''                                _ts.Answer(true, $"{portName} 進港事件後確認補給(q{_ts.Session.Pending.MsgId})");''',r'''                                if(w32!=null)w32.SupplyQuestions++;
                                _ts.Answer(true, $"{portName} 進港事件後確認補給(q{_ts.Session.Pending.MsgId})");''')
    s=once(s,'''                            if(w29Leg)
                                Console.WriteLine($"[W29] native T54 dock''',r'''                            if(w32!=null)
                            {
                                w32.NativeT84=dPort<=dockR&&_ts.CurrentTown==84&&_ts.IsInTownIdle();
                                w32.DockAfter=_ts.Tick; w32.OpsAfter=_ts.Ops;
                                w32.Retreats=retreatCount;
                                w32.Interrupted|=_ts.Session.PlayedEvents.Count!=w32Events;
                                if(w32.Tight&&!w32.NativeT84)
                                    throw new InvalidOperationException($"[W32 STOP] accepted a native question but T84 street not verified t={_ts.Tick} n={_ts.Ops}");
                            }
                            if(w29Leg)
                                Console.WriteLine($"[W29] native T54 dock''')
    # Scope identical snippets in the generic sea loop and later village/search loops.
    idx=s.index("    public LegStats SailToVillage(")
    piece,tail=s[:idx],s[idx:]
    piece=once(piece,'''                int msgId = _ts.Session.Pending.MsgId ?? -1;
                string txt = _ts.Session.Screen.YesNo?.Text ?? "";''',r'''                int msgId = _ts.Session.Pending.MsgId ?? -1;
                string txt = _ts.Session.Screen.YesNo?.Text ?? "";
                if(w32!=null&&(!(msgId is >=70 and <=76)||!txt.Contains(portName,StringComparison.Ordinal)))
                    w32.Interrupted=true;''')
    tag='                    Console.WriteLine($"  [鯊魚 E105 海上直接觸發!!] D{_ts.Day}+{_ts.RemTick} 開打！");'
    piece=once(piece,tag,'                    if(w32!=null)Console.WriteLine($"[W32] native sea E105 attempt={w32.Attempt} t={_ts.Tick} n={_ts.Ops} tight={w32.Tight}");\n'+tag)
    return piece+tail
def edit_hunt(s):
    s=once(s,'            HuntSharkAtMalaccaAndAceh(ts, sail, mode, opt, TryBuySharkFinAtSurabaya, huntPortId: 84);',
      '            HuntSharkAtMalaccaAndAceh(ts, sail, mode, opt, TryBuySharkFinAtSurabaya, huntPortId: 84, w32Pinned:w32ExactE263);')
    anchor='            LogM($"[W26] original E263 hook'
    s=once(s,anchor,'            bool w32ExactE263=ts.Tick==46461&&ts.Ops==13991548;\n'+anchor)
    s=once(s,'Func<bool> buyFin5, int huntPortId = 84)',
      'Func<bool> buyFin5, int huntPortId = 84, bool w32Pinned = false)')
    s=once(s,'''        int tries = 0;
        sail.FightSharkOnEncounter = true;''',r'''        int tries=0;
        bool w32Eligible=w32Pinned&&targetHuntPort==84, w32Proved=false, w32Used=false;
        var w32Old=new List<uint>();
        (int X,int Y) W32Position()=>(ts.Bot.PlayerFleet.PosX,ts.Bot.PlayerFleet.PosY);
        Console.WriteLine($"[W32] normal hunt entry pinnedE263={w32Pinned} T{targetHuntPort} now={ts.Tick}/{ts.Ops}/{W32Position()}");
        sail.FightSharkOnEncounter = true;''')
    s=once(s,'''            tries++;
            if (ts.IsInTownIdle())
                ts.DepartManual(true, $"第{tries}次出T{targetHuntPort}試觸發鯊魚E105");
            ts.ClearDialogs();
            if (ts.Session.Pending.Screen == ScreenId.NavalBattleView && ts.Session.Screen.NavalBattle?.Ships.Any(x => x.FleetId == 62) != true)''',r'''            tries++;
            uint w32StreetT=ts.Tick;
            int w32StreetN=ts.Ops, w32Events=ts.Session.PlayedEvents.Count;
            bool w32RealStart=ts.CurrentTown==84&&ts.IsInTownIdle();
            var w32StreetPos=W32Position();
            long w32Cash0=ts.Gold;
            string W32Stores()=>string.Join(";",ts.Bot.PlayerShips.Select(q=>$"{q.SailorCount}/{q.Water}/{q.Food}/{q.Durability}"));
            string w32Stores0=W32Stores();
            if (ts.IsInTownIdle())
                ts.DepartManual(true, $"第{tries}次出T{targetHuntPort}試觸發鯊魚E105");
            ts.ClearDialogs();
            uint w32DepartureT=ts.Tick;
            int w32DepartureN=ts.Ops;
            var w32DeparturePos=W32Position();
            var w32Scene=sail.W32OrdinaryOcean();
            bool w32CleanDepart=w32RealStart&&w32Scene!=null&&w32DepartureT==w32StreetT
                &&ts.Session.PlayedEvents.Count==w32Events
                &&(w32Scene.FleetX,w32Scene.FleetY)==(32552,10840)
                &&w32DeparturePos==(32552,10840);
            bool w32DepartBattle=ts.Session.Pending.Screen==ScreenId.NavalBattleView;
            var w32Outside=W32OutsideResult.NotStarted;
            Console.WriteLine($"[W32] #{tries} pre/after original depart t={w32StreetT}/{w32DepartureT} n={w32StreetN}/{w32DepartureN} pos={w32StreetPos}/{w32DeparturePos} UI={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind} clean={w32CleanDepart} g={w32Cash0}/{ts.Gold} crew/water/food/hull {w32Stores0} -> {W32Stores()}");
            if(tries<=3&&!w32CleanDepart)w32Eligible=false;
            if(tries>=4&&w32Eligible&&w32Proved&&!w32DepartBattle)
            {
                if(w32CleanDepart)
                    w32Outside=sail.W32ExitNativeT84Circle(tries);
                if(w32Outside==W32OutsideResult.NotStarted)
                {
                    w32Eligible=false;
                    Console.WriteLine($"[W32] #{tries} no short input on ineligible sea/context; exact old loop from here, any earlier short loops remain applied={w32Used}");
                }
                else w32Used=true;
            }
            if (ts.Session.Pending.Screen == ScreenId.NavalBattleView && ts.Session.Screen.NavalBattle?.Ships.Any(x => x.FleetId == 62) != true)''')
    s=once(s,'''                Console.WriteLine($"  [鯊魚 E105 觸發!!] 第 {tries} 次出港 D{ts.Day}+{ts.RemTick} 開打！");
                FightSharkAndAdopt(ts, sail);''',r'''                Console.WriteLine($"[W32] native E105 attempt={tries} t={ts.Tick} n={ts.Ops} outward={w32Outside} prior changed={w32Used}");
                Console.WriteLine($"  [鯊魚 E105 觸發!!] 第 {tries} 次出港 D{ts.Day}+{ts.RemTick} 開打！");
                FightSharkAndAdopt(ts, sail);''')
    s=once(s,'''            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView && !Held(ts, 4))
                sail.SailToPort(targetHuntPort, mode, 10, $"未觸發鯊魚返靠T{targetHuntPort}");''',r'''            if (ts.Session.Pending.Screen == ScreenId.OceanSceneView && !Held(ts, 4))
            {
                var probe=targetHuntPort==84?new W32DockWatch{Attempt=tries,Tight=w32Outside==W32OutsideResult.OutsideScanned}:null;
                var leg=sail.SailToPort(targetHuntPort, mode, 10, $"未觸發鯊魚返靠T{targetHuntPort}",w32:probe);
                if(probe!=null)
                {
                    bool clean=w32CleanDepart&&!w32DepartBattle&&!probe.SawBattle&&!probe.Interrupted&&probe.Retreats==0
                        &&probe.NativeT84&&probe.DockBefore==probe.DockAfter&&ts.Session.PlayedEvents.Count==w32Events
                        &&ts.IsInTownIdle()&&ts.CurrentTown==84&&!Held(ts,4);
                    uint total=ts.Tick-w32StreetT;
                    Console.WriteLine($"[W32] #{tries} return policy={(probe.Tight?"short":"original")} total={total}t return-leg={leg.Ticks} end={ts.Tick}/{ts.Ops}/{W32Position()} dock={probe.DockBefore}->{probe.DockAfter}/{probe.OpsBefore}->{probe.OpsAfter}/({probe.DockX},{probe.DockY}) q={probe.DockMsg} trueT84={probe.NativeT84} supplyq={probe.SupplyQuestions} battle={w32DepartBattle||probe.SawBattle} retreats={probe.Retreats} event/foreign={probe.Interrupted} UI={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind} true-clean-miss={clean}; g={ts.Gold} stocks {W32Stores()}");
                    if(tries<=3)
                    {
                        w32Eligible &= clean;
                        if(clean)w32Old.Add(total);
                        if(tries==3)
                        {
                            double mean=w32Old.Count==3?w32Old.Average(t=>(double)t):0;
                            w32Proved=w32Eligible&&w32Old.Count==3&&mean>=20;
                            Console.WriteLine($"[W32] calibration first 3 original misses={string.Join(',',w32Old)} mean={mean:F3} ticks; exact gate={w32Proved}, no separate instrumented run");
                        }
                    }
                    if(probe.Tight&&probe.SawBattle)
                        Console.WriteLine($"[W32] late true battle arrived inside normal return after short movement, original fight preserved #4={Held(ts,4)}");
                }
            }
            else if(tries<=3)w32Eligible=false;''')
    s=once(s,'''        finally { sail.FightSharkOnEncounter = false; }
        if (!Held(ts, 4))''',r'''        finally { sail.FightSharkOnEncounter = false; }
        Console.WriteLine($"[W32] hunt exit observed baseline={string.Join(',',w32Old)} gate={w32Proved} changed={w32Used} attempts={tries} t={ts.Tick} n={ts.Ops} #4={Held(ts,4)}");
        if (!Held(ts, 4))''')
    return s
edits={'SailingEngine.cs':edit_sail,'CampaignSeaEastEnd.cs':edit_hunt}
want_cs={'SailingEngine.cs': 'f072588f04bced4ea9e9ee11f8bc4e948c8800c951cbe4ed4db796ffd889657a', 'CampaignSeaEastEnd.cs': 'e2fb08aeeae8f37ad360bfe10c7663fdcabc2b5bd28a0fab3881160747dc0950'}
def adjust(stage):
    for name,edit in edits.items():
        f=stage/name
        f.write_text(edit(f.read_text()))
        assert sha(f.read_bytes())==want_cs[name], name
    changed={p.name for p in files if (stage/p.name).read_bytes()!=p.read_bytes()}
    assert changed==set(edits),changed
p=here.parent/'w27'/'w11-seeds.py'
assert sha(p.read_bytes())=='d9a58417886969739ca645112e4c867176c030b38a9c2be7e199d5f69c0ef865'
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'    s.write_text(orig.replace(key,\'Seed = uint.Parse(Environment.GetEnvironmentVariable("BOT02_TITLE_SEED")!), Round2 = true\'))','    assert key in orig')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
sys.argv[4:]=['503003']
exec(compile(s,str(p),'exec'))

