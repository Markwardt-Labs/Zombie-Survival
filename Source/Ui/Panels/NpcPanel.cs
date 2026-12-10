namespace Markwardt.ZombieSurvival;

/// <summary>What a panel view is given to build for: the width of the list, of the side column (zero when there is none) and whether the side column is beside the list.</summary>
/// <param name="Width">The width of the list.</param>
/// <param name="SideWidth">The width of the side column.</param>
/// <param name="Columns">Whether the side column is shown.</param>
public readonly record struct PanelArgs(float Width, float SideWidth, bool Columns);

/// <summary>What a panel view builds: the list, an optional side column, the line the speaker says, a summary for the foot of the panel and the rows the keys move over.</summary>
public sealed class PanelContent
{
    /// <summary>Gets or sets the list, which scrolls.</summary>
    public required Control Main { get; set; }

    /// <summary>Gets or sets the side column, or null.</summary>
    public Control? Side { get; set; }

    /// <summary>Gets or sets what the speaker says.</summary>
    public string Quote { get; set; } = string.Empty;

    /// <summary>Gets or sets the line at the foot of the panel.</summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>Gets or sets the color of the summary.</summary>
    public Color SummaryColor { get; set; } = MenuTheme.Muted;

    /// <summary>Gets the rows in the order the keys move over them.</summary>
    public List<PickRow> Rows { get; } = [];
}

/// <summary>The frame all panels of a person share: their portrait, name and trade on top with the line they say, the list of the panel in the middle with an optional side column, and a foot with a summary and the keys. It centres in the interface, fades in with a short slide, takes the keys and the mouse, and is rebuilt from the state of the world on <see cref="Refresh"/>. It never decides anything: its views run the choices of the conversation or the trade of the stall.</summary>
public sealed partial class NpcPanel : Control
{
    private static readonly float frameMargin = 8f;

    private static readonly float slideStart = 10f;

    private readonly DialogueSpeaker speaker;

    private readonly string cue;

    private readonly Func<PanelArgs, PanelContent> build;

    private readonly Action close;

    private readonly Vector2 wanted;

    private float contentHeight;

    private bool hasSide;

    private bool placed;

    private readonly Vector2 least;

    private readonly PanelContainer frame = UiKit.Frame((int)frameMargin);

    private readonly Label quote = UiKit.Label(string.Empty, 11, MenuTheme.Text);

    private readonly Label summary = UiKit.Label(string.Empty, 10, MenuTheme.Muted);

    private readonly HBoxContainer body = new() { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };

    private ScrollContainer? mainScroll;

    private List<PickRow> rows = [];

    private int selected;

    private float slide = slideStart;

    private float appliedInner = -1f;

    private int quoteSize = 11;

    private PanelFit fit;

