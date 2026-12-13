"""UW4 sailing model: integer replica of the Core speed formulas (read-only research).

Replicates (file:line in /home/claude/ws/uw4-game/src/Uw4.Core):
  - SailingRules.CalcShipRawSpeed        Sailing/SailingRules.cs:520-563   (manual, fine px / tick)
  - ShipRules.SailPower / RequiredCrew   Rules/ShipRules.cs:74-111
  - SailingRules.AutoSailBudget          Sailing/SailingRules.AutoSail.cs:92-155 (world px / tick)
  - SailingRules.LinkedSailAngle         Sailing/SailingRules.cs:410-416 (legal sail angles 0..63, 193..255)
  - SailingRules.ConditionsAt            Sailing/SailingRules.cs:190-203
Data: /home/claude/ws/uw4-game/data (sail_tables.json, climate_zones.bin, ocean_currents.bin, ship_types.json)
"""
import json
import os

DATA = "/home/claude/ws/uw4-game/data"
FINE = 128
TICKS_PER_DAY = 48

_sin = json.load(open(os.path.join(DATA, "sail_tables.json")))["sin_quarter"]
SHIP_TYPES = {r["id"]: r for r in json.load(open(os.path.join(DATA, "ship_types.json")))}
BUILD_SPECS = {r["id"]: r for r in json.load(open(os.path.join(DATA, "ship_build_specs.json")))["ship_build_specs"]}


def trunc_div(a, b):
    q = abs(a) // abs(b)
    return q if (a >= 0) == (b > 0) else -q


