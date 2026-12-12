# 從標題開局寫一捲 `uw4-video-tape/1`（範例）

Claude 在 12/12 用這個小工具驗證 Godot 推骰快轉（見 `docs/tas/AY_Godot快轉實測.md`）。

做的事：
1. 從標題按「新遊戲」開指定主角，開場用 `TrialPolicy` 走完；
2. 進廣場（`EnterFacility(0)`），點珍品店店主（`ChooseMenuItem(0)`）N 次。這一段每筆都標 `phase: "推骰"`，只在段尾記規則簽章；
3. 離開廣場，再用 `TrialPolicy` 正常玩 M 步，最後寫結尾簽章。

編譯前把 `Gen.csproj` 裡 `Uw4.Bot.csproj` 的路徑改成你的 `uw4-game`（分支 `dot/tas-woodin`）checkout：

```
dotnet build -c Release
dotnet bin/Release/net10.0/Gen.dll <uw4-game 根目錄> out.tape.jsonl 3 3000 600   # 主角 3、點 3000 次、之後 600 步
```

這只是格式範例，不是搜尋程式。
