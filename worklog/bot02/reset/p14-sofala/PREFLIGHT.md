# T34 / P14 五船短探針，未編／未跑

**僅備審，不是開跑許可。** 只用 Bot02 exact W29 f65a9713691fa784f2ab7332ec59044dd190a08a／資料8f495a4803c97ec0fa1136b9／seed503003／正常標題 → 短窗。原 W29 manifest f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db。方法依[比較／移植守門](https://github.com/enjoylyingflat2/uw4-algo/blob/0cd9a2658e762f42d45235fd1c61d4e7d785afad/worklog/bot02/reset/r3/bot01-r71-f12-p14-transfer.md)和後續根准的唯一 T29 珍品店 enabling。未讀或抄他隊程式、絕對狀態、骰子、W27/W28；不寫 Core/存檔/規則。

## 哪些事能在首筆付款前驗
- 插點是 CampaignMed 既有第一個 T34 中繼到港，原 T42/雙船基準不動；t4148 只作同開局配對時鐘，n 記當場，不把別隊版 n hardcode。正常街道、城發現及可入船廠，原旗9/29、原僚8/27真船首114、原P13/15/22/24房位，五個原生可用未使用船位、既有的城真空股／合法合同入口、無怒氣。
- P14 仍我方、健康 State=0、原同伴隊、無旗艙、無主艦槍帆或艦長崗位、未任其它提督；用原生 CandidateCommanders/Leadership/artillery6/5≥301、≥150與 CaptainRefusalLine 預判，不把歷史380/380當成觀測。BuyStandard 真螢幕查型3和4的價且與 Native StandardShipChoices 同。首付前再在真 InvestmentPad 按 Step 下1%正常票；此刻保留整組型3/4、兩改的保守當前報價與押金，總直接 ≤500k。不稱能在首付前知道每項未來 UI 的動態。
- **真 Form 人選盤無法向前搬**：原生 ProxyFleetRules.CanForm 需本港船塢真有船。初空船塢，簽1%令警戒目的地合法，但不會打開 Form。先標準買兩艘3型、在**船廠自己的船塢**以原生交換一次寄下，只寄新船，不打開配員、不動主隊。此時開 Form 讀真 CaptainSelectView/pending P14 和統率欄，立即 CancelPersonSelect，不確認人、不是成軍；原流程取消只返回、未觸及選船/押金。逐筆核這個讀盤 0t/0g、不改船位/崗位、不消耗一個提督槽；缺 P14 即止（明報此前兩艘/1%已實付，不再投）。
- 再一次正常買三艘4型，三空主隊位正好容納，往同一船廠船塢以原生交換第二次全部寄下。二艘3型各只改原槍種的 9/10/11/17 四室；只計真 RemodelView 2日、槍種/帆/艙/裝備其餘不變，最後真 q1467 報價+確認及 q1490收據；逐張付款前保上限及押金餘額，拒絕船廠自動修船。新船成本以原生257正常購買/顯示價，0天，名字保持原名。結算只原三類直接費（1%＋五船＆兩改＋押金），自然居民、交易、月結另列；不混用國庫淨變。
- f65 ShipyardRules.ApplyPlan 對**船塢新船**也會把原主隊水/糧重新分配。只在兩次改裝前後允許這一副作用，總水與總糧各自必須守恆；逐船記 ship id、耐久/上限、員額、崗位、帆/砲/裝/房/鷲，兩主艦皆真原艦、其餘狀態不許改，不借原員、不修、不做新供給。別隊同前綴讀得138/142＋37/37→175/179＋0/0，只是已知現象，不當 W29 預判。不跟港時和舵差作單一歸因。
- 原生 Form 依顯示的右側船位取已買的 4/3/3/4/4，武裝1/4/4/1/1，原born crew/水糧皆0，選 P14 並真確認、正常警戒第1項 mode4、真航線圖 T34可選；不使用舊成軍碼。真扣100,000，合計時間只 t4148→4388 +240（1+2+2日），貴的項目已有封頂；任何已付後失配只報、無重跑或補救。原雙艦的出港和往後航段政策不變。

## 往第一個北返 T32：僅監測加一個授權的零刻輸入
- 原航線 T34→T35→V9→T32→#51→T29 及 E140 招 P26、買#165一直保。只有原公會真首板 3:209,4:209,0:209 和第二板6:209,7:104,1:209 按原操作接受/取消正好6張，普通離開且現掛零，才在 T29 進原廣場**一次**，從可點真菜單查唯一商品種類19「珍品店」，交談一次，看真 q730、零購/零日/零金/無額外劇情後正常離開，沒有額外店/等待/決策刺激。第三批仍用原公會進入、看真有 9:21，假或缺即止，不還原/重試/探 RNG、不向後採倫敦。這是唯一附加輸入；同前綴別隊普通第三批9:9及晚至t8305解散不當這局結果。
- 自成軍起只讀隔離的逐動作 native log（DialogLog/Seq）、P14 具名開始/敗敵/沉俘，#16/P47、#27/P59 真 roster；用同一原生動作中唯一具名對 F12 開戰、P14 擊沉/俘獲訊息、具名獲勝與可對上實際移出 hull 的組合，才標可歸因。沒有把附近、敵跑、泛股/資金跌、陣列槽重用等當傷害。可能有歸因不全的負例；保原錄，不放寬。記 native 月報 current/previous 實際 gross 兩欄，不抵直接支出。實際 F12 停用須 cap98、無現役及全港無股，加非洲領先與真 #21/#165/P26、主雙艦及鷲全成立才是正試探。
- 停於取#21後首次原北向 T32（不是首到 T32），未知原生提示動刻前取安全裕度，t7552起不再送新的 native 操作（硬上限t7600）；不耗日在海上等對手。結果只可為 pilot positive / inconclusive / guarded stop，不會繼續跑 E56，不聲稱七證或#183。

## 審查、一次執行
- 核據實釘版：Flow/FacilityFlows.cs 原碼 Shipyard Buy/Remodel/Dock，Flow/ProxyFleetFlow.cs Form/cancel/deposit/target，Rules/ProxyFleetRules.cs 候選、港股門；Flow/InputGate.cs 真 Person/Shop/InvestmentPad；Rules/ShipyardRules.cs Native PrepDays/ApplyPlan/RedistributeFleetSupplies；Flow/PlazaFlow.cs 與 Rules/PlazaRules.cs 正常店主互動/對話；NpcFleetRules.AutoBattle.cs 具名開戰/移船及 AutoBattleEnd.cs 真收尾。只改本隊 CampaignMed.cs 與 TapeSession.cs，後續原頁不試。
- 必須根和策略對同一 exact Git 樹另准後，唯一啟動才是 **python3 p14-sofala-launch/p14-sofala/p14-sofala.py w29-verified-run verified-package/uw4-game p14-sofala-verified-run**。當前唯讀原碼、未開 stage、未編未跑。固定503003、無帶、硬上限578秒、獨立輸出；提前停止不做第二局。
- 已在固定 W29 本件用 Python source-only 重算兩次；SHA256 launcher 4c0d99bf89e5f11e1bfd269de7f31da8db704f12ded60f1a4ca0dbaeeeade65d、diff 1e9388dabe3db7df0ce731cd840f31a54aaf0273a8137e5ef8506aa45c98e11e。沒有執行 Core 或候選來獲得預檢資料。
