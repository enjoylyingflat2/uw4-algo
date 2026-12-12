# duet：李華梅 A 版（duet/huamei-a）

狀態：**未完賽**，環境就緒。

## 環境（12/12 照 docs/DEV_GUIDE.md 第一節）
- 遊戲倉庫 e63c7e7437531c3182a439eb2e4a905b3454ca9c，稀疏抓取 105 MB。
- `dot-tas-rng test`：PASS 5 fixtures。
- 範例帶：data fingerprint 8f495a4803c97ec0fa1136b9，無頭自重播 6651/6651 筆一致、終點簽章相同（17.9 秒），結束碼 0。
- 規則依據：uw4-algo main 145c5c9。

## 下一步
把自己的華梅路線 Bot 改成全部經同一個 TrialDriver 送操作，先錄東亞開局到第一張證。

## 程式（duet/HuameiBot）
- Claude 線（uw4-ppo）Bot 分支的拷貝＋華梅路線；`Video/` 原樣取自遊戲倉庫 e63c7e7，另加 `DuetRecorder`。
- 所有操作經 `BotSession.TrySubmit/TryAnswer/DismissDialog`：給 `--tape` 時全部改走同一個 `TrialDriver.Execute`（海上步用 `SeaStep`，鏡頭先推進），每筆補規則簽章後寫帶；不給就直接送（搜尋用，行為相同）。
- 自航只走碼頭「自動移動 → SwitchRouteMapArea → OpenRouteMapTownInfo → ConfirmAutoSailMove」，不送 `SelectAutoSailTarget`、不指定 `FramePhase`。

```bash
dotnet build duet/HuameiBot -c Release            # 遊戲倉庫放在 uw4-algo 旁邊
dotnet duet/HuameiBot/bin/Release/net10.0/HuameiBot.dll run --game ../uw4-game --seed 1 --max-days 60 --tape /tmp/a.tape.jsonl
```

驗證（12/12）：種子 1 跑 60 天錄帶 1,027 筆，遊戲倉庫 `video-tape --replay` 1027/1027 一致、終點簽章相同；同種子搜尋模式結果相同（金 75,239）。
