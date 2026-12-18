# 杭州同池保留原有水手：隔離 build-only，未開局
策略 [34f10e97882130c8109662877e286a36133e6c57](../r3/hangzhou-keep-original-sailors-preflight.md)。Adopted [E113](../t47-e113-receipt/RESULT.md)：53,612t，首 T47 之前與 W29 相同。503003／f65a9713691fa784f2ab7332ec59044dd190a08a／8f495a4803c97ec0fa1136b9；原基準完整來源 manifest 326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e。沒有動 Core、main、A、W28、原 B 既有資料、RNG、原招募 helper、原訓練或航海策略。本目錄只針對此候選。

## 唯一登記的玩法因子及土壤
- 從原 Title 建 `TapeSession`，用原 `R2Options.Research(false)`／LookaheadSides。原現金設定 #94 自然售出3次，先核 t0/n125140/g160000、旗0與副8均是28型57船員。在原售掉兩船後、杭州正常 t288/g88600 編組水手盤，核兩船原 ID0/8 已標已售（ship type40、停泊記原杭州），己方唯一原新29型（預期活欄#9）且耐久全滿、ReqCrew74、cap≥114。
- `Screen.CrewAlloc`／`PendingKind.CrewAlloc`／`ScreenId.CrewAllocView` 確認，native 同一唯一 slot0／id9，`InitialCount=Count=Total=Target=114` 且 `Unassigned=0`、船上114。門檻未通時沒有候選輸入，原本 `AdjustCrewAlloc(0,70)` 和原確認不變。原杭州活盤 114 尚未實測。
- 門通只換原 `AdjustCrewAlloc(0,114)`，同原 `ConfirmCrewAlloc` 與同原 `ConfirmDockShipSwap`。按後只有 native `DockShipSwapView` 再接原 `DockMenu` 才算 applied；確認前後不通用 ClearDialogs、不答任何意料外 YesNo、不重開。逐步核自己唯一船、耐久、各原艙帆砲／裝備、水糧、員額與錢/時間不動、沒有新的對話（本案不應有 q77–82 餘額）。要是按前／按後守門不合，分別原樣或安全停，不能補動作。原原生艙位、信、碼頭、招募、補給、[#142/E142/P28]、海上訓練與舵法不改。其他共用程式碼整檔雜湊留在 sources.sha256。
- 原生可查：[售船 (含舊槽標記)](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/ShipyardRules.cs#L419-L452)、[Crew View](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FacilityScreens.cs#L619-L638)、[正常配員及有餘才詢](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FlowContext.cs#L131-L177)、[同船塢工序](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/FacilityFlows.cs#L354-L374)。

## 唯一未授權的將來短入口
- 入口不能跑完整局、無帶，固定標題種子，只到首個正常 T47 street，未開始 E132/#105。若另外獲得兩席逐字審查及根明確放行，應只提交一次獨立進程，外層 SIGKILL 硬 180s，製造全新輸出位置；沒有自動再發。例：
  `timeout --signal=KILL 180s dotnet "$COMPILED_DLL" r2 "$PINNED_CORE" "$UNUSED_OUTPUT_PATH" --notape`
  上行目前未執行。本現成 build-only 不包含它。
- 真杭州出港核同艘 114 和250/250；T57 原 E142+#142+P28、五人的 sea/trade 各100（原訓練本體完全相同），T57出港、T81前後同補給、首T47街道；水糧實正、原旗身份/配置保留。原普通補募保持原 helper，在其既有各腿收集 native q1066 及軍員／庫存／船況；q29等異常不能記成功，不更動共用 helper 或新增回復。活動的程式不依載入 114 假定進港能省招募。每個相鄰分段打印 t/n，真 q 日誌以 Seq，q 收據原生沒出現就不推算付日數。原分段出發 t480/845/1254 分別由已載「到達−航行刻」導出，不是原文件中的 native 出港面板。
- 判據是**真有施用**，同必要事件、原船、原正常航程／補給，首T47 t≤1312（老W29 t1456/n246993，至少−144t），真 T57 t653 單列，不以局部早到當全程達標；未施用若原樣跑完則比較基準 t1456/n246993 而不能稱新成果。沒有實際遊戲，114、掛出及任何節省皆未證。

## 編譯／測試
`python3 build-only.py "$ADOPTED_E113_SOURCE" "$PINNED_CORE" "$NEW_BUILD_OUT"`。複本用零 fuzz exact patch 兩次來源 manifest 位元等同；驗 Core commit/乾淨 tracked、既有 bundle 記錄 PASS 5 fixtures、6651/6651 與資料釘版，沒有重跑驗收遊戲。只有三個 C# 檔改動（原 MainCampaign、新短入口 Program、新本地杭州類），雙重來源 manifest 868a8ed4907cb8ad4889979643f41562449f1ead443e87f05e6198887c8293e5；SDK10.0.100，0錯0警告，23/23 純合成桌面欄位／正常或不正常確認測試。單測不參考任何 UW4 程式集、不創 World、沒 Title，不是原生 API end-to-end。時間8.579470s 是工具與編譯測試，不是跑局。參見 [Build manifest](build-report.json) 和 [原始 digest](build-evidence.md)。
