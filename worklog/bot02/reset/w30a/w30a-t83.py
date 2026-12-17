#!/usr/bin/env python3
"""W30A: exactly one ordinary final T83 investment on the canonical W29 strategy."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'w30-t83.py exact-W29 pinned-game new-isolated-stage'
base,game,stage=[Path(x).resolve() for x in sys.argv[1:]]
assert not stage.exists()
files=sorted([*base.glob('*.cs'),base/'Sprint.csproj'],key=lambda p:p.name)
def sha(b): return hashlib.sha256(b).hexdigest()
assert sha(''.join(f'{sha(p.read_bytes()).hexdigest()}  {p.name}\n' for p in files).encode())=='f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db'
assert sha((base/'CampaignSeaEastEnd.cs').read_bytes())=='47ac3845e128df8b060d077187afa1097e1670cca9395b5888d8fa2e01d1c4d4'
assert sha((base/'SailingEngine.cs').read_bytes())=='47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2'
assert subprocess.check_output(['git','-C',str(game),'rev-parse','HEAD'],text=True).strip()=='f65a9713691fa784f2ab7332ec59044dd190a08a'
assert not subprocess.check_output(['git','-C',str(game),'status','--porcelain','--untracked-files=no'])
assert (game/'src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll').is_file()
here=Path(__file__).parent
def once(x,a,b):
    assert x.count(a)==1,a
    return x.replace(a,b,1)
def edit(text):
    k='        int dockedEscortShipId = -1;'
    text=once(text,k,'        bool w30Applied = false;\n'+k)
    k='            // ★徹底買斷至 F16=0%（100% 我股，完全封死 F16 隔月 AI 異地反買！）'
    text=once(text,k,r'''            bool w30T84Anchor = false, w30Seen83 = false, w30First83 = false, w30Departed = false;
            long w30DialogSeq=-1;
            string W30Rows(int t) => string.Join(',',ts.World.Towns[t].ForceShares
                .Select(s=>$"F{s.ForceId}:{s.SharePercent}")) + $"/free{EmptyPct(ts.World,t)}";
            string W30Fleet() => $"companions=[{string.Join(',',ts.Rules.Deck.CompanionPool())}] posts=[{string.Join(',',ts.World.FlagshipCabinPersonIds)}] "
                + $"ships=[{string.Join(',',ts.Bot.PlayerFleet.ShipInstanceIds.Where(i=>i!=Uw4Constants.NO_SHIP).Select(i=> {
                    var s=ts.World.Ships[i];return $"{i}/{s.ShipTypeId}/C{s.CaptainPersonId}/crew{s.SailorCount}/water{s.Water}/food{s.Food}/eagle{ShipyardRules.FigureheadOf(s)}"; }))}]";
            bool W30OnlyOwners() {
                var rows=ts.World.Towns[83].ForceShares;
                return rows.All(s=>s.ForceId is 3 or 16 or 26)
                    &&rows.Count(s=>s.ForceId==3&&s.SharePercent>0)==1
                    &&rows.Count(s=>s.ForceId==16&&s.SharePercent>0)==1;
            }
            bool W30True99() => W30OnlyOwners()&&Pct(ts.World,83,3)==99&&Pct(ts.World,83,16)==1&&EmptyPct(ts.World,83)==0
                &&ts.World.Forces[16].CapitalTownId!=83&&ts.World.Forces[16].CapitalTownId!=98&&SchemeRules.State(ts.World,3,16)==2;
            void W30Stop(string why) => throw new InvalidOperationException("[W30 STOP] "+why);
            void W30VisibleReports(int t) {
                var lines=ts.Session.DialogLog;
                string port=ts.World.TownStatics[83].Name;
                string force=ts.Rules.Schemes.ForceName(16);
                var tail=new List<Uw4.Core.Dialogue.DialogLine>();
                for(int i=lines.Count-1;i>=0&&lines[i].Seq>w30DialogSeq;i--)tail.Add(lines[i]);
                foreach(var line in tail.AsEnumerable().Reverse()
                   .Where(x=>(port.Length>0&&x.ShownText.Contains(port,StringComparison.Ordinal))
                      ||(force.Length>0&&x.ShownText.Contains(force,StringComparison.Ordinal))))
                    LogM($"[W30] visible report by T{t} seq={line.Seq}/msg={line.MsgId}: {line.ShownText}");
                if(lines.Count>0)w30DialogSeq=lines[^1].Seq;
            }

'''+k)
    k='''            void BuyOutF16Complete(int pId, int reserveGold = 48000)
            {
                if (ts.World.Forces[16].CapitalTownId == 98) return;'''
    text=once(text,k,k+r'''
                if(pId==83&&w30First83&&w30Applied)
                {
                    if(ts.CurrentTown!=83||!ts.IsInTownIdle()||!W30True99())
                        W30Stop($"same-dock repeated call saw changed residual; no extra ticket {W30Rows(83)}");
                    LogM($"[W30] original outer re-entry suppressed only on first contiguous T83 visit; {W30Rows(83)}");
                    return;
                }''')
    k='''                    CrackUpcomingFullPorts();
                    int ep = Pct(ts.World, pId, 16);'''
    text=once(text,k,k+r'''
                    if(pId==83&&w30First83&&w30Applied)
                    {
                        if(!W30True99())W30Stop($"original final Crack housekeeping changed T83 residual {W30Rows(83)}");
                        break; // keep this existing Crack call; ordinary W29 breaks here once enemy share is zero
                    }''')
    k='''                            if (useMil) ts.InvestMilitary(bags, $"精算買斷F16(軍{bags}袋) T{pId}");
                            else ts.InvestCommercial(bags, $"精算買斷F16(商{bags}袋) T{pId}");'''
    text=once(text,k,r'''                            bool w30Final = pId==83&&w30First83&&!w30Applied&&ep>0&&floor==0&&bags==removable;
                            int oldBags=bags;
                            int ours=Pct(ts.World,pId,3);
                            bool w30Native=w30Final&&ts.CurrentTown==83&&ts.IsInTownIdle()&&W30OnlyOwners()
                                &&ts.World.Forces[16].CapitalTownId is not (83 or 98)
                                &&SchemeRules.State(ts.World,3,16)==2&&ours>0&&ours+ep+emp==100
                                &&99-ours>0&&99-ours==oldBags-1;
                            uint oldTick=ts.Tick;
                            if(w30Native) {
                                bags=99-ours;
                                LogM($"[W30] ordinary final {(useMil?"military":"commercial")} ticket original={oldBags} cap={bags} step={step} pre={W30Rows(83)} {W30Fleet()}");
                            } else if(w30Final) {
                                LogM($"[W30] first contiguous T83 final ticket not safely cappable; no intervention and no retry {W30Rows(83)} original={oldBags}");
                                w30First83=false;
                            }
                            int bought=useMil?ts.InvestMilitary(bags,$"精算買斷F16(軍{bags}袋) T{pId}")
                                :ts.InvestCommercial(bags,$"精算買斷F16(商{bags}袋) T{pId}");
                            if(w30Native)
                            {
                                LogM($"[W30] native final ticket type={(useMil?"military":"commercial")} requested={bags} confirmed={bought} dt={ts.Tick-oldTick} post={W30Rows(83)}");
                                if(bought!=bags||ts.Tick-oldTick!=48||ts.CurrentTown!=83||!ts.IsInTownIdle()||!W30True99())
                                    W30Stop("ordinary fiscal-day result did not give strict 99/1; do not adapt");
                                w30Applied=true;
                                var ds=ts.Session.DialogLog;
                                w30DialogSeq=ds.Count==0?-1:ds[^1].Seq;
                            }''')
    k='''            bool TrySailAndClearPort(int pId)
            {
                if (ts.CurrentTown != pId)'''
    text=once(text,k,r'''            bool TrySailAndClearPort(int pId)
            {
                int w30From=ts.CurrentTown;
                if (ts.CurrentTown != pId)''')
    k='''                        ts.DepartManual(true, $"清F16赴T{pId}");'''
    text=once(text,k,r'''                        if(w30Applied&&w30First83&&ts.CurrentTown==83)
                        {
                            if(pId!=53||!W30True99())W30Stop($"first departure not original T53 or residual not 99/1: next=T{pId} {W30Rows(83)}");
                            LogM($"[W30] T83 actual pre-departure first visit preserved {W30Rows(83)}; original next T{pId}; {W30Fleet()}");
                        }
                        ts.DepartManual(true, $"清F16赴T{pId}");
                        if(w30First83&&w30From==83&&ts.Bot.AtSea)
                        {
                            w30First83=false;
                            w30Departed=w30Applied;
                            if(w30Departed)
                            {
                                LogM($"[W30] native departed T83 to T{pId}; {W30Rows(83)}; {W30Fleet()}");
                                if(!W30True99())W30Stop("normal departure unexpectedly changed confirmed 99/1");
                            }
                        }''')
    k='''                RepairIfNeeded($"抵T{pId}修船");
                BuyOutF16Complete(pId, reserveGold: 32000);
                LogM($"清港 T{pId}({ts.World.TownStatics[pId].Name}) 完 | F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");'''
    text=once(text,k,r'''                if(pId==83&&!w30Seen83)
                {
                    w30Seen83=true;
                    w30First83=w30T84Anchor&&w30From==84&&ts.CurrentTown==83&&ts.IsInTownIdle()
                        &&ts.World.Forces[16].CapitalTownId is not (83 or 98)&&SchemeRules.State(ts.World,3,16)==2;
                    LogM($"[W30] first F16 buyout-phase T83 reached from T{w30From}; candidate={w30First83} {W30Rows(83)}");
                }
                if(w30Departed&&pId is (53 or 52 or 51)) {
                    LogM($"[W30] normal T{pId} dock: T83 {W30Rows(83)} T50 {W30Rows(50)}");
                    W30VisibleReports(pId);
                }
                RepairIfNeeded($"抵T{pId}修船");
                BuyOutF16Complete(pId, reserveGold: 32000);
                LogM($"清港 T{pId}({ts.World.TownStatics[pId].Name}) 完 | F16=[{string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");
                if(pId==84&&!w30T84Anchor&&!w30Seen83)
                {
                    w30T84Anchor=ts.Tick==43490&&ts.Ops==13989068&&ts.CurrentTown==84&&ts.IsInTownIdle()
                        &&Pct(ts.World,84,16)==0&&Pct(ts.World,83,16)==87&&ts.World.Forces[16].CapitalTownId==50;
                    LogM($"[W30] W29 T84 anchor matched={w30T84Anchor} T84 {W30Rows(84)} T83 {W30Rows(83)}");
                }
                if(w30Departed&&pId is (53 or 52 or 51)) {
                    LogM($"[W30] normal T{pId} complete: T83 {W30Rows(83)} T50 {W30Rows(50)}");
                    W30VisibleReports(pId);
                }''')
    k='''                if (SchemeRules.State(ts.World, 3, 16) == 0 && allReachable && totalF16Pct <= 30)
                    nextTarget = -1;

                if (nextTarget >= 0)'''
    text=once(text,k,r'''                if (SchemeRules.State(ts.World, 3, 16) == 0 && allReachable && totalF16Pct <= 30)
                    nextTarget = -1;

                if(w30Applied&&w30First83&&ts.CurrentTown==83&&nextTarget!=53)
                    W30Stop($"normal policy selected T{nextTarget} instead of baseline T53; do not choose another port for it");
                if (nextTarget >= 0)''')
    k='                if (nextTarget < 0 && Pct(ts.World, ts.CurrentTown, 16) > 10)'
    text=once(text,k,'''                if(w30Applied&&w30First83&&ts.CurrentTown==83&&!W30True99())
                    W30Stop("first dock stock changed before original target selection; no additional buyout");
'''+k)
    k='            LogM("★★★庫恩商會 F16 正式解散！！★★★");'
    text=once(text,k,k+r'''
            if(w30Applied)
            {
                LogM($"[W30] original F16 native dissolution, T83 {W30Rows(83)} T50 {W30Rows(50)}");
                W30VisibleReports(ts.CurrentTown);
            }''')
    k='            if(ts.CurrentTown!=47||ts.Tick!=46461||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed'
    text=once(text,k,r'''            // The legacy W26 research timestamp is exact unless the one W30 native 99/1 ticket really applied.
            // All actual E263/T84 game and resource guards below are unchanged. W29 later weather gate is untouched.
            LogM($"[W30] E263 timing control applied={w30Applied} actual={ts.Tick} baseline=46461");
            if(ts.CurrentTown!=47||(!w30Applied&&ts.Tick!=46461)||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed''')
    return text
def adjust(stage):
    f=stage/'CampaignSeaEastEnd.cs'
    f.write_text(edit(f.read_text()))
    assert sha(f.read_bytes())=='ef0218c244f8a60ca5189d6404148b01ca7073f6d67fc77778ef0417896ab7e9'
    changed=[p.name for p in files if (stage/p.name).read_bytes()!=p.read_bytes()]
    assert changed==['CampaignSeaEastEnd.cs'],changed
p=here.parent/'w27'/'w11-seeds.py'
assert sha(p.read_bytes())=='d9a58417886969739ca645112e4c867176c030b38a9c2be7e199d5f69c0ef865'
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'    s.write_text(orig.replace(key,\'Seed = uint.Parse(Environment.GetEnvironmentVariable("BOT02_TITLE_SEED")!), Round2 = true\'))','    assert key in orig')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
sys.argv[4:]=['503003']
exec(compile(s,str(p),'exec'))
