# 開發指南

本文路徑中，`src/…`、`data/…`、`saves/…`、`tools/…` 都在遊戲倉庫（`uw4-game`）裡。

縮寫路徑的起點：
- `Video/`、`Harness/`、`Nav/`、`Quest/` 從 `src/Uw4.Bot/` 算；
- `Flow/`、`Rules/`、`Events/`、`Persistence/` 從 `src/Uw4.Core/` 算。

## 一、環境與第一天

**需要**：Git、.NET 10 SDK、gzip。三個帳號都要：
- 能讀兩個倉庫；
- 能把自己的分支推回 `uw4-algo`。

如果執行期間不能連 GitHub，請在環境準備階段先放好兩份原始碼和 SDK。

**遊戲倉庫的注意事項**：
- 不需要遠端寫權限，但本地要能產生 `bin/`、`obj/`、`artifacts/`。
- 只建 Bot，不必裝 Godot、不必跑 Core 測試。

**遊戲倉庫只抓需要的資料夾。** 整個倉庫有 1.4 GB（考卷 834 MB、美術音效 284 MB），全抓要十幾分鐘。演算法只需要約 100 MB，主人這邊實測下載 23 秒。

以下用 Bash，從 `uw4-algo` 根目錄開始，兩個倉庫並排。分支名換成自己的代號。

```bash
set -eu
dotnet --list-sdks                      # 要有 10.0.x
git switch -c bot01/huamei-a            # 換成自己的代號與組別
algo="$PWD"
cd ..
rev=e63c7e7437531c3182a439eb2e4a905b3454ca9c
git init -q uw4-game && cd uw4-game
git config core.autocrlf false          # 一定要在 checkout 前設，否則換行會改變資料指紋
git remote add origin https://github.com/enjoylyingflat2/uw4-game.git
git fetch -q --depth 1 --filter=blob:none origin "$rev"
git sparse-checkout set src generated data saves tools docs/dot-tas
git checkout -q --detach FETCH_HEAD
test "$(git rev-parse HEAD)" = "$rev"
game="$PWD"
dotnet build src/Uw4.Bot -c Release
dotnet run --project tools/dot-tas-rng -c Release -- test          # 應印 PASS 5 fixtures
demo="$algo/tools/video-tape-example"
dotnet build "$demo/Gen.csproj" -c Release
work=$(mktemp -d)
dotnet "$demo/bin/Release/net10.0/Gen.dll" "$game" "$work/out.tape.jsonl" 3 3000 600
dotnet run --project src/Uw4.Bot -c Release --no-build -- video-tape --replay "$work/out.tape.jsonl"
cd "$algo"
```

**看到以下結果就能開始接自己的演算法**：
- `PASS 5 fixtures`；
- 範例印出 `data fingerprint 8f495a4803c97ec0fa1136b9`；
- 無頭重播「6651/6651 筆一致、終點簽章相同」，結束碼 0。

主人這邊實測：下載 23 秒、編譯 11 秒、產帶 4 秒、重播 16 秒。

注意：
- 這段只測介面，不能報 A 或 B 成績。
- 如果兩個倉庫無法並排，只在自己的分支調整範例 `Gen.csproj` 的 `ProjectReference`。
- 資料指紋不同時，先核對換行和多出來的檔案。**不要手改帶頭。**
- 正式產帶和驗收都用乾淨目錄，不要把輸出寫進 `data/`。

## 一之二、不能連 GitHub 的環境（離線開工包）

如果雲端沙盒擋住對外連線（例如 `403 Calls to this URL are not allowed`），向主人要開工包 `UW4_START_dot.zip`（約 20 MB）。

**包裡有什麼**：解開後兩個資料夾並排，都帶 `.git`：
- `uw4-algo`：本倉庫 main；
- `uw4-game`：本輪指定版本，只含必要的資料夾。

**怎麼用**：
1. 照第一節的指令，略過 `git init`、`git remote`、`git fetch`、`git sparse-checkout`、`git checkout` 這幾行，其餘照跑。
2. 先在 `uw4-game` 確認 `git rev-parse HEAD` 是指定版本。

編譯不需要下載任何 NuGet 套件，只要 .NET 10 SDK。主人已從解開的包實跑：編譯、自測、範例 6,651 筆重播全對，資料指紋相符。

**沒有網路就不能推分支**：
- 照常在本地分支 commit。
- 回報時用 `git bundle create bot01.bundle origin/main..bot01/huamei-a`（換成自己的分支），把 bundle 交給主人，由主人推上。
- 沒辦法產 bundle 的話，就打包整個 `uw4-algo` 資料夾。

## 二、程式入口（都在遊戲倉庫，直接呼叫，不用改）

