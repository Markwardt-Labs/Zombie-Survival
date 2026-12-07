namespace Markwardt.ZombieSurvival;

/// <summary>The two props of a safehouse. They are listed for the manor room type only, so the ordinary furnishing never picks them up: <see cref="SafehousePlanner"/> places them.</summary>
public static partial class PropCatalog
{
    private static IEnumerable<PropDef> Safehouse()
    {
        RoomType[] none = [RoomType.Manor];
        return
        [
            Flat("safe_bed", "Safe Bed", 56, 22, none),
            Floor("supply_cache", "Supply Cache", 34, 30, 12, none, ContainerKind.Crate),
        ];
    }
}
