# Bot02 華梅 B：手航出岸後正規全帆

> 本目錄先發布實跑策略 diff 和驗證紀錄。測具、專案檔、witness 和原始對照帶位於獨立證據包；下列是該包的重跑方式，不表示已把完整錄帶或測具提交到此目錄。

這是 Bot02 的 C# 手航控制差異，不修改遊戲 Core，也不是官方驗證。手動半帆或全帆均不會自動照風瞄帆；有人佔滿主帆室時，手動半帆的正常帆角鍵會鎖。手舵的帆角連動不是順風調整。

- 策略差異：`manual-pilot-candidate.diff`。只貼這一份到實跑程式。它保留 `VerifiedExitArc`、`AutoMed` 和逐航刻既有水線／敵／艦員檢查：先以保守水線確認開水，才切全，沿正常 ±4 鍵選正向推力，轉舵或風潮變更再驗。連續48刻低速可試一次正規復速；本短測未觸發這條分支，不能算驗過。
- 測具差異：`fixture-only-glue.diff`。只放隔離測試。末端是在通過 x≤18942、48刻上限或首次不安全阻礙三者之一；不接到正式錄帶。
- 舊 Bot02 `Program.cs` SHA256 `42613a9e6a495485cc9f3c22fcd89347b2a9216ec7956d283d37cc41f0b9ad08`。策略 diff SHA256 `76f5704f0095d2a3908919ebeb6bb933027ecdfe8da564bc388a9589ac417d35`；貼後策略來源 SHA256 `6095f4549c74ba89f4a0091d5708d72e6875fb1f872ec97d2328be450b022afc`。
- 原里斯本已錄帶（gzip）SHA256 `175428d174e6125d43d47f9716059ebeac99dce6c6e9bee5ea6040628dfa919d`，解壓 SHA256 `d6220ea202f1f23d67d28b50393d9c3fb9256709bf7b24acadf1ec8430eff512`。測具入口距原帶末仍有已錄操作，測具只重送到第393334步，不重走舊對照。

## 測試指令

Core pin：`f65a9713691fa784f2ab7332ec59044dd190a08a`，資料指紋 `8f495a4803c97ec0fa1136b9`，.NET SDK `10.0.405`。按該 pin 的 DEV_GUIDE 先建出原版 Release 依賴。用三個絕對/可解析的自家專案路徑設定 `UW4_GAME`（已建好依賴的遊戲 checkout）、`BOT02_BASELINE`（上述原始 C# 檔）、`LISBON_TAPE`（上述原帶 gzip）。下列從解開此 ZIP 的目錄執行；新測試資料夾不可先存在。

```sh
mkdir pilot-fixture
cp "$BOT02_BASELINE" pilot-fixture/Program.cs
cp SevillaB.csproj pilot-fixture/
sha256sum pilot-fixture/Program.cs "$LISBON_TAPE"
git -C "$UW4_GAME" rev-parse HEAD
patch --fuzz=0 -p1 -d pilot-fixture < manual-pilot-candidate.diff
patch --fuzz=0 -p1 -d pilot-fixture < fixture-only-glue.diff
dotnet build pilot-fixture/SevillaB.csproj -c Release -p:UW4_GAME="$UW4_GAME"
dotnet pilot-fixture/bin/Release/net10.0/SevillaB.dll "$UW4_GAME" "$LISBON_TAPE" pilot-fixture/result
```

在 `result/witness.jsonl` 核 `SHORT_PILOT_ARC_MATCH`、`SHORT_PILOT_MODE`、`SHORT_PILOT_PASS`。證據附 `short-structural-audit.json`、只含新輸入的短差量（含結尾）和有界 witness；不是拼到 B 的新帶。

## 測到什麼

同一遊戲狀態：`n393334/t16727/69cec92a17fefee8`，(19015,5752)。前三刻新舊一樣，維持半帆到 `n393338/t16730/047e8c53351835d8`，(19007,5754)。新版此時在同刻、同細座標切全帆解鎖，正常按七次 −4，帆角242→214。北側水線外的風仍122／10；記錄的正VMG 8.258 px/刻，整段真向西6.653 px/刻。

| 同一橫線 x≤18942 | 舊已錄帶 | 新隔離短測 |
|---|---|---|
| 真首次到達時間 | t16754，離港27刻 | t16738，離港11刻 |
| 真位置 | (18942,5762) | (18941,5762) |
| 首次切全 | t16754 | t16730 |
| 航段末簽 | n393362 / 44890f2319209467 | n393354 / df748234f181c364 |

這段省16刻，沒有撞岸、海戰、受傷或拒絕。新版結束仍80員、80耐、300/300，零金變動。只證明這個水弧，並非全航線加速，逆風、長時間、跨月、48刻復速及其他港口並未由這項短測驗完。