| 要做的事 | 入口 |
|---|---|
| 載入資料（只做一次） | `BotSession.GameData.Load(gameRoot)` |
| 從標題開局 | `HeadlessVideo.StartAtTitle(data, seed)`（`Video/TrialDriver.cs`） |
| 送操作並取得錄影紀錄 | `new TrialDriver(s, new SessionExecutor(s), signEveryStep: false)`，`driver.Execute(TrialOp)` |
| 寫帶子 | `Video/VideoTape.cs` 的 `TapeWriter`、`TapeHead`、`TapeEnd` |
| 規則與流程簽章 | `driver.SignNow()`、`VideoTape.FlowSig(s)` |
| 讀狀態 | `GameSession.World`（金錢、勢力、港、船、`RngState`、`WorldTick`）、`s.Screen`、`s.Pending` |
| 無頭重播 | `dotnet run --project src/Uw4.Bot -c Release -- video-tape --replay <解開的 .jsonl>` |

### 錄帶規則

**正式局只經同一個 `TrialDriver` 送操作。**
- 現成 Bot 的 `TrySubmit`／`TryAnswer` 會直接操作遊戲，不會進影片帶。不要在錄帶之外另送一次。

**標題畫面**：依次送 `ChooseMenuItem(1)`（新遊戲）、`ChooseMenuItem(3)`（李華梅）、`ChooseMenuItem(0)`（決定）。

**各種對話**：
- 劇情翻頁送 `AdvanceDialog`；
- 一般對話送 `Dismiss`；
- 是非題送 `YesNo`；
- 海上要先推鏡頭時送 `SeaStep`。

**每一筆的順序**：
1. `r = driver.Execute(op)`；
2. 通知策略：用 `TrialPolicy` 就呼叫 `policy.Observe(op, r.Ok, r.Reason)`；自己寫的策略改呼叫 `bs.ObserveExternal(op.Kind.ToString(), r.Ok, r.Reason)`，兩者擇一；
3. 填 `r.Day`（`bs.ElapsedDays`，或直接用 `r.Tick / 48`）；
4. 補簽章；
5. 寫帶。

範例照這個順序寫。

**推骰段**：
- 連續推骰的操作都標 `phase: "推骰"`，只在段尾補 `RuleSig`。
- 段尾那一筆是 Godot 快轉後核對的點。

**字卡內容**：`TrialPolicy` 是給拉斐爾首片寫的，台詞裡有「拉斐爾」「里斯本」。範例只借它走完開場。正式局的主角名、目的港、目標和停止原因，都要由自己的路線產生。

## 三、分岔搜尋：怎麼從某一步試很多種走法

**可靠的分岔點**記錄這幾樣：
- 遊戲版本、種子；
- 到第 N 步為止的完整輸入；
- 第 N 步的簽章。

**做法**：
1. 每個候選各建一局 `StartAtTitle`。
2. 逐筆 `driver.Replay(record, checkpoint: false)` 重送共同前段，檢查 `K`／`Ok`。
3. 到第 N 步時比對 `SignNow()` 和 `VideoTape.FlowSig(s)`，相符再試新操作。
4. 搜尋器自己的狀態，還有 A 版的累計次數，也要跟著分岔。

**減少重播成本**：先在長串推骰之後、街道空閒時記下步號和簽章，優先把骰序算好，減少要重送前段的候選。

**快照的陷阱：直接把 `BotSession.SnapshotWorld()` 當整局複製會漏狀態。**
- 它只做 `World` 本身的 JSON 來回。
- 會漏掉公會委託、劇情日期、目前等玩家回答的問題。休達 30 天、倫敦借藥這類都靠日期。
- 事件狀態要另外處理：
  - 存成字串：`s.ExportEventProgress()?.ToJson()`，讀回用 `EventProgress.FromJson(json)`；世界用 `WorldRequests.ToJson(s.World)`，讀回用 `WorldStore.FromJsonChecked(json)`；
  - 這兩份**不能直接還原任意等待中的畫面**；
  - `StartGame` 收的是 `EventStateSnapshot`，跟匯出的 `EventProgress` 不同。
- **遊戲選單的存讀檔**會改骰序：
  - 讀檔保留讀檔前的骰子，還會額外耗骰；
  - 不能拿來代替精確分岔，正式帶也不能用。

**想做出能省掉前段重播的還原方式**：要拿同一串後續輸入，跟「從標題重播」的結果逐項比對：
- 骰子、日期變數、委託；
- 下一個選單、實得物品。

有差異就退回重播，不准手補欄位。正式帶一律從標題重新產生。

需要大量分岔時，把希望共用工具支援的停點和實測耗時回報給主人。

## 四、耗時（先量再估）

| 實測 | 結果 |
|---|---|
| 伍丁 `tape-replay`（`uw4-action-tape/1`，不算簽章） | 224,740 步約 4 秒，約 18 微秒／步 |
| 李華梅短帶 `video-tape --replay`（含簽章） | 6,651 步 14 秒，約 2.2 毫秒／步 |

- 兩者都是整段平均，含固定開銷。
- 每次 `RuleSig` 都把世界和事件轉成文字再算簽章，很貴。
- `Execute` 就算關掉逐步規則簽章，仍會算流程簽章。重送舊輸入時用 `Replay(..., checkpoint: false)`，兩種簽章都省下。
- 只對入選的路線產生正式帶。正式帶的完整重播照跑。
- 先自己量這三樣的耗時和記憶體：重送一段、試一個候選、正式重播。
- 帶子太長的話，回報步數、檔案大小和卡住的位置，交主人處理工具。不要刪輸入。

