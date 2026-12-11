# 伍丁東先同局：亞力山卓 #37 與地中海前置

基底 [三真證重跑](https://github.com/enjoylyingflat2/uw4-algo/commit/7ccfbd0f4a9e0c2b7c35617e0dd0f75127a874e2)，附加 `--owner-pair-africa-med` 與下方補丁。官方 `994131551648c7ef85c079b37fc32eaae5bcdbe6`，執行 `a517ef5534915aca950805b555971e378abab9f0`，差 3 筆僅 CORE_TRIAGE.md；log SHA256 `373a77733f4c4df8fff2da24e4f4995bd0bf8b9c41a3a159f4a6670af8414c4d`。

- t65867 阿爾及爾真 E253；t66981（1395.44天）亞力山卓真 E254/E108、ruin9、#37 加入、#175。#37 也是印度洋後續前置。
- 綠角→拉斯帕馬斯先前未確保逐船食品；抵達總水/糧35/50、疲勞80，實掉110水手。這不是固定路程下限。此分支停在亞力山卓，五艘總188水手；#9 首都22、無宗主（26），不能把伊斯坦堡政治路當可用。先真修招再驗 #182；沒有 #193 或全通關。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -1063,7 +1063,37 @@
                           int seen=-1;
                           for(int k=0;k<150&&s.Pending.Kind==PendingKind.EventDialog;k++){if(s.Screen.FoundItem is {} item)seen=item.ItemId;Need(s.Submit(new AdvanceDialog()).Accepted,"actual third proof discovery dialogue");}
                           Console.WriteLine($"AFRICA paired run actual third t{w.WorldTick}, found {seen}, #194/#196/#197 {Have(194)}/{Have(196)}/{Have(197)}");
-                          Need(seen==194&&Have(194)&&Have(196)&&Have(197),"same world SEA/East Africa three proofs");return;
+                          Need(seen==194&&Have(194)&&Have(196)&&Have(197),"same world SEA/East Africa three proofs");
+                          if(args.Contains("--owner-pair-africa-med")&&s.Pending.Screen==ScreenId.OceanSceneView){
+                 Hop(32,"綠角",new[]{(18136,8856),(18056,8376)},maneuver:true,atSea:true,maxTicks:3000);
+                 Need(fleet.CurrentTownId==32&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"actual Cape Verde from claimed #194");
+                 WestHop(31,"拉斯帕馬斯",new[]{(18056,7824),(17792,7560),(18056,7288),(17792,7024),(18056,6824),(18152,6824)});
+                 WestHop(13,"塞爾維亞",new[]{(19304,5976)});
+                 WestHop(12,"休達",new[]{(19248,6016),(19336,6016),(19384,6040)});
+                 void TryE253(int port){
+                   if(s.PlayedEvents.Contains(253)||fleet.CurrentTownId!=port||(w.Towns[port].FacilityBitmask&(1<<4))==0||s.Pending.Screen!=ScreenId.TownSceneView)return;
+                   Do(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
+                   Console.WriteLine($"AFRICA PAIR MED actual E253 at {port} t{w.WorldTick}: {s.PlayedEvents.Contains(253)}");
+                 }
+                 WestHop(27,"阿爾及爾",new[]{(20328,5896)});TryE253(27);
+                 WestHop(28,"突尼斯",new[]{(20456,5800),(21160,5784),(21144,5880)});TryE253(28);
+                 WestHop(17,"西拉庫薩",new[]{(21320,5848),(21656,5976),(21736,5880),(21704,5880)});
+                 WestHop(20,"克里特",new[]{(22360,6008),(22648,5976),(22808,6056)});
+                 WestHop(25,"亞力山卓",new[]{(22872,6008),(23448,6472)});TryE253(25);
+                 if(!s.PlayedEvents.Contains(253)||s.Pending.Screen!=ScreenId.TownSceneView)return;
+                 Need(fleet.CurrentTownId==25&&(fleet.NavigationFlags&8)==0,"true Alexandria before quiz");
+                 Do(new EnterFacility(9));
+                 foreach(var want in new[]{"三個全都明白","2","8","34"}){
+                   var opt=s.Pending.MenuOptions?.Where(x=>x.Enabled&&x.Text.Normalize(System.Text.NormalizationForm.FormKC).Contains(want,StringComparison.Ordinal)).ToArray();
+                   if(s.Pending.Screen!=ScreenId.EventChoiceMenu||opt?.Length!=1)return;
+                   Do(new ChooseMenuItem(opt[0].Index));
+                 }
+                 if(s.Pending.Screen!=ScreenId.TownSceneView&&s.Pending.Kind==PendingKind.Action)Do(new LeaveFacility());
+                 Console.WriteLine($"AFRICA PAIR MED actual Alexandria t{w.WorldTick} dock{fleet.CurrentTownId}/{fleet.NavigationFlags}, E254/E108 {s.PlayedEvents.Contains(254)}/{s.PlayedEvents.Contains(108)}, ruin9 {w.RuinStates[9]}, #37 {w.Persons[37].ForceId==w.PlayerForceId}, #175 {Have(175)}, 192/194 {Have(192)}/{Have(194)}, need no184 {(!Have(184))}");
+
+                              Console.WriteLine($"AFRICA PAIR MED live #9 C/O/S {w.Forces[9].CapitalTownId}/{w.Forces[9].OverlordForceId}/{w.Forces[9].DiplomaticStates[w.PlayerForceId]}; own "+string.Join("|",fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>$"{w.Ships[q].Durability}/{w.Ships[q].SailorCount}")));
+                          }
+                          return;
                         }
                         bool north=ox.FleetX<18420||ox.FleetY<8945;
                         int hw=(int)Math.Round(Math.Atan2(18408-ox.FleetX,-((north?8896:8975)-ox.FleetY))*128/Math.PI)&255;

```
