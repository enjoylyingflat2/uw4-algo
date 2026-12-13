#!/usr/bin/env python3
"""酒館「確定計劃」選單哪幾天出現（Flow/FacilityFlows.cs:454-465）：
seed = (商 + 武 + 7×港號 + 47×(年 + 月 + 日)) % 600，月、日 0 起算；參謀謀略 > seed 才出現。
每寫一封計劃過 1 天（SchemeRules.cs:363），所以同港連寫的天數就是連續可寫天數。
用法：python3 -I tavern_menu_days.py [存檔路徑]；發展度用開局值（發展度變了，整串平移）。
日曆假設：每月天數照 Time/Calendar（此處用 30/31 交替近似，只算比例與最長等待）。
"""
import json, sys

SAVE = sys.argv[1] if len(sys.argv) > 1 else '/home/claude/ws/uw4-game/saves/newgame_3.json'
d = json.load(open(SAVE, encoding='utf-8'))
towns, st = d['towns'], d['town_statics']
MONTH_DAYS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]

def seeds(t, years=2):
    E, M = towns[t]['economy_dev'], towns[t]['military_dev']
    out = []
    for y in range(years):
        for m, md in enumerate(MONTH_DAYS):
            for dd in range(md):
                out.append((E + M + 7 * t + 47 * (y + m + dd)) % 600)
    return out

for t in (0, 1, 34, 36, 50, 65, 59, 2, 29, 47, 61):
    s = seeds(t)
    line = [st[t]['name']]
    for S in (154, 170, 213):
        ok = [v < S for v in s]
        frac = sum(ok) / len(ok)
        gap = run = best = 0; longest_wait = 0
        for v in ok:
            if v:
                longest_wait = max(longest_wait, gap); gap = 0; run += 1; best = max(best, run)
            else:
                gap += 1; run = 0
        line.append(f'S{S}: {frac:.0%} 最長等 {longest_wait} 天 最長連寫 {best} 天')
    print(f'T{t}', ' | '.join(line))
