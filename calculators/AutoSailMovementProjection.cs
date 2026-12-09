using System;
using System.Collections.Generic;

namespace Uw4.Algo.Calculators;

/// <summary>Position and waypoint after the movement loop of one active Core AutoSailTick.
/// Input nodes are already resolved in travel order, including both ports. Budget is
/// supplied once for the tick. Does not dock, advance time or project hazards or ETA.</summary>
public static class AutoSailMovementProjection
{
    public readonly record struct Point(int X, int Y);
    public readonly record struct Result(Point Position, int? NextTargetIndex, bool Arrived);

    public static Result Evaluate(IReadOnlyList<Point> orderedNodes, int targetIndex, Point position, int budget)
    {
        ArgumentNullException.ThrowIfNull(orderedNodes);
        if (targetIndex < 1 || targetIndex >= orderedNodes.Count)
            throw new ArgumentOutOfRangeException(nameof(targetIndex));
        if (budget < 1) throw new ArgumentOutOfRangeException(nameof(budget));

        while (true)
        {
            var previous = orderedNodes[targetIndex - 1];
            var next = orderedNodes[targetIndex];
            int length = Distance(next, previous);
            // Core deliberately retains the entry position, even after passing a node.
            int done = Distance(position, previous);
            int d = unchecked(done + budget);
            if (d < length)
            {
                int Blend(int a, int b) => unchecked(a * (length - d) + b * d) / length;
                return new(new(Blend(previous.X, next.X), Blend(previous.Y, next.Y)), targetIndex, false);
            }
            if (targetIndex == orderedNodes.Count - 1) return new(next, null, true);
            targetIndex++;
            budget -= Math.Max(1, length - done);
            if (budget <= 0) return new(position, targetIndex, false);
        }
    }

    private static int Distance(Point a, Point b)
    {
        int dx = unchecked(a.X - b.X), dy = unchecked(a.Y - b.Y);
        uint n = unchecked((uint)(dx * dx + dy * dy));
        if (n <= 1) return (int)n;
        uint x = n;
        while (true)
        {
            uint y = unchecked(x + n / x) >> 1;
            if (y >= x) return (int)x;
            x = y;
        }
    }
}
