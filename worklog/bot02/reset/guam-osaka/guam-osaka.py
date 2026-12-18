#!/usr/bin/env python3
"""One exact W29 comparison: Guam -> Osaka I -> Macau -> Manila -> proof #152 -> Osaka II."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'guam-osaka.py exact-W29 pinned-game new-isolated-stage'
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
def campaign(s):
    start=s.index('        // 關島 V20 (E300 #185) → 馬尼拉(T49)')
    guam_start=s.index('        ts.DepartManual(true, "離麻六甲→關島V20");',start)
    old_manila_start=s.index('        sail.SailToPort(49, mode, 45, "關島V20→馬尼拉(T49)");',guam_start)
    old_proof_start=s.index('        ts.DepartManual(true, "離馬尼拉海搜第六證 #152");',old_manila_start)
    phase_start=s.index('        ts.Phase = "東亞第七證#153與結局E56";',old_proof_start)
    old_safety_start=s.index('        // 若 F17(來島家)',phase_start)
    osaka1_start=s.index('        LogM($"抵大阪時 F17',old_safety_start)
    osaka1_first_event=s.index('        ts.VisitFacilityForEvent(8, "大阪旅館 E180 (#116)");',osaka1_start)
    macau_sail_start=s.index('        ts.DepartManual(true, "離大阪直達澳門");',osaka1_first_event)
    macau1_event=s.index('        ts.VisitFacilityForEvent(4, "澳門酒館 E279");',macau_sail_start)
    macau2_event=s.index('        ts.VisitFacilityForEvent(3, "澳門碼頭 E280");',macau1_event)
    old_second_start=s.index('        ts.DepartManual(true, "離澳門→大阪二訪");',macau2_event)
    osaka2_start=s.index('        ts.VisitFacilityForEvent(4, "大阪酒館 E282");',old_second_start)
    continuation=s.index('        ts.DepartManual(true, "離大阪→北海道V18");',osaka2_start)
    e179='        LogM("★科爾夫 V22 取得 #179！滿補直航返杭州！");'
    old_phase=s[phase_start:old_safety_start]
    guam=s[guam_start:old_manila_start]
    first_work=s[osaka1_start:osaka1_first_event]
    after_e278=s[osaka1_first_event:macau_sail_start]
    macau_depart=s[macau_sail_start:macau1_event]
    macau_one=s[macau1_event:macau2_event]
    macau_two_three=s[macau2_event:old_second_start]
    osaka2=s[osaka2_start:continuation]
    proof=s[old_proof_start:s.index('        // ════',old_proof_start)]
    manila=s[old_manila_start:old_proof_start]
    manila=once(manila,'        sail.SailToPort(49, mode, 45, "關島V20→馬尼拉(T49)");',
r'''        ts.DepartManual(true, "離澳門→馬尼拉(T49)");
        OrderSea("leave T56 for ordinary T49", 5);
        var eastManila=sail.SailToPort(49, mode, 45, "澳門→馬尼拉(T49)");
        OrderPort(49,"T49 actual arrival",eastManila);
        if(!Held(ts,178)||!Held(ts,185)||OrderEvent(114)||Held(ts,159)||Held(ts,152))
            OrderStop("original E114 ingredients were not intact before its native docks");''')
    manila=once(manila,
'''        if (!ts.Session.EventRecordState(141).Completed) ts.VisitFacilityForEvent(0, "馬尼拉廣場 E110");
        if (!ts.Session.EventRecordState(141).Completed) ts.VisitFacilityForEvent(0, "馬尼拉廣場 E141");''',
r'''        if(!OrderEvent(114)||Held(ts,178)||Held(ts,185)||!Held(ts,159)||!OrderEvent(141)||!OrderFlag(4))
            OrderStop("E114 did not natively consume #178/#185 and yield #159, or earlier E141/flag4 absent");
        OrderPort(49,"T49 after native E114");''')
    enabling=r'''        // Sole relocation: this existing T47 dock is already visited. At most one ordinary Plaza visit here,
        // only when the one-shot E141 is genuinely not completed; no Plaza visits at T49 for this move.
        bool OrderEvent(int id)=>ts.Session.EventRecordState(id).Completed;
        bool OrderFlag(int id)=>(ts.World.EventFlags[id/32]&(1u<<(id%32)))!=0;
        int[] OrderShips()=>ts.Bot.PlayerFleet.ShipInstanceIds.Where(id=>id!=Uw4Constants.NO_SHIP).Select(id=>(int)id).ToArray();
        string OrderRig()=>string.Join(";",OrderShips().Select(id=>{
            var h=ts.World.Ships[id];
            return $"{id}/{h.ShipTypeId}/{h.CaptainPersonId}/{ShipyardRules.FigureheadOf(h)}/{h.EquipmentFlags}/{h.CannonId}/{string.Join(',',h.SailConfig)}/{string.Join(',',h.RoomTypes)}";
        }));
        string OrderFleet()=>string.Join(";",OrderShips().Select(id=>{
            var h=ts.World.Ships[id];
            return $"{id}/{h.ShipTypeId}:crew={h.SailorCount}/{ts.Rules.Ships.RequiredCrew(h)},water/food={h.Water}/{h.Food},hp={h.Durability}/{h.MaxDurability}";
        }));
        void OrderStop(string why)=>throw new InvalidOperationException($"[GUAM-ORDER STOP] t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} screen={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind} F17rel={SchemeRules.State(ts.World,3,17)} T59F17={Pct(ts.World,59,17)}: {why}");
        bool OrderOsakaBlocked()=>ts.World.Forces[17].CapitalTownId!=98&&SchemeRules.State(ts.World,3,17)==2&&Pct(ts.World,59,17)>=95;
        string orderRig=OrderRig();
        bool OrderSameFleet()=>OrderRig()==orderRig&&OrderShips().SequenceEqual(new[]{9,8})
            &&ts.World.Ships[9].ShipTypeId==29&&ts.World.Ships[8].ShipTypeId==27
            &&ShipyardRules.FigureheadOf(ts.World.Ships[8])==114;
        string OrderFlags()=>string.Join(",",new[]{96,110,113,114,141,277,278,279,280,281,282,300,305}.Select(id=>$"E{id}={OrderEvent(id)}"));
        string OrderItems()=>string.Join(",",new[]{171,178,185,159,152,179}.Select(id=>$"#{id}={Held(ts,id)}"));
        void OrderLog(string label)
        {
            var f=ts.Bot.PlayerFleet;
            var ocean=ts.Session.Screen.Ocean;
            Console.WriteLine($"[GUAM-ORDER] {label} t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} screen={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind} g={ts.Gold} pos=({f.PosX},{f.PosY}) F17rel={SchemeRules.State(ts.World,3,17)} T59F17={Pct(ts.World,59,17)} flag4={OrderFlag(4)} flag34={OrderFlag(34)} {OrderFlags()} {OrderItems()} stores={ocean?.Water}/{ocean?.Food} usableDays={ts.Rules.Pier.SailableDays()} fatigue={f.Fatigue} officers={string.Join(',',ts.World.FlagshipCabinPersonIds)} [{OrderFleet()}]");
        }
        void OrderSea(string label,int minimumDays)
        {
            OrderLog(label);
            if(ts.Session.Pending.Screen!=ScreenId.OceanSceneView||ts.Session.Pending.Kind!=PendingKind.Action
                ||ts.Session.Screen.Ocean is not {IsPlaceholderData:false}||ts.Session.Screen.Dialogs.Count!=0
                ||ts.Session.Screen.InNavalBattle==true||!OrderSameFleet()||ts.Rules.Pier.SailableDays()<minimumDays)
                OrderStop("normal seaworthy ocean view, original ships or visible supplies unavailable; no extra repair/port or wait");
        }
        void OrderPort(int town,string label,LegStats? leg=null)
        {
            if(leg!=null)Console.WriteLine($"[GUAM-ORDER] leg {leg.Label} t={leg.StartTick}->{leg.EndTick} length={leg.Ticks} blocked={leg.BlockedTicks} blockade={leg.AbortedByBlockade}");
            OrderLog(label);
            if(ts.CurrentTown!=town||!ts.IsInTownIdle()||!OrderSameFleet()||leg?.AbortedByBlockade==true)
                OrderStop($"normal uninterrupted T{town} street or original ship configuration was not reached");
        }
        if(opt.Seed!=503003||ts.Tick!=48637||ts.Ops!=13999169||ts.CurrentTown!=47||!ts.IsInTownIdle()
            ||!OrderSameFleet()||!OrderEvent(113)||!Held(ts,171)||!Held(ts,178)
            ||Held(ts,185)||Held(ts,159)||Held(ts,152)||OrderEvent(114)||OrderEvent(278))
            OrderStop("exact W29 T47 E113 doorway, fleet, or real pre-Guam item/event state did not match");
        OrderLog("T47 after intact E113, before possible moved E141");
        if(!OrderEvent(141))
        {
            if(ts.World.TownStatics[47].SeaAreaId!=14||ts.World.TownStatics[49].SeaAreaId!=14
                ||!ts.Rules.Town.IsFacilityOpen(47,0))
                OrderStop("normal T47 plaza cannot substitute for same-small-sea native E141");
            uint t=ts.Tick;
            long g=ts.Gold;
            int eventStart=ts.Session.PlayedEvents.Count;
            ts.VisitFacilityForEvent(0,"正常麻六甲廣場 E141（挪自馬尼拉，僅一次）");
            var played=ts.Session.PlayedEvents.Skip(eventStart).ToArray();
            Console.WriteLine($"[GUAM-ORDER] relocated one native Plaza visit t={t}->{ts.Tick} g={g}->{ts.Gold} newEvents={string.Join(',',played)}");
            if(ts.Tick!=t||ts.Gold!=g||!played.SequenceEqual(new[]{141})||!OrderEvent(141)||!OrderFlag(4)
                ||!ts.IsInTownIdle()||!OrderSameFleet()||!Held(ts,171)||!Held(ts,178))
                OrderStop("first normal plaza failed exact native E141/flag4 or added time, another event, or changed ships/items; no repeat");
        }
        else if(!OrderFlag(4))
            OrderStop("E141 already completed without native flag4; cannot replay the locked event");
        OrderLog("T47 E141 plus flag4 proven; no later E141 plaza visit");

'''
    after_guam=r'''        uint eastGuam=ts.Tick;
        OrderSea("V20 after untouched rest/supply and #185",12);
        if(!OrderEvent(300)||!Held(ts,185)||!Held(ts,178)||!Held(ts,171)||!OrderFlag(4)||OrderOsakaBlocked())
            OrderStop("direct first Osaka is not supported by true Guam items/flag or the original F17 siege gate; no Hangzhou workaround");

'''
    osaka1_prefix=r'''        var eastOsaka1=sail.SailToPort(59, mode, 75, "關島V20→大阪初訪(T59)");
        OrderPort(59,"T59 first native arrival",eastOsaka1);
        if(OrderOsakaBlocked()||!OrderFlag(4)||!Held(ts,171)||!Held(ts,178)||!Held(ts,185)||Held(ts,152)
            ||!ts.Rules.Town.IsFacilityOpen(59,4))
            OrderStop("first native Osaka safety or E278 preconditions failed; no substitute route");
'''
    after_work=r'''        OrderPort(59,"T59 first visit after original tavern, E180 and investment");
        if(!OrderEvent(278)||!Held(ts,171)||!Held(ts,178)||!Held(ts,185)||Held(ts,152))
            OrderStop("first native Osaka visit altered an ingredient or did not unlock Macau");
'''
    after_depart=s.index('        sail.SailToPort(56,mode,35,"大阪→澳門");',macau_sail_start)
    assert macau_depart==s[macau_sail_start:after_depart]+s[after_depart:macau1_event]
    macau_depart=once(macau_depart,'        sail.SailToPort(56,mode,35,"大阪→澳門");',
r'''        OrderSea("leave Osaka I toward Macau by the original route",5);
        var eastMacau=sail.SailToPort(56,mode,35,"大阪→澳門");
        OrderPort(56,"T56 actual arrival",eastMacau);
        if(!OrderEvent(278)||OrderEvent(279)||OrderEvent(280)||OrderEvent(281)||ts.Gold<1000)
            OrderStop("normal insertion cannot start the original Macau chain");
        uint eastMacauBefore=ts.Tick;
        long eastMacauCash=ts.Gold;''')
    observe_macau=r'''        Console.WriteLine($"[GUAM-ORDER] E279 actual t={eastMacauBefore}->{ts.Tick} g={eastMacauCash}->{ts.Gold} native E279={OrderEvent(279)}; scripted charge 1000 gold plus 48 ticks");
        if(!OrderEvent(279)||ts.Tick!=eastMacauBefore+48)
            OrderStop("ordinary E279 did not complete its real one-day cost; no correction");
'''
    after_macau=r'''        OrderPort(56,"T56 after original E279/E280/E281");
        if(!OrderEvent(279)||!OrderEvent(280)||!OrderEvent(281)||!Held(ts,171)
            ||!Held(ts,178)||!Held(ts,185)||Held(ts,152))
            OrderStop("Macau events/retained ingredients did not match; cannot proceed to original E114");
'''
    proof=once(proof,'        var leg152 = sail.SailToSearchItem(152, mode, 25, "海搜東南亞第六證 #152");',
r'''        OrderSea("leave Manila for the unchanged native #152 search", 5);
        var leg152 = sail.SailToSearchItem(152, mode, 25, "海搜東南亞第六證 #152");''')
    after_proof=r'''        OrderSea("after true #152; no port stop before Osaka II", 5);
        if(!Held(ts,152)||!Held(ts,171)||!OrderEvent(281)||OrderOsakaBlocked())
            OrderStop("direct second Osaka does not meet original dusk, diplomacy or item gates; no Hangzhou workaround");
        var eastOsaka2=sail.SailToPort(59, mode, 55, "第六證#152→大阪二訪(T59)");
        OrderPort(59,"T59 second native arrival",eastOsaka2);
        if(OrderOsakaBlocked()||!OrderEvent(281)||!Held(ts,171))
            OrderStop("native second Osaka is unsafe or lacks original #171/Macau gate");
'''
    after_e96=r'''        OrderPort(59,"T59 after original E282/E277/E96");
        if(!OrderEvent(282)||!OrderEvent(277)||!OrderEvent(96)||!OrderFlag(34)||!Held(ts,152))
            OrderStop("original Osaka II did not produce E282/E277/E96/flag34 with #152");
        Console.WriteLine($"[GUAM-ORDER] #185→E96 ticks={ts.Tick-eastGuam} target<=2012 local4d={ts.Tick-eastGuam<=2012}");

'''
    new_span=enabling+guam+after_guam+old_phase+osaka1_prefix+first_work+'''
        if(!OrderEvent(278))OrderStop("original Osaka I E278 was not completed after its unchanged native visits");
'''+after_e278+after_work+macau_depart+macau_one+observe_macau+macau_two_three+after_macau+manila+proof+after_proof+osaka2+after_e96
    s=s[:start]+new_span+s[continuation:]
    s=once(s,e179,e179+r'''
        OrderLog("V22 after original V18/V22 and true #179");
        if(!OrderEvent(305)||!Held(ts,179)||!OrderFlag(34)||!OrderSameFleet())
            OrderStop("unchanged V18/V22 route did not produce the real #179 with flag34 and same original ships");
        Console.WriteLine($"[GUAM-ORDER] #185→#179 ticks={ts.Tick-eastGuam} target<=2661 local4d={ts.Tick-eastGuam<=2661}");''')
    return s
edits={'CampaignSeaEastEnd.cs':campaign}
want_cs={'CampaignSeaEastEnd.cs': 'c238440bf73f8d4846e51ed3a67204609f9806736c5b298d4bba241cac52cb34'}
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

