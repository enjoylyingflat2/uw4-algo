#!/usr/bin/env python3
"""Exactly one W29 title run; passive T47-prep and first-T84 observation only."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'prep-audit.py exact-W29 pinned-game new-isolated-stage'
base,game,stage=[Path(x).resolve() for x in sys.argv[1:]]
assert not stage.exists()
files=sorted([*base.glob('*.cs'),base/'Sprint.csproj'],key=lambda p:p.name)
def sha(b): return hashlib.sha256(b).hexdigest()
assert sha(''.join(f'{sha(p.read_bytes())}  {p.name}\n' for p in files).encode())=='f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db'
assert sha((base/'SailingEngine.cs').read_bytes())=='47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2'
assert subprocess.check_output(['git','-C',str(game),'rev-parse','HEAD'],text=True).strip()=='f65a9713691fa784f2ab7332ec59044dd190a08a'
assert not subprocess.check_output(['git','-C',str(game),'status','--porcelain','--untracked-files=no'])
assert (game/'src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll').is_file()
here=Path(__file__).parent
def once(x,a,b):
    assert x.count(a)==1,a
    return x.replace(a,b,1)
def tape(s):
    s=once(s,'    public TapeRecord Exec(TrialOp op, bool? signOverride = null)',
r'''    // Observations are session-local, cannot reach the native input or world setters.
    private W29PrepObservation? _prepObservation;
    internal void W29PrepOpen()
    {
        if(Tick!=46461||Ops!=13991548||CurrentTown!=47||!IsInTownIdle())
        {
            Console.WriteLine($"[PREP29] excluded start: not exact E263 street t={Tick} n={Ops} town={CurrentTown}; no trial decision changed");
            return;
        }
        _prepObservation=new W29PrepObservation(this);
        _prepObservation.Mark("yard/escort", "START exact E263");
    }
    internal void W29PrepMark(string phase,string label) => _prepObservation?.Mark(phase,label);
    internal void W29PrepClose()
    {
        var audit=_prepObservation;
        audit?.Mark("CLOSED", CurrentTown==84&&Tick==47553&&Ops==13994751&&IsInTownIdle()
            ? "END first exact T84 street" : "END not exact first T84 street; no measurement verdict");
        _prepObservation=null;
    }
    private sealed class W29PrepObservation
    {
        private readonly TapeSession _ts;
        private string _phase="";
        private const int LineCap=240;
        private int _lines;
        private bool _truncated, _fault;
        public W29PrepObservation(TapeSession ts) => _ts=ts;
        public sealed record Sample(uint T,int N,long Gold,int LogCount,string Ui,string Roster,string Quote,string Crew);
        private static string ListFmt(IEnumerable<int> items)=>string.Join(',',items);
        private string Roster()=>string.Join(';',_ts.Bot.PlayerFleet.ShipInstanceIds
            .Select((id,slot)=>(id,slot)).Where(x=>x.id!=Uw4Constants.NO_SHIP&&x.id<_ts.World.Ships.Length)
            .Select(x=>{var v=_ts.World.Ships[x.id];return $"{x.slot}:id{x.id}/type{v.ShipTypeId}/crew{v.SailorCount}/HP{v.Durability}/w{v.Water}/f{v.Food}";}));
        private static string Text(string? value)=>(value??"").Replace("\r"," ").Replace("\n"," ").Replace("\t"," ");
        private static string Refits(RemodelView? v) => v==null?"-":
            $"id{v.ShipId}/type{v.ShipTypeId}/price{v.Cost}/days{v.Days}/hull{v.OriginalHull}->{v.Hull}/sail[{ListFmt(v.OriginalSail)}]->[{ListFmt(v.Sail)}]/cannon{v.OriginalCannonId}->{v.CannonId}/rooms[{ListFmt(v.OriginalRooms)}]->[{ListFmt(v.Rooms)}]";
        private static string Allocation(CrewAllocView? v) => v==null?"-":
            $"target{v.Target}/total{v.Total}/rows["+string.Join(';',v.Rows.Select(x=>$"slot{x.Slot}:id{x.ShipId}/{x.Count}of{x.Capacity}/need{x.ReqCrew}/initial{x.InitialCount}"))+"]";
        public void Mark(string phase,string label)
        {
            _phase=phase;
            try
            {
                Console.WriteLine($"[PREP29] {label} phase={_phase} n={_ts.Ops} t={_ts.Tick} g={_ts.Gold} town={_ts.CurrentTown} UI={_ts.Session.Pending.Screen}/{_ts.Session.Pending.Kind} roster={Roster()} details={_lines} truncated={_truncated} invalid={_fault}");
            }
            catch(Exception ex) { _fault=true; Console.WriteLine($"[PREP29] observation invalid: {ex.GetType().Name}; original inputs continue"); }
        }
        private Sample Take()
        {
            var screen=_ts.Session.Screen;
            var p=_ts.Session.Pending;
            return new Sample(_ts.Tick,_ts.Ops,_ts.Gold,_ts.Session.DialogLog.Count,
                $"{p.Screen}/{p.Kind}/msg={p.MsgId}: {Text(screen.YesNo?.Text)}",Roster(),Refits(screen.Remodel),Allocation(screen.CrewAlloc));
        }
        public Sample? Before()
        {
            if(_fault||_truncated||_phase=="transit")return null;
            try { return Take(); }
            catch(Exception ex) { _fault=true;Console.WriteLine($"[PREP29] observation invalid: {ex.GetType().Name}; original inputs continue");return null; }
        }
        public void After(Sample a,TrialOp op,TapeRecord record)
        {
            try
            {
                var b=Take();
                var lines=_ts.Session.DialogLog.Skip(a.LogCount)
                    .Where(x=>x.Answer.HasValue||x.MsgId is 54 or 1066 or 1466 or 1467 or 1485 or 1490)
                    .Select(x=>$"{x.Seq}/{x.MsgId}/{x.Answer}:{Text(x.ShownText)}").ToArray();
                string kind=op.Action?.GetType().Name??op.Kind.ToString();
                bool explicitUi=kind is "ConfirmRemodel" or "RemodelAction" or "SelectShipSlot" or "SelectCannon"
                    or "SelectTavernMenu" or "ConfirmCrewAlloc" or "AdjustCrewAlloc";
                if(!explicitUi&&a.T==b.T&&a.Gold==b.Gold&&a.Quote==b.Quote&&a.Crew==b.Crew&&a.Roster==b.Roster&&lines.Length==0)
                    return;
                if(_lines>=LineCap)
                {
                    _truncated=true;
                    Console.WriteLine($"[PREP29] detail cap {LineCap} reached at n={b.N} t={b.T}; no completeness claim; original inputs continue");
                    return;
                }
                _lines++;
                Console.WriteLine($"[PREP29] {_phase} n={a.N}->{b.N} t={a.T}->{b.T} g={a.Gold}->{b.Gold} action={kind} originalLabel={Text(op.Doing)} ok={record.Ok} UI=[{a.Ui}]->[{b.Ui}]");
                if(a.Quote!="-"||b.Quote!="-")Console.WriteLine($"[PREP29]   native-refit {a.Quote} -> {b.Quote}");
                if(a.Crew!="-"||b.Crew!="-")Console.WriteLine($"[PREP29]   native-allocation {a.Crew} -> {b.Crew}");
                if(a.Roster!=b.Roster||kind is "ConfirmCrewAlloc" or "SelectTavernMenu")Console.WriteLine($"[PREP29]   actual-roster {a.Roster} -> {b.Roster}");
                foreach(string line in lines)Console.WriteLine($"[PREP29]   native-public {line}");
            }
            catch(Exception ex) { _fault=true; Console.WriteLine($"[PREP29] observation invalid: {ex.GetType().Name}; original inputs continue"); }
        }
    }

    public TapeRecord Exec(TrialOp op, bool? signOverride = null)''')
    s=once(s,'''        op=VisibleSteering.Map(this,op);
        var r = Driver.Execute(op);''', '''        op=VisibleSteering.Map(this,op);
        var audit=_prepObservation;
        var beforeAudit=audit?.Before();
        var r = Driver.Execute(op);
        if(beforeAudit!=null)audit!.After(beforeAudit,op,r);''')
    return s
def campaign(s):
    s=once(s,'''                throw new InvalidOperationException("[W26] original E263 gate or normal Surabaya shop/stock access absent");''',
          '''                throw new InvalidOperationException("[W26] original E263 gate or normal Surabaya shop/stock access absent");
            ts.W29PrepOpen();''')
    s=once(s,'''        ts.Submit(new EnterFacility(4), "獵鯊募水手：進酒館");''',
          '''        ts.W29PrepMark("main-recruit", "before original hunt tavern and first crew assignment");
        ts.Submit(new EnterFacility(4), "獵鯊募水手：進酒館");''')
    s=once(s,'''        ts.SupplyAtPier("獵鯊滿補");''',
          '''        ts.W29PrepMark("supply", "before original pier supply and any automatic supplemental crew");
        ts.SupplyAtPier("獵鯊滿補");''')
    s=once(s,'''        ts.DepartManual(true, $"離麻六甲赴T{targetHuntPort}觸發鯊魚E105");
        sail.SailToPort(targetHuntPort, mode, 15, $"麻六甲→T{targetHuntPort}");''',
          '''        ts.W29PrepMark("depart", "before original port departure and any automatic supplemental crew");
        ts.DepartManual(true, $"離麻六甲赴T{targetHuntPort}觸發鯊魚E105");
        ts.W29PrepMark("transit", "original voyage start, suppress per-action trace in transit");
        sail.SailToPort(targetHuntPort, mode, 15, $"麻六甲→T{targetHuntPort}");
        ts.W29PrepClose();''')
    return s
edits={'TapeSession.cs':tape,'CampaignSeaEastEnd.cs':campaign}
want_cs={'TapeSession.cs': '8e880098b83733c3a648a58815a8927749295856d381c01615a6bd716df5ffe3', 'CampaignSeaEastEnd.cs': 'c638c42e54bf0b2176d66bbfe27581794a2bf260713c4fb654610a8f0e3c4dcd'}
def adjust(stage):
    for name,edit in edits.items():
        f=stage/name
        f.write_text(edit(f.read_text()))
        assert sha(f.read_bytes())==want_cs[name],name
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

