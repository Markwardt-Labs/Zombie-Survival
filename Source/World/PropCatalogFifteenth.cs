namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props round fifteen added for the least dressed rooms (bathrooms, laundries, vaults, sanctuaries, cells, libraries and living rooms). None can be searched or hidden in; the dressing of a room places them from a stream of its own after every older piece, so the searchable furniture of every room stays what it was.</summary>
    public static IReadOnlyList<string> FifteenthIds { get; } =
    [
        "wet_towels", "pail_and_mop", "water_tub", "drying_rack", "pressing_table", "pried_vault_boxes", "cash_trolley", "pew_barricade", "service_number_board", "alms_chest",
        "tally_wall", "warden_key_hooks", "slop_bucket", "returns_cart", "catalog_cabinet", "radio_table", "board_game",
    ];

    private static IEnumerable<PropDef> Fifteenth()
    {
        RoomType wet = RoomType.Bathroom;
        RoomType wash = RoomType.Laundry;
        return
        [
            Back("wet_towels", "Towel Rail", 24, 30, 0, [wet, wash, RoomType.Bedroom], blocks: false, wallHeight: 44),
            Floor("pail_and_mop", "Mop and Bucket", 20, 34, 6, [wet, wash, RoomType.Hall, RoomType.Kitchen, RoomType.Garage, RoomType.Storage]),
            Floor("water_tub", "Tub of Stored Water", 56, 26, 8, [wet]),
            Floor("drying_rack", "Drying Rack", 40, 40, 6, [wash, wet, RoomType.Living, RoomType.Bedroom]),
            Floor("pressing_table", "Ironing Board", 44, 30, 6, [wash, RoomType.Bedroom, RoomType.Living]),
            Back("pried_vault_boxes", "Deposit Boxes", 54, 46, 8, [RoomType.Vault, RoomType.Office]),
            Floor("cash_trolley", "Cash Trolley", 30, 30, 6, [RoomType.Vault, RoomType.Lobby]),
            Floor("pew_barricade", "Stacked Pews", 56, 34, 10, [RoomType.Sanctuary, RoomType.Hall]),
            Back("service_number_board", "Hymn Board", 30, 24, 0, [RoomType.Sanctuary, RoomType.Classroom], blocks: false, wallHeight: 56),
            Floor("alms_chest", "Alms Chest", 18, 28, 6, [RoomType.Sanctuary, RoomType.Lobby]),
            Back("tally_wall", "Scratched Tally", 26, 28, 0, [RoomType.Cell, RoomType.Storage], blocks: false, wallHeight: 50),
            Back("warden_key_hooks", "Key Board", 28, 30, 0, [RoomType.Cell, RoomType.Office, RoomType.Hall], blocks: false, wallHeight: 54),
            Floor("slop_bucket", "Bucket with Lid", 16, 20, 6, [RoomType.Cell]),
            Floor("returns_cart", "Returns Cart", 40, 36, 8, [RoomType.Library, RoomType.Classroom, RoomType.Office]),
            Back("catalog_cabinet", "Card Catalog", 36, 40, 8, [RoomType.Library, RoomType.Office]),
            Floor("radio_table", "Radio Table", 30, 30, 6, [RoomType.Living, RoomType.Kitchen, RoomType.Bedroom]),
            Floor("board_game", "Game Table", 44, 26, 8, [RoomType.Living, RoomType.Dining]),
        ];
    }
}
