# W29 整備時間實帳｜E263 → 第一個原生泗水街道

**僅預檢，未編譯未開局。** 根授權一次量測，待策略席核對本樹後才能在雲端跑，無帶／578秒上限；不改 W28/W32 或跑速度分支。正 W29 seed503003，Core `f65a9713691fa784f2ab7332ec59044dd190a08a`／資料 `8f495a4803c97ec0fa1136b9`，真標題到尾。只有成績 **53721t、rs4e29a44e3b4189e8、14189444 ops、七證/E54/E56/第一次 Title** 完全相同才接受量測。偏差/斷流時不算，不能重開同一局。

## 只看這一窗，不新增指令

- 僅在原本 E263 檢查真過、T47 街道、t46461/n13991548 才開觀測，原掛像寄存、整備、配員、補給與第一次航去 T84 完全照舊。已在原生 T84 街道 t47553/n13994751 才是合格收窗；第一次獵鯊出港不在內。從原 t/n 的海上起點到碼頭只記兩個錨點，不為觀測開窗或另加海步。
- T47 內對原有 `Driver.Execute(op)` 前後取值：實際舵映射後的 action 型別、既有 op.Doing 標籤（不改）、n/t/金、原生 UI 與實際各艦資料；僅輸出船艙/配員等關鍵類型、可見款項／時鐘／選單變動和公開訊息。標記分寄倉/船廠、第一批主招募、補給、離港再招／再配；原應答（包括需員/空位）與每筆公開新回執按原順序記。使用同一次都沒重新操作的 `DialogLog` 新 Seq，不讀本輪 shadow LastRecruited、骰或隱藏狀態，也不使用模型估算替代 native receipt。
- 相同船 ID 的 `RemodelView` 真報價/天數/原與計畫艙、裝甲位元/帆/砲，配對 native q1467／1490 和 t/g 實帳。[FacilityScreens.cs:67–89,480–515](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FacilityScreens.cs#L480-L515) 直接投影 `PrepDays`；[ShipyardRules.cs:499–524, 694–699](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipyardRules.cs#L499-L524) 同一類房／帆可有重覆工期，追加裝甲按位元另加，砲也另加。只有量到多次真付款、同船同分類才算有可能少工期；即使在同一船也不把裝甲與功能房天數當能互相抵消。合併引發的金額、船工與時序未測不宣稱實證。
- [TavernCargoRules.cs:600–620](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TavernCargoRules.cs#L600-L620) 每輪原生1066報本輪「招到幾人」、正常請款和+1日、續募視窗仍有錢及空位才問。 `GameSession.DialogLog` 提供 `DialogLine.Seq/MsgId/ShownText/Answer`（[Conversation.cs:63–69,121–125](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Dialogue/Conversation.cs#L63-L69)）；以初始 roster + 每一次1066、公示是否續募，在原先付48刻後對 `CrewAlloc.Target` 合帳。[FacilityFlows.cs:514–519](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FacilityFlows.cs#L514-L519)、[InputGate.Crew.cs:19–27](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/InputGate.Crew.cs#L19-L27)、[FacilityScreens.cs:619–638](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FacilityScreens.cs#L619-L638) 真 Target、Slot、ShipId、Count／Capacity／ReqCrew，確認前各列和真寫回實員兩處分開記。分開用第一批實配總員、最後真離港總員與每船需求作判據，不把一開始未滿員、後面因分派不足招募、和候選超額招募當同件事；若從未提前充足，直接寫「沒提前達到」。
- 觀測每次最多240組原動作明細（各組另有必要的報價、配員與訊息子行）；超限標 `truncated`，不給缺段結論，原局繼續。局部 observer 只讀、出錯標 `invalid` 後停止細記，原局繼續。原程式輸入、分支、排序、劇情、旗艦／錢／舵／時鐘均不變。這次是實帳，不產生策略介入或分數。驗收另做去 `[PREP29]`／牆鐘後的原日志比對。

## 可重現

只改生成 `TapeSession.cs 8e880098b83733c3a648a58815a8927749295856d381c01615a6bd716df5ffe3`、`CampaignSeaEastEnd.cs c638c42e54bf0b2176d66bbfe27581794a2bf260713c4fb654610a8f0e3c4dcd`。實際唯讀跑前綴與兩次內存渲染，正 W29+csproj SHA `f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db` 對上，其他包括 `SailingEngine.cs` 原樣。 
- [Launcher](prep-audit.py) SHA256 `c24545d78db1b62a631687eb91acad5ad3d51ee15841012702261355c35bd435`；[exact diff](prep-audit.cs.diff) `ab242b83e3f9c1cb760574cedad8874eccaf5cd4e207dabd0a5e6f756deaba1a`。
- 策略席准後才用 `python3 worklog/bot02/reset/prep29/prep-audit.py "$ExactW29" "$PinnedF65Game" "$NewStage"`，stage 必須不存在。無重試。
