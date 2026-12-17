# BOT01 R46a｜D859 麻六甲的 F16 清家前檢查

**診斷而已，5/7 未完賽。** [R41](../../w21-r41/reproduce.md) 正常標題前綴至 t41232、n13983939、D859+0、5 月 10 日零時，仍在 T47。原始 [full.log](full.log) 前 300 行與 R41 本地父本比對，僅忽略 elapsed 秒數後完全相同。未使用儲存檔，未更動 Core，Seg5 未輸入任何操作，記錄前後 RNG 不變，沒有開戰、宣戰、追加投資或改編船隻。正常建置 5.41 秒、0 警告 0 錯誤，單程序牆鐘 100.780 秒、exit 0，時間見 [times.txt](times.txt)。

## 實測與判斷

- F16 庫銀 **961,756**，本據 T50 雅加達獨佔 100%，T51 58%、T52 67%、T53 87%、T83 79%、T84 88%、T93 5%。七港都未發現。與我方關係 0、友好 45。T47 公會開，當下說服128，文書選項 0/1/4，宣戰對象有15、16；這是規則只讀查詢，沒有實際寄信。
- P51 的艦隊 #20 在 (32245,10413)，#35/P67 在 (32892,10684)，#36/P68 在 (33388,10848)。三支都在海上，皆模式 1、各五艘、目標 T84 泗水。不能把艦隊的 CurrentTownId 當已停靠。不是等在雅加達外就能立刻交戰。未驗當時點選框。
- 目前下次月初在 t42288，尚有22天。若持股與行情完全不變，月底獨佔港稅 360（TownEconomyRules.cs:285–310），並非整月所有收入。另有中途貿易、投資、戰利金減免，不能將初始庫銀或靜態帳面替代真實餘額。
- 本隊餘金13,632,558，續航9天。29型旗艦80/80、84人、1曲射砲艙，砲手空缺，實際角色砲術0；27型僚艦30/30、10人、無砲艙無船長，退回一般船員砲術58。角色潛力 P3、P13、P14、P15、P24 的 stat 6/room 0 為400，不是這支編隊已具有相同砲術。帆力與現有糧水見 full.log。
- [既有門檻](../gates.md) 所述模板重建，在**完全不計月結、貿易、俘獲收入扣款、隨機補船及其他隊損失**之簡化模型下，每次全滅後，庫銀依序 961,756 → 591,556 → 221,356 → 18,556 → 6,556，再一次才有機會併入其他現役。若兩支援隊仍在則還得再全滅一次，即示例共六輪；非實際戰數或嚴格下限。就算忽略其他成本，6 場 5 次恢復以單日 1/3 作粗估，光模式恢復即約15次午夜，並有航行、作戰與重整。依當下實證，**不建議為 15 天目標續跑這條 D859 直接攻總司令路線**。

## 重現

從同一 R41 乾淨來源另起副本，在副本根目錄套用 [route.patch](route.patch)，以同一 Core f65a9713691fa784f2ab7332ec59044dd190a08a、fp 8f495a4803c97ec0fa1136b9 既有 Release 相依 DLL、離線套件來源建置。唯一變更是 Seg5 入口純記錄後退出。R41 的一般開局預設 seed 503003。

```sh
git apply route.patch
export BOT02_MODE=x2 R5G=mix R5CAP=joint99 R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R6CASH=56000000 R3WIND_START=loan
export DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6
dotnet build Sprint.csproj -c Release -p:GameRoot="$GAME" -p:NuGetAudit=false -p:DisableTransitiveFrameworkReferenceDownloads=true -p:UseSharedCompilation=false --disable-build-servers --configfile "$OFFLINE_CONFIG"
dotnet bin/Release/net10.0/Sprint.dll r2 "$GAME" "$PWD" --notape
```

SHA256 full.log：`69746ede7317f816470fadf071e0bb200711b59d7106b119f524a434d4f7a0bc`；route.patch：`61098cec5d3aa1670d3504e56aef9ef6e985a33fb5015401e3a2079490c6c316`。
