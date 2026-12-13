# bot02 · seed 503003 · 馬尼拉開局對照（未完賽）

> **只供路線研究，不算 A 或 B。** 開局調帆有普通手航按法的疑點，見[規則紀錄](../../../findings.md)。

同一指定 Core `e63c7e7437531c3182a439eb2e4a905b3454ca9c`，資料指紋 `8f495a4803c97ec0fa1136b9`。兩局各自從新遊戲開場。這是航程及開局本金實驗，不是完整 A 版操作表或提交。

| 測法 | 終點 | 真實資金與船況 |
|---|---|---|
| `direct`：杭州直接西行，手航馬尼拉 | t776 = 第 16 天 8 刻，入港，零證 | 39,400 金，疲勞 12 |
| `trade`：杭州→泉州→杭州後再向馬尼拉 | 泉州 t368，返杭州 t1,348，售清 t1,396 = 第 29 天 4 刻；續航到 t4,320 回標題，**沒到馬尼拉** | 杭州售清 60,522 金；相較 40,000 開局淨增 20,522，含途中已發生的補給等費用 |

**解讀：**同一策略把全局試驗的 20 次調帆先花在航程中，交易線出發時的日期、風況與剩餘調帆預算都和直航不同。不能因此判定「交易必輸」。不跑返回杭州的圈，下一個對照是「杭州帶貨出發 → 泉州賣貨 → 就地補給 → 直接走向馬尼拉」。再帶能繼續向西的候選去卡利亥特、索法拉，比股權、錢和續航。目前尚未測非洲立足股。

## 重現直航

從已安裝 .NET 與指定 Core 的 DEV_GUIDE 環境跑：

```sh
dotnet build uw4-algo/tools/bot02-huamei-a/Opening.csproj -c Release
dotnet uw4-algo/tools/bot02-huamei-a/bin/Release/net10.0/Opening.dll uw4-game /tmp/manila.jsonl 503003 direct
(cd uw4-game && dotnet run --project src/Uw4.Bot -c Release -- video-tape --replay /tmp/manila.jsonl)
```

`manila.jsonl.gz` 解壓後 SHA-256 `26190de8c62b27e27931e02119092356a24264f9ce79bee6bbd0c5543e28dcfb`。獨立執行無頭重播：**905/905**，終點簽章 `17e1bc5d65743c25`。帶中用 Godot 舵輪座標選舵，再以普通計時航行；沒有指定 SailStep 的 Heading、FramePhase 或用測試自航。直航有 43 次舵輪操作、20 次調帆，未審定全局人類操作表；不要把這條半成品當作已合規完賽。