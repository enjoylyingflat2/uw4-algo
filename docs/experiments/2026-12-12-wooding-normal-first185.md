# 伍丁正常資金：真 #185，第228.85天

官方 Core `ad30c4836f3b84629275493bf224439c28a5c6e1` 與執行 `1a250461ced88daefe0a8557ff6c244b6bf9fcb3` 只差審查文件。E37 t0 真170,000金，無注資、無跨存檔。原路 t8067 雅加達僅41,813；買29%後餘153，填剩餘22%尚差30,647，不能照富錢買法。

**保留劇情、減少現金支出：** 哥亞20/20/10取代20/20/16，卡利亥特不變，E100 t1731 勢力1,003、真#184 t4959、麻六甲 t5816。哥亞再少一份額的獨立對照僅998，未觸發 E100。雅加達不買、巴鄰旁（#51）買2%；先取已測的低價港，補馬納多與汶萊100%。t10666 汶萊真 E163、區勢力1,000；t10985 麻六甲真 E94/E169 #185，現金19,834、56人、水糧518/517。比富錢局同一 #185 里程碑晚379刻、7.90天。沒有交易或等待刷收益。

**下一門檻未完成：** 原腳本再當成富錢路做麻六甲多筆軍投，t11033 報價不成立。此正常局已有 #167、#184、#185、查理測量，尚無真 #196 或完整通關。下一步由合法貿易或投資月結補 #178 的實際前提，不把輸入錯誤當遊戲規則。

在獨立工作樹取 `8cbbef62ec193207764dfc366e7432c8b64fc7cc`，套本提交內 [精確實驗補丁](patches/2026-12-12-wooding-normal-first185.patch)（`git apply --check`）。正常啟動需去掉既有腳本內的 `--cash-rich`，不是在後方另加 normal 旗標：

```bash
cd checks/core-wooding-live-journey
sed 's/--cash-rich //' replay-first-clear.sh > normal185.sh
GOA=10 JAK=0 PAL=2 bash normal185.sh /path/to/uw4-game --india-hormuz-direct-karachi --manila-safe-wind --canary-safe-wind --med-space44 --med-exit182 --med-west182 --cayenne-calendar --porto-early-exit --john-first-havana --santo-flex --flex-floor
```

這份實驗預期在真 #185 後的舊資金檢查停下；請核對日誌 `Opening E37 ... 170000`、`E163=True`、`First SEA material #185 at t10985`，不把退出碼當成通關。遊戲日誌 SHA-256 `1ade1075adfda6c377f2e70df8f77ccacea1cb7ff44e8c989d32f43f53cab72f`。
