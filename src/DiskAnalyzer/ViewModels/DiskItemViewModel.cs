using Avalonia.Media;
using DiskAnalyzer.Models;
using DiskAnalyzer.Utilities;

namespace DiskAnalyzer.ViewModels;

public sealed class DiskItemViewModel
{
    public DiskItemViewModel(DiskItem model, DiskItemViewModel? parent, Color color, IReadOnlyList<DiskItemViewModel> children)
    {
        Model = model;
        Parent = parent;
        Color = color;
        Children = children;
        Brush = new SolidColorBrush(color);
    }

    public DiskItem Model { get; }

    public DiskItemViewModel? Parent { get; }

    public string Name => Model.Name;

    public string FullPath => Model.FullPath;

    public bool IsDirectory => Model.IsDirectory;

    public bool IsVirtual => Model.IsVirtual;

    public bool IsNavigable => IsDirectory && !IsVirtual;

    public long Size => Model.Size;

    public string SizeText => ByteSizeFormatter.Format(Size);

    public IReadOnlyList<DiskItemViewModel> Children { get; }

    public Color Color { get; }

    public IBrush Brush { get; }
}
