# Wooding: real Trujillo capture, with rival recaptures tracked

Actual Core `42d3b840f3c9de567bf6098d437596cac9909a08`, official `727e2f6e90034df516c93b066b9306f922b6e06d` only docs and unit tests difference. Same rich single game, five and #187, #18 gone. Log SHA256 `9827959761ad6c358b56f44393ba6b9b730d7e94d472d78be6e7f223fdbb985f`.

From true Veracruz at 3% floor, repaired then true Mérida t127409; charted southern corridor to isolated Trujillo #70 encounter t127628, no loaded enemy vessels. Actual t127828 local surrender, player10; genuine berth t127931 with crew255 W924/F911; five market transactions down to #19 zero in that port t128171 (day2670.2292). Simultaneous #19 holdings **62:10, 63:22, 64:10, 65:3, 67:100, 68:100**, follow-up needed. The rebound is not a contradiction of earlier observations and cannot be ignored for #19 dissolution.

Add `--owner-b534-escante-trujillo` after the confirmed Veracruz route.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5995,6 +5995,7 @@
         Sample("after Merida capital berth check");
         if(!Scope()||!At(65)||gold.DiplomaticStates[19]!=2||EnemyShare(65,w.PlayerForceId)<=0)return;
         Console.WriteLine($"FIVE ESCANTE capital real market {SqueezeEnemyAtPort(65,19,5)}, t{w.WorldTick}, remaining "+string.Join("|",w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,19)>0).Select(k=>$"{k}:{EnemyShare(k,19)}")));
+        if(args.Contains("--owner-b534-escante-trujillo"))FiveEscanteTrujillo();
       }
       return;
     }
@@ -6012,6 +6013,45 @@
   }
 }
 
+void FiveEscanteTrujillo()
+{
+    bool Scope()=>ReadyForE88()&&gold.DiplomaticStates[19]==2&&w.Forces[18].CapitalTownId==98;
+    bool At(int p)=>fleet.CurrentTownId==p&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView;
+    bool Clear(int p,int limit){var t=w.TownStatics[p];return !w.Fleets.Any(k=>k.CommanderPersonId<w.Persons.Length&&w.Persons[k.CommanderPersonId].ForceId==19&&(k.NavigationFlags&1)==0&&Math.Max(Math.Abs(k.PosX-t.SeaEntryX),Math.Abs(k.PosY-t.SeaEntryY))<limit);}
+    void Read(string a)=>Console.WriteLine($"FIVE TRUJILLO {a} t{w.WorldTick}, state {s.Pending.Screen}, actual {fleet.CurrentTownId}/{fleet.NavigationFlags}, xy {fleet.PosX}/{fleet.PosY}, M{w.Towns[70].MilitaryDev} W/F {s.Screen.Ocean?.Water}/{s.Screen.Ocean?.Food} underfire{w.UnderFireTownId}, holdings "+string.Join("|",w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,19)>0).Select(k=>$"{k}:{EnemyShare(k,19)}"))+"; ships "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(k=>k.Side is 2 or 3).Select(k=>$"{k.FleetId}/{k.Durability}/{k.SailorCount}")??[]));
+    if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+    if(!Scope()||!At(65)||EnemyShare(65,w.PlayerForceId)<90||EnemyShare(66,w.PlayerForceId)<=0||!Clear(66,330))return;
+    Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+    if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
+    if(!At(65))return;
+    void HopS(int id,string name,(int,int)[] pts,bool sea=false,int budget=1500){
+      earlyE88SafeSail=true;
+      try{Hop(id,name,pts,maneuver:true,atSea:sea,maxTicks:budget);}
+      catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+      finally{earlyE88SafeSail=false;}
+    }
+    HopS(66,"美利達",new[]{(9320,7816),(9464,7752),(10104,7528),(10088,7592),(10072,7608)});
+    Read("return Merida");
+    if(!Scope()||!At(66)||!Clear(70,330))return;
+    HopS(70,"特盧希優",new[]{(10088,7592),(10170,7549),(10250,7506),(10520,7640),(10504,8000),(10488,8200),(10472,8216)});
+    Read("first approach");
+    if(!Scope())return;
+    if(s.Pending.Screen==ScreenId.NavalBattleView&&w.UnderFireTownId==70&&s.Screen.NavalBattle is {} b&&!b.Ships.Any(k=>k.Side is 2 or 3)){
+      uint t=w.WorldTick;
+      bool Fight()=>Scope()&&w.UnderFireTownId==70&&s.Screen.NavalBattle is {} bb&&!bb.Ships.Any(k=>k.Side is 2 or 3)&&bb.Ships.Any(k=>k.Side==0&&k.MobileSlot==0&&k.Durability>=56&&k.SailorCount>=66)&&w.WorldTick-t<1200;
+      if(!Fight())return;
+      E88SantoSiege(70,19,3750,Fight);
+      Read("siege result");
+      if(s.Pending.Screen!=ScreenId.OceanSceneView||EnemyShare(70,w.PlayerForceId)<=0||!Clear(70,230))return;
+      if(s.Screen.Ocean?.Anchored==true)Do(new ToggleAnchor(false));
+      HopS(70,"特盧希優",new[]{(10488,8200),(10472,8216)},true,400);
+    }
+    Read("real berth check");
+    if(!Scope()||!At(70)||EnemyShare(70,w.PlayerForceId)<=0)return;
+    var r=SqueezeEnemyAtPort(70,19,5);
+    Read($"market {r}");
+}
+
 void FiveAfter41Santo()
 {
     bool Scope()=>ReadyForE88()&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&(w.Fleets[41].NavigationFlags&1)!=0;
```
