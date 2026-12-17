# 李華梅 Bot02：共用驗證與更正

範圍：主角 3，釘版 Core `e63c7e7437531c3182a439eb2e4a905b3454ca9c`，資料指紋 `8f495a4803c97ec0fa1136b9`。一遊戲日 48 刻。這不是通關交付。分清楚「官方重播」「同局試跑」「原碼解讀」「模型」。即使種子相同，不同操作帶也不是同一局。

**共用知識庫回饋入口：** [問題與待驗表](issue-register.md)（新資料、已核原碼、實測及仍需驗證分開）。

## 結論與已實測成果

**目前沒有從標題到 E56 的完賽帶，不能證明少於 2,000 天。** 種子503003有多條分岔，不併進度：
- **加勒比先行的當前線：1/7。** 同局第321天取地中海#149；第714天真觸發哈瓦那 E298，而不是已拿新大陸#154。第771天已官驗倫敦交萊姆，另有同局續行實跑在第810天拿到#174部件（北海證#148尚未取得）。[當前線逐段重建與實測](../../../worklog/bot02/503003-havana-prep/README.md)。
- **已凍結的北海先行線：2/7。** 同一舊帶第321天28刻拿#149、第589天41刻拿北海#148；[舊帶30,500筆重播與重建](https://github.com/enjoylyingflat2/uw4-algo/tree/f6549d622c9b97c7cf6b912bbc5677d62a7a6ef3/worklog/bot02/503003-africa-west)獨立保留。第472天13刻取東亞#153的[另一條帶](https://github.com/enjoylyingflat2/uw4-algo/tree/bd57e1195fa69353c3c48a6ced4f5e366d44413f/worklog/bot02/503003-east-proof-153)也不能合算。B版未開始。下表舊實驗各自保留，不代表主帶進度。

