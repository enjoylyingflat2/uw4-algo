# 麗璐｜七證到結局的需求圖

**兩件材料 → 合成地圖 → 海搜實際取證。** 七區都取得真證 #148–154 後，在阿姆斯特丹進港 E72 走正式結局；E71 不是前置。不要把地圖、揭露、收集材料或取得後又被事件移走的項目當現有證。

| 海域 | 真證 | 材料的直接入口（兩件都要） | 合成入口／人員 |
|---|---|---|---|
| 北海 | #148 | 倫敦 E287→公會 E288→交易所 E290 交兩艙葡萄酒、開城門；探遺跡 #0→E108 給 #174，不特地回買 #162。flag28 已設，再進阿姆斯特丹酒館 E132→#181。 | E133 北海碼頭，費南德在主隊或卡米爾加入→#155。 |
| 地中海 |  #149 | E47 海雷丁已滅或被威壓→#175；E301→伊斯坦堡公會／城門→探遺跡 #8→E110→#182。 | E147 地中海碼頭，費南德在主隊→#156。 |
| 非洲 | #150 | E117 聖喬治、遺跡 #10 已探→#176；索法拉 E37/E38（埃斯皮諾沙滅亡或從屬玩家、非洲第一）→#183。 | E138 非洲碼頭，人物 #17 在主隊→#157。 |
| 印度洋 | #151 | E140 首名＋納哥普爾滅亡或被威壓→#177；E306→E307→E308，巴斯拉公會驗九種香料各一→#184。 | E141 印度洋旅館，費南德在主隊→#158。 |
| 東南亞 | #152 | E66/E67/E68 按局勢取 #185；E109 後持有白金 #41，麻六甲城門 E295→#178。 | E154 地區酒館後 E155 地區碼頭，卡米爾已加入→#159。 |
| 東亞 | #153 | 科爾夫村 #22 的 E338→#179；E59 或 E123→#186，兩路的勢力及事件條件不同。 | E151 東亞碼頭，費南德在主隊或卡米爾加入→#160。 |
| 新大陸 | #154 | E120 哈瓦那＋遺跡 #19 已探→#180；E64 首名＋埃斯康特處理→#187。 | E65 新大陸進港，費南德在主隊或卡米爾加入→#161。 |

規劃可重用 [劇情在隊判定](crew-proxy.md)；「已加入」可兼任有效地方提督，「在主隊」不能以已加入代替。北海、東亞、新大陸不需要兩位都收才能滿足合成 OR。提前估算跨區物件及港口權限；例如東南亞白金的已知途徑跨新大陸、非洲，鍊金術書只能開一港一格。

北海上游以 [更新版觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/data/event_all_triggers_2.json) 複核：Core `64abc277` 的 `required_events` 是零基完成位：公會 E288 要 `[286]`＝E287；交易所 E290 要 `[287]`＝E288 且貨艙有葡萄酒×2。[同版倫敦交易所正反對照](../../checks/core-lil-wine-gate/Program.cs)（`e288-direct`）固定 E287 完成、兩艙酒且沒有 #162；只改 E288 完成位。未辦公會：沒播 E290、酒 2 艙、現金不變；已辦公會：真播 E290、酒清零、即入金 8,000，兩者 t0。未跑北海勢力由 85 升至 700 的真局，不把預置條件當實航進度。染料 E132 的硬門檻是旗 #28（[FlagSetPasses](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Events/EventEngine.Trigger.cs) 解碼 `0x1CFFFFFF`），不是手上有某封信或旗 #27。若同入口先觸發一次性的 E131，再進酒館檢查 E132。

| 北海染料上游 | 能否新設旗 #28 |
|---|---|
| E28 | 玩家與克利福德的外交狀態**不等於 2**；勢力 #4、#7 均存在，且均**未**從屬玩家（前三個條件屬 c0，要求結果 0）。腳本 i260 設旗。 |
| E69 | 北海進港、克利福德滅亡、玩家北海影響力第一；**E63 已完成就不觸發**。E28 未完成才在 i30 設旗。 |
| E70 | 北海進港、克利福德從屬玩家、玩家北海影響力第一。E28 未完成才在 i118 設旗；若 E63 已完成，先依旗走歸還真證／地圖流程（i19–108）。 |

