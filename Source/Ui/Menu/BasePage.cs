namespace Markwardt.ZombieSurvival;

/// <summary>The Base page: the base, its projects, the outposts and the health of the network, and every base control. Where the player stands decides the buttons: make or move the base, claim, retake or give up an outpost, and at the base open the projects and the storage, rest or sound the beacon. The Locations page only lists and tracks.</summary>
public sealed class BasePage(MenuContext context) : MenuPage(context)
{
    private static readonly Color idle = new(0.62f, 0.58f, 0.55f);

    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Base;

    /// <inheritdoc/>
    public override Control Build()
    {
        CampaignState campaign = World.Campaign;
        VBoxContainer page = Stack(5);
        VBoxContainer head = Stack(5);
        head.AddChild(MenuTheme.SectionHeader("Base"));
        if (campaign.Base < 0)
        {
            head.AddChild(MenuTheme.Paragraph("You have no base yet. Sources, outposts and projects all start from the base.", 12, MenuTheme.Muted));
        }
        else
        {
            head.AddChild(MenuTheme.StatRow("Place", World.City.Buildings[campaign.Base].Name, MenuTheme.Brass));
            head.AddChild(MenuTheme.StatRow("Defense", World.BaseDefense.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            head.AddChild(MenuTheme.StatRow("Guard strength", World.Survivors.GuardStrength.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            head.AddChild(MenuTheme.StatRow("Storage", $"{World.Manor.Stash.Values.Sum()} items"));
        }

        // Blocks with nothing to press can still be reached with the keys, so a page away from the base scrolls too.
        page.AddChild(new FocusPane(head));
        AddHere(page, campaign);
        if (campaign.Base < 0)
        {
            return page;
        }

        VBoxContainer projects = Stack(5);
        AddProjects(projects, campaign);
        page.AddChild(new FocusPane(projects));
        VBoxContainer network = Stack(5);
        AddNetwork(network, campaign);
        page.AddChild(new FocusPane(network));
        VBoxContainer watch = Stack(5);
        AddWatch(watch);
        if (watch.GetChildCount() > 0)
        {
            page.AddChild(new FocusPane(watch));
        }

        return page;
    }

    // The actions of the place the player stands in: a node (station or junction), the base, or any other building.
    private void AddHere(VBoxContainer page, CampaignState campaign)
    {
        if (World.NodeHere is { } node)
        {
            AddNodeActions(page, campaign, node);
            return;
        }

        int here = World.CurrentBuilding;
        if (here < 0)
        {
            page.AddChild(MenuTheme.Paragraph(campaign.Base < 0 ? "Go inside a building you have cleared to make it your base, or stand at a station or tunnel junction." : "Go inside a building to make it your base or claim it as an outpost, or stand at a station or tunnel junction. Projects, research and storage open when you stand inside the base.", 10, MenuTheme.Muted));
            return;
        }

        BuildingInfo building = World.City.Buildings[here];
        page.AddChild(MenuTheme.SectionHeader("Here"));
        page.AddChild(UiKit.Label($"You are in {building.Name}", 12, MenuTheme.Brass));
        HFlowContainer actions = Buttons();
        if (campaign.Base == here)
        {
            actions.AddChild(UiKit.Button("Projects and crafting", Hud.OpenBase, 0, 24));
            actions.AddChild(UiKit.Button("Open storage", () => { World.OpenBaseStorage(); }, 0, 24));
            actions.AddChild(UiKit.Button("Rest and save", World.RestAtBase, 0, 24));
            if (BaseProjects.BeaconCount(campaign.Projects) > 0 || campaign.Beacon != BeaconPhase.Idle)
            {
                string? beaconBlocker = World.BeaconBlocker();
                Button beacon = UiKit.Button("Sound the alarm beacon", World.ActivateBeacon, 0, 24);
                beacon.Disabled = beaconBlocker != null;
                beacon.TooltipText = beaconBlocker ?? "Draws every zombie in the city to the base";
                actions.AddChild(beacon);
                page.AddChild(MenuTheme.Paragraph(beaconBlocker ?? "The beacon is ready. Sounding it draws the whole city to the base.", 10, MenuTheme.Muted));
            }
        }
        else
        {
            actions.AddChild(UiKit.Button(campaign.Base >= 0 ? "Move base here" : "Make this my base", () => World.CampaignAction("base"), 0, 24));
            if (campaign.Outposts.Contains(here))
            {
                actions.AddChild(UiKit.Button("Give up outpost", () => World.CampaignAction("release"), 0, 24));
            }
            else
            {
                string? blocker = World.OutpostBlocker(here);
                Button claim = UiKit.Button(campaign.Lost.Contains(here) ? "Retake outpost" : "Claim as outpost", () => World.CampaignAction("outpost"), 0, 24);
                claim.Disabled = blocker != null;
                claim.TooltipText = blocker ?? string.Empty;
                actions.AddChild(claim);
                if (blocker != null)
                {
                    page.AddChild(MenuTheme.Paragraph(blocker, 10, MenuTheme.Muted));
                }
            }
        }

        page.AddChild(actions);
    }

    private void AddNodeActions(VBoxContainer page, CampaignState campaign, RouteNode node)
    {
        page.AddChild(MenuTheme.SectionHeader("Here"));
        page.AddChild(UiKit.Label($"You are at {node.Name}", 12, MenuTheme.Brass));
        HFlowContainer actions = Buttons();
        if (campaign.Outposts.Contains(node.Id))
        {
            actions.AddChild(UiKit.Button("Give up outpost", () => World.ReleaseNode(node.Id), 0, 24));
        }
        else
        {
            bool lost = campaign.Lost.Contains(node.Id);
            string? blocker = World.NodeBlocker(node);
            Button claim = UiKit.Button(lost ? "Retake outpost" : "Claim as outpost", () => World.ClaimNode(node.Id), 0, 24);
            claim.Disabled = blocker != null;
            actions.AddChild(claim);
            page.AddChild(MenuTheme.Paragraph(blocker ?? (lost ? "Retaking needs no new barricade." : $"A barricade replacement takes {RoutePlan.ClaimText()}, fortified level {World.FortifiedLevel}. No clearing is needed."), 10, blocker != null ? MenuTheme.Blood : MenuTheme.Muted));
        }

        page.AddChild(actions);
    }

    private static HFlowContainer Buttons()
    {
        HFlowContainer buttons = new();
        buttons.AddThemeConstantOverride("h_separation", 6);
        buttons.AddThemeConstantOverride("v_separation", 4);
        return buttons;
    }

    private void AddProjects(VBoxContainer page, CampaignState campaign)
    {
        page.AddChild(MenuTheme.SectionHeader("Projects"));
        HFlowContainer built = new();
        built.AddThemeConstantOverride("h_separation", 4);
        built.AddThemeConstantOverride("v_separation", 4);
        List<BaseProject> next = [];
        foreach (BaseProject project in World.KnownProjects())
        {
            if (campaign.HasProject(project.Id))
            {
                Control badge = MenuTheme.Badge(project.Name, MenuTheme.Good);
                badge.TooltipText = project.Description;
                badge.MouseFilter = Control.MouseFilterEnum.Pass;
                built.AddChild(badge);
            }
            else if (campaign.ProjectBlocker(project, World.Manor.Stash, World.HasSpecialist) == null)
            {
                next.Add(project);
            }
        }

        if (built.GetChildCount() == 0)
        {
            page.AddChild(MenuTheme.Paragraph("Nothing built yet.", 11, MenuTheme.Muted));
        }
        else
        {
            page.AddChild(built);
        }

        if (next.Count > 0)
        {
            page.AddChild(MenuTheme.Paragraph($"Ready to build: {string.Join(", ", next.Select(p => p.Name))}.", 11, MenuTheme.Warn));
        }
    }

    private void AddNetwork(VBoxContainer page, CampaignState campaign)
    {
        HashSet<int> network = campaign.Network();
        page.AddChild(MenuTheme.SectionHeader("Outposts and routes"));
        page.AddChild(MenuTheme.StatRow("Outposts", campaign.Outposts.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        page.AddChild(MenuTheme.StatRow("Linked to the base", Math.Max(0, network.Count - 1).ToString(System.Globalization.CultureInfo.InvariantCulture)));
        RouteRating rating = RoutePlan.Rate(World.WorstRisk());
        Control risk = MenuTheme.StatRow("Route risk", campaign.Links().Count == 0 ? "no routes yet" : rating.ToString().ToLowerInvariant(), rating == RouteRating.High ? MenuTheme.Blood : rating == RouteRating.Medium ? MenuTheme.Warn : MenuTheme.Good);
        risk.MouseFilter = Control.MouseFilterEnum.Pass;
        risk.TooltipText = "Guards and keepers at both ends lower it. Ambushes, blockages and thefts strike the longest route.";
        page.AddChild(risk);
        foreach (int outpost in campaign.Outposts.OrderBy(o => campaign.Blocked.Contains(o) ? 0 : World.Survivors.Keeper(o) == null ? 1 : 2).ThenBy(o => o))
        {
            SurvivorMember? keeper = World.Survivors.Keeper(outpost);
            bool cut = campaign.Blocked.Contains(outpost);
            int outpostRisk = World.RiskTo(outpost);
            string state = cut ? "blocked: go there and clear the blockage" : keeper != null ? $"manned by {keeper.Name}" : "unmanned, not linked";
            string suffix = CampaignState.IsRouteNode(outpost) ? $", fortified {World.FortifiedLevel}" : string.Empty;
            string rated = outpostRisk >= 0 ? $", risk {RoutePlan.Rate(outpostRisk).ToString().ToLowerInvariant()}" : string.Empty;
            suffix += World.OutpostWorks.At(outpost) is { } work ? $", {OutpostWorkRules.Name(work.Kind)}{(work.Lit ? " burning" : string.Empty)}" : string.Empty;
            page.AddChild(UiKit.Label(World.OutpostName(outpost), 12, MenuTheme.Text));
            page.AddChild(MenuTheme.Paragraph($"{state}{suffix}{rated}", 10, cut || keeper == null ? MenuTheme.Blood : MenuTheme.Good));
        }

        foreach (int outpost in campaign.Lost.Order())
        {
            page.AddChild(MenuTheme.StatRow(World.OutpostName(outpost), "lost to the enemy", MenuTheme.Blood));
        }

        if (campaign.Outposts.Count == 0 && campaign.Lost.Count == 0)
        {
            page.AddChild(MenuTheme.Paragraph("No outposts yet. Claim a cleared building or a station here.", 11, idle));
        }
    }

    // What the watchtower of the base reports of the districts walked. It only exists once the tower is built and carries no counts.
    private void AddWatch(VBoxContainer page)
    {
        List<string> lines = World.WatchReport().ToList();
        if (lines.Count == 0)
        {
            return;
        }

        page.AddChild(MenuTheme.SectionHeader("Watchtower"));
        foreach (string line in lines)
        {
            page.AddChild(MenuTheme.Paragraph(line, 11, MenuTheme.Text));
        }
    }
}
