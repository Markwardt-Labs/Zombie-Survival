namespace Markwardt.ZombieSurvival;

/// <summary>The Locations page: every location the player has found, one compact line each, with Track for the compass and Archive to move it into the collapsed archive below the list. Up and down select a row, Enter or E tracks it, Delete archives or restores it. The base and outposts are managed on the Base page.</summary>
public sealed class LocationsPage(MenuContext context) : MenuPage(context)
{
    private static readonly Color connected = new(0.6f, 0.95f, 0.6f);

    private static readonly Color dimmed = new(0.5f, 0.47f, 0.44f);

    private readonly Dictionary<LocationId, PanelContainer> frames = [];

    private LocationId? selected;

    private bool archiveOpen;

    private IReadOnlyList<LocationId> order = [];

    private Dictionary<int, string> stages = [];

    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Locations;

    /// <summary>Gets the row the keys act on, or null.</summary>
    public LocationId? Selected => selected;

    /// <summary>Gets whether the archive is showing its locations.</summary>
    public bool ArchiveOpen => archiveOpen;

    /// <summary>Gets the ids the arrow keys walk through as of the last redraw, for automated runs.</summary>
    public IReadOnlyList<LocationId> KeyRows => order;

    /// <inheritdoc/>
    public override Control Build()
    {
        frames.Clear();
        stages = World.KnownPlaces().ToDictionary(p => p.Location.Id, p => p.Stage);
        List<LocationInfo> known = World.KnownLocations().ToList();
        IReadOnlyList<LocationSection> sections = LocationListModel.Sections(known, World.Locations.IsArchived);
        IReadOnlyList<LocationInfo> archived = LocationListModel.Archived(known, World.Locations.IsArchived);
        order = LocationListModel.KeyOrder(sections, archived, archiveOpen);
        if (selected is { } current && !order.Contains(current))
        {
            selected = null;
        }

        VBoxContainer page = Stack(4);
        page.AddChild(new LocationKeys(OnKey));
        if (known.Count == 0)
        {
            page.AddChild(MenuTheme.Paragraph("Papers in desks, shelves and cabinets, maps and the people you meet tell where things are. What you find is listed here.", 11, MenuTheme.Muted));
            return page;
        }

        if (GameSettings.Current.ShowKeyHints)
        {
            page.AddChild(UiKit.Label($"{KeyBindings.Label(GameInput.Up)} / {KeyBindings.Label(GameInput.Down)} select     Enter track     Delete archive or restore", 10, MenuTheme.Faint));
        }

        if (sections.Count == 0)
        {
            page.AddChild(MenuTheme.Paragraph("Everything you found is archived. Open the archive below to bring a location back.", 11, MenuTheme.Muted));
        }

        foreach (LocationSection section in sections)
        {
            page.AddChild(Heading(section.Title));
            VBoxContainer rows = Stack(2);
            foreach (LocationInfo info in section.Rows)
            {
                rows.AddChild(Row(info, false));
            }

            page.AddChild(rows);
        }

        if (archived.Count > 0)
        {
            page.AddChild(new HSeparator());
            page.AddChild(ArchiveHeader(archived.Count));
            if (archiveOpen)
            {
                VBoxContainer rows = Stack(2);
                foreach (LocationInfo info in archived)
                {
                    rows.AddChild(Row(info, true));
                }

                page.AddChild(rows);
            }
        }

        Callable.From(ShowSelected).CallDeferred();
        return page;
    }

    /// <summary>Selects a row, as a click on it does.</summary>
    public void Select(LocationId? id)
    {
        selected = id;
        foreach ((LocationId key, PanelContainer frame) in frames)
        {
            frame.AddThemeStyleboxOverride("panel", FrameBox(key == id));
        }

        ShowSelected();
    }

    /// <summary>Opens or closes the archive.</summary>
    public void ToggleArchive()
    {
        archiveOpen = !archiveOpen;
        Refresh();
    }

    /// <summary>Moves a location into the archive, or out of it, and moves the selection on to the next row.</summary>
    public void Archive(LocationId id, bool archive)
    {
        IReadOnlyList<LocationId> before = order;
        if (archive)
        {
            World.ArchiveLocation(id);
        }
        else
        {
            World.RestoreLocation(id);
        }

        selected = LocationListModel.AfterRemoval(before, order.Where(i => i != id).ToList(), id);
        Select(selected);
    }

