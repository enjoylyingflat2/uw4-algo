> **12/12 註記**：本文寫的 core-audit 版本已過時，本輪版本看 `README.md` 第四節。文中的 `ports.json`、`route_px.json`、`influence_towns.json` 沒有附上，地圖資料改看 `docs/DEV_GUIDE.md` 第七節。

# `uw4-game` 開發參考與資料索引

> 本文件彙整 `enjoylyingflat2/uw4-game`（`origin/core-audit` commit `1a71a75a`）中，設計速通演算法最常查閱的進度現況、Bot 進入點、資料檔結構、規則書目錄與 Core 關鍵公式，讓 Dot 不必從零翻遍整個遊戲倉庫。

---

## 一、七角驗收現況與卡點摘要

摘自 `uw4-game` `docs/reviews/core-audit/SEVEN_HERO_VALIDATION.md` 與 `SEVEN_HERO_STRATEGY_REVIEW.md`（四份完整通關帶均於含追加艙修正之 Core commit `687b2d2` 重播驗證通過；**目前 4/7 通過**）：

| 主角 | 狀態 | 驗收遊戲日 | 獨立重播動作數 | 關鍵備註／卡點 |
|---|---|---:|---:|---|
| **5 伍丁** | ✅ 通過（E114） | 9,754 | 344,489 | E88 必須真正消滅埃斯康特（#19）與瑪爾德納德（#18），不能只贏一戰；提早規劃兩勢力前置。 |
| **0 拉斐爾** | ✅ 通過（E168） | 14,936 | 497,681 | 科爾夫回程易卡逆風與補給，需注意續航改裝與航線（取道北海道可回）。 |
| **6 蒂雅** | ✅ 通過（E81） | 23,955 | 668,742 | D22,904 已集齊七證，多花 1,051 日處理埃斯康特前置與返航；卡拉卡斯可觸發 E81（E80 只是提示）。 |
| **1 赫德拉姆** | ✅ 通過（E158） | 26,684 | 895,622 | 六證後多花 8,612 日處理酒館情報、硫黃 10／木材 5／硝石 10 交貨與雅典買圖；改裝須保住 10 格硝石才跨洋。 |
| **2 麗璐** | ⏳ 六證未完賽 | — | 800,600（六證段） | 巴斯拉須同時保留 9 種香料（已修 Bot 改造砍貨艙回歸 `d10c227`）；東南亞另有白金解鎖、夥伴外派與勢力門檻。 |
| **3 華梅** | ⏳ 三證未完賽 | — | 634,005（北海證物段） | 已重播取得非洲、印度洋、東亞三證與北海巨石遺跡 #174；卡在 #181／E124 需**北海第一＋克利福德退場或臣服**（停點我方 815 vs 第一名 2,484）。 |
| **4 杏太郎** | ⏳ 五證未完賽 | — | 815,213（五證段） | E170 固定題已修；E62 暫收五證屬正常劇情，無法靠 E143 繞過新大陸；尚須實跑新大陸事件並消滅埃斯康特。 |

> **跨系統策略審查兩大優先改善點**（`SEVEN_HERO_STRATEGY_REVIEW.md`）：
> 1. **買貨與出港共用同一套航程與補給判定**：避免買貨時低估航程（例：蒂雅伯南布哥估 7.1 天買貨、出港實估 27.5 天被迫改道綠角虧損）。
> 2. **用「下一必要事件結束時的最低現金點」做現金流規劃**：不要寫死存到 100 萬或 200 萬才動；算進實際買貨、改造、補給、外交、投資與已成交回款，確保最缺錢那一刻不斷糧、不缺任務貨。

---

## 二、`Uw4.Bot` 程式進入點與模組結構

Bot 位於 `uw4-game` 的 `src/Uw4.Bot/`，進入點為 `src/Uw4.Bot/Program.cs`：

### 常用指令（在 `uw4-game` 根目錄執行）

