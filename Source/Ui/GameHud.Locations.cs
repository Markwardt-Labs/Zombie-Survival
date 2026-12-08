namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private readonly CompassView compass = new();

    private readonly Label compassLabel = UiKit.Label(string.Empty, 10, UiKit.Accent, false, HorizontalAlignment.Right);

    private void BuildCompass()
    {
        topRight.AddChild(compass);
        compassLabel.Size = new Vector2(154, 14);
        topRight.AddChild(compassLabel);
        StackRightColumn();
    }

    /// <summary>Gets the angle of the compass needle, or null while it is hidden, for automated runs.</summary>
    public float? CompassAngle => compass.Angle;

    /// <summary>Gets the name shown under the compass, for automated runs.</summary>
    public string CompassText => compassLabel.Text;

    /// <summary>Points the compass at a direction with the name of the tracked source, or hides it with null.</summary>
    public void SetCompass(float? angle, string? name, LocationKind? kind = null)
    {
        compass.Point(angle, kind);
        compassLabel.Text = angle == null ? string.Empty : name ?? string.Empty;
    }

    /// <summary>Spreads a ring from the compass for a newly found location.</summary>
    public void PingCompass()
        => compass.Ping();

    // One known location: its kind icon, name and where it is, what is going on there, and the button that puts it on the compass or takes it off.
    private Control LocationRow(LocationInfo info, string? status = null, Color? statusColor = null, string? detail = null, Color? nameColor = null, string? tooltip = null)
    {
        bool tracking = world.Tracked == info.Id;
        HBoxContainer line = new();
        line.AddThemeConstantOverride("separation", (int)LocationsLayout.Gap);
        TextureRect icon = new() { Texture = MenuIcons.Named(LocationIcon(info.Id.Kind)), CustomMinimumSize = new Vector2(LocationsLayout.IconWidth, 16), StretchMode = TextureRect.StretchModeEnum.KeepCentered, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        line.AddChild(icon);
        VBoxContainer text = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(LocationsLayout.TextMinimum, 0) };
        text.AddThemeConstantOverride("separation", -1);
        Label name = UiKit.Label(info.Name, 13, nameColor ?? UiKit.Text);
        name.ClipText = true;
        name.TooltipText = tooltip ?? string.Empty;
        name.MouseFilter = Control.MouseFilterEnum.Pass;
        text.AddChild(name);
        Label where = UiKit.Label(detail ?? world.LocationWhere(info), 10, UiKit.Muted);
        where.ClipText = true;
        text.AddChild(where);
        line.AddChild(text);
        if (status != null)
        {
            Label state = UiKit.Label(status, 11, statusColor ?? UiKit.Muted);
            if (LocationsLayout.StatusBeside(MenuMetrics.Compact))
            {
                line.AddChild(state);
            }
            else
            {
                text.AddChild(state);
            }
        }

        Button track = UiKit.Button(tracking ? "Untrack" : "Track", () => world.Track(tracking ? null : info.Id), (int)LocationsLayout.ButtonWidth, 20);
        track.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        track.TooltipText = tracking ? "Stop pointing the compass here" : "Point the compass here";
        line.AddChild(track);
        return line;
    }

    private static string LocationIcon(LocationKind kind)
        => kind.ToString().ToLowerInvariant();

    private void AddLocationSection(VBoxContainer box, string title, IEnumerable<Control> rows)
    {
        List<Control> list = rows.ToList();
        if (list.Count == 0)
        {
            return;
        }

        if (box.GetChildCount() > 0)
        {
            box.AddChild(new HSeparator());
        }

        box.AddChild(UiKit.Label(title, 13, UiKit.Muted));
        VBoxContainer rowsBox = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(420), 0) };
        rowsBox.AddThemeConstantOverride("separation", 4);
        foreach (Control row in list)
        {
            rowsBox.AddChild(row);
        }

        box.AddChild(rowsBox);
    }

    private IEnumerable<Control> SourceRows(List<LocationInfo> known)
    {
        CampaignState campaign = world.Campaign;
        foreach (LocationInfo info in known.Where(i => i.Id.Kind == LocationKind.Source).OrderBy(i => i.Group))
        {
            SourceDef def = SourceCatalog.Of((SourceKind)info.Id.Value);
            bool connected = campaign.IsConnected(def.Kind);
            bool guarded = world.Elites.Guarded(def.Kind);
            bool held = world.HostileCamps.Control(def.District);
            string status = connected ? "Connected" : guarded ? "Guarded by an elite" : held ? "Held by enemy survivors" : "Not connected";
            yield return LocationRow(info, status, connected ? new Color(0.6f, 0.95f, 0.6f) : guarded || held ? UiKit.Danger : UiKit.Muted, null, connected ? new Color(0.6f, 0.95f, 0.6f) : UiKit.Text, def.Unlocks);
        }
    }

    private IEnumerable<Control> PlaceRows(List<LocationInfo> known)
    {
        Dictionary<int, string> stages = world.KnownPlaces().ToDictionary(p => p.Location.Id, p => p.Stage);
        foreach (LocationInfo info in known.Where(i => i.Id.Kind == LocationKind.Place))
        {
            string stage = stages.GetValueOrDefault(info.Id.Value, RumorCatalog.Told);
            SpecialLocation? location = SpecialCatalog.All.FirstOrDefault(l => l.Id == info.Id.Value);
            string noun = info.Noun.Length > 0 ? char.ToUpperInvariant(info.Noun[0]) + info.Noun[1..] : string.Empty;
            yield return LocationRow(info, null, null, $"{noun}, {world.LocationWhere(info)}", stage == RumorCatalog.Met ? UiKit.Text : UiKit.Accent, stage != RumorCatalog.Told ? location?.Summary : null);
        }
    }

    // What the watchtower of the base reports of the districts walked. It only exists once the tower is built and carries no counts.
    private void AddWatch(VBoxContainer box)
    {
        List<string> lines = world.WatchReport().ToList();
        if (lines.Count == 0)
        {
            return;
        }

        box.AddChild(new HSeparator());
        box.AddChild(UiKit.Label("Watchtower", 13, UiKit.Muted));
        foreach (string line in lines)
        {
            Label label = UiKit.Label(line, 11, UiKit.Text, false);
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            label.CustomMinimumSize = new Vector2(MenuMetrics.Fit(400), 0);
            box.AddChild(label);
        }
    }

    internal Control BuildLocations()
    {
        CampaignState campaign = world.Campaign;
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(420), 0) };
        box.AddThemeConstantOverride("separation", 4);
        List<LocationInfo> known = world.KnownLocations().ToList();
        if (known.Count == 0)
        {
            box.AddChild(WrappedLabel("Papers in desks, shelves and cabinets, maps and the people you meet tell where things are. What you find is listed here.", 11, UiKit.Muted, 420));
        }

        AddLocationSection(box, "Sources", SourceRows(known));
        AddLocationSection(box, "Specialists", known.Where(i => i.Id.Kind == LocationKind.Specialist).Select(i => LocationRow(i, null, null, $"{SpecialistCatalog.Job((Specialist)i.Id.Value)}. {world.LocationWhere(i)}")));
        AddLocationSection(box, "Places", PlaceRows(known));
        AddLocationSection(box, "Survivors in hiding", known.Where(i => i.Id.Kind == LocationKind.Survivor).Select(i => LocationRow(i)));

        HashSet<int> network = campaign.Network();
        List<Control> posts = [];
        if (campaign.Base >= 0)
        {
            posts.Add(WrappedLabel($"Base: {world.City.Buildings[campaign.Base].Name}    Outposts: {campaign.Outposts.Count}    Linked to base: {Math.Max(0, network.Count - 1)}", 12, UiKit.Text, 420));
            posts.Add(RouteRatingLine(campaign));
        }

        foreach (LocationInfo info in known.Where(i => i.Id.Kind == LocationKind.Base))
        {
            posts.Add(LocationRow(info, null, null, "Your base"));
        }

        foreach (int outpost in campaign.Outposts.OrderBy(o => campaign.Blocked.Contains(o) ? 0 : world.Survivors.Keeper(o) == null ? 1 : 2).ThenBy(o => o))
        {
            SurvivorMember? keeper = world.Survivors.Keeper(outpost);
            bool cut = campaign.Blocked.Contains(outpost);
            int risk = world.RiskTo(outpost);
            string state = cut ? "BLOCKED: go there and clear the blockage" : keeper != null ? $"manned by {keeper.Name}" : "Unmanned, not linked";
            string suffix = CampaignState.IsRouteNode(outpost) ? $", fortified {world.FortifiedLevel}" : string.Empty;
            string rating = risk >= 0 ? $"  (risk {RoutePlan.Rate(risk).ToString().ToLowerInvariant()})" : string.Empty;
            if (known.FirstOrDefault(i => i.Id.Kind is LocationKind.Outpost or LocationKind.Node && i.Id.Value == outpost) is { } info)
            {
                posts.Add(LocationRow(info, null, null, $"{state}{suffix}{rating}", cut || keeper == null ? UiKit.Danger : workColor));
            }
        }

        foreach (int outpost in campaign.Lost.Order())
        {
            posts.Add(UiKit.Label($"  {world.OutpostName(outpost)}: lost to the enemy", 11, UiKit.Danger));
        }

        foreach (LocationInfo info in known.Where(i => i.Id.Kind == LocationKind.Node && !campaign.Outposts.Contains(i.Id.Value) && !campaign.Lost.Contains(i.Id.Value)))
        {
            posts.Add(LocationRow(info, null, null, $"Unclaimed, {world.LocationWhere(info)}"));
        }

        AddLocationSection(box, "Base and outposts", posts);
        AddWatch(box);
        if (world.NodeHere is { } node)
        {
            return BuildNodeActions(box, node);
        }

        int here = world.CurrentBuilding;
        if (here < 0)
        {
            box.AddChild(WrappedLabel("Go inside a building to make it your base or claim it as an outpost, or stand at a station or tunnel junction.", 11, UiKit.Muted, 420));
            return box;
        }

        BuildingInfo building = world.City.Buildings[here];
        box.AddChild(UiKit.Label($"You are in {building.Name}", 12, UiKit.Accent));
        HBoxContainer actions = new();
        actions.AddThemeConstantOverride("separation", 6);
        if (campaign.Base == here)
        {
            actions.AddChild(UiKit.Button("Projects and crafting", OpenBase, 0, 24));
            actions.AddChild(UiKit.Button("Open storage", () => { world.OpenBaseStorage(); }, 0, 24));
            actions.AddChild(UiKit.Button("Rest and save", world.RestAtBase, 0, 24));
            if (BaseProjects.BeaconCount(campaign.Projects) > 0 || campaign.Beacon != BeaconPhase.Idle)
            {
                string? beaconBlocker = world.BeaconBlocker();
                Button beacon = UiKit.Button("Sound the alarm beacon", world.ActivateBeacon, 0, 24);
                beacon.Disabled = beaconBlocker != null;
                beacon.TooltipText = beaconBlocker ?? "Draws every zombie in the city to the base";
                actions.AddChild(beacon);
                box.AddChild(UiKit.Label(beaconBlocker ?? "The beacon is ready. Sounding it draws the whole city to the base.", 11, UiKit.Muted));
            }
        }
        else
        {
            actions.AddChild(UiKit.Button(campaign.Base >= 0 ? "Move base here" : "Make this my base", () => world.CampaignAction("base"), 0, 24));
            if (campaign.Outposts.Contains(here))
            {
                actions.AddChild(UiKit.Button("Give up outpost", () => world.CampaignAction("release"), 0, 24));
            }
            else
            {
                actions.AddChild(UiKit.Button(campaign.Lost.Contains(here) ? "Retake outpost" : "Claim as outpost", () => world.CampaignAction("outpost"), 0, 24));
                string? blocker = world.OutpostBlocker(here);
                if (blocker != null)
                {
                    box.AddChild(UiKit.Label(blocker, 11, UiKit.Muted));
                }
            }
        }

        box.AddChild(actions);
        return box;
    }

    private Control RouteRatingLine(CampaignState campaign)
    {
        int risk = world.WorstRisk();
        RouteRating rating = RoutePlan.Rate(risk);
        Color color = rating == RouteRating.High ? UiKit.Danger : rating == RouteRating.Medium ? new Color(1f, 0.8f, 0.4f) : workColor;
        string text = campaign.Links().Count == 0 ? "Route risk: no routes yet" : $"Route risk: {rating.ToString().ToLowerInvariant()}";
        Label label = UiKit.Label(text, 11, color);
        label.MouseFilter = Control.MouseFilterEnum.Pass;
        label.TooltipText = "Guards and keepers at both ends lower it. Ambushes, blockages and thefts strike the longest route.";
        return label;
    }

    private Control BuildNodeActions(VBoxContainer box, RouteNode node)
    {
        CampaignState campaign = world.Campaign;
        box.AddChild(UiKit.Label($"You are at {node.Name}", 12, UiKit.Accent));
        HBoxContainer actions = new();
        actions.AddThemeConstantOverride("separation", 6);
        if (campaign.Outposts.Contains(node.Id))
        {
            actions.AddChild(UiKit.Button("Give up outpost", () => world.ReleaseNode(node.Id), 0, 24));
        }
        else
        {
            bool lost = campaign.Lost.Contains(node.Id);
            string? blocker = world.NodeBlocker(node);
            Button claim = UiKit.Button(lost ? "Retake outpost" : "Claim as outpost", () => world.ClaimNode(node.Id), 0, 24);
            claim.Disabled = blocker != null;
            actions.AddChild(claim);
            box.AddChild(UiKit.Label(blocker ?? (lost ? "Retaking needs no new barricade." : $"A barricade replacement takes {RoutePlan.ClaimText()}, fortified level {world.FortifiedLevel}. No clearing is needed."), 11, blocker != null ? UiKit.Danger : UiKit.Muted));
        }

        box.AddChild(actions);
        return box;
    }
}
