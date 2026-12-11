# Wooding: true Porto Velho berth and Escante share clear

Executed `42d3b840f3c9de567bf6098d437596cac9909a08`; official `727e2f6e90034df516c93b066b9306f922b6e06d` differs only in audit docs/tests. Same honest rich replay; SHA256 `1f819e01dbcf9ac3f13e9bbc21cb43d457fca563b8010aa5560bae8f5098fa95`.

While player still at owned #70, public crew reallocation readied flagship97, then actual coastal route isolated #67 harbor (no opposing fleet) at t128410. Real surrender t128811 with first 10% stake, true Porto Velho berth at t128933, 245 crew W816/F818. Five normal market investments t128981–129173 removed hostile #19 88→0. At end other #19 shares are **62:14,63:30,64:10,65:3,68:100**. #18 remains extinct and five/#187 retained. #19 still has its capital, E88/#198 not validated.

The otherwise identical older route stopped with 69-person flagship when it fell under the configured reserve just short of first surrender threshold; the public redistribution is the real difference. Follow confirmed Trujillo state with `--owner-b534-escante-porto --owner-b534-porto-flagcrew`.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -6050,6 +6050,39 @@
     if(!Scope()||!At(70)||EnemyShare(70,w.PlayerForceId)<=0)return;
     var r=SqueezeEnemyAtPort(70,19,5);
     Read($"market {r}");
+    if(!args.Contains("--owner-b534-escante-porto")||!Scope()||EnemyShare(70,19)!=0)return;
+    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+    if(!At(70))return;
+    var p67=w.TownStatics[67];
+    Console.WriteLine($"FIVE PORTO departure t{w.WorldTick}, clear {Clear(67,350)}, patrols "+string.Join("|",w.Fleets.Select((f,k)=>(f,k)).Where(z=>z.f.CommanderPersonId<w.Persons.Length&&(z.f.NavigationFlags&1)==0&&w.Persons[z.f.CommanderPersonId].ForceId==19).Select(z=>$"{z.k}@{z.f.PosX}/{z.f.PosY} m{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}, nav{z.f.NavigationFlags}")));
+    if(!Clear(67,350))return;
+    if(args.Contains("--owner-b534-porto-flagcrew")){
+      var ids=fleet.ShipInstanceIds.Where(k=>k!=208).ToArray();
+      Do(new OpenCrewAlloc());
+      if(s.Screen.CrewAlloc is not {} crew||ids.Length!=5||crew.Target<237)return;
+      int[] goal=[97,35,35,35,35];
+      for(int k=1;k<5&&goal.Sum()<crew.Target;k++)goal[k]+=Math.Min(crew.Target-goal.Sum(),Math.Max(0,crew.Rows[k].Capacity-goal[k]));
+      foreach(var cmd in crew.StepsTo(goal))Do(cmd);
+      Do(new ConfirmCrewAlloc());if(s.Pending.Kind==PendingKind.YesNo)Yes();
+      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+      var actual=ids.Select(k=>(int)w.Ships[k].SailorCount).ToArray();
+      Console.WriteLine($"FIVE PORTO public crew t{w.WorldTick}, allocated "+string.Join("/",actual));
+      if(!At(70)||!actual.SequenceEqual(goal))return;
+    }
+    HopS(67,"波多韋羅",new[]{(10488,8200),(10488,8152),(10808,8240),(11096,8496),(11120,8896),(11096,8936),(11112,8952)},false,1800);
+    Read("Porto approach");
+    if(!Scope())return;
+    if(s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==67&&s.Screen.NavalBattle is {} v&&!v.Ships.Any(k=>k.Side is 2 or 3)){
+      E88SantoSiege(67,19,3500);
+      Read("Porto siege result");
+      if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(67,w.PlayerForceId)<=0||!Clear(67,230))return;
+      if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
+      HopS(67,"波多韋羅",new[]{(11096,8936),(11112,8952)},true,380);
+    }
+    Read("Porto actual berth");
+    if(!Scope()||!At(67)||EnemyShare(67,w.PlayerForceId)<=0)return;
+    var m=SqueezeEnemyAtPort(67,19,5);
+    Read($"Porto market {m}");
 }
 
 void FiveAfter41Santo()
```
