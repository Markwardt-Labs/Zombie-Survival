namespace Markwardt.ZombieSurvival;

/// <summary>The outdoor props that dress the planned districts and the world events.</summary>
public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props that only the planned districts use, which the ordinary streets never place.</summary>
    public static IReadOnlyList<string> DistrictIds { get; } =
    [
        "sandbag_wall", "army_truck", "army_jeep", "rubble_pile_small", "rubble_slab", "pipe_stack", "storage_tank", "boat_trailer", "stone_fountain", "sewer_grate",
        "subway_sign", "hazard_barrel", "generator_trailer", "antenna_post", "ambulance_wreck", "hospital_sign", "forklift_st", "mooring_post", "fishing_net", "stone_wall_low",
        "monument_obelisk", "barbed_wire", "supply_crate", "flare_plume",
    ];

    private static IEnumerable<StreetPropDef> Districts()
        =>
        [
            New("sandbag_wall", 96, 34, 92, 12, road: true),
            New("army_truck", 132, 66, 130, 22, road: true),
            New("army_jeep", 84, 42, 78, 18, road: true),
            New("rubble_pile_small", 60, 30, 54, 10, any: true),
            New("rubble_slab", 72, 36, 68, 10, any: true),
            New("pipe_stack", 84, 34, 82, 12),
            New("storage_tank", 46, 74, 46, 14),
            New("boat_trailer", 112, 50, 112, 14, road: true),
            New("stone_fountain", 56, 46, 54, 14),
            New("sewer_grate", 36, 10, 10, 0, blocks: false, road: true),
            New("subway_sign", 22, 62, 15, 6, any: true),
            New("hazard_barrel", 18, 28, 17, 8),
            New("generator_trailer", 72, 44, 72, 14, road: true),
            New("antenna_post", 20, 96, 11, 6),
            New("ambulance_wreck", 112, 52, 106, 20, road: true),
            New("hospital_sign", 40, 70, 18, 6),
            New("forklift_st", 54, 46, 52, 14, road: true),
            New("mooring_post", 14, 26, 9, 6),
            New("fishing_net", 46, 22, 44, 8),
            New("stone_wall_low", 72, 32, 70, 8),
            New("monument_obelisk", 26, 100, 26, 8),
            New("barbed_wire", 62, 20, 60, 6, road: true),
            New("supply_crate", 38, 30, 38, 10, any: true),
            New("flare_plume", 40, 120, 8, 4, blocks: false),
        ];
}
