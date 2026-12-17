# W21｜休達往返可不可以提前或跳過？

2026-12-17；f65、華梅，唯讀，未開新局。這是新大陸、萊姆和非洲軍貨以外的一段獨立核對。

|必要步驟|不可重排／已重疊的工作|W21 實測|
|---|---|---|
|E268→E269|E268 可在任一地中海酒館、需勢力≥1000；E269 固定伊斯坦堡 T22 公會。勢力、雅典 #164、亞力山卓 E120/E121 與 #175 已在進 T22 前做。它們本身不開城門。|t9264 已過 E269|
|E106→E92|T22 出港才 E106 記日；E92 固定進休達 T12 街上，要求 E269（零基記錄268）。E92 i0 是唯一開旗17的腳本；未過 E269 先到休達不會先做完。|t9797，去程533刻|
|E93→E267→E91／#182|E93 需旗17，日期差須 <31；腳本 i35 唯一開 T22 城門位元11，初始該位元沒開。#164 只能過開門後 E267；進遺跡8才允許 E91。#182 初始 Home98、無座標、旗8；唯一直接取得是 E91 i12，公會買／運／尋寶都沒有這件的正常入口。|t10514，回程717刻，總1250刻＝26日2刻|
|E122→#156→#149|E122 雖可在地中海任一碼頭，仍查 #175/#182，W21 到港同刻就合圖。日誌 #182=False 是被合成消耗，不是沒拿。|t10716，#149|

來源：[華梅觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json)、[劇本表](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_scripts_3.json)（E92 i0 `0x00010011`、E93 i35 `0xa2160b01`、E91 i12 `0x30b60001` 的效果字各掃全306段）、[公會取得條件](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/GuildRequestRules.Generate.cs#L120-L176)、[設施入口](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/TownFlow.cs#L195-L215)及 [W21 原始日誌](wind-after-loan.log)。

**類似誤判一併更正：**倫敦 E255／E90 自身沒有 F4 的欄位，不等於能塞進還藥前。倫敦城門初始未開，華梅劇本唯一開法是 E261 i27 `0xa2000b01`，須自借藥已≥30日。原先推測的「提前做 E90、抵掉6日」撤回。

### 即使給非常寬的航速上限，也省不了25整日

早到 #164、改停港或換技術，都不能省掉上述兩個正常到港。依[兩港靜態座標](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/town_statics.json)與[真靠港半徑](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Sailing/SailingRules.cs#L642-L692)，從 T22 出港點到 T12 靠港圈最近點≥3815.08px，T12 出港點到 T22 圈≥3832.03px。合計至少7647.11px，已把轉向、地形、出入港、無風都視作免費。從1250刻省25日只剩50刻，需平均至少152.95px／刻。

用刻意過寬的上限檢查：不扣任何船重，官方[帆力式](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipRules.cs#L97-L110)給橫帆≤196、縱帆≤264；[自航公式](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Sailing/SailingRules.AutoSail.cs#L114-L154)即使5個能力都達500、全程順風、使相斥的0桅除數與最大帆力同時成立、划槳再加3，也只有 `floor(floor(2500*(floor(264/16)+floor(196/8))/400)/2)+3 = 128 px/刻`。這不是可配出的船，是高估速度用的上限。原生無寫入的[手航](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Sailing/SailingRules.cs#L524-L566)則按[風表](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/sail_tables.json)、[正常陣風](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/WeatherRules.cs#L93-L112)給全球最大風欄6＋常數6＋陣風1、水流≤7，放寬所有31艙都給槳及鷲像10%，也不超25px/刻。合法自航最低也要60刻；真地形只會更久，故絕不將這段報成可省25整日。這不排除在合法滿股水路上縮數日，但原線已在26日2刻內完成，不為此另開局。

**決定：否決跳過或大幅重疊該往返。** 仍保留 #164/地中海勢力在已必經的港完成。只有新正常事件能替代 E92/E93 或後續另發現可真移除長海段的順序，才重新開題。
