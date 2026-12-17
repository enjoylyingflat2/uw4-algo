using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;
using Uw4.Core.Time;
using Uw4.Core.Dialogue;
using System.Text.Json;

namespace Gem01Runner;

public static class W27Proxy
{
    const int Person = 28, Port = 34, Enemy = 12;
    const int LimitFunds = 500_000, LimitTraining = 3500;
    const uint Deadline = 6480;
    private static bool active, onApproach, trained, atSea, hostileSea, contact, enemyLoss;
    private static int fleet = -1, training;
    private static uint setupTick, lastLedgerTick, beforeTick;
    private static long directCharge, settledExpense, lastSeenLedger, lastSeq = -1;
    private static uint? pendingClose;
    private static string? lastKey;
    private static Watch? prior;
    private static readonly int[] watchFleets = [16, 27];
    private record EnemyHull(int Id,string Name);
    private record EnemyFleet(int Id,int Leader,int X,int Y,int Flags,int Order,int Town,string Ships,EnemyHull[] Hulls);
    private record Watch(long EnemyTreasury, int EnemyShares, int Relation, bool E47, EnemyFleet[] EnemyFleets);

    private static InvalidOperationException Stop(string msg) => new("[W27 STOP] "+msg);
    private static void Log(TapeSession ts,string msg) => Console.WriteLine($"[W27] t={ts.Tick} n={ts.Ops} D{ts.Day}+{ts.RemTick} T{ts.CurrentTown} g={ts.Gold} {msg}");
    private static bool EagleOnOriginalEscort(TapeSession ts)
    {
        var slots=ts.Bot.PlayerFleet.ShipInstanceIds;
        if(slots.Length<2||slots[1]==Uw4Constants.NO_SHIP||slots[1]>=ts.World.Ships.Length)return false;
        var ship=ts.World.Ships[slots[1]];
        return ship.ShipTypeId==27&&ShipyardRules.FigureheadOf(ship)==114;
    }
    private static bool HealthyIdle(TapeSession ts) => ts.World.GetPerson(Person).ForceId==3
        && ts.World.GetPerson(Person).State==0&&!Busy(ts);
    private static bool Candidate(TapeSession ts) => HealthyIdle(ts)&&ts.Rules.Proxy.CandidateCommanders().Contains(Person)
        && ts.Rules.Shipyard.CaptainRefusalLine(Person)==null;
    private static bool Busy(TapeSession ts) => ts.World.FlagshipCabinPersonIds.Contains((byte)Person)
        || ts.Bot.PlayerShips.Any(s=>s.CaptainPersonId==Person);
    private static string OwnFleet(TapeSession ts) => JsonSerializer.Serialize(new {
        commander = ts.Bot.PlayerFleet.CommanderPersonId,
        slots = ts.Bot.PlayerFleet.ShipInstanceIds,
        posts = ts.World.FlagshipCabinPersonIds,
        ships = ts.Bot.PlayerFleet.ShipInstanceIds.Where(i=>i!=Uw4Constants.NO_SHIP)
            .Select(i=>new { id=i, ship=ts.World.Ships[i], figurehead=ShipyardRules.FigureheadOf(ts.World.Ships[i]) })
    });
    private static string RosterBindings(TapeSession ts) => JsonSerializer.Serialize(Enumerable
        .Range(0,ts.World.Persons.Length).Where(i=>ts.World.GetPerson(i).ForceId==3).Select(i=>{
            var p=ts.World.GetPerson(i);
            return new { id=i,p.ForceId,p.State,p.EquippedItems };
        }));
    private static string ShipState(TapeSession ts,int id)
    {
        var f=ts.World.Fleets[id];
        return string.Join(',',f.ShipInstanceIds.Where(i=>i!=Uw4Constants.NO_SHIP)
            .Select(i=>i<100?$"{i}/{ts.World.Ships[i].ShipTypeId}/{ts.World.Ships[i].SailorCount}/{ts.World.Ships[i].Durability}":$"{i}/NPC"));
    }
    private static Watch Snapshot(TapeSession ts)
    {
        var e=watchFleets.Select(i=>{var f=ts.World.Fleets[i];
            var hulls=f.ShipInstanceIds.Where(id=>id!=Uw4Constants.NO_SHIP).Select(id=>new EnemyHull(id,
                id<100?ts.Data.Texts.ShipDisplayName(ts.World,id):ts.Data.Texts.Battle.NpcShips.ElementAtOrDefault(id-100)?.Name??"")).ToArray();
            return new EnemyFleet(i,f.CommanderPersonId,f.PosX,f.PosY,f.NavigationFlags,f.ActionOrderMode,f.CurrentTownId,ShipState(ts,i),hulls);}).ToArray();
        var shares=Enumerable.Range(0,ts.World.Towns.Length).Sum(i=>ts.Rules.Town.GetForceShare(i,Enemy));
        return new(ts.World.Forces[Enemy].TreasuryGold,shares,SchemeRules.State(ts.World,3,Enemy),
            ts.Session.EventRecordState(47).Completed,e);
    }
    private static string Format(Watch s) => $"E47={s.E47} rel12={s.Relation} F12cash={s.EnemyTreasury} F12shares={s.EnemyShares} " +
        string.Join(" ",s.EnemyFleets.Select(i=>$"F{i.Id}/P{i.Leader}=T{i.Town}({i.X},{i.Y})/fl{i.Flags}/order{i.Order}/ships[{i.Ships}]"));
    private static string State(TapeSession ts)
    {
        var f=ts.World.Fleets[fleet];
        return $"F{fleet}/P{f.CommanderPersonId} T{f.CurrentTownId} ({f.PosX},{f.PosY}) mode={f.ActionOrderMode} target=T{f.ActionTargetTownId} flags={f.NavigationFlags} fat={f.Fatigue} ships=[{ShipState(ts,fleet)}] ledger={ts.Rules.Proxy.Ledger(fleet)}";
    }

