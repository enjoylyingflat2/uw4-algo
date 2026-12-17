# R66 — 船不換、同一場看原生招募數配齊
正常資源研究對照，不是正式 tape。以 [R65 72c49444](https://github.com/enjoylyingflat2/uw4-algo/tree/72c494443898aad2a1b63aa69c3f99b4e65d09e5/experiments/bot01/w21-r65-bruges-vacancy) 的完整隔離 runner 從原生標題正常重跑，唯一玩家策略變化是同次倫敦 E124 後單一募員場次。測前已發佈 [硬閘](https://github.com/enjoylyingflat2/uw4-algo/blob/e20f6cb32e06a66a1959a45069b16b8a7ccf0ba8/experiments/bot01/w21-r65-bruges-vacancy/r66-native-recruit-preflight.md)。固定 Core f65a9713691fa784f2ab7332ec59044dd190a08a、503003、資料 8f495a4803c97ec0fa1136b9；無 Core/main/Windows、沒有寫世界或種子，沒有為了重試開第二遊戲。
 
## 實跑證據
- 同 bootstrap、原 R58 舊三錨及 R65 布魯日保留；真倫敦碼頭 E124 t30823/n13434268。原現役 #9/#8、84/10、#114 留在 #8；原兩艘標準10型 #18/#19、艦長 P7/P16 與貨艙無變。
- `verified-excerpts.txt` 所引原始行651–665：真 q1053 → 1066「募集了３６人」t30871；q1214 → 1066「募集了３４人」t30919；各48刻、各1601金。當前分配窗可用164、實各艦容量184/21/44/44、基本需求74/6/19/19，正常選擇留下84/10/19/19（132人），原生確認32人餘額，不再另外募。全成員及四艦船體／艦長原姿態、正常補給45日，補給和出港不另耗刻。沒有觸發回退。
- 保留原兩次成交，#90×5 t30967（48刻/5520金），#91×2 t31015（48刻/4704金）。實晚倫敦窗 30823→31015=192 刻，R65 30823→31399=576；單段真省384刻。至聖喬治仍真5甲冑/5洋槍/2大砲，E290–293 完成，交貨與取 #176 原序。

| 原路里程碑 | R65 | R66 | R66−R65 |
|---|---:|---:|---:|
| E124 倫敦碼頭 | 30823 | 30823 | 0 |
| 倫敦軍貨完成即出港 | 31399 | 31015 | −384 |
| 北海 #148 | 32337 | 31914 | −423 |
| 聖喬治交軍貨 | 34093 | 33703 | −390 |
| 非洲 #150 | 36434 | 36006 | −428 |
| 印度洋 #151 | 38446 | 38063 | −383 |
| 五證到麻六甲 | 39051 | 38656 | −395 |
| F16 真滅 | 45198 | 44891 | −307 |
| E113 | 47867 | 47693 | −174 |
| #152 | 49290 | 49152 | −138 |
| #153 | 53072 | 52936 | −136 |
| 首返 Title | 53448 | **53296** | **−152** |

全局研究最好 **D1110+16 / t53296 / n14165225 / rs ddfbfcb979f3deec**。末財 8,569,922；原生 #148–154 全持、E54/E56、首 TitleView。未進 1000 日（嚴格 t47999，尚差5297刻）。原 R56 T84 特判與股政策未動，兩局都沒有觸發19袋；實際F16解散港不同（R66 T52、R65 T50）。後續世界演化吃回232刻，不把倫敦384全列最終收益。沒有官方 replay，原 runner 顯示的通用「A版」文字不是認證，`RESULT_JSON.rs` 在 --notape 為空；以 `[FINISH]` 和末 `[R54]` 真簽為準。

## 重建
從已驗 R65 canonical runner 另起隔離目錄，`git apply r66-canonical.patch`，不要疊其他候選。檔案僅 `CampaignNorthProof.cs` 呼叫位置及本次局部 `R66London.cs`，未改全域 shadow/helper。
```sh
game=/path/to/clean-f65
export DOTNET_ROOT=/path/to/dotnet-sdk DOTNET_CLI_HOME=/path/to/dotnet-home
export PATH="$DOTNET_ROOT:$PATH"
dotnet build Sprint.csproj -c Release -p:GameRoot="$game" -p:NuGetAudit=false -p:UseSharedCompilation=false -p:DisableTransitiveFrameworkReferenceDownloads=true --configfile /path/to/official-validation/NuGet.Config --disable-build-servers
export R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000
dotnet bin/Release/net10.0/Sprint.dll r2 "$game" "$PWD" --notape
```
完整原始 run 檔保留在執行端（本提交僅上傳可直接檢視的原始節錄），429201 bytes，SHA-256 `c046f8dead26a3e68b129c0856198cc49ec55d09dbecab001e2c86758c7cfedd`，本機正規 gzip 計算出的 Git blob（非本提交檔案） `9ea7e05b543b3c205672c0b72a9c7e6460853500`。patch SHA-256 `75440ed575ba606bf9708d63f8904a82e39f18d73ee41bb9e4611c99a7951ff1`。離線 build 6.598 秒、0 錯/3 原警告；run wall 112.491 秒、exit0，僅一次正常遊戲。
