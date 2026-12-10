namespace Markwardt.ZombieSurvival;

/// <summary>The in game menu: a stitched leather frame with a header that names the district, a strip of folder tabs and one page at a time. The world keeps running behind it.</summary>
public sealed partial class MenuShell : Control
{
    private readonly GameWorld world;

    private readonly Action close;

    private readonly Dictionary<MenuTab, MenuPage> pages = [];

    private readonly PanelContainer frame = new();

    private readonly VBoxContainer layout = new();

    private readonly Label district = UiKit.Label(string.Empty, 18, MenuTheme.Brass, true);

    private readonly Label place = UiKit.Label(string.Empty, 11, MenuTheme.Muted);

    private readonly Label clock = UiKit.Label(string.Empty, 12, MenuTheme.Text, false, HorizontalAlignment.Right);

    private readonly TextureRect clockIcon = MenuTheme.IconRect(MenuIcons.Named("sun"), 14);

    private readonly HBoxContainer weatherRow = new() { Alignment = BoxContainer.AlignmentMode.End };

    private readonly HBoxContainer tabStrip = new();

    private readonly PanelContainer paper = new();

    private readonly Control holder = new() { SizeFlagsVertical = SizeFlags.ExpandFill, SizeFlagsHorizontal = SizeFlags.ExpandFill, ClipContents = true };

    private readonly Label footer = UiKit.Label(string.Empty, 10, MenuTheme.Muted, false, HorizontalAlignment.Center);

    private MenuFit fit;

    private MenuTab tab;

    private bool keyFocus;

    private bool tabsCompact;

    private bool tabsOverflow;

    private int stripKey = int.MinValue;

    private int seenVersion;

    private float headerTimer;

    private string headerKey = string.Empty;

    private ScrollContainer? shellScroll;

    private bool scrollPending;

    private int shellScrollValue;

