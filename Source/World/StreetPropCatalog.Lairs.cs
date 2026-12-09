namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    private static IEnumerable<StreetPropDef> Lairs()
        =>
        [
            New("lair_pen", 120, 56, 110, 0, blocks: false, road: true),
            New("lair_cage", 72, 60, 70, 12),
            New("lair_nest", 110, 40, 100, 0, blocks: false, road: true),
        ];
}
