using DiskAnalyzer.Services;
using DiskAnalyzer.Utilities;

namespace DiskAnalyzer.ViewModels;

public sealed class DriveInfoViewModel
{
    public DriveInfoViewModel(DriveInfoSummary summary)
    {
        Label = summary.Label;
        RootPath = summary.RootPath;
        TotalSize = summary.TotalSize;
        FreeSpace = summary.FreeSpace;
    }

    public string Label { get; }

    public string RootPath { get; }

    public long TotalSize { get; }

    public long FreeSpace { get; }

    public string DisplayName => $"{Label} - {ByteSizeFormatter.Format(TotalSize)}";
}
