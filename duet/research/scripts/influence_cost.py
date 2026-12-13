#!/usr/bin/env python3
"""Static (day-0, frozen-world) cost model for Li Huamei's sea-area influence.

Inputs (read-only):
  /home/claude/ws/uw4-ppo/huamei/notes/influence_day0.txt   (Core dump after E35)
  /home/claude/ws/uw4-game/data/town_statics.json           (names)
  /home/claude/ws/uw4-game/saves/newgame_3.json              (town_flags bit0 = open port; fleets)

Formulas (Uw4.Core, verified by reading):
  contract  : fee/pt = (E+M)//4, <=20 pts/day, 0% share only        PalaceRules.cs:39-43,111,123-128
  invest    : step = E//2 (commercial) or M//2 (military), <=20/day   InvestmentRules.cs:28-33,74,91-96; PalaceRules.cs:49-54,150,174-179
  influence : +trunc((E+M+1000)*dShare/2000) per transaction          TownShareRules.cs:450-460
  month-1st : pool -> dev via ConvertPool(step 10 if slot0==100% else 20); each holder +trunc(s*gain/2000)
                                                                      TownEconomyRules.cs:498-517,552-563,602-616
Only empty share points are bought (no war, no squeeze): TownShareRules.cs:236-307.
Usage: python3 -I influence_cost.py [--detail]
"""
import json
import re
import sys

NOTES = "/home/claude/ws/uw4-ppo/huamei/notes/influence_day0.txt"
STAT = "/home/claude/ws/uw4-game/data/town_statics.json"
SAVE = "/home/claude/ws/uw4-game/saves/newgame_3.json"
REG = ["北海", "地中海", "非洲", "印度洋", "東南亞", "東亞", "新大陸"]
PLAYER = 3


def load():
    forces, towns = {}, {}
    for line in open(NOTES, encoding="utf-8"):
        m = re.match(r"F(\d+) cap T(\d+) gold (\d+) inf \[([\d,]+)\]", line)
        if m:
            forces[int(m[1])] = dict(cap=int(m[2]), gold=int(m[3]), inf=[int(x) for x in m[4].split(",")])
        m = re.match(r"T(\d+) reg (\d+) eco (\d+) mil (\d+) shares ?(.*)", line)
        if m:
            sh = [(int(a), int(b)) for a, b in re.findall(r"F(\d+):(\d+)", m[5])]
            towns[int(m[1])] = dict(reg=int(m[2]), E=int(m[3]), M=int(m[4]), shares=sh)
    stat = json.load(open(STAT, encoding="utf-8"))
    save = json.load(open(SAVE, encoding="utf-8"))
    for t, d in towns.items():
        d["name"] = stat[t]["name"]
        d["open"] = bool(save["towns"][t]["town_flags"] & 1)
    return forces, towns


