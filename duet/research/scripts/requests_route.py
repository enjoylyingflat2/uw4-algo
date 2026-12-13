"""公會委託在 AX 路線上能領到的報酬（GuildRequestRules.cs:178-206 報酬式、Generate.cs 生成條件）。
只列「發案港在路線上前後各到一次、中間經過目標港」的組合，因為報酬只在回發案港公會時給（GuildRequestRules.cs:358-405）。
用法：python3 requests_route.py
"""
from uw4money import World
W = World()
D = [[1,2,3,4,5,6,2],[2,1,2,3,4,5,2],[3,2,1,2,3,4,2],[4,3,2,1,2,3,3],[5,4,3,2,1,2,4],[6,5,4,3,2,1,5],[2,2,2,3,4,5,1]]
ROUTE = [54,57,81,42,34,29,29,65,61,71,2,0,2,0,13,15,19,25,22,12,22,29,38,80,47,50,84,47,49,59,56,59,55,54]
def d(a,b):
    x = W.route_legs(a,b) or 1
    if W.region(b)==6: x += 3
    return x
def best_goods_price(t):
    # 運送交易品用目的港「海域賣價、品質 4」；取該港可能被抽到的最高價特產當上限參考
    return max(W.sell_by_area(t,c,4) for c in range(105) if W.com[c]['trade_flags']&1)
seen=set()
for i,a in enumerate(ROUTE):
    later=[j for j in range(i+2,len(ROUTE)) if ROUTE[j]==a]
    if not later: continue
    j=later[0]
    mids=[t for t in ROUTE[i+1:j] if t!=a]
    for b in sorted(set(mids)):
        if (a,b) in seen: continue
        seen.add((a,b))
        DD=D[W.region(a)][W.region(b)]; dd=d(a,b)
        if DD==1 and dd<4: continue
        r0=DD*dd*1000; r7=DD*dd*1200; r3=(DD*dd+25)*800; r4=(DD*dd+15)*800; r6=DD*dd*800+27000
        r2=DD*(best_goods_price(b)*3*5//2+dd*1000)
        print(f"{W.name(a)}({a})第{i}站接 → {W.name(b)}({b}) 中途 → 第{j}站回領 | D={DD} d={dd} 文書{r0:,} 運寶{r7:,} 找人{r3:,} 護送{r4:,} 犯人{r6:,} 運貨(3箱最貴){r2:,}")
