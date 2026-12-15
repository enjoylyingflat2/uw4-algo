# gem01 回報主線清單（ISSUES_FOR_MAIN）

記錄 gem01 實測中發現的新機制、kb 須更正處或可供共用知識庫收錄的證據。

## 1. 12/15 開放 A 版直接 `TurnSail` 進 64～192 死區的實測增益（待併入 kb/02）

- **現象**：在開局 28 型中式帆船（非純縱帆主力船）上，同起點同風場 A* 連跑 4 段（杭州→京城→泉州→吉阿丁→麻六甲）：
  - 舊 `HoldControls`＋角差 >34 半帆：1,717 刻（撞岸 39、半帆 29）
  - 前瞻過彎＋兩側帆角：1,707 刻（撞岸 0、半帆 4）
  - 前瞻過彎＋直接 `TurnSail` 進 64～192：1,628 刻（比同風場對照省 **89 刻＝5.2%**，438 刻落於死區，撞岸 0）
- **備註**：開局 28 型旗艦主帆艙原本就無人（`FlagshipCabinPersonIds` 空位為 `236`，非 `255`），因此轉舵不會觸發 `LinkedSailAngle` 彈出死區；後續換裝 7 型／29 型旗艦後將單獨驗證「主帆滿員 vs 空一席」差異。
- **依據**：`D:\UW4_CLEAN\src\Uw4.Core\Flow\OceanFlow.cs:149-152`、`Sailing/SailingRules.cs:395-429,520-563`、gem01 `worklog/gem01/00-d16-truce-bowl/` 與 `src/Gem01Runner/SailingEngine.cs`。

## 2. 07 評審與 kb/02 關於純縱帆死區公式的微修確認

- Core `Sailing/SailingRules.cs:535-538` 實作：
  - 判斷條件為 `sailAngle > 42 && sailAngle < 214`（即 43～213，非 kb/02:9 所寫 42～214）；
  - 原推力 `thrustRaw <= 0` 時直接設為 `96`，不再加 `ebp + 192`（kb/02:9 寫成「保底 96，再加縱帆＋192」，應以 Core 為準）。
