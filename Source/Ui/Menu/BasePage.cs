namespace Markwardt.ZombieSurvival;

/// <summary>The base page: a read only overview of the base, its projects, the outposts and the health of the network, with buttons that open the base panel and the storage when the player stands at the base.</summary>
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
        if (campaign.Base < 0)
        {
            page.AddChild(MenuTheme.SectionHeader("Base"));
            page.AddChild(MenuTheme.Paragraph("You have no base yet. Go inside a building you have cleared and make it your base from the Map page.", 12, MenuTheme.Muted));
            return page;
        }

        bool atBase = World.CurrentBuilding == campaign.Base;
        page.AddChild(MenuTheme.SectionHeader("Base"));
        page.AddChild(MenuTheme.StatRow("Place", World.City.Buildings[campaign.Base].Name, MenuTheme.Brass));
        page.AddChild(MenuTheme.StatRow("Guard strength", World.Survivors.GuardStrength.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        page.AddChild(MenuTheme.StatRow("Storage", $"{World.Manor.Stash.Values.Sum()} items"));
        HFlowContainer buttons = new();
        buttons.AddThemeConstantOverride("h_separation", 6);
        buttons.AddThemeConstantOverride("v_separation", 4);
        Button open = UiKit.Button("Open base panel", Hud.OpenBase, 0, 24);
        open.Disabled = !atBase;
        open.TooltipText = atBase ? "Projects, research and weapon mods" : "Stand inside the base to build and craft";
        buttons.AddChild(open);
        Button storage = UiKit.Button("Open storage", () => World.OpenBaseStorage(), 0, 24);
        storage.Disabled = !atBase;
        buttons.AddChild(storage);
        page.AddChild(buttons);
        if (!atBase)
        {
            page.AddChild(MenuTheme.Paragraph("You are away from the base. Projects, research and storage open when you stand inside it.", 10, MenuTheme.Muted));
        }

        AddProjects(page, campaign);
        AddNetwork(page, campaign);
        return page;
    }

    private void AddProjects(VBoxContainer page, CampaignState campaign)
    {
        page.AddChild(MenuTheme.SectionHeader($"Projects  {campaign.Projects.Count} of {BaseProjects.All.Count}"));
        HFlowContainer built = new();
        built.AddThemeConstantOverride("h_separation", 4);
        built.AddThemeConstantOverride("v_separation", 4);
        List<BaseProject> next = [];
        foreach (BaseProject project in BaseProjects.All)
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
        page.AddChild(MenuTheme.SectionHeader("Network"));
        page.AddChild(MenuTheme.StatRow("Outposts", campaign.Outposts.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        page.AddChild(MenuTheme.StatRow("Linked to the base", Math.Max(0, network.Count - 1).ToString(System.Globalization.CultureInfo.InvariantCulture)));
        RouteRating rating = RoutePlan.Rate(World.WorstRisk());
        page.AddChild(MenuTheme.StatRow("Route risk", campaign.Links().Count == 0 ? "no routes yet" : rating.ToString().ToLowerInvariant(), rating == RouteRating.High ? MenuTheme.Blood : rating == RouteRating.Medium ? MenuTheme.Warn : MenuTheme.Good));
        foreach (int outpost in campaign.Outposts.OrderBy(o => campaign.Blocked.Contains(o) ? 0 : World.Survivors.Keeper(o) == null ? 1 : 2).ThenBy(o => o))
        {
            SurvivorMember? keeper = World.Survivors.Keeper(outpost);
            bool cut = campaign.Blocked.Contains(outpost);
            string state = cut ? "blocked" : keeper != null ? $"manned by {keeper.Name}" : "unmanned";
            page.AddChild(MenuTheme.StatRow(World.OutpostName(outpost), state, cut || keeper == null ? MenuTheme.Blood : MenuTheme.Good));
        }

        foreach (int outpost in campaign.Lost.Order())
        {
            page.AddChild(MenuTheme.StatRow(World.OutpostName(outpost), "lost to the enemy", MenuTheme.Blood));
        }

        if (campaign.Outposts.Count == 0 && campaign.Lost.Count == 0)
        {
            page.AddChild(MenuTheme.Paragraph("No outposts yet. Claim a cleared building or a station from the Map page.", 11, idle));
        }
    }
}
