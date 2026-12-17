#!/usr/bin/env python3
"""R8 on generated W11+R4 last-mile. Use the real pier route map; no changes to game or navigation pathfinding."""
import sys, pathlib, hashlib, shutil, subprocess, os
from pathlib import Path
base, game, out = (Path(p).resolve() for p in sys.argv[1:])
if subprocess.check_output(["git","-C",str(game),"rev-parse","HEAD"],text=True).strip()!="f65a9713691fa784f2ab7332ec59044dd190a08a" or subprocess.check_output(["git","-C",str(game),"status","--porcelain","--untracked-files=no"],text=True).strip():
    raise SystemExit("R8 requires clean Core f65a9713")
pins={"CampaignCaribbeanPart2.cs":"fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f","CampaignNorthLime.cs":"039af00598c21f08470bd18038bde076917ea3eb88ccc2f9abc2374f92ac3652","TapeSession.cs":"77c315266e294966b297212773eb17c8906eb922ea2d930b238a85900daf13e5","SailingEngine.cs":"eacdee21367aa44ddabf701f3bf42abcbbffcad821f072197404edc704a62d36","CampaignSeaEastEnd.cs":"fcad1a32d2d896616e3edd7f1209d9a3bd083936b0202b242518f6d6beb103ff"}
for n,h in pins.items():
    if hashlib.sha256((base/n).read_bytes()).hexdigest()!=h:
        raise SystemExit("R8 requires the measured W11+R4 input: "+n)
out.mkdir(parents=True,exist_ok=False)
for p in list(base.glob("*.cs"))+list(base.glob("*.csproj")):
    shutil.copyfile(p,out/p.name)
def patch(n,a,b):
    p=out/n
    s=p.read_text()
    if s.count(a)!=1:
        raise ValueError((n,a))
    p.write_text(s.replace(a,b))
# Stock routes 152 / 92 / 159 need player shares at all four ports.
patch("CampaignNorthLime.cs",'        LogM($"卡恩內完成！','''        if(ts.Tick!=13188 || ts.Ops!=13147104 || ts.CurrentTown!=71)
            throw new InvalidOperationException($"R8 prefix drift t={ts.Tick} n={ts.Ops} T{ts.CurrentTown}");
        ts.R8RequireContract(71);
        LogM($"卡恩內完成！''')
patch("TapeSession.cs",'public void DepartManual(bool acceptAutoSupply = true, string doing = "出港")','public void DepartManual(bool acceptAutoSupply = true, string doing = "出港", int r8AutoTown = -1)')
patch("TapeSession.cs",'            Submit(new SelectDepartMenu(0), $"{doing}：選「手動航行」");','''            if(r8AutoTown>=0){
                Submit(new SelectDepartMenu(1),"R8 選自動移動");
                ClearDialogs();
                if (Session.Screen.RouteMap?.Frame?.PortSpots.Any(x=>x.TownId==r8AutoTown)!=true){
                    Submit(new SwitchRouteMapArea(6),"R8 航線圖轉新大陸區");
                    ClearDialogs();
                }
                if (Session.Screen.RouteMap?.Frame?.PortSpots.Any(x=>x.TownId==r8AutoTown)!=true)
                    throw new InvalidOperationException($"R8 T{r8AutoTown} is absent from route map area {Session.Screen.RouteMap?.AreaId}");
                Submit(new OpenRouteMapTownInfo(r8AutoTown),"R8 點航線圖目的港");
                ClearDialogs();
                if (Session.Screen.RouteMap?.Frame?.OverlapMenu!=null){
                    Submit(new PickRouteMapOverlap(0),"R8 重疊清單選港");
                    ClearDialogs();
                }
                if (Session.Screen.RouteMap?.Frame?.TownPanel?.CanAutoMove!=true)
                    throw new InvalidOperationException($"R8 T{r8AutoTown} port panel disallows auto move t={Tick}");
                Submit(new ConfirmAutoSailMove(),"R8 港口面板按自動移動");
                ClearDialogs();
                if (!Rules.Sailing.IsAutoSailing)
                    throw new InvalidOperationException($"R8 auto never began: t={Tick} screen={Session.Pending.Screen} prompt={Session.Pending.MsgId}");
                return;
            }
            Submit(new SelectDepartMenu(0), $"{doing}：選「手動航行」");''')
