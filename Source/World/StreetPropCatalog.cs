namespace Markwardt.ZombieSurvival;

/// <summary>Every outdoor prop that can be placed along the streets.</summary>
public static class StreetPropCatalog
{
    private static readonly Dictionary<string, StreetPropDef> props = Build();

    /// <summary>Gets all outdoor props.</summary>
    public static IReadOnlyCollection<StreetPropDef> All => props.Values;

    /// <summary>Looks a prop up by id.</summary>
    public static StreetPropDef Get(string id)
        => props[id];

    private static Dictionary<string, StreetPropDef> Build()
    {
        List<StreetPropDef> list =
        [
            New("lamp_post", 14, 78, 8, 6),
            New("bench", 44, 26, 40, 10),
            New("hydrant", 14, 22, 10, 8),
            New("trash_can", 16, 24, 12, 8),
            New("dumpster", 56, 40, 52, 14),
            New("mailbox", 16, 30, 12, 8),
            New("bus_stop", 80, 62, 70, 10),
            New("tree_dead", 60, 110, 10, 8),
            New("tree_oak", 84, 124, 12, 8),
            New("bush", 36, 24, 30, 8, blocks: false),
            New("car_sedan", 92, 42, 86, 18, road: true),
            New("car_van", 104, 54, 98, 20, road: true),
            New("car_wreck", 92, 38, 86, 18, road: true),
            New("truck", 128, 64, 122, 22, road: true),
            New("barricade_wood", 60, 34, 56, 10, road: true),
            New("barricade_sandbags", 56, 28, 52, 12, road: true),
            New("cone", 12, 16, 8, 6, blocks: false, road: true),
            New("debris", 36, 14, 30, 8, blocks: false, road: true),
            New("stop_sign", 14, 56, 6, 6),
            New("news_box", 16, 28, 12, 8),
            New("phone_booth", 22, 56, 18, 10),
            New("planter", 28, 26, 24, 10),
            New("fence_chain", 48, 36, 44, 6),
            New("crate_pile", 40, 30, 36, 12),
        ];
        return list.ToDictionary(p => p.Id);
    }

    private static StreetPropDef New(string id, int width, int height, int footWidth, int footDepth, bool blocks = true, bool road = false)
        => new() { Id = id, Width = width, Height = height, FootWidth = footWidth, FootDepth = footDepth, Blocks = blocks, Road = road };
}
