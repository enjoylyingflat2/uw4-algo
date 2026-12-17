# R71 → 下一個實驗：接手索引

**目前沒有新局在跑。R71 最佳是 1,101 日 4 刻／t52852，離嚴格 <1000 日還差 4,853 刻；目標仍開放。** 本頁是接手索引，不是跑局授權，也不是重新排 32 局。

## 先對版本、再對終點

- 核准 [Core f65a9713](https://github.com/enjoylyingflat2/uw4-game/tree/f65a9713691fa784f2ab7332ec59044dd190a08a)、資料 `8f495a4803c97ec0fa1136b9`、原生標題種子 **503003**、[R71 固定十旗與無遊戲預檢](https://github.com/enjoylyingflat2/uw4-algo/tree/5e760150ad633be788d35331327f2718a0d1b5b2/experiments/bot01/w21-r71-t50-capital-buff)。整局用正常輸入 `--notape`，原標題起局。只在自己 BOT01 分支另建候選；不改原 canonical、Core、main 或舊帶，不寫世界／種子、不拼前綴。若後續獲准對照，先確認唯一遊戲槽空。
- [R72 獨立完整驗收](https://github.com/enjoylyingflat2/uw4-algo/blob/8853d24c9997d76b66707993dc1117d24b8c8f80/experiments/bot01/w21-r72-r71-independent-f19/README.md) 核 R71 **t52852／n14164033／末簽 `059b3fe65db87269`／8,421,504 金**，真持 #148–154、E54/E56、首個 Title；原生 1,076 行一致（只移除唯讀觀測、正規化時間）。以 `[FINISH]` 和真旗為準，不用無帶摘要空欄當末簽。
- **官驗是另外一件事。** [f65 小樣本／原帶與官報 c668afd8](https://github.com/enjoylyingflat2/uw4-algo/blob/c668afd8ec5c27f4c3d4691da36d179c1afb3864/experiments/bot01/w21-r71-f65-formal-prefix/readme-validation.md)：32,768/32,768、無首差、末雙簽一致，但停在杭州廣場 t0，0/7。**不是 R71 完賽官帶，不擴錄 14M 卷。**

## 採用過的原生政策：保留因果，不相加

|保留政策|已真發生的事|
|---|---|
|[R54 首索法拉／聖喬治](https://github.com/enjoylyingflat2/uw4-algo/blob/8853d24c9997d76b66707993dc1117d24b8c8f80/experiments/bot01/w21-r54/reproduce.md)、[R44 合併泗水獵鯊與交易](https://github.com/enjoylyingflat2/uw4-algo/blob/8853d24c9997d76b66707993dc1117d24b8c8f80/experiments/bot01/w21-r44/reproduce.md)|P14 五船早平 F12；#21 真取得並在倫敦真借藥。泗水真交幼魚、買魚翅後回麻六甲；不把某一局首遇次數當固定收益。|
|[R58 委拉克路斯](https://github.com/enjoylyingflat2/uw4-algo/blob/2d5a6b505ec34b0b4c62fc6a507bd97ca0525fb1/experiments/bot01/w21-r58-veracruz-transport/reproduce.md)|原 K8 結算窗口內付 42,800、192 刻改兩翼 #15/#16，真的帶到哈瓦那。原 R58 整局較慢；只保留已真確認的重疊。|
|[R65 布魯日](https://github.com/enjoylyingflat2/uw4-algo/blob/72c494443898aad2a1b63aa69c3f99b4e65d09e5/experiments/bot01/w21-r65-bruges-vacancy/README.md)、[R66 倫敦](https://github.com/enjoylyingflat2/uw4-algo/blob/8853d24c9997d76b66707993dc1117d24b8c8f80/experiments/bot01/w21-r66-london-native-hire/README.md)|E261 後 T3 正常買實空 49% 往返 170 刻；E124 後兩次真招 36+34，實配 84/10/19/19、軍貨 5 洋槍／2 大砲不動，局部省 384，整局僅 152。|
|[R56 首訪泗水](https://github.com/enjoylyingflat2/uw4-algo/blob/8853d24c9997d76b66707993dc1117d24b8c8f80/experiments/bot01/w21-r56/reproduce.md)、[R71 首訪雅加達](https://github.com/enjoylyingflat2/uw4-algo/blob/5e760150ad633be788d35331327f2718a0d1b5b2/experiments/bot01/w21-r71-t50-capital-buff/README.md)|泗水首輪特定真門 19 袋留敵 1%，不是逐港規則。雅加達只把原首筆 20 改 4，原第二筆3、雙K8、兩天俱留，真87/13出港；E112早339、全局早210（對R68）。R68後段德爾納特西航特判在R71未啟。|

**勿重跑：** [停損總表 8853d24c](https://github.com/enjoylyingflat2/uw4-algo/blob/8853d24c9997d76b66707993dc1117d24b8c8f80/experiments/bot01/w21-r77-malacca-e262-crew/r71-thousand-day-stop-loss-and-osaka-observer.md) 已封原樣查大阪、E34／E51、風季及同港零碎修補；不為補欄位開局。[R74–R77 記錄](../w21-r74-seville-full-state-gated/README.md)：多段早航移植不相容；[R75](../w21-r75-sofala-skip-vacancy/README.md)/[R76](../w21-r76-st-george-crew/README.md) 局部確省、整局輸；[R77](../w21-r77-malacca-e262-crew/README.md) 疲勞門不過、原政策完整同指紋，不能當作已驗保員，也不放寬再跑。

## 真出現其一才重新評估

1. **另一個有獨立理由的正常局自然經大阪，同窗有新觀測。** 可公開辨認的敵影／原生合法水路，同船、同安全條件能支持從既有前窗 t48843 起 **56 刻內真進港**（要淨省≥300）。只有部份撤退、猜模板或不同風期都不放行；不為取畫面重播。
2. **BOT02 W31（或他線同機制）有真正回讀、而非預檢。** [目前僅 BOT02 唯讀預檢](https://github.com/enjoylyingflat2/uw4-algo/blob/fb94b0a6ae461f83cde483972a05ad3d87870b18/docs/huamei/bot02/brain_handoff.md)。需真港政／真付款、前移仍正常開戰、後訪真買到船、全局不變慢；R71 還要另有原付至少7筆可省及第三艘3型正規在架的本局資料。沒有這些不複製對方跑局。
3. **主線核准的新原生能力，或既有版本新公開證據，確能換掉一段。** 可覆核同版真入口／權限／必要事件及至少300刻淨量級，不以新種子、紙面風場或歷史拼合替代；先列單一政策、同窗原保底和終點，再請放行唯一正常完整比較。

下次照既有定時接力只查可信的新提交或原生證據，沒有就報無新候選；不放大短帶、不開無辨識力的程序。
