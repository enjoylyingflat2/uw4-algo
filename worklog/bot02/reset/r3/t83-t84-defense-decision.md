# 馬加撒／泗水攻港｜防禦與攔截決策，唯讀結案

**目前不開局、不再換掃港次序。** 本方正常標題完賽標竿 [53,612](../t47-e113-receipt/RESULT.md)，f65／華梅／503003，七證/E54/E56/首 Title（無帶，未官驗）。嚴格一千天尚差5,613刻。

## 兩次真的都是具名攻港，不是同一艦已知

| 原生局 | 可驗時間與起訖 | 真收據、限制 |
|---|---|---|
| [採用路純觀測](https://github.com/enjoylyingflat2/uw4-algo/blob/3ed10514bf9327c4b60e0bd62e17ed106556c703/worklog/bot02/reset/t83-native-rebound-observer/RESULT.md) | 馬加撒 T83 t43886 清、t44142 第一變化（主隊在 T53），跨256刻 | 同一原商投確認 q100→q98，3:100→88、F16 0→10，MD842→741，無艦名。 |
| [延後清 T83 的真短局](https://github.com/enjoylyingflat2/uw4-algo/blob/9388fa6c88296566c741c1f047ef48f66c4a0346/worklog/bot02/reset/t83-defer-t84-departure-check/RESULT.md) | T84 t43490 出港前真 HP80/30、員84/10、原 #114；零刻遇戰，真 q2024 撤22。T53 t44067、T52 t44374 真清。走249刻至 T83 首真停 t44623/n13990871。 | 同腿原生 q100 Seq7190481「泗水城正在砲擊庫恩商會艦隊」→q98 Seq7190482「泗水城投降了」。T84 3:100→88、F16 0→10，MD2034→1924；同腿 T50 11→15 未歸因。沒有買 T83、沒去 T51、沒有 E112、無整局。249刻是外層括窗，不是攻港精確時刻。 |

f65 [抵港與每刻順序](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/NpcFleetRules.Tick.cs#L23-L52)／[原生抵港開砲要求](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/NpcFleetRules.Tick.cs#L341-L378)。兩份 q100 是有宗主的抵港攻城證據（正常敵方首格100且交戰）；不辨真人艦號、在途命令、是否有其他同動作的無聲股變，也不能把首出港海戰當作後來攻港的同一艦。

## 只核軍事臨界，不重開買股

- [原生港砲與戰果](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/NpcFleetRules.AutoSiege.cs#L103-L191)：砲命中底為 floor(MD/20)+1（再扣敵司令 S2/5、目標艦 Rating），每輪只對一艘；港砲每中傷害分檔 2／8／14／20（MD 到 3000／6000／9000）。敵砲室/砲與司令決定截斷；港跨一段時可投降，沒歸零也能失守。載貨或主隊換砲不會給港自動加砲。兩測 MD842 與2034 命中底43/102，傷害都2；q98為投降，不是砲到零，也沒有敵旗受傷數值。若窗內無其他寫入，依戰後只補回炮損的60%（[L239–244](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/NpcFleetRules.AutoSiege.cs#L239-L244)），淨減101對應毛251–252；淨減110對應毛273–275。這是數學相容範圍，不是觀測到的炮數、敵 HP 或攻港時戳。
- [合法軍投](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/PalaceRules.cs#L83-L169) 一袋 floor(MD/2)、最多20、每付48刻，**加池不是立時換砲**；[f65 月初](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TownEconomyRules.cs#L109-L134) 才 [按獨占/階數換](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TownEconomyRules.cs#L498-L516)（[公式](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TownEconomyRules.cs#L601-L616)）。真已清 T84 的MD2034、若持續獨占、只計額外投資而不假定未印的既存池：升3000最低28,951池，按目前理論1,017/袋至少29袋、2筆+96；到6000是178,921池、176袋/9筆+432。t43490→07/01 t43728僅238，最寬第五票先扣錢後才跨月，最多100袋。這是當時原生公式的條件性價，不是已開菜單/已有的投資池，不預設達3000能守住。T83 真首次全清 t43886 在07/01之後，任一後付票要到08/01 t45216才生效，原攻港 t44142 已過。在第一次既定港務改價格或補股份不能拿作「停戰/攔截」，不重開。
- **能改決策的真攔截條件**：一場主隊**勝利**才原生把同一戰仍存的敗艦遣回（[Victory 775–779](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/NavalBattleFlow.cs#L775-L779)），抵港 Mode6 不攻；但原 T84 離港只有真撤退回執，沒公開同一位還會打 T84/T83，也無同雙船84/10、80/30的限時易勝收據。擋錯艦不能守港。地方隊固定位需要真持港股／當地船塢備有船／合格提督／100k押金，T84與T83沒有正常船廠；使用T52/T50另行成軍需真空船和可用提督，且命中配對要在**對方完成抵港前**的一個原生位移格進96方框（原引擎先全NPC移動含攻城，後作[自動配對](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/NpcFleetRules.AutoBattle.cs#L38-L76)）。沒有可見交會、傷損、耗時資料，不把出錢或同港畫在地圖當攔截成功，也不重試早代理。
- **下一條足以改策略的資料**（只在另一個本已獲准的正常機會，不另開偵察局）：既有可見公會/航圖/海面/HUD在**打港前**給出一支具名 F16 艦的真位置、船數與逐船戰備，正常出現在必走航段的攔截門；其真輸/退或沉俘收據與被守港在同可比結算窗內保持0（加記T50有無跨原>12清港門及 E112），或能與之同錨的原生防港先例。只印 q100+98、不見前態不能連艦。同型港範圍內局部樂觀收益仍受 T50 末11%獨立處置限制，不把舊1200刻尾窗當可全省，不列新候選或「已省」。
