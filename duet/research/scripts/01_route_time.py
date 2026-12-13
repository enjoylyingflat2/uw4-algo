"""Time-optimal manual sailing estimate for the AX legs, using the real wind field (static, read-only).

Edge time (ticks) = L_px * 128 / v, v = flagship speed (fine px / tick) for the edge heading in the
climate cell of the edge's start. v comes from 01_polar_fixed.json:
  - 'sp'  : best legal sail angle, heading = edge direction (grid itself can zig-zag at 45 deg)
  - 'vmg' : convex-hull velocity-made-good (ideal tacking between two headings) -> optimistic
Wind: ConditionsAt (Sailing/SailingRules.cs:190-203): angle = offset + table_dir*16, speed = table_spd + 6 + gust.
Assumptions: WindAngleOffset 10 (value set on every docking, SailingRules.cs:704), gust 0, currents ignored
(max current speed 7 fine/tick vs thrust ~600-1500; effect < 1%), no hazards/calm, no docking-radius saving,
coast-edge blocking ignored beyond the 'nocut' diagonal rule.
Usage: python3 -I 01_route_time.py <polar_name> [mode sp|vmg]
"""
import importlib.util, json, sys, time
import numpy as np
from scipy.sparse import csr_matrix
from scipy.sparse.csgraph import dijkstra

spec = importlib.util.spec_from_file_location("rd", "/home/claude/ws/uw4-algo/duet/research/scripts/01_route_dist.py")
RD = importlib.util.module_from_spec(spec); spec.loader.exec_module(RD)

D = RD.D
W, H = RD.W, RD.H
clim = np.fromfile(f"{D}/climate_zones.bin", dtype="<u2")[:2 * 25 * 50].reshape(2, 25, 50)
polars = json.load(open("/home/claude/ws/uw4-algo/duet/research/scripts/01_polar_fixed.json"))


def run(polar_name, mode, offset=10, gust=0, out_tag=None):
    P = polars[polar_name]["ws"]
    table = np.zeros((14, 256))
    for ws in range(6, 14):
        table[ws] = np.asarray(P[str(ws)][mode], dtype=float)
    keys = []
    for _, seq, _ in RD.SEGMENTS + RD.EXTRA:
        for k in seq:
            if k not in keys:
                keys.append(k)
    snaps = {k: RD.snap(*RD.pt(k)) for k in keys}
    s, d, L, hd = RD.build_edges(nocut=True)
    sx, sy = s % W, s // W
    gx, gy = np.minimum(sx // 50, 49), np.minimum(sy // 50, 24)
    res = {}
    for layer in (0, 1):
        w = clim[layer][gy, gx].astype(np.int64)
        wa = (offset + ((w & 15) << 4)) & 255
        ws = np.minimum(((w >> 4) & 15) + 6 + gust, 13)
        rel = (hd.astype(np.int64) - wa) & 255
        v = table[ws, rel]
        v = np.maximum(v, 1.0)
        ticks = L * 128.0 / v
        G = csr_matrix((ticks, (s, d)), shape=(W * H, W * H))
        idx = [snaps[k][1] * W + snaps[k][0] for k in keys]
        dist = dijkstra(G, directed=True, indices=idx)
        res[layer] = {f"{a}>{b}": float(dist[i, idx[j]]) for i, a in enumerate(keys) for j, b in enumerate(keys)}
    return res


if __name__ == "__main__":
    name = sys.argv[1]
    mode = sys.argv[2] if len(sys.argv) > 2 else "sp"
    t0 = time.time()
    res = run(name, mode)
    dist = json.load(open("/home/claude/ws/uw4-algo/duet/research/scripts/01_route_dist_out.json"))["nocut"]
    out = {"polar": name, "mode": mode, "legs": {}}
    tot = {0: 0.0, 1: 0.0, "best": 0.0, "px": 0.0}
    for segname, seq, ax in RD.SEGMENTS + RD.EXTRA:
        rows = []
        for a, b in zip(seq, seq[1:]):
            k = f"{a}>{b}"
            d0, d1 = res[0][k] / 48, res[1][k] / 48
            rows.append((k, round(dist[k]), round(d0, 2), round(d1, 2)))
            out["legs"][k] = {"px": dist[k], "days_h1": d0, "days_h2": d1}
        s0 = sum(r[2] for r in rows); s1 = sum(r[3] for r in rows); sb = sum(min(r[2], r[3]) for r in rows)
        px = sum(r[1] for r in rows)
        print(f"{name}/{mode} {segname}: px {px}  days H1 {s0:.1f}  H2 {s1:.1f}  best-season-per-leg {sb:.1f}  px/day(H1) {px/s0:.0f}")
        for r in rows:
            print(f"    {r[0]:14s} {r[1]:6d} px  H1 {r[2]:6.2f} d  H2 {r[3]:6.2f} d")
        if not segname.startswith("Ceuta") and "S1 A" not in segname:
            tot[0] += s0; tot[1] += s1; tot["best"] += sb; tot["px"] += px
    print(f"TOTAL B-route {name}/{mode}: px {tot['px']:.0f} days H1 {tot[0]:.1f} H2 {tot[1]:.1f} best {tot['best']:.1f}  "
          f"px/day H1 {tot['px']/tot[0]:.0f} H2 {tot['px']/tot[1]:.0f}  ({time.time()-t0:.0f}s)")
    out["total"] = tot
    json.dump(out, open(f"/home/claude/ws/uw4-algo/duet/research/scripts/01_route_time_{name}_{mode}.json", "w"), ensure_ascii=False)
