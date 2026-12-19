# Bot02 B｜新雲端真實樣例產帶收據

2026-12-19 UTC 15:34:39 → 15:34:45（台灣 23:34:39 → 23:34:45），在 Dot 雲端以 [DEV_GUIDE 的原指令](https://github.com/enjoylyingflat2/uw4-algo/blob/4e63d68754dc84c00b148e73143a28afaddad4ed/docs/DEV_GUIDE.md#L41-L46) 執行一次：`dotnet "$demo/bin/Release/net10.0/Gen.dll" "$game" "$work/out.tape.jsonl" 3 3000 600`。exit **0**，前後 Core tracked files 乾淨，未改 Core、未用桌面或 Actions、未跑 E113 或任何候選。SDK 10.0.100；預設平行 build 返回1、未列編譯錯誤，分開用單程序 Release build 成功（16.24 秒，範例既有 CS8602 警告1項、錯誤0項）。

- 實際 generator console 明印 `data fingerprint 8f495a4803c97ec0fa1136b9 commit f65a9713691fa784f2ab7332ec59044dd190a08a`，對上釘版。正式樣例輸出 6653 行（1 帶頭＋6651 操作＋1 尾），尾的 `ops=6651`／`stop="test end"`。這是**樣例產帶**，不是與重播逐筆比對；本次沒有重跑 fixtures 或 replay。過往 PASS 5／6651/6651 仍另歸 [W25 的既有驗收](../w25-cloud-readout.md)；不混寫成今天又跑過。
- [程式實際 stdout](sample-gen.log) 只遮住兩個既有 RNG 診斷欄位，未改指紋、步數或時刻。原件 SHA256 `3995aa0fbdc2d12c00fa2948d86c67bffd7fa50c3f5dccea2dd3b7f2e57a8bcc`；Git 遮罩稿 `fb3afdab2675ba3ded2f04b626d8c8ce7a4b77207e082c58fb76229b2d41384b`。可將此真 transcript 與另存既有 fixtures/replay 同放到老驗收程式要求的 sibling `acceptance/`；不偽造任何缺失收據。
- 真樣例帶 SHA256 `67419c3a2f2bcaf9a5ddea8455a03301864aece33cecc9e365de512b4f4883b4`（本次未推帶）；新編 `Gen.dll` SHA256 `3a1424882dd139fd49f20393554173c659ba510fa49579fbdecf24a69c6c41d0`（本次未推 DLL）。53,612 刻 E113 研究成績與官驗狀態均不變。
