namespace Markwardt.ZombieSurvival;

/// <summary>A canvas layer for the interface that covers the whole window, letterbox bars included, and keeps one interface unit the same number of window pixels at every window size (<see cref="UiMetrics"/>). Everything goes into <see cref="Root"/>, whose size is the window in interface units.</summary>
public partial class InterfaceLayer : CanvasLayer
{
    private Vector2 appliedWindow;

    private float appliedSetting;

    private bool listening;

    /// <summary>Creates the layer with an empty root.</summary>
    public InterfaceLayer()
    {
        Root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore, Theme = UiKit.Theme };
        Root.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
        AddChild(Root);
    }

    /// <summary>Gets the control that fills the window; its size is <see cref="Logical"/>.</summary>
    public Control Root { get; }

    /// <summary>Gets the size of the interface in its own units, the whole window.</summary>
    public Vector2 Logical => Root.Size;

    /// <summary>Gets how many window pixels one interface unit covers.</summary>
    public float PixelScale { get; private set; } = UiMetrics.BaseUiScale;

    /// <summary>Returns the size of the interface in its own units for a window, with the current interface size setting.</summary>
    public static Vector2 LogicalOf(Window window)
    {
        Vector2 size = new(window.Size.X, window.Size.Y);
        Vector2 baseSize = BaseOf(window);
        return UiMetrics.Logical(size, UiMetrics.PixelScale(size, baseSize, UiScale.Factor));
    }

    public override void _EnterTree()
    {
        if (!listening)
        {
            listening = true;
            GetWindow().SizeChanged += Refit;
        }

        Refit();
    }

    public override void _ExitTree()
    {
        if (listening)
        {
            listening = false;
            GetWindow().SizeChanged -= Refit;
        }
    }

    public override void _Process(double delta)
        => Refit();

    private static Vector2 BaseOf(Window window)
        => window.ContentScaleSize.X > 0 && window.ContentScaleSize.Y > 0 ? new Vector2(window.ContentScaleSize.X, window.ContentScaleSize.Y) : UiMetrics.BaseSize;

    private void Refit()
    {
        Window window = GetWindow();
        Vector2 size = new(window.Size.X, window.Size.Y);
        float setting = UiScale.Factor;
        if (size == appliedWindow && Mathf.IsEqualApprox(setting, appliedSetting))
        {
            return;
        }

        appliedWindow = size;
        appliedSetting = setting;
        Vector2 baseSize = BaseOf(window);
        PixelScale = UiMetrics.PixelScale(size, baseSize, setting);
        float scale = UiMetrics.LayerScale(PixelScale, UiMetrics.Stretch(size, baseSize));
        Scale = new Vector2(scale, scale);
        UiKit.SetTooltipScale(scale);
        Root.Position = Vector2.Zero;
        Root.Size = UiMetrics.Logical(size, PixelScale);
    }
}