    /// <summary>Creates the menu on a tab. <paramref name="close"/> closes it again.</summary>
    public MenuShell(GameWorld world, GameHud hud, MenuTab start, Action close)
    {
        this.world = world;
        this.close = close;
        tab = world.IsUnlocked(start) ? start : MenuTab.Character;
        world.Discoveries.Visit(tab);
        seenVersion = world.Discoveries.Version;
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        ColorRect dim = new() { Color = new Color(0.01f, 0.008f, 0.012f, 0.62f), MouseFilter = MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(dim);
        frame.AddThemeStyleboxOverride("panel", MenuTheme.FrameBox(14));
        frame.Theme = UiKit.MenuButtons;
        frame.MouseFilter = MouseFilterEnum.Stop;
        AddChild(frame);
        layout.AddThemeConstantOverride("separation", 3);
        frame.AddChild(layout);
        layout.AddChild(BuildHeader());
        tabStrip.AddThemeConstantOverride("separation", 2);
        tabStrip.GuiInput += OnStripInput;
        layout.AddChild(tabStrip);
        paper.AddThemeStyleboxOverride("panel", MenuTheme.PaperBox(6));
        paper.SizeFlagsVertical = SizeFlags.ExpandFill;
        paper.AddChild(holder);
        layout.AddChild(paper);
        footer.CustomMinimumSize = new Vector2(0, 13);
        layout.AddChild(footer);
        MenuContext context = new(world, hud, this);
        foreach (MenuTab each in MenuTabs.Order)
        {
            pages[each] = Create(each, context);
        }

        ApplyFit();
        ApplyShort();
        Rebuild();
        UpdateHeader();
    }

    public override void _Ready()
        => UiKit.FadeIn(this);

    /// <summary>Gets the tab showing.</summary>
    public MenuTab Tab => tab;

    /// <summary>Gets whether the menu uses its compact layout.</summary>
    public bool Compact => fit.Compact;

    /// <summary>Gets whether the menu uses its short layout, with a one line header and no footer.</summary>
    public bool Short => fit.Short;

    /// <summary>Gets the width a page has for its content.</summary>
    public float PageWidth => MenuLayout.PageWidth(fit.Size.X);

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

    /// <summary>Gets the page of a tab.</summary>
    public MenuPage PageOf(MenuTab target)
        => pages[target];

    /// <summary>Gets the tabs the strip shows, for automated runs.</summary>
    public IEnumerable<Button> TabButtons => tabStrip.GetChildren().OfType<Button>();

    /// <summary>Gets the displayed district name, for automated runs.</summary>
    public string DistrictText => district.Text;

    /// <summary>Gets the displayed place line, for automated runs.</summary>
    public string PlaceText => place.Text;

    /// <summary>Shows a tab and remembers it as the last one used.</summary>
    public void Select(MenuTab next)
    {
        if (!world.IsUnlocked(next))
        {
            return;
        }

        world.Discoveries.Visit(next);
        if (next != tab)
        {
            tab = next;
            shellScrollValue = 0;
            shellScroll = null;
            scrollPending = false;
            keyFocus = false;
        }

        MenuMemory.Remember(tab);
        RebuildStrip();
        Rebuild();
    }

    /// <summary>Redraws the page that shows.</summary>
    public void Refresh()
        => Rebuild();

    /// <summary>Redraws the page when it is the one of a tab.</summary>
    public void RefreshIf(MenuTab target)
    {
        if (tab == target)
        {
            Rebuild();
        }
    }

    public override void _Process(double delta)
    {
        MenuFit next = MenuLayout.Fit(InterfaceLayer.LogicalOf(world.GetWindow()), 1f);
        if (next != fit)
        {
            bool compactChanged = next.Compact != fit.Compact;
            ApplyFit(next);
            if (compactChanged)
            {
                tabsOverflow = false;
                RebuildStrip();
                Rebuild();
            }
        }
        else if (frame.Size != next.Size)
        {
            // A control only grows with its content: after a live change of the interface size the frame has to be pulled back to the fitted size once the page is narrower again.
            frame.Size = next.Size;
        }

        int version = world.Discoveries.Version;
        if (version != seenVersion)
        {
            seenVersion = version;
            if (!world.IsUnlocked(tab))
            {
                tab = MenuTab.Character;
            }

            tabsOverflow = false;
            RebuildStrip();
            if (tab != MenuTab.Settings && !(pages[MenuTab.Character] is CharacterPage { Editing: true }))
            {
                Rebuild();
            }
        }

        int key = StripKey();
        if (key != stripKey)
        {
            tabsOverflow = false;
            RebuildStrip();
        }
        else if (!tabsCompact && !tabsOverflow && tabStrip.GetCombinedMinimumSize().X > fit.Size.X - 32f)
        {
            tabsOverflow = true;
            RebuildStrip();
        }

        headerTimer -= (float)delta;
        if (headerTimer <= 0f)
        {
            headerTimer = 0.25f;
            UpdateHeader();
        }

        if (world.Local.Dead)
        {
            close();
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton or InputEventMouseMotion)
        {
            keyFocus = false;
        }

        if (@event.IsActionPressed(GameInput.Menu))
        {
            GetViewport().SetInputAsHandled();
            close();
            return;
        }

        Control? focus = GetViewport().GuiGetFocusOwner();
        if (focus is LineEdit)
        {
            return;
        }

        if (@event.IsActionPressed(GameInput.Up) || @event.IsActionPressed(GameInput.Down) || @event.IsActionPressed("ui_up") || @event.IsActionPressed("ui_down"))
        {
            bool down = @event.IsActionPressed(GameInput.Down) || @event.IsActionPressed("ui_down");
            keyFocus = true;
            if (focus == null || !holder.IsAncestorOf(focus))
            {
                // The page is reachable without a mouse: the first press of an up or down key lands on its first control.
                if (FirstFocusable(holder) is { } first)
                {
                    GetViewport().SetInputAsHandled();
                    first.GrabFocus();
                }
            }
            else
            {
                GetViewport().SetInputAsHandled();
                (focus.FindValidFocusNeighbor(down ? Side.Bottom : Side.Top) ?? (down ? focus.FindNextValidFocus() : focus.FindPrevValidFocus()))?.GrabFocus();
            }

            return;
        }

        // A focused slider keeps the left and right keys to change its value.
        if (focus is HSlider)
        {
            return;
        }

        // Inside a grid of slots the left and right keys walk the row; at its end they turn the page as everywhere else.
        if (@event is InputEventKey && keyFocus && focus?.GetParent() is GridContainer grid && (@event.IsActionPressed(GameInput.Left) || @event.IsActionPressed(GameInput.Right)))
        {
            Control? next = focus.FindValidFocusNeighbor(@event.IsActionPressed(GameInput.Left) ? Side.Left : Side.Right);
            if (next != null && next.GetParent() == grid && Math.Abs(next.GlobalPosition.Y - focus.GlobalPosition.Y) < 1f)
            {
                GetViewport().SetInputAsHandled();
                next.GrabFocus();
                return;
            }
        }

        if (@event is InputEventKey && @event.IsActionPressed(GameInput.Left))
        {
            GetViewport().SetInputAsHandled();
            Select(MenuTabs.Step(tab, -1, Shown()));
        }
        else if (@event is InputEventKey && @event.IsActionPressed(GameInput.Right))
        {
            GetViewport().SetInputAsHandled();
            Select(MenuTabs.Step(tab, 1, Shown()));
        }
    }

    private static MenuPage Create(MenuTab target, MenuContext context)
        => target switch
        {
            MenuTab.Character => new CharacterPage(context),
            MenuTab.Inventory => new InventoryPage(context),
            MenuTab.Crafting => new CraftingPage(context),
            MenuTab.Skills => new SkillsPage(context),
            MenuTab.Journal => new JournalPage(context),
            MenuTab.Locations => new LocationsPage(context),
            MenuTab.People => new PeoplePage(context),
            MenuTab.Base => new BasePage(context),
            _ => new SettingsPage(context),
        };

    private static List<Control> Focusables(Node root)
        => root.FindChildren("*", "Control", true, false).OfType<Control>().Where(c => c.FocusMode == FocusModeEnum.All && c.IsVisibleInTree() && !(c is BaseButton { Disabled: true })).ToList();

    private static Control? FirstFocusable(Node root)
        => Focusables(root).FirstOrDefault();

    // A page redraws when something it shows changes, which frees the control the keys were on. The same place of the new page is focused at once, so a key pressed before the layout does not start again at the top; a page that could not take it yet is asked again once it has its layout.
    private async void RestoreFocus(int index)
    {
        FocusAt(index);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        if (GodotObject.IsInstanceValid(this) && keyFocus && GetViewport().GuiGetFocusOwner() == null)
        {
            FocusAt(index);
        }
    }

    private void FocusAt(int index)
    {
        List<Control> list = Focusables(holder);
        if (list.Count > 0)
        {
            list[Math.Min(index, list.Count - 1)].GrabFocus();
        }
    }

    private IReadOnlyList<MenuTab> Shown()
        => DiscoveryRules.VisibleTabs(world.Discoveries);

    private int StripKey()
        => HashCode.Combine(KeyBindings.Revision, GameSettings.Current.LargeText, GameSettings.Current.ShowKeyHints);

    private void OnStripInput(InputEvent input)
    {
        if (input is InputEventMouseButton { Pressed: true } button && button.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            AcceptEvent();
            Select(MenuTabs.Step(tab, button.ButtonIndex == MouseButton.WheelDown ? 1 : -1, Shown()));
        }
    }

    private void ApplyFit()
        => ApplyFit(MenuLayout.Fit(InterfaceLayer.LogicalOf(world.GetWindow()), 1f));

    private void ApplyFit(MenuFit next)
    {
        bool shortChanged = next.Short != fit.Short;
        fit = next;
        if (shortChanged)
        {
            ApplyShort();
        }

        frame.Position = next.Position;
        frame.CustomMinimumSize = Vector2.Zero;
        frame.Size = next.Size;
        frame.Scale = new Vector2(next.Scale, next.Scale);
    }

    private void ApplyShort()
    {
        place.Visible = !fit.Short;
        UiKit.SetSize(district, fit.Short ? 14 : 18);
        footer.Visible = GameSettings.Current.ShowKeyHints && !fit.Short;
        frame.AddThemeStyleboxOverride("panel", MenuTheme.FrameBox(fit.Short ? 10 : 14));
    }

    private Control BuildHeader()
    {
        PanelContainer strip = new();
        strip.AddThemeStyleboxOverride("panel", MenuTheme.HeaderBox());
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 10);
        VBoxContainer left = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        left.AddThemeConstantOverride("separation", -2);
        district.ClipText = true;
        district.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        place.ClipText = true;
        place.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        left.AddChild(district);
        left.AddChild(place);
        row.AddChild(left);
        VBoxContainer right = new() { SizeFlagsHorizontal = SizeFlags.ShrinkEnd };
        right.AddThemeConstantOverride("separation", 1);
        HBoxContainer time = new() { Alignment = BoxContainer.AlignmentMode.End };
        time.AddThemeConstantOverride("separation", 4);
        time.AddChild(clockIcon);
        time.AddChild(clock);
        right.AddChild(time);
        weatherRow.AddThemeConstantOverride("separation", 3);
        right.AddChild(weatherRow);
        row.AddChild(right);
        strip.AddChild(row);
        return strip;
    }

