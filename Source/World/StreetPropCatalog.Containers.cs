namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    private static IEnumerable<StreetPropDef> Containers()
        =>
        [
            New("duffel_st", 26, 16, 22, 4, any: true),
            New("cargo_crate", 40, 36, 36, 12, any: true),
            New("bus_locker", 30, 46, 27, 8),
            New("army_crate", 44, 32, 40, 12, any: true),
            New("crash_cart_st", 30, 38, 24, 8),
            New("maint_box", 28, 34, 26, 8),
            New("toolbox_st", 28, 18, 24, 6, any: true),
            New("emergency_locker", 24, 50, 22, 6),
            New("ticket_machine", 24, 46, 22, 6),
            New("subway_kiosk", 44, 54, 40, 10),
            New("reliquary_chest", 36, 28, 32, 10),
        ];
}
