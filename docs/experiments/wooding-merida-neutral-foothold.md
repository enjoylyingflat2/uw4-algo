# 新大陸宣戰前：重砲隊真抵美利達，買 1% 立足點

接續[委拉克路斯中立整備](https://github.com/enjoylyingflat2/uw4-algo/commit/ae120006834bba402d21e1ec71b33ae2f2f8cabb)，同一局。官方 `994131551648c7ef85c079b37fc32eaae5bcdbe6`，執行 `a517ef5534915aca950805b555971e378abab9f0`，僅文檔差異。日誌 SHA256 `97e9ba46d87195afa259b8bba810a0b67dbfce2aea5c3b83b613091af6246ea7`。

t36735 四艘真裝 #5 且雙方仍中立 → t36880 真泊美利達、無新海戰，港有 17% 空股 → t36928 用總督府合法買 1%，#18/#19 關係仍是 0/0。證明可以把第一個立足點搬到開戰前，並非 #198 或消滅任何一方。下一步查其餘必要港的現場可用持份，優先牙買加，而非在委拉克路斯出港硬碰對方艦隊。

同一重跑另外加 `--early-nw-neutral-heavy-merida --early-nw-neutral-heavy-footholds` 和補丁。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -1225,6 +1225,23 @@
                           Do(new SelectShipSlot(-1));Do(new SelectShipyardMenu(5));
                           Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
                           Console.WriteLine($"EARLY NW neutral65 ready t{w.WorldTick}, neutral{Neutral()}, #187 {Have(187)}, {s.Pending.Screen}, ships "+string.Join("|",fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>$"{w.Ships[q].CannonId}/{w.Ships[q].Durability}/{w.Ships[q].Water}/{w.Ships[q].Food}")));
+                          if(args.Contains("--early-nw-neutral-heavy-merida")&&s.Pending.Screen==ScreenId.PierMenu&&Neutral()){
+                            Hop(66,"美利達",new[]{(9320,7816),(9464,7752),(10088,7592),(10072,7608)},maneuver:true,fromPier:true,maxTicks:1550);
+                            Console.WriteLine($"EARLY NW neutral heavy new Merida actual {fleet.CurrentTownId==66&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView} t{w.WorldTick}, neutral{Neutral()}, {s.Pending.Screen}, xyz{fleet.PosX}/{fleet.PosY}, loaded "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(x=>x.Side!=0).Select(x=>$"{x.FleetId}/{w.Fleets[x.FleetId].CommanderPersonId}")??[]));
+                            if(args.Contains("--early-nw-neutral-heavy-footholds")&&fleet.CurrentTownId==66&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&Neutral()){
+                              int buy=100-w.Towns[66].ForceShares.Sum(q=>q.SharePercent);
+                              if(buy>0&&EnemyShare(66,w.PlayerForceId)==0){
+                                Do(new EnterFacility(7));if(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions?.Any(q=>q.Index==0&&q.Enabled)==true){
+                                  Do(new ChooseMenuItem(0));if(s.Pending.Kind==PendingKind.Amount&&s.Pending.Step>0&&s.Pending.MaxAmount>=s.Pending.Step)Do(new CommercialInvest(s.Pending.Step));
+                                  while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+                                }
+                                if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
+                              }
+                              Console.WriteLine($"EARLY NW heavy Merida public own {EnemyShare(66,w.PlayerForceId)}, known free at entry {buy}, t{w.WorldTick}, relations{gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
+                            }
+
+                          }
+
                           return;
                         }
                         if(args.Contains("--early-nw-local19-check")&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0){

```