    /// <summary>Handles a key of the list: up and down move the selection, Enter or the interact key tracks or untracks, Delete archives or restores, and the same keys open and close the archive on its heading. Returns whether the key was used.</summary>
    public bool OnKey(InputEventKey key)
    {
        if (key.IsActionPressed(GameInput.Up, true) || key.IsActionPressed(GameInput.Down, true))
        {
            Select(LocationListModel.Neighbour(order, selected, key.IsActionPressed(GameInput.Up, true) ? -1 : 1));
            return true;
        }

        if (selected is not { } id)
        {
            return false;
        }

        bool header = id == LocationListModel.HeaderId;
        if (key.PhysicalKeycode is Key.Enter or Key.KpEnter || key.IsActionPressed(GameInput.Interact))
        {
            if (header)
            {
                ToggleArchive();
            }
            else if (!World.Locations.IsArchived(id))
            {
                World.Track(World.Tracked == id ? null : id);
            }

            return true;
        }

        if (key.PhysicalKeycode is Key.Delete or Key.Backspace && !header && LocationListModel.CanArchive(id))
        {
            Archive(id, !World.Locations.IsArchived(id));
            return true;
        }

        return false;
    }

    private static StyleBoxFlat FrameBox(bool selectedRow)
    {
        StyleBoxFlat box = new() { BgColor = selectedRow ? MenuTheme.Brass.WithAlpha(0.16f) : Colors.Transparent, ContentMarginLeft = 2f, ContentMarginRight = 2f, ContentMarginTop = 0f, ContentMarginBottom = 0f };
        if (selectedRow)
        {
            box.BorderColor = MenuTheme.Brass.WithAlpha(0.5f);
            box.BorderWidthLeft = 1;
        }

        return box;
    }

    private static Control Heading(string title)
        => UiKit.Label(title, 13, MenuTheme.Brass, true);

    private Control ArchiveHeader(int count)
    {
        Button header = new() { Text = LocationListModel.ArchiveTitle(count), Icon = MenuTheme.Chevron(archiveOpen), Flat = true, Alignment = HorizontalAlignment.Left, FocusMode = UiKit.PageFocus(), CustomMinimumSize = new Vector2(0, UiText.ButtonHeight(20)), TooltipText = archiveOpen ? "Hide the archived locations" : "Show the archived locations" };
        UiKit.SetSize(header, 13);
        header.AddThemeColorOverride("font_color", MenuTheme.Muted);
        header.AddThemeColorOverride("font_hover_color", MenuTheme.Brass);
        header.AddThemeColorOverride("font_pressed_color", MenuTheme.Brass);
        header.AddThemeConstantOverride("h_separation", 4);
        header.Pressed += () =>
        {
            selected = LocationListModel.HeaderId;
            ToggleArchive();
        };
        PanelContainer frame = new();
        frame.AddThemeStyleboxOverride("panel", FrameBox(selected == LocationListModel.HeaderId));
        frame.AddChild(header);
        frames[LocationListModel.HeaderId] = frame;
        return frame;
    }

    // One location on one line: the arrow of the tracked one, the kind icon, the name, where it is as a muted column, a status and the buttons. A compact page puts where it is under the name.
    private PanelContainer Row(LocationInfo info, bool archived)
    {
        bool tracking = World.Tracked == info.Id;
        (string place, string? status, Color? statusColor, Color? nameColor, string? tooltip) = Describe(info);
        Color nameTint = archived ? dimmed : nameColor ?? (tracking ? MenuTheme.Brass : MenuTheme.Text);
        Color placeTint = archived ? MenuTheme.Faint : MenuTheme.Muted;
        PanelContainer frame = new() { MouseFilter = Control.MouseFilterEnum.Stop };
        frame.AddThemeStyleboxOverride("panel", FrameBox(selected == info.Id));
        LocationId id = info.Id;
        frame.GuiInput += input =>
        {
            if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                Select(id);
            }
        };
        frames[id] = frame;
        HBoxContainer line = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        line.AddThemeConstantOverride("separation", (int)LocationsLayout.Gap);
        line.AddChild(MenuTheme.TrackMark(tracking));
        TextureRect icon = new() { Texture = MenuIcons.Named(info.Id.Kind.ToString().ToLowerInvariant()), CustomMinimumSize = new Vector2(LocationsLayout.IconWidth, LocationsLayout.IconWidth), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore, Modulate = archived ? new Color(1f, 1f, 1f, 0.5f) : Colors.White };
        line.AddChild(icon);
        Label name = UiKit.Label(info.Name, 13, nameTint);
        name.ClipText = true;
        name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        name.TooltipText = tooltip ?? string.Empty;
        name.MouseFilter = tooltip != null ? Control.MouseFilterEnum.Pass : Control.MouseFilterEnum.Ignore;
        Label where = UiKit.Label(place, 10, placeTint);
        where.ClipText = true;
        where.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        where.TooltipText = place;
        where.MouseFilter = Control.MouseFilterEnum.Pass;
        if (LocationsLayout.StatusBeside(MenuMetrics.Compact))
        {
            name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            name.SizeFlagsStretchRatio = 2f;
            name.CustomMinimumSize = new Vector2(LocationsLayout.TextMinimum, 0);
            where.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            where.SizeFlagsStretchRatio = 3f;
            where.CustomMinimumSize = new Vector2(LocationsLayout.TextMinimum, 0);
            line.AddChild(name);
            line.AddChild(where);
        }
        else
        {
            VBoxContainer text = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(LocationsLayout.TextMinimum, 0), MouseFilter = Control.MouseFilterEnum.Ignore };
            text.AddThemeConstantOverride("separation", -1);
            if (status != null && !archived)
            {
                // The status shares the name's line, so the place below keeps the whole width of the column.
                HBoxContainer top = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
                top.AddThemeConstantOverride("separation", (int)LocationsLayout.Gap);
                name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                top.AddChild(name);
                top.AddChild(UiKit.Label(status, 10, statusColor ?? MenuTheme.Muted));
                text.AddChild(top);
            }
            else
            {
                text.AddChild(name);
            }

