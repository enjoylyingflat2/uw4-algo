# T65 雙僚船前置｜封存，NO-GO

**不發車；不改程式、不再編譯。** [原預檢、差異、編譯與純測](https://github.com/enjoylyingflat2/uw4-algo/blob/6ccb7aa63caec3421b2b5a09e412f771a0d4b549/worklog/bot02/reset/t65-two-escorts/PREFLIGHT.md) 原樣保留。它曾通過隔離編譯和純守門測試 14/14，但**本方沒有開局，也沒有在 T65 真買船、付費、試跑或測到收益**。不能把下面由原碼證實的停止點說成遊戲實跑或實花款。

## 兩個已證的必停點

1. **第一艘普通船買了就會被誤判。** 標準 3 型規格在索引 2、18、25–30 的空艙用 23；[f65 造船結算](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipyardRules.cs#L341-L347) 造實體時正規化為 24。凍結版 `VeracruzEscortProbe.cs:231–235` 直接比較原規格與原生船艙，會在 q257 付費、命名後錯停；不是遊戲無法買船。這一步從未執行。
2. **就算修第一點，第一次改造仍會停。** [f65 q1467 真收費與 q1490 原生『等兩天』](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipyardRules.cs#L575-L601) 後，[原生推日要求先逐句確認](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Time/PendingEventDispatcher.cs#L22-L28)；凍結版 `Flush()` 不按 EventDialog，卻立刻要求已過 96 刻、回到選船，會錯停在可能已付但尚未自然推日的狀態。另有獨立的**條件性**錯判：圖面 [RemodelView 成本](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FacilityScreens.cs#L483-L488) 只計市價；[真收費前才套木工折扣 q1485](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipyardRules.cs#L678-L698)。有木工折扣時，直接硬比 q1467 與面板也不成立，並非已驗該局真有折扣。

## 不延伸的理由

現成呼叫沒有能覆蓋這幾段且**在第一個意外輸入之前**停止的小範圍原生接法：

- 航行助手在主循環先進原 `ClearDialogs`，會接手事件對話、推相機刻、處理 q1523 援戰／他國提案；另有海上援戰或叛亂分支。凍結版僅在真正戰鬥畫面前加防撤退，不能保證先於這些輸入停止。
- 原住宿助手在住宿分支對任意 Yes/No 答「是」，而已證的普通一夜只能是原生 q1387 Yes ＋ q1388 原生繼續；T61 原 94 人同一池配完後也仍有「任意 Yes/No＝承認遣散」的助手路徑，不能把它當成真 DockSwap 回到確認。
- T61 終點用的原 `DepartManual` 在被拒出港時會先離開碼頭、進入救援招募再重試；事後才檢查首 Ocean 已太晚。T61 還需在保有相同四艘 ID（含停泊的鷲艦）時分別核水與糧總量前後，而非只核 94 或在抵港時有糧。

要同時保留合法原路與前置停止，須新加候選專屬的全面送指令 veto 及跨數段白名單，或擴寫數條助手；這不是現有的小修，不在本案擴張。本案也不改成只測半程。保持 [本方最快 53,612 刻研究實跑](https://github.com/enjoylyingflat2/uw4-algo/blob/46947ce06d1b2469d92e618459258cf6970e9115/worklog/bot02/reset/t47-e113-receipt/RESULT.md)，沒有新的可比較局或官驗聲明。
