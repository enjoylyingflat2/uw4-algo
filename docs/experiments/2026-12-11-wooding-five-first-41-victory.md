# Wooding: verified removal of #41 in the current five-proof game

Executed Core `8af70637182edd07a910a5ea59325732401331ad` while official `7e14abc5a2fa21e9f72fdf5ca214249500d91509` still changed docs only. Official `3e35938a90e039e7853bb7aa627a7f305da8b646` since added dock captain-cancellation code; full re-verification is underway separately. Actual replay SHA256 `b884f76755a8ec720a93b4dc337488d330cee12f12d0ce6571896e8ff3280f94`.

- Single fresh rich game, five true proofs + #187; #19 remains neutral. Public observation #41 leaves Havana west, #22 still St John. At t117841 skip waiting for unfinished lure when there is a genuine opening; put Charlie back in the survey room for auto-sail on the existing owned ports. Crew112/80×4 and five cannon5 kept.
- t117876 actual public target menu offers only #41. Actual loaded two #41 hulls (140 HP/680 crew) and no second enemy or port battery. Own staffed gunner35, range99, used public sail/broadside loop. t117956 (day2457.4167) real (W2/W3=0/73), enemy #41 gone from active list, #22 still active. Victory reduced #18 holdings from 61:6/62:26/63:30 to **61:4/62:24/63:28**. No new proof or ending.
- Next put the actual ships back in Havana, target or redirect the remaining #22 while legally clearing outer markets, then finalize the capital. Not equivalent to extinguishing #18.

Reproduce with `--owner-five-havana-intercept --owner-five-havana-intercept-auto --owner-five-havana-intercept-jamaica --owner-five-early-window` after the crew/lure replay. Footnotes: the alternate late route got blocked by #22 after true auto sail; no fake battle rewinds or snapshot stitching.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5654,9 +5654,9 @@
 
 }
 
-void SantoJuly41Fight()
+void SantoJuly41Fight(bool newHavana=false)
 {
-    if(w.WorldTick!=132052||s.Pending.Screen!=ScreenId.NavalBattleView||w.TargetOrRetreatFleetId!=w.PlayerFleetId||w.UnderFireTownId!=98||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||EnemyShare(61,18)!=1||w.Forces[18].CapitalTownId!=61||!ReadyForE88())return;
+    if(!newHavana&&w.WorldTick!=132052||s.Pending.Screen!=ScreenId.NavalBattleView||w.TargetOrRetreatFleetId!=w.PlayerFleetId||w.UnderFireTownId!=98||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||(!newHavana&&EnemyShare(61,18)!=1)||w.Forces[18].CapitalTownId!=61||!ReadyForE88())return;
     var view=s.Screen.NavalBattle!;
     var foes0=view.Ships.Where(q=>q.Side is 2 or 3).ToArray();
     var friendly0=view.Ships.Where(q=>q.Side==0).ToDictionary(q=>q.MobileSlot,q=>(q.Durability,q.SailorCount));
@@ -5665,7 +5665,7 @@
     var crew=new Uw4.Core.Rules.CrewRules(ctx);var gunner=crew.FindFlagshipRolePerson(9);var stat=new Uw4.Core.Rules.AbilityRules(ctx).GetRoleStat(9,6,0);
     var flagship=w.Ships[fleet.ShipInstanceIds[0]];
     int maxRange=(data.Texts.Battle.Cannon(flagship.CannonId)?.BaseRange??0)+(stat<=100?-12:stat<=300?stat/75:stat/30);
-    if(gunner!=21||maxRange<98)return;
+    if(!newHavana&&gunner!=21||maxRange<98)return;
     int F(Uw4.Data.Fleet u)=>u.CommanderPersonId<w.Persons.Length?w.Persons[u.CommanderPersonId].ForceId:26;
     string Holdings()=>string.Join("|",w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,18)>0).Select(k=>$"{k}:{EnemyShare(k,18)}"));
     string Active()=>string.Join("|",w.Fleets.Select((f,k)=>(f,k)).Where(z=>F(z.f)==18&&(z.f.NavigationFlags&1)==0).Select(z=>$"{z.k}:{z.f.NavigationFlags}/{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}"));
@@ -5686,7 +5686,7 @@
        double dx=nearest.FineX-me.FineX,dy=nearest.FineY-me.FineY,r=Math.Sqrt(dx*dx+dy*dy);
        min=Math.Min(r,min);
        int b=(int)Math.Round(Math.Atan2(dx,-dy)*128/Math.PI)&255;
