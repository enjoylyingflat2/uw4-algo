# R64：F4 首次進布魯日唯讀鑑別（前置觀察器過早停，首次股份未測）

**單一 R58 正常前綴，原生輸入從未變更，短測未完。** 本次用 BOT01 的只讀記錄器詢問「F4 第一次在 T3 布魯日持股是哪個原生動作、哪支艦落地？」記錄器把 `t>=29303` 視為應立刻等於正式 `n13433194`，在同刻原生旅館的事件對白還有14個操作時就自停。這是我的觀測器哨兵錯誤，**不是遊戲狀態分歧、不是布魯日已經被買、不是計畫不行的證據**。未補播、未進主線後段、未擷取武斷的首次寫股。

- 通過原 R58 首個船廠輸入前 `t17887 / n13163283 / 72f7228f44a64ddb`：我方 T65 真96/F19 4；唯讀前後 RuleSig 與原生 FlowSig 自身沒有變。真正原按 `EnterFacility(2)` 後 n13163284，看到 `ShipyardMenu` 和六個原生項目。動作本身的 RuleSig 原生有變為 824ef97af6d25f65，這不是讀取造成。
- 後續對照全真：F19 正式解散 t18079/n13163347、E127 t18127/n13163362、哈瓦那 E298 t18305/n13411265、鬼船 E29 t19531/n13412918、#180 t19608/n13413054、#154 t25671/n13426881，真倫敦 t27320/n13432166，E261 同刻 n13432178。這段只有 t17887 舊原檔有發表 RuleSig；其餘用實際 t/n、位置、物品與事件核對。
- 真停止點 `D610+23/t29303/n13433180`：T1 `InnMenu/EventDialog` 仍有原生宣戰訊息 q373/2793 及升級對話。F4 確實已關係2、首都T1、庫銀 478,359；三城 flags=3 已發現且開港，T0 我96/F4 0、T1 我5/F4 95、**T3 我0/F4 0/F1 54**，經濟3,039/軍事1,900，T3擁有兩空欄。#24/P56、#46/P74 確實都是F4模式2，但目標都 T0；#8/P39 和 #25/P57 模式1朝T1；#42/P86 另遠在T54且不活躍。未見 F4 正指向 T3，觀測點沒有涉 F4 的有效計謀槽；不能拿這一張畫面填補之後的首入。
- 硬觀測窗 `(t29303,n13433194)→t30455` 未啟，故沒有聲稱該窗前/後快照簽已過、沒有主張某艦 mode2→1、沒有 finish 或正式 replay；唯一程序 exit2。日曆獨立可算：前月界 t29184、後月界 t30624，指定原窗沒有月初，仍有通常每日0刻。
- 若另獲明確批准，可只把臂門改為 `t > Start || (t == Start && Ops >= StartN)`，再沿用現有 exact 比對；同 t 的較早 n 只原樣走 T1 對白，不要拿新號幀猜或改任何遊戲決定。本次未做此變更。

## 原檔

- [R58 accepted](https://github.com/enjoylyingflat2/uw4-algo/tree/2d5a6b505ec34b0b4c62fc6a507bd97ca0525fb1/experiments/bot01/w21-r58-veracruz-transport)；[R64 canonical patch](r64-canonical.patch) 只加 `TapeSession.Exec` 讀取回呼及 `R64FirstT3.cs`，SHA256 `ea079c3a33a22dc1799616ede7c62dbf9ea81617d19165d43c13ce2b18150a00`、Git blob `5786d980c9260a21ee12ba2e9114d3253d234816`（原始單獨 commit `581ca5179f40cb19b1c663f3b3732078e677a695`）。
- 真 Core f65a9713691fa784f2ab7332ec59044dd190a08a、data 8f495a4803c97ec0fa1136b9、Title 503003，原正常著法與 `--notape`。R58 原參數 `R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000`。Core、main、Windows 未動。
- 2026-12-17 台北 23:21:36.620561411→23:23:23.346458050，唯一 PID37、exit2；build 6.113 秒（零錯，4項 nullable warnings），run 106.721 秒。上次 R63 已退，沒有併跑。
- [未裁切原始 log](full.log.gz) 解開 151,166 bytes，SHA256 `73384a08391023855b2d65faa1f8898cadc12323b8606c81d83f4cc093831dec`，gzip Git blob `3d406029cebe529196f9bab61cbe892df1e972c0`。[關鍵原行](gate.log) / [建置輸出](build-offline.log) / [執行狀態](execution.txt)。
