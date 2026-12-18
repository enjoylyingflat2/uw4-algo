# 熱那亞→亞歷山卓→雅典：E269 通過，第一證未測到
唯一短局 [exact 56b48dde90bc64ce14e5f3b25177023a7ee2e83d](https://github.com/enjoylyingflat2/uw4-algo/blob/56b48dde90bc64ce14e5f3b25177023a7ee2e83d/worklog/bot02/reset/t15-alexandria-athens-order/PREFLIGHT.md)，正常 Title503003、f65a9713691fa784f2ab7332ec59044dd190a08a／8f495a4803c97ec0fa1136b9、原採用 E113 環境、無帶。兩渲染來源與編譯組件核對成功；沒有修改、重跑或超時。

**真 E269 t9031（較本方原9264快233刻，過9072門）；真 E93 t10215（較原10514早299刻）。但在 E267 真選「調查」後，探針自行於 t10215／n13048619 停下，沒有真 #149 或第二門成功。0/7，未完賽，不採為更快整局；最快完整研究仍 [53,612t](../t47-e113-receipt/RESULT.md)。**

| 原生端點 | 時刻／錄號 | 實測證據 |
|---|---:|---|
| T15 原真錨 | 7990 / 12649689 | #136、原兩船9/8 (29/27)／僚艦掛#114；crew84/10、W/F209/206＋45/45。原補給 q54 98金，兩艘原手航出港。 |
| T25 抵達，後 #175/E120/E121 | 8535 / 12650890，8679 / 13045775 | 第一航545刻。原合約/買空股144刻、淨支78,620，T25 自份46%。原 Reach 照舊；E137/P16與E221真，#136真用掉，q54 313金，兩原艦250/250＋50/50。E89在顯式讀數False，原可選 #27 不作新補救。此時尚未買#164，不能拿這個當同步等價。 |
| T19 原生現貨 #164 | 8847 / 13046167 | T25 開出後168刻；原 q1260真答是報1,500，q1271實付1,470，零刻直接櫃檯真持，未接委託；離雅典 q54 74金。 |
| T22 真 E269 同態 | **9031 / 13046578** | 最後一腿184刻，原先 T22 E130 碼頭 q54 72金；#164/#175/#21/#165、E137/P16、E130/P18/E120/E121/E268/E269與同艦皆真，未開始 E106，戳65535。T15→等價 E269 共1041（545＋144＋168＋184）vs原1274，三段無海戰畫面，無觀測重招/救援。 |
| 原 T22 E106、T12 E92 | 9031 / 13046584；9520 / 13047404 | E106 原一趟真戳188，休達真 E92 設17並保原戳；返程原 q54 184金、滿補300/300。 |
| T22 原生 E93 成功 | **10215 / 13048594** | 同戳188，24日，E93真播，旗17仍真、旗33真、原生城門11開；這不是逾期。去回489＋695＝1184（原1250）；新與原相差299刻。 |
| 終止於 E267 | **10215 / 13048619** | 原 callback 在 n13048602 真選唯一「調查」 index1，回正常街道、同兩艦84/10、80/80與30/30、W/F133/133＋36/36。記錄的 T22 開放設施是1,2,3,4,5,6,11，9未開；新探針明文因「native E267/ruin opening not proved」停。E91/#182可能在同場原生掃描，沒印、不能定已播/未播；沒後續主動 E122／#149。沒有 `[MED TERMINAL]`。 |

## 停下是探針誤驗，不是已證路線不通
f65 [城鎮遺跡映射](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/RuinFacilityRules.cs#L69-L89) 把 T22 映到遺跡8「洞窟修道院」；它不是設施9的城市（[FacilityOf](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/RuinFacilityRules.cs#L121-L135) 選城門11）。原採用 CampaignMed 對9只在本來開時才訪，從不把9開當 E267 成功必需。候選新 guard 混淆遺跡編號/招牌編號，任何驗證只應認原城門與合法後續真物件。f65 [RuinFacilityFlow](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/RuinFacilityFlow.cs#L27-L65) 說明城門也可 Discover＋回街掃描；[E91 觸發](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json#L93)查遺跡8狀態，而非招牌9。這個靜態證據足以指出我們的多餘停門，不能替本次補出 #182、#156 或 #149。**沒修程式、沒有第二局。**

## 完整捕獲
UTC 2026-12-18T16:10:17.213592187Z → 16:11:38.284484053Z，牆鐘81.070892秒，exit2（原 catch），180秒硬限未觸發。[Launch/exit](probe-launch.log)｜[可讀真端點及 q](native-checkpoints.log)｜[全部 stdout/stderr 壓縮](probe-stdout.log.gz.b64)。原檔30525 bytes，SHA256 `848939456119329c9c3948af0f444c71b8cd14ede81394fc3c6ee4ed6901df92`；Git 僅遮四段 traceback 的雲端絕對工作路徑字串，其他全部保留；解壓 30397 bytes、SHA256 `727a5f40d1bf8f59f6b3f9e9e36d6ab44e5f03db1480b013d47a8b6945c5232c`，gzip `1351704c72599987bb0c1dbf2d5a2419a9f38e6430267b7a73b9f552e5ac8489`，Base64文本 `222ad6e123abd32a64eb99dc57105cfb22dea6a9abc8f3122d779be645002346`。讀法 `base64 -d probe-stdout.log.gz.b64 | gzip -dc`。
