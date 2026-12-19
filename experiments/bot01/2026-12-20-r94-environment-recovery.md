# 雲端環境重建：R94 從標題完整跑通

這裡是恢復後的實跑，不是新成績、也不是正式錄帶。四段既有 SDK 合併後 SHA-256 `7afd7e0581a9f86ad333600bce74359d3c15be87e34e49512d24e7b62e0bfb3a`，.NET SDK 10.0.404。用既有 `UW4_START_dot.zip` 的 e63c7e7437531c3182a439eb2e4a905b3454ca9c 建立獨立副本，取 `src generated data saves tools Directory.Build.props`。GitHub 比較 e63→f65 確認只改 21 檔，無資料檔變更；在副本中逐一用 f65a9713691fa784f2ab7332ec59044dd190a08a 已發布內容替換，實測 Git blob SHA 一致。未改原遊戲倉庫、Core 原始內容或 main。副本沒有 Git，因此啟動訊號為 `nogit`，不能將該欄視為提交證明。

演算法：[R86 完整來源封存](w21-r86-shark-native-departure/r86-source.tar.gz.b64)，解碼 SHA-256 `49a15997e8a1a89007383ab05c60aba714364becda88fa9bdfe7cba1ce42d9a1`。依序套 [R90](r90-t47-receipt/r90-vs-r86.patch)、[R91](r91-t29-receipt/r91-vs-r90.patch)、[R94](r94-t47-r91-receipt/r94-vs-r91.patch)，都先 apply --check。用封存內 offline.nuget.config 建 Uw4.Bot 及 Sprint，關閉 DisableTransitiveFrameworkReferenceDownloads 所控制的下載（參數設 true），Sprint 指向新遊戲 GameRoot。來源 canonical-env、overrides，再加 R91_T29_RECEIPT=1、R94_R91_T47_RECEIPT=1。以 r2 --notape 從標題正式選李華梅。Game build 0 警告 0 錯誤；Sprint 3 個既有警告 0 錯誤。

實跑：指紋 8f495a4803c97ec0fa1136b9；種子 503003；t51632，第1075天32刻；14,154,652 步；金8,515,989；末簽 b5f87a74b2192f5f；七證、E54、E56、回標題均為真；127.77 秒，exit 0。均與 R94 已提交結果相符。首訪北海的實驗程式並不包含在 R94 封存，350天取證紀錄已推，但跨洋尚未跑。

## f65 檔案校驗清單（Git blob SHA）
```
aa27d36c4310512d879f6e483752e0a0f2142f73  src/Uw4.Bot/Video/VideoTape.cs
e713fd2f06aca5f88533ef0421a97a6da17692e2  src/Uw4.Core.Tests/Rules/VoyageExperienceTests.cs
67376506463c2db187d4cec18c1fb32607c0f535  src/Uw4.Core.Tests/Unit/CoreAuditGap3Tests.cs
39a0015aaa9e726fde424e3e6e68bb21edbe8764  src/Uw4.Core.Tests/Unit/W44NavalFeedbackTests.cs
edf5b902db0c8c9ef707d716e8fbd9c5c2dd545e  src/Uw4.Core.Tests/Unit/W61EdgeRulesTests.cs
b6ec776b7059e8ea337233508dfa0e431cc5b6fb  src/Uw4.Core/Events/EventWorldEffects.cs
b67359c66600b1b518996bed6dafcf6eee5bb427  src/Uw4.Core/Flow/Batch2ScreenBuilder.cs
30e1b9d9f7f3dac190bb67a7ac201d923818335f  src/Uw4.Core/Flow/FlowContext.cs
99df0024176197bd15080e231775d990636fc3a1  src/Uw4.Core/Flow/NavalBattleFlow.Victory.cs
8215196cab42c65ada2ede6052c6b063abc863b2  src/Uw4.Core/Flow/NavalBattleFlow.cs
a79e1b0fd0472bc8d2cd02e624b15cc17a46e3cc  src/Uw4.Core/Flow/OceanFlow.cs
8119846e57c10fdd1d0ae8b61451cbafebdaf50f  src/Uw4.Core/Flow/PlayerActions.cs
3379315cbed67cee96886180f30aa55d6b4601b6  src/Uw4.Core/Rules/ExperienceRules.cs
a80c6549ffe084d958ff12da8a03cc5a5da7ef1d  src/Uw4.Core/Rules/InnGuildRules.cs
29504cdff1fbd63b83bfa3819aed28af94ea1297  src/Uw4.Core/Rules/NavalBattleRules.Entry.cs
228fbf8233bc3148992003da9bcbdb64d45abdb3  src/Uw4.Core/Rules/NavalBattleRules.cs
a489cb0107dda96108353404339aa17cf3e587bf  src/Uw4.Core/Rules/RuleContext.cs
a3d8a2be3031120e7ab0969fc4282638308dc989  src/Uw4.Core/Rules/SchemeRules.cs
cee8ce06375f85682f4f97c2fcdf16675fea928f  src/Uw4.Core/Sailing/SailingRules.cs
0f69bada5c2d1e16bc50dbfa3c383b551802728f  src/Uw4.Godot/Scripts/Layers/OceanLayer.Controls.cs
b9050e5612fc8611e2c2c3a80969979517fe853d  src/Uw4.Godot/Scripts/Layers/OceanLayer.cs
```