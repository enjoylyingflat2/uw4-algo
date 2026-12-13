"""UW4 A 版賺錢研究：照 Core 公式的靜態試算工具（只讀資料，不改任何檔案）。

公式來源（uw4-game/src/Uw4.Core/Rules）：
  PriceRules.cs:25-38   核心單價 = floor(floor(指數*品質率*基準/100)*流行率/10000)，夾 1..999999
  PriceRules.cs:44-51   買價：本港開放特產用該槽 base_buy_price，否則商品預設買價
  PriceRules.cs:54-60   海域賣價：用海域 base_sell_prices
  PriceRules.cs:66-91   交易所收購價：本港開放特產只收 買價>>1；華梅(主角3)無加成
  PriceRules.cs:102-109 品質率 1:150(年度明星200) 2:130 3:120 4:110 5:100
  SpecialtyRules.cs:18-33,57-71 特產槽開放條件與品質
  TradeCartRules.cs:102-108,481-485 個人配額 = min(庫存, 佔有率*每月供給/100 - 本月已購)
  TradeCartRules.cs:133-137 配額 0、本月沒人買、有庫存時可試買 1 件
  TradeCartRules.cs:462-470 每艘船貨艙數 = 房型 10 的數量，上限 5；每格 1 件
  TownEconomyRules.cs:54-57,621-641 月初補貨：依類別每月／奇數月／偶數月／季末
  MarketImpactRules.cs:23-46 每次結算每類別物價指數 ±clamp(件數*均價/類別平均,1,13)
  TownEconomyRules.cs:474-491 月初指數往 100 漂移：差距+9 除 10 再加 rand(2)
  PalaceRules.cs:39-43,111-128 合約：每點 (商業+武裝)/4，一次最多 20 點，過 1 天
"""
import json
import heapq
import math
import os

GAME = os.environ.get("UW4_GAME", "/home/claude/ws/uw4-game")
NO_COMMODITY = 106
NO_SLOT = 6

RESTOCK_EVERY = {0, 1, 5, 8, 17}
RESTOCK_ODD = {2, 3, 4, 11, 14}
RESTOCK_EVEN = {7, 9, 12, 15, 16, 18}
RESTOCK_QUARTER = {6, 10, 13}


def restock_period_months(cat):
    """同一特產槽兩次補貨間隔的月數（TownEconomyRules.cs:54-57,621-641）。"""
    if cat in RESTOCK_EVERY:
        return 1
    if cat in RESTOCK_ODD or cat in RESTOCK_EVEN:
        return 2
    if cat in RESTOCK_QUARTER:
        return 3
    return 99


