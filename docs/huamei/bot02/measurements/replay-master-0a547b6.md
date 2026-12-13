# 新版 Uw4.Replay 驗舊版 A 帶（Linux 實測）

**結果：通過。** 使用者供應 `uw4-game-master-0a547b6.zip`，從 Drive 下載原樣驗 SHA256 `cd842d825cdff096e8a1acbb13cef3c58b4c9ae347747463b75b9ced601de7d8`（5,912,762 bytes）。GitHub 同一 [master commit 0a547b61b44fb14bc968a7dfccd7db86d995e655](https://github.com/enjoylyingflat2/uw4-game/commit/0a547b61b44fb14bc968a7dfccd7db86d995e655)。獨立 Linux 目錄開包，用 .NET SDK 10.0.405 只編 `src/Uw4.Replay`，建置 0 errors／0 warnings。舊 e63c7e7 工作目錄及錄帶工具沒有改。

- 輸入是已發佈的 Bot02 [F16 第41天交戰帶](../../../../worklog/bot02/503003-f16-war-map168/README.md)，seed503003，舊釘版 `e63c7e7437531c3182a439eb2e4a905b3454ca9c`；原 JSONL SHA256 `ebc986cf678c13226a6fc9b3e4ba5c53a0d5f9fad68838b2416a2d586d89ef0a`，未改帶頭或動作。
- 新工具 `fingerprint 3` 印 **8f495a4803c97ec0fa1136b9**，與舊帶相同。新工具實際 `video <解壓後的影片帶.jsonl> --root <新版遊戲根目錄>` 顯示 `影片帶重播：2562/2562 筆一致、終點簽章相同（41.5 秒）`、`重播驗證：100% 一致`。未輸出指紋警告。
- 本結果證明這條舊 A 帶可交給新版工具複驗。沒有驗 Windows 環境、所有舊帶或整個 bot 編譯；也不是把這局實驗升格完賽或改用 master 出帶。

常用指令（在新版遊戲根目錄，先還原原帶）：

```sh
dotnet run --project src/Uw4.Replay -c Release -- fingerprint 3
dotnet run --project src/Uw4.Replay -c Release -- video <影片帶.jsonl>
```

沒有遷移 Bot02：本輪競速/出帶仍留 e63c7e7。有正式升版才把自己倉庫的可用程式改引用 Uw4.Replay，並單獨檢查我們對舊 Uw4.Bot.Harness、Nav、Quest 的依賴，而非只換 csproj 指向就假定可建置。