```bash
# 1. 主線實跑（Phase 3/4 HTN 玩家）
dotnet run --project src/Uw4.Bot -c Release -- quest --heroes 3 --max-days 3650 --seed 101 --max-steps 250000 --minutes 3 --out artifacts/local-audit/maria.md --logdir artifacts/local-audit --record artifacts/local-audit/maria.json

# 2. 動作帶獨立重播驗證（確認 100% 一致、無狀態偏差）
dotnet run --project src/Uw4.Bot -c Release -- tape-replay artifacts/local-audit/maria.json

# 3. 查詢某事件反向依賴（必經前置事件與需求）
dotnet run --project src/Uw4.Bot -c Release -- deps <主角編號 0..6> <事件編號>

# 4. 靜態事件 DAG 審計
dotnet run --project src/Uw4.Bot -c Release -- audit --out artifacts/audit.md

# 5. 基礎生存測試（無主線規劃）
dotnet run --project src/Uw4.Bot -c Release -- survive --heroes 0,1,2,3,4,5,6 --days 730 --seed 1

# 6. Core 單元測試
dotnet test src/Uw4.Core.Tests/Uw4.Core.Tests.csproj -c Release
```

### 關鍵除錯與實驗環境變數（`Program.cs`）
- `UW4BOT_DEBUG=1`：記錄造船廠選單細節。
- `UW4BOT_TRACE_TOWN=<港名>`／`UW4BOT_TRACE_DEPART=<港名>`：靠港／出港寫入最近 40 步軌跡。
- `UW4BOT_TRACE_EVENTS=317,322`：每 25 天記錄雷達對指定事件的判斷。
- 對照開關：`UW4BOT_NOFOCUS=1`、`UW4BOT_NOTACK=1`、`UW4BOT_NOLEAN=1`、`UW4BOT_NOCAMPAIGN=1`、`UW4BOT_OLDNAV=1`、`UW4BOT_NORESERVE=1`。

### 模組架構（`src/Uw4.Bot/`）
- `Harness/`：`BotSession.cs`（與 `Uw4.Core` 互動核心）、`UiDriver.cs`、`CoreQueries.cs`、`ActionTape.cs`、`TapeReplay.cs`、`InvariantOracle.cs`
- `Graph/`：`EventGraphBuilder.cs`、`ConditionDecoder.cs`、`EffectDecoder.cs`、`DependencyClosure.cs`、`GameKnowledge.cs`
- `Nav/`：`SeaNavigator.cs`、`RouteDistance.cs`、`PassMap.cs`
- `Player/`：`BasePlayer.cs`（共用基礎玩家）、`TradePlanner.cs`（跑商規劃器，直接用 Core `PriceRules` 算價）、`PortManager.cs`（及 `.Deck.cs`/`.Refit.cs`/`.Proxy.cs`）、`NavalBattleController.cs`、`WarPower.cs`、`Goals.cs`
- `Quest/`：`QuestRunner.cs`、`QuestPlayer.cs`（及 `.Campaign.cs`）、`LiveEventRadar.cs`、`InfluencePlanner.cs`

---

## 三、主要遊戲資料檔索引（`uw4-game/data/`）

所有演算法都能合法讀取下列底層資料（12/12 起紅線改為 TAS 等級，可預看亂數，見 `README.md`）：

### 經濟、商品與商路
| 檔案 | 筆數／內容 | 用途 |
|---|---|---|
| `data/commodities.json` | **105 種**商品 | 商品名稱、類別、基礎價格、`GradeStep`（品級間隔）、`TradeFlags` |
| `data/town_statics.json` | **97 座**城鎮 | 座標、`SeaAreaId`、是否大港、**5 個特產槽**（商品 ID、`RequiredDev` 開放門檻、`BaseSupply` 基準補貨量） |
| `data/sea_area_prices.json` | **21 個**物價海域 | 各海域歸屬大區 `RegionIndex`（0..6）、各類商品基準物價與流行成長係數 |
| `data/town_geography.json` | 鄰港關係 | 流行擴散（每 3 日）與鄰接港口查詢 |
| `data/sail_routes.json` | **200 條**雙向航線、164 航點、7 大海區 | 自動移動航線圖與海區邊界 |
| `data/world_tiles.bin` / `world_cellclass.bin` | 世界地圖格網 | 陸地／沿岸／海域碰撞判定 |
| `data/climate_zones.bin` / `ocean_currents.bin` | 風向氣候與洋流表 | 季節風向（1–6 月／7–12 月兩層）與海流速度方向 |
| `data/supply_villages.json` | **24 處**補給村 | 座標、發現半徑規則與村莊編號 |

