# Wooding: recheck #41 victory on B526 and return to Havana

Official and executed `3e35938a90e039e7853bb7aa627a7f305da8b646`. Compared to 8af7063, three runtime blobs in captain assignment/cancellation were individually verified and rebuilt. Same prefix reproduced true single #41 encounter t117876 and winning result 0/73 t117956. SHA256 `b97fb323755649f3b15db78f15a10f04ebfdf451d32b5ca7c182f6207a694acf`.

Verified live Ocean at (10444,7366), then public Havana berth t118183, crew426, W/F915/911, no new battle. One genuine local investment t118231 returned Havana's enemy share 4→1 with only #22 left active. War2/0, same five true proofs and #187. #22 was heading toward Santo Domingo from (12132,8079); Santo and Saint John are not yet both cleared. Do not treat as extinguishing #18. `--owner-five-after41-havana` after the previous battle replay.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5708,7 +5708,19 @@
     }
     var actual=s.EventScans.Skip(scans).Where(x=>x.Kind==2).ToArray();
     Console.WriteLine($"JULY41 DUEL RESULT t{start}->{w.WorldTick}, {why}, min {min:F1}, frames {frames}, screen {s.Pending.Screen}, scans "+string.Join("|",actual.Select(x=>$"{x.W2}/{x.W3}"))+$"; Havana #18 {EnemyShare(61,18)}, capital #18 {w.Forces[18].CapitalTownId}; holds {Holdings()}, active {Active()}, #19 {gold.DiplomaticStates[19]}, proofs {ReadyForE88()}, main {Ships()}");
-    if(args.Contains("--santo-sequential19")&&actual.Any(x=>x.W2==0&&x.W3==73)&&w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&Active().Length==0)SantoSequential19();
+    if(newHavana&&args.Contains("--owner-five-after41-havana")&&actual.Any(x=>x.W2==0&&x.W3==73)&&(w.Fleets[41].NavigationFlags&1)!=0&&s.Pending.Screen==ScreenId.OceanSceneView&&ReadyForE88()&&gold.DiplomaticStates[19]==0){
+      Console.WriteLine($"FIVE AFTER41 confirmed t{w.WorldTick}, direct ocean {fleet.PosX}/{fleet.PosY}, #22 {w.Fleets[22].PosX}/{w.Fleets[22].PosY}");
+      if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
+      var points=new[]{((int)fleet.PosX,7336),(10784,7352),(10848,7360),(10872,7400),(10856,7416)};
+      earlyE88SafeSail=true;
+      try{Hop(61,"哈瓦那",points,maneuver:true,atSea:true,maxTicks:1000);}
+      catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
+      finally{earlyE88SafeSail=false;}
+      Console.WriteLine($"FIVE AFTER41 real Havana t{w.WorldTick}, scene{s.Pending.Screen}, dock{fleet.CurrentTownId}/{fleet.NavigationFlags}, five {ReadyForE88()}, neutral19 {gold.DiplomaticStates[19]==0}");
+      if(s.Pending.Screen==ScreenId.TownSceneView&&fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0&&ReadyForE88()&&gold.DiplomaticStates[19]==0)
+        Console.WriteLine($"FIVE AFTER41 maintain Havana {SqueezeEnemyAtPort(61,18,2)}; current #22 {w.Fleets[22].PosX}/{w.Fleets[22].PosY}");
+    }
+        if(args.Contains("--santo-sequential19")&&actual.Any(x=>x.W2==0&&x.W3==73)&&w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&Active().Length==0)SantoSequential19();
 
 }
```
