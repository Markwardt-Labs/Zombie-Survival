namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props the fourth round added: camps, construction and relief sites, a police line, a tow yard, yard gear, boats, subway cars and the decor of tunnels.</summary>
    public static IReadOnlyList<string> FourthIds { get; } =
    [
        "barrel_camp", "construction_pit", "food_drive", "traffic_light_pile", "tagged_fence", "police_line", "crushed_cars", "drive_in_sign", "underpass_flood", "market_row",
        "collapsed_scaffold", "fallen_cables", "picnic_table", "bbq_grill", "lawn_chairs", "trampoline", "scarecrow", "sailboat_dry", "kayak_rack",
        "lifeboat", "trawler_hull", "subway_car", "subway_car_open", "tunnel_graffiti", "pipe_bundle", "drip_decal",
    ];

    private static IEnumerable<StreetPropDef> Fourth()
        =>
        [
            New("barrel_camp", 66, 44, 66, 10),
            New("construction_pit", 94, 36, 94, 14),
            New("food_drive", 84, 60, 84, 12),
            New("traffic_light_pile", 60, 58, 60, 8, any: true),
            New("tagged_fence", 84, 46, 84, 6),
            New("police_line", 92, 40, 92, 8, road: true),
            New("crushed_cars", 92, 62, 92, 14, road: true),
            New("drive_in_sign", 50, 100, 16, 6),
            New("underpass_flood", 112, 14, 10, 0, blocks: false, any: true),
            New("market_row", 126, 58, 126, 12),
            New("collapsed_scaffold", 100, 66, 100, 12, any: true),
            New("fallen_cables", 72, 18, 10, 0, blocks: false, any: true),
            New("picnic_table", 60, 32, 60, 10),
            New("bbq_grill", 28, 34, 24, 6),
            New("lawn_chairs", 46, 30, 46, 8),
            New("trampoline", 58, 30, 46, 8),
            New("scarecrow", 26, 54, 14, 5),
            New("sailboat_dry", 114, 76, 114, 14, road: true),
            New("kayak_rack", 72, 42, 72, 8),
            New("lifeboat", 94, 42, 94, 12, any: true),
            New("trawler_hull", 146, 68, 146, 14, road: true),
            New("subway_car", 152, 64, 152, 14, any: true),
            New("subway_car_open", 152, 64, 152, 14, any: true),
            New("tunnel_graffiti", 64, 38, 10, 0, blocks: false, any: true),
            New("pipe_bundle", 84, 38, 10, 0, blocks: false, any: true),
            New("drip_decal", 26, 14, 10, 0, blocks: false, any: true),
        ];
}
