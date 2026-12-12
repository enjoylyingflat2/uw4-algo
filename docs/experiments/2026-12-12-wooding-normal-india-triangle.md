# 伍丁印度洋開局：三角交易 33.75 天實賺 23,820

從 E37 正常 170,000 開局，原三船有 5+4+1 貨艙，調水手為 71/80/64，不買船、不改裝、不投資，不注資。這是獨立開局，不把現金加到既有東亞路線。

| 航段 | 貨物（各 10 箱） | 買 → 賣 |
| --- | --- | ---: |
| 巴斯拉 #38 → 荷姆玆 #41 | 乳酪 | 4,400 → 13,830 |
| 荷姆玆 #41 → 馬斯喀特 #40 | 硫黃 | 5,840 → 14,500 |
| 馬斯喀特 #40 → 巴斯拉 #38 | 魚肉 | 2,370 → 10,400 |

毛利 26,120；三趟補給共 2,300，純交易淨利 23,820。另有獨立月結淨增 11,623。t1620（33.75 天）回巴斯拉，現金 205,443。不能用本輪報價推定每月回報；重買時須再讀庫存、配額與實價。

## Linux 重播

```sh
core=/absolute/path/to/uw4-game
dotnet build checks/core-wooding-normal-triangle/Smoke.csproj -c Release -p:Uw4GameRoot="$core"
dotnet checks/core-wooding-normal-triangle/bin/Release/net10.0/Smoke.dll "$core"
```

執行 Core `1a250461`；當時官方 `15cee38c` 與其僅稽核文件有差。程式 SHA-256 `fa0d6fabac18fa0237f30fd4640a454899cc19f547f55a61b9deb7769020d5ed`，多次重播日誌逐字一致，SHA-256 `052fa8a6ce0ddd1e70ce778f45f006e1227f5a4d83d2d7b3f959ffe731d54463`。
