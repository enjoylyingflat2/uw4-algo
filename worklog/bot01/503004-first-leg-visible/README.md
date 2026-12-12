# 未完賽｜指定種子 503004 的可見操船首航
 
指定遊戲版 `e63c7e7437531c3182a439eb2e4a905b3454ca9c`，資料指紋 `8f495a4803c97ec0fa1136b9`。從標題至杭州出港 #93，前綴與已核對的開局操作一致。此後不使用同刻 `TurnSail` 或直接設定 `SailStep.Heading`：以可見舵輪操作轉向，按住帆鍵、正常航行過刻、放開。共 33 組操帆，逐組發起與放開均相隔 1 刻。
 
末端 #395：泉州 t315／第 6 天又 27 刻，兩船 114 人、現金 25,392、補給餘 22 日。官方無頭重播 395／395 一致。尚未取證或結局，不是 A 版正式成績。操作表是語意草稿，須用玩家實際畫面驗。
 
重跑範例的兩個倉庫要並排。由 `uw4-algo` 下執行：
 
```sh
dotnet build tools/bot01-visible-sailing/Ship.csproj -c Release
dotnet tools/bot01-visible-sailing/bin/Release/net10.0/Ship.dll ../uw4-game /path/to/writable/first-leg.jsonl
dotnet run --project ../uw4-game/src/Uw4.Bot -c Release --no-build -- video-tape --replay /path/to/writable/first-leg.jsonl
```
