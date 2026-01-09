using Avalonia.Media;

namespace DiskAnalyzer.Utilities;

public sealed class ColorPalette
{
    private static readonly double[] BaseHues = { 110, 145, 175, 210, 255, 310, 20, 60 };

    public Color GetColor(int depth, int index)
    {
        var hue = BaseHues[depth % BaseHues.Length] + index * 12;
        var saturation = 0.72 - Math.Min(depth * 0.06, 0.3);
        var lightness = 0.58 - Math.Min(depth * 0.05, 0.22);
        return ColorUtils.FromHsl(hue, saturation, lightness);
    }

    public Color GetMutedColor(int depth)
    {
        var hue = BaseHues[depth % BaseHues.Length];
        return ColorUtils.FromHsl(hue, 0.18, 0.35);
    }
}
