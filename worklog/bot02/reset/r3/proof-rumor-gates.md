# 華梅七證｜先到已知海搜座標、酒館或公會傳聞，不會替代證圖

唯讀證據，**未跑遊戲、不讀寫任何 RNG**。目的是檢查有無可跨過整區解圖流程的量級捷徑，不把「知道坐標」與「遊戲接受物品」混為一談。下面為 f65 華梅資料，不適用其他主人公／Core。

[初始新局的物品欄](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/saves/newgame_3.json) 逐件 #148–154 都已有一般坐標，但 `flags=8`、`home_town_id=98`、`category_id=8`；七件的「情報 bit0」都沒開。[正常海搜](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/SeaSearchRules.cs#L145-L164) 即使恰好在定位圈，先要求 `(Flags&1)!=0` 且未取走，不會因地圖位置正確自行解鎖。

## 可見的替代情報門

- [公會類型 9 寶圖委託](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/GuildRequestRules.Generate.cs#L120-L135) 先排除 flags bit3 的物件，勢力值再大也不會讓初始 8 的七證進抽選。#21 萊姆可走此機制，不能外推七證。
- [酒館珍品傳聞](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TavernCargoRules.cs#L477-L507) 排除 `Flags & 0x0B`，同樣排除初始 8；[女侍一般座標線索](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TavernCargoRules.cs#L252-L265) 又明確排除類別8。
- [女侍未收到心願禮物的特別傳聞](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TavernCargoRules.cs#L179-L209) 可直接設她自己心願的情報，沒看 bit3，但[所有固定心願](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/barmaids.json) 都在 #127–147，沒有七證。
- [道具規格](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/items.json) 也無七證的商品發售港（`origin_port_id=98`）。不把寶物賣價當發售證據。

[華梅釘版全事件腳本](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_scripts_3.json) 逐件只找到下列舊有 `toggle_item_state / class1 / sub0 / byte2=1 / low16=物品ID` 安排，未找到普通 `give_or_equip_item` 直接授予七證的華梅腳本。逐項可覆核：`#148` E126 i12、`#149` E122 i14、`#150` E119 i14、`#151` E117 i22、`#152` E114 i17、`#153` E109 i16、`#154` E128 i20。

**結論：不開這條局。** 這是對早盲搜、一般傳聞、類型9委託和女侍心願的具體反證，不是全部路線無法重排，也不排斥真正的正常政治替代結果。後續只接接受門有法改變、可提前完成原本真硬事件、或確能縮短已量相鄰端點的候選。
