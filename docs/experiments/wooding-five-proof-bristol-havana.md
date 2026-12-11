# 伍丁五證東先：布里斯特西渡哈瓦那

[五真證原局](https://github.com/enjoylyingflat2/uw4-algo/commit/98bffe58c5ce4f8492ea765b41c38afe258d47b3) 的直接延續。官方 `b997053530dcf8944bb8fbad6c872a781efe5ce9`，執行 `a517ef5534915aca950805b555971e378abab9f0`，輸入差異僅文檔。驗收日誌：`6da30a1674bed13c70be1e683be8a917fe47e90d178f8bf90088239f94b1340e  pair-five-atlantic.log`。

- t92060 布里斯特實靠，五船耐久35/30/39/25/26；正常修補和調員，t92108 實際耐久70/55/55/55/55、員額60/43/43/43/43，逐船補滿400/200。
- t92624 公開亞速群島村補給。t93945（1957.19天）五艘真泊哈瓦那，從整備完起38.27天，無新海戰、五真證在手，沒有取得新大陸證。
- 下一步先用當前各港持份與月結達 E97，不拼早年落地支線。

附加 `--owner-pair-north-bristol --owner-five-bristol-atlantic` 與補丁。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -1519,6 +1519,40 @@
             if(n%500==0)Console.WriteLine($"north sea search waypoint {idx}: {fx}/{fy} at t{w.WorldTick}");
         }
         Need(Have(192),"North proof claimed");
+        if(args.Contains("--owner-pair-north-bristol")&&Have(193)){
+          Need(new[]{192,193,194,196,197}.All(Have)&&s.Pending.Screen==ScreenId.OceanSceneView,"five true proofs in the same live ocean");
+          Hop(1,"布利斯特",new[]{(19544,4472),(19336,4440),(19464,4312),(19576,4296),(19592,4296),(19608,4296),(19624,4312)},maneuver:true,atSea:true,maxTicks:1600);
+          Need(fleet.CurrentTownId==1&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"actual Bristol after fifth proof");
+          RestoreEnergy();
+          var team=fleet.ShipInstanceIds.Where(j=>j<100).Select(j=>w.Ships[j]).ToArray();
+          var br=w.Towns[1];
+          Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
+          Console.WriteLine($"FIVE NW Bristol real t{w.WorldTick}, city E/M{br.EconomyDev}/{br.MilitaryDev}, fac{br.FacilityBitmask}, existing cargo and supplies "+string.Join("|",team.Select(q=>$"{q.ShipTypeId}/HP{q.Durability}/crew{q.SailorCount}/C{q.CannonId}/W{q.Water}/F{q.Food}/supply{q.RoomTypes.Count(j=>j==9)}")));
+          if(args.Contains("--owner-five-bristol-atlantic")&&s.Pending.Screen==ScreenId.PierMenu&&team.Length==5){
+            Do(new SelectPierMenu(3));
+            if(s.Pending.Screen!=ScreenId.TownSceneView||(br.FacilityBitmask&(1<<2))==0)return;
+            Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+            if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
+            Do(new SelectShipyardMenu(5));
+            if(s.Pending.Screen!=ScreenId.TownSceneView)return;
+            Do(new OpenCrewAlloc());
+            var setup=s.Screen.CrewAlloc;
+            if(setup==null||setup.Rows.Count!=5)return;
+            int[] crossing=new[]{60,43,43,43,43};
+            if(Enumerable.Range(0,5).Any(j=>setup.Rows[j].Capacity<crossing[j]))return;
+            foreach(var step in setup.StepsTo(crossing))Do(step);
+            Do(new ConfirmCrewAlloc());while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
+            if(s.Pending.Screen!=ScreenId.TownSceneView||!team.Select(q=>(int)q.SailorCount).SequenceEqual(crossing))return;
+            Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
+            Console.WriteLine($"FIVE NW Bristol true crossing fit t{w.WorldTick}, screen {s.Pending.Screen} "+string.Join("|",team.Select(q=>$"{q.Durability}/{q.SailorCount}/{q.Water}/{q.Food}")));
+            if(s.Pending.Screen!=ScreenId.PierMenu||team.Any(q=>q.Durability<50||Math.Min(q.Water,q.Food)<175))return;
+            Hop(61,"哈瓦那",new[]{(19352,4296),(16880,5688),(16816,5680),(11560,7160),(11288,7160),(10856,7416)},maneuver:true,fromPier:true,maxTicks:8000,azores:true);
+            Console.WriteLine($"FIVE NW Havana landfall {fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView} t{w.WorldTick}, {s.Pending.Screen}, pos {fleet.PosX}/{fleet.PosY}, proofs {new[]{192,193,194,196,197}.All(Have)}, E29/30 {s.PlayedEvents.Contains(29)}/{s.PlayedEvents.Contains(30)}, loaded "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(q=>q.Side!=0).Select(q=>$"{q.FleetId}/{w.Fleets[q.FleetId].CommanderPersonId}")??[]));
+          }
+
+          return;
+        }
+
         if(earlyNorth){
           Console.WriteLine($"WEST FIRST actual #192 t{w.WorldTick}, retains no early #184/194/196/197 {new[]{184,194,196,197}.All(id=>!Have(id))}");
           if(!args.Contains("--west-first-return-africa")&&!args.Contains("--north-direct-early-nw"))return;

```
