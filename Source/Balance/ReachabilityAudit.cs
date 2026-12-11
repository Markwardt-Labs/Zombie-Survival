namespace Markwardt.ZombieSurvival;

/// <summary>A headless audit of the content catalogs for dead ends: items nothing gives, recipes and projects that can never be paid, events that never roll. It walks the same tables the game rolls from, so a new item that no source reaches shows up as a failing test instead of a hole in play.</summary>
public static class ReachabilityAudit
{
    private static readonly Lazy<HashSet<string>> raw = new(Raw);

    private static readonly Lazy<(HashSet<string> Items, HashSet<string> Projects)> closure = new(Close);

    /// <summary>Gets the items something other than a recipe gives: loot tables of containers, streets, districts and events, foraging, traders, place counters and gifts, hostile drops, notes and the named weapons.</summary>
    public static IReadOnlySet<string> RawItems => raw.Value;

    /// <summary>Gets every item that can be had once recipes are counted in: a recipe gives its output when its inputs can be had and its station can be built.</summary>
    public static IReadOnlySet<string> Obtainable => closure.Value.Items;

    /// <summary>Gets every base project that can be paid for with obtainable items after the projects it needs.</summary>
    public static IReadOnlySet<string> Buildable => closure.Value.Projects;

    /// <summary>Returns the items of the catalog that nothing can give.</summary>
    public static List<string> Unobtainable()
        => ItemCatalog.All.Select(i => i.Id).Where(id => !Obtainable.Contains(id)).Order(StringComparer.Ordinal).ToList();

    /// <summary>Returns the recipes that can never be made: an input nothing gives, or a station that cannot be built.</summary>
    public static List<string> DeadRecipes()
        => Recipes.All.Where(r => !ItemCatalog.Exists(r.Output) || r.Inputs.Keys.Any(i => !Obtainable.Contains(i)) || (r.Station != null && !Buildable.Contains(r.Station))).Select(r => r.Output).Order(StringComparer.Ordinal).ToList();

    /// <summary>Returns the projects that can never be built: a cost nothing gives or a project they need that cannot be built.</summary>
    public static List<string> DeadProjects()
        => BaseProjects.All.Where(p => !Buildable.Contains(p.Id)).Select(p => p.Id).Order(StringComparer.Ordinal).ToList();

    /// <summary>Returns the world events that no situation rolls: at any group, district, time of day or heat.</summary>
    public static List<WorldEventKind> UnrolledEvents()
    {
        HashSet<WorldEventKind> rolled = [];
        for (int group = 1; group <= 6; group++)
        {
            foreach (District district in Enum.GetValues<District>())
            {
                foreach (bool night in new[] { false, true })
                {
                    foreach (bool hot in new[] { false, true })
                    {
                        rolled.UnionWith(WorldEventPlan.Weights(group, district, night, hot).Select(w => w.Kind));
                    }
                }
            }
        }

        return Enum.GetValues<WorldEventKind>().Where(k => k != WorldEventKind.None && !rolled.Contains(k)).ToList();
    }

    /// <summary>Returns the job kinds that the board can never offer, whatever the group or the city, in a world that has everything a job asks for.</summary>
    public static List<ContractKind> UnofferedContracts()
    {
        HashSet<ContractKind> offered = [];
        foreach (int group in new[] { 1, 2, 3, 6 })
        {
            offered.UnionWith(ContractPlan.Available(RichContext(group)));
        }

        return Enum.GetValues<ContractKind>().Where(k => !offered.Contains(k)).ToList();
    }

    /// <summary>Returns a context in which every kind of job has what it needs.</summary>
    public static ContractContext RichContext(int group)
    {
        List<ContractSpot> spots = [new ContractSpot { Zone = 1, X = 600f }, new ContractSpot { Zone = 1, X = 1200f }, new ContractSpot { Zone = 1, X = 1800f }];
        Dictionary<District, IReadOnlyList<ContractSpot>> sites = Enum.GetValues<District>().ToDictionary(d => d, d => (IReadOnlyList<ContractSpot>)spots);
        return new ContractContext { Seed = 1, Day = 3, Group = group, Difficulty = DifficultyLevel.Normal, Districts = [.. Enum.GetValues<District>()], Sites = sites, Outposts = [5, 6], Destinations = [7, 8], CanDefend = true };
    }

