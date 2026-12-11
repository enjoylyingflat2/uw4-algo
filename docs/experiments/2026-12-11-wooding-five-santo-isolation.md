# Wooding: wait for a moving patrol, then latch Santo Domingo

Core executed `8af70637182edd07a910a5ea59325732401331ad`; official `5b729cf3da1f435f8e854c1a73ec7e8ad5d858f0` changed only audit docs. One fresh rich game with usual public actions, no future RNG inspection. Successful replay SHA256 `8fb2f85ffd9fcf98e9b9522b1318d44cb0587cbe01747f12a3b61669f05d3d`.

- Prior #63 71→0 t109645. At #63 Charlie #21 in strategist cabin gave 175; meeting mark2. Calendar threshold 20 at t109933 allowed Tavern kind8 #18→#62, sent t109981 due t110365. The actual rumor settled but did **not** open the port; it was not believed. A separate probe that stayed in town confirmed share still 100 at t110413.
- The original run went straight in and actually loaded four #22 ships. New rule waits until #22 is actually sailing away toward Jamaica and past dx−190/dy+60; t110125 qualified. Normal crew redistribution moved 108/31/31/31/31 at zero tick cost, chart approach via south and east. At t110410 genuine #62-only port defense, no opposing fleets in battle view. Approach with 80 crew reached isolated combat too but lost the 65-crew safety reserve before the 10% threshold; not a victory.
- Surrender t111439 at military 1693, actual 10% for player; real city berth t111503, then five economic transactions took #18 88→0 by t111743 (day 2327.98). #19 stayed neutral, five real proofs & #187 retained. **#63 meanwhile rebounded to #18 10%** after #41 arrived, so do not sum the two isolated zeros as simultaneous or claim extinction.
- Next: address #41 or use a true patrol gap to recover the owned Saint John market, and seek one real vacancy in full mixed Jamaica against #18 only. Leave Havana capital until other holdings are actually zero.

Apply after Saint John war/recruit replay. Append `--e88-early-santo --owner-five-santo-rumor --owner-five-rumor-resolve --owner-five-santo-patrol-window --e88-early-santo-port --owner-five-santo-crew --owner-five-santo-fullflag`.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -7681,6 +7681,80 @@
     Need(w.WorldTick==t&&gold.TreasuryGold==money&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&EnemyShare(62,w.PlayerForceId)==100,"reversible Santo peek no purchase/departure");
 }
 
