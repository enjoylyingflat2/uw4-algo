# 甲板／地方艦隊：有效能力與在隊不是同一欄

> 固定 Core `cc1e6f1a2a520d66cbf1de6ea75bda87bb6358da`；以下是原始碼追查與定點預測，未執行，不算完成驗收。路徑相對 `src/Uw4.Core/`。

- `Rules/DeckRules.cs:CheckLimits,CheckPlace,AbilityIn`：非主角不進旗艦艦長室；塞拉的劇情旗、人物房型白名單先判，再看艙的有效能力門檻（含適當上下文，等於門檻可過）。角色面板基礎值不能代替實際放哪一格。
- `Rules/ProxyFleetRules.cs:CandidateCommanders,CanForm,FreeFleetSlot,Form,PayDeposit`：排除主角及任何現役提督；同一勢力、艦長室上下文統率≥150才進候選。還要有玩家本據地、當地船塢有自己的船、地方艦隊槽63–68可用（68 可為劇情保留）、押金100000；選完命令後才扣。組成把候選人自旗艦房及主隊船長欄清掉，轉走的船保留艙貨水糧與水手。選項顯示不等於最終可執行。
- **劇情的「在隊」看條件字，不看甲板名單。** [`EventConditions.Fleet.cs:PersonInPlayerFleet`](https://github.com/enjoylyingflat2/uw4-game/blob/0132cf31779b143fb459e90da81ffb80f49471c4/src/Uw4.Core/Events/EventConditions.Fleet.cs#L15-L76) 的第2位元組 `FF` 只查玩家勢力；`FE` 再排除指揮其他有效己方艦隊者，未排艙仍可通過。數字職務 0–15 才查旗艦房型。別以只查主隊船長和旗艦房的 `CrewRules.IsPlayerFleetMember` 代替劇情判定。例：卡米爾任地方提督時，麗璐新大陸的卡米爾分支（FF）仍成立；費南德任地方提督時，地中海的費南德條件（FE）不成立。解編退款另外按 `ProxyFleetRules` 帳算，不預設全額可拿回。

定點：有效統率 149/150、現金 99999/100000，以及只有故事保留槽的反例。成功態要在選命令後正好扣 100000、人物離開主隊兩類位置、原船貨物及船員跟著轉移；再挑一個真正要求在隊的劇情與一個只要已招募的劇情分別對拍。不推論所有劇情共用語意。
