namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private readonly CompassView compass = new();

    private readonly Label compassLabel = UiKit.Label(string.Empty, 10, UiKit.Accent, false, HorizontalAlignment.Right);

    private void BuildCompass()
    {
        compass.Position = new Vector2(594, 28);
        root.AddChild(compass);
        compassLabel.Position = new Vector2(480, 70);
        compassLabel.Size = new Vector2(154, 14);
        root.AddChild(compassLabel);
    }

    /// <summary>Points the compass at a direction with the name of the tracked source, or hides it with null.</summary>
    public void SetCompass(float? angle, string? name)
    {
        compass.Point(angle);
        compassLabel.Text = angle == null ? string.Empty : name ?? string.Empty;
    }

    /// <summary>Opens or closes the survey of known sources, the base and the outposts.</summary>
    public void ToggleSurvey()
    {
        if (openPanel is { Title: "Survey" })
        {
            ClosePanel();
        }
        else if (openPanel == null)
        {
            Open(new ModalPanel("Survey", BuildSurvey, ClosePanel));
        }
    }

    /// <summary>Redraws the survey if it is open.</summary>
    public void RefreshSurvey()
    {
        if (openPanel is { Title: "Survey" })
        {
            openPanel.Refresh();
        }
    }

    private Control BuildSurvey(ModalPanel panel)
    {
        CampaignState campaign = world.Campaign;
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(420, 0) };
        box.AddThemeConstantOverride("separation", 4);
        box.AddChild(UiKit.Label("Known sources", 13, UiKit.Muted));
        HashSet<int> network = campaign.Network();
        VBoxContainer sources = new() { CustomMinimumSize = new Vector2(420, 0) };
        sources.AddThemeConstantOverride("separation", 4);
        List<SourceDef> known = campaign.Known().ToList();
        foreach (SourceDef def in known)
        {
            SourceKind kind = def.Kind;
            bool connected = campaign.IsConnected(kind);
            bool tracking = world.Tracked == kind;
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 8);
            Label name = UiKit.Label($"{def.Name}  (group {def.Group})", 13, connected ? new Color(0.6f, 0.95f, 0.6f) : UiKit.Text);
            name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            name.TooltipText = def.Unlocks;
            line.AddChild(name);
            bool guarded = world.Elites.Guarded(kind);
            bool held = world.HostileCamps.Control(def.District);
            string status = connected ? "Connected" : guarded ? "Guarded by an elite" : held ? "Held by enemy survivors" : "Not connected";
            line.AddChild(UiKit.Label(status, 11, connected ? new Color(0.6f, 0.95f, 0.6f) : guarded || held ? UiKit.Danger : UiKit.Muted));
            line.AddChild(UiKit.Button(tracking ? "Tracking" : "Track", () => world.Track(tracking ? null : kind), 64, 20));
            sources.AddChild(line);
        }

        ScrollContainer sourceScroll = new() { CustomMinimumSize = new Vector2(420, Math.Min((known.Count * 24) + 2, 96)), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        sourceScroll.AddChild(sources);
        box.AddChild(sourceScroll);

        box.AddChild(new HSeparator());
        List<Objective> open = Objectives.Open(campaign.Done).ToList();
        box.AddChild(UiKit.Label($"Objectives  ({campaign.Done.Count} of {Objectives.All.Count} done)", 13, UiKit.Muted));
        foreach (Objective objective in open.Take(5))
        {
            int value = Math.Min(objective.Target, Objectives.Value(objective.Stat, campaign.Stats));
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 8);
            Label name = UiKit.Label(objective.Name, 12, UiKit.Text);
            name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            name.TooltipText = $"Reward: {string.Join(", ", objective.Reward.Select(r => $"{r.Value} {ItemCatalog.Get(r.Key).Name.ToLowerInvariant()}"))}";
            line.AddChild(name);
            line.AddChild(UiKit.Label($"{value} / {objective.Target}", 11, UiKit.Muted));
            box.AddChild(line);
        }

        box.AddChild(new HSeparator());
        string baseName = campaign.Base >= 0 ? world.City.Buildings[campaign.Base].Name : "none";
        box.AddChild(UiKit.Label($"Base: {baseName}    Outposts: {campaign.Outposts.Count}    Linked to base: {Math.Max(0, network.Count - 1)}", 12, UiKit.Text));
        foreach (int outpost in campaign.Outposts.Order())
        {
            SurvivorMember? keeper = world.Survivors.Keeper(outpost);
            box.AddChild(UiKit.Label($"  {world.City.Buildings[outpost].Name}: {(keeper != null ? $"manned by {keeper.Name}" : "Unmanned, not linked")}", 11, keeper != null ? workColor : UiKit.Danger));
        }

        foreach (int outpost in campaign.Lost.Order())
        {
            box.AddChild(UiKit.Label($"  {world.City.Buildings[outpost].Name}: lost to the enemy", 11, UiKit.Danger));
        }

        int here = world.CurrentBuilding;
        if (here < 0)
        {
            box.AddChild(UiKit.Label("Go inside a building to make it your base or claim it as an outpost.", 11, UiKit.Muted));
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
}
