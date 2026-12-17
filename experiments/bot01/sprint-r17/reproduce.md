# BOT01 R17：李華梅 Sprint 研究重跑

**D1272+36（61092 刻），七證、E54、E56、回標題均成立。不是正式 B 成績。** 採原 Sprint 研究開局（503003、資金 99,990,000、經驗加成）、不錄帶，沒有可宣稱正式驗帶的簽章。相對相同條件的 D1275+0 快 2 天 12 刻，仍未越過 1200 天。

## 固定來源與重跑

- 演算法基底：enjoylyingflat2/uw4-algo 的 codex/huamei-b-sprint，1418fa6b842810bcf05d77ae959f0a05cdea835c。感謝原作者提供 Sprint；沿用原授權。此目錄僅提供 BOT01 對該版本的差異，不改原分支。
- 遊戲：enjoylyingflat2/uw4-game，f65a9713691fa784f2ab7332ec59044dd190a08a；資料指紋 8f495a4803c97ec0fa1136b9。使用該版完整資料與 Uw4.Bot，不換 master、不改 Core。
- Linux / .NET SDK 10。在已取回上述演算法 commit 與下列 patch commit 的 uw4-algo 倉庫根目錄，用旁邊已備妥的 uw4-game-f65 進行。請用新目錄：

```bash
set -eu
G=$(realpath ../uw4-game-f65)
P=$(mktemp)
git show a398ec39a9834e2779b4696b6c759a639c6ff64c:experiments/bot01/sprint-r17/route.patch > "$P"
sha256sum "$P" # 8b28b9f7b9972fcf9ef4ab2db0f7462474a9e3f1bb5401d774c32346ed62020d
git worktree add --detach ../r17-algo 1418fa6b842810bcf05d77ae959f0a05cdea835c
git -C ../r17-algo apply --check --directory=tools/huamei-b-sprint "$P"
git -C ../r17-algo apply --directory=tools/huamei-b-sprint "$P"
dotnet build "$G/src/Uw4.Bot/Uw4.Bot.csproj" -c Release
cd ../r17-algo/tools/huamei-b-sprint
dotnet build Sprint.csproj -c Release -p:GameRoot="$G"
dotnet bin/Release/net10.0/Sprint.dll r2 "$G" run --notape > full.log 2>&1
tail -12 full.log
```

## 變更與實測

1. 旗艦 11 號位在原改裝批次換物資艙，鬼船戰備時還原。#21 後實剩 37 天補給，達原本 28 天門檻，直航 T71。
2. T34 遇攔截與攻港時，兩撤後改由 T36 解開，不重撞同一港。保留 T35 回退、東南亞 T84 特定敵首都殘股改先返 T50 的條件判斷；後者本局沒有觸發證據。
3. 印度 T42 D944+35 已是第一（2028 對 1982），不為湊 +50 再繞 T77；當地 35 個動作、不過刻不扣金，拿 #177、觸發 E117、持 #158。此段少繞不代表整局等量節省。
4. 證物實持順序：#149 D179+22、#154 D541+34、#148 D708+30、#150 D911+39、#151 D956+26、#152 D1191+5、#153 D1265+19。分段結算標記可能較晚，勿混讀。
5. 單程序從頭跑完，1,649,263 個操作，終局金 53,162,674。雲端實測 Sprint 編譯 5.37 秒，遊戲程序 17:49:53.779 至 17:50:21.953（2026-12-17 UTC+8），約 28.17 秒，內部計時 27.85 秒。時間依機器而異。
