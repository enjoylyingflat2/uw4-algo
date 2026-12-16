using Uw4.Bot.Nav;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Core.Sailing;
using Uw4.Data;

namespace Gem01Runner;

public enum SailMode
{
    /// <summary>bot02 對照基準：HoldControls 調帆（跳過 64..192）+ 角差 > 34 自動半帆。</summary>
    BaselineHold = 0,
    /// <summary>前瞻過彎 + 僅用兩側帆角（不進 64..192）。</summary>
    LookaheadSides = 1,
    /// <summary>前瞻過彎 + 直接 TurnSail 進 64..192（主帆艙滿員，直航保死區、轉舵後快速調回）。</summary>
    LookaheadDeadzoneFullCrew = 2,
    /// <summary>前瞻過彎 + 直接 TurnSail 進 64..192（主帆艙空一席，轉舵不彈出死區）。</summary>
    LookaheadDeadzoneEmptyMain = 3,
}

public sealed record LegStats(
    string Label,
    SailMode Mode,
    int StartTick,
    int EndTick,
    int Ticks,
    int BlockedTicks,
    int HalfSailTicks,
    int TurnSailOps,
    int DeadzoneTicks,
    int StartX,
    int StartY,
    int EndX,
    int EndY,
    bool AbortedByBlockade = false
);

/// <summary>
/// gem01 升級版 A 合規逐刻手航引擎：
/// 1. 依實時氣候風帶＋海流＋精確帆力公式（含 64..192 純縱帆死區與 |h-w| 無環繞特性）做時間最佳化 A* 尋路
/// 2. 靠港／補給村／海搜目標直切最先觸發水點（而非衝往港心）
/// 3. 逐刻轉舵前瞻：精確模擬 Step/IsBlocked/TurnTowards，只在真的會撞岸或越過停靠區時才切半帆
/// 4. 直接 TurnSail(±4) 調進 64..192 最佳帆角（2026/12/15 主人裁定 A 版合法）
/// </summary>
public sealed class SailingEngine
{
    private const int WorldPxW = Uw4Constants.WORLD_PIXEL_WIDTH;
    private const int WorldFineW = Uw4Constants.WORLD_PIXEL_WIDTH * Uw4Constants.FINE_SCALE;
    private const int FineScale = Uw4Constants.FINE_SCALE;

    private readonly TapeSession _ts;
    public bool FightSharkOnEncounter { get; set; } = false;
    private World W => _ts.World;
    private SailingRules Sail => _ts.Rules.Sailing;
    private PassMap Map => PassMap.Shared(Sail);

    // 預先建好的加速查找：在某 (h, windAngle, windSpeed, currentDir, currentSpeed) 下最佳帆角
    public SailingEngine(TapeSession ts)
    {
        _ts = ts;
    }

    public static int SignedAngle(int delta) => ((delta & 255) + 128) % 256 - 128;

    /// <summary>精確對應 Core SailingRules.CalcShipRawSpeed 的基礎速度（精細像素/刻）。</summary>
    public int ExactRawSpeed(Ship ship, SailPower p, int heading, int sailAngle, bool isHalfSail, SeaConditions sea, int fatigue, bool hasEagle, bool hasDevil)
    {
        int edi = p.Main + p.Front;
        int ebp = p.Lateen + p.Mizzen;
        int absDiff = Math.Abs(heading - sea.WindAngle);
        if (absDiff < 32)
        {
            edi = p.Main * absDiff / 32 + p.Front;
            ebp = p.Lateen * absDiff / 32 + p.Mizzen;
        }
        int d1 = Sail.Dir((sailAngle + 64) & 255);
        int d2 = Sail.Dir((sailAngle + heading - sea.WindAngle + 64) & 255);
        long thrustRaw = sailAngle > 42 && sailAngle < 214
            ? (long)d1 * d2 * ebp * sea.WindSpeed / 131072
            : ((long)d1 * edi + ((long)ebp << 7)) * d2 * sea.WindSpeed / 131072;
        int thrust = thrustRaw <= 0 ? 96 : (int)thrustRaw + ebp + 192;
        if (isHalfSail) thrust /= 2;

        long term = (long)Sail.Dir((sea.CurrentDirection - heading + 64) & 255) * sea.CurrentSpeed * thrust / 256;
        long square = (long)thrust * thrust + (long)sea.CurrentSpeed * sea.CurrentSpeed + term;
        int speed = (int)Math.Floor(Math.Sqrt(Math.Max(0L, square)));

        if (fatigue < Uw4Constants.FATIGUE_ROWING_LIMIT)
        {
            int rowing = 0;
            var rooms = ship.RoomTypes;
            for (int i = 0; i < rooms.Length; i++) if (rooms[i] == 11) rowing++;
            if (rowing > 0) speed += (10 * rowing) / _ts.Rules.Ships.RowingSize(ship);
        }

        int req = _ts.Rules.Ships.RequiredCrew(ship);
        int ms = _ts.Bot.PlayerFleet.MobileShipIds[0];
        int crew = ms != Uw4Constants.NO_MOBILE_SHIP ? W.MobileShips[ms].SailorCount : ship.SailorCount;
        if (req > 0 && crew < req)
            speed = (speed * (req + crew)) / (2 * req);

        if (hasEagle) speed += speed / 10;
        if (hasDevil) speed = (speed * 4) / 5;
        return speed;
    }

    private long CalcThrustRaw(SailPower p, int heading, int sailAngle, SeaConditions sea)
    {
        int edi = p.Main + p.Front;
        int ebp = p.Lateen + p.Mizzen;
        int absDiff = Math.Abs(heading - sea.WindAngle);
        if (absDiff < 32)
        {
            edi = p.Main * absDiff / 32 + p.Front;
            ebp = p.Lateen * absDiff / 32 + p.Mizzen;
        }
        int d1 = Sail.Dir((sailAngle + 64) & 255);
        int d2 = Sail.Dir((sailAngle + heading - sea.WindAngle + 64) & 255);
        long raw = sailAngle > 42 && sailAngle < 214
            ? (long)d1 * d2 * ebp * sea.WindSpeed / 131072
            : ((long)d1 * edi + ((long)ebp << 7)) * d2 * sea.WindSpeed / 131072;
        return raw <= 0 ? 96 : raw + ebp + 192;
    }

    /// <summary>對指定船頭與海況，找出合法帆角（0..63, 193..255）中的精確最佳帆角（與全掃 ExactRawSpeed 數學完全等價，僅算一次 Sqrt）。</summary>
    public (int BestAngle, int BestSpeed) FindBestSailAngle(
        Ship ship, SailPower p, int heading, SeaConditions sea, int fatigue,
        bool hasEagle, bool hasDevil, bool allowDeadzone, int remainderMod4)
    {
        int edi = p.Main + p.Front;
        int ebp = p.Lateen + p.Mizzen;
        int absDiff = Math.Abs(heading - sea.WindAngle);
        if (absDiff < 32)
        {
            edi = p.Main * absDiff / 32 + p.Front;
            ebp = p.Lateen * absDiff / 32 + p.Mizzen;
        }
        int rel = heading - sea.WindAngle + 64;
        int ws = sea.WindSpeed;
        long ebpShift = (long)ebp << 7;

        int bestA = 0;
        long bestT = long.MinValue;
        for (int a = 0; a < 256; a++)
        {
            if (a > 63 && a < 193) continue;
            int d1 = Sail.Dir((a + 64) & 255);
            int d2 = Sail.Dir((a + rel) & 255);
            long raw = a > 42 && a < 214
                ? (long)d1 * d2 * ebp * ws / 131072
                : ((long)d1 * edi + ebpShift) * d2 * ws / 131072;
            long t = raw <= 0 ? 96 : raw + ebp + 192;
            if (t > bestT) { bestT = t; bestA = a; }
        }
        return (bestA, ExactRawSpeed(ship, p, heading, bestA, false, sea, fatigue, hasEagle, hasDevil));
    }

    /// <summary>
    /// 以真實 Core LinkedSailAngle(sa, ±4) 雙向模擬，找出從 curSa 出發在 maxSteps 步內可達之最快合法帆角與最少按鍵計畫。
    /// </summary>
    public (int Dir, int Steps, int TargetSa, int TargetSpd) FindBestReachableSailPlan(
        Ship ship, SailPower p, int heading, SeaConditions sea, int fatigue,
        bool hasEagle, bool hasDevil, int curSa, int maxSteps = 32)
    {
        bool curValid = curSa <= 63 || curSa >= 193;
        int curSpd = curValid ? ExactRawSpeed(ship, p, heading, curSa, false, sea, fatigue, hasEagle, hasDevil) : -1;
        int bestDir = 0, bestSteps = 0, bestSa = curSa, bestSpd = curSpd;

        for (int di = 0; di < 2; di++)
        {
            int dir = di == 0 ? 4 : -4;
            int sa = curSa;
            for (int step = 1; step <= maxSteps; step++)
            {
                sa = SailingRules.LinkedSailAngle(sa, dir);
                int spd = ExactRawSpeed(ship, p, heading, sa, false, sea, fatigue, hasEagle, hasDevil);
                if (spd > bestSpd + 2 || (spd >= bestSpd - 2 && bestSteps > 0 && step < bestSteps && spd >= bestSpd))
                {
                    bestSpd = spd;
                    bestSa = sa;
                    bestDir = dir;
                    bestSteps = step;
                }
            }
        }
        return (bestDir, bestSteps, bestSa, bestSpd);
    }

    /// <summary>在帆鈕未鎖定且有顯著速度提升時，依 LinkedSailAngle 精準送出 TurnSail(±4)。</summary>
    private void TrimSailToBest(
        Ship ship, SailPower power, int heading, SeaConditions sea, int fatigue,
        bool hasEagle, bool hasDevil, bool wantHalf, bool burst, int minGain,
        ref int turnSailOps, string tag)
    {
        if (wantHalf || Sail.SailButtonsLocked) return;
        int curSa = W.PlayerFleetSailAngle;
        int curSpd = ExactRawSpeed(ship, power, heading, curSa, false, sea, fatigue, hasEagle, hasDevil);
        var (dir, steps, bestSa, bestSpd) = FindBestReachableSailPlan(ship, power, heading, sea, fatigue, hasEagle, hasDevil, curSa, maxSteps: 32);
        bool inDeadzone = curSa > 63 && curSa < 193;
        int reqGain = steps <= 2 ? Math.Min(minGain, 6) : minGain;
        if (steps > 0 && (inDeadzone || bestSpd > curSpd + reqGain))
        {
            int toSend = burst ? steps : 1;
            for (int k = 0; k < toSend; k++)
            {
                if (Sail.SailButtonsLocked) break;
                _ts.Submit(new TurnSail(dir), $"{tag} {curSa}→{bestSa}", sea: true);
                turnSailOps++;
            }
        }
    }

    /// <summary>取得港口實際靠港圓心與靠港半徑。</summary>
    public (int Cx, int Cy, int DockR) PortTarget(int townId)
    {
        var st = W.TownStatics[townId];
        int off = st.IsMajorPort ? 24 : 16;
        return (st.MapX + off, st.MapY + off, off + 16);
    }

    /// <summary>時間最佳化風場 A*：在 16px 格網上以「穿越耗刻數」找最快路徑，回傳平滑後的航點列。</summary>
    public List<(int X, int Y)> FindWindOptimalPath(int startX, int startY, int goalX, int goalY, bool useLookahead)
    {
        const int WGrid = PassMap.W;
        const int HGrid = PassMap.H;
        const int Tile = PassMap.Tile;

        byte flagId = _ts.Bot.PlayerFleet.ShipInstanceIds[0];
        var ship = W.Ships[flagId];
        var power = _ts.Rules.Ships.SailPower(ship);
        int fatigue = _ts.Bot.PlayerFleet.Fatigue;
        var fleetShips = _ts.Bot.PlayerShips;
        bool hasEagle = fleetShips.Any(s => s.SpecialFlags == 0);
        bool hasDevil = fleetShips.Any(s => s.SpecialFlags == 7);

        // 限制搜尋邊界盒（避免短程掃全圖），若超過一定距離則放開
        int stx = PassMap.Wrap(startX / Tile), sty = Math.Clamp(startY / Tile, 0, HGrid - 1);
        int gtx = PassMap.Wrap(goalX / Tile), gty = Math.Clamp(goalY / Tile, 0, HGrid - 1);
        if (Map.Level(gtx, gty) == 0)
        {
            var near = Map.NearestSea(goalX, goalY, 12, 1);
            if (near != null) (gtx, gty) = near.Value;
        }
        if (Map.Level(stx, sty) == 0)
        {
            var near = Map.NearestSea(startX, startY, 12, 1);
            if (near != null) (stx, sty) = near.Value;
        }

        // 8 方向對應 UW4 256 方位角（0=北, 64=東, 128=南, 192=西）
        int[] dxs = { 0, 1, 1, 1, 0, -1, -1, -1 };
        int[] dys = { -1, -1, 0, 1, 1, 1, 0, -1 };
        int[] dirHeadings = { 0, 32, 64, 96, 128, 160, 192, 224 };
        double[] stepPx = { 16.0, 22.6274, 16.0, 22.6274, 16.0, 22.6274, 16.0, 22.6274 };

        // 快取氣候格 (50x25) × 8 方向 的基礎速度（精細/刻），大幅加速 A*
        double[] speedCache = new double[50 * 25 * 8];
        Array.Fill(speedCache, -1.0);
        double maxPxPerTick = 1.0;

        // 估算上界速度做可容許 heuristic
        for (int cy = 0; cy < 25; cy++)
        {
            // 先用起點與終點附近氣候抓全域最高可能速度（保守取 2400 fine = 18.75 px/tick）
        }
        maxPxPerTick = 18.5; // 2368 fine/tick ≈ 888 px/day，必大於所有正常海況，保證 A* heuristic 不高估

        double GetDirPxPerTick(int tx, int ty, int dirIdx)
        {
            int px = tx * Tile + 8;
            int py = ty * Tile + 8;
            int cx = Math.Clamp(px / 800, 0, 49);
            int cy = Math.Clamp(py / 800, 0, 24);
            int key = (cy * 50 + cx) * 8 + dirIdx;
            double v = speedCache[key];
            if (v > 0) return v;
            var sea = Sail.ConditionsAt(px, py);
            int h = dirHeadings[dirIdx];
            // 考慮小幅搶風 ±16 格，同時保留正方向
            var (_, spd) = FindBestSailAngle(ship, power, h, sea, fatigue, hasEagle, hasDevil, false, 0);
            double pxpt = Math.Max(0.5, spd / (double)FineScale);
            speedCache[key] = pxpt;
            return pxpt;
        }

        int total = WGrid * HGrid;
        var gCost = new float[total];
        Array.Fill(gCost, float.PositiveInfinity);
        var parent = new int[total];
        Array.Fill(parent, -1);
        var pq = new PriorityQueue<int, float>();

        int startIdx = sty * WGrid + stx;
        int goalIdx = gty * WGrid + gtx;
        gCost[startIdx] = 0f;
        pq.Enqueue(startIdx, (float)(PassMap.PixelDistance(startX, startY, goalX, goalY) / maxPxPerTick));

        int expanded = 0;
        const int maxExpand = 600_000;
        int bestReached = startIdx;
        double bestGoalDist = double.MaxValue;

        while (pq.Count > 0 && expanded < maxExpand)
        {
            int cur = pq.Dequeue();
            if (cur == goalIdx) { bestReached = cur; break; }
            expanded++;

            int cx = cur % WGrid, cy = cur / WGrid;
            float cg = gCost[cur];

            double gd = PassMap.PixelDistance(cx * Tile + 8, cy * Tile + 8, goalX, goalY);
            if (gd < bestGoalDist) { bestGoalDist = gd; bestReached = cur; }

            for (int d = 0; d < 8; d++)
            {
                int nx = PassMap.Wrap(cx + dxs[d]);
                int ny = cy + dys[d];
                if (ny < 0 || ny >= HGrid) continue;
                int lvl = Map.Level(nx, ny);
                if (lvl == 0) continue;
                // 對角線避免切陸角
                if ((d & 1) == 1 && (Map.Level(cx + dxs[d], cy) == 0 || Map.Level(cx, cy + dys[d]) == 0))
                    continue;

                double pxpt = GetDirPxPerTick(nx, ny, d);
                // 沿岸格加懲罰（避免無謂貼岸擦邊；BaselineHold 沒前瞻需要較高離岸安全邊距）
                float penalty = lvl == 1 ? (useLookahead ? 1.25f : 1.50f) : 1.0f;
                float ng = cg + (float)(stepPx[d] / pxpt) * penalty;
                int nIdx = ny * WGrid + nx;
                if (ng < gCost[nIdx])
                {
                    gCost[nIdx] = ng;
                    parent[nIdx] = cur;
                    double hDist = PassMap.PixelDistance(nx * Tile + 8, ny * Tile + 8, goalX, goalY);
                    pq.Enqueue(nIdx, ng + (float)(hDist / maxPxPerTick));
                }
            }
        }

        // 重建格子路徑
        var raw = new List<(int X, int Y)>();
        int node = bestReached;
        while (node >= 0)
        {
            raw.Add(((node % WGrid) * Tile + 8, (node / WGrid) * Tile + 8));
            node = parent[node];
        }
        raw.Reverse();
        if (raw.Count == 0) raw.Add((goalX, goalY));
        raw[^1] = (goalX, goalY);

        // 路徑抽樣平滑：保留轉彎處與風帶切換處，每段不超過 260px，避免跨太長直線忽略風場弧線
        return SmoothPath(raw);
    }

    private List<(int X, int Y)> SmoothPath(List<(int X, int Y)> raw)
    {
        if (raw.Count <= 2) return raw;
        var res = new List<(int X, int Y)> { raw[0] };
        int i = 0;
        while (i < raw.Count - 1)
        {
            int best = i + 1;
            for (int j = Math.Min(raw.Count - 1, i + 20); j > i + 1; j--)
            {
                if (PassMap.PixelDistance(raw[i].X, raw[i].Y, raw[j].X, raw[j].Y) > 240) continue;
                bool ok = (i == 0 || j == raw.Count - 1)
                    ? LineClearStrict(raw[i].X, raw[i].Y, raw[j].X, raw[j].Y)
                    : LineClearOpenWater(raw[i].X, raw[i].Y, raw[j].X, raw[j].Y);
                if (ok)
                {
                    best = j;
                    break;
                }
            }
            res.Add(raw[best]);
            i = best;
        }
        return res;
    }

    private bool LineClearOpenWater(int ax, int ay, int bx, int by)
    {
        int dx = PassMap.WrapDx(bx - ax), dy = by - ay;
        double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
        int steps = Math.Max(1, (int)Math.Ceiling(dist / 6.0));
        for (int k = 1; k < steps; k++)
        {
            int px = ((ax + dx * k / steps) % WorldPxW + WorldPxW) % WorldPxW;
            int py = ay + dy * k / steps;
            if (Sail.IsBlocked(px * FineScale, py * FineScale)) return false;
            if (Map.LevelAtPixel(px, py) < 2) return false;
        }
        return true;
    }

    private bool LineClearStrict(int ax, int ay, int bx, int by)
    {
        int dx = PassMap.WrapDx(bx - ax), dy = by - ay;
        double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
        int steps = Math.Max(1, (int)Math.Ceiling(dist / 2.0));
        for (int k = 1; k < steps; k++)
        {
            int px = ((ax + dx * k / steps) % WorldPxW + WorldPxW) % WorldPxW;
            int py = ay + dy * k / steps;
            if (Sail.IsBlocked(px * FineScale, py * FineScale)) return false;
            if (Map.LevelAtPixel(px, py) == 0) return false;
        }
        return true;
    }

