namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props the fifth round added for the thinner districts: yard pieces, decontamination and oxygen gear, army posts and vehicles, tanks and belts, harbour gear, Old Town yard pieces, ground debris and two tunnel pieces.</summary>
    public static IReadOnlyList<string> SixthIds { get; } =
    [
        "playhouse", "hedge_row", "rv_camper", "birdbath", "hazmat_tent", "oxygen_tanks", "hospital_pylon", "watch_tower", "hesco_wall", "scout_car", "mg_nest", "searchlight_tower",
        "oil_tank", "conveyor_belt", "steel_beams", "dump_truck", "chemical_totes", "crab_pot_tower", "tarped_boat", "harbor_beacon", "fish_rack", "hitching_post", "broken_column",
        "iron_arch", "flower_cart", "burn_mark", "glass_shards", "paper_litter", "leaf_drift", "acid_pool", "drag_blood", "rubble_scatter", "rail_signal_dead", "valve_manifold",
    ];

    private static IEnumerable<StreetPropDef> Sixth()
        =>
        [
            New("playhouse", 44, 40, 44, 10),
            New("hedge_row", 80, 30, 80, 8),
            New("rv_camper", 126, 62, 126, 16, road: true),
            New("birdbath", 18, 30, 14, 6),
            New("hazmat_tent", 84, 52, 84, 12),
            New("oxygen_tanks", 34, 40, 34, 8),
            New("hospital_pylon", 26, 72, 14, 6),
            New("watch_tower", 40, 104, 38, 8),
            New("hesco_wall", 72, 36, 72, 10),
            New("scout_car", 92, 42, 92, 16, road: true),
            New("mg_nest", 58, 34, 58, 12, any: true),
            New("searchlight_tower", 30, 86, 28, 6),
            New("oil_tank", 100, 52, 100, 14),
            New("conveyor_belt", 112, 48, 112, 10, any: true),
            New("steel_beams", 92, 32, 92, 8, any: true),
            New("dump_truck", 136, 66, 136, 20, road: true),
            New("chemical_totes", 58, 40, 58, 12),
            New("crab_pot_tower", 44, 42, 44, 10),
            New("tarped_boat", 104, 50, 104, 14, road: true),
            New("harbor_beacon", 24, 100, 14, 6),
            New("fish_rack", 72, 46, 72, 8),
            New("hitching_post", 50, 26, 50, 6),
            New("broken_column", 28, 66, 28, 8, any: true),
            New("iron_arch", 84, 66, 84, 6, any: true),
            New("flower_cart", 50, 46, 50, 10),
            New("burn_mark", 64, 14, 10, 0, blocks: false, any: true),
            New("glass_shards", 52, 10, 10, 0, blocks: false, any: true),
            New("paper_litter", 46, 10, 10, 0, blocks: false, any: true),
            New("leaf_drift", 50, 10, 10, 0, blocks: false, any: true),
            New("acid_pool", 36, 10, 10, 0, blocks: false, any: true),
            New("drag_blood", 64, 10, 10, 0, blocks: false, any: true),
            New("rubble_scatter", 44, 14, 10, 0, blocks: false, any: true),
            New("rail_signal_dead", 18, 50, 14, 6, any: true),
            New("valve_manifold", 52, 46, 52, 8, any: true),
        ];
}
