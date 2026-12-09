namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the tunnel props round thirteen added: maintenance gear, refugee camps, station fittings, hanging cables and flooded stretches. All of them are placed only in tunnels and the subway.</summary>
    public static IReadOnlyList<string> UndergroundIds { get; } =
    [
        "maint_cart", "broken_escalator", "fare_gates", "refugee_tents", "rail_handcar", "hanging_cables", "flood_reflect",
        "drip_pipe", "emergency_light", "sleeping_bags", "rat_nest", "seat_barricade", "platform_sign", "station_poster",
    ];

    private static IEnumerable<StreetPropDef> Underground()
        =>
        [
            New("maint_cart", 54, 30, 54, 10, any: true),
            New("broken_escalator", 96, 66, 94, 10, any: true),
            New("fare_gates", 48, 34, 48, 8, any: true),
            New("refugee_tents", 78, 44, 76, 12, any: true),
            New("rail_handcar", 70, 34, 68, 12, any: true),
            New("hanging_cables", 56, 46, 10, 0, blocks: false, any: true),
            New("flood_reflect", 96, 14, 10, 0, blocks: false, any: true),
            New("drip_pipe", 26, 58, 10, 0, blocks: false, any: true),
            New("emergency_light", 22, 44, 10, 0, blocks: false, any: true),
            New("sleeping_bags", 54, 14, 10, 0, blocks: false, any: true),
            New("rat_nest", 36, 20, 36, 8, any: true),
            New("seat_barricade", 64, 34, 62, 10, any: true),
            New("platform_sign", 52, 44, 10, 0, blocks: false, any: true),
            New("station_poster", 40, 44, 10, 0, blocks: false, any: true),
        ];
}
