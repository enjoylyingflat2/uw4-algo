# 攻港、開城與 NPC 勢力：四個不同的門檻

> 固定 Core `cc1e6f1a2a520d66cbf1de6ea75bda87bb6358da`；以下是原始碼追查與定點預測，未執行，不算完成驗收。路徑相對 `src/Uw4.Core/`。

- **可打**：`Rules/NavalBattleRules.Siege.cs:FindAttackingPort,IsWithinPortAttackRange` 先找已開／發現的港（旗標低兩位皆為1）、首槽敵方獨佔、交戰狀態2。距離以港中心偏移（大港24、小港16）算，經度可環繞，距平方必須小於 16384；同距保留較小港 ID。定點同一港相距127/128，前者可選、後者不可選。
- **成功開城**：`ApplyPortSurrender` 的敵方100%、玩家0%例預期敵88、玩家10、空2；不是敵90／玩家10，且原主仍持股，不能直接標「滅掉」。與推薦信可合法走到設施再拿第一股的鏈是不同選項。
- **失港檢查**：`NpcFleetRules.AutoSiege.cs:CheckLostTown` 對已成立未解散勢力，計已開港仍具正股的數量。0港→解散；1港且國庫不足1000時先嘗試一次賣船救援，不賣首領艦，救援後仍不足才解散。尚存且失去本據地才遷都；優先大港，再以較高持股、較小港號定勝。定點比較 0港金充足、1港金999且無可賣非首領船、1港金1000、2港金999。
- **艦隊重建**不是失港判定：首領全滅後重建失敗，仍有港也可能解散。完整重建航線從 `CORE_TRIAGE.md` B:g2-3/B:g6-1/g6-2 找入口，還沒有原版同場完整驗證。NPC 月初投資擴張另對時序；不能用「會永遠生船」或「一次戰敗等於真滅亡」代替。

規劃用輸入：港可達、外交、中心距、船員、資金、已持股、現役艦隊、首領艦、替代港。輸出分「開城」「有第一股份」「對手是否存在」「我方可補給/修理」；任務若要求真消滅，停戰、開城或威壓不能自動算完成。

**總司令被全滅後能否立即重建：** [可呼叫計算器](../../calculators/LeaderFleetRebuildGate.cs) 對「有效本據地、國庫可證上下界、開局船單最低半價、可捐艦隊」做三態判斷。國庫須**嚴格大於**最低船價＋1,000；買不起但另有同勢力現役艦隊且旗艦槽有船，仍可借船。最初沒有任何船才宣告失敗，不能靠之後的隨機補位救；國庫或艦隊資料未知就保留未知，不讀正式局的隱藏狀態或亂數。此判斷只用在已全滅 NPC 總司令隊，非海戰勝率，也不是半年重建。

**Core 定點** `3a19a31e281b6b4a2557df0dd759e88371f47f2e`：[9 項檢查全過](../../checks/core-leader-rebuild-gate/Program.cs)，其中伍丁開局快照的 3 個隔離戰後交接與實際 Core 結算一致。#18（瑪爾德納德）無現役捐船，最便宜 6,700：國庫 7,700 解散，7,701 重建；#19（埃斯康特）開局有現役捐船，把國庫設為 0 仍重建。兩家開局國庫各 45,000／100,000，因此「原樣只打一場總司令就滅國」不能作規劃前提，需重評資金和捐船。快照只供驗證，未跑海戰、新種子或整局。重現：`dotnet run --project checks/core-leader-rebuild-gate/Smoke.csproj -c Release -p:Uw4GameRoot=/path/to/core -- /path/to/core`。