    /// <summary>精確模擬 1 刻位移（同 Core SailingRules.Step）。</summary>
    private (int FineX, int FineY) SimStep(int fineX, int fineY, int heading, int speed)
    {
        int nx = fineX + (Sail.Dir(heading) * speed) / 256;
        int ny = fineY - (Sail.Dir((heading + 64) & 255) * speed) / 256;
        if (nx >= WorldFineW) nx -= WorldFineW;
        else if (nx < 0) nx += WorldFineW;
        return (nx, ny);
    }

    /// <summary>
    /// 航行到指定港口並靠港（或抵達海面座標 targetTownId == null）。
    /// 完全只看可見海面、靜態地圖、自身狀態，不讀敵艦內部命令或骰子。
    /// </summary>
    public LegStats SailToPort(
        int targetTownId,
        SailMode mode,
        int maxDays = 120,
        string? label = null,
        bool acceptDock = true,
        bool useDirectBurstTurnSail = true,
        int maxRetreats = 0)
    {
        var (cx, cy, dockR) = PortTarget(targetTownId);
        var st = W.TownStatics[targetTownId];
        string portName = st.Name;
        label ??= $"航向 {portName}(T{targetTownId})";

        int startTick = (int)_ts.Tick;
        int startX = _ts.Bot.PlayerFleet.PosX, startY = _ts.Bot.PlayerFleet.PosY;
        bool allowDeadzone = false; // 12/16 Core 已移除 64..192 帆角死區
        bool useLookahead = mode != SailMode.BaselineHold;

        // 最後逼近港區：使用港口的真實海上入口 SeaEntry（已保證在可進港的港灣側），避免切到陸地背面！
        var (goalX, goalY) = PickBestApproachPoint(startX, startY, cx, cy, dockR, st.SeaEntryX, st.SeaEntryY);
        var path = FindWindOptimalPath(startX, startY, goalX, goalY, useLookahead);
        int wpIdx = path.Count > 1 ? 1 : 0;

        // 開局船預設可能是半帆，先關閉
        if (Sail.IsHalfSail)
            _ts.Submit(new ToggleHalfSail(false), $"{label}：切全開帆", sea: true);

        int blockedTicks = 0, halfSailTicks = 0, turnSailOps = 0, deadzoneTicks = 0;
        int retreatCount = 0;
        int heldDelta = 0;
        int stuckTicks = 0;
        int prevFineX = -1, prevFineY = -1;
        double bestWpDist = double.MaxValue;
        int noProgTicks = 0;
        double bestGoalDist = double.MaxValue;
        int noGoalProgTicks = 0;
        int suppressAvoidTicks = 0;
        int escapeLockTicks = 0;
        int escapeLockH = 0;
        int escapeRetry = 0;
        // 新版 Core 無帆角死區，逆風航段略慢，自動放寬 1.8 倍（最低 55 天）避免假超時
        maxDays = Math.Max(maxDays, Math.Max(55, (int)Math.Ceiling(maxDays * 1.8)));
        uint deadlineTick = _ts.Tick + (uint)(maxDays * 48);

        while (_ts.Tick <= deadlineTick)
        {
            _ts.ClearDialogs();

            // 靠港詢問處理
            if (!acceptDock && (W.Towns[targetTownId].TownFlags & 2) != 0 && _ts.Session.Pending.Screen == ScreenId.OceanSceneView && _ts.Session.Pending.Kind != PendingKind.YesNo)
            {
                return new LegStats(label, mode, startTick, (int)_ts.Tick, (int)_ts.Tick - startTick,
                    blockedTicks, halfSailTicks, turnSailOps, deadzoneTicks, startX, startY, _ts.Bot.PlayerFleet.PosX, _ts.Bot.PlayerFleet.PosY);
            }

            if (_ts.Session.Pending.Kind == PendingKind.YesNo)
            {
                int msgId = _ts.Session.Pending.MsgId ?? -1;
                string txt = _ts.Session.Screen.YesNo?.Text ?? "";
                if (msgId >= 70 && msgId <= 76)
                {
                    int fx = _ts.Bot.PlayerFleet.PosX, fy = _ts.Bot.PlayerFleet.PosY;
                    double dPort = PassMap.PixelDistance(fx, fy, cx, cy);
                    if (dPort <= dockR + 12 && txt.Contains(portName))
                    {
                        _ts.Answer(acceptDock, acceptDock ? $"靠港 {portName}" : $"路過不靠 {portName}");
                        _ts.ClearDialogs();
                        if (acceptDock)
                        {
                            // 若進港劇情（如里斯本 E62、杭州 E43）附帶彈出碼頭補給確認 q54，自動回答並回街道
                            while (_ts.Session.Pending.Kind == PendingKind.YesNo && _ts.Session.Pending.MsgId is 54 or 958 or 951 or 957)
                            {
                                _ts.Answer(true, $"{portName} 進港事件後確認補給(q{_ts.Session.Pending.MsgId})");
                                _ts.ClearDialogs();
                            }
                            if (_ts.Session.Pending.Screen == ScreenId.PierMenu)
                            {
                                _ts.Submit(new SelectPierMenu(3), $"{portName} 退出碼頭回街道");
                                _ts.ClearDialogs();
                            }
                            else if (_ts.Session.Pending.Screen is ScreenId.PlazaMenu or ScreenId.TavernMenu or ScreenId.GuildMenu or ScreenId.InnMenu or ScreenId.PalaceMenu)
                            {
                                _ts.Submit(new LeaveFacility(), $"{portName} 進港事件後退回街道");
                                _ts.ClearDialogs();
                            }
                            if (_ts.CurrentTown != targetTownId)
                                throw new InvalidOperationException($"預期停靠 T{targetTownId}({portName})，實際 T{_ts.CurrentTown}");
                            return new LegStats(label, mode, startTick, (int)_ts.Tick, (int)_ts.Tick - startTick,
                                blockedTicks, halfSailTicks, turnSailOps, deadzoneTicks, startX, startY, fx, fy);
                        }
                        continue;
                    }
                    // 非目標港或補給村：略過
                    _ts.Answer(false, "略過途中港口／村莊詢問");
                    _ts.ClearDialogs();
                    continue;
                }
                if (msgId == 1523)
                {
                    _ts.Answer(false, "婉拒支援他國海戰");
                    _ts.ClearDialogs();
                    continue;
                }
                if (txt.Contains("支援") || txt.Contains("交戰"))
                {
                    _ts.Answer(false, "航行中婉拒介入他國交戰支援");
                    _ts.ClearDialogs();
                    continue;
                }
                throw new InvalidOperationException($"海上遇到未處理 YesNo msgId={msgId}: {txt}");
            }

            if (_ts.Session.Pending.Screen == ScreenId.NavalBattleView)
            {
                if (FightSharkOnEncounter && _ts.Session.Screen.NavalBattle?.Ships.Any(x => x.FleetId == 62) == true)
                {
                    Console.WriteLine($"  [鯊魚 E105 海上直接觸發!!] D{_ts.Day}+{_ts.RemTick} 開打！");
                    CampaignSeaEastEnd.FightSharkAndAdopt(_ts, this);
                    if ((_ts.World.Items[4].Flags & DeckRules.PlayerHeldFlag) != 0)
                    {
                        var pfShark = _ts.Bot.PlayerFleet;
                        return new LegStats(label, mode, startTick, (int)_ts.Tick, (int)_ts.Tick - startTick,
                            blockedTicks, halfSailTicks, turnSailOps, deadzoneTicks, startX, startY, pfShark.PosX, pfShark.PosY);
                    }
                    continue;
                }
                RetreatFromNavalBattle(allowDeadzone);
                retreatCount++;
                // 撤退回海面後位置已大變，立即重算 A* 航點！
                if (_ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                {
                    var pfAfter = _ts.Bot.PlayerFleet;
                    path = FindWindOptimalPath(pfAfter.PosX, pfAfter.PosY, goalX, goalY, useLookahead);
                    wpIdx = path.Count > 1 ? 1 : 0;
                    bestWpDist = double.MaxValue;
                    noProgTicks = 0;
                }
                if (maxRetreats > 0 && retreatCount >= maxRetreats && _ts.Session.Pending.Screen == ScreenId.OceanSceneView)
                {
                    var pf2 = _ts.Bot.PlayerFleet;
                    Console.WriteLine($"    [封鎖改道] {label} 連續遇敵撤退 {retreatCount} 次，先改航其他港口！");
                    return new LegStats(label, mode, startTick, (int)_ts.Tick, (int)_ts.Tick - startTick,
                        blockedTicks, halfSailTicks, turnSailOps, deadzoneTicks, startX, startY, pf2.PosX, pf2.PosY, AbortedByBlockade: true);
                }
                continue;
            }
            if (_ts.Session.Pending.Screen == ScreenId.DuelView)
            {
                _ts.Submit(new ContinueDuel(), "海上處理一騎討", sea: true);
                _ts.ClearDialogs();
                continue;
            }
            if (_ts.Session.Pending.Screen == ScreenId.BoardingView)
            {
                _ts.Submit(new ContinueBoarding(), "海上處理白兵戰", sea: true);
                _ts.ClearDialogs();
                continue;
            }
            if (_ts.Session.Pending.Screen == ScreenId.MutinyMenu)
            {
                var opts = _ts.Session.Pending.MenuOptions;
                int pick = opts?.FirstOrDefault(o => o.Index == 1 && o.Enabled)?.Index
                    ?? opts?.FirstOrDefault(o => o.Enabled)?.Index ?? 0;
                _ts.Submit(new ChooseMenuItem(pick), $"海上處理叛亂選單({pick})", sea: true);
                _ts.ClearDialogs();
                continue;
            }
            if (_ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                throw new InvalidOperationException($"航行中離開海上畫面：{_ts.Session.Pending.Screen} / {Uw4.Bot.Video.VideoTape.FlowSig(_ts.Session)}");

            var fleet = _ts.Bot.PlayerFleet;
            var flag = W.MobileShips[fleet.MobileShipIds[0]];
            int fxNow = fleet.PosX, fyNow = fleet.PosY;
            double curGoalDist = PassMap.PixelDistance(fxNow, fyNow, cx, cy);
            if (curGoalDist < bestGoalDist - 8) { bestGoalDist = curGoalDist; noGoalProgTicks = 0; }
            else noGoalProgTicks++;
            if (noGoalProgTicks >= 96) { suppressAvoidTicks = 144; noGoalProgTicks = 0; }
            if (suppressAvoidTicks > 0) suppressAvoidTicks--;
            if (prevFineX == flag.FinePosX && prevFineY == flag.FinePosY)
            {
                blockedTicks++;
                stuckTicks++;
            }
            else
            {
                stuckTicks = 0;
            }
            prevFineX = flag.FinePosX;
            prevFineY = flag.FinePosY;

            // 若連續卡岸 6 刻，或對當前航點連續 32 刻毫無進展（沿岸震盪），立即重算 A*
            double curWpD = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);
            if (curWpD < bestWpDist - 4) { bestWpDist = curWpD; noProgTicks = 0; }
            else noProgTicks++;
            if (stuckTicks >= 6 || noProgTicks >= 32)
            {
                path = FindWindOptimalPath(fxNow, fyNow, goalX, goalY, useLookahead);
                wpIdx = path.Count > 1 ? 1 : 0;
                stuckTicks = 0;
                noProgTicks = 0;
                bestWpDist = double.MaxValue;
            }

            // 推進航點（開闊水域提前 34px 切點；1 格狹窄海峽如達達尼爾嚴格走到 14px 內避免切進岸角！）
            while (wpIdx < path.Count - 1)
            {
                double dWp = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);
                bool narrowWp = Map.LevelAtPixel(path[wpIdx].X, path[wpIdx].Y) < 2;
                double thresh = narrowWp ? 14 : 34;
                if (dWp < thresh || (!narrowWp && dWp < 80 && LineClearOpenWater(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
                {
                    wpIdx++;
                    bestWpDist = double.MaxValue;
                    noProgTicks = 0;
                }
                else
                    break;
            }

            // 最後逼近港區：若尚未發現該港，先靠近觸發發現；已發現且直線無陸地阻擋才直接切入靠港半徑
            var targetPt = path[wpIdx];
            if (wpIdx == path.Count - 1 && PassMap.PixelDistance(fxNow, fyNow, cx, cy) <= dockR + 80
                && LineClearStrict(fxNow, fyNow, goalX, goalY))
                targetPt = (goalX, goalY);

            int dx = PassMap.WrapDx(targetPt.X - fxNow);
            int dy = targetPt.Y - fyNow;
            double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
            if (dist < 1.0) { dx = PassMap.WrapDx(cx - fxNow); dy = cy - fyNow; dist = Math.Max(1.0, Math.Sqrt((double)dx * dx + (double)dy * dy)); }

            var ocean = _ts.Session.Screen.Ocean!;
            int curH = ocean.Heading;
            int curRudder = ocean.Rudder ?? curH;
            int desiredH = Sail.DirectionTo(fxNow, fyNow, targetPt.X, targetPt.Y);

            var ship = W.Ships[fleet.ShipInstanceIds[0]];
            var power = _ts.Rules.Ships.SailPower(ship);
            var sea = Sail.ConditionsAt(fxNow, fyNow);
            var fleetShips = _ts.Bot.PlayerShips;
            bool hasEagle = fleetShips.Any(s => s.SpecialFlags == 0);
            bool hasDevil = fleetShips.Any(s => s.SpecialFlags == 7);

            bool wantHalf;
            int cmdH = desiredH;

            if (mode == SailMode.BaselineHold)
            {
                // bot02 對照基準：角差 > 34 減帆，HoldControls 調兩側帆；撞岸時才照 Core 建議或偏角脫困
                wantHalf = Math.Abs(SignedAngle(desiredH - curH)) > 34;
                if (Sail.IsHalfSail != wantHalf)
                {
                    _ts.Submit(new ToggleHalfSail(wantHalf), wantHalf ? "對照基準：轉彎半開帆" : "對照基準：切回全開帆", sea: true);
                }
                int baseTarget = desiredH;
                if (stuckTicks >= 1)
                {
                    // 已經撞岸時先讓步：找第一個 1 刻不撞岸的偏移角
                    for (int off = 16; off <= 112; off += 16)
                    {
                        foreach (int sgn in new[] { 1, -1 })
                        {
                            int c = (desiredH + sgn * off) & 255;
                            var (nx, ny) = SimStep(flag.FinePosX, flag.FinePosY, c, 256);
                            if (!Sail.IsBlocked(nx, ny)) { baseTarget = c; goto foundBase; }
                        }
                    }
                    foundBase:;
                }
                if (Math.Abs(SignedAngle(baseTarget - curRudder)) >= 2)
                    _ts.Submit(new SteerRudder(baseTarget), $"對照基準操舵 {baseTarget}", sea: true);
                int saHeading = Math.Abs(SignedAngle(baseTarget - curH)) > 16 ? baseTarget : curH;
                var (bestSa, _) = FindBestSailAngle(ship, power, saHeading, sea, fleet.Fatigue, hasEagle, hasDevil, allowDeadzone: false, remainderMod4: W.PlayerFleetSailAngle & 3);
                int turn = SignedAngle(bestSa - W.PlayerFleetSailAngle);
                int delta = wantHalf || Math.Abs(turn) <= 2 ? 0 : Math.Sign(turn) * 4;
                if (heldDelta != delta)
                {
                    _ts.Submit(new HoldControls(null, delta), delta == 0 ? "停止調帆" : $"按住調帆 {delta}", sea: true);
                    heldDelta = delta;
                }
            }
            else
            {
                // 升級模式 1/2/3：前瞻過彎 + 不撞岸全帆 + 直接 TurnSail
                if (heldDelta != 0)
                {
                    _ts.Submit(new HoldControls(null, 0), "釋放舊按住調帆", sea: true);
                    heldDelta = 0;
                }

                // 檢查：如果保持全帆照當前航向走 1 刻（再轉舵），以及接下來 4 刻內會不會撞岸？
                // 若卡岸 >= 2 刻，鎖定朝精確不撞岸的開闊海脫困航向持續轉出（狹窄海峽僅短鎖 3 刻並優先對齊航向，避免被踢出達達尼爾海峽！）
                bool inNarrowChannel = Map.LevelAtPixel(fxNow, fyNow) < 2;
                if (stuckTicks >= 2 && escapeLockTicks == 0)
                {
                    escapeLockH = PickOpenSeaEscapeHeading(flag.FinePosX, flag.FinePosY, (desiredH + escapeRetry * 32) & 255, ship, power, sea, fleet.Fatigue, hasEagle, hasDevil, allowDeadzone, preferAlign: inNarrowChannel);
                    escapeLockTicks = inNarrowChannel ? 3 : 6;
                    escapeRetry++;
                }
                if (stuckTicks == 0 && escapeLockTicks == 0) escapeRetry = 0;
                if (escapeLockTicks > 0)
                {
                    escapeLockTicks--;
                    cmdH = escapeLockH;
                    wantHalf = true;
                    if (stuckTicks == 0 && (inNarrowChannel || (escapeLockTicks < 3 && Map.LevelAtPixel(fxNow, fyNow) >= 2)))
                        escapeLockTicks = 0;
                }
                else
                {
                    // 先避開海面可見交戰敵艦／海盜（僅用可見位置；靠近目標港或卡住時暫停避讓，避免被永遠擋在港口外！）
                    int steerGoalH = desiredH;
                    if (suppressAvoidTicks == 0 && curGoalDist > dockR + 120)
                    {
                        var avoidH = FindVisibleThreatAvoidHeading(fxNow, fyNow, desiredH);
                        if (avoidH.HasValue) steerGoalH = avoidH.Value;
                    }
                    // 挑出不撞岸的最佳指令航向（微調搶風或避岸）
                    (cmdH, wantHalf) = ChooseSteerAndHalfSail(
                        flag.FinePosX, flag.FinePosY, curH, steerGoalH, targetPt.X, targetPt.Y,
                        ship, power, sea, fleet.Fatigue, hasEagle, hasDevil, allowDeadzone, allowThreatAvoid: false);
                }

                if (Sail.IsHalfSail != wantHalf)
                    _ts.Submit(new ToggleHalfSail(wantHalf), wantHalf ? "避岸／精準切半帆" : "全速開帆", sea: true);

                if (cmdH != curRudder)
                    _ts.Submit(new SteerRudder(cmdH), $"轉舵 {cmdH}", sea: true);

                // 選擇這一刻真正會用的合法帆角（注意：本刻是先以 curH 移動，移動後才轉向！）
                int curSpd0 = ExactRawSpeed(ship, power, curH, W.PlayerFleetSailAngle, wantHalf, sea, fleet.Fatigue, hasEagle, hasDevil);
                TrimSailToBest(ship, power, curH, sea, fleet.Fatigue, hasEagle, hasDevil, wantHalf,
                    burst: useDirectBurstTurnSail, minGain: Math.Max(10, curSpd0 / 100), ref turnSailOps, "調帆");
            }

            if (Sail.IsHalfSail) halfSailTicks++;
            if (W.PlayerFleetSailAngle >= 64 && W.PlayerFleetSailAngle <= 192) deadzoneTicks++;

            if (_ts.Tick - startTick > 480 && _ts.Tick % 240 == 0)
                Console.WriteLine($"    [航行 {label}] D{_ts.Day}+{_ts.RemTick} pos=({fxNow},{fyNow}) wp={wpIdx}/{path.Count}({targetPt.X},{targetPt.Y}) goal=({goalX},{goalY}) d={curGoalDist:F0} h={curH} rud={ocean.Rudder} cmd={cmdH} mt={Sail.MaxTurn()} anch={Sail.IsAnchored} auto={Sail.IsAutoSailing} st={W.PlayerFleetStatus} spd={Sail.LastSpeed} half={wantHalf} sa={W.PlayerFleetSailAngle} blk={blockedTicks}");

            _ts.SeaStep(1, $"{label} ({fxNow},{fyNow})");
        }

        throw new TimeoutException($"{label} 超過 {maxDays} 天未抵達（目前 {_ts.Bot.PlayerFleet.PosX},{_ts.Bot.PlayerFleet.PosY}，目標 {cx},{cy}）");
    }

    /// <summary>
    /// 航行至指定補給村（先觸發發現再靠村），執行免費補給／住宿／修理後離村回到海面。
    /// </summary>
    public LegStats SailToVillage(
        int villageId,
        SailMode mode,
        bool restIfAvailable = true,
        bool repairIfAvailable = false,
        int maxDays = 120,
        string? label = null)
    {
        var sv = _ts.Rules.Villages.Village(villageId)
            ?? throw new ArgumentException($"找不到補給村 V{villageId}");
        int cx = sv.X + 16, cy = sv.Y + 16;
        string vName = sv.Name;
        label ??= $"航向 V{villageId}({vName})";

        int startTick = (int)_ts.Tick;
        int startX = _ts.Bot.PlayerFleet.PosX, startY = _ts.Bot.PlayerFleet.PosY;
        bool allowDeadzone = false;
        bool useLookahead = mode != SailMode.BaselineHold;

        var (goalX, goalY) = PickBestApproachPoint(startX, startY, cx, cy, 28, cx, cy);
        var path = FindWindOptimalPath(startX, startY, goalX, goalY, useLookahead);
        int wpIdx = path.Count > 1 ? 1 : 0;

        if (Sail.IsHalfSail)
            _ts.Submit(new ToggleHalfSail(false), $"{label}：切全開帆", sea: true);

        int blockedTicks = 0, halfSailTicks = 0, turnSailOps = 0, deadzoneTicks = 0;
        int stuckTicks = 0, prevFineX = -1, prevFineY = -1;
        double bestWpDist = double.MaxValue;
        int noProgTicks = 0;
        // 新版 Core 無帆角死區，逆風航段略慢，自動放寬 1.8 倍（最低 55 天）避免假超時
        maxDays = Math.Max(maxDays, Math.Max(55, (int)Math.Ceiling(maxDays * 1.8)));
        uint deadlineTick = _ts.Tick + (uint)(maxDays * 48);

        while (_ts.Tick <= deadlineTick)
        {
            _ts.ClearDialogs();

            if (_ts.Session.Pending.Kind == PendingKind.YesNo)
            {
                int msgId = _ts.Session.Pending.MsgId ?? -1;
                string txt = _ts.Session.Screen.YesNo?.Text ?? "";
                if (msgId >= 70 && msgId <= 76)
                {
                    if (_ts.Rules.Villages.IsDiscovered(villageId) && txt.Contains(vName))
                    {
                        _ts.Answer(true, $"停靠補給村 {vName}");
                        _ts.ClearDialogs();
                        if (_ts.Session.Pending.Screen == ScreenId.VillageMenu)
                        {
                            // 偶數村可住宿(1)，3的倍數可修船(2)，皆可免費補給(0)，出港(4)
                            if (restIfAvailable && villageId % 2 == 0)
                            {
                                _ts.Submit(new ChooseMenuItem(1), $"{vName}：免費住宿清疲勞");
                                _ts.ClearDialogs();
                            }
                            if (repairIfAvailable && villageId % 3 == 0)
                            {
                                _ts.Submit(new ChooseMenuItem(2), $"{vName}：免費修船");
                                _ts.ClearDialogs();
                            }
                            _ts.Submit(new ChooseMenuItem(0), $"{vName}：免費補給水糧");
                            _ts.ClearDialogs();
                            _ts.Submit(new ChooseMenuItem(4), $"離開 {vName}");
                            _ts.ClearDialogs();
                        }
                        int ex = _ts.Bot.PlayerFleet.PosX, ey = _ts.Bot.PlayerFleet.PosY;
                        return new LegStats(label, mode, startTick, (int)_ts.Tick, (int)_ts.Tick - startTick,
                            blockedTicks, halfSailTicks, turnSailOps, deadzoneTicks, startX, startY, ex, ey);
                    }
                    _ts.Answer(false, "略過途中非目標港／村");
                    _ts.ClearDialogs();
                    continue;
                }
                if (msgId == 1523)
                {
                    _ts.Answer(false, "婉拒支援他國海戰");
                    _ts.ClearDialogs();
                    continue;
                }
                throw new InvalidOperationException($"往補給村途中未處理 YesNo msgId={msgId}: {txt}");
            }

            StepOneOceanTick(ref path, ref wpIdx, goalX, goalY, cx, cy, 28, allowDeadzone, mode, label,
                ref blockedTicks, ref halfSailTicks, ref turnSailOps, ref deadzoneTicks,
                ref stuckTicks, ref prevFineX, ref prevFineY, ref bestWpDist, ref noProgTicks);
        }
        throw new TimeoutException($"{label} 超過 {maxDays} 天未抵達 V{villageId}({vName})（目前 {_ts.Bot.PlayerFleet.PosX},{_ts.Bot.PlayerFleet.PosY}）");
    }

    /// <summary>
    /// 航行至海搜寶物／霸者之證座標並在瞭望半徑內執行 OpenExplore 取得物品。
    /// </summary>
    public LegStats SailToSearchItem(int itemId, SailMode mode, int maxDays = 60, string? label = null)
    {
        var it = W.Items[itemId];
        int tx = it.PosX, ty = it.PosY;
        label ??= $"海搜 #{itemId}({tx},{ty})";
        int startTick = (int)_ts.Tick;
        int startX = _ts.Bot.PlayerFleet.PosX, startY = _ts.Bot.PlayerFleet.PosY;
        bool allowDeadzone = false;
        bool useLookahead = mode != SailMode.BaselineHold;

        int searchR = Math.Max(20, _ts.Rules.SeaSearch.Radius() - 4);
        var (goalX, goalY) = PickBestApproachPoint(startX, startY, tx, ty, searchR, tx, ty);
        var path = FindWindOptimalPath(startX, startY, goalX, goalY, useLookahead);
        int wpIdx = path.Count > 1 ? 1 : 0;

        if (Sail.IsHalfSail)
            _ts.Submit(new ToggleHalfSail(false), $"{label}：切全開帆", sea: true);

        int blockedTicks = 0, halfSailTicks = 0, turnSailOps = 0, deadzoneTicks = 0;
        int stuckTicks = 0, prevFineX = -1, prevFineY = -1;
        double bestWpDist = double.MaxValue;
        int noProgTicks = 0;
        // 新版 Core 無帆角死區，逆風航段略慢，自動放寬 1.8 倍（最低 55 天）避免假超時
        maxDays = Math.Max(maxDays, Math.Max(55, (int)Math.Ceiling(maxDays * 1.8)));
        uint deadlineTick = _ts.Tick + (uint)(maxDays * 48);

        while (_ts.Tick <= deadlineTick)
        {
            _ts.ClearDialogs();

            if (_ts.Session.Pending.Kind == PendingKind.YesNo)
            {
                int msgId = _ts.Session.Pending.MsgId ?? -1;
                if (msgId >= 70 && msgId <= 76)
                {
                    _ts.Answer(false, "海搜途中略過靠港詢問");
                    _ts.ClearDialogs();
                    continue;
                }
                string stxt = _ts.Session.Screen.YesNo?.Text ?? "";
                if (stxt.Contains("支援") || stxt.Contains("交戰"))
                {
                    _ts.Answer(false, "海搜途中婉拒介入他國交戰支援");
                    _ts.ClearDialogs();
                    continue;
                }
                if (msgId == 1523)
                {
                    _ts.Answer(false, "婉拒支援他國海戰");
                    _ts.ClearDialogs();
                    continue;
                }
            }

            int fx = _ts.Bot.PlayerFleet.PosX, fy = _ts.Bot.PlayerFleet.PosY;
            double d = PassMap.PixelDistance(fx, fy, tx, ty);
            if (d <= _ts.Rules.SeaSearch.Radius() - 1)
            {
                _ts.Submit(new OpenExplore(), $"海搜 #{itemId} (距 {d:F1}/{_ts.Rules.SeaSearch.Radius()})");
                _ts.ClearDialogs();
                if (_ts.Session.Pending.Kind == PendingKind.YesNo)
                {
                    _ts.Answer(true, $"確認打撈／探索 #{itemId}");
                    _ts.ClearDialogs();
                }
                if ((W.Items[itemId].Flags & DeckRules.PlayerHeldFlag) == 0)
                    throw new InvalidOperationException($"海搜 #{itemId} 未取得（flags={W.Items[itemId].Flags}，距={d:F1}）");
                return new LegStats(label, mode, startTick, (int)_ts.Tick, (int)_ts.Tick - startTick,
                    blockedTicks, halfSailTicks, turnSailOps, deadzoneTicks, startX, startY, fx, fy);
            }

            StepOneOceanTick(ref path, ref wpIdx, goalX, goalY, tx, ty, searchR, allowDeadzone, mode, label,
                ref blockedTicks, ref halfSailTicks, ref turnSailOps, ref deadzoneTicks,
                ref stuckTicks, ref prevFineX, ref prevFineY, ref bestWpDist, ref noProgTicks);
        }
        throw new TimeoutException($"{label} 超過 {maxDays} 天未抵海搜點 ({tx},{ty})（目前 {_ts.Bot.PlayerFleet.PosX},{_ts.Bot.PlayerFleet.PosY}）");
    }

    private void StepOneOceanTick(
        ref List<(int X, int Y)> path, ref int wpIdx, int goalX, int goalY, int cx, int cy, int arriveR,
        bool allowDeadzone, SailMode mode, string label,
        ref int blockedTicks, ref int halfSailTicks, ref int turnSailOps, ref int deadzoneTicks,
        ref int stuckTicks, ref int prevFineX, ref int prevFineY, ref double bestWpDist, ref int noProgTicks)
    {
        if (_ts.Session.Pending.Screen == ScreenId.NavalBattleView)
        {
            RetreatFromNavalBattle(allowDeadzone);
            return;
        }
        if (_ts.Session.Pending.Screen == ScreenId.DuelView)
        {
            _ts.Submit(new ContinueDuel(), "海上處理一騎討", sea: true);
            _ts.ClearDialogs();
            return;
        }
        if (_ts.Session.Pending.Screen == ScreenId.BoardingView)
        {
            _ts.Submit(new ContinueBoarding(), "海上處理白兵戰", sea: true);
            _ts.ClearDialogs();
            return;
        }
        if (_ts.Session.Pending.Screen == ScreenId.MutinyMenu)
        {
            var opts = _ts.Session.Pending.MenuOptions;
            int pick = opts?.FirstOrDefault(o => o.Index == 1 && o.Enabled)?.Index
                ?? opts?.FirstOrDefault(o => o.Enabled)?.Index ?? 0;
            _ts.Submit(new ChooseMenuItem(pick), $"海上處理叛亂選單({pick})", sea: true);
            _ts.ClearDialogs();
            return;
        }
        if (_ts.Session.Pending.Screen != ScreenId.OceanSceneView)
            throw new InvalidOperationException($"航行中離開海上畫面：{_ts.Session.Pending.Screen} / {Uw4.Bot.Video.VideoTape.FlowSig(_ts.Session)}");

        var fleet = _ts.Bot.PlayerFleet;
        var flag = W.MobileShips[fleet.MobileShipIds[0]];
        int fxNow = fleet.PosX, fyNow = fleet.PosY;
        if (prevFineX == flag.FinePosX && prevFineY == flag.FinePosY) { blockedTicks++; stuckTicks++; }
        else stuckTicks = 0;
        prevFineX = flag.FinePosX; prevFineY = flag.FinePosY;

        double curWpD = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);
        if (curWpD < bestWpDist - 4) { bestWpDist = curWpD; noProgTicks = 0; }
        else noProgTicks++;

        if (stuckTicks >= 6 || noProgTicks >= 28)
        {
            path = FindWindOptimalPath(fxNow, fyNow, goalX, goalY, mode != SailMode.BaselineHold);
            wpIdx = path.Count > 1 ? 1 : 0;
            stuckTicks = 0;
            noProgTicks = 0;
            bestWpDist = double.MaxValue;
        }
        while (wpIdx < path.Count - 1)
        {
            double dWp = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);
            if (dWp < 34 || (dWp < 80 && LineClearOpenWater(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
            {
                wpIdx++;
                bestWpDist = double.MaxValue;
                noProgTicks = 0;
            }
            else break;
        }
        var targetPt = path[wpIdx];
        if (wpIdx == path.Count - 1 && PassMap.PixelDistance(fxNow, fyNow, cx, cy) <= arriveR + 80)
            targetPt = (goalX, goalY);

        var ocean = _ts.Session.Screen.Ocean!;
        int curH = ocean.Heading;
        int curRudder = ocean.Rudder ?? curH;
        int desiredH = Sail.DirectionTo(fxNow, fyNow, targetPt.X, targetPt.Y);

        var ship = W.Ships[fleet.ShipInstanceIds[0]];
        var power = _ts.Rules.Ships.SailPower(ship);
        var sea = Sail.ConditionsAt(fxNow, fyNow);
        var fleetShips = _ts.Bot.PlayerShips;
        bool hasEagle = fleetShips.Any(s => s.SpecialFlags == 0);
        bool hasDevil = fleetShips.Any(s => s.SpecialFlags == 7);

        double distToDest = PassMap.PixelDistance(fxNow, fyNow, cx, cy);
        int cmdH; bool wantHalf;
        if (stuckTicks >= 2)
        {
            cmdH = PickOpenSeaEscapeHeading(flag.FinePosX, flag.FinePosY, desiredH, ship, power, sea, fleet.Fatigue, hasEagle, hasDevil, allowDeadzone);
            wantHalf = true;
        }
        else
        {
            (cmdH, wantHalf) = ChooseSteerAndHalfSail(
                flag.FinePosX, flag.FinePosY, curH, desiredH, targetPt.X, targetPt.Y,
                ship, power, sea, fleet.Fatigue, hasEagle, hasDevil, allowDeadzone,
                allowThreatAvoid: distToDest > arriveR + 120 && noProgTicks < 20);
        }

        if (Sail.IsHalfSail != wantHalf)
            _ts.Submit(new ToggleHalfSail(wantHalf), wantHalf ? "避岸切半帆" : "全速開帆", sea: true);
        if (cmdH != curRudder)
            _ts.Submit(new SteerRudder(cmdH), $"轉舵 {cmdH}", sea: true);

        int curSpd0 = ExactRawSpeed(ship, power, curH, W.PlayerFleetSailAngle, wantHalf, sea, fleet.Fatigue, hasEagle, hasDevil);
        TrimSailToBest(ship, power, curH, sea, fleet.Fatigue, hasEagle, hasDevil, wantHalf,
            burst: true, minGain: Math.Max(10, curSpd0 / 100), ref turnSailOps, "調帆");
        if (Sail.IsHalfSail) halfSailTicks++;
        if (W.PlayerFleetSailAngle >= 64 && W.PlayerFleetSailAngle <= 192) deadzoneTicks++;
        if (_ts.Tick % 240 == 0)
            Console.WriteLine($"    [航行 {label}] D{_ts.Day}+{_ts.RemTick} pos=({fxNow},{fyNow}) wp={wpIdx}/{path.Count}({targetPt.X},{targetPt.Y}) goal=({goalX},{goalY}) d={PassMap.PixelDistance(fxNow, fyNow, goalX, goalY):F0} h={curH} sa={W.PlayerFleetSailAngle} blk={blockedTicks}");
        _ts.SeaStep(1, $"{label} ({fxNow},{fyNow})");
    }

    private (int GoalX, int GoalY) PickBestApproachPoint(int sx, int sy, int cx, int cy, int dockR, int fallbackX, int fallbackY)
    {
        bool fallbackClear = !Sail.IsBlocked(fallbackX * FineScale, fallbackY * FineScale);
        int bestX = fallbackX, bestY = fallbackY;
        double bestDist = fallbackClear ? PassMap.PixelDistance(sx, sy, fallbackX, fallbackY) : double.MaxValue;
        int r = Math.Max(8, dockR - 6);
        for (int a = 0; a < 32; a++)
        {
            double rad = a * Math.PI * 2.0 / 32.0;
            int px = ((cx + (int)Math.Round(Math.Sin(rad) * r)) % WorldPxW + WorldPxW) % WorldPxW;
            int py = cy - (int)Math.Round(Math.Cos(rad) * r);
            if (Sail.IsBlocked(px * FineScale, py * FineScale)) continue;
            if (fallbackClear && !LineClearStrict(fallbackX, fallbackY, px, py)) continue;
            double d = PassMap.PixelDistance(sx, sy, px, py);
            if (d < bestDist)
            {
                bestDist = d;
                bestX = px;
                bestY = py;
            }
        }
        return (bestX, bestY);
    }

    /// <summary>
    /// 逐刻前瞻過彎評估：
    /// 1. 檢查未來 5 刻沿 desiredH 全速轉過去會不會撞岸
    /// 2. 若全速不撞岸，維持全帆（不因角差 > 34 就瞎切半帆！）
    /// 3. 若全速會撞岸，先試偏移航向 ±16/±32/±48 繞過岸角；都不行才切半帆減速轉彎
    /// 4. 若在開闊海面且嚴重逆風（正方向 VMG 很差），適度選擇高 VMG 偏移航向
    /// </summary>
    private (int CmdHeading, bool WantHalf) ChooseSteerAndHalfSail(
        int fineX, int fineY, int curH, int desiredH, int wpX, int wpY,
        Ship ship, SailPower power, SeaConditions sea, int fatigue,
        bool hasEagle, bool hasDevil, bool allowDeadzone, bool allowThreatAvoid = true)
    {
        // 開闊海微搶風＋可見敵艦／海盜主動避讓（僅看可見座標與交戰／海盜標誌，不讀內部命令）
        int maxTurn = Sail.MaxTurn();
        int pxNow = fineX / FineScale, pyNow = fineY / FineScale;
        double wpDist = PassMap.PixelDistance(pxNow, pyNow, wpX, wpY);

        // 檢查半徑 165px 內有沒有在海上的敵對艦隊或海盜（僅在允許避讓時啟用，避免被擋在目標港門口！）
        int? threatAvoidH = allowThreatAvoid ? FindVisibleThreatAvoidHeading(pxNow, pyNow, desiredH) : null;
        if (threatAvoidH is int avoidH)
        {
            foreach (int off in new[] { 0, 16, -16, 32, -32, 48, -48 })
            {
                int candH = (avoidH + off) & 255;
                if (SimulateClear(fineX, fineY, curH, candH, maxTurn, ship, power, sea, fatigue, hasEagle, hasDevil, allowDeadzone, halfSail: false, horizon: 3))
                    return (candH, false);
            }
        }

        bool openSea = Map.LevelAtPixel(pxNow, pyNow) >= 2 && wpDist > 110;
        // 狹窄海峽／沿岸把前瞻刻數縮短為 2 刻，避免因 5 刻後會碰對岸就誤判不能進海峽！
        int horizon = openSea ? 5 : 2;
        int[] candidates = openSea
            ? new[] { 0, 16, -16, 32, -32, 48, -48, 64, -64 }
            : new[] { 0, 8, -8, 16, -16, 24, -24, 32, -32, 48, -48, 64, -64, 96, -96 };
        int bestCmd = desiredH;
        double bestScore = double.NegativeInfinity;
        bool foundClearFull = false;

        foreach (int off in candidates)
        {
            int candH = (desiredH + off) & 255;
            if (!SimulateClear(fineX, fineY, curH, candH, maxTurn, ship, power, sea, fatigue, hasEagle, hasDevil, allowDeadzone, halfSail: false, horizon: horizon))
                continue;

            foundClearFull = true;
            // 近岸或接近航點時，優先選最小偏角（嚴格照 A* 繞岸，不亂搶風震盪）
            if (!openSea)
                return (candH, false);

            var (_, spd) = FindBestSailAngle(ship, power, candH, sea, fatigue, hasEagle, hasDevil, allowDeadzone, W.PlayerFleetSailAngle & 3);
            double cosProj = Math.Cos(off * Math.PI / 128.0);
            double turnPenalty = Math.Abs(off) * 4.0;
            double score = spd * cosProj - turnPenalty;
            if (score > bestScore)
            {
                bestScore = score;
                bestCmd = candH;
            }
        }

        if (foundClearFull) return (bestCmd, false);

        // 全帆會撞岸 → 試半帆能不能安全過彎（極狹窄海峽如達達尼爾先試 horizon=2，不行再試 horizon=1 穿針！）
        foreach (int hTry in openSea ? new[] { horizon } : new[] { horizon, 1 })
        {
            foreach (int off in candidates)
            {
                int candH = (desiredH + off) & 255;
                if (SimulateClear(fineX, fineY, curH, candH, maxTurn, ship, power, sea, fatigue, hasEagle, hasDevil, allowDeadzone, halfSail: true, horizon: hTry))
                    return (candH, true);
            }
        }

        // 若目前船頭 curH 本身正對岸邊（第 0 刻還沒轉舵就會擋住），必須挑一個轉過去後能立刻脫離岸邊的航向！
        for (int off = 0; off <= 128; off += 16)
        {
            foreach (int sgn in off == 0 || off == 128 ? new[] { 1 } : new[] { 1, -1 })
            {
                int candH = (desiredH + sgn * off) & 255;
                if (SimulateEscape(fineX, fineY, curH, candH, maxTurn, ship, power, sea, fatigue, hasEagle, hasDevil, allowDeadzone))
                    return (candH, true);
            }
        }

        // 最後保底：順時針大幅掉頭離岸
        return ((curH + 64) & 255, true);
    }

    /// <summary>當船卡岸不動時，以實際 1 刻步進與逐 1px 精確掃描 32 個方位，挑出保證能立刻脫離岸邊的開闊海航向。</summary>
    private int PickOpenSeaEscapeHeading(
        int fineX, int fineY, int desiredH,
        Ship ship, SailPower power, SeaConditions sea, int fatigue,
        bool hasEagle, bool hasDevil, bool allowDeadzone, bool preferAlign = false)
    {
        int bestH = (desiredH + 128) & 255;
        double bestScore = -1.0;
        for (int h = 0; h < 256; h += 8)
        {
            var (_, fullSpd) = FindBestSailAngle(ship, power, h, sea, fatigue, hasEagle, hasDevil, allowDeadzone, 0);
            int halfSpd = Math.Max(48, fullSpd / 2);
            // 必須先驗證半帆 1 刻實步不撞岸（同 Core MoveFlagship 精確判定）
            var (sx1, sy1) = SimStep(fineX, fineY, h, halfSpd);
            if (Sail.IsBlocked(sx1, sy1)) continue;
            int open = 1;
            int maxProbe = preferAlign ? 36 : 96;
            for (int probe = 1; probe <= maxProbe; probe += (probe < 12 ? 1 : 3))
            {
                var (tx, ty) = SimStep(fineX, fineY, h, probe * FineScale);
                if (Sail.IsBlocked(tx, ty)) break;
                open = probe;
            }
            double align = 0.5 + 0.5 * Math.Cos(SignedAngle(h - desiredH) * Math.PI / 128.0);
            double score = preferAlign
                ? (Math.Min(open, 24) * 10.0 + align * 180.0)
                : (open * 10.0 + align * 12.0);
            if (score > bestScore) { bestScore = score; bestH = h; }
        }
        return bestH;
    }

    /// <summary>當目前船頭正貼岸時，模擬先就地轉舵（最多 4 刻）再前進 2 刻，確認能否順利脫困。</summary>
    private bool SimulateEscape(
        int fineX, int fineY, int h, int cmdH, int maxTurn,
        Ship ship, SailPower power, SeaConditions sea, int fatigue,
        bool hasEagle, bool hasDevil, bool allowDeadzone)
    {
        int x = fineX, y = fineY, ch = h;
        int moved = 0;
        for (int t = 0; t < 6; t++)
        {
            var (_, spd) = FindBestSailAngle(ship, power, ch, sea, fatigue, hasEagle, hasDevil, allowDeadzone, 0);
            spd = Math.Max(48, spd / 2);
            var (nx, ny) = SimStep(x, y, ch, spd);
            if (!Sail.IsBlocked(nx, ny))
            {
                x = nx; y = ny;
                moved++;
                if (moved >= 2) return true;
            }
            int diff = (cmdH - ch) & 255;
            if (diff != 0)
            {
                int stepDir = diff <= 128 ? 1 : -1;
                int dist = diff <= 128 ? diff : 256 - diff;
                int delta = Math.Min(maxTurn, dist);
                ch = (ch + stepDir * delta) & 255;
            }
        }
        return false;
    }

    /// <summary>
    /// 僅用海面可見艦隊位置（不讀 ActionTargetTownId/ActionOrderMode）避開半徑 165px 內的交戰敵艦或海盜。
    /// 若無近距離威脅回傳 null。
    /// </summary>
    private int? FindVisibleThreatAvoidHeading(int px, int py, int desiredH)
    {
        double repX = 0, repY = 0;
        int minCheb = int.MaxValue;
        for (int i = 0; i < W.Fleets.Length; i++)
        {
            if (i == W.PlayerFleetId) continue;
            var f = W.Fleets[i];
            if ((f.NavigationFlags & 1) != 0) continue; // 在港內，不在海上
            if (f.ShipInstanceIds[0] >= W.Ships.Length) continue;
            bool hostile = f.ForceId >= 24 || SchemeRules.State(W, W.PlayerForceId, f.ForceId) == 2 || _ts.Rules.NavalBattle.ClassifyEncounter(f) != NavalBattleRules.EncounterKind.None;
            if (!hostile) continue;
            int dx = PassMap.WrapDx(px - f.PosX);
            int dy = py - f.PosY;
            int cheb = Math.Max(Math.Abs(dx), Math.Abs(dy));
            if (cheb > 175) continue;
            if (cheb < minCheb) minCheb = cheb;
            double d = Math.Max(1.0, Math.Sqrt((double)dx * dx + (double)dy * dy));
            double weight = (190.0 - cheb) / d;
            repX += dx * weight;
            repY += dy * weight;
        }
        if (minCheb == int.MaxValue) return null;
        // 距離 < 145px 進入警戒圈：優先純遠離（不硬往敵艦方向衝）
        double goalW = minCheb < 145 ? 8.0 : 35.0;
        double repW = minCheb < 145 ? 6.0 : 2.5;
        double gx = Sail.Dir(desiredH) / 256.0 * goalW + repX * repW;
        double gy = -Sail.Dir((desiredH + 64) & 255) / 256.0 * goalW + repY * repW;
        return Sail.Atan256((int)Math.Round(gx * 10), (int)Math.Round(gy * 10));
    }

    /// <summary>
    /// 遇海盜或敵艦進入海戰時的安全脫離：全速朝遠離可見敵旗艦的方向航行直到回到 OceanSceneView。
    /// </summary>
    internal void RetreatFromNavalBattle(bool allowDeadzone)
    {
        Console.WriteLine($"    [海戰撤退] D{_ts.Day}+{_ts.RemTick} pos=({_ts.Bot.PlayerFleet.PosX},{_ts.Bot.PlayerFleet.PosY}) status={W.PlayerFleetStatus}");
        int lastRetreatCmd = -999;
        int stuckRotate = 0;
        int lastCheckX = -1, lastCheckY = -1;
        for (int step = 0; step < 600; step++)
        {
            _ts.ClearDialogs();
            if (_ts.Session.Pending.Screen == ScreenId.BoardingView)
            {
                _ts.Submit(new ContinueBoarding(), "撤退中處理白兵畫面", sea: true);
                _ts.ClearDialogs();
                continue;
            }
            if (_ts.Session.Pending.Screen == ScreenId.DuelView)
            {
                _ts.Submit(new ContinueDuel(), "撤退中處理一騎討畫面", sea: true);
                _ts.ClearDialogs();
                continue;
            }
            if (_ts.Session.Pending.Screen == ScreenId.CrewAllocView)
            {
                var ships = _ts.Bot.PlayerShips.ToList();
                int avail = _ts.Session.Screen.CrewAlloc?.Target ?? ships.Sum(s => s.SailorCount);
                // 先保每艘船至少 1 名水手（避免 PierRules 拒出港），再優先填滿最低需求與旗艦！
                var alloc = new int[ships.Count];
                int rem = avail;
                for (int k = 0; k < ships.Count && rem > 0; k++) { alloc[k] = 1; rem--; }
                for (int k = 0; k < ships.Count && rem > 0; k++)
                {
                    int req = _ts.Rules.Ships.RequiredCrew(ships[k]);
                    int add = Math.Min(rem, Math.Max(0, req - alloc[k]));
                    alloc[k] += add;
                    rem -= add;
                }
                for (int k = 0; k < ships.Count && rem > 0; k++)
                {
                    int cap = _ts.Rules.Ships.MaxCrewCapacity(ships[k]);
                    int add = Math.Min(rem, Math.Max(0, cap - alloc[k]));
                    alloc[k] += add;
                    rem -= add;
                }
                for (int k = ships.Count - 1; k >= 0; k--)
                    _ts.Submit(new AdjustCrewAlloc(k, 0), $"戰後歸零船{k}", sea: true);
                for (int k = 0; k < ships.Count; k++)
                    _ts.Submit(new AdjustCrewAlloc(k, alloc[k]), $"戰後配員船{k}={alloc[k]}", sea: true);
                _ts.Submit(new ConfirmCrewAlloc(), "海戰後確認水手配置", sea: true);
                _ts.ClearDialogs();
                while (_ts.Session.Pending.Kind == PendingKind.YesNo)
                {
                    _ts.Answer(true, "海戰後確認對話");
                    _ts.ClearDialogs();
                }
                continue;
            }
            if (_ts.Session.Pending.Screen != ScreenId.NavalBattleView)
            {
                Console.WriteLine($"    [海戰撤退完成] D{_ts.Day}+{_ts.RemTick} 耗 {step} 步，回到 {_ts.Session.Pending.Screen} (艦數={_ts.Bot.PlayerShips.Count()}, 鷲={_ts.Bot.PlayerShips.Any(s => s.SpecialFlags == 0)})");
                return;
            }
            var pf = _ts.Bot.PlayerFleet;
            var flag = W.MobileShips[pf.MobileShipIds[0]];
            int fx = flag.FinePosX / FineScale, fy = flag.FinePosY / FineScale;
            if (step % 25 == 0)
            {
                if (lastCheckX >= 0 && Math.Abs(fx - lastCheckX) + Math.Abs(fy - lastCheckY) < 12)
                    stuckRotate = (stuckRotate + 64) & 255;
                lastCheckX = fx; lastCheckY = fy;
            }

            // 優先讀取 NavalBattle 即時快照（避免 MobileShips 座標落後或找錯敵船），並計算各方向實際可逃出距離（最遠探測 224px 避開死胡同港灣！）
            var nb = _ts.Session.Screen.NavalBattle;
            var nbLead = nb?.Ships.FirstOrDefault(s => s.Side == 0 && s.Durability > 0);
            var nbEnemy = nb?.Ships.FirstOrDefault(s => s.Side == 2 && s.Durability > 0);
            if (nbLead != null) { fx = (int)Math.Round(nbLead.FineX); fy = (int)Math.Round(nbLead.FineY); }

            int baseAwayH = nbLead?.Heading ?? flag.Heading;
            int enemyDx = 0, enemyDy = 0;
            if (nbEnemy != null)
            {
                enemyDx = PassMap.WrapDx(fx - (int)Math.Round(nbEnemy.FineX));
                enemyDy = fy - (int)Math.Round(nbEnemy.FineY);
                if (enemyDx != 0 || enemyDy != 0) baseAwayH = Sail.Atan256(enemyDx, enemyDy);
                if (step > 0 && step % 30 == 0)
                    Console.WriteLine($"      [撤退#{step}] my=({fx},{fy}) hp={nbLead?.Durability} en=({(int)nbEnemy.FineX},{(int)nbEnemy.FineY}) d=({enemyDx},{enemyDy}) h={nbLead?.Heading}");
            }
            else
            {
                for (int p = 0; p < W.BattleParticipantSlots.Length; p++)
                {
                    var slot = W.BattleParticipantSlots[p];
                    if (slot.Side == 2 && p * 5 < W.MobileShips.Length)
                    {
                        var ef = W.MobileShips[p * 5];
                        enemyDx = PassMap.WrapDx(fx - ef.FinePosX / FineScale);
                        enemyDy = fy - ef.FinePosY / FineScale;
                        if (enemyDx != 0 || enemyDy != 0) baseAwayH = Sail.Atan256(enemyDx, enemyDy);
                        break;
                    }
                }
            }

            // 挑「前方開闊距離夠長(優先 ≥192px 能直接拉出戰線!) ＋ 遠離敵艦 ＋ 船速快」的脫離航向
            var ship = W.Ships[pf.ShipInstanceIds[0]];
            var power = _ts.Rules.Ships.SailPower(ship);
            var sea = Sail.ConditionsAt(fx, fy);
            bool hasEagle = _ts.Bot.PlayerShips.Any(s => s.SpecialFlags == 0);
            bool hasDevil = _ts.Bot.PlayerShips.Any(s => s.SpecialFlags == 7);

            int awayH = (baseAwayH + stuckRotate) & 255;
            int cmdH = awayH;
            double bestRetreatScore = double.NegativeInfinity;
            for (int off = -128; off < 128; off += 8)
            {
                int c = (awayH + off) & 255;
                int openDist = 0;
                foreach (int probe in new[] { 4, 8, 12, 16, 24, 36, 52, 72, 96, 128, 160, 192, 224 })
                {
                    int tx = fx + Sail.Dir(c) * probe / 256;
                    int ty = fy - Sail.Dir((c + 64) & 255) * probe / 256;
                    if (Sail.IsBlocked(tx * FineScale, ty * FineScale)) break;
                    openDist = probe;
                }
                if (openDist < 12) continue;
                var (_, spd) = FindBestSailAngle(ship, power, c, sea, pf.Fatigue, hasEagle, hasDevil, allowDeadzone, W.PlayerFleetSailAngle & 3);
                // 絕不往敵艦砲口直衝（cos < 0 重罰），同時優先遠離死胡同港灣（openDist >= 160 大幅加分）
                double cosAway = Math.Cos(off * Math.PI / 128.0);
                double awayFactor = step >= 50 ? (0.6 + 0.4 * cosAway) : (cosAway >= 0 ? (1.0 + 0.6 * cosAway) : (0.15 + 0.25 * (1.0 + cosAway)));
                double openBonus = openDist >= 192 ? 5.0 : (openDist >= 160 ? 3.5 : (openDist >= 96 ? 1.8 : (openDist / 128.0)));
                double score = spd * awayFactor * openBonus;
                if (score > bestRetreatScore) { bestRetreatScore = score; cmdH = c; }
            }

            if (Sail.IsHalfSail) _ts.Submit(new ToggleHalfSail(false), "海戰撤退全開帆", sea: true);
            var ocean = _ts.Session.Screen.Ocean;
            int curH = ocean?.Heading ?? flag.Heading;
            if (ocean != null)
            {
                if ((ocean.Rudder ?? curH) != cmdH)
                    _ts.Submit(new SteerRudder(cmdH), $"海戰撤退轉舵 {cmdH}", sea: true);
            }
            else if (lastRetreatCmd == -999 || Math.Abs(SignedAngle(cmdH - lastRetreatCmd)) >= 8)
            {
                int wx = (int)Math.Round(30 * Math.Sin(cmdH * Math.PI / 128.0));
                int wy = -(int)Math.Round(30 * Math.Cos(cmdH * Math.PI / 128.0));
                _ts.Submit(new SteerWheel(wx, wy), $"海戰撤退點舵輪 {cmdH}", sea: true);
                lastRetreatCmd = cmdH;
            }

            // 海戰撤退也用 TurnSail 調到最佳死區帆角全速拉開！
            TrimBattleSails(curH, allowDeadzone, minGain: 20);
            _ts.SeaStep(1, "海戰撤退步");
        }
        throw new TimeoutException("海戰撤退超過 300 步仍未脫離");
    }

    internal int EstimateBattleSpeed(int heading, bool allowDeadzone)
    {
        var pf = _ts.Bot.PlayerFleet;
        var ship = W.Ships[pf.ShipInstanceIds[0]];
        var power = _ts.Rules.Ships.SailPower(ship);
        var sea = Sail.ConditionsAt(pf.PosX, pf.PosY);
        bool hasEagle = _ts.Bot.PlayerShips.Any(s => s.SpecialFlags == 0);
        bool hasDevil = _ts.Bot.PlayerShips.Any(s => s.SpecialFlags == 7);
        var (_, spd) = FindBestSailAngle(ship, power, heading & 255, sea, pf.Fatigue, hasEagle, hasDevil, allowDeadzone, W.PlayerFleetSailAngle & 3);
        return spd;
    }

    internal void TrimBattleSails(int curH, bool allowDeadzone, int minGain = 16)
    {
        if (Sail.SailButtonsLocked) return;
        var pf = _ts.Bot.PlayerFleet;
        var ship = W.Ships[pf.ShipInstanceIds[0]];
        var power = _ts.Rules.Ships.SailPower(ship);
        var sea = Sail.ConditionsAt(pf.PosX, pf.PosY);
        bool hasEagle = _ts.Bot.PlayerShips.Any(s => s.SpecialFlags == 0);
        bool hasDevil = _ts.Bot.PlayerShips.Any(s => s.SpecialFlags == 7);
        int dummy = 0;
        TrimSailToBest(ship, power, curH & 255, sea, pf.Fatigue, hasEagle, hasDevil,
            wantHalf: Sail.IsHalfSail, burst: true, minGain: minGain, ref dummy, "海戰調帆");
    }

    private bool SimulateClear(
        int fineX, int fineY, int h, int cmdH, int maxTurn,
        Ship ship, SailPower power, SeaConditions sea, int fatigue,
        bool hasEagle, bool hasDevil, bool allowDeadzone, bool halfSail, int horizon)
    {
        int x = fineX, y = fineY, ch = h;
        for (int t = 0; t < horizon; t++)
        {
            var (_, spd) = FindBestSailAngle(ship, power, ch, sea, fatigue, hasEagle, hasDevil, allowDeadzone, 0);
            if (halfSail) spd = Math.Max(48, spd / 2);
            var (nx, ny) = SimStep(x, y, ch, spd);
            if (Sail.IsBlocked(nx, ny)) return false;
            x = nx; y = ny;
            // TurnTowards
            int diff = (cmdH - ch) & 255;
            if (diff != 0)
            {
                int stepDir = diff <= 128 ? 1 : -1;
                int dist = diff <= 128 ? diff : 256 - diff;
                int delta = Math.Min(maxTurn, dist);
                ch = (ch + stepDir * delta) & 255;
            }
        }
        return true;
    }
}
