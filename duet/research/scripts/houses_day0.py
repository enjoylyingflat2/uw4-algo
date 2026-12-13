#!/usr/bin/env python3
"""清四家（＋來島）靜態試算：讀開局存檔，列各家港、份額、發展度、各種單價，並估算「買股填滿」與「壞話」的天數／金額。

用法：python3 -I houses_day0.py [存檔路徑]（預設 uw4-game/saves/newgame_3.json，唯讀）。
公式出處（Uw4.Core）：
  合約一點 = (商+武)//4                           PalaceRules.cs:39-43,99,126
  商業投資一點 = max(1, 商//2)                    InvestmentRules.cs:28-33,93
  軍事投資一點 = max(1, 武//2)（華梅不打折）      PalaceRules.cs:49-54,177
  每次（1 天）最多 20 點                           InvestmentRules.cs:74、PalaceRules.cs:15,111,150
  收買價 = 商+武（無資格時減半）                   SchemeRules.Settle.cs:556-559
  首都保底 = 現役艦隊數（只擋投資擠股，壞話無保底）TownShareRules.cs:272-277,95-101
"""
import json, math, sys

SAVE = sys.argv[1] if len(sys.argv) > 1 else '/home/claude/ws/uw4-game/saves/newgame_3.json'
d = json.load(open(SAVE, encoding='utf-8'))
towns, statics, forces, fleets = d['towns'], d['town_statics'], d['forces'], d['fleets']
persons = d['persons']
REGION = ['北海', '地中海', '非洲', '印度洋', '東南亞', '東亞', '新大陸']

def region(t):
    sa = statics[t]['sea_area_id']
    return d['sea_area_prices'][sa]['region_index'] if sa < len(d['sea_area_prices']) else -1

def fleet_force(fl):
    c = fl['commander_person_id']
    if c < len(persons):
        return persons[c]['force_id']
    return fl.get('force_id', 26)

def active_fleets(f):
    return sum(1 for i, fl in enumerate(fleets)
               if (fl['navigation_flags'] & 1) == 0 and fleet_force(fl) == f and i != d['player_fleet_id'])

HOUSES = [4, 12, 16, 19, 17]
tot = {'days': 0, 'gold': 0, 'slander': 0}
for f in HOUSES:
    fo = forces[f]
    cap = fo['capital_town_id']
    print(f"\n## #{f} {fo['name']} 首都 T{cap} {statics[cap]['name']} 國庫 {fo['treasury_gold']:,} 現役艦隊 {active_fleets(f)}"
          f" 影響力 {sum(fo['sea_area_influence'])} {fo['sea_area_influence']}")
    print("|港|名|區|開港|旗標|三格|商|武|合約/點|商投/點|武投/點|收買價|壞話封數(6/點)|買100點金(便宜項)|")
    hsum = 0; days = 0; gold = 0; sl = 0
    for t, tw in enumerate(towns):
        sh = [(s['force_id'], s['share_percent']) for s in tw['force_shares'] if s['force_id'] != 26]
        mine = sum(p for fid, p in sh if fid == f)
        if mine <= 0:
            continue
        E, M = tw['economy_dev'], tw['military_dev']
        con = (E + M) // 4
        ei, mi = max(1, E // 2), max(1, M // 2)
        cheap = min(ei, mi)
        # 「買 100 點」：沒持股先簽 20 點合約（con/點），其餘 80 點用較便宜的投資；5 天。
        g = 20 * con + 80 * cheap
        n_sl = math.ceil(mine / 6)
        hsum += mine; days += 5; gold += g; sl += n_sl
        print(f"|T{t}|{statics[t]['name']}|{REGION[region(t)]}|{tw['town_flags'] & 1}|{tw['town_flags']}|{sh}|{E}|{M}|{con}|{ei}|{mi}|{E+M}|{n_sl}|{g:,}|")
    print(f"合計份額 {hsum}；壞話全中最少 {sl} 封；買 100 點 {days} 天 {gold:,} 金")
    if f != 17:
        tot['days'] += days; tot['gold'] += gold; tot['slander'] += sl
print(f"\n四家（不含來島）合計：買滿 {tot['days']} 天 {tot['gold']:,} 金；壞話全中 {tot['slander']} 封")
