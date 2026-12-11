# Wooding: first Jamaica foothold and remove #18 without attacking #19

- Executed Core `8af70637182edd07a910a5ea59325732401331ad`; official `5b729cf3da1f435f8e854c1a73ec7e8ad5d858f0` documents only. Same fresh rich five-proof game, #187 retained. Replay SHA256 `12a0a4296f8fb28e71a89e0bfe499d8705a53db203bc441f46b526f70f61864b`.
- True Jamaica t112112, still full #18 44 / neutral #19 56. Public tavern available at t112208; Charlie assigned strategy 175; sent #18/#64 t112256 with due t112640, actual state t112688 was #18 38 / #19 56 and 6% vacant. No attacks on either faction in this segment.
- Palace contract t112736 produced player20, #18 24, #19 still56 and neutral. Two actual commercial investments to t112832 (day2350.67) reduced #18 24→4→0; final player44/neutral #19 56. No presumed enemy loss elsewhere.
- Snapshot t112832: #63 foe14 (#41 earlier took a stake), #62 foe10 (both #22 and #41 present), #61 still enemy capital. This is not elimination; neighboring holdings cannot be combined from earlier snapshots. Next use genuine absence to gain Havana ownership, then revisit two contested ports, or defeat active pressure before simultaneous expulsion.

Apply after real Santo capture and add `--owner-five-santo-jamaica --owner-five-jamaica-clear`.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -7681,9 +7681,9 @@
     Need(w.WorldTick==t&&gold.TreasuryGold==money&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&EnemyShare(62,w.PlayerForceId)==100,"reversible Santo peek no purchase/departure");
 }
 
