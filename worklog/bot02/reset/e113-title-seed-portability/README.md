# 李華梅 B｜E113 正常標題跨種對照候選（待審、未開局）

**獨審修正版，仍未開局。** 首版差異 `2a9e701e…` 已撤回：曾誤用真收據 27 取代舊提案的 shadow，會把原 q1214 的「是」誤算為「否」，兩個種子均未執行。修正版逐字保留原提案，真收據只負責驗證、是否允許改答「否」及止損。

**只完成純建置。沒有跑 503003，也沒有跑 503005；不新增成績、不採用此分支。** 這是檢查原方法能否移到另一個種子，不是掃種或破千方案。過往 503003 採用實績 53,612 刻只作外部對照。

## 固定改動與止損

1. 實驗入口必須明示 `--seed=503003` 或 `--seed=503005`，逐個正常標題開局；其他值與無引數不碰資料、不進標題程序。沿用唯一 `StartAtTitle→新遊戲→華梅` 路徑，不用存檔、舊帶續接或選單改造。新程式不查看、預測或改動骰態。
2. W26 僅此原始掛點不再看歷史 t46461：真 T47 閒置、已持 #168、同局原生 E112/E263 各一次且已完成鎖定、F16 真退場、五證齊、未持 #4；原有 T84 已知、持股、店開、商業≥500 一件不少。沒有改航線、戰術、銷售或投資。
3. E113 只在原 T47→V20 出港：開第五段先記原生 E113 尚未播放；離港前同一標題世界須原生 E113/E264 各一次且完成鎖定、真持 #178。E113 本來可在較早的普通 T47 碼頭已播；不把最後一次碼頭重訪當首播，不挪任何原碼頭動作。兩 seed 同用 Idle/自動補給、實船 #9/29＋#8/27、#8 頭像 #114，並留配置不變。其餘 W29 原守門逐位元保留。
4. 仍由原本的公開 q105x 正常首輪、真 +48 刻和實付／唯一順序 q1066 累計、同一 q1214 及剩位／足員門判斷，原 CrewAlloc、解僱、滿補至少 16 天、原生第一航行畫面檢查均不改。有疑義或未能證明真早停即中止，不猜提示、不補招救場或切換路線。試驗範圍以外的出港不變。

原採用 stdout 中 #178 n13999167 至末次碼頭檢查 n13999169 只多兩項操作；釘版 E113 有 16 句，不能把這段說成首播。這正是採用同世界實際播放記錄、而非較晚歷史 t/n 或某一次重進碼頭的原因。

## 證據與復原

- [冷啟動交接](https://github.com/enjoylyingflat2/uw4-algo/commit/976c36c166e17dd7a9abaa86d5cb2890cb746764)、[原 E113 純建置收據](https://github.com/enjoylyingflat2/uw4-algo/blob/80599a785d11bd7fd707d24ff61f03a1fd59e9e3/worklog/bot02/reset/t47-e113-receipt/2026-12-19-cloud-build-readiness.md)、[最近真樣例驗收](https://github.com/enjoylyingflat2/uw4-algo/blob/6a53d2c7a0a8dfc9f99e902d6c86bbb244564139/worklog/bot02/reset/cloud-reference-sample-20261219/RECEIPT.md)。
- 原採用 E113 15 檔 SHA `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e`。候選雙渲染 15 檔逐位元相同：`b39147881629684f9caf28880c316849e66bb6c94f08508367bf2f1bcc49ce31`。只改四檔 `Program.cs`、`R2Options.cs`、`CampaignSeaEastEnd.cs`、`TapeSession.cs`。Core f65a9713691fa784f2ab7332ec59044dd190a08a／8f495a4803c97ec0fa1136b9。
- 純建置 2026-12-19 UTC 15:52:01 啟動，SDK 10.0.100；編譯 5.033176 秒、**0 警告、0 錯誤**，**66/66** 純測（43 新開局／事件與場景條件、18 原公開收據回歸、5 原提案控制回歸，不載遊戲組件），總 8.548916 秒。編譯純測抽取採用版原提案並先與候選逐字比對；以控制公開 137＋實募 27、剩 101、需 152、配置 154 驗證原 Yes 可改 No，另測錯把 27 餵作 shadow 必不成立。二進位未執行也未刊。
- [候選差異](seed-portability.diff) SHA256 `dba7a9fb8ed3fdfcd9f1dc8359814da2a8ffbbd33b100f8cdbe0566f914e98ea`；[完整來源清單](sources.sha256)、[建置機器收據](build-report.json) SHA256 `b3bd87f3e047b321877e14f483341e13a9e6e654ebb1af9115e1dc18dbe4ed05`。
- [只建置入口](build-only.py)：`python3 build-only.py EXACT_ADOPTED_E113_SOURCE PINNED_GAME FRESH_ACCEPTANCE_DIR NONEXISTENT_STAGE`。執行後以本頁固定 SHA 比較輸出，不拿已簽樣帶當這個候選的真局證據。

## 日後兩臂須分別核准

先由策略主導與主控共同准 **503003 一局**、硬上限 180 秒、不補跑。由外部 [verify-control.py](verify-control.py) 比對[採用版原生 q／船員／補給十行](https://github.com/enjoylyingflat2/uw4-algo/blob/46947ce06d1b2469d92e618459258cf6970e9115/worklog/bot02/reset/t47-e113-receipt/native-crew-receipts.log)、五證＋#152/#153、E263/E264/E113、真 E54/E56/首個 TitleView，和最終 **53,612t / 14,190,716 操作 / b9ab38fe22b3d513**。這些歷史 t/n／錢／末簽只在執行後的外部控制驗收，沒放進遊戲決策。如果任何一項不同，停止並保留真阻塞。全吻合才可另請同兩方放行 **503005 一局**，同程式、同 180 秒、不可連跑或再試種。
