namespace Markwardt.ZombieSurvival;

public static partial class StreetPropCatalog
{
    /// <summary>Gets the ids of the props round eleven added (code name eleventh): quarantine and triage gear, fuel and supply drops, loading bay and harbour tackle, closed shops, parked evacuation cars and dead city kiosks.</summary>
    public static IReadOnlyList<string> EleventhIds { get; } =
    [
        "quarantine_fence", "decon_tunnel", "triage_cots", "specimen_cooler",
        "fuel_bladder", "airdrop_chute", "ration_pallet",
        "jib_crane", "pallet_wall", "skip_bin",
        "rod_rack", "fish_drying_line", "life_ring_post", "rope_coil",
        "shuttered_stall", "produce_rack",
        "family_minivan", "flag_halfmast",
        "kiosk_shuttered", "charging_post", "info_kiosk",
        "quarantine_board", "queue_stanchions", "water_station",
    ];

    private static IEnumerable<StreetPropDef> Eleventh()
        =>
        [
            New("quarantine_fence", 72, 46, 72, 8, road: true),
            New("decon_tunnel", 88, 58, 86, 14, road: true),
            New("triage_cots", 66, 30, 64, 10, any: true),
            New("specimen_cooler", 30, 30, 28, 8),
            New("fuel_bladder", 78, 26, 76, 12, road: true),
            New("airdrop_chute", 60, 38, 58, 12, any: true),
            New("ration_pallet", 52, 34, 52, 12, any: true),
            New("jib_crane", 84, 88, 22, 10),
            New("pallet_wall", 72, 52, 70, 10, any: true),
            New("skip_bin", 64, 40, 62, 14, any: true),
            New("rod_rack", 40, 46, 36, 6),
            New("fish_drying_line", 72, 54, 68, 6),
            New("life_ring_post", 20, 58, 10, 6),
            New("rope_coil", 38, 16, 36, 8, any: true),
            New("shuttered_stall", 66, 60, 64, 12),
            New("produce_rack", 52, 44, 50, 10),
            New("family_minivan", 100, 50, 100, 18, road: true),
            New("flag_halfmast", 36, 92, 12, 6, any: true),
            New("kiosk_shuttered", 54, 62, 52, 12, any: true),
            New("charging_post", 20, 56, 16, 6, any: true),
            New("info_kiosk", 30, 66, 26, 8, any: true),
            New("quarantine_board", 36, 62, 28, 6),
            New("queue_stanchions", 74, 26, 72, 6, any: true),
            New("water_station", 58, 42, 56, 10),
        ];
}
