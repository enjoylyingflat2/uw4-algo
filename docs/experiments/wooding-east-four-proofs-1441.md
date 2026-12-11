# 伍丁富錢東先：同一局四張真證

接續[三證＋亞力山卓](https://github.com/enjoylyingflat2/uw4-algo/commit/eadbbb10f504b6a11086641fd78f36e8fec52636)。官方 Core `b997053530dcf8944bb8fbad6c872a781efe5ce9`，執行 `a517ef5534915aca950805b555971e378abab9f0`，差異僅 CORE_TRIAGE.md。Log SHA256 `99298ce670256a4f394006dd5109f161ab68fd6a1ef10af5dbf256936878dfc3`。

- 亞力山卓修船補員，t67269 真遇巴夏 E31；t67501 勝 W2=0/W3=44、E12 與 #182。t68639 真泊克里特 E256/#156。
- 原克里特離港往西南碰上淺岸，之後被敵艦攔截；換成從港口向北脫岸、繞東端再西行，同局 t69076 真泊突尼斯，這一腿沒有新海戰。t69190（1441 天 22 刻）真搜出 #193；#193/#194/#196/#197 同時持有。
- 尚缺北海、印度洋、新大陸，非通關。下一步北海，順勢西渡新大陸後再回印度洋；不把另線中立整備結果直接拼進此局。

附加 `--owner-pair-med-ready --owner-pair-med-battle --owner-pair-med-direct-tunis`，不使用試驗性的 `--owner-pair-med-wait65`。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -1092,6 +1092,158 @@
                  Console.WriteLine($"AFRICA PAIR MED actual Alexandria t{w.WorldTick} dock{fleet.CurrentTownId}/{fleet.NavigationFlags}, E254/E108 {s.PlayedEvents.Contains(254)}/{s.PlayedEvents.Contains(108)}, ruin9 {w.RuinStates[9]}, #37 {w.Persons[37].ForceId==w.PlayerForceId}, #175 {Have(175)}, 192/194 {Have(192)}/{Have(194)}, need no184 {(!Have(184))}");
 
                               Console.WriteLine($"AFRICA PAIR MED live #9 C/O/S {w.Forces[9].CapitalTownId}/{w.Forces[9].OverlordForceId}/{w.Forces[9].DiplomaticStates[w.PlayerForceId]}; own "+string.Join("|",fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>$"{w.Ships[q].Durability}/{w.Ships[q].SailorCount}")));
