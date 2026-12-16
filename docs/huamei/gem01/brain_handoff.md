# gem01 交接檔（李華梅 A 版 — 新版 Core `release/core-1216`）

最後更新：2026-12-16（**已全面適配新版 Core `release/core-1216` commit `f65a9713`（無帆角死區、修正經驗與升級亂數、LF 簽章），引擎已在新版穩健跑通並於首輪本機測出 `503102 D2,028+22`（`tick=97,366`，已低於 A 版及格線 2,050 天！）與 `503110 D2,216+38`，現正上傳 Colab Pro 8-vCPU 掃描 320 顆新版種子以衝刺極限並正式交件。**）

## 目前最好成績（新版 Core `f65a9713`）

- **遊戲基線**：`release/core-1216` commit `f65a9713691fa784f2ab7332ec59044dd190a08a`（`data_fingerprint=8f495a4803c97ec0fa1136b9`）
- **目前本機最快完賽（尚未大掃描）**：
  - **種子 `503102`**（`--fleet65=1 --f16first=1`）：**`D2,028+22`（`tick=97,366`, `ops=152,404`, `gold=637,622`, `ok=true`）**
    - 分段：`seg1a=D73+33` / `seg1b=D267+43` / `seg2a=D366+23` / `seg2b1=D608+02` / `seg2b2=D812+25` / `seg3=D1048+10`（倫敦組滿編 5×10型 `#65`）/ `seg4=D1638+09`（金 525.6k，受惠於新加東非 F12 收官停戰鎖港省 53 天）/ `seg5=D2028+22`（`F16First` 390 天收官）。
  - **種子 `503110`**（舊版冠軍，新版亂數重洗後未同步雙隊且倫敦僅組 2 艘 `#65`）：**`D2,216+38`（`tick=106,406`, `ops=152,699`, `gold=149,137`, `ok=true`）**。
- **舊版歷史對照（移舊榜）**：`submissions/20261216_A_89029_gem01_r1/`（`e63c7e74`, `503110`, `D1,854+37`, `tick=89,029`）。

## 新版 Core 適配與關鍵改動（已完成並驗證）

1. **`SailingEngine.cs` 徹底移除死區並實作 `LinkedSailAngle` 最短步調帆**：
   - 全線停用 `allowDeadzone`（強制僅使用合法帆角 `0..63, 193..255`），保留 `SailMode.LookaheadSides` 沿岸懲罰 `1.25f`。
   - 新增 `FindBestReachableSailPlan` 與 `TrimSailToBest`：以 Core 真實 `SailingRules.LinkedSailAngle(sa, ±4)` 雙向模擬至多 32 步，利用 127 合法角環的跨 64/192 跳躍特性以最少步數直達最佳合法帆角，並於發送前檢查 `!Sail.SailButtonsLocked`（防半帆主帆滿員鎖鈕拒收）。
   - 全域 `SailToPort` / `SailToVillage` / `SailToSearchItem` 之 `maxDays` 放寬為 `Math.Max(maxDays, Math.Max(55, (int)Math.Ceiling(maxDays * 1.8)))`，杜絕無死區長航段假超時。
2. **新版穩定度與中段加速修復**：
   - `CampaignAfricaIndia.cs`：新增**東非 F12 收官停戰鎖港**（殘港全探且總敵股 `≤24%` 時零等日寄停戰凍結 F12 反買），實測 `503102` 的 `seg4` 直接由 `D1691` 壓至 `D1638`（**-53 天**，終點由 `D2062` 降至 `D2028`）。
   - `CampaignSeaEastEnd.cs`：F16 封鎖改靠安全港改優先挑選敵股 0% 港並附 `maxRetreats: 3` 逐港備援，杜絕在敵港外無限撤退超時。
   - `CampaignCaribbeanPart2.cs`：修正倫敦 `#65` 買船估價含改裝費（10 型 21k、預留 104k 組隊費）並彈性放寬 `floorCash=132k`，以及 `AppointEscortCaptains` 空陣列防呆與 Seg2B2 買船前等稅收保底。
   - `CampaignCaribbean.cs`：F19 戰中救援發停戰信前檢查 `Gold >= 3000`，放寬南美返哈瓦那 `maxDays` 至 55 天。

## 正在做的實驗與停止條件

- **Colab Pro 8-vCPU 新版 `f65a9713` 320 種子大掃描（`503000..503319`）**：
  - 執行檔：`linux-x64` 自含 `Gem01Runner`（以官方乾淨版 `rel1216` `f65a9713` 編譯打包）。
  - 過關線：篩出新版 Core 下穩定 `< 1,900` 天（力拼 `< 1,850` 天）之最強種子。
  - 停止條件：掃完 320 顆（約 25–30 分鐘）後，取 Top 3 種子回本機精調／比較策略參數（`--f16first`、`--f16factor`、`--singleindia` 等），挑出最快單局以官方乾淨版 `rel1216` 錄製完整 `--sign` 簽章帶並做官方無頭重播 0 差異驗收。

## 下一步（依優先序）

1. 啟動並收回 Colab 320 顆新版種子掃描結果（`sweep_rel1216_320.jsonl`），鎖定新版 Top 3 冠軍候選種子。
2. 於本機對 Top 3 種子做短輪策略參數與中段（如 P1-1/P1-2）微調壓縮，確認最快單局。
3. 切回官方乾淨版 `C:\Users\Pinchia\AppData\Local\Temp\claude\s\217605993512\scratchpad\rel1216`（`f65a9713`）產出完整 `--sign` 簽章帶、`Uw4.Bot --replay` 0 差異無頭重播驗收、程式化產出 `a_compliance.csv` / `a_steps.md` / `segments.csv` / `summary.json` / `REPRODUCE.md` / `STRATEGY.md` / `findings.md`。
4. 建置正式交件資料夾 `submissions/20261216_A_<tick>_gem01_r2/`，更新交接檔與 `EXPERIMENTS.md`，推送 `gem01/huamei-a` 後停下待命轉做 B 版。

## 已否決的方法（一句話理由）

- `turnPenalty = 2.5` 激進搶風（新版無死區實測）：503102 由 `D2062` 退步至 `D2516`，503110 於地中海遇海盜掉旗艦，已還原 `4.0`。
- 衝 NW2000 提高 `emRes = 32k`：低現金種子永遠跨不過 `emRes+3000` 門檻在哈瓦那乾睡至 D1519，已還原 `8k`。
- （舊版已否決項照舊：`--ships5=1`、`--peace5a=1`、`--caribonly=1`、東非順赴 T34、略過紅海 `#71`、喀拉蚩 180 袋重投。）

## 待驗清單

- [x] 新版 Core `f65a9713` 帆角無死區適配與 `LinkedSailAngle` 最短步調帆實作。
- [x] 新版 Core 基準種子跑通（`503110 D2216+38`、`503102 D2028+22`）。
- [ ] Colab Pro 8-vCPU 320 種子新版大掃描（進行中）。
- [ ] Top 種子本機策略壓縮與官方乾淨版 `rel1216` 無頭重播 0 差異正式交件（`r2`）。
