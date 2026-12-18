#!/usr/bin/env python3
"""W31: one exact W29 normal-play comparison, earlier Havana sailing once receipt-funded."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'w31-havana.py exact-W29 pinned-game new-isolated-stage'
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
def edit_tape(s):
    s=once(s,'    public bool AutoRepairBeforeDepart { get; set; } = false;',
      '    internal bool W31EarlyDeparture { get; set; }\n    public bool AutoRepairBeforeDepart { get; set; } = false;')
    s=once(s,'''    /// <summary>在交易所(1)商業投資（一次最多 20 點，自動分次投完）。</summary>
    public int InvestCommercial(int totalBags, string doing = "商業投資")''','''    public readonly record struct CommercialReceipt(uint BeforeTick, uint AcceptedTick, int Op, int Bags,
        int Step, int Amount, long GoldBefore, uint GoldAfter, long? NativeAcknowledgement);
    /// <summary>在交易所(1)商業投資（一次最多 20 點，自動分次投完）。</summary>
    public int InvestCommercial(int totalBags, string doing = "商業投資", Action<CommercialReceipt>? paid = null)''')
    s=once(s,'''            Submit(new CommercialInvest(step * maxBags), $"{doing} {maxBags} 點（單價 {step}）");
            ClearDialogs();
            if (Session.Pending.Screen == ScreenId.TradeMenu)''','''            uint preTick = paid == null ? 0 : Tick;
            long preGold = paid == null ? 0 : Gold;
            var history = paid == null ? null : Session.DialogLog;
            long last = history != null && history.Count > 0 ? history[^1].Seq : -1;
            int first = history?.Count ?? 0;
            var r = Submit(new CommercialInvest(step * maxBags), $"{doing} {maxBags} 點（單價 {step}）");
            ClearDialogs();
            if (paid != null && r.Ok)
            {
                long? acknowledgement = Session.DialogLog.Skip(first).FirstOrDefault(d=>d.Seq>last&&d.MsgId==889)?.Seq;
                paid(new CommercialReceipt(preTick, r.Tick, r.N, maxBags, step, step*maxBags, preGold, r.Gold, acknowledgement));
            }
            if (Session.Pending.Screen == ScreenId.TradeMenu)''')
    return s
def edit_caribbean(s):
    s=once(s,'''        LogM("哈瓦那先行");
        if(SchemeRules.State(ts.World,3,19)!=2) {
            ts.SendDiplomacyLetter(4,19,1,"F19先宣戰");
            CampaignMed.BuyAllEmptySharesCheapest(ts,61,reserveGold:20000);
            for(int i=0;i<10&&SchemeRules.State(ts.World,3,19)!=2;i++)ts.InvestCommercial(20,"同步開發哈瓦那");
        }''','''        LogM("哈瓦那先行");
        bool w31Anchor = ts.CurrentTown==61&&ts.Tick==13762&&ts.Ops==13148131&&ts.IsInTownIdle()
            &&SchemeRules.State(ts.World,3,19)==0&&ts.Session.Screen.TownInfo is { TownId:61 };
        int MonthKey(uint tick)
        {
            var cal=Uw4.Core.Time.Calendar.At(tick);
            return cal.DayIndex/365*12+cal.MonthIndex;
        }
        int LowerCommercial(int value, long receipts)
        {
            // Same f65 conversion tiers, take the worst legal band step (20); never count unpaid/NPC/military money.
            while(receipts>0&&value<9999)
            {
                int band=value/1000+1, unit=20*band;
                int points=(int)Math.Min(band*1000-value,Math.Max(1L,receipts/unit));
                value+=points;
                receipts-=(long)points*unit;
            }
            return Math.Min(9999,value);
        }
        string HavanaInfo()
        {
            var v=ts.Session.Screen.TownInfo;
            return v is { TownId:61 } ? $"C={v.EconomyDev} M={v.MilitaryDev} month={v.Month} day={v.Day} yard={v.FacilityOpen[2]}" : "native T61 town panel unavailable";
        }
        int receiptMonth=MonthKey(ts.Tick);
        long currentReceipts=0;
        int nativeTickets=0;
        void Rollover(uint tick)
        {
            int m=MonthKey(tick);
            if(receiptMonth==m)return;
            LogM($"[W31] month changed {receiptMonth}->{m}; cleared already-converted eligible gold={currentReceipts}; {HavanaInfo()}");
            receiptMonth=m;
            currentReceipts=0;
        }

        LogM($"[W31] first T61 W29 anchor={w31Anchor}; {HavanaInfo()}");
        if(SchemeRules.State(ts.World,3,19)!=2) {
            uint k4BeforeT=ts.Tick;
            long k4BeforeGold=ts.Gold;
            int k4Start=ts.Session.DialogLog.Count;
            ts.SendDiplomacyLetter(4,19,1,"F19先宣戰");
            var k4Ack=ts.Session.DialogLog.Skip(k4Start).FirstOrDefault(d=>d.MsgId==1315);
            bool w31NativeK4=k4Ack!=null&&ts.Tick==k4BeforeT+48&&k4BeforeGold-ts.Gold==1000;
            LogM($"[W31] native K4 confirmed={w31NativeK4} msg={k4Ack?.MsgId} seq={k4Ack?.Seq} before={k4BeforeT} elapsed={ts.Tick-k4BeforeT} goldDelta={k4BeforeGold-ts.Gold}");
            CampaignMed.BuyAllEmptySharesCheapest(ts,61,reserveGold:20000);
            LogM($"[W31] original signing complete; {HavanaInfo()} (mixed initial helper receipts deliberately excluded)");
            receiptMonth=MonthKey(ts.Tick);
            for(int i=0;i<10&&SchemeRules.State(ts.World,3,19)!=2;i++)
            {
                Rollover(ts.Tick);
                var v=ts.Session.Screen.TownInfo;
                if(w31Anchor&&w31NativeK4&&currentReceipts>0&&ts.CurrentTown==61&&ts.IsInTownIdle()
                    &&SchemeRules.State(ts.World,3,19)==0&&v is { TownId:61 }&&v.FacilityOpen[2]
                    &&TownQueries.RegionOf(ts.World,61)==6)
                {
                    int lowerC=LowerCommercial(v.EconomyDev,currentReceipts);
                    int yearAsOfNow=receiptMonth/12;
                    int lowerThreshold=30*yearAsOfNow+(lowerC+v.MilitaryDev/2)/5;
                    LogM($"[W31] before original next ticket {i+1}, observed receipts={currentReceipts}, next-calendar-month conservative C={lowerC} M={v.MilitaryDev} yearsNow={yearAsOfNow} type3-threshold={lowerThreshold}/500; {HavanaInfo()}");
                    if(lowerThreshold>=500)
                    {
                        ts.W31EarlyDeparture=true;
                        LogM($"[W31] APPLIED break before original ticket {i+1}; this run paid {nativeTickets} native receipts; no claim of W29 actual ticket count");
                        break;
                    }
                }
                TapeSession.CommercialReceipt? receipt=null;
                ts.InvestCommercial(20,"同步開發哈瓦那",observed=>receipt=observed);
                Rollover(ts.Tick);
                if(receipt is { } r)
                {
                    bool paid=r.NativeAcknowledgement.HasValue&&r.Bags is >=1 and <=20&&r.Step>0
                        &&r.Amount==r.Bags*r.Step&&ts.Tick==r.BeforeTick+48
                        &&ts.CurrentTown==61&&ts.Session.Screen.TownInfo is {TownId:61};
                    bool attributable=paid&&MonthKey(r.BeforeTick)==receiptMonth&&MonthKey(r.AcceptedTick)==receiptMonth;
                    if(paid)nativeTickets++;
                    if(attributable)currentReceipts+=r.Amount;
                    LogM($"[W31] actual loop ticket {i+1} op={r.Op}, ticks={r.BeforeTick}/{r.AcceptedTick}/{ts.Tick}, seq889={r.NativeAcknowledgement}, bags={r.Bags} step={r.Step} submitted={r.Amount} gold={r.GoldBefore}->{r.GoldAfter}->{ts.Gold} provenNative={paid} creditedThisCalendarMonth={attributable}, eligible total={currentReceipts}; {HavanaInfo()}");
                }
                else LogM($"[W31] actual loop ticket {i+1} no receipt (not counted)");
            }
        }
        LogM($"[W31] exiting first T61 early={ts.W31EarlyDeparture} observedTickets={nativeTickets}; {HavanaInfo()}");''')
    s=once(s,'''            if(ts.CurrentTown!=p){ts.DepartManual(true,"逆向清港");sail.SailToPort(p,mode,40,"直攻T"+p);}

            var cfg''','''            if(ts.CurrentTown!=p){ts.DepartManual(true,"逆向清港");sail.SailToPort(p,mode,40,"直攻T"+p);}
            if(p==64)
            {
                LogM($"[W31] arrived original first T64 before any purchase, early={ts.W31EarlyDeparture}");
                if(ts.CurrentTown!=64||!ts.IsInTownIdle()||SchemeRules.State(ts.World,3,19)!=2)
                    throw new InvalidOperationException("[W31 STOP] original T64 did not dock with native K4 war active; no wait or rescue/buyout");
            }

            var cfg''')
    s=once(s,'''        for(int j=0;j<24 && !ts.Rules.Shipyard.StandardShipChoices(61).Any(x=>x.ShipTypeId==3);j++){ts.InvestCommercial(20,"哈瓦那解鎖砲艦");if(j%2==1)ts.InvestMilitary(20,"哈瓦那解鎖砲艦");}''','''        bool w31Build3=ts.CurrentTown==61&&ts.Session.Screen.TownInfo is { TownId:61 } && ts.Rules.Town.IsFacilityOpen(61,2)
            &&ts.Rules.Shipyard.StandardShipChoices(61).Any(x=>x.ShipTypeId==3);
        LogM($"[W31] second T61 after unchanged recruitment/signing before any development recovery: model of actual native menu type3={w31Build3}; {HavanaInfo()}");
        if(!w31Build3)
            throw new InvalidOperationException("[W31 STOP] second T61 no type 3 standard hull; no additional development or funding rescue");
        // Original next operation is unchanged; W31 never enters W29's now-unnecessary fallback development loop.''')
    return s
def edit_part2(s):
    s=once(s,'''        for (int d = 0; d < 35 && ts.Gold < 29000; d++)
            ts.RestAtInn($"哈瓦那等月底稅收湊購3型船打幽靈船({ts.Gold:N0}/29,000)");
        int wantBuy3 = Environment.GetEnvironmentVariable("R5G") switch { "light"=>2, "heavy"=>4, _=>3 };
        BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: wantBuy3, $"購{wantBuy3}艘3型船(幽靈船)");
        int curFleetCnt = ts.Bot.PlayerShips.Count();
        var combatIds = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(1).Take(curFleetCnt - 1).Select(x => (int)x).ToArray();
        LogM($"{curFleetCnt - 1} 艘 3 型船買妥 ids={string.Join(',', combatIds)}");''','''        if(ts.Gold<29000)
            throw new InvalidOperationException("[W31 STOP] second Havana insufficient gold at original buying point; no funding wait");
        int wantBuy3 = Environment.GetEnvironmentVariable("R5G") switch { "light"=>2, "heavy"=>4, _=>3 };
        if(wantBuy3!=3||ts.CurrentTown!=61||ts.Bot.PlayerShips.Count()!=1)
            throw new InvalidOperationException("[W31 STOP] second Havana original 3-hull/one remaining flagship guard drifted");
        var originalFlag=ts.Bot.PlayerFleet.ShipInstanceIds[0];
        BuyShipsAtCurrentPort(ts, shipTypeId: 3, count: wantBuy3, $"購{wantBuy3}艘3型船(幽靈船)",w31Havana:true);
        int curFleetCnt = ts.Bot.PlayerShips.Count();
        var combatIds = ts.Bot.PlayerFleet.ShipInstanceIds.Skip(1).Take(curFleetCnt - 1).Select(x => (int)x).ToArray();
        if(curFleetCnt!=4||ts.Bot.PlayerFleet.ShipInstanceIds[0]!=originalFlag||combatIds.Length!=3
            ||combatIds.Distinct().Count()!=3||combatIds.Any(id=>id==escortShipId||ts.World.Ships[id].ShipTypeId!=3))
            throw new InvalidOperationException("[W31 STOP] original shipyard did not actually buy three distinct type 3 hulls");
        LogM($"{curFleetCnt - 1} 艘 3 型船買妥 ids={string.Join(',', combatIds)}");''')
    s=once(s,'    public static void BuyShipsAtCurrentPort(TapeSession ts, int shipTypeId, int count, string doing)',
    '    public static void BuyShipsAtCurrentPort(TapeSession ts, int shipTypeId, int count, string doing, bool w31Havana = false)')
    s=once(s,'''            int row = list.FindIndex(z => z.ShipTypeId == shipTypeId);
            if (row < 0) throw new InvalidOperationException($"{doing}：T{ts.CurrentTown} 買不到船型 {shipTypeId}");''','''            int row = list.FindIndex(z => z.ShipTypeId == shipTypeId);
            if(w31Havana)
            {
                var view=ts.Session.Screen.ShipSelect;
                var native=view?.Rows.SingleOrDefault(x=>x.Index==row&&x.ShipTypeId==3&&x.Enabled);
                Console.WriteLine($"[W31] T61 native standard shipyard menu t={ts.Tick} n={ts.Ops} ship {i+1}/{count} mode={view?.Kind} row={row} enabled={native!=null} price={native?.PriceText}");
                if(ts.CurrentTown!=61||view?.Kind!=ShipSelectKind.BuyStandard||native==null)
                    throw new InvalidOperationException("[W31 STOP] current native yard screen not listing enabled type 3; no funds or retry");
            }
            if (row < 0) throw new InvalidOperationException($"{doing}：T{ts.CurrentTown} 買不到船型 {shipTypeId}");''')
    s=once(s,'''            if (ts.Session.Pending.Kind != PendingKind.YesNo)
            {
                // 現金不足無法購買：乾淨退回買船選單''','''            if (ts.Session.Pending.Kind != PendingKind.YesNo)
            {
                if(w31Havana)throw new InvalidOperationException("[W31 STOP] native type 3 quote did not allow original confirm");
                // 現金不足無法購買：乾淨退回買船選單''')
    return s
def edit_end(s):
    k='            if(ts.CurrentTown!=47||ts.Tick!=46461||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed'
    return once(s,k,'''            // W31 only releases the legacy research clock after actual receipts lawfully triggered the earlier T61 departure.
            LogM($"[W31] E263 clock actual={ts.Tick} vs W29=46461, receipt-funded early exit={ts.W31EarlyDeparture}");
            if(ts.CurrentTown!=47||(!ts.W31EarlyDeparture&&ts.Tick!=46461)||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed''')
edits={'CampaignCaribbean.cs':edit_caribbean,'CampaignCaribbeanPart2.cs':edit_part2,'CampaignSeaEastEnd.cs':edit_end,'TapeSession.cs':edit_tape}
want_cs={'CampaignCaribbean.cs': 'a286b0edb605d581e9ac179efb2f55f80e7dbc3249947156b92263f0393c3c5e', 'CampaignCaribbeanPart2.cs': '4e956f510160a4e97826f7128efa5cd49037c24a173e071deafd2a7c782315a4', 'CampaignSeaEastEnd.cs': '534213a3c59c182e68904c66ec4d90d329937e018e1b97404e63014bd39b0495', 'TapeSession.cs': 'f9be95b6172e9826f4192410aac4e8c697e931bed0796b216e4d123403ae6c2a'}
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

