"""持續跑商的靜態模擬：把「配額按補貨週期」「物價指數被買賣推動、月初才慢慢漂回 100」算進去。

模擬規則（全部照 Core，骰子取期望值）：
  - 每次靠港結算 = 過 1 天（SettlementRules.cs:285）；買、賣在同一次結算。
  - 配額：佔有率*每月供給/100 − 本週期已買；補貨依類別週期（TownEconomyRules.cs:54-57,621-641）。
  - 物價：結算後該港每類 ±clamp(件數*均價/類別平均,1,13)，買推高、賣壓低（SettlementRules.cs:291-322、MarketImpactRules.cs:23-46）。
  - 月初：指數往 100 漂移 (差+9)/10，取 rand(2) 期望 0.5（TownEconomyRules.cs:474-491）；不模擬市況事件與流行。
  - 航行：官方航線長度 / 速度（px/日）。
  - 貪婪：在指定港群內，每到一港，選「下一站」使 (本站買貨到下一站的毛利 + 下一站買回的潛在) / 天數 最大（只看一步）。
用法：python3 sustain_sim.py
"""
import copy
import math
import os
from uw4money import World, restock_period_months

MONTH_DAYS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]


def month_starts(days):
    out, d, m = [], 0, 0
    while d <= days:
        out.append((d, m))
        d += MONTH_DAYS[m % 12]
        m += 1
    return out


