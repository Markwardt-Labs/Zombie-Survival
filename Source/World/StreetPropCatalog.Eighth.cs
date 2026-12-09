namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props the seventh round added (code name eighth): vehicles and boats, signs and flags, trees and bushes, park, playground and graveyard pieces and district fixtures.</summary>
    public static IReadOnlyList<string> EighthIds { get; } =
    [
        "fire_engine", "school_bus", "box_truck", "utility_trailer", "tram_car", "boxcar", "jet_skis", "swamped_dinghy",
        "street_name_sign", "direction_post", "banner_poles", "flag_row", "road_closed_sign", "bus_stop_pole", "evac_route_sign", "welcome_billboard",
        "maple_tree", "pine_pair", "birch_clump", "flowering_bush", "rose_trellis", "willow_tree",
        "gazebo", "bench_pair", "recycling_bins", "chess_tables", "seesaw_pair", "monkey_bars", "sandbox",
        "obelisk_grave", "angel_grave", "open_grave",
        "sentry_booth", "supply_drop", "wrapped_pallets", "drum_rack", "fuel_pump_dock", "wheelchair_row", "ornate_lamp", "tram_stop_shelter",
    ];

    private static IEnumerable<StreetPropDef> Eighth()
        =>
        [
            New("fire_engine", 150, 60, 150, 16, road: true),
            New("school_bus", 156, 56, 156, 16, road: true),
            New("box_truck", 132, 58, 132, 16, road: true),
            New("utility_trailer", 90, 34, 88, 12, road: true),
            New("tram_car", 168, 62, 168, 14, road: true),
            New("boxcar", 170, 58, 170, 14, any: true),
            New("jet_skis", 66, 28, 64, 10),
            New("swamped_dinghy", 80, 30, 78, 10, any: true),
            New("street_name_sign", 40, 70, 16, 6),
            New("direction_post", 36, 76, 14, 6),
            New("banner_poles", 70, 84, 62, 6),
            New("flag_row", 80, 80, 74, 6, any: true),
            New("road_closed_sign", 56, 48, 56, 6, road: true),
            New("bus_stop_pole", 22, 66, 12, 6),
            New("evac_route_sign", 30, 72, 14, 6),
            New("welcome_billboard", 90, 80, 76, 8),
            New("maple_tree", 76, 96, 46, 8),
            New("pine_pair", 60, 100, 40, 8),
            New("birch_clump", 54, 92, 32, 8),
            New("flowering_bush", 40, 26, 38, 8),
            New("rose_trellis", 44, 58, 40, 6),
            New("willow_tree", 84, 96, 20, 8),
            New("gazebo", 80, 70, 74, 12),
            New("bench_pair", 80, 28, 78, 8),
            New("recycling_bins", 46, 32, 44, 8),
            New("chess_tables", 58, 30, 58, 8),
            New("seesaw_pair", 56, 28, 56, 6),
            New("monkey_bars", 66, 48, 64, 6),
            New("sandbox", 52, 20, 50, 10),
            New("obelisk_grave", 28, 62, 26, 6),
            New("angel_grave", 30, 58, 26, 6),
            New("open_grave", 48, 22, 46, 8),
            New("sentry_booth", 38, 56, 34, 10),
            New("supply_drop", 56, 40, 52, 10),
            New("wrapped_pallets", 60, 44, 60, 10, any: true),
            New("drum_rack", 64, 40, 62, 10),
            New("fuel_pump_dock", 40, 52, 40, 8),
            New("wheelchair_row", 54, 28, 52, 6),
            New("ornate_lamp", 18, 88, 16, 6),
            New("tram_stop_shelter", 70, 56, 68, 8, any: true),
        ];
}
