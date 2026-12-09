namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props the fifth round added: cellar and attic pieces, restaurant and shop fixtures, office machines, school, ward, library and church pieces, workshop machines, bar fun, cell bunks, manor showpieces and floor and wall debris.</summary>
    public static IReadOnlyList<string> SixthIds { get; } =
    [
        "furnace_boiler", "preserves_shelf", "attic_trunk", "dress_form", "salad_bar", "fryer_station", "pizza_oven", "steel_prep_table", "soda_fountain", "shoe_wall", "fitting_room",
        "data_cabinet", "drafting_table", "mailroom_sorter", "science_bench", "x_ray_machine", "surgical_lamp", "book_return_cart", "choir_stalls", "welding_booth", "stamping_press",
        "karaoke_stage", "pinball_machine", "cell_bunk", "manor_grand_piano", "manor_wine_cask", "manor_palm_stand", "manor_globe_stand",
        "floor_glass", "floor_papers", "floor_leaves", "burn_scorch", "rubble_floor", "wall_claw_marks", "wall_scorch",
    ];

    private static IEnumerable<PropDef> Sixth()
    {
        RoomType[] anyRoom = [.. Enum.GetValues<RoomType>().Where(t => t != RoomType.Manor)];
        RoomType[] manor = [RoomType.Manor];
        return
        [
            Back("furnace_boiler", "Furnace", 40, 58, 14, [RoomType.Storage, RoomType.Garage, RoomType.Workshop, RoomType.Laundry]),
            Back("preserves_shelf", "Preserves", 48, 60, 12, [RoomType.Storage, RoomType.Kitchen]),
            Floor("attic_trunk", "Old Trunk", 34, 26, 10, [RoomType.Storage, RoomType.Bedroom, RoomType.Living]),
            Floor("dress_form", "Dress Form", 20, 52, 6, [RoomType.Bedroom, RoomType.Storage, RoomType.Shop, RoomType.Workshop]),
            Floor("salad_bar", "Salad Bar", 64, 38, 12, [RoomType.Dining, RoomType.Shop]),
            Back("fryer_station", "Fryer", 48, 46, 12, [RoomType.Kitchen]),
            Back("pizza_oven", "Brick Oven", 52, 60, 14, [RoomType.Kitchen, RoomType.Dining]),
            Floor("steel_prep_table", "Prep Table", 56, 28, 10, [RoomType.Kitchen, RoomType.Medical, RoomType.Shop, RoomType.Workshop]),
            Back("soda_fountain", "Soda Fountain", 56, 44, 12, [RoomType.Dining, RoomType.Bar, RoomType.Shop]),
            Back("shoe_wall", "Shoe Wall", 56, 58, 10, [RoomType.Shop]),
            Back("fitting_room", "Fitting Room", 36, 62, 8, [RoomType.Shop], hiding: true),
            Back("data_cabinet", "Server Rack", 30, 64, 12, [RoomType.Office, RoomType.Lobby, RoomType.Storage]),
            Floor("drafting_table", "Drafting Table", 52, 36, 10, [RoomType.Office, RoomType.Classroom, RoomType.Library]),
            Back("mailroom_sorter", "Mail Sorter", 56, 54, 12, [RoomType.Office, RoomType.Lobby, RoomType.Storage]),
            Floor("science_bench", "Science Bench", 60, 32, 10, [RoomType.Classroom, RoomType.Medical]),
            Floor("x_ray_machine", "X-ray", 56, 56, 14, [RoomType.Medical]),
            Floor("surgical_lamp", "Surgical Lamp", 28, 66, 6, [RoomType.Medical]),
            Floor("book_return_cart", "Book Cart", 38, 34, 8, [RoomType.Library, RoomType.Classroom]),
            Floor("choir_stalls", "Choir Stalls", 64, 40, 12, [RoomType.Sanctuary]),
            Back("welding_booth", "Welding Booth", 50, 62, 12, [RoomType.Workshop, RoomType.Garage], hiding: true),
            Back("stamping_press", "Press", 52, 72, 14, [RoomType.Workshop, RoomType.Storage]),
            Floor("karaoke_stage", "Karaoke Stage", 70, 30, 12, [RoomType.Bar]),
            Back("pinball_machine", "Pinball", 28, 50, 10, [RoomType.Bar, RoomType.Hall]),
            Back("cell_bunk", "Bunk Beds", 56, 58, 12, [RoomType.Cell], hiding: true),
            Back("manor_grand_piano", "Grand Piano", 88, 56, 16, manor),
            Back("manor_wine_cask", "Wine Cask", 56, 50, 14, manor),
            Floor("manor_palm_stand", "Palm", 30, 62, 8, manor),
            Floor("manor_globe_stand", "Globe", 24, 50, 8, manor),
            Flat("floor_glass", "Broken Glass", 36, 12, anyRoom),
            Flat("floor_papers", "Loose Papers", 36, 14, [RoomType.Office, RoomType.Lobby, RoomType.Library, RoomType.Classroom, RoomType.Cell, RoomType.Hall, RoomType.Vault, RoomType.Shop]),
            Flat("floor_leaves", "Leaves", 36, 14, [RoomType.Hall, RoomType.Living, RoomType.Lobby, RoomType.Garage, RoomType.Storage, RoomType.Sanctuary, RoomType.Bedroom]),
            Flat("burn_scorch", "Scorch", 44, 16, anyRoom),
            Floor("rubble_floor", "Rubble", 44, 22, 10, anyRoom),
            Back("wall_claw_marks", "Claw Marks", 28, 30, 0, anyRoom, blocks: false, wallHeight: 50),
            Back("wall_scorch", "Soot", 40, 40, 0, anyRoom, blocks: false, wallHeight: 46),
        ];
    }
}