class Sim:
    def __init__(self, towns, shares, holds, speed, start_day=0, w=None, dwell=0.0):
        self.W = copy.deepcopy(w) if w is not None else World()
        self.towns = towns
        for t, s in shares.items():
            room = self.W.free_share_room(t) + self.W.share(t)
            self.W.set_share(t, self.W.pf, min(s, room))
        self.H = holds
        self.speed = speed
        self.dwell = dwell  # 每次靠港除結算外另加的日數（進出港、補給）
        self.day = float(start_day)
        self.gold = 0
        self.cargo = []  # (cid, grade, buyprice)
        self.bought = {}  # (t,slot)->本週期已買
        self.ms = month_starts(5000)
        self.next_ms = 1
        self.log = []
        self.sold_units = 0

    # 月初：補貨、漂移
    def advance_to(self, day):
        while self.next_ms < len(self.ms) and self.ms[self.next_ms][0] <= day:
            _, m = self.ms[self.next_ms]
            mm = (m % 12) + 1
            for t in self.towns:
                idx = self.W.tw[t]["category_price_index"]
                for c in range(19):
                    cur = idx[c]
                    if cur < 100:
                        cur += (100 - cur + 9) // 10 + 0.5
                    elif cur > 100:
                        cur -= (cur - 100 + 9) // 10 + 0.5
                    idx[c] = cur
                for s in range(5):
                    if not self.W.slot_open(t, s):
                        continue
                    cat = self.W.com[self.W.ts[t]["specialty_slots"][s]["commodity_id"]]["category_id"]
                    ok = cat in (0, 1, 5, 8, 17) or (mm % 2 == 1 and cat in (2, 3, 4, 11, 14)) or \
                        (mm % 2 == 0 and cat in (7, 9, 12, 15, 16, 18)) or (mm % 3 == 0 and cat in (6, 10, 13))
                    if ok:
                        self.bought[(t, s)] = 0
            self.next_ms += 1
        self.day = day

    def quota_left(self, t, s):
        fs = self.W.full_supply(t, s)
        sh = self.W.share(t)
        q = sh * fs // 100 - self.bought.get((t, s), 0)
        if sh * fs // 100 == 0:  # 試買 1 件
            q = 1 - self.bought.get((t, s), 0)
        return max(0, q)

    def price_idx_int(self, t):
        return [int(round(x)) for x in self.W.tw[t]["category_price_index"]]

    def plan_buy(self, t, dest):
        """在 t 買要帶去 dest 的貨（依單件毛利，受配額與艙數）。回傳 [(cid,g,buy,slot,n)]。"""
        save = self.W.tw[t]["category_price_index"]
        self.W.tw[t]["category_price_index"] = self.price_idx_int(t)
        saved = self.W.tw[dest]["category_price_index"]
        self.W.tw[dest]["category_price_index"] = self.price_idx_int(dest)
        cand = []
        for sp in self.W.specialties(t):
            sell = self.W.sell_price(dest, sp["cid"], sp["grade"])
            m = sell - sp["buy"]
            if m > 0:
                cand.append((m, sp))
        self.W.tw[t]["category_price_index"] = save
        self.W.tw[dest]["category_price_index"] = saved
        cand.sort(key=lambda x: -x[0])
        left = self.H
        plan = []
        for m, sp in cand:
            n = min(left, self.quota_left(t, sp["slot"]))
            if n > 0:
                plan.append((sp["cid"], sp["grade"], sp["buy"], sp["slot"], n, m))
                left -= n
            if left == 0:
                break
        return plan

    def settle(self, t, buy_plan):
        W = self.W
        save = W.tw[t]["category_price_index"]
        W.tw[t]["category_price_index"] = self.price_idx_int(t)
        income = 0
        sell_by_cat = {}
        for cid, g, bp in self.cargo:
            p = W.sell_price(t, cid, g)
            income += p
            cat = W.com[cid]["category_id"]
            sell_by_cat.setdefault(cat, []).append(p)
        expense = 0
        buy_by_cat = {}
        newcargo = []
        for cid, g, bp, slot, n, m in buy_plan:
            for _ in range(n):
                expense += bp
                newcargo.append((cid, g, bp))
                buy_by_cat.setdefault(W.com[cid]["category_id"], []).append(W.buy_price(t, cid, g))
            self.bought[(t, slot)] = self.bought.get((t, slot), 0) + n
        # 指數變動（先買後賣），均價用本次單價、類別平均用品質 4
        idx = list(save)
        for cat, ps in buy_by_cat.items():
            avg = W.category_avg_buy_g4(t, cat)
            if avg:
                idx[cat] = min(500, idx[cat] + W.push_step(len(ps), sum(ps) // len(ps), avg))
        for cat, ps in sell_by_cat.items():
            avg = W.category_avg_sell_g4(t, cat)
            if avg:
                idx[cat] = max(25, idx[cat] - W.push_step(len(ps), sum(ps) // len(ps), avg))
        W.tw[t]["category_price_index"] = idx
        self.sold_units += len(self.cargo)
        self.gold += income - expense
        self.cargo = newcargo
        self.advance_to(self.day + 1 + self.dwell)
        return income - expense

    def run_greedy(self, start, days):
        here = start
        while self.day < days:
            best = None
            for nxt in self.towns:
                if nxt == here:
                    continue
                d = self.W.dist(here, nxt)
                if d == math.inf:
                    continue
                plan = self.plan_buy(here, nxt)
                g = sum(p[4] * p[5] for p in plan)
                # 下一站賣掉現有貨的收入（已在本站結算時處理），這裡估本站裝貨的毛利
                # 加上 dest 回程可裝的潛在毛利（看一步，避免空回）
                back = self.plan_buy(nxt, here)
                gb = sum(p[4] * p[5] for p in back) * 0.5
                dt = d / self.speed + 1 + self.dwell
                val = (g + gb) / dt
                if best is None or val > best[0]:
                    best = (val, nxt, plan, dt)
            if best is None:
                break
            _, nxt, plan, dt = best
            r = self.settle(here, plan)
            self.log.append((round(self.day, 1), here, r))
            self.advance_to(self.day + self.W.dist(here, nxt) / self.speed)
            here = nxt
        return self.gold / max(1.0, self.day)

    def run_fixed(self, cycle, days):
        i = 0
        here = cycle[0]
        while self.day < days:
            nxt = cycle[(i + 1) % len(cycle)]
            plan = self.plan_buy(here, nxt)
            r = self.settle(here, plan)
            self.log.append((round(self.day, 1), here, r))
            self.advance_to(self.day + self.W.dist(here, nxt) / self.speed)
            here = nxt
            i += 1
        return self.gold / max(1.0, self.day)


def report(name, towns, shares, holds, speed, days, start, fixed=None, dwell=0.0):
    s = Sim(towns, shares, holds, speed, dwell=dwell)
    rate = s.run_fixed(fixed, days) if fixed else s.run_greedy(start, days)
    W = s.W
    fees = 0
    for t, sh in shares.items():
        have = World().share(t)
        add = max(0, min(sh, W.free_share_room(t) + W.share(t)) - have)
        fees += add * W.contract_fee(t)
    return rate, s.gold, s.day, fees, s.sold_units, s


if __name__ == "__main__":
    base = World()
    OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "out")
    os.makedirs(OUT, exist_ok=True)
    scenarios = []
    EA = [54, 55, 56, 57, 58, 59, 60, 85]
    NS = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
    MEDW = [11, 12, 13, 14, 15, 16, 17, 18, 27, 28, 30, 31, 91]
    IND = [38, 39, 40, 41, 42, 43, 44, 45, 46, 77, 78, 79]
    SEA = [47, 48, 49, 50, 51, 52, 53, 80, 81, 83, 84, 93]
    AFR = [29, 32, 33, 34, 35, 36, 37, 72, 73, 74, 75]
    NW = [61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71]
    clusters = {"東亞": EA, "北海": NS, "地中海西": MEDW, "印度洋": IND, "東南亞": SEA, "非洲": AFR, "新大陸": NW}
    lines = []
    for speed, dwell in ((200, 0.5), (230, 0.0)):
        for cname, towns in clusters.items():
            for H in (6, 10, 15, 25):
                for sh in (0, 20, 40, 100):
                    shares = {t: max(base.share(t), sh) for t in towns}
                    rate, gold, day, fees, units, sim = report(cname, towns, shares, H, speed, 180, towns[0], dwell=dwell)
                    lines.append((cname, speed, dwell, H, sh, round(rate), gold, round(day), fees, units))
    with open(os.path.join(OUT, "sustain_greedy.tsv"), "w", encoding="utf-8") as f:
        f.write("cluster\tspeed\tdwell\tholds\tshare_target\tgold_per_day\tgold_180d\tdays\tcontract_fees_to_reach_share\tunits_sold\n")
        for l in lines:
            f.write("\t".join(map(str, l)) + "\n")
    for l in lines:
        if l[1] == 230:
            print(l)
    # 開局實況：杭州 20、泉州 30，兩艘中國帆船 6 艙，速度 200 px/日、每港另 0.5 日
    for cyc in ([54, 55], [54, 57], [54, 55, 56], [54, 58]):
        s = Sim(EA, {54: 20, 55: 30}, 6, 200, dwell=0.5)
        r = s.run_fixed(cyc, 120)
        print("開局固定環線", [base.name(t) for t in cyc], round(r), s.gold, round(s.day))
