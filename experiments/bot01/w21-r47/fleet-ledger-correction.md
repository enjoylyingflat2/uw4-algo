# R47 早期 F16 艦隊讀數更正

這只更正 R47 旁路質檢 `[R47-D30-F16]` 的艦隊欄位，不改原始 stdout、印度航線或完賽數字。

R48 從同一普通標題重送，t1456/n12516710、敵庫銀102,876、本據 T50、P51/#20 座標(32425,10633)皆相同。正確讀數是 #20 有五艘（170/106/172/108/107），#35 四艘，#36 五艘，三隊皆現役，共十四艘。#20、#35 在海上，#36 停 T50。

R47 的 `k < world.Ships.Length` 誤用玩家艦船陣列長度過濾 NPC 模板 ID；`NavigationFlags & 0x80` 亦不是休眠位元。空船是 208，活躍判斷用 nav bit0（值 1），NPC 船槽 100+ 按 template 查。R47 原 `ships:"ag=="` 是篩剩的 #106，而非剩一艘。

[R48 完整更正與原始日誌](https://github.com/enjoylyingflat2/uw4-algo/tree/053c2ec9d76809c20c8eae91b6aaa23813a9956d/experiments/bot01/leader-fleet-bankruptcy/r48-early)。R48 在前置閘門停止，未改艦、未開戰。不可從兩份研究推出一船主力或沒有其他現役可併。