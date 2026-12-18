# W29 晚麻六甲 E113｜收據止募驗收候選

> **更新：新答 q1214「否」後直接查原生配員，禁止先呼叫舊 ClearDialogs。** 唯一 gameplay source 備註：與 [72517ad](https://github.com/enjoylyingflat2/uw4-algo/tree/72517ad6177a27a9fcdecdd9bc7665c9c8e8c5ad/worklog/bot02/reset/t47-e113-receipt) 的已渲染 C# 逐字相比，只將這個答覆後的 `ClearDialogs();` 換成 `if (!applied) ClearDialogs();`。舊分支及其常規對白、其他流程仍照舊；新否後不允許替異常狀態自動回答、推事件或推時間。釘 f65 `TavernCargoRules.cs:614–620 → FacilityFlows.cs:514–519 → FlowContext.cs:143–152` 直接到原生 CrewAlloc，不需要先清理畫面；不成就停。重新隔離編譯與獨立公開測試過，**未啟動任何遊戲**。

**驗收範圍只有可重現來源、隔離編譯與公開字串單元測試；沒有啟動遊戲，也沒有新成績。** 等策略與獨立審閱此同一樹，再由根另行放行。現有 W29 53,721t／D1119+9 研究完賽不變。

- 根據 [策略預檢  ebcea198](https://github.com/enjoylyingflat2/uw4-algo/blob/ebcea1985f5cd55962e2fe0a3ddab740d9f49c74/worklog/bot02/reset/r3/w29-e113-receipt-preflight.md)：原 t48637/n13999169 E113 → t48829 航規印，此 192t 是同一窗口總量，不是量得募四回，更不是節省上限實測。僅允許 W29 真 E113、E264、#178、seed 503003、T47/t48637/n13999169、真街道、原 #9/29型＋#8/27型及物理 #8 上的大鷲。
- [精確差異](t47-e113-receipt.cs.diff) 改 **CampaignSeaEastEnd.cs** 一處給唯一原離港呼叫的可選旗，以及 **TapeSession.cs** 原修理／招募／配員／補給流程加有限守門；其他平面 C#／csproj（包括 SailingEngine、R2Options）、Core 與遊戲資料逐字保留。原 q947 照樣答是，欄位原標籤不是時間證據，實驗日誌將原始報價、前後金／淨額、耐久、t/n 記全。原先同樣會進酒館及續募，不觸發原募員就不介入。所有其他呼叫仍預設舊法。
- 對同一輪的原真報價核差額、恰 48t、新記錄順序（本題已真答是、喊人、1069、唯一同一新 Seq 的 1066；只擷取原生 ShownText）。固定只接受有正整數、真的 q1214「還剩餘…人的房間。再募集嗎？」且本輪累計完整並和船容量／初始員／剩床對帳。q1214 是 f65 `InputGate.cs:214–224` 的 YesNoDialog，並鎖 World.CurrentFacilityId=4。任何其他 q、內文、增員/餘床/費/時鐘或不確定情況都不改原答。「原流程會說是」且真總員 ≥ max(原需員+12, 原兩槽目標總和) 才答一次否；未替新判斷讀 LastRecruited、隱藏亂數或人物盲狀態。兩槽目標是舊流程原公式，無硬填 128/9、144/10 等他隊值。
- 改了該答後檢查原生 CrewAlloc 屏及真 Target／初始／船位／容量／需要、零增費/時間、照原分配、必要時僅一個原生 q77–82 正常解僱確認，按原途徑滿補並核足16天、只在真原 Menu 的 Pier/Depart 接下去，保住艦體、原裝鷲／甲／帆／砲／崗和原兩船各員額；不因測試追加吸收變因、補募或拒港救場。保留後續路線、故事、航法、季風守門。任一後置不符就停，不假稱未施用或補試。
- 對照仍以 V20 #185/#152/#153、七證／E54／E56／首Title、最終 ticks、ops、末簽與全局輸出為準；沒有啟動程序就無法證實我方實際 q947 日數、消費、q1066 與續募欄位/兩艦實員、配員、成功出港或全局速度。這一樹不含任何自動遊戲啟動或重試。

## 真機驗收證據

- UTC 2026-12-18 07:12:57.505845 → 07:13:05.994621，總 8.488802s；Sprint Release build 子程序 4.849573s、.NET SDK 10.0.100，**0 錯誤、0 警告**。之前驗收包中的 f65 `f65a9713691fa784f2ab7332ec59044dd190a08a`（tracked source 無改動）、data `8f495a4803c97ec0fa1136b9`、5 fixtures、6651/6651 的既有證據被核對，沒重跑樣例。
- [build-only 入口](build-only.py) 僅把原平面樹釘值 `f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db` 渲染兩次並逐值驗 SHA，出 `CampaignSeaEastEnd.cs=22f2bea5764cbd00278374b102a38596fa4388880ef3ee68cdc53e98ceef7e17`、`TapeSession.cs=2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047`。整體新 manifest `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e`。產物 `Sprint.dll 41fc59b562f2249d4381435857bf8f5933b69354ed7bc3797aef58ce93e28500` **沒有執行**。
- 純助函式測試 **18/18**：直接從已渲染 TapeSession 擷取相同實作，另編純 .NET 的無遊戲引用小程式。核 f65 的全形/半形公開訊息、首輪費、48t 與金帳，以及 q947、q1206、另一種剩床問、收據重複/序列不明、餘床不對、配置或總需門不足與舊答本來否。測試的數字是釘本文法及判斷用樣本，並非 W29 本方真招募紀錄。
- 重現編譯／純單測：`python3 build-only.py EXACT_W29_SOURCE PINNED_GAME NONEXISTENT_NEW_STAGE`（本機 SDK 10，f65 的之前驗收檔就位）。輸出 `sources.sha256` 及 `build-report.json`；新 stage 不可已存在。**沒有普通遊戲入口運行**。只有另行批准且重核同一 build 後才可在新隔離 outdir 使用原標題 GameRoot/r2 seed 503003 無帶，最多一局／硬 180s。

| 來源或記錄 | 原件 SHA256 | Git 記錄 SHA256 |
|---|---|---|
| t47-e113-receipt.cs.diff | `2b22ec0c2dce3480b409aad08dffbb5166891d8119e43f076dde04d8a34736e3` | `2b22ec0c2dce3480b409aad08dffbb5166891d8119e43f076dde04d8a34736e3` |
| build-only.py | `236ec7c183518365aa8fd33535bdaa26df197edf7d862428b4a84e4c836e50dd` | `236ec7c183518365aa8fd33535bdaa26df197edf7d862428b4a84e4c836e50dd` |
| sources.sha256 | `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e` | `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e` |
| build-report.json | `7cbbafb0ccf13c3947153a05aef5a64068a9927085c438dd8c47f43e00b038f2` | `d28f109915e3755030395a9d20f9bb9bbbc52a14c6922137e03c82dae84f0225` |
| compiler-and-unit.log | `5aeff903b9e319de129d3f0c67364706093a2a5cc77faaa4fc4bc1e152847572` | `50a1e3e9dca1bc01aa5bc4854bf3bed9d98a8114c1e06ea6996db570ba120127` |
| public-receipt-tests.cs.txt | `2051cc68c6ae642b2ad0e176eff4903948193fa6f72b7aa73e6878b302438ad3` | `2051cc68c6ae642b2ad0e176eff4903948193fa6f72b7aa73e6878b302438ad3` |

編譯和單元測試 transcript 僅遮私人工作目錄，保留完整呈現；個別原始 transcript SHA 見機器 report。
