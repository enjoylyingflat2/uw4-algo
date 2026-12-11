# Wooding: all outer ports clear at once, Havana last 1%

Official/executed Core `42d3b840f3c9de567bf6098d437596cac9909a08`, same fresh rich game, five true certificates and #187. SHA256 `9a45c5e1893f8e54538705d50ead1ebcdf4b392e03aa246d45e9c06191b1bb68`.

- True #22 movement west past Santo at t120345, rather than guessing from its orders. By then Saint John briefly regained 10% while holding. Real local commerce t120393 removed it again, followed by no-battle Santo berth t120730 (320 crew, W990/F986); two real trades t120826 clear Santo24→0. At that same tick #18 has **only Havana1%**, not an addition of separate old snapshots. #19 remains neutral.
- Kind8 at Santo from t120922 venue, sent t120970, due121450. At t121498 slot cleared, Havana still1 and the force still active: **failed**, no dissolution. Retest with one subsequent genuine order, before the restart clock, no state/seed edits. 
- Replay with `--owner-five-after41-lured-santo --owner-five-after41-final18` after Saint John route.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5760,7 +5760,47 @@
   for(int n=0;n<16&&Scope()&&s.Pending.Screen==ScreenId.TownSceneView;n++){
     bool pending=w.SchemeSlots.Any(k=>k.Kind==6&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==61);
     Console.WriteLine($"FIVE AFTER41 SJ lure t{w.WorldTick}, pending {pending}, #22 {q.PosX}/{q.PosY}, nav{q.NavigationFlags}, order{q.ActionOrderMode}->{q.ActionTargetTownId}, Santo gap {D(q.PosX,q.PosY,d.SeaEntryX,d.SeaEntryY)}");
-    if(!pending)break;
+    if(!pending){
+      if(!args.Contains("--owner-five-after41-lured-santo")||(q.NavigationFlags&9)!=8||q.ActionTargetTownId!=61)break;
+      if(D(q.PosX,q.PosY,12664,7928)>=225&&D(q.PosX,q.PosY,d.SeaEntryX,d.SeaEntryY)>=260){
+        Console.WriteLine($"FIVE AFTER41 legitimate departure slot t{w.WorldTick}, #22 {q.PosX}/{q.PosY} target61");
+        FiveAfter41LuredSanto();break;
+      }
+    }
+    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+  }
+}
+
+void FiveAfter41LuredSanto()
+{
+  bool Scope()=>ReadyForE88()&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&(w.Fleets[41].NavigationFlags&1)!=0;
+  Console.WriteLine($"FIVE AFTER41 before Santo t{w.WorldTick}, source {fleet.CurrentTownId}/{fleet.NavigationFlags}/{s.Pending.Screen}, #18 holdings "+string.Join("|",w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,18)>0).Select(k=>$"{k}:{EnemyShare(k,18)}")));
+  if(!Scope()||EnemyShare(62,w.PlayerForceId)<=0||fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
+  if(EnemyShare(63,18)>0){
+    Console.WriteLine($"FIVE AFTER41 local return share after #22 departure {SqueezeEnemyAtPort(63,18,3)}");
+    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+  }
+  if(!Scope()||EnemyShare(63,18)!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
+  var q=w.Fleets[22];
+  earlyE88SafeSail=true;
+  try{Hop(62,"聖多明尼加",new[]{(12648,7912),(12600,7880),(12504,7904),(12448,8008),(12448,8040),(12296,8064),(12296,7992),(12296,7976)},maneuver:true,maxTicks:1000);}
+  catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+  finally{earlyE88SafeSail=false;}
+  Console.WriteLine($"FIVE AFTER41 lured Santo actual t{w.WorldTick}, screen{s.Pending.Screen}, dock{fleet.CurrentTownId}/{fleet.NavigationFlags}, #22 {q.PosX}/{q.PosY}, order{q.ActionOrderMode}->{q.ActionTargetTownId}, underfire{w.UnderFireTownId}; participants "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(k=>k.Side is 2 or 3).Select(k=>k.FleetId)??[]));
+  if(!Scope()||s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=62||(fleet.NavigationFlags&8)!=0)return;
+  Console.WriteLine($"FIVE AFTER41 simultaneous market {SqueezeEnemyAtPort(62,18,4)}, t{w.WorldTick}, shares #18 "+string.Join("|",w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,18)>0).Select(k=>$"{k}:{EnemyShare(k,18)}")));
+  if(!args.Contains("--owner-five-after41-final18")||!Scope()||EnemyShare(61,18) is <1 or >2||w.Towns.Select((_,k)=>k).Any(k=>k!=61&&EnemyShare(k,18)>0))return;
+  if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+  if(!FiveSantoRumor(62,61,8))return;
+  for(int n=0;n<14&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[19]==0&&ReadyForE88();n++){
+    bool pending=w.SchemeSlots.Any(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==61);
+    bool gone=w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&!w.Fleets.Any(f=>f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==18&&(f.NavigationFlags&1)==0);
+    var holdings=w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,18)>0).Select(k=>$"{k}:{EnemyShare(k,18)}").ToArray();
+    Console.WriteLine($"FIVE AFTER41 final18 t{w.WorldTick}, pending {pending}, gone {gone}, capital {w.Forces[18].CapitalTownId}, holdings "+string.Join("|",holdings)+$" #19 neutral {gold.DiplomaticStates[19]==0}");
+    if(!pending||gone||holdings.Any(x=>!x.StartsWith("61:")))break;
     Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
     Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
     if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
```
