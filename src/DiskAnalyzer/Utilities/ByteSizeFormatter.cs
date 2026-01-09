using System.Globalization;

namespace DiskAnalyzer.Utilities;

public static class ByteSizeFormatter
{
    private static readonly string[] Units = { "B", "KB", "MB", "GB", "TB", "PB" };

    public static string Format(long bytes)
    {
        if (bytes <= 0)
            return "0 B";

        double size = bytes;
        var unit = 0;
        while (size >= 1024 && unit < Units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return string.Format(CultureInfo.InvariantCulture, "{0:0.##} {1}", size, Units[unit]);
    }

    public static string FormatBytes(long bytes)
    {
        return string.Format(CultureInfo.InvariantCulture, "{0:N0} B", bytes);
    }
}