            text.AddChild(where);
            line.AddChild(text);
        }

        if (status != null && !archived && LocationsLayout.StatusBeside(MenuMetrics.Compact))
        {
            line.AddChild(UiKit.Label(status, 10, statusColor ?? MenuTheme.Muted));
        }

        if (!archived)
        {
            Button track = UiKit.Button(tracking ? "Untrack" : "Track", () => World.Track(tracking ? null : id), (int)LocationsLayout.ButtonWidth, 20);
            track.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
            track.TooltipText = tracking ? "Stop pointing the compass here" : "Point the compass here";
            line.AddChild(track);
        }

        if (LocationListModel.CanArchive(id))
        {
            Button move = UiKit.Button(archived ? "Restore" : "Archive", () => Archive(id, !archived), (int)LocationsLayout.ArchiveWidth, 20);
            move.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
            move.TooltipText = archived ? "Put it back in the list" : "Move it to the archive, below the list";
            line.AddChild(move);
        }

        frame.AddChild(line);
        return frame;
    }

    // Where it is, what is going on there, and what its name is colored by.
    private (string Place, string? Status, Color? StatusColor, Color? NameColor, string? Tooltip) Describe(LocationInfo info)
    {
        string where = World.LocationWhere(info);
        switch (info.Id.Kind)
        {
            case LocationKind.Source:
                SourceDef def = SourceCatalog.Of((SourceKind)info.Id.Value);
                bool isConnected = World.Campaign.IsConnected(def.Kind);
                bool guarded = World.Elites.Guarded(def.Kind);
                bool held = World.HostileCamps.Control(def.District);
                string status = isConnected ? "Connected" : guarded ? "Guarded by an elite" : held ? "Held by enemy survivors" : "Not connected";
                return (where, status, isConnected ? connected : guarded || held ? MenuTheme.Blood : MenuTheme.Muted, isConnected ? connected : MenuTheme.Text, def.Unlocks);
            case LocationKind.Specialist:
                return ($"{SpecialistCatalog.Job((Specialist)info.Id.Value)}. {where}", null, null, null, null);
            case LocationKind.Place:
                string stage = stages.GetValueOrDefault(info.Id.Value, RumorCatalog.Told);
                SpecialLocation? location = SpecialCatalog.All.FirstOrDefault(l => l.Id == info.Id.Value);
                string noun = info.Noun.Length > 0 ? char.ToUpperInvariant(info.Noun[0]) + info.Noun[1..] : string.Empty;
                return ($"{noun}, {where}", null, null, stage == RumorCatalog.Met ? MenuTheme.Text : MenuTheme.Brass, stage != RumorCatalog.Told ? location?.Summary : null);
            case LocationKind.Base:
                return ("Your base", null, null, null, null);
            case LocationKind.Outpost:
                return ($"Outpost, {where}", null, null, null, null);
            case LocationKind.Node:
                return (World.Campaign.Outposts.Contains(info.Id.Value) ? $"Outpost, {where}" : World.Campaign.Lost.Contains(info.Id.Value) ? $"Lost outpost, {where}" : $"Station, {where}", null, null, null, null);
            default:
                return (where, null, null, null, null);
        }
    }

    // The ScrollContainer of the menu is the parent of the page: keep the selected row in view when the keys move it.
    private void ShowSelected()
    {
        if (selected is { } id && frames.TryGetValue(id, out PanelContainer? frame) && GodotObject.IsInstanceValid(frame) && frame.IsInsideTree())
        {
            FindScroll(frame)?.EnsureControlVisible(frame);
        }
    }

    private static ScrollContainer? FindScroll(Node from)
    {
        Node? node = from.GetParent();
        while (node != null && node is not ScrollContainer)
        {
            node = node.GetParent();
        }

        return node as ScrollContainer;
    }
}
