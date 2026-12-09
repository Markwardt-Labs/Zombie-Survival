namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props round eleven added: the small pieces of halls, wards, garages, barracks, parlours, shops and offices of the least varied building types.</summary>
    public static IReadOnlyList<string> EleventhIds { get; } =
    [
        "boot_tray", "hall_tree", "drip_pole", "curtain_screen", "tool_tray", "folded_cots", "bunker_sandbags", "plan_table", "stanchion_rope", "bier",
        "memorial_table", "dryer_chair", "seedling_bench", "milliner_stand", "strip_door", "fitting_step", "gauge_panel", "dock_coil", "light_table", "ledger_stand",
    ];

    /// <summary>Gets the ids of the room details round eleven added: boarded and barricaded windows, an abandoned camp, a body under a sheet, a worn path and handprints on the wall, placed by the ruin of the building.</summary>
    public static IReadOnlyList<string> EleventhDetailIds { get; } = ["mattress_barricade", "taped_window", "abandoned_camp", "sheeted_body", "wear_path", "wall_handprints"];

    private static IEnumerable<PropDef> Eleventh()
        =>
        [
            Floor("boot_tray", "Boot Tray", 28, 10, 4, [RoomType.Hall, RoomType.Lobby, RoomType.Living]),
            Back("hall_tree", "Hall Tree", 22, 54, 4, [RoomType.Hall, RoomType.Lobby, RoomType.Bedroom]),
            Floor("drip_pole", "Drip Pole", 14, 46, 4, [RoomType.Medical, RoomType.Lobby, RoomType.Storage]),
            Floor("curtain_screen", "Curtain Screen", 44, 44, 4, [RoomType.Medical, RoomType.Bedroom, RoomType.Hall, RoomType.Lobby, RoomType.Office, RoomType.Storage]),
            Floor("tool_tray", "Tool Tray", 28, 28, 6, [RoomType.Garage, RoomType.Workshop, RoomType.Storage]),
            Floor("folded_cots", "Folded Cots", 34, 24, 8, [RoomType.Bedroom, RoomType.Hall, RoomType.Storage, RoomType.Cell]),
            Floor("bunker_sandbags", "Sandbags", 40, 20, 8, [RoomType.Hall, RoomType.Garage, RoomType.Storage]),
            Floor("plan_table", "Plan Table", 46, 30, 10, [RoomType.Office, RoomType.Lobby, RoomType.Workshop]),
            Floor("stanchion_rope", "Rope Stanchions", 40, 24, 4, [RoomType.Lobby, RoomType.Vault, RoomType.Hall, RoomType.Sanctuary]),
            Floor("bier", "Bier", 54, 24, 8, [RoomType.Sanctuary, RoomType.Medical, RoomType.Hall]),
            Floor("memorial_table", "Memorial Table", 38, 34, 8, [RoomType.Sanctuary, RoomType.Lobby, RoomType.Hall, RoomType.Living]),
            Floor("dryer_chair", "Dryer Chair", 28, 44, 8, [RoomType.Shop, RoomType.Bathroom]),
            Floor("seedling_bench", "Seedling Bench", 48, 30, 8, [RoomType.Shop, RoomType.Workshop, RoomType.Storage]),
            Floor("milliner_stand", "Hat Form", 16, 44, 4, [RoomType.Shop, RoomType.Bedroom, RoomType.Workshop]),
            Floor("strip_door", "Strip Curtain", 36, 46, 4, [RoomType.Kitchen, RoomType.Storage, RoomType.Workshop]),
            Floor("fitting_step", "Fitting Step", 36, 10, 6, [RoomType.Shop, RoomType.Bedroom]),
            Back("gauge_panel", "Gauge Panel", 26, 30, 0, [RoomType.Workshop, RoomType.Garage, RoomType.Office, RoomType.Storage], blocks: false, wallHeight: 58),
            Floor("dock_coil", "Coiled Line", 26, 14, 6, [RoomType.Garage, RoomType.Workshop, RoomType.Storage]),
            Back("light_table", "Film Viewer", 36, 26, 0, [RoomType.Medical, RoomType.Office], blocks: false, wallHeight: 56),
            Floor("ledger_stand", "Ledger Stand", 22, 46, 6, [RoomType.Office, RoomType.Lobby, RoomType.Vault]),
            Back("mattress_barricade", "Mattress Barricade", 34, 44, 0, [RoomType.Living, RoomType.Bedroom, RoomType.Kitchen, RoomType.Shop, RoomType.Office, RoomType.Lobby, RoomType.Hall, RoomType.Dining], blocks: false, wallHeight: 54),
            Back("taped_window", "Taped Window", 30, 38, 0, [RoomType.Living, RoomType.Bedroom, RoomType.Kitchen, RoomType.Shop, RoomType.Office, RoomType.Lobby, RoomType.Dining, RoomType.Classroom, RoomType.Medical], blocks: false, wallHeight: 56),
            Flat("abandoned_camp", "Abandoned Camp", 44, 16, [RoomType.Hall, RoomType.Storage, RoomType.Lobby, RoomType.Garage, RoomType.Shop, RoomType.Sanctuary, RoomType.Workshop, RoomType.Living]),
            Flat("sheeted_body", "Body Under a Sheet", 46, 14, [RoomType.Medical, RoomType.Sanctuary, RoomType.Hall, RoomType.Lobby, RoomType.Cell, RoomType.Living, RoomType.Bedroom, RoomType.Storage]),
            Flat("wear_path", "Worn Path", 54, 10, [RoomType.Hall, RoomType.Lobby, RoomType.Shop, RoomType.Living, RoomType.Office, RoomType.Kitchen, RoomType.Bar, RoomType.Classroom, RoomType.Garage, RoomType.Workshop]),
            Back("wall_handprints", "Handprints", 30, 22, 0, [RoomType.Hall, RoomType.Lobby, RoomType.Cell, RoomType.Storage, RoomType.Medical, RoomType.Bathroom, RoomType.Garage, RoomType.Living], blocks: false, wallHeight: 46),
        ];
}
