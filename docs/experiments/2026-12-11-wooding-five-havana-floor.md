# Wooding: Havana opening and live remaining capital floor

Root replay SHA256 `42548707898d254d59b6bcdd48b5609f2620eb09413a94f707248a82a52315ef`; executes `8af70637182edd07a910a5ea59325732401331ad`, official `5b729cf3da1f435f8e854c1a73ec7e8ad5d858f0` only changes audit docs. Same fresh rich run and five proofs plus #187; no direct game-state edits after initial cash adjustment.

- Initial exit from Jamaica hit five #23 ships at t112832 before the first voyage step. In separate recorded guarded run, #23 was confirmed actual force19, neutral state0, strategic posture1/26 and departure gap82 at t112832; identical observed prestate does not pin the earlier encounter's cause. One public night, #23 moved and gap260 t112880; actual voyage then completed with no fighting #19. No E29/E30 in successful voyage.
- t113934 at Havana real isolated harbor defense, actual zero opposing hulls. t114930 true surrender leaves 10% stake. t114961 genuine Havana berth, five proofs and #187 intact. Public commerce five times brought enemy capital share from88 to2 t115201 (day2400.02); this is the active-fleet floor, **not extinction**. #19 still neutral. #62/#63 each still has25+ hostile shares after renewed naval pressure.
- Next: repair and prepare the real fleets on this new owned shore, and handle #22/#41 so outer shares do not continuously return before a final rumor clears the capital floor. Do not combine older zeros from visits.

Apply after the verified Jamaica market replay and append `--owner-five-jamaica-havana --owner-five-jamaica-exitguard`.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -7884,6 +7884,60 @@
       Console.WriteLine($"FIVE JAMAICA armed market {SqueezeEnemyAtPort(64,18,3)}");
       Report("Jamaica market");
       Console.WriteLine($"FIVE JAMAICA after market t{w.WorldTick}, shares {Shares(64)}, #19 {gold.DiplomaticStates[19]}, five #187 {ReadyForE88()}");
+      if(!args.Contains("--owner-five-jamaica-havana")||EnemyShare(64,18)!=0||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return;
+      if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+      if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=64||(fleet.NavigationFlags&8)!=0)return;
+      var d61=w.TownStatics[61];
+      bool SafeHav()=> !w.Fleets.Any(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==18&&(k.NavigationFlags&1)==0&&Math.Max(Math.Abs(k.PosX-d61.SeaEntryX),Math.Abs(k.PosY-d61.SeaEntryY))<340);
+      if(args.Contains("--owner-five-jamaica-exitguard")){
+        var j64=w.TownStatics[64];
+        for(int n=0;n<20;n++){
+          var f23=w.Fleets[23];var force=w.Persons[f23.CommanderPersonId].ForceId;
+          var pos=force<w.Forces.Length?w.Forces[force].StrategicPosture.ToArray():[];
+          int gap=Math.Max(Math.Abs(f23.PosX-j64.SeaEntryX),Math.Abs(f23.PosY-j64.SeaEntryY));
+          bool near=w.Fleets.Any(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==18&&(k.NavigationFlags&1)==0&&Math.Max(Math.Abs(k.PosX-j64.SeaEntryX),Math.Abs(k.PosY-j64.SeaEntryY))<225);
+          Console.WriteLine($"FIVE JAMAICA exit check t{w.WorldTick}, #23 @{f23.PosX}/{f23.PosY} nav{f23.NavigationFlags} mode{f23.ActionOrderMode}→{f23.ActionTargetTownId}, force{force}, #19 war {gold.DiplomaticStates[19]}, posture {string.Join("/",pos)}, departure gap{gap}, #18 near{near}, Havana clear{SafeHav()}");
+          if(gold.DiplomaticStates[19]!=0||s.Pending.Screen!=ScreenId.TownSceneView||!ReadyForE88())return;
+          if((gap>=225||(f23.NavigationFlags&1)!=0)&&!near&&SafeHav())break;
+          if(n==19)return;
+          Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+          Do(new SelectInnMenu(0));
+          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+          if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+        }
+      }
+      if(!SafeHav())return;
+      int scan0=s.EventScans.Count;
+      earlyE88SafeSail=true;
+      try{Hop(61,"哈瓦那",new[]{(11464,8040),(11336,8072),(10776,7768),(10536,7544),(10792,7384),(10840,7400),(10856,7416)},maneuver:true,maxTicks:1800);}
+      catch(InvalidOperationException ex) when(ex.Message.Contains("no arrival")){Console.WriteLine(ex.Message);}
+      finally{earlyE88SafeSail=false;}
+      Report("Havana approach");
+      if(s.Pending.Screen==ScreenId.NavalBattleView){
+        var enemy=s.Screen.NavalBattle!.Ships.Where(k=>k.Side is 2 or 3).ToArray();
+        Console.WriteLine($"FIVE HAVANA t{w.WorldTick}, underfire {w.UnderFireTownId}, M{w.Towns[61].MilitaryDev}, war {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}, E29/30 {s.PlayedEvents.Contains(29)}/{s.PlayedEvents.Contains(30)}, enemies "+string.Join("|",enemy.Select(k=>$"{k.FleetId}/{w.Fleets[k.FleetId].CommanderPersonId}:{k.Durability}/{k.SailorCount}"))+"; scan "+string.Join("|",s.EventScans.Skip(scan0).Select(k=>$"{k.Kind}/{k.W2}/{k.W3}"))+"; dialog "+string.Join("|",s.DialogLog.TakeLast(8).Select(k=>k.Text)));
+        if(w.UnderFireTownId!=61||enemy.Length!=0||gold.DiplomaticStates[19]!=0)return;
+        E88SantoSiege(61,18);
+        Report("Havana siege end");
+        if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(61,w.PlayerForceId)<=0||!SafeHav())return;
+        if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
+        earlyE88SafeSail=true;
+        try{Hop(61,"哈瓦那",new[]{(10840,7400),(10856,7416)},maneuver:true,atSea:true,maxTicks:420);}
+        finally{earlyE88SafeSail=false;}
+      }
+      Report("Havana after guarded berth");
+      if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||gold.DiplomaticStates[19]!=0||!ReadyForE88())return;
+      if(EnemyShare(61,w.PlayerForceId)==0&&Total(61)<100){
+        Do(new EnterFacility(7));
+        if(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions?.Any(k=>k.Enabled&&k.Index==0)==true){
+          Do(new ChooseMenuItem(0));if(s.Pending.Kind==PendingKind.Amount)Do(new CommercialInvest(s.Pending.MaxAmount));
+          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+        }
+        if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
+      }
+      Console.WriteLine($"FIVE HAVANA first genuine commerce {SqueezeEnemyAtPort(61,18,5)}");
+      Report("Havana after market");
     }
 }
 

```
