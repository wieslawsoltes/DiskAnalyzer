using DiskAnalyzer.Models;
using DiskAnalyzer.Utilities;

namespace DiskAnalyzer.ViewModels;

public sealed class DiskItemViewModelBuilder
{
    private const double MinFraction = 0.006;
    private const int MaxChildren = 80;
    private readonly ColorPalette _palette = new();

    public DiskItemViewModel Build(DiskItem root)
    {
        return BuildInternal(root, parent: null, depth: 0, index: 0);
    }

    private DiskItemViewModel BuildInternal(DiskItem item, DiskItemViewModel? parent, int depth, int index)
    {
        var childrenModels = BuildChildrenModels(item);
        var color = item.IsVirtual ? _palette.GetMutedColor(depth) : _palette.GetColor(depth, index);
        var children = new List<DiskItemViewModel>(childrenModels.Count);
        var viewModel = new DiskItemViewModel(item, parent, color, children);

        for (var i = 0; i < childrenModels.Count; i++)
        {
            var child = BuildInternal(childrenModels[i], viewModel, depth + 1, i);
            children.Add(child);
        }

        return viewModel;
    }

    private List<DiskItem> BuildChildrenModels(DiskItem item)
    {
        if (item.Children.Count == 0)
            return new List<DiskItem>();

        var ordered = item.Children.OrderByDescending(child => child.Size).ToList();
        var totalSize = item.Size > 0 ? item.Size : ordered.Sum(child => child.Size);

        var significant = new List<DiskItem>();
        long otherSize = 0;

        foreach (var child in ordered)
        {
            var fraction = totalSize == 0 ? 0 : (double)child.Size / totalSize;
            if ((fraction < MinFraction && ordered.Count > 8) || significant.Count >= MaxChildren)
            {
                otherSize += child.Size;
                continue;
            }

            significant.Add(child);
        }

        if (otherSize > 0)
        {
            var virtualItem = new DiskItem("smaller objects", "", isDirectory: true, isVirtual: true)
            {
                Size = otherSize
            };
            significant.Add(virtualItem);
        }

        return significant;
    }
}
