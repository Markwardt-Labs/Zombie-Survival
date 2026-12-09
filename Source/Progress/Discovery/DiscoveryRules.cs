namespace Markwardt.ZombieSurvival;

/// <summary>Pure rules of the learning curve: which tab, journal page, recipe, project and key a player may see once certain things are found out.</summary>
public static class DiscoveryRules
{
    /// <summary>The number of recipes above which the crafting page offers filters; a short list needs none.</summary>
    public static readonly int FilterThreshold = 8;

    private static readonly DiscoveryFlag[] journalFlags = [DiscoveryFlag.Notes, DiscoveryFlag.Requests, DiscoveryFlag.Awards, DiscoveryFlag.Hints, DiscoveryFlag.Radio, DiscoveryFlag.Jobs, DiscoveryFlag.Pets];

    /// <summary>Returns whether a tab is shown. Character, Inventory and Settings always are.</summary>
    public static bool TabUnlocked(MenuTab tab, Discovery found)
        => tab switch
        {
            MenuTab.Crafting => found.Has(DiscoveryFlag.Crafting),
            MenuTab.Skills => found.Has(DiscoveryFlag.Skills),
            MenuTab.Journal => journalFlags.Any(found.Has),
            MenuTab.Locations => found.Has(DiscoveryFlag.Locations) || found.Has(DiscoveryFlag.SpecialPlace),
            MenuTab.People => found.Has(DiscoveryFlag.People),
            MenuTab.Base => found.Has(DiscoveryFlag.Base),
            _ => true,
        };

    /// <summary>Returns the tabs that are shown, in the order of the strip.</summary>
    public static IReadOnlyList<MenuTab> VisibleTabs(Discovery found)
        => MenuTabs.Order.Where(t => TabUnlocked(t, found)).ToList();

    /// <summary>Returns the tab a flag unlocks, or null when it unlocks none by itself.</summary>
    public static MenuTab? TabOf(DiscoveryFlag flag)
        => flag switch
        {
            DiscoveryFlag.Crafting => MenuTab.Crafting,
            DiscoveryFlag.Skills => MenuTab.Skills,
            DiscoveryFlag.Locations or DiscoveryFlag.SpecialPlace => MenuTab.Locations,
            DiscoveryFlag.People => MenuTab.People,
            DiscoveryFlag.Base => MenuTab.Base,
            DiscoveryFlag.Notes or DiscoveryFlag.Requests or DiscoveryFlag.Awards or DiscoveryFlag.Hints or DiscoveryFlag.Radio or DiscoveryFlag.Jobs or DiscoveryFlag.Pets => MenuTab.Journal,
            _ => null,
        };

    /// <summary>Returns the flag that shows a page of the journal: 0 requests, 1 notes, 2 stats, 3 awards, 4 hints, 5 radio, 6 jobs, 7 pets.</summary>
    public static DiscoveryFlag SectionFlag(int section)
        => section switch
        {
            0 => DiscoveryFlag.Requests,
            1 => DiscoveryFlag.Notes,
            2 => DiscoveryFlag.Stats,
            3 => DiscoveryFlag.Awards,
            4 => DiscoveryFlag.Hints,
            5 => DiscoveryFlag.Radio,
            6 => DiscoveryFlag.Jobs,
            _ => DiscoveryFlag.Pets,
        };

    /// <summary>Returns whether a page of the journal is shown.</summary>
    public static bool SectionUnlocked(int section, Discovery found)
        => found.Has(SectionFlag(section));

    /// <summary>Returns the pages of the journal that are shown, in the order of the side list: notes, requests, stats, awards, hints, radio, jobs, pets.</summary>
    public static IReadOnlyList<int> VisibleSections(Discovery found)
        => new[] { 1, 0, 2, 3, 4, 5, 6, 7 }.Where(s => SectionUnlocked(s, found)).ToList();

