# 交接前檢核報告（Pre-Handoff Review）

- **檢核對象**：`D:\UW4_ALGO`（`enjoylyingflat2/uw4-algo`，分支 `main`）
- **對照基準**：
  - `D:\UW4_GAME` 遠端分支 `origin/core-audit`（commit `1a71a75a`；七角驗收四份通關帶重播基準 `687b2d2`）
  - `D:\dk4hd` 攻略網站原始資料（`src/data/*.json`、`content/heroes/*.mdx`）
- **檢核結論**：**有條件可交接（文件與資料本身已就緒，但須主人先確認「Dot 存取 `uw4-game` 權限與 .NET 執行環境」及「兩名 Dot 分工」後才能正式開工驗證）。** 詳見第五節。

---

## 一、本次修改與補充項目

### 1. 修改既有檔案
- **`PLAYBOOK.md`**：
  - 修正語音辨識錯字：第 16 節「等到**排**得出地方艦隊時」→「等到**派**得出地方艦隊時」。
  - 完整保留主人原意，在 10 處關鍵遊戲規則旁加註「查證：…」與 `Uw4.Core` 檔案／函式依據（見第二節總表）。
- **`README.md`**：
  - 在文件索引表補上新增的 `docs/HERO_STARTING_STATES.md`、`docs/UW4_GAME_REFERENCE.md`、`docs/HANDOFF_REVIEW.md`。
  - 補註目前 `core-audit` 對照 commit（`1a71a75a`／重播基準 `687b2d2`）及定版前試跑的前提條件。
