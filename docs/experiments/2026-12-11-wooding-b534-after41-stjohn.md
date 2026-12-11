# Wooding: recover Saint John on B534 while #22 is elsewhere

Actual Core `42d3b840f3c9de567bf6098d437596cac9909a08`; genuine single rich game with normal subsequent state flow. Log SHA256 `834e956cd604f2187ca5ca47e697a04d23c4aec55ceee01cae64cf6b2c64922f`.

- Take the northbound Havana→Saint John route first, after #41 actual victory and Havana reduction to1. Publicly reallocated 108/53×4 to make the crossing with 320 crew; no new battle. Real Saint John t119577, W349/F164, while #22 at Santo. Two accepted market actions t119625 and t119673 reduced enemy28→9→0. Concurrent enemy holdings #61:1, #62:24, #63:0, #64:0. #19 remains neutral, five proofs and #187 retained.
- Actual new November tavern window from Charlie172 > threshold122 at t119721. Kind6 #18 to Havana submitted t119769, due 120105. During the wait #22 moved to Saint John. Actual settlement by t120153: #22 departed Saint John from (12632,7915), nav8 mode3 target61. This does not yet clear Santo or eliminate #18. Next only depart where positions prove separation, then real Santo berth and market.
- Use `--owner-five-after41-stjohn --owner-five-after41-stjohn-lure` after B534 ordinary hold and the actual #41/Havana replay.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5725,13 +5725,49 @@
       Console.WriteLine($"FIVE AFTER41 real Havana t{w.WorldTick}, scene{s.Pending.Screen}, dock{fleet.CurrentTownId}/{fleet.NavigationFlags}, five {ReadyForE88()}, neutral19 {gold.DiplomaticStates[19]==0}");
       if(s.Pending.Screen==ScreenId.TownSceneView&&fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0&&ReadyForE88()&&gold.DiplomaticStates[19]==0){
         Console.WriteLine($"FIVE AFTER41 maintain Havana {SqueezeEnemyAtPort(61,18,2)}; current #22 {w.Fleets[22].PosX}/{w.Fleets[22].PosY}");
-        if(args.Contains("--owner-five-after41-santo"))FiveAfter41Santo();
+        if(args.Contains("--owner-five-after41-stjohn"))FiveAfter41SaintJohn();
+        else if(args.Contains("--owner-five-after41-santo"))FiveAfter41Santo();
       }
     }
         if(args.Contains("--santo-sequential19")&&actual.Any(x=>x.W2==0&&x.W3==73)&&w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&Active().Length==0)SantoSequential19();
 
 }
 
+void FiveAfter41SaintJohn()
+{
+  int D(int a,int b,int x,int y)=>Math.Max(Math.Abs(a-x),Math.Abs(b-y));var q=w.Fleets[22];
+  bool Scope()=>ReadyForE88()&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&(w.Fleets[41].NavigationFlags&1)!=0;
+  if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+  if(!Scope()||s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||EnemyShare(63,w.PlayerForceId)<=0||D(q.PosX,q.PosY,10856,7416)<360)return;
+  Do(new OpenCrewAlloc());
+  if(s.Screen.CrewAlloc is not {} pane||pane.Rows.Count!=5||pane.Target<320)return;
+  int[] allocation=[108,53,53,53,53];
+  foreach(var op in pane.StepsTo(allocation))Do(op);
+  Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
+  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+  if(fleet.ShipInstanceIds.Where(k=>k!=208).Select(k=>(int)w.Ships[k].SailorCount).SequenceEqual(allocation)==false||s.Pending.Screen!=ScreenId.TownSceneView)return;
+  earlyE88SafeSail=true;
+  try{Hop(63,"聖約翰",new[]{(10864,7408),(10872,7400),(11080,7240),(11144,7160),(12568,7176),(12744,7848),(12696,7912),(12664,7928)},maneuver:true,maxTicks:2450);}
+  catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+  finally{earlyE88SafeSail=false;}
+  Console.WriteLine($"FIVE AFTER41 Saint John actual t{w.WorldTick}, {s.Pending.Screen}, berth{fleet.CurrentTownId}/{fleet.NavigationFlags}, #22 {q.PosX}/{q.PosY} mode{q.ActionOrderMode}->{q.ActionTargetTownId}, underfire{w.UnderFireTownId}; participant "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(k=>k.Side is 2 or 3).Select(k=>$"{k.FleetId}/{k.Durability}/{k.SailorCount}")??[]));
+  if(!Scope()||s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0)return;
+  Console.WriteLine($"FIVE AFTER41 Saint John clear {SqueezeEnemyAtPort(63,18,4)}; t{w.WorldTick}, #18 #61:{EnemyShare(61,18)}/#62:{EnemyShare(62,18)}/#63:{EnemyShare(63,18)}/#64:{EnemyShare(64,18)}, #22 {q.PosX}/{q.PosY} mode{q.ActionOrderMode}->{q.ActionTargetTownId}");
+  if(!args.Contains("--owner-five-after41-stjohn-lure")||!Scope()||EnemyShare(63,18)!=0)return;
+  if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+  if(!FiveSantoRumor(63,61,6))return;
+  var d=w.TownStatics[62];
+  for(int n=0;n<16&&Scope()&&s.Pending.Screen==ScreenId.TownSceneView;n++){
+    bool pending=w.SchemeSlots.Any(k=>k.Kind==6&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==61);
+    Console.WriteLine($"FIVE AFTER41 SJ lure t{w.WorldTick}, pending {pending}, #22 {q.PosX}/{q.PosY}, nav{q.NavigationFlags}, order{q.ActionOrderMode}->{q.ActionTargetTownId}, Santo gap {D(q.PosX,q.PosY,d.SeaEntryX,d.SeaEntryY)}");
+    if(!pending)break;
+    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+  }
+}
+
 void FiveAfter41Santo()
 {
     bool Scope()=>ReadyForE88()&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&(w.Fleets[41].NavigationFlags&1)!=0;
```
