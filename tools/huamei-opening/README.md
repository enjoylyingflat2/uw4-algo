# 華梅初期跑商對照工具
 
從真正標題開局、同指定種子 503003，量回杭州、貨艙清空、現金首次達 12 萬的時間。只用可用的玩家操作，未走任務或抽寶。詳細比較在 [EXPERIMENTS.md](../../docs/huamei/EXPERIMENTS.md#開局-ab-試驗不買第三艘原船擴艙先達-12-萬)。
 
三條固定輸入可用 [共用重播器](../huamei-replay) 逐筆查：6 艙 t3520／133265，8 艙 t3182／137344，10 艙 t2453／132760。均已獨立跑過。
 
要重跑規劃器並生成新輸入：依重播器說明先建研究版 GameBuild、使用同版遊戲資料，執行：
 
```sh
dotnet build -c Release -p:GameBuild=/path/to/uw4-game/src/Uw4.Bot/bin/Release/net10.0
dotnet bin/Release/net10.0/OpeningEconomy.dll /path/to/uw4-game 4 target opening.jsonl
```
 
參數 3／4／5 是單船目標貨艙，兩艘合計 6／8／10；`target` 跑到首次達標。此程式是重跑開局比較，不是七證演算法或正式成績。
