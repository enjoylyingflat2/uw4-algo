# 海戰：把成本算到戰後，而非只算勝負

> Core `7b957b017b92c1942ad9326abda80cb2218bec50`；讀碼與手算，待 Core 定點驗證。沒有 Bot 或種子。下列路徑以 `src/Uw4.Core/` 開頭。

- `Rules/NavalBattleRules.cs:CalcReloadMax` 船砲槽 0 基數 1100，其他普通船槽 550；裝填計數 `max(1,trunc((基數−砲手能力)/10)) + 5−砲艙數`。能力 80、四砲艙的定點預期分別 103、48；同例四改三各加一。不要把不同槽的冷卻當相同，或把計數當遊戲天。
- `Rules/NavalBattleRules.Contact.cs:FinishBoardingContact` 未挑戰領頭人且不觸發俘獲的案例：每個敗場我方扣 5，每勝場敵方扣 5。各 30 水手、三勝一敗預期我 25、敵 15，不代表俘獲。同檔 `DuelChampion` 先找可出戰的水兵室最高劍術者，無才查甲板，最後主角；水兵室 60 對甲板 90 預期用 60，不能跨房全挑最大。單挑敗方艦隊疲勞 +10，不把此條套到所有接舷。
- `Rules/NavalBattleRules.Loot.cs:TowCapturedShips,DockTowedShipsOnArrival,LoseTowedShipsOnDefeatOrRetreat`：只主角 1/4，俘獲態 4、旗標許可且有船槽才拖。無船廠港不卸，入有船廠港才入庫，途中撤退或戰敗失去仍拖船貨。估收益須包含回航與損失風險。

輸入要包括逐船裝備、砲槽、船員分配與能力、水手/物資、後續可進港與拖曳。輸出暫列時間、損失與入庫條件，而不是先編勝率。後續校準傷害、戰場位置、撤退、押回與再補給；勝率必用合法可見資訊所定義的不確定性，不取主局 RNG。