patch("TapeSession.cs",'    /// <summary>在王宮(6)或總督府(7)簽約（每次最多 20 點）。</summary>','''    public void R8RequireContract(int town){
        var s=World.Towns[town].ForceShares;
        string shares=string.Join(",",s.Where(x=>x.SharePercent>0 && x.ForceId<26).Select(x=>$"{x.ForceId}:{x.SharePercent}"));
        int empty=100-s.Where(x=>x.ForceId<26).Sum(x=>(int)x.SharePercent);
        bool royal=Rules.Town.IsFacilityOpen(town,6);
        bool governor=Rules.Town.IsFacilityOpen(town,7);
        Console.WriteLine($"[R8 contract] t={Tick} T{town} shares={shares} empty={empty} palace={royal} governor={governor}");
        if(Rules.Sailing.IsPassableForPlayer(town))return;
        if(CurrentTown!=town || !IsInTownIdle() || empty<=0 || (!royal&&!governor))
            throw new InvalidOperationException($"R8 stop: T{town} cannot sign on this W11 visit; empty={empty} palace={royal} governor={governor}; did not advance");
        var t0=Tick; var g0=Gold;
        int bought=SignContract(1,$"R8 T{town} 自航 1% 正規簽約");
        if(bought!=1 || !Rules.Sailing.IsPassableForPlayer(town))
            throw new InvalidOperationException($"R8 stop: T{town} SignContract returned {bought}, genuine player share still zero");
        Console.WriteLine($"[R8 contract] t={Tick} T{town} success ticks={Tick-t0} gold={g0-Gold}");
    }

    /// <summary>在王宮(6)或總督府(7)簽約（每次最多 20 點）。</summary>''')
