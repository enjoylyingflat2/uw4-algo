# E113 跨種候選｜503003 單次控制組原生對照

**完全吻合。這只核對了控制組 503003；503005 未開，沒有新最佳、沒有正式操作帶。** 原研究最佳仍為 53,612 刻（D1116+44）。

| 欄位 | 實際觀察 |
|---|---|
| 候選 | [固定修正版 24753a6](https://github.com/enjoylyingflat2/uw4-algo/tree/24753a6bfdfd0a0bcac1b96f2f3e60acbcbfd6de/worklog/bot02/reset/e113-title-seed-portability) |
| Core／資料／SDK | `f65a9713691fa784f2ab7332ec59044dd190a08a`／`8f495a4803c97ec0fa1136b9`／10.0.100 |
| 來源清單／執行檔 | `b39147881629684f9caf28880c316849e66bb6c94f08508367bf2f1bcc49ce31`／`58027c6dacb81641feb4abd60a58304e576661d65e8c350491796a7a250a7c76`；啟動前 15/15 逐檔讀回一致 |
| 唯一開局 | 普通標題→華梅，503003，`r2 <game-root> <new-output> --notape --seed=503003`；無續局、無重試，外部硬上限 180 秒 |
| 真程序 UTC | 2026-12-19T15:57:08.662209475Z → 2026-12-19T15:58:45.814630388Z，牆鐘 97.151669991 秒、遊戲程式報 96.69 秒，exit 0；stderr 0 B |
| 直讀結果 | 七證、E54、E56、首次 TitleView 真；t53612／n14190716／7,391,598 金／末簽 `b9ab38fe22b3d513`（以 `[FINISH]` 為準） |
| [外部核對程式](../verify-control.py) | exit 0；十行 q／船員／補給原生收據逐行完全同採用版，七證和原 t/n 順序、E263/E264/E113、末簽都吻合；另核真 E112 t46403/n13991372 |

同一局先實錄 E113 尚未播 t41232/n13983939；真 T51 E112 t46403/n13991372；W26 真 E112/E263 各一次且五證在手 t46461/n13991548。E264/#178 t48637/n13999167、原離港呼叫查 E113/E264 各一次及 #178 於 t48637/n13999169。這個 E113 數字是末次原碼頭確認後的呼叫點，不是臆測首播播完的確切時間。真 q1053 是、實扣 1,332、恰 +48 刻、實募 27；q1214 否零時零金，配 144／10，水糧各 250、16 日，正常手動出港 t48685/n13999189。

## 原件與重現

- [完整 stdout](stdout.log.gz.b64) 46,871 B 未裁切；`base64 -d stdout.log.gz.b64 | gzip -dc`。原 SHA256 `9efddb640262bf1043a0c0f27da684715a617d626efbf5c56ec59849dffe235b`；確定性 gzip 15,347 B，SHA256 `cc0a21e0f80e103e4d77d3a4f290517b5128383846ce8b44f42d38e83b1210d3`。原件獨立提交 `967b198686c178041e2bfe4449af3d77a86c6152`。
- 未壓縮空 stderr SHA256 `e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855`；原正規啟閉收據 SHA256 `20b87b437abd5774efa7062df327357ef2693578e3a57e62ad16038ebfec4190`；外部核對 stdout SHA256 `5bcda36f26f322ef4570de79fab6fa4070d99b53c28848d5697102280b1b234f`；絕對 E112 原行 SHA256 `c3e078175b321e794fdcb42239f5f960d15095926e80c1d909fcf7eff355ed1a`。
- 控制原件使用不可變 [46947ce0 十行原生收據](https://github.com/enjoylyingflat2/uw4-algo/blob/46947ce06d1b2469d92e618459258cf6970e9115/worklog/bot02/reset/t47-e113-receipt/native-crew-receipts.log)，SHA256 `5cf01d4535d2a949dbe77af797a4de97b83d811823b585106205cbfd3d34417a`。外部核核結果：`engine=0 comparator=0 exact_E112=0`。
- 設定未額外啟用觀察：`R3WIND_START=loan BOT02_MODE=x2 R5G=mix R5CAP=joint99 R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R6CASH=56000000 DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6`。

本項在完成控制後停止。任何 503005 嘗試仍需另外取得策略主導與主控的明確放行。
