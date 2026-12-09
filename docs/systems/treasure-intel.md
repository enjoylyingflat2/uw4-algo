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

**拉斐爾北海遺跡前置 #162。** [四個公開定點](../../checks/core-raphael-map162/Program.cs)：在阿姆斯特丹零股時，尚未觸發倫敦原始事件298（程式索引297），可從公會用500金買到、零耗時；倫敦同物態不賣。但倫敦有／無圖的固定對照，公會都只有問候，城門都無招牌。因此先買能省候選採買折返，不等於已開門，仍須正式走出真正的倫敦前置。

**正常北上仍未開倫敦。** [公開實航](../../checks/core-raphael-north-sail/Program.cs)從里斯本募9人，經南特810、阿姆斯特丹1604 買圖，倫敦1833、國庫27,638、水糧各46，仍無 E297/E298 或城門招牌。讀碼指出 E297另查旗4、北海至少700、倫敦瑪麗對話標記2。旗4由雅典 E50設定，瑪麗收#128才變2；兩條未實跑，不先為700或好感刷點。把先北上留作航程驗證，不當成最快取材料策略。
