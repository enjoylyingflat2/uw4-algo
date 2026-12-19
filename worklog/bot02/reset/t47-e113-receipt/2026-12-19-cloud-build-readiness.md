# 李華梅 B｜E113 冷啟動：純建置驗收

**PASS，沒有啟動 E113、沒有新遊戲或新成績。** 這次不重跑樣例、不動 Core／main／A 錄帶；把獨立驗收剛真正產生的三份樣例收據逐位元複製到隔離副本，使用原本的 E113 gate，未改驗收條件。

- [冷啟動交接 976c36c1](https://github.com/enjoylyingflat2/uw4-algo/commit/976c36c166e17dd7a9abaa86d5cb2890cb746764)；[原 gate 563aedde](https://github.com/enjoylyingflat2/uw4-algo/blob/563aedde26992f2951c3bf9671566af742f02452/worklog/bot02/reset/t47-e113-receipt/build-only.py)。
- Core `f65a9713691fa784f2ab7332ec59044dd190a08a`，受追蹤內容未改，資料指紋 `8f495a4803c97ec0fa1136b9`，Linux .NET SDK `10.0.100`。三份當次真收據分別包含釘版樣例成功產生、`PASS 5 fixtures`、`6651/6651` 且末簽相同。
- 從已復原的 W29 **15 檔純來源**驗完整輸入指紋後，原 gate 在兩個隔離目錄分別用 `patch --batch --fuzz=0 -p1` 渲染；兩份完整 manifest 相同且符合交接釘值。只變 `CampaignSeaEastEnd.cs` 與 `TapeSession.cs`。
- Gate UTC `2026-12-19T15:37:58.682077Z` → `2026-12-19T15:38:07.266923Z`（8.584873 秒，退出 0）。Sprint Release 編譯 5.071815 秒，**0 警告、0 錯誤**；不引用遊戲的純 helper 測試程式也編譯成功（3.327836 秒），**18/18 PASS**（0.031343 秒）。測試範圍為公開收據的金額／全半形／字串、唯一與次序、48 刻、扣款、目標員額、剩床及否決案例。沒有執行 Sprint 或載入遊戲世界。

| 原件 | SHA-256 |
|---|---|
| 15 檔 W29 輸入 manifest | `f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db` |
| 原 build-only.py | `236ec7c183518365aa8fd33535bdaa26df197edf7d862428b4a84e4c836e50dd` |
| E113 差異 | `2b22ec0c2dce3480b409aad08dffbb5166891d8119e43f076dde04d8a34736e3` |
| 15 檔渲染 manifest（兩輪一致） | `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e` |
| 渲染 CampaignSeaEastEnd.cs | `22f2bea5764cbd00278374b102a38596fa4388880ef3ee68cdc53e98ceef7e17` |
| 渲染 TapeSession.cs | `2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047` |
| 真 sample-gen.log | `3995aa0fbdc2d12c00fa2948d86c67bffd7fa50c3f5dccea2dd3b7f2e57a8bcc` |
| 真 fixtures.log | `2419f5b09cd5d6392fda4fe7d2eb1502b11606b7353363f10e09c99ceba936d3` |
| 真 sample-replay.log | `5e518c29b3e518d864c5aa673261e6dc578890649162f895359c7bbcb5cb47b9` |
| 原 build-report.json | `5c5db13b9323f0dc14e60c8f53173348555ac2b373a62fb8cd44ca921b8c50ff` |
| 原 compiler.log | `37498139c202fca45e119ca92e7bbf1628a2eb18f38aefe7cb50860dada76033` |
| 原 unit-compiler.log | `e493148a916c4d8aebfbe3208ecde85a83b1f1ee33d92c9777a6301388e62cf6` |
| 原 public-unit.log | `594ad347151999dc48cc65f20f09cc6149c2e3d78f324f5b5899cdb299dad699` |
| 純測試來源 | `bd74b089069424f058d0610bb74d562ef20dba5655f6fd3b8e7357b5e08dab37` |
| 本次 Sprint.dll（未執行，不附檔） | `831cceeddf3dc9f439f61ed5ad83b9fe318ae6718239c0834c6d7cd46ef826b1` |

重現入口：`python3 build-only.py EXACT_W29_SOURCE PINNED_GAME NONEXISTENT_NEW_STAGE`；以同版 SDK／Core 與三件新驗收收據執行。此收據只驗工具鏈與來源，不是局內結果或開跑許可。
