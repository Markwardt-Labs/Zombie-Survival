namespace Markwardt.ZombieSurvival;

/// <summary>A centered window over a dimmed screen whose content is rebuilt on demand.</summary>
public sealed partial class ModalPanel : Control
{
    private static readonly float screenMargin = 8f;

    /// <summary>The smallest scale a panel is shrunk to for width. Taller content scrolls instead of shrinking, and wider content scrolls sideways below this.</summary>
    public static readonly float MinimumScale = 0.85f;

    private static readonly float minimumScrollHeight = 80f;

    private static readonly float chromeWidth = 72f;

    private readonly Func<ModalPanel, Control> build;

    private readonly string title;

    private readonly PanelContainer frame = UiKit.Frame(16);

    private readonly VBoxContainer layout = new();

    private readonly ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Auto, VerticalScrollMode = ScrollContainer.ScrollMode.Auto };

    private readonly bool fit;

    private Control? content;

    /// <summary>Creates a panel. With <paramref name="fit"/> it never scrolls: the whole frame is drawn as small as the interface needs.</summary>
    public ModalPanel(string title, Func<ModalPanel, Control> build, Action close, bool fit = false)
    {
        this.title = title;
        this.build = build;
        this.fit = fit;
        if (fit)
        {
            scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
            scroll.VerticalScrollMode = ScrollContainer.ScrollMode.Disabled;
        }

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
        Button closeButton = UiKit.Button("Close", close, 56, 22);
        closeButton.FocusMode = FocusModeEnum.All;
        header.AddChild(closeButton);
        layout.AddChild(header);
        layout.AddChild(new HSeparator());
        scroll.FollowFocus = true;
        layout.AddChild(scroll);
        Refresh();
    }

    public override void _Ready()
        => UiKit.FadeIn(this);

    /// <summary>Gets the title.</summary>
    public string Title => title;

    /// <summary>Gets how many pixels taller the panel wants to be than the screen allows at its own size, or zero when it fits; the panel is drawn smaller than the interface scale when it does not.</summary>
    public float Overflow => Math.Max(0f, frame.GetCombinedMinimumSize().Y - (Size.Y - screenMargin));

    /// <summary>Gets the scale the frame is drawn at inside the interface, between <see cref="MinimumScale"/> and one.</summary>
    public float FrameScale => frame.Scale.X;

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

    /// <summary>Returns the scale that makes a panel of a size fit an interface of a size (<see cref="InterfaceLayer.Logical"/>), never above one and never below <see cref="MinimumScale"/>. The interface size setting is applied to the whole interface layer, so a panel only shrinks below it.</summary>
    public static float FitScale(Vector2 panel, Vector2 screen)
        => Math.Max(MinimumScale, UiScale.PanelScale(panel, screen, 1f, screenMargin));

    /// <summary>Returns the height the scrolling content area gets: all it wants when the panel fits, otherwise what is left of the interface height under the header, never under a small minimum.</summary>
    public static float ScrollRoom(float contentHeight, float chromeHeight, float screenHeight, float scale)
    {
        float room = ((screenHeight - screenMargin) / Math.Max(0.01f, scale)) - chromeHeight;
        return room >= contentHeight ? contentHeight : Math.Max(room, Math.Min(contentHeight, minimumScrollHeight));
    }

    /// <summary>Returns the size of the scrolling area for content of a size with some room. It is in whole pixels, so the measured chrome cannot drift from frame to frame, and what the content needs is rounded up: an area a fraction narrower than its content grows a sideways scroll bar that covers the bottom row.</summary>
    public static Vector2 ScrollSize(Vector2 content, float room, float roomWidth)
    {
        bool scrolls = room < content.Y;
        float width = Math.Min(MathF.Ceiling(content.X + (scrolls ? 10f : 0f)), MathF.Floor(roomWidth));
        return new Vector2(width, scrolls ? MathF.Floor(room) : MathF.Ceiling(room));
    }

    /// <summary>Returns the width the content of a panel can have at the interface size in use: the interface width less the margin, the frame and the scroll bar. Builders lower their fixed widths to it (<see cref="MenuMetrics.Fit"/>), so a small interface wraps text instead of clipping buttons.</summary>
    public static float ContentRoom()
        => Engine.GetMainLoop() is SceneTree tree ? ContentRoom(InterfaceLayer.LogicalOf(tree.Root)) : 0f;

    /// <summary>Returns the content width for an interface of a size.</summary>
    public static float ContentRoom(Vector2 logical)
        => Math.Max(240f, logical.X - screenMargin - chromeWidth);

    public override void _Process(double delta)
    {
        Vector2 screen = Size;
        if (screen.X <= 0f || screen.Y <= 0f)
        {
            return;
        }

        Vector2 size = frame.GetCombinedMinimumSize();
        float scale = fit ? UiScale.PanelScale(size, screen, 1f, screenMargin) : FitContent(screen) ?? FitScale(size, screen);
        frame.Scale = new Vector2(scale, scale);
        if (!Mathf.IsEqualApprox(scale, 1f))
        {
            // The centering container is never smaller than the panel, so a tall panel starts at the top edge and has to be scaled about the interface centre.
            frame.PivotOffset = ((screen / 2f) - frame.Position - (size / 2f * scale)) / (1f - scale);
        }
    }

    public override void _Input(InputEvent @event)
    {
        Viewport viewport = GetViewport();
        if (UiKit.InteractPresses(viewport, @event))
        {
            return;
        }

        Control? focus = viewport.GuiGetFocusOwner();
        if (focus is LineEdit || content == null)
        {
            return;
        }

        bool inside = focus != null && IsAncestorOf(focus);
        if (@event.IsActionPressed(GameInput.Up) || @event.IsActionPressed(GameInput.Down) || @event.IsActionPressed("ui_up") || @event.IsActionPressed("ui_down"))
        {
            if (inside)
            {
                viewport.SetInputAsHandled();
                FocusKeys.Step(focus!, @event.IsActionPressed(GameInput.Down) || @event.IsActionPressed("ui_down"));
            }
            else if (FocusKeys.Focusables(content).FirstOrDefault() is { } first)
            {
                viewport.SetInputAsHandled();
                first.GrabFocus();
            }
        }
        else if (inside && focus is not HSlider && (@event.IsActionPressed(GameInput.Left) || @event.IsActionPressed(GameInput.Right))
            && FocusKeys.RowNeighbor(focus!, @event.IsActionPressed(GameInput.Left)) is { } beside)
        {
            viewport.SetInputAsHandled();
            beside.GrabFocus();
        }
    }

    /// <summary>Rebuilds the content from current state, keeping the scroll position and the place of the focus.</summary>
    public void Refresh()
    {
        int position = scroll.ScrollVertical;
        Control? focused = IsInsideTree() ? GetViewport().GuiGetFocusOwner() : null;
        int place = focused != null && content != null && content.IsAncestorOf(focused) ? FocusKeys.Focusables(content).IndexOf(focused) : -1;
        if (content != null)
        {
            scroll.RemoveChild(content);
            content.QueueFree();
        }

        MenuMetrics.PageWidth = ContentRoom();
        try
        {
            content = build(this);
        }
        finally
        {
            MenuMetrics.PageWidth = 0f;
        }

        content.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        scroll.AddChild(content);
        scroll.CustomMinimumSize = new Vector2(0f, scroll.CustomMinimumSize.Y);
        Control rebuilt = content;
        Callable.From(() =>
        {
            scroll.ScrollVertical = position;
            if (place >= 0 && GodotObject.IsInstanceValid(rebuilt) && rebuilt.IsInsideTree() && FocusKeys.Focusables(rebuilt) is { Count: > 0 } found)
            {
                found[Math.Min(place, found.Count - 1)].GrabFocus();
            }
        }).CallDeferred();
    }

    // Tall content scrolls inside the frame at the chosen scale instead of shrinking the whole panel; only width shrinks it, down to the minimum scale.
    private float? FitContent(Vector2 screen)
    {
        if (content == null)
        {
            return null;
        }

        Vector2 want = content.GetCombinedMinimumSize();
        float chromeY = frame.GetCombinedMinimumSize().Y - scroll.GetCombinedMinimumSize().Y;
        float chromeX = frame.GetCombinedMinimumSize().X - scroll.GetCombinedMinimumSize().X;
        float scale = FitScale(new Vector2(want.X + chromeX, 1f), screen);
        float room = ScrollRoom(want.Y, chromeY, screen.Y, scale);
        float roomX = Math.Max(120f, ((screen.X - screenMargin) / scale) - chromeX);
        scroll.CustomMinimumSize = ScrollSize(want, room, roomX);
        return scale;
    }
}