    /// <summary>Returns the flags that holding an item raises.</summary>
    public static IEnumerable<DiscoveryFlag> FlagsOfItem(string id)
    {
        yield return DiscoveryFlag.Items;
        if (!ItemCatalog.Exists(id))
        {
            yield break;
        }

        if (NoteCatalog.IsNote(id))
        {
            yield return DiscoveryFlag.Notes;
        }

        if (id.Contains("flashlight", StringComparison.Ordinal))
        {
            yield return DiscoveryFlag.Flashlight;
        }

        if (id == "planks")
        {
            yield return DiscoveryFlag.Barricade;
        }

        if (RangedRules.IsRanged(id))
        {
            yield return DiscoveryFlag.Reload;
        }

        if (ItemCatalog.Get(id).Kind is ItemKind.Food or ItemKind.Medicine)
        {
            yield return DiscoveryFlag.Heal;
        }
    }

    /// <summary>Returns whether the key of an action is listed in the reminders. Moving, attacking, interacting, the menu, the inventory and pausing always are; the rest once their mechanic was found.</summary>
    public static bool ActionUnlocked(string action, Discovery found)
        => action switch
        {
            "sprint" => found.Has(DiscoveryFlag.Sprint),
            "flashlight" => found.Has(DiscoveryFlag.Flashlight),
            "secondary" or "unbarricade" => found.Has(DiscoveryFlag.Barricade),
            "brace" => found.Has(DiscoveryFlag.Brace),
            "quick_heal" => found.Has(DiscoveryFlag.Heal),
            "reload" => found.Has(DiscoveryFlag.Reload),
            "party" => found.Has(DiscoveryFlag.Party),
            "slots" => found.Has(DiscoveryFlag.Items),
            "survey" => TabUnlocked(MenuTab.Locations, found),
            "people" => TabUnlocked(MenuTab.People, found),
            "skills" => TabUnlocked(MenuTab.Skills, found),
            "journal" => TabUnlocked(MenuTab.Journal, found),
            "base" => TabUnlocked(MenuTab.Base, found),
            _ => true,
        };

    /// <summary>Returns whether a base project is shown: it is built, or its source is known and what it must follow is built.</summary>
    public static bool ProjectRevealed(BaseProject project, Func<SourceKind, bool> sourceKnown, Func<string, bool> built)
        => built(project.Id) || (sourceKnown(project.Requires) && (project.NeedsProject == null || built(project.NeedsProject)) && (project.AlsoNeedsProject == null || built(project.AlsoNeedsProject)));

    /// <summary>Returns whether a recipe is listed: every ingredient was held, its station is revealed and its source known.</summary>
    public static bool RecipeKnown(Recipe recipe, Func<string, bool> itemSeen, Func<string, bool> stationRevealed, Func<SourceKind, bool> sourceKnown)
        => recipe.Inputs.Keys.All(itemSeen) && (recipe.Station == null || stationRevealed(recipe.Station)) && (recipe.Source is not { } source || sourceKnown(source));

    /// <summary>Returns the recipes that are listed.</summary>
    public static IReadOnlyList<Recipe> KnownRecipes(IEnumerable<Recipe> recipes, Func<string, bool> itemSeen, Func<string, bool> stationRevealed, Func<SourceKind, bool> sourceKnown)
        => recipes.Where(r => RecipeKnown(r, itemSeen, stationRevealed, sourceKnown)).ToList();

    /// <summary>Returns whether a weapon mod is listed: everything it costs was held and its station is revealed.</summary>
    public static bool ModKnown(WeaponMod mod, Func<string, bool> itemSeen, Func<string, bool> stationRevealed)
        => mod.Cost.Keys.All(itemSeen) && (mod.Station == null || stationRevealed(mod.Station));

    /// <summary>Returns whether the recipe list is long enough to offer filters.</summary>
    public static bool ShowFilters(int recipes)
        => recipes > FilterThreshold;
}
