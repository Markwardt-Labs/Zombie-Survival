namespace Markwardt.ZombieSurvival;

/// <summary>Whether a recipe can be made right now.</summary>
public enum CraftState
{
    /// <summary>Everything is there and the Make button works.</summary>
    Ready,

    /// <summary>The place and the station are right but materials are short.</summary>
    Missing,

    /// <summary>Something other than materials stops it: not at the base, no station, no source, no engineer.</summary>
    Locked,
}

/// <summary>One ingredient of a recipe with how many the player has.</summary>
public sealed record CraftLine(string Id, string Name, int Have, int Need)
{
    /// <summary>Gets whether the bag holds enough.</summary>
    public bool Enough => Have >= Need;
}

/// <summary>One recipe as the crafting page lists it.</summary>
public sealed record CraftEntry(Recipe Recipe, ItemDef Output, string Category, CraftState State, string? Blocker, string? Station, IReadOnlyList<CraftLine> Lines);

/// <summary>A heading with the recipes under it.</summary>
public sealed record CraftGroup(string Category, IReadOnlyList<CraftEntry> Entries);

/// <summary>Which recipes the list shows: one category or all of them, only the ones that can be made now, and only the ones that use or make one item.</summary>
public sealed record CraftFilter(string? Category = null, bool ReadyOnly = false, string? Item = null);

/// <summary>Pure rules of the crafting page: categories, availability, ingredient lines, grouping and filtering.</summary>
public static class CraftingModel
{
    /// <summary>Gets the categories in the order the page lists them.</summary>
    public static IReadOnlyList<string> Categories { get; } = ["Medicine", "Food and drink", "Weapons", "Armor", "Tools", "Gadgets", "Materials"];

    /// <summary>Returns the category a recipe is listed under, by what it makes.</summary>
    public static string CategoryOf(Recipe recipe)
    {
        ItemDef output = ItemCatalog.Get(recipe.Output);
        if (ArmorRules.IsWearable(output.Id))
        {
            return "Armor";
        }

        return output.Kind switch
        {
            ItemKind.Medicine => "Medicine",
            ItemKind.Food => "Food and drink",
            ItemKind.Weapon => "Weapons",
            ItemKind.Tool => "Tools",
            ItemKind.Gadget => "Gadgets",
            _ => "Materials",
        };
    }

    /// <summary>Returns the state a recipe is in from the reason it cannot be made, or null when it can.</summary>
    public static CraftState StateOf(string? blocker)
        => blocker == null ? CraftState.Ready : blocker == "Missing materials" ? CraftState.Missing : CraftState.Locked;

    /// <summary>Returns the name of the base project a recipe needs, or null when it needs none.</summary>
    public static string? StationName(Recipe recipe)
        => recipe.Station == null ? null : BaseProjects.Find(recipe.Station)?.Name ?? recipe.Station;

    /// <summary>Returns the ingredient lines of a recipe with what the bag holds.</summary>
    public static IReadOnlyList<CraftLine> LinesOf(Recipe recipe, Func<string, int> have)
        => recipe.Inputs.Select(i => new CraftLine(i.Key, ItemCatalog.Get(i.Key).Name, have(i.Key), i.Value)).ToList();

    /// <summary>Returns an entry for every recipe.</summary>
    public static IReadOnlyList<CraftEntry> Build(IEnumerable<Recipe> recipes, Func<Recipe, string?> blockerOf, Func<string, int> have)
        => recipes.Select(recipe =>
        {
            string? blocker = blockerOf(recipe);
            return new CraftEntry(recipe, ItemCatalog.Get(recipe.Output), CategoryOf(recipe), StateOf(blocker), blocker, StationName(recipe), LinesOf(recipe, have));
        }).ToList();

    /// <summary>Applies a filter and groups what is left by category, the ones that can be made first and then by name.</summary>
    public static IReadOnlyList<CraftGroup> Group(IEnumerable<CraftEntry> entries, CraftFilter filter)
        => Categories
            .Where(category => filter.Category == null || filter.Category == category)
            .Select(category => new CraftGroup(category, entries
                .Where(e => e.Category == category && (!filter.ReadyOnly || e.State == CraftState.Ready) && (filter.Item == null || e.Recipe.Output == filter.Item || e.Lines.Any(l => l.Id == filter.Item)))
                .OrderBy(e => e.State)
                .ThenBy(e => e.Output.Name, StringComparer.Ordinal)
                .ToList()))
            .Where(group => group.Entries.Count > 0)
            .ToList();

    /// <summary>Returns how many recipes in the entries can be made now.</summary>
    public static int ReadyCount(IEnumerable<CraftEntry> entries)
        => entries.Count(e => e.State == CraftState.Ready);

    /// <summary>Returns the status line over the list: where the recipes can be made and how many can be made now. It names no total.</summary>
    public static string StatusText(bool atBase, bool baseSet, int ready)
        => atBase ? (ready > 0 ? $"At the base. {ready} can be made now." : "At the base.") : baseSet ? "Recipes are made at the base. Go there to craft." : "Pick a base first. Recipes are made at the base.";

    /// <summary>Returns the one line that tells why an entry cannot be made, or null when it can.</summary>
    public static string? Reason(CraftEntry entry)
        => entry.State switch
        {
            CraftState.Ready => null,
            CraftState.Missing => "Short of materials",
            _ => entry.Blocker,
        };
}
