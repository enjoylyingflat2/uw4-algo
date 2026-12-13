# 華梅 A：詹姆任華昌船長、28 型原船改兩砲艙（未完賽）

種子 `503003`，Core `e63c7e7437531c3182a439eb2e4a905b3454ca9c`，從標題到雅加達 T50 的 #168 路線分流。第38天47刻（t1871）現金123,764。旗艦人選先加入詹姆（#14）再由船塢任命原僚艦華昌（#8）的船長；船塢兩格依正常選單切到武裝砲台，保留曲射砲和物資艙，未購船。末第40天47刻（t1967），花8,000金／96刻，現金115,764，現員57，面板續航21天。沒有打仗或拿證。

- [james-refit.jsonl.gz](james-refit.jsonl.gz)：45,745 bytes；gzip SHA-256 `7d4da3774f14c7615acf4199f0851c5055438bc13e332c9dbb0fbbe338ca186e`；解壓 SHA-256 `5240b86751405a0da4f7ae5dfc5b203782ef140907d09f12e2a34476f27489e2`。
- 正式 CLI 2,445／2,445 操作一致（原始 2,447 行，含標頭與終點）。規則簽 `9128db3cb20ff9da`；流程簽 `e1|pAction/TownSceneView|tTownSceneView/TownSceneView|dq0|aw0|ev7|bp1`。
- 下一個停損點：正常補糧、原航程若自然接戰，量一次敵我首次實際傷害；沒有可見敵艦就停，不刷、不買第二艘、不宣稱可破產清家。

### 同局續帶：碰到庫恩，尚未證明火力

正常補水糧 116 金，面板可航 26 天。沿雅加達→泗水的原航線，t2216（第46天8刻）自然遭遇庫恩 #20，為普通海戰、不是攻港；敵五艘，與未改裝原帶 D45 的四艘不是同一敵情。首120畫格最近敵距 125.96→115.38，未進射程，雙方都沒開火、耐久不變；無法判定誰先命中。不重開一場，未簽的後續不混進此帶。實測只證明 A 版可用現有船任命、改裝、補給並自然接敵，沒有擊沉、重組或清家。

- [james-natural-contact.jsonl.gz](james-natural-contact.jsonl.gz)：53,595 bytes；gzip SHA-256 `35faff095a1542c696ed194abdaa7e9748ac3f547e9f255838eeea093efb128f`；解壓 SHA-256 `13a3fa37488f01a9a572b3f59174326ea86b1247e1b6a20d8d32089888d5b0dc`。
- 官方 CLI **2,862／2,862** 一致（原2,864行）。停 t2256（第47天），餘115,648金；規則簽 `d7ebeb506e936ee1`，流程簽 `e1|pAction/NavalBattleView|tNavalBattleView/NavalBattleView|dq0|aw0|r111|h111|sa224|ev7|bp0`。

### 同場被動延伸：脫離戰線，零命中

原本同場的延伸已逐筆複驗（沒有加入後續新操作）。t2380／第49天28刻對話 #2024「提督，我們脫離戰線！」。整段共492畫面，詹姆僚艦到最近敵船114.83，零砲彈、零命中、雙方耐久不變。這否決這個**被動航向**，不是拿來證明曲射配裝無效。沒有清家或 E112/E113。

- [james-disengaged.jsonl.gz](james-disengaged.jsonl.gz)：gzip SHA-256 `dc51ac0e3b478029b34fb9c23bbcdff6c752ecc73c53d6c6390f20a4f8dd3289`；解壓 SHA-256 `b2fa227dc92f9ac207f88ef30c250596c2103fefc22b39f9d78ae967266d9002`。
- 官方 CLI **3,233／3,233**（原3,235行）；規則簽 `9e2192930e4c5520`；流程簽 `e1|pEventDialog/NavalBattleView|tNavalBattleView/NavalBattleView|dq1#308|aw1|r127|h127|sa224|ev7|bp2`。

### 同場主動靠近對照：能先開火，觀測窗未造成傷害

從同一第47天 t2256 戰鬥端點另續，不讀骰、不重開，240幀內正常點舵輪7次。風向24、風速9→8、帆角224。詹姆最近 115.38→第47幀98.91並先開火，第96幀最近82.24。按可見彈體軌跡，詹姆第47、95、143幀，華梅第83、215幀各發射；敵沒開火。**本觀測窗我方五發未記到傷害，雙方耐久不變**；不把未對帳的末發落點當成已落空。t2336（第48天32刻）仍在作戰、續航18天。證明按舵可先開火，沒證先造成傷害、勝利、全滅或解散；暫不買新船或重開整局。

- [james-turn.jsonl.gz](james-turn.jsonl.gz)：gzip SHA-256 `54039efcc3d78afd53313214f14e7146b16b2254ece67c96acfebcdc5e3f6635`；解壓 SHA-256 `c36660b4be45a7cbfa157ca6c1b6e9a404140d4305f490e36422c501eff25fb2`。
- 官方 CLI **3,109／3,109**（原3,111行）；規則簽 `6b3a5dfb0b598337`；流程簽 `e1|pAction/NavalBattleView|tNavalBattleView/NavalBattleView|dq0|aw0|r65|h76|sa224|ev7|bp0`。