    private void UpdateHeader()
    {
        DayCycle cycle = world.Lighting.Cycle;
        MenuHeaderInfo info = MenuHeader.Describe(world.City, world.Local.Zone, cycle.Hour, world.DayNumber, world.ActiveEvent);
        string key = $"{info.District}|{info.Place}|{info.Clock}|{info.Day}|{info.Weather}|{cycle.Daylight > 0.3f}";
        if (key == headerKey)
        {
            return;
        }

        headerKey = key;
        district.Text = info.District;
        place.Text = info.Place;
        clock.Text = $"Day {info.Day}   {info.Clock}";
        clockIcon.Texture = MenuIcons.Named(cycle.Daylight > 0.3f ? "sun" : "moon");
        foreach (Node child in weatherRow.GetChildren())
        {
            weatherRow.RemoveChild(child);
            child.QueueFree();
        }

        if (info.Weather.Length > 0)
        {
            Color color = info.Weather == "Storm" ? new Color(0.5f, 0.65f, 0.9f) : info.Weather == "Cold snap" ? new Color(0.65f, 0.85f, 0.95f) : MenuTheme.Muted;
            weatherRow.AddChild(MenuTheme.IconRect(MenuIcons.Named("cloud"), 12));
            weatherRow.AddChild(MenuTheme.Badge(info.Weather, color));
        }
    }

