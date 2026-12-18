# 杭州同池保留原水手：獨審 HOLD 的最小修正（build-only，不准開局）
基底、候選、時點及終點規則以 [f90001cf 原預檢](https://github.com/enjoylyingflat2/uw4-algo/blob/f90001cfb1c35164370a85fdd29c248f0d884755/worklog/bot02/reset/hangzhou-orig-sailors/PREFLIGHT.md) 為準，**下面兩點覆蓋舊預檢的開盤／70 fallback**。候選 f900 仍 immutable HOLD。Core f65a9713691fa784f2ab7332ec59044dd190a08a、8f495a4803c97ec0fa1136b9、503003、原標題 E113 前綴；不改 Core、共用助手、原招募、原補給、舊航線、main／A／W28。

1. **隔離短局才用直接原生 Open**。原船塢菜單、選交換船和售船全部不變；probe 對原來那次 `OpenDockCrewAlloc` 走 `ts.Submit`，不經會通用清答的 `Act`。立刻只讀真正 `CrewAllocView`（單一 #9/29，Req74、cap≥114、原初/實配/總/可用114，未配0，原兩艘已售），先印真欄。其一不合直接 `[HZ STOP]`，**不送 Adjust(70)、Confirm、任何 YesNo，不自行清答或回原法**。非 probe 路徑原本的 Open/70/原確認/DockConfirm 一字不改。
2. 合格支原 `Adjust(114)`、`ConfirmCrewAlloc`、`ConfirmDockShipSwap` 一樣只送各一次；只接受真原生交換船盤和返回普通船塢選單、不接意外 q，未改既有逐步讀回／船具／水糧／船員／時間／金額。原 `Program.cs` 及其立即首 T47 街道退出（一格不進 E132/#105）逐字保留；原 180s 硬短局限、原 #142/E142/P28/訓練／船況及首T47≤1312的證據標準仍原樣。這只是新程式釋出檢查，不把原 114、海上生存、或少掉 144 刻報成已量測。

[同樹 build-only 證據、原始摘要與 f900 最小 delta](BUILD-EVIDENCE.md)。2×來源 manifest 同，總 ed1f288dbf609a843383e74397d7376b66c2a283273e27ab1f28a1df7ce069fe。確切 diff 1dc80d002ea42a9f4570b8e0d10c7a14352a022590cd057bc603fced1cff98a4。SDK10.0.100 隔離 build 0錯0警，23/23 純合成 q/盤測試，總8.494195秒，真正受測 Entry 只 build-only.py 和無 UW4 引用的 synthetic tester。沒有啟動遊戲、沒有新原生樣本或測定新成績。任何實跑需根另行明准。