-bool FiveSantoRumor()
+bool FiveSantoRumor(int source=63,int target=62)
 {
-  if(fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return false;
+  if(fleet.CurrentTownId!=source||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return false;
   var ship=w.Ships[fleet.ShipInstanceIds[0]];int room=Array.IndexOf(ship.RoomTypes.ToArray(),(byte)19);
   if(room<0){
     int edit=Enumerable.Range(0,ship.RoomTypes.Length).Where(k=>ship.RoomTypes[k] is 14 or 15 or 16 or 17 or 20&&w.FlagshipCabinPersonIds[k]==236).OrderByDescending(k=>ship.RoomTypes[k]==17).ThenByDescending(k=>ship.RoomTypes[k]).FirstOrDefault(-1);
@@ -7719,8 +7719,8 @@
   var cab=new Uw4.Core.Rules.AbilityRules(cctx);
   for(int n=0;n<14&&s.Pending.Screen==ScreenId.TownSceneView;n++){
     var cal=Uw4.Core.Time.Calendar.At(w.WorldTick);
-    var here=w.Towns[63];
-    long threshold=(here.EconomyDev+here.MilitaryDev+63*7+47*(w.WorldTick/(48*365)+cal.MonthIndex+cal.DayInMonth))%600;
+    var here=w.Towns[source];
+    long threshold=(here.EconomyDev+here.MilitaryDev+source*7+47*(w.WorldTick/(48*365)+cal.MonthIndex+cal.DayInMonth))%600;
     var leader=w.Forces[18].LeaderPersonId;
     int mark=leader<w.Persons.Length?w.Persons[leader].TalkMark:-1;
     Console.WriteLine($"FIVE SANTO rumor gate t{w.WorldTick}, threshold {threshold}, strategist {cab.GetRoleStat(2,8,0)}, E/M {here.EconomyDev}/{here.MilitaryDev}, #18 leader {leader} talk {mark}");
@@ -7744,12 +7744,12 @@
   Do(new ChooseMenuItem(8));
   if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel rival||!rival.Ids.Contains(18))return false;
   Do(new ChooseMenuItem(Array.IndexOf(rival.Ids.ToArray(),18)));
-  if(s.Pending.Screen!=ScreenId.SelectTownView||s.Screen.Panel is not SelectListPanel towns||!towns.Ids.Contains(62))return false;
-  Do(new ChooseMenuItem(Array.IndexOf(towns.Ids.ToArray(),62)));
+  if(s.Pending.Screen!=ScreenId.SelectTownView||s.Screen.Panel is not SelectListPanel towns||!towns.Ids.Contains(target))return false;
+  Do(new ChooseMenuItem(Array.IndexOf(towns.Ids.ToArray(),target)));
   if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.Text?.Contains("瑪爾德納德")!=true)return false;
   Yes();
   var due=w.SchemeSlots.Where(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==18).Select(k=>k.ExpireTick).DefaultIfEmpty().Min();
-  Console.WriteLine($"FIVE SANTO rumor public #18/#62 t{w.WorldTick} due {due}, screen {s.Pending.Screen}");
+  Console.WriteLine($"FIVE SANTO rumor public #18/#{target} t{w.WorldTick} due {due}, screen {s.Pending.Screen}");
   if(s.Pending.Screen==ScreenId.PlanMenu){int leave=s.Pending.MenuOptions?.FirstOrDefault(k=>k.Enabled&&k.Text.Contains("取消"))?.Index??-1;if(leave>=0)Do(new ChooseMenuItem(leave));}
   if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
   return due>0;
@@ -7849,6 +7849,42 @@
     if(args.Contains("--santo-cover-one")){SantoCoverOne();return;}
     if(args.Contains("--santo-cover-stock")){SantoCoverStock();return;}
     Report("after market");
+    if(args.Contains("--owner-five-santo-jamaica")&&EnemyShare(62,18)==0&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&ReadyForE88()){
+      if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+      if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0)return;
+      var d=w.TownStatics[64];
+      if(w.Fleets.Any(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==18&&(k.NavigationFlags&1)==0&&Math.Max(Math.Abs(k.PosX-d.SeaEntryX),Math.Abs(k.PosY-d.SeaEntryY))<350))return;
+      earlyE88SafeSail=true;
+      try{Hop(64,"牙買加",new[]{(12296,7992),(12296,8064),(11688,8120),(11528,8088),(11496,8040),(11480,8024)},maneuver:true,maxTicks:1000);}
+      finally{earlyE88SafeSail=false;}
+      Console.WriteLine($"FIVE JAMAICA t{w.WorldTick}, {s.Pending.Screen}, dock{fleet.CurrentTownId}/{fleet.NavigationFlags}, total {Total(64)}, #18/#19 {EnemyShare(64,18)}/{EnemyShare(64,19)}, actual "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(k=>k.Side is 2 or 3).Select(k=>$"{k.FleetId}:{k.Durability}/{k.SailorCount}")??[]));
+      if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=64||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[19]!=0||!ReadyForE88())return;
+      if(Total(64)>=100&&EnemyShare(64,w.PlayerForceId)==0){
+        if(!FiveSantoRumor(64,64))return;
+        for(int j=0;j<14&&s.Pending.Screen==ScreenId.TownSceneView&&Total(64)>=100&&gold.DiplomaticStates[19]==0;j++){
+          if(!w.SchemeSlots.Any(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==64))break;
+          Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)break;
+          Do(new SelectInnMenu(0));
+          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+          if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+        }
+      }
+      Console.WriteLine($"FIVE JAMAICA resolved t{w.WorldTick}, total {Total(64)}, shares {Shares(64)}, screen {s.Pending.Screen}, neutral19 {gold.DiplomaticStates[19]==0}");
+      if(s.Pending.Screen!=ScreenId.TownSceneView||Total(64)>=100||gold.DiplomaticStates[19]!=0)return;
+      int share19=EnemyShare(64,19);
+      Do(new EnterFacility(7));
+      if(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions?.Any(k=>k.Enabled&&k.Index==0)==true){
+        Do(new ChooseMenuItem(0));if(s.Pending.Kind==PendingKind.Amount)Do(new CommercialInvest(s.Pending.MaxAmount));
+        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+      }
+      if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
+      Console.WriteLine($"FIVE JAMAICA after actual palace contract t{w.WorldTick}, shares {Shares(64)}, where {fleet.CurrentTownId}/{fleet.NavigationFlags}, #19 still {gold.DiplomaticStates[19]} / share {share19}->{EnemyShare(64,19)}");
+      if(!args.Contains("--owner-five-jamaica-clear")||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[19]!=0||EnemyShare(64,19)!=share19||EnemyShare(64,w.PlayerForceId)<=0||!ReadyForE88())return;
+      Console.WriteLine($"FIVE JAMAICA armed market {SqueezeEnemyAtPort(64,18,3)}");
+      Report("Jamaica market");
+      Console.WriteLine($"FIVE JAMAICA after market t{w.WorldTick}, shares {Shares(64)}, #19 {gold.DiplomaticStates[19]}, five #187 {ReadyForE88()}");
+    }
 }
 
 bool E88Retreat41()

```
