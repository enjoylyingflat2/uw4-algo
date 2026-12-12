# 李華梅 A 固定操作重播
 
`huamei-a-503003-mascat.jsonl.gz` 是指定種子 503003、從標題按新遊戲的不中斷操作紀錄，終點為馬斯喀特、已收東亞一證。不是完整七證通關，也不是可交給 Godot 播影片的格式。
 
準備研究版 uw4-game（應有 `Uw4.Bot.Video.HeadlessVideo.StartAtTitle`，可從其 `dot/tas-woodin` 找），建置 Bot。以同版本的 Uw4.Bot／Core／Data DLL 和 data／generated／saves 重播。自動驗每筆操作結果以及錄帶原有的定點，不會重新規劃或補走；不同執行器版本若分岔，停在第一個分歧點，不略過。
 
```sh
dotnet build -c Release -p:GameBuild=/path/to/uw4-game/src/Uw4.Bot/bin/Release/net10.0
dotnet bin/Release/net10.0/Replay.dll /path/to/uw4-game huamei-a-503003-mascat.jsonl.gz
```
 
雲端研究版的實測輸出：`8474 actions; 273 checkpoints; tick 29315; gold 28195; 1a0f82e7fa4849bb`。未驗正式新 Core 皆相同；若用精簡 SDK，建置時另加 `-p:EnableTargetingPackDownload=false -p:DisableTransitiveFrameworkReferenceDownloads=true`。

## 可重播的 A 分支（各自從標題，不能拼接）

| 錄帶 | 終點 | 獨立重播 |
| --- | --- | --- |
| `huamei-a-503003-capital300k.jsonl.gz` | 杭州，304,533 金、8 空艙、26 航日 | 2,612 步／72 錨 |
| `huamei-a-503003-bowl-giadin.jsonl.gz` | 30 萬分支續領黑琉璃碗、到吉阿丁 321,238 金 | 3,435 步／94 錨 |
| `huamei-a-503003-eight-holds-calicut.jsonl.gz` | 8 艙先投資分支到卡利亥特，119,482 金、持 #171 | 5,239 步／115 錨 |

用前述命令替換錄帶名稱。三條都不是七證成績。更早的六／八／十貨艙比較在 [huamei-opening](../huamei-opening)。

## 不同指定種子的外交對照

用最後一個參數傳入指定種子（省略仍為 503003）：

```sh
dotnet bin/Release/net10.0/Replay.dll /path/to/uw4-game huamei-a-503004-early-diplomacy.jsonl.gz 503004
dotnet bin/Release/net10.0/Replay.dll /path/to/uw4-game huamei-a-503013-early-diplomacy.jsonl.gz 503013
```

503004 第 30 天真停戰，490 步／34 錨；503013 被拒，452 步／34 錨。兩局均由相同工具獨立重播，兩條不拼。這是早期外交比較，不是盲測或取證成績。

另兩個已驗端點：

- `huamei-a-503004-day63-clue.jsonl.gz`，需傳 `503004`；杭州 #186、919 步／60 錨、刻 3056。
- `huamei-a-503003-malacca-e263.jsonl.gz`，需傳 `503003` 或省略；麻六甲已開 E263、6,582 步／208 錨、刻 25315。未獲幼魚或第二張證。
