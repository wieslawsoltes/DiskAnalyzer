using System.Diagnostics;
using DiskAnalyzer.Models;

namespace DiskAnalyzer.Services;

public sealed class DiskScanService : IDiskScanService
{
    public Task<DiskItem> ScanAsync(string path, IProgress<ScanProgress>? progress, CancellationToken cancellationToken)
    {
        return Task.Run(() => ScanInternal(path, progress, cancellationToken), cancellationToken);
    }

    private static DiskItem ScanInternal(string path, IProgress<ScanProgress>? progress, CancellationToken cancellationToken)
    {
        var context = new ScanContext(progress);
        var root = ScanDirectory(path, context, cancellationToken);
        context.ReportFinal(path);
        return root;
    }

    private static DiskItem ScanDirectory(string path, ScanContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var name = Path.GetFileName(path);
        if (string.IsNullOrWhiteSpace(name))
            name = path;

        var directoryItem = new DiskItem(name, path, isDirectory: true);
        long totalSize = 0;

        IEnumerable<string> entries;
        try
        {
            var options = new EnumerationOptions
            {
                IgnoreInaccessible = true,
                RecurseSubdirectories = false,
                AttributesToSkip = FileAttributes.ReparsePoint
            };
            entries = Directory.EnumerateFileSystemEntries(path, "*", options);
        }
        catch
        {
            context.SkippedItems++;
            return directoryItem;
        }

        foreach (var entry in entries)
        {
            cancellationToken.ThrowIfCancellationRequested();

            FileAttributes attributes;
            try
            {
                attributes = File.GetAttributes(entry);
            }
            catch
            {
                context.SkippedItems++;
                continue;
            }

            if ((attributes & FileAttributes.ReparsePoint) != 0)
            {
                context.SkippedItems++;
                continue;
            }

            if ((attributes & FileAttributes.Directory) != 0)
            {
                var child = ScanDirectory(entry, context, cancellationToken);
                directoryItem.Children.Add(child);
                totalSize += child.Size;
            }
            else
            {
                var fileItem = new DiskItem(Path.GetFileName(entry), entry, isDirectory: false);
                fileItem.Size = GetFileSize(entry, context);
                directoryItem.Children.Add(fileItem);
                totalSize += fileItem.Size;
                context.BytesScanned += fileItem.Size;
            }

            context.ItemsScanned++;
            context.Report(entry);
        }

        directoryItem.Size = totalSize;
        return directoryItem;
    }

    private static long GetFileSize(string path, ScanContext context)
    {
        try
        {
            return new FileInfo(path).Length;
        }
        catch
        {
            context.SkippedItems++;
            return 0;
        }
    }

    private sealed class ScanContext
    {
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
        private readonly IProgress<ScanProgress>? _progress;

        public ScanContext(IProgress<ScanProgress>? progress)
        {
            _progress = progress;
        }

        public long ItemsScanned { get; set; }

        public long BytesScanned { get; set; }

        public long SkippedItems { get; set; }

        public void Report(string currentPath)
        {
            if (_progress == null)
                return;

            if (_stopwatch.ElapsedMilliseconds < 120)
                return;

            _stopwatch.Restart();
            _progress.Report(new ScanProgress(currentPath, ItemsScanned, BytesScanned, SkippedItems));
        }

        public void ReportFinal(string currentPath)
        {
            if (_progress == null)
                return;

            _progress.Report(new ScanProgress(currentPath, ItemsScanned, BytesScanned, SkippedItems));
        }
    }
}
