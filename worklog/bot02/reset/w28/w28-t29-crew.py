#!/usr/bin/env python3
"""W28 one title-derived W26 comparison, only T29 crew redistribution."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'w28.py canonical-W26 pinned-game new-isolated-stage'
base,game,stage=[Path(x).resolve() for x in sys.argv[1:]]
assert not stage.exists()
files=sorted([*base.glob('*.cs'),base/'Sprint.csproj'],key=lambda p:p.name)
def sha(b): return hashlib.sha256(b).hexdigest()
assert sha(''.join(f'{sha(p.read_bytes())}  {p.name}\n' for p in files).encode())=='cc0ffe17a30509847a0708be8f11ce9fd993156feee0f344b81802ee3c4ff0b5'
assert sha((base/'CampaignAfricaIndia.cs').read_bytes())=='2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0'
assert subprocess.check_output(['git','-C',str(game),'rev-parse','HEAD'],text=True).strip()=='f65a9713691fa784f2ab7332ec59044dd190a08a'
assert not subprocess.check_output(['git','-C',str(game),'status','--porcelain','--untracked-files=no'])
assert (game/'src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll').is_file()
here=Path(__file__).parent
def once(x,a,b):
    assert x.count(a)==1,a
    return x.replace(a,b,1)
def edit(text):
    prefix='        if (ts.Bot.PlayerShips.Count() <= 2) return;\n        // 先把水手調回 40/10，其餘船 0 人，再在造船廠賣掉非旗艦且未掛大鷲像的船'
    text=once(text,prefix,r'''        InvalidOperationException Stop(string msg) => new("[W28 STOP] "+msg);
        int[] ActiveIds() => ts.Bot.PlayerFleet.ShipInstanceIds.Where(i=>i!=Uw4Constants.NO_SHIP).Select(i=>(int)i).ToArray();
        string StaticHull(Ship s) => System.Text.Json.JsonSerializer.Serialize(new {
            s.ShipTypeId, s.Name, s.RoomTypes, s.CaptainPersonId, s.CargoSlots, s.Durability,
            s.MaxDurability, s.SailConfig, s.EquipmentFlags, s.CannonId, s.SpecialFlags, s.DockedTownId
        });
        string FrozenStores(Ship s) => $"{s.Water}/{s.Food}";
        var ids=ActiveIds();
        Log($"post #176 anchor n={ts.Ops} t={ts.Tick} T{ts.CurrentTown} E290–293={string.Join(',',new[]{290,291,292,293}.Select(e=>ts.Session.EventRecordState(e).Completed))} #176={Held(ts,176)} IDs={string.Join(',',ids)}");
        void Log(string tag) => Console.WriteLine($"[W28] t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} {tag}");
        if(!ts.IsInTownIdle()||ts.CurrentTown!=29||ts.Tick!=33386||ts.Ops!=13499683||!Held(ts,176)
           ||new[]{290,291,292,293}.Any(e=>!ts.Session.EventRecordState(e).Completed)
           ||new[]{93,90,91}.Any(c=>CampaignNorthProof.CountCargo(ts,c)!=0)
           ||ids.Length!=4||ids.Distinct().Count()!=4||ids.Any(i=>i<0||i>=ts.World.Ships.Length))
            throw Stop("pinned post-#176 handoff guard failed; no candidate input");
        var original=ids.Select(i=>ts.World.Ships[i]).ToArray();
        if(!original.Select(s=>(int)s.ShipTypeId).SequenceEqual(new[]{29,27,10,10})
           ||original[0].CaptainPersonId!=ts.World.ProtagonistId
           ||ShipyardRules.FigureheadOf(original[1])!=114
           ||original.Skip(2).Any(s=>ShipyardRules.FigureheadOf(s)!=null))
            throw Stop("ordinary four-ship layout or mounted #114 on slot1 does not match; no candidate input");
        var frozenHull=original.Select(StaticHull).ToArray();
        var crewPosts=ts.World.FlagshipCabinPersonIds.ToArray();
        int originalCommander=ts.Bot.PlayerFleet.CommanderPersonId;
        bool MainInvariants(int count) => ts.Bot.PlayerFleet.CommanderPersonId==originalCommander
            &&ts.World.FlagshipCabinPersonIds.SequenceEqual(crewPosts)
            &&ActiveIds().SequenceEqual(ids.Take(count))
            &&ids.Take(count).Select(i=>StaticHull(ts.World.Ships[i])).SequenceEqual(frozenHull.Take(count));
        // All native dock entry, filling, leaving, sale and final refill calls below are W26 originals.''')
    fill='''        var ships = ts.Bot.PlayerShips.ToList();
        for (int k = 0; k < ships.Count; k++)
        {
            int want = k == 0 ? 40 : (ShipyardRules.FigureheadOf(ships[k]) == 114 ? 10 : 0);
            ts.Submit(new AdjustCrewAlloc(k, want), $"船{k}設{want}人");
        }
        ts.Submit(new ConfirmCrewAlloc(), "確認40/10水手");
        ts.ClearDialogs();
        if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "解僱餘員"); ts.ClearDialogs(); }
        ts.Submit(new ConfirmDockShipSwap(), "確認");
        ts.ClearDialogs();'''
    text=once(text,fill,r'''        var frozenStores=original.Select(FrozenStores).ToArray();
        var p=ts.Session.Pending;
        var panel=ts.Session.Screen.CrewAlloc;
        Log($"native CrewAlloc input {p.Kind}/{p.Screen} target={p.CrewTarget} confirmed-available={panel?.Target} native rows={string.Join(',',panel?.Rows.Select(r=>$"{r.Slot}:{r.ShipId}:{r.Count}/{r.Capacity}/req{r.ReqCrew}")??Enumerable.Empty<string>())}");
        if(ts.Tick!=33386||p.Kind!=PendingKind.CrewAlloc||p.Screen!=ScreenId.CrewAllocView||panel==null
           ||!MainInvariants(4)||p.CrewShips==null||!p.CrewShips.SequenceEqual(ids)
           ||p.CrewCounts==null||p.CrewInitialCounts==null||p.CrewCapacities==null
           ||p.CrewCounts.Count!=4||p.CrewInitialCounts.Count!=4||p.CrewCapacities.Count!=4||panel.Rows.Count!=4
           ||!panel.Rows.Select(r=>r.ShipId).SequenceEqual(ids)||!panel.Rows.Select(r=>r.Slot).SequenceEqual(new[]{0,1,2,3})
           ||!panel.Rows.Select(r=>r.Count).SequenceEqual(p.CrewCounts)
           ||!panel.Rows.Select(r=>r.Capacity).SequenceEqual(p.CrewCapacities)
           ||!p.CrewCounts.SequenceEqual(p.CrewInitialCounts)
           ||!p.CrewCounts.SequenceEqual(original.Select(s=>(int)s.SailorCount))
           ||p.CrewCounts.Sum()!=p.CrewTarget||p.CrewTarget!=panel.Target||p.CrewTarget<94
           ||p.CrewCapacities[0]<84||p.CrewCapacities[1]<10
           ||panel.Rows[0].ReqCrew>84||panel.Rows[1].ReqCrew>10)
            throw Stop("ordinary CrewAlloc inventory or row feasibility failed; no adjustment sent");
        var wanted=new[]{84,10,0,0};
        var predicted=p.CrewCounts.ToArray();
        int available=p.CrewTarget;
        foreach(int k in new[]{3,2,0,1})
        {
            predicted[k]=wanted[k];
            if(predicted.Sum()>available)throw Stop("native crew pool would be overallocated");
            ts.Submit(new AdjustCrewAlloc(k,wanted[k]),$"W28 T29 船{k}設{wanted[k]}人");
            p=ts.Session.Pending;
            if(p.Kind!=PendingKind.CrewAlloc||p.Screen!=ScreenId.CrewAllocView||p.CrewCounts==null
              ||!p.CrewCounts.SequenceEqual(predicted)||p.CrewShips?.SequenceEqual(ids)!=true||p.CrewTarget!=available)
                throw Stop("ordinary CrewAlloc did not retain expected values, no recovery");
        }
        ts.Submit(new ConfirmCrewAlloc(), "確認 W28 84/10水手");
        ts.ClearDialogs();
        if(available>94)
        {
            if(ts.Session.Pending.Kind!=PendingKind.YesNo||ts.Session.Pending.MsgId is not (>=77 and <=82))
                throw Stop("expected original native excess crew confirmation absent");
            ts.Answer(true,"解僱餘員");
            ts.ClearDialogs();
        }
        if(ts.Session.Pending.Screen!=ScreenId.DockShipSwapView)
            throw Stop("native CrewAlloc did not return to ship swap");
        bool CrewEquals(int count) => ids.Take(count).Select(i=>(int)ts.World.Ships[i].SailorCount).SequenceEqual(wanted.Take(count));
        bool StoresEqual(int count) => ids.Take(count).Select(i=>FrozenStores(ts.World.Ships[i])).SequenceEqual(frozenStores.Take(count));
        if(!MainInvariants(4)||!CrewEquals(4)||!StoresEqual(4)||ts.Tick!=33386)
            throw Stop("native allocation wrote an unexpected crew, equipment or stores, no recovery");
        Log($"native CrewAlloc confirmed {string.Join(',',wanted)} target={available}, discarded={available-94}, original ships and stores unchanged");
        ts.Submit(new ConfirmDockShipSwap(), "確認");
        ts.ClearDialogs();
        if(!MainInvariants(4)||!CrewEquals(4)||!StoresEqual(4))
            throw Stop("original dock commit did not preserve the four ship identities, supplies, and expected crews");''')
    refill='        ts.SupplyAtPier("回復雙艦滿補");'
    text=once(text,refill,r'''        if(!MainInvariants(2)||!CrewEquals(2)||!StoresEqual(2))
            throw Stop("original ship sale did not leave the same two ships, 84/10 and original stores");
        Log($"original transports sold; before normal refill: IDs={string.Join(',',ActiveIds())}, crew=84/10, stores={string.Join(',',frozenStores.Take(2))}");
        ts.SupplyAtPier("回復雙艦滿補");
        if(!MainInvariants(2)||!CrewEquals(2)||!ts.IsInTownIdle()||ts.CurrentTown!=29)
            throw Stop("ordinary refill unexpectedly altered the retained fleet, officers or crews");
        Log($"normal T29 refill ended; baseline t=33578 delta={ts.Tick-33578L}; gang=84/10, stores={string.Join(',',ids.Take(2).Select(i=>FrozenStores(ts.World.Ships[i])))}");''')
    return text
def adjust(stage):
    f=stage/'CampaignAfricaIndia.cs'
    f.write_text(edit(f.read_text()))
    assert sha(f.read_bytes())=='c2da02a5408d668215a96a3e9dbc998ee69b8aab15c338977b09cd03b928ec2c'
    changed=[p.name for p in files if (stage/p.name).read_bytes()!=p.read_bytes()]
    assert changed==['CampaignAfricaIndia.cs'],changed
p=here.parent/'w27'/'w11-seeds.py'
assert sha(p.read_bytes())=='d9a58417886969739ca645112e4c867176c030b38a9c2be7e199d5f69c0ef865'
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'    s.write_text(orig.replace(key,\'Seed = uint.Parse(Environment.GetEnvironmentVariable("BOT02_TITLE_SEED")!), Round2 = true\'))','    assert key in orig  # keep W26 exact 503003 literal; no change to R2Options.cs')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
sys.argv[4:]=['503003']
exec(compile(s,str(p),'exec'))