    private void RebuildStrip()
    {
        stripKey = StripKey();
        tabsCompact = fit.Compact || tabsOverflow;
        foreach (Node child in tabStrip.GetChildren())
        {
            tabStrip.RemoveChild(child);
            child.QueueFree();
        }

        bool hints = GameSettings.Current.ShowKeyHints;
        foreach (MenuTab each in Shown())
        {
            MenuTab target = each;
            Button button = MenuTheme.TabButton(each, each == tab, tabsCompact, MenuTabs.Hint(each, name => KeyBindings.Label(name), hints), () => Select(target), world.Discoveries.IsFresh(each) && each != tab);
            button.MouseFilter = MouseFilterEnum.Pass;
            tabStrip.AddChild(button);
        }

        footer.Text = hints ? $"{KeyBindings.Label(GameInput.Menu)} close      {KeyBindings.Label(GameInput.Left)} / {KeyBindings.Label(GameInput.Right)} change page      Esc close" : string.Empty;
        footer.Visible = hints && !fit.Short;
    }

    private void Rebuild()
    {
        if (tabStrip.GetChildCount() == 0)
        {
            RebuildStrip();
        }

        // A page drawn again before its old offset came back still stands at the top, so the remembered offset is kept.
        if (!scrollPending && shellScroll != null && GodotObject.IsInstanceValid(shellScroll))
        {
            shellScrollValue = shellScroll.ScrollVertical;
        }

        Control? owner = IsInsideTree() ? GetViewport().GuiGetFocusOwner() : null;
        int focusIndex = keyFocus && owner != null && holder.IsAncestorOf(owner) ? Focusables(holder).IndexOf(owner) : -1;

        foreach (Node child in holder.GetChildren())
        {
            holder.RemoveChild(child);
            child.QueueFree();
        }

        shellScroll = null;
        MenuPage page = pages[tab];
        MenuMetrics.PageWidth = PageWidth;
        MenuMetrics.Compact = Compact;
        Control content;
        using (UiText.Begin())
        {
            try
            {
                content = page.Build();
            }
            finally
            {
                MenuMetrics.PageWidth = 0f;
                MenuMetrics.Compact = false;
            }

            UiText.Tighten(content);
        }

        if (page.OwnScroll)
        {
            content.SetAnchorsPreset(LayoutPreset.FullRect);
            holder.AddChild(content);
            if (focusIndex >= 0)
            {
                RestoreFocus(focusIndex);
            }

            return;
        }

        content.CustomMinimumSize = new Vector2(Math.Max(content.CustomMinimumSize.X, 0f), content.CustomMinimumSize.Y);
        content.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Auto, FollowFocus = true };
        scroll.SetAnchorsPreset(LayoutPreset.FullRect);

        // A little room on the right so values and buttons do not sit against the scroll bar.
        MarginContainer inset = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        inset.AddThemeConstantOverride("margin_right", (int)MenuMetrics.PageInset);
        inset.AddChild(content);
        scroll.AddChild(inset);
        holder.AddChild(scroll);
        shellScroll = scroll;
        if (shellScrollValue > 0)
        {
            RestoreScroll(scroll, shellScrollValue);
        }

        if (focusIndex >= 0)
        {
            RestoreFocus(focusIndex);
        }
    }

    // A redrawn page starts at the top; it goes back to where it was once it has its layout.
    private async void RestoreScroll(ScrollContainer scroll, int value)
    {
        scrollPending = true;
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        if (GodotObject.IsInstanceValid(this) && GodotObject.IsInstanceValid(scroll) && scroll == shellScroll)
        {
            scroll.ScrollVertical = value;
            scrollPending = false;
        }
    }
}
