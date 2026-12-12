# 未完賽：指定種子 503004，杭州 E108（A 操作待裁決）

- 指定 Core `e63c7e7437531c3182a439eb2e4a905b3454ca9c`，資料 `8f495a4803c97ec0fa1136b9`。
- 末端第 63 天 32 刻，總刻 3056。在杭州公會以東亞第一（457 比 439）及不交戰觸發 E108，真持物品 #186。來島家仍存在。
- 這是東亞線索之一，未拿 #179、#153 或結局；**不填正式成績**。
- 從真正標題用 TrialDriver 重產，官方無頭 967／967、結尾規則及流程簽章一致。
- 調帆是否忠於實際介面、A 零刻計次仍待裁決。帶子與操作表只供檢視，勿算 A 合規。見根目錄 findings.md。

## 重現（只重播這卷）
 
從原離線包的指定遊戲目錄建好 Bot，將本目錄壓縮帶解到自己的可寫目錄後執行：
 
```sh
gzip -dc run.tape.jsonl.gz > /path/to/writable/run.tape.jsonl
dotnet run --project /path/to/uw4-game/src/Uw4.Bot -c Release --no-build -- video-tape --replay /path/to/writable/run.tape.jsonl
```
