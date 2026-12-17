# BOT01 X5 / R22：雅加達處理 14% 尾股

**D1222+9，比 X4 快 3 天 23 刻，仍比 BOT02 x2mix 慢 50 刻。不是正式 B。** 本局 1,683,833 操作，遊戲程序 25.98 秒。

唯一策略差異：X4 自泗水回雅加達時，本港為敵首都、我有股且敵剩 3% 以下，僅一座可發計謀的同區外港馬加撒剩 13–14%，且公會酒館俱開，試一次提高原 12% 原地處理門檻到 14%。保留正常停戰與計畫檢核。

- D1022+38 雅加達我97敵3、馬加撒敵14；D1023+38 停戰文書一封在途。D1024、1034、1037、1038、1039 各一封壞話寄馬加撒，D1025 一封寄雅加達。
- D1031+38 仍在交戰、敵股7/18；D1035+38 已和平、首都轉為馬加撒，敵股0/14。D1044、1046、1048、1049 的 +38 刻分別剩12、9、5、0；F16 退出。
- #152 D1135+9、#153 D1214+24。未以局部領先替代最終分數。

```text
[FINISH] tick=58665 rs=50bdc38ef5cfee9c seven=True E54=True E56=True title=True
```

依 [X4 重跑指示](../x4-r21/reproduce.md)；套 X4 後、建置前再套下列差異，其他不變。

```diff
--- a/CampaignSeaEastEnd.cs
+++ b/CampaignSeaEastEnd.cs
@@ -563,7 +563,7 @@
             //   立刻對 F16 寄停戰信切回 rel16=0（凍結 SectionAttackSoutheastAsia，F16 絕對無法反買我方 100% 港！），
             //   和平蓄款 2 個月兼每日免費壞話削弱首都 T50，滿血第二波 20 天直接收光解散！！
             int f16Rounds = 0;
-            bool used21=false;
+            bool used21=false,tried22=false;
             int truceWavesUsed = 0;
             var skipUntil = new Dictionary<int, int>();
             while (ts.World.Forces[16].CapitalTownId != 98 && f16Rounds < 25)
@@ -692,6 +692,10 @@
                 }
                 bool richBlitz = ts.Gold >= 90000;
                 int sailThreshOur = richBlitz ? 12 : 26;
+                if(used21 && ts.CurrentTown==50 && cap16==50 && allReachable && allEnemy.Count==2 && Pct(ts.World,83,16) is 13 or 14 && Pct(ts.World,50,16)<=3 && Pct(ts.World,50,3)>0 && ts.Rules.Town.IsFacilityOpen(50,5) && ts.Rules.Town.IsFacilityOpen(50,4) && ts.Rules.Schemes.PlanTowns(16,50).Contains(83) && !tried22 && totalF16Pct<=24 && SchemeRules.State(ts.World,3,16)==2){
+                    sailThreshOur=14; tried22=true;
+                    LogM($"[R22] T50 tail T83={Pct(ts.World,83,16)}% free={ts.Rules.Schemes.FreePlayerSlot()}");
+                }
                 int sailThreshZero = megaRich ? 25 : 38;
                 bool allTinyDiscovered = allReachable && (
                     (!richBlitz && allEnemy.Count <= 3 && totalF16Pct <= 45)
@@ -847,7 +851,7 @@
                             if (!sentOne) break;
                         }
                         ts.RestAtInn("原地迎壞話徹底解散F16");
-                        if(used21)LogM($"[R21] inn cap={ts.World.Forces[16].CapitalTownId} free={ts.Rules.Schemes.FreePlayerSlot()} {string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}");
+                        if(used21)LogM($"[R21] inn cap={ts.World.Forces[16].CapitalTownId} shares50={Pct(ts.World,50,3)}/{Pct(ts.World,50,16)} shares83={Pct(ts.World,83,3)}/{Pct(ts.World,83,16)} pending={ts.World.SchemeSlots.Count(x=>x.ForceA==3&&x.ForceB==16&&x.Kind==8)} free={ts.Rules.Schemes.FreePlayerSlot()} {string.Join(',', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}");
                     }
                 });
                 CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
```
