namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props that only the variety pass adds (<see cref="StreetVariety"/>): extra street furniture, stalls, shrines, district gear and road vehicles.</summary>
    public static IReadOnlyList<string> VarietyIds { get; } =
    [
        "bus_bench", "news_rack", "food_cart", "market_stall", "flower_box", "traffic_light", "street_clock", "memorial_shrine", "bulletin_board", "mural_wall",
        "plaza_fountain", "statue_bust", "lobster_traps", "buoy_cluster", "tank_trap", "sandbag_nest", "crane_base", "medical_tent", "gurney_st", "generator_st",
        "tent_dome", "cafe_set", "police_barrier", "arrow_board", "luggage_heap", "taxi", "police_car", "ambulance", "mail_truck", "ice_cream_truck",
        "overturned_car", "tow_truck", "pickup", "motorcycle",
    ];

    private static IEnumerable<StreetPropDef> Variety()
        =>
        [
            New("bus_bench", 50, 30, 50, 10),
            New("news_rack", 28, 32, 26, 8),
            New("food_cart", 58, 60, 52, 10),
            New("market_stall", 74, 60, 74, 12),
            New("flower_box", 42, 26, 40, 9),
            New("traffic_light", 16, 78, 10, 6),
            New("street_clock", 18, 84, 12, 6),
            New("memorial_shrine", 40, 32, 38, 10),
            New("bulletin_board", 46, 58, 38, 6),
            New("mural_wall", 78, 52, 78, 6),
            New("plaza_fountain", 96, 58, 96, 16),
            New("statue_bust", 26, 56, 24, 8),
            New("lobster_traps", 44, 36, 44, 12, any: true),
            New("buoy_cluster", 34, 30, 34, 8, any: true),
            New("tank_trap", 38, 30, 32, 10, any: true),
            New("sandbag_nest", 74, 42, 74, 14, road: true),
            New("crane_base", 56, 84, 50, 14),
            New("medical_tent", 92, 60, 82, 14),
            New("gurney_st", 48, 30, 46, 10, any: true),
            New("generator_st", 36, 30, 36, 10, any: true),
            New("tent_dome", 50, 38, 50, 12),
            New("cafe_set", 46, 58, 45, 10),
            New("police_barrier", 56, 34, 56, 8, road: true),
            New("arrow_board", 60, 62, 54, 12, road: true),
            New("luggage_heap", 44, 26, 44, 8, any: true),
            New("taxi", 92, 42, 92, 18, road: true),
            New("police_car", 92, 42, 92, 18, road: true),
            New("ambulance", 104, 54, 104, 20, road: true),
            New("mail_truck", 104, 54, 104, 20, road: true),
            New("ice_cream_truck", 104, 54, 104, 20, road: true),
            New("overturned_car", 92, 42, 90, 16, road: true),
            New("tow_truck", 120, 58, 118, 20, road: true),
            New("pickup", 100, 46, 100, 18, road: true),
            New("motorcycle", 40, 26, 40, 6, any: true),
        ];
}
