# 寶物與情報：聽到、找到、拿到、交出要分四步

> 固定 Core `cc1e6f1a2a520d66cbf1de6ea75bda87bb6358da`；原始碼追查，尚未執行 Core 定點案例。

- `Rules/TavernCargoRules.cs:TreatAll` 請客花商業發展 ÷25 ＋100，錢不足不進情報。`TavernCargoRules.Rumors.cs:TreatRumor` 有順序，不保證特定類型；裝備情報按本海域、道具種類與旗標篩選，候選 BonusValue 最低且同值先現者留。海事＋交易經驗 ≥ BonusValue×250 才會揭露；請客不必然有收穫。補給村情報需要港持股 >30%，提示不等同已發現、不可拿它當解鎖停靠。
- `Rules/GuildRequestRules.Generate.cs:TreasureRequest` 的 kind9 公會尋寶使用一般地圖 #191：同海域、符合寶物旗標，已有揭露的候選優先，否則看勢力。`Rules/GuildRequestRules.cs:Accept,EnterGuildAsync` 接任務才記目標和地圖，且只能回發出委託的港交，不是去任一友方公會。交付 kind8/9 可能交出已取得的物件，不把交付等同永久保有；同港已在進行的委託會擋補單。另有交付換地圖替代現金：先同區已揭露價最低，不存在才試隱寶；要把本來的現金與替代路徑分開估。
- `Rules/SeaSearchRules.cs:Radius,FindTreasure,ClaimTreasure`：半徑基礎 32，加瞭望能力整除 10，任一船 SpecialFlags ==5 再加 16。有效座標、揭露旗與未取得旗要同時符合，距平方 ≤ 半徑平方；多件命中先低 ID。按「是」並關掉說明才結算；恰好拿到 #191 追蹤目標才清該地圖。一般 #191 不等於劇情霸者地圖。

定點對照入口（尚未跑）：`SeaSearchTreasureTests.ExploringAMarkedTreasureGrantsItOnceAndDoesNotClaimAnUnrevealedProof` 經探索、確認、關說明驗一次性；`GuildDeliveryMapTests` 驗接受／拒絕替代地圖；`TavernVillageRumorTests.VillageRumorKeepsEarlierVillageOnAnEqualAxis` 驗同軸比較。另加半徑邊界、無錢請客、持股30/31、發出港和友港的對照。供規劃的輸出是持有/目標、揭露、到哪交、是否損失物件和現金；不可把這些全壓成「任務已完成」。
