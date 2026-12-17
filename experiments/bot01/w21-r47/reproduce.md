# BOT01 R47｜首程先收 #177、回程巴斯拉當地合圖：航段有效，整局淘汰

乾淨 [R41](../w21-r41/reproduce.md)，不疊 R44/R45/R46a。f65a9713691fa784f2ab7332ec59044dd190a08a、data_fp 8f495a4803c97ec0fa1136b9、種子 503003 從標題，以普通操作跑唯一一局。不改 Core/main，無正式官驗帶。

## 實測

| 事件 | R41 t | R47 t | R47 差 |
|---|---:|---:|---:|
| 卡利亥特 #177/E116 | 40,210 | **3,531** | 早段裝大鷲後請酒，花10,043,800，IN=1309，0刻 |
| 巴斯拉 #184/E276 | 39,688 | 40,363 | +675 |
| #158/E117 | 40,210（T42） | **40,363（T38）** | T38 旅館0刻，兩件素材同持才過 |
| #151 | 40,617 | 40,829 | +212 |
| 抵麻六甲 | 41,232 | 41,440 | +208 |
| F16 解散 | 46,248 | 46,624 | +376 |
| E113 | 48,540 | 48,745 | +205 |
| 七證／E54／E56／首標題 | 53,691 | **53,765** | **+74** |

T38 當地合圖保留原48刻住宿，直接出灣取 #151，不返卡利亥特。#184→#151 929→466刻，該段真省 **463刻**；但早期請酒會消耗金錢、改變亂數狀態，R47 到 #184 已晚675刻。不能把465上下的航段差從未改的 R41 整局直接扣。R47 **D1120+05**，慢 R41 74刻、慢 [R44](../w21-r44/reproduce.md) 197刻。七證、E54、E56、首標題皆真；末簽 `66972ad867730b5e`，n14,114,177，金10,110,423。離線建置4.91秒、0警告／0錯誤；run牆鐘102.566秒、內102.19秒，exit0。原始 stdout SHA256 `10287334130b66f518372c64bfede9319ad6f8a7502c83f13052b9fcc69094eb`。不替代現有基準，不重跑此變體。

D30+16/t1456 使用原生讀取條件，不打開公會、不送信：F16 庫銀102,876、本據T50、關係0；1艦隊1艘（#20/P51，32425,10633，船ID106）。T50未揭、F16 71%／空29%、經濟2900／武裝3500；其餘敵股 T51=31，T52=21，T53=31，T83=12，T84=30，T93=5。T47 公會發信前提成立，對 F16 有選單類型0、1、4，無 K5。原始 JSON 的艦船欄是 byte[] Base64，`ag==` 即106。

## 重現

按 R41 指引另建獨立目錄，`git apply route.patch`。離線 SDK 建置；`GameRoot` 必須是已釘 f65。

```sh
dotnet build Sprint.csproj -c Release -p:GameRoot="$GameRoot" -p:NuGetAudit=false \
  -p:UseSharedCompilation=false -p:DisableTransitiveFrameworkReferenceDownloads=true \
  --configfile "$OfflineNuGetConfig" --disable-build-servers
R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 \
R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000 \
dotnet bin/Release/net10.0/Sprint.dll r2 "$GameRoot" "$PWD" --notape
```