def isqrt(n):
    """OriginalMath.ISqrtScaled(n, 1): floor sqrt via Newton (Original/OriginalMath.cs:25-37)."""
    if n <= 1:
        return n
    x = n
    while True:
        y = (n // x + x) >> 1
        if y >= x:
            return x
        x = y


def Dir(a):
    a &= 255
    if a <= 64:
        return _sin[a]
    if a <= 128:
        return _sin[128 - a]
    if a <= 192:
        return -_sin[a - 128]
    return -_sin[256 - a]


def bit(eq, n):
    return ((eq & 32767) >> n) & 1


def sail_power(type_id, sail, eq):
    """ShipRules.SailPower (Rules/ShipRules.cs:100-111). Returns (Front, Main, Mizzen, Lateen)."""
    s = sail

    def Sq(p):
        return ((7 if (s[p] & 2) else 0) if (s[p] & 1) else 0) + (3 if (s[p] & 4) else 0)

    def Tri(p):
        return ((0 if (s[p] & 2) else 8) if (s[p] & 1) else 0) + (4 if (s[p] & 8) else 0)

    w = SHIP_TYPES[type_id]["hull_weight"] + bit(eq, 3) + bit(eq, 2) + 2 * bit(eq, 4) + 2 * bit(eq, 5)
    front = max(0, (Sq(1) + 2 * bit(eq, 0)) * 8 - w)
    main = max(0, (Sq(0) + Sq(2)) * 5 - w)
    mizzen = max(0, (3 * bit(eq, 1) + Tri(1)) * 8 - w)
    lateen = max(0, (Tri(0) + Tri(2)) * 6 - w)
    return front, main, mizzen, lateen


def required_crew(type_id, sail, eq, rooms):
    """ShipRules.RequiredCrew (Rules/ShipRules.cs:74-85)."""
    size = SHIP_TYPES[type_id]["crew_capacity_base"]
    sails = 0
    for p in range(3):
        v = sail[p]
        sails += (size if v & 1 else 0) + (1 if v & 8 else 0) + (2 if v & 4 else 0)
    return (size + 20 * rooms.count(8) + 40 * rooms.count(11) + 2 * bit(eq, 6) + 2 * bit(eq, 7)
            + sails + bit(eq, 0) + 4 * bit(eq, 1))


def raw_speed(type_id, sail, eq, heading, sail_angle, wind_angle, wind_speed, cur_dir=0, cur_speed=0,
              half_sail=False, fatigue=100, rooms=None, crew=None, eagle=False, devil=False):
    """SailingRules.CalcShipRawSpeed (Sailing/SailingRules.cs:520-563). fine px / tick."""
    front, main, mizzen, lateen = sail_power(type_id, sail, eq)
    edi = main + front
    ebp = lateen + mizzen
    abs_diff = abs(heading - wind_angle)  # NB: plain int difference, no wrap (as in Core)
    if abs_diff < 32:
        edi = main * abs_diff // 32 + front
        ebp = lateen * abs_diff // 32 + mizzen
    d1 = Dir((sail_angle + 64) & 255)
    d2 = Dir((sail_angle + heading - wind_angle + 64) & 255)
    if 42 < sail_angle < 214:
        thrust_raw = trunc_div(d1 * d2 * ebp * wind_speed, 131072)
    else:
        thrust_raw = trunc_div((d1 * edi + (ebp << 7)) * d2 * wind_speed, 131072)
    thrust = 96 if thrust_raw <= 0 else thrust_raw + ebp + 192
    if half_sail:
        thrust //= 2
    term = trunc_div(Dir((cur_dir - heading + 64) & 255) * cur_speed * thrust, 256)
    sq = thrust * thrust + cur_speed * cur_speed + term
    speed = isqrt(max(0, min(sq, 0xFFFFFFFF)))
    rooms = rooms if rooms is not None else []
    if fatigue < 50:
        rowing = rooms.count(11)
        if rowing > 0:
            speed += trunc_div(10 * rowing, SHIP_TYPES[type_id]["rowing_size"])
    req = required_crew(type_id, sail, eq, rooms)
    c = req if crew is None else crew
    if req > 0 and c < req:
        speed = trunc_div(speed * (req + c), 2 * req)
    if eagle:
        speed += trunc_div(speed, 10)
    if devil:
        speed = trunc_div(speed * 4, 5)
    return speed


LEGAL_SAIL_ANGLES = list(range(0, 64)) + list(range(193, 256))


def best_manual_speed(type_id, sail, eq, heading, wind_angle, wind_speed, **kw):
    best, best_a = -1, 0
    for a in LEGAL_SAIL_ANGLES:
        v = raw_speed(type_id, sail, eq, heading, a, wind_angle, wind_speed, **kw)
        if v > best:
            best, best_a = v, a
    return best, best_a


def auto_trim_angle(heading, wind_angle):
    """SailingRules.AutoTrimSail (Sailing/SailingRules.cs:488-492)."""
    d = (wind_angle - heading) & 255
    if d >= 128:
        d -= 256
    return trunc_div(d, 2) & 255


def legal_rigs(type_id):
    """All rigs reachable in the remodel deck (Rules/RemodelSession.cs:96-165):
    per existing mast: square/lateen (bit1), topsail (bit2), jib (bit3);
    bow sail eq bit0 only size>=1, stern sail eq bit1 only size==2."""
    base = SHIP_TYPES[type_id]["sail_config"]
    size = SHIP_TYPES[type_id]["size_class_code"]
    masts = [p for p in range(3) if base[p] & 1]
    eq_opts = [0]
    if size >= 1:
        eq_opts.append(1)
    if size == 2:
        eq_opts += [2, 3]
    out = []
    for code in range(1 << (3 * len(masts))):
        sc = [base[p] & 1 for p in range(3)]
        for i, p in enumerate(masts):
            c = (code >> (3 * i)) & 7
            sc[p] |= (2 if c & 1 else 0) | (4 if c & 2 else 0) | (8 if c & 4 else 0)
        for eq in eq_opts:
            out.append((tuple(sc), eq))
    return out


def autosail_budget(fleet, stat_sum, wind_minus_heading, fatigue=100, crew_ratio=1.0):
    """SailingRules.AutoSailBudget (Sailing/SailingRules.AutoSail.cs:92-155). world px / tick.
    fleet: list of (type_id, sail, eq, rooms); flagship first (weight 2)."""
    front = main = mizzen = lateen = 0
    weights = 0
    for k, (t, s, e, r) in enumerate(fleet):
        w = 2 if k == 0 else 1
        f, m, mz, l = sail_power(t, s, e)
        front += f * w
        main += m * w
        mizzen += mz * w
        lateen += l * w
        weights += w
    sq = front // weights + main // weights
    la = lateen // weights + mizzen // weights
    d = wind_minus_heading & 255
    if 96 <= d <= 160:
        base = la // 24 + sq // 40
    else:
        base = la // 16 + sq // 8
    t0, s0, e0, r0 = fleet[0]
    masts = sum(1 for p in range(3) if s0[p] & 1)
    spd = (stat_sum * base // 400) // (masts + 2)
    if fatigue < 50:
        rowing_ships = sum(1 for (_, _, _, r) in fleet if 11 in r)
        spd += (3 * rowing_ships) // len(fleet)
    return max(4, spd)


# ---- climate ----
import struct

_clim = open(os.path.join(DATA, "climate_zones.bin"), "rb").read()
_cur = open(os.path.join(DATA, "ocean_currents.bin"), "rb").read()


def climate(layer, gx, gy):
    cell = gx + 50 * (gy + 25 * layer)
    return struct.unpack_from("<H", _clim, cell * 2)[0]


def current(gx, gy):
    return struct.unpack_from("<H", _cur, (gx + 50 * gy) * 2)[0]


def conditions_at(x, y, layer, wind_angle_offset=10, gust=0):
    """SailingRules.ConditionsAt (Sailing/SailingRules.cs:190-203), outside harbour/calm."""
    gx = min(max(x // 800, 0), 49)
    gy = min(max(y // 800, 0), 24)
    w = climate(layer, gx, gy)
    wa = (wind_angle_offset + ((w & 15) << 4)) & 255
    ws = gust + ((w >> 4) & 15) + 3 + 3
    c = current(gx, gy)
    return wa, ws, (c & 15) << 4, (c >> 4) & 15
