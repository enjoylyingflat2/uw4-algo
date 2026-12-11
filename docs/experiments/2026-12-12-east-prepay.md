# 東亞提前投資：快取一證，不等於整局快

Core `1a250461ced88daefe0a8557ff6c244b6bf9fcb3`，官方 `ad30c4836f3b84629275493bf224439c28a5c6e1` 只差審查文件。富錢正常 Core 流程，兩路直至實勝佐伯 t27684 都相同。澳門、泉州先各做商軍投資，讓月結與航程並行，杭州勢力達2,072 當場 E125；真 #197 從 t34181 到 t32812，早1,369 ticks（28.52日）。這不是純月結的單變因：還修了 E125 於杭州打開時，返泉州須沿濕航線並用現時風調帆。

提早路抵聖喬治勢力僅1,000，港口本身不觸發 E189。另加在聖多美的三次軍投並跨月，真 E189 再接到聖喬治 E191 t46907，只剩5.42日提前；非洲地圖 E257 反而晚17.50日（t60293 vs t59453），且隨後被攔戰未取 #194。**不替換目前繼續跑全局的五證主線。**

在獨立工作樹從 `0fa23fb8cb6de0fa61f55d22f4201c3f6c4032b6` 驗證；先 `git apply docs/experiments/patches/2026-12-12-east-prepay.patch`，加聖多美變因才再套 `2026-12-12-east-sao-month.patch`（同目錄）。用 `bash checks/core-wooding-live-journey/replay-first-clear.sh /path/to/uw4-game --india-hormuz-direct-karachi --manila-safe-wind --east-prepay`；加聖多美版本再用 `--sao-month --canary-safe-wind`。前者日誌 SHA-256 `093ce5a39473a3c87714033d745e433eb33749f964019e448d570583e2112b72`，後者 `ca88eecda4c48aa40ca158898f6908a183b654f02db7f16ff57d696546799701`。
