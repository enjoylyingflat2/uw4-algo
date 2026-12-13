"""AX 候選路線「順路跑商」能賺多少（第 0 天物價、不計物價隨時間變化，只算一次走過）。

假設：
  - 路線取 AX §一表的港序（村、寶物點、喀勞、關島、科爾夫不能交易，略過）。
  - 每個要交易的港多 1 天結算（SettlementRules.cs:285），航程本來就要走，所以不另計航行日。
  - 來源港持股情境：S=0（只能試買，每槽每補貨週期 1 件，TradeCartRules.cs:133-137）、S=20/40/100（假設已簽約或投資到這麼多，
    合約費另列，合約同時給勢力值，見 PalaceRules.cs:39-43、TownShareRules.cs:453-458）。
  - 貨可以留到後面 1～3 港再賣（look-ahead），同一件不重複計；不計艙位在多段之間被佔用的衝突（上界）。
用法：python3 onroute.py
"""
import os
from uw4money import World

W = World()
ROUTE = [54, 57, 81, 42, 34, 29, 29, 65, 61, 71, 2, 0, 2, 0, 13, 15, 19, 25, 22, 12, 22, 29, 38, 80, 47, 50, 84, 47, 49,
         59, 56, 59, 55, 54]
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "out")


def leg_profit(i, H, S, look=1):
    a = ROUTE[i]
    cand = []
    for sp in W.specialties(a):
        best = 0
        bt = None
        for j in range(i + 1, min(len(ROUTE), i + 1 + look)):
            b = ROUTE[j]
            if b == a:
                continue
            m = W.sell_price(b, sp["cid"], sp["grade"]) - sp["buy"]
            if m > best:
                best, bt = m, b
        if best <= 0:
            continue
        q = W.quota(a, sp["slot"]) if S is None else W.quota_full_period(a, sp["slot"], max(S, W.share(a)))
        cand.append((best, q, sp, bt))
    cand.sort(key=lambda x: -x[0])
    left, g, det, cost = H, 0, [], 0
    for m, q, sp, bt in cand:
        n = min(left, q)
        if n <= 0:
            continue
        g += n * m
        cost += n * sp["buy"]
        left -= n
        det.append(f"{W.cname(sp['cid'])}x{n}->{W.name(bt)}(+{m})")
        if left == 0:
            break
    return g, cost, det


if __name__ == "__main__":
    rows = []
    print("港序：", " → ".join(W.name(t) for t in ROUTE))
    for S in (None, 20, 40, 100):
        for H in (6, 15, 25):
            for look in (1, 3):
                tot = 0
                trade_days = 0
                fees = 0
                maxcap = 0
                for i in range(len(ROUTE) - 1):
                    g, cost, det = leg_profit(i, H, S, look)
                    if g > 0:
                        tot += g
                        trade_days += 1
                        maxcap = max(maxcap, cost)
                if S:
                    seen = set()
                    for t in ROUTE:
                        if t in seen:
                            continue
                        seen.add(t)
                        add = max(0, min(S, W.free_share_room(t) + W.share(t)) - W.share(t))
                        fees += add * W.contract_fee(t)
                rows.append((S, H, look, tot, trade_days, fees, maxcap))
                print(f"持股{S if S is not None else '開局'} 艙{H} 看{look}港：順路毛利 {tot:,}，交易港 {trade_days} 個（約 +{trade_days} 日結算），"
                      f"把途經港持股補到 {S} 的合約費約 {fees:,}，單港最大貨款 {maxcap:,}")
    os.makedirs(OUT, exist_ok=True)
    with open(os.path.join(OUT, "onroute.tsv"), "w", encoding="utf-8") as f:
        f.write("share\tholds\tlookahead\tgross\ttrade_days\tcontract_fees\tmax_cargo_cost\n")
        for r in rows:
            f.write("\t".join(map(str, r)) + "\n")
    print("\n逐段明細（持股 20、15 艙、看 3 港）：")
    for i in range(len(ROUTE) - 1):
        g, cost, det = leg_profit(i, 15, 20, 3)
        print(f"{W.name(ROUTE[i])}: +{g:,} 貨款 {cost:,} | {'; '.join(det)}")
