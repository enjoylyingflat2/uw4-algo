# 航行與補給

**規劃輸出：** 能否出港、每段估時、逐船水糧／疲勞、下一個可補給／修船／招募的點。面板天數不能代替安全航程。

## 出港前的共用檢查

1. 每艘現役船至少 1 名水手；0 是原版硬擋。低於應需員只是警告，但不能拿滿員航速估時。
2. 自航另需水、糧各正、目的港已知且非本港、旗艦測量室和艦長室有人，以及起終港與沿途港具正股。手動替代是另一個航程，不沿用自航時間。
3. 對固定船員、無鼠患與損失的可信保守航程 `T`，從 `t0` 出發跨午夜 `N=floor((t0+T)/48)−floor(t0/48)`；基本情境每船日用上界 `d=ceil(crew/10)`。全隊水、糧各至少 `1+N*Σd` 才不在抵達前歸零；逐船各至少 `N*d` 才不用借。這是模型的拒絕門檻，不是有天候與事故時的安全保證。
4. 沒有可信航時或已證能停的補給點，不用面板天數充當驗收；先把航線切成能量的合法段，補給不足就不承諾走該直渡。相位可差一個午夜，不靠壓線當容錯。

## 可出港與可到達

- 任一艘船 0 水手禁止出港；缺員、待修、疲勞或低補給都是 `PierRules.DepartureCheck` 的警告，不是硬擋。原版倫敦案例顯示剩 0 天仍可出港，不代表能安全到港。
- 自動路線的可通過港要有己方正持股。路網優先項是表內距離，不是航行天數；手動航法另外算。見 `SailingRules.AutoSail.cs:IsPassableForPlayer,AutoSailPath`、`SailRoutes.cs`。

**開局實測：航線圖能點，不等於能自動出港。** 雲端 Core `0a56b8ebe06cff37a8624a447109c6e0e8a4d836`，拉斐爾於第 48 tick 在里斯本補足水糧後，休達是唯一自航候選，港口面板的「自動移動」也可按；但測量室空著，確認後出現訊息 #705、仍留在航線圖。同 tick 可改手動出港。規劃器應先檢查測量員與艦長已就位，再採用自航時間；不能把已知港、有持股和介面按鈕當成可行。見 [Core 確認流程](https://github.com/enjoylyingflat2/uw4-game/blob/0a56b8ebe06cff37a8624a447109c6e0e8a4d836/src/Uw4.Core/Flow/PierFlow.cs#L221-L253)。

重現：[固定開局測例](../../checks/core-raphael-opening-no-buy/Program.cs) 按現有入口以 `-p:Uw4GameRoot` 建置，執行 DLL 時在 Core 路徑後加 `--check-autosail`。原手動與自航拒絕後手動兩條均通過；未移動船隻、未測到港時間、未跑新種子。

## 估時

`AutoSailBudget` 每 tick 以旗艦×2、其餘×1分別平均四帆力後取整。令橫帆合計 SQ、縱帆 LA，風減航向取 0..255；96..160（含端點）用 `LA/24+SQ/40`，其餘 `LA/16+SQ/8`。結果再乘旗艦人員有效能力、經兩次整除及桅數修正；划槳限疲勞<50 或戰中，缺員按即時有效水手降速，最低 4 像素/tick。細算保留原順序，48 ticks = 1 日；有節點時須分段處理餘額和整數座標，不能用總路程除平均速度。

**靜態對照：** SQ240／LA96、能力合計800、2桅、3船中2艘有划槳室、必需120人、疲勞49：滿員非逆風20、逆風7 像素/tick；60人為15/5。固定無岔水平560像素的粗估為總 28/80 或 38/112 ticks；只驗公式，非對實際到達時點的保證。

自動步進只用當前風向，不把晴／暴風直接乘進航速。800×800 海格、半年季節和風偏移可改逆風分類；每步先過世界時鐘再走船，所以午夜斷糧可在位移前取消自動航行。輸出分開記「無干擾估時」和「遇敵、風暴磨損、物資耗盡能否續跑」。見 `SailingRules.ConditionsAt`、`OceanFlow.cs`、`SeaHazardRules.cs`。