E63 本身要求 E28 已完成、克利福德仍存在，所以自然流程的 E70 **歸還支線不會重新設染料旗**。E63 驗的是每區「真證 OR 地圖」，E72 驗的才是七件真證均在手；歸還地圖不等於歸還真證。例：東南亞 E63 走地圖支線時收走 #159 並設旗 #21；E70 照旗 #21 還 #159，不會因此給真證 #152（後者對應旗 #22）。[Core 收回](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Events/EventWorldEffects.cs#L254) 清掉取得位並解除持物；[事件物件條件](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Events/EventConditions.World.cs#L17-L34) 看取得位或符合規則的裝備持有人，不看圖鑑紀錄。規劃時分開追蹤事件完成、世界旗、目前持有物，不用「曾拿到」代替。此段按 [觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/data/event_all_triggers_2.json)、[腳本](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/data/event_all_scripts_2.json) 與 [opcode 4.1](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Events/EventEngine.cs#L532-L540) 靜態核對；JSON `flag_test` 在 4.1 是測事件記錄，27→E28、62→E63，不是測世界旗。

東亞 #179 不能直接繞去科爾夫村 #22：E338 要世界旗 #34。先在大阪 #59 探遺跡 #18 並進港觸發 E113，再到設施 #11：E312 收米 #1 一格（缺貨時 E311 攔下），重進觸發 E313，同時交茶 #32、砂糖 #11 各一格，才得 20,000 並設旗 #34。缺任一商品可補貨重入，不會先設旗。E314 只是提示，非 E338 前置；之後到村 #22 才由 E338 給 #179。規劃時先備齊三貨，再比較順路取料；未驗最速路線。[觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/data/event_all_triggers_2.json)・[腳本](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/data/event_all_scripts_2.json)（`dd96b814` 靜態）。

東亞 #186 二選一，不在合成時補判：

