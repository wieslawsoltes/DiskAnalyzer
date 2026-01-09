namespace DiskAnalyzer.Services;

public interface ISystemInfoService
{
    IReadOnlyList<DriveInfoSummary> GetDrives();
}
