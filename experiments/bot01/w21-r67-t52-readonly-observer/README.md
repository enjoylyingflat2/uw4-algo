# R67：獨立重現 R66，唯讀定位安勃那 T53 收尾

**結果：D1110+16 / t53296 / n14165225 / ddfbfcb979f3deec / 8,569,922 金。** #148–154、E54、E56、首返 TitleView 全真。這是 f65 的原樣研究重現，不是官方 tape，也沒有新速度紀錄。

基準為 [R66 canonical](../w21-r66-london-native-hire/README.md)。從已驗 R65 乾淨隔離副本先套 R66 patch，再套 `r67-observer.patch`。後者只加 `TapeSession.Exec` 的兩個前後讀取呼叫和觀測器一檔；沒有新增玩家步、沒有調用 RNG、沒有更改事件、資料、Core 或 main。從 R67 stdout 剔除 208 行觀測、正規化牆鐘文字後，**R66 原 886 行全部逐條相同、無差異**。原始完整檔只留執行端；見 `execution.txt` 的完整 SHA-256。

## 真觀測

- **第一次回購：** t42317 第一次安勃那清城後，T53 方案仍是 F16 首都且剩 3%。R67 raw L798，主隊在首訪 T52 的原投資對話本來就過刻 t42712→42760，T53 3→7。期間只有 t42720 一個原生午夜，沒有在途計謀；F16 模式1 #20/P51 從 T53 目標港停航切往 T52，國庫 823318→816338。此窗口吻合原生商貿後投資；不能由一個玩家過刻斷言逐個內部子寫入。t42317 才委託一封 K8，最早同一個 t42720 午夜；f65 先跑 NPC，再結算 K8。一封最多 −6，不足以將那個 7% 歸零，不能算提早遷都。
- **第二次回購：** raw L845，主隊在 T51 原軍投對話 t43487→43535，T53 7→11；只有 t43488 一個原生午夜，仍同遊戲六月，沒有到期計謀。模式1 #36/P68 從 T53 目標港停航切往 T52，F16 國庫 820819→815041。與模式1商貿後投資相符，不是月初派隊；真正六月／七月邊界是 t43727/43728。
- **首次可部署還只是判定，不是畫面實見：** T52 真靠港、街上閒置 t42712、t42760、t42856，正常參謀是 **P24**，謀略400，原生每日門檻223、270、364；P3 可任用424。玩家4..13十槽都空，F16首領 P51 TalkMark1、T53 已發現且同區敵股正，酒館存在。沒有另開當時酒館，故不稱已看見或已選到 K8。
- **真正的 864 刻：** t44027 第二次清 T52 後只剩 T53 11%；此後沒有其他 F16 據點回生。真 K8 在 t44171、44219、44267、44315送出，原生結算依序 11→9→5→3→0（raw L954/961/968/990，msg399，末次再有解散363），t44891 正式解散，隨後原地 E112。同輪第五封 t44795 寄出，t45227 到期前已隨解散消失。**864 刻是原局尾窗，不是測得可省**。兩封早寄未測、不立下一場；不能把兩次回購或解散時點套用到改動後的路徑。
- **獨立原路邊界：** raw L812–834，T52 t42856/n13970161 原生選手動，立刻觸發一次撤退48刻，t42904 才回 Ocean；再 391 刻於 t43295/n13971282 真靠 T51。總439＝48撤退＋391航行，沒有第二次撤退，48不能預先列作收益。

來源：f65 `SchemeRules.cs:339–387`、`SchemeRules.Settle.cs:480–527`、`WorldClock.cs:85–118`、`NpcFleetRules.Tick.cs:736–755`、`NpcFleetRules.PortTrade.cs:276–291`。具原始行號的最小摘錄見 `verified-excerpts.ndjson`。

## 獨立啟動、修正與驗收

首次未完整 pin 10 個外部參數：缺少 `R3WIND_START=loan` 令原航跡先分歧；並在 `MainCampaign.cs:79` 的 `int.Parse(Environment.GetEnvironmentVariable("R6CASH"))` 讀空，t1425/exit2 筆止，觀測器尚未開始（0 行）。該次原始記錄保留，不算作重現或候選。第二次取得批准後只補齊原封 runbook 的十個環境值，保留同一個 DLL、同一個觀測器、同一份 f65 資料。未開第三次，未寄新增 K8。

在 runner 目錄，從乾淨 f65 與本地 .NET SDK：
```sh
game=/path/to/clean-f65
export DOTNET_ROOT=/path/to/dotnet-sdk DOTNET_CLI_HOME=/path/to/dotnet-home
export PATH="$DOTNET_ROOT:$PATH"
dotnet build Sprint.csproj -c Release -p:GameRoot="$game" \
  -p:DisableTransitiveFrameworkReferenceDownloads=true --configfile /path/to/offline/NuGet.Config
set -a; . /path/to/canonical-env.txt; set +a
dotnet bin/Release/net10.0/Sprint.dll r2 "$game" /path/to/new-evidence-dir --notape
```

正確首麻六甲 t1456/n246993、原籌資到 56M；真倫敦 E124 t30823、新募36+34、離倫敦 t31015，#148 t31914、交貨 t33703、#150 t36006、#151 t38063、五證至麻六甲 t38656、F16/E112 t44891、E113 t47693、#152 t49152、#153 t52936、首 Title t53296。不能以 `RESULT_JSON.rs` 空字串判斷末簽（`--notape`）；以 `[FINISH]` 與末原生 Title 確認。
