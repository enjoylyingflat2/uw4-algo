# BOT01 R40：原樣交叉驗證 BOT02 W21，D1121+09

這是 **BOT02** 的 16 方向風時航路，僅從第一次倫敦借藥開始作用。不是本分支改良，不是已官驗成績。釘版 Core f65a9713691fa784f2ab7332ec59044dd190a08a；clean Sprint 1418fa6b842810bcf05d77ae959f0a05cdea835c；data_fp 8f495a4803c97ec0fa1136b9，seed 503003。只從標題起跑，56,000,000 是正常交易目標，不是初始注入。

## 重現

依 [BOT02 原說明](https://github.com/enjoylyingflat2/uw4-algo/blob/df9c03b/docs/huamei/bot02/RESET_RUNBOOK.md)，取 [固定腳本](https://github.com/enjoylyingflat2/uw4-algo/tree/a06d12732a4760fd79b26e8d4b57f9ebee24b923/worklog/bot02/reset)；本次對入口與全部八項必要依賴的本地 Git blob 一一驗與來源匹配，wrapper 再驗 Sprint source 的 hardcoded blobs。Linux 補 `RestoreConfigFile` 離線套件源與 `DisableTransitiveFrameworkReferenceDownloads=true` 兩項建置環境，不改任何程式或遊戲。正常執行：

```sh
DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6 \
R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 \
python3 "$lab/r3/wind-after-loan.py" "$GameRoot" "$base/w21" 56000000 --source "$src"
```

## 實證

- 初次借藥 t12339 / n13145896；其後 35 個寬航法規劃。七證：#149 D223+12、#154 D532+38、#148 D658+43、#150 D803+14、#151 D846+9、#152 D1046+19、#153 D1113+45。
- 2026-12-17 18:51:17.888–18:53:08.210 UTC+8；wrapper 110.373秒、內110.01秒；建置另 5.088秒、0警告／0錯誤。
- **D1121+09**，t53817 n14190191，金7,446,725。末簽 e721a34a1a4fe406、seven=True、E54=True、E56=True、title=True。比 [R33 D1158+12](../w11-r4-r33/reproduce.md) 早37天3刻。
- stdout SHA256 06a6645e076e4b0e71ad963c8219e0c94447de534b5e1bceee2f065841d36c4c。和 BOT02 的 [原始 stdout](https://github.com/enjoylyingflat2/uw4-algo/blob/a06d12732a4760fd79b26e8d4b57f9ebee24b923/worklog/bot02/reset/r3/wind-after-loan.log) 逐行核對，只把 elapsed 和末行 sec 計時欄標準化後，其餘全文一致。沒有官驗讀帶。