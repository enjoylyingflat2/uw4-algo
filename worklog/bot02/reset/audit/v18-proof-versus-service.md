# 李華梅東亞｜北海道不是科爾夫的事件門，但既有跳站更慢

唯讀核對，未運行或改碼。只比較大阪二訪 E96 真完成 → 科爾夫 V22 E305 真取得 #179，不把後續合圖、海搜或片尾算成航腿收益。

| 同一真端點 | 已量遊戲刻 | 可分段情況 |
|---|---:|---|
| [W11 原走 V18](https://github.com/enjoylyingflat2/uw4-algo/blob/af5091d1669fcaeb746bb74108f1bfa7a3b91fa2/worklog/bot02/reset/r3/india-cargo.log#L331-L336) | 53423→54429 = **1,006** | 原換腿確有北海道，舊日誌沒有逐筆靠岸和水糧/耐久前後量。 |
| [同 W11 跳 V18、真完賽](https://github.com/enjoylyingflat2/uw4-algo/blob/e5fce90f63b60ee3d149f950c063719cd15c8448/worklog/bot02/reset/r4/eastasia-return.md#L13-L19) | **1,034**（比保留慢28） | 大阪離港兩艘、顯示16日，21日26刻後真拿 #179；全局慢55。不能只從兩數歸因補給。 |
| [W21 / W26→W29 原順序](https://github.com/enjoylyingflat2/uw4-algo/blob/e5fce90f63b60ee3d149f950c063719cd15c8448/worklog/bot02/reset/r3/w26-eastasia-splits.md#L5-L14) | **692 / 649** | 51951→52148→52643 =197+495；51640→51834→52289 =194+455。分點是 V18 出發的首尋路記錄，不是靠岸時間。 |

原 [華梅攻略東亞](https://github.com/enjoylyingflat2/uw4-algo/blob/main/guides/3_華梅.md#L97-L100) 的必要串是大阪→科爾夫；[真觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json) E305 是 V22 + flag34，旗由[華梅事件腳本](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_scripts_3.json) E96 i28 設定；V18 E303只有對話，E304用#125換#98，不發證物或設旗。原路明選 V18 補給、住宿、修船；[原生輸入](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/SeaEventsFlow.cs#L95-L117) 與 [規則](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/SupplyVillageRules.cs#L151-L207) 三項立即回填物資/疲勞/耐久，不推遊戲天數。不能把兩個尋路記錄之間差額或物資恢復當可刪等待。採用 E113 只另量 V22 #179 t52063，該簡報無大阪二訪/V18配對與逐項實際差額，不能推成本。

**裁決：不重試。** 技術上可避站執行劇情，但從零日村務本身樂觀可省也只是 **0 刻**；要從 W29 的649刻真省≥192，需要同兩端直航 **≤457刻** 且不把修理/補給移到後面，現有直航比較沒有支持。沒有為未知風期宣告數學上的航時上限。
