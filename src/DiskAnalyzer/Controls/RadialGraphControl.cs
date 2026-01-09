using System.Windows.Input;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.Rendering.Composition.Animations;

namespace DiskAnalyzer.Controls;

public sealed class RadialGraphControl : Control
{
    public static readonly StyledProperty<RadialGraphNode?> RootProperty =
        AvaloniaProperty.Register<RadialGraphControl, RadialGraphNode?>(nameof(Root));

    public static readonly StyledProperty<RadialGraphNode?> SelectedNodeProperty =
        AvaloniaProperty.Register<RadialGraphControl, RadialGraphNode?>(nameof(SelectedNode));

    public static readonly StyledProperty<int> MaxDepthProperty =
        AvaloniaProperty.Register<RadialGraphControl, int>(nameof(MaxDepth), 6);

    public static readonly StyledProperty<double> InnerHoleRatioProperty =
        AvaloniaProperty.Register<RadialGraphControl, double>(nameof(InnerHoleRatio), 0.18);

    public static readonly StyledProperty<double> OuterPaddingProperty =
        AvaloniaProperty.Register<RadialGraphControl, double>(nameof(OuterPadding), 12);

    public static readonly StyledProperty<double> RingGapProperty =
        AvaloniaProperty.Register<RadialGraphControl, double>(nameof(RingGap), 2);

    public static readonly StyledProperty<double> SegmentGapProperty =
        AvaloniaProperty.Register<RadialGraphControl, double>(nameof(SegmentGap), 1.2);

    public static readonly StyledProperty<double> MinSweepAngleProperty =
        AvaloniaProperty.Register<RadialGraphControl, double>(nameof(MinSweepAngle), 0.8);

    public static readonly StyledProperty<Color> SeparatorColorProperty =
        AvaloniaProperty.Register<RadialGraphControl, Color>(nameof(SeparatorColor), Colors.Transparent);

    public static readonly StyledProperty<Color> SelectionStrokeColorProperty =
        AvaloniaProperty.Register<RadialGraphControl, Color>(nameof(SelectionStrokeColor), Colors.White);

    public static readonly StyledProperty<Color> HoverStrokeColorProperty =
        AvaloniaProperty.Register<RadialGraphControl, Color>(nameof(HoverStrokeColor), Colors.Gold);

    public static readonly StyledProperty<double> SelectionStrokeThicknessProperty =
        AvaloniaProperty.Register<RadialGraphControl, double>(nameof(SelectionStrokeThickness), 2);

    public static readonly StyledProperty<double> HoverStrokeThicknessProperty =
        AvaloniaProperty.Register<RadialGraphControl, double>(nameof(HoverStrokeThickness), 1.5);

    public static readonly StyledProperty<bool> AnimateOnDataChangedProperty =
        AvaloniaProperty.Register<RadialGraphControl, bool>(nameof(AnimateOnDataChanged), true);

    public static readonly StyledProperty<ICommand?> NodeInvokedCommandProperty =
        AvaloniaProperty.Register<RadialGraphControl, ICommand?>(nameof(NodeInvokedCommand));

    private readonly List<RadialGraphSegment> _segments = new();
    private RadialGraphNode? _hoveredNode;
    private CompositionCustomVisual? _visual;
    private RadialGraphVisualHandler? _handler;

    public RadialGraphNode? Root
    {
        get => GetValue(RootProperty);
        set => SetValue(RootProperty, value);
    }

    public RadialGraphNode? SelectedNode
    {
        get => GetValue(SelectedNodeProperty);
        set => SetValue(SelectedNodeProperty, value);
    }

    public int MaxDepth
    {
        get => GetValue(MaxDepthProperty);
        set => SetValue(MaxDepthProperty, value);
    }

    public double InnerHoleRatio
    {
        get => GetValue(InnerHoleRatioProperty);
        set => SetValue(InnerHoleRatioProperty, value);
    }

    public double OuterPadding
    {
        get => GetValue(OuterPaddingProperty);
        set => SetValue(OuterPaddingProperty, value);
    }

    public double RingGap
    {
        get => GetValue(RingGapProperty);
        set => SetValue(RingGapProperty, value);
    }

    public double SegmentGap
    {
        get => GetValue(SegmentGapProperty);
        set => SetValue(SegmentGapProperty, value);
    }

    public double MinSweepAngle
    {
        get => GetValue(MinSweepAngleProperty);
        set => SetValue(MinSweepAngleProperty, value);
    }

    public Color SeparatorColor
    {
        get => GetValue(SeparatorColorProperty);
        set => SetValue(SeparatorColorProperty, value);
    }