    /// <summary>Creates a panel of a kind for a speaker. <paramref name="build"/> makes the content for a width and is called again on every refresh.</summary>
    public NpcPanel(DialogueSpeaker speaker, PanelKind kind, string cue, Vector2 wanted, Vector2 least, Func<PanelArgs, PanelContent> build, Action close)
    {
        this.speaker = speaker;
        this.cue = cue;
        this.wanted = wanted;
        this.least = least;
        this.build = build;
        this.close = close;
        Kind = kind;
        Name = $"{kind}Panel";
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        ColorRect dim = new() { Color = new Color(0f, 0f, 0f, 0.42f), MouseFilter = MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(dim);
        AddChild(frame);
        frame.MouseFilter = MouseFilterEnum.Stop;
        VBoxContainer layout = new() { MouseFilter = MouseFilterEnum.Ignore };
        layout.AddThemeConstantOverride("separation", 4);
        frame.AddChild(layout);
        layout.AddChild(Header());
        layout.AddChild(new ColorRect { Color = MenuTheme.Rust.WithAlpha(0.7f), CustomMinimumSize = new Vector2(0f, 1f), MouseFilter = MouseFilterEnum.Ignore });
        body.AddThemeConstantOverride("separation", 8);
        layout.AddChild(body);
        layout.AddChild(Foot());
        frame.Modulate = Colors.White;
    }

    /// <summary>Gets what the panel is for.</summary>
    public PanelKind Kind { get; }

    /// <summary>Gets or sets whether the panel is the stall of the wandering trader, which is bought from through the trade path.</summary>
    public bool Stall { get; init; }

    /// <summary>Gets the rows the keys move over, in order.</summary>
    public IReadOnlyList<PickRow> Rows => rows;

    /// <summary>Gets the index of the selected row.</summary>
    public int Selected => selected;

    /// <summary>Gets where the frame is drawn in the interface, in interface units.</summary>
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

    /// <summary>Gets the scale the frame is drawn at.</summary>
    public float FrameScale => frame.Scale.X;

    /// <summary>Gets the frame, for audits.</summary>
    public Control Frame => frame;

    public override void _Ready()
        => UiKit.FadeIn(this);

    public override void _Process(double delta)
    {
        Vector2 screen = Size;
        if (screen.X <= 0f || screen.Y <= 0f)
        {
            return;
        }

        // A list that is short does not leave a tall empty frame: the frame is as tall as its content wants, up to the wanted height.
        if (mainScroll != null && mainScroll.GetChildCount() > 0 && mainScroll.GetChild(0) is Control main)
        {
            contentHeight = main.GetChildren().OfType<Control>().Where(c => c.Visible).Select(c => c.Position.Y + c.Size.Y).DefaultIfEmpty(0f).Max();
        }

        float chrome = frame.GetCombinedMinimumSize().Y - body.GetCombinedMinimumSize().Y;
        float height = contentHeight > 0f ? Math.Clamp(chrome + contentHeight + 4f, hasSide ? 210f : least.Y, wanted.Y) : wanted.Y;
        fit = NpcPanelLayout.Fit(screen, new Vector2(wanted.X, height), least);
        slide = Mathf.MoveToward(slide, 0f, (float)delta * 90f);
        frame.Size = fit.Size;
        frame.Scale = new Vector2(fit.Scale, fit.Scale);
        frame.Position = fit.Position + new Vector2(0f, MathF.Round(slide));
        float inner = fit.Size.X - (frameMargin * 2f) - 4f;
        if (!Mathf.IsEqualApprox(inner, appliedInner))
        {
            appliedInner = inner;
            Refresh();
        }

        FitQuote();
    }

    private void FitQuote()
    {
        // The label has no width of its own until the first layout.
        if (quote.Size.X <= quote.CustomMinimumSize.X)
        {
            return;
        }

        Font font = quote.GetThemeFont("font");
        int usual = Accessibility.FontSize(UiText.Font(11), GameSettings.Current.LargeText);
        float height = font.GetMultilineStringSize(quote.Text, HorizontalAlignment.Left, quote.Size.X, usual).Y;
        (int size, int lines) = NpcPanelLayout.QuoteStyle((int)MathF.Round(height / font.GetHeight(usual)));
        if (size != quoteSize)
        {
            quoteSize = size;
            UiKit.SetSize(quote, size);
            quote.MaxLinesVisible = lines;
        }
    }

    /// <summary>Builds the content again from the state of the world, keeping the scroll position and the selected row.</summary>
    public void Refresh()
    {
        if (appliedInner < 0f)
        {
            return;
        }

        int position = mainScroll?.ScrollVertical ?? 0;
        foreach (Node child in body.GetChildren())
        {
            body.RemoveChild(child);
            child.QueueFree();
        }

        bool columns = NpcPanelLayout.Columns(appliedInner);
        (float goods, float side) = columns ? NpcPanelLayout.Split(appliedInner, 8f) : (appliedInner, 0f);
        PanelContent content = build(new PanelArgs(goods, side, columns));
        mainScroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(60f, 48f) };
        content.Main.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        mainScroll.AddChild(content.Main);
        hasSide = content.Side != null;
        body.AddChild(mainScroll);
        if (content.Side != null)
        {
            content.Side.CustomMinimumSize = new Vector2(side, 0f);
            content.Side.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
            body.AddChild(content.Side);
        }

        quote.Text = content.Quote;
        summary.Text = content.Summary;
        summary.AddThemeColorOverride("font_color", content.SummaryColor);
        rows = content.Rows;
        if (!placed && rows.Count > 0)
        {
            // The first row that can be taken starts selected, so the key at once does something.
            placed = true;
            selected = Math.Max(0, rows.FindIndex(r => r.Enabled));
        }

        selected = Math.Clamp(selected, 0, Math.Max(0, rows.Count - 1));
        for (int i = 0; i < rows.Count; i++)
        {
            int at = i;
            rows[i].Hovered = () => Select(at, false);
            rows[i].Lit = i == selected;
        }

        Callable.From(() =>
        {
            if (mainScroll != null && GodotObject.IsInstanceValid(mainScroll))
            {
                mainScroll.ScrollVertical = position;
            }
        }).CallDeferred();
    }

