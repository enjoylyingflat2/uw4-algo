#!/usr/bin/env python3
"""One exact W29 comparison: native first T47 allocation 74/10."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'malacca74.py exact-W29 pinned-game new-isolated-stage'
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
def main(s):
    s=once(s,'''        ts.VisitFacilityForEvent(1, "麻六甲交易所 E132");
        R6Open.Cash(ts,105,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));''',
r'''        int[] MalaccaShips()=>ts.Bot.PlayerFleet.ShipInstanceIds.Where(x=>x!=Uw4Constants.NO_SHIP).Select(x=>(int)x).ToArray();
        string MalaccaCrew()=>string.Join(";",MalaccaShips().Select(id=>{
            var sh=ts.World.Ships[id];
            return $"{id}/{sh.ShipTypeId}:crew={sh.SailorCount}/{ts.Rules.Ships.RequiredCrew(sh)},water={sh.Water},food={sh.Food},hp={sh.Durability}/{sh.MaxDurability}";
        }));
        string MalaccaRig(int[] ids)=>string.Join(";",ids.Select(id=>{
            var sh=ts.World.Ships[id];
            return $"{id}/{sh.ShipTypeId}/{sh.CaptainPersonId}/{sh.EquipmentFlags}/{sh.SpecialFlags}/{sh.CannonId}/{string.Join(',',sh.SailConfig)}/{string.Join(',',sh.RoomTypes)}";
        }))+";officers="+string.Join(',',ts.World.FlagshipCabinPersonIds);
        void MalaccaStop(string why)=>throw new InvalidOperationException(
            $"[MALACCA74 STOP] t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} pane={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind}/q{ts.Session.Pending.MsgId}: {why}");
        var malOriginal=MalaccaShips();
        bool malArrival=opt.Seed==503003&&ts.CurrentTown==47&&ts.IsInTownIdle()
            &&ts.Tick==1456&&ts.Ops==246993&&ts.Gold==72102&&malOriginal.Length==1
            &&ts.World.Ships[malOriginal[0]].ShipTypeId==29;
        ts.VisitFacilityForEvent(1, "麻六甲交易所 E132");
        bool malE132=ts.Tick==1456&&ts.Ops==247065&&ts.Session.EventRecordState(132).Completed
            &&ts.Rules.Deck.CompanionPool().Contains(22)&&Held(ts,105);
        R6Open.Cash(ts,105,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));
        bool malCash=ts.CurrentTown==47&&ts.Tick==1456&&ts.Ops==12516710&&ts.Gold==56008102
            &&!Held(ts,105)&&ts.World.Items[105].HomeTownId==47;
        Console.WriteLine($"[MALACCA74] original arrival={malArrival} E132/P22/items={malE132} #105 same cash anchor={malCash} t={ts.Tick} n={ts.Ops} g={ts.Gold}");''')
    s=once(s,'''        Act(new SelectPierMenu(1));Act(new SelectDockMenu(0));Act(new OpenDockCrewAlloc());
        Act(new AdjustCrewAlloc(0,60));Act(new AdjustCrewAlloc(1,10));Act(new ConfirmCrewAlloc());
        if(t.Session.Pending.Kind==PendingKind.YesNo)Yes();
        Act(new ConfirmDockShipSwap());Act(new SelectDockMenu(6));Act(new SelectPierMenu(3));''',
r'''        Act(new SelectPierMenu(1));Act(new SelectDockMenu(0));Act(new OpenDockCrewAlloc());
        var malView=ts.Session.Screen.CrewAlloc;
        var malIds=MalaccaShips();
        string MalaccaPane()=>ts.Session.Screen.CrewAlloc is { } p
            ? $"target={p.Target} allocated={p.Total} rows="+string.Join(";",p.Rows.Select(r=>$"{r.Slot}/{r.ShipId}:{r.InitialCount}->{r.Count},cap={r.Capacity},req={r.ReqCrew}"))
            : "no crew rows";
        bool malNative=ts.Session.Pending.Screen==ScreenId.CrewAllocView
            &&ts.Session.Pending.Kind==PendingKind.CrewAlloc&&malView is {Rows.Count:2}
            &&malOriginal.Length==1&&malIds.Length==2&&malIds[0]==malOriginal[0]&&malIds[0]!=malIds[1]
            &&ts.World.Ships[malIds[0]].ShipTypeId==29&&ts.World.Ships[malIds[1]].ShipTypeId==27
            &&malView.Rows.Select((r,i)=>r.Slot==i&&r.ShipId==malIds[i]
                &&r.Count==r.InitialCount&&r.Count==ts.World.Ships[malIds[i]].SailorCount).All(x=>x);
        bool malEnough=malNative&&malView!.Target>=84&&malView.Rows[0].Capacity>=74&&malView.Rows[0].ReqCrew==74
            &&malView.Rows[1].Capacity>=10&&malView.Rows[1].ReqCrew<=10&&74+malView.Rows[1].Count<=malView.Target
            &&84>=malView.Rows.Sum(r=>r.ReqCrew)+4;
        bool malChange=malArrival&&malE132&&malCash&&ts.Tick==1456&&ts.CurrentTown==47&&malEnough;
        Console.WriteLine($"[MALACCA74] before allocations native={malNative} enough={malEnough} candidate={malChange} t={ts.Tick} n={ts.Ops} {MalaccaPane()} fleet={MalaccaCrew()}");
        string malRig=malChange?MalaccaRig(malIds):string.Empty;
        int malTarget=malView?.Target??0;
        bool MalaccaAllocation(int second)=>ts.Session.Pending.Screen==ScreenId.CrewAllocView
            &&ts.Session.Pending.Kind==PendingKind.CrewAlloc&&ts.Session.Screen.CrewAlloc is {Rows.Count:2} actual
            &&actual.Target==malTarget&&actual.Total==74+second
            &&actual.Rows[0].Slot==0&&actual.Rows[0].ShipId==malIds[0]&&actual.Rows[0].Count==74
            &&actual.Rows[1].Slot==1&&actual.Rows[1].ShipId==malIds[1]&&actual.Rows[1].Count==second;
        Act(new AdjustCrewAlloc(0,malChange?74:60));
        if(malChange&&!MalaccaAllocation(malView!.Rows[1].Count))MalaccaStop("first normal allocation not reflected in original native pane");
        Act(new AdjustCrewAlloc(1,10));
        if(malChange&&!MalaccaAllocation(10))MalaccaStop("two ordinary entries did not produce 74/10 before confirming");
        Console.WriteLine($"[MALACCA74] native selected before original confirm t={ts.Tick} n={ts.Ops} {MalaccaPane()}");
        Act(new ConfirmCrewAlloc());
        if(malChange&&malTarget>84)
        {
            string left=string.Concat((malTarget-84).ToString(System.Globalization.CultureInfo.InvariantCulture).Select(c=>(char)(c+65248)));
            if(ts.Session.Pending.Screen!=ScreenId.YesNoDialog||ts.Session.Pending.Kind!=PendingKind.YesNo
                ||ts.Session.Pending.MsgId is not (>=77 and <=82)||ts.Session.Screen.YesNo is not { } q
                ||q.MsgId!=ts.Session.Pending.MsgId||!q.Text.Contains(left,StringComparison.Ordinal))
                MalaccaStop("original crew confirmation did not show the native excess matching Target minus 84");
        }
        if(malChange&&malTarget==84&&ts.Session.Pending.Screen!=ScreenId.DockShipSwapView)
            MalaccaStop("zero unassigned crew should return to original ship swap without another prompt");
        if(t.Session.Pending.Kind==PendingKind.YesNo)
        {
            if(malChange)Console.WriteLine($"[MALACCA74] native dismissal q{t.Session.Pending.MsgId} left={malTarget-84} text={ts.Session.Screen.YesNo!.Text}");
            Yes();
        }
        if(malChange&&ts.Session.Pending.Screen!=ScreenId.DockShipSwapView)
            MalaccaStop("native confirmation did not return to same original ship swap");
        Act(new ConfirmDockShipSwap());Act(new SelectDockMenu(6));Act(new SelectPierMenu(3));
        if(malChange)
        {
            if(ts.CurrentTown!=47||ts.Tick!=1456||!ts.IsInTownIdle()||!MalaccaShips().SequenceEqual(malIds)
                ||!ts.Bot.PlayerShips.Select(sh=>(int)sh.SailorCount).SequenceEqual(new[]{74,10})
                ||MalaccaRig(malIds)!=malRig)
                MalaccaStop("original dock did not commit same flag/escort/equipment/officers with native 74/10; no recovery");
            ts.Malacca74Applied=true;
        }
        Console.WriteLine($"[MALACCA74] original dock committed applied={ts.Malacca74Applied} t={ts.Tick} n={ts.Ops} g={ts.Gold} fleet={MalaccaCrew()}");''')
    s=once(s,'''        ts.DepartManual(true, "離麻六甲→卡利亥特");
        var legCal1''',
r'''        uint malDepartStart=ts.Tick;
        int malDepartN=ts.Ops, malDialogStart=ts.Session.DialogLog.Count;
        long malDepartGold=ts.Gold;
        Console.WriteLine($"[MALACCA74] original departure before t={malDepartStart} n={malDepartN} g={malDepartGold} crew={MalaccaCrew()}");
        ts.DepartManual(true, "離麻六甲→卡利亥特");
        var malDialogs=ts.Session.DialogLog.Skip(malDialogStart).ToArray();
        Console.WriteLine($"[MALACCA74] original departure after t={ts.Tick} n={ts.Ops} g={ts.Gold} elapsed={ts.Tick-malDepartStart} cost={malDepartGold-ts.Gold} native={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind} q1066={malDialogs.Count(d=>d.MsgId==1066)} crew={MalaccaCrew()}");
        foreach(var d in malDialogs.Where(d=>d.MsgId is 1066 or 1056 or 1209 or 1217 or 947 or 54 or 958 or 951 or 957 or 961 or 962))
            Console.WriteLine($"[MALACCA74] departure native dialog seq={d.Seq} q={d.MsgId} answer={d.Answer} text={d.ShownText}");
        if(ts.Malacca74Applied&&(ts.Session.Pending.Screen!=ScreenId.OceanSceneView||ts.Session.Pending.Kind!=PendingKind.Action
            ||ts.Session.Screen.Ocean is null))
            MalaccaStop("original departure did not reach ordinary ocean; do not add recovery");
        var legCal1''')
    return s
def tape(s):
    return once(s,'    public int? ActiveDeliveryQuestItemId { get; set; }',
        '    public int? ActiveDeliveryQuestItemId { get; set; }\n    internal bool Malacca74Applied { get; set; }')
def end(s):
    return once(s,'''            if(ts.CurrentTown!=47||ts.Tick!=46461||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed''',
        '''            Console.WriteLine($"[MALACCA74] at E263 confirmedApplied={ts.Malacca74Applied}; existing experimental clock {(ts.Malacca74Applied?"released for the earlier allocation only":"unchanged")}; t={ts.Tick} n={ts.Ops}");
            if(ts.CurrentTown!=47||(!ts.Malacca74Applied&&ts.Tick!=46461)||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed''')
edits={'MainCampaign.cs':main,'CampaignSeaEastEnd.cs':end,'TapeSession.cs':tape}
want_cs={'MainCampaign.cs': 'af188cdd43086526582e4249c74d3f916d8b62b9c1b7e949ba7064d30f9b0e52', 'CampaignSeaEastEnd.cs': '18dca2e9913905954648c9a583daf9fc3bc70b594a2017316c77e94ec4ebe5cf', 'TapeSession.cs': 'b9f5dd0181f2f6a739e1d266feb0f4581e8b5664466110f54006d7e5301c7015'}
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