    public static void Approach(TapeSession ts)
    {
        if(ts.CurrentTown!=42||ts.Tick!=3531||ts.Ops!=12521246||!EagleOnOriginalEscort(ts))
            throw Stop("byte-pinned W26 prefix T42/t3531/n12521246/#114 differs");
        Log(ts,$"prefix matched P28Force={ts.World.GetPerson(Person).ForceId} P28lead={ts.Rules.Proxy.Leadership(Person)} P28state={ts.World.GetPerson(Person).State} P28busy={Busy(ts)} main=[{OwnFleet(ts)}]");
        if(!HealthyIdle(ts))throw Stop("P28 not healthy and idle in the player roster at T42");
        active=true;onApproach=true;
    }

    public static void TryTrain(TapeSession ts)
    {
        if(!onApproach||trained||Candidate(ts))return;
        var s=ts.Session;var p=ts.Bot.PlayerFleet;
        if(s.Pending.Kind!=PendingKind.Action||s.Pending.Screen!=ScreenId.OceanSceneView||s.Screen.Dialogs.Count!=0
          ||s.Screen.Ocean==null||s.Screen.Ocean.Anchored||ts.World.PlayerFleetStatus!=SeaHazardRules.Normal
          ||ts.Rules.SeaSearch.IsNearLand(p.PosX,p.PosY)||ts.Rules.SeaSearch.FindTreasure()!=null
          ||ts.Rules.Pier.SailableDays()<4)return;
        if(ts.World.Fleets.Where((f,i)=>i!=ts.World.PlayerFleetId&&(f.NavigationFlags&9)==8)
            .Any(f=>Math.Abs(f.PosX-p.PosX)+Math.Abs(f.PosY-p.PosY)<640))return;
        if(!HealthyIdle(ts))throw Stop("P28 not healthy and idle at the legal offshore entry");
        string phase=ts.Phase;ts.Phase="推骰";
        uint tick=ts.Tick;long gold=ts.Gold;
        var before=OwnFleet(ts);var roster=RosterBindings(ts);int initial=ts.Rules.Proxy.Leadership(Person);
        int x=p.PosX,y=p.PosY;
        var person=ts.World.GetPerson(Person);
        uint seaExp=person.SeaExp,tradeExp=person.TradeExp;
        Log(ts,$"safe sea train begin xy={p.PosX},{p.PosY} P28lead={initial} fatigue={p.Fatigue} water/food={s.Screen.Ocean.Water}/{s.Screen.Ocean.Food}");
        ts.Submit(new ToggleAnchor(true),"W27合法下錨");
        for(int i=1;i<=LimitTraining&&!Candidate(ts);i++)
        {
            ts.Submit(new OpenExplore(),"W27合法海上空搜");
            if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId is <2272 or >2279)throw Stop("ordinary search prompt absent");
            ts.Answer(true,"W27確認空搜");
            if(s.Screen.Dialogs.FirstOrDefault()?.Line.MsgId is not (>=2145 and <=2150))throw Stop("ordinary empty search result absent");
            ts.Submit(new AdvanceDialog(),"W27結束空搜");
            if(s.Screen.Dialogs.FirstOrDefault()?.Line.MsgId!=327)throw Stop("ordinary fatigue dialog absent");
            ts.Submit(new AdvanceDialog(),"W27確認疲勞");
            training=i;
            if(ts.Tick!=tick||ts.Gold!=gold||p.PosX!=x||p.PosY!=y||s.Screen.Ocean?.Anchored!=true)
                throw Stop("zero-tick/zero-cost/same-coordinate search invariant changed");
        }
        trained=true;
        Log(ts,$"safe sea train end P28lead={initial}→{ts.Rules.Proxy.Leadership(Person)} health={person.State} attempts={training} fatigue={p.Fatigue} native-exp={seaExp}/{tradeExp}→{person.SeaExp}/{person.TradeExp} xy={p.PosX},{p.PosY} main-unchanged={OwnFleet(ts)==before} roster-bindings-unchanged={RosterBindings(ts)==roster}");
        if(!Candidate(ts)||OwnFleet(ts)!=before||RosterBindings(ts)!=roster)
            throw Stop("training cap or main-fleet/roster invariant changed");
        ts.Submit(new ToggleAnchor(false),"W27正常起錨續原航線");
        if(ts.Tick!=tick||ts.Gold!=gold||p.PosX!=x||p.PosY!=y||OwnFleet(ts)!=before||RosterBindings(ts)!=roster)
            throw Stop("normal release changed time/cash/position/main fleet or roster");
        ts.Phase=phase;
    }

    public static void Setup(TapeSession ts)
    {
        onApproach=false;
        if(ts.CurrentTown!=34||!ts.IsInTownIdle()||!EagleOnOriginalEscort(ts))throw Stop("original route did not dock safely at T34 with #114");
        setupTick=ts.Tick;
        var world=ts.World;var town=world.Towns[Port];
        int own=ts.Rules.Town.GetForceShare(Port,3);
        int free=100-town.ForceShares.Where(s=>s.ForceId<26).Sum(s=>(int)s.SharePercent);
        var stock=ts.Rules.Shipyard.StandardShipChoices(Port).SingleOrDefault(s=>s.ShipTypeId==4&&s.Enabled);
        Log(ts,$"T34 before any contract: shares={string.Join(',',town.ForceShares.Select(s=>$"F{s.ForceId}:{s.SharePercent}"))} free={free} own={own} P28lead={ts.Rules.Proxy.Leadership(Person)} state={world.GetPerson(Person).State} eligible={Candidate(ts)} trained={training} type4quote={stock?.Price} main=[{OwnFleet(ts)}] {Format(Snapshot(ts))}");
        if(!Candidate(ts)||Busy(ts)||stock==null||2*stock.Price+ProxyFleetRules.Deposit>=LimitFunds
           ||!ts.Rules.Town.IsFacilityOpen(Port,2)||!ts.Rules.Town.IsFacilityOpen(Port,3)
           ||ts.Bot.PlayerShips.Count()!=2||ts.Rules.Proxy.FreeFleetSlot()<0)
            throw Stop("P28/standard 4-ship/shipyard/pier/budget/main escorts/free slot guard failed");
        if(own==0&&(free<1||!town.ForceShares.Any(s=>s.ForceId==26)))throw Stop("no safe ordinary 1% contract; do not acquire hostile share");
        if(ts.Rules.Shipyard.DamagedShips().Count!=0)throw Stop("yard would require unrelated main-fleet repair");
        void A(PlayerAction a) { ts.Submit(a,"W27 "+a.GetType().Name);ts.ClearDialogs(); }
        void Confirm(int? q=null) {
            if(ts.Session.Pending.Kind!=PendingKind.YesNo||(q.HasValue&&ts.Session.Pending.MsgId!=q.Value))
                throw Stop($"expected confirmation ({q}) got {ts.Session.Pending.Kind}/{ts.Session.Pending.MsgId}");
            ts.Answer(true,"W27確認當前正常操作");ts.ClearDialogs();
        }
        var main=OwnFleet(ts);
        var roster=RosterBindings(ts);
        int[] mainIds=ts.Bot.PlayerFleet.ShipInstanceIds.Where(i=>i!=Uw4Constants.NO_SHIP).Select(i=>(int)i).ToArray();
        if(own==0)
        {
            int fac=ts.Rules.Town.IsFacilityOpen(Port,6)?6:7;
            if(!ts.Rules.Town.IsFacilityOpen(Port,fac))throw Stop("no ordinary contract facility");
            A(new EnterFacility(fac));
            if(ts.Session.Pending.MenuOptions?.Any(m=>m.Index==0&&m.Enabled)!=true)throw Stop("normal contract option unavailable");
            A(new ChooseMenuItem(0));
            var price=ts.Session.Pending.Step;
            if(price<=0||price>LimitFunds-2*stock.Price-100000||ts.Session.Pending.MaxAmount<price)
                throw Stop("one share is not for sale within the cap");
            A(new CommercialInvest(price));
            directCharge+=price; // native, confirmed one-share amount; unrelated monthly credits cannot offset it
            if(ts.Session.Pending.Screen==ScreenId.PalaceMenu)A(new LeaveFacility());
        }
        if(ts.Rules.Town.GetForceShare(Port,3)!=1||!ts.IsInTownIdle()||OwnFleet(ts)!=main||RosterBindings(ts)!=roster||ts.Tick-setupTick>48)
            throw Stop("ordinary exact single share or no extra crew/supplies/time check failed");
        A(new EnterFacility(2));
        if(ts.Session.Pending.Screen!=ScreenId.ShipyardMenu||ts.Session.Pending.Kind==PendingKind.YesNo)
            throw Stop("T34 yard asked for non-candidate repair or entry did not yield ordinary menu");
        A(new SelectShipyardMenu(0));
        for(int i=0;i<2;i++)
        {
            A(new SelectShipyardBuyMenu(0));
            var buys=ts.Rules.Shipyard.StandardShipChoices(Port).ToList();
            int ix=buys.FindIndex(a=>a.ShipTypeId==4&&a.Enabled);
            if(ix<0||buys[ix].Price!=stock.Price||ts.Session.Pending.Screen!=ScreenId.ShipSelectView)
                throw Stop("ordinary standard type4 row or quoted price changed");
            if(directCharge+buys[ix].Price+ProxyFleetRules.Deposit>LimitFunds)
                throw Stop("purchase and deposit would exceed cap");
            A(new SelectShipSlot(ix));Confirm(257);
            directCharge+=buys[ix].Price;
            A(new ConfirmShipName());Confirm(310);
        }
        A(new SelectShipyardBuyMenu(2));
        if(ts.Session.Pending.Screen!=ScreenId.ShipyardMenu||ts.Session.Pending.MenuOptions?.Any(m=>m.Index==4&&m.Enabled)!=true)
            throw Stop("native shipyard dock option missing");
        int[] ids=ts.Bot.PlayerFleet.ShipInstanceIds.Where(i=>i!=Uw4Constants.NO_SHIP&&!mainIds.Contains(i)).Select(i=>(int)i).ToArray();
        if(ids.Length!=2||ids.Any(i=>ts.World.Ships[i].ShipTypeId!=4||ts.World.Ships[i].SailorCount!=0
           ||ts.World.Ships[i].Water!=0||ts.World.Ships[i].Food!=0))
            throw Stop("did not receive exactly two standard type4 hulls with empty crews");
        if(directCharge+ProxyFleetRules.Deposit>LimitFunds||ts.Tick-setupTick>240)
            throw Stop("cannot pay deposit within authorized cap");
        A(new SelectShipyardMenu(4));
        if(ts.Session.Pending.Screen!=ScreenId.DockMenu)throw Stop("normal shipyard dock did not show");
        A(new SelectDockMenu(0));
        var slots=ts.Session.Screen.DockShipSwap;
        if(slots==null)throw Stop("pier dock swap missing");
        foreach(int id in ids)
        {
            var card=ts.Session.Screen.DockShipSwap?.FleetSlots.FirstOrDefault(q=>q?.ShipId==id);
            if(card==null)throw Stop("new hull absent from swap screen");
            A(new DockShipSwapOp("fleet_to_dock",card.Slot));
        }
        A(new ConfirmDockShipSwap());
        if(OwnFleet(ts)!=main||RosterBindings(ts)!=roster||!ids.All(i=>ts.Rules.Shipyard.DockedShips(Port).Contains(i)))
            throw Stop("dock did not preserve original main fleet exactly");
        if(ts.Session.Pending.MenuOptions?.Any(m=>m.Index==3&&m.Enabled)!=true)
            throw Stop("ordinary form local fleet menu item missing");
        fleet=ts.Rules.Proxy.FreeFleetSlot();
        A(new SelectDockMenu(3));
        if(!Candidate(ts)||ts.Session.Pending.Screen!=ScreenId.CaptainSelectView
           ||ts.Session.Screen.CaptainSelect?.Rows.Any(p=>p.PersonId==Person&&p.Leadership>=150)!=true)
            throw Stop("healthy idle P28 is not eligible in native captain selection");
        A(new SelectPerson(Person));Confirm(272);
        foreach(int id in ids)
        {
            var card=ts.Session.Screen.DockShipSwap?.DockSlots.SingleOrDefault(q=>q.ShipId==id);
            if(card==null)throw Stop("bought hull not visible on local dock selection");
            A(new DockShipSwapOp("dock_to_fleet",card.Slot));
        }
        A(new ConfirmDockShipSwap());Confirm();
        if(ts.Session.Pending.Screen!=ScreenId.ProxyOrderMenu||ts.Session.Pending.MenuOptions?.Any(m=>m.Index==1&&m.Enabled)!=true)
            throw Stop("ordinary mode-4 order option missing");
        A(new ChooseMenuItem(1));
        if(ts.Session.Pending.Screen!=ScreenId.ProxyTownSelect||!ts.Session.Pending.PortChoices!.Contains(Port))
            throw Stop("T34 not selectable in native route-map order");
        long preDeposit=ts.Gold;
        A(new SelectProxyTown(Port));
        if(preDeposit-ts.Gold!=ProxyFleetRules.Deposit)throw Stop("native deposit did not match 100000");
        directCharge+=preDeposit-ts.Gold;
        if(ts.Session.Pending.Screen!=ScreenId.DockMenu)throw Stop("proxy order did not return to ordinary shipyard dock");
        A(new SelectDockMenu(6));
        if(ts.Session.Pending.Screen!=ScreenId.ShipyardMenu)throw Stop("dock exit did not return to the same shipyard");
        A(new SelectShipyardMenu(5));
        var pf=world.Fleets[fleet];
        if(!ts.IsInTownIdle()||pf.CommanderPersonId!=Person||pf.ActionOrderMode!=4||pf.CurrentTownId!=Port||pf.ActionTargetTownId!=Port
          ||pf.ShipInstanceIds.Count(x=>x!=Uw4Constants.NO_SHIP)!=2||!ids.All(x=>pf.ShipInstanceIds.Contains((byte)x))
          ||OwnFleet(ts)!=main||RosterBindings(ts)!=roster||directCharge>LimitFunds||ts.Tick-setupTick>240)
            throw Stop("formed fleet, primary fleet or cost/day limit gate");
        lastLedgerTick=ts.Tick;
        lastSeenLedger=LiveExpense(ts);
        if(directCharge+lastSeenLedger>LimitFunds)throw Stop("including issued expense would exceed cap");
        prior=Snapshot(ts);
        Log(ts,$"formed cost={directCharge} open-ledger={lastSeenLedger} dt={ts.Tick-setupTick} main-same={OwnFleet(ts)==main} roster-bindings-same={RosterBindings(ts)==roster} {State(ts)}");
    }

    private static long LiveExpense(TapeSession ts)
    {
        var e=ts.Rules.Proxy.Ledger(fleet);
        return (long)e.Expense+e.Invest;
    }

    public static void Before(TapeSession ts)
    {
        if(!active)return;
        beforeTick=ts.Tick;
        var native=ts.Session.DialogLog;
        lastSeq=native.Count==0?-1:native[^1].Seq;
    }

    private static void Account(TapeSession ts)
    {
        for(uint t=lastLedgerTick+1;t<=ts.Tick;t++)
            if(Calendar.At(t).DateState==DateState.MonthEnd)
            {
                if(pendingClose!=null)throw Stop("multiple unclosed proxy ledger months");
                pendingClose=t;
            }
        lastLedgerTick=ts.Tick;
        long live=LiveExpense(ts);
        // A native month-end dialog can pause while WorldTick is already the last tick.
        // Count Prev exactly once after visibly resetting Current, or once a later tick proves settlement completed.
        if(pendingClose is uint endTick&&(ts.Tick>endTick||live<lastSeenLedger))
        {
            var closed=ts.World.ProxyFleetRecords[fleet-ProxyFleetRules.FirstProxyFleet];
            long debit=(long)closed.PrevExpense+closed.PrevCarryoverLoss;
            if(debit<lastSeenLedger)
                throw Stop("unreliable proxy rollover ledger; do not treat reset as waived expenses");
            settledExpense+=debit;
            Log(ts,$"native ledger close tick={endTick} expense={debit} cumulative-closed={settledExpense} live={live}");
            pendingClose=null;
        }
        else if(pendingClose==null&&live<lastSeenLedger)
            throw Stop("proxy expensed amount unexpectedly decreased without a verified month close");
        lastSeenLedger=live;
        if(directCharge+settledExpense+live>LimitFunds)
            throw Stop("gross proxy cost including both closed and open ledgers exceeds 500000");
    }

    public static void After(TapeSession ts)
    {
        if(!active)return;
        if(ts.Session.Pending.Screen==ScreenId.NavalBattleView||ts.Session.Screen.InNavalBattle==true
           ||ts.Session.Pending.MsgId==1523)
            throw Stop("main-fleet battle/support prompt; no main fleet fight or rescue permitted");
        if(ts.Tick>Deadline||(ts.Tick==Deadline&&ts.CurrentTown!=29))
        {
            Log(ts,$"deadline (T29 not reached in time) contact={contact} identified-loss={enemyLoss}");
            throw Stop("t6480 cutoff; no extension");
        }
        if(prior==null)return;
        Account(ts);
        var p=ts.World.Fleets[fleet];
        Watch old=prior;
        var current=Snapshot(ts);
        var native=ts.Session.DialogLog;
        var newlySeen=new List<DialogLine>();
        for(int i=native.Count-1;i>=0&&native[i].Seq>lastSeq;i--)newlySeen.Add(native[i]);
        newlySeen.Reverse();
        var ownLines=newlySeen.Where(d=>d.SpeakerPersonId==Person).ToArray();
        bool sea=(p.NavigationFlags&9)==8&&p.ActionOrderMode==4&&p.ActionTargetTownId==Port;
        bool war=current.Relation==2&&current.E47;
        if(sea)atSea=true;
        if(sea&&war)hostileSea=true;
        string opponent=ts.Rules.Schemes.ForceName(Enemy);
        var starts=ownLines.Where(d=>d.MsgId is >=2550 and <=2554).ToArray();
        var ends=ownLines.Where(d=>d.MsgId is >=2560 and <=2586).ToArray();
        if(starts.Length!=0||ends.Length!=0)
        {
            var candidates=old.EnemyFleets.Select(o=>{
                var n=current.EnemyFleets.Single(f=>f.Id==o.Id);
                var removed=o.Hulls.Where((h,i)=>o.Hulls.Take(i+1).Count(q=>q.Id==h.Id)>n.Hulls.Count(q=>q.Id==h.Id)).ToArray();
                var name=ts.Data.Texts.FindPerson(o.Leader);
                return (before:o,after:n,removed,name);
            }).ToArray();
            bool named=war&&opponent.Length>0&&starts.Length==1&&starts[0].ShownText.Contains(opponent,StringComparison.Ordinal);
            long namedStartSeq=named?starts[0].Seq:long.MaxValue;
            var matching=candidates.Where(c=>c.name!=null&&c.name.FirstName.Length>0
                &&ends.Any(e=>e.Seq>namedStartSeq
                    && e.ShownText.Contains(c.name.FirstName,StringComparison.Ordinal)
                    &&(c.name.LastName.Length==0||e.ShownText.Contains(c.name.LastName,StringComparison.Ordinal)))).ToArray();
            bool linked=named&&matching.Length==1&&ends.Length==1;
            if(linked)
            {
                contact=true;
                var m=matching[0];
                var sinks=ownLines.Where(d=>d.Seq>starts[0].Seq&&d.Seq<ends[^1].Seq
                    &&(d.MsgId is >=2614 and <=2616 or >=2620 and <=2622)).ToArray();
                var confirmed=m.removed.Where(x=>x.Name.Length>0&&sinks.Any(k=>k.ShownText.Contains(x.Name,StringComparison.Ordinal))).ToArray();
                if(confirmed.Length>0)
                {
                    enemyLoss=true;
                    Log(ts,$"verified named F12 #{m.before.Id}/P{m.before.Leader} lost hull id(s) {string.Join(',',confirmed.Select(x=>$"{x.Id}:{x.Name}"))}");
                }
            }
            Log(ts,$"contact action t={beforeTick}→{ts.Tick} F12-start={named} named-#16/#27={linked} atSeaWitness={hostileSea}; cumulative-cost={directCharge+settledExpense+lastSeenLedger}; Seq {string.Join('|',ownLines.Select(d=>$"{d.Seq}/{d.MsgId}:{d.ShownText}"))}; BEFORE {Format(old)} AFTER {Format(current)} own {State(ts)}");
        }
        string signal=$"{sea}/{war}/{p.ActionOrderMode}/{p.ActionTargetTownId}/{p.NavigationFlags}/{ShipState(ts,fleet)}";
        if(signal!=lastKey)
        {
            Log(ts,$"transition {State(ts)} {Format(current)}");
            lastKey=signal;
        }
        prior=current;
    }

    public static void Ending(TapeSession ts)
    {
        if(ts.CurrentTown!=29||!ts.IsInTownIdle())
            throw Stop("original legs did not reach the first ordinary T29 stop");
        Log(ts,$"FIRST T29 compare W26 t6240, coast-actions extra setup only; mode4-at-sea={atSea} hostile-at-sea={hostileSea} contact={contact} enemy-real-loss={enemyLoss} gross={directCharge+settledExpense+lastSeenLedger} {State(ts)} {Format(Snapshot(ts))}");
        throw Stop("planned first T29 cutoff; no full campaign or repeat");
    }
}
