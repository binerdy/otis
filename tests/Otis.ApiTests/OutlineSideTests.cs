// SPDX-License-Identifier: GPL-3.0-or-later
using Otis.Core.Projects;

namespace Otis.ApiTests;

public sealed class OutlineSideTests
{
    [Fact]
    public void RectangleSideMovesOnlyItsTwoCorners()
    {
        PixelPoint[] box = [new(0, 0), new(0, 50), new(40, 50), new(40, 0)];

        var moved = OutlineSide.Move(box, 0, dx: 7, dy: 3);

        Assert.Equal([new(7, 0), new(7, 50), new(40, 50), new(40, 0)], moved);
    }

    [Fact]
    public void BentSeamMovesAsOneLine()
    {
        PixelPoint[] letter = [new(10, 0), new(11, 10), new(9, 20), new(10, 30), new(30, 30), new(31, 15), new(30, 0)];

        var moved = OutlineSide.Move(letter, 1, dx: -4, dy: 0);

        Assert.Equal([6, 7, 5, 6, 30, 31, 30], moved.Select(p => p.X));
        Assert.All(moved.Zip(letter), pair => Assert.Equal(pair.Second.Y, pair.First.Y));
    }

    [Fact]
    public void TopSideMovesUpAndDown()
    {
        PixelPoint[] box = [new(0, 0), new(0, 50), new(40, 50), new(40, 0)];

        Assert.False(OutlineSide.IsVertical(box, 3));
        Assert.Equal([new(0, -5), new(0, 50), new(40, 50), new(40, -5)], OutlineSide.Move(box, 3, dx: 9, dy: -5));
    }
}
