// SPDX-License-Identifier: GPL-3.0-or-later
using Otis.Core.Imaging;
using Otis.Core.Projects;

namespace Otis.Core.Ink;

// Inside a highlight, ink is anything clearly darker or redder than the paper around it, so hairlines
// too light for InkDetector keep their own shape instead of being painted over.
public static class FaintInk
{
    private const int PaperRadius = 30;
    private const double PaperSigma = 10;
    private const int Context = 45;
    private const double BlurSigma = 0.7;
    private const float Darker = 26f;
    private const float RedOverBlue = 22f;
    private const float RedDarker = 6f;
    private const int SmallestPart = 6;

    public static BitGrid Within(RgbImage page, PixelRect area, BitGrid highlight)
    {
        var outer = page.Clip(new PixelRect(area.Left - Context, area.Top - Context, area.Right + Context, area.Bottom + Context));
        var image = page.Crop(outer);
        int w = image.Width, h = image.Height, n = w * h;
        var pixels = image.Pixels;
        float[] mean = new float[n], redOverBlue = new float[n];
        for (var i = 0; i < n; i++)
        {
            float r = pixels[i * 3], g = pixels[(i * 3) + 1], b = pixels[(i * 3) + 2];
            mean[i] = (r + g + b) / 3f;
            redOverBlue[i] = r - b;
        }

        // The brightest value within a radius wider than any pen stroke follows the paper and skips the ink.
        var paper = GaussianBlur.Apply(MaxFilter.Apply(mean, w, h, PaperRadius), w, h, PaperSigma);
        mean = GaussianBlur.Apply(mean, w, h, BlurSigma);
        redOverBlue = GaussianBlur.Apply(redOverBlue, w, h, BlurSigma);

        var ink = new BitGrid(highlight.Width, highlight.Height);
        for (var y = 0; y < highlight.Height; y++)
        {
            for (var x = 0; x < highlight.Width; x++)
            {
                if (!highlight[x, y])
                {
                    continue;
                }

                var i = ((y + area.Top - outer.Top) * w) + x + area.Left - outer.Left;
                var darker = paper[i] - mean[i];
                ink[x, y] = darker >= Darker || (redOverBlue[i] >= RedOverBlue && darker >= RedDarker);
            }
        }

        return WithoutSpecks(ink);
    }

    private static BitGrid WithoutSpecks(BitGrid grid)
    {
        var labels = ConnectedParts.Label(grid, out var count);
        var sizes = new int[count + 1];
        foreach (var label in labels)
        {
            sizes[label]++;
        }

        var result = new BitGrid(grid.Width, grid.Height);
        for (var y = 0; y < grid.Height; y++)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                var label = labels[(y * grid.Width) + x];
                result[x, y] = label != 0 && sizes[label] >= SmallestPart;
            }
        }

        return result;
    }
}
