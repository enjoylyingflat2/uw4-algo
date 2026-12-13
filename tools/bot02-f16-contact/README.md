# F16 已簽開局重建器（非完整競速 Bot）

只需重播時，直接用[已發布的操作帶與驗法](../../worklog/bot02/503003-f16-war-map168/README.md)，不用編譯此重建程式。

復建：將釘版 `uw4-game` 和 `uw4-algo` 放同層；在本資料夾複製 `../../worklog/bot02/503003-f16-war-map168/tape.jsonl.gz` 到工作檔，再執行 `python3 prepare.py` 以及 `dotnet run -c Release -- ../../../uw4-game rebuilt.jsonl 503003 africa-safe`。程式從標題重送公開前綴，不載入存檔；重建帶應另驗，不假定逐位元相同。原官方重播仍在操作帶目錄。