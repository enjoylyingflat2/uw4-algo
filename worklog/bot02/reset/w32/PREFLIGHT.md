# W32 唯一同局對照｜泗水獵鯊的正常近岸短圈

**僅準備、未編譯未開局。** 策略席對此樹明確放行後才跑一次。只繼承自己 W29 503003，真標題，f65a9713691fa784f2ab7332ec59044dd190a08a／8f495a4803c97ec0fa1136b9，普通可見舵，不錄帶，牆鐘≤578秒。W29 53,721t／D1119+9/末簽4e29a44e3b4189e8，七證、E54、E56、首Title。W31 不採、W28 不動。W29/W31 的已存文字只有第16／48次正中，沒有配對的三個沒中回程；不能除分段差以冒充三個舊實測窗。

## 單局先核三個原政策窗口

- 真 E263 t46461/n13991548，不變整備、船艙/三艦、原生援戰/獵鯊、港口、補給、原來航往T84；既有 W29 E263 條件都保留。只在真 T84 街道開始的嘗試1、2、3留原 `DepartManual(true) → SailToPort(T84) → 原生靠港回答與真街道`。儀表不發任何額外輸入。前後記 t/n/座標/畫面/錢/各艦員水糧耐久，監看原 SailToPort 的真目標 q70–76、問前後 t/n、圓內座標、補給提示個數、退敵與原生事件數，回到街道才可算。
- 任一前3非正常零刻出港（自然補給零刻可留、但若任何出港段額外有耗刻一律無效）、已見任何海戰（包括鯊魚、即照原戰）、援戰/異港/事件介入、無事證、原生回港問答前後時鐘不一致、無成功真 T84 街道，整局禁用改法。三個俱乾淨未中、每個從原 T84 街道出到原 T84 街道回、平均≥20刻才開短圈資格，否則續原 W29。這是一局內衡量，不另跑儀表局/選擇種子。

## 唯一短圈，第四次後仍未中時才用

