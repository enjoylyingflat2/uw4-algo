# T61 哈瓦那：隨隊帶 12 箱軍貨過幽靈船的離線貨艙帳

**狀態：船位與貨物帳可行；未實跑、未完賽，第一個實際門檻是此路線的 T61 標準船體報價／實船貨艙。** f65 / 8f495a4803c97ec0fa1136b9 / 503003。沒有遊戲操作、沒有 Core 更動、沒有把離線結果算進節省。

## 已有真收據 vs. 仍缺什麼

- [Bot01 fec2466f 原件](https://github.com/enjoylyingflat2/uw4-algo/blob/fec2466f53f68fba78e1d693431188169f147246/experiments/bot01/2026-12-20-first-london-north-proof.md#L3-L7)：t16838 海上、#148/#149，四艘 #9/#8/#15/#16，12 格全滿（#90 洋槍×5、#91 大砲×2、#93 甲冑×5）；船體 80/30/55/55，水手 84/10/27/27，續航 33 日。未到新大陸。令 **k = 之後在 T61 第一次查貨時 #9 的實際非空格數**；收據只列總貨數，沒列各船貨物、品級和買價。不可把舊旗艦改裝或其他跑局的 3 格當成 k。
- 進入原定 T61 戰備停靠，先確認造船廠／碼頭、四艦各貨物的 `(商品、品級、買價)`、旗艦原布局、正常船體**選單與報價**、實際金額與空船實例。缺任一項，不買不搬；等額外航次、補投資或補貨不屬於本帳。用 [另前綴 D223 就地 q255 試驗](https://github.com/enjoylyingflat2/uw4-algo/blob/fec2466f53f68fba78e1d693431188169f147246/experiments/bot01/w21-early-seoul-flag19/havana-e63-yard-no-stock.md#L3-L8) 當反例，不能把它當這局必然沒船，也不能把舊 Sprint 三艘 type3 的成功當成這局供應。
- f65 [標準船體清單](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipyardRules.cs#L54-L68) 來自海區與開發門檻 `floor(t/17520)×30 + floor((商業+floor(武裝/2))/5)`；[正常售船流程](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FacilityFlows.cs#L103-L140) 每次查可造船與空實例、錢，沒有按次扣除的地方存量。T61 保持造船廠開放時仍可能 q255。資料預設 T61 商1300／武1000，門檻 360 是**開局資料**，非收到早北海貨那局的到港狀態。本區 RegionIndex=6，最低 **type3 門檻500、原裝3格**（第0年商+floor(武/2)至少2500；第1年至少2350）；type4 門檻600／4格。type6 900／3格；type10/11/12 1600／4格。[正式船型](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/ship_build_specs.json#L148-L242)。
- 三艘戰用船 W1–3 仍須真存在、可買或可領，與 buffer B **是四艘不同 ID**。若四艘均用標準 type3，四艘基準總價 53,600 金（每艘 13,400；實付依景氣與選單，其它整備另計），且至少四個可建新船空實例；不從原 4 艘扣掉任何一艘。若 k≤3，未改 type3 B 即可；若 k=4，必須實際見到選單上一艘原裝至少4格的船（最低門檻是 type4）才有原裝零工期解。若原裝不足，附條件方案是將空 B 的 type3 第11號（k=4）或第11、16號（k=5，皆零起算）物資艙改貨艙，原裝4物資艙仍剩≥2，以一次改裝另加 96 刻。若那局不允許額外 96 刻，且選單沒有足夠原裝貨艙的船，單緩衝船方案停在此。最多 5 格；禁猜船型庫存。
    
## 單港帳：同一 T61，旗艦始終 #9

| 階段 | 現役艦（順序） | T61 船塢（只列本案船） | 12 箱在哪 |
|---|---|---|---|
| 抵港 | 9,8,15,16 | — | 9 有 k；三艘僚艦合 12−k |
| 寄放三艘原僚艦，備戰船 | 9,W1,W2,W3 | 8,15,16 | 不變 |
| B 進第5現役位，碼頭移貨 | 9,W1,W2,W3,B | 8,15,16 | B 有 k；三艘僚艦 12−k；9 清空，臨倉須空 |
| B 寄放、才改戰艙並出港 | 9,W1,W2,W3 | 8,15,16,B | 全部 12 箱留在船塢的真船上，不入戰場 |
| 原線 E29 後回 T61／真 #180，9 恢復原貨艙；先停存活 W | 9 | 8,15,16,B,存活W | 不變 |
| 按原順序領 8,15,16,B 並移回 | 9,8,15,16,B | 存活W | 9 恢復原 k；其餘不變；B 與臨倉全空 |
| 寄放空 B，正常整備出航 | 9,8,15,16 | 存活W,B | 真 12 箱回原 4 船，下一合格證據為 T29 真 #148/#154 和 5/2/5 |

- **操作限制。** [船塢](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/DockSessions.cs#L65-L104) 現役上限5；右頁5格是顯示，不是港口容量上限（本案最多7艘停放，另有當地船也要依 ID 翻頁）。[交換確認](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/DockSessions.cs#L138-L149) 只改停泊、隊列，會清掉停泊船艦長，不清載貨／水手；領回原船仍須核對並恢復先前真正任命的艦長。若原航速用 #8 船首像，也逐項核原樣。貨物不用賣，也不靠可購回或對方艦隊。
- **移貨／改裝限制。** [貨艙視窗](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TavernCargoRules.cs#L662-L699) 只列現役、實體貨艙上限5；臨時倉25格。用 [單格移動](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/CargoSession.cs#L74-L109)，依原次序一格一格從 #9→B，戰後 B→#9，兩次均逐箱核對 (商品、品級、買價)，確認前臨倉必須零；最小帳同時最多1格在臨倉。[碼頭確定](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/PierFlow.cs#L300-L315) 先寫回才問 q260；不得當成關視窗後可取回的倉庫，更不能以「答否、取消」做無損回滾。[公開改裝介面](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/RemodelSession.cs#L188-L211) 擋住裝不下的貨艙改動：先把 #9 真卸空再改戰艙；先恢復原貨艙再試回裝。原線的 10／17 改砲室、還原各 2 日（若確為功能艙變更）；本方案沒有刪掉這些工期。其它船艙／砲種改法、修理、酒館都不當成0日。[工期](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipyardRules.cs#L497-L523)
- **人員與補給不是帳面免費。** 新船 0 水、糧、員；[分配只合計當時在役船](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TavernCargoRules.cs#L553-L572)，三艘貨船的 10/27/27 留船不會變成戰前水手。三艘標準 type3 各加兩砲室、帆裝沒變時，各需 59 員才無不足警告（原裝 19 + 2×20），加 #9 的實況需求；[0 員正式禁止出港，少於所需警告且可能減速](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/PierRules.cs#L196-L223)。 B 不出海，可不派員。原本 148 是北海段收據，不是戰前或戰後數字；保留原貨船員、按實派戰船、記募兵扣款與 48 刻／輪；回程前重新驗 4 船水手、艙位實配、艦長、HP、供應，改裝會重算在役水糧。主艦若沉、回不到 T61 或存活原戰法未證，記中止，不聲稱可通關。
- **沒有新增的「搬貨航次」是條件式結論。** 舊 [Sprint 原生流程](https://github.com/enjoylyingflat2/uw4-algo/blob/1418fa6b842810bcf05d77ae959f0a05cdea835c/tools/huamei-b-sprint/CampaignCaribbeanPart2.cs#L114-L161) E29 後本來要回 T61 做 E299/遺跡/#180，借這兩端轉貨；不用另開一趟去取。新順序仍必須真的做到 E29、#180，並把 T29/完賽日數和改裝、招募一併計入；不能只拿 #148 的提前量當淨收益。

## 小型離線守恆測試

將每箱當成獨立、不可合併的標籤（不填造假的品級／價格），枚舉四艘各1～5箱且總和12，B 容量3／4／5。依上表做純帳本搬移，逐關驗在役≤5、同港才能領／移、每次臨倉0、最後四艘原順序與原逐箱序、B 空。**207 組容量成立，48 組 B 太小正確拒絕**；另有四個負例全拒絕：對船塢船移貨／臨倉未空就確認／不先停戰船而要第6槽／#9 未恢復貨艙立即回裝。這些是離線帳，不是遊戲實測或對船廠供貨的保證。
