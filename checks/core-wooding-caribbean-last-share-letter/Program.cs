using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
bool rumorMode=args.Contains("last-share-rumor");
bool shortLeg=args.Contains("short-leg");
bool bearingMode=args.Contains("e88-to-161-public-bearing")||shortLeg;
bool atSeaMode=bearingMode||args.Contains("e88-to-161-at-sea");
bool mapMode=atSeaMode||args.Contains("e88-to-161-map");
bool materialMode=mapMode||args.Contains("e88-to-180");
foreach(var (fleetPresent,preloaded187) in rumorMode ? new[]{(true,false)} : mapMode ? new[]{(false,false),(false,true)} : new[]{(true,false),(false,false)})
{
    const int town=67, enemy=19, alreadyGone=18, gov=7;
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    int player=w.PlayerForceId;
    var own=w.Fleets[w.PlayerFleetId];
    own.CurrentTownId=town; own.NavigationFlags&=247;w.CurrentFacilityId=13;
    if(bearingMode)
    {
        // Controlled port placement only: the inherited Basra ship coordinates otherwise survive normal departure.
        own.PosX=w.TownStatics[town].SeaEntryX;
        own.PosY=w.TownStatics[town].SeaEntryY;
        w.CurrentSeaAreaId=w.TownStatics[town].SeaAreaId;
    }
    w.Towns[town].TownFlags|=3;
    for(int i=0;i<w.Towns.Length;i++)foreach(var x in w.Towns[i].ForceShares)
       if(x.ForceId is enemy or alreadyGone){x.ForceId=26;x.SharePercent=0;}
    var rows=w.Towns[town].ForceShares;
    rows[0].ForceId=(byte)player;rows[0].SharePercent=99;
    rows[1].ForceId=enemy;rows[1].SharePercent=1;
    rows[2].ForceId=26;rows[2].SharePercent=0;
    w.Forces[enemy].CapitalTownId=town;
    w.Forces[alreadyGone].CapitalTownId=98;
    bool chosen=false;
    int activeEnemy=0;
    foreach(var fl in w.Fleets)
    {
        int f=fl.CommanderPersonId<w.Persons.Length?w.Persons[fl.CommanderPersonId].ForceId:26;
        if(f==alreadyGone)fl.NavigationFlags|=1;
        if(f!=enemy)continue;
        if(!chosen&&(fl.NavigationFlags&1)==0){chosen=true;activeEnemy=Array.IndexOf(w.Fleets,fl);if(fleetPresent)continue;}
        fl.NavigationFlags|=1;
    }
    if(!chosen)throw new InvalidOperationException("Base fixture had no active #19 fleet to retain.");
    w.ProtagonistFlags=(w.ProtagonistFlags&~3u)|2u;
    if(mapMode)
    {
        if((w.Items[187].Flags&4)!=0||(w.Items[161].Flags&4)!=0||(w.Items[180].Flags&4)!=0||(w.Items[198].Flags&4)!=0)
            throw new InvalidOperationException("Base scenario unexpectedly preholds material, map or proof.");
        if(preloaded187)w.Items[187].Flags|=4;
        Console.WriteLine($"Fixed scenario initial #187 ownership explicitly supplied: {preloaded187}; no Veracruz live state transferred.");
    }
    if(rumorMode)
    {
        // Controlled fixture only: a publicly known enemy and a trained, healthy staff officer.
        w.Persons[w.Forces[enemy].LeaderPersonId].TalkMark=1;
        w.FlagshipCabinPersonIds[29]=32;
        w.Persons[32].Stats[3]=100; w.Persons[32].Stats[5]=100;
        w.Persons[32].SeaExp=300000; w.Persons[32].TradeExp=300000;
    }
    var lockOthers=new EventStateSnapshot(Enumerable.Range(1,399).Where(i=>i!=88&&(!mapMode||i!=263)&&(!materialMode||i is not (89 or 159 or 161))).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,lockOthers,resumeFromSave:true);
    void Check(bool ok,string where){if(!ok)throw new InvalidOperationException($"{where} fleet={fleetPresent}, {s.Pending.Screen}: {s.Pending.Text}; caps {w.Forces[18].CapitalTownId}/{w.Forces[19].CapitalTownId}; t{w.WorldTick}");}
    void Send(PlayerAction a){var r=s.Submit(a);Check(r.Accepted,$"{a} rejected {r.Reason}");}
    void Drain(){for(int i=0;i<400&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(new AdvanceDialog());}
    int Share(int f)=>s.Screen.TownInfo?.TopForces.Where(q=>q.ForceId==f).Sum(q=>q.SharePercent)??-1;
    Drain();
    var before=s.Screen.TownInfo;
    Check(before?.TownId==town&&before.FacilityOpen[gov]&&Share(player)==99&&Share(enemy)==1&&
       (!fleetPresent||before.TopForces.Any(x=>x.ForceId==enemy&&x.ShowCapitalFlag&&x.FleetCount==1))&&
       !s.PlayedEvents.Contains(88)&&(w.Items[180].Flags&4)==0,"fixed legal dock with last 1%, varying only active fleet");
    Check(w.Fleets.Count(x=>(x.NavigationFlags&1)==0&&x.CommanderPersonId<w.Persons.Length&&w.Persons[x.CommanderPersonId].ForceId==enemy)==(fleetPresent?1:0),"setup Only: exact #19 active fleets; UI may hide a zero count");
    uint tick=w.WorldTick,gold=before!.TreasuryGold;
    Check(w.Forces[player].DiplomaticStates[enemy]!=2,"not at war initially");
    Send(new EnterFacility(gov));Drain();
    Check(s.Pending.Screen==ScreenId.PalaceMenu,"public governor menu");
    var use=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled&&x.Text=="使用推薦信");
    Check(use is not null,"public recommendation option");
    int log0=s.DialogLog.Count;
    Send(new ChooseMenuItem(use!.Index));Drain();
    Check(s.Pending.Screen==ScreenId.PalaceMenu,"letter completed");
    bool keeps=s.Pending.MenuOptions?.Any(x=>x.Enabled&&x.Text=="使用推薦信")==true;
    var lines=s.DialogLog.Skip(log0).Select(x=>x.Text).ToArray();
    var exit=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Text.StartsWith("離開",StringComparison.Ordinal));
    Check(exit is not null,"public exit to town");
    Send(new ChooseMenuItem(exit!.Index));Drain();
    bool announced=lines.Any(x=>x.Contains("埃斯康特軍解散了",StringComparison.Ordinal));
    Check(announced==!fleetPresent&&keeps==fleetPresent&&(w.ProtagonistFlags&3)==(fleetPresent?2u:0u)&&
       w.WorldTick-tick==(fleetPresent?0u:48u)&&w.Forces[player].DiplomaticStates[enemy]!=2&&
       (w.Fleets[w.PlayerFleetId].NavigationFlags&8)==0&&w.Fleets[w.PlayerFleetId].CurrentTownId==town&&
       s.Pending.Screen==ScreenId.TownSceneView&&s.EventRecordState(88).Completed==!fleetPresent&&
       Share(player)==(fleetPresent?99:100)&&Share(enemy)==(fleetPresent?1:0)&&s.Screen.TownInfo?.TreasuryGold==gold&&
       w.Forces[enemy].CapitalTownId==(fleetPresent?town:98)&&w.Forces[alreadyGone].CapitalTownId==98&&
       s.PlayedEvents.Contains(88)==!fleetPresent&&((w.EventFlags[1]&(1u<<18))!=0)==!fleetPresent&&
       (w.Items[180].Flags&4)==0,"public last share, dissolution, and E88 flag");
    Console.WriteLine($"PASS isolated Porto Velho: #19 active-fleet {(fleetPresent?1:0)}, player/#19 {Share(player)}/{Share(enemy)}, recommendations kept {keeps}, +{w.WorldTick-tick} ticks, #19 capital {w.Forces[enemy].CapitalTownId}, E88 {s.PlayedEvents.Contains(88)}, public dissolution {announced}, #180 not obtained; {string.Join(" | ",lines)}");
    if(rumorMode)
    {
        // Existing public recommendation attempt above is the negative control in the same world:
        // no spend, no time, no shares, no role/intel/plot change.
        Check(s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(4)==true,"public tavern exists");
        Send(new EnterFacility(4));Drain();
        Check(s.Pending.Screen==ScreenId.TavernMenu,"public tavern opened");
        Console.WriteLine($"Public tavern {string.Join('|',s.Pending.MenuOptions!.Select(m=>m.Text))}; fixture high experience/int/luck on #32, #19 intel=1 and retained fleet #{activeEnemy}, no RNG edits.");
        Check(s.Pending.MenuOptions?.Any(m=>m.Index==3&&m.Enabled)==true,"single fixture must expose public plan");
        Send(new SelectTavernMenu(3));Drain();
        Check(s.Pending.Screen==ScreenId.PlanMenu,"public PlanMenu");
        Console.WriteLine("Plan options "+string.Join('|',s.Pending.MenuOptions!.Select(x=>x.Text)));
        Check(s.Pending.MenuOptions?.Any(x=>x.Index==8&&x.Enabled&&x.Text=="壞話")==true,"single fixture must expose public rumor");
        var staff = w.Persons[32]; var targetLeader=w.Persons[w.Forces[enemy].LeaderPersonId];
        static int SetupScheming(Person p)=>(AbilityRules.ModStat(p,3)+AbilityRules.ModStat(p,5))*(AbilityRules.CompositeLevel(p)+100)/150;
        int staffValue=SetupScheming(staff), leaderValue=SetupScheming(targetLeader);
        Check(staffValue==400&&leaderValue==137&&staffValue-leaderValue/2==332,"explicit fixture ability, healthy, no scheming equipment");
        Console.WriteLine($"Fixture derived scheming at send: staff {staffValue}, target leader {leaderValue}, E-prime {staffValue-leaderValue/2}; no RNG edited.");
        Send(new ChooseMenuItem(8));Drain();
        var forces=s.Pending.Panel as SelectListPanel??throw new InvalidOperationException("No public force choices");
        int ep=forces.Ids.ToList().IndexOf(enemy);Check(ep>=0,"#19 available");
        Send(new ChooseMenuItem(ep));Drain();
        var ports=s.Pending.Panel as SelectListPanel??throw new InvalidOperationException("No public port choices");
        int tp=ports.Ids.ToList().IndexOf(town);Check(tp>=0,"last town available");
        Send(new ChooseMenuItem(tp));Drain();
        Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.Text?.Contains("埃斯康特軍")==true,"specific public confirmation");
        Console.WriteLine("Public targeted confirmation: "+s.Pending.Text);
        int fromCommit=s.DialogLog.Count;
        Check(s.AnswerYesNo(true).Accepted,"submit one rumor");
        Drain();
        Check(s.Pending.Screen==ScreenId.TavernMenu&&w.WorldTick==48&&w.Forces[player].TreasuryGold==gold-1000,"one public submission, +48 tick and -1000");
        Send(new SelectTavernMenu(4));Drain();
        for(int d=0;d<12&&!s.DialogLog.Skip(fromCommit).Any(l=>l.MsgId is 399 or 400);d++)
        {
            Send(new EnterFacility(8));Drain(); Check(s.Pending.Screen==ScreenId.InnMenu,"public wait at inn");
            Send(new SelectInnMenu(0));Drain();
            Check(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387&&s.AnswerYesNo(true).Accepted,"explicit one-gold lodging fee");Drain();
            Check(s.Pending.Screen==ScreenId.InnMenu,"public overnight complete");
            Send(new SelectInnMenu(2));Drain();
            if(w.WorldTick<=432) Check(Share(player)==99&&Share(enemy)==1&&s.Screen.TownInfo!.TopForces.Any(x=>x.ForceId==enemy&&x.ShowCapitalFlag&&x.FleetCount==1)&&(w.Fleets[activeEnemy].NavigationFlags&1)==0&&!s.PlayedEvents.Contains(88),"same actual fleet present through the last public pre-settlement observation");
            Console.WriteLine($"Wait t{w.WorldTick}; public player/#19 shares {Share(player)}/{Share(enemy)}, gold {s.Screen.TownInfo?.TreasuryGold}; #19 public capital/fleets {string.Join(',',s.Screen.TownInfo!.TopForces.Where(x=>x.ForceId==enemy&&x.ShowCapitalFlag).Select(x=>x.FleetCount))}.");
        }
        var result=s.DialogLog.Skip(fromCommit).ToArray();
        bool success=result.Any(x=>x.MsgId==399), failed=result.Any(x=>x.MsgId==400);
        bool announcedAfter=result.Any(x=>x.MsgId==363&&x.Text.Contains("埃斯康特軍"));
        Check(success&&!failed&&result.Count(x=>x.MsgId==398)==1&&result.Count(x=>x.MsgId==399)==1&&w.WorldTick==480&&w.Forces[player].TreasuryGold==gold-1009,"exactly one rumor, t480, minus thousand and nine one-gold stays");
        Console.WriteLine($"Public outcome: {string.Join(" | ",result.Where(x=>x.MsgId is 398 or 399 or 400 or 363).Select(x=>x.Text))}");
        if(success)
        {
            int forceAfter=w.Fleets[activeEnemy].CommanderPersonId<w.Persons.Length?w.Persons[w.Fleets[activeEnemy].CommanderPersonId].ForceId:26;
            Console.WriteLine($"Retained fixture fleet {activeEnemy}, after public settlement diagnostic NavigationFlags={w.Fleets[activeEnemy].NavigationFlags}, commander force={forceAfter}.");
            Check(Share(player)==99&&Share(enemy)==0&&announcedAfter&&(w.Fleets[activeEnemy].NavigationFlags&1)!=0&&
                  activeEnemy==23&&forceAfter==26&&w.Forces[enemy].CapitalTownId==98&&s.PlayedEvents.Count(i=>i==88)==1&&s.EventRecordState(88).Completed&&(w.ProtagonistFlags&3)==2,
                "rumor removed final share despite one active fleet, aired dissolution and E88");
        }
        Check(w.Forces[player].DiplomaticStates[enemy]!=2&&(w.Items[180].Flags&4)==0&&(w.Items[198].Flags&4)==0&&own.CurrentTownId==town,
            "no combat, no separate material/proof, stayed in port");
        Console.WriteLine($"PASS public last-share rumor settled at t{w.WorldTick}, successful {success}, E88 {s.PlayedEvents.Contains(88)}, #180 not held, only one plan.");
        continue;
    }
    if(!materialMode||fleetPresent)continue;
    Check(s.EventRecordState(88).Completed&&!s.PlayedEvents.Contains(159)&&!s.PlayedEvents.Contains(89)&&
          !s.PlayedEvents.Contains(161)&&(w.Items[180].Flags&4)==0&&(w.Items[198].Flags&4)==0,"no pre-completed continuation state");
    uint t=w.WorldTick;
    Check(s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(8)==true,"public Porto Velho inn");
    Send(new EnterFacility(8));Drain();
    Check(s.PlayedEvents.Contains(159)&&s.EventRecordState(159).Completed&&s.Pending.Screen==ScreenId.InnMenu&&w.WorldTick==t,
          "E159 from public inn entrance without lodging");
    Send(new SelectInnMenu(2));Drain();
    Check(s.PlayedEvents.Contains(89)&&s.EventRecordState(89).Completed&&s.Pending.Screen==ScreenId.TownSceneView&&w.WorldTick==t,
          "E89 upon inn exit with no elapsed ticks");
    Check(s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(11)==true,"public city gate open after ritual");
    int prior=s.DialogLog.Count;
    Send(new EnterFacility(11));Drain();
    bool material=(w.Items[180].Flags&4)!=0;
    Console.WriteLine($"E161 public gate after E88 then E159/E89: played {s.PlayedEvents.Contains(161)}, #180 held {material}, ruin21 explored {(w.RuinStates[21]&1)!=0}, elapsed {w.WorldTick-t}, {s.Pending.Screen}/{s.Pending.Text}, choices [{string.Join('|',s.Pending.MenuOptions?.Select(x=>x.Text)??[])}].");
    Console.WriteLine("Public gate closing dialogue: "+string.Join(" | ",s.DialogLog.Skip(prior).TakeLast(10).Select(x=>x.Text)));
    var last=s.DialogLog.Skip(prior).Select(x=>x.Text).ToArray();
    Check(t==48&&w.WorldTick==t&&s.PlayedEvents.Contains(161)&&material&&(w.RuinStates[21]&1)!=0&&
          last.Any(x=>x.Contains("得到了典禮用的小刀",StringComparison.Ordinal))&&
          last.Any(x=>x.Contains("發現了馬丘比丘",StringComparison.Ordinal))&&
          (w.Items[198].Flags&4)==0&&s.Pending.Screen==ScreenId.TownSceneView&&s.Screen.TownInfo?.TreasuryGold==gold,
          "exact public gate award #180 and explored ruin21, no further time/cost or true proof");
    Console.WriteLine("PASS actual #180 awarded after public E161; Core's 6.1 altar minigame is stubbed success, not a retail puzzle solve or #198.");
    if(!mapMode)continue;
    Check(((w.Items[187].Flags&4)!=0)==preloaded187&&(w.Items[161].Flags&4)==0&&
          !s.PlayedEvents.Contains(263)&&s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(3)==true,
          "one known material, second only in positive setup, no map yet, public pier");
    int report=s.DialogLog.Count;
    Send(new EnterFacility(3));Drain();
    bool awarded=(w.Items[161].Flags&4)!=0;
    bool kept180=(w.Items[180].Flags&4)!=0;
    var scene=s.DialogLog.Skip(report).Select(x=>x.Text).ToArray();
    Check(awarded==preloaded187&&kept180!=preloaded187&&(w.Items[187].Flags&4)==0&&
          (w.Items[198].Flags&4)==0&&s.PlayedEvents.Contains(263)==preloaded187&&
          s.EventRecordState(263).Completed==preloaded187&&w.WorldTick==t&&w.Forces[player].TreasuryGold==gold&&
          own.CurrentTownId==town&&(own.NavigationFlags&8)==0,
          "actual public E263 map, material consumption or omission, no proof, spend, departure or elapsed time");
    Console.WriteLine($"PASS public E263 at t{t}: setup #187={preloaded187}, #180 now held {kept180}, #187 absent, map#161 held {awarded}, actual proof#198 absent; {string.Join(" | ",scene)}.");

    if(atSeaMode&&awarded)
    {
        CheckMap("Port");
        if(s.Pending.Screen==ScreenId.TownSceneView){Send(new EnterFacility(3));Drain();}
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 958){
          uint refillTime=w.WorldTick, beforeRefill=w.Forces[player].TreasuryGold;
          Console.WriteLine("PUBLIC refill offer: "+s.Pending.Text);
          Check(s.AnswerYesNo(args.Contains("refill")).Accepted,"public refill decision");Drain();
          Console.WriteLine($"PUBLIC refill settled cash {beforeRefill}->{w.Forces[player].TreasuryGold}, time {refillTime}->{w.WorldTick}.");
        }
        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==962){Check(s.AnswerYesNo(false).Accepted,"keep ratio");Drain();}
        Check(s.Pending.Screen==ScreenId.PierMenu,"public pier departure after E263");
        if(args.Contains("auto-access"))
        {
            var autoBaseline=w.WorldTick;
            Send(new SelectPierMenu(0));Drain();Send(new SelectDepartMenu(1));Drain();
            Check(s.Screen.RouteMap?.Frame?.IsAutoSail==true,"public auto-sail chart");
            if(s.Screen.RouteMap?.AreaId!=6){Send(new SwitchRouteMapArea(6));Drain();}
            var chartAuto=s.Screen.RouteMap!.Frame!;
            Console.WriteLine($"Public auto destination {string.Join(" | ",s.Screen.AutoSailTargets??[])}");
            Check(s.Screen.AutoSailTargets?.Count==0,"no legal auto destination in this controlled prefix");
            var spot=chartAuto.PortSpots.FirstOrDefault(x=>x.TownId==70);
            Console.WriteLine($"Public Trujillo spot {spot}, marker={chartAuto.Ports.FirstOrDefault(x=>x.TownId==70)}; Route160 visible={chartAuto.Routes.Any(x=>x.RouteId==160)}");
            Check(spot==null&&chartAuto.Routes.Any(x=>x.RouteId==160),"line present but no public destination hotspot");
            if(spot!=null){
              var res=s.Submit(new OpenRouteMapTownInfo(70));Drain();
              var info=s.Screen.RouteMap?.Frame?.TownPanel;
              Console.WriteLine($"Public Trujillo open {res.Accepted}/{res.Reason}; can auto={info?.CanAutoMove}; share rows {string.Join(" | ",info?.Info.TopForces??[])}");
              if(info!=null){Send(new CloseRouteMapTownInfo());Drain();}
            }
            Send(new OpenDeck());Drain();
            var deck=s.Screen.Panel as DeckPanel;
            Check(deck!=null,"public deck");
            foreach(var room in deck!.Slots.Where(x=>x.RoomType is 3 or 5)) Console.WriteLine($"Public auto staffing slot {room.Slot}, {room.RoomName}: {room.PersonName??"empty"}, person {room.PersonId}, placeable={room.Placeable}");
            if(!deck.Personnel){Send(new DeckOp(DeckOpKind.ToggleMode));Drain();deck=(DeckPanel)s.Screen.Panel!;}
            var survey=deck.Slots.FirstOrDefault(x=>x.RoomType==3);
            Check(survey is {PersonId:236}&&deck.Personnel,"survey room empty");
            if(survey is {PersonId:236}&&deck.Personnel){
                Send(new DeckOp(DeckOpKind.Slot,survey.Slot));Drain();
                if(s.Screen.Panel is RecommendPanel rr){
                  Check(rr.Threshold==120&&rr.Candidates.Count==0,"current public roster has no qualifying survey person");
                  Console.WriteLine($"Recommend {rr.RoomName}/{rr.AbilityName} threshold {rr.Threshold}: {string.Join(" | ",rr.Candidates)}");
                  Send(new PanelOp(PanelOpKind.Cancel));Drain();
                }
                else throw new InvalidOperationException("Expected public recommendation panel");
            }
            Check(s.Screen.Panel is DeckPanel,"return to deck without assignment");
            Send(new DeckOp(DeckOpKind.Leave));Drain();
            Send(new CloseAutoSailTarget());Drain();
            Check(w.WorldTick==autoBaseline&&own.CurrentTownId==67&&(own.NavigationFlags&8)==0,"no departure or time");
            Console.WriteLine($"PASS public auto access audit t{autoBaseline}->{w.WorldTick}, docked at #67, no assignment or sailing.");
            continue;
        }
        Send(new SelectPierMenu(0));Drain();Send(new SelectDepartMenu(0));Drain();
        for(int i=0;i<6&&s.Pending.Kind==PendingKind.YesNo;i++)
        {
            Check(s.Pending.Text?.Contains("宣戰")!=true&&s.AnswerYesNo(true).Accepted,"normal launch confirmation only");Drain();
        }
        Check(s.Pending.Screen==ScreenId.OceanSceneView,"normally departed before reading map");
        var target=CheckMap("Ocean before first sail step");
        if(!bearingMode)continue;
        uint beforeChart=w.WorldTick;
        Send(new OpenRouteMap());Drain();
        if(s.Screen.RouteMap?.AreaId!=target.AreaId){Send(new SwitchRouteMapArea(target.AreaId));Drain();}
        var region=s.Screen.RouteMap;
        var chart=region?.Frame;
        var marker=chart?.Fleet;
        Console.WriteLine($"DIAG area {region?.AreaId} frame {chart?.BaseMapFrame} own={marker} ocean public={s.Screen.Ocean?.SeaAreaName}/{s.Screen.Ocean?.LatLonText}, chart public={chart?.LatLonText}, ports={chart?.Ports.Count}");
        Check(region?.AreaId==6&&chart?.BaseMapFrame==6&&marker is {X:>=16 and <=623,Y:>=64 and <=463},"same area public chart exposes self marker");
        Console.WriteLine($"PUBLIC BEARING: chart {chart!.BaseMapFrame}; own marker ({marker!.X},{marker.Y}); map#161 marker ({target.MapX},{target.MapY}); delta ({target.MapX-marker.X},{target.MapY-marker.Y}); route polylines={chart.Routes.Count}, public ports={chart.Ports.Count}.");
        Send(new CloseRouteMap());Drain();
        Check(s.Pending.Screen==ScreenId.OceanSceneView&&w.WorldTick==beforeChart,"public chart closed without time; no sailing/search");
        if(shortLeg){
            var line=chart.Routes.Single(r=>r.RouteId==160);
            int cx=marker.X+8,cy=marker.Y+8;
            Check(line.Points[0]==(cx,cy),"line160 starts at center of displayed own port marker");
            var next=line.Points[1];
            int h=(int)Math.Round(Math.Atan2((next.X-cx)*region!.Width/608.0,-(next.Y-cy)*region.Height/400.0)*128/Math.PI)&255;
            (int W,int F)[] Supplies(){
                Send(new OpenInfo());Drain();Send(new ChooseMenuItem(1));Drain();
                var panel=s.Screen.Panel as FleetInfoPanel;
                Check(panel!=null,"public Fleet Info details");
                var res=panel!.Ships.Select(q=>(q.Water,q.Food)).ToArray();
                Console.WriteLine("public individual stores: "+string.Join(";",res));
                Send(new PanelOp(PanelOpKind.Close));Drain();
                Send(new ChooseMenuItem(7));Drain();
                return res;
            }
            if(Supplies().Any(q=>q.W<=0||q.F<=0)){Console.WriteLine("STOP initial publicly observed per-ship shortage"); continue;}
            Console.WriteLine($"First displayed leg: center ({cx},{cy}) to ({next.X},{next.Y}), heading {h}; max96 ticks, no angle sweep.");
            bool trim=args.Contains("wind-trim");
            int consecutiveStall=0;
            static int Signed(int a)=>((a+128)&255)-128;
            double Distance(int x,int y)=>Math.Sqrt(Math.Pow(x-next.X,2)+Math.Pow(y-next.Y,2));
            Console.WriteLine($"Arm wind-trim={trim}; start distance {Distance(cx,cy):F3}px; displayed wind={s.Screen.Ocean?.WindAngle}, sail={s.Screen.Ocean?.SailAngle}, heading={h}.");
            int trimInputs=0;
            for(int n=0;n<96;n++){
                var v=s.Screen.Ocean;
                if(v==null||s.Pending.Screen!=ScreenId.OceanSceneView){Console.WriteLine("STOP Ocean interrupted "+s.Pending.Screen);break;}
                if(v.Water==0||v.Food==0){Console.WriteLine("STOP general shortfall");break;}
                if(trim){
                    // One policy: half displayed wind angle relative to ordered course, capped ±40° on the game's 256-unit gauge.
                    int wanted=Math.Clamp(Signed(v.WindAngle-h)/2,-40,40)/4*4;
                    int delta=Signed(wanted-Signed(v.SailAngle));
                    if(delta!=0){Send(new TurnSail(Math.Sign(delta)*4));trimInputs++;}
                }
                var t0=w.WorldTick;
                var result=s.Submit(new SailStep(1,Heading:h));Drain();
                if(!result.Accepted||s.Pending.Kind==PendingKind.YesNo||s.Pending.Screen!=ScreenId.OceanSceneView){Console.WriteLine($"STOP public boundary: {result.Reason} {s.Pending.Screen} {s.Pending.Text}");break;}
                var nextView=s.Screen.Ocean!;
                bool moved=nextView.FleetX!=v.FleetX||nextView.FleetY!=v.FleetY;
                consecutiveStall=moved?0:consecutiveStall+1;
                if(consecutiveStall>=8){Console.WriteLine($"STOP observed eight consecutive frames with no public displacement, t{w.WorldTick} (do not infer cause).");break;}
                if(w.WorldTick/48>t0/48&&Supplies().Any(q=>q.W<=0||q.F<=0)){Console.WriteLine("STOP publicly observed per-ship shortage");break;}
            }
            if(s.Pending.Screen==ScreenId.OceanSceneView&&s.Pending.Kind!=PendingKind.YesNo){
              Supplies();
              Send(new OpenRouteMap());Drain(); if(s.Screen.RouteMap?.AreaId!=6){Send(new SwitchRouteMapArea(6));Drain();}
              var ownAfter=s.Screen.RouteMap?.Frame?.Fleet;
              Check(ownAfter!=null,"same region still shows fleet");
              Console.WriteLine($"Leg ends t{w.WorldTick}, center ({ownAfter!.X+8},{ownAfter.Y+8}), distance {Distance(ownAfter.X+8,ownAfter.Y+8):F3}px; trim inputs {trimInputs}; proof not searched.");
              Send(new CloseRouteMap());Drain();
            }
            continue;
        }
        Console.WriteLine($"PASS observable bearing only, no course flown/no exploration, t{beforeChart}->{w.WorldTick}.");

        HegemonyMapView CheckMap(string where)
        {
            var baseScreen = s.Screen.BaseScreen;
            string before = WorldRequests.ToJson(w);
            uint rng=w.RngState, time=w.WorldTick;
            byte proofFlags=w.Items[198].Flags;
            var eventList=s.PlayedEvents.ToArray();
            Check((proofFlags&1)==1&&(proofFlags&4)==0,"E263 enabled search but did not award proof");
            Send(new OpenInfo());Drain();Send(new ChooseMenuItem(5));Drain();
            Send(new PanelOp(PanelOpKind.Tab,5));Drain();Send(new PanelOp(PanelOpKind.Pick,161));Drain();
            Check(s.Screen.Panel is ItemDetailPanel {CanUse:true,Item.ItemId:161,HegemonyMap:null},"actual E263 map item card");
            HegemonyMapView? first=null;
            int log=s.DialogLog.Count;
            foreach(var close in new[]{PanelOpKind.Close,PanelOpKind.Cancel})
            {
                Send(new PanelOp(PanelOpKind.UseItem));Drain();
                var shown=(s.Screen.Panel as ItemDetailPanel)?.HegemonyMap;
                Check(shown is {AreaId:6,MapX:>=16 and <=623,MapY:>=64 and <=463}&&(first==null||shown==first),
                     "public New World map supplies a stable marker within map texture bounds");
                first=shown;
                Check(!s.Submit(new PanelOp(PanelOpKind.UseItem)).Accepted,"reentrant use correctly rejected");
                Send(new PanelOp(close));Drain();
                Check(s.Screen.Panel is ItemDetailPanel {CanUse:true,Item.ItemId:161,HegemonyMap:null},"close returns to same #161 detail card");
                Check(WorldRequests.ToJson(w)==before,"open and close do not alter serialized world");
            }
            Send(new PanelOp(PanelOpKind.Close));Drain();Send(new PanelOp(PanelOpKind.Close));Drain();Send(new ChooseMenuItem(7));Drain();
            Check(s.Screen.BaseScreen==baseScreen&&w.RngState==rng&&w.WorldTick==time&&w.Items[198].Flags==proofFlags&&
                  (w.Items[161].Flags&4)==4&&s.PlayedEvents.SequenceEqual(eventList)&&
                  !s.DialogLog.Skip(log).Any(x=>x.MsgId==2518)&&WorldRequests.ToJson(w)==before,
                  "open and close do not mutate state, trigger refusal or start search");
            Console.WriteLine($"PASS {where}: area {first!.AreaId}, stable public marker, two openings return to item card, tick {time}, no item/flag/RNG/world changes.");
            return first;
        }
    }

}
