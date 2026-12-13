# 華梅 A：第559天威尼斯 E210（未完賽）

種子 `503003`、開發釘版 Core `e63c7e7437531c3182a439eb2e4a905b3454ca9c`、資料指紋 `8f495a4803c97ec0fa1136b9`。沿同一個從標題開始的 [塞維亞 E58 帶](../503003-seville-e58-emilio/README.md)；該時 t25663 現金369,737、科魯羅#22在隊、24／21水手。正常婉拒 q815，正常手航到威尼斯 t26858（第559天26刻）；實增1,195刻（24天43刻），淨花18金，餘369,719。末段水手不變、續航63天。

- 威尼斯公開盤：我方0%，陳特利歐32%。第27,938筆正常點交易所，E210 店主與科魯羅對話同刻觸發。第27,956筆結束故事後，#106 狀態8→9，已聞、未持有；第27,957筆關問候停交易所。仍未拿皇冠、未出售、未簽股。鑑證時看旗只為核對結果，不是決策輸入。
- 釘版獨立 CLI **27,957／27,957** 一致（362.1秒），規則簽 `7c9e20c9c9b9edcc`，流程簽 `e1|pMenu/TradeMenu|m4:0,1,2,3|tTradeMenu/TradeMenu|dq0|aw0|ev17|bp1`。
- [e210-after-e58.jsonl.gz](e210-after-e58.jsonl.gz)：27,426 bytes；gzip SHA-256 `93c135afb5889c3d0e21e1de30463eb1bccdf38dcd2b6d0a9deba414e348fddc`。它是同一帶的連續操作，不含舊終點，不是剪接不同世界。

從本目錄重建全帶：

```sh
cat ../503003-seville-e58-emilio/tape.jsonl.gz.part* | gzip -dc | head -n 26531 > tape.jsonl
gzip -dc e210-after-e58.jsonl.gz >> tape.jsonl
sha256sum tape.jsonl
```

完整 27,959 行（標頭、27,957 操作、終點），SHA-256 `87fe894a495a3cd75a562f407c4e34ede95af36e5f19240188b8d4da023e908f`。前26,531行和原 E58 前綴逐位元相同。用釘版 `Uw4.Bot video-tape --replay tape.jsonl` 驗證。E210 成立只解鎖下一步；沒有證明皇冠收入、E268、北海或通關。
