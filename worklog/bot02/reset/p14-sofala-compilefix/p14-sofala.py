#!/usr/bin/env python3
"""One W29 title-derived short Sofala P14 pilot. Not a full game comparison."""
import hashlib,subprocess,sys
from pathlib import Path
assert len(sys.argv)==4, 'p14-sofala.py exact-W29 pinned-game new-isolated-stage'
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
scout=r"""
internal sealed class P14SofalaScout
{
    private const int T34=34, P14=14, F12=12, NoShip=Uw4Constants.NO_SHIP;
    private const uint StopAt=7600, CloseWindow=7200;
    private readonly TapeSession _ts;
    private readonly uint _start;
    private readonly int _proxy, _firstEvent;
    private readonly string _mainAtStart, _stats;
    private readonly string _f12Name;
    private bool _match;
    private readonly List<(int F,int Captain,int Id,int Remaining,uint At)> _unconfirmed=new();
    private int[] _p16=Array.Empty<int>(), _p27=Array.Empty<int>();
    private string[] _n16=Array.Empty<string>(), _n27=Array.Empty<string>();
    private int _seqMark;
    private bool _warBefore;
    private uint? _northUnitStart, _provedMonthTick;
    private bool _monthYes, _provedMonthInput;
    private int _lastCap, _lastF12Share, _lastLedgerExpense=-1, _lastLedgerRevenue=-1;
    private long _paid;
    private int _stock3, _stock4;
    private readonly List<int> _first=new(), _second=new();
    private static readonly int[] Guns={9,10,11,17};
    private World W=>_ts.World;
    private GameSession S=>_ts.Session;
    private bool HeldP(int item)=>(W.Items[item].Flags&DeckRules.PlayerHeldFlag)!=0;
    private bool On(ScreenId screen)=>S.Pending.Screen==screen;
    private int[] MainIds()=>_ts.Bot.PlayerFleet.ShipInstanceIds.Where(x=>x!=NoShip).Select(x=>(int)x).ToArray();
    private int Share(int town,int faction)=>_ts.Rules.Town.GetForceShare(town,faction);
    private int[] Docked()=>_ts.Rules.Shipyard.DockedShips(T34).ToArray();
    private string MainGuard()=>string.Join(";",new[]{9,8}.Select(id=>{
        var s=W.Ships[id];
        return $"{id}/{s.ShipTypeId}/{s.Name}/{s.Durability}/{s.MaxDurability}/{s.CaptainPersonId}/{s.SailorCount}/{s.EquipmentFlags}/{s.SpecialFlags}/{s.CannonId}/{s.DockedTownId}/{string.Join(',',s.SailConfig)}/{string.Join(',',s.RoomTypes)}/{string.Join(',',s.CargoSlots.Select(c=>$"{c.CommodityId}/{c.Grade}"))}";
    }))+" roles="+string.Join(',',W.FlagshipCabinPersonIds);
    private (int W9,int F9,int W8,int F8) Stores()=>(W.Ships[9].Water,W.Ships[9].Food,W.Ships[8].Water,W.Ships[8].Food);
    private void Need(bool ok,string why)
    {
        if(!ok)throw new InvalidOperationException($"[P14 STOP] t={_ts.Tick} n={_ts.Ops} T{_ts.CurrentTown} screen={S.Pending.Screen}/{S.Pending.Kind}/q{S.Pending.MsgId} paid={_paid}: {why}");
    }
    private void Act(PlayerAction a,string why){_ts.Submit(a,"P14原生 "+why);_ts.ClearDialogs();}
    private void Yes(bool yes,string why){_ts.Answer(yes,"P14原生 "+why);_ts.ClearDialogs();}
    private void Menu(ScreenId page,int option,PlayerAction action,string why)
    {
        Need(On(page)&&S.Pending.MenuOptions?.Any(r=>r.Index==option&&r.Enabled)==true,$"native enabled {page}[{option}] unavailable: {why}");
        Act(action,why);
    }
    private bool Q(int msg)=>On(ScreenId.YesNoDialog)&&S.Pending.Kind==PendingKind.YesNo
        &&S.Pending.MsgId==msg&&S.Screen.YesNo?.MsgId==msg;
    private static long Price(string s)
    {
        var digits=new string(s.Select(c=>c is >= '０' and <= '９'?(char)(c-65248):c)
            .Where(c=>c is >= '0' and <= '9').ToArray());
        return long.TryParse(digits,out long g)?g:-1;
    }
    private void Budget(long cost,uint dayTicks,long reserve)
    {
        Need(cost>0&&_paid+cost+reserve<=500000&&_ts.Gold>=cost+reserve
            &&_ts.Tick+dayTicks<=_start+240,"normal quote exceeds discretionary 500k or 240-clock cap");
    }
    private P14SofalaScout(TapeSession ts)
    {
        _ts=ts;_start=ts.Tick;_firstEvent=S.PlayedEvents.Count;_mainAtStart=MainGuard();
        _proxy=ts.Rules.Proxy.FreeFleetSlot();_f12Name=ts.Rules.Context.Texts.ForceDisplayName(W,F12);
        _stats=$"lead={ts.Rules.Proxy.Leadership(P14)} artillery={ts.Rules.Ability.GetPersonStat(P14,6,5,0)} state={W.GetPerson(P14).State}";
    }
    private bool Candidate()=>W.GetPerson(P14).State==0&&W.GetPerson(P14).ForceId==W.PlayerForceId
        &&!W.FlagshipCabinPersonIds.Contains((byte)P14)&&MainIds().All(id=>W.Ships[id].CaptainPersonId!=P14)
        &&_ts.Rules.Proxy.CandidateCommanders().Contains(P14)&&_ts.Rules.Deck.CompanionPool().Contains(P14)
        &&_ts.Rules.Proxy.Leadership(P14)>=150&&_ts.Rules.Ability.GetPersonStat(P14,6,5,0)>=301
        &&_ts.Rules.Shipyard.CaptainRefusalLine(P14)==null;
    private void Protect((int W9,int F9,int W8,int F8) before,bool nativeRemodel=false)
    {
        var after=Stores();
        Need(MainGuard()==_mainAtStart&&S.PlayedEvents.Count==_firstEvent,"original hulls, crew, officer posts or events changed during setup");
        if(nativeRemodel)
        {
            Need(before.W9+before.W8==after.W9+after.W8&&before.F9+before.F8==after.F9+after.F8,
                "ordinary refit did not conserve both main water and food totals");
            Console.WriteLine($"[P14] native refit redistributed main fleet only: {before}->{after}, totals={after.W9+after.W8}/{after.F9+after.F8}");
        }
        else Need(before==after,$"original stores changed outside the two normal refits: {before}->{after}");
    }
    private void Yard()
    {
        Act(new EnterFacility(2),"enter original town shipyard");
        if(Q(947))Yes(false,"decline any original auto-repair; no repairs purchased");
        Need(On(ScreenId.ShipyardMenu),"ordinary shipyard menu missing");
    }
    private void ActiveStock()
    {
        Menu(ScreenId.ShipyardMenu,0,new SelectShipyardMenu(0),"buy");
        Menu(ScreenId.ShipyardBuyMenu,0,new SelectShipyardBuyMenu(0),"standard hull stock");
        Need(On(ScreenId.ShipSelectView)&&S.Screen.ShipSelect is {Kind:ShipSelectKind.BuyStandard},"no ordinary standard stock");
    }
    private void LeaveStock()
    {
        if(On(ScreenId.ShipSelectView))Act(new SelectShipSlot(-1),"close standard selector");
        Menu(ScreenId.ShipyardBuyMenu,2,new SelectShipyardBuyMenu(2),"leave standard submenu");
    }
    private int StockPrice(int type)
    {
        var row=S.Screen.ShipSelect?.Rows.SingleOrDefault(x=>x.Enabled&&x.ShipTypeId==type);
        var rule=_ts.Rules.Shipyard.StandardShipChoices(T34).SingleOrDefault(x=>x.Enabled&&x.ShipTypeId==type);
        long g=row==null?-1:Price(row.PriceText);
        Need(g>0&&g<=500000&&rule!=null&&rule.Price==g,$"visible type {type} stock/price did not match source calculation");
        return (int)g;
    }
    private long ProjectRefit()
    {
        var spec=_ts.Rules.Shipyard.BuildableSpecs(T34,4).Single(x=>x.Id==3);
        byte[] old=spec.DefaultCabins.Select(c=>(byte)(c==23?24:c)).ToArray(), after=old.ToArray();
        foreach(int c in Guns)after[c]=8;
        byte[] sail=spec.DefaultRigging.Select(c=>(byte)c).ToArray();
        Need(old.Count(b=>b==8)==0&&after.Count(b=>b==8)==4
            &&ShipyardRules.PrepDays(sail,spec.BaseHullFlags,old,spec.BaseCannonId,sail,spec.BaseHullFlags,after,spec.BaseCannonId)==2,
            "standard type3 layout does not support the exact 4 rooms / 2 days");
        return _ts.Rules.Shipyard.AdjustShipPriceByMarket(T34,_ts.Rules.Shipyard.CannonValue(spec.BaseCannonId,after)-_ts.Rules.Shipyard.CannonValue(spec.BaseCannonId,old));
    }
    private void Contract(long reserves)
    {
        int fac=_ts.Rules.Town.IsFacilityOpen(T34,6)?6:7;
        Act(new EnterFacility(fac),"native T34 contract office");
        Menu(ScreenId.PalaceMenu,0,new ChooseMenuItem(0),"normal port contract");
        int one=S.Pending.Step;
        Need(On(ScreenId.InvestmentPadView)&&S.Pending.Kind==PendingKind.Amount&&one>0&&S.Pending.MaxAmount>=one,
            "1% availability and payment not shown on native investment pad");
        Budget(one,48,reserves);
        var t=_ts.Tick;long gold=_ts.Gold;int receiptStart=S.DialogLog.Count;
        Need(S.DialogLog.Reverse().Take(8).Any(x=>x.MsgId==1351&&Price(x.ShownText)==one),
            "real 1351 one-bag quote does not match visible native step");
        try{Act(new CommercialInvest(one),"pay exactly one native percent");}
        finally{PayReceipt("contract",one,gold,receiptStart,1354);}
        Need(Share(T34,W.PlayerForceId)==1&&_ts.Rules.Proxy.OrderTownRefusal(4,T34)==null&&_ts.Tick==t+48,
            "normal paid contract did not yield exactly one selectable T34 percent or one day");
        Need(On(ScreenId.PalaceMenu),"contract did not return to regular palace menu");
        Act(new LeaveFacility(),"leave contract office");
        Need(_ts.IsInTownIdle(),"contract exit not normal T34 street");
        Console.WriteLine($"[P14] native 1% tick={t}->{_ts.Tick} amount={one} treasury={gold}->{_ts.Gold} direct-total={_paid}");
    }
    // Log raw cash motion separately from the only modeled direct receipt. Do not net a
    // normal month credit/debit against the cap. If exact gross cannot be shown, stop.
    private void PayReceipt(string label,long quote,long before,int firstSeqIndex,int msg)
    {
        var lines=S.DialogLog.Skip(firstSeqIndex).ToArray();
        var rc=lines.Where(x=>x.MsgId==msg&&(msg!=1467||x.Answer==true)).ToArray();
        long moved=before-_ts.Gold;
        if(rc.Length==1)_paid+=quote;
        Console.WriteLine($"[P14 PAY] {label} q{msg} seq={string.Join(',',rc.Select(x=>x.Seq))} direct={(rc.Length==1?quote:0)} rawNet={moved} t={_ts.Tick} n={_ts.Ops} direct-total={_paid}");
        Need(rc.Length==1&&moved==quote&&_paid<=500000,
            "native acknowledged payment and gross treasury movement did not agree; no further spending");
    }
    private int Buy(int type,long reserves)
    {
        ActiveStock();int price=StockPrice(type);
        Need(price==(type==3?_stock3:_stock4),"native ship price moved since pre-payment quotes; no deviation");
        Budget(price,0,reserves);
        int row=S.Screen.ShipSelect!.Rows.Single(x=>x.ShipTypeId==type&&x.Enabled).Index;
        var ids=MainIds();uint t=_ts.Tick;long g=_ts.Gold;
        Act(new SelectShipSlot(row),$"real stock type{type} row {row}");
        Need(Q(257)&&_ts.Tick==t&&_ts.Gold==g,"normal stock purchase confirmation unavailable");
        Yes(true,$"accept stated {price} for one stock type{type}");
        _paid+=price;
        Need(On(ScreenId.TextPadView)&&_ts.Gold==g-price,"paid normal ship cost or naming frame differed");
        Act(new CancelTextPad(),"keep original standard ship name");
        Need(Q(310),"expected native stock naming confirmation");
        Yes(true,"confirm original stock name");
        var left=MainIds();
        Need(left.Length==ids.Length+1&&left.Take(ids.Length).SequenceEqual(ids)&&_ts.Tick==t&&On(ScreenId.ShipyardBuyMenu),
            "native stock purchase did not add exactly one hull to visible active fleet");
        int id=left[^1];
        Need(W.Ships[id].ShipTypeId==type&&W.Ships[id].SailorCount==0&&W.Ships[id].Water==0&&W.Ships[id].Food==0,
            "new normal stock ship is not unstaffed and unsupplied as expected");
        LeaveStock();
        Console.WriteLine($"[P14] purchase id={id} type={type} cost={price} t={_ts.Tick} n={_ts.Ops} direct-total={_paid}");
        return id;
    }
    private void DockBatch(IReadOnlyList<int> batch)
    {
        Menu(ScreenId.ShipyardMenu,4,new SelectShipyardMenu(4),"shipyard's own dock, never pier");
        Menu(ScreenId.DockMenu,0,new SelectDockMenu(0),"native swap board");
        foreach(int id in batch.Reverse())
        {
            var pane=S.Screen.DockShipSwap;
            int slot=pane?.FleetSlots.SingleOrDefault(r=>r?.ShipId==id)?.Slot??-1;
            Need(On(ScreenId.DockShipSwapView)&&pane?.ShowCrewButton==true&&slot>=2,"only the newly bought hull may be deposited");
            Act(new DockShipSwapOp("fleet_to_dock",slot),$"dock new hull {id}, no allocation");
        }
        var last=S.Screen.DockShipSwap;
        Need(last?.CanConfirm==true&&last.FleetSlots.Where(x=>x!=null).Select(x=>x!.ShipId).SequenceEqual(new[]{9,8}),"normal pre-commit left board not untouched main two ships");
        Act(new ConfirmDockShipSwap(),"commit new boats in native dock");
        Need(On(ScreenId.DockMenu)&&MainIds().SequenceEqual(new[]{9,8})&&batch.All(id=>Docked().Contains(id)),"normal dock deposit failed");
    }
    private void OpenCommander()
    {
        Need(Candidate()&&_ts.Rules.Proxy.FreeFleetSlot()==_proxy&&_ts.Rules.Proxy.CanAffordDeposit,"P14 no longer an eligible healthy unassigned commander or deposit unavailable");
        Menu(ScreenId.DockMenu,3,new SelectDockMenu(3),"native Form");
        Need(On(ScreenId.CaptainSelectView)&&S.Pending.Kind==PendingKind.Person
            &&S.Pending.PersonChoices?.Contains(P14)==true&&S.Screen.CaptainSelect?.Rows.Any(r=>r.PersonId==P14&&r.Leadership>=150)==true,
            "native candidate pane does not actually list selectable P14");
        Console.WriteLine($"[P14] native candidate P14 at t={_ts.Tick} n={_ts.Ops} {_stats}");
    }
    private void Refit(int id,int remaining)
    {
        Menu(ScreenId.ShipyardMenu,3,new SelectShipyardMenu(3),"native remodel selector");
        var choices=S.Pending.ShipChoices?.ToList();
        int i=choices?.FindIndex(x=>x.ShipId==id&&x.Enabled)??-1;
        Need(On(ScreenId.ShipSelectView)&&S.Screen.ShipSelect?.Kind==ShipSelectKind.Remodel&&i>=0&&Docked().Contains(id)&&_first.Contains(id),
            "only a docked original new type3 may be refitted");
        Act(new SelectShipSlot(i),$"remodel docked type3 id={id}");
        var old=S.Screen.Remodel;
        Need(On(ScreenId.DeckRemodelView)&&old!=null&&old.ShipId==id&&old.ShipTypeId==3
            &&old.Rooms.Count(x=>x==8)==0&&old.Rooms.Count>Guns.Max(),"incorrect original refit layout");
        foreach(int c in Guns)
        {
            for(int k=0;k<8&&S.Screen.Remodel?.Rooms[c]!=8;k++)
            {
                Need(On(ScreenId.DeckRemodelView)&&S.Screen.Remodel?.ShipId==id,"left native original draft while adjusting room");
                Act(new RemodelAction(c),$"normal cycle room {c} to cannon");
            }
            Need(S.Screen.Remodel?.Rooms[c]==8,"room did not natively cycle to cannon");
        }
        var plan=S.Screen.Remodel;
        Need(plan!=null&&plan.Days==2&&plan.CannonId==old!.CannonId&&plan.Hull==old.Hull&&plan.Sail.SequenceEqual(old.Sail)
            &&plan.Rooms.Select((x,k)=>x==(Guns.Contains(k)?8:old.Rooms[k])).All(x=>x),"native displayed plan is not exact four same-cannon rooms and two days");
        long q=plan!.Cost;uint t=_ts.Tick;long g=_ts.Gold;int mark=S.DialogLog.Count;var stores=Stores();
        Budget(q,96,remaining*ProjectRefit()+ProxyFleetRules.Deposit);
        Act(new ConfirmRemodel(),"request native final remodel quote");
        Need(Q(1467)&&_ts.Tick==t&&_ts.Gold==g&&Price(S.Screen.YesNo!.Text)==q,"actual native fee confirmation mismatch");
        try{Yes(true,$"accept exact {q}, two native days");}
        finally{PayReceipt("refit",q,g,mark,1467);}
        Need(_ts.Tick==t+96&&S.DialogLog.Skip(mark).Any(m=>m.MsgId==1467&&m.Answer==true)
            &&S.DialogLog.Skip(mark).Any(m=>m.MsgId==1490)&&W.Ships[id].RoomTypes.Count(x=>x==8)==4
            &&W.Ships[id].CannonId==old!.CannonId&&Docked().Contains(id),"refit did not settle four native cannon rooms, recorded payment and two days");
        Act(new SelectShipSlot(-1),"leave normal refit screen");
        Protect(stores,nativeRemodel:true);
        Console.WriteLine($"[P14] refit id={id} native charge={q} elapsed={_ts.Tick-t} treasury={g}->{_ts.Gold} direct-total={_paid}");
    }
    private void Form()
    {
        OpenCommander();
        Act(new SelectPerson(P14),"select genuine P14");
        Need(Q(272),"expected native P14 confirmation, no refusal");
        Yes(true,"confirm P14");
        Need(On(ScreenId.DockShipSwapView)&&S.Screen.DockShipSwap?.ShowCrewButton==false,"native Form has no player crew-allocation UI");
        foreach(int id in new[]{_second[0],_first[0],_first[1],_second[1],_second[2]})
        {
            var row=S.Screen.DockShipSwap?.DockSlots.FirstOrDefault(r=>r.ShipId==id);
            Need(row!=null,"specifically bought hull not on genuine local allocation board");
            Act(new DockShipSwapOp("dock_to_fleet",row!.Slot),$"assign genuine local hull {id}");
        }
        Need(EnemyGate()&&_ts.Rules.Proxy.OrderTownRefusal(4,T34)==null&&_ts.Rules.Proxy.FreeFleetSlot()==_proxy
            &&(W.Towns[T34].TownFlags&3)==3&&Share(T34,W.PlayerForceId)==1&&S.Screen.DockShipSwap?.CanConfirm==true,
            "native order authority, actual T34 target/share or five-hull permit absent before Form commit");
        Budget(ProxyFleetRules.Deposit,0,0);
        long before=_ts.Gold;uint t=_ts.Tick;
        Act(new ConfirmDockShipSwap(),"confirm five genuine dock stock hulls");
        AccountDeposit("after opening final shipboard Yes/No",before,0);
        Need(On(ScreenId.YesNoDialog)&&S.Pending.Kind==PendingKind.YesNo&&S.Pending.MsgId==null
            &&S.Screen.YesNo?.Text=="這樣可以嗎？","native Form final shipboard confirmation absent");
        try{Yes(true,"confirm true formation");}
        finally{AccountDeposit("after native Form Yes, before mandatory order",before,0);}
        try{Menu(ScreenId.ProxyOrderMenu,1,new ChooseMenuItem(1),"native mode 4 patrol");}
        finally{AccountDeposit("after native mode choice, before target",before,0);}
        Need(On(ScreenId.ProxyTownSelect)&&S.Pending.Kind==PendingKind.TargetPort&&S.Pending.PortChoices?.Contains(T34)==true,
            "T34 not currently a native map target");
        try{Act(new SelectProxyTown(T34),"give the native patrol order to T34");}
        finally{AccountDeposit("after native target returns to original flow",before,ProxyFleetRules.Deposit);}
        var native=W.Fleets[_proxy];
        Need(On(ScreenId.DockMenu)&&_ts.Tick==t&&_ts.Gold==before-ProxyFleetRules.Deposit
            &&native.CommanderPersonId==P14&&native.ActionOrderMode==4&&native.ActionTargetTownId==T34
            &&native.ShipInstanceIds.Select(x=>(int)x).SequenceEqual(new[]{_second[0],_first[0],_first[1],_second[1],_second[2]})
            &&native.ShipInstanceIds.All(id=>W.Ships[id].SailorCount==0&&W.Ships[id].Water==0&&W.Ships[id].Food==0)
            &&native.ShipInstanceIds.Select(id=>W.Ships[id].RoomTypes.Count(x=>x==8)).SequenceEqual(new[]{1,4,4,1,1}),
            "native formation/deposit exited without exact five boats, P14, and T34 mode4");
        Console.WriteLine($"[P14] formed t={_ts.Tick} n={_ts.Ops} fid={_proxy} p14={native.CommanderPersonId} mode=4 T34 ids={string.Join(',',native.ShipInstanceIds)} direct-total={_paid}");
    }
    private long _depositRecorded;
    private void AccountDeposit(string step,long before,long expect)
    {
        long debit=before-_ts.Gold;
        if(debit>_depositRecorded){_paid+=debit-_depositRecorded;_depositRecorded=debit;}
        Console.WriteLine($"[P14 PAY] {step} native treasury={before}->{_ts.Gold} directDeposit={debit} expected={expect} direct-total={_paid} t={_ts.Tick} n={_ts.Ops}");
        Need(debit==expect&&_paid<=500000,"observed deposit timing/amount did not match native Form order, or cap exceeded");
    }
    private bool EnemyGate()=>SchemeRules.State(W,3,F12)==2&&W.Forces[F12].CapitalTownId<W.Towns.Length
        &&(Enemy(16,47).Length!=0||Enemy(27,59).Length!=0);
    public static P14SofalaScout Setup(TapeSession ts,R2Options opt)
    {
        var p=new P14SofalaScout(ts);p.RunSetup(opt);return p;
    }
    private void RunSetup(R2Options opt)
    {
        Need(opt.Seed==503003&&_ts.Tick==4148&&_ts.CurrentTown==T34&&_ts.IsInTownIdle()
            &&MainIds().SequenceEqual(new[]{9,8})&&W.Ships[9].ShipTypeId==29&&W.Ships[8].ShipTypeId==27
            &&ShipyardRules.FigureheadOf(W.Ships[8])==114
            &&W.FlagshipCabinPersonIds[3]==13&&W.FlagshipCabinPersonIds[8]==15
            &&W.FlagshipCabinPersonIds[19]==22&&W.FlagshipCabinPersonIds[15]==24&&Candidate()
            &&_ts.Rules.Town.IsFacilityOpen(T34,2)&&(W.Towns[T34].TownFlags&3)==3
            &&(W.Towns[T34].TownFlags&RuinFacilityRules.TownFlagAngry)==0&&Docked().Length==0
            &&Share(T34,W.PlayerForceId)==0&&W.Towns[T34].ForceShares.Sum(x=>x.SharePercent)<100&&_proxy>=63&&EnemyGate(),
            "first native T34 prerequisite, actual war/F12 target, original officers/ships, healthy unassigned P14 or slot unavailable");
        var used=W.Fleets.SelectMany(f=>f.ShipInstanceIds).ToHashSet();
        Need(Enumerable.Range(8,Math.Min(W.Ships.Length,100)-8).Count(i=>!used.Contains((byte)i)&&W.Ships[i].MaxDurability==0)>=5,
            "fewer than five genuinely unused slots; no unrelated ship purchase");
        var stores=Stores();
        Console.WriteLine($"[P14] anchor t={_ts.Tick} n={_ts.Ops} {_stats} stores={stores} T34F12={Share(T34,F12)} rel={SchemeRules.State(W,3,F12)}");
        Yard();ActiveStock();_stock3=StockPrice(3);_stock4=StockPrice(4);
        long refit=ProjectRefit();
        long principal=2L*_stock3+3L*_stock4+2L*refit+ProxyFleetRules.Deposit;
        Need(refit>0&&principal<500000&&_ts.Tick==_start,"native quoted stocks / conservative refit estimate exceed budget");
        LeaveStock();Menu(ScreenId.ShipyardMenu,5,new SelectShipyardMenu(5),"leave preview before the 1% contract");
        Protect(stores);
        Contract(principal);Protect(stores);
        Yard();
        for(int j=0;j<2;j++)_first.Add(Buy(3,(1L-j)*_stock3+3L*_stock4+2L*refit+ProxyFleetRules.Deposit));
        DockBatch(_first);Protect(stores);
        long g=_ts.Gold;uint readT=_ts.Tick;
        OpenCommander();
        Act(new CancelPersonSelect(),"close real candidate preview without selecting or paying");
        Need(On(ScreenId.DockMenu)&&_ts.Gold==g&&_ts.Tick==readT&&_ts.Rules.Proxy.FreeFleetSlot()==_proxy
            &&MainIds().SequenceEqual(new[]{9,8})&&Docked().Order().SequenceEqual(_first.Order()),"native cancel changed roster, bank or clock during preview");
        Protect(stores);
        Menu(ScreenId.DockMenu,6,new SelectDockMenu(6),"return to original yard");
        for(int j=0;j<3;j++)_second.Add(Buy(4,(2L-j)*_stock4+2L*refit+ProxyFleetRules.Deposit));
        DockBatch(_second);Protect(stores);
        Menu(ScreenId.DockMenu,6,new SelectDockMenu(6),"return to original yard for 2 native refits");
        for(int j=0;j<2;j++)Refit(_first[j],1-j);
        stores=Stores();
        Menu(ScreenId.ShipyardMenu,4,new SelectShipyardMenu(4),"shipyard's own dock for formation");
        Form();
        Menu(ScreenId.DockMenu,6,new SelectDockMenu(6),"leave original dock after Form");
        Menu(ScreenId.ShipyardMenu,5,new SelectShipyardMenu(5),"leave original shipyard");
        Protect(stores);
        Need(_ts.IsInTownIdle()&&MainIds().SequenceEqual(new[]{9,8})&&_ts.Tick==_start+240&&_paid<=500000,
            "final native T34 state, direct 5 days or capped cost mismatched");
        _lastCap=W.Forces[F12].CapitalTownId;
        _lastF12Share=W.Towns.Sum(t=>t.ForceShares.Where(s=>s.ForceId==F12).Sum(s=>s.SharePercent));
        PrintLedger("dispatch");
    }
    // Core f65 FleetQueries.FleetForceId: read commander ownership, not Fleet.ForceId.
    private static int NativeFleetForceId(World world,Fleet fleet)
    {
        int c=fleet.CommanderPersonId;
        return c==Uw4Constants.NO_PERSON?Uw4Constants.NO_FORCE:
            c==(int)world.ProtagonistId?world.PlayerPerson.ForceId:world.Persons[c].ForceId;
    }
    private int[] Enemy(int f,int p,bool includeEmpty=false)=>
        W.Fleets[f].CommanderPersonId==p&&NativeFleetForceId(W,W.Fleets[f])==F12
            &&(includeEmpty||(W.Fleets[f].NavigationFlags&1)==0)
        ?W.Fleets[f].ShipInstanceIds.Where(x=>x!=NoShip).Select(x=>(int)x).ToArray():Array.Empty<int>();
    // NavalBattleRules.GetShipData: owned name uses ShipDisplayName, scenario position
    // indexes Texts.Battle.NpcShips. Its ship-type ID is NOT the scenario position.
    private string NativeHullName(int id)
    {
        var texts=_ts.Rules.Context.Texts;
        if(id>=0&&id<100)return texts.ShipDisplayName(W,id);
        int i=id-100;
        return i>=0&&i<texts.Battle.NpcShips.Count?texts.Battle.NpcShips[i].Name:string.Empty;
    }
    private string[] HullNames(int[] ids)=>ids.Select(NativeHullName).ToArray();
    internal void BeforeOp(TrialOp operation)
    {
        // Native residual check, before any engine action. In the close window the
        // only timed action permitted is a verified normal one-tick ocean frame.
        long queued=48L*W.PendingEvents.Where(e=>e.Type=="AdvanceDays").Sum(e=>Math.Max(1,(int)e.Days));
        Need(_ts.Tick<StopAt&&_ts.Tick+queued<=StopAt,"pending time or hard limit reached before next native action");
        Need(operation.Action is not SailStep {Ticks:not 1},"pilot accepts the original unit-tick sea steps only");
        _northUnitStart=null;
        _provedMonthInput=false;
        if(_ts.Tick>=CloseWindow)
        {
            bool ocean=On(ScreenId.OceanSceneView)&&S.Pending.Kind==PendingKind.Action
                &&S.Screen.Ocean is {IsPlaceholderData:false}&&S.Screen.InNavalBattle!=true
                &&S.Screen.Dialogs.Count==0&&S.Screen.Event==null&&!_ts.Rules.Sailing.IsAutoSailing;
            bool unit=ocean&&operation.Kind==TrialOpKind.SeaStep
                &&operation.Action is SailStep {Ticks:1,FramePhase:null,BattleFrames:null};
            bool control=ocean&&operation.Kind==TrialOpKind.Submit
                &&operation.Action is (SteerWheel or SteerRudder or TurnSail or HoldControls or ToggleHalfSail or ToggleAnchor);
            string dockName=W.TownStatics[32].Name;
            string prompt=S.Screen.YesNo?.Text??string.Empty;
            bool chooseHarbor=On(ScreenId.YesNoDialog)&&S.Pending.Kind==PendingKind.YesNo&&S.Pending.MsgId is >=70 and <=76
                &&S.Screen.Ocean is {IsPlaceholderData:false}&&operation.Kind==TrialOpKind.YesNo
                &&(!operation.Yes||(operation.Doing==$"靠港 {dockName}"&&prompt.Contains(dockName,StringComparison.Ordinal)
                    &&operation.Goal.Contains("好望角",StringComparison.Ordinal)&&HeldP(21)&&S.EventRecordState(140).Completed));
            bool harborDialogue=_ts.CurrentTown==32&&HeldP(21)&&On(ScreenId.TownSceneView)
                &&S.Pending.Kind==PendingKind.Action&&S.Screen.Event==null&&operation.Kind==TrialOpKind.Dismiss;
            // Native q99 can suspend this one ordinary northbound SailStep AFTER its
            // only tick is consumed. No other pending clock source gets provenance.
            bool northUnit=unit&&operation.Doing.StartsWith("聖喬治→綠角 (",StringComparison.Ordinal)
                &&HeldP(21)&&S.EventRecordState(140).Completed;
            if(northUnit)_northUnitStart=_ts.Tick;
            bool provedMonth=_provedMonthTick==_ts.Tick&&S.Screen.BaseScreen==ScreenId.OceanSceneView
                &&S.Screen.Ocean is {IsPlaceholderData:false}&&S.Screen.Event==null&&S.Screen.InNavalBattle!=true
                &&Uw4.Core.Time.Calendar.At(_ts.Tick).DateState==Uw4.Core.Time.DateState.MonthEnd;
            bool reportYes=provedMonth&&!_monthYes&&Q(99)&&S.Pending.Speaker?.PersonId==null
                &&S.Pending.Speaker?.Role==Uw4.Core.Dialogue.SpeakerRole.None
                &&operation.Kind==TrialOpKind.YesNo&&operation.Yes&&operation.Doing=="確認月初地方艦隊匯款"
                &&S.Screen.Dialogs.Count==0;
            var line=S.Screen.Dialogs.FirstOrDefault()?.Line;
            bool matchedReportLine=line?.MsgId is int msg
                &&(msg==90&&line.SpeakerPersonId==null||line.SpeakerPersonId==P14
                   &&(OriginalDialogueTables.ProxyMonthGain.Contains(msg)||OriginalDialogueTables.ProxyMonthLoss.Contains(msg)));
            bool reportLine=provedMonth&&_monthYes&&matchedReportLine&&S.Pending.Kind==PendingKind.EventDialog
                &&operation.Kind==TrialOpKind.Submit&&operation.Action is AdvanceDialog&&operation.Doing=="推進劇情對話";
            // ClearDialogs already dismisses a queued line before an active YesNo;
            // GameSession.DismissDialog only pops that display entry, never answers it.
            bool reportQueueDismiss=provedMonth&&!_monthYes&&Q(99)&&S.Screen.Dialogs.Count>0
                &&operation.Kind==TrialOpKind.Dismiss&&operation.Doing=="關閉對話";
            _provedMonthInput=reportYes||reportLine||reportQueueDismiss;
            if(reportYes)_monthYes=true;
            Need(queued==0&&(unit||control||chooseHarbor||harborDialogue||_provedMonthInput)&&_ts.Tick+(unit?1u:0u)<=StopAt,
                $"uncertain time action in t7200+ window refused before dispatch: {operation.Kind}/{operation.Action?.GetType().Name}");
        }
        _warBefore=EnemyGate();
        _seqMark=S.DialogLog.Count;
        _p16=Enemy(16,47);_p27=Enemy(27,59);
        // Most actions are not engagements; only resolve names from the pre-action roster on advances.
        _n16=HullNames(_p16);_n27=HullNames(_p27);
    }
    internal void AfterOp()
    {
        Need(_ts.Tick<=StopAt,"hard t7600 budget exceeded by unanticipated native action; invalidate pilot");
        if(_provedMonthInput)
        {
            Need(_provedMonthTick==_ts.Tick,"native monthly dialogue failed same-tick guard; no additional input");
            Console.WriteLine($"[P14] existing q99 native continuation same t={_ts.Tick} n={_ts.Ops}");
        }
        if(_provedMonthTick!=_ts.Tick){_provedMonthTick=null;_monthYes=false;}
        if(_northUnitStart is uint begin&&_ts.Tick==begin+1&&Q(99)
            &&Uw4.Core.Time.Calendar.At(_ts.Tick).DateState==Uw4.Core.Time.DateState.MonthEnd)
        {
            _provedMonthTick=_ts.Tick;_monthYes=false;
            Console.WriteLine($"[P14] q99 suspended verified sole original northbound ocean frame {begin}->{_ts.Tick} n={_ts.Ops}");
        }
        var d=S.DialogLog;
        var lines=Enumerable.Range(_seqMark,d.Count-_seqMark).Select(j=>d[j])
            .Where(x=>x.SpeakerPersonId==P14&&x.MsgId is int msg&&
                (OriginalDialogueTables.ProxyEngage.Contains(msg)||OriginalDialogueTables.ProxyWin.Contains(msg)
                 ||OriginalDialogueTables.ProxyEnemyFled.Contains(msg)||OriginalDialogueTables.ProxyEnemyShipSunk.Contains(msg)
                 ||OriginalDialogueTables.ProxyEnemyShipCaptured.Contains(msg))).ToArray();
        var starts=lines.Where(x=>OriginalDialogueTables.ProxyEngage.Contains(x.MsgId!.Value)).ToArray();
        var losses=lines.Where(x=>OriginalDialogueTables.ProxyEnemyShipSunk.Contains(x.MsgId!.Value)
            ||OriginalDialogueTables.ProxyEnemyShipCaptured.Contains(x.MsgId!.Value)).ToArray();
        foreach(var line in lines) Console.WriteLine($"[P14] native Seq={line.Seq} t={_ts.Tick} n={_ts.Ops} q{line.MsgId} [{line.ShownText}]");
        foreach(var pending in _unconfirmed.Where(p=>_ts.Tick>p.At).ToArray())
        {
            int count=Enemy(pending.F,pending.Captain).Count(id=>id==pending.Id);
            bool persistent=count<=pending.Remaining;
            if(persistent)_match=true;
            Console.WriteLine($"[P14] attributed loss persistence id={pending.Id} F{pending.F}/P{pending.Captain} initialTick={pending.At} verifyTick={_ts.Tick} count={count} persistent={persistent}");
            _unconfirmed.Remove(pending);
        }
        if(_warBefore&&starts.Length==1&&!string.IsNullOrWhiteSpace(_f12Name)&&starts[0].ShownText.Contains(_f12Name,StringComparison.Ordinal)&&losses.Length>0)
        {
            List<(int F,int Captain,int Id,int Remaining,uint At)> Pair(int f,int p,int[] before,string[] names)
            {
                var after=Enemy(f,p);
                var counts=after.GroupBy(id=>id).ToDictionary(x=>x.Key,x=>x.Count());
                var lost=new List<(int Id,string Name)>();
                for(int j=0;j<before.Length;j++)
                {
                    int id=before[j];int count=counts.GetValueOrDefault(id);
                    if(count==0)lost.Add((id,names[j]));else counts[id]=count-1;
                }
                var who=_ts.Rules.Context.Texts.FindPerson(p);
                string first=who?.FirstName??string.Empty,last=who?.LastName??string.Empty;
                bool won=first.Length>0&&lines.Any(x=>OriginalDialogueTables.ProxyWin.Contains(x.MsgId!.Value)
                    &&x.ShownText.Contains(first,StringComparison.Ordinal)
                    &&(last.Length==0||x.ShownText.Contains(last,StringComparison.Ordinal)));
                var named=lost.Where(v=>v.Name.Length>0&&lost.Count(x=>x.Name==v.Name)==1
                    &&losses.Count(l=>l.ShownText.Contains(v.Name,StringComparison.Ordinal))==1).ToArray();
                Console.WriteLine($"[P14] scoped F12 #{f}/P{p} t={_ts.Tick} n={_ts.Ops} before={string.Join(',',before)} after={string.Join(',',after)} lost={string.Join(',',lost.Select(x=>$"{x.Id}:{(x.Name.Length==0?"unknown":x.Name)}"))} namedVictory={won} uniqueNamedHulls={string.Join(',',named.Select(x=>x.Id))}");
                return won?named.Select(v=>(f,p,v.Id,after.Count(x=>x==v.Id),_ts.Tick)).ToList():new();
            }
            var a=Pair(16,47,_p16,_n16);var b=Pair(27,59,_p27,_n27);
            if(a.Count==0||b.Count==0)_unconfirmed.AddRange(a.Concat(b));
            else Console.WriteLine("[P14] ambiguity: two matching F12 wings in one native operation; not attributed");
        }
        if(_lastCap!=W.Forces[F12].CapitalTownId&&W.Forces[F12].CapitalTownId==98)
        {
            _lastCap=98;
            _lastF12Share=W.Towns.Sum(t=>t.ForceShares.Where(s=>s.ForceId==F12).Sum(s=>s.SharePercent));
            Console.WriteLine($"[P14] native F12 cap98 t={_ts.Tick} n={_ts.Ops} remainingShare={_lastF12Share}");
        }
        if(d.Skip(_seqMark).Any(x=>x.MsgId==99))PrintLedger("native month report");
    }
    private void PrintLedger(string label)
    {
        var r=W.ProxyFleetRecords[_proxy-63];
        _lastLedgerExpense=r.CurrentExpense;_lastLedgerRevenue=r.CurrentRevenue;
        Console.WriteLine($"[P14] {label} t={_ts.Tick} n={_ts.Ops} ledger current expense/revenue={_lastLedgerExpense}/{_lastLedgerRevenue} previous expense/revenue={r.PrevExpense}/{r.PrevRevenue} direct setup={_paid}");
    }
    internal void LimeThirdBatch(int cancels,string first,string second)
    {
        Need(_ts.CurrentTown==29&&_ts.IsInTownIdle()&&!_ts.Rules.Requests.HasActive&&cancels==6
            &&first=="3:209,4:209,0:209"&&second=="6:209,7:104,1:209"
            &&_ts.Rules.Requests.TownList(29).Count==0,"fixed visible first two native batches not consumed; no shop click");
        uint t=_ts.Tick;long g=_ts.Gold;int[] events=S.PlayedEvents.ToArray();
        bool[] held=W.Items.Select(x=>(x.Flags&DeckRules.PlayerHeldFlag)!=0).ToArray();
        bool Stable()=>_ts.Tick==t&&_ts.Gold==g&&S.PlayedEvents.SequenceEqual(events)
            &&W.Items.Select(x=>(x.Flags&DeckRules.PlayerHeldFlag)!=0).SequenceEqual(held);
        Act(new EnterFacility(0),"only approved T29 plaza visit");
        var shop=S.Screen.Plaza?.Shops.Where(x=>x.CommodityId==19
            &&x.Name=="珍品店"
            &&S.Pending.MenuOptions?.Any(m=>m.Index==x.Index&&m.Enabled)==true).ToArray();
        Need(On(ScreenId.PlazaMenu)&&shop?.Length==1&&Stable(),
            "true enabled CommodityId19/珍品店 absent or pre-click cost/event/item changed; no click");
        int from=S.DialogLog.Count;
        Act(new ChooseMenuItem(shop![0].Index),"single ordinary visible 珍品店 conversation, no buy");
        Need(On(ScreenId.PlazaMenu)&&S.DialogLog.Skip(from).Any(x=>x.MsgId==730)
            &&Stable(),"single native conversation was not q730/zero-cost with unchanged items/events; no other click");
        Act(new LeaveFacility(),"leave plaza after one shop talk");
        Need(_ts.IsInTownIdle()&&Stable()&&!_ts.Rules.Requests.HasActive,"normal plaza exit did not preserve clock/cash/items/events/request slot");
        Console.WriteLine($"[P14] approved CommodityId19 shop q730 only t={t} n={_ts.Ops} g={g}; next ordinary third board must actually offer 9:21");
    }
    internal void Finish(bool gotLime)
    {
        PrintLedger("short-pilot end");
        int share=W.Towns.Sum(t=>t.ForceShares.Where(s=>s.ForceId==F12).Sum(s=>s.SharePercent));
        int fleetCount=W.Fleets.Count(f=>(f.NavigationFlags&1)==0&&NativeFleetForceId(W,f)==F12);
        bool gone=W.Forces[F12].CapitalTownId==98&&share==0&&fleetCount==0, lead=CampaignAfricaIndia.IsAreaFirst(_ts,2);
        bool p26=_ts.Rules.Deck.CompanionPool().Contains(26), ships=MainIds().SequenceEqual(new[]{9,8})&&ShipyardRules.FigureheadOf(W.Ships[8])==114;
        bool end=_ts.CurrentTown==32&&_ts.IsInTownIdle()&&_ts.Tick<=StopAt;
        bool yes=end&&_match&&gone&&lead&&gotLime&&HeldP(21)&&HeldP(165)&&p26&&ships;
        throw new InvalidOperationException($"[P14 PILOT END] positive={yes} t={_ts.Tick} n={_ts.Ops} T{_ts.CurrentTown} namedF12Loss={_match} cap={W.Forces[F12].CapitalTownId} fleet={fleetCount} shares={share} AfricanLead={lead} #21={HeldP(21)} #165={HeldP(165)} P26={p26} originalFleet={ships}; short probe only, never a full clear");
    }
}
"""
def campaign(s):
    s=once(s,'''                sail.SailToPort(34, mode, 45, "卡利亥特→索法拉中繼補給");''',
       '''                sail.SailToPort(34, mode, 45, "卡利亥特→索法拉中繼補給");
                ts.P14SofalaAudit=P14SofalaScout.Setup(ts,opt);''')
    s=once(s,'''        ts.DepartManual(true, "離卡利亥特→開普敦");''',
       '''        var p14=ts.P14SofalaAudit??throw new InvalidOperationException("[P14 STOP] exact W29 first Sofala stop was not reached; no pilot or alternative");
        ts.DepartManual(true, "離卡利亥特→開普敦");''')
    s=once(s,'''            while(visit<32 &&''','''            while(visit<3 &&''')
    s=once(s,'''                if(ts.IsInTownIdle()){visit++;continue;}''',
       '''                if(ts.IsInTownIdle())throw new InvalidOperationException($"[P14 STOP] native guild entry {visit+1} returned to town and did not show its board; no fourth attempt");''')
    s=once(s,'''            int visit=0,cancelled=0;''','''            int visit=0,cancelled=0;
            string firstBatch=string.Empty, secondBatch=string.Empty;''')
    s=once(s,'''                var list=req.TownList(29).ToList();
                LogM($"[R3WEST] visit={++visit} list={string.Join(',',list.Select(i=>$"{req.Slots[i].Kind}:{req.Slots[i].ItemId}"))}");''',
r'''                var list=req.TownList(29).ToList();
                string nativeBoard=string.Join(',',list.Select(i=>$"{req.Slots[i].Kind}:{req.Slots[i].ItemId}"));
                LogM($"[R3WEST] visit={++visit} list={nativeBoard}");
                if(visit==1)firstBatch=nativeBoard;
                if(visit==2)secondBatch=nativeBoard;
                if((visit==1&&firstBatch!="3:209,4:209,0:209")||(visit==2&&secondBatch!="6:209,7:104,1:209"))
                    throw new InvalidOperationException($"[P14 STOP] native prior board {visit} differs from the exact allowed preparation; no shop, t={ts.Tick} n={ts.Ops} [{nativeBoard}]");
                if(visit==3&&!list.Any(i=>req.Slots[i].Kind==9&&req.Slots[i].ItemId==21))
                    throw new InvalidOperationException($"[P14 STOP] ordinary third native board did not offer 9:21 (t={ts.Tick} n={ts.Ops}) [{nativeBoard}]; no reroll");''')
    s=once(s,'''                    Act(new SelectGuildMenu(3));Act(new ChooseMenuItem(idx));Act(new ChooseMenuItem(0));
                    if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"接受公會委託");ts.ClearDialogs();}
                    if(!req.HasActive)throw new Exception("Expected accepted request");
                    bool isLime=req.Active.Kind==9 && req.Active.ItemId==21;''',
r'''                    int pool=list[idx];
                    string limeName=ts.Rules.Context.Texts.ItemName(21);
                    Act(new SelectGuildMenu(3));
                    if(ts.Session.Pending.Screen!=ScreenId.GuildRequestMenu||ts.Session.Pending.MenuOptions?.Any(x=>x.Index==idx&&x.Enabled)!=true)
                        throw new InvalidOperationException("[P14 STOP] exact actual guild row is not selectable");
                    Act(new ChooseMenuItem(idx));
                    if(visit==3&&(ts.Session.Pending.Screen!=ScreenId.RequestInfoView||ts.Session.Screen.Panel is not RequestInfoPanel panel
                        ||panel.Info.PoolIndex!=pool||panel.Info.Kind!=9||string.IsNullOrWhiteSpace(limeName)||!panel.Info.Description.Contains(limeName,StringComparison.Ordinal)))
                        throw new InvalidOperationException("[P14 STOP] visible third detail pane is not the exact kind9/item21 description");
                    Act(new ChooseMenuItem(0));
                    if(visit==3&&(ts.Session.Pending.Screen!=ScreenId.YesNoDialog||ts.Session.Pending.MsgId!=2865
                        ||ts.Session.Screen.YesNo is not {MsgId:2865} q||!q.Text.Contains(limeName,StringComparison.Ordinal)))
                        throw new InvalidOperationException("[P14 STOP] visible third confirmation is not native q2865 for item21");
                    if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"接受公會委託");ts.ClearDialogs();}
                    if(!req.HasActive)throw new Exception("Expected accepted request");
                    bool isLime=req.Active.Kind==9 && req.Active.ItemId==21;
                    if(visit==3&&!isLime)throw new InvalidOperationException("[P14 STOP] visible lime did not yield native active kind9/item21");''')
    s=once(s,'''                Act(new SelectGuildMenu(5));
                if(stop)break;''',
r'''                Act(new SelectGuildMenu(5));
                if(stop)break;
                if(visit==2)p14.LimeThirdBatch(cancelled,firstBatch,secondBatch);
                else if(visit>=3)
                    throw new InvalidOperationException("[P14 STOP] native third board did not retain the real lime map; no later visit");''')
    s=once(s,'''        if(!near)LogM("R3: no lime, fallback to London");''',
       '''        if(!near)throw new InvalidOperationException("[P14 STOP] no real early lime from scoped normal guild visits; no fallback or waiting");''')
    s=once(s,'''        LogM($"聖喬治完成 E140={ts.Session.EventRecordState(140).Completed} P26={ts.Rules.Deck.CompanionPool().Contains(26)} #165={Held(ts, 165)}");''',
       '''        LogM($"聖喬治完成 E140={ts.Session.EventRecordState(140).Completed} P26={ts.Rules.Deck.CompanionPool().Contains(26)} #165={Held(ts, 165)}");
        if(!ts.Session.EventRecordState(140).Completed||!ts.Rules.Deck.CompanionPool().Contains(26)||!Held(ts,165))
            throw new InvalidOperationException("[P14 STOP] no genuine T29 E140/P26/#165; no rescue");''')
    s=once(s,'''        LogM($"抵綠角補給(耗{legCV.Ticks}刻)");''',
       '''        LogM($"抵綠角補給(耗{legCV.Ticks}刻)");
        p14.Finish(near); // Short pilot ends here regardless of positivity. No other normal route actions are executed.''')
    return s+scout