    private static HashSet<string> Raw()
    {
        HashSet<string> found = [];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            found.UnionWith(LootTable.Entries(kind).Select(e => e.Id));
        }

        foreach (District district in Enum.GetValues<District>())
        {
            found.UnionWith(LootTable.DistrictPool(district).Select(e => e.Id));
            found.UnionWith(LootTable.StashUniques(district).Select(e => e.Id));
            found.UnionWith(TradePlan.GivePool(district));
            found.UnionWith(TradePlan.SpecialPool(district).Select(s => s.Item));
            for (int seed = 0; seed < 60; seed++)
            {
                found.UnionWith(LootTable.Event(new SeededRandom(seed), district, 8).Select(e => e.Id));
                found.UnionWith(LootTable.Belongings(new SeededRandom(seed), district).Select(e => e.Id));
                for (int variant = 0; variant < 4; variant++)
                {
                    found.UnionWith(LootTable.Airdrop(new SeededRandom(seed), district, variant).Select(e => e.Id));
                }

                found.UnionWith(EncounterLoot.Rich(district, new SeededRandom(seed), 3).Select(e => e.Id));
                found.UnionWith(ForageRules.RollWreck(new SeededRandom(seed)).Select(e => e.Id));
                found.Add(ForageRules.RollCatch(new SeededRandom(seed), district, 0).Item);
                found.Add(ForageRules.RollCatch(new SeededRandom(seed), district, 0, true, true).Item);
            }
        }

        foreach (PlantKind plant in Enum.GetValues<PlantKind>())
        {
            found.Add(ForageRules.ItemOf(plant));
        }

        foreach (SnareGame caught in Enum.GetValues<SnareGame>())
        {
            found.UnionWith(ForageRules.SnareLoot(new SeededRandom(1), caught, 1).Select(e => e.Id));
        }
        found.UnionWith(HostileDrops.Items());
        foreach (SpecialService service in Enum.GetValues<SpecialService>())
        {
            found.UnionWith(PlaceOffers.Stock(service).Concat(PlaceOffers.Buys(service)).Select(o => o.Give));
            if (PlaceOffers.Gift(service).Item.Length > 0)
            {
                found.Add(PlaceOffers.Gift(service).Item);
            }
        }

        found.UnionWith(ItemCatalogNotes.All.Select(i => i.Id));
        found.UnionWith(ItemCatalogLegendary.All.Select(i => i.Id));
        found.UnionWith(TraderStock.All());
        found.UnionWith(FoundEncounter.AllLootItems());
        return found;
    }

    private static (HashSet<string>, HashSet<string>) Close()
    {
        HashSet<string> items = [.. RawItems];
        HashSet<string> projects = [];
        bool changed = true;
        while (changed)
        {
            changed = false;
            foreach (BaseProject project in BaseProjects.All)
            {
                if (!projects.Contains(project.Id) && project.Cost.Keys.All(items.Contains) && (project.NeedsProject == null || projects.Contains(project.NeedsProject)) && (project.AlsoNeedsProject == null || projects.Contains(project.AlsoNeedsProject)))
                {
                    projects.Add(project.Id);
                    changed = true;
                }
            }

            foreach (Recipe recipe in Recipes.All)
            {
                if (!items.Contains(recipe.Output) && recipe.Inputs.Keys.All(items.Contains) && (recipe.Station == null || projects.Contains(recipe.Station)))
                {
                    items.Add(recipe.Output);
                    changed = true;
                }
            }

            // A campfire needs only its kit, so its dishes follow from what goes on it; anything that goes on can burn.
            foreach (CookDish dish in CookRules.Dishes)
            {
                if (items.Contains(ItemCatalogTrade.CampfireKit) && dish.Inputs.All(i => items.Contains(i.Item)) && (items.Add(dish.Output) | items.Add(ItemCatalogCooking.Charred)))
                {
                    changed = true;
                }
            }
        }

        return (items, projects);
    }
}
