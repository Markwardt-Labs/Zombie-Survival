namespace Markwardt.ZombieSurvival;

/// <summary>The furniture, wall decor and lived-in clutter added by the variety pass. None of them can be searched or hidden in, so the choice of searchable pieces of a building is the same as before.</summary>
public static partial class PropCatalog
{
    /// <summary>Gets the ids of the props only the variety pass of the interior generator places.</summary>
    public static IReadOnlyList<string> VarietyIds { get; } =
    [
        "standing_mirror", "toy_shelf", "crt_television", "stereo_rack", "houseplant_big", "hanging_plant", "curtains", "kids_drawings", "high_chair", "recliner",
        "bean_bag", "cubicle_wall", "wall_board", "brew_station", "seat_row", "front_desk", "pin_board", "map_wall", "beer_taps", "dart_cabinet",
        "billiard_table", "bottle_wall", "shop_mannequin", "hat_stand", "produce_crates", "bakery_display", "clinic_table", "chair_mobile", "anatomy_poster", "globe_stand",
        "teacher_desk", "votive_stand", "confessional", "kneeling_bench", "paint_stack", "step_ladder", "indoor_generator", "pegboard", "linen_cart", "press_board",
        "folding_cot", "water_jugs", "barricaded_window", "toppled_chair", "scattered_toys", "bloody_footprints", "tipped_shelf", "camp_stove",
    ];