1. 同一原生港心(32528,10832)/r32，固定原出港濕點(32552,10840)。本次原生出港仍必須正常手動、無錨、無問題框/事件、可見海、水糧至少可走2日，沒有流失離港前後的遊戲刻。從這一點只求最近的真圈外濕點（距港半徑32至40之間，同距按x再y），靜態海圖精確可航與直線；無合法計算點或在任何短輸入前遇到不合，回當前輪未變更的原策略並禁未來短圈，以前確做的短圈不改寫為未變。起步後只有既有可見舵/半帆/調帆以及單刻普通 `SeaStep(1)`；用當下 HUD 風流與原近岸模擬護線，實際船位≤48px地方界限，最多12個出圈刻，原生控制若出事件/意外時鐘/不合法或越界，立即清楚停，不設狀態、不再嘗試別的出圈。若真自然進入 #62 鯊魚戰，交回原獵鯊函式，非鯊海戰或其他中斷安全停。
2. 靜態公式來自釘 [SailingRules.cs:644–688](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Sailing/SailingRules.cs#L644-L688)：半徑平方用規則同一整像素船位，外圈嚴格大於32²。每正常動前一次，且完成該畫格後會原生 `DockCheckAsync`（[OceanFlow.cs:515–516](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/OceanFlow.cs#L515-L516)、[598–599](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/OceanFlow.cs#L598-L599)）；只有 Tick+1且步後仍正常未錨、沒有其他港可作候選/事件時的真外圈才進下階段。已確認步後掃描的就不再加一刻。不直接呼叫真 `ScanNearbyPort` 或讀寫 `LastAskedPort`，不讀/改 RNG、事件時鐘或做存檔注入。
3. 原樣接回通用 `SailToPort(T84)`，只加保護示證：改路起算96刻、距80像素上限，只有原生 T84 名字/真半徑的 q70–76 可按靠港，進港後原本補給照舊。意外非鯊戰/異港/不明畫面，停止而非在錯選單送指令；確認 `TownSceneView`、T84 真街道再記圈時。原魚翅後續不改，E105觸發 (次數及絕對刻)、#4、原魚翅#21、E264/#178、#152/#179/#153 和終局四門照實記。計量同局各圈依時間先後，不是固定骰列因果；如果沒有動作介入，舊 W29 應不變，不稱加速。
4. 原 V22 季節 t/n guard 與所有既有時間/故事/資源均未修改。只有真 7/7 + E54 + E56 + firstTitle 且 t<53721 才可評為更快；沒有影片／公開正式重播分數。

## 精確 C#／命令

- [launcher](w32-surabaya.py) SHA256 `db7c5b30724090945e8b5bced6dcd611d86b7bf8cb17703b071056a448a8c576`， [C# diff](w32-surabaya.cs.diff) `0a23f9dcc69d7773993294841099d7045e1b255ef54ac369aa7118c72e19f0ce`。
- 只改生成 `SailingEngine.cs f072588f04bced4ea9e9ee11f8bc4e948c8800c951cbe4ed4db796ffd889657a` 與 `CampaignSeaEastEnd.cs e2fb08aeeae8f37ad360bfe10c7663fdcabc2b5bd28a0fab3881160747dc0950`；已實際執行 launcher 唯讀前綴和內存渲染兩遍。其他所有檔案不變。
- W29 原 `.cs+.csproj` manifest `f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db`，`../w27/w11-seeds.py` 固定 `d9a58417886969739ca645112e4c867176c030b38a9c2be7e199d5f69c0ef865`；Core 乾淨、未編本候選。
- W29 參照 t46461 E263、t47936 E105、t48341 #4、t48425 魚翅、t48637 E264/#178、t50094 #152、t53721 首Title。W31 僅負例不進控制組。
- 放行後在雲端用 `python3 worklog/bot02/reset/w32/w32-surabaya.py "$ExactW29" "$PinnedF65Game" "$NewStage"`（stage 須不存在）。腳本只會開 503003 一局，不要再執行第二次。

### 固定 f65 介面／幾何逐項驗證（僅文證，兩候選檔不變）

- [ScreenState.cs](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/ScreenState.cs#L283-L316)：`ScreenState.TopScreen : ScreenId`（L13）；`OceanViewState` 的 `FleetX/FleetY/Heading/SailAngle/SailableDays/WindAngle/WindSpeed/CurrentDirection/CurrentSpeed` 都為 `int`、`Rudder/AutoSailTargetTownId : int?`，`HalfSail/Anchored/IsPlaceholderData : bool`，`FleetStatus : int`（L334）。`Ports : IReadOnlyList<OceanPortView>`，其中 `TownId:int`、`Discovered:bool`。由 [Batch2ScreenBuilder.cs:40–105](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/Batch2ScreenBuilder.cs#L40-L105) 的實際 HUD builder 投影。 [InputGate.cs:7–10](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/InputGate.cs#L7-L10) 原生 `Action` 是 `PendingKind`；`SeaConditions(int WindAngle, int WindSpeed, int CurrentDirection, int CurrentSpeed)` 四個順序與型別已核 [SailingRules.cs:9](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Sailing/SailingRules.cs#L9)。
- [town_statics.json:4683–4691](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/town_statics.json#L4683-L4691) 是 T84 的 `Map(32512,10816)`、`SeaEntry(32552,10840)`。小港原生 `off=16`，`distance²` 由 `Map+off` 到旗艦整像素船位，`r=off+16=32`；W32 要實際離港視窗一致，不拿靜態海口當實際移動。
- 正 W29 所有 C# 上 `SailToPort` 後跟括號的既有呼叫/宣告有 169 行；找不跟呼叫括號的所有記號為 0，故沒有方法組轉換受可選尾參數影響。一般呼叫預設 null，不參與新觀測/出圈。原零刻水糧補充仍允許，記錄庫存與對話；門只量真正的遊戲航行時鐘，不主張省錢／省糧。
