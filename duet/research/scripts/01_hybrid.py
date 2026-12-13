"""Hybrid estimate for the AX B route: autosail (pier route UI) between ports, manual hops to treasures / villages.
Proof and #21 legs are routed through the nearest port ('proxy port') so that the long part can be autosailed.
Manual legs: time-optimal Dijkstra with the flagship polar (01_route_time.run); autosail legs: 01_autosail_sim.
Usage: python3 -I 01_hybrid.py <statSum> <manual_polar_name> <autosail_fleet_name>
"""
import importlib.util, json, sys
import numpy as np


def load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    m = importlib.util.module_from_spec(spec); spec.loader.exec_module(m); return m


B = "/home/claude/ws/uw4-algo/duet/research/scripts/"
RD = load("rd", B + "01_route_dist.py")
RT = load("rt", B + "01_route_time.py")
AS = load("as_", B + "01_autosail_sim.py")

A, M = "A", "M"
HYB = [
    ("S1", [(54, 57, A), (57, 81, A), (81, 42, A), (42, 34, A), (34, 73, A), (73, "#21", M), ("#21", 73, M), (73, 65, A)]),
    ("S2", [(65, 61, A), (61, "v17", M), ("v17", 71, M), (71, 67, A), (67, "#154", M), ("#154", 67, M), (67, 2, A)]),
    ("S3", [(2, 0, A), (0, 2, A), (2, 0, A), (0, 10, A), (10, "#148", M), ("#148", 10, M), (10, 13, A)]),
    ("S4", [(13, 15, A), (15, 19, A), (19, 25, A), (25, 22, A), (22, 12, A), (12, 22, A), (22, 92, A), (92, "#149", M),
            ("#149", 92, M), (92, 29, A)]),
    ("S5", [(29, 75, A), (75, "#150", M), ("#150", 75, M), (75, 38, A), (38, 76, A), (76, "#151", M), ("#151", 76, M),
            (76, 80, A), (80, 47, A), (47, 50, A), (50, 84, A), (84, 47, A)]),
    ("S6", [(47, "v20", M), ("v20", 49, M), (49, "#152", M), ("#152", 49, M), (49, 59, A), (59, 56, A), (56, 59, A),
            (59, "v22", M), ("v22", 55, M), (55, 56, A), (56, "#153", M), ("#153", 56, M), (56, 54, A)]),
]


def main():
    stat = int(sys.argv[1]); pol = sys.argv[2]; fleet = AS.FLEETS[sys.argv[3]]
    # register manual keys with route_dist so run() computes them
    keys = []
    for _, legs in HYB:
        for a, b, m in legs:
            if m == M:
                for k in (a, b):
                    if k not in keys:
                        keys.append(k)
    RT.RD.SEGMENTS = [("hyb", keys, None)]
    RT.RD.EXTRA = []
    manual = RT.run(pol, "sp")
    # shortest px for manual legs
    s, d, L, _ = RD.build_edges(True)
    from scipy.sparse import csr_matrix
    from scipy.sparse.csgraph import dijkstra
    G = csr_matrix((L, (s, d)), shape=(RD.W * RD.H, RD.W * RD.H))
    sn = {k: RD.snap(*RD.pt(k)) for k in keys}
    idx = [sn[k][1] * RD.W + sn[k][0] for k in keys]
    dd = dijkstra(G, directed=True, indices=idx)
    px = {f"{a}>{b}": float(dd[i, idx[j]]) for i, a in enumerate(keys) for j, b in enumerate(keys)}
    tot = {0: 0.0, 1: 0.0, "best": 0.0, "px": 0.0, "auto_days0": 0.0, "man_days0": 0.0}
    for seg, legs in HYB:
        s0 = s1 = sb = p = 0.0
        for a, b, m in legs:
            if m == A:
                r0 = AS.sim_leg(a, b, stat, fleet, 0); r1 = AS.sim_leg(a, b, stat, fleet, 1)
                d0, d1, pp = r0["days"], r1["days"], r0["geo"]
                tot["auto_days0"] += d0
            else:
                k = f"{a}>{b}"
                d0, d1, pp = manual[0][k] / 48, manual[1][k] / 48, px[k]
                tot["man_days0"] += d0
            s0 += d0; s1 += d1; sb += min(d0, d1); p += pp
            print(f"  {seg} {m} {str(a):>5s}->{str(b):5s} {pp:7.0f} px  H1 {d0:6.1f}  H2 {d1:6.1f}")
        print(f"{seg}: px {p:.0f} H1 {s0:.1f} H2 {s1:.1f} best {sb:.1f}")
        tot[0] += s0; tot[1] += s1; tot["best"] += sb; tot["px"] += p
    print(f"TOTAL hybrid stat {stat} manual {pol}: px travelled {tot['px']:.0f} days H1 {tot[0]:.1f} H2 {tot[1]:.1f} "
          f"best-season {tot['best']:.1f}; autosail days(H1) {tot['auto_days0']:.1f} manual days(H1) {tot['man_days0']:.1f}; "
          f"AX-ruler px/day (186,833 / H1 days) {186833 / tot[0]:.0f}")


if __name__ == "__main__":
    main()
