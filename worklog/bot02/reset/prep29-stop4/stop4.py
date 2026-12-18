#!/usr/bin/env python3
"""One exact W29 comparison: fourth-round recruitment stop, preserve identical actual allocation."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'stop4.py exact-W29 pinned-game new-isolated-stage'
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
    s=once(s,'''                throw new InvalidOperationException("[W26] original E263 gate or normal Surabaya shop/stock access absent");''',
          '''                throw new InvalidOperationException("[W26] original E263 gate or normal Surabaya shop/stock access absent");
            bool stop4Start=ts.Tick==46461&&ts.Ops==13991548&&ts.CurrentTown==47&&ts.IsInTownIdle();''')
    s=once(s,'''            HuntSharkAtMalaccaAndAceh(ts, sail, mode, opt, TryBuySharkFinAtSurabaya, huntPortId: 84);''',
          '''            HuntSharkAtMalaccaAndAceh(ts, sail, mode, opt, TryBuySharkFinAtSurabaya, huntPortId: 84, stop4Start:stop4Start);''')
    s=once(s,'Func<bool> buyFin5, int huntPortId = 84)', 'Func<bool> buyFin5, int huntPortId = 84, bool stop4Start=false)')
    s=once(s,'''        ts.Submit(new EnterFacility(4), "獵鯊募水手：進酒館");''',r'''        int[] s4Ids={9,13,14}, s4Wanted={158,104,104}, s4Caps={244,104,104}, s4Need={134,79,79}, s4AfterFour={77,73,83,70};
        int[] s4FlagRooms={0,0,0,1,2,2,2,3,4,7,8,8,19,13,5,6,8,8,9,20,14,15,9,9,21,10,10,9,16,17,22};
        int[] s4EscortRooms={0,0,24,1,2,2,2,3,4,10,8,8,12,13,5,6,9,8,24,20,14,15,9,9,21,24,24,24,24,24,24};
        int[] S4Active()=>ts.Bot.PlayerFleet.ShipInstanceIds.Where(x=>x!=Uw4Constants.NO_SHIP).Select(x=>(int)x).ToArray();
        int[] s4CrewBefore={94,0,0};
        bool S4Fleet(int[] counts)
        {
            if(!S4Active().SequenceEqual(s4Ids))return false;
            for(int k=0;k<3;k++)
            {
                var ship=ts.World.Ships[s4Ids[k]];
                if(ship.ShipTypeId!=(k==0?29:3)||ship.SailorCount!=counts[k]||ship.CannonId!=1
                    ||ship.EquipmentFlags!=(k==0?15:4)
                    ||!ship.SailConfig.Select(x=>(int)x).SequenceEqual(k==0?new[]{13,13,13}:new[]{7,5,0})
                    ||!ship.RoomTypes.Select(x=>(int)x).SequenceEqual(k==0?s4FlagRooms:s4EscortRooms))
                    return false;
            }
            return true;
        }
        bool S4Question(int msg,string? exact=null)=>ts.Session.Pending.Screen==ScreenId.YesNoDialog
            &&ts.Session.Pending.Kind==PendingKind.YesNo&&ts.Session.Pending.MsgId==msg
            &&ts.Session.Screen.YesNo is { } shown&&shown.MsgId==msg
            &&(exact==null||shown.Text==exact);
        bool S4CrewPane(int[] expected)
        {
            var view=ts.Session.Screen.CrewAlloc;
            return ts.Session.Pending.Screen==ScreenId.CrewAllocView&&ts.Session.Pending.Kind==PendingKind.CrewAlloc
                &&view!=null&&view.Target==397&&view.Total==expected.Sum()
                &&view.Rows.Count==3&&view.Rows.Select((r,k)=>r.Slot==k&&r.ShipId==s4Ids[k]
                    &&r.Capacity==s4Caps[k]&&r.ReqCrew==s4Need[k]&&r.Count==expected[k]&&r.InitialCount==s4CrewBefore[k]).All(x=>x);
        }
        void S4Stop(string why)=>throw new InvalidOperationException($"[STOP4 STOP] t={ts.Tick} n={ts.Ops} screen={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind} msg={ts.Session.Pending.MsgId}: {why}");
        bool s4Possible=stop4Start&&huntPortId==84&&ts.CurrentTown==47&&ts.IsInTownIdle()
            &&ts.Tick==46941&&ts.Ops==13991690&&ts.Gold==12872230&&S4Fleet(s4CrewBefore);
        bool s4Applied=false;
        var s4Receipts=new List<int>();
        Console.WriteLine($"[STOP4] original recruitment doorway pinned={s4Possible} t={ts.Tick} n={ts.Ops} E263={stop4Start} active={string.Join(',',S4Active())}");
        ts.Submit(new EnterFacility(4), "獵鯊募水手：進酒館");''')
    s=once(s,'        int initCrew = ts.Bot.PlayerShips.Sum(s => s.SailorCount);\n        for (int day = 0; day < 8',
      '        int initCrew = ts.Bot.PlayerShips.Sum(s => s.SailorCount);\n        int s4Events=ts.Session.PlayedEvents.Count;\n        for (int day = 0; day < 8')
    s=once(s,'''            bool cont = day == 0 || (initCrew + ts.Rules.Tavern.LastRecruited < 260);
            ts.Answer(cont, cont ? "續募獵鯊水手" : "足夠停募");
            ts.ClearDialogs();
            if (!cont) break;''',r'''            bool cont = day == 0 || (initCrew + ts.Rules.Tavern.LastRecruited < 260);
            if(day==4&&s4Possible&&cont&&s4Receipts.SequenceEqual(s4AfterFour)&&initCrew==94
                &&initCrew+s4Receipts.Sum()==397&&ts.Tick==47133&&ts.Ops==13991716&&ts.Gold==12866670
                &&ts.CurrentTown==47&&ts.Session.PlayedEvents.Count==s4Events&&S4Fleet(s4CrewBefore)
                &&S4Question(1217,"還剩餘５５人的房間。再募集嗎？"))
            {
                int beforeNoLog=ts.Session.DialogLog.Count;
                Console.WriteLine($"[STOP4] same native fifth q1217 at t={ts.Tick} n={ts.Ops}, fourth available=397. Use the existing normal No answer.");
                s4Applied=true;
                ts.Answer(false,"第4輪已足夠：不買第5輪");
                ts.ClearDialogs();
                var past=ts.Session.DialogLog.Skip(beforeNoLog).ToArray();
                if(ts.Tick!=47133||ts.Gold!=12866670||ts.Session.PlayedEvents.Count!=s4Events
                    ||!past.Any(x=>x.MsgId==1217&&x.Answer==false)||past.Any(x=>x.MsgId==1066)
                    ||!S4Fleet(s4CrewBefore)||!S4CrewPane(s4CrewBefore))
                    S4Stop("after legitimate No, roster/count/clock or exact native allocation pane is not the measured 397 case; no rescue");
                Console.WriteLine($"[STOP4] applied; native No accepted, t={ts.Tick} n={ts.Ops} target=397 rows=9/244/134;13/104/79;14/104/79");
                break;
            }
            bool watch=s4Possible&&day<4;
            uint beforeT=ts.Tick;
            int beforeN=ts.Ops, beforeLog=watch?ts.Session.DialogLog.Count:0;
            long beforeG=ts.Gold;
            int expectedQ=day switch{0=>1056,1 or 2=>1209,_=>1217};
            if(watch&&(!cont||beforeT!=46941u+48u*(uint)day||beforeN!=13991700+4*day
                ||!S4Question(expectedQ)||!S4Fleet(s4CrewBefore)))s4Possible=false;
            ts.Answer(cont, cont ? "續募獵鯊水手" : "足夠停募");
            ts.ClearDialogs();
            if(watch&&s4Possible)
            {
                var past=ts.Session.DialogLog.Skip(beforeLog).ToArray();
                var receipts=past.Where(x=>x.MsgId==1066).ToArray();
                int count=s4AfterFour[day];
                string number=string.Concat(count.ToString(System.Globalization.CultureInfo.InvariantCulture).Select(c=>(char)(c+65248)));
                bool ok=receipts.Length==1&&receipts[0].ShownText==$"募集了{number}人。"
                    &&past.Count(x=>x.MsgId==expectedQ&&x.Answer==true)==1
                    &&ts.Tick==beforeT+48&&ts.Ops==beforeN+4&&beforeG-ts.Gold==1324
                    &&ts.Session.PlayedEvents.Count==s4Events&&S4Fleet(s4CrewBefore);
                s4Possible&=ok;
                if(ok)s4Receipts.Add(count);
                Console.WriteLine($"[STOP4] original receipt {day+1} t={beforeT}->{ts.Tick} n={beforeN}->{ts.Ops} asked={expectedQ} seq={string.Join(',',receipts.Select(x=>x.Seq))} confirmed={ok} available={initCrew+s4Receipts.Sum()}");
            }
            if (!cont) break;''')
    s=once(s,'''        if (ts.Session.Pending.Screen == ScreenId.CrewAllocView)
        {
            int availCrew = ts.Session.Screen.CrewAlloc!.Target;''',
r'''        if(!s4Applied)
            Console.WriteLine($"[STOP4] no intervention; original recruitment and allocation remain unchanged t={ts.Tick} n={ts.Ops}");
        else if(!S4CrewPane(s4CrewBefore))S4Stop("expected initial native roster before assigning");
        if (ts.Session.Pending.Screen == ScreenId.CrewAllocView)
        {
            int availCrew = ts.Session.Screen.CrewAlloc!.Target;''')
    s=once(s,'''                int put = Math.Min(cap, rem / (ships.Count - k));
                ts.Submit(new AdjustCrewAlloc(k, put), $"獵鯊水手船{k}={put}");''',
r'''                int put = s4Applied?s4Wanted[k]:Math.Min(cap, rem / (ships.Count - k));
                if(s4Applied&&(put>cap||put>rem||put<s4Need[k]))
                    S4Stop($"native allocation slot{k} cannot accept exact original prepared crew");
                ts.Submit(new AdjustCrewAlloc(k, put), $"獵鯊水手船{k}={put}");''')
    s=once(s,'''            ts.Submit(new ConfirmCrewAlloc(), "確認獵鯊配員");
            ts.ClearDialogs();
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }''',r'''            if(s4Applied&&(!S4CrewPane(s4Wanted)||rem!=31||ts.Tick!=47133))
                S4Stop("native prepared counts are not 158/104/104 with unassigned 31");
            ts.Submit(new ConfirmCrewAlloc(), "確認獵鯊配員");
            ts.ClearDialogs();
            if(s4Applied&&!S4Question(81,"３１名水手未配置，可以嗎？"))
                S4Stop("unexpected normal dismissal prompt after confirmed allocation");
            if (ts.Session.Pending.Kind == PendingKind.YesNo) { ts.Answer(true, "確認"); ts.ClearDialogs(); }
            if(s4Applied)
            {
                if(ts.Session.Pending.Screen!=ScreenId.TavernMenu||ts.Tick!=47133||ts.Gold!=12866670||!S4Fleet(s4Wanted))
                    S4Stop("final native writeback does not preserve exact original crew and equipment");
                Console.WriteLine($"[STOP4] native final paid crew 158/104/104 and 31 dismissed t={ts.Tick} n={ts.Ops} g={ts.Gold}");
            }''')
    s=once(s,'''        ts.SupplyAtPier("獵鯊滿補");''',
r'''        if(s4Applied&&(!S4Fleet(s4Wanted)||!ts.IsInTownIdle()||ts.CurrentTown!=47))
            S4Stop("own roster or normal port screen drifted before ordinary supplies");
        uint s4SupplyT=ts.Tick;
        ts.SupplyAtPier("獵鯊滿補",stop4Guard:s4Applied);
        if(s4Applied&&(!S4Fleet(s4Wanted)||ts.Tick!=s4SupplyT))
            S4Stop("unchanged original supply did not preserve same crew and zero day");''')
    s=once(s,'''        ts.DepartManual(true, $"離麻六甲赴T{targetHuntPort}觸發鯊魚E105");
        sail.SailToPort(targetHuntPort, mode, 15, $"麻六甲→T{targetHuntPort}");''',r'''        if(s4Applied&&(targetHuntPort!=84||!S4Fleet(s4Wanted)||!ts.IsInTownIdle()||ts.CurrentTown!=47))
            S4Stop("native original departure conditions no longer match after supply");
        uint s4DeptT=ts.Tick;
        ts.DepartManual(true, $"離麻六甲赴T{targetHuntPort}觸發鯊魚E105",stop4Guard:s4Applied);
        if(s4Applied&&(!S4Fleet(s4Wanted)||ts.Tick!=s4DeptT||ts.Session.Pending.Screen!=ScreenId.OceanSceneView))
            S4Stop("ordinary departure did not preserve exact crew and zero day");
        if(s4Applied)Console.WriteLine($"[STOP4] original supply/departure zero day each; same true crew, depart t={ts.Tick} n={ts.Ops}");
        sail.SailToPort(targetHuntPort, mode, 15, $"麻六甲→T{targetHuntPort}");
        if(s4Applied)
        {
            if(ts.CurrentTown!=84||!ts.IsInTownIdle())S4Stop("normal original voyage did not complete at first native T84 street");
            Console.WriteLine($"[STOP4] original first T84 path returned at t={ts.Tick} n={ts.Ops} actual T84 nativeStreet=True");
        }''')
    return s
def tape(s):
    i=s.index('    public void DepartManual(')
    j=s.index('    public void SupplyAtPier(',i)
    k=s.index('    public void RestAtInn(',j)
    depart,supply=s[i:j],s[j:k]
    depart=once(depart,'''public void DepartManual(bool acceptAutoSupply = true, string doing = "出港")''',
        '''public void DepartManual(bool acceptAutoSupply = true, string doing = "出港", bool stop4Guard=false)''')
    depart=once(depart,'''            Submit(new EnterFacility(2), $"{doing}：出港前0天自動修船");''',
        '''            if(stop4Guard)throw new InvalidOperationException("[STOP4 STOP] original departure repair branch requested; do not add recovery");
            Submit(new EnterFacility(2), $"{doing}：出港前0天自動修船");''')
    depart=once(depart,'''                Submit(new EnterFacility(4), $"{doing}：補齊最低水手({totalCur}/{totalReq})進酒館");''',
        '''                if(stop4Guard)throw new InvalidOperationException("[STOP4 STOP] original departure crew guard requested recovery; stop before recruiting");
                Submit(new EnterFacility(4), $"{doing}：補齊最低水手({totalCur}/{totalReq})進酒館");''')
    depart=once(depart,'''        Submit(new SelectPierMenu(0), $"{doing}：選「出航」");''',
        '''        if(stop4Guard&&Session.Pending.Screen!=ScreenId.PierMenu)
            throw new InvalidOperationException("[STOP4 STOP] original pier menu not showing; no departure input");
        Submit(new SelectPierMenu(0), $"{doing}：選「出航」");''')
    depart=once(depart,'''            // 若「出航」被拒而留在 PierMenu（例如某船水手為 0 或需手動分配/補給）：先手動補給並補水手再重試！''',
        '''            if(stop4Guard)throw new InvalidOperationException("[STOP4 STOP] original pier refused departure; no recovery/recruitment");
            // 若「出航」被拒而留在 PierMenu（例如某船水手為 0 或需手動分配/補給）：先手動補給並補水手再重試！''')
    depart=once(depart,'''        if (Session.Pending.Screen == ScreenId.DepartMenu)''',
        '''        if(stop4Guard&&Session.Pending.Screen!=ScreenId.DepartMenu)
            throw new InvalidOperationException("[STOP4 STOP] native manual departure menu not showing; no input");
        if (Session.Pending.Screen == ScreenId.DepartMenu)''')
    supply=once(supply,'''public void SupplyAtPier(string doing = "碼頭補給")''',
        '''public void SupplyAtPier(string doing = "碼頭補給", bool stop4Guard=false)''')
    supply=once(supply,'''                Submit(new EnterFacility(4), $"{doing}：補齊最低水手({totalCur}/{totalReq})進酒館");''',
        '''                if(stop4Guard)throw new InvalidOperationException("[STOP4 STOP] original supply crew guard requested recovery; stop before recruiting");
                Submit(new EnterFacility(4), $"{doing}：補齊最低水手({totalCur}/{totalReq})進酒館");''')
    supply=once(supply,'''        if (Session.Pending.Screen == ScreenId.PierMenu)''',
        '''        if(stop4Guard&&Session.Pending.Screen!=ScreenId.PierMenu)
            throw new InvalidOperationException("[STOP4 STOP] native pier supply menu not showing; stop before further input");
        if (Session.Pending.Screen == ScreenId.PierMenu)''')
    return s[:i]+depart+supply+s[k:]
edits={'CampaignSeaEastEnd.cs':campaign,'TapeSession.cs':tape}
want_cs={'CampaignSeaEastEnd.cs': '7d043f2aa7d9e5936e61fab05ef5f22bae2e5d7e079f8bde447c4a42d43f4c97', 'TapeSession.cs': 'be1b5b4014805fc8e839adf890714f4f0332549b9005e12d7e117e603d8f477c'}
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

