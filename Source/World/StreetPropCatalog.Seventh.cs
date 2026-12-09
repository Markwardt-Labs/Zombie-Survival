namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props the sixth round added, grouped by the district they suit: Downtown, Midtown, the Suburbs, Medical, Military, Industrial, Waterfront and Old Town.</summary>
    public static IReadOnlyList<string> SeventhIds { get; } =
    [
        "subway_entrance", "steam_stack", "planter_trees", "stock_ticker", "limo_wreck", "bike_rack_full", "parking_gate", "art_sculpture", "coffee_cart", "basketball_hoop", "garden_shed",
        "clothesline_yard", "triage_board", "biohazard_bins", "defib_post", "ammo_crates", "barbed_coil", "field_kitchen", "radio_mast", "gas_cylinder_rack", "welding_cart", "boiler_tank",
        "portal_crane", "buoy_pile", "trailered_boat", "piling_gulls", "oyster_barrels", "water_trough", "anvil_forge", "notice_post",
    ];

    private static IEnumerable<StreetPropDef> Seventh()
        =>
        [
            New("subway_entrance", 60, 56, 58, 10),
            New("steam_stack", 22, 68, 18, 6),
            New("planter_trees", 84, 50, 80, 10, any: true),
            New("stock_ticker", 30, 66, 16, 6),
            New("limo_wreck", 130, 40, 128, 18, road: true),
            New("bike_rack_full", 56, 26, 56, 6),
            New("parking_gate", 72, 50, 68, 10),
            New("art_sculpture", 34, 60, 28, 8),
            New("coffee_cart", 46, 46, 42, 10),
            New("basketball_hoop", 60, 80, 16, 6),
            New("garden_shed", 62, 54, 58, 12),
            New("clothesline_yard", 74, 48, 72, 6),
            New("triage_board", 52, 56, 48, 6),
            New("biohazard_bins", 38, 28, 38, 10),
            New("defib_post", 16, 46, 12, 6),
            New("ammo_crates", 52, 34, 50, 10),
            New("barbed_coil", 70, 28, 68, 8, any: true),
            New("field_kitchen", 60, 50, 54, 12),
            New("radio_mast", 36, 108, 35, 8),
            New("gas_cylinder_rack", 50, 30, 50, 8),
            New("welding_cart", 36, 40, 32, 8),
            New("boiler_tank", 58, 66, 54, 14),
            New("portal_crane", 92, 112, 90, 8, any: true),
            New("buoy_pile", 40, 30, 38, 10),
            New("trailered_boat", 100, 48, 98, 16, road: true),
            New("piling_gulls", 36, 56, 32, 8),
            New("oyster_barrels", 44, 38, 44, 12),
            New("water_trough", 50, 28, 48, 10),
            New("anvil_forge", 62, 34, 60, 10),
            New("notice_post", 40, 68, 34, 8),
        ];
}
