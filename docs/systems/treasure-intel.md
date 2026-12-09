# 寶物與情報：聽到、找到、拿到、交出要分四步

> 固定 Core `cc1e6f1a2a520d66cbf1de6ea75bda87bb6358da`；原始碼追查，尚未執行 Core 定點案例。

- `Rules/TavernCargoRules.cs:TreatAll` 請客花商業發展 ÷25 ＋100，錢不足不進情報。`TavernCargoRules.Rumors.cs:TreatRumor` 有順序，不保證特定類型；裝備情報按本海域、道具種類與旗標篩選，候選 BonusValue 最低且同值先現者留。海事＋交易經驗 ≥ BonusValue×250 才會揭露；請客不必然有收穫。補給村情報需要港持股 >30%，提示不等同已發現、不可拿它當解鎖停靠。
- `Rules/GuildRequestRules.Generate.cs:TreasureRequest` 的 kind9 公會尋寶使用一般地圖 #191：同海域、符合寶物旗標，已有揭露的候選優先，否則看勢力。`Rules/GuildRequestRules.cs:Accept,EnterGuildAsync` 接任務才記目標和地圖，且只能回發出委託的港交，不是去任一友方公會。交付 kind8/9 可能交出已取得的物件，不把交付等同永久保有；同港已在進行的委託會擋補單。另有交付換地圖替代現金：先同區已揭露價最低，不存在才試隱寶；要把本來的現金與替代路徑分開估。
- `Rules/SeaSearchRules.cs:Radius,FindTreasure,ClaimTreasure`：半徑基礎 32，加瞭望能力整除 10，任一船 SpecialFlags ==5 再加 16。有效座標、揭露旗與未取得旗要同時符合，距平方 ≤ 半徑平方；多件命中先低 ID。按「是」並關掉說明才結算；恰好拿到 #191 追蹤目標才清該地圖。一般 #191 不等於劇情霸者地圖。

定點對照入口（尚未跑）：`SeaSearchTreasureTests.ExploringAMarkedTreasureGrantsItOnceAndDoesNotClaimAnUnrevealedProof` 經探索、確認、關說明驗一次性；`GuildDeliveryMapTests` 驗接受／拒絕替代地圖；`TavernVillageRumorTests.VillageRumorKeepsEarlierVillageOnAnEqualAxis` 驗同軸比較。另加半徑邊界、無錢請客、持股30/31、發出港和友港的對照。供規劃的輸出是持有/目標、揭露、到哪交、是否損失物件和現金；不可把這些全壓成「任務已完成」。

### 合圖後的公開定位待核對

[五個公開入口定點](../../checks/core-wooding-map-visibility/Program.cs)重現於 Core `64abc277ad89318c2d6d151334e6fd861ba2f64e`。在亞力山卓或突尼斯，兩半持有時碼頭 E256 消耗 #175/#182、給地中海圖 #156，不給 #193；巴斯拉與缺半件兩個反例不給圖。巴斯拉 E258 消耗 #177/#184、給印度洋圖 #158，不給 #195。以上兩半明示預置以隔離測例，不算實際取證。

[北海兩角四個公開定點](../../checks/core-north-shared-map/Program.cs) 同版：倫敦碼頭拉斐爾 E144、赫德拉姆 E140 均以 #174/#181 合成 #155，缺一半兩角皆不觸發。兩角實按 #155 **使用**，只出 2518、回原詳情頁，沒有圖面、沒扣錢或過日、未取得 #148。這把同一現象擴到三張不同海域圖、三位主角；仍是 Core 公開定點，不證明 2000 PC 原版一定不同，也未驗取材料的航程。 同一兩角也按了不同的詳情右上圖示：只出 3877，說是北海地圖以及深色為海，既沒有開圖也無區內方位；不是另一種合法讀圖入口。

