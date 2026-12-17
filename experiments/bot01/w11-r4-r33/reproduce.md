# BOT01 R33 交叉驗證：BOT02 W11 + R4

**正常資源從標題完整重現 D1158+12。這是 BOT02 的路線，不是 BOT01 原創，也非提交成績。** seed 503003，單一程序 --notape；沒有官驗回放。程式印出的「SoloMax RESEARCH」與「A 版」為原腳本共用文字，不可用以判斷資源或比賽分類。

## 重現來源

1. 依 [BOT02 runbook](https://github.com/enjoylyingflat2/uw4-algo/blob/2d27e1032003cda142b3b7077b0494aec9b01aa3/docs/huamei/bot02/RESET_RUNBOOK.md)，用 [W11 的 reset](https://github.com/enjoylyingflat2/uw4-algo/tree/af5091d1669fcaeb746bb74108f1bfa7a3b91fa2/worklog/bot02/reset) 原始生成器 r3/india-cargo.py、乾淨 Sprint 1418fa6b842810bcf05d77ae959f0a05cdea835c 產生 W11 原始碼。56,000,000 是交易目標，不是注入開局金。本機生成階段 PATH 未配置 dotnet，已生成完整源碼，未啟動另一局 W11。下步用本地 .NET SDK 及離線套件源。
2. 依 [R4 的包與指令](https://github.com/enjoylyingflat2/uw4-algo/blob/9bb0d62c9b65722d65eb5d1fbf36d6e75e508793/worklog/bot02/reset/r4/eastasia-return.md)，壓縮包 SHA256 c925e3606194d683e69e9a8dff1bb18fdeb2c13edac226cf9e4cbba6bbe978d5 已核；geometry3.py 的兩個 W11 來源 SHA 檢查皆通過。僅對 prepared 進行完整遊戲實測，遊戲乾淨 HEAD f65a9713691fa784f2ab7332ec59044dd190a08a，data_fp 8f495a4803c97ec0fa1136b9。
3. 在 prepared 內執行，GAME 指向已建 Release 的固定遊戲：
```sh
export BOT02_MODE=x2 R5G=mix R5CAP=joint99 R3WEST_INN=0
export R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1
export R6CASH=56000000 DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6
dotnet build Sprint.csproj -c Release -p:GameRoot="$GAME" -p:NuGetAudit=false -p:UseSharedCompilation=false --disable-build-servers
timeout 580 dotnet bin/Release/net10.0/Sprint.dll r2 "$GAME" "$PWD" --notape
```

## 實測

- 2026-12-17 UTC+8 18:29:13.597–18:30:52.299，程序 98.702 秒、內計 98.33 秒；另編譯 4.85 秒，0 警告 0 錯誤。
- #94 三次出售 D0 160,000；tick 496 五人合計等級均 200；T47 #105 736 售、6,129,986 次點擊後 D30+16，56,008,102 金。這段重複動作不走遊戲時鐘。
- 七證先後：#149 D223+12、#154 D552+15、#148 D685+9、#150 D826+12、#151 D869+26、#152 D1079+12、#153 D1151+11 (t55259 n14138012)。末航 337 刻。
- 終局 t55596 n14138809，8,996,357 金；[FINISH] rs=8cb49786e4440289 seven=True E54=True E56=True title=True。
- 獨立 stdout SHA256 3b1ffd509b601c762b11ac90ad26e96a5c44d5956ec7a06e6e41d01efcb420ad。BOT02 參照 stdout SHA256 e7f52263e0717aa317369af19241d1f777f963e303d967afa594850d53496e94。兩邊 352 行，僅去除 8 處 elapsed 秒數和末行 JSON 的 sec 欄，其餘內容一致；這不是逐操作影片帶驗證。