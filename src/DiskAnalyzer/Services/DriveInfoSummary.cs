namespace DiskAnalyzer.Services;

public sealed record DriveInfoSummary(string Label, string RootPath, long TotalSize, long FreeSpace);
