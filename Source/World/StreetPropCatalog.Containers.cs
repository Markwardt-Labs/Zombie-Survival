namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    private static IEnumerable<StreetPropDef> Containers()
        =>
        [
            New("duffel_st", 26, 16, 24, 4, any: true),
            New("cargo_crate", 40, 36, 38, 12, any: true),
            New("bus_locker", 30, 46, 30, 8),
            New("army_crate", 44, 32, 42, 12, any: true),
            New("crash_cart_st", 30, 38, 26, 8),
            New("maint_box", 28, 34, 28, 8),
            New("toolbox_st", 28, 18, 26, 6, any: true),
            New("emergency_locker", 24, 50, 24, 6),
            New("ticket_machine", 24, 46, 24, 6),
            New("subway_kiosk", 44, 54, 40, 10),
            New("reliquary_chest", 36, 28, 34, 10),
        ];
}