+                              if(args.Contains("--owner-pair-med-ready")&&s.PlayedEvents.Contains(108)&&w.Persons[37].ForceId==w.PlayerForceId&&s.Pending.Screen==ScreenId.TownSceneView){
+                                var material=fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>w.Ships[q]).ToArray();
+                                Do(new EnterFacility(2));
+                                while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+                                if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
+                                Do(new SelectShipyardMenu(5));
+                                var sh=new Uw4.Core.Rules.ShipRules(new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original));
+                                int[] goal=material.Select(x=>sh.RequiredCrew(x)).ToArray();
+                                Do(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TownSceneView)Do(new EnterFacility(4));
+                                if(s.Pending.Screen!=ScreenId.TavernMenu)return;
+                                Do(new SelectTavernMenu(1));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
+                                for(int pass=0;pass<3&&s.Pending.Screen==ScreenId.TavernMenu;pass++){
+                                  Do(new SelectTavernMenu(2));for(int h=0;h<20&&s.Pending.Kind==PendingKind.YesNo;h++)Answer(s.Pending.MsgId!=99&&h<7);
+                                  var view=s.Screen.CrewAlloc;
+                                  Console.WriteLine($"AFRICA PAIR MED real allocation {view?.Target}, required {string.Join("/",goal)}");
+                                  if(view==null||view.Rows.Count!=5||Enumerable.Range(0,5).Any(k=>view.Rows[k].Capacity<goal[k]))return;
+                                  int remaining=view.Target;
+                                  var plan=goal.Select(q=>{int n=Math.Min(q,remaining);remaining-=n;return n;}).ToArray();
+                                  foreach(var step in view.StepsTo(plan))Do(step);
+                                  Do(new ConfirmCrewAlloc());while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
+                                  if(plan.SequenceEqual(goal))break;
+                                }
+                                if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
+                                if(s.Pending.Screen!=ScreenId.TownSceneView)return;
+                                Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
+                                Console.WriteLine($"AFRICA PAIR MED ready t{w.WorldTick}, {s.Pending.Screen} "+string.Join("|",material.Select((q,k)=>$"{q.ShipTypeId}/{q.Durability}/{q.SailorCount}/{goal[k]}/{q.CannonId}/{q.Water}/{q.Food}")));
+                                if(s.Pending.Screen!=ScreenId.PierMenu||Enumerable.Range(0,5).Any(k=>material[k].SailorCount<goal[k])||material[0].Durability<60||material.Any(q=>Math.Min(q.Water,q.Food)<100))return;
+                                Hop(20,"克里特",new[]{(23448,6472),(22872,6008),(22808,6056)},maneuver:true,fromPier:true,maxTicks:1600);
+                                Console.WriteLine($"AFRICA PAIR MED contact t{w.WorldTick}, {s.Pending.Screen}, E31 {s.PlayedEvents.Contains(31)}, participants "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(q=>$"{q.Side}/{q.FleetId}/{w.Fleets[q.FleetId].CommanderPersonId}/{q.Durability}/{q.SailorCount}")??[]));
+                   if(!args.Contains("--owner-pair-med-battle")||s.Pending.Screen!=ScreenId.NavalBattleView||s.Screen.NavalBattle is not {} initial||!initial.Ships.Any(x=>x.Side==1&&x.FleetId==14)||!initial.Ships.Any(x=>x.Side==2&&x.FleetId==13)||initial.Ships.Any(x=>x.Side is 2 or 3&&x.FleetId!=13))return;
+                   var target=w.TargetOrRetreatFleetId;
+                   Console.WriteLine($"WEST MED BATTLE t{w.WorldTick} target {target}, underfire {w.UnderFireTownId}, initial "+string.Join("|",initial.Ships.Select(x=>$"{x.Side}/{x.FleetId}/{x.MobileSlot}/{x.FineX:F0}/{x.FineY:F0}/{x.Heading}")));
+                   int orbit=0;int scans=s.EventScans.Count;
+                   double Dist(double x,double y)=>Math.Sqrt(x*x+y*y);
+                   int GetH(double x,double y)=>(int)Math.Round(Math.Atan2(x,-y)*128/Math.PI)&255;
+                   for(int frame=0;frame<2100;frame++){
+                     if(s.Pending.Kind==PendingKind.EventDialog){Do(new AdvanceDialog());continue;}
+                     if(s.Pending.Kind==PendingKind.YesNo){Answer(false);continue;}
+                     if(s.Pending.Screen==ScreenId.BootyCargoView){Do(new CancelBootyCargo());continue;}
+                     if(s.Pending.Screen==ScreenId.DeckPersonnelView&&s.Screen.Panel is DeckPanel {VictoryFlash:true}){Do(new DeckOp(DeckOpKind.EventAdvance));continue;}
+                     if(s.Pending.Kind==PendingKind.CrewAlloc){Do(new ConfirmCrewAlloc());continue;}
+                     if(s.Pending.Screen!=ScreenId.NavalBattleView||s.Screen.NavalBattle is not {} battle)break;
+                     var me=battle.Ships.FirstOrDefault(x=>x.Side==0&&x.MobileSlot%5==0);
+                     var enemies=battle.Ships.Where(x=>x.Side==2&&x.Durability>0&&x.BattleState is not(4 or 5 or 6)).ToArray();
+                     var ally=battle.Ships.FirstOrDefault(x=>x.Side==1&&x.FleetId==14&&x.MobileSlot%5==0);
+                     if(me is not {Durability:>=28,SailorCount:>=45}||(target==14&&ally is not {Durability:>=12,SailorCount:>=40})){
+                       Console.WriteLine($"WEST MED watch stop t{w.WorldTick}: me {me?.Durability}/{me?.SailorCount}, required ally {ally?.Durability}/{ally?.SailorCount}");break;
+                     }
+                     if(enemies.Length==0){Do(new SailStep(1,BattleFrames:1));continue;}
+                     var e=enemies.FirstOrDefault(x=>x.MobileSlot%5==0)??enemies[0];
+                     var near=enemies.MinBy(x=>Dist(x.FineX-me.FineX,x.FineY-me.FineY))!;
+                     var gap=Dist(e.FineX-me.FineX,e.FineY-me.FineY);
+                     var closest=Dist(near.FineX-me.FineX,near.FineY-me.FineY);
+                     int b=GetH(e.FineX-me.FineX,e.FineY-me.FineY),off=gap>98?40:gap<81?83:64;
+                     if(orbit==0)orbit=Math.Abs(Signed(b+off-me.Heading))<Math.Abs(Signed(b-off-me.Heading))?1:-1;
+                     int desired=(b+orbit*off)&255;
+                     if(closest<64)desired=(GetH(near.FineX-me.FineX,near.FineY-me.FineY)+128)&255;
+                     var chart=s.Screen.Ocean?.Chart;
+                     int steer=Enumerable.Range(0,32).Select(k=>k*8).Append(desired).MinBy(h=>{
+                       double a=h*Math.PI/128, dx=Math.Sin(a),dy=-Math.Cos(a);
+                       var ne=enemies.Min(x=>Dist(x.FineX-me.FineX-14*dx,x.FineY-me.FineY-14*dy));
+                       bool StepWet(int x,int y){
+                         if(chart==null)return true;
+                         int cell=chart.CellClass(x/16,y/16),rx=x%16,ry=y%16;
+                         if(cell==2)return false;
+                         if(cell==0)return true;
+                         return (rx>=5||chart.CellClass(x/16-1,y/16)!=2)&&(rx<11||chart.CellClass(x/16+1,y/16)!=2)
+                           &&(ry>=5||chart.CellClass(x/16,y/16-1)!=2)&&(ry<11||chart.CellClass(x/16,y/16+1)!=2);
+                       }
+                       bool wet=Enumerable.Range(1,16).All(k=>StepWet((int)(me.FineX+dx*k),(int)(me.FineY+dy*k)));
+                       return Math.Abs(Signed(h-desired))+Math.Abs(Signed(h-me.Heading))/5+(ne<45?110:ne<63?36:0)+(wet?0:300);
+                     });
+                     if(me.FineY>6440)steer=0;
+                     if(frame%80==0)Console.WriteLine($"WEST MED BATTLE frame{frame} t{w.WorldTick} flagship {me.Durability}/{me.SailorCount}, #44 {e.Durability}/{e.SailorCount}, #45 {ally?.Durability}/{ally?.SailorCount}, distance {gap:F1}/{closest:F1} at{me.FineX:F0}/{me.FineY:F0}, heading {me.Heading}->{steer}");
+                     if(s.Screen.Ocean is {} bOcean){
+                       if(bOcean.HalfSail)Do(new ToggleHalfSail(false));
+                       int bTrim=Math.Clamp(Signed(bOcean.WindAngle-me.Heading)/2,-48,48)/4*4,bSail=Signed(bOcean.SailAngle);
+                       if(bTrim!=bSail)Do(new TurnSail(bSail>bTrim?-4:4));
+                     }
+                     Do(new SailStep(1,Heading:steer,BattleFrames:1));
+                   }
+                   Console.WriteLine($"WEST MED BATTLE outcome t{w.WorldTick} {s.Pending.Screen}, result "+string.Join("|",s.EventScans.Skip(scans).Where(x=>x.Kind==2).Select(x=>$"{x.W2}/{x.W3}"))+$", E12 {s.PlayedEvents.Contains(12)}, #182 {Have(182)}, #192/#194 {Have(192)}/{Have(194)}");
+                   if(Have(194)&&Have(196)&&Have(197)&&s.PlayedEvents.Contains(12)&&Have(182)&&!Have(193)&&s.EventScans.Skip(scans).Any(x=>x.Kind==2&&x.W2==0&&x.W3==44)&&s.Pending.Screen==ScreenId.OceanSceneView){
+                     Log("WEST MED post-44");
+                     Console.WriteLine($"WEST MED post-fight real xyz {fleet.PosX}/{fleet.PosY}, HP "+string.Join("/",material.Select(q=>q.Durability)));
+                     Hop(20,"克里特",new[]{(23600,6296),(23592,6208),(23216,6160),(22936,6080),(22872,6008),(22808,6056)},maneuver:true,atSea:true,maxTicks:2600);
+                     bool actualCrete=fleet.CurrentTownId==20&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView;
+                     Console.WriteLine($"WEST MED direct Crete {actualCrete}, t{w.WorldTick}, screen {s.Pending.Screen}, coordinates {fleet.PosX}/{fleet.PosY}, loaded "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(q=>$"{q.Side}/{q.FleetId}/{w.Fleets[q.FleetId].CommanderPersonId}")??[]));
+                     if(!actualCrete)return;
+                     if((w.Towns[20].FacilityBitmask&(1<<2))!=0){
+                       Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+                       if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
+                     }
+                     void OpenActualMedPier(){
+                       for(int it=0;it<3&&s.Pending.Screen==ScreenId.TownSceneView;it++){
+                         Do(new EnterFacility(3));
+                         while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
+                         Console.WriteLine($"WEST MED pier actual port{fleet.CurrentTownId} t{w.WorldTick}, {s.Pending.Screen}, E256 {s.PlayedEvents.Contains(256)} #156 {Have(156)}");
+                       }
+                       Need(s.Pending.Screen==ScreenId.PierMenu,"real Mediterranean pier, after map transition if any");
+                     }
+                     void ContinueMed(int port,string nm,(int,int)[] path){
+                       OpenActualMedPier();
+                       Hop(port,nm,path,maneuver:true,fromPier:true,maxTicks:2600);
+                       Need(fleet.CurrentTownId==port&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"same-world actual "+nm);
+                     }
+                     if(args.Contains("--owner-pair-med-direct-tunis")){
+                       OpenActualMedPier();
+                       if(args.Contains("--owner-pair-med-wait65")){
+                         Do(new SelectPierMenu(3));
+                         if(s.Pending.Screen!=ScreenId.TownSceneView||(w.Towns[20].FacilityBitmask&(1<<8))==0)return;
+                         bool CloseEnemy()=>new[]{32,33}.Any(j=>(w.Fleets[j].NavigationFlags&1)==0&&Math.Abs(w.Fleets[j].PosX-22808)<320&&Math.Abs(w.Fleets[j].PosY-6056)<320);
+                         for(int delay=0;delay<5&&CloseEnemy();delay++){
+                           Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+                           Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
+                           while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+                           if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+                           if(s.Pending.Screen!=ScreenId.TownSceneView)return;
+                         }
+                         Console.WriteLine($"PAIR MED physical departure review t{w.WorldTick}, close {CloseEnemy()}, #64 {w.Fleets[32].PosX}/{w.Fleets[32].PosY}, #65 {w.Fleets[33].PosX}/{w.Fleets[33].PosY}");
+                         if(CloseEnemy())return;
+                         OpenActualMedPier();
+                       }
+                       Console.WriteLine($"PAIR MED live Crete neighboring fleets "+string.Join("|",w.Fleets.Select((q,i)=>(q,i)).Where(z=>z.q.CommanderPersonId<w.Persons.Length&&Math.Abs(z.q.PosX-fleet.PosX)<500&&Math.Abs(z.q.PosY-fleet.PosY)<500&&(z.q.NavigationFlags&1)==0).Select(z=>$"{z.i}/{z.q.CommanderPersonId}/{z.q.PosX}/{z.q.PosY}/{z.q.ActionTargetTownId}")));
+                       Hop(28,"突尼斯",new[]{(22808,6032),(22952,6032),(22952,6152),(22552,6224),(21808,6312),(21320,6008),(21264,5880),(21144,5880)},maneuver:true,fromPier:true,maxTicks:2700);
+                       Console.WriteLine($"PAIR MED actual offshore Tunis {fleet.CurrentTownId==28&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView}, t{w.WorldTick}, {s.Pending.Screen}, xyz {fleet.PosX}/{fleet.PosY}, loaded "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(x=>x.Side!=0).Select(x=>$"{x.FleetId}/{w.Fleets[x.FleetId].CommanderPersonId}")??[]));
+                       if(fleet.CurrentTownId!=28||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
+                     }else{
+                       ContinueMed(17,"西拉庫薩",new[]{(22648,5976),(22360,6008),(21704,5880)});
+                       ContinueMed(28,"突尼斯",new[]{(21736,5880),(21656,5976),(21320,5848),(21144,5880)});
+                     }
+                     OpenActualMedPier();Need(s.PlayedEvents.Contains(256)&&Have(156),"real Mediterranean chart #156");
+                     Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
+                     var pts=new[]{(21264,5880),(21288,6162),(21252,6200),(21136,6216)};
+                     for(int f=0,j=0;f<2200&&s.Pending.Screen==ScreenId.OceanSceneView;f++){
+                       var oMed=s.Screen.Ocean!;int mdx=oMed.FleetX-w.Items[193].PosX,mdy=oMed.FleetY-w.Items[193].PosY;
+                       if(mdx*mdx+mdy*mdy<=28*28){
+                         Do(new OpenExplore());Need(!Have(193)&&s.AnswerYesNo(true).Accepted,"public Mediterranean chart search begins without #193");
+                         int medFound=-1;for(int z=0;z<150&&s.Pending.Kind==PendingKind.EventDialog;z++){if(s.Screen.FoundItem is {} card)medFound=card.ItemId;Need(s.Submit(new AdvanceDialog()).Accepted,"actual Mediterranean discovery dialog");}
+                         Console.WriteLine($"WEST MED actual fourth truth t{w.WorldTick}, medFound{medFound}, proof #193/#194/#196/#197 {Have(193)}/{Have(194)}/{Have(196)}/{Have(197)}");
+                         Need(medFound==193&&Have(193)&&Have(194)&&Have(196)&&Have(197),"fourth true proof from the same world");return;
+                       }
+                       var pt=pts[j];if(j+1<pts.Length&&Math.Abs(pt.Item1-oMed.FleetX)<8&&Math.Abs(pt.Item2-oMed.FleetY)<8)pt=pts[++j];
+                       int mH=GetH(pt.Item1-oMed.FleetX,pt.Item2-oMed.FleetY);bool turn=Math.Abs(Signed(mH-oMed.Heading))>=12;
+                       if(oMed.HalfSail!=turn)Do(new ToggleHalfSail(turn));
+                       int mTrim=turn?64:Math.Clamp(Signed(oMed.WindAngle-mH)/2,-40,40)/4*4,mSail=Signed(oMed.SailAngle);
+                       if(mTrim!=mSail)Do(new TurnSail(mSail>mTrim?-4:4));
+                       Do(new SailStep(1,Heading:mH));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 99 or >=70 and <=76)Answer(false);
+                     }
+                   }
+                              }
+
                           }
                           return;
                         }
@@ -8416,6 +8568,7 @@
             if(n%32==0||gap<120||foughtHere)Console.WriteLine($"MED65 bypass t{w.WorldTick} leg{idx} own {fleet.PosX}/{fleet.PosY}, #33 {f33.PosX}/{f33.PosY} d{gap}, screen {s.Pending.Screen}");
             Need(!foughtHere,"Mediterranean bypass hit an optional battle and is not a successful checkpoint");
         }
+        if(args.Contains("--owner-pair-med-direct-tunis")&&id==28&&Have(156)&&!Have(193)&&s.Pending.Screen==ScreenId.NavalBattleView)return;
         if((args.Contains("--africa-escort")||args.Contains("--combine-east-africa"))&&s.Pending.Screen==ScreenId.NavalBattleView&&(s.PlayedEvents.Contains(124)||args.Contains("--combine-east-africa")&&Have(197))){if(!args.Contains("--combine-east-africa")||!TryAfricaRetreat())RunAfricaBattle();}
         else TryAfricaRetreat();
         if(!fiveIndiaActive&&foughtHere&&args.Contains("--carib-peace-escort")&&Have(193))

```
