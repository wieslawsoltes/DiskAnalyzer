using DiskAnalyzer.Controls;

namespace DiskAnalyzer.ViewModels;

public sealed class RadialGraphNodeBuilder
{
    public RadialGraphNode Build(DiskItemViewModel root, out Dictionary<DiskItemViewModel, RadialGraphNode> map)
    {
        map = new Dictionary<DiskItemViewModel, RadialGraphNode>();
        return BuildInternal(root, map);
    }

    private static RadialGraphNode BuildInternal(DiskItemViewModel item, Dictionary<DiskItemViewModel, RadialGraphNode> map)
    {
        var children = new List<RadialGraphNode>(item.Children.Count);
        var node = new RadialGraphNode(item.Name, item.Size, item.Color, children, item);
        map[item] = node;

        foreach (var child in item.Children)
        {
            children.Add(BuildInternal(child, map));
        }

        return node;
    }
}
