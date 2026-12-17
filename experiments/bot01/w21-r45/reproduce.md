# BOT01 R45｜關島先大阪未獲放行，正常退回 R41

以乾淨 [R41](../w21-r41/reproduce.md) 父本、f65a9713691fa784f2ab7332ec59044dd190a08a、data_fp 8f495a4803c97ec0fa1136b9、503003 從正常標題跑唯一一局。沒有疊 R44、沒有修改 Core/main，沒有正式官驗錄帶。

| 實際事件 | 遊戲時鐘 | 驗證 |
|---|---:|---|
| F16 正式解散 | D963+24／46248 | F16 股為空，E112 正常成立 |
| T47 E113 → 廣場 E141 | D1011+12／48540 | E141 完成＋旗4，耗0刻 |
| 關島 #185、守門 | D1027+10／49306 | #171/#178/#185 真，F16 剩股0；F17 交戰且大阪100%敵股，走 R41 舊序 |
| 馬尼拉、#152 | 49830、49987 | 關島→馬尼拉 524刻；馬尼拉→#152 157刻 |
| 大阪首訪 | D1056+31／50719 | 此時 F17 關係已0、仍100%占大阪；首訪 E278 真 |
| 澳門 E281、大阪 E96 | 51308、51598 | 大阪→澳門 541刻＋事件48刻；澳門→大阪290刻；#152、E96、旗34同真 |
| 終局 | **D1118+27／53691** | 7/7、E54、E56、首次回標題均真。與 R41 差 **0刻** |

實際較早時點的 F17 交戰與滿股擋住新排序；沒走新路，不把靜態小2,304px當成省時，也不聲稱已定位 F17 轉非戰的精確時刻。照計畫不再重跑同一守門。末簽 `c34afcad9cf0e449`，n14,189,529，金7,274,742，與 R41 一致。移除 8 條 `[R45]` 儀表行及標準化 `elapsed`／`sec` 後，R41 與本局 stdout 384 行逐行相同。建置4.57秒，執行牆鐘100.822秒、內100.48秒、exit0。原始 stdout SHA256 `01f71c6cb52a14e2730bbf917631fef0ec0e6b1b4dc3ad283057fd4704ceab84`。

重現：依 R41 重現指引建乾淨獨立目錄，再 `git apply route.patch`。離線 SDK 建置，`GameRoot` 指向已釘的 f65。照下列環境從標題完整跑 (研究無帶)：

```sh
dotnet build Sprint.csproj -c Release -p:GameRoot="$GameRoot" -p:NuGetAudit=false \
  -p:UseSharedCompilation=false -p:DisableTransitiveFrameworkReferenceDownloads=true \
  --configfile "$OfflineNuGetConfig" --disable-build-servers
R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 \
R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000 \
dotnet bin/Release/net10.0/Sprint.dll r2 "$GameRoot" "$PWD" --notape
```