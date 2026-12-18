# R99｜離場守門：6.2 Astra 原始碼查核

[R99 實測](./RESULT.md)只證明首筆 +1、扣 255 金、同刻，以及離開後的合併條件沒有全部成立。沒有記錄離場後亂數／畫面／勢力，不把推論當實測。

普通 LeaveFacility 執行 [FlowContext 的 EnterTown gate](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FlowContext.cs#L80)。[事件條件按順序評估](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Events/EventEngine.Trigger.cs#L108)；[華梅同組唯一亂數項 E65](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json) 可消耗一次 rand(1000) 而不播放劇情。現有 R94 的共同出口對照是 t6542、n12634230→31，rng 3478432042→177589061（一次轉移），錢／刻及事件未變。該例是廣場，不是大阪酒館。

先用既有短局正常操作取一次離場前後的畫面、刻、錢、勢力、事件與亂數；若能從大阪原生狀態採一次再查大阪，不能擅放寬檢查，也不為補記錄重跑整局。此項目驗證實際運算量而非遊戲天數。
