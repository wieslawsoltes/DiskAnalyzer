using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Rendering.Composition;

namespace DiskAnalyzer.Controls;

public sealed class RadialGraphVisualHandler : CompositionCustomVisualHandler
{
    private readonly Dictionary<uint, IImmutableBrush> _brushCache = new();
    private readonly Dictionary<(uint Color, double Thickness), ImmutablePen> _penCache = new();
    private RadialGraphScene? _scene;
    private TimeSpan? _animationStart;
    private double _animationProgress = 1;
    private readonly TimeSpan _animationDuration = TimeSpan.FromMilliseconds(720);

    public RadialGraphVisualHandler()
    {
    }

    public override void OnMessage(object message)
    {
        if (message is not RadialGraphScene scene)
            return;

        _scene = scene;
        if (scene.Animate)
        {
            _animationProgress = 0;
            _animationStart = CompositionNow;
            RegisterForNextAnimationFrameUpdate();
        }
        else
        {
            _animationProgress = 1;
            _animationStart = null;
        }

        Invalidate();
    }

    public override void OnAnimationFrameUpdate()
    {
        if (_scene == null || _animationStart == null)
            return;

        var elapsed = (CompositionNow - _animationStart.Value).TotalMilliseconds;
        var t = Math.Clamp(elapsed / _animationDuration.TotalMilliseconds, 0, 1);
        _animationProgress = EaseOutCubic(t);
        Invalidate();

        if (t < 1)
            RegisterForNextAnimationFrameUpdate();
        else
            _animationStart = null;
    }

    public override void OnRender(ImmediateDrawingContext drawingContext)
    {
        if (_scene == null || _scene.Segments.Count == 0)
            return;

        var center = new Point(EffectiveSize.X / 2, EffectiveSize.Y / 2);
        var progress = _animationProgress;

        var selectionColor = _scene.SelectionStrokeColor;
        var hoverColor = _scene.HoverStrokeColor;
        var separatorColor = _scene.SeparatorColor;

        foreach (var segment in _scene.Segments)
        {
            var sweep = segment.SweepAngle * progress;
            if (sweep <= 0.01)
                continue;

            DrawSegment(drawingContext, center, segment, sweep, separatorColor, selectionColor, hoverColor);
        }
    }

    private void DrawSegment(
        ImmediateDrawingContext drawingContext,
        Point center,
        RadialGraphSegment segment,
        double sweepAngle,
        Color separatorColor,
        Color selectionColor,
        Color hoverColor)
    {
        var ringThickness = Math.Max(1, segment.OuterRadius - segment.InnerRadius);
        var midRadius = segment.InnerRadius + ringThickness * 0.5;
        var startAngle = segment.StartAngle;

        if (separatorColor.A > 0)
        {
            var separatorPen = GetPen(separatorColor, ringThickness + 1.2);
            DrawArc(drawingContext, center, midRadius, startAngle, sweepAngle, separatorPen);
        }

        var fillPen = GetPen(segment.Fill, Math.Max(1, ringThickness - 1));
        DrawArc(drawingContext, center, midRadius, startAngle, sweepAngle, fillPen);

        if (segment.IsSelected)
        {
            var selectionPen = GetPen(selectionColor, ringThickness + _scene!.SelectionStrokeThickness * 2);
            DrawArc(drawingContext, center, midRadius, startAngle, sweepAngle, selectionPen);
        }
        else if (segment.IsHovered)
        {
            var hoverPen = GetPen(hoverColor, ringThickness + _scene!.HoverStrokeThickness * 2);
            DrawArc(drawingContext, center, midRadius, startAngle, sweepAngle, hoverPen);
        }
    }

    private void DrawArc(
        ImmediateDrawingContext drawingContext,
        Point center,
        double radius,
        double startAngle,
        double sweepAngle,
        ImmutablePen pen)
    {
        if (radius <= 0)
            return;

        var arcLength = Math.Abs(sweepAngle) * Math.PI / 180 * radius;
        var steps = Math.Max(4, (int)Math.Ceiling(arcLength / 6));
        var step = sweepAngle / steps;

        var angle = startAngle;
        var prev = PointOnCircle(center, radius, angle);

        for (var i = 1; i <= steps; i++)
        {
            angle = startAngle + step * i;
            var current = PointOnCircle(center, radius, angle);
            drawingContext.DrawLine(pen, prev, current);
            prev = current;
        }
    }

    private static Point PointOnCircle(Point center, double radius, double angle)
    {
        var radians = DegreesToRadians(angle);
        return new Point(
            center.X + radius * Math.Cos(radians),
            center.Y + radius * Math.Sin(radians));
    }

    private static double DegreesToRadians(double angle)
    {
        return (angle - 90) * Math.PI / 180;
    }

    private static double EaseOutCubic(double t)
    {
        var inv = 1 - t;
        return 1 - inv * inv * inv;
    }

    private IImmutableBrush GetBrush(Color color)
    {
        var key = color.ToUInt32();
        if (_brushCache.TryGetValue(key, out var brush))
            return brush;

        brush = new ImmutableSolidColorBrush(color);
        _brushCache[key] = brush;
        return brush;
    }

    private ImmutablePen GetPen(Color color, double thickness)
    {
        var key = (color.ToUInt32(), thickness);
        if (_penCache.TryGetValue(key, out var pen))
            return pen;

        pen = new ImmutablePen(GetBrush(color), thickness, null, PenLineCap.Flat, PenLineJoin.Round, 10);
        _penCache[key] = pen;
        return pen;
    }
}