| 已驗的比較 | 實際結點與代價 | 證據 |
|---|---|---|
| 前置物件同趟處理 | 京城買 #142 後，第 73 天在卡利亥特贈碗、買 #171、招塞維；沒有印度洋證 | [操作帶與重播](https://github.com/enjoylyingflat2/uw4-algo/tree/9f40ae4741ee90ac8d27f3f104ac78ec35a6181f/worklog/bot02/503003-calicut-bowl-map-sevi) |
| 萊姆完整機制 | 第 440 天 11 刻經非洲正常尋獲、交付，再在委拉克路斯真買回；第 831 天 8 刻另一個可連續重播的後續拿到 #174 | [操作帶與重播](https://github.com/enjoylyingflat2/uw4-algo/tree/1b26d0d7641819ead7b51dd10108d13e50429e12/worklog/bot02/503003-lime-deliver-buyback)／[操作帶與重播](https://github.com/enjoylyingflat2/uw4-algo/tree/bfeebe58fdd6795bb5aaf0f629e5c742e000e99f/worklog/bot02/503003-london-lime-174) |
| 跨洋調序 | 在兩線都已招查理、持 #21/#172 時，新線第 424 天 44 刻，比舊線早 15 天 15 刻，現金多 71,368；里斯本 #83 只賣一次 | [操作帶與重播](https://github.com/enjoylyingflat2/uw4-algo/tree/45f8d19050fb8bd9a539ce4b08afc7230ff92352/worklog/bot02/503003-westbound-lime-capital-comparison) |
| 戰前整備與月結 | 先修船、補人再清股，第 460 天 21 刻確認兩港 F19 仍 0%；4/1 航行途中，勢力 165→282。76,177 金；同期估算另兩港需 80,339，尚未買 | [操作帶與重播](https://github.com/enjoylyingflat2/uw4-algo/tree/0febcc5c64f0ec389ad7103b1bb97c55e29af69c/worklog/bot02/503003-two-ports-hold-april) |
| 大額本金 | 倫敦正常搜售 #95，收 256,000，第 519 天 12 刻整備後 369,855 金。從里斯本到倫敦 165 天 46 刻。接著兩線對齊委拉克路斯的查理與 #21/#172：新線 D586+29／358,378，比舊 D424+44／105,582 晚 161 天 33 刻、多 252,796；沒有比較到全局通關 | [操作帶與重播](https://github.com/enjoylyingflat2/uw4-algo/tree/9e2ce9ec3c5a1708a6e8167e4fc927f3e663a049/worklog/bot02/503003-london-arrow95-capital)／[同港資金對照](../../../worklog/bot02/503003-arrow-veracruz-matched) |
| 追加跑商，淘汰作預設 | 同樣在麻六甲出售 #105 並補滿，多 42,471 金、晚 26 天 38 刻；不能替代公會刷新與空股 | [操作帶與重播](https://github.com/enjoylyingflat2/uw4-algo/tree/21276992d6a4a74ce82d14453e4ddb4167ebf4ad/worklog/bot02/503003-malacca-capital-comparison) |

## 重要更正

1. **E261 是最早歸還日，不是截止日。** `0xD001001E` 比較的是日曆差 ≥30；E255、E90 無另一期限。借後可把必要航行和治理放在等待期內。這不證明能省 30 天；須從同一結點量。見 `EventConditions.cs`、`EventTriggerSpec.cs`。倫敦帶實際跨了 30 個日曆日，經過 1,426 刻。
2. **阿姆斯特丹 E125 要 E124，不是 E123。** 原條件記錄索引 123 是 0 基；索引 122 才是 E123。帶 #174 從倫敦去阿姆斯特丹，同局 `t40171` 一次普通酒館，E123 有而 E124 無，只見普通選單，沒有 #181。此為延伸試跑，不是另一份正式成績。E124 要北海第一及 F4 消失或歸附；E126 須同局真的持 #174/#181。不要把 #174 算成證。
3. **休達不能拿單程快或靜態風向宣告通過。** 普通試航 `t40343→43444` 3,101 刻（64 天 29 刻），沒有 E106；另一改裝單程 1,397 刻，也沒過整個事件。伊斯坦堡持 #164、旗33未開的實測，普通城門不可用。正式須 E268（地中海 ≥1,000）、E269、E106 記日、休達 E92、返港 E93、E267/E91 真拿 #182。同樣合法滿帆大型船五日調帆對照 49.28→73.83 px/日（海圖剩距代理，不是船模速度），不足支持原案。後半年改善某方向不代表改善回程。最新同船：西航 1,193 刻；返程至該日起始窗末刻時仍差約 1,700 像素，總 1,650 刻時因沿岸停滯截尾。否決原操舵配置。另將狹口切換改成固定通水軸，新同船正常航行 t40281→t41756 實靠，1,475 刻（西 855、東 620），在該日期窗餘 3 刻；**正式 E106 仍沒量**。[原始否決](measurements/ceuta-early-fail/README.md)／[物理對照](measurements/ceuta-axis-window/README.md)。
4. **清掉空股、清一港、清一勢力是三件事。** 買滿薄防港實測被 NPC 當日攻回；軍事投資入池，並非立刻增加武裝。兩港已真守過一次月結，不保證下次。首都投資保底是 `min(對方持股, 現役艦隊數)`。釘版 `NavalBattleRules.Loot.cs` 顯示一般非海怪、非援軍、玩家主戰勝利結果 0，才可直接扣附近交戰勢力港股；這個扣股不走投資保底。**「末港 96／4 時兩場清零」只是條件推導**：還須無回補、港在範圍、真完成勝利結算、已無別港。沒取得勝利或 E127，不把撤退／港戰／幽靈船結果算進。
5. **萊姆不是勢力 500 就保證出單。** D245+1/AF503 自然月初沒有；公開接受再中斷 3 次實扣 17,400 且同刻重新出榜，仍沒萊姆。再用正常交易過一月，D273+46/AF510 仍沒有；單一對照種子 503004 第一次有資格到 AF502，仍沒有。選擇有前置物的路線也不能把另一局的萊姆接上。顧問「省 79–87 天」沒有同終點配對實測，不能寫成定值。[清榜負例](https://github.com/enjoylyingflat2/uw4-algo/blob/e12ca4e85004061914158fdc68acb9bfbdbe4520/worklog/bot02/503003-saint-george-lime-block/findings.md)。
6. **請酒與援軍的上限。** A 普通請酒每次增加 0 或 1 勢力；源碼機會為 1/30。同目的 20 次就算全中也只 +20，不能當數百點替代方案。盟軍支援開戰機制在原碼存在；曾正常順路航行、沒有出提示，也沒有靠 NPC 使 F19 掉股。未證機制無效，亦不能列入保證收益。#187 唯一正常前置線 E127→E301；本區威壓需要本區證 #154，不能拿它跳過 E127。跨區威壓要真的有對方在該外區持股，不預設。
7. **可見線索、甲板配置與精度同時重要。** 北海 #95 公開報的是截整一度格，非十字。空瞭望正常半徑 32，實際試探落空；另一路依正常甲板推薦將觀察 137 的華梅配瞭望台，半徑 45，同一個已公開經緯的幾何區域沿岸正常探到並出售。不要用內部藏點帶路或把 256,000 當無時間成本。[操作帶與重播](https://github.com/enjoylyingflat2/uw4-algo/tree/9e2ce9ec3c5a1708a6e8167e4fc927f3e663a049/worklog/bot02/503003-london-arrow95-capital)。

## 接續原則

先測能否成立完整預算，不再為「多清一小港」持續燒本金。買股前要有同月可見牌價、首都尾股可執行手法和留足的補修／補員／後段探索資金；測不過就留反例不買。路線判準是同一局從標題到 **E56 < 2,000 天**；只比較到港和證物時，要明寫同端點條件，不能把不同局的段拼成端到端實測。

## E268 前置同局實測

[早晚公開港口盤](measurements/e268-open-shares.md)：亞力山卓初靠時兩港合計比晚盤多 26% 空股，現金卻只有 117,102；到倫敦售箭後有 369,855，地中海已見四港按當前空股及一次月結的放寬上界仍不足 1,000。不是全地中海不可能，下一步要找新的同局可見資產，不能拼「早空位＋晚金」。正式 E106 仍未觸發。


## 把哈瓦那 E298 的 2,000 門和委拉克路斯 E127 的解散門分開

**釘版原碼，不是實測觸發。** 主角3 `data/event_all_triggers_3.json` 的 E298（records[297]）只在 T61 哈瓦那同業公會（5），唯一 pool219 `0xa583c0c8` 解為我方海域6勢力 **≥2,000**。這道門沒有名次、日期、#172、F18／F19、末股或前置事件檢查；後面的 E34→E29→E299 才會繼續到 #180。另一路的 T65 E127 才檢查 F19 消失／歸附，往村17 E301 得 #187。**不要把「兩道門都得過」誤寫成「清 F19 才能進 E298」；也不能拿 E298 代替解散或拿證。**

同一條售箭西線從 T61 到 T65 經約12天，在 T65 第586天29刻、358,378金時公開新大陸勢力仍0。**否決該點單為 E298 折返。** 未來清港途中若公開勢力已達2,000，才在同局第一次順路進哈瓦那公會看真事件和記刻；不到門檻不為假進度折返，已達標卻沒事件則記可見遮蔽，不刷。未量出此處可省50天。


## #102 讓本金改善，卻沒有證明「有錢即可過休達」

同一局第575天16刻，憑當局內莉公開的 N32 E22 正常首搜取得 #102，地中海0→150；第580天19刻回原港實賣24萬，淨239,961（線索之後恰10天）。官方 CLI 29,021筆一致；雲端重置使整帶缺未上傳末片，復建入口及識別值已留。[試驗與檔案狀態](measurements/hestia102-plan.md)。
  
在同一售後盤、留船款後，只靠已知空股和自己新投的一次月結，理想化也至多897；不花原本計劃的175,498去重證模型預示的不足。實際買股與正式 E106 都沒做。[八月公開盤和差額](measurements/e268-open-shares.md)。

## B02-067｜推骰段允許省存簽章，但 f65 無頭 CLI 仍逐筆計算並常駐全帶

**2026-12-17，李華梅 B，f65a9713691fa784f2ab7332ec59044dd190a08a。工具成本，不是遊戲錯誤。未驗正式帶。**

- [SUBMISSION §1](https://github.com/enjoylyingflat2/uw4-algo/blob/4e63d68754dc84c00b148e73143a28afaddad4ed/docs/SUBMISSION.md#L53-L85) 允許連續推骰段只在段尾寫 rs/fs，仍需保存每次輸入和接受結果。非推骰段每筆都需 rs/fs；壓縮檔解開後交件仍需按指定 CLI 驗。
- **靜態核對**：[CLI](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Program.cs#L212-L220) 呼叫 [TapeFile.Load](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Video/VideoTape.cs#L194-L216)，即使逐行讀文字，仍把所有操作建成 List。接著 [HeadlessVideo.Replay](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Video/TrialDriver.cs#L246-L263) 建立 [預設逐步簽章的 TrialDriver](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Video/TrialDriver.cs#L42-L46)，呼叫 Replay(src) 沒傳 checkpoint，故 [checkpoint != false 時仍 Stamp](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Video/TrialDriver.cs#L109-L155)，[Stamp](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Video/TrialDriver.cs#L166-L177) 每次都算世界簽章。rs／fs 沒存只讓 Compare 不比較該簽，不省簽章計算。對照 [Godot 驗證端](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Godot.Verification/VideoDriver.cs#L358-L405) 有段中快轉、段尾強核的分支。
- **實測規模**：[程式](https://github.com/enjoylyingflat2/uw4-algo/blob/5be7d8eb740277b713caf34831fa23ab453bf5aa/worklog/bot02/reset/relay-x2-mix.py)、[無帶原始記錄](https://github.com/enjoylyingflat2/uw4-algo/blob/5be7d8eb740277b713caf34831fa23ab453bf5aa/worklog/bot02/reset/relay-x2-mix.stdout.log)。503003，正常初值、未載檔，14,181,629 操作，61,517 刻 D1281+29。七證、E54、E56、標題皆真，終簽 11a40c938ad0bbf2 以 [FINISH] 行為準。六段 BOOST 的操作數是 382097、92113、204921、199253、485663、189780，共 1,553,827；正式產帶時 Reach 的這六段須像資金與訓練一樣正確標記 phase=推骰，不能把一般操作也放進去。**110.872 秒是無帶局的程序耗時，不是 CLI 驗帶時間**。尚未測這卷官驗的時間、記憶體與壓縮體積。
- **怎麼重現**：用 [重現指令](RESET_RUNBOOK.md) 的正常資金 x2-mix；從其 run.log 查 `grep '^BOOST ' run.log` 及 `grep '^\[FINISH\]' run.log`，再對照上列 f65 程式。若驗收工具要做性能對照，建議在擁有者測試環境用同一合法短樣本（有連續推骰段），比較實際呼叫次數、峰值記憶體與牆鐘，不拿沒有調過的長帶硬試。
- **建議，不作規則變更**：由維護端評估是否提供一次一行、逐筆送操作的同版驗收選項：保每步 n/種類/接受結果，普通步與推骰段尾強算 rs/fs、缺簽即拒，段中可用原有 checkpoint=false 省算。此選項不會 Stamp，故若查 tick/金額須讀 session 真狀態，不能讀回傳物件預設值；若段中本來有簽章也應按需比對。可用一筆前看辨識段尾，核對起訖、總數、E54/E56、七證和第一次回標題。是否成為可採的官驗由主人決定。Bot02 沒改 Core、沒改驗收工具、沒交替代報告；此事不擋航線搜尋。

### B02-068｜直接下整數舵向不等於每個角度都能由玩家按出

- **範圍：Bot02 競速操作產生器，非遊戲缺陷。** f65a9713，主角 3，503003。Sprint [SailingEngine](https://github.com/enjoylyingflat2/uw4-algo/blob/1418fa6b842810bcf05d77ae959f0a05cdea835c/tools/huamei-b-sprint/SailingEngine.cs#L754) 會直接送 `SteerRudder(cmdH)`。遊戲 [OceanLayer](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Godot/Scripts/Layers/OceanLayer.cs#L310-L335) 對應按鍵為 0、32、64、96、128、160、192、224 共八向。其他角要查舵輪與本幀海面上實際存在且可點的像素，不能因為底層接受 0–255 就假設可按。
- **實例：**[同路線探針統計](https://github.com/enjoylyingflat2/uw4-algo/blob/3fab8aa8d06dc2d75f42f5ee615b505d2f85a2b3/worklog/bot02/reset/audit/joint-steering-probe.json)在 [joint](../../../worklog/bot02/reset/r5/joint.log) 沿用舊輸入，送出操作前檢查。第一筆 n=245504、t=584、未錨、座標 33940,6243，舊舵 24、要求 5，找不到同角可用按鍵、半徑 32 的有效舵輪或未被船隻遮住的投影像素。另 n=245816、t=876、舵向 129 同樣。部分探針至 D889+18 計航海 458 筆、海戰 9 筆無等價見證；因試驗的行程記憶體上限而終止，**不是全局計數**。原無帶成績 D1223+31 只保留作方法對照，不能照抄成正式輸入。其他沿用同一輸入器的局都需重跑，未逐局審的不能沿用 467 筆的數字。
- **調整：**[新舵角介面](https://github.com/enjoylyingflat2/uw4-algo/blob/6a1d93e8a0ae548cbe48930e222e98a8c0f95fff/worklog/bot02/reset/audit/VisibleSteering.cs) 改於每次執行前將目標映射為當時的八向鍵、`SteerWheel` 或檢查投影與船隻遮擋後的 `SteerToward`。有同角就保留，否則取最接近的可按角，找不到就明確中止。首個反例在可見舵實驗改用海面角 6。**從標題重跑；不改舊帶數字，不移動 Core，不沿用原末簽。** 快速跑只檢查遊戲四個完成條件及另外的舵向統計；官驗仍另做。

### B02-069｜#154 可以第一張取，F19 不需先過地中海；借藥等待也能與 F4 重合

- **證據範圍**：李華梅（3），seed 503003，f65a9713，正常資源開局，不改遊戲；可見操舵，無錄帶、未官驗。兩條新路都在同一獨立局內各自完成七證、E54、E56、回標題。這是對「固定攻略順序必須如此」的反例，不是路線推薦，不修改規則。
- **新大陸前置**：[W12 程式](https://github.com/enjoylyingflat2/uw4-algo/blob/94cf8e32e4c63971d2484e7b41f8eae60b1190be/worklog/bot02/reset/r3/nw-first.py)／[日誌](https://github.com/enjoylyingflat2/uw4-algo/blob/94cf8e32e4c63971d2484e7b41f8eae60b1190be/worklog/bot02/reset/r3/nw-first.log)。D130 在聖喬治公會拿到萊姆線索，當地造船廠把旗艦空位12改為參謀室19，D132 就緒（費兩日），不需等歐洲的 #111。D149+15 由綠角直接西渡，D277+33 F19 真解散，D281+30 E127=True、D317+15 E29，D461+08 首證 #154。#149 在 D569+33 才拿、T13 於 D579+04 才證實已裝 #111。因此 #149 與 #111 都不是這條路解散 F19、開 E127、取得 #154 的必要前置。**沒有證明全程不必取 #111**，後段仍有用。日誌及舊註解對道具名稱有出入，以數字 ID、真判定為準。
- **先滅 F4 再歸還萊姆**：[W13 程式](https://github.com/enjoylyingflat2/uw4-algo/blob/94cf8e32e4c63971d2484e7b41f8eae60b1190be/worklog/bot02/reset/r3/nw-med-loan.py)／[日誌](https://github.com/enjoylyingflat2/uw4-algo/blob/94cf8e32e4c63971d2484e7b41f8eae60b1190be/worklog/bot02/reset/r3/nw-med-loan.log)。先拿 #154、#149，D581+19 倫敦 E257 借出時 T0、T1 敵股都是100%。寄宣戰與壞話（倫敦2、布港3），D596+19 倫敦有6%空股；D680+08 F4 真解散，D682+16 才還藥 E261，D687+16 E255/E90/#174 和 E124 真，D708+34 #148。**借藥的等待可以被戰事覆蓋；沒有跳過30天，也不代表一借藥就可以進遺跡。**
- **不把可行當成更快**：同種子 W11 #149→#154→#148，兩證 D552+15、三證 D685+09、結局 D1158+22。W12 二證 D569+33，三證 D693+41，結局 D1183+15。W13 二證 D545+23 比 W11 早6日40刻，三證反而晚23日25刻，且結局 D1191+31，比 W11 晚33日9刻。留作事件圖替代邊，不能把單段節省時數直接加總。

### B02-070｜北海清零未必滅 F4：未探索的新大陸港可能成為本據

- **實測反例**：[W14 未完賽日誌](https://github.com/enjoylyingflat2/uw4-algo/blob/0e9c968f1cbe8dfd49a5d253bd70db9da76b4a86/worklog/bot02/reset/r3/north-first-partial.log)（省略含執行環境路徑的錯誤堆疊及機器摘要；原錯誤及日誌 SHA 見 [對照](https://github.com/enjoylyingflat2/uw4-algo/blob/0e9c968f1cbe8dfd49a5d253bd70db9da76b4a86/worklog/bot02/reset/r3/west-reports.json)）。華梅 503003、f65a9713、正常開局、可見操舵，D259+26 在倫敦借藥，D305+26 倫敦敵股已清，F4 本據移到布利斯特；D338+37 移至布魯日 T3（6%）；D365+04 已移哈瓦那 T61，布魯日清空但阿姆斯特丹 T2 當時還有 5%。D381+04 北海已無 F4 股，T61 本據仍在。到 D582+47，演算法等滿16輪報 `F4 尚未解散！(cap=61)`。新局 T61 開港、只有 F18 60%，並非 F4 的固定初始股份。
- **底層依據**：[CheckLostTown](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/NpcFleetRules.AutoSiege.cs#L398-L423) 查全球開放港口；無股才走零港解散分支，僅一港且國庫極低另有救援判斷。[BestCapitalTown](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TownShareRules.cs#L542-L571) 在所有開港中優先選有股的大港，再比持股，同值優先小 ID；**不限定同海域**。[航路表](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/sail_routes.json) 路線161是 T1↔T61，長 9347。W14 證明跨區轉點發生，不單憑航路推斷是哪支船哪一天買入，也不據此宣稱 K5 威壓已可行。
- **Bot02 的問題**：舊清場雖有全港殘股陣列，但補探索只走 T0…10，選遠港與發信又要求已揭圖。T61 未發現時只有等待、沒有有效動作。規劃器應持續追蹤全球有效股與遷都，若未探索外區有股份，換序或把清理接到該區，不能把北海全零當作勝利。[W15](https://github.com/enjoylyingflat2/uw4-algo/blob/0e9c968f1cbe8dfd49a5d253bd70db9da76b4a86/worklog/bot02/reset/r3/north-open.py) 先額外探 T3，並檢查全港 F4 股，有外區則早停；本局倫敦借藥只差1刻，敵勢力沒有同樣擴張，D336+36 真的解散，**不是**探 T3 必能阻止跨區。
- **附帶可重現的順序**：[W15 全局](https://github.com/enjoylyingflat2/uw4-algo/blob/0e9c968f1cbe8dfd49a5d253bd70db9da76b4a86/worklog/bot02/reset/r3/north-open.log) 北海可先於新大陸完整收證，D341+22 還藥、D378+16 第二證 #148；D411+29 在聖喬治交付5甲冑／5洋槍／2大砲，E290…293 真，取得 #176，之後才前往哈瓦那，免帶軍貨進幽靈船改造。D762+46 第三證 #154，返 T69 直接渡向 T35，D1261+39 首次回標題，七證／E54／E56 均真，未官驗。與 W11 相比，提早備貨拖延 F19，整局慢103日17刻，暫不採。

- **後續已辨認跨海來源**：[W14 日探針與條件](../../../worklog/bot02/reset/f4-w14.md)。同一路線加觀測後另從標題跑，D297+26 F4 僅剩 T1 92%；D304+26 首先見到 #46 指向哈瓦那，但它後來轉向，不是買家。D306+26 #8/P39 從布利斯特轉模式2前往 T61，D354+04 在 T61，到 D356+04 尚無它的股，D357+04 (t=17140, n=13151402) #8 由模式2轉1、哈瓦那新出現 F4 5%。當時 T2 有5%、T3 有4%，本據仍 T3。探針主動止於首次買入，不與原局拼接。另 W16 在 W11 線保留倫敦最後4%至布港清空，沒有同樣的跨區，但 T3、T4 另起，整局仍慢，不能將「保都」當作必然加速。

## B02-071｜三桅中船不自然更快；鷲像「高速移動」不減遊戲刻
**釘版源碼核對，非遊戲問題。** W11 大型29型三桅都是 13（主縱帆＋上帆＋補帆），首尾帆齊。按 [ShipRules.cs](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipRules.cs) 與 [RemodelSession.cs](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/RemodelSession.cs)，同三桅中型25雖船重從10降到4，卻沒有尾帆，橫帆力合計50→62，縱帆力244→232；不能當作相同帆力、更少水手的全面升級。兩者較低載水或海戰耐久也要計。手航可由艙內訓練補轉向，不能把所有人的能力直接乘到直航速度。

自動移動的「高速」鍵在 [ScreenState.cs](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/ScreenState.cs) 與 [OceanLayer.cs](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Godot/Scripts/Layers/OceanLayer.cs) 讓畫面每影格送兩刻，不是每一遊戲刻跑兩倍像素。真正從地圖面板開的自航以 [SailingRules.AutoSail.cs](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Sailing/SailingRules.AutoSail.cs) 的 AutoSailBudget 另算，以艦隊加權帆力、前三槽能力、舵手與副官能力區分順逆風。只有該航線的每港正股、測量員與艦長等真條件滿足才測，不用測試入口。靜態例：T22→T12 需要 T20/T17/T28/T27 的可通行持股；T69→T67 需 T71/T68，審查席另做同一局實測。不能從高速按鈕推論總遊戲日縮半。

## B02-072｜早持布利斯特一點股，能跨洋保到宣戰，仍可能在倫敦買港時被奪回

**Bot02 W22，真操作已量；不是遊戲錯誤。** 正常開局、可見舵、503003。首次借藥後才順訪 T1，D260+20 是敵100/我0；和平酒館可真寄兩封 K8，D272+20 騰出兩點後，D273+20 正常簽1%。倫敦借藥到布利斯特拿股 785刻，其中到港161、首封前等待、兩封遞送與簽約各照遊戲明算。

該1%跨洋回到倫敦 D587+07 還在；D597+07 已宣戰且領了 #174，仍持有，並不是側線一出港就消失。直到倫敦進行正常軍事投資、D603+07 已變敵100/我0，因此沒有跳過停戰原路。觀察指出首股當時不再有，未查明是哪一筆NPC交易，不當作100%會必然回奪的規則。

[W22 整局原始](../../../worklog/bot02/reset/r3/bristol-stake.log) D1213+39／58,263刻／975abefc9457d1fb、四門相同，較基準 W21 慢4446刻。另 [f65 NavalBattleRules.Siege.cs](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/NavalBattleRules.Siege.cs) L32–49 說明100%敵港砲門；持1%可消去那一類攻擊，仍不能消掉附近敵艦。勿使用『有股就必能靠』或『1%買好就永久有效』。