patch("CampaignCaribbeanPart2.cs",'        ts.DepartManual(true, "離伯南布哥海搜第二證 #154");','''        var r8MapTick=ts.Tick;
        ts.R8RequireContract(69);
        var r8Route=ts.Rules.Sailing.AutoSailPath(69,67);
        string routeIds=r8Route==null ? "-" : string.Join(",",r8Route.Select(r=>r.Id));
        LogM($"[R8] chart={routeIds}, shares "+string.Join(" ",new[]{69,71,68,67}.Select(x=>$"T{x}:{CampaignNorthLime.Pct(ts.World,x,3)}")));
        if(routeIds!="152,92,159")throw new InvalidOperationException($"R8 stop: original route unavailable; returned {routeIds}");
        byte[] pre=ts.World.FlagshipCabinPersonIds.ToArray();
        int[] room=pre.Select((_,i)=>ts.Rules.Deck.RoomTypeOf(i)).ToArray();
        foreach(var (person,slot) in new (int,int)[]{(13,0),(14,1),(24,2),(21,7),(15,8),(3,14),(28,15)})
            if(ts.Rules.Deck.CompanionPool().Contains(person) && ts.Rules.Deck.CheckPlace(person,room[slot]).Ok)
                MainCampaign.SeatOfficer(ts,person,slot,"R8 正常甲板分派");
        LogM($"[R8] deck setup {ts.Tick-r8MapTick} ticks including contract / slots="+string.Join(",",pre.Select((a,i)=>$"{i}={room[i]}:{ts.World.FlagshipCabinPersonIds[i]}")));
        ts.DepartManual(true,"R8 伯南布哥碼頭自航",67);
        var r8Start=ts.Tick;
        LogM($"[R8] started at t={r8Start} reserves="+string.Join(" ",ts.Bot.PlayerShips.Select(sh=>$"{sh.Food}/{sh.Water}/crew{sh.SailorCount}")));
        int r8Previous=-1;
        bool declinedDock=false;
        while(ts.Tick<r8Start+1600){
            ts.ClearDialogs();
            if(ts.Rules.Sailing.AutoSailArrivedTown is int a && ts.Session.Pending.Kind==PendingKind.YesNo && ts.Session.Pending.MsgId is >=70 and <=76){
                if(a!=67) throw new InvalidOperationException($"R8 stop: native auto terminated at unintended T{a}, t={ts.Tick}");
                var before=ts.Tick;
                ts.Answer(false,"R8 到達波多韋羅，不靠港轉手航");
                ts.ClearDialogs();
                LogM($"[R8] arrived T67 autoTicks={before-r8Start}, declined docking ticks={ts.Tick-before}");
                declinedDock=true;
                break;
            }
            if(ts.Session.Pending.Screen!=ScreenId.OceanSceneView || !ts.Rules.Sailing.IsAutoSailing)
                throw new InvalidOperationException($"R8 stop: auto ended t={ts.Tick} screen={ts.Session.Pending.Screen} prompt={ts.Session.Pending.MsgId} at {ts.Bot.PlayerFleet.PosX},{ts.Bot.PlayerFleet.PosY}");
            if(ts.Session.Pending.Kind==PendingKind.YesNo){
                if(ts.Session.Pending.MsgId!=99)throw new InvalidOperationException($"R8 stop: unexpected live auto question msg={ts.Session.Pending.MsgId}");
                ts.Answer(false,"R8 月初訊息不詳閱");
                continue;
            }
            int rid=ts.Rules.Sailing.AutoSailRoute?.Id??-1;
            if(rid!=r8Previous){LogM($"[R8] now route={rid}");r8Previous=rid;}
            ts.SeaStep(1,"R8 正規自航一刻");
        }
        if(!declinedDock)throw new InvalidOperationException($"R8 stop: no actual arrival after {ts.Tick-r8Start} ticks");
        var r8DockTick=ts.Tick;
        for(int i=0;i<pre.Length;i++)
            if(pre[i]==236 && ts.World.FlagshipCabinPersonIds[i]!=236){
                ts.Submit(new OpenDeck(),"R8 恢復原甲板");
                ts.ClearDeckEvents();
                ts.Submit(new DeckOp(DeckOpKind.Slot,i),"R8 拿下臨時甲板人員");
                ts.ClearDialogs();
                ts.Submit(new DeckOp(DeckOpKind.Unassigned),"R8 放回待命");
                ts.ClearDialogs();
                while(ts.Session.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView){
                    ts.Submit(new DeckOp(DeckOpKind.Leave),"R8 離開甲板");
                    ts.ClearDialogs();
                }
            }
        for(int i=0;i<pre.Length;i++)
            if(pre[i]!=236 && ts.World.FlagshipCabinPersonIds[i]!=pre[i])
                MainCampaign.SeatOfficer(ts,pre[i],i,"R8 復原原有任務分配");
        if(!pre.SequenceEqual(ts.World.FlagshipCabinPersonIds))
            throw new InvalidOperationException("R8 stop: original hand-sail deck could not be restored through the normal UI");
        LogM($"[R8] hand-sail transfer={ts.Tick-r8DockTick}, elapsed since E128={ts.Tick-r8MapTick} supply={ts.Rules.Pier.SailableDays()}d");
''')
e=dict(os.environ,R5CAP="joint99",R5G="mix",BOT02_MODE="x2",R6CASH="56000000",R3WEST_E29="3",R3WEST_CROSS="1",R3WEST_INN="0",R3WEST_CARGO="1",BASRA_REST="1",DOTNET_GCHeapHardLimit="68000000",DOTNET_GCConserveMemory="6",DOTNET_CLI_HOME=str(out))
for name, cmd, limit in [
 ("build",["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"],120),
 ("run",["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(out),"--notape"],230)]:
    p=out/(name+".log")
    with p.open("wb") as f:
        r=subprocess.run(cmd,cwd=out,env=e,stdout=f,stderr=subprocess.STDOUT,timeout=limit)
    print(name,r.returncode,hashlib.sha256(p.read_bytes()).hexdigest(),flush=True)
    if r.returncode:
        print(p.read_text()[-4400:])
        raise SystemExit(r.returncode)
    if name=="run":
        print("\n".join(l for l in p.read_text().splitlines() if any(k in l for k in ("[R8", "#154 水晶","[FINISH]","RESULT_JSON"))))

