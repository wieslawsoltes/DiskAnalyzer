namespace DiskAnalyzer.Models;

public sealed class DiskItem
{
    public DiskItem(string name, string fullPath, bool isDirectory, bool isVirtual = false)
    {
        Name = name;
        FullPath = fullPath;
        IsDirectory = isDirectory;
        IsVirtual = isVirtual;
    }

    public string Name { get; }

    public string FullPath { get; }

    public bool IsDirectory { get; }

    public bool IsVirtual { get; }

    public long Size { get; set; }

    public List<DiskItem> Children { get; } = new();
}