def convert_pool(value, pool, step):
    """TownEconomyRules.ConvertPool"""
    amount = pool
    while amount > 0:
        band = value // 1000 + 1
        unit = band * step
        take = max(1, amount // unit)
        room = band * 1000 - value
        take = min(take, room)
        value += take
        amount -= take * unit
    return min(9999, value)


def plan_town(t, d):
    """Buy every empty share point (peaceful). Returns list of daily transactions."""
    others = [(f, s) for f, s in d["shares"] if f != PLAYER]
    mine = sum(s for f, s in d["shares"] if f == PLAYER)
    occupied_other = sum(s for f, s in others)
    slots_used = len(d["shares"])
    E, M = d["E"], d["M"]
    k = E + M + 1000
    avail = 100 - occupied_other - mine
    if not d["open"] or avail <= 0:
        return []
    if mine == 0 and slots_used >= 3:
        return []
    txs = []
    left = avail
    pool_e = pool_m = 0
    if mine == 0:
        n = min(20, left)
        fee = (E + M) // 4
        txs.append(("contract", n, n * fee, k * n // 2000))
        pool_e += n * fee // 2
        pool_m += n * fee // 2
        left -= n
    step = min(max(1, E // 2), max(1, M // 2))
    kind = "invest_E" if E // 2 <= M // 2 else "invest_M"
    while left > 0:
        n = min(20, left)
        txs.append((kind, n, n * step, k * n // 2000))
        if kind == "invest_E":
            pool_e += n * step
        else:
            pool_m += n * step
        left -= n
    final_share = mine + avail
    full = final_share == 100
    stepc = 10 if full else 20
    gain = (convert_pool(E, pool_e, stepc) - E) + (convert_pool(M, pool_m, stepc) - M)
    month_bonus = final_share * gain // 2000
    leak = {f: s * gain // 2000 for f, s in others}
    return dict(txs=txs, avail=avail, k=k, gold=sum(x[2] for x in txs), inf=sum(x[3] for x in txs),
                days=len(txs), month_bonus=month_bonus, leak=leak, final=final_share)


def main(detail=False):
    forces, towns = load()
    print("# 各海域：和平買空股（凍結第 0 天）")
    for r in range(7):
        rivals = sorted(((f, v["inf"][r]) for f, v in forces.items() if v["inf"][r] > 0 and f != PLAYER),
                        key=lambda x: -x[1])
        print(f"\n## {r} {REG[r]}  玩家 {forces[PLAYER]['inf'][r]}  對手 " + ", ".join(f"F{f} {v}" for f, v in rivals))
        rows = []
        for t, d in sorted(towns.items()):
            if d["reg"] != r:
                continue
            p = plan_town(t, d)
            sh = " ".join(f"F{f}:{s}" for f, s in d["shares"]) or "-"
            if not p:
                if detail:
                    print(f"  T{t} {d['name']} E{d['E']} M{d['M']} {sh} open={d['open']} -> 不可買")
                continue
            rows.append((t, d, p, sh))
        rows.sort(key=lambda x: x[2]["gold"] / max(1, x[2]["inf"]))
        cg = ci = cd = cb = 0
        for t, d, p, sh in rows:
            cg += p["gold"]; ci += p["inf"]; cd += p["days"]; cb += p["month_bonus"]
            leak = " ".join(f"F{f}+{v}" for f, v in p["leak"].items() if v)
            print(f"  T{t:<2} {d['name']:<6} E{d['E']:<4} M{d['M']:<4} [{sh}] 可買{p['avail']:>3}% k={p['k']:<5} "
                  f"{p['days']}天 {p['gold']:>7,}金 即時+{p['inf']:<4} 金/勢力 {p['gold'] / max(1, p['inf']):6.0f} "
                  f"月初+{p['month_bonus']:<3}{(' 外流 ' + leak) if leak else ''} | 累計 {cd}天 {cg:,}金 +{ci}(+{cb})")
    # per-force check: stored influence vs sum k*share/2000
    print("\n# 勢力值是累加器：儲存值 vs Σ(k×股/2000)")
    for f, v in sorted(forces.items()):
        s = [0] * 7
        for t, d in towns.items():
            for ff, sh in d["shares"]:
                if ff == f:
                    s[d["reg"]] += (d["E"] + d["M"] + 1000) * sh // 2000
        if sum(v["inf"]) or sum(s):
            print(f"  F{f:<2} 儲存 {v['inf']}  股份換算 {s}")


if __name__ == "__main__":
    main("--detail" in sys.argv)


# ───────────── scenario planner: reach target T in region r ─────────────
FLOOR = {4: 3, 12: 2, 16: 2, 19: 2, 17: 1, 18: 1, 9: 2, 13: 2, 5: 1, 11: 1, 15: 2, 7: 4, 14: 1}  # active fleets in newgame_3 (nav flag bit0 == 0)


def town_txs(t, d, forces, war):
    """All daily transactions to own as much as possible; war = set of forces at war with player (squeezable)."""
    if not d["open"]:
        return []
    E, M = d["E"], d["M"]
    k = E + M + 1000
    mine = sum(s for f, s in d["shares"] if f == PLAYER)
    others = [(f, s) for f, s in d["shares"] if f != PLAYER]
    total = sum(s for _, s in d["shares"])
    if mine == 0 and (len(d["shares"]) >= 3 or total >= 100):
        return []
    sq = 0
    for f, s in others:
        if f in war:
            fl = FLOOR.get(f, 1) if forces.get(f, {}).get("cap") == t else 0
            sq += max(0, s - fl)
    avail = (100 - total) + sq
    if avail <= 0:
        return []
    out, left = [], avail
    if mine == 0:
        n = min(20, left)
        out.append(dict(t=t, n=n, gold=n * ((E + M) // 4), inf=k * n // 2000, kind="contract"))
        left -= n
    step = min(max(1, E // 2), max(1, M // 2))
    while left > 0:
        n = min(20, left)
        out.append(dict(t=t, n=n, gold=n * step, inf=k * n // 2000, kind="invest"))
        left -= n
    return out


def reach(r, target, war=frozenset(), by="days"):
    forces, towns = load()
    have = forces[PLAYER]["inf"][r]
    txs = []
    for t, d in towns.items():
        if d["reg"] == r:
            seq = town_txs(t, d, forces, war)
            # keep per-town order: contract first; yields within a town are equal per 20 pts
            txs.extend(seq)
    if by == "days":
        txs.sort(key=lambda x: (-x["inf"], x["gold"]))
    else:
        txs.sort(key=lambda x: (x["gold"] / max(1, x["inf"]), -x["inf"]))
    got, gold, days = have, 0, 0
    used = []
    for x in txs:
        if got >= target:
            break
        got += x["inf"]; gold += x["gold"]; days += 1; used.append(x)
    ok = got >= target
    maxinf = have + sum(x["inf"] for x in txs)
    return dict(ok=ok, got=got, gold=gold, days=days, max=maxinf, maxdays=len(txs), maxgold=sum(x["gold"] for x in txs),
                towns=sorted({x["t"] for x in used}))


def scenarios():
    S = [
        ("北海 E256 ≥700", 0, 700, frozenset()),
        ("北海 E124 第一（4 已滅，對 F5 730）不打 F4", 0, 730, frozenset()),
        ("北海 對 F4 交戰擠股（滅 4 同時）達 730", 0, 730, frozenset({4})),
        ("地中海 ≥1000", 1, 1000, frozenset()),
        ("地中海 第一 對 F9 第 0 天 1509", 1, 1509, frozenset()),
        ("地中海 第一 對 F9 推估 1800", 1, 1800, frozenset()),
        ("地中海 第一 對 F9 推估 2150（s6 局 d603 實見）", 1, 2151, frozenset()),
        ("非洲 ≥1000 不擠 F12", 2, 1000, frozenset()),
        ("非洲 ≥1000 擠 F12（E47 已開戰）", 2, 1000, frozenset({12})),
        ("印度洋 ≥1000", 3, 1000, frozenset()),
        ("印度洋 第一 對 F13 第 0 天 1278", 3, 1278, frozenset()),
        ("印度洋 第一 對 F13 推估 1400", 3, 1400, frozenset()),
        ("印度洋 第一 對 F13 推估 1600", 3, 1600, frozenset()),
        ("東南亞 ≥1000 不擠 F16", 4, 1000, frozenset()),
        ("東南亞 ≥1000 擠 F16", 4, 1000, frozenset({16})),
        ("東亞 第一 停戰保留 F17 428", 5, 428, frozenset()),
        ("東亞 第一 停戰保留 F17 推估 550", 5, 550, frozenset()),
        ("新大陸 ≥2000 不擠", 6, 2000, frozenset()),
        ("新大陸 ≥2000 擠 F19", 6, 2000, frozenset({19})),
        ("新大陸 ≥2000 擠 F19+F18", 6, 2000, frozenset({18, 19})),
    ]
    print("\n# 情境：只靠簽約＋投資即時加分（不含月初換算），凍結第 0 天發展度")
    print("| 情境 | 目標 | 最少天數：天／金／達到 | 最省金：天／金 | 全買上限：勢力／天／金 |")
    print("|---|---:|---|---|---|")
    for name, r, T, war in S:
        a = reach(r, T, war, "days")
        b = reach(r, T, war, "gold")
        fa = f"{a['days']} 天／{a['gold']:,}／{a['got']}" if a["ok"] else f"不足（最多 {a['max']}）"
        fb = f"{b['days']} 天／{b['gold']:,}" if b["ok"] else "不足"
        print(f"| {name} | {T} | {fa} | {fb} | {a['max']}／{a['maxdays']}／{a['maxgold']:,} |")


if __name__ == "__main__" and "--scen" in sys.argv:
    scenarios()


def month_bonus(r, war=frozenset()):
    """Player's first month-start bonus after buying everything buyable in region r (TownEconomyRules.cs:498-563)."""
    forces, towns = load()
    tot = 0
    rows = []
    for t, d in sorted(towns.items()):
        if d["reg"] != r:
            continue
        txs = town_txs(t, d, forces, war)
        if not txs:
            continue
        E, M = d["E"], d["M"]
        pe = pm = 0
        for x in txs:
            if x["kind"] == "contract":
                pe += x["gold"] // 2; pm += x["gold"] // 2
            elif E // 2 <= M // 2:
                pe += x["gold"]
            else:
                pm += x["gold"]
        mine = sum(s for f, s in d["shares"] if f == PLAYER) + sum(x["n"] for x in txs)
        step = 10 if mine >= 100 else 20
        gain = convert_pool(E, pe, step) - E + convert_pool(M, pm, step) - M
        b = mine * gain // 2000
        tot += b
        rows.append((t, d["name"], mine, gain, b))
    return tot, rows


def owned_daily(E, M):
    """One day of 20 bags into a 100%-owned town: (gold, influence at next month start). Takes the better side."""
    best = None
    for dev in (E, M):
        step = max(1, dev // 2)
        gold = 20 * step
        gain = convert_pool(dev, gold, 10) - dev
        inf = 100 * gain // 2000
        if best is None or inf > best[1]:
            best = (gold, inf)
    return best


if __name__ == "__main__" and "--nw" in sys.argv:
    for war in (frozenset(), frozenset({19}), frozenset({18, 19})):
        tot, rows = month_bonus(6, war)
        print("新大陸 全買後第一次月初 加", tot, "war", sorted(war))
    forces, towns = load()
    print("100% 港每日灌發展（次月初入帳）：")
    for t in (65, 61, 66, 68, 69, 62, 63, 64, 70, 71, 67):
        d = towns[t]
        g, i = owned_daily(d["E"], d["M"])
        print(f"  T{t} {d['name']} E{d['E']} M{d['M']}: {g:,} 金 → +{i}（{g / max(1, i):.0f} 金/點）")
