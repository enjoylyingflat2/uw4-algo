# 伍丁富錢組同局首次通關

**12/11 09:32 最新 Core 完整重跑：** 官方 `cc49de765b9f241b21aa2a31b85e0edc852292e4` 相對執行版 `a517ef5534915aca950805b555971e378abab9f0` 只改審查文件。更新執行輸入並重建後，獨立用本分支完整入口、同一 `--india-hormuz-direct-karachi` 從新局跑出真 E113 t177404 與巴斯拉 E114 t180166（3,753.4583 日），七證、回標題與通關紀錄均通過。完整日誌 SHA-256 `d43b2ee4f55bd3dd46da8ff425123caf3bcbe6dd2919c7394452843169cdfd6e`。Core 審查另一條伍丁 D5569 輸入帶的格爾哈特陣營分歧並非這份演算法重播；兩者分開記。


**目前最快已驗：3,753.4583 遊戲日（180,166 ticks）**。另行選用荷姆→喀拉蚩直航，跳過地圖完成後的馬斯喀特停靠；七證、E113/E114、標題及通關位元均實驗通過。較下方首通快395 ticks，距十年剩4,966 ticks。[獨立補丁、旗標與驗證](https://github.com/enjoylyingflat2/uw4-algo/commit/5325c8f45202bb1145814b60f9d4ac1c6b19f8d8)。同樣重跑至 180,166：最新 Core `b9f3ae7a30f1782ae0b5d8d963811a5b25bc5719` 已全程通過，原首通仍為 180,561；再更新至 `4e0aa922663a20d19cbedeb3ab9e9813abce66b4`，同一官方重播入口與選用旗標仍真 E114 於 180,166。此頁下方維持原始首通，不與尚未完賽的加勒比線合算。

**最新版本全程重驗（2026-12-11 台灣時間）：** `core-audit` `29c6531a207810ed885d10ca16a591180bb301cf`，444 個輸入逐檔核對 Git 雜湊；沿用同一重播及 `--india-hormuz-direct-karachi`。真 E113 t177404；真 E114 仍為 t180166（3,753.4583 日），巴斯拉 #38、七證、回標題且通關記錄位元驗證通過。完整執行輸出 SHA-256：`dd1de3d93afce1eec7bf3722fc786804fbd248ad0b2c5cf11c5293931edb96a2`。 `0294a3fb912d5d12bcf638595f59d9713ecbd350` 的 444 個運行輸入逐檔比對相同，仍另跑同一入口重現 t180166 真 E114、回標題及通關紀錄。新版日誌 SHA-256：`f802dd97d3a22db0a1fd05ab73c6dfe22819bf18edbe7c6db114e1cfbdeb1180`。 `f5bde6bf445f5d3913af741a87fc8dbed098590f` 的 444 運行輸入也逐檔相同，仍重播真 E114 t180166。新版日誌 SHA-256：`0837577e100420041793e7922e7f22aee2d4d4d45aa7d2bdc38f8c09d2fbb333`。

**3,761.6875 遊戲日**（180,561 ticks，48 ticks/日）。十年線 3,650 日（175,200 ticks），仍差 **5,361 ticks（111.6875 日）**。這不是七角通關，也不是正常金錢組；只在開局事件後換一次起始金額成 99,990,000，後續動作由遊戲公開入口執行。

用 .NET 10、`uw4-game` 執行版 `a2668fef546966acc3d43c77a8dc8ed9cfd2bdf7`，在演算法倉庫根目錄執行：

```bash
bash checks/core-wooding-live-journey/replay-first-clear.sh /path/to/uw4-game
```

這支重播已用上述入口重新建置，在雲端從標題一局重跑。

## 跑通的關鍵

- 埃斯康特只剩首都 2% 時先停戰，再用參謀室計謀扣尾股；不要先打守港艦再救船。
- 依實況調帆走過好望角，馬達加斯加補給休息；印度東行從喀拉蚩補給，不硬直航到哥亞。
- 第一次卡利亥特照常取 E226。地圖實拿到後，第二趟從哥亞離岸走錫蘭，不再靠卡利亥特，避開 #30。真搜印度證後再反向繞開卡利亥特，回巴斯拉。

## 同一局的證據節錄

```text
DOCKED23 MARKET CAP65 rumor genuine both forces dissolved 8:90/17/450/450|9:70/5/450/450|13:70/0/450/450|15:70/0/450/450|16:70/0/56/62 t148545, TownSceneView/Action pos 9311/7826, actual 65/nav0, cap 98, dual zero 0/0, five True, flags67/68 3/3; 64:total100/ours100/foe0|65:total98/ours98/foe0|67:total98/ours98/foe0|68:total96/ours87/foe0; 
TERMINAL E88 t149670 at 67
TERMINAL #198 t150799 FoundItem 198, live position 9221/7199, radius 32, five earlier retained, India #195 False
EAST RETURN east of Cape nonhostile berth t164773 25039/11749 dock 74 90/72/252/76
EAST RETURN INDIA E225 Basra t168028 25369/6713 dock 38 90/72/611/609
EAST RETURN INDIA E226 Calicut t173582 28433/8848 dock 42 100/90/445/451|25/44/49/54|25/44/48/50
EAST RETURN INDIA E258 map #158 t174591 25370/6713 dock 38 99/88/511/510|25/44/79/80|23/40/80/83
EAST RETURN TRUE PROOF #195 FoundItem=195 at 29243/8070 t177664 29243/8070 dock 79 99/88/543/541|25/44/96/96|23/40/97/97
WOODING E113 VERIFIED t177710, first non-Basra berth #79
WOODING E114 VERIFIED t180561, seven proofs, port #38, screen TitleView
```

E114 驗收還同時要求七證持有、實際靠港、返回標題與伍丁通關紀錄位元。下一步先試能減掉至少 5,361 ticks 的整段路線，不為搶單一港的數字改壞劇情或全局。另一條經卡利亥特觀察敵艦後再起航的獨立路線也真通關（181,787 ticks），慢於本版，不是同一段拼接。

## 為何不能在第一次西行先取印度真證

在第一次，杭州 E223、卡利亥特 E224 與既有材料 #184 可以已成立，但 E226 同時要求 E225 與 **謝爾 #37 已在我方艦隊**（不能是另一艦隊的指揮官）。開局謝爾不在隊；伍丁唯一讓謝爾加入的公開劇情是亞力山卓 E254。卡利亥特回退分支 E227 只設旗標，不會補成 E226；巴斯拉 E228 的 10 萬金選項也得先有真正的 E226 才能看到。原始表中的 `required_events` 值是零基記錄序號，不能直接當畫面 E 編號。故原先「從東亞首次西行、在繞非洲以前先拿 #195」不成立。把只有 E225 的支線多跑一次巴斯拉，不會取消同局的往返；真正可比的取證順序替代必須先在亞力山卓收謝爾。此結論是規則核對，未增加任何新通關成績。
