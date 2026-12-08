namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the large set pieces only the street ends use, deep enough that a few of them close the whole width of a street.</summary>
    public static IReadOnlyList<string> EndIds { get; } = ["crashed_bus", "container_stack", "rubble_heap_large", "jersey_wall_row", "construction_hoarding"];

    private static IEnumerable<StreetPropDef> Ends()
        =>
        [
            New("crashed_bus", 150, 62, 150, 30, any: true),
            New("container_stack", 150, 112, 150, 26, any: true),
            New("rubble_heap_large", 140, 100, 138, 44, any: true),
            New("jersey_wall_row", 130, 34, 128, 16, any: true),
            New("construction_hoarding", 112, 72, 112, 12, any: true),
        ];
}
