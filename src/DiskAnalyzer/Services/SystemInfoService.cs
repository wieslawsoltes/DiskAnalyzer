namespace DiskAnalyzer.Services;

public sealed class SystemInfoService : ISystemInfoService
{
    public IReadOnlyList<DriveInfoSummary> GetDrives()
    {
        var results = new List<DriveInfoSummary>();

        foreach (var drive in DriveInfo.GetDrives())
        {
            try
            {
                if (!drive.IsReady)
                    continue;

                var label = string.IsNullOrWhiteSpace(drive.VolumeLabel)
                    ? drive.Name
                    : $"{drive.VolumeLabel} ({drive.Name.TrimEnd(Path.DirectorySeparatorChar)})";

                results.Add(new DriveInfoSummary(label, drive.RootDirectory.FullName, drive.TotalSize, drive.AvailableFreeSpace));
            }
            catch
            {
                continue;
            }
        }

        return results;
    }
}