- **七份主角攻略（`guides/0_拉斐爾.md` … `guides/6_蒂雅.md`）**：
  - **全部 7 份**：移除本機 Windows 路徑 `D:\UW4_GAME\data\...`，統一改為 GitHub 倉庫 `uw4-game` 的相對路徑 `data/event_all_scripts_{N}.json`。
  - **0、1、5、6（網站全文版）**：
    - 修正「卡住時的檢查順序」第 1 點誤指「第四節」→ 改為「第三節」（這四份只有一～三節）。
    - 移除 29 個失效的網站相對圖片連結（`![...](/img/...)`，已驗證 `D:\dk4hd\public\img\` 並無這些檔案）。
  - **`0_拉斐爾.md`**：統一初始船名（HD 正名「卡魯提拉」，註記網站舊稱「卡特拉號」）；補充譯名對照（`漢斯` #87 與 `米哈易爾` #88 的區分、`乙鳳`/`梨花`、`京城`/`漢城`）；**加註夏洛特愛情線為可選支線、非 E168 結局必要條件**。
  - **`1_赫德拉姆.md`**：
    - 修正未轉換 ID：`易斯卡：根據地 -1。…擋住 —。` → `無根據地（印度洋海上勢力，資料值 -1）…擋住 【貴霜朝的大盤】`。
    - 修正內部矛盾：左軌「老舊的羊皮紙」觸發門檻由誤寫 `北海勢力值達 1000` 改為實測正確值 **`700`**（與同檔開局流程及 HD 劇本一致）。
    - 修正錯誤地圖名：伊斯坦堡岩窟村莊地圖旁誤寫的 `（黃金寺地圖）` 改為 `（伊斯坦堡岩窟村莊地圖）`。
    - 修正錯字與截斷：`科魯羅（麻六甲入）` → `科魯羅（麻六甲入隊）`；`科爾夫進行城門探索` → `進村探索（補給村沒有城門）`；`運送 5 艙洋槍出總督府` → `開王宮`；統一 `賽拉` → `塞拉`。
    - **加註阿布哈茲建港為支線、非 E158 結局必要條件**，並補上 E158 真正的必要條件（打敗易斯卡回王宮覆命＋七證到齊進任一港 E85）。
  - **`2_麗璐.md`、`3_華梅.md`、`4_杏太郎.md`**：補上 HD 譯名對照表（`漢城`/`京城`、`梨花`/`乙鳳`、`亞歷山卓`/`亞力山卓`、`令`/`林·森`）；修正 `4_杏太郎.md` 第 59 行標點拼貼錯字 `。，也擋住`。
  - **`5_亞伯拉罕.md`**：
    - 修正未轉換 ID：`佐伯家：根據地 98` → `無根據地（東南亞海上勢力，資料值 98）`。
    - 修復斷裂段落：刪除第 352 行多餘空句號 `。`；補全第 530 行截斷的 `阿芝莎（。`（依 `crew.json` 補完整條件）；修正第 555 行重複字「三位夫人伍丁決定」。
    - 釐清納哥普爾「16 天」與「最久 28 天」合約說法（對應 E59～E74 共 16 個破產事件階段）。
    - **加註 E114 結局僅要求 E113（七證齊進巴斯拉以外港口）**，納哥普爾與埃斯皮諾沙非結局直接前置。
  - **`6_蒂雅.md`**：
    - 補齊埃斯康特軍與瑪爾德納德軍空白的「擋住 —」說明。
    - 修復第 226 行斷裂句子 `出港後柳科對話昆畢製成的披肩】）`。
    - 修正內部矛盾：圖魯維無血收伏條件由誤寫 `20% 以上` 改為 HD 劇本 E59 位元組碼驗證值 **`30% 以上`**（三港里加／哥本哈根／斯德哥爾摩各 30%）。
    - **修正重大結局地點遺漏**：結局觸發港由僅寫 `波多韋羅` 改為 **`波多韋羅或卡拉卡斯`**（依 `event_all_triggers_6.json` E81 與七角驗收通關帶），並加註釜山／淡水／江戶／卡拉卡斯建港皆為速通可略過的支線。
    - 統一錯字：`乙風`→`乙鳳`、`阿芝沙`→`阿芝莎`、`傑那斯`→`傑拿斯`。

### 2. 新增檔案（`docs/`）
- **`docs/HERO_STARTING_STATES.md`**：七位主角開局狀態總表（原始存檔與開場劇情後的資金、初始船與艙位、佔有率、初始夥伴、特殊規則、六維能力、七角最小結局條件表、HD 譯名對照表）。
- **`docs/UW4_GAME_REFERENCE.md`**：七角驗收進度與卡點摘要、`Uw4.Bot` 進入點與指令／開關、商品／商路／港口／船型／事件資料檔索引、`reference/` 規則書目錄、已查證 Core 公式速查。
- **`docs/HANDOFF_REVIEW.md`**：本檢核報告。

---

## 二、`PLAYBOOK.md` 規則查證總表

全部對照 `uw4-game` `origin/core-audit`（`1a71a75a`）`src/Uw4.Core/` 與 `data/`：

| 編號 | PLAYBOOK 說法 | 查證結論 | Core 原始碼依據 |
|---:|---|---|---|
| 1 | 開戰時才能用錢買對方佔有率 | **正確（有兩項實作條件）**：一般商業／軍事投資（`applyDiplo=false`）只在**已持 ≥1%** 且**交戰中（狀態 2）**能擠他方；若該港為 **0%**，商業投資只進投資池，王宮合約在敵獨佔／三格滿／滿 100% 時開戰也拒簽，須先靠攻港、推薦信／介紹信、計謀或流行品破口。 | `InvestmentRules.cs:ExecuteCommercialInvest`、`TownShareRules.cs:ApplyIncrease`、`PalaceRules.cs:ExecuteContract`、`PalaceRules.Extended.cs:ExecuteLetter` |
| 2 | 打掉獨佔港口的砲擊可拿到 10% 佔有率 | **正確（附條件）**：交戰中靠近已發現的敵 100% 獨佔港 `< 128` 像素會遭砲擊並進攻港戰；打到城防歸 0 或跌破門檻過開城骰即開城，原佔有各勢力扣 `12 ÷ 勢力數`（獨佔港 100%→88%），玩家在剩餘佔有勢力格 `< 3` 時得 **+10%**。 | `NavalBattleRules.Siege.cs:FindAttackingPort`、`PortSurrenders`、`NpcFleetRules.AutoSiege.cs:TownCaptured` |
| 3 | 初始母港有保護，買不到 100% | **有條件修正**：鎖住的不是「初始母港」，而是該勢力**目前的本據地（`CapitalTownId`）**，保底＝**該勢力現役艦隊數（`CountActiveFleets`）%**。遷都則保護跟著新本據地走；若敵方現役艦隊歸 0，本據地保底亦為 0%，可直接買到 100%。（另 `IsProtectedHomePort` 是保護玩家主角的新興港，不同機制。） | `TownShareRules.cs:ApplyIncrease`、`CanInvestShare`、`IsProtectedHomePort` |
| 4 | 追加艙（右下角萬用格）可改成貨艙 | **正確（數量依船體大小）**：只有**大型船**有 2 個追加艙（格 24、30），**中型船只有 1 個**（格 24），小型船無。可轉水兵／物資／貨艙，**不可改砲台（房型 8）**；單船貨艙上限 5、物資倉最少留 2。 | `RemodelSession.cs:CycleRoom`、`data/ship_types.json` |
| 5 | 一次投滿 100% 比較省 | **正確**：投資單價為 `max(1, 對應發展度 ÷ 2)`（拉斐爾軍事打八折），投資池要到**下月 1 號**才轉發展度；同月投滿全程用低發展度計價，且獨佔 100% 下月初轉發展度單價減半（`step 10 vs 20`）並可收月底稅收。 | `InvestmentRules.cs:CalcInvestRange`、`PalaceRules.cs:MilitaryStep`、`TownEconomyRules.cs:ConvertTownInvestAccum` |
| 6 | 發展度提升會開新特產 | **正確（有條件）**：僅看**商業發展度**（`EconomyDev >= RequiredDev`），且只會開啟 `town_statics.json` 預設 5 個特產槽內未開放者，不會憑空產生表外商品；發展度續增亦提升品級（5→1）與補貨量。 | `SpecialtyRules.cs:IsSpecialtySlotOpen`、`TownEconomyRules.cs:ConvertTownInvestAccum` |
| 7 | 自動／手動航海影響橫帆與縱帆選擇 | **正確**：自動移動逆風看 `縱/24 + 橫/40`、順側風看 `縱/16 + 橫/8`；手動帆角 43..213 推力僅吃縱帆。 | `SailingRules.AutoSail.cs:AutoSailBudget`、`SailingRules.cs:CalcShipRawSpeed` |
| 8 | 海戰船不裝船首砲、船尾砲 | **正確**：船首／船尾開火倍率固定 `1`，遠低於舷側多砲艙齊射，卻共用同一組裝填計時器，裝設反而浪費整輪裝填。 | `NavalBattleRules.cs:FireShipGunAt` |
| 9 | 舵輪手會被拉進單挑；不排轉彎慢 | **正確（區分觸發路徑）**：旗艦對旗艦直接單挑只看水兵室→甲板→主角；但**白兵畫面（艙位 4..30 可出戰人數 ≥ 4 才開）**會隨機從艙位 4..30 抽人進領頭單挑，舵輪室就在艙位 8。不排舵手時 `MaxTurn()` 僅剩船型加值（大船每 tick 轉 2 格）。 | `NavalBattleRules.Contact.cs:DuelChampion`、`BoardingScreenRules.cs:Roster`、`SailingRules.cs:MaxTurn` |
| 10 | 赫德拉姆、杏太郎白刃戰可拖船 | **正確**：限定 `ProtagonistId is 1 or 4`，靠有船廠之港入塢；戰敗或撤退會遺失拖船。赫德拉姆另有 10% 船價國家賠償金。 | `NavalBattleRules.Loot.cs:TowCapturedShips`、`DockTowedShipsOnArrival`、`LoseTowedShipsOnDefeatOrRetreat` |
| 11 | 威壓需副官能力與當地霸者之證 | **正確**：旗艦外交官（職位 1）說明力 ≥ 200、持有該大海域霸者之證，且目標無宗主。 | `SchemeRules.cs:LetterMenu` |
| 12 | 海戰打輸會掉佔有率 | **正確**：戰敗時對每個存活且交戰中敵勢力，戰場周邊 `|dx| ≤ 3333 && |dy| ≤ 3333` 已開港，玩家各 −2%。 | `NavalBattleRules.Loot.cs:SettlePlayerBattleShares`、`ApplyDefeatSeaInfluence` |
| 13 | 寶物情報鏈沒找就不給下一個 | **正確**：同大海域若有已傳聞未取得之裝備寶物（`(Flags & 3) == 1`），不派發下一個。 | `TavernCargoRules.Rumors.cs:TryTreatEquipmentRumor` |
| 14 | 地方艦隊需領導力 150 | **正確**：需押金 100,000、非主角部下且艦長室統率力 ≥ 150、本城船塢有船，上限 6 支。 | `ProxyFleetRules.cs` |
| 15 | 杏太郎在大阪買戰鼓加劍術 | **正確**：大阪售【戰鼓】（#89，2,500 金），水兵室生效、劍術 +15。 | `data/items.json`、`DeckRules.Equipment.cs` |

---

## 三、發現的「大問題」（已修正或須注意）

1. **【已於文件修正】四份網站全文攻略把「可選支線」寫成「結局必要條件」**：
   - `0_拉斐爾`（夏洛特愛情線）、`1_赫德拉姆`（阿布哈茲建港）、`5_亞伯拉罕`（寫稱結局須滅四勢力）、`6_蒂雅`（僅寫波多韋羅而漏寫卡拉卡斯、且未標示四座新港建設可選）。若不標明，Dot 照做會多浪費數百至數千遊戲日。已在四份攻略與 `docs/HERO_STARTING_STATES.md` 明確標註最小結局條件。
2. **【已於文件修正】本據地保底與 0% 港開戰投資的誤解風險**：
   - 若 Dot 照原字面把「初始母港」寫死成特例，敵人遷都後會誤判；若 Dot 以為開戰就能對 0% 獨佔港直接簽合約／投資，會不斷被拒簽卡死。已在 `PLAYBOOK.md` 與 `docs/UW4_GAME_REFERENCE.md` 補齊精確規則。
3. **【已於文件修正】攻略內多處本機路徑、未轉換 ID、矛盾數字與截斷段落**：
   - 包含 `D:\UW4_GAME\...` 本機路徑、赫德拉姆 `根據地 -1` 與倫敦公會 `700 vs 1000`、伍丁 `根據地 98` 與截斷的阿芝莎段落、蒂雅圖魯維 `20% vs 30%`、29 個失效 `/img/...` 連結。已全數修畢。
4. **【待主人解決——最大阻塞風險】`uw4-algo` 尚未掛載 `uw4-game` submodule，且未確認雲端 Dot 能否存取 `uw4-game` 與執行 `.NET`**：
   - `README.md` 要求 Dot 執行 `dotnet run --project src/Uw4.Bot` 與 `tape-replay` 並附上種子天數與重播結果，但兩個 Dot 在雲端只能看 GitHub。如果 Dot 沒有權限讀取私人倉庫 `enjoylyingflat2/uw4-game`，或雲端沙盒沒有 `.NET` SDK／無法編譯執行 `Uw4.Bot`，Dot 只能做靜態策略設計，無法照 `README.md` 實跑驗證。

---

## 四、還有哪些疑問需要主人回答

1. **雲端 Dot 的倉庫權限與執行環境**：
   - 兩個 Dot 除了 `enjoylyingflat2/uw4-algo`，能不能存取同為私人倉庫的 `enjoylyingflat2/uw4-game`（特別是 `core-audit` 分支）？
   - Dot 的雲端環境能否安裝／執行 `.NET` 來跑 `Uw4.Bot` 與重播，還是 Dot 只寫演算法 PR、由本機或 CI 幫忙代跑成績？
2. **`uw4-algo` 的程式碼組織與分工**：
   - 兩位 Dot（`dot-a`、`dot-b`）具體各負責哪幾位主角？（例如：一人負責已通關 4 角優化、一人負責未通關 3 角攻略；或依角色類型切分？）
   - 演算法程式碼要直接寫成 `uw4-algo` 內獨立 C# 專案（等 submodule 鎖定後引用 `Uw4.Core`），還是以 patch／獨立策略模組對接 `Uw4.Bot`？目前 `uw4-algo` 內尚無程式碼骨架或介面規範。
3. **Core 定版與盲測種子時程**：
   - `core-audit` 剩餘 3 角（麗璐、華梅、杏太郎）驗收預計何時完成並打 tag 鎖進 submodule？定版前是否接受 Dot 直接拿 `core-audit`（`1a71a75a`）當試跑基線？
   - 正式比較用的盲測種子數量與評分彙總方式（例如七角平均天數、中位數或各角分開計）是否要先定案？

---

## 五、最終交接判斷結論

- **就「文件與知識庫品質」而言：可以交給 Dot 開始閱讀與設計策略。**
  - `PLAYBOOK.md` 已逐條查證 Core 並修錯字；七份攻略的錯字、截斷、未轉換 ID、矛盾門檻、失效圖片、本機路徑與速通必看支線區分已全部修妥；開局狀態、七角驗收現況、資料檔索引與 Core 公式速查也已補齊在 `docs/`。
- **就「完整開工（寫程式＋實跑＋重播驗收）」而言：尚不能直接無阻開工，還缺主人拍板兩件事**：
  1. 確認 Dot 能否存取 `enjoylyingflat2/uw4-game` 並執行 `.NET`（或提供 CI／代跑機制與程式碼介面骨架）；
  2. 指派 `dot-a` 與 `dot-b` 的明確主角／任務分工。
