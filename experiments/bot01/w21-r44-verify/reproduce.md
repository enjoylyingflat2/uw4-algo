# BOT01 R44｜獨立重建、同局重現

2026-12-17 20:12:39.496–20:14:30.261（台灣）。**D1116+0／53,568刻，14,190,317步，金7,266,254，末簽 `8b9d41b3b4d5aec9`。** #148–154 都真持有，E54、E56、首度回標題皆真。不是新的更快成績，亦非正式官驗帶。獨立離線建置5.37秒、0警告／0錯誤；唯一遊戲程序由標題至首度回標題，牆鐘110.763秒、內110.33秒、exit0。

| 物證 | 真刻 | n |
|---|---:|---:|
| #149 | 10,716 | 13,050,645 |
| #154 | 25,574 | 13,400,677 |
| #148 | 31,627 | 13,407,438 |
| #150 | 38,558 | 13,507,165 |
| #151 | 40,617 | 13,983,038 |
| #152 | 49,791 | 14,001,008 |
| #153 | 53,223 | 14,189,262 |
| E54、E56、首回標題 | 53,568 | 14,190,317 |

R44 焦點完全重現：T47 出港 t47092，泗水第8次引出 E105，t48044 抱回幼魚 → t48106 靠港 → t48154 換幼魚並買1箱魚翅 → t48361 麻六甲，E113 真。兩次完整 stdout **387行**，僅正規化 `elapsed` 和 `sec` 後逐字相同。獨立原始 stdout SHA256 `1f53c3f52e15af3b0e5277f7c0076c330e1795c47611a621b4b5c53f65bb361e`；原 R44 stdout SHA256 `22ad229e8b78ab82bdd6b6ac58adaf1aa91feb6a2f1026b8af3b0887841502b8`，同原公開紀錄。

## 從已提交來源重建

1. 使用 [R40](../w21-r40/reproduce.md) 的 [BOT02 W21 腳本](https://github.com/enjoylyingflat2/uw4-algo/tree/a06d12732a4760fd79b26e8d4b57f9ebee24b923/worklog/bot02/reset) 和 Sprint `1418fa6b842810bcf05d77ae959f0a05cdea835c`。九個腳本的 Git blob 與該提交逐一比對，產生器驗原始 Sprint blob。**產生程式碼時就設 `R3WEST_CARGO=1`**；這個值影響生成的 C#，不是只在執行時設定。使用原產生器，只在它第一次要呼叫 `dotnet build` 時正常結束生成階段；不建置、不執行 W21。第一次生成環境漏此值，位元組檢核即停在生成階段，沒有啟動遊戲。第二次 R40 生成15/15與原本完全相同。
2. 依序 `git apply --check`、`git apply` [R41 patch](https://github.com/enjoylyingflat2/uw4-algo/blob/d1841331bc87e5812d4c8db06ac94204af9443ca/experiments/bot01/w21-r41/route.patch) 和 [原 R44 patch](https://github.com/enjoylyingflat2/uw4-algo/blob/7d151be4b3f55f7d58cb8696c85dd2c9cc0aaf0d/experiments/bot01/w21-r44/r44.patch)。各層15/15來源位元組相同。標準 R44 patch SHA256 `289b40ed06713ee66d477ae42ce2f41a94f1137b7ba3636ff63e0399e050930b`，沒有額外 code patch。
3. 新目錄沒有 `obj/`、`bin/`，使用釘版 f65a9713691fa784f2ab7332ec59044dd190a08a、乾淨遊戲來源和離線 .NET 10 重建自己的 Sprint。開局驗指紋 `8f495a4803c97ec0fa1136b9`、種子503003；普通標題開新局，不使用之前的 R44 binary、快照、錄帶或結果替代。執行前確認沒有另一個 Sprint 遊戲程序。

```sh
dotnet build Sprint.csproj -c Release -p:GameRoot="$GameRoot" -p:NuGetAudit=false \
  -p:UseSharedCompilation=false -p:DisableTransitiveFrameworkReferenceDownloads=true \
  --configfile "$OfflineNuGetConfig" --disable-build-servers
DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6 \
R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 \
R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000 \
dotnet bin/Release/net10.0/Sprint.dll r2 "$GameRoot" "$PWD" --notape
```

已提交入口要求 `--notape`；兩次都沒有 R44 操作帶。現有 6,651 步樣本是 e63／種子20261124，不適用於本候選。沒有另開遊戲、沒有官驗驗收報告，不能列為正式帶成績。Core/main/Windows 未更動。