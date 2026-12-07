namespace Markwardt.ZombieSurvival;

/// <summary>A centered window over a dimmed screen whose content is rebuilt on demand.</summary>
public partial class ModalPanel : Control
{
    private readonly Func<ModalPanel, Control> build;

    private readonly string title;

    private readonly PanelContainer frame = UiKit.Frame(12);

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

    /// <summary>Gets the title.</summary>
    public string Title => title;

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
