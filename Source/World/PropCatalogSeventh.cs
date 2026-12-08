namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props the sixth round added: pawn shop, tattoo parlor, bakery, laundromat, bank, post office, fire station and gym pieces, light fixtures and wall boards, and flour and lint on the floor.</summary>
    public static IReadOnlyList<string> SeventhIds { get; } =
    [
        "pawn_cage_counter", "pawn_case", "tattoo_station", "tattoo_chair", "flash_art_wall", "bread_slicer", "cake_tower", "proofing_rack", "dough_mixer", "front_loader_bank",
        "coin_change_machine", "folding_rack", "deposit_wall", "night_deposit", "parcel_counter", "pigeonhole_boxes", "mail_cart", "turnout_rack", "hose_reel", "alarm_panel",
        "bleachers", "vault_horse", "ball_rack", "mat_stack", "scoreboard", "pendant_lamps", "fluorescent_strip", "rates_board", "floor_flour", "floor_lint",
    ];

    private static IEnumerable<PropDef> Seventh()
        =>
        [
            Back("pawn_cage_counter", "Pawn Counter", 64, 44, 14, [RoomType.Shop]),
            Floor("pawn_case", "Pawn Case", 44, 34, 10, [RoomType.Shop]),
            Back("tattoo_station", "Tattoo Station", 44, 46, 12, [RoomType.Shop]),
            Floor("tattoo_chair", "Tattoo Chair", 36, 40, 10, [RoomType.Shop, RoomType.Medical]),
            Back("flash_art_wall", "Flash Art", 46, 36, 0, [RoomType.Shop, RoomType.Bar], blocks: false, wallHeight: 50),
            Back("bread_slicer", "Bread Slicer", 40, 42, 12, [RoomType.Shop, RoomType.Kitchen]),
            Floor("cake_tower", "Cake Stand", 40, 40, 8, [RoomType.Shop, RoomType.Dining]),
            Back("proofing_rack", "Proofing Rack", 36, 64, 10, [RoomType.Kitchen]),
            Floor("dough_mixer", "Dough Mixer", 34, 44, 10, [RoomType.Kitchen]),
            Back("front_loader_bank", "Washers", 80, 58, 14, [RoomType.Laundry]),
            Back("coin_change_machine", "Change Machine", 24, 50, 10, [RoomType.Laundry, RoomType.Shop, RoomType.Lobby]),
            Floor("folding_rack", "Folding Table", 44, 40, 10, [RoomType.Laundry]),
            Back("deposit_wall", "Vault Door", 64, 60, 12, [RoomType.Vault]),
            Back("night_deposit", "Night Deposit", 20, 34, 8, [RoomType.Lobby]),
            Back("parcel_counter", "Parcel Counter", 56, 40, 14, [RoomType.Lobby, RoomType.Office]),
            Back("pigeonhole_boxes", "Post Boxes", 56, 62, 10, [RoomType.Lobby, RoomType.Office, RoomType.Storage]),
            Floor("mail_cart", "Mail Cart", 34, 32, 8, [RoomType.Office, RoomType.Lobby, RoomType.Storage]),
            Back("turnout_rack", "Turnout Gear", 52, 60, 12, [RoomType.Garage, RoomType.Storage]),
            Back("hose_reel", "Hose Reel", 36, 40, 10, [RoomType.Garage, RoomType.Hall, RoomType.Storage]),
            Back("alarm_panel", "Alarm Panel", 20, 24, 0, [RoomType.Garage, RoomType.Hall, RoomType.Storage, RoomType.Office, RoomType.Lobby, RoomType.Classroom, RoomType.Vault], blocks: false, wallHeight: 52),
            Back("bleachers", "Bleachers", 80, 58, 14, [RoomType.Hall]),
            Floor("vault_horse", "Vaulting Horse", 40, 30, 8, [RoomType.Hall]),
            Floor("ball_rack", "Ball Rack", 30, 34, 8, [RoomType.Hall, RoomType.Storage]),
            Floor("mat_stack", "Gym Mats", 44, 26, 8, [RoomType.Hall, RoomType.Storage]),
            Back("scoreboard", "Scoreboard", 56, 30, 0, [RoomType.Hall], blocks: false, wallHeight: 62),
            Back("pendant_lamps", "Pendant Lamps", 44, 20, 0, [RoomType.Dining, RoomType.Bar, RoomType.Library, RoomType.Shop, RoomType.Lobby], blocks: false, wallHeight: 66),
            Back("fluorescent_strip", "Light Strip", 48, 8, 0, [RoomType.Office, RoomType.Classroom, RoomType.Storage, RoomType.Laundry, RoomType.Garage, RoomType.Workshop, RoomType.Medical, RoomType.Kitchen, RoomType.Shop, RoomType.Hall, RoomType.Vault], blocks: false, wallHeight: 70),
            Back("rates_board", "Rates Board", 48, 32, 0, [RoomType.Lobby, RoomType.Office], blocks: false, wallHeight: 54),
            Flat("floor_flour", "Spilled Flour", 36, 14, [RoomType.Kitchen, RoomType.Shop]),
            Flat("floor_lint", "Lint", 36, 14, [RoomType.Laundry, RoomType.Shop, RoomType.Storage]),
        ];
}
