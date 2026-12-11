# 同局五真證：卡恩內真把新大陸勢力推到 1,048

承接[布里斯特西渡](https://github.com/enjoylyingflat2/uw4-algo/commit/0257f85f07eda2a9009c4b615329e0be39df3420)。官方 `1b322013fba165046ef2c6954c20135407d36c16`、實跑 `a517ef5534915aca950805b555971e378abab9f0`，差異僅審計文件。日誌 SHA256 `da395c3f5b79b28635a748fa02b0cd5ccefe596ca899c65fc1d50300e0c57de7`。

- 哈瓦那／委拉克路斯現況都無空股；同局和平走聖多明尼加、聖約翰，t94573 真有29%份額；t95320 卡恩內真100%。
- 公開商軍投資和實際月結，t99304 真達1048。雙方仍中立；五證都是真取。未播 E97，未進遺跡，沒有 #187 或 #198。
- 原手動返聖約翰在淺灘停滯、糧歸零，非可用路線。下一跑改由兩個已發現且己方有股份的港口用自動航行，回委拉克路斯驗 E97，再做刀鞘。

附加 `--owner-five-havana-cayenne --veracruz-only` 與補丁。最後的補給停止不是通關。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -1548,6 +1548,31 @@
             if(s.Pending.Screen!=ScreenId.PierMenu||team.Any(q=>q.Durability<50||Math.Min(q.Water,q.Food)<175))return;
             Hop(61,"哈瓦那",new[]{(19352,4296),(16880,5688),(16816,5680),(11560,7160),(11288,7160),(10856,7416)},maneuver:true,fromPier:true,maxTicks:8000,azores:true);
             Console.WriteLine($"FIVE NW Havana landfall {fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView} t{w.WorldTick}, {s.Pending.Screen}, pos {fleet.PosX}/{fleet.PosY}, proofs {new[]{192,193,194,196,197}.All(Have)}, E29/30 {s.PlayedEvents.Contains(29)}/{s.PlayedEvents.Contains(30)}, loaded "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(q=>q.Side!=0).Select(q=>$"{q.FleetId}/{w.Fleets[q.FleetId].CommanderPersonId}")??[]));
+
+            if(args.Contains("--owner-five-havana-cayenne")&&fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0&&w.Towns[71].ForceShares.Sum(j=>j.SharePercent)==0){
+              bool Real(int id)=>fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0;
+              Hop(62,"聖多明尼加",new[]{(10872,7400),(11224,7432),(11800,7736),(11688,7976),(11976,8088),(12280,7992),(12296,7976)},maneuver:true,maxTicks:2000);
+              if(!Real(62)){Console.WriteLine($"FIVE NW Cayenne link stopped at #62, t{w.WorldTick}, {s.Pending.Screen}, {fleet.PosX}/{fleet.PosY}");return;}
+              Hop(63,"聖約翰",new[]{(12296,7992),(12344,8040),(12488,7928),(12648,7912),(12664,7928)},maneuver:true,maxTicks:1300);
+              if(!Real(63)){Console.WriteLine($"FIVE NW Cayenne link stopped at #63, t{w.WorldTick}, {s.Pending.Screen}, {fleet.PosX}/{fleet.PosY}");return;}
+              PeaceNewWorldFive();
+              return;
+            }
+            if(args.Contains("--owner-five-havana-neutral-fund")&&fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0){
+              foreach(int id in new[]{61,62,63,64,65,66,67,68,69,70,71}){
+                 var p=w.Towns[id];int shares=p.ForceShares.Sum(j=>j.SharePercent);
+                 Console.WriteLine($"FIVE NW live port{id}, E/M {p.EconomyDev}/{p.MilitaryDev}, own {EnemyShare(id,w.PlayerForceId)}, free {100-shares}, fac{p.FacilityBitmask}, wars{gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
+              }
+              FundNewWorld(61,12);
+              Hop(65,"委拉克路斯",new[]{(10840,7400),(9464,7752),(9320,7816),(9304,7832)},maneuver:true,maxTicks:2450);
+              bool vera=fleet.CurrentTownId==65&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView;
+              Console.WriteLine($"FIVE NW neutral Vera actual {vera}, t{w.WorldTick}, {s.Pending.Screen}, influence {gold.SeaAreaInfluence[6]}, wars {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}, loaded "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(q=>q.Side!=0).Select(q=>$"{q.FleetId}/{w.Fleets[q.FleetId].CommanderPersonId}")??[]));
+              if(vera&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0){
+                FundNewWorld(65,12);
+                Console.WriteLine($"FIVE NW neutral true Vera1 influence {gold.SeaAreaInfluence[6]} t{w.WorldTick}, E97 {s.PlayedEvents.Contains(97)}, project military {w.Towns[65].MilitaryDev}/{w.Towns[65].MilitaryInvestAccum}");
+              }
+            }
+
           }
 
           return;

```
