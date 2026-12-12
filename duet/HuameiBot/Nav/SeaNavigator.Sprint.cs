using Uw4.Bot.Harness;
using Uw4.Core.Rules;
using Uw4.Core.Sailing;
using Uw4.Data;

namespace Uw4.Bot.Nav;

public sealed partial class SeaNavigator
{
    /// <summary>
    /// Ideal sailing days between two towns for a flagship of sail power <paramref name="p"/> in climate layer
    /// <paramref name="layer"/> (0 = Jan–Jun, 1 = Jul–Dec): best tack VMG on each 200px piece of the A* path, no land
    /// stops, full crew. Used to compare hulls and seasons for a timed leg; not a forecast.
    /// </summary>
    public double SprintDays(int from, int to, SailPower p, int layer)
    {
        SailingRules s = Sail;
        int fx = W.TownStatics[from].SeaEntryX, fy = W.TownStatics[from].SeaEntryY;
        (int ex, int ey) = DockApproach(to);
        if (Map.FindPath(fx, fy, ex, ey) is not { Count: > 0 } path) return -1;
        path.Insert(0, (fx, fy));
        double ticks = 0;
        for (int i = 0; i + 1 < path.Count; i++)
        {
            double len = PassMap.PixelDistance(path[i].X, path[i].Y, path[i + 1].X, path[i + 1].Y);
            int pieces = Math.Max(1, (int)Math.Ceiling(len / 200));
            int bearing = s.DirectionTo(path[i].X, path[i].Y, path[i + 1].X, path[i + 1].Y);
            for (int k = 0; k < pieces; k++)
            {
                int mx = path[i].X + (int)(PassMap.WrapDx(path[i + 1].X - path[i].X) * (k + 0.5) / pieces);
                int my = path[i].Y + (int)((path[i + 1].Y - path[i].Y) * (k + 0.5) / pieces);
                SeaConditions sea = LayerConditions(s, layer, mx, my);
                double best = 0;
                for (int off = -64; off <= 64; off += 4)
                {
                    int h = (bearing + off) & 255;
                    long t = 96;
                    for (int a = 0; a < 256; a += 4)
                        if (a <= 63 || a >= 193) t = Math.Max(t, Thrust(s, p, h, a, sea));
                    double term = (double)s.Dir((sea.CurrentDirection - h + 64) & 255) * sea.CurrentSpeed * t / 256;
                    double v = Math.Sqrt(Math.Max(0, (double)t * t + (double)sea.CurrentSpeed * sea.CurrentSpeed + term));
                    best = Math.Max(best, v * Math.Cos(off * Math.PI / 128));
                }
                ticks += len / pieces / Math.Max(0.5, best / Uw4Constants.FINE_SCALE);
            }
        }
        return ticks / BotSession.TicksPerDay;
    }

    private SeaConditions LayerConditions(SailingRules s, int layer, int x, int y)
    {
        int gx = Math.Clamp(x / Uw4Constants.CLIMATE_CELL_PIXELS, 0, Uw4Constants.CLIMATE_GRID_COLS - 1);
        int gy = Math.Clamp(y / Uw4Constants.CLIMATE_CELL_PIXELS, 0, Uw4Constants.CLIMATE_GRID_ROWS - 1);
        ushort wind = s.Tables.Climate(layer, gx, gy);
        int windAngle = (W.WindAngleOffset + ((wind & 15) << 4)) & 255;
        int windSpeed = W.WindGustFlag + ((wind >> 4) & 15) + 6;
        ushort current = s.Tables.Current(gx, gy);
        return new SeaConditions(windAngle, windSpeed, (current & 15) << 4, (current >> 4) & 15);
    }
}
