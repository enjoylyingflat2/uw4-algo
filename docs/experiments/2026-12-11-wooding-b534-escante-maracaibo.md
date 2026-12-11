# Wooding: Maracaibo captured and all original enemy monopoly ports displaced

Executing Core `42d3b840f3c9de567bf6098d437596cac9909a08`; official `727e2f6e90034df516c93b066b9306f922b6e06d` differs only docs/tests. Single real rich game, SHA256 `ece99fae02d28dbe02e3bf67cfea908a6c4e322a4ecdc6098376e85322b31a30`.

Actual Porto t129173 clear. #23 initially blocked Maracaibo. Real public kind6 targeted Jamaica t129653 due130037; actual #23 had moved away via its own mode4 towards Mérida, so **do not credit its movement to the lure**. By t130085 no pending and coast path clear in real state. t130378 isolated Maracaibo (no enemy hulls), t130415 surrender confirmed and first share10, real #68 named berth t130570 with 242 crew; five actual investments completed hostile88→0 t130810. This state still has **62:18,63:38,64:10,65:3,66:10** as current hostile holdings. The earlier captured ports can rebound and no extinction claimed. Keep E88/#198 pending.

Add `--owner-b534-escante-maracaibo --owner-b534-maracaibo-lure` after the true Porto replay. Consider the tactical lesson: wait/read live clearing, never infer success from payment or stale target.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -6083,6 +6083,42 @@
     if(!Scope()||!At(67)||EnemyShare(67,w.PlayerForceId)<=0)return;
     var m=SqueezeEnemyAtPort(67,19,5);
     Read($"Porto market {m}");
+    if(!args.Contains("--owner-b534-escante-maracaibo")||!Scope()||EnemyShare(67,19)!=0)return;
+    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+    if(!At(67))return;
+    if(!Clear(68,340)&&args.Contains("--owner-b534-maracaibo-lure")&&EnemyShare(64,19)>0){
+      if(FiveSantoRumor(67,64,6,19)){
+        for(int j=0;j<18&&Scope()&&At(67);j++){
+          bool pending=w.SchemeSlots.Any(k=>k.Kind==6&&k.ForceA==w.PlayerForceId&&k.ForceB==19&&k.TargetTownId==64);
+          var g=w.Fleets[23];
+          Console.WriteLine($"FIVE MARACAIBO lure t{w.WorldTick}, pending {pending}, clear {Clear(68,340)}, #23 {g.PosX}/{g.PosY}, mode{g.ActionOrderMode}->{g.ActionTargetTownId}, nav{g.NavigationFlags}");
+          if(!pending&&Clear(68,340))break;
+          if(j==17)return;
+          Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+          Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+          if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+        }
+      }
+    }
+    if(!At(67)||!Clear(68,340)){
+      Console.WriteLine($"FIVE MARACAIBO no clear departure at t{w.WorldTick}; "+string.Join("|",w.Fleets.Select((f,k)=>(f,k)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).Select(z=>$"{z.k}@{z.f.PosX}/{z.f.PosY}/{z.f.NavigationFlags}/m{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}")));
+      return;
+    }
+    HopS(68,"馬拉開波",new[]{(11128,8936),(12088,8568),(12136,8696),(12088,8744),(12072,8760)},false,1550);
+    Read("Maracaibo approach");
+    if(!Scope())return;
+    if(s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==68&&s.Screen.NavalBattle is {} a&&!a.Ships.Any(k=>k.Side is 2 or 3)){
+      E88SantoSiege(68,19,3900);
+      Read("Maracaibo siege result");
+      if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(68,w.PlayerForceId)<=0||!Clear(68,230))return;
+      if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
+      HopS(68,"馬拉開波",new[]{(12088,8744),(12072,8760)},true,420);
+    }
+    Read("Maracaibo real berth");
+    if(!Scope()||!At(68)||EnemyShare(68,w.PlayerForceId)<=0)return;
+    var m68=SqueezeEnemyAtPort(68,19,5);
+    Read($"Maracaibo market {m68}");
 }
 
 void FiveAfter41Santo()
@@ -8109,7 +8145,7 @@
 
 bool FiveSantoRumor(int source=63,int target=62,int kind=8,int foe=18)
 {
-  if(fleet.CurrentTownId!=source||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||(foe==18?gold.DiplomaticStates[18]!=2:gold.DiplomaticStates[foe]!=0)||gold.DiplomaticStates[19]!=0||!ReadyForE88())return false;
+  if(fleet.CurrentTownId!=source||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||(foe==18?gold.DiplomaticStates[18]!=2:!(gold.DiplomaticStates[foe]==0||kind==6&&gold.DiplomaticStates[foe]==2&&args.Contains("--owner-b534-maracaibo-lure")))||foe==18&&gold.DiplomaticStates[19]!=0||!ReadyForE88())return false;
   var ship=w.Ships[fleet.ShipInstanceIds[0]];int room=Array.IndexOf(ship.RoomTypes.ToArray(),(byte)19);
   if(room<0){
     int edit=Enumerable.Range(0,ship.RoomTypes.Length).Where(k=>ship.RoomTypes[k] is 14 or 15 or 16 or 17 or 20&&w.FlagshipCabinPersonIds[k]==236).OrderByDescending(k=>ship.RoomTypes[k]==17).ThenByDescending(k=>ship.RoomTypes[k]).FirstOrDefault(-1);

```
