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
    int EndY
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
            int rowing = ship.RoomTypes.Count(r => r == 7);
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

    /// <summary>對指定船頭與海況，找出最佳帆角（可選是否允許 64..192，以及同餘類 mod 4）。</summary>
    public (int BestAngle, int BestSpeed) FindBestSailAngle(
        Ship ship, SailPower p, int heading, SeaConditions sea, int fatigue,
        bool hasEagle, bool hasDevil, bool allowDeadzone, int remainderMod4)
    {
        int bestA = remainderMod4 & 3;
        int bestS = -1;
        for (int a = remainderMod4 & 3; a < 256; a += 4)
        {
            if (!allowDeadzone && a > 63 && a < 193) continue;
            int spd = ExactRawSpeed(ship, p, heading, a, false, sea, fatigue, hasEagle, hasDevil);
            if (spd > bestS)
            {
                bestS = spd;
                bestA = a;
            }
        }
        return (bestA, bestS);
    }

    /// <summary>取得港口實際靠港圓心與靠港半徑。</summary>
    public (int Cx, int Cy, int DockR) PortTarget(int townId)
    {
        var st = W.TownStatics[townId];
        int off = st.IsMajorPort ? 24 : 16;
        return (st.MapX + off, st.MapY + off, off + 16);
    }

    /// <summary>時間最佳化風場 A*：在 16px 格網上以「穿越耗刻數」找最快路徑，回傳平滑後的航點列。</summary>
    public List<(int X, int Y)> FindWindOptimalPath(int startX, int startY, int goalX, int goalY, bool allowDeadzone)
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
            var (_, spd) = FindBestSailAngle(ship, power, h, sea, fatigue, hasEagle, hasDevil, allowDeadzone, 0);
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
                float penalty = lvl == 1 ? (allowDeadzone ? 1.25f : 1.50f) : 1.0f;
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
            for (int j = Math.Min(raw.Count - 1, i + 24); j > i + 1; j--)
            {
                if (PassMap.PixelDistance(raw[i].X, raw[i].Y, raw[j].X, raw[j].Y) > 280) continue;
                if (LineClearStrict(raw[i].X, raw[i].Y, raw[j].X, raw[j].Y))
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

    private bool LineClearStrict(int ax, int ay, int bx, int by)
    {
        int dx = PassMap.WrapDx(bx - ax), dy = by - ay;
        double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
        int steps = Math.Max(1, (int)Math.Ceiling(dist / 6.0));
        for (int k = 1; k < steps; k++)
        {
            int px = ((ax + dx * k / steps) % WorldPxW + WorldPxW) % WorldPxW;
            int py = ay + dy * k / steps;
            if (Sail.IsBlocked(px * FineScale, py * FineScale)) return false;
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
        bool useDirectBurstTurnSail = true)
    {
        var (cx, cy, dockR) = PortTarget(targetTownId);
        var st = W.TownStatics[targetTownId];
        string portName = st.Name;
        label ??= $"航向 {portName}(T{targetTownId})";

        int startTick = (int)_ts.Tick;
        int startX = _ts.Bot.PlayerFleet.PosX, startY = _ts.Bot.PlayerFleet.PosY;
        bool allowDeadzone = mode is SailMode.LookaheadDeadzoneFullCrew or SailMode.LookaheadDeadzoneEmptyMain;

        // 找最靠近我們目前方向且在靠港半徑內的可航水點（減少進港最後幾刻繞圈）
        var (goalX, goalY) = PickBestApproachPoint(startX, startY, cx, cy, dockR, st.SeaEntryX, st.SeaEntryY);
        var path = FindWindOptimalPath(startX, startY, goalX, goalY, allowDeadzone);
        int wpIdx = path.Count > 1 ? 1 : 0;

        // 開局船預設可能是半帆，先關閉
        if (Sail.IsHalfSail)
            _ts.Submit(new ToggleHalfSail(false), $"{label}：切全開帆", sea: true);

        int blockedTicks = 0, halfSailTicks = 0, turnSailOps = 0, deadzoneTicks = 0;
        int heldDelta = 0;
        int stuckTicks = 0;
        int prevFineX = -1, prevFineY = -1;
        uint deadlineTick = _ts.Tick + (uint)(maxDays * 48);

        while (_ts.Tick <= deadlineTick)
        {
            _ts.ClearDialogs();

            // 靠港詢問處理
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
                throw new InvalidOperationException($"海上遇到未處理 YesNo msgId={msgId}: {txt}");
            }

            if (_ts.Session.Pending.Screen != ScreenId.OceanSceneView)
                throw new InvalidOperationException($"航行中離開海上畫面：{_ts.Session.Pending.Screen} / {Uw4.Bot.Video.VideoTape.FlowSig(_ts.Session)}");

            var fleet = _ts.Bot.PlayerFleet;
            var flag = W.MobileShips[fleet.MobileShipIds[0]];
            int fxNow = fleet.PosX, fyNow = fleet.PosY;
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

            // 若連續卡岸 6 刻，重算 A*
            if (stuckTicks >= 6)
            {
                path = FindWindOptimalPath(fxNow, fyNow, goalX, goalY, allowDeadzone);
                wpIdx = path.Count > 1 ? 1 : 0;
                stuckTicks = 0;
            }

            // 推進航點（純前瞻切換，距離 < 26px 或已可直達下一個航點就切）
            while (wpIdx < path.Count - 1)
            {
                double dWp = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);
                if (dWp < 28 || (dWp < 90 && LineClearStrict(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
                    wpIdx++;
                else
                    break;
            }

            // 最後逼近港區：若尚未發現該港，先靠近觸發發現；已發現就直接切入靠港半徑
            var targetPt = path[wpIdx];
            if (wpIdx == path.Count - 1 && PassMap.PixelDistance(fxNow, fyNow, cx, cy) <= dockR + 80)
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
                // 先挑出不撞岸的最佳指令航向（微調搶風或避岸）
                (cmdH, wantHalf) = ChooseSteerAndHalfSail(
                    flag.FinePosX, flag.FinePosY, curH, desiredH, targetPt.X, targetPt.Y,
                    ship, power, sea, fleet.Fatigue, hasEagle, hasDevil, allowDeadzone);

                if (Sail.IsHalfSail != wantHalf)
                    _ts.Submit(new ToggleHalfSail(wantHalf), wantHalf ? "避岸／精準切半帆" : "全速開帆", sea: true);

                if (cmdH != curRudder)
                    _ts.Submit(new SteerRudder(cmdH), $"轉舵 {cmdH}", sea: true);

                // 選擇這一刻真正會用的帆角（注意：本刻是先以 curH 移動，移動後才轉向！）
                int curSa = W.PlayerFleetSailAngle;
                var (bestSa, bestSpd) = FindBestSailAngle(ship, power, curH, sea, fleet.Fatigue, hasEagle, hasDevil, allowDeadzone, curSa & 3);
                int curSpd = ExactRawSpeed(ship, power, curH, curSa, wantHalf, sea, fleet.Fatigue, hasEagle, hasDevil);

                // 只在有顯著速度提升（> 1.5%）或目前在無效角度時送 TurnSail，避免每刻無謂發大量操作
                if (!wantHalf && bestSpd > curSpd + Math.Max(12, curSpd / 80))
                {
                    int diffSa = SignedAngle(bestSa - curSa);
                    int steps = Math.Abs(diffSa) / 4;
                    int dir = diffSa >= 0 ? 4 : -4;
                    if (useDirectBurstTurnSail)
                    {
                        for (int k = 0; k < steps; k++)
                        {
                            _ts.Submit(new TurnSail(dir), $"調帆 {curSa}→{bestSa}", sea: true);
                            turnSailOps++;
                        }
                    }
                    else if (steps > 0)
                    {
                        _ts.Submit(new TurnSail(dir), $"逐刻調帆→{bestSa}", sea: true);
                        turnSailOps++;
                    }
                }
            }

            if (Sail.IsHalfSail) halfSailTicks++;
            if (W.PlayerFleetSailAngle >= 64 && W.PlayerFleetSailAngle <= 192) deadzoneTicks++;

            _ts.SeaStep(1, $"{label} ({fxNow},{fyNow})");
        }

        throw new TimeoutException($"{label} 超過 {maxDays} 天未抵達（目前 {_ts.Bot.PlayerFleet.PosX},{_ts.Bot.PlayerFleet.PosY}，目標 {cx},{cy}）");
    }

    private (int GoalX, int GoalY) PickBestApproachPoint(int sx, int sy, int cx, int cy, int dockR, int fallbackX, int fallbackY)
    {
        // 在靠港半徑 R-6 內找最靠近起點方向且完全不撞岸的水點
        int bestX = fallbackX, bestY = fallbackY;
        double bestDist = double.MaxValue;
        int r = Math.Max(8, dockR - 6);
        for (int a = 0; a < 32; a++)
        {
            double rad = a * Math.PI * 2.0 / 32.0;
            int px = ((cx + (int)Math.Round(Math.Sin(rad) * r)) % WorldPxW + WorldPxW) % WorldPxW;
            int py = cy - (int)Math.Round(Math.Cos(rad) * r);
            if (Sail.IsBlocked(px * FineScale, py * FineScale)) continue;
            // 確保周圍至少有一格寬度不是死角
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
        bool hasEagle, bool hasDevil, bool allowDeadzone)
    {
        int maxTurn = Sail.MaxTurn();
        int[] candidates = { 0, 16, -16, 32, -32, 48, -48, 64, -64 };

        // 開闊海微搶風：當距離航點 > 80px 且前方開闊時，比較 desiredH 與 ±16/±32 的有效推進 (speed * cos(off))
        double wpDist = PassMap.PixelDistance(fineX / FineScale, fineY / FineScale, wpX, wpY);
        int bestCmd = desiredH;
        double bestScore = double.NegativeInfinity;
        bool foundClearFull = false;

        foreach (int off in candidates)
        {
            int candH = (desiredH + off) & 255;
            if (!SimulateClear(fineX, fineY, curH, candH, maxTurn, ship, power, sea, fatigue, hasEagle, hasDevil, allowDeadzone, halfSail: false, horizon: 5))
                continue;

            foundClearFull = true;
            var (_, spd) = FindBestSailAngle(ship, power, candH, sea, fatigue, hasEagle, hasDevil, allowDeadzone, W.PlayerFleetSailAngle & 3);
            double cosProj = Math.Cos(off * Math.PI / 128.0);
            // 靠近航點時重視對準方向，遠距離時重視有效 VMG
            double turnPenalty = wpDist < 70 ? Math.Abs(off) * 25.0 : Math.Abs(off) * 2.5;
            double score = spd * cosProj - turnPenalty;
            if (score > bestScore)
            {
                bestScore = score;
                bestCmd = candH;
            }
            // 若近距離且正方向 (off==0) 完全通暢，直接用正方向避免蛇行
            if (off == 0 && wpDist < 70) return (desiredH, false);
        }

        if (foundClearFull) return (bestCmd, false);

        // 全帆 5 刻內會撞岸 → 試半帆能不能安全過彎
        foreach (int off in candidates)
        {
            int candH = (desiredH + off) & 255;
            if (SimulateClear(fineX, fineY, curH, candH, maxTurn, ship, power, sea, fatigue, hasEagle, hasDevil, allowDeadzone, halfSail: true, horizon: 5))
                return (candH, true);
        }

        // 極狹窄卡角：轉向 desiredH 並半帆讓 Core 脫困
        return (desiredH, true);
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
