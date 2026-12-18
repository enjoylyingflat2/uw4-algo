# W29 開局→#149 航時帳；首麻六甲水手分配預檢

**10,716刻（223日12刻）是 W29 真第一證**，同局最終53,721、未官驗。這次只讀，**無程式改動、無新局、候選的現場池尚未量到**。不重開塞烏達、整線風法、逆航；這是首次麻六甲 T47，與封存的西非船員案不同。 [W29 原始封存](https://github.com/enjoylyingflat2/uw4-algo/blob/42e400db3ac7b76ba1758410c0d38ef37eece6e6/worklog/bot02/reset/w29/w29-503003.json.gz.b64)。

## 時間花在哪

| 正常端點 | 累計刻 | 區段真耗及可見分帳 |
|---|---:|---|
| 杭州 #94→160,000；29型改好 | 0→288 | #94三賣全0刻。t288原生船廠帆/甲/艙可追，6真日；不是刷錢 |
| 京城 #142、P28 E142 | 653 | t288→653合365，回報海腿173，差192在前置混合窗（原也有文書，不強拆成四張） |
| 吉阿丁 T81；首麻六甲 T47 | 1254／1456 | t653→1254共601、海腿409，離港窗差192；T81→T47真202，沒有額外整日。途中外海t496正常空搜練四/五名船員的房務未過刻，但移動及疲勞會影響後續 |
| T47 變現／正常編組完 | **1456** | #105正常刷售736次，直到5,600萬，全在同一刻；選27艦、編入原大船，印旗艦需74，仍t1456 |
| 首 T42 E100＋E134/P25、#171 | 2207 | t1456→2207共751；回報真航腿559，**離港前差192**。T42劇情和買圖同刻 |
| 巴斯拉 T38 E129/P20、#167 | 3024 | 真航817、事件同刻 |
| 返 T42 E295→E101，真裝 #114 | 3483／3531 | 航459；t3483兩事已真，t3531正常裝鷲段結束，slot1 為27型。這條兩次T42承載不同必要事件；不能以首次送碗當作已裝鷲 |
| 南岬、V9、T32海搜#51、T29 #21 | 4495／4681／5669→5833／6327 | E47、索法拉/開普敦補給是岸腿混合；T32→銀盔的164含真搜銀盔船程；T29 t6240公會20次正常取消全0刻，真正外海萊姆87刻 |
| 里斯本 T11 → 真 #149 | 7721→10716 | 從#21 t6327至里斯本1394（含T32/T30），後段2995含必經地中海、港務/撤退；這輪不拿鎖定的塞烏達往返當可刪 |

## 配對的真開局

| 真局 | 到 T47→首T42（海腿；差額） | 大鷲裝好 | #21 | #149 | 結論 |
|---|---|---:|---:|---:|---|
| W29；[W11](https://github.com/enjoylyingflat2/uw4-algo/blob/af5091d1669fcaeb746bb74108f1bfa7a3b91fa2/worklog/bot02/reset/r3/india-cargo.log) | 1456→2207（559；**192**） | 3531 | 6327（T29順路） | 10716 | 同錨、同流程 |
| [W11 種子503004](https://github.com/enjoylyingflat2/uw4-algo/blob/3563c31405fc144ea0916778e7ffb816b93ef2ce/worklog/bot02/reset/w11-seeds.json.gz.b64) | 1453→2312（667；**192**） | 3520 | 6219（T29順路） | 10265 | 同 P20/P25／#171／原27鷲，早451但沒少T47的等日；全局55937，不是已驗早出港變因 |
| [R5 joint](https://github.com/enjoylyingflat2/uw4-algo/blob/edf8634149b0b4d5fec907a61e8e07ffd9bb454e/worklog/bot02/reset/r5/joint.log) | 1456→2321（673；**192**） | 3540 | 12065（後段倫敦備用） | 9220 | #149早1496；但兩件都拿齊晚1349，首程同T29目標不匹配 |
| [R6.11 V9直航](../r6/direct56m.txt) | 1456→2259（611；**192**） | 3642 | 14198（公會錯9，倫敦備用） | 9563 | 真少南下停站，#149早1153；兩件齊晚3482。不能用少站替代同一早萊姆結果 |
| [W19](wind16.log) | 1425→2208（591；**192**） | 3587 | 13212（倫敦備用） | 10347 | 只作交叉查192，排除整線換風，不列候選 |

## 唯一候選：原配員盤確有其人時，把旗艦計畫從60調成74

**已能核的原樣**：
1. 釘 [MainCampaign.cs L74–98](https://github.com/enjoylyingflat2/uw4-algo/blob/1418fa6b842810bcf05d77ae959f0a05cdea835c/tools/huamei-b-sprint/MainCampaign.cs#L74-L98) 是正常 E132/買1艘27／開原船塢水手盤／提交 **60/10** 後出港；W29 真日誌印型29、req74、完整艙型，T42同局真 slot1 Type27 上鷲。按原生 [ShipRules](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipRules.cs#L74-L88) 與旗艦實印三個船員室、船型基10，期望同旗艦 cap304。標準27型預期需6／cap21，**仍以實見原生新船列為准**；不把歷史別港的裝備資料硬判為 T47 當場。
2. 兩行日誌差額支持真離港程序費時192：`SailToPort` 在原生出航返回後才取 `startTick`（[L427–443](https://github.com/enjoylyingflat2/uw4-algo/blob/1418fa6b842810bcf05d77ae959f0a05cdea835c/tools/huamei-b-sprint/SailingEngine.cs#L427-L443)），因此 W29 本腿實際 t1648 才開始跑。正常 [離港動作及補募守門 L544–604](https://github.com/enjoylyingflat2/uw4-algo/blob/1418fa6b842810bcf05d77ae959f0a05cdea835c/tools/huamei-b-sprint/TapeSession.cs#L544-L604) 比 `總水手 >= 總需求+4` 並且每艘夠員，目前60對74必不足，備妥酒館和費用時會進自動補募。192與最多4輪一致，**舊輸出沒有當時 q1066、確實原生投票數、離港實配員/耐久，不能把四整日全歸於可免的第四輪或把84/10當實測**。
3. 真 [CrewAllocView](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FacilityScreens.cs#L619-L638) 在原盤報 `Target`、Rows 的真船編號、`Capacity`、`ReqCrew` 和 `InitialCount`；[輸入檢核](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/InputGate.Crew.cs#L19-L32) 每筆不可超過真總池。[標準新船](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipyardRules.cs#L328-L356) 初員0。**原封存沒有此面板內容**；前一港是否正好84、疲勞途中有否減員都不能從這些原生日誌推定。此前W29只做別段純儀表，沒有 T47 首訪 CrewTarget 真值可借。

**可交給實作的條件式單一比較，非開跑核准**：同 exact W29／503003／f65／資料、同首T47、同一原CrewAlloc本就要打開；先保原 E132/P22、#105足額及當前種子/首港錨，記真錨 n，不把較早 #105 log 的 n 當這張盤的 n。確認仍是原旗29、標準27屬這一盤而非停泊船、兩船槽位及正常確認窗未被劇情占；看真 Target≥84、旗 req=74／cap≥74、27型 req≤10／cap≥10，且 `74+10 >= req旗+req僚+4`。須在**第一筆更改前**判；不合記原因走原60/10，不改水手，不欺騙出港。合才走原 `AdjustCrewAlloc(0,74)`／`AdjustCrewAlloc(1,10)`，從正常分配面板確定並確認船塢真提交；驗兩槽實配及原艙帆、原船沒換。保留補給／修理和整個普通 DepartManual，不加出港拒絕救場或壓住任何原生判定。記 crew、q1066/費、修補、開航實際刻和 T42 E100/E134/P25/#171、T38 E129/P20/#167、返T42裝27型#114、T29真早#21、#149、七證/E54/E56/首Title。差異有可能動搖#21，局部 -192 不等於四天終局收益。

**全局試驗閘檢描**：W26 釘版 [唯一實驗時鐘在後段 E263](https://github.com/enjoylyingflat2/uw4-algo/blob/438aeacd2c5e15443e6f946a5fb27408e5efaf3b/worklog/bot02/reset/w26-t84-hunt.diff) 的原 `ts.Tick!=46461`；未實施就保此等值，真74/10已提交且入口發現實際時移時，若根另核准才僅放開這個**舊實驗 t**檢查，必須繼續原地T47、#168、E112/E263、F16真退、五證、T84可買魚翅的原生守門。W29 [末航固定換季試驗](https://github.com/enjoylyingflat2/uw4-algo/blob/a52cda93697a2a6ee4f4df7d09b6c1404afe79d9/worklog/bot02/reset/w29/PREFLIGHT.md) 的 t/n/位置和其它條件**不動**，自然失效如實報。不得插等待、補回本來的日子或拼接。現在只證備選正常且具可否證盤，未證池足或能保 #21；未有可審程式差異、未發車。