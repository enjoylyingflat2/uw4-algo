"""Autosail (pier route UI) simulation for port-to-port legs (static, read-only).

Replicates: SailRoutes.Path (Sailing/SailRoutes.cs, layered shortest by route.length, max 28 legs),
SailingRules.AutoNode / AutoSailTick (Sailing/SailingRules.AutoSail.cs:78-242; one tick per world tick,
OceanFlow.cs:577-583), AutoSailBudget (AutoSail.cs:92-155). Heading uses atan2 approximation of Atan256.
Assumes every port on the path is passable for the player (share > 0, AutoSail.cs:46-54) -- in reality
this is a hard precondition. Intermediate ports: continue without stopping (OceanFlow.cs:624-635).
Usage: python3 -I 01_autosail_sim.py <statSum> [fleet=arab_auto|arab_manual|junk_start]
"""
import importlib.util, json, math, sys

spec = importlib.util.spec_from_file_location("s", "/home/claude/ws/uw4-algo/duet/research/scripts/01_uw4sail.py")
S = importlib.util.module_from_spec(spec); spec.loader.exec_module(S)
D = "/home/claude/ws/uw4-game/data"
R = json.load(open(f"{D}/sail_routes.json"))
pts = {p["id"]: (p["x"], p["y"]) for p in R["waypoints"]}
routes = []
for r in sorted(R["routes"], key=lambda r: r["id"]):
    wps = [pts[w["point_id"]] for w in sorted(r["waypoints"], key=lambda w: w["slot"])]
    routes.append(dict(id=r["id"], length=r["length"], a=r["start_town_id"], b=r["end_town_id"], wps=wps))
towns = {t["id"]: t for t in json.load(open(f"{D}/town_statics.json"))}
from_town = {i: [] for i in range(97)}
for r in routes:
    from_town[r["a"]].append(r)
    if r["b"] != r["a"]:
        from_town[r["b"]].append(r)


def path(fr, to, passable=lambda t: True):
    INF = 1 << 60
    dist = [INF] * 97; dist[fr] = 0
    legs = [29] * 97; legs[fr] = 0
    parent = [None] * 97
    for depth in range(28):
        changed = False
        for f in range(97):
            if legs[f] != depth or not passable(f):
                continue
            for r in from_town[f]:
                t = r["b"] if r["a"] == f else r["a"]
                if not passable(t):
                    continue
                c = dist[f] + r["length"]
                if c >= dist[t]:
                    continue
                dist[t] = c; legs[t] = depth + 1; parent[t] = r; changed = True
        if not changed:
            break
    if parent[to] is None:
        return None
    out = []
    t = to
    for _ in range(legs[to]):
        r = parent[t]; out.append(r); t = r["b"] if r["a"] == t else r["a"]
    return out[::-1]


def entry(t):
    return towns[t]["sea_entry_x"], towns[t]["sea_entry_y"]


def nodes(route, fr):
    rev = route["a"] != route["b"] and fr == route["b"]
    wps = route["wps"][::-1] if rev else route["wps"]
    end = route["a"] if rev else route["b"]
    return [entry(fr)] + list(wps) + [entry(end)], end


def heading(x0, y0, x1, y1):
    dx = x1 - x0
    if dx < -20000: dx += 40000
    if dx > 20000: dx -= 40000
    dy = y1 - y0
    return int(round(math.atan2(dx, -dy) / (2 * math.pi) * 256)) & 255


FLEETS = {
    "arab_auto": [(25, (15, 15, 7), 1, [])],        # best rig for autosail (01_autosail_table.py)
    "arab_manual": [(25, (13, 13, 13), 1, [])],     # best rig for manual sailing
    "junk_start": [(28, (3, 1, 0), 0, []), (28, (3, 1, 0), 0, [])],  # saves/newgame_3.json
}


def sim_leg(fr, to, stat_sum, fleet, layer):
    p = path(fr, to)
    if p is None:
        return None
    ticks = 0; geo = 0.0; head_ticks = 0
    cur = fr
    for r in p:
        nd, end = nodes(r, cur)
        x, y = nd[0]
        idx = 1
        while True:
            tx, ty = nd[idx]
            hd = heading(x, y, tx, ty)
            x0w = x
            wa, ws, _, _ = S.conditions_at(int(x), int(y), layer)
            b = S.autosail_budget(fleet, stat_sum, wa - hd)
            if ((wa - hd) & 255) in range(96, 161):
                head_ticks += 1
            ticks += 1
            # advance along polyline by b px (ignores the original's local_pos quirk)
            rem = b
            while rem > 0:
                tx, ty = nd[idx]
                seg = math.hypot(tx - x, ty - y)
                if rem < seg:
                    x += (tx - x) * rem / seg; y += (ty - y) * rem / seg; geo += rem; rem = 0
                else:
                    geo += seg; rem -= seg; x, y = tx, ty; idx += 1
                    if idx >= len(nd):
                        break
            if idx >= len(nd):
                break
        cur = end
    return dict(ticks=ticks, days=ticks / 48, geo=geo, legs=len(p), head=head_ticks / max(ticks, 1),
                via=[cur for cur in [fr] + [None]] and route_towns(p, fr))


def route_towns(p, fr):
    out = [fr]; cur = fr
    for r in p:
        cur = r["b"] if r["a"] == cur else r["a"]; out.append(cur)
    return out


PORT_LEGS = [(54, 57), (57, 81), (81, 42), (42, 34), (34, 73), (73, 65), (65, 61), (61, 67), (2, 0), (0, 2), (0, 10),
             (10, 13), (13, 15), (15, 19), (19, 25), (25, 22), (22, 12), (12, 22), (22, 92), (92, 29), (29, 75), (75, 38),
             (38, 39), (39, 80), (80, 47), (47, 50), (50, 84), (84, 47), (49, 59), (59, 56), (56, 59), (55, 56), (56, 54)]

if __name__ == "__main__":
    stat = int(sys.argv[1]) if len(sys.argv) > 1 else 1000
    fname = sys.argv[2] if len(sys.argv) > 2 else "arab_auto"
    fleet = FLEETS[fname]
    dist = json.load(open("/home/claude/ws/uw4-algo/duet/research/scripts/01_route_dist_out.json"))["nocut"]
    print(f"statSum {stat} fleet {fname}")
    for a, b in PORT_LEGS:
        r0 = sim_leg(a, b, stat, fleet, 0); r1 = sim_leg(a, b, stat, fleet, 1)
        sd = dist.get(f"{a}>{b}")
        sds = f"{sd:7.0f}" if sd else "      -"
        print(f"{a:2d}->{b:2d} route {r0['geo']:7.0f} px (shortest {sds}) via {r0['via']}  H1 {r0['days']:5.1f} d (head {r0['head']:.0%})  H2 {r1['days']:5.1f} d (head {r1['head']:.0%})  px/day {r0['geo']/r0['days']:.0f}")
