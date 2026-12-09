# 船體改造：按批次算天數，按船查載貨與合法性

> Core `7b957b017b92c1942ad9326abda80cb2218bec50`；讀碼與手算，待 Core 定點驗證。沒有 Bot 或種子。下列路徑以 `src/Uw4.Core/` 開頭。

- `Rules/RemodelSession.cs:CycleRoom,LoadedCargoCount` 有既載貨量限制：五貨艙裝著五份貨時不能移除其中一間，應先減到四份。物資艙至少兩間。以船型/槽位逐格列改造候選，不把名目上限當可立即達成。
- `Rules/ShipyardRules.cs:PrepDays,RemodelRawCost,RemodelSettle`：同一批改一個或多個功能艙的房間調整時間同為兩天；在不改變火砲估值、帆或其他硬體的試例，普通功能艙之間轉換手算原價為零，兩天仍照收。待用相同船、空艙與合資格港比較一批與兩批，另測移除已被貨占用的艙位。
- **待 Core／原版比對（不作策略）**：PLAYBOOK 文字說追加艙都不能改砲。固定版 `CycleRoom` 明文排除的是中型 slot24、大型 slot30，未直接排除大型 slot24。這不足以證明大型 slot24 實際可改，尚須從合法造船廠入口核對槽位初態、其他約束以及 DK4PK 原版；不改 Core、不用作捷徑。這是給 Core 維護者的最小查核線索，尚非 bug 定論。

輸入：船型、各格房種、已裝貨水糧、船體/帆/裝甲、現金、港口、任務期限。輸出：合法布局、前後運輸量/耐久變化、總金額、時間與剩餘營運金。後續追購置/售舊時點、甲板職位與帆速成效，不以船數或貨格直接當報酬。

## 貨艙多一格，路線未必更快

比「到同一港、達到同一劇情狀態和最低現金／物資」的最早日。先沿兩條路分別扣買船或改裝、貨款、補給和必要投資的現金；塞不下補給、不能合法中停或途中現金不足，都不能拿預估日利潤補差。改裝丟掉的水糧按實際存量入帳，不只算改裝費。

[Core `dd96b814` 改造後重分水糧](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/ShipyardRules.cs#L688-L759)：現役船的水、糧各自合池，再依船序及補給比例分裝（每物資艙總容量 100），溢出捨棄，不進船塢。手算：獨船 3 物資艙、水糧各 150；若槽位合法，改為 2 物資艙＋1 貨艙，比例 50:50 後水糧各剩 100。下一段若至少要水、糧各 120，原船可出發，改後即使有錢也補不到，必須另找合法中停或增加船。此例未跑 Core。

**可呼叫：** [`RefitProvisionProjection.Evaluate`](../../calculators/RefitProvisionProjection.cs) 輸入合法改艙結果和逐船水糧，回傳改後逐船分配、丟棄量與是否達到呼叫端的補給底線。雲端 .NET 10 執行 `dotnet run --project checks/refit-provisions/Smoke.csproj -c Release`，6 項全過（溢出、兩種短缺、船槽順序、逐船底線、空隊）。不計改裝價格／天數或實際航程安全；本輪沒有重跑 Core 測例。

## 拉斐爾開局的 25 貨格：一艘模板再複製

固定 `dd96b814` 讀碼候選：里斯本本地可造 [#21 中型槳帆並用船](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/data/ship_types.json)；#25 阿拉伯式中型船的造船海域不同，不套到里斯本。#21 原有 2 貨艙；改普通位 #11、#22 和追加位 #24 可達 5 格，保留 #16、#23 兩個物資艙。[改艙循環](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/reference/screens/shipyard/deck_remodel.md#L55-L70)・[買船適用性](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/ShipyardRules.cs#L283-L359)。

船價倍率 100%、保留原砲型時：標準新船 12,200；拆砲室等改艙退 1,400，做完第一艘淨 10,800／2 天。以本港可建、在主艦隊或本地船塢的改好船作模板，[客製複製](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/ShipyardRules.cs#L313-L359) 每艘 9,400／2 天；一改四複製合計 **48,400 船體淨投入、10 天工期**，逐艘買標準再改是 54,000／10 天。[炮價](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/ShipyardRules.cs#L95-L127)・[退款與工期](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/ShipyardRules.cs#L498-L601)。未含船員、水糧、貨款、合約、匯價事件或舊船出售；不代表手頭 48,400 就能同時養起五艘。新船未配水手也不能出港。[Core 定點測例](../../checks/core-medium-cargo-ship/DotBMediumCargoShipyardTests.cs) 在 Windows 獨立副本通過：驗標準報價 12,200、逐格改到 5 貨／2 物資、實際改造退款 1,400 與 2 天請求、複製報價 9,400 及配置相同。這不等於連做五次：未經購船介面扣款、實際時鐘／招募和出港。只在固定 Core 的獨立副本把測例放入 `src/Uw4.Core.Tests/Unit/`，執行 `dotnet test src/Uw4.Core.Tests/Uw4.Core.Tests.csproj -c Release --filter FullyQualifiedName~DotBMediumCargoShipyardTests`。先比較加一艘的額外貨艙何時真的能買到貨，再決定何時加船，別讓滿編綁走週轉金。
