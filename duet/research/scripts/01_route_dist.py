"""Shortest sea distances for the AX leg list (static, read-only).

Grid: data/world_cellclass.bin, 2500 x 1250 cells of 16 px; 0 sea, 1 coast, 2 land (Sailing/SailingRules.cs:571-600).
Passable = class != 2. 8 directions, straight 16 px, diagonal 16*sqrt(2). East-west wrap (WORLD 40000 px).
Two variants: 'free' (diagonals may cut land corners, as AX describes) and 'nocut' (diagonal needs both
orthogonal neighbours passable).
Points: towns = town_statics sea_entry (departure point, Sailing/SailingRules.AutoSail.cs:69-73);
villages = (x+16, y+16) (Rules/SupplyVillageRules.cs:72-77); treasures = W item pos (saves/newgame_3.json).
Each point snapped to the nearest passable cell centre. Legs rounded individually (AX convention).

Also optional time-weighted graphs (manual sailing, wind field by season) via --time <polar_name>.
"""
import json, math, sys, time
import numpy as np
from scipy.sparse import csr_matrix
from scipy.sparse.csgraph import dijkstra

D = "/home/claude/ws/uw4-game/data"
W, H = 2500, 1250
cell = np.fromfile(f"{D}/world_cellclass.bin", dtype=np.uint8).reshape(H, W)
passable = cell != 2

towns = {t["id"]: t for t in json.load(open(f"{D}/town_statics.json"))}
vill = {v["id"]: v for v in json.load(open(f"{D}/supply_villages.json"))["villages"]}
save = json.load(open("/home/claude/ws/uw4-game/saves/newgame_3.json"))
items = save["items"]


def pt(key):
    """key: int town id, 'v<id>' village, '#<id>' item."""
    if isinstance(key, int):
        t = towns[key]
        return t["sea_entry_x"], t["sea_entry_y"]
    if key.startswith("v"):
        v = vill[int(key[1:])]
        return v["x"] + 16, v["y"] + 16
    if key.startswith("#"):
        it = items[int(key[1:])]
        return it["pos_x"], it["pos_y"]
    raise KeyError(key)


def snap(x, y):
    tx, ty = x // 16, y // 16
    best = None
    for r in range(0, 40):
        for dy in range(-r, r + 1):
            for dx in range(-r, r + 1):
                if max(abs(dx), abs(dy)) != r:
                    continue
                cx, cy = (tx + dx) % W, ty + dy
                if 0 <= cy < H and passable[cy, cx]:
                    d = (cx * 16 + 8 - x) ** 2 + (cy * 16 + 8 - y) ** 2
                    if best is None or d < best[0]:
                        best = (d, cx, cy)
        if best is not None and r >= 1:
            return best[1], best[2], math.sqrt(best[0])
    raise RuntimeError("no passable cell near", x, y)


DIRS = [(0, -1, 0), (1, -1, 32), (1, 0, 64), (1, 1, 96), (0, 1, 128), (-1, 1, 160), (-1, 0, 192), (-1, -1, 224)]  # dx,dy,heading(0=N,64=E)


def build_edges(nocut):
    ys, xs = np.nonzero(passable)
    src_all, dst_all, len_all, dir_all = [], [], [], []
    for dx, dy, hd in DIRS:
        nx = (xs + dx) % W
        ny = ys + dy
        ok = (ny >= 0) & (ny < H)
        sx, sy, nx, ny = xs[ok], ys[ok], nx[ok], ny[ok]
        ok2 = passable[ny, nx]
        if nocut and dx != 0 and dy != 0:
            ok2 &= passable[sy, (sx + dx) % W] & passable[ny, sx]
        sx, sy, nx, ny = sx[ok2], sy[ok2], nx[ok2], ny[ok2]
        src_all.append(sy * W + sx)
        dst_all.append(ny * W + nx)
        L = 16.0 * (math.sqrt(2) if dx and dy else 1.0)
        len_all.append(np.full(len(sx), L))
        dir_all.append(np.full(len(sx), hd, dtype=np.int16))
    return (np.concatenate(src_all), np.concatenate(dst_all), np.concatenate(len_all), np.concatenate(dir_all))


# AX leg list (AX_華梅白紙方向.md, 一、表)
SEGMENTS = [
    ("S1 B: 54→57→81→42→34→#21→65", [54, 57, 81, 42, 34, "#21", 65], 34880),
    ("S1 A: 54→57→81→42→34→29→#21→29→65", [54, 57, 81, 42, 34, 29, "#21", 29, 65], 36907),
    ("S2: 65→61→喀勞→71→#154→2", [65, 61, "v17", 71, "#154", 2], 51765),
    ("S3: 2→0→2→0→#148→13", [2, 0, 2, 0, "#148", 13], 10869),
    ("S4: 13→15→19→25→22→12→22→#149→29", [13, 15, 19, 25, 22, 12, 22, "#149", 29], 25967),
    ("S5: 29→#150→38→#151→80→47→50→84→47", [29, "#150", 38, "#151", 80, 47, 50, 84, 47], 29234),
    ("S6: 47→關島→49→#152→59→56→59→科爾夫→55→#153→54", [47, "v20", 49, "#152", 59, 56, 59, "v22", 55, "#153", 54], 33238),
]
EXTRA = [("Ceuta 22→12", [22, 12], None), ("Ceuta via 22→19→17→12", [22, 19, 17, 12], 4262)]


def main():
    mode = sys.argv[1] if len(sys.argv) > 1 else "dist"
    keys = []
    for _, seq, _ in SEGMENTS + EXTRA:
        for k in seq:
            if k not in keys:
                keys.append(k)
    snaps = {k: snap(*pt(k)) for k in keys}
    res = {"snaps": {str(k): [int(snaps[k][0]), int(snaps[k][1]), round(snaps[k][2], 1), list(pt(k))] for k in keys}}
    t0 = time.time()
    for nocut in (False, True):
        s, d, L, _ = build_edges(nocut)
        G = csr_matrix((L, (s, d)), shape=(W * H, W * H))
        idx = [snaps[k][1] * W + snaps[k][0] for k in keys]
        dist = dijkstra(G, directed=True, indices=idx)
        tag = "nocut" if nocut else "free"
        legs = {}
        for i, a in enumerate(keys):
            for j, b in enumerate(keys):
                legs[f"{a}>{b}"] = float(dist[i, idx[j]])
        res[tag] = legs
        print(tag, "done", round(time.time() - t0, 1), "s", flush=True)
    json.dump(res, open("/home/claude/ws/uw4-algo/duet/research/scripts/01_route_dist_out.json", "w"), ensure_ascii=False)
    for name, seq, ax in SEGMENTS + EXTRA:
        for tag in ("free", "nocut"):
            parts = [round(res[tag][f"{a}>{b}"]) for a, b in zip(seq, seq[1:])]
            print(f"{tag:5s} {name}: {sum(parts)} (AX {ax}) legs {parts}")


if __name__ == "__main__":
    main()
