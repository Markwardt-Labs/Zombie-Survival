namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>The ids of the props that only stand on roofs.</summary>
    public static IReadOnlyList<string> RoofIds { get; } =
    [
        "roof_ac", "roof_vent", "roof_skylight", "roof_water_tank", "roof_antenna", "roof_dish", "roof_chimney",
        "roof_cables", "roof_tarp", "roof_bedroll", "roof_chair", "roof_locker", "roof_crate",
        "roof_helipad", "roof_heli_wreck", "roof_sniper_nest", "roof_clothesline", "roof_dish_array", "roof_flagpole", "roof_radar", "roof_hotel_frame",
        "roof_skylight_row", "roof_brazier", "roof_barrels", "roof_turbine",
        "roof_solar", "roof_duct", "roof_garden", "roof_coop", "roof_grill", "roof_lounge", "roof_pipes", "roof_lean_to", "roof_tyres",
    ];

    private static IEnumerable<StreetPropDef> Roofs()
        =>
        [
            New("roof_ac", 46, 34, 46, 12),
            New("roof_vent", 26, 30, 20, 8),
            New("roof_skylight", 56, 26, 54, 14),
            New("roof_water_tank", 58, 84, 44, 14),
            New("roof_antenna", 16, 76, 13, 6),
            New("roof_dish", 36, 34, 24, 8),
            New("roof_chimney", 28, 56, 28, 12),
            New("roof_cables", 60, 8, 10, 0, blocks: false),
            New("roof_tarp", 54, 10, 10, 0, blocks: false),
            New("roof_bedroll", 44, 12, 10, 0, blocks: false),
            New("roof_chair", 26, 24, 22, 8),
            New("roof_locker", 24, 50, 24, 8),
            New("roof_crate", 38, 28, 36, 10),
            New("roof_helipad", 96, 28, 10, 0, blocks: false),
            New("roof_heli_wreck", 72, 44, 44, 14),
            New("roof_sniper_nest", 64, 38, 64, 12),
            New("roof_clothesline", 66, 34, 66, 6),
            New("roof_dish_array", 42, 34, 28, 10),
            New("roof_flagpole", 24, 36, 12, 6),
            New("roof_radar", 50, 48, 36, 14),
            New("roof_hotel_frame", 60, 50, 60, 8),
            New("roof_skylight_row", 80, 28, 80, 12),
            New("roof_brazier", 24, 34, 24, 8),
            New("roof_barrels", 34, 30, 34, 10),
            New("roof_turbine", 30, 36, 30, 8),
            New("roof_solar", 88, 34, 84, 10),
            New("roof_duct", 98, 38, 96, 12),
            New("roof_garden", 82, 38, 80, 12),
            New("roof_coop", 52, 48, 48, 12),
            New("roof_grill", 56, 36, 52, 10),
            New("roof_lounge", 62, 52, 52, 10),
            New("roof_pipes", 40, 50, 40, 8),
            New("roof_lean_to", 68, 40, 64, 12),
            New("roof_tyres", 44, 32, 44, 10),
        ];
}
