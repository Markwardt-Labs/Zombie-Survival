namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props round eight added (code name ninth): ten vehicles and five props for each district.</summary>
    public static IReadOnlyList<string> NinthIds { get; } =
    [
        "ambulance_boxy", "paramedic_suv", "police_cruiser_suv", "police_van", "stake_pickup", "tractor", "golf_cart", "flatbed_tow", "cement_mixer", "armored_carrier",
        "glass_bus_shelter", "planter_wall", "garage_gate", "transit_map_board", "steel_sculpture",
        "triage_sign", "oxygen_cart", "decon_shower", "hazmat_bins", "ambulance_canopy",
        "hesco_gate", "ammo_stack", "field_tent_small", "landing_marker", "barracks_sign",
        "gantry_leg", "coil_rack", "tank_row", "torch_cart", "hopper_bin",
        "harbor_crane", "anchor_display", "boil_pot", "cleat_pile", "harbor_bell",
        "wellhead", "cannon_display", "clock_pillar", "lantern_stand", "stone_bench_row",
        "plastic_tub", "lawn_mower", "garden_gnomes", "moving_pile", "yard_signs",
        "bike_share_dock", "patio_heater", "cafe_rail", "vendor_umbrella", "signal_pole",
    ];

    private static IEnumerable<StreetPropDef> Ninth()
        =>
        [
            New("ambulance_boxy", 104, 54, 104, 20, road: true),
            New("paramedic_suv", 92, 42, 92, 18, road: true),
            New("police_cruiser_suv", 92, 42, 92, 18, road: true),
            New("police_van", 104, 54, 104, 20, road: true),
            New("stake_pickup", 100, 52, 100, 18, road: true),
            New("tractor", 84, 58, 84, 18, road: true),
            New("golf_cart", 54, 34, 54, 12, road: true),
            New("flatbed_tow", 124, 58, 124, 20, road: true),
            New("cement_mixer", 120, 62, 120, 22, road: true),
            New("armored_carrier", 116, 54, 116, 20, road: true),
            New("glass_bus_shelter", 70, 52, 68, 8),
            New("planter_wall", 64, 34, 62, 10),
            New("garage_gate", 56, 52, 54, 8),
            New("transit_map_board", 30, 66, 14, 6),
            New("steel_sculpture", 40, 74, 26, 10),
            New("triage_sign", 34, 60, 28, 6),
            New("oxygen_cart", 26, 36, 22, 6),
            New("decon_shower", 44, 66, 44, 14),
            New("hazmat_bins", 40, 28, 38, 10),
            New("ambulance_canopy", 90, 60, 86, 14, any: true),
            New("hesco_gate", 80, 44, 78, 12),
            New("ammo_stack", 44, 30, 44, 10),
            New("field_tent_small", 56, 48, 54, 10),
            New("landing_marker", 60, 14, 10, 0, blocks: false, any: true),
            New("barracks_sign", 38, 56, 28, 6),
            New("gantry_leg", 36, 114, 34, 10),
            New("coil_rack", 64, 40, 64, 12),
            New("tank_row", 90, 56, 88, 14),
            New("torch_cart", 34, 36, 30, 8),
            New("hopper_bin", 46, 56, 44, 12),
            New("harbor_crane", 50, 90, 36, 10),
            New("anchor_display", 30, 44, 28, 6),
            New("boil_pot", 36, 34, 36, 8),
            New("cleat_pile", 46, 20, 46, 8, any: true),
            New("harbor_bell", 22, 54, 20, 6),
            New("wellhead", 40, 40, 38, 12),
            New("cannon_display", 52, 30, 50, 10, any: true),
            New("clock_pillar", 22, 96, 16, 6),
            New("lantern_stand", 16, 80, 14, 6),
            New("stone_bench_row", 76, 26, 74, 8),
            New("plastic_tub", 46, 16, 44, 10, any: true),
            New("lawn_mower", 34, 26, 32, 8),
            New("garden_gnomes", 40, 26, 40, 6),
            New("moving_pile", 44, 24, 42, 8, any: true),
            New("yard_signs", 44, 30, 40, 6),
            New("bike_share_dock", 64, 30, 64, 8),
            New("patio_heater", 18, 62, 16, 6),
            New("cafe_rail", 72, 24, 72, 6),
            New("vendor_umbrella", 54, 60, 40, 8),
            New("signal_pole", 18, 88, 12, 6),
        ];
}
