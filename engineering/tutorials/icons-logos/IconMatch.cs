using System;
using System.Collections.Generic;
using System.Linq;

namespace GodviewGuides;

/// <summary>Compares a screen crop with reference icons taken from this PC's own apps. Pure code over BGRA pixels.</summary>
public static class IconMatch
{
    /// <summary>Icon pixels are kept, not a fingerprint, so they can be drawn on the background seen on screen.</summary>
    public sealed record Reference(string Name, byte[] Bgra, int Width, int Height);
    public sealed record Match(string? Name, double Score, double Margin);

    const int Grid = 14;
    public sealed record Print(float[] Cells, double Aspect);

    /// <summary>
    /// Draws the icon on a background, trims to the pixels that differ from it, then averages a 14x14 color grid.
    /// Trimming makes a crop that is a few pixels loose line up with its reference.
    /// Pass straight-alpha BGRA rows with no padding. Returns null for an empty or nearly invisible icon.
    /// </summary>
    public static Print? Describe(ReadOnlySpan<byte> bgra, int width, int height, (byte B, byte G, byte R) background)
    {
        if (width < 8 || height < 8 || bgra.Length < width * height * 4) return null;
        Span<float> behind = [background.B, background.G, background.R];
        var flat = new float[width * height * 3];
        int left = width, top = height, right = -1, bottom = -1;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int i = y * width + x;
                float a = bgra[i * 4 + 3] / 255f, most = 0;
                for (int c = 0; c < 3; c++)
                {
                    float v = flat[i * 3 + c] = a * bgra[i * 4 + c] + (1 - a) * behind[c];
                    most = Math.Max(most, Math.Abs(v - behind[c]));
                }
                if (most < 28) continue;
                left = Math.Min(left, x); right = Math.Max(right, x); top = Math.Min(top, y); bottom = Math.Max(bottom, y);
            }
        int w = right - left + 1, h = bottom - top + 1;
        if (w < 6 || h < 6) return null;
        var cells = new float[Grid * Grid * 3];
        for (int cy = 0; cy < Grid; cy++)
            for (int cx = 0; cx < Grid; cx++)
            {
                // 3x3 samples with bilinear reads give the same answer at 24 and 48 pixels.
                for (int s = 0; s < 9; s++)
                {
                    float fx = Math.Clamp(left + (cx + (s % 3 + .5f) / 3) * w / Grid - .5f, 0, width - 1);
                    float fy = Math.Clamp(top + (cy + (s / 3 + .5f) / 3) * h / Grid - .5f, 0, height - 1);
                    int x0 = (int)fx, y0 = (int)fy, x1 = Math.Min(x0 + 1, width - 1), y1 = Math.Min(y0 + 1, height - 1);
                    float dx = fx - x0, dy = fy - y0;
                    for (int c = 0; c < 3; c++)
                        cells[(cy * Grid + cx) * 3 + c] += (
                            (flat[(y0 * width + x0) * 3 + c] * (1 - dx) + flat[(y0 * width + x1) * 3 + c] * dx) * (1 - dy) +
                            (flat[(y1 * width + x0) * 3 + c] * (1 - dx) + flat[(y1 * width + x1) * 3 + c] * dx) * dy) / 9;
                }
            }
        return new(cells, (double)w / h);
    }

    /// <summary>1 is identical. Difference is measured against how much either icon varies, so faint icons are not all "similar".</summary>
    public static double Similarity(Print a, Print b)
    {
        double ratio = a.Aspect / b.Aspect;
        if (ratio is < .8 or > 1.25) return 0;
        double apart = 0, spread = 0;
        for (int c = 0; c < 3; c++)
        {
            double ma = 0, mb = 0;
            for (int i = c; i < a.Cells.Length; i += 3) { ma += a.Cells[i]; mb += b.Cells[i]; }
            ma /= Grid * Grid; mb /= Grid * Grid;
            for (int i = c; i < a.Cells.Length; i += 3)
            {
                double d = a.Cells[i] - b.Cells[i], va = a.Cells[i] - ma, vb = b.Cells[i] - mb;
                apart += d * d; spread += va * va + vb * vb;
            }
        }
        return spread <= 0 ? 0 : Math.Max(0, 1 - apart / spread);
    }

    /// <summary>Background estimate for an opaque screen crop: the median of its four corners.</summary>
    public static (byte B, byte G, byte R) Corners(ReadOnlySpan<byte> bgra, int width, int height)
    {
        int[] at = [0, (width - 1) * 4, (height - 1) * width * 4, (height * width - 1) * 4];
        var pick = new byte[3];
        for (int c = 0; c < 3; c++)
        {
            Span<byte> v = [bgra[at[0] + c], bgra[at[1] + c], bgra[at[2] + c], bgra[at[3] + c]];
            v.Sort();
            pick[c] = (byte)((v[1] + v[2]) / 2);
        }
        return (pick[0], pick[1], pick[2]);
    }

    /// <summary>Names an icon only when it is both good and clearly better than the runner-up.</summary>
    public static Match Best(ReadOnlySpan<byte> crop, int width, int height, IEnumerable<Reference> references, double minimum = .9, double margin = .1)
    {
        var behind = Corners(crop, width, height);
        if (Describe(crop, width, height, behind) is not { } seen) return new(null, 0, 0);
        // Several sizes of one app may be stored. Compare apps, not files.
        var ranked = references.GroupBy(r => r.Name)
            .Select(g => (Name: g.Key, Score: g.Max(r => Describe(r.Bgra, r.Width, r.Height, behind) is { } p ? Similarity(seen, p) : 0)))
            .OrderByDescending(x => x.Score).Take(2).ToArray();
        if (ranked.Length == 0) return new(null, 0, 0);
        double gap = ranked.Length == 1 ? ranked[0].Score : ranked[0].Score - ranked[1].Score;
        return new(ranked[0].Score >= minimum && gap >= margin ? ranked[0].Name : null, ranked[0].Score, gap);
    }
}
