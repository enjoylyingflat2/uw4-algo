# Malacca74：首訪麻六甲的原生 74/10 配員單一比較

狀態：只渲染、逐字比對，**未編譯、未執行**。對照 exact W29 的正常可見操作；不是 W28，也不是出港重試。首訪風險與錨點見[策略預檢](https://github.com/enjoylyingflat2/uw4-algo/blob/51b419360468c4d570f1e774f95409741d102bd7/worklog/bot02/reset/r3/w29-opening-clock-and-malacca-crew.md)及[W29 結果](https://github.com/enjoylyingflat2/uw4-algo/blob/c9f2f19470e1c3e5c6a1cd1edbd458061cf17d1f/worklog/bot02/reset/w29/RESULT.md)。從釘 f65 的正常標題畫面（seed503003）起。乾淨 Core f65a9713691fa784f2ab7332ec59044dd190a08a、資料 8f495a4803c97ec0fa1136b9 與既有環境驗收；W29 源樹 manifest SHA256 f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db。原無帶真完賽 t53721、rs4e29a44e3b4189e8、n14189444。

## 唯一策略差
- 原首訪 T47 上岸 t1456/n246993/72,102g，真街道、在隊僅原旗29。原交易所事件後 t1456/n247065，P22真在同伴池，E132 真完成、真持有 #105；原封不動跑 R6Open.Cash。這次守門是原736售後 t1456/n12516710/g56008102、不再持有#105且其本鎮T47。未把舊日誌的碼頭退出 n12516736 認成開分配畫面。原本普通27購船、碼頭、原生船塢分配面板照舊。
- 只在原生 CrewAllocView／PendingKind.CrewAlloc 兩真 CrewRowView，slot/id 對同一艦隊原旗29＋剛標準購入27，Count=InitialCount=當艦現員；旗實需74且容量≥74、僚實需≤10且容量≥10、Target≥84、84達合計需求+4、先填74加現僚員仍≤Target，才將既有動作 AdjustCrewAlloc(0,60) 的末值改74。第二筆仍 slot1=10；原面板要實收兩次數字。任何前置不真執行原60/10，保留原收據，不說已施用。
- 原 ConfirmCrewAlloc。若有多員，在原 Yes 前核真原生未配問 q77..82，文案含實際 Target−84；恰好84則不應多問，要回原交換盤。船塢原三步退出後，真T47街道、原 t1456、相同船/順序、船長/艙室/帆/砲/裝備/船首/艦橋分工、以及實配74/10均對才設 applied（當局 TapeSession metadata，非遊戲狀態）。發出74後若任何讀回不合即據實停，無重試/切回。之後原排艙與官員、DepartManual 路線/補給/修船/自動募都不改；保原例程的耗日、總費、船員、原生 q1066 及修補話。若原離港沒有到普通海上，施用局停、不做額外救場。
- 只允許真 applied 後不要求舊 W26 的 E263 研究用 t46461；T47、持#168、E112/E263已過、F16 cap98、五證 #149/#154/#148/#150/#151、#4未持、T84已揭/我正股/真交易所/C≥500 全原樣。SailingEngine.cs 逐字不動：V22→T54 原 t/n/位置/換季閘可自然錯過，不能調門、補日或讀/改 RNG。無增減航段、變賣策略、船舵、Core 或其它入參。

## 依據及驗收
- 釘 f65 Flow/FacilityScreens.cs:619–638 與 InputGate.Crew.cs:19–36 定義 Rows/Target/Capacity/逐次總量；FacilityFlows.cs:353–385 為原生船塢分配、確認；FlowContext.cs:132–179 定義原生分配池與未配問句(77--82)，及真寫回；Rules/ShipyardRules.cs:328–365 定義標準船初0員與入原空槽。W29 MainCampaign.cs:68–97 是唯一首盤；TapeSession.cs:536–675 原離港流程不受改動。
- 原可對照 t1648 開航→T42 t2207/E100 E134/P25/#171，T38 t3024/E129/P20/#167，返T42 t3483/E295 E101、原27裝大鷲 #114 t3531，T29早萊姆#21 t6327、#149 t10716。輸出實池、盤面確認、出海及原劇情節點；原192刻不能當已知真募輪，也不預測原盤實有84可分。
- 早停＝未完賽。未介入須保原研究 t53721/rs4e29a44e3b4189e8/n14189444；真介入只有同一標題起局七證、E54、E56、首 TitleView 與終簽且 t<53721 才是研究進步，不是官驗。
- 先策略對同樹 3 檔逐字 PASS，再從隔離雲端用已釘 Core/.NET10 以 Python 啟動一次：**python3 malacca74-launch/malacca74/malacca74.py w29-verified-run verified-package/uw4-game malacca74-verified-run**。第三參數必須原不存在，相鄰 w27/w11-seeds.py 校驗 SHA；一次503003，原 W29 env，不寫帶，執行硬上限578秒。守門或引擎出錯均存原始證據，無第二局。
- Python 只生成兩次文字比對，改檔集恰為 MainCampaign.cs / CampaignSeaEastEnd.cs / TapeSession.cs。launcher SHA256 4feabc48261c2afce366e47e91007351808e5cba4bd26561ba92e83683d19950；diff SHA256 e5bd2c0b85ef3caad4e976955fb0a9fbb4e1fbce6be5b44fa2a4e8c7ba1a7985。
