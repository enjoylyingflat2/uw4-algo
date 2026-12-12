# bot01 A 操作表草稿

從倉庫根目錄用 Python 3 執行（也接受 .jsonl.gz）：

```sh
python3 tools/bot01-a-steps/steps.py run.tape.jsonl > a_steps.md
```

從正式帶頭 fs0 及每步之後的 fs 取前後畫面，用 phase 分段。相同航向、相同其他操船條件且連續的 SailStep 合併，經過刻數用 tick 差，不能換算成真人秒數。遇 SelectAutoSailTarget 或非 null 的 SailStep.FramePhase（包括 0）立即停止並報步號。看不到畫面文字時以畫面名或序號提示；doing 與 phase 是錄製者提供的文字，需人工校對。官方示範帶角色與地名文字有誤，且同目的點店主 3,000 次，僅供格式測試。

不重播、不檢核全部規則、不產生成績或 a_compliance.csv。建議正式產帶器另外記錄每次主動嘗試的 `action, purpose_id, purpose, start_op, settle_op, tick_before, tick_after, consumed_rng, had_effect, outcome`。purpose_id 用受控的結果鍵（如 E105_SHARK），不依 goal 推測。結算包含確認、問答和關對話；只在整次嘗試未過刻時計次，失敗或取消但耗骰或有效果也算；必要的翻頁、關對話、鏡頭本身不另算。全局按 action、purpose_id 累計，每組以 start_op 列出發起步號，不因換港或隔日重置。

## 零刻動作彙整（另用 compliance.py）

```sh
python3 tools/bot01-a-steps/compliance.py run.tape.jsonl purposes.jsonl > a_compliance.csv
```

第二個檔案必須由同一局產帶器同步產生，按發起步號遞增，一行一個完整嘗試。以下只示範欄位，非實績：

```json
{"action":"ADVANCE_RNG_CHAT","purpose_id":"E105_SHARK","purpose":"觸發鯊魚","start_op":107,"settle_op":108,"consumed_rng":true,"had_effect":false}
```

- 以上七欄必填。可另附 `tick_before`、`tick_after`（有附會核對）和 `outcome`。產帶器負責固定分類：同結果的不同推骰閒聊共用 action，真正請酒與閒聊分開；勿按地點、日期、字卡或人名拆分。purpose 只取首個計入的文字作說明。
- 由第 start_op−1 步至 settle_op 步的錄帶刻數決定；例：按住 HoldControls、航行、放開，整段過一刻就不計，勿把按下與放開各報一次。僅同刻且耗骰或有效果者計入，取消也不例外。
- 結束碼 0 只代表所報各組未超限；1 仍輸出完整 CSV 並報超限群及第 21 次步號；2 為缺資料、格式或禁用輸入錯誤。缺檔或空檔不會推測。工具無從證明產帶器沒漏記、分類正確或其餘 A 規則成立。
