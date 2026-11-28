// SPDX-License-Identifier: GPL-3.0-or-later
namespace Otis.Core.Projects;

// A side is the run of neighbouring edges that share an edge's direction, so the left seam of a split
// word moves as one line instead of leaving a notch where it was grabbed.
public static class OutlineSide
{
    public static bool IsVertical(IReadOnlyList<PixelPoint> outline, int edge)
    {
        var (a, b) = (outline[edge], outline[(edge + 1) % outline.Count]);
        return Math.Abs(b.X - a.X) <= Math.Abs(b.Y - a.Y);
    }

    public static IReadOnlyList<int> Points(IReadOnlyList<PixelPoint> outline, int edge)
    {
        var n = outline.Count;
        var vertical = IsVertical(outline, edge);
        var first = edge;
        var length = 1;
        while (length < n - 1 && IsVertical(outline, (first - 1 + n) % n) == vertical)
        {
            first = (first - 1 + n) % n;
            length++;
        }

        while (length < n - 1 && IsVertical(outline, (first + length) % n) == vertical)
        {
            length++;
        }

        return [.. Enumerable.Range(0, length + 1).Select(k => (first + k) % n)];
    }

    public static PixelPoint[] Move(IReadOnlyList<PixelPoint> outline, int edge, int dx, int dy)
    {
        var moving = Points(outline, edge).ToHashSet();
        var (sx, sy) = IsVertical(outline, edge) ? (dx, 0) : (0, dy);
        return [.. outline.Select((p, i) => moving.Contains(i) ? new PixelPoint(p.X + sx, p.Y + sy) : p)];
    }
}
