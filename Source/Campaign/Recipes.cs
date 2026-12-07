namespace Markwardt.ZombieSurvival;

/// <summary>The catalog of base recipes. Basic ones need only the base, the others need a project to be built.</summary>
public static class Recipes
{
    public static IReadOnlyList<Recipe> All { get; } =
    [
        new() { Output = "bandage", Count = 2, Inputs = new() { ["cloth"] = 3 } },
        new() { Output = "antiseptic", Inputs = new() { ["alcohol"] = 1, ["cloth"] = 1 } },
        new() { Output = "splint", Inputs = new() { ["planks"] = 1, ["cloth"] = 2, ["tape"] = 1 } },
        new() { Output = "rope", Inputs = new() { ["cloth"] = 4 } },
        new() { Output = "tape", Count = 2, Inputs = new() { ["cloth"] = 2, ["glue"] = 1 } },
        new() { Output = "wire", Count = 2, Inputs = new() { ["scrap"] = 2 } },
        new() { Output = "planks", Count = 2, Inputs = new() { ["scrap"] = 2, ["nails"] = 2 } },
        new() { Output = "whistle", Inputs = new() { ["scrap"] = 2 } },
        new() { Output = "firecracker", Count = 3, Inputs = new() { ["chemicals"] = 1, ["cloth"] = 1, ["tape"] = 1 } },
        new() { Output = "spikedbat", Inputs = new() { ["bat"] = 1, ["nails"] = 8 } },
        new() { Output = "meal", Station = BaseProjects.Kitchen, Inputs = new() { ["beans"] = 1, ["water"] = 1 } },
        new() { Output = "soup", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["beans"] = 2, ["water"] = 2 } },
        new() { Output = "tea", Station = BaseProjects.Kitchen, Inputs = new() { ["cleanwater"] = 1, ["fruit"] = 1 } },
        new() { Output = "jerky", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["meal"] = 1, ["bar"] = 1 } },
        new() { Output = "flare", Count = 2, Station = BaseProjects.FuelStore, Inputs = new() { ["fuel"] = 1, ["chemicals"] = 1, ["tape"] = 1 } },
        new() { Output = "purified", Count = 2, Station = BaseProjects.Purifier, Inputs = new() { ["water"] = 2 } },
        new() { Output = "cleanwater", Count = 2, Station = BaseProjects.Purifier, Inputs = new() { ["water"] = 2, ["cloth"] = 1 } },
        new() { Output = "baton", Station = BaseProjects.Armory, Inputs = new() { ["pipe"] = 1, ["tape"] = 2 } },
        new() { Output = "hatchet", Station = BaseProjects.Armory, Inputs = new() { ["scrap"] = 2, ["planks"] = 1, ["tape"] = 1 } },
        new() { Output = "riotshield", Station = BaseProjects.Armory, Inputs = new() { ["sheet"] = 2, ["planks"] = 2, ["tape"] = 2 } },
        new() { Output = "sledge", Station = BaseProjects.Workbench, Inputs = new() { ["pipe"] = 1, ["bricks"] = 2, ["tape"] = 2 } },
        new() { Output = "tireiron", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 4 } },
        new() { Output = "lockpick", Station = BaseProjects.Workbench, Inputs = new() { ["wire"] = 1, ["scrap"] = 1 } },
        new() { Output = "medkit", Station = BaseProjects.Workbench, Inputs = new() { ["bandage"] = 2, ["antiseptic"] = 1, ["painkillers"] = 1 } },
        new() { Output = "flashlight", Station = BaseProjects.Workbench, Inputs = new() { ["battery"] = 1, ["electronics"] = 1, ["tape"] = 1 } },
        new() { Output = "radiopart", Station = BaseProjects.Workbench, Engineers = 1, Inputs = new() { ["electronics"] = 2, ["wire"] = 2, ["tape"] = 1 } },
        new() { Output = "adrenaline", Station = BaseProjects.Workbench, Engineers = 1, Inputs = new() { ["chemicals"] = 2, ["glue"] = 1, ["bottle"] = 1 } },
    ];

    /// <summary>Returns a recipe by id, or null.</summary>
    public static Recipe? Find(string id)
        => All.FirstOrDefault(r => r.Id == id);

    /// <summary>Returns why a recipe cannot be made now, or null when it can.</summary>
    public static string? Blocker(Recipe recipe, CampaignState campaign, int engineers, Func<string, int> have)
    {
        if (recipe.Station != null && !campaign.HasProject(recipe.Station))
        {
            return $"Needs the {BaseProjects.Find(recipe.Station)?.Name ?? recipe.Station}";
        }

        if (engineers < recipe.Engineers)
        {
            return "Needs an engineer working at the base";
        }

        return recipe.Inputs.All(i => have(i.Key) >= i.Value) ? null : "Missing materials";
    }
}
