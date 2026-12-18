# P14 索法拉短探針結果｜未開局：編譯失敗

只執行已核准的 **一次** `5951eeb04dffc561f687e6e64335bba38cadb03e` source/build。雲端，W29 前綴、f65 Core `f65a9713691fa784f2ab7332ec59044dd190a08a`、資料指紋 `8f495a4803c97ec0fa1136b9`、候選目標 seed `503003`。原摘要規格與差異不變。無補跑，無修改來源。

| 階段 | 實測 |
|---|---|
| launcher 開始 UTC | 2026-12-18 03:40:12.932348931 |
| launcher 結束 UTC | 2026-12-18 03:40:18.026688010 |
| 牆鐘 | 5.094339079s；MSBuild elapsed 4.67s |
| build | Exit 1，2 errors、1 warning |
| native start／title seed | 無，沒有進遊戲 |
| 原前綴 T34、部署、船員/裝備/水糧、實付 | 未執行／沒量 |
| P14 對 F12 的具名交戰/可歸屬損失、F12 解散、#21/P26、北返 T32 | 沒量；不是無交戰或不成立 |
| 正式重播與成績 | 無；W29 保留 53,721 刻／D1119+9 |

## 直接阻塞

`CampaignMed.cs(689,43)` 和 `(861,68)`：CS0122，生成 runner 的兩個 F12 分類呼叫使用 `FleetQueries.FleetForceId`；釘版 Core `src/Uw4.Core/Rules/FleetQueries.cs:6` 將類別明確宣告為 `internal static`，外部 Sprint 組件不能呼叫。這是觀測器的編譯缺陷，不是 Core 行為或路線測試結果。另有 `CampaignMed.cs(581,37)` CS8602 warning，非主要停止原因。

## Evidence

兩份 log **只**遮掉雲端環境執行路徑，不改時間、錯誤或訊息；來源 manifest 逐字保留。輸入 launcher SHA256 `52d09c798f3045525886ded9df5aac283969917682fab4634cc758a9f0647c3e`；diff SHA256 `5d82670ecc3d0db335c90eb05f7120d0dc7c00514914df853cf5ab86ad8f0b76`。

| 檔 | 原件 SHA256 | Git 記錄 SHA256 |
|---|---|---|
| build.log | `fc332d3623883cf237fe5cbf36c2f4c0753e3aea2d73cb0e73790a01148fbbe7` | `990584d0a9b0186a3c672c6adae1628513570c5ad76fadb56c7c75b3c7ec642e` |
| launcher.log | `ea6e7be92819c07c9514b8a460df784ebcede7bf59522c3ce40741d26c8d38d5` | `b64e19a6f92784ad52b89ac0c1fcffe8f3dd153691bd9e6318fe943f13e11b4c` |
| sources.sha256 | `c8c35a639518a8c32fcefc7a0b7b2e4504faccf754ca5218f69ff36eb4925a70` | `c8c35a639518a8c32fcefc7a0b7b2e4504faccf754ca5218f69ff36eb4925a70` |
