namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props round ten added: hospital, school, office, apartment, warehouse, church and bar pieces that make those rooms less alike.</summary>
    public static IReadOnlyList<string> TenthIds { get; } =
    [
        "crutch_rack", "sanitizer_station", "lost_and_found_bin", "art_drying_rack", "periodic_chart", "sticky_note_wall", "fax_table", "mailbox_bank",
        "intercom_panel", "wrap_roll_stand", "manifest_board", "hymnal_cart", "stained_glass_wall", "shuffleboard_table", "tap_list_board",
    ];

    private static IEnumerable<PropDef> Tenth()
        =>
        [
            Floor("crutch_rack", "Crutch Rack", 26, 44, 6, [RoomType.Medical, RoomType.Hall]),
            Back("sanitizer_station", "Sanitizer Station", 14, 24, 0, [RoomType.Medical, RoomType.Lobby, RoomType.Classroom, RoomType.Hall], blocks: false, wallHeight: 46),
            Floor("lost_and_found_bin", "Lost and Found", 30, 26, 8, [RoomType.Classroom, RoomType.Hall, RoomType.Lobby]),
            Floor("art_drying_rack", "Art Drying Rack", 40, 46, 8, [RoomType.Classroom]),
            Back("periodic_chart", "Element Chart", 36, 26, 0, [RoomType.Classroom, RoomType.Library], blocks: false, wallHeight: 56),
            Back("sticky_note_wall", "Sticky Note Wall", 40, 30, 0, [RoomType.Office], blocks: false, wallHeight: 56),
            Floor("fax_table", "Fax Table", 34, 34, 8, [RoomType.Office, RoomType.Lobby]),
            Back("mailbox_bank", "Mailboxes", 36, 30, 0, [RoomType.Hall, RoomType.Lobby], blocks: false, wallHeight: 48),
            Back("intercom_panel", "Door Intercom", 12, 20, 0, [RoomType.Hall, RoomType.Lobby], blocks: false, wallHeight: 52),
            Floor("wrap_roll_stand", "Wrap Roll Stand", 28, 40, 8, [RoomType.Storage, RoomType.Workshop, RoomType.Garage]),
            Back("manifest_board", "Manifest Board", 34, 26, 0, [RoomType.Storage, RoomType.Workshop, RoomType.Garage], blocks: false, wallHeight: 56),
            Floor("hymnal_cart", "Hymnal Cart", 36, 38, 8, [RoomType.Sanctuary, RoomType.Hall]),
            Back("stained_glass_wall", "Stained Glass Panel", 30, 50, 0, [RoomType.Sanctuary], blocks: false, wallHeight: 46),
            Floor("shuffleboard_table", "Shuffleboard Table", 76, 32, 10, [RoomType.Bar]),
            Back("tap_list_board", "Tap List", 30, 22, 0, [RoomType.Bar, RoomType.Dining], blocks: false, wallHeight: 62),
        ];
}
