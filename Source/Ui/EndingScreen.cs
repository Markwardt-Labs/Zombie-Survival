namespace Markwardt.ZombieSurvival;

/// <summary>The full screen epilogue after the final raid: a dark overlay, the title, the text rolling upward and two buttons.</summary>
public sealed partial class EndingScreen : Control
{
    private static readonly float viewTop = 62f;

    private static readonly float viewHeight = 230f;

    private static readonly float viewWidth = 480f;

    private static readonly float scrollSpeed = 24f;

    private readonly ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever };

    private readonly Button keepButton;

    private float position;

    private float fade;

    public EndingScreen(Epilogue epilogue, Action keepPlaying, Action toMenu)
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        Modulate = new Color(1, 1, 1, 0);
        SceneView picture = new(epilogue.Scene, epilogue.SceneSeed);
        picture.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(picture);
        ColorRect dim = new() { Color = new Color(0.02f, 0.015f, 0.03f, 0.6f), MouseFilter = MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(dim);
        DesignDock stage = new(DockAlign.Center, DockAlign.Center) { ShrinkToFit = true };
        AddChild(stage);
        Label title = UiKit.Label("THE LAST BROADCAST", 30, UiKit.Accent, true, HorizontalAlignment.Center);
        title.Position = new Vector2(0, 14);
        title.Size = new Vector2(640, 40);
        stage.AddChild(title);
        scroll.Position = new Vector2((640f - viewWidth) / 2f, viewTop);
        scroll.Size = new Vector2(viewWidth, viewHeight);
        scroll.AddChild(BuildContent(epilogue));
        stage.AddChild(scroll);
        stage.AddChild(Edge(viewTop, false));
        stage.AddChild(Edge(viewTop + viewHeight - 28f, true));
        Button keep = UiKit.Button("Keep playing", keepPlaying, 150, 30);
        keep.Position = new Vector2(150, 312);
        keep.FocusMode = FocusModeEnum.All;
        keepButton = keep;
        stage.AddChild(keep);
        Button menu = UiKit.Button("Return to menu", toMenu, 150, 30);
        menu.Position = new Vector2(340, 312);
        menu.FocusMode = FocusModeEnum.All;
        stage.AddChild(menu);
    }

    /// <summary>Gets how far the text has rolled, from 0 at the start to 1 at the end of the credits.</summary>
    public float Progress => MaxScroll <= 0f ? 1f : Math.Clamp(position / MaxScroll, 0f, 1f);

    private float MaxScroll => Math.Max(0f, (scroll.GetChild<Control>(0).GetCombinedMinimumSize().Y) - viewHeight);

    /// <summary>Jumps the text to a place, from 0 to 1, for automated runs.</summary>
    public void SeekTo(float fraction)
    {
        position = Math.Clamp(fraction, 0f, 1f) * MaxScroll;
        scroll.ScrollVertical = (int)position;
        fade = 1f;
        Modulate = Colors.White;
    }

    public override void _Ready()
        => keepButton.CallDeferred(Control.MethodName.GrabFocus);

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (fade < 1f)
        {
            fade = Math.Min(1f, fade + (dt / 1.5f));
            Modulate = new Color(1, 1, 1, fade);
            return;
        }

        if (Math.Abs(scroll.ScrollVertical - position) > 3f)
        {
            position = scroll.ScrollVertical;
        }

        position = Math.Min(MaxScroll, position + (scrollSpeed * dt));
        scroll.ScrollVertical = (int)position;
    }

    private static Control Edge(float top, bool bottom)
    {
        Gradient gradient = new();
        gradient.SetColor(0, new Color(0.02f, 0.015f, 0.03f, bottom ? 0f : 0.35f));
        gradient.SetColor(1, new Color(0.02f, 0.015f, 0.03f, bottom ? 0.35f : 0f));
        TextureRect edge = new()
        {
            Texture = new GradientTexture2D { Gradient = gradient, FillFrom = new Vector2(0, 0), FillTo = new Vector2(0, 1), Width = 4, Height = 28 },
            StretchMode = TextureRect.StretchModeEnum.Scale,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter = MouseFilterEnum.Ignore,
            Position = new Vector2(0, top),
            Size = new Vector2(640, 28),
        };
        return edge;
    }

    private static Control BuildContent(Epilogue epilogue)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(viewWidth, 0) };
        box.AddThemeConstantOverride("separation", 10);
        box.AddChild(new Control { CustomMinimumSize = new Vector2(0, viewHeight - 40f) });
        foreach (string line in epilogue.Lines)
        {
            box.AddChild(Wrapped(line, 14, UiKit.Text));
        }

        box.AddChild(new Control { CustomMinimumSize = new Vector2(0, 14) });
        box.AddChild(Wrapped(epilogue.Survivors, 15, UiKit.Accent));
        box.AddChild(new Control { CustomMinimumSize = new Vector2(0, 14) });
        box.AddChild(UiKit.Label("The final numbers", 13, UiKit.Muted, true, HorizontalAlignment.Center));
        GridContainer grid = new() { Columns = 2, SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter };
        grid.AddThemeConstantOverride("h_separation", 24);
        grid.AddThemeConstantOverride("v_separation", 2);
        foreach ((string label, string value) in epilogue.Stats)
        {
            Label name = UiKit.Label(label, 12, UiKit.Muted, false, HorizontalAlignment.Right);
            name.CustomMinimumSize = new Vector2(150, 0);
            grid.AddChild(name);
            grid.AddChild(UiKit.Label(value, 12, UiKit.Text));
        }

        box.AddChild(grid);
        box.AddChild(Wrapped(epilogue.Achievements, 13, UiKit.Accent));
        box.AddChild(new Control { CustomMinimumSize = new Vector2(0, 22) });
        foreach (string credit in epilogue.Credits)
        {
            box.AddChild(Wrapped(credit, 12, UiKit.Muted));
        }

        box.AddChild(new Control { CustomMinimumSize = new Vector2(0, viewHeight - 40f) });
        return box;
    }

    private static Label Wrapped(string text, int size, Color color)
    {
        Label label = UiKit.Label(text, size, color, false, HorizontalAlignment.Center);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(viewWidth, 0);
        return label;
    }
}
