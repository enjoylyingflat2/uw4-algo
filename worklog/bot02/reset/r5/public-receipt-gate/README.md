# 華梅 B｜T71 → T65 → T61 原生公開收據守門

這是 **離線公開收據檢查器**：給它已觀察、已正規化的公開畫面／普通操作收據，回傳第一個 `STOP` 或一對可交給 [證據排程器](../proof-order/) 的同局相鄰邊。它**不開遊戲、不發操作、不重評路線、不出通關／片尾判決**。本資料夾不接現有 runner。

```sh
node receipt-gate.cjs fixture.json
node receipt-gate.cjs observed-empty.json
node receipt-gate.test.cjs
```

- `fixture.json` 是 **合成** 邊界例：T71 t10000 → T65 E127 t12600 → T61 t13850，真直接附庸的**語義**、提早發生 E298，帳面3850刻。只回 `FIXTURE_ONLY`，`continuation:null`，不是遊戲實測或已達3915。
- `observed-empty.json` 刻意不補來源。可查的 [另局 t10080→t10985 靠港](https://github.com/enjoylyingflat2/uw4-algo/blob/ed5e6479d3334bc7ba2ec553bc750e782e445287/experiments/bot01/w21-early-seoul-flag19/2026-12-19-cayenne-veracruz-berth.md) 是905刻，沒完整公開同局標題至現場的捕獲及可比的 T71 入場（#149／船況／敵態），也沒 T65 真總督府 E127/#172 和新鮮 T61 查理／公會／勢力等收據。真模式輸出第一個 `STOP MISSING_PINNED_NORMAL_RUN`，不連接後段、不挪用別局。沒有觀察到的公開收據正例。
- Node 24 CLI 的真 stdin 測過兩個檔案，另 **47 個斷言**覆蓋具名解散／直接附庸、錯港／設施、只放事件旗、缺任一物／人、新局 epoch、過期庫存、晚到收據等。正例是合成收據強度測試，不是遊戲合格。

## 公開憑據契約

1. `observed` 模式要求每一列及重要子證據指向非漂移的 GitHub blob 原件行（40 位完整提交 + 行號），同一原生標題 run reference、epoch、遊戲刻 t、公開行動序 op；`title` 的欄位是「真新遊戲行動及顯示人物」的正規化，不是一句遊戲現成台詞。重新開局／載入不得沿用 epoch。此程式**不抓 URL、不拿 url 猜圖**，輸入者須從實際截圖／公開行動紀錄人工釘場景和可見值。數字 op 是捕獲順序，不是從隱藏記憶體取。跨操作失效時不從舊快照補齊。
2. T71 正常街道需可見 #149、先有倫敦真借出原句、本次完整持有物未出現萊姆且沒有已證歸還，及同態可見船況／F19。T65 用**真總督府**（設施7）的 [原生首尾台詞](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_texts_3.json#L2072-L2078) 和同局正常回場定位 E127，不能只填旗。F19 可在公開畫面見具名「埃斯康特軍解散了。」（[通知格式](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/messages.json#L365-L367)），或玩家是李家且該具名航線圖勢力卡顯示[勢力下](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/Batch2ScreenBuilder.cs#L633-L681)。不能拿普通、同盟、戰勝、股為0或缺失勢力列冒充。資源 #172 需 T65 公開持有物確見，允許是 E127 之前已持有。
3. T61 真公會（設施5）的 [E298 首尾台詞](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_texts_3.json#L5279-L5293) 加同局正常回場；可在 E127 前。最後額外要求同一 T61 正常街道邊界的**現況**：#149、#172 都還持有，查理在同伴清單，玩家「新大陸」區域勢力≥2000，以及可比補給和船況。主證點需同一 t、其子證據 op 均在有來源的連續「唯讀選單」操作窗內；同一刻若移貨、買貨、改裝、改編而改變狀態，原窗不能使用，必須重新取得最新公開畫面。僅憑同一刻數也不算新鮮。
4. `public-fleet-summary`、`public-f19-summary` 是人工從普通可見畫面的彙整標籤，**不是**猜一個 UI 控制碼或硬說可一鍵看到的畫面。比較值也須另有原件。若無法確認特定場景的普通退場、全清單、船況或同一個公開選單窗，保留缺證，不看隱藏 World／亂數、不自動打開任何介面。真可延伸時才讀回相鄰 `T71_ready→E127`、`E127→T61_ready`；全路線評估仍由獨立排程器管理。