    /// <summary>Selects a row, scrolling the list to it when the keys moved the selection.</summary>
    public void Select(int index, bool scroll = true)
    {
        if (rows.Count == 0)
        {
            return;
        }

        selected = Math.Clamp(index, 0, rows.Count - 1);
        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].Lit = i == selected;
        }

        if (scroll && mainScroll != null && rows[selected].IsInsideTree() && mainScroll.IsAncestorOf(rows[selected]))
        {
            mainScroll.EnsureControlVisible(rows[selected]);
        }
    }

    /// <summary>Takes the row at a position, when it can be taken.</summary>
    public void Take(int index)
    {
        if (index < 0 || index >= rows.Count)
        {
            return;
        }

        Select(index);
        if (rows[index].Enabled)
        {
            rows[index].Use?.Invoke();
        }
    }

    /// <summary>Closes the panel through the owner.</summary>
    public void Close()
        => close();

    public override void _Input(InputEvent @event)
    {
        // Taken before anything runs: leaving or taking a row can remove the panel from the tree, which then has no viewport.
        Viewport viewport = GetViewport();
        if (!Visible || @event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }

        if (@event.IsActionPressed(GameInput.Pause))
        {
            close();
        }
        else if (key.PhysicalKeycode is >= Key.Key1 and <= Key.Key9)
        {
            Take((int)key.PhysicalKeycode - (int)Key.Key1);
        }
        else if (@event.IsActionPressed(GameInput.Interact) || key.PhysicalKeycode is Key.Space or Key.Enter or Key.KpEnter)
        {
            Take(selected);
        }
        else if (@event.IsActionPressed(GameInput.Up))
        {
            Select((selected - 1 + Math.Max(1, rows.Count)) % Math.Max(1, rows.Count));
        }
        else if (@event.IsActionPressed(GameInput.Down))
        {
            Select((selected + 1) % Math.Max(1, rows.Count));
        }
        else if (@event.IsActionPressed(GameInput.Menu) || @event.IsActionPressed(GameInput.Inventory) || @event.IsActionPressed(GameInput.Journal))
        {
            // The game menu does not open over a talk.
        }
        else
        {
            return;
        }

        viewport.SetInputAsHandled();
    }

    private Control Header()
    {
        HBoxContainer header = new() { MouseFilter = MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", 8);
        header.AddChild(new PanelPortrait(speaker.Look, new Vector2(NpcPanelLayout.PortraitWidth, 54f), 1.6f));
        VBoxContainer plate = new() { MouseFilter = MouseFilterEnum.Ignore, CustomMinimumSize = new Vector2(82f, 0f), SizeFlagsVertical = SizeFlags.ShrinkCenter };
        plate.AddThemeConstantOverride("separation", 1);
        plate.AddChild(PanelParts.Fit(speaker.Name, 14, MenuTheme.Brass, true));
        plate.AddChild(PanelParts.Fit(speaker.Title, 10, MenuTheme.Muted));
        plate.AddChild(PanelParts.Fit(Kind switch { PanelKind.Shop => "Trading", PanelKind.Craft => "Workbench", _ => "Services" }, 10, MenuTheme.Rust.Lightened(0.25f)));
        if (cue.Length > 0)
        {
            plate.AddChild(PanelParts.Fit(cue, 9, MenuTheme.Faint));
        }

        header.AddChild(plate);
        PanelContainer speech = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ShrinkCenter, MouseFilter = MouseFilterEnum.Ignore };
        speech.AddThemeStyleboxOverride("panel", MenuTheme.PaperBox(6));
        quote.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        quote.CustomMinimumSize = new Vector2(70f, 0f);
        quote.MaxLinesVisible = 3;
        quote.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        speech.AddChild(quote);
        header.AddChild(speech);
        Button closeButton = UiKit.Button("Close", () => close(), 48, 20);
        closeButton.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        header.AddChild(closeButton);
        return header;
    }

    private Control Foot()
    {
        HBoxContainer foot = new() { MouseFilter = MouseFilterEnum.Ignore };
        foot.AddThemeConstantOverride("separation", 8);
        summary.ClipText = true;
        summary.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        summary.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        summary.CustomMinimumSize = new Vector2(40f, 0f);
        foot.AddChild(summary);
        if (GameSettings.Current.ShowKeyHints)
        {
            Label hints = UiKit.Label($"{KeyBindings.Label(GameInput.Up)}/{KeyBindings.Label(GameInput.Down)} select   {KeyBindings.Label(GameInput.Interact)} take   Esc close", 9, MenuTheme.Faint, false, HorizontalAlignment.Right);
            // Not clipped: the hint keeps its whole width and the summary beside it gives way.
            hints.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
            foot.AddChild(hints);
        }

        // The corner pieces of the frame reach past its content margin, so the foot keeps clear of them.
        MarginContainer inset = new() { MouseFilter = MouseFilterEnum.Ignore };
        inset.AddThemeConstantOverride("margin_left", 5);
        inset.AddThemeConstantOverride("margin_right", 7);

        // Lifts the words clear of the groove of the frame, which runs 11 to 13 pixels in from its edge.
        inset.AddThemeConstantOverride("margin_bottom", 6);
        inset.AddChild(foot);
        return inset;
    }
}