**只用遊戲可見情報。** [航線圖介面](https://github.com/enjoylyingflat2/uw4-game/blob/23704ba18a9058e594951e206c48c3dc8c8d4920/src/Uw4.Godot/Scripts/Layers/RouteMapLayer.cs#L624-L652) 在情報等級 2 才公開國庫數字。等級 1 顯示「？」；即使 Core 的畫面物件含原始值，規劃器也不得讀成已知。已發現的本據港[資訊窗](https://github.com/enjoylyingflat2/uw4-game/blob/23704ba18a9058e594951e206c48c3dc8c8d4920/src/Uw4.Core/Flow/Batch2ScreenBuilder.RouteMapTown.cs#L254-L257) 可看艦隊數，但總數不是捐船名單；捐船要排除總司令自身、停用及旗艦槽空的隊，沒有足夠情報就輸入未知。

**本據地保底不是所有減股的下限。** 一般商投先填未佔股，再擠交戰者，擠到敵本據地還有現役艦隊保底。酒館[壞話、收買](https://github.com/enjoylyingflat2/uw4-game/blob/23704ba18a9058e594951e206c48c3dc8c8d4920/src/Uw4.Core/Rules/SchemeRules.Settle.cs#L481-L592) 成功後直接負調整，分別減 2–6／1–5 點，不走正增持的保底分支。需目標首領已照面、同區已發現目標港、港內目標有股；參謀謀略分別至少 150／200，計謀需空位、花 1,000、送出過一日，自送出 8–12 日到期，不保證成功。已在雲端 Core `e3b401d0ee8c4f87d8fe172e1a553ab82ace66f3` 做[同一末港固定場景](../../checks/core-last-port-share/Program.cs)：#18 在哈瓦那最後只剩 1%、國庫足且有現役艦隊；商投的正向加股結算留在 1%／未解散，已到期壞話成功變為 0%／確實解散，壞話失敗留在 1%／未解散。能力值僅在隔離測例取必成與必敗端，不預看亂數，也不代表一般開局能成功。對 NPC 的壞話成功率按 Core 擲法為 `clamp(E−40, 0, 100)%`，E 是施計者謀略減對方首領的一半（整除），不讀不可見能力來假裝精確。重現：`dotnet run --project checks/core-last-port-share/Smoke.csproj -c Release -p:Uw4GameRoot=/path/to/core -- /path/to/core`。

## 半年補船不是每月重建，也不是戰後立即重建

固定 Core `d380ba6b8a015df6ba54770207d4a96e0a6e9541`，`src/Uw4.Core/Rules/ForceMonthlyAiRules.cs:MonthStartAsync,SemiAnnualShipPurchase`。每月先老化旅館戰況，按編號更新非玩家且未滅勢力的主 AI／停戰，再處理進貢；只有 1/1 與 7/1，先 `Fleets.SemiAnnualRevival()`，再執行補船。半年補船只補非玩家、仍現役、非戰場參與、有空位的艦隊第一個空槽。海域優先按本據地、沒有才按現港；候選取地域可造船型 ID<39、普通範本100–193，而非玩家港口發展度或年份。抽中船價 P，必須現金嚴格 >20P，扣款只扣 P。預測 P=5000 時，100000 不買；100001 可買，剩 95001。另據 `reference/rules/npc_fleets.md` §六，待重建整隊使用另一個 >5×整隊成本門檻；戰敗當場重建首領也不能套用這兩條。這些為靜態筆記，需以固定選船條件對拍，不能嘗試主局亂數。策略上，跨半年多等一日可能面對不同船數，月初只是潛在事件，不假設必定補船。

**一次開城市佔可以先算，整個勢力不能。** [純結算函式](../../calculators/ObservedPortSurrender.cs)只算已確定玩家開城、三格皆可確認的本港持股。依 `NpcFleetRules.TownCaptured`，先按原佔用格數整除12逐格扣，剩槽空間才加攻方10；0%但仍佔格會進除數。公開結算的[牙買加兩案](../../checks/core-wooding-jamaica-siege/Program.cs)對到15／10→9／4，及1／10→0／4，玩家均得10。另有7個邊界檢查。槽位未知或會碰到己方失港救援，回未知；此工具沒有勝率、其他港或勢力滅亡輸出。測例只預備城防已歸零，再正式走公開結算，不是打贏整場戰役。