**重建版待 Core 核對：** 上述兩張地圖從公開「資訊 → 持有寶物 → 地圖詳情 → 使用」，能看見使用鈕，但實際都出 **訊息 2518**，停在同一張詳情，沒有彈出新的地圖畫面，也沒扣時或消耗。現行 `DeckRules.UseItem` 會把兩張圖落入航海道具之外的預設處理；[既有原版反組譯紀錄](https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/reference/screens/w36_explore_plaza_remodel_gallery_truth.md#42-道具使用的台詞同一區段不是拒拆反組譯本輪沒實跑)將寶物地圖類另行處理。[光榮特庫摩 HD 官方手冊](https://www.gamecity.com.tw/manual/d4wpkHD/3800.html)明載該入口能顯示霸者之證地圖；這是 HD 版的正面證據，不冒充 2000 年 PC 零售版實跑。尚需 Core 線找同版原版的實際開圖或反組譯分支，並核對是否有其他可見提示。此處僅證明這條公開按鈕路徑沒有顯圖，未宣稱所有公開線索皆不存在。演算法不偷讀實際世界物品座標，不以取得地圖冒充開海或證物。

**給主程式的同版本重現。** Core 類別9讓『使用』可見，但 [`InfoFlow`](https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/src/Uw4.Core/Flow/InfoFlow.cs#L258-L282) 將按鍵交給 [`DeckRules.UseItem`](https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/src/Uw4.Core/Rules/DeckRules.Equipment.cs#L140-L215)，沒有地圖分支，落到 2518 後回詳情。W36 反組譯指出寶物地圖是拒用條件的例外，但沒有原版實跑。請用研究的繁中零售 PK（記執行檔版本或雜湊）、自然持有 #155 的存檔，在手動航海且無活動對話時按『資訊→持有寶物→#155→使用』；記是否顯圖、提示文字與關閉後畫面，不記寶物位置。若未開圖，再以同存檔對照停港。這是待確認的 Core／原版差異，演算法不補寫假圖或讀隱藏坐標。

**拉斐爾北海開門，與買圖分開。** [正版標題至雅典](../../checks/core-raphael-title-entry/Program.cs)（`athens`）從里斯本公開募9人，首次出港真觸發 E46/#9；雅典1600觸發 E50、#11加入並設定旗4，國庫28,140。另一個由新局存檔直接啟動的[北上航程對照](../../checks/core-raphael-north-sail/Program.cs)（`london`）在阿姆斯特丹1604買圖、倫敦1833仍無 E297/E298，不能取代完整標題前置。

[倫敦公會與阿姆斯特丹購圖對照](../../checks/core-raphael-map162/Program.cs)改用正確**事件號**（不使用腳本索引）：零股阿姆斯特丹可買 #162（500金、不過日），倫敦不賣。固定已靠倫敦，若 E297 未完，有圖無圖都關門；若已預置 E297 完成，兩案都觸發 E298 並能進城門首探遺跡 #0，圖只改對話。**先不把 #162 當開城門必買**；是否用於後段仍待查。

[瑪麗送禮對照](../../checks/core-raphael-mary/Program.cs)：阿姆斯特丹購 #128 費1,500；固定倫敦喝兩次各15，第一杯進標記1，有禮第二杯出公開提示並消耗禮到標記2，沒禮仍為1。此組直接支出1,530、不過日，不含航程或北海700。E297讀碼要求旗4、北海至少700、瑪麗標記2；不要以買圖替代三項。

[真假門檻三案](../../checks/core-raphael-london700/Program.cs)從已安全靠倫敦、瑪麗標記2、無 #162 的固定狀態：旗4開、699不觸發，700在公開碼頭觸發 E297；旗4未開即使700也不觸發。正例同一停靠接公會 E298、城門首探遺跡 #0，無圖也可。未跑實際湊到700或後續材料完整鏈。

**700先列資金缺口，不等於一定要買股。** [固定空股估算](../../checks/wooding-sea-peace-cap.mjs)使用 `newgame_0.json 0 28140 26610 --target=700`。扣瑪麗費的26,610全投最多約75，樂觀全域買到700需256,200；只用順路五港（加 `--ports=0,1,2,3,4`）是257,575，不值得只為省估算1,375金而繞整區。模型不含貿易、委託、取寶或真實 NPC 發展，不是所有取得700的方法之下限。保留必要現金，等可見高收益與事件順路再做。

**麗璐北海可以從紅色染料先走。** [正版標題的同局實航](../../checks/core-lil-opening-material/Program.cs)（`london revisit`）從阿姆斯特丹起航，16人、現金35,000。倫敦230首次到港播教學，未發 E28；進同業公會再回街、**不用重靠港**，同 tick 真發 E28。於阿姆斯特丹574再入酒館 E132實取 #181，國庫34,890、水37／糧39、16人、疲勞3。沒簽約、沒買賣，只付110補給；先把這一半當低成本候選，不預設第二半或真證更便宜。
