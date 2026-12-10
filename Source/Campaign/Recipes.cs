namespace Markwardt.ZombieSurvival;

/// <summary>The catalog of base recipes. Basic ones need only the base, the others need a project to be built.</summary>
public static class Recipes
{
    public static IReadOnlyList<Recipe> All { get; } =
    [
        .. ItemCatalogTrade.Made,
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
        new() { Output = "generatorpart", Station = BaseProjects.Workbench, Engineers = 1, Inputs = new() { ["gears"] = 2, ["springs"] = 2, ["fittings"] = 2, ["wire"] = 2 } },
        new() { Output = "turretkit", Station = BaseProjects.Workbench, Engineers = 2, Inputs = new() { ["gears"] = 3, ["electronics"] = 2, ["springs"] = 2, ["sheet"] = 1, ["battery"] = 1 } },
        new() { Output = "railoil", Count = 2, Station = BaseProjects.FuelStore, Inputs = new() { ["fuel"] = 1, ["chemicals"] = 1, ["cloth"] = 1 } },
        new() { Output = "bodyarmor", Station = BaseProjects.Armory, Inputs = new() { ["sheet"] = 3, ["cloth"] = 6, ["tape"] = 2 } },
        new() { Output = "chainsaw", Station = BaseProjects.HeavyArmory, Engineers = 1, Inputs = new() { ["generatorpart"] = 1, ["fuel"] = 1, ["gears"] = 3, ["pipe"] = 1 } },
        new() { Output = "riotgear", Station = BaseProjects.HeavyArmory, Inputs = new() { ["bodyarmor"] = 1, ["sheet"] = 3, ["tape"] = 2 } },
        new() { Output = "steelplate", Station = BaseProjects.Foundry, Inputs = new() { ["sheet"] = 6, ["bricks"] = 4, ["scrap"] = 8, ["fuel"] = 1 } },
        new() { Output = "sandbags", Count = 4, Station = BaseProjects.Foundry, Inputs = new() { ["bricks"] = 2, ["cloth"] = 4 } },
        new() { Output = "sheet", Count = 2, Station = BaseProjects.Foundry, Inputs = new() { ["scrap"] = 6, ["fuel"] = 1 } },
        new() { Output = "antibiotics", Count = 2, Station = BaseProjects.Infirmary, Inputs = new() { ["labsample"] = 1, ["chemicals"] = 1, ["syringekit"] = 1 } },
        new() { Output = "ivbag", Station = BaseProjects.Infirmary, Inputs = new() { ["purified"] = 1, ["syringekit"] = 1, ["tape"] = 1 } },
        new() { Output = "combatknife", Station = BaseProjects.Armory, Inputs = new() { ["scrap"] = 3, ["cloth"] = 1, ["tape"] = 1 } },
        new() { Output = "entrenching", Station = BaseProjects.Armory, Inputs = new() { ["shovel"] = 1, ["scrap"] = 2, ["tape"] = 1 } },
        new() { Output = "flashbang", Count = 2, Station = BaseProjects.Armory, Inputs = new() { ["chemicals"] = 1, ["scrap"] = 1, ["firecracker"] = 2 } },
        new() { Output = "flakvest", Station = BaseProjects.Armory, Inputs = new() { ["sheet"] = 2, ["cloth"] = 4, ["tape"] = 2, ["ballbearings"] = 4 } },
        new() { Output = "halligan", Station = BaseProjects.HeavyArmory, Inputs = new() { ["crowbar"] = 1, ["steelpipe"] = 1, ["scrap"] = 2 } },
        new() { Output = "impacthammer", Station = BaseProjects.HeavyArmory, Engineers = 1, Inputs = new() { ["sledge"] = 1, ["hydraulicfluid"] = 2, ["ballbearings"] = 4, ["weldingtorch"] = 1 } },
        new() { Output = "steelpipe", Station = BaseProjects.Workbench, Inputs = new() { ["pipe"] = 1, ["scrap"] = 4, ["fittings"] = 1 } },
        new() { Output = "circuitboard", Station = BaseProjects.Workbench, Inputs = new() { ["electronics"] = 2, ["wire"] = 2, ["tape"] = 1 } },
        new() { Output = "tacflashlight", Station = BaseProjects.Workbench, Inputs = new() { ["flashlight"] = 1, ["circuitboard"] = 1, ["battery"] = 1 } },
        new() { Output = "waterfilter", Station = BaseProjects.Purifier, Inputs = new() { ["cloth"] = 3, ["scrap"] = 1, ["chemicals"] = 1 } },
        new() { Output = "harpoon", Station = BaseProjects.Armory, Inputs = new() { ["pipe"] = 1, ["scrap"] = 3, ["dockrope"] = 1 } },
        new() { Output = "fieldradio", Station = BaseProjects.RadioRoom, Engineers = 1, Inputs = new() { ["radiopart"] = 2, ["battery"] = 1, ["circuitboard"] = 1 } },
        new() { Output = "sabre", Station = BaseProjects.Foundry, Inputs = new() { ["machete"] = 1, ["relic"] = 3, ["scrap"] = 2 } },
        new() { Output = "tripwire", Count = 2, Inputs = new() { ["wire"] = 2, ["bottle"] = 1, ["scrap"] = 1 } },
        new() { Output = "noisetrap", Inputs = new() { ["springs"] = 1, ["gears"] = 1, ["scrap"] = 2 } },
        new() { Output = "beartrap", Station = BaseProjects.Workbench, Inputs = new() { ["sheet"] = 1, ["springs"] = 2, ["scrap"] = 3 } },
        new() { Output = "crowbar", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 5, ["tape"] = 1 } },
        new() { Output = "hammer", Station = BaseProjects.Workbench, Inputs = new() { ["planks"] = 1, ["scrap"] = 2, ["nails"] = 2 } },
        new() { Output = "spiketrap", Station = BaseProjects.Armory, Inputs = new() { ["planks"] = 2, ["nails"] = 10, ["scrap"] = 1 } },
        .. ItemCatalogCombat.Made,
        .. ItemCatalogForage.Made,
        .. ItemCatalogGarden.Made,
        .. ItemCatalogSignal.Made,
        .. ItemCatalogExpanded.Made,
        .. ItemCatalogField.Made,
        .. ItemCatalogFourth.Made,
        .. ItemCatalogFifth.Made,
        .. ItemCatalogSixth.Made,
        .. ItemCatalogSeventh.Made,
        .. ItemCatalogNinth.Made,
        .. ItemCatalogThirteenth.Made,
        .. ItemCatalogHarvest.Made,
    ];

    /// <summary>Returns a recipe by id, or null.</summary>
    public static Recipe? Find(string id)
        => All.FirstOrDefault(r => r.Id == id);

    /// <summary>Returns why a recipe cannot be made now, or null when it can.</summary>
    public static string? Blocker(Recipe recipe, CampaignState campaign, int engineers, Func<string, int> have)
    {
        if (recipe.Station != null && !campaign.HasProject(recipe.Station) && !(recipe.Station == BaseProjects.Kitchen && FoodRules.CooksOnStove(recipe.Output) && have("campstove") > 0))
        {
            return $"Needs the {BaseProjects.Find(recipe.Station)?.Name ?? recipe.Station}";
        }

        if (recipe.Source is { } source && !campaign.IsConnected(source))
        {
            return $"Needs the {SourceCatalog.Of(source).Name} source";
        }

        if (engineers < recipe.Engineers)
        {
            return "Needs an engineer working at the base";
        }

        return recipe.Inputs.All(i => have(i.Key) >= i.Value) ? null : "Missing materials";
    }
}