class World:
    def __init__(self, path=None, apply_e35=True):
        path = path or os.path.join(GAME, "saves/newgame_3.json")
        w = json.load(open(path, encoding="utf-8"))
        self.raw = w
        self.ts = w["town_statics"]
        self.tw = w["towns"]
        self.com = w["commodities"]
        self.sea = w["sea_area_prices"]
        self.star = w["annual_star_commodity_id"]
        self.pf = w["player_force_id"]
        if apply_e35:
            # AX §二：S E35 i70-72 杭州 -40、-10，沂州 -5（開場劇情後的持股，靜態推算）
            self.set_share(54, self.pf, 20)
            self.set_share(85, self.pf, 0)
        r = json.load(open(os.path.join(GAME, "data/sail_routes.json"), encoding="utf-8"))
        self.routes = r["routes"]
        self.adj = {i: [] for i in range(97)}
        for rt in self.routes:
            a, b, L = rt["start_town_id"], rt["end_town_id"], rt["length"]
            self.adj[a].append((b, L, rt["id"]))
            if a != b:
                self.adj[b].append((a, L, rt["id"]))
        self._dist = {}

    # ---------- 持股 ----------
    def share(self, t, f=None):
        f = self.pf if f is None else f
        for s in self.tw[t]["force_shares"]:
            if s["force_id"] == f:
                return s["share_percent"]
        return 0

    def set_share(self, t, f, v):
        for s in self.tw[t]["force_shares"]:
            if s["force_id"] == f:
                s["share_percent"] = v
                return
        for s in self.tw[t]["force_shares"]:
            if s["force_id"] == 26:
                s["force_id"] = f
                s["share_percent"] = v
                return

    def free_share_room(self, t):
        return 100 - sum(s["share_percent"] for s in self.tw[t]["force_shares"] if s["force_id"] != 26)

    def active(self, t):
        return (self.tw[t]["town_flags"] & 1) != 0

    def has_exchange(self, t):
        return (self.tw[t]["facility_bitmask"] & 2) != 0

    def region(self, t):
        sa = self.ts[t]["sea_area_id"]
        return self.sea[sa]["region_index"] if sa < len(self.sea) else 0

    # ---------- 特產 ----------
    def slot_open(self, t, s):
        d = self.ts[t]["specialty_slots"][s]
        c = d["commodity_id"]
        if c == NO_COMMODITY:
            return False
        if (self.com[c]["trade_flags"] & 1) == 0:
            return False
        if self.tw[t]["economy_dev"] < d["required_dev"]:
            return False
        if (self.tw[t]["specialty_slots"][s]["flags"] & 1) != 0:
            return False
        return True

    def slot_grade(self, t, s):
        if not self.slot_open(t, s):
            return NO_SLOT
        d = self.ts[t]["specialty_slots"][s]
        cur = self.tw[t]["economy_dev"]
        step = self.com[d["commodity_id"]]["grade_step"]
        if step <= 0:
            return 5
        g = 6 - int((cur - d["required_dev"]) / step)
        return max(1, min(5, g))

    def find_slot(self, t, c):
        for s in range(5):
            if self.slot_open(t, s) and self.ts[t]["specialty_slots"][s]["commodity_id"] == c:
                return s
        return NO_SLOT

    def full_supply(self, t, s):
        return self.ts[t]["specialty_slots"][s]["base_supply"] * (self.tw[t]["economy_dev"] // 50 + 100) // 100

    def quota(self, t, s, share=None):
        """一個補貨週期內照正常價可買件數（含試買 1 件）。"""
        sh = self.share(t) if share is None else share
        st = self.tw[t]["specialty_slots"][s]["stock"]
        lim = sh * self.full_supply(t, s) // 100 - self.tw[t]["specialty_slots"][s]["monthly_bought"]
        q = max(0, min(st, lim))
        if q == 0 and self.tw[t]["specialty_slots"][s]["monthly_bought"] == 0 and st > 0:
            q = 1
        return q

    def quota_full_period(self, t, s, share=None):
        """補貨後（庫存=每月供給）一個週期的配額。"""
        sh = self.share(t) if share is None else share
        fs = self.full_supply(t, s)
        q = max(0, min(fs, sh * fs // 100))
        return q if q > 0 else (1 if fs > 0 else 0)

    # ---------- 物價 ----------
    def grade_rate(self, c, g):
        if g == 1:
            return 200 if c == self.star else 150
        return {2: 130, 3: 120, 4: 110}.get(g, 100)

    def trend_rate(self, t, c):
        for s in self.tw[t]["trend_slots"]:
            if s["commodity_id"] == c:
                return s["trend_rate"]
        return 0

    @staticmethod
    def trend_mult(r):
        if 21 <= r <= 100:
            return r + 100
        if 100 < r < 200:
            return 300 - r
        return 100

    def core(self, t, base, c, g, idx_override=None, trend=None):
        cat = self.com[c]["category_id"]
        idx = self.tw[t]["category_price_index"][cat] if idx_override is None else idx_override
        tm = self.trend_mult(self.trend_rate(t, c) if trend is None else trend)
        p1 = (idx * self.grade_rate(c, g) * base) & 0xFFFFFFFF
        s1 = p1 // 100
        p2 = (s1 * tm) & 0xFFFFFFFF
        v = p2 // 10000
        return max(1, min(999999, v))

    def buy_price(self, t, c, g, **kw):
        s = self.find_slot(t, c)
        base = self.tw[t]["specialty_slots"][s]["base_buy_price"] if s != NO_SLOT else self.com[c]["default_buy_price"]
        return self.core(t, base, c, g, **kw)

    def sell_by_area(self, t, c, g, **kw):
        sa = self.ts[t]["sea_area_id"]
        base = self.sea[sa]["base_sell_prices"][c] if sa < len(self.sea) else 0
        return self.core(t, base, c, g, **kw)

    def sell_price(self, t, c, g, **kw):
        for s in range(5):
            if self.slot_open(t, s) and self.ts[t]["specialty_slots"][s]["commodity_id"] == c and self.slot_grade(t, s) < NO_SLOT:
                return max(1, self.buy_price(t, c, g, **kw) >> 1)
        return max(1, self.sell_by_area(t, c, g, **kw))

    def category_avg_sell_g4(self, t, cat):
        tot = n = 0
        for c in range(105):
            if self.com[c]["category_id"] == cat and (self.com[c]["trade_flags"] & 1):
                tot += self.sell_by_area(t, c, 4)
                n += 1
        return tot // n if n else 0

    def category_avg_buy_g4(self, t, cat):
        tot = n = 0
        for c in range(105):
            if self.com[c]["category_id"] == cat and (self.com[c]["trade_flags"] & 1):
                tot += self.buy_price(t, c, 4)
                n += 1
        return tot // n if n else 0

    def push_step(self, qty, unit, avg):
        if avg == 0:
            return 0
        return max(1, min(13, ((unit * qty) & 0xFFFFFFFF) // avg))

    # ---------- 合約 ----------
    def contract_fee(self, t):
        return (self.tw[t]["economy_dev"] + self.tw[t]["military_dev"]) // 4

    def influence_per_share(self, t):
        return (self.tw[t]["economy_dev"] + self.tw[t]["military_dev"] + 1000) / 2000.0

    # ---------- 距離（官方自動航線圖，data/sail_routes.json；長度單位＝世界像素） ----------
    def dist_from(self, a):
        if a in self._dist:
            return self._dist[a]
        d = [math.inf] * 97
        d[a] = 0
        pq = [(0, a)]
        while pq:
            du, u = heapq.heappop(pq)
            if du > d[u]:
                continue
            for v, L, _ in self.adj[u]:
                if du + L < d[v]:
                    d[v] = du + L
                    heapq.heappush(pq, (d[v], v))
        self._dist[a] = d
        return d

    def dist(self, a, b):
        return self.dist_from(a)[b]

    def route_legs(self, a, b):
        """複製 SailRoutes.Path（Sailing/SailRoutes.cs:69-111）的分層搜尋，回傳航段數。"""
        if a == b:
            return 0
        INF = 1 << 60
        dist = [INF] * 97
        legs = [29] * 97
        dist[a] = 0
        legs[a] = 0
        byfrom = {i: [] for i in range(97)}
        for rt in self.routes:
            byfrom[rt["start_town_id"]].append(rt)
            if rt["end_town_id"] != rt["start_town_id"]:
                byfrom[rt["end_town_id"]].append(rt)
        for depth in range(28):
            changed = False
            for f in range(97):
                if legs[f] != depth:
                    continue
                for rt in byfrom[f]:
                    to = rt["end_town_id"] if rt["start_town_id"] == f else rt["start_town_id"]
                    cand = dist[f] + rt["length"]
                    if cand >= dist[to]:
                        continue
                    dist[to] = cand
                    legs[to] = depth + 1
                    changed = True
            if not changed:
                break
        return legs[b] if dist[b] < INF else None

    def name(self, t):
        return self.ts[t]["name"]

    def cname(self, c):
        return self.com[c]["name"]

    def specialties(self, t):
        out = []
        for s in range(5):
            if not self.slot_open(t, s):
                continue
            c = self.ts[t]["specialty_slots"][s]["commodity_id"]
            g = self.slot_grade(t, s)
            out.append(dict(slot=s, cid=c, grade=g, buy=self.buy_price(t, c, g),
                            full=self.full_supply(t, s), stock=self.tw[t]["specialty_slots"][s]["stock"],
                            cat=self.com[c]["category_id"], period=restock_period_months(self.com[c]["category_id"])))
        return out