### 船隻、海戰、人物與寶物
| 檔案 | 筆數／內容 | 用途 |
|---|---|---|
| `data/ship_types.json` | 全船型常數 | 大小級別（0 小／1 中／2 大）、基礎耐久、必要水手基數、船體重量、預設 31 格艙室配置（含追加艙 21/22） |
| `data/ship_build_specs.json` | **39 種**造船規格 | 各港口可造船型、文化圈／發展度解鎖條件、預設帆裝與大砲 |
| `data/cannons.json` / `battle_tables.json` | 火砲與海戰常數 | 射程、威力、舷側倍率、裝填表 |
| `data/deck_rooms.json` / `deck_slot_layout.json` / `deck_abilities.json` | 24 種房型與能力門檻 | 甲板配員、能力門檻與加成規則 |
| `data/persons.json` / `forces.json` | 人物與勢力表 | 人物編號、基礎能力、勢力歸屬 |
| `data/items.json` | **208 件**寶物 | 裝備效果房型、加值、原產港、基礎價格、類別 |

### 劇情事件與開局存檔
| 檔案 | 內容 |
|---|---|
| `data/event_all_scripts_0..6.json` | 七位主角完整事件腳本指令（`event_number` 對應攻略「劇情 #N」） |
| `data/event_all_triggers_0..6.json` | 七位主角全部事件觸發條件（`required_events` 為 0-based `script_segment`＝`event_number - 1`） |
| `data/event_all_texts_0..6.json` | 七位主角事件台詞文本 |
| `saves/newgame_0..6.json` | 七位主角新局起始世界狀態 |

---

## 四、規則書目錄（`uw4-game/reference/`）

查證細部公式時優先對照 `uw4-game` 的 `reference/` 與 `src/Uw4.Core/`：

- **資料結構**：`reference/schema/world_schema.md`
- **交易與投資**：`reference/rules/trade.md`、`reference/rules/time.md`（月結／補貨／發展度／流行／年度明星商品）
- **造船與甲板**：`reference/rules/shipyard.md`、`reference/rules/deck_personnel.md`、`reference/screens/deck/deck_overview.md`
- **航海與探索**：`reference/rules/pier_sail.md`、`reference/rules/pier_cargo.md`、`reference/rules/sea_search.md`
- **海戰、攻港、白兵、一騎討與拖船**：`reference/rules/naval_battle.md`、`reference/rules/encounter.md`、`reference/rules/boarding.md`、`reference/rules/duel.md`、`reference/rules/w47_monster_siege_ending_truth.md`、`reference/rules/w50_se_towing_settle_truth.md`、`reference/rules/w51_tow_flee_exp_diplo_truth.md`
- **設施、酒館情報與計謀**：`reference/rules/town_facilities.md`、`reference/rules/tavern.md`、`reference/rules/guild.md`、`reference/rules/inn.md`
- **NPC 艦隊與地方艦隊**：`reference/rules/npc_fleets.md`、`reference/rules/npc_autobattle.md`、`reference/rules/w48_proxy_ui_ending_truth.md`、`reference/rules/w64b_proxy_trade.md`
- **事件引擎**：`reference/rules/event_engine.md`
- **Core 審查與實跑紀錄**：`docs/reviews/core-audit/SEVEN_HERO_VALIDATION.md`、`SEVEN_HERO_STRATEGY_REVIEW.md`、`PRIORITY.md`、`trade-loop-research.md`、`trade-affordability.md`

---

## 五、已查證的 Core 關鍵規則公式速查

