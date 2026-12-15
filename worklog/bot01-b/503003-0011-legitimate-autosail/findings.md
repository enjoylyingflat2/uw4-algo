# 華梅 B 第一輪：正常測量門檻與自動移動（未完賽）

依 bot01/huamei-b 起案 4126206d8a2e7050a590ddfd62a01f9b0bda6c92、main 1c26afb72f294c493a86f21550e967f00f37f2bd 的 README §2 與 KB02；釘版 Core e63c7e7437531c3182a439eb2e4a905b3454ca9c、資料 8f495a4803c97ec0fa1136b9。從標題主角3、seed503003 新開同一局。沒有修改 A、遊戲本體、資料、世界狀態或亂數，沒有讀檔、預看亂數或用測試自航入口。

| 點 | 步號 | 刻 | 規則簽章 | 實際結果 |
|---|---:|---:|---|---|
| 杭州正常開局 | 48 | 0 | 925b2a28092974a1 | 華梅在旗艦第14格（0起算，艦長室類型5），測量室空；五人測量113、114、115、98、112 |
| 正常自航入口先被擋 | 56 | 0 | 29ad1db7f9caf5ed | 碼頭出港→自動移動→航線圖泉州→確認；705「沒有測量員」，仍在選港 |
| 深水訓練前 | 184 | 94 | 2f374d4791b48a5e | (33731,6650)，IsNearLand 為否，兩船57/57水手 |
| 23次真空探索後 | 276 | 94 | 33a716236e07300f | 每次正常探索→是→讀台詞；合計92筆標「推骰」（是訓練段，不是預測或修改 RNG）。行久 P14 測量115→120，未繼續練；57/57不掉員 |
| 回杭州配員 | 563 | 318 | 0ecc6d2942380582 | 甲板未配置→選行久→第7格測量室類型3；華梅仍第14格，沒改船型或房型 |
| 同介面再次確認開始真自航 | 571 | 318 | 92896cc39cdd3aea | OceanSceneView + IsAutoSailing true，杭州、泉州均有己方正股 |
| 正常問泊並進泉州 | 800 | 546 | 32c66a38c664a268 | 228刻自航，D11+18；57/57，停城鎮畫面，無第2組實驗 |

無頭獨立程序用釘版 Uw4.Bot CLI 從頭重播 800/800，一致、末簽一致、first_diff=none、end_ok=True（7.2秒）。這不代表全局會變快：為練完回杭州另花318刻，自航228刻不能孤立比較；還沒做同起終點手航、逆風或混合航驗證。這不是整局 B，也不是正式速通成績。

## 原版／公開操作審查

- 探索：原版靜態對照見同倉 docs/tas/dot_WO0_ROUTE_EVIDENCE.md 的「深水探索練人」段，0x4A82B7 疲勞 +3 封頂、0x4A82D6 航海15／交易10、不進時間；既有同樣深海伍丁實跑兩程序一致。KB02 與釘版 SeaSearchRules.IsNearLand／Resolve 確認近岸方向事件另有掉員風險；這局只在同一深水格出手。跨午夜的疲勞仍是真代價。
- 任命：釘版 DeckRules.CheckPlace 分人員資格與能力，測量室門檻120，艦長室保留主角。PierFlow.CheckAutoSailMove 應先查測量、艦長、己方正股與航線連通，再查兩種補給；使用 SelectDepartMenu(1)、OpenRouteMapTownInfo、ConfirmAutoSailMove，未送 SelectAutoSailTarget。這條子帶的 705 拒絕和後續實航，不以靜態原碼代替實際結果。
- 杭州 #94 買賣循環：KB02 及顧問 AX 有 C# 玩家介面與零刻結果線索，PlazaRules/InnGuildRules 中可循招牌與一般公會出售查證；但現有證據不能證明同一繁中零售原版、杭州 #94 連續「收禮→賣給公會→同一件回港→下一次又收禮」全程行得通。不是判決原版不行；未執行任何一輪，不把它當成 B 可交資金方法。若要解封，請用原版同一局錄下物品入／出與時鐘各階段，再以合法 UI 重現。

## 重播

解壓 auto-gate.jsonl.gz（若只取得分片，先依 part00、part01 拼成 gzip），在釘版遊戲根目錄執行 dotnet run --project src/Uw4.Bot -c Release -- video-tape --replay /已解壓的路徑/auto-gate.jsonl。gzip SHA256 cc792d2898b63798bb79adebd212170aa26ff005147c22f2be91a85eb9a5b5d5，解壓 SHA256 fb123ed71035bd8335c105108f00bb372ce765db793545db82cdeffc71b2cb6c。Program.cs 和 Gen.csproj 是產生端，位置放在 uw4-algo/tools/bot01-b-gate，旁邊平行 uw4-game 工作樹（先建釘版 Uw4.Bot），不需要重建產生端才能重播。