    public Color SelectionStrokeColor
    {
        get => GetValue(SelectionStrokeColorProperty);
        set => SetValue(SelectionStrokeColorProperty, value);
    }

    public Color HoverStrokeColor
    {
        get => GetValue(HoverStrokeColorProperty);
        set => SetValue(HoverStrokeColorProperty, value);
    }

    public double SelectionStrokeThickness
    {
        get => GetValue(SelectionStrokeThicknessProperty);
        set => SetValue(SelectionStrokeThicknessProperty, value);
    }

    public double HoverStrokeThickness
    {
        get => GetValue(HoverStrokeThicknessProperty);
        set => SetValue(HoverStrokeThicknessProperty, value);
    }

    public bool AnimateOnDataChanged
    {
        get => GetValue(AnimateOnDataChangedProperty);
        set => SetValue(AnimateOnDataChangedProperty, value);
    }

    public ICommand? NodeInvokedCommand
    {
        get => GetValue(NodeInvokedCommandProperty);
        set => SetValue(NodeInvokedCommandProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        EnsureCompositionVisual();
        UpdateScene(animate: true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        ElementComposition.SetElementChildVisual(this, null);
        _visual = null;
        _handler = null;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == RootProperty ||
            change.Property == MaxDepthProperty ||
            change.Property == InnerHoleRatioProperty ||
            change.Property == OuterPaddingProperty ||
            change.Property == RingGapProperty ||
            change.Property == SegmentGapProperty ||
            change.Property == MinSweepAngleProperty)
        {
            UpdateScene(AnimateOnDataChanged);
        }
        else if (change.Property == SelectedNodeProperty ||
                 change.Property == SeparatorColorProperty ||
                 change.Property == SelectionStrokeColorProperty ||
                 change.Property == HoverStrokeColorProperty ||
                 change.Property == SelectionStrokeThicknessProperty ||
                 change.Property == HoverStrokeThicknessProperty)
        {
            UpdateScene(animate: false);
        }
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateVisualSize();
        UpdateScene(animate: false);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        var node = HitTestNode(e.GetPosition(this));
        if (!ReferenceEquals(node, _hoveredNode))
        {
            _hoveredNode = node;
            UpdateScene(animate: false);
        }
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (_hoveredNode != null)
        {
            _hoveredNode = null;
            UpdateScene(animate: false);
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        var node = HitTestNode(e.GetPosition(this));
        if (node == null)
            return;

        SelectedNode = node;

        if (e.ClickCount >= 2 && NodeInvokedCommand?.CanExecute(node) == true)
        {
            NodeInvokedCommand.Execute(node);
            e.Handled = true;
        }
    }

    private void EnsureCompositionVisual()
    {
        if (_visual != null)
            return;

        var compositionVisual = ElementComposition.GetElementVisual(this);
        if (compositionVisual == null)
            return;

        _handler = new RadialGraphVisualHandler();
        _visual = compositionVisual.Compositor.CreateCustomVisual(_handler);
        UpdateVisualSize();
        ElementComposition.SetElementChildVisual(this, _visual);
    }

    private void UpdateVisualSize()
    {
        if (_visual == null)
            return;

        _visual.Size = new Vector(Bounds.Width, Bounds.Height);
        _visual.CenterPoint = new Vector3D(Bounds.Width / 2, Bounds.Height / 2, 0);
    }

    private void UpdateScene(bool animate)
    {
        if (_visual == null || _handler == null)
            return;

        var scene = BuildScene(animate);
        _visual.SendHandlerMessage(scene);

        if (animate)
            StartPulseAnimation();
    }

    private RadialGraphScene BuildScene(bool animate)
    {
        _segments.Clear();

        if (Root == null || Bounds.Width <= 0 || Bounds.Height <= 0)
            return new RadialGraphScene(Array.Empty<RadialGraphSegment>(), 0, 0, SeparatorColor,
                SelectionStrokeColor, HoverStrokeColor, SelectionStrokeThickness, HoverStrokeThickness, animate);

        var radius = Math.Min(Bounds.Width, Bounds.Height) * 0.5 - OuterPadding;
        radius = Math.Max(0, radius);

        var innerRatio = Math.Clamp(InnerHoleRatio, 0.05, 0.7);
        var innerRadius = radius * innerRatio;
        var ringCount = Math.Max(1, MaxDepth);
        var totalGap = RingGap * (ringCount - 1);
        var ringThickness = ringCount > 0 ? Math.Max(0, (radius - innerRadius - totalGap) / ringCount) : 0;

        var totalValue = Root.Value <= 0 ? 1 : Root.Value;
        var startAngle = 0.0;
        var sweepAngle = 360.0;

        AddSegments(Root, depth: 0, startAngle, sweepAngle, innerRadius, ringThickness, totalValue);

        return new RadialGraphScene(_segments.ToArray(), innerRadius, radius, SeparatorColor,
            SelectionStrokeColor, HoverStrokeColor, SelectionStrokeThickness, HoverStrokeThickness, animate);
    }

    private void AddSegments(
        RadialGraphNode node,
        int depth,
        double startAngle,
        double sweepAngle,
        double innerRadius,
        double ringThickness,
        double totalValue)
    {
        if (depth >= MaxDepth || node.Children.Count == 0)
            return;

        var ringInner = innerRadius + depth * (ringThickness + RingGap);
        var ringOuter = ringInner + ringThickness;
        if (ringOuter <= ringInner)
            return;

        var children = node.Children
            .OrderByDescending(child => child.Value)
            .ToList();

        var childTotal = children.Sum(child => child.Value);
        if (childTotal <= 0)
            childTotal = totalValue;

        var currentAngle = startAngle;
        foreach (var child in children)
        {
            var portion = child.Value / childTotal;
            var childSweep = sweepAngle * portion;
            if (childSweep <= 0)
            {
                currentAngle += childSweep;
                continue;
            }

            var gap = Math.Min(SegmentGap, childSweep * 0.4);
            var adjustedStart = currentAngle + gap * 0.5;
            var adjustedSweep = childSweep - gap;

            if (adjustedSweep >= MinSweepAngle)
            {
                var isSelected = ReferenceEquals(child, SelectedNode);
                var isHovered = ReferenceEquals(child, _hoveredNode);
                var normalizedStart = ((adjustedStart % 360) + 360) % 360;

                _segments.Add(new RadialGraphSegment(
                    child,
                    normalizedStart,
                    adjustedSweep,
                    ringInner,
                    ringOuter,
                    child.Color,
                    depth,
                    isSelected,
                    isHovered));

                AddSegments(child, depth + 1, currentAngle, childSweep, innerRadius, ringThickness, childTotal);
            }

            currentAngle += childSweep;
        }
    }

    private RadialGraphNode? HitTestNode(Point position)
    {
        if (_segments.Count == 0)
            return null;

        var center = new Point(Bounds.Width / 2, Bounds.Height / 2);
        var dx = position.X - center.X;
        var dy = position.Y - center.Y;
        var distance = Math.Sqrt(dx * dx + dy * dy);
        var angle = Math.Atan2(dy, dx) * 180 / Math.PI;
        var normalizedAngle = (angle + 450) % 360;

        foreach (var segment in _segments)
        {
            if (distance < segment.InnerRadius || distance > segment.OuterRadius)
                continue;

            if (IsAngleWithin(normalizedAngle, segment.StartAngle, segment.SweepAngle))
                return segment.Node;
        }

        return null;
    }

    private static bool IsAngleWithin(double angle, double startAngle, double sweep)
    {
        var endAngle = (startAngle + sweep) % 360;
        if (sweep >= 360)
            return true;

        if (startAngle <= endAngle)
            return angle >= startAngle && angle <= endAngle;

        return angle >= startAngle || angle <= endAngle;
    }

    private void StartPulseAnimation()
    {
        if (_visual == null)
            return;

        var compositor = _visual.Compositor;
        var opacityAnimation = compositor.CreateScalarKeyFrameAnimation();
        opacityAnimation.Duration = TimeSpan.FromMilliseconds(320);
        opacityAnimation.InsertKeyFrame(0f, 0f, new SplineEasing(0.2, 0, 0.2, 1));
        opacityAnimation.InsertKeyFrame(1f, 1f, new SplineEasing(0.2, 0, 0.2, 1));

        var scaleAnimation = compositor.CreateVector3DKeyFrameAnimation();
        scaleAnimation.Duration = TimeSpan.FromMilliseconds(700);
        scaleAnimation.InsertKeyFrame(0f, new Vector3D(0.96, 0.96, 1));
        scaleAnimation.InsertKeyFrame(1f, new Vector3D(1, 1, 1), new SplineEasing(0.2, 0, 0.1, 1));

        _visual.StartAnimation(nameof(CompositionVisual.Opacity), opacityAnimation);
        _visual.StartAnimation(nameof(CompositionVisual.Scale), scaleAnimation);
    }
}
