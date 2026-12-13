"""兩港來回跑商的靜態試算（第 0 天世界，主角 3 李華梅）。

輸出：
  out/day0_units.tsv      每個開放特產：品質、買價、每月供給、補貨週期、目前個人配額、最佳 5 個賣港與單件毛利
  out/loops_day0.tsv      兩港來回（去程 s 的特產賣 t、回程 t 的特產賣 s）以 H 艙、持股情境計的每趟毛利與日利
  out/hz_start.tsv        從杭州出發、只用開局持股（杭州 20、泉州 30）的可行環線
用法：python3 trade_loops.py [速度px/日=230]
"""
import os
import sys
from uw4money import World

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "out")
os.makedirs(OUT, exist_ok=True)
SPEED = float(sys.argv[1]) if len(sys.argv) > 1 else 230.0

W = World()
TOWNS = [t for t in range(97) if W.active(t) and W.has_exchange(t)]


def best_units(src, dst, holds, share_src=None, period_days=None):
    """src 開放特產賣到 dst，依單件毛利排序，受配額與艙數限制，挑最好的 holds 件。
    share_src=None 用目前持股；數字＝假設持股。回傳 (毛利, 件數, 明細)。"""
    cand = []
    for sp in W.specialties(src):
        sell = W.sell_price(dst, sp["cid"], sp["grade"])
        m = sell - sp["buy"]
        if m <= 0:
            continue
        q = W.quota(src, sp["slot"], share_src) if share_src is None else W.quota_full_period(src, sp["slot"], share_src)
        cand.append((m, q, sp, sell))
    cand.sort(key=lambda x: -x[0])
    left = holds
    gain = 0
    det = []
    for m, q, sp, sell in cand:
        n = min(left, q)
        if n <= 0:
            continue
        gain += n * m
        left -= n
        det.append(f"{W.cname(sp['cid'])}g{sp['grade']}x{n}({sp['buy']}->{sell})")
        if left == 0:
            break
    return gain, holds - left, ";".join(det)


def day0_units():
    rows = []
    for s in TOWNS:
        for sp in W.specialties(s):
            best = []
            for t in TOWNS:
                if t == s:
                    continue
                sell = W.sell_price(t, sp["cid"], sp["grade"])
                best.append((sell - sp["buy"], t, sell))
            best.sort(key=lambda x: -x[0])
            near = [b for b in best if W.dist(s, b[1]) <= 3000]
            rows.append([s, W.name(s), W.share(s), W.cname(sp["cid"]), sp["cid"], sp["cat"], sp["grade"], sp["buy"], sp["full"],
                         sp["stock"], sp["period"], W.quota(s, sp["slot"]),
                         " ".join(f"{W.name(t)}:{m}({int(W.dist(s, t))}px)" for m, t, _ in best[:5]),
                         " ".join(f"{W.name(t)}:{m}({int(W.dist(s, t))}px)" for m, t, _ in near[:3])])
    with open(os.path.join(OUT, "day0_units.tsv"), "w", encoding="utf-8") as f:
        f.write("town\tname\tmyshare\tgoods\tcid\tcat\tgrade\tbuy\tfull_supply\tstock\trestock_months\tquota_now\tbest5_any\tbest3_within3000px\n")
        for r in rows:
            f.write("\t".join(map(str, r)) + "\n")
    return rows


def loops(holds_list=(6, 10, 15, 25), shares=(20, 50, 100), maxdist=6000):
    out = []
    for i, s in enumerate(TOWNS):
        ds = W.dist_from(s)
        for t in TOWNS:
            if t == s or ds[t] > maxdist:
                continue
            days = 2 * ds[t] / SPEED + 2  # 兩次結算各過 1 天（SettlementRules.cs:285）
            for sh in shares:
                for H in holds_list:
                    g1, n1, d1 = best_units(s, t, H, sh)
                    g2, n2, d2 = best_units(t, s, H, sh)
                    tot = g1 + g2
                    if tot <= 0:
                        continue
                    out.append((tot / days, s, t, sh, H, int(ds[t]), round(days, 1), tot, g1, n1, d1, g2, n2, d2))
    out.sort(key=lambda x: -x[0])
    with open(os.path.join(OUT, "loops_day0.tsv"), "w", encoding="utf-8") as f:
        f.write("gold_per_day\tsrc\tdst\tshare_both\tholds\tpx_oneway\tdays_round\tgross_round\tgain_out\tn_out\tout_detail\tgain_back\tn_back\tback_detail\n")
        for r in out:
            f.write("\t".join([f"{r[0]:.0f}", f"{W.name(r[1])}({r[1]})", f"{W.name(r[2])}({r[2]})"] + [str(x) for x in r[3:]]) + "\n")
    return out


def hz_start():
    """只用開局持股：杭州 20、泉州 30，其餘港 0（每槽每週期只能試買 1 件）。"""
    rows = []
    for s in TOWNS:
        for t in TOWNS:
            if s == t:
                continue
            if 54 not in (s, t) and 55 not in (s, t):
                continue
            for H in (6,):
                g1, n1, d1 = best_units(s, t, H)
                g2, n2, d2 = best_units(t, s, H)
                days = 2 * W.dist(s, t) / SPEED + 2
                rows.append(((g1 + g2) / days, s, t, int(W.dist(s, t)), round(days, 1), g1 + g2, d1, d2))
    rows.sort(key=lambda x: -x[0])
    with open(os.path.join(OUT, "hz_start.tsv"), "w", encoding="utf-8") as f:
        f.write("gold_per_day\tA\tB\tpx_oneway\tdays_round\tgross_round\tA->B\tB->A\n")
        for r in rows[:60]:
            f.write("\t".join([f"{r[0]:.0f}", f"{W.name(r[1])}({r[1]})", f"{W.name(r[2])}({r[2]})"] + [str(x) for x in r[3:]]) + "\n")
    return rows


if __name__ == "__main__":
    day0_units()
    L = loops()
    H = hz_start()
    print(f"speed={SPEED}")
    print("== 開局持股、6 艙、杭州/泉州相關來回，前 12 ==")
    for r in H[:12]:
        print(f"{r[0]:7.0f}/日 {W.name(r[1])}<->{W.name(r[2])} {r[3]}px {r[4]}日 毛利{r[5]} | {r[6]} | {r[7]}")
    for sh in (20, 50, 100):
        for Hh in (6, 10, 15, 25):
            sel = [r for r in L if r[3] == sh and r[4] == Hh][:5]
            print(f"== 兩港持股 {sh}% / {Hh} 艙，前 5 ==")
            for r in sel:
                print(f"{r[0]:7.0f}/日 {W.name(r[1])}<->{W.name(r[2])} {r[5]}px {r[6]}日 毛利{r[7]} | {r[10]} | {r[13]}")
