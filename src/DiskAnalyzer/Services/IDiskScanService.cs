using DiskAnalyzer.Models;

namespace DiskAnalyzer.Services;

public interface IDiskScanService
{
    Task<DiskItem> ScanAsync(string path, IProgress<ScanProgress>? progress, CancellationToken cancellationToken);
}
