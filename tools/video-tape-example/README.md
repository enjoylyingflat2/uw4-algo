# 從標題開局寫一捲 `uw4-video-tape/1`（範例）

Claude 在 12/12 用這個小工具驗證 Godot 推骰快轉（見 `docs/tas/AY_Godot快轉實測.md`）。
同一天也從乾淨目錄照 `docs/DEV_GUIDE.md` 第一節實跑：6,651 筆無頭重播全對，資料指紋 `8f495a4803c97ec0fa1136b9`。

**這只是格式範例，不是搜尋程式，跑出來的結果不能報成績。**

## 做的事

1. 從標題按新遊戲，開指定主角，用 `TrialPolicy` 走完開場。
2. 進廣場（`EnterFacility(0)`），點珍品店店主（`ChooseMenuItem(0)`）N 次。這一段每筆都標 `phase: "推骰"`，只在段尾記規則簽章。
3. 離開廣場，再用 `TrialPolicy` 正常玩 M 步，最後寫結尾簽章。

## 用法

`Gen.csproj` 預設遊戲倉庫和本倉庫並排（`../../../uw4-game`）。不是的話，在自己的分支改 `ProjectReference`。

```
dotnet build -c Release
dotnet bin/Release/net10.0/Gen.dll <uw4-game 根目錄> out.tape.jsonl 3 3000 600 [種子]
# 主角 3、點 3000 次、之後 600 步；種子可省略，預設 20261124
```

點擊數給 0，就整段跳過推骰和段尾簽章。點擊時如果不在廣場選單，會印出停止的位置。

## 照抄要注意

- **送操作的順序**：每筆依序 `Execute` → `policy.Observe` → 填 `Day` → 簽章 → 寫帶。
- **帶頭的 `commit`**：用遊戲倉庫的 `git rev-parse HEAD` 填入。
- **台詞**：`TrialPolicy` 是給拉斐爾首片寫的，台詞裡有「拉斐爾」「里斯本」，只借它走開場。正式局的字卡要由自己的路線產生。
- **不要繞過錄帶**：現成 Bot 的 `TrySubmit`／`TryAnswer` 會直接操作遊戲，不會記進帶子。正式局只經同一個 `TrialDriver` 送操作。
