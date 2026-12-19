# 加勒比：同局等待期間搬一項已付工作

這是**純離線篩選器，不是引擎、操作器或得分預測器**。沒有新遊戲或正式帶。只認同一標題局、同港、原生收據已付的一個必要確認，且原生選單、船員／任職、物品／艙位、庫存／配額、持股／可購條件與原付款前相同。原工作不得依賴較晚郵件結算。要有逐筆證明的純等待、真結算，以及原本要保留的下游真門。日期不相等不自動推定同態；資料未證明即拒。

| 測例 | 判定 |
|---|---|
| 503003 北海 T0，t28210/n13403671 已送四封 K8、處於交戰；t28786/n13403842 已買 90×5 / 91×2、編組四船十四貨艙，n13403851 記已和平 | **已觀察重疊**，作業窗 576 刻。不是逐票的 576、不是實測節省，也不是可再拿一次的 576。 |
| 503003 加勒比 T65，t17482/n13152230 末兩封已報寄出，到 t17866/n13152345 結算時 F19 解散 | **沒有 ≥192 候選。** 這 384 刻是混合窗，不可當純住宿。第一缺證是待搬的**原生已付動作**：真選單／付款、前後 t/n 及真效果。緊接的 E127=True 及 T65 96→100 合在 stdout 第145行；原始腳本先 E127 再補股，兩端總差僅48，補股非 E127 必須項，沒有把它列為候選。 |
| 把 503005 T70 無信收益接到 503003 的 T65／後程 | **拒絕跨局。** 同 DLL 503003 T71→E127 為 4,740 刻，503005 為4,527，差213不是因果。003 T68 初清 100/0，T67 時仍100/0，至 T70 t16216 已見88/10，確有4封 T70→T68；005 T68 初清與到 T70 仍100/0、該呼叫無寄信，之後 T66 有自己另外的付費信件。四封各48的名目成本合192，不是一個動作，亦無證明能在 003 同前置提前寄。到 T51，003 仍有 T83 10% 尾股，005 則有 T84 26%，不能移植一個股權或庫存窗口。 |

**最小新增證據**：既有理由的合法新局若走到同樣 T70/T65，才讀原本要執行的動作（不增加測試操作）：點選前的正常選單種類與報價/庫存/配額、船員／物資與事件依賴，原生確認後實扣、真行動效果及同次 t/n；逐筆保留哪時等、哪時實付、郵件何時生效與 E127/#172/P21/NW2000/E298。要是結算窗沒有別的必要已付作業可合法前移，仍不建議另開局。沒有搬別顆種子、令敵艦停止、改遊戲狀態或重開舊策略。

## 重跑離線工具

Node.js 20+，沒有依賴，不會啟動遊戲。已在隔離 JavaScript 執行環境執行核心/測例，並從 GitHub 兩份 pin 原件解 gzip（長度與 CRC 均合）逐行比對摘錄；未執行外部 Node 程序或遊戲。

```sh
node work-shift.cjs work-shift.receipts.json
node work-shift.test.cjs
# 可額外交完整解碼原始兩份，而非剪摘；不影響任何遊戲資料
node work-shift.test.cjs 503003.stdout.log 503005.stdout.log
```

查核數：不附兩原件 32 項，附兩原件 52 項（20 行逐字）。JSON 內 pin 是不可變 Git commit，行號以解碼後 stdout 為準。帶正向 `candidate-not-run` 的純單元 fixture 為人造，不是新實測；真資料僅輸出 `observed-overlap`、`insufficient`、`reject`。輸出上限僅是**單一動作時間**，不承諾世界同態或縮短整局。

原件：[503003](https://github.com/enjoylyingflat2/uw4-algo/blob/4e2cc09ac7fbb299c419f292350dae90b0cc1cf7/worklog/bot02/reset/e113-title-seed-portability/control-503003-20261219/stdout.log.gz.b64)／[503005](https://github.com/enjoylyingflat2/uw4-algo/blob/f4b8774db8f817ac11bcc84913c8af7efcc2b8e6/worklog/bot02/reset/e113-title-seed-portability/challenger-503005-20261219/stdout.log.gz.b64)／[舊原路的北海段 t28210–28786](https://github.com/enjoylyingflat2/uw4-algo/blob/3544a26d5f6310180f25092b1589b5dd6bfd2da6/worklog/bot02/reset/r3/wind-after-loan.log#L225-L230)／[T65 原事件順序](https://github.com/enjoylyingflat2/uw4-algo/blob/1418fa6b842810bcf05d77ae959f0a05cdea835c/tools/huamei-b-sprint/CampaignCaribbean.cs#L387-L397)。
