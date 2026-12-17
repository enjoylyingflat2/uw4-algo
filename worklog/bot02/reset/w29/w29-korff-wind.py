#!/usr/bin/env python3
"""W29: one displayed-wind replan during the original W26 V22→T54 voyage only."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'w29.py canonical-W26 pinned-game new-isolated-stage'
base,game,stage=[Path(x).resolve() for x in sys.argv[1:]]
assert not stage.exists()
files=sorted([*base.glob('*.cs'),base/'Sprint.csproj'],key=lambda p:p.name)
def sha(b): return hashlib.sha256(b).hexdigest()
assert sha(''.join(f'{sha(p.read_bytes())}  {p.name}\n' for p in files).encode())=='cc0ffe17a30509847a0708be8f11ce9fd993156feee0f344b81802ee3c4ff0b5'
assert sha((base/'SailingEngine.cs').read_bytes())=='86267d3a78d2637e341e1f89de68be9bec578d597e324fb79ee95cb05fe74574'
assert subprocess.check_output(['git','-C',str(game),'rev-parse','HEAD'],text=True).strip()=='f65a9713691fa784f2ab7332ec59044dd190a08a'
assert not subprocess.check_output(['git','-C',str(game),'status','--porcelain','--untracked-files=no'])
assert (game/'src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll').is_file()
here=Path(__file__).parent
def once(x,a,b):
    assert x.count(a)==1,a
    return x.replace(a,b,1)
def edit(text):
    key='''        var path = FindWindOptimalPath(startX, startY, goalX, goalY, useLookahead);
        int wpIdx = path.Count > 1 ? 1 : 0;

        // 開局船預設可能是半帆，先關閉'''
    text=once(text,key,r'''        var path = FindWindOptimalPath(startX, startY, goalX, goalY, useLookahead);
        int wpIdx = path.Count > 1 ? 1 : 0;

        // W29 only observes and optionally changes the Bot's remaining waypoint list; no game input here.
        const uint W29Boundary = 52560;
        bool w29Leg = targetTownId == 54 && label == "科爾夫V22→直返杭州(T54)";
        long w29LegOps = _ts.Ops;
        bool w29Pinned = w29Leg && startTick == 52289 && _ts.Ops == 14186280
            && (startX,startY) == (38380,3327) && (goalX,goalY) == (33480,6632)
            && (W.Items[179].Flags & DeckRules.PlayerHeldFlag) != 0;
        var w29OriginalPath = path;
        OceanViewState? w29Before = null;
        string w29Outcome = w29Pinned ? "boundary-not-observed" : "entry-guard-mismatch";
        bool w29Done = false;
        string W29Pts(IEnumerable<(int X, int Y)> points) => string.Join(";",points.Take(4).Select(p=>$"({p.X},{p.Y})"));
        string W29Weather(OceanViewState o) => $"date={o.DateText} pos=({o.FleetX},{o.FleetY}) wind={o.WindAngle}/{o.WindSpeed} current={o.CurrentDirection}/{o.CurrentSpeed} water/food={o.Water}/{o.Food} usable-days={o.SailableDays} fatigue={o.Fatigue}";
        (int X,int Y) W29Cell(OceanViewState o) =>
            (Math.Clamp(o.FleetX/Uw4Constants.CLIMATE_CELL_PIXELS,0,Uw4Constants.CLIMATE_GRID_COLS-1),
             Math.Clamp(o.FleetY/Uw4Constants.CLIMATE_CELL_PIXELS,0,Uw4Constants.CLIMATE_GRID_ROWS-1));
        if(w29Leg)
            Console.WriteLine($"[W29] leg start prefix={w29Pinned} t={startTick} n={w29LegOps} g={_ts.Gold} #179={(W.Items[179].Flags&DeckRules.PlayerHeldFlag)!=0} pos=({startX},{startY}) goal=({goalX},{goalY}) original={path.Count}:{W29Pts(path)}");

        // 開局船預設可能是半帆，先關閉''')
    key='''                            if (_ts.CurrentTown != targetTownId)
                                throw new InvalidOperationException($"預期停靠 T{targetTownId}({portName})，實際 T{_ts.CurrentTown}");'''
    text=once(text,key,key+r'''
                            if(w29Leg)
                                Console.WriteLine($"[W29] native T54 dock outcome={w29Outcome} t={_ts.Tick} n={_ts.Ops} g={_ts.Gold} leg-ticks={_ts.Tick-startTick} leg-ops={_ts.Ops-w29LegOps} retreats={retreatCount} turnSailOps={turnSailOps}");''')
    key='''            // 若連續卡岸 6 刻，或對當前航點連續 32 刻毫無進展（沿岸震盪），立即重算 A*
            double curWpD = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);'''
    text=once(text,key,r'''            if(w29Pinned&&!w29Done&&(_ts.Tick==W29Boundary-1||_ts.Tick==W29Boundary))
            {
                var screen = _ts.Session.Screen;
                var visible = screen.Ocean;
                bool ordinary = _ts.Session.Pending.Kind==PendingKind.Action&&screen.Dialogs.Count==0
                    &&screen.InNavalBattle!=true&&visible!=null&&!visible.IsPlaceholderData
                    &&!visible.Anchored&&!Sail.IsAutoSailing&&visible.FleetX==fxNow&&visible.FleetY==fyNow;
                if(_ts.Tick==W29Boundary-1&&ordinary)
                {
                    w29Before=visible;
                    Console.WriteLine($"[W29] pre-boundary t={_ts.Tick} n={_ts.Ops} g={_ts.Gold} {W29Weather(visible!)}");
                }
                else if(_ts.Tick==W29Boundary)
                {
                    w29Done=true;
                    var dec=Uw4.Core.Time.Calendar.At(W29Boundary-1);
                    var jan=Uw4.Core.Time.Calendar.At(_ts.Tick);
                    bool calendar=dec.MonthIndex==11&&dec.Day==31&&jan.MonthIndex==0&&jan.Day==1&&jan.HourTick==0;
                    // Only compare the two actual HUD samples in the same climate cell. Native static map codes
                    // corroborate a base seasonal change; never read a future, RNG, or mutable internal wind seed.
                    if(!ordinary||w29Before==null||!calendar)
                        w29Outcome="no ordinary adjacent native HUD or midnight proof";
                    else if(W29Cell(w29Before)!=W29Cell(visible!))
                        w29Outcome="native samples crossed a climate-cell edge; wind change not attributable";
                    else if(!ReferenceEquals(path,w29OriginalPath)||retreatCount!=0||stuckTicks>=6||noProgTicks>=31)
                        w29Outcome="original safety path already changed or requires immediate safety replan";
                    else
                    {
                        var (gx,gy)=W29Cell(visible!);
                        int decCode=Sail.Tables.Climate(1,gx,gy)&255;
                        int janCode=Sail.Tables.Climate(0,gx,gy)&255;
                        bool hudChanged=(w29Before.WindAngle,w29Before.WindSpeed)!=(visible!.WindAngle,visible.WindSpeed);
                        Console.WriteLine($"[W29] native climate cell=({gx},{gy}) static Dec1→Jan0 {decCode}→{janCode}; HUD changed={hudChanged}");
                        if(decCode==janCode||!hudChanged)
                            w29Outcome="no confirmed change of seasonal local wind and ordinary HUD wind";
                        else
                        {
                            uint measuredTick=_ts.Tick; int measuredOps=_ts.Ops; long measuredGold=_ts.Gold;
                            var oldTail=path.Skip(wpIdx);
                            var replacement=FindWindOptimalPath(fxNow,fyNow,goalX,goalY,useLookahead);
                            int next=replacement.Count>1?1:0;
                            bool same=replacement.Count>0&&oldTail.SequenceEqual(replacement.Skip(next));
                            if(_ts.Tick!=measuredTick||_ts.Ops!=measuredOps||_ts.Gold!=measuredGold)
                                throw new InvalidOperationException("[W29] pure path search advanced native clocks or issued an input");
                            Console.WriteLine($"[W29] A* t={measuredTick} n={measuredOps} g={measuredGold} old-next={path.Count-wpIdx}:{W29Pts(oldTail)} new-all={replacement.Count}:{W29Pts(replacement)} new-next={W29Pts(replacement.Skip(next))}; no tick/ops/gold spent by search");
                            if(replacement.Count==0||replacement[^1]!=(goalX,goalY))
                                w29Outcome="candidate did not preserve the original goal";
                            else if(same)
                                w29Outcome="same actionable waypoint tail, retain original counters and path";
                            else
                            {
                                path=replacement;
                                wpIdx=next;
                                bestWpDist=double.MaxValue;
                                noProgTicks=0;
                                w29Outcome="once replanned using observed seasonal wind";
                            }
                        }
                    }
                    Console.WriteLine($"[W29] boundary outcome={w29Outcome} t={_ts.Tick} n={_ts.Ops} g={_ts.Gold} {(visible==null?"no ocean view":W29Weather(visible))}");
                }
            }

            // 若連續卡岸 6 刻，或對當前航點連續 32 刻毫無進展（沿岸震盪），立即重算 A*
            double curWpD = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);''')
    return text
def adjust(stage):
    f=stage/'SailingEngine.cs'
    f.write_text(edit(f.read_text()))
    assert sha(f.read_bytes())=='47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2'
    changed=[p.name for p in files if (stage/p.name).read_bytes()!=p.read_bytes()]
    assert changed==['SailingEngine.cs'],changed
p=here.parent/'w27'/'w11-seeds.py'
assert sha(p.read_bytes())=='d9a58417886969739ca645112e4c867176c030b38a9c2be7e199d5f69c0ef865'
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'    s.write_text(orig.replace(key,\'Seed = uint.Parse(Environment.GetEnvironmentVariable("BOT02_TITLE_SEED")!), Round2 = true\'))','    assert key in orig')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
sys.argv[4:]=['503003']
exec(compile(s,str(p),'exec'))
