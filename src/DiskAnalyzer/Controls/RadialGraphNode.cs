using Avalonia.Media;

namespace DiskAnalyzer.Controls;

public sealed class RadialGraphNode
{
    public RadialGraphNode(string label, double value, Color color, IReadOnlyList<RadialGraphNode> children, object? tag = null)
    {
        Label = label;
        Value = value;
        Color = color;
        Children = children;
        Tag = tag;
    }

    public string Label { get; }

    public double Value { get; }

    public Color Color { get; }

    public IReadOnlyList<RadialGraphNode> Children { get; }

    public object? Tag { get; }
}