-       if(r<48||me.Durability<80||me.SailorCount<85||friends.Length!=5||friends.Any(q=>q.BattleState is 4 or 5 or 6||friendly0[q.MobileSlot].Durability-q.Durability>14||friendly0[q.MobileSlot].SailorCount-q.SailorCount>19)){
+       if(r<48||me.Durability<(newHavana?64:80)||me.SailorCount<85||friends.Length!=5||friends.Any(q=>q.BattleState is 4 or 5 or 6||friendly0[q.MobileSlot].Durability-q.Durability>14||friendly0[q.MobileSlot].SailorCount-q.SailorCount>19)){
            why=$"reserve/close-range guard self {me.Durability}/{me.SailorCount}, near {r:F1}, friendly "+string.Join("|",friends.Select(q=>$"{q.MobileSlot}:{q.Durability}/{q.SailorCount}"));break;
        }
        int steer=Enumerable.Range(0,32).Select(x=>x*8).MaxBy(h=>{
@@ -8024,7 +8024,14 @@
   for(int j=0;j<14&&Guard();j++){
     bool pending=w.SchemeSlots.Any(k=>k.Kind==6&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==61);
     Read($"lure pending {pending}");
-    if(!pending)break;
+    if(pending&&args.Contains("--owner-five-early-window")){
+      var f=w.Fleets[41];var o=w.Fleets[22];
+      if((f.NavigationFlags&9)==8&&f.ActionTargetTownId==63&&f.PosX<=10680&&Math.Abs(f.PosY-7416)<130&&Math.Max(Math.Abs(o.PosX-10856),Math.Abs(o.PosY-7416))>420){
+        Console.WriteLine($"FIVE INTERCEPT actual early departure t{w.WorldTick}, #41 {f.PosX}/{f.PosY} toward {f.ActionTargetTownId}, #22 {o.PosX}/{o.PosY}");
+        FiveHavanaIntercept();break;
+      }
+    }
+    if(!pending){if(args.Contains("--owner-five-havana-intercept"))FiveHavanaIntercept();break;}
     Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
     Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
     if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
@@ -8032,6 +8039,128 @@
   }
 }
 
+void FiveHavanaIntercept()
+{
+  bool Scope()=>gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&ReadyForE88();
+  if(!Scope()||s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0)return;
+  var pin=w.Fleets[41];
+  int D(int a,int b,int x,int y)=>Math.Max(Math.Abs(a-x),Math.Abs(b-y));
+  bool Others(int x,int y,int d)=>!w.Fleets.Select((f,k)=>(f,k)).Any(z=>z.k!=41&&(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId is 18 or 19&&D(z.f.PosX,z.f.PosY,x,y)<d);
+  bool early=args.Contains("--owner-five-early-window")&&(pin.NavigationFlags&9)==8&&pin.ActionTargetTownId==63&&pin.PosX<=10680&&Math.Abs(pin.PosY-7416)<130;
+  if(!early&&(pin.ActionTargetTownId!=61||pin.ActionOrderMode!=3)||!Others(10856,7416,280)||D(pin.PosX,pin.PosY,10856,7416)<105)return;
+  var ctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
+  var src=new Uw4.Core.Rules.ShipRules(ctx);
+  var cr=new Uw4.Core.Rules.CrewRules(ctx);
+  var ab=new Uw4.Core.Rules.AbilityRules(ctx);
+  int gunner=cr.FindFlagshipRolePerson(9), stat=ab.GetRoleStat(9,6,0);
+  if(stat<101){
+    var ship=w.Ships[fleet.ShipInstanceIds[0]];
+    int slot=Enumerable.Range(0,ship.RoomTypes.Length).FirstOrDefault(k=>ship.RoomTypes[k]==8&&w.FlagshipCabinPersonIds[k]==236,-1);
+    if(slot<0)return;
+    Do(new OpenDeck());if(s.Screen.Panel is DeckPanel {Personnel:false})Do(new DeckOp(DeckOpKind.ToggleMode));
+    Do(new DeckOp(DeckOpKind.Slot,slot));
+    if(s.Screen.Panel is not RecommendPanel rec)return;
+    var selected=Enumerable.Range(0,rec.Candidates.Count).Where(k=>rec.Candidates[k].Value>=101&&rec.Candidates[k].PersonId!=w.ProtagonistId).OrderByDescending(k=>rec.Candidates[k].Value).FirstOrDefault(-1);
+    if(selected<0)return;
+    Do(new PanelOp(PanelOpKind.Pick,selected));
+    if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
+    gunner=cr.FindFlagshipRolePerson(9);stat=ab.GetRoleStat(9,6,0);
+  }
+  Console.WriteLine($"FIVE INTERCEPT gunner t{w.WorldTick} {gunner}/{stat}");
+  if(stat<101||s.Pending.Screen!=ScreenId.TownSceneView)return;
+  if(args.Contains("--owner-five-havana-intercept-auto")){
+    var f=w.Ships[fleet.ShipInstanceIds[0]];
+    int survey=Array.IndexOf(f.RoomTypes.ToArray(),(byte)3);
+    if(survey>=0&&w.FlagshipCabinPersonIds[survey]==236){
+      Do(new OpenDeck());if(s.Screen.Panel is DeckPanel {Personnel:false})Do(new DeckOp(DeckOpKind.ToggleMode));
+      Do(new DeckOp(DeckOpKind.Slot,survey));
+      if(s.Screen.Panel is RecommendPanel choices){
+        Console.WriteLine("FIVE INTERCEPT survey choices "+string.Join("|",choices.Candidates.Select(k=>$"{k.PersonId}/{k.Value}")));
+        int selected=Enumerable.Range(0,choices.Candidates.Count).Where(k=>choices.Candidates[k].PersonId!=gunner&&choices.Candidates[k].PersonId!=w.ProtagonistId).OrderByDescending(k=>choices.Candidates[k].Value).FirstOrDefault(-1);
+        if(selected>=0)Do(new PanelOp(PanelOpKind.Pick,selected));
+      }
+      if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
+      if(s.Pending.Screen!=ScreenId.TownSceneView)return;
+    }
+  }
+  Do(new EnterFacility(3));
+  while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
+  if(s.Pending.Screen!=ScreenId.PierMenu)return;
+  bool useAuto=args.Contains("--owner-five-havana-intercept-auto");
+  Do(new SelectPierMenu(0));
+  if(useAuto){
+    Console.WriteLine($"FIVE INTERCEPT auto departure t{w.WorldTick}, screen {s.Pending.Screen}, choices "+string.Join("|",s.Pending.MenuOptions?.Select(k=>$"{k.Index}:{k.Enabled}:{k.Text}")??[]));
+    if(s.Pending.MenuOptions?.Any(k=>k.Index==1&&k.Enabled)!=true)return;
+    Do(new SelectDepartMenu(1));
+    Do(new OpenRouteMapTownInfo(64));if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null)Do(new PickRouteMapOverlap(0));
+    Do(new ConfirmAutoSailMove());
+    if(s.Pending.Screen!=ScreenId.OceanSceneView){
+      Console.WriteLine($"FIVE INTERCEPT auto failed {s.Pending.Screen} "+string.Join("|",s.DialogLog.TakeLast(4).Select(k=>k.Text)));
+      if(s.Pending.Screen!=ScreenId.AutoSailTargetSelect)return;
+      Do(new AutoSailGoManual());useAuto=false;
+      if(s.Pending.Screen!=ScreenId.OceanSceneView)return;
+    }
+  }else Do(new SelectDepartMenu(0));
+  bool west=args.Contains("--owner-five-havana-intercept-jamaica")||useAuto;
+  (int x,int y)[] route=west?[(10840,7400),(10848,7360),(10520,7360),(10512,7640),(10888,7896),(11336,8072)]:
+    [(10872,7400),(10928,7384),(11028,7386)];
+  bool autoStart=useAuto;
+  bool Offshore(){
+    if(early&&fleet.PosX is >=10625 and <=10705&&fleet.PosY is >=7350 and <=7390&&s.Screen.Ocean?.Chart is {} chart)
+      return new[]{-16,0,16}.All(dx=>new[]{-16,0,16}.All(dy=>chart.CellClass((fleet.PosX+dx)/16,(fleet.PosY+dy)/16)==0));
+    return autoStart?fleet.PosX>=11150&&fleet.PosY>=7870||early&&fleet.PosX<10620&&fleet.PosY is >=7510 and <=7730:west?fleet.PosX>=11200&&fleet.PosY>=8024:fleet.PosX>=10950&&fleet.PosY<=7410;
+  }
+  int leg=0,still=0,px=-1,py=-1;
+  for(int n=0;n<(west?1500:640)&&Scope()&&s.Pending.Screen==ScreenId.OceanSceneView;n++){
+    int r=D(pin.PosX,pin.PosY,fleet.PosX,fleet.PosY);
+    if(!Others(fleet.PosX,fleet.PosY,280)||(pin.NavigationFlags&1)!=0||r<102){
+      int Force(Uw4.Data.Fleet f)=>f.CommanderPersonId<w.Persons.Length?w.Persons[f.CommanderPersonId].ForceId:26;
+      Console.WriteLine($"FIVE INTERCEPT guard t{w.WorldTick} pos {fleet.PosX}/{fleet.PosY} gap{r}, nearby "+string.Join("|",w.Fleets.Select((f,k)=>(f,k)).Where(z=>(z.f.NavigationFlags&1)==0&&Force(z.f) is 18 or 19&&D(z.f.PosX,z.f.PosY,fleet.PosX,fleet.PosY)<360).Select(z=>$"{z.k}:{Force(z.f)}@{z.f.PosX}/{z.f.PosY}")));
+      return;
+    }
+    if(n%32==0||r<=170)Console.WriteLine($"FIVE INTERCEPT ocean t{w.WorldTick} player {fleet.PosX}/{fleet.PosY}, #41 {pin.PosX}/{pin.PosY} gap {r}, nav{pin.NavigationFlags} mode{pin.ActionOrderMode}->{pin.ActionTargetTownId}, leg {leg}");
+    if(r is >=108 and <=175&&Offshore()){
+      if(useAuto){Do(new StopAutoSail());useAuto=false;if(s.Pending.Screen!=ScreenId.OceanSceneView)return;}
+      Do(new OpenBattleTargetSelect());var opts=s.Screen.BattleTargets??[];
+      var live=BattleFleetEstimator.EstimateActualBattleFleet(w,data.Texts,src,41);
+      var z=opts.FirstOrDefault(k=>k.TargetKind=="npc_fleet"&&k.FleetId==41);
+      Console.WriteLine($"FIVE INTERCEPT choices t{w.WorldTick} hull {live?.IsLive}/{live?.Count}/{live?.Hull}/{live?.Crew} "+string.Join("|",opts.Select(k=>$"{k.TargetKind}:{k.FleetId}")));
+      if(z!=null&&live?.IsLive==true&&live.Count==2&&live.Hull<=145&&live.Crew<=690&&opts.All(k=>k.TargetKind!="npc_fleet"||k.FleetId==41)){
+         Do(new SelectBattleTarget(z.TargetKind,z.TargetId));
+         if(s.Pending.Screen==ScreenId.NavalBattleView)break;
+         if(s.Pending.Kind==PendingKind.YesNo)Answer(false);
+      }
+      if(s.Pending.Screen==ScreenId.IntoBattleView)Do(new CancelBattleTargetSelect());
+      if(s.Pending.Screen!=ScreenId.OceanSceneView)return;
+    }
+    if(useAuto){
+      Do(new SailStep(1));
+      if(s.Pending.Kind==PendingKind.YesNo&&(s.Pending.MsgId==99||s.Pending.MsgId is >=70 and <=76))Answer(false);
+      continue;
+    }
+    if(leg<route.Length&&D(fleet.PosX,fleet.PosY,route[leg].x,route[leg].y)<=8)leg++;
+    var o=s.Screen.Ocean!;
+    if(leg<route.Length){
+      still=fleet.PosX==px&&fleet.PosY==py?still+1:0;px=fleet.PosX;py=fleet.PosY;
+      if(still>=48)return;
+      var t=route[leg];int h=(int)Math.Round(Math.Atan2(t.x-fleet.PosX,-(t.y-fleet.PosY))*128/Math.PI)&255;
+      bool turn=Math.Abs(Signed(h-o.Heading))>=12;
+      if(o.Anchored)Do(new ToggleAnchor(false));
+      if(o.HalfSail!=turn)Do(new ToggleHalfSail(turn));
+      int trim=turn?64:Math.Clamp(Signed(o.WindAngle-h)/2,-40,40)/4*4;
+      int sa=Signed(o.SailAngle);if(trim!=sa)Do(new TurnSail(sa>trim?-4:4));
+      Do(new SailStep(1,Heading:h));
+    }else{
+      if(!o.Anchored)Do(new ToggleAnchor(true));
+      Do(new SailStep(1));
+    }
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is >=70 and <=76)Answer(false);
+  }
+  Console.WriteLine($"FIVE INTERCEPT actual t{w.WorldTick} {s.Pending.Screen} underfire {w.UnderFireTownId}; ships "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(k=>$"{k.Side}:{k.FleetId}/{k.Durability}/{k.SailorCount}")??[]));
+  if(s.Pending.Screen==ScreenId.NavalBattleView&&Scope()&&Offshore())SantoJuly41Fight(true);
+}
+
 bool E88Retreat41()
 {
    uint start=w.WorldTick;int seen=s.EventScans.Count;

```