**自動抵達邊界：** [`AutoSailTick`](https://github.com/enjoylyingflat2/uw4-game/blob/df589d12e05e0310e9b1ba2cd5129d680f414112/src/Uw4.Core/Sailing/SailingRules.AutoSail.cs#L164-L225) 到達終點和中繼點不同。給定 A=0、中繼 B=10、終港 C=30，每 tick 固定配額10：第1 tick 配額恰好扣完，目標換 C、位置仍0；第2 tick 按對 B 的距離算已走10，立刻對齊 C 並寫到港。用普通插值會錯算3 ticks。這是定點例，不是實港測速。

**可呼叫：** [`AutoSailBudgetProjection.Evaluate`](../../calculators/AutoSailBudgetProjection.cs) 算單 tick 的自航預算。雲端 `dotnet run --project checks/auto-sail-budget/Smoke.csproj -c Release` 7 項全過，涵蓋逆風 96／160 邊界、人力減半、疲勞 49／50、划槳與逐帆取整。程式對照的 Core 檔在 `dd96b814` 與 `ca9c21d2` blob 相同。這不是到港時間；沒有執行 Core 航行或新種子。

### 手動另算，速度不可直接和自動數字比較

手動用**旗艦**帆力和即時水手；算風速、帆角與潮流，自動不吃同一套。Core 的帆力裁減取航向與風向直接相減的絕對值，不是環形最短角。潮流改速率，不直接加橫向位移；先沿船頭移動／碰岸，才轉舵。手動為 128 細像素／世界像素，自動用世界像素，換成實際到達目標的 ticks 再比較。源碼見 [`SailingRules.cs:CalcShipRawSpeed`](https://github.com/enjoylyingflat2/uw4-game/blob/406c4401e01aede53cb5da37d3929aab1d857977/src/Uw4.Core/Sailing/SailingRules.cs#L494-L562)。

定點手算：東向、同風向，旗艦前橫帆32、後縱帆16，風速8、帆角0、全帆且無划槳／缺員／特性修正；無潮368、潮流12同向374、反向362 細像素/tick，均不橫移。換帆角64、原同向潮時降至102。此例未實測。

## 補給

**村落不是航線的隱含補給。** [停靠判定](https://github.com/enjoylyingflat2/uw4-game/blob/8a3b73fc8ac56d461442b240f7e14d581ec1b3dd/src/Uw4.Core/Rules/SupplyVillageRules.cs#L69-L100)要求已發現且距村中心 ≤32；本步初發現不是同一步的停靠候選。伍丁跨洋表 #161 的折線距最近村約 476，不能當作本線固定補給，必須另算偏航與停靠。詳見[五條跨洋候選](wooding-proof-graph.md#跨洋比到達同一作業區不比哪一段海最短)。

- `PierRules:SailableDays` = `floor(min(全隊水,糧)×10/水手)`；每物資艙 100 空間。港口水價、饑荒糧價另計。
- `FleetDailyRules:ConsumeDailySuppliesAsync,Deduct` 先扣本船，缺口先標記，再依槽序借。已實測：三艘各20水手，水／糧分別 [0,6,6] 時，換兩艘供應船的槽序令剩餘從 [0,2,4] 變 [0,4,2]；均配 [4,4,4] 則剩 [2,2,2]。三案面板都 1 日，不均配多 3 疲勞。
- `SupplyVillageRules:Supply,MenuItems` 把每船水、糧各覆寫成 50×物資艙，不是相加。村莊補給、住宿、修理和招募是分開的，路線不能把它們視為同一服務。

**可呼叫的逐日補給：** [`DailyProvisionProjection.Evaluate`](../../calculators/DailyProvisionProjection.cs) 以各船當日需求量為情境輸入，模擬逐船扣水糧、向同隊借、鼠患扣糧，分開回傳「本船用前不足」與「借完仍有缺口」。前者影響疲勞的加項，不等於完整疲勞預測。`dotnet run --project checks/daily-provisions/Smoke.csproj -c Release` 在雲端 6 項全過，含對照既有不均配狀態、鼠患先後和在港不扣。未重跑 Core；消耗需求的合法分布、實際航時和天候另算，不讀正式局 RNG。

**單步位移可呼叫：** [`AutoSailMovementProjection.Evaluate`](../../calculators/AutoSailMovementProjection.cs) 以已按航向排序的節點、目前位置、目標索引與單 tick 預算算出新座標、下一目標、是否到達本段終點（不是已停泊）。雲端 8 項獨立檢查全過；另抽取 `dd96b814` 的原 `AutoSailTick` 和 `OriginalMath`，替換世界、風與 UI 依賴，以 2 個邊界例和 6,000 個固定生成的座標例逐值對照，位置、到達和目標索引全符。這不是遊戲種子或完整 Core 海程；多港停泊、天候中斷與總天數尚未驗。

**固定條件航段：** [海上流程](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Flow/OceanFlow.cs#L505-L580) 先推世界 tick，跨午夜先扣水糧，再檢查任一全隊存量是否歸零；歸零會取消自航，實際流程可能改走手動移動，不能推成原地不動。到航段終點不等於停泊；[後續流程](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Flow/OceanFlow.cs#L600-L685) 可能接下一段或先詢問、掃描劇情，再停港。

[`FixedAutoSailLegProjection.Evaluate`](../../calculators/FixedAutoSailLegProjection.cs) 串接已知的逐 tick 移動配額及外部提供的午夜用量。例：從 tick 46 開始，終點距 8、兩步各 4、一艘水糧各 50，無耗量加減的 20 名船員每日各用 2（[每日用量](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/FleetDailyRules.cs#L119-L135)）；tick 47 走 4 不扣，tick 48 先扣成各 48，再走到終點。若起水只 2，tick 48 先耗盡，終點不算自航抵達。資料不足即停止估算，不猜後續。六項獨立檢查，未執行完整 Core 的港間場景；未估風、遇敵、疲勞、補給港或完整到港時間。

**完整 Core 定點對照（`dd96b814`）：** [公開入口測例](../../checks/core-auto-sail-midnight/DotBPublicAutoSailMidnightTests.cs) 在 Windows 獨立副本載入既有存檔的複本，將最後一段設在午夜前，透過 `GameSession.Submit(SailStep(1))` 走原版模式，兩例通過。不開新局、不改正式存檔。tick 415487→415488：水糧 500/500→446/450，倫敦 #0 抵達港 #1 並等待確認停泊；水糧 5/500→0/450 時，同一 tick 取消自航，未標為抵達。這對照了「扣水糧、檢查耗盡、抵達」的順序，不是從港起航到終點的實測時間，也沒有預測該局耗用亂數。

[跨洋最後一格公開入口](../../checks/core-transatlantic-midnight/Program.cs)在 Core `c17515f841bbe2a754c42de5437ee9ce473d0892` 雲端通過兩例：用赫德拉姆 81 人的固定單船，臨哈瓦那、剩 1 水，tick 46→47 時維持 1 水、走自航抵達 #61；只改開始相位，47→48 時水先扣為 0，航線取消、未標抵達。驗到共用的午夜順序，不是跑完整跨洋或驗伍丁原配艙可達。重現：只在固定 Core 的獨立副本中，將測例放入 `src/Uw4.Core.Tests/Unit/`，再跑 `dotnet test src/Uw4.Core.Tests/Uw4.Core.Tests.csproj -c Release --filter FullyQualifiedName~DotBPublicAutoSailMidnightTests`。

**證據：** [實測與可重跑測例](https://github.com/enjoylyingflat2/uw4-algo/blob/c6015f4edcf4ae6319f93bc567ea159110fc38d8/docs/systems/navigation-supply.md)（Core `5428524b`）；[新版出港讀碼與原版審計引用](https://github.com/enjoylyingflat2/uw4-algo/blob/c115f6553b54fb6b9b20c807bcaafd740bc2a907/docs/systems/navigation-supply.md)；[自動航行公式](https://github.com/enjoylyingflat2/uw4-game/blob/d380ba6b8a015df6ba54770207d4a96e0a6e9541/src/Uw4.Core/Sailing/SailingRules.AutoSail.cs)。自動／手動估時案例與干擾仍待對拍。

### 固定手動航程的船員對照

[公開逐 tick 操作](../../checks/core-madeira-manual-crew/Program.cs)在 Core `40d76c3990688ce34a3e1948e72ff348b1965b36` 固定同一艘赫德拉姆單船由馬德拉手動到拉斯帕馬斯。起點、艙室、水糧各 150、起航天候與操作相同；兩案皆公開確認靠港。39 水手 **188 ticks**（3.92 日）、20 水手 **249 ticks**（5.19 日），多 61 ticks／約 32%；到港水糧分別 139／138、140／140。因時間不同，最後風速與疲勞也不同。結論是少員省用量不等於提高全程效率；這個航段的 32% 不應直接外推到伍丁、跨洋或其他天候。固定起點不含先前抵馬德拉，未跑新種子。

### 同一出港對照：綠角→拉斯帕馬斯

[三個可重跑公開測例](../../checks/core-wooding-basra-hormuz-leg/Program.cs)，Core `64abc277ad89318c2d6d151334e6fd861ba2f64e`。同一正版配置重建的隔離測例：綠角 tick12,177，14物資艙、215人、水糧各700、疲勞0，不換船、不改天氣、不讀未來亂數。出港公開畫面顯示半帆；不假設它是全帆。

| 同起點策略 | 停點 | 觀察 |
|---|---|---|
| 半帆直北 `legal-west-canary` | tick13,728 安全停止 | 水糧耗盡，航行1,551 ticks，約北移559像素 |
| 全帆直北 `legal-west-canary-full` | tick13,776 安全停止 | 水糧耗盡，約北移1,327像素，沒有靠港 |
| 全帆，先北進後外海交替斜切 `legal-west-canary-tack` | tick13,118 正常停靠 | 航行941 ticks，水268／糧271、疲勞28，215人完整 |

判斷：以當下裝備、角度、潮流與公開速度估向目的方向的位移，不拿直線距離或帆速當進度。逆風先查全／半帆（還要遵守天候與安全限制）；若直航的移動量無法在補給耗盡前到港，才考慮海圖可通的斜切。沒有證據證明所有船裝與風向都應斜走；三條時間演化也不同，不能套固定倍率。這一腿沒有順路中繼；不靠持股、自航、擲新種子或增加艙位才通過。航點只在測例，不固化到七角色策略。

### 同一起航跨洋：馬德拉→聖約翰 9／16 艙

[可重跑的兩案](../../checks/core-wooding-atlantic-supply/Program.cs)，Core `64abc277ad89318c2d6d151334e6fd861ba2f64e`。明示預置同一馬德拉已靠港快照、原型三船各71／80／64人、相同起航時點與起始風。同一公開碼頭補給、控帆、手航；只在測例起始給16艙案替換七格空貨艙，**不算船廠零時／零費改艙**，不換新種子。截止前兩案在 tick1,008 同座標，9 艙全隊水糧歸零即停；16 艙此時尚有水347／糧350，繼續並於 **1,198 ticks 正常靠聖約翰**。兩案離港費900／1,600；抵港案仍215人、疲勞43，水282／糧286，第三艘水糧為零、並非全船都有餘量。這是固定準備下的實際跨洋，不是完整戰役、不外推逆風或打完仗的重隊。固定航速表仍有規劃用途，但不能用它的9艙估足夠取代這次實航。

**布利斯特同一起航，直渡對故意去村補給。** 同一 Core、同準備三船215人、16艙、800／800，起點風向218／風速9。直走哈瓦那時於 **1,776** 已疲勞100、只剩13水／5糧的止損線，未靠港。偏航到速亞群島：**510** 時成功發現並正式停靠，在村子公開補滿，續航 **1,807** 正式抵哈瓦那，仍215人，水217／糧184、疲勞51。補給村離標準路線，經過同海域不會補；這案真的按停靠與補給，非把村當免費時點。馬德拉案去的是聖約翰，此案去哈瓦那，兩個「第一次抵達」不能直接比較誰先開始相同加勒比事件。

**共同加勒比停點：哈瓦那。** `madeira-havana`／`madeira-havana-rest` 在同一聖約翰抵港 tick1,198 後分別不休、休10天；補滿後北側短航兩案都到疲勞100停，未靠哈瓦那（2,400／3,408）。`madeira-havana-south` 從同一休整接續，在聖多明尼加（1,951）、牙買加（2,293）正式停補，**3,602 抵哈瓦那**，215人、水196／糧203、疲勞59。布利斯特＋速亞補給案到同港 **1,807**。兩案都在各自港口用固定的起航日期和船配置；不同起港風況、沒有把倫敦→起港的備航與到港前成本算進去。這證本組布利斯特＋補給接哈瓦那較快，非「所有加勒比首站」或「整局路線」結論。

**共同交付點：委拉克路斯 E121。** 兩個獨立固定起港舊案是布利斯特＋速亞村 3,021 ticks、馬德拉＋南側港口 4,953。現在用 **同一倫敦起點、16艙、215人** 繼續兩條公開海路，不重置日期、補給或國庫。在哈瓦那均公開休整10天、補給後走同一港到委拉克路斯城門，零新契約、未攻打即實取 #187。

| 同倫敦起點 | 正式抵跨洋起港 tick | 抵哈瓦那 tick | E121 tick | 國庫／水糧／疲勞 |
|---|---:|---:|---:|---|
| 布利斯特 #1 (Bristol)＋速亞村 | 671 | 2,446 | **3,628** | 76,634／476・476／8 |
| 馬德拉 #30＋聖約翰、南側港 | 629 | 4,268 | **5,443** | 96,935／478・482／10 |

起港較早不等於同材料較快。前者省1,815 ticks（約38日），後者多20,301國庫；未拆出現金差來源、未計早先備航改裝，也不外推其他起航時節或 #180。測例加 `london` 參數：`-- "$CORE" brest-veracruz london`、`-- "$CORE" madeira-veracruz london`；舊 `brest` 命令名稱保留相容，實際港是布利斯特 #1，並非別港。

**只算有根據的航時，不猜 ETA。** [名義補給區間](../../calculators/NominalProvisionHorizon.cs)在有效水手固定、無特殊消耗的條件下，以已給航時與出港相位跨午夜，逐船向下／向上取整後再加總。吉阿丁→麻六甲的14艙測例跨33次，700起裝時每項剩0–7（欲保正值至少760）；18艙跨35次，900起裝時每項剩95–165（至少806），實際142／147落在其中。這不是推回午夜骰，也不保證無借調、低疲勞或避免遇敵；相位或有效船員未知、海況不合名義條件時，回傳未知，不用船籍舊值替代。與逐日扣水、借調測例同跑 `checks/daily-provisions`。
