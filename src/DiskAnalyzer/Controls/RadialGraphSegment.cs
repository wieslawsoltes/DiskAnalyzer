using Avalonia.Media;

namespace DiskAnalyzer.Controls;

public sealed class RadialGraphSegment
{
    public RadialGraphSegment(RadialGraphNode node, double startAngle, double sweepAngle,
        double innerRadius, double outerRadius, Color fill, int depth, bool isSelected, bool isHovered)
    {
        Node = node;
        StartAngle = startAngle;
        SweepAngle = sweepAngle;
        InnerRadius = innerRadius;
        OuterRadius = outerRadius;
        Fill = fill;
        Depth = depth;
        IsSelected = isSelected;
        IsHovered = isHovered;
    }

    public RadialGraphNode Node { get; }

    public double StartAngle { get; }

    public double SweepAngle { get; }

    public double InnerRadius { get; }

    public double OuterRadius { get; }

    public Color Fill { get; }

    public int Depth { get; }

    public bool IsSelected { get; }

    public bool IsHovered { get; }
}
