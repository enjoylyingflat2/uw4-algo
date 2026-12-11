# Wooding: genuine Mérida foothold and two simultaneous Escante port clears

Runtime `42d3b840f3c9de567bf6098d437596cac9909a08`, official `1ce5fa7bfc56617c89e32791fdd52a30a3f59792` docs-only runtime delta. Single real rich replay SHA256 `c7d43b6ccf601803abc12d0dac037e05f41d8ae24763340a7babe3123e43bc53`.

- True Jamaica #64 cleared t123369; took real Havana berth t124906 and repairs. A voyage aimed at Veracruz was met at t125137 by isolated **Mérida #66** harbor fire, not Veracruz, underfire66 and zero opposing hulls.
- Authentic surrender t125737 (military 2016), public share10; genuine Mérida berth t125757 with 308 crew W723/F718. Five real commercial debits drove #19 88→70→50→30→10→0 t125997 (day2624.94). #64 player100/rival0 still concurrent, #18 actually gone, #19 at war and still has capital #65; same five proofs/#187. No E29 needed on this line.
- Near-term variation: proceed towards #65 from actually held #66 while all visible enemy #19 fleets are south/east; a guarded isolated port result is not a berth unless actually arrived. Keep checks for other ports that can repurchase.
- Add `--owner-b534-escante-capital --owner-b534-escante-merida` on the actual Jamaica replay.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5925,6 +5925,63 @@
   if(!Scope()||!At(64)||gold.DiplomaticStates[19]!=2)return;
   var answer=SqueezeEnemyAtPort(64,19,5);
   Sample($"actual market #64 {answer}");
+  if(args.Contains("--owner-b534-escante-capital")&&gold.DiplomaticStates[19]==2&&EnemyShare(64,19)==0&&Scope()){
+    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+    if(!At(64))return;
+    earlyE88SafeSail=true;
+    try{Hop(61,"哈瓦那",new[]{(11464,8040),(11336,8072),(10776,7768),(10536,7544),(10792,7384),(10840,7400),(10856,7416)},maneuver:true,maxTicks:1800);}
+    catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+    finally{earlyE88SafeSail=false;}
+    Sample("after Jamaica true Havana probe");
+    if(!Scope()||!At(61)||gold.DiplomaticStates[19]!=2)return;
+    Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
+    if(!At(61))return;
+    var d=w.TownStatics[65];
+    if(w.Fleets.Any(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==19&&(k.NavigationFlags&1)==0&&Math.Max(Math.Abs(k.PosX-d.SeaEntryX),Math.Abs(k.PosY-d.SeaEntryY))<385)){
+      Sample("capital currently guarded");return;
+    }
+    earlyE88SafeSail=true;
+    try{Hop(65,"委拉克路斯",new[]{(10840,7400),(9464,7752),(9320,7816),(9304,7832)},maneuver:true,maxTicks:1640);}
+    catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+    finally{earlyE88SafeSail=false;}
+    Sample("capital approach");
+    var enemy=s.Screen.NavalBattle?.Ships.Where(k=>k.Side is 2 or 3).ToArray()??[];
+    Console.WriteLine($"FIVE ESCANTE capital probe t{w.WorldTick}, pos{fleet.PosX}/{fleet.PosY}, underfire{w.UnderFireTownId}, M{w.Towns[65].MilitaryDev}, E29 {s.PlayedEvents.Contains(29)}, foes "+string.Join("|",enemy.Select(k=>$"{k.FleetId}/{k.Durability}/{k.SailorCount}")));
+    if(!Scope()||gold.DiplomaticStates[19]!=2)return;
+    if(args.Contains("--owner-b534-escante-merida")&&s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==66&&enemy.Length==0&&EnemyShare(66,19)==100){
+      uint onset=w.WorldTick;
+      bool Safe66()=>Scope()&&gold.DiplomaticStates[19]==2&&s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==66&&s.Screen.NavalBattle is {} battle&&
+          battle.Ships.Where(k=>k.Side is 2 or 3).Count()==0&&battle.Ships.Any(k=>k.Side==0&&k.MobileSlot==0&&k.Durability>=55&&k.SailorCount>=65)&&w.WorldTick-onset<=1200;
+      Console.WriteLine($"FIVE ESCANTE isolated Merida t{onset}, M{w.Towns[66].MilitaryDev}, safe {Safe66()}, own "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(k=>k.Side==0).Select(k=>$"{k.Durability}/{k.SailorCount}")??[]));
+      if(!Safe66())return;
+      E88SantoSiege(66,19,3900,Safe66);
+      Sample("Merida siege outcome");
+      var st=w.TownStatics[66];
+      if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(66,w.PlayerForceId)<=0||w.Fleets.Any(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==19&&(k.NavigationFlags&1)==0&&Math.Max(Math.Abs(k.PosX-st.SeaEntryX),Math.Abs(k.PosY-st.SeaEntryY))<235))return;
+      if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
+      earlyE88SafeSail=true;
+      try{Hop(66,"美利達",new[]{(10088,7592),(10072,7608)},maneuver:true,atSea:true,maxTicks:440);}
+      catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+      finally{earlyE88SafeSail=false;}
+      Sample("Merida after siege real berth");
+      if(!At(66)||!Scope()||gold.DiplomaticStates[19]!=2)return;
+      var earned=SqueezeEnemyAtPort(66,19,5);
+      Sample($"real Merida market {earned}");
+      return;
+    }
+    if(s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==65&&enemy.Length==0){
+      E88SantoSiege(65,19,3950);
+      Sample("capital siege outcome");
+      if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(65,w.PlayerForceId)<=0)return;
+      if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
+      earlyE88SafeSail=true;
+      try{Hop(65,"委拉克路斯",new[]{(9320,7816),(9304,7832)},maneuver:true,atSea:true,maxTicks:380);}
+      finally{earlyE88SafeSail=false;}
+    }
+    if(!Scope()||!At(65)||gold.DiplomaticStates[19]!=2||EnemyShare(65,w.PlayerForceId)<=0)return;
+    Console.WriteLine($"FIVE ESCANTE capital acquired at t{w.WorldTick}; military {w.Towns[65].MilitaryDev}, share {EnemyShare(65,w.PlayerForceId)}");
+  }
 }
 
 void FiveAfter41Santo()

```
