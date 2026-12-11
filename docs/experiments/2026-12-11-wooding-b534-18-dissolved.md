# Wooding: confirmed Maldonado dissolution on B534

Official and executed `42d3b840f3c9de567bf6098d437596cac9909a08`. Log SHA256 `5c3f7171f0e41b0f1cc31b2af753110e05d9ba6d181cc161fb8afc541ea8c005`. Single genuine rich world, five true proofs plus scabbard #187.

At t120826, all noncapital holdings of #18 actually zero and Havana one active-fleet floor. While the public tavern threshold admitted three successive orders, sent genuine kind8 at t120970, t121018 and t121066; each visible earliest pending expiry was 121450; confirms three paid orders, does not identify which succeeded. By t121498 (day2531.2083), actual force #18 capital98, no town shares, no active fleets, `gone True`, while #19 neutral. No seed or state changed between orders; first one alone was actually tried and failed in an independent comparator. Current run does not yet have #198/E88 because #19 still exists. Next keep neutrality while securing Veracruz access, then clear #19 to reach E88.

Use the simultaneous outer-market replay then add `--owner-five-after41-final18-backup`.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5795,7 +5795,12 @@
   if(!args.Contains("--owner-five-after41-final18")||!Scope()||EnemyShare(61,18) is <1 or >2||w.Towns.Select((_,k)=>k).Any(k=>k!=61&&EnemyShare(k,18)>0))return;
   if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
   if(!FiveSantoRumor(62,61,8))return;
-  for(int n=0;n<14&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[19]==0&&ReadyForE88();n++){
+  if(args.Contains("--owner-five-after41-final18-backup")){
+    for(int additional=0;additional<2&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[19]==0&&EnemyShare(61,18)==1&&w.Towns.Select((_,k)=>k).All(k=>k==61||EnemyShare(k,18)==0);additional++){
+      if(!FiveSantoRumor(62,61,8))break;
+    }
+  }
+  for(int n=0;n<15&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[19]==0&&ReadyForE88();n++){
     bool pending=w.SchemeSlots.Any(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==61);
     bool gone=w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&!w.Fleets.Any(f=>f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==18&&(f.NavigationFlags&1)==0);
     var holdings=w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,18)>0).Select(k=>$"{k}:{EnemyShare(k,18)}").ToArray();
```
