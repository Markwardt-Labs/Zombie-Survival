namespace Markwardt.ZombieSurvival;

/// <summary>A centered window over a dimmed screen whose content is rebuilt on demand.</summary>
public sealed partial class ModalPanel : Control
{
    private static readonly float screenMargin = 8f;

    private readonly Func<ModalPanel, Control> build;

    private readonly string title;

    private readonly PanelContainer frame = UiKit.Frame(16);

    private readonly VBoxContainer layout = new();

    private Control? content;

    public ModalPanel(string title, Func<ModalPanel, Control> build, Action close)
    {
        this.title = title;
        this.build = build;
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        ColorRect dim = new() { Color = new Color(0, 0, 0, 0.55f), MouseFilter = MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(dim);
        CenterContainer center = new();
        center.SetAnchorsPreset(LayoutPreset.FullRect);
        center.MouseFilter = MouseFilterEnum.Ignore;
        AddChild(center);
        center.AddChild(frame);
        frame.AddChild(layout);
        layout.AddThemeConstantOverride("separation", 8);
        HBoxContainer header = new();
        header.AddChild(UiKit.Label(title, 16, UiKit.Accent, true));
        Control spacer = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        header.AddChild(spacer);
        header.AddChild(UiKit.Button("Close", close, 56, 22));
        layout.AddChild(header);
        layout.AddChild(new HSeparator());
        Refresh();
    }

    public override void _Ready()
        => UiKit.FadeIn(this);

    /// <summary>Gets the title.</summary>
    public string Title => title;

    /// <summary>Gets how many pixels taller the panel wants to be than the screen allows at its own size, or zero when it fits; the panel is drawn smaller than the interface scale when it does not.</summary>
    public float Overflow => Math.Max(0f, frame.GetCombinedMinimumSize().Y - (Size.Y - screenMargin));

    /// <summary>Gets where the frame is drawn in the view, in base canvas units, after scaling.</summary>
    public Rect2 ShownRect
    {
        get
        {
            Transform2D transform = frame.GetGlobalTransformWithCanvas();
            Vector2 a = transform * Vector2.Zero;
            Vector2 b = transform * frame.Size;
            return new Rect2(a, b - a);
        }
    }

    /// <summary>Returns the scale that makes a panel of a size fit an interface of a size (<see cref="InterfaceLayer.Logical"/>), never above one. The interface size setting is applied to the whole interface layer, so a panel only shrinks below it.</summary>
    public static float FitScale(Vector2 panel, Vector2 screen)
        => UiScale.PanelScale(panel, screen, 1f, screenMargin);

    public override void _Process(double delta)
    {
        Vector2 screen = Size;
        if (screen.X <= 0f || screen.Y <= 0f)
        {
            return;
        }

        Vector2 size = frame.GetCombinedMinimumSize();
        float scale = FitScale(size, screen);
        frame.Scale = new Vector2(scale, scale);
        if (!Mathf.IsEqualApprox(scale, 1f))
        {
            // The centering container is never smaller than the panel, so a tall panel starts at the top edge and has to be scaled about the interface centre.
            frame.PivotOffset = ((screen / 2f) - frame.Position - (size / 2f * scale)) / (1f - scale);
        }
    }

    /// <summary>Rebuilds the content from current state.</summary>
    public void Refresh()
    {
        if (content != null)
        {
            layout.RemoveChild(content);
            content.QueueFree();
        }

        content = build(this);
        layout.AddChild(content);
    }
}