+bool FiveSantoRumor()
+{
+  if(fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return false;
+  var ship=w.Ships[fleet.ShipInstanceIds[0]];int room=Array.IndexOf(ship.RoomTypes.ToArray(),(byte)19);
+  if(room<0){
+    int edit=Enumerable.Range(0,ship.RoomTypes.Length).Where(k=>ship.RoomTypes[k] is 14 or 15 or 16 or 17 or 20&&w.FlagshipCabinPersonIds[k]==236).OrderByDescending(k=>ship.RoomTypes[k]==17).ThenByDescending(k=>ship.RoomTypes[k]).FirstOrDefault(-1);
+    Console.WriteLine($"FIVE SANTO rumor cabin room {room}, candidate {edit}");
+    if(edit<0)return false;
+    Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+    if(s.Pending.Screen!=ScreenId.ShipyardMenu)return false;
+    Do(new SelectShipyardMenu(3));
+    if(s.Screen.ShipSelect?.Rows.FirstOrDefault(k=>k.Enabled&&k.Name==ship.Name) is not {} row)return false;
+    Do(new SelectShipSlot(row.Index));
+    for(int n=0;n<9&&s.Screen.Remodel is {} r&&r.Rooms[edit]!=19;n++)Do(new RemodelAction(edit));
+    if(s.Screen.Remodel is not {} quote||quote.Rooms[edit]!=19||quote.Days>2)return false;
+    Console.WriteLine($"FIVE SANTO rumor remodel quote {quote.Cost} {quote.Days} days");
+    Do(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+    if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
+    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
+    room=Array.IndexOf(ship.RoomTypes.ToArray(),(byte)19);
+  }
+  if(room<0||s.Pending.Screen!=ScreenId.TownSceneView)return false;
+  if(w.FlagshipCabinPersonIds[room]==236){
+    Do(new OpenDeck());
+    if(s.Screen.Panel is DeckPanel {Personnel:false})Do(new DeckOp(DeckOpKind.ToggleMode));
+    Do(new DeckOp(DeckOpKind.Slot,room));
+    if(s.Screen.Panel is not RecommendPanel c)return false;
+    Console.WriteLine("FIVE SANTO rumor strategists "+string.Join("|",c.Candidates.Select(k=>$"{k.PersonId}/{k.Value}")));
+    int k=Enumerable.Range(0,c.Candidates.Count).Where(k=>c.Candidates[k].PersonId!=w.ProtagonistId&&c.Candidates[k].Value>=150).OrderByDescending(k=>c.Candidates[k].Value).FirstOrDefault(-1);
+    if(k<0)return false;
+    Do(new PanelOp(PanelOpKind.Pick,k));
+    if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
+  }
+  var cctx=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
+  var cab=new Uw4.Core.Rules.AbilityRules(cctx);
+  for(int n=0;n<14&&s.Pending.Screen==ScreenId.TownSceneView;n++){
+    var cal=Uw4.Core.Time.Calendar.At(w.WorldTick);
+    var here=w.Towns[63];
+    long threshold=(here.EconomyDev+here.MilitaryDev+63*7+47*(w.WorldTick/(48*365)+cal.MonthIndex+cal.DayInMonth))%600;
+    var leader=w.Forces[18].LeaderPersonId;
+    int mark=leader<w.Persons.Length?w.Persons[leader].TalkMark:-1;
+    Console.WriteLine($"FIVE SANTO rumor gate t{w.WorldTick}, threshold {threshold}, strategist {cab.GetRoleStat(2,8,0)}, E/M {here.EconomyDev}/{here.MilitaryDev}, #18 leader {leader} talk {mark}");
+    if(mark<1)return false;
+    Do(new EnterFacility(4));
+    if(s.Pending.Screen!=ScreenId.TavernMenu)return false;
+    bool available=s.Pending.MenuOptions?.Any(k=>k.Index==3&&k.Enabled)==true;
+    Console.WriteLine($"FIVE SANTO rumor venue t{w.WorldTick} available {available}");
+    if(available)break;
+    Do(new SelectTavernMenu(4));
+    if(n==13||s.Pending.Screen!=ScreenId.TownSceneView)return false;
+    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return false;
+    Do(new SelectInnMenu(0));
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+  }
+  if(s.Pending.Screen!=ScreenId.TavernMenu)return false;
+  Do(new SelectTavernMenu(3));
+  if(s.Pending.Screen!=ScreenId.PlanMenu||s.Pending.MenuOptions?.Any(k=>k.Index==8&&k.Enabled)!=true)return false;
+  Do(new ChooseMenuItem(8));
+  if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel rival||!rival.Ids.Contains(18))return false;
+  Do(new ChooseMenuItem(Array.IndexOf(rival.Ids.ToArray(),18)));
+  if(s.Pending.Screen!=ScreenId.SelectTownView||s.Screen.Panel is not SelectListPanel towns||!towns.Ids.Contains(62))return false;
+  Do(new ChooseMenuItem(Array.IndexOf(towns.Ids.ToArray(),62)));
+  if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.Text?.Contains("瑪爾德納德")!=true)return false;
+  Yes();
+  var due=w.SchemeSlots.Where(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==18).Select(k=>k.ExpireTick).DefaultIfEmpty().Min();
+  Console.WriteLine($"FIVE SANTO rumor public #18/#62 t{w.WorldTick} due {due}, screen {s.Pending.Screen}");
+  if(s.Pending.Screen==ScreenId.PlanMenu){int leave=s.Pending.MenuOptions?.FirstOrDefault(k=>k.Enabled&&k.Text.Contains("取消"))?.Index??-1;if(leave>=0)Do(new ChooseMenuItem(leave));}
+  if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
+  return due>0;
+}
+
 void E88EarlySanto()
 {
     int Total(int t)=>w.Towns[t].ForceShares.Where(x=>x.ForceId!=26).Sum(x=>(int)x.SharePercent);
@@ -7692,8 +7766,50 @@
     if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
     if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
     if(s.Pending.Screen!=ScreenId.TownSceneView)return;
+    if(args.Contains("--owner-five-santo-rumor")){
+      if(!FiveSantoRumor()||!args.Contains("--owner-five-rumor-resolve"))return;
+      for(int n=0;n<13&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&ReadyForE88();n++){
+        bool pending=w.SchemeSlots.Any(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==62);
+        var d=w.TownStatics[62];
+        bool near=w.Fleets.Any(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==18&&(k.NavigationFlags&1)==0&&Math.Max(Math.Abs(k.PosX-d.SeaEntryX),Math.Abs(k.PosY-d.SeaEntryY))<360);
+        Report($"rumor pending {pending}, nearby fleet {near}");
+        if(args.Contains("--owner-five-santo-patrol-window")){
+          var patrol=w.Fleets[22];
+          int dx=(int)patrol.PosX-d.SeaEntryX;
+          int dy=(int)patrol.PosY-d.SeaEntryY;
+          if((patrol.NavigationFlags&8)!=0&&patrol.ActionTargetTownId==64&&dx<=-190&&dy>=60
+              &&w.Fleets.Where(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==18&&(k.NavigationFlags&1)==0)
+                 .All(k=>k==patrol||Math.Max(Math.Abs(k.PosX-d.SeaEntryX),Math.Abs(k.PosY-d.SeaEntryY))>=400)){
+            Console.WriteLine($"FIVE SANTO actual patrol window t{w.WorldTick}, dx{dx}/dy{dy}, #22 nav{patrol.NavigationFlags}, pending {pending}");
+            break;
+          }
+        }
+        if(!pending&&EnemyShare(62,18)>96&&Total(62)>=100)return;
+        if(!pending&&Total(62)<100&&!near)break;
+        if(n==12)return;
+        Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+        Do(new SelectInnMenu(0));
+        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+        if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+      }
+      if(s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||Total(62)>=100&&!args.Contains("--owner-five-santo-patrol-window"))return;
+    }
+    if(args.Contains("--owner-five-santo-crew")){
+      int[] allocation=args.Contains("--owner-five-santo-fullflag")?[108,31,31,31,31]:[80,38,38,38,38];uint t=w.WorldTick;
+      Do(new OpenCrewAlloc());
+      if(s.Screen.CrewAlloc is not {} pane||pane.Target!=allocation.Sum()||pane.Rows.Count!=allocation.Length)return;
+      foreach(var action in pane.StepsTo(allocation))Do(action);
+      Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
+      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+      var actual=fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>(int)w.Ships[k].SailorCount).ToArray();
+      Console.WriteLine($"FIVE SANTO crew transfer t{t}->{w.WorldTick}, actual "+string.Join("/",actual));
+      if(s.Pending.Screen!=ScreenId.TownSceneView||!allocation.SequenceEqual(actual))return;
+    }
     earlyE88SafeSail=true;
-    try{Hop(62,"聖多明尼加",new[]{(12648,7912),(12600,7880),(12424,8008),(12296,7992),(12296,7976)},maneuver:true,maxTicks:1350);}
+    try{Hop(62,"聖多明尼加",args.Contains("--owner-five-offshore18")
+      ? new[]{(12648,7912),(12600,7880),(12504,7904),(12448,8008),(12448,8040),(12296,8064),(12296,7992),(12296,7976)}
+      : new[]{(12648,7912),(12600,7880),(12424,8008),(12296,7992),(12296,7976)},maneuver:true,maxTicks:1350);}
     finally{earlyE88SafeSail=false;}
     Report("arrival");
     if(s.Pending.Screen==ScreenId.NavalBattleView){

```