- **杭州 E59：** 玩家東亞第一，李家 #3 滅亡或從屬玩家。此事件排除的是已完成 **E123**（觸發表的事件索引從 0 起算），不是 E122。 [同版雲端公開定點](../../checks/core-lil-hangzhou-e59/Program.cs)驗 5 例：#3 從屬時，己方 429 或與 #17 同 428 均觸發；427、只有同盟、或 E123 已完成均不觸發。平手案是這個固定對手編號順序，不等於所有平手都按玩家優先。正例只入手 #186、未拿 #179；不把造好的附庸當已跑政治攻略。
- **海上 E123：** 李家與庫恩商會 #16 都仍存在，且都未從屬玩家；陸上先完成東南亞 E49→雅加達 E50→E51→東南亞 E53，再接東亞 E55→杭州設施 #4 E149（須與庫恩結盟）→雅加達同類設施 E150→進港 E56。E53 另須普雷依拉商會 #15 滅亡、從屬玩家，或該商會在東南亞的影響力 **不等於 500**。不要提早滅／收李家或庫恩再指望走此支；先估算保住兩方並往返港口的成本，再比較杭州 E59。E123 是出海掃描，不是再進港；兩路均給 #186，沒有實跑路線天數。 [觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/data/event_all_triggers_2.json)・[腳本](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/data/event_all_scripts_2.json)・[掃描入口](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Events/EventEngine.cs#L247-L267)（靜態）。

  **選路與停損：** E123 未完成、李家與庫恩均存活未臣服，且能維持庫恩同盟、雅加達回訪另有必要區務時，保留 E123；不能因猜測會升第一就先毀掉其政治前置。若已見己方排名第一，李家也已滅或已從屬，才把 E59 計作可走，不把普通同盟當成從屬。E123 完成就停止追加 E59；反過來若李家或庫恩已被滅或收服，也不能再算 E123。普雷依拉的 500 是「不等於」而非「不高於」；[固定開局](https://github.com/enjoylyingflat2/uw4-game/blob/40d76c3990688ce34a3e1948e72ff348b1965b36/saves/newgame_2.json)為 566，無需刻意打到 500 以下才出發，後續以實際狀態為準。E123 尾端還會對庫恩轉交戰（[腳本](https://github.com/enjoylyingflat2/uw4-game/blob/40d76c3990688ce34a3e1948e72ff348b1965b36/data/event_all_scripts_2.json)第 255 指令，按 [Core 外交解碼](https://github.com/enjoylyingflat2/uw4-game/blob/40d76c3990688ce34a3e1948e72ff348b1965b36/src/Uw4.Core/Events/EventWorldEffects.cs#L382-L388)是狀態 2）。必需的交易／補給應在同盟仍有效時完成；若長期依賴庫恩商港，保留這段商路是改走 E59 的收益之一，但先算李家政治成本。這個尾端差異為讀碼，尚未實跑 E123 全程。

  **同錨點重算：** [航路表](https://github.com/enjoylyingflat2/uw4-game/blob/40d76c3990688ce34a3e1948e72ff348b1965b36/data/sail_routes.json)假設港口皆通行，杭州→大阪 1,900；若杭州辦 E149 後只為 E150 專程回雅加達再到大阪，杭州→雅加達 5,138 加其後 6,517，共 11,655，多 9,755 航線分。這是必須專程南返的情境；本來就去的航程不能全歸 E123。不是遊戲日數，也沒有估降伏或交易的收益。

非洲索法拉 #183：非洲第一＋埃斯皮諾沙滅亡走 E37；非洲第一＋埃斯皮諾沙**已從屬玩家**走 E38，普通同盟、降持股或從屬別家都不能替代。E36 完成與否只改演出，兩路都給物，不要求額外金錢、貨物或遊戲日；E138 合成時會收走兩件材料。[觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/data/event_all_triggers_2.json#L38-L40)・[腳本](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/data/event_all_scripts_2.json#L38-L40)（靜態）。

**證據與範圍：** 固定 Core `0132cf31779b143fb459e90da81ffb80f49471c4` 的 [觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/0132cf31779b143fb459e90da81ffb80f49471c4/data/event_all_triggers_2.json)、[腳本](https://github.com/enjoylyingflat2/uw4-game/blob/0132cf31779b143fb459e90da81ffb80f49471c4/data/event_all_scripts_2.json)。細節見[地中海](lil-mediterranean-proof.md)、[印度洋](lil-indian-ocean-proof.md)、[東南亞](lil-southeast-asia-proof.md)、[新大陸](lil-newworld-proof.md)、[結局](lil-ending-gate.md)。全七區的材料與合成入口已列，北海各路實際成本、東亞兩路實際時間、索法拉實際路線成本與 E63 後物件去向仍待對照；**未做同局通關或定點實測，不作速度成績**。

**瑪麗人情可提前，北海700仍是硬條件。** [真開局續航](../../checks/core-lil-opening-material/Program.cs)，Core `64abc277`、`london revisit wine mary`。阿姆斯特丹 t574 持 #181 後只花1,500買 #128 彩虹玻璃珠，不買 #162；南特簽8%付8,400、兩艙酒付920，真返倫敦 t2,292（水36／糧33、16人）。瑪麗兩輪酒共四杯30金，公開確認送禮，時鐘不前進；兩艙貿易酒及 #181 保留。北海只有85，未觸發 E287、E290，沒有 #174。人情可順路提早做，不能替代700。

**不把「北海好賺」預支到沒有交易權的港。** [真倫敦 t2,292](../../checks/core-lil-opening-material/Program.cs) 在接受瑪麗贈禮後，交易所按買賣要求先簽約，王宮又以克利福德獨佔拒絕、沒有報價。時間、金庫23,938和兩艙劇情酒均不變，無可驗購入量或實售，麗璐5%不能替代。此局倫敦不列交易收益，不否定有股可交易的其他北海港。#162 不當成 E290/E108 必要，不專程折返。模式 `london revisit wine mary london-market`。
