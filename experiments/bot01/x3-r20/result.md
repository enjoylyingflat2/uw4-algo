# BOT01 X3 / R20：東非殘股預投，未採用

父本為[獨立重現的 BOT02 x2mix](../x2mix-r19/reproduce.md)，相同 f65、滿值研究、seed 503003，從標題單次跑到結局，不是正式 B。**只改非洲最後幾港的提前計謀，不改開普敦前置投資。**

|檢查點|x2mix|X3|
|---|---|---|
|T36 清完|789+6|789+6|
|T37 清完|810+3，敵 T35:10/T34:6|812+39，只剩 T34:6|
|F12 解散|842+3|827+39|
|#150|860+40|846+31|
|麻六甲|924+26|911+8|
|F16 解散|1053+36|1109+47|
|終局|1221+7|1326+13|

- T36 到 T35 三封均實際受理，一封 48 刻，逐封核計畫槽、在途及敵股。T75 D804+44 對 T34 雖過外圍條件，實際受理 0 封，不多等。T37 清後到解散從 32 天縮為 15 天，含發信與等待。
- D1017+47 再清泗水後只剩 T50:7、T83:10；D1037+47 泗水又被回購；D1062+47 僅剩 T82:5 並遷都；D1079+47 又有三港；D1102+47 都城回 T50；D1109+47 才退。不能把單區節省當成全局加總。
- 2026-12-17 UTC+8 18:01:31.417–18:02:00.204，程序牆鐘 28.79 秒，1,706,047 操作。全局慢 105 天 6 刻。
```text
[FINISH] tick=63661 rs=828e0457886cb30f seven=True E54=True E56=True title=True
```

重現：複製 R19 生成的 src 裡 .cs 和 .csproj 至新資料夾，於新資料夾套下列補丁再建置。G 同上，OUT 為新空目錄。

```sh
dotnet build Sprint.csproj -c Release -p:GameRoot="$G"
R5G=mix BOT02_MODE=x2 BOT02_INN=10 dotnet bin/Release/net10.0/Sprint.dll r2 "$G" "$OUT" --notape
```

```diff
--- a/CampaignAfricaIndia.cs
+++ b/CampaignAfricaIndia.cs
@@ -244,6 +244,20 @@
         foreach (int pId in new[] { 35, 36, 75, 37 })
         {
             if (ts.World.Forces[12].CapitalTownId == 98) break;
+            if ((pId,ts.CurrentTown) is (75,36) or (37,75) && ts.IsInTownIdle()) {
+                int target20=pId==75?35:34;
+                int max20=pId==75?3:2;
+                for(int i20=0;i20<max20;i20++){
+                int left20=Pct(ts.World,target20,12);
+                int inFlight20=ts.World.SchemeSlots.Count(s=>s.ForceA==3&&s.ForceB==12&&s.Kind==8&&s.TargetTownId==target20);
+                int count20=Math.Min(max20,(left20+2)/3)-inFlight20;
+                bool can20=left20>0&&left20<=(pId==75?12:8)&&SchemeRules.State(ts.World,3,12)==2&&Pct(ts.World,ts.CurrentTown,12)==0&&(pId!=37||ts.World.Forces[12].CapitalTownId==34)&&count20>0&&ts.Rules.Schemes.FreePlayerSlot()>=0&&ts.Rules.Deck.CheckPlace(3,19).Ok&&ts.Rules.Town.IsFacilityOpen(ts.CurrentTown,4)&&ts.Rules.Schemes.PlanTowns(12,ts.CurrentTown).Contains(target20);
+                long start20=ts.Tick;
+                int sent20=can20?CampaignCaribbean.SendBadmouthAsHuamei(ts,12,target20,1,"R20 東非殘股預投"):0;
+                LogM($"[R20] T{ts.CurrentTown}→T{target20} {left20}% inFlight={inFlight20} eligible={can20} sent={sent20} ticks={ts.Tick-start20} after={Pct(ts.World,target20,12)}%");
+                if(sent20==0)break;
+                }
+            }
             if (Pct(ts.World, pId, 12) <= 0 && EmptyPct(ts.World, pId) <= 0) continue;
             // 低續航護欄：連遇封鎖絕不在海上耗到斷糧觸發 CrewGoneMenu！剩餘續航 < 22 天立即強制返靠索法拉(T34)補給！
             if (ts.Session.Pending.Screen == ScreenId.OceanSceneView && ts.Rules.Pier.SailableDays() < 22)
```
