"""Polar of legal rigs (remodel deck legal, legal sail angles only) per ship type.
Outputs best rig per type at several wind speeds: mean best-manual speed over 64 relative winds,
mean VMG along course with tacking (convex hull of polar), min/max. Units: fine px/tick and px/day."""
import importlib.util, math, json, sys
spec = importlib.util.spec_from_file_location("s", "/home/claude/ws/uw4-algo/duet/research/scripts/01_uw4sail.py")
S = importlib.util.module_from_spec(spec); spec.loader.exec_module(S)

def polar(t, sc, eq, ws):
    # heading fixed 0, wind angle = rel (wind blowing-to direction relative to bow)
    sp = []
    for rel in range(256):
        wa = (-rel) & 255  # heading - wind = rel
        best, _ = S.best_manual_speed(t, list(sc), eq, 0, wa, ws)
        sp.append(best)
    return sp  # sp[r]: speed when (heading - windangle) & 255 == r

def hull_vmg(sp):
    """For each course offset c (course - wind), best velocity made good using one heading or a mix of two
    headings on either side of the course (tacking/gybing; lateral components cancel). numpy version."""
    import numpy as np
    r = np.arange(256) * 2 * np.pi / 256
    spv = np.asarray(sp, dtype=float)
    px, py = spv * np.sin(r), spv * np.cos(r)
    out = []
    for c in range(256):
        ang = c * 2 * np.pi / 256
        ux, uy = np.sin(ang), np.cos(ang)
        a = px * ux + py * uy
        la = -px * uy + py * ux
        best = max(0.0, float(a[np.abs(la) < 1e-9].max()) if (np.abs(la) < 1e-9).any() else 0.0)
        pm, nm = la > 1e-9, la < -1e-9
        if pm.any() and nm.any():
            a1, l1 = a[pm][:, None], la[pm][:, None]
            a2, l2 = a[nm][None, :], la[nm][None, :]
            w1 = -l2 / (l1 - l2)
            v = w1 * a1 + (1 - w1) * a2
            best = max(best, float(v.max()))
        out.append(best)
    return out

def summarize(t, ws_list=(9, 10, 12)):
    rigs = S.legal_rigs(t)
    res = {}
    for ws in ws_list:
        best = None
        for sc, eq in rigs:
            sp = polar(t, sc, eq, ws)
            m = sum(sp) / 256
            if best is None or m > best[0]:
                best = (m, sc, eq, sp)
        m, sc, eq, sp = best
        vm = hull_vmg(sp)
        res[ws] = dict(rig=list(sc), eq=eq, mean=m, min=min(sp), max=max(sp), vmg_mean=sum(vm) / 256, vmg_min=min(vm),
                       sp=sp, vmg=vm)
    return res

if __name__ == "__main__":
    types = [int(x) for x in sys.argv[1:]] or [28, 0, 1, 2, 3, 7, 5, 14, 25, 24, 4, 26, 29, 16, 18, 19, 22, 23]
    out = {}
    for t in types:
        r = summarize(t)
        out[t] = r
        for ws, v in r.items():
            print(f"type {t:2d} {S.SHIP_TYPES[t]['name']} ws{ws:2d} rig {v['rig']} eq{v['eq']} mean {v['mean']:.0f} ({v['mean']*48/128:.0f} px/d) "
                  f"min {v['min']} max {v['max']} ({v['max']*48/128:.0f} px/d) VMGmean {v['vmg_mean']:.0f} ({v['vmg_mean']*48/128:.0f} px/d) VMGmin {v['vmg_min']:.0f}", flush=True)
    json.dump({str(k): {str(ws): {kk: vv for kk, vv in v.items()} for ws, v in r.items()} for k, r in out.items()},
              open("/home/claude/ws/uw4-algo/duet/research/scripts/01_polar_out.json", "w"))
