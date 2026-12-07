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

        ScrollContainer sourceScroll = new() { CustomMinimumSize = new Vector2(420, Math.Min((known.Count * 24) + 2, 50)), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        sourceScroll.AddChild(sources);
        box.AddChild(sourceScroll);

        box.AddChild(new HSeparator());
        List<Objective> open = Objectives.Open(campaign.Done).ToList();
        box.AddChild(UiKit.Label($"Objectives  ({campaign.Done.Count} of {Objectives.All.Count} done)", 13, UiKit.Muted));
        foreach (Objective objective in open.Take(3))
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
        box.AddChild(RouteRatingLine(campaign));
        VBoxContainer posts = new() { CustomMinimumSize = new Vector2(420, 0) };
        posts.AddThemeConstantOverride("separation", 2);
        foreach (int outpost in campaign.Outposts.OrderBy(o => campaign.Blocked.Contains(o) ? 0 : world.Survivors.Keeper(o) == null ? 1 : 2).ThenBy(o => o))
        {
            SurvivorMember? keeper = world.Survivors.Keeper(outpost);
            bool cut = campaign.Blocked.Contains(outpost);
            int risk = world.RiskTo(outpost);
            string state = cut ? "BLOCKED: go there and clear the blockage" : keeper != null ? $"manned by {keeper.Name}" : "Unmanned, not linked";
            string suffix = CampaignState.IsRouteNode(outpost) ? $", fortified {world.FortifiedLevel}" : string.Empty;
            string rating = risk >= 0 ? $"  (risk {RoutePlan.Rate(risk).ToString().ToLowerInvariant()})" : string.Empty;
            posts.AddChild(UiKit.Label($"  {world.OutpostName(outpost)}: {state}{suffix}{rating}", 11, cut || keeper == null ? UiKit.Danger : workColor));
        }

        foreach (int outpost in campaign.Lost.Order())
        {
            posts.AddChild(UiKit.Label($"  {world.OutpostName(outpost)}: lost to the enemy", 11, UiKit.Danger));
        }

        List<string> free = world.City.Nodes.Where(n => !campaign.Outposts.Contains(n.Id) && !campaign.Lost.Contains(n.Id)).Select(n => n.Name).ToList();
        if (free.Count > 0)
        {
            Label unclaimed = UiKit.Label($"  Unclaimed: {string.Join(", ", free)}", 10, UiKit.Muted);
            unclaimed.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            unclaimed.CustomMinimumSize = new Vector2(400, 0);
            posts.AddChild(unclaimed);
        }

        ScrollContainer postScroll = new() { CustomMinimumSize = new Vector2(420, Math.Min((posts.GetChildCount() * 14) + 4, 46)), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        postScroll.AddChild(posts);
        box.AddChild(postScroll);

        if (world.NodeHere is { } node)
        {
            return BuildNodeActions(box, node);
        }

        int here = world.CurrentBuilding;
        if (here < 0)
        {
            box.AddChild(UiKit.Label("Go inside a building to make it your base or claim it as an outpost, or stand at a station or tunnel junction.", 11, UiKit.Muted));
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
