# 海戰：把成本算到戰後，而非只算勝負

> Core `7b957b017b92c1942ad9326abda80cb2218bec50`；讀碼與手算，待 Core 定點驗證。沒有 Bot 或種子。下列路徑以 `src/Uw4.Core/` 開頭。

- `Rules/NavalBattleRules.cs:CalcReloadMax` 船砲槽 0 基數 1100，其他普通船槽 550；裝填計數 `max(1,trunc((基數−砲手能力)/10)) + 5−砲艙數`。能力 80、四砲艙的定點預期分別 103、48；同例四改三各加一。不要把不同槽的冷卻當相同，或把計數當遊戲天。
- `Rules/NavalBattleRules.Contact.cs:FinishBoardingContact` 未挑戰領頭人且不觸發俘獲的案例：每個敗場我方扣 5，每勝場敵方扣 5。各 30 水手、三勝一敗預期我 25、敵 15，不代表俘獲。同檔 `DuelChampion` 先找可出戰的水兵室最高劍術者，無才查甲板，最後主角；水兵室 60 對甲板 90 預期用 60，不能跨房全挑最大。單挑敗方艦隊疲勞 +10，不把此條套到所有接舷。
- `Rules/NavalBattleRules.Loot.cs:TowCapturedShips,DockTowedShipsOnArrival,LoseTowedShipsOnDefeatOrRetreat`：只主角 1/4，俘獲態 4、旗標許可且有船槽才拖。無船廠港不卸，入有船廠港才入庫，途中撤退或戰敗失去仍拖船貨。估收益須包含回航與損失風險。

輸入要包括逐船裝備、砲槽、船員分配與能力、水手/物資、後續可進港與拖曳。輸出暫列時間、損失與入庫條件，而不是先編勝率。後續校準傷害、戰場位置、撤退、押回與再補給；勝率必用合法可見資訊所定義的不確定性，不取主局 RNG。

## 俘獲前：人物配置和水手數分開看

在未提前進單挑／狙擊且命中可開白刃畫面的那一支，旗艦 4–30 槽中合格同行人員有 4 位就可上白刃甲板，只有 3 位則跳過畫面與該次數值接舷、僅檢查是否已俘獲。敵方若仍有水手，不會在此一分支直接被俘；另一分支仍可走數值接舷，並非「少於四人不能俘船」。以 [人物名冊](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/BoardingScreenRules.cs#L64-L99) 和 [接敵分流](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/NavalBattleRules.Contact.cs#L198-L254) 做固定前提比較，不看正式局 RNG。[邊界撤退](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/NavalBattleRules.Retreat.cs#L19-L32)還受戰鬥中心位置影響，不以「一定可撤」當無成本保險。未做實測。

## 戰後的第三條收入路

[Core `dd96b814` 拖船](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/NavalBattleRules.Loot.cs#L259-L315) 限赫德拉姆 #1、杏太郎 #4，俘獲敵船且動態船槽有空。掛拖建立船槽時水手與水糧為零；貨物只按實際世界／可見貨格計，不預設會送貨；要進有船廠的港才卸船，卸前再被打敗或撤退會失去。其他角色仍有符合條件的共用戰利品，不能拖走戰利船，不等於只能跑商。赫德拉姆另有符合條件的[擊沉／俘獲基準價補償](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/NavalBattleRules.Loot.cs#L154-L175)（合計 >10 才付整除 10），杏太郎沒有這筆。

- **賣**：本港入塢可賣，[船廠報價](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/ShipyardRules.cs#L83-L127) 看船型、帆、裝備、砲與港市景氣，不看當前耐久。不要假設要修捕獲船才能賣；要算的是我方受損、徵補與回港成本。
- **留**：比較避開的同等購船支出，扣啟用船槽、補員、補給、修理／改艙成本。這條不是現金收入。同一艘只能列入留用或賣出，不得兩算。

先比原本劇情就要打一仗時的額外拖回成本；再和純商路／為了俘船才開戰比較。用同一後續目標的抵達日、可用現金／船、敗退機率和重整時間比較，不預設捕船必勝或必快。靜態研讀，未跑比較局。

**公平對照（抽象手算）：** 兩案同起始國庫 5,000、同一船廠港和劇情狀態，均需可出港且有 5,600 可付。跑商 −1,000＋1,700−100，D+6 有 5,600；俘船路 D+5 戰後現金＋300（已含補償）、重整／補給 −400，未出售僅 4,900，實售＋800 才到 5,700。抓不到、拖丟、進不了港或中途付不起要另計，不用成功樣本當平均。實測須逐段核對國庫、船槽與可用狀態；[既有 NEON 入塢對照](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/docs/reviews/core-audit/CORE_TRIAGE.md#L491)已核對到港解除拖曳、不修目前耐久；缺的是同一重播從俘獲到入塢與出售的完整對拍。

**能入帳的時點。** [原版固定靠港結果](https://github.com/enjoylyingflat2/uw4-game/blob/40d76c3990688ce34a3e1948e72ff348b1965b36/reference/rules/w51_tow_flee_exp_diplo_truth.md#12-拖船靠港325實跑反組譯)：同批拖船在有船廠的哈瓦那入塢並出現 325，在無船廠的美利達則照常停靠但仍在拖。船本身要在可售畫面看實際報價、確認售出才增加現金；留用則只算可省的買船成本。原版已有貨的拖船在入塢時不清貨，但交易所只看現役船，換入現役才可賣該貨。這只驗已存在的拖船如何入庫、取貨，不推斷所有俘虜都帶貨，也不把未到港的成本當可支出金。

**三角固定俘獲對照。** [Core 規則入口定點](../../checks/core-character-tow-rules/Program.cs)以 `40d76c3990688ce34a3e1948e72ff348b1965b36` 實跑：同一筆俘獲，拉斐爾不能拖，赫德拉姆與杏太郎都能拖；美利達不中止拖曳，哈瓦那入船塢且錢不變。另一艘仍拖時呼叫實際的撤退／敗戰遺失規則，只移除未入庫的船，已入塢仍在。這是獨立規則入口，不是重跑整場海戰、賣船交易或自然勝率驗證。對 Bot，出售分支用到港後實際報價，留用用替代購價，未入塢以前兩者都不得當作現金。
