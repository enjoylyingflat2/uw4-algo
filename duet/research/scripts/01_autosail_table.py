"""Autosail step budget (px/tick, x48 = px/day) for single-ship fleets with the best legal rig,
vs the crew stat sum (flagship cabins 0..2 stat 'agi+spi' + helmsman(room 4) agi+spi + surveyor(room 3) agi+int).
Formula: SailingRules.AutoSailBudget (Sailing/SailingRules.AutoSail.cs:92-155). Wind speed does NOT enter."""
import importlib.util
spec = importlib.util.spec_from_file_location("s", "/home/claude/ws/uw4-algo/duet/research/scripts/01_uw4sail.py")
S = importlib.util.module_from_spec(spec); spec.loader.exec_module(S)
STATS = [0, 114, 235, 400, 600, 800, 1000, 1250, 1500, 2000, 2500]
for t in (28, 25, 7, 3, 26, 4, 1, 0):
    best = {}
    for sc, eq in S.legal_rigs(t):
        f = [(t, sc, eq, [])]
        fw = sum(S.autosail_budget(f, 1000, 0) for _ in [0])
        hw = S.autosail_budget(f, 1000, 128)
        key = (fw * 3 + hw, fw, hw)
        if not best or key > best["key"]:
            best = {"key": key, "sc": sc, "eq": eq}
    sc, eq = best["sc"], best["eq"]
    f = [(t, sc, eq, [])]
    fp = S.sail_power(t, sc, eq)
    row_f = [S.autosail_budget(f, s, 0) * 48 for s in STATS]
    row_h = [S.autosail_budget(f, s, 128) * 48 for s in STATS]
    print(f"type {t:2d} {S.SHIP_TYPES[t]['name']} best-auto rig {list(sc)} eq{eq} sailpower(F,M,Mz,L)={fp}")
    print("   statSum     ", STATS)
    print("   px/day free ", row_f)
    print("   px/day head ", row_h)
# start fleet: two junks default rig, flagship weight 2
start = [(28, (3, 1, 0), 0, []), (28, (3, 1, 0), 0, [])]
print("Huamei W fleet (2x type 28 [3,1,0])", [S.autosail_budget(start, s, 0) * 48 for s in STATS], [S.autosail_budget(start, s, 128) * 48 for s in STATS])
ar = [(25, (13, 13, 13), 1, [])]
print("arab25 manual-best rig [13,13,13] eq1 autosail", [S.autosail_budget(ar, s, 0) * 48 for s in STATS], [S.autosail_budget(ar, s, 128) * 48 for s in STATS])
