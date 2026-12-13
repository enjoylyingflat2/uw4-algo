#!/usr/bin/env python3
"""Static sea-path distances on world_cellclass.bin (2500x1250 cells, 16 px/cell, 0 sea, 1 coast, 2 land).
8-direction Dijkstra (16 / 16*sqrt2 px), x wraps, y does not. Ignores wind, turning, port radius.
Usage: python3 -I sea_distances.py DATA_DIR
Read-only; prints a table of point-to-point distances for the Huamei research doc."""
import sys, os, json, math
import numpy as np
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import dijkstra

D = sys.argv[1]
W, H, C = 2500, 1250, 16
cls = np.fromfile(os.path.join(D, 'world_cellclass.bin'), dtype=np.uint8).reshape(H, W)
walk = cls <= 1
idx = -np.ones((H, W), dtype=np.int64)
ys, xs = np.nonzero(walk)
idx[ys, xs] = np.arange(len(ys))
rows, cols, wts = [], [], []
for dy, dx, w in [(0, 1, 16.0), (1, 0, 16.0), (1, 1, 16 * math.sqrt(2)), (1, -1, 16 * math.sqrt(2))]:
    y2 = ys + dy; x2 = (xs + dx) % W
    ok = y2 < H
    a = idx[ys[ok], xs[ok]]; b = idx[y2[ok], x2[ok]]
    m = b >= 0
    rows.append(a[m]); cols.append(b[m]); wts.append(np.full(m.sum(), w))
r = np.concatenate(rows); c = np.concatenate(cols); wv = np.concatenate(wts)
G = coo_matrix((np.concatenate([wv, wv]), (np.concatenate([r, c]), np.concatenate([c, r]))), shape=(len(ys), len(ys))).tocsr()

towns = {t['id']: t for t in json.load(open(os.path.join(D, 'town_statics.json')))}
vill = {v['id']: v for v in json.load(open(os.path.join(D, 'supply_villages.json')))['villages']}
def snap(px, py):
    cx, cy = int(px // C) % W, min(H - 1, int(py // C))
    best = None
    for rad in range(0, 60):
        for yy in range(max(0, cy - rad), min(H, cy + rad + 1)):
            for xx in range(cx - rad, cx + rad + 1):
                if walk[yy, xx % W]:
                    d = (yy - cy) ** 2 + (xx - cx) ** 2
                    if best is None or d < best[0]: best = (d, idx[yy, xx % W])
        if best: return best[1]
    raise ValueError((px, py))

P = {}
def T(i): P[f"T{i}{towns[i]['name']}"] = snap(towns[i]['sea_entry_x'], towns[i]['sea_entry_y'])
for i in [0, 2, 12, 13, 15, 19, 22, 25, 29, 34, 38, 42, 47, 49, 50, 54, 55, 56, 57, 59, 61, 64, 65, 69, 71, 84, 11]: T(i)
for v in [17, 20, 22]: P[f"V{v}{vill[v]['name']}"] = snap(vill[v]['x'], vill[v]['y'])
for k, (x, y) in {'#21萊姆': (20712, 9992), '#148北海證': (22552, 3512), '#149地中海證': (22248, 6536), '#150非洲證': (24424, 10872),
                 '#151印度洋證': (25608, 8328), '#152東南亞證': (33736, 8456), '#153東亞證': (32328, 7784), '#154新大陸證': (10888, 8984)}.items():
    P[k] = snap(x, y)
names = list(P)
dist = dijkstra(G, directed=False, indices=[P[n] for n in names])
def d(a, b): return dist[names.index(a), P[b]]
pairs = [
 ('T22伊斯坦堡', 'T12休達'), ('T0倫敦', 'T2阿姆斯特丹'), ('T61哈瓦那', 'V17喀勞'), ('V17喀勞', 'T71卡恩內'), ('V17喀勞', 'T69伯南布哥'),
 ('T71卡恩內', '#154新大陸證'), ('T65委拉克路斯', 'T61哈瓦那'), ('V20關島', 'V17喀勞'), ('T54杭州', 'V17喀勞'), ('V17喀勞', 'T54杭州'),
 ('T61哈瓦那', '#154新大陸證'), ('V17喀勞', '#154新大陸證'),
 ('T29聖喬治', '#21萊姆'), ('T34索法拉', '#21萊姆'), ('#21萊姆', 'T0倫敦'), ('T0倫敦', 'T29聖喬治'), ('T0倫敦', 'T34索法拉'),
 ('T47麻六甲', 'V20關島'), ('V20關島', 'T47麻六甲'), ('T50雅加達', 'V20關島'), ('T59大阪', 'V22科爾夫'), ('T54杭州', 'V22科爾夫'),
 ('T38巴斯拉', 'T42卡利亥特'), ('T42卡利亥特', 'T47麻六甲'), ('T54杭州', 'T59大阪'), ('T54杭州', 'T56澳門'), ('T56澳門', 'T59大阪'),
 ('T22伊斯坦堡', 'T25亞力山卓'), ('T0倫敦', 'T61哈瓦那'), ('T29聖喬治', 'T61哈瓦那'), ('T69伯南布哥', '#154新大陸證'),
 ('T34索法拉', 'T29聖喬治'), ('T25亞力山卓', 'T29聖喬治'), ('T12休達', 'T29聖喬治'),
 ('T65委拉克路斯', 'V17喀勞'), ('#154新大陸證', 'T54杭州'), ('#154新大陸證', 'T0倫敦'), ('T47麻六甲', 'T55泉州'),
 ('T47麻六甲', 'T84泗水'), ('T50雅加達', 'T47麻六甲'), ('T84泗水', 'T50雅加達'), ('#154新大陸證', 'T61哈瓦那'),
]
for a, b in pairs:
    print(f"{a} -> {b}: {d(a,b):,.0f} px")
