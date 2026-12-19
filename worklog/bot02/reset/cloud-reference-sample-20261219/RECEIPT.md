# Bot02 B｜新雲端真實樣例產帶收據

2026-12-19 UTC 15:34:39 → 15:34:45（台灣 23:34:39 → 23:34:45），在 Dot 雲端以 [DEV_GUIDE 的原指令](https://github.com/enjoylyingflat2/uw4-algo/blob/4e63d68754dc84c00b148e73143a28afaddad4ed/docs/DEV_GUIDE.md#L41-L46) 執行一次：`dotnet "$demo/bin/Release/net10.0/Gen.dll" "$game" "$work/out.tape.jsonl" 3 3000 600`。exit **0**，前後 Core tracked files 乾淨，未改 Core、未用桌面或 Actions、未跑 E113 或任何候選。SDK 10.0.100；預設平行 build 返回1、未列編譯錯誤，分開用單程序 Release build 成功（16.24 秒，範例既有 CS8602 警告1項、錯誤0項）。

- 實際 generator console 明印 `data fingerprint 8f495a4803c97ec0fa1136b9 commit f65a9713691fa784f2ab7332ec59044dd190a08a`，對上釘版。正式樣例輸出 6653 行（1 帶頭＋6651 操作＋1 尾），尾的 `ops=6651`／`stop="test end"`。這是**樣例產帶**，不是與重播逐筆比對；本次沒有重跑 fixtures 或 replay。過往 PASS 5／6651/6651 仍另歸 [W25 的既有驗收](../w25-cloud-readout.md)；不混寫成今天又跑過。
- [程式實際 stdout](sample-gen.log) 只遮住兩個既有 RNG 診斷欄位，未改指紋、步數或時刻。原件 SHA256 `3995aa0fbdc2d12c00fa2948d86c67bffd7fa50c3f5dccea2dd3b7f2e57a8bcc`；Git 遮罩稿 `fb3afdab2675ba3ded2f04b626d8c8ce7a4b77207e082c58fb76229b2d41384b`。可將此真 transcript 與另存既有 fixtures/replay 同放到老驗收程式要求的 sibling `acceptance/`；不偽造任何缺失收據。
- 真樣例帶 SHA256 `67419c3a2f2bcaf9a5ddea8455a03301864aece33cecc9e365de512b4f4883b4`（本次未推帶）；新編 `Gen.dll` SHA256 `3a1424882dd139fd49f20393554173c659ba510fa49579fbdecf24a69c6c41d0`（本次未推 DLL）。53,612 刻 E113 研究成績與官驗狀態均不變。

## 同一份新樣例：標準五 fixtures 與官方無頭重播

追加一輪標準驗收，**沒有再產帶**。先以 SHA256 核實同一個 `out.tape.jsonl`，帶頭 `hero=3,data=8f495a4803c97ec0fa1136b9,commit=f65a9713691fa784f2ab7332ec59044dd190a08a`，帶尾 `t=end,stop="test end",ops=6651,days=9`。UTC 15:36:02→06 `dotnet run --project tools/dot-tas-rng -c Release -- test`，exit **0**，原生 [PASS 5 fixtures](fixtures.log)；UTC 15:36:06→22 `dotnet run --project src/Uw4.Bot -c Release --no-build -- video-tape --replay "$work/out.tape.jsonl"`，exit **0**，原生 [6651/6651 完全一致](sample-replay.log)。Core tracked 檔案仍乾淨。

- Fixtures stdout SHA256 `2419f5b09cd5d6392fda4fe7d2eb1502b11606b7353363f10e09c99ceba936d3`。
- Replay stdout SHA256 `5e518c29b3e518d864c5aa673261e6dc578890649162f895359c7bbcb5cb47b9`。
- 原生 `out.tape.selfreplay.txt` SHA256 `368ac82be17abb2afefdf916a48af1af422d9b0444bfb1ccdd90eba12e09b651`；下方只縮短本地檔名：

```text
tape=out.tape.jsonl
total=6651
matched=6651
end_ok=True
end_rule=3e0a7437d3d61698
end_flow=e1|pAction/OceanSceneView|tOceanSceneView/OceanSceneView|dq0|aw0|r191|h85|sa216|ev1|bp1
first_diff=none 
seconds=15.1
```

現在雲端重新通過三個標準樣例門。以上僅為參考樣例驗收，**不是速度候選、不代表 E113 已產帶或官驗**；原 53,612 刻研究成績未更動。
