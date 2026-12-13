#!/usr/bin/env python3
"""清四家：各家「戰時單趟買股＋首都末封壞話」的天數／金額靜態試算，對照顧問 AX 表與純壞話。

用法：python3 -I houses_plan.py [存檔路徑]
- 發展度一律用開局值（之後只會更高，金額是下限）。
- 「首訪」份額取自 uw4-ppo/huamei/notes/clear_s6_d2933.log 的 [MET] 列（種子 6，只含開局就有的港）；
  #16 在種子 6 被別家打垮，不具代表性，改用開局＋約 5% 的推估。全部標為推估。
規則（Uw4.Core 已讀碼）：
- 投資只擠交戰方，先填空股（TownShareRules.cs:267-309）；每次 ≤20 點、1 天（InvestmentRules.cs:74,96；PalaceRules.cs:111,128,150）。
- 首都保底＝現役艦隊數（TownShareRules.cs:272-277；FleetQueries.cs:145-152）；壞話扣點無保底（TownShareRules.cs:95-101）。
- 壞話成功 rand(100)+40 < e、扣 2+rand(5)（SchemeRules.Settle.cs:487-527）；e＝參謀謀略−首領謀略/2（SchemeRules.cs:411-416）。
- 攻港開城：原主 −12/n、我方 +10（NpcFleetRules.AutoSiege.cs:285-355；NavalBattleRules.Siege.cs:117-126）。
"""
import json, math, sys

SAVE = sys.argv[1] if len(sys.argv) > 1 else '/home/claude/ws/uw4-game/saves/newgame_3.json'
d = json.load(open(SAVE, encoding='utf-8'))
towns, st = d['towns'], d['town_statics']
WORLD_W = 40000  # Uw4Constants.WORLD_PIXEL_WIDTH（X 環繞）；只算港間直線距離

# 首領謀略（uw4-ppo/huamei/notes/removal_slander.md，Claude 線讀值）
LEADER_SCH = {4: 144, 12: 122, 16: 141, 19: 139}
FLOOR = {4: 3, 12: 2, 16: 2, 19: 2}          # 開局現役艦隊數（houses_day0.py 算出）
CAP = {4: 0, 12: 34, 16: 50, 19: 65}
SIEGE_DAYS = 1.5                              # 槳帆船攻一港（duet findings：掉 10% 約 180 步，144 步/天）

def shares_day0(f):
    out = {}
    for t, tw in enumerate(towns):
        h = sum(s['share_percent'] for s in tw['force_shares'] if s['force_id'] == f)
        o = sum(s['share_percent'] for s in tw['force_shares'] if s['force_id'] not in (26, f))
        if h > 0:
            out[t] = (h, o)
    return out

# 首訪推估（港: (該家份額, 第三方份額)）
FIRST = {
    16: ('d90（推估：開局＋5%）', {50: (73, 0), 51: (31, 0), 52: (21, 0), 53: (31, 0), 83: (13, 0), 84: (31, 0), 93: (5, 0)}),
    12: ('d195（種子 6 [MET]）', {34: (74, 0), 35: (50, 0), 36: (54, 0), 37: (33, 0), 75: (27, 0)}),
    4: ('d275（種子 6 [MET]）', {0: (100, 0), 1: (100, 0)}),
    19: ('d400（種子 6 [MET]；牙買加 #18 仍按 30 計）', {64: (40, 30), 65: (73, 0), 66: (58, 0), 67: (29, 0), 68: (19, 0), 70: (48, 0)}),
}

def dist(a, b):
    dx = abs(st[a]['map_x'] - st[b]['map_x']); dx = min(dx, WORLD_W - dx)
    dy = abs(st[a]['map_y'] - st[b]['map_y'])
    return math.hypot(dx, dy)

def tour(ports, start):
    left = set(ports); cur = start; total = 0.0; order = [start]
    left.discard(start)
    while left:
        nxt = min(left, key=lambda t: dist(cur, t)); total += dist(cur, nxt); cur = nxt; order.append(nxt); left.discard(nxt)
    return total, order

def slander_p(S, f, floor):
    e = S - LEADER_SCH[f] // 2
    p = max(0, min(100, e - 40)) / 100           # rand(100)+40 < e
    q = sum(1 for r in range(5) if 2 + r >= floor) / 5
    return e, p, q

def plan(f, snap, label):
    floor, cap = FLOOR[f], CAP[f]
    rows = []; days = 0.0; gold = 0
    for t, (h, o) in sorted(snap.items(), key=lambda kv: (kv[0] == cap, kv[0])):  # 首都最後
        E, M = towns[t]['economy_dev'], towns[t]['military_dev']
        con, cheap = (E + M) // 4, min(max(1, E // 2), max(1, M // 2))
        fl = floor if t == cap else 0
        if h + o >= 100 and o == 0:          # 獨佔：先攻港（−12、我方 +10），沒有合約
            need = 2 + 88 - fl
            dd = SIEGE_DAYS + math.ceil(need / 20); gg = need * cheap; how = '攻港開城→投資'
        else:
            u = 100 - h - o
            need = u + h - fl
            dd = math.ceil(need / 20); gg = min(20, need) * con + max(0, need - 20) * cheap; how = '合約20→投資'
        rows.append((t, st[t]['name'], h, o, need, dd, gg, how)); days += dd; gold += gg
    return rows, days, gold

S_LIST = [154, 170, 213]
print('# 清四家：戰時單趟買股＋首都末封壞話（靜態試算）\n')
for f in (12, 16, 19, 4):
    for tag, snap in (('開局 d0', shares_day0(f)), FIRST[f]):
        rows, days, gold = plan(f, snap, tag)
        print(f'## #{f}［{tag}］份額合計 {sum(h for h, _ in snap.values())}')
        print('|港|名|該家|第三方|要買點數|天|金|做法|')
        for r in rows:
            print(f'|T{r[0]}|{r[1]}|{r[2]}|{r[3]}|{r[4]}|{r[5]}|{r[6]:,}|{r[7]}|')
        dist_px, order = tour(list(snap.keys()), CAP[f] if f != 4 else 0)
        print(f'投資天 {days:g}；金 {gold:,}；首都保底 {FLOOR[f]}；港間直線 {dist_px:,.0f} px（×1.25 繞路，240 px/日 ≈ {dist_px*1.25/240:.1f} 天；193 px/日 ≈ {dist_px*1.25/193:.1f} 天）順序 {order}')
        for S in S_LIST:
            e, p, q = slander_p(S, f, FLOOR[f])
            k = 1 / (p * q) if p * q > 0 else float('inf')
            print(f'  參謀謀略 {S}：e={e}、壞話成功率 {p:.0%}、扣點≥保底機率 {q:.0%}、末封期望封數 {k:.1f}')
        print()

# 純壞話：每封期望扣 p×4 點，對照顧問「每封扣滿 6、全中」
print('## 純壞話（不買股）期望封數，對照顧問「全中扣 6」')
print('|家|份額 d0|顧問封數|S=154 期望封數|S=170|S=213|')
for f in (4, 12, 16, 19):
    tot = sum(h for h, _ in shares_day0(f).values())
    cons = sum(math.ceil(h / 6) for h, _ in shares_day0(f).values())
    cells = []
    for S in S_LIST:
        e, p, q = slander_p(S, f, 2)
        cells.append(f'{tot / (p * 4):.0f}' if p > 0 else '∞')
    print(f'|#{f}|{tot}|{cons}|' + '|'.join(cells) + '|')
