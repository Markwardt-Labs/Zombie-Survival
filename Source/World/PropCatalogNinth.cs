namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props round eight added (code name ninth): kitchen, bathroom, bedroom and office pieces, cinema, library and hotel fittings and wall pieces and rugs that dress the special places.</summary>
    public static IReadOnlyList<string> NinthIds { get; } =
    [
        "copper_pot_rail", "range_hood", "spice_rack", "dish_rack", "island_counter", "breakfast_nook", "towel_rail", "double_vanity", "walkin_shower", "linen_cabinet",
        "wicker_hamper", "bath_runner", "dresser_mirror", "vanity_table", "chaise", "nightstand_pair", "pouf_pair", "bedroom_rug", "reading_lamp", "standing_desk",
        "planning_board", "cabinet_row", "boardroom_table", "mail_sorter", "org_chart", "popcorn_machine", "ticket_kiosk", "index_drawers", "atlas_stand", "bellhop_trolley",
        "room_key_rack", "cloth_pennant", "wall_map", "shop_sign_wall", "herb_bundles", "antler_mount", "tool_board", "net_hanging", "clock_gear_wall", "woven_rug",
    ];

    private static IEnumerable<PropDef> Ninth()
        =>
        [
            Back("copper_pot_rail", "Copper Pot Rail", 40, 26, 0, [RoomType.Kitchen, RoomType.Bar], blocks: false, wallHeight: 62),
            Back("range_hood", "Range Hood", 36, 22, 0, [RoomType.Kitchen], blocks: false, wallHeight: 62),
            Back("spice_rack", "Spice Rack", 28, 20, 0, [RoomType.Kitchen, RoomType.Dining], blocks: false, wallHeight: 48),
            Floor("dish_rack", "Dish Rack", 34, 30, 8, [RoomType.Kitchen, RoomType.Dining]),
            Back("island_counter", "Kitchen Island", 64, 36, 12, [RoomType.Kitchen]),
            Back("breakfast_nook", "Breakfast Nook", 56, 34, 12, [RoomType.Kitchen, RoomType.Dining]),
            Back("towel_rail", "Towel Rail", 26, 20, 0, [RoomType.Bathroom], blocks: false, wallHeight: 40),
            Back("double_vanity", "Double Vanity", 56, 40, 10, [RoomType.Bathroom]),
            Back("walkin_shower", "Walk In Shower", 34, 62, 10, [RoomType.Bathroom], hiding: true),
            Back("linen_cabinet", "Linen Cabinet", 26, 62, 8, [RoomType.Bathroom, RoomType.Bedroom, RoomType.Hall, RoomType.Laundry], hiding: true),
            Floor("wicker_hamper", "Wicker Hamper", 20, 28, 6, [RoomType.Bathroom, RoomType.Bedroom, RoomType.Laundry]),
            Flat("bath_runner", "Bath Runner", 30, 14, [RoomType.Bathroom]),
            Back("dresser_mirror", "Dresser with Mirror", 46, 58, 12, [RoomType.Bedroom]),
            Back("vanity_table", "Vanity Table", 40, 52, 10, [RoomType.Bedroom]),
            Floor("chaise", "Chaise Longue", 56, 28, 10, [RoomType.Bedroom, RoomType.Living]),
            Back("nightstand_pair", "Nightstands", 50, 26, 8, [RoomType.Bedroom]),
            Floor("pouf_pair", "Poufs", 24, 16, 6, [RoomType.Bedroom, RoomType.Living, RoomType.Lobby, RoomType.Office]),
            Flat("bedroom_rug", "Bedroom Rug", 52, 18, [RoomType.Bedroom]),
            Floor("reading_lamp", "Reading Lamp", 14, 44, 4, [RoomType.Bedroom, RoomType.Living, RoomType.Library, RoomType.Office]),
            Back("standing_desk", "Standing Desk", 54, 44, 10, [RoomType.Office]),
            Back("planning_board", "Planning Board", 44, 28, 0, [RoomType.Office, RoomType.Classroom, RoomType.Workshop], blocks: false, wallHeight: 56),
            Back("cabinet_row", "Cabinet Row", 66, 40, 10, [RoomType.Office, RoomType.Storage]),
            Floor("boardroom_table", "Boardroom Table", 76, 32, 12, [RoomType.Office]),
            Back("mail_sorter", "Mail Sorter", 44, 44, 10, [RoomType.Office, RoomType.Lobby, RoomType.Storage]),
            Back("org_chart", "Chart Board", 24, 24, 0, [RoomType.Office], blocks: false, wallHeight: 54),
            Back("popcorn_machine", "Popcorn Machine", 30, 48, 10, [RoomType.Lobby, RoomType.Shop]),
            Floor("ticket_kiosk", "Ticket Kiosk", 28, 44, 8, [RoomType.Lobby]),
            Back("index_drawers", "Index Drawers", 52, 40, 10, [RoomType.Library, RoomType.Office, RoomType.Lobby]),
            Floor("atlas_stand", "Globe and Atlas", 20, 34, 6, [RoomType.Library, RoomType.Office, RoomType.Lobby]),
            Floor("bellhop_trolley", "Luggage Trolley", 40, 46, 8, [RoomType.Lobby, RoomType.Hall]),
            Back("room_key_rack", "Key Rack", 24, 24, 0, [RoomType.Lobby], blocks: false, wallHeight: 50),
            Back("cloth_pennant", "Cloth Pennant", 22, 40, 0, [RoomType.Hall, RoomType.Sanctuary, RoomType.Lobby], blocks: false, wallHeight: 58),
            Back("wall_map", "Wall Map", 36, 28, 0, [RoomType.Office, RoomType.Classroom, RoomType.Library, RoomType.Hall, RoomType.Lobby], blocks: false, wallHeight: 56),
            Back("shop_sign_wall", "Shop Board", 40, 16, 0, [RoomType.Shop, RoomType.Bar, RoomType.Dining], blocks: false, wallHeight: 66),
            Back("herb_bundles", "Herb Bundles", 32, 26, 0, [RoomType.Kitchen, RoomType.Shop, RoomType.Storage], blocks: false, wallHeight: 60),
            Back("antler_mount", "Antler Mount", 30, 26, 0, [RoomType.Living, RoomType.Bar, RoomType.Hall], blocks: false, wallHeight: 62),
            Back("tool_board", "Tool Board", 40, 28, 0, [RoomType.Workshop, RoomType.Garage, RoomType.Storage], blocks: false, wallHeight: 54),
            Back("net_hanging", "Fishing Net", 40, 32, 0, [RoomType.Bar, RoomType.Dining, RoomType.Storage], blocks: false, wallHeight: 60),
            Back("clock_gear_wall", "Gear Clock", 28, 28, 0, [RoomType.Hall, RoomType.Lobby, RoomType.Library, RoomType.Workshop], blocks: false, wallHeight: 60),
            Flat("woven_rug", "Woven Rug", 44, 20, [RoomType.Living, RoomType.Hall, RoomType.Lobby, RoomType.Bar, RoomType.Sanctuary, RoomType.Library, RoomType.Shop, RoomType.Dining]),
        ];
}
