using Avalonia.Media;

namespace DiskAnalyzer.Controls;

public sealed class RadialGraphScene
{
    public RadialGraphScene(
        IReadOnlyList<RadialGraphSegment> segments,
        double innerRadius,
        double outerRadius,
        Color separatorColor,
        Color selectionStrokeColor,
        Color hoverStrokeColor,
        double selectionStrokeThickness,
        double hoverStrokeThickness,
        bool animate)
    {
        Segments = segments;
        InnerRadius = innerRadius;
        OuterRadius = outerRadius;
        SeparatorColor = separatorColor;
        SelectionStrokeColor = selectionStrokeColor;
        HoverStrokeColor = hoverStrokeColor;
        SelectionStrokeThickness = selectionStrokeThickness;
        HoverStrokeThickness = hoverStrokeThickness;
        Animate = animate;
    }

    public IReadOnlyList<RadialGraphSegment> Segments { get; }

    public double InnerRadius { get; }

    public double OuterRadius { get; }

    public Color SeparatorColor { get; }

    public Color SelectionStrokeColor { get; }

    public Color HoverStrokeColor { get; }

    public double SelectionStrokeThickness { get; }

    public double HoverStrokeThickness { get; }

    public bool Animate { get; }
}
