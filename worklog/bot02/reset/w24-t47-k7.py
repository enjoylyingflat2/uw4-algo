#!/usr/bin/env python3
"""Single normal-game W24, W21 base seed 503003: up to two early T47 K7 letters F15/F16."""
import hashlib,sys
from pathlib import Path
assert len(sys.argv)==4 and not Path(sys.argv[3]).exists()
src=Path(sys.argv[1])
files=sorted([*src.glob("*.cs"),src/"Sprint.csproj"],key=lambda p:p.name)
digest=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
assert hashlib.sha256("".join(f"{digest(p)}  {p.name}\n" for p in files).encode()).hexdigest()=="a2720a63a2dd70a4b0f9f18c268c11e206b6802179027132e438d40bb860416b"
def once(s,k,v):
    assert s.count(k)==1,k
    return s.replace(k,v,1)
def adjust(stage):
    f=stage/"MainCampaign.cs"
    s=f.read_text()
    k='        LogM("麻六甲 7型+27型 改裝與編組完成");'
    s=once(s,k,k+'\\n        TryW24EarlyT47(ts);'.replace("\\n","\n"))
    k='        LogM($"首抵卡利亥特(耗{legCal1.Ticks}刻)");'
    s=once(s,k,k+'\\n        ReportW24(ts,"first T42 after settlement window");'.replace("\\n","\n"))
    k='    public static void ExecuteSeg1A(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)'
    helper=r'''
    internal static void ReportW24(TapeSession ts,string stage)
    {
        int Share(int p,int f)=>ts.Rules.Town.GetForceShare(p,f);
        var ports=Enumerable.Range(0,97).Where(p=>Share(p,15)>0||Share(p,16)>0)
            .Select(p=>$"{p}:{Share(p,15)}/{Share(p,16)}");
        string leaders=string.Join(",",new[]{15,16}.Select(f=>{
            int pid=ts.Rules.Schemes.Leader(f);
            return pid<235?$"{f}:{pid}={ts.World.GetPerson(pid).TalkMark}":$"{f}:unavailable";
        }));
        Console.WriteLine($"[W24] {stage} D{ts.Day}+{ts.RemTick} t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} gold={ts.Gold} rel15/16={SchemeRules.State(ts.World,15,16)} friendship={SchemeRules.Friendship(ts.World,15,16)} cap15={ts.World.Forces[15].CapitalTownId} cap16={ts.World.Forces[16].CapitalTownId} overlords={ts.World.Forces[15].OverlordForceId}/{ts.World.Forces[16].OverlordForceId} leaders={leaders} T47-rivals={string.Join(',',ts.Rules.Schemes.RegionRivals(47))} shares15/16=[{string.Join(',',ports)}]");
    }

    private static void TryW24EarlyT47(TapeSession ts)
    {
        uint begin=ts.Tick;
        long gold=ts.Gold;
        void Stop(string reason){
            ReportW24(ts,"blocked: "+reason);
            throw new InvalidOperationException("[W24] guard not triggered: "+reason);
        }
        bool Eligible()=>ts.Rules.Schemes.RegionRivals(47).Contains(15) && ts.Rules.Schemes.RegionRivals(47).Contains(16);
        ReportW24(ts,"opening preflight");
        if(ts.CurrentTown!=47||!ts.IsInTownIdle()||!ts.Rules.Town.IsFacilityOpen(47,4))
            Stop("not first T47 lawful tavern");
        if(SchemeRules.State(ts.World,15,16)==2) Stop("already at war without a player letter");
        for(int d=0;d<2&&!Eligible();d++){
            ts.DrinkInTavern($"W24 正常喝一杯查本地首領 {d+1}/2");
            ReportW24(ts,$"drink {d+1}");
            if(ts.Tick!=begin) Stop("a drink changed the clock");
        }
        if(!Eligible()) Stop("two optional drinks did not reveal both F15 and F16 as legal local rivals");
        if(ts.World.GetPerson(3).State>=3||!ts.Rules.Deck.CheckPlace(3,19).Ok)
            Stop($"Huamei cannot legally fill strategy room without rest; health={ts.World.GetPerson(3).State}");
        if(ts.Rules.Schemes.FreePlayerSlot()<0) Stop("no immediately free plan slot");
        var ship=ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
        int home=Array.IndexOf(ts.World.FlagshipCabinPersonIds,(byte)3);
        int staff=Array.IndexOf(ship.RoomTypes,(byte)19);
        if(home<0) Stop("Huamei not already on the current flagship deck");
        if(staff<0){
            if(!ts.Rules.Town.IsFacilityOpen(47,2)) Stop("no open shipyard for a strategy cabin");
            staff=Enumerable.Range(0,ship.RoomTypes.Length)
                .Where(i=>ship.RoomTypes[i] is >=12 and <=20 && ship.RoomTypes[i]!=15 && ts.World.FlagshipCabinPersonIds[i]==236)
                .OrderBy(i=>i==12?0:1).ThenBy(i=>i).FirstOrDefault(-1);
            if(staff<0) Stop("no empty ordinary convertible room");
            ts.RemodelFlagshipCabin(staff,19,"W24 提早安裝既有正常參謀室");
            if(ts.Tick-begin!=96||ship.RoomTypes[staff]!=19) Stop($"refit not the planned two-day one-room job: dt={ts.Tick-begin}");
            home=Array.IndexOf(ts.World.FlagshipCabinPersonIds,(byte)3);
            if(home<0||!ts.IsInTownIdle()) Stop("cannot confirm Huamei / town after normal refit");
        }
        if(home!=staff) ts.SwapCabinSlots(home,staff,"W24 正常暫任華梅參謀");
        int sent=0;
        try {
            if(ts.Rules.Crew.FindFlagshipRolePerson(2)!=3) Stop("staff switch did not enable Huamei");
            int a=ts.Rules.Schemes.PlanEstimate(3,16)>ts.Rules.Schemes.PlanEstimate(3,15)?16:15;
            int b=a==15?16:15;
            if(ts.World.Forces[3].OverlordForceId==a) Stop("first target is the player's overlord");
            for(int attempt=0;attempt<2 && ts.Tick-begin<=144;attempt++){
                if(!ts.IsInTownIdle()||!Eligible()||!CampaignCaribbean.CanPlanToday(ts,47)||!ts.Rules.Schemes.PlanMenu(47).Contains(7)||ts.Rules.Schemes.FreePlayerSlot()<0){
                    if(sent==0) Stop($"no immediately valid plan at T47: inTown={ts.IsInTownIdle()} eligible={Eligible()} daily={CampaignCaribbean.CanPlanToday(ts,47)} menu={string.Join(',',ts.Rules.Schemes.PlanMenu(47))} slot={ts.Rules.Schemes.FreePlayerSlot()}");
                    break;
                }
                int Match()=>ts.World.SchemeSlots.Count(x=>x.Kind==7 && x.ForceA==3 && x.ForceB==a && x.TargetForceId==b);
                int before=Match();
                uint t=ts.Tick;
                ts.Submit(new EnterFacility(4),"W24 進酒館寄一封普通假文書");
                ts.ClearDialogs();
                if(ts.Session.Pending.Screen!=ScreenId.TavernMenu || ts.Session.Pending.MenuOptions?.Any(x=>x.Index==3&&x.Enabled)!=true)
                    Stop("actual tavern does not display the legal planning option");
                ts.Submit(new SelectTavernMenu(3),"W24 確定計劃");
                ts.ClearDialogs();
                if(ts.Session.Pending.Screen!=ScreenId.PlanMenu||ts.Session.Pending.MenuOptions?.Any(x=>x.Index==7&&x.Enabled)!=true)
                    Stop("actual plan menu lacks legal K7");
                ts.Submit(new ChooseMenuItem(7),"W24 選製作假文書");
                ts.ClearDialogs();
                void Pick(int f,string which){
                    if(ts.Session.Pending.Screen!=ScreenId.SelectForceView||ts.Session.Pending.Panel is not SelectListPanel) Stop($"actual UI lacks {which} force panel");
                    var idPanel=(SelectListPanel)ts.Session.Pending.Panel!;
                    int ix=Array.IndexOf(idPanel.Ids.ToArray(),f);
                    if(ix<0||ts.Session.Pending.MenuOptions?.Any(x=>x.Index==ix&&x.Enabled)!=true)
                        Stop($"actual UI did not offer force {f} on {which} list [{string.Join(',',idPanel.Ids)}]");
                    ts.Submit(new ChooseMenuItem(ix),$"W24 選正常 {which} F{f}");
                    ts.ClearDialogs();
                }
                Pick(a,"收件勢力"); Pick(b,"指向勢力");
                if(ts.Session.Pending.Kind!=PendingKind.YesNo) Stop("actual K7 confirmation not presented");
                if(ts.Tick!=t) Stop("planning unexpectedly advanced time before a letter");
                ts.Answer(true,"W24 確認發出正常假文書");
                ts.ClearDialogs();
                if(Match()-before!=1||ts.Tick-t!=48) Stop($"confirmation did not queue exactly one letter and one day; dt={ts.Tick-t}");
                ++sent;
                Console.WriteLine($"[W24] sent={sent} recipient={a} target={b} t={ts.Tick} costDayTicks={ts.Tick-begin} estimate={ts.Rules.Schemes.PlanEstimate(3,a)}");
                if(ts.Session.Pending.Screen==ScreenId.TavernMenu){ts.Submit(new LeaveFacility(),"W24 離開酒館不等結果");ts.ClearDialogs();}
            }
        }finally{
            if(home!=staff && ts.IsInTownIdle() && ts.World.FlagshipCabinPersonIds[staff]==3)
                ts.SwapCabinSlots(staff,home,"W24 華梅正常復位");
        }
        if(sent==0||ts.Tick-begin>192||!ts.IsInTownIdle()) Stop($"budget or lawfulness guard: sent={sent} dt={ts.Tick-begin}");
        Console.WriteLine($"[W24] departure sends={sent} dt={ts.Tick-begin} fee-incl-refit={gold-ts.Gold}");
        ReportW24(ts,"leave first T47 without waiting");
    }

'''
    f.write_text(once(s,k,helper+k))
    f=stage/"CampaignSeaEastEnd.cs"
    s=f.read_text()
    k='        LogM("承接 07-africa-india 起點（麻六甲 T47）");'
    s=once(s,k,k+'\\n        MainCampaign.ReportW24(ts,"return T47 before handling F16");'.replace("\\n","\n"))
    f.write_text(s)
sys.argv[4:]=["503003"]
p=Path(__file__).resolve().with_name("w11-seeds.py")
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
exec(compile(s,str(p),"exec"))
