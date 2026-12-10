namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    /// <summary>Opens the base panel: projects to build from the storage and recipes to make from the bag.</summary>
    public void OpenBase()
    {
        if (world.CurrentBuilding >= 0 && world.CurrentBuilding == world.Campaign.Base)
        {
            Open(new ModalPanel("Base", BuildBase, ClosePanel));
        }
    }

    /// <summary>Opens the base panel on its research tab, for automated runs.</summary>
    public void OpenBaseResearch()
        => SelectBaseTab(1);

    /// <summary>Closes the base panel if it is open.</summary>
    public void CloseBasePanel()
    {
        if (openPanel is { Title: "Base" })
        {
            ClosePanel();
        }
    }

    /// <summary>Redraws the base panel if it is open.</summary>
    public void RefreshBasePanel()
    {
        if (openPanel is { Title: "Base" })
        {
            openPanel.Refresh();
        }

        menu?.RefreshIf(MenuTab.Base);
    }

    private int baseTab;

    private Control BuildBase(ModalPanel panel)
    {
        VBoxContainer box = new();
        box.AddThemeConstantOverride("separation", 6);
        bool researchShown = BaseProjects.Find(BaseProjects.Laboratory) is { } lab && world.ProjectRevealed(lab);
        bool modsShown = ModRules.All.Any(world.ModKnown);
        if ((baseTab == 1 && !researchShown) || (baseTab == 2 && !modsShown))
        {
            baseTab = 0;
        }

        if (researchShown || modsShown)
        {
            HBoxContainer tabs = new();
            tabs.AddThemeConstantOverride("separation", 6);
            Button build = UiKit.Button("Build and craft", () => SelectBaseTab(0), 110, 22);
            MenuTheme.Selected(build, baseTab == 0);
            tabs.AddChild(build);
            if (researchShown)
            {
                Button research = UiKit.Button("Research", () => SelectBaseTab(1), 80, 22);
                MenuTheme.Selected(research, baseTab == 1);
                tabs.AddChild(research);
            }

            if (modsShown)
            {
                Button modify = UiKit.Button("Modify", () => SelectBaseTab(2), 70, 22);
                MenuTheme.Selected(modify, baseTab == 2);
                tabs.AddChild(modify);
            }

            box.AddChild(tabs);
        }

        box.AddChild(baseTab == 0 ? BuildProjectsAndRecipes() : baseTab == 1 ? BuildResearch() : BuildMods());
        return box;
    }

    private void SelectBaseTab(int tab)
    {
        baseTab = tab;
        RefreshBasePanel();
    }

    private Control BuildResearch()
    {
        CampaignState campaign = world.Campaign;
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(610), 0) };
        box.AddThemeConstantOverride("separation", 4);
        box.AddChild(UiKit.Label(campaign.Powers.Count > 0 ? $"Zombie powers  ({campaign.Powers.Count} researched)" : "Zombie powers", 13, UiKit.Muted));
        string? status = campaign.HasProject(BaseProjects.Laboratory) ? (world.HasSpecialist(Specialist.Scientist) ? (campaign.IsConnected(SourceKind.Labs) ? null : "The Labs source is not connected") : SpecialistCatalog.Needs(Specialist.Scientist)) : "Build the Laboratory first";
        if (status != null)
        {
            box.AddChild(UiKit.Label($"Research is not running: {status}.", 11, UiKit.Danger));
        }

        VBoxContainer rows = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(590), 0) };
        rows.AddThemeConstantOverride("separation", 3);
        foreach (ZombiePowerDef def in ZombiePowers.All)
        {
            bool known = campaign.Powers.Contains(def.Power);
            bool active = campaign.Researching == def.Power;
            string? blocker = campaign.ResearchBlocker(def.Power, world.Manor.Stash, world.HasSpecialist);
            string cost = string.Join(", ", def.Cost.Select(c => $"{c.Value} {ItemCatalog.Get(c.Key).Name.ToLowerInvariant()}"));
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 6);
            Label name = UiKit.Label(def.Name, 12, known ? new Color(0.6f, 0.95f, 0.6f) : active ? UiKit.Accent : UiKit.Text);
            name.CustomMinimumSize = new Vector2(MenuMetrics.Fit(150), 0);
            name.TooltipText = $"{def.Description}\n{cost}";
            line.AddChild(name);
            Label effect = UiKit.Label(def.Description, 11, UiKit.Muted);
            effect.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            effect.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            line.AddChild(effect);
            if (known)
            {
                line.AddChild(UiKit.Label("Researched", 11, UiKit.Muted));
            }
            else if (active)
            {
                line.AddChild(UiKit.Label($"{(int)(100f * campaign.ResearchProgress / def.Seconds)} percent", 11, UiKit.Accent));
            }
            else
            {
                ZombiePower power = def.Power;
                Button button = UiKit.Button("Research", () => world.CampaignAction($"research:{power}"), 66, 20);
                button.Disabled = blocker != null;
                button.TooltipText = blocker ?? cost;
                line.AddChild(button);
            }

            rows.AddChild(line);
            Label detail = UiKit.Label(known ? "Active for every player." : active ? $"Working: {def.Seconds:0} s of lab time in all." : blocker == null || blocker == "Not enough in the storage" ? $"{cost}. {def.Seconds:0} s of lab time.{(blocker != null ? " " + blocker + "." : string.Empty)}" : $"{blocker}. {cost}", 10, UiKit.Muted);
            detail.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            detail.CustomMinimumSize = new Vector2(MenuMetrics.Fit(570), 0);
            rows.AddChild(detail);
        }

        ScrollContainer scroll = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(610), 220), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        scroll.AddChild(rows);
        box.AddChild(scroll);
        return box;
    }

    private Control BuildProjectsAndRecipes()
    {
        CampaignState campaign = world.Campaign;
        bool stacked = MenuMetrics.PageWidth > 0f && MenuMetrics.PageWidth < 620f;
        float projectWidth = MenuMetrics.Fit(300);
        float recipeWidth = MenuMetrics.Fit(260);
        float columnHeight = stacked ? 150f : 230f;
        BoxContainer row = stacked ? new VBoxContainer() : new HBoxContainer();
        row.AddThemeConstantOverride("separation", 16);
        VBoxContainer projects = new() { CustomMinimumSize = new Vector2(projectWidth, 0) };
        projects.AddThemeConstantOverride("separation", 3);
        projects.AddChild(UiKit.Label("Projects (paid from the storage)", 13, UiKit.Muted));
        IReadOnlyList<BaseProject> known = [.. world.KnownProjects()];
        if (known.Count == 0)
        {
            Label none = UiKit.Label("Nothing to build yet. Projects show up as you find their sources.", 10, UiKit.Muted);
            none.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            none.CustomMinimumSize = new Vector2(projectWidth, 0);
            projects.AddChild(none);
        }

        foreach (BaseProject project in known)
        {
            string? blocker = campaign.ProjectBlocker(project, world.Manor.Stash, world.HasSpecialist);
            bool built = campaign.HasProject(project.Id);
            string cost = string.Join(", ", project.Cost.Select(c => $"{c.Value} {ItemCatalog.Get(c.Key).Name.ToLowerInvariant()}"));
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 6);
            Label name = UiKit.Label(project.Name, 12, built ? new Color(0.6f, 0.95f, 0.6f) : UiKit.Text);
            name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            name.TooltipText = $"{project.Description}\n{cost}";
            line.AddChild(name);
            if (built)
            {
                line.AddChild(UiKit.Label("Built", 11, UiKit.Muted));
            }
            else
            {
                string id = project.Id;
                Button button = UiKit.Button("Build", () => world.CampaignAction($"project:{id}"), 46, 20);
                button.Disabled = blocker != null;
                button.TooltipText = blocker ?? cost;
                line.AddChild(button);
            }

            projects.AddChild(line);
            Label detail = UiKit.Label(built ? project.Description : blocker == null ? cost : $"{blocker}. {cost}", 10, UiKit.Muted);
            detail.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            detail.CustomMinimumSize = new Vector2(projectWidth, 0);
            projects.AddChild(detail);
        }

        row.AddChild(projects);
        VBoxContainer recipes = new() { CustomMinimumSize = new Vector2(recipeWidth, 0) };
        recipes.AddThemeConstantOverride("separation", 3);
        recipes.AddChild(UiKit.Label("Recipes (made from your bag)", 13, UiKit.Muted));
        if (world.IsUnlocked(MenuTab.Crafting))
        {
            recipes.AddChild(UiKit.Button("Open the crafting menu", () => OpenMenu(MenuTab.Crafting), 0, 22));
        }

        foreach (Recipe recipe in world.KnownRecipes())
        {
            string? blocker = world.CraftBlocker(recipe);
            ItemDef output = ItemCatalog.Get(recipe.Output);
            string inputs = string.Join(", ", recipe.Inputs.Select(i => $"{i.Value} {ItemCatalog.Get(i.Key).Name.ToLowerInvariant()}"));
            HBoxContainer line = new();
            line.AddThemeConstantOverride("separation", 6);
            Label name = UiKit.Label(recipe.Count > 1 ? $"{output.Name} x{recipe.Count}" : output.Name, 12, blocker == null ? UiKit.Text : UiKit.Muted);
            name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            name.TooltipText = $"{output.Description}\n{inputs}";
            line.AddChild(name);
            string id = recipe.Id;
            Button button = UiKit.Button("Make", () => world.CraftSkilled(id), 44, 20);
            button.Disabled = blocker != null;
            button.TooltipText = blocker ?? inputs;
            line.AddChild(button);
            recipes.AddChild(line);
            Label detail = UiKit.Label(blocker == null || blocker == "Missing materials" ? inputs : $"{blocker}. {inputs}", 10, UiKit.Muted);
            detail.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            detail.CustomMinimumSize = new Vector2(recipeWidth, 0);
            recipes.AddChild(detail);
        }

        ScrollContainer scroll = new() { CustomMinimumSize = new Vector2(recipeWidth + 10f, columnHeight), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        scroll.AddChild(recipes);
        ScrollContainer projectScroll = new() { CustomMinimumSize = new Vector2(projectWidth + 10f, columnHeight), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        // An empty list takes only its two lines, not a column of blank space.
        if (known.Count > 0)
        {
            row.RemoveChild(projects);
            projectScroll.AddChild(projects);
            row.AddChild(projectScroll);
        }
        else
        {
            projectScroll.Free();
        }

        row.AddChild(scroll);
        return row;
    }
}
