namespace Markwardt.ZombieSurvival;

/// <summary>The pause screen: the world dimmed behind a painted title, a column of plain buttons with a keyboard and gamepad focus, the key reminder beside it when the interface has room, and a short confirmation before leaving. The world keeps running like behind every panel.</summary>
public sealed partial class PauseMenu : Control
{
    private static readonly float buttonWidth = 172f;

    private static readonly float hintsWidth = 236f;

    private readonly GameWorld world;

    private readonly Action close;

    private readonly Action<string> choose;

    private readonly PanelContainer frame = new();

    private readonly HBoxContainer row = new();

    private readonly VBoxContainer left = new();

    private readonly VBoxContainer buttons = new();

    private readonly Control hints;

    private readonly Label where = UiKit.Label(string.Empty, 12, MenuTheme.Muted, false, HorizontalAlignment.Center);

    private readonly Theme plateTheme = BuildTheme();

    private Button? save;

    private bool confirming;

    private bool hosting;

    private bool placed;

    private float savedFor;

    private int appliedKey = int.MinValue;

    /// <summary>Creates the pause screen. <paramref name="close"/> resumes; <paramref name="choose"/> gets the name of a page of the game menu ("Character", "Game menu" or "Settings").</summary>
    public PauseMenu(GameWorld world, Action close, Action<string> choose)
    {
        this.world = world;
        this.close = close;
        this.choose = choose;
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        ColorRect dim = new() { Color = new Color(0.01f, 0.008f, 0.012f, 0.72f), MouseFilter = MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(dim);
        frame.Theme = plateTheme;
        frame.MouseFilter = MouseFilterEnum.Stop;
        frame.AddThemeStyleboxOverride("panel", MenuTheme.FrameBox(12));
        AddChild(frame);
        row.AddThemeConstantOverride("separation", 14);
        frame.AddChild(row);
        left.AddThemeConstantOverride("separation", 6);
        left.CustomMinimumSize = new Vector2(buttonWidth, 0f);
        row.AddChild(left);
        TextureRect title = new()
        {
            Texture = TitleArt.PaintWord("PAUSED", 4, new Color(0.95f, 0.78f, 0.3f), 3).ToTexture(),
            StretchMode = TextureRect.StretchModeEnum.KeepCentered,
            TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ShrinkCenter,
        };
        left.AddChild(title);
        where.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        where.CustomMinimumSize = new Vector2(buttonWidth, 0f);
        left.AddChild(where);
        buttons.AddThemeConstantOverride("separation", 4);
        left.AddChild(buttons);
        hints = BuildHints();
        row.AddChild(hints);
        ShowButtons();
        UpdateWhere();
    }

    /// <summary>Gets whether the leave confirmation is showing.</summary>
    public bool Confirming => confirming;

    /// <summary>Gets whether the view that lets others join is showing.</summary>
    public bool Hosting => hosting;

    /// <summary>Gets whether the key reminder is showing beside the buttons.</summary>
    public bool HintsShown => hints.Visible;

    /// <summary>Gets the buttons now on the screen, for automated runs.</summary>
    public IEnumerable<Button> Buttons => buttons.GetChildren().OfType<Button>();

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

    /// <summary>Gets the scale the frame is drawn at.</summary>
    public float FrameScale => frame.Scale.X;

    /// <summary>Gets how many pixels taller the frame wants to be than the interface allows, or zero.</summary>
    public float Overflow => Math.Max(0f, (frame.GetCombinedMinimumSize().Y * frame.Scale.Y) - (Size.Y - (PauseLayout.Margin * 2f)));

    /// <summary>Steps back from the leave confirmation or the join view to the buttons. Returns false when there was nothing to step back from.</summary>
    public bool Back()
    {
        if (!confirming && !hosting)
        {
            return false;
        }

        ShowButtons();
        return true;
    }

    /// <summary>Opens the leave confirmation, as the Leave to menu button does.</summary>
    public void AskLeave()
    {
        confirming = true;
        ClearButtons();
        Label question = UiKit.Label("Leave to the menu?", 15, MenuTheme.Brass, true, HorizontalAlignment.Center);
        question.CustomMinimumSize = new Vector2(buttonWidth, 0f);
        buttons.AddChild(question);
        Label text = MenuTheme.Paragraph(PauseLayout.LeaveText(world.IsHost), 12, MenuTheme.Muted);
        text.HorizontalAlignment = HorizontalAlignment.Center;
        buttons.AddChild(text);
        Button stay = AddButton("Stay", () => Back());
        AddButton("Leave", () => world.LeaveToMenu(), true);
        stay.GrabFocus();
        appliedKey = int.MinValue;
    }

    /// <summary>Opens the view that lets other players join this game, as its button does.</summary>
    public void ShowHosting()
        => ShowHosting(string.Empty);

    public override void _Ready()
    {
        UiKit.FadeIn(this);
        FocusFirst();
    }

    public override void _Process(double delta)
    {
        Vector2 logical = InterfaceLayer.LogicalOf(world.GetWindow());
        Vector2 withHints = Measure(true);
        Vector2 without = Measure(false);
        (bool wantHints, float scale) = PauseLayout.Choose(logical, withHints, without);
        wantHints &= !confirming && !hosting && GameSettings.Current.ShowKeyHints;
        if (!wantHints)
        {
            scale = UiScale.PanelScale(without, logical, 1f, PauseLayout.Margin * 2f);
        }

        int key = HashCode.Combine(wantHints, scale, logical, withHints, without);
        if (key != appliedKey || !placed)
        {
            appliedKey = key;
            placed = true;
            hints.Visible = wantHints;
            frame.Scale = new Vector2(scale, scale);
            frame.Size = frame.GetCombinedMinimumSize();
            frame.PivotOffset = Vector2.Zero;
            frame.Position = ((logical - (frame.Size * scale)) / 2f).Floor();
        }

        if (savedFor > 0f)
        {
            savedFor -= (float)delta;
            if (savedFor <= 0f && save != null && GodotObject.IsInstanceValid(save))
            {
                save.Text = PauseLayout.SaveLabel(false);
            }
        }

        UpdateWhere();
    }

    public override void _Input(InputEvent @event)
    {
        if (UiKit.InteractPresses(GetViewport(), @event))
        {
            return;
        }

        if (@event.IsActionPressed(GameInput.Up) || @event.IsActionPressed(GameInput.Down))
        {
            GetViewport().SetInputAsHandled();
            Step(@event.IsActionPressed(GameInput.Down) ? 1 : -1);
        }
    }

    private static Theme BuildTheme()
    {
        Theme built = new();
        int size = Accessibility.FontSize(15, GameSettings.Current.LargeText);
        built.SetFontSize("font_size", "Button", size);
        foreach (ButtonLook look in new[] { ButtonLook.Normal, ButtonLook.Hover, ButtonLook.Pressed, ButtonLook.Disabled })
        {
            built.SetStylebox(look.ToString().ToLowerInvariant(), "Button", MenuTheme.ButtonBox(look));
        }

        // A button reached with the keys looks like a hovered one but keeps the lit brass of a chosen one, so exactly one plate is lit at a time.
        built.SetStylebox("focus", "Button", MenuTheme.ButtonBox(ButtonLook.Selected));
        built.SetColor("font_focus_color", "Button", MenuTheme.Brass);
        return built;
    }

    private Vector2 Measure(bool withHints)
    {
        bool before = hints.Visible;
        hints.Visible = withHints && GameSettings.Current.ShowKeyHints && !confirming && !hosting;
        Vector2 size = frame.GetCombinedMinimumSize();
        hints.Visible = before;
        return size;
    }

    private Control BuildHints()
    {
        PanelContainer paper = new() { CustomMinimumSize = new Vector2(hintsWidth, 0f), MouseFilter = MouseFilterEnum.Ignore };
        paper.AddThemeStyleboxOverride("panel", MenuTheme.PaperBox(8));
        VBoxContainer box = new();
        box.AddThemeConstantOverride("separation", 4);
        box.AddChild(MenuTheme.SectionHeader("Keys"));
        foreach (string line in KeyBindings.PauseHints(name => KeyBindings.KeyName(KeyBindings.Table.Get(name, 0)), name => DiscoveryRules.ActionUnlocked(name, world.Discoveries)))
        {
            HFlowContainer flow = new() { CustomMinimumSize = new Vector2(hintsWidth - 20f, 0f), MouseFilter = MouseFilterEnum.Ignore };
            flow.AddThemeConstantOverride("h_separation", 12);
            flow.AddThemeConstantOverride("v_separation", 0);
            foreach (string part in line.Split("    ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                // A part is a name and its key; the pair stays together when the line wraps.
                int split = part.IndexOf("  ", StringComparison.Ordinal);
                HBoxContainer pair = new() { MouseFilter = MouseFilterEnum.Ignore };
                pair.AddThemeConstantOverride("separation", 4);
                pair.AddChild(UiKit.Label(split < 0 ? part : part[..split], 11, MenuTheme.Muted));
                if (split >= 0)
                {
                    pair.AddChild(UiKit.Label(part[(split + 2)..].Trim(), 11, MenuTheme.Brass));
                }

                flow.AddChild(pair);
            }

            box.AddChild(flow);
        }

        paper.AddChild(box);
        paper.Visible = GameSettings.Current.ShowKeyHints;
        return paper;
    }

    private void ClearButtons()
    {
        foreach (Node child in buttons.GetChildren())
        {
            buttons.RemoveChild(child);
            child.QueueFree();
        }

        save = null;
    }

    private void ShowButtons()
    {
        confirming = false;
        hosting = false;
        ClearButtons();
        AddButton("Resume", close);
        if (world.IsHost)
        {
            save = AddButton(PauseLayout.SaveLabel(false), Save);
            AddButton("Let others join", ShowHosting);
        }

        AddButton("Character", () => choose("Character"));
        AddButton("Game menu", () => choose("Game menu"));
        AddButton("Settings", () => choose("Settings"));
        AddButton("Leave to menu", AskLeave, true);
        appliedKey = int.MinValue;
        if (IsInsideTree())
        {
            FocusFirst();
        }
    }

    // The port field and the open button, or where to join and the button that closes the game again.
    private void ShowHosting(string problem)
    {
        if (!world.IsHost)
        {
            return;
        }

        hosting = true;
        ClearButtons();
        buttons.AddChild(UiKit.Label("Let others join", 15, MenuTheme.Brass, true, HorizontalAlignment.Center));
        bool open = world.AcceptingJoins;
        string text = open ? PauseLayout.JoinText(world.HostPort, IP.GetLocalAddresses(), world.Multiplayer.GetPeers().Length) : problem.Length > 0 ? problem : "Others on your network can join this game while you play.";
        Label info = MenuTheme.Paragraph(text, 12, problem.Length > 0 && !open ? MenuTheme.Blood.Lightened(0.3f) : MenuTheme.Muted);
        info.HorizontalAlignment = HorizontalAlignment.Center;
        info.CustomMinimumSize = new Vector2(buttonWidth, 0f);
        buttons.AddChild(info);
        Button first;
        if (open)
        {
            first = AddButton("Stop new joins", () =>
            {
                world.StopJoining();
                ShowHosting(string.Empty);
            });
        }
        else
        {
            LineEdit? port = null;
            if (world.HostPort == 0)
            {
                HBoxContainer line = new() { Alignment = BoxContainer.AlignmentMode.Center };
                line.AddChild(UiKit.Label("Port", 12, MenuTheme.Muted));
                port = new LineEdit { Text = GameSettings.Current.Port.ToString(System.Globalization.CultureInfo.InvariantCulture), MaxLength = 5, CustomMinimumSize = new Vector2(70f, 22f) };
                line.AddChild(port);
                buttons.AddChild(line);
            }

            first = AddButton("Open to others", () => Open(port?.Text));
        }

        AddButton("Back", () => Back());
        first.CallDeferred(Control.MethodName.GrabFocus);
        appliedKey = int.MinValue;
    }

    private void Open(string? typed)
    {
        GameSettings settings = GameSettings.Current;
        int port = typed == null ? world.HostPort : PauseLayout.PortOf(typed, settings.Port);
        bool opened = world.AllowJoining(port);
        if (opened && typed != null)
        {
            settings.Port = port;
            settings.Save();
        }

        ShowHosting(opened ? string.Empty : $"Port {port} cannot be used. Try another.");
    }

    private Button AddButton(string text, Action action, bool risky = false)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(buttonWidth, 24f), FocusMode = FocusModeEnum.All };
        button.Pressed += action;
        button.MouseEntered += () => button.GrabFocus();
        if (risky)
        {
            button.AddThemeColorOverride("font_color", new Color(0.92f, 0.55f, 0.48f));
        }

        buttons.AddChild(button);
        return button;
    }

    private void Save()
    {
        world.SaveGame();
        savedFor = 2f;
        if (save != null)
        {
            save.Text = PauseLayout.SaveLabel(true);
        }
    }

    private void FocusFirst()
        => Buttons.FirstOrDefault(b => !b.Disabled)?.CallDeferred(Control.MethodName.GrabFocus);

    private void Step(int direction)
    {
        List<Button> list = Buttons.Where(b => !b.Disabled).ToList();
        if (list.Count == 0)
        {
            return;
        }

        int index = list.FindIndex(b => b.HasFocus());
        list[index < 0 ? 0 : (index + direction + list.Count) % list.Count].GrabFocus();
    }

    private void UpdateWhere()
    {
        DayCycle cycle = world.Lighting.Cycle;
        MenuHeaderInfo info = MenuHeader.Describe(world.City, world.Local.Zone, cycle.Hour, world.DayNumber, world.ActiveEvent);
        string text = $"{info.District}   Day {info.Day}   {info.Clock}";
        if (where.Text != text)
        {
            where.Text = text;
        }
    }
}
