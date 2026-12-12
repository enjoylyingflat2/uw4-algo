# 伍丁正常資金：第 156.40 天先招查理

同一個 170,000 正常開局，未使用注資或續局。執行 Core `1a250461`；與當時官方 `15cee38c` 的差異只在稽核文件。

- 阿鎮 #80 → 麻六甲 #47：沿既有開局，t5816 入港，107,642 金。只買 1%（1,469），不先跑錫蘭貿易環。
- 麻六甲 → 嘉定 #81：t7459 靠港，遺跡 #24 已發現，127,913 金。沿途含一次實際結算 +21,772；不是貿易收益。加買 1%（193）後進交易設施，E239 招募 #21，並把查理排進測量室。
- t7507（156.40 天）餘 127,720；56 水手、11 物資艙、無貨艙，水糧 374/329、疲勞 24，東南亞勢力 196。E154 未觸發，#196 未取得。
- 舊路 t8974 才招查理，餘 73,156、東南亞勢力 395，已改五貨艙、六物資艙。本線提早 30.56 天且多 54,564 金，但沒買舊路那批持股，不代表同等配置或已證明整局更快。

## 重播

以[正常首證來源](2026-12-12-wooding-normal-first196.md) SHA-256 `66bce7f2f49385ec12925824c8b6fde064a85a30329e6243cd224daa1f7f3a36` 套[早招查理補丁](patches/2026-12-12-normal-early-charlie.patch)。沿正常首證旗標、`GOA=10 JAK=0 PAL=2`，移除 `--cash-rich --hangzhou-finance --continue-china`，加入 `--early-charlie`。本補丁只供此分支重播，未改富錢主程式。程式 SHA-256 `7d98849429f55e37d7111a035c5ec2a1cd560185caa05d4b8d9fd11246a5f6f0`；日誌 `960c90ac853dcf6adaca246c07e8698d73f50ccbcc955ff9a403e8609f253b59`。

參照另一條手寫規則 Bot 的[s78 正常資金紀錄](https://github.com/enjoylyingflat2/uw4-ppo/tree/78c5fb44136b9c68fce653f39a787b04048072df/docs/claude_line/record_runs/normal_s78_3634)：錢主要在印度洋前段三角交易累積，麻六甲勢力很低也可先去嘉定；早招查理不取代後續勢力門檻。原 Bot 在 E114 開始時停下，[Core 稽核補完了 58 次普通對話](https://github.com/enjoylyingflat2/uw4-game/blob/15cee38c58797579e83c620f93fbe5ec2d3c93c9/docs/reviews/core-audit/seed78-ending-gate.md)，同為 3,634 天且有清除紀錄。那不是本線通關。
