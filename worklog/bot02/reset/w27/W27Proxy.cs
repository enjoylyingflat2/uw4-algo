using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

public static class W27Proxy
{
    const int Person = 28, Port = 34, Enemy = 12;
    const int LimitFunds = 500_000, LimitTraining = 3500;
    private static bool onApproach, trained, atSea, hostileSea, contact, enemyLoss;
    private static int fleet = -1, training;
    private static uint setupTick, lastTick;
    private static long setupGold, directCharge;
    private static string? lastKey, lastContactKey;
    private static Watch? prior;
    private static readonly int[] watchFleets = [16, 27];
    private record EnemyFleet(int Id,int Leader,int X,int Y,int Flags,int Order,int Town,string Ships);
    private record Watch(long EnemyTreasury, int EnemyShares, int Relation, bool E47, EnemyFleet[] EnemyFleets);

    private static InvalidOperationException Stop(string msg) => new("[W27 STOP] "+msg);
    private static void Log(TapeSession ts,string msg) => Console.WriteLine($"[W27] t={ts.Tick} n={ts.Ops} D{ts.Day}+{ts.RemTick} T{ts.CurrentTown} g={ts.Gold} {msg}");
    private static bool Held(TapeSession ts,int id) => (ts.World.Items[id].Flags&4)!=0;
    private static bool Candidate(TapeSession ts) => ts.Rules.Proxy.CandidateCommanders().Contains(Person)
        && ts.Rules.Shipyard.CaptainRefusalLine(Person)==null;
    private static bool Busy(TapeSession ts) => ts.World.FlagshipCabinPersonIds.Contains((byte)Person)
        || ts.Bot.PlayerShips.Any(s=>s.CaptainPersonId==Person);
    private static string OwnFleet(TapeSession ts) => string.Join(',',ts.Bot.PlayerFleet.ShipInstanceIds
        .Where(i=>i!=Uw4Constants.NO_SHIP).Select(i=>{var s=ts.World.Ships[i];
            return $"{i}/{s.ShipTypeId}/{s.SailorCount}/{s.Water}/{s.Food}/{s.CaptainPersonId}/{s.SpecialFlags}";}));
    private static string ShipState(TapeSession ts,int id)
    {
        var f=ts.World.Fleets[id];
        return string.Join(',',f.ShipInstanceIds.Where(i=>i!=Uw4Constants.NO_SHIP)
            .Select(i=>i<100?$"{i}/{ts.World.Ships[i].ShipTypeId}/{ts.World.Ships[i].SailorCount}/{ts.World.Ships[i].Durability}":$"{i}/NPC"));
    }
    private static Watch Snapshot(TapeSession ts)
    {
        var e=watchFleets.Select(i=>{var f=ts.World.Fleets[i];
            return new EnemyFleet(i,f.CommanderPersonId,f.PosX,f.PosY,f.NavigationFlags,f.ActionOrderMode,f.CurrentTownId,ShipState(ts,i));}).ToArray();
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
        if(ts.CurrentTown!=42||ts.Tick!=3531||ts.Ops!=12521246||!Held(ts,114))
            throw Stop("byte-pinned W26 prefix T42/t3531/n12521246/#114 differs");
        Log(ts,$"prefix matched P28Force={ts.World.GetPerson(Person).ForceId} P28lead={ts.Rules.Proxy.Leadership(Person)} P28state={ts.World.GetPerson(Person).State} P28busy={Busy(ts)} main=[{OwnFleet(ts)}]");
        if(ts.World.GetPerson(Person).ForceId!=3||Busy(ts))throw Stop("P28 unavailable without removing a current main-fleet post");
        onApproach=true;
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
        if(Busy(ts))throw Stop("P28 reallocated on main fleet, no training");
        string phase=ts.Phase;ts.Phase="推骰";
        uint tick=ts.Tick;long gold=ts.Gold;
        var before=OwnFleet(ts);int initial=ts.Rules.Proxy.Leadership(Person);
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
            if(ts.Tick!=tick||ts.Gold!=gold||s.Screen.Ocean?.Anchored!=true)throw Stop("zero-tick/zero-cost search invariant changed");
        }
        trained=true;
        Log(ts,$"safe sea train end P28lead={initial}→{ts.Rules.Proxy.Leadership(Person)} attempts={training} fatigue={p.Fatigue} main-unchanged={OwnFleet(ts)==before}");
        if(!Candidate(ts)||OwnFleet(ts)!=before)throw Stop("training cap or main ships/crew/supplies changed");
        ts.Submit(new ToggleAnchor(false),"W27正常起錨續原航線");
        ts.Phase=phase;
    }

    public static void Setup(TapeSession ts)
    {
        onApproach=false;
        if(ts.CurrentTown!=34||!ts.IsInTownIdle()||!Held(ts,114))throw Stop("original route did not dock safely at T34 with #114");
        setupTick=ts.Tick;setupGold=ts.Gold;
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
            if(ts.Session.Pending.Screen==ScreenId.PalaceMenu)A(new LeaveFacility());
        }
        if(ts.Rules.Town.GetForceShare(Port,3)!=1||!ts.IsInTownIdle()||OwnFleet(ts)!=main||ts.Tick-setupTick>48)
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
            A(new SelectShipSlot(ix));Confirm();
            A(new ConfirmShipName());
            if(ts.Session.Pending.Kind==PendingKind.YesNo)Confirm();
        }
        A(new SelectShipyardBuyMenu(2));A(new SelectShipyardMenu(5));
        int[] ids=ts.Bot.PlayerFleet.ShipInstanceIds.Where(i=>i!=Uw4Constants.NO_SHIP&&!mainIds.Contains(i)).Select(i=>(int)i).ToArray();
        if(ids.Length!=2||ids.Any(i=>ts.World.Ships[i].ShipTypeId!=4||ts.World.Ships[i].SailorCount!=0))
            throw Stop("did not receive exactly two standard type4 hulls with empty crews");
        if(setupGold-ts.Gold+100000>LimitFunds||ts.Tick-setupTick>240)throw Stop("cannot pay deposit within authorized cap");
        A(new EnterFacility(3));A(new SelectPierMenu(1));A(new SelectDockMenu(0));
        var slots=ts.Session.Screen.DockShipSwap;
        if(slots==null)throw Stop("pier dock swap missing");
        foreach(int id in ids)
        {
            var card=ts.Session.Screen.DockShipSwap?.FleetSlots.FirstOrDefault(q=>q?.ShipId==id);
            if(card==null)throw Stop("new hull absent from swap screen");
            A(new DockShipSwapOp("fleet_to_dock",card.Slot));
        }
        A(new ConfirmDockShipSwap());
        if(OwnFleet(ts)!=main||!ids.All(i=>ts.Rules.Shipyard.DockedShips(Port).Contains(i)))
            throw Stop("dock did not preserve original main fleet exactly");
        if(ts.Session.Pending.MenuOptions?.Any(m=>m.Index==3&&m.Enabled)!=true)
            throw Stop("ordinary form local fleet menu item missing");
        fleet=ts.Rules.Proxy.FreeFleetSlot();
        A(new SelectDockMenu(3));A(new SelectPerson(Person));Confirm(272);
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
        A(new SelectProxyTown(Port));
        A(new SelectDockMenu(6));A(new SelectPierMenu(3));
        var pf=world.Fleets[fleet];
        if(!ts.IsInTownIdle()||pf.CommanderPersonId!=Person||pf.ActionOrderMode!=4||pf.CurrentTownId!=Port||pf.ActionTargetTownId!=Port
          ||!ids.All(x=>pf.ShipInstanceIds.Contains((byte)x))||OwnFleet(ts)!=main||setupGold-ts.Gold>LimitFunds||ts.Tick-setupTick>240)
            throw Stop("formed fleet, primary fleet or cost/day limit gate");
        var ledger=ts.Rules.Proxy.Ledger(fleet);
        if(ledger.Expense>LimitFunds-(setupGold-ts.Gold))throw Stop("including incurred expenses would exceed cap");
        Log(ts,$"formed cost={setupGold-ts.Gold} dt={ts.Tick-setupTick} main-same={OwnFleet(ts)==main} {State(ts)}");
        lastTick=ts.Tick;
        directCharge=setupGold-ts.Gold;
        prior=Snapshot(ts);
    }

    public static void After(TapeSession ts)
    {
        if(prior==null)return;
        if(ts.Session.Pending.Screen==ScreenId.NavalBattleView||ts.Session.Screen.InNavalBattle==true
           ||ts.Session.Pending.MsgId==1523)
            throw Stop("main-fleet battle/support prompt; no main fleet fight or rescue permitted");
        var p=ts.World.Fleets[fleet];
        if(ts.Tick==lastTick)return;
        var localLedger=ts.Rules.Proxy.Ledger(fleet);
        if(directCharge+localLedger.Expense+localLedger.Invest>LimitFunds)
            throw Stop("local fleet expense broke initial 500k hard cap");
        lastTick=ts.Tick;
        Watch old=prior;
        var current=Snapshot(ts);
        var dialogs=ts.Session.Screen.Dialogs.Select(d=>d.Line).Where(d=>d.SpeakerPersonId==Person&&d.MsgId is >=2550 and <=2586).ToArray();
        bool sea=(p.NavigationFlags&9)==8&&p.ActionOrderMode==4&&p.ActionTargetTownId==Port, war=current.Relation==2&&current.E47;
        if(sea)atSea=true;
        if(sea&&war)hostileSea=true;
        var curFleetIndex = current.EnemyFleets.Where(a=>ts.Rules.NavalBattle.DistClass(p.PosX,p.PosY,a.X,a.Y)==0).Select(a=>a.Id);
        var oldFleetIndex = old.EnemyFleets.Where(a=>ts.Rules.NavalBattle.DistClass(p.PosX,p.PosY,a.X,a.Y)==0).Select(a=>a.Id);
        string close=string.Join(',',curFleetIndex.Concat(oldFleetIndex).Distinct());
        bool fight=war&&close.Length>0&&dialogs.Length>0;
        var changes=string.Join(',', current.EnemyFleets.Where((e,i)=>e.Ships!=old.EnemyFleets[i].Ships).Select(e=>e.Id));
        if(fight)
        {
            string words=string.Join('|',dialogs.Select(d=>$"{d.MsgId}:{d.Text}"));
            string key=$"{close}/{words}/{changes}/{current.EnemyTreasury}/{current.EnemyShares}";
            if(key!=lastContactKey)
                Log(ts,$"candidate contact nearby F{close}, P28 visible dialog [{words}], changed F{changes}, cash {old.EnemyTreasury}→{current.EnemyTreasury}, shares {old.EnemyShares}→{current.EnemyShares}. BEFORE {Format(old)} AFTER {Format(current)} own {State(ts)}");
            lastContactKey=key;
            contact=true;
            if(dialogs.Any(d=>d.MsgId is >=2560 and <=2572)
               &&(current.EnemyShipsLost(old, close)||current.EnemyTreasury<old.EnemyTreasury||current.EnemyShares<old.EnemyShares))
                enemyLoss=true;
        }
        string signal=$"{sea}/{war}/{p.ActionOrderMode}/{p.ActionTargetTownId}/{p.NavigationFlags}/{ShipState(ts,fleet)}";
        if(signal!=lastKey)
        {
            Log(ts,$"transition {State(ts)} {Format(current)}");
            lastKey=signal;
        }
        prior=current;
    }

    private static bool EnemyShipsLost(this Watch current,Watch previous,string close)
    {
        int Count(string s)=>s.Length==0?0:s.Split(',').Length;
        var nearby=close.Split(',').Select(int.Parse).ToHashSet();
        return current.EnemyFleets.Where(f=>nearby.Contains(f.Id))
            .Any(f=>Count(f.Ships)<Count(previous.EnemyFleets.Single(q=>q.Id==f.Id).Ships));
    }

    public static void Ending(TapeSession ts)
    {
        if(ts.CurrentTown!=29||!ts.IsInTownIdle())
            throw Stop("original legs did not reach the first ordinary T29 stop");
        Log(ts,$"FIRST T29 compare W26 t6240, coast-actions extra setup only; mode4-at-sea={atSea} hostile-at-sea={hostileSea} contact={contact} enemy-real-loss={enemyLoss} {State(ts)} {Format(Snapshot(ts))}");
        throw Stop("planned first T29 cutoff; no full campaign or repeat");
    }
}