全部經由 `uw4-game` `origin/core-audit`（`1a71a75a`）C# 原始碼直接核對：

1. **商業／軍事投資單價與月結**（`InvestmentRules.cs`、`PalaceRules.cs`、`TownEconomyRules.cs`）：
   - 商業投資每 1% 單價：`max(1, 商業發展度 ÷ 2)`；單次最多 20 格；需已持 ≥1% 才即時改佔有率（0% 時只進投資池）。
   - 軍事投資每 1% 單價：`max(1, 武裝發展度 ÷ 2)`（拉斐爾打八折）。
   - 投資池於**下月 1 號**換算發展度；獨佔 100% 港換算單價減半（`step = 10` 對比 `20`），且月底可收稅 `⌊商業發展度 ÷ 10⌋`（好景氣 ×1.5、不景氣 ÷2）。
2. **佔有率擠壓與敵方本據地保底**（`TownShareRules.cs`、`PalaceRules.cs`、`PalaceRules.Extended.cs`）：
   - 一般投資僅能擠「交戰中（外交狀態 2）」勢力；非交戰勢力加起來最多 100%。
   - 0% 港簽王宮／總督府合約時，若敵方 100% 獨佔、三格已滿或合計滿 100% 會拒簽；須靠攻港開城、推薦信／介紹信、酒館計謀或大量賣流行品破口。
   - **本據地保底**：目標勢力「目前本據地（`CapitalTownId`）」的佔有率保底為 `CountActiveFleets(forceId)%`（現役艦隊數＝0 時保底為 0%，可買到 100%）。
3. **海域勢力值公式**（`TownShareRules.cs`、`TownEconomyRules.cs`）：
   - 佔有率變動 `Δ%` 時：`Δ勢力值 = ⌊(商業發展度 + 武裝發展度 + 1000) × Δ% ÷ 2000⌋`。
   - 月初發展度增加 `ΔDev` 時：依佔有率加 `⌊佔有率 × ΔDev ÷ 2000⌋`。
4. **攻港開城**（`NavalBattleRules.Siege.cs`、`NpcFleetRules.AutoSiege.cs`）：
   - 交戰中靠近敵方 100% 獨佔港 `< 128` 世界像素觸發砲擊戰；開城時原佔有各勢力扣 `12 ÷ 勢力數`（獨佔港 100%→88%），玩家在剩餘佔有勢力格 `< 3` 時得 **+10%**。
5. **海戰勝負佔有率增減**（`NavalBattleRules.Loot.cs`）：
   - 玩家勝／敗時，對所有「存活且交戰中」敵勢力，在戰場周邊 `|dx| ≤ 3333 && |dy| ≤ 3333` 已開港，敗方各港 **−2%**、勝方（若該港有份額）**+1%**。
6. **造船與追加艙限制**（`RemodelSession.cs`、`ship_types.json`）：
   - 單船上限：水兵室 ≤ 4、砲台 ≤ 4、貨艙 ≤ 5；物資倉庫 ≥ 2。
   - 追加艙數量：小型船 0 格、中型船 **1 格**（格 24）、大型船 **2 格**（格 24、30）；可改水兵／物資／貨艙，**不可改砲台**。
7. **白刃拖船與地方艦隊**（`NavalBattleRules.Loot.cs`、`ProxyFleetRules.cs`）：
   - 僅主角 1（赫德拉姆）與主角 4（杏太郎）可拖回俘獲敵船，靠有造船廠的港自動入塢；海戰戰敗或撤退會遺失拖船。
   - 地方艦隊需押金 100,000 金、非主角且艦長室統率力 ≥ 150、本城船塢有船，最多 6 支（艦隊 63..68）。
8. **七片海霸者之證固定 8 候選座標**（每次新局隨機抽 1 處，開圖看紅叉搜索）：
   - 詳見 `guides/2_麗璐.md`、`guides/3_華梅.md`、`guides/4_杏太郎.md` 第五節（七位主角共用同一組每海 8 座標表）。
