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

    /// <summary>Redraws the base panel if it is open.</summary>
    public void RefreshBasePanel()
    {
        if (openPanel is { Title: "Base" })
        {
            openPanel.Refresh();
        }
    }

    private Control BuildBase(ModalPanel panel)
    {
        CampaignState campaign = world.Campaign;
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 16);
        VBoxContainer projects = new() { CustomMinimumSize = new Vector2(300, 0) };
        projects.AddThemeConstantOverride("separation", 3);
        projects.AddChild(UiKit.Label("Projects (paid from the storage)", 13, UiKit.Muted));
        foreach (BaseProject project in BaseProjects.All)
        {
            string? blocker = campaign.ProjectBlocker(project, world.Manor.Stash);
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
            detail.CustomMinimumSize = new Vector2(300, 0);
            projects.AddChild(detail);
        }

        row.AddChild(projects);
        VBoxContainer recipes = new() { CustomMinimumSize = new Vector2(260, 0) };
        recipes.AddThemeConstantOverride("separation", 3);
        recipes.AddChild(UiKit.Label("Recipes (made from your bag)", 13, UiKit.Muted));
        foreach (Recipe recipe in Recipes.All)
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
            Button button = UiKit.Button("Make", () => world.Craft(id), 44, 20);
            button.Disabled = blocker != null;
            button.TooltipText = blocker ?? inputs;
            line.AddChild(button);
            recipes.AddChild(line);
            Label detail = UiKit.Label(blocker == null || blocker == "Missing materials" ? inputs : $"{blocker}. {inputs}", 10, UiKit.Muted);
            detail.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            detail.CustomMinimumSize = new Vector2(260, 0);
            recipes.AddChild(detail);
        }

        ScrollContainer scroll = new() { CustomMinimumSize = new Vector2(270, 230), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        scroll.AddChild(recipes);
        ScrollContainer projectScroll = new() { CustomMinimumSize = new Vector2(310, 230), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        row.RemoveChild(projects);
        projectScroll.AddChild(projects);
        row.AddChild(projectScroll);
        row.AddChild(scroll);
        return row;
    }
}
