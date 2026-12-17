# 喀勞往返：太平洋側不能進 E128 碼頭（唯讀）

2026-12-17，f65、華梅，**未開新局**。查的是前一份[非洲走位](africa-first-visit.md)所提「不用再繞南美，就在太平洋側合新大陸地圖」。沒有查到有效入口，W21 不改。

## 真入口是商港的碼頭，不是任何靠岸

- [華梅原生觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json)：E127 是 F19 已退場/臣服我方後在委拉克路斯 T65 的總督府；E301 前置欄的 126 是零基索引，即 **E127**，喀勞補給村 V17 才給 #187。E102 取得 #180 後，只能進 **大區6、設施3（碼頭）**觸發 E128；消耗 #180/#187、給 #161、開 #154 情報。
- 這不是「剛靠岸即判」。[TownFlow](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/TownFlow.cs#L69-L78) 進設施才送 `SceneKey.Town`；[SeaEventsFlow](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/SeaEventsFlow.cs#L71-L99) 村口是 `ScanKey(8,v)`，之後只留村選單。不論從哪座商港開來，V17 喀勞、V4 法耳巴拉索、V14 聖塔巴巴拉都不能把過往 T69 的大區套成「進碼頭」。
- 全部大區6的港由 [town_statics](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/town_statics.json) 的小海域接 [sea_area_prices](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/sea_area_prices.json) 得到：T61–T71，另有初始不活躍的 T86、T96。下方把兩個未啟用港也保守計入，無一能由太平洋靠到。

## 用真正靠港圓查過，而非海路點

真靠港是 [SailingRules](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Sailing/SailingRules.cs#L642-L692) 的 `(MapX+o,MapY+o), r=o+16`，大港 `o=24`、小港16；瞭望擴大發現距離，**不**擴大靠港圈。波多韋羅 **T67 真圓心 (11120,8976)、半徑32**，不是自航海口點 (11112,8952)。

在釘版 [world_cellclass.bin](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/world_cellclass.bin)（Git blob `722015166e5651e71ae031f1a3e8a8d9cd722df6`；2500×1250格、每格16px）由喀勞出航水格 (11242,10964) 在南轉前的半島範圍內做 8 鄰連通檢查。為了最有利於「可從西側進港」的假設，准許沿岸、對角切角，將每個可達格的任何整數像素都視作可站；共 184,817 格，禁切角的結果相同。

|候選|較寬鬆太平洋連通像素到真圓心的最短距離|正常靠港半徑|
|---|---:|---:|
|T67 波多韋羅|45.25px（11152,9008）|32px|
|T70 特盧希優|368.91px|32px|
|T65 委拉克路斯|394.68px|40px|
|其餘10港（含 T86、T96）|至少772.71px|32或40px|

T67 較寬鬆亦差13.25px；另外套實作 [IsBlocked](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Sailing/SailingRules.cs#L571-L602) 的沿岸正鄰限制（從同一超集剔除非法像素），最近已是 (11157,9013)，**52.33px**。這是現有地圖條件的反證，不是遊戲跑局；不以擦過陸地、假碼頭或修改移動來提出 B 候選。

重算核心（在同一遊戲資料根讀檔，無需執行 Core、不稍改世界）：

```python
from pathlib import Path
from collections import deque
import json, math
W = 2500
C = Path("data/world_cellclass.bin").read_bytes()
assert len(C) == W*1250
S = {(11242//16, 10964//16)}
Q = deque(S)
while Q:
    x,y = Q.popleft()
    for dx in (-1,0,1):
        for dy in (-1,0,1):
            a,b = x+dx,y+dy
            if 350<=a<=1060 and 312<=b<=957 and (a,b) not in S and C[b*W+a]!=2:
                S.add((a,b)); Q.append((a,b))
assert len(S) == 184817
A = json.loads(Path("data/sea_area_prices.json").read_text())
for T in json.loads(Path("data/town_statics.json").read_text()):
    if A[T["sea_area_id"]]["region_index"] != 6:
        continue
    o = 24 if T["is_major_port"] else 16
    x,y = T["map_x"]+o,T["map_y"]+o
    def d2(a,b):
        u,v = max(16*a,min(x,16*a+15)),max(16*b,min(y,16*b+15))
        return (x-u)**2+(y-v)**2,u,v
    best = min(d2(a,b) for a,b in S)
    print(T["id"], o+16, math.sqrt(best[0]), best[1:])
```

[W21 日誌](wind-after-loan.log) 喀勞得 #187 是 t22041，返大西洋奏 E128 是 t24286，實耗 **2245刻＝46天37刻**。此窗值得省，但不是說找到西側入口就全省。既有 [R4 地圖](../r4/visible-multicut.md) 已算出往南繞的水路邊界 y16008，換 T69/T71/T67 後抵 #154 的幾何總程等長；在西邊瞭望到 T67 或把補給村當碼頭都不改這件事。**此假設結案，不另跑、不掃種子。** 除非新資料指出正常的 E128 入口、或給出仍達同一任務鏈的完整替代航路，維持已測 W21。
