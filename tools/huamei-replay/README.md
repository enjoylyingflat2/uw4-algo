# 李華梅 A 固定操作重播
 
`huamei-a-503003-mascat.jsonl.gz` 是指定種子 503003、從標題按新遊戲的不中斷操作紀錄，終點為馬斯喀特、已收東亞一證。不是完整七證通關，也不是可交給 Godot 播影片的格式。
 
準備研究版 uw4-game（應有 `Uw4.Bot.Video.HeadlessVideo.StartAtTitle`，可從其 `dot/tas-woodin` 找），建置 Bot。以同版本的 Uw4.Bot／Core／Data DLL 和 data／generated／saves 重播。自動驗每筆操作結果以及錄帶原有的定點，不會重新規劃或補走；不同執行器版本若分岔，停在第一個分歧點，不略過。
 
```sh
dotnet build -c Release -p:GameBuild=/path/to/uw4-game/src/Uw4.Bot/bin/Release/net10.0
dotnet bin/Release/net10.0/Replay.dll /path/to/uw4-game huamei-a-503003-mascat.jsonl.gz
```
 
雲端研究版的實測輸出：`8474 actions; 273 checkpoints; tick 29315; gold 28195; 1a0f82e7fa4849bb`。未驗正式新 Core 皆相同；若用精簡 SDK，建置時另加 `-p:EnableTargetingPackDownload=false -p:DisableTransitiveFrameworkReferenceDownloads=true`。
