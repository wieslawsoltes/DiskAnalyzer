namespace DiskAnalyzer.Services;

public sealed record ScanProgress(string CurrentPath, long ItemsScanned, long BytesScanned, long SkippedItems);
