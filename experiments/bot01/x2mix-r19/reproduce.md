# BOT02 x2mix｜BOT01 獨立重跑 R19

**D1221+7，七證、E54、E56、回標題，與 BOT02 公布的遊戲刻、操作數和末簽一致。** 這不是 BOT01 原創，也不是正式 B：滿值研究初始化，503003，從標題起跑，無錄帶、無正式驗帶。只跑一個程序，未拼接 R17 或 jpre99。

- [原作與資料](https://github.com/enjoylyingflat2/uw4-algo/tree/f71fac9f16f4c82653f55471aa5b3d86d4c65515/worklog/bot02/reset/r5)，使用該 commit 原封的 ghost.py、上層 run.py、r2.py、combo.py。
- G：uw4-game f65a9713691fa784f2ab7332ec59044dd190a08a，Git tree 2a1218959996ef5c16eeeba0f1668205c22b0103、乾淨已追蹤檔、Release Uw4.Bot 已建置；S：uw4-algo 1418fa6b842810bcf05d77ae959f0a05cdea835c 的 tools/huamei-b-sprint。Git HEAD、原始碼 blob、資料指紋驗證均保留。Python 3.12、.NET 10。本次預設 NuGet 線上來源 403，未啟動遊戲；改用本機已裝 SDK、無遠端來源的 NuGet.Config 及 DisableTransitiveFrameworkReferenceDownloads=true，建置才成功。
- 在上述 f71fac9 的 uw4-algo 工作樹執行（OUT 為新路徑）：
```sh
python3 worklog/bot02/reset/r5/ghost.py "$G" "$S" "$OUT" x2mix
```

2026-12-17 17:59:52.581 UTC+8 開跑；建置 5.583 秒，遊戲程序牆鐘 27.786 秒。下列原始輸出節選：

```text
[gem01] commit=f65a9713691fa784f2ab7332ec59044dd190a08a data_fp=8f495a4803c97ec0fa1136b9
[FINISH] tick=58615 rs=1dfe5d5e08f55c55 seven=True E54=True E56=True title=True
  最終成績: D1221+7 (tick=58615, n=1691445)
```

本次原日誌 SHA-256：a8386532f4f1221b46a1bd4f6a12d9c6d5338fccdad8f0a596a836ee71cd37a2。日誌含計時，不以文字雜湊代替末簽。

## 下一個可獨立驗證的假設

T36 D789+6 清後開普敦 T35 敵股回到 10%，T34 還有 2%；到 T75 D802+3 時兩港殘股 10%、6%，T37 D810+3 清完仍同。至 D842+3 F12 解散，這 32 天包括發信及等待，不全是住宿。可試從 T36、T75 依實際回購量提前寄，讓既定航程吃掉計畫延遲。另版結果與此基線分開。