# 伍丁：在 Core 037ec12 復跑最快完整路線

在 [uw4-game Core 037ec12](https://github.com/enjoylyingflat2/uw4-game/commit/037ec1291b58cd34bdc516f5c8a6b9fc311e8f46) 的 444 個已核對輸入上，以 .NET 10 雲端重跑既有富錢開局。執行 `checks/core-wooding-live-journey/replay-first-clear.sh <core> --india-hormuz-direct-karachi`，同一局從開場到七張真證、巴斯拉 E113/E114，回到標題並寫入伍丁通關位元。

| 實測關卡 | Tick |
| --- | ---: |
| 波多韋羅 E88 / 合成地圖 E263 | 149,670 |
| 找到真證 #198 | 150,799 |
| 七證，巴斯拉 E113/E114，回到標題 | 180,166 |

48 ticks = 1 天，完整通關 **3,753.46 天**，與上版相同，距 3,650 天還差 **103.46 天**。這是目前可重播的路線，不是理論極限，也不是正常初始資金組。新版 Espinosa 測試是非洲 #12，未增加加勒比 #19 的解除條件；海戰執行碼新增海面捲動，這次完整重播的關卡時間沒有變動。

編譯及重播輸出 SHA-256：`a7f23b79ce184098001a2c1a338b787343d05a634613d9c36cbdae9970b64693`。