def tape(s):
    s=once(s,'''    public int? ActiveDeliveryQuestItemId { get; set; }''','''    public int? ActiveDeliveryQuestItemId { get; set; }
    internal P14SofalaScout? P14SofalaAudit { get; set; }''')
    s=once(s,'''        op=VisibleSteering.Map(this,op);
        var r = Driver.Execute(op);''','''        op=VisibleSteering.Map(this,op);
        P14SofalaAudit?.BeforeOp(op);
        var r = Driver.Execute(op);
        P14SofalaAudit?.AfterOp();''')
    return s
edits={'CampaignMed.cs':campaign,'TapeSession.cs':tape}
want_cs={'CampaignMed.cs': '235564007dde78a02d1826be0a7b4b74709be320026b864ce4b990d3e37c36f3', 'TapeSession.cs': '415aa901e1cbf021be90fb0815b1f494f778b691c43ea666a05635bee814287d'}
def adjust(stage):
    for name,edit in edits.items():
        f=stage/name
        f.write_text(edit(f.read_text()))
        assert sha(f.read_bytes())==want_cs[name], name
    changed={p.name for p in files if (stage/p.name).read_bytes()!=p.read_bytes()}
    assert changed==set(edits),changed
p=here.parent/'w11-seeds.py'
assert sha(p.read_bytes())=='d9a58417886969739ca645112e4c867176c030b38a9c2be7e199d5f69c0ef865'
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'    s.write_text(orig.replace(key,\'Seed = uint.Parse(Environment.GetEnvironmentVariable("BOT02_TITLE_SEED")!), Round2 = true\'))','    assert key in orig')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
sys.argv[4:]=['503003']
exec(compile(s,str(p),'exec'))

