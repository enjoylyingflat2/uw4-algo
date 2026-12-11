# Wooding: actual Veracruz capital foothold and 3% floor

Runtime `42d3b840f3c9de567bf6098d437596cac9909a08`; official `1ce5fa7bfc56617c89e32791fdd52a30a3f59792` docs-only delta. Same fresh rich game with five true proofs/#187, #18 truly extinct. Replay SHA256 `7c808c0c68be5474f5b331722cdde188c2e6b6f36af66b09c4daa1035e542033`.

After actual Mérida (and Jamaica) clears, take the actual northern short route towards Veracruz. t126190 **isolated Veracruz harbor** with no opposing hulls, t126823 true surrender (M2714, first 10% player stake), t126917 genuine berth with 280 crew and water642/food650. Five accepted trade actions t126965 through t127157 (day2649.1042) drove hostile 88→3 at active-fleet floor. At that same tick actual #19 holdings **#63:22, #65:3, #67:100, #68:100, #70:100**; Jamaica and Mérida remain zero. Capital still #65, no extinction or #198. The nearby Saint John recapture is real, so don't reuse its previous zero.

Replay with `--owner-b534-after-merida-capital` after the actual Mérida capture. Later ideally clear eastern ports before final rumors on capital floor; verify fleet patrols and ownership.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5968,6 +5968,34 @@
       if(!At(66)||!Scope()||gold.DiplomaticStates[19]!=2)return;
       var earned=SqueezeEnemyAtPort(66,19,5);
       Sample($"real Merida market {earned}");
+      if(args.Contains("--owner-b534-after-merida-capital")&&EnemyShare(66,19)==0&&Scope()&&gold.DiplomaticStates[19]==2){
+        if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+        if(!At(66))return;
+        var st65=w.TownStatics[65];
+        bool ClearApproach()=>!w.Fleets.Any(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==19&&(k.NavigationFlags&1)==0&&Math.Max(Math.Abs(k.PosX-st65.SeaEntryX),Math.Abs(k.PosY-st65.SeaEntryY))<325);
+        if(!ClearApproach())return;
+        earlyE88SafeSail=true;
+        try{Hop(65,"委拉克路斯",new[]{(10088,7592),(9464,7752),(9320,7816),(9304,7832)},maneuver:true,maxTicks:1460);}
+        catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+        finally{earlyE88SafeSail=false;}
+        Sample("capital from true Merida");
+        var vs=s.Screen.NavalBattle;
+        Console.WriteLine($"FIVE ESCANTE isolated capital after Merida t{w.WorldTick}, guard {w.UnderFireTownId}, M{w.Towns[65].MilitaryDev}, actors "+string.Join("|",vs?.Ships.Select(k=>$"{k.Side}:{k.FleetId}/{k.Durability}/{k.SailorCount}")??[]));
+        if(!Scope()||gold.DiplomaticStates[19]!=2)return;
+        if(s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==65&&vs is not null&&!vs.Ships.Any(k=>k.Side is 2 or 3)){
+          E88SantoSiege(65,19,4200);
+          Sample("after Merida capital surrender probe");
+          if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(65,w.PlayerForceId)<=0||!ClearApproach())return;
+          if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
+          earlyE88SafeSail=true;
+          try{Hop(65,"委拉克路斯",new[]{(9320,7816),(9304,7832)},maneuver:true,atSea:true,maxTicks:380);}
+          catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+          finally{earlyE88SafeSail=false;}
+        }
+        Sample("after Merida capital berth check");
+        if(!Scope()||!At(65)||gold.DiplomaticStates[19]!=2||EnemyShare(65,w.PlayerForceId)<=0)return;
+        Console.WriteLine($"FIVE ESCANTE capital real market {SqueezeEnemyAtPort(65,19,5)}, t{w.WorldTick}, remaining "+string.Join("|",w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,19)>0).Select(k=>$"{k}:{EnemyShare(k,19)}")));
+      }
       return;
     }
     if(s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==65&&enemy.Length==0){

```
