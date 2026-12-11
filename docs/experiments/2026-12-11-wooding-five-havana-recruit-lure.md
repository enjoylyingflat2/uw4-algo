# Wooding: five crewed ships and one real separated fleet

Core actually executed `8af70637182edd07a910a5ea59325732401331ad`; current official `7e14abc5a2fa21e9f72fdf5ca214249500d91509` documents-only difference. SHA256 `7426159a94b97949bc5ffe79d81fe8b9595dc63d26dff5ea298f9a6a777d9bcb`. Verified from a single rich new game with five + #187. `--owner-five-havana-ready --owner-five-havana-lure` after cannon arm replay.

- Public treated recruitment from Havana t117361, pool659; allocated 112 flagship/80 four escorts. Actual cannon5×5, HP80/55×4, flagship W/F400/400, each escort W/F200/200. #19 neutral, same five + #187, no invented crews.
- Tavern kind6 indexed publicly after Charlie 177 > venue5. Actual t117553 submitted #18→Havana, due118033. Before settlement, #41 actually sailed from Havana toward #63. At t118081 pending cleared, #41 at (10866,7855) changed to actual mode3 toward Havana, while #22 remained (12664,7928) docked at St John. This is actual isolated routing, not a victory or a destroyed fleet.
- Next verify only lone #41 loaded through the current open-water position and real target UI. Do not point at a fixed expected world time or fight #19 as if hostile.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -7681,7 +7681,7 @@
     Need(w.WorldTick==t&&gold.TreasuryGold==money&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&EnemyShare(62,w.PlayerForceId)==100,"reversible Santo peek no purchase/departure");
 }
 
-bool FiveSantoRumor(int source=63,int target=62)
+bool FiveSantoRumor(int source=63,int target=62,int kind=8)
 {
   if(fleet.CurrentTownId!=source||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return false;
   var ship=w.Ships[fleet.ShipInstanceIds[0]];int room=Array.IndexOf(ship.RoomTypes.ToArray(),(byte)19);
@@ -7740,16 +7740,16 @@
   }
   if(s.Pending.Screen!=ScreenId.TavernMenu)return false;
   Do(new SelectTavernMenu(3));
-  if(s.Pending.Screen!=ScreenId.PlanMenu||s.Pending.MenuOptions?.Any(k=>k.Index==8&&k.Enabled)!=true)return false;
-  Do(new ChooseMenuItem(8));
+  if(s.Pending.Screen!=ScreenId.PlanMenu||s.Pending.MenuOptions?.Any(k=>k.Index==kind&&k.Enabled)!=true)return false;
+  Do(new ChooseMenuItem(kind));
   if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel rival||!rival.Ids.Contains(18))return false;
   Do(new ChooseMenuItem(Array.IndexOf(rival.Ids.ToArray(),18)));
   if(s.Pending.Screen!=ScreenId.SelectTownView||s.Screen.Panel is not SelectListPanel towns||!towns.Ids.Contains(target))return false;
   Do(new ChooseMenuItem(Array.IndexOf(towns.Ids.ToArray(),target)));
   if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.Text?.Contains("瑪爾德納德")!=true)return false;
   Yes();
-  var due=w.SchemeSlots.Where(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==18).Select(k=>k.ExpireTick).DefaultIfEmpty().Min();
-  Console.WriteLine($"FIVE SANTO rumor public #18/#{target} t{w.WorldTick} due {due}, screen {s.Pending.Screen}");
+  var due=w.SchemeSlots.Where(k=>k.Kind==kind&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==target).Select(k=>k.ExpireTick).DefaultIfEmpty().Min();
+  Console.WriteLine($"FIVE SANTO rumor public #18/#{target} kind {kind} t{w.WorldTick} due {due}, screen {s.Pending.Screen}");
   if(s.Pending.Screen==ScreenId.PlanMenu){int leave=s.Pending.MenuOptions?.FirstOrDefault(k=>k.Enabled&&k.Text.Contains("取消"))?.Index??-1;if(leave>=0)Do(new ChooseMenuItem(leave));}
   if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
   return due>0;
@@ -7993,6 +7993,43 @@
   if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
   if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
   Console.WriteLine($"FIVE HAVANA armed t{w.WorldTick}, screen {s.Pending.Screen}, guns "+string.Join("|",ids.Select(k=>$"{k}:{w.Ships[k].CannonId}/{w.Ships[k].Durability}/{w.Ships[k].SailorCount}"))+$", five {ReadyForE88()}, war {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
+  if(args.Contains("--owner-five-havana-ready"))FiveHavanaReady(ids.Select(k=>(int)k).ToArray());
+}
+void FiveHavanaReady(int[] ids){
+  bool Guard()=>s.Pending.Screen==ScreenId.TownSceneView&&fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0&&ids.Length==5&&ids.All(k=>w.Ships[k].CannonId==5)&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&ReadyForE88();
+  if(!Guard())return;
+  int[] wanted=[112,80,80,80,80];
+  Do(new EnterFacility(4));if(s.Pending.Screen!=ScreenId.TavernMenu)return;
+  Do(new SelectTavernMenu(1));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
+  for(int n=0;n<3&&s.Pending.Screen==ScreenId.TavernMenu;n++){
+    Do(new SelectTavernMenu(2));for(int j=0;j<12&&s.Pending.Kind==PendingKind.YesNo;j++)Answer(s.Pending.MsgId!=99&&j<7);
+    if(s.Screen.CrewAlloc is not {} panel||panel.Rows.Count!=5||Enumerable.Range(0,5).Any(k=>panel.Rows[k].Capacity<wanted[k]))return;
+    int remaining=panel.Target;
+    var chosen=wanted.Select(k=>{int a=Math.Min(k,remaining);remaining-=a;return a;}).ToArray();
+    foreach(var cmd in panel.StepsTo(chosen))Do(cmd);
+    Do(new ConfirmCrewAlloc());while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
+    Console.WriteLine($"FIVE HAVANA recruit t{w.WorldTick}, pool {panel.Target}, actual "+string.Join("/",ids.Select(k=>w.Ships[k].SailorCount)));
+    if(chosen.SequenceEqual(wanted))break;
+  }
+  if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
+  if(!Guard()||!ids.Select(k=>(int)w.Ships[k].SailorCount).SequenceEqual(wanted))return;
+  Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 54 or 962 or 99)Answer(s.Pending.MsgId==54);
+  if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
+  if(!Guard())return;
+  void Read(string tag){
+    Console.WriteLine($"FIVE HAVANA {tag} t{w.WorldTick}, screen {s.Pending.Screen}, hulls "+string.Join("|",ids.Select(k=>$"{k}:{w.Ships[k].Durability}/{w.Ships[k].SailorCount}/{w.Ships[k].Water}/{w.Ships[k].Food}/c{w.Ships[k].CannonId}"))+"; enemies "+string.Join("|",new[]{22,41}.Select(k=>{var f=w.Fleets[k];return $"{k}@{f.PosX}/{f.PosY} nav{f.NavigationFlags} mode{f.ActionOrderMode}->{f.ActionTargetTownId}";})));
+  }
+  Read("ready");
+  if(!args.Contains("--owner-five-havana-lure")||EnemyShare(61,18)<=0||!FiveSantoRumor(61,61,6))return;
+  for(int j=0;j<14&&Guard();j++){
+    bool pending=w.SchemeSlots.Any(k=>k.Kind==6&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==61);
+    Read($"lure pending {pending}");
+    if(!pending)break;
+    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+  }
 }
 
 bool E88Retreat41()

```
