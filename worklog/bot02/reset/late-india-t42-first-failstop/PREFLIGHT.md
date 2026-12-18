# 晚印度換序｜兩項止損更正，未開局

前件 [e2f15ef3 正常路線預檢](https://github.com/enjoylyingflat2/uw4-algo/blob/e2f15ef38dbd83894eaaefa6df174a9d195d7032/worklog/bot02/reset/late-india-t42-first/PREFLIGHT.md) 因止損位置與對話覆蓋兩項被 HOLD。這是根核准的唯一 build-only 更正，[對前件小 diff](failstop-vs-e2f15ef3.diff) 僅改三行：

1. T42 正常航行**返回後**、下一個候選 `Reach/E116/出港` 之前，必須真到港且 t≤**40,329**（#151 最遲 40,425，扣 E274 的48及原生住宿48）。t=40,330起，不再送該等新增輸入，記 STOP。T38 已存在的同一門值不動。這是**原助手返回後的最早外層檢點**，不是航行途中逐刻硬截止，也不在舊 helper 的逐筆輸入前攔截。
2. 原生 q**1522–1529** 全數列入讀到的異常與逐項記錄，不新增、改寫或攔截任何原助手的答覆。若舊合法助手內已處理這樣的提示，回到外層才據原對話紀錄拒絕，以便不誤標成同條件成功。對話陰陽測覆蓋整段及兩鄰界。

原採用 E113 53,612 起點、f65/8f495a/503003正常 Title、後續所有原生物件、事件、兩筆48、原敘事與助手、#151≤40425 / 真五證 T47≤41040、STOP 和 short-only 結果全部保原。舊 exact 不再適用；[完整 diff](late-india-t42-first.cs.diff) 對原 E113 只改 `CampaignAfricaIndia.cs`。未測候選航行、事件、時限，也未輸出任何完成結果。

[隔離 build-only](build-only.py)雙渲染同源 `644d60f12381ec5c888c6b4baf0c1e250f479ad9e070d33c3a8b12e160870a1d`，DLL `e625b6407dbf0bdfb3bfb830c09e3aefac5f22ea109b725d38f76bb6606e2e93`，0錯0警，55/55純測。要真的運行，先待同樹策略與獨審通過及根明確放行，原 [一局硬180s的入口](https://github.com/enjoylyingflat2/uw4-algo/blob/e2f15ef38dbd83894eaaefa6df174a9d195d7032/worklog/bot02/reset/late-india-t42-first/PREFLIGHT.md#一次遊戲的預檢仍未授權) 僅用本件 exact hash、同 env/GC、新輸出，不錄帶、不重試。