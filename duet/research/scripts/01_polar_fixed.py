"""Polars for a fixed list of (type, rig, eq) at wind speeds 6..13 (= base 0..6 + 6, + gust 1).
Saves sp[ws][rel] (best legal manual sail angle) and tacking VMG hull[ws][course_rel]; prints means."""
import importlib.util, json, math
spec = importlib.util.spec_from_file_location("s", "/home/claude/ws/uw4-algo/duet/research/scripts/01_uw4sail.py")
S = importlib.util.module_from_spec(spec); spec.loader.exec_module(S)
spec2 = importlib.util.spec_from_file_location("p", "/home/claude/ws/uw4-algo/duet/research/scripts/01_polar.py")
P = importlib.util.module_from_spec(spec2); spec2.loader.exec_module(P)

CANDS = {
    "junk_start":   (28, (3, 1, 0), 0),     # Huamei W fleet ship 0 and 8, saves/newgame_3.json
    "junk_best":    (28, (13, 13, 0), 1),
    "arab25_best":  (25, (13, 13, 13), 1),
    "arab25_def":   (25, (1, 1, 1), 0),
    "ns7_best":     (7, (13, 13, 13), 1),
    "dhow3_best":   (3, (13, 13, 0), 1),
    "esc14_best":   (14, (13, 13, 13), 1),
    "large4_best":  (4, (13, 13, 13), 3),
    "arab26_best":  (26, (13, 13, 13), 3),
    "small1_best":  (1, (13, 13, 0), 0),
    "ljunk29_best": (29, (13, 13, 13), 3),
}
out = {}
for name, (t, sc, eq) in CANDS.items():
    out[name] = {"type": t, "rig": sc, "eq": eq, "ws": {}}
    for ws in range(6, 14):
        sp = P.polar(t, sc, eq, ws)
        vm = P.hull_vmg(sp)
        out[name]["ws"][ws] = {"sp": sp, "vmg": vm}
        if ws in (9, 10, 12):
            print(f"{name:13s} ws{ws:2d} mean {sum(sp)/256:6.0f} ({sum(sp)/256*.375:4.0f} px/d) max {max(sp)*.375:4.0f} px/d  VMG mean {sum(vm)/256*.375:4.0f} px/d min {min(vm)*.375:4.0f}", flush=True)
json.dump(out, open("/home/claude/ws/uw4-algo/duet/research/scripts/01_polar_fixed.json", "w"))