    private static IEnumerable<PropDef> Variety()
    {
        RoomType living = RoomType.Living;
        RoomType bed = RoomType.Bedroom;
        RoomType[] homes = [living, bed, RoomType.Kitchen, RoomType.Dining, RoomType.Hall, RoomType.Bathroom];
        return
        [
            // Home.
            Floor("standing_mirror", "Standing Mirror", 22, 58, 8, [bed, RoomType.Hall, RoomType.Bathroom, RoomType.Shop]),
            Back("toy_shelf", "Toy Shelf", 44, 46, 10, [bed, living, RoomType.Classroom]),
            Back("crt_television", "Television", 36, 40, 12, [living, bed, RoomType.Bar, RoomType.Lobby, RoomType.Cell]),
            Back("stereo_rack", "Stereo", 38, 50, 12, [living, bed, RoomType.Bar]),
            Floor("houseplant_big", "Big Plant", 30, 62, 10, [living, RoomType.Lobby, RoomType.Hall, RoomType.Office, RoomType.Dining, RoomType.Medical]),
            Back("hanging_plant", "Hanging Plant", 22, 30, 0, [RoomType.Kitchen, living, bed, RoomType.Bathroom, RoomType.Library, RoomType.Shop], blocks: false, wallHeight: 70),
            Back("curtains", "Curtains", 40, 56, 0, [living, bed, RoomType.Dining, RoomType.Office, RoomType.Library, RoomType.Bar], blocks: false, wallHeight: 40),
            Back("kids_drawings", "Drawings", 30, 14, 0, [bed, RoomType.Classroom, RoomType.Kitchen, RoomType.Hall], blocks: false, wallHeight: 50),
            Floor("high_chair", "High Chair", 18, 34, 8, [RoomType.Kitchen, RoomType.Dining]),
            Back("recliner", "Recliner", 40, 40, 14, [living, RoomType.Medical, RoomType.Lobby, bed]),
            Floor("bean_bag", "Bean Bag", 28, 20, 8, [living, bed, RoomType.Classroom, RoomType.Library]),

            // Offices, lobbies and clinics.
            Floor("cubicle_wall", "Cubicle Panel", 52, 44, 8, [RoomType.Office]),
            Back("wall_board", "Whiteboard", 54, 34, 0, [RoomType.Office, RoomType.Classroom, RoomType.Lobby], blocks: false, wallHeight: 56),
            Back("brew_station", "Coffee Station", 44, 40, 12, [RoomType.Office, RoomType.Lobby, RoomType.Hall, RoomType.Medical, RoomType.Kitchen]),
            Floor("seat_row", "Waiting Chairs", 56, 26, 10, [RoomType.Lobby, RoomType.Medical, RoomType.Hall]),
            Back("front_desk", "Reception Desk", 80, 42, 14, [RoomType.Lobby, RoomType.Medical, RoomType.Office]),
            Back("pin_board", "Pin Board", 44, 32, 0, [RoomType.Hall, RoomType.Classroom, RoomType.Office, RoomType.Lobby, RoomType.Library, RoomType.Medical], blocks: false, wallHeight: 56),
            Back("map_wall", "Wall Map", 44, 30, 0, [RoomType.Office, RoomType.Classroom, RoomType.Lobby, RoomType.Cell, RoomType.Hall], blocks: false, wallHeight: 54),

            // Bars and shops.
            Back("beer_taps", "Beer Taps", 36, 44, 10, [RoomType.Bar]),
            Back("dart_cabinet", "Dartboard", 16, 16, 0, [RoomType.Bar, RoomType.Hall], blocks: false, wallHeight: 56),
            Floor("billiard_table", "Pool Table", 76, 34, 16, [RoomType.Bar, RoomType.Hall]),
            Back("bottle_wall", "Bottle Shelf", 56, 26, 0, [RoomType.Bar, RoomType.Kitchen, RoomType.Shop], blocks: false, wallHeight: 56),
            Floor("shop_mannequin", "Mannequin", 18, 56, 8, [RoomType.Shop]),
            Floor("hat_stand", "Hat Stand", 14, 52, 6, [RoomType.Shop, RoomType.Hall, RoomType.Lobby]),
            Floor("produce_crates", "Produce Crates", 44, 30, 10, [RoomType.Shop, RoomType.Storage, RoomType.Kitchen]),
            Back("bakery_display", "Display Case", 56, 44, 12, [RoomType.Shop, RoomType.Kitchen]),

            // Clinics, schools and churches.
            Floor("clinic_table", "Exam Table", 54, 32, 12, [RoomType.Medical]),
            Floor("chair_mobile", "Wheelchair", 26, 34, 8, [RoomType.Medical, RoomType.Hall, RoomType.Lobby]),
            Back("anatomy_poster", "Anatomy Chart", 18, 44, 0, [RoomType.Medical, RoomType.Classroom], blocks: false, wallHeight: 52),
            Floor("globe_stand", "Globe", 22, 34, 8, [RoomType.Classroom, RoomType.Library, RoomType.Office]),
            Back("teacher_desk", "Teacher's Desk", 56, 36, 12, [RoomType.Classroom, RoomType.Office]),
            Floor("votive_stand", "Candle Stand", 14, 50, 6, [RoomType.Sanctuary]),
            Back("confessional", "Confessional", 40, 72, 12, [RoomType.Sanctuary], hiding: true),
            Floor("kneeling_bench", "Kneeler", 28, 20, 8, [RoomType.Sanctuary]),

            // Garages, workshops, laundries and storage.
            Floor("paint_stack", "Paint Cans", 30, 24, 8, [RoomType.Storage, RoomType.Garage, RoomType.Workshop]),
            Floor("step_ladder", "Step Ladder", 20, 52, 6, [RoomType.Storage, RoomType.Garage, RoomType.Workshop, RoomType.Hall, RoomType.Shop]),
            Floor("indoor_generator", "Generator", 34, 28, 10, [RoomType.Garage, RoomType.Workshop, RoomType.Storage]),
            Back("pegboard", "Pegboard", 44, 30, 0, [RoomType.Garage, RoomType.Workshop], blocks: false, wallHeight: 56),
            Floor("linen_cart", "Laundry Cart", 34, 32, 10, [RoomType.Laundry, RoomType.Medical, RoomType.Storage]),
            Floor("press_board", "Ironing Board", 48, 34, 8, [RoomType.Laundry, bed]),
            Floor("folding_cot", "Cot", 56, 26, 12, [RoomType.Cell, RoomType.Storage, RoomType.Medical, RoomType.Hall]),
            Floor("water_jugs", "Water Jugs", 28, 28, 8, [RoomType.Kitchen, RoomType.Storage, RoomType.Hall, RoomType.Cell]),

            // Signs of the people who lived and hid here.
            Back("barricaded_window", "Boarded Window", 34, 40, 0, homes, blocks: false, wallHeight: 56),
            Floor("toppled_chair", "Overturned Chair", 26, 22, 8, [RoomType.Dining, RoomType.Office, RoomType.Classroom, RoomType.Bar, living, RoomType.Kitchen]),
            Flat("scattered_toys", "Scattered Toys", 30, 12, [bed, living, RoomType.Classroom]),
            Flat("bloody_footprints", "Bloody Footprints", 36, 10, Enum.GetValues<RoomType>().Where(t => t != RoomType.Manor).ToArray()),
            Floor("tipped_shelf", "Tipped Shelf", 52, 22, 10, [RoomType.Shop, RoomType.Storage, RoomType.Library, RoomType.Garage]),
            Floor("camp_stove", "Camp Stove", 24, 20, 8, [living, RoomType.Kitchen, RoomType.Hall, RoomType.Cell]),
        ];
    }
}
