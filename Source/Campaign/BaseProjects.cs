namespace Markwardt.ZombieSurvival;

/// <summary>The catalog of base projects and the rules that combine them.</summary>
public static class BaseProjects
{
    public static readonly string Kitchen = "kitchen";

    public static readonly string Garden = "garden";

    public static readonly string FuelStore = "fuelstore";

    public static readonly string Palisade = "palisade";

    public static readonly string Windows = "windows";

    public static readonly string WatchPost = "watchpost";

    public static readonly string Armory = "armory";

    public static readonly string Purifier = "purifier";

    public static readonly string Workbench = "workbench";

    public static IReadOnlyList<BaseProject> All { get; } =
    [
        new() { Id = Kitchen, Name = "Kitchen", Requires = SourceKind.Food, Description = "Cook meals and soups from raw food.", Cost = new() { ["planks"] = 4, ["scrap"] = 2, ["nails"] = 4 } },
        new() { Id = Garden, Name = "Garden Beds", Requires = SourceKind.Food, Description = "Grows a can of beans for the storage every few minutes.", Cost = new() { ["planks"] = 6, ["cloth"] = 4 } },
        new() { Id = FuelStore, Name = "Fuel Store", Requires = SourceKind.Fuel, Description = "Safe storage for fuel, so fuel based gear can be made.", Cost = new() { ["scrap"] = 6, ["planks"] = 4 } },
        new() { Id = Windows, Name = "Barricaded Windows", Requires = SourceKind.Materials, Description = "Raiders have a harder time getting in.", Cost = new() { ["planks"] = 10, ["nails"] = 10 }, Defense = 2 },
        new() { Id = Palisade, Name = "Palisade", Requires = SourceKind.Materials, Description = "A wall of sharpened timber around the base.", Cost = new() { ["planks"] = 12, ["nails"] = 12, ["scrap"] = 4 }, Defense = 3, Threat = 2 },
        new() { Id = WatchPost, Name = "Watch Post", Requires = SourceKind.Materials, Description = "Guards see raids coming and hit harder.", Cost = new() { ["planks"] = 8, ["scrap"] = 6, ["nails"] = 8 }, Defense = 2 },
        new() { Id = Armory, Name = "Armory", Requires = SourceKind.LightWeapons, Description = "Racks for guard gear and sturdier weapons.", Cost = new() { ["scrap"] = 10, ["planks"] = 6, ["nails"] = 8 }, Defense = 3, Threat = 2 },
        new() { Id = Purifier, Name = "Water Purifier", Requires = SourceKind.Water, Description = "Makes dirty water safe to drink.", Cost = new() { ["scrap"] = 6, ["cloth"] = 4, ["planks"] = 4 } },
        new() { Id = Workbench, Name = "Advanced Workbench", Requires = SourceKind.Parts, Description = "Advanced recipes, and weapons can be repaired at the base.", Cost = new() { ["scrap"] = 12, ["nails"] = 10, ["planks"] = 8 }, Threat = 2 },
    ];

    /// <summary>Returns a project by id, or null.</summary>
    public static BaseProject? Find(string id)
        => All.FirstOrDefault(p => p.Id == id);

    /// <summary>Returns the total defense of a set of built projects.</summary>
    public static int Defense(IEnumerable<string> built)
        => built.Select(Find).Sum(p => p?.Defense ?? 0);

    /// <summary>Returns the total threat of a set of built projects; a bare base has none.</summary>
    public static int Threat(IEnumerable<string> built)
        => built.Select(Find).Sum(p => p?.Threat ?? 0);
}