## 五、骰序工具

在遊戲倉庫根目錄執行：

```bash
dotnet run --project tools/dot-tas-rng -c Release -- treat 2388204828 stocked
```

- 數字只是示例，換成廣場選單當下的 `s.World.RngState` 十進位值。
- `prize`：試店主抽獎。
- `treat`：依獎池情況選 `stocked`（有獎池）、`empty`（空池）或 `trend`（同類流行）。真正請酒時，問句出來再讀一次，用 `pay` 驗證。
- 中途出獎、遇到劇情、換港，都要重算。
- 批量搜尋可以在自己的分支，照工具 `Program.cs` 第 3～4 行的算式自己算局部變數。**不要在遊戲世界上直接呼叫 `NextRand`，它會動到骰子。**
- 伍丁量到的港口耗骰數，只適用於當時的選單、獎池和流行，不能直接套用。

**劇情機率事件要另外驗證：**

| 事件 | 在哪裡檢查 | 前置條件 | 機率 |
|---|---|---|---|
| E105 鯊魚 | 小海域 15 出港時掃描 | E263 完成、E264 和 E265 未完成、人物 25 和 20 在隊 | 擲 1,000，0～70 成立 |
| E34 幽靈船 | 小海域 19 答應靠港、換成鎮上畫面前掃描 | E298 完成、E29 未完成 | 擲 1,000，0～100 成立 |

- 從能改操作的位置分岔，連同中間的進出設施、航行與事件一起重送，看是不是真的觸發、拿到後續物品。
- 不要因為攻略寫「一定手航」，就刪掉其他能走到同一檢查點的候選。

## 六、事件前置與狀態查詢

**查一個事件的完整前置**（實測可用）：

```bash
dotnet run --project src/Uw4.Bot -c Release --no-build -- deps 3 56     # 末碼可改成 108、105、34、93 等
```

**查詢順序**：
1. 先用上面的指令找前置；
2. 再對 `data/event_all_triggers_3.json`：地點、禁止條件、條件分組、`or_clauses`；
3. 最後看 `data/event_all_scripts_3.json` 同一個 `event_number` 的分支與實得結果。

注意：
- 華梅表的前置編號從 0 算，E56 的 `[53]` 指的是 E54。
- 七證齊了可以直接回杭州試 E54 → E56，不必預先排 E55，也不必多停別港。

**查目前還缺什麼**（新遊戲啟動後）：

```csharp
var radar = new LiveEventRadar(new GameKnowledge(data.DataDir, data.SavesDir), bs, 3);
radar.ExplainUnmet(radar.Graph.ByEvent[108]);
```

可以對照 `s.EventScans`、`s.SkippedEvents`、`s.UndecidedEvents`、`s.EventRecordState(108).Completed`。靜態依賴和雷達只拿來找線索，要以實跑為準。

**休達往返**：從伊斯坦堡出港的 E106 開始記日，回程看 E93 的日期差 ≤30 和旗標 33。不能只看「播過 E93」。

**開局勢力**：
- 398 是李家劇情之前的東亞勢力。
- E35 會扣杭州 40、10 和沂州 5 點股，依公式推算剩 175。
- 請在開場結束、第一次能操作的杭州街道，讀 `s.World.Forces[s.World.PlayerForceId].SeaAreaInfluence[5]` 確認。

**七證位置**：
- 讀該局 `s.World.Items[148..155]` 各件的 `PosX`／`PosY`；
- 取得情報之後才能搜；
- 不要假定換種子一定會換位置。

**完賽判定**（交件前自己先查）：
- 七證 #148～154 都有 `(s.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0`；
- `s.EventRecordState(56).Completed`；
- `new LiveEventState(s).EndingRequested`；
- 最後回到 `s.Pending.Screen == ScreenId.TitleView`。

以下都不算完賽：`PlayedEvents` 裡出現 56、只拿到七張圖、戰敗回到標題。

## 七、地圖與航線資料

舊筆記提到的 `ports.json`、`route_px.json`、`influence_towns.json` 沒有附在兩個倉庫裡，不必等。改用：

| 資料 | 位置 |
|---|---|
| 港口出海點 | `data/town_statics.json` |
| 補給村 | `data/supply_villages.json` |
| 自航連線 | `data/sail_routes.json` |
| 風帶、洋流 | `data/climate_zones.bin`、`data/ocean_currents.bin` |
| 地形格 | `data/world_cellclass.bin`：每格 16 像素，2,500 × 1,250 格，東西相接。0 海、1 沿岸、2 陸 |

- **估港距**：`RouteDistance.Pixels(s.World, data.Texts.SailRoutes, a, b)`。沒有連線時會回傳直線距離的 1.5 倍，不代表能自航。
- **手動繞陸**：`PassMap.Shared(bs.Queries.For(s.World).Sailing).FindPath(x1, y1, x2, y2)`，輸入世界像素。
  - 注意 `PassMap.Level` 的編號跟原始海圖相反：0 陸、1 近岸、2 開闊水面。
- 最後一律用實際靠港的總刻數選路。
