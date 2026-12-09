namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props the seventh round added (code name eighth): barber, hardware, thrift, florist, butcher, tavern, internet cafe, funeral home, gym, church hall, auto repair and tailor pieces, bathroom and closet pieces, a stairwell notice and cellar pieces.</summary>
    public static IReadOnlyList<string> EighthIds { get; } =
    [
        "barber_chair", "barber_mirror_wall", "key_cutting_bench", "nail_bins", "round_clothes_rack", "hat_display", "flower_buckets", "flower_cooler", "meat_slicer", "carcass_rail",
        "cask_rack", "chalk_board_wall", "pc_row", "router_shelf", "casket_stand", "wreath_stand", "embalming_table", "guest_book_stand", "treadmill", "weight_rack",
        "punching_bag", "locker_bench", "stacking_chairs", "potluck_table", "candle_stand_hall", "coffee_urn", "tire_changer", "car_jack_lift", "parts_wall", "tailor_table",
        "fabric_bolts", "thread_wall", "clawfoot_tub", "bath_scale", "bathroom_mirror_wall", "coat_closet", "broom_closet", "stair_notice", "wine_barrels", "sump_pump",
    ];

    private static IEnumerable<PropDef> Eighth()
        =>
        [
            Floor("barber_chair", "Barber Chair", 30, 44, 10, [RoomType.Shop]),
            Back("barber_mirror_wall", "Barber Mirror", 56, 40, 0, [RoomType.Shop], blocks: false, wallHeight: 52),
            Back("key_cutting_bench", "Key Bench", 46, 44, 12, [RoomType.Shop]),
            Back("nail_bins", "Nail Bins", 48, 50, 10, [RoomType.Shop, RoomType.Storage, RoomType.Workshop]),
            Floor("round_clothes_rack", "Clothes Rack", 34, 48, 8, [RoomType.Shop]),
            Back("hat_display", "Hat Display", 36, 60, 10, [RoomType.Shop]),
            Floor("flower_buckets", "Flower Buckets", 44, 36, 10, [RoomType.Shop]),
            Back("flower_cooler", "Flower Cooler", 40, 62, 12, [RoomType.Shop, RoomType.Storage]),
            Back("meat_slicer", "Meat Slicer", 40, 40, 12, [RoomType.Shop, RoomType.Kitchen]),
            Back("carcass_rail", "Carcass Rail", 56, 56, 8, [RoomType.Kitchen, RoomType.Storage]),
            Floor("cask_rack", "Cask Rack", 52, 40, 10, [RoomType.Bar, RoomType.Storage]),
            Back("chalk_board_wall", "Chalk Board", 40, 30, 0, [RoomType.Bar, RoomType.Shop, RoomType.Dining], blocks: false, wallHeight: 56),
            Back("pc_row", "Computer Row", 68, 44, 12, [RoomType.Office, RoomType.Shop, RoomType.Classroom]),
            Back("router_shelf", "Network Shelf", 36, 50, 10, [RoomType.Office, RoomType.Storage]),
            Floor("casket_stand", "Casket Stand", 56, 30, 10, [RoomType.Sanctuary, RoomType.Hall], hiding: true),
            Floor("wreath_stand", "Wreath Stand", 28, 50, 8, [RoomType.Sanctuary, RoomType.Hall, RoomType.Lobby]),
            Floor("embalming_table", "Embalming Table", 56, 32, 10, [RoomType.Medical]),
            Floor("guest_book_stand", "Guest Book", 20, 40, 6, [RoomType.Lobby, RoomType.Sanctuary, RoomType.Hall]),
            Floor("treadmill", "Treadmill", 34, 44, 10, [RoomType.Hall]),
            Back("weight_rack", "Weight Rack", 56, 46, 12, [RoomType.Hall, RoomType.Storage]),
            Floor("punching_bag", "Punching Bag", 22, 50, 8, [RoomType.Hall]),
            Floor("locker_bench", "Locker Bench", 44, 28, 8, [RoomType.Hall, RoomType.Bathroom, RoomType.Storage]),
            Floor("stacking_chairs", "Stacked Chairs", 36, 34, 8, [RoomType.Hall, RoomType.Classroom, RoomType.Storage]),
            Floor("potluck_table", "Potluck Table", 60, 34, 10, [RoomType.Hall, RoomType.Dining]),
            Floor("candle_stand_hall", "Candle Stand", 22, 46, 6, [RoomType.Hall, RoomType.Sanctuary]),
            Back("coffee_urn", "Coffee Urn", 28, 40, 10, [RoomType.Hall, RoomType.Kitchen, RoomType.Dining, RoomType.Lobby]),
            Floor("tire_changer", "Tire Changer", 40, 44, 10, [RoomType.Garage]),
            Floor("car_jack_lift", "Car Lift", 52, 50, 12, [RoomType.Garage, RoomType.Workshop]),
            Back("parts_wall", "Parts Wall", 64, 56, 12, [RoomType.Garage, RoomType.Workshop, RoomType.Storage]),
            Back("tailor_table", "Cutting Table", 64, 34, 12, [RoomType.Shop, RoomType.Workshop]),
            Back("fabric_bolts", "Fabric Bolts", 40, 60, 10, [RoomType.Shop, RoomType.Workshop, RoomType.Storage]),
            Back("thread_wall", "Thread Wall", 46, 40, 0, [RoomType.Shop, RoomType.Workshop], blocks: false, wallHeight: 56),
            Back("clawfoot_tub", "Clawfoot Tub", 56, 34, 12, [RoomType.Bathroom]),
            Flat("bath_scale", "Bathroom Scale", 18, 14, [RoomType.Bathroom]),
            Back("bathroom_mirror_wall", "Bathroom Mirror", 30, 34, 0, [RoomType.Bathroom], blocks: false, wallHeight: 54),
            Back("coat_closet", "Coat Closet", 40, 66, 10, [RoomType.Hall, RoomType.Lobby, RoomType.Living], hiding: true),
            Back("broom_closet", "Broom Closet", 26, 62, 8, [RoomType.Storage, RoomType.Kitchen, RoomType.Hall, RoomType.Laundry], hiding: true),
            Back("stair_notice", "Exit Notice", 24, 20, 0, [RoomType.Hall, RoomType.Lobby], blocks: false, wallHeight: 56),
            Floor("wine_barrels", "Wine Barrels", 56, 36, 10, [RoomType.Storage, RoomType.Kitchen]),
            Flat("sump_pump", "Sump Pump", 24, 20, [RoomType.Storage, RoomType.Workshop, RoomType.Laundry]),
        ];
}
