namespace Markwardt.ZombieSurvival;

public static partial class PropCatalog
{
    /// <summary>Gets the ids of the interior props the fourth round added: office, bathroom, bakery, butcher, nursery, cell, school, ward and shop furniture, wall decay decals and floor litter.</summary>
    public static IReadOnlyList<string> FourthIds { get; } =
    [
        "copier_machine", "toilet_stalls", "bakery_oven", "butcher_block", "deli_case", "kids_table", "rocking_horse", "toy_kitchen", "cell_toilet", "lectern", "vital_monitor", "bedside_curtain",
        "pharmacy_counter", "cleaning_cart", "potted_palm", "sewing_table", "wine_rack", "weight_bench", "folding_screen", "lab_hood", "coat_rail", "ice_machine",
        "meat_hooks", "fire_hose_cabinet", "wall_blood_spray", "wall_mold", "wall_bullet_holes", "wall_pennants", "wall_graffiti_tag", "wall_jars", "wall_water_stain",
        "floor_scuffs", "floor_ash", "drag_marks", "shell_casings", "play_mat",
    ];

    private static IEnumerable<PropDef> Fourth()
    {
        RoomType[] anyRoom = [.. Enum.GetValues<RoomType>().Where(t => t != RoomType.Manor)];
        return
        [
            Floor("copier_machine", "Copier", 32, 34, 10, [RoomType.Office, RoomType.Lobby, RoomType.Library, RoomType.Classroom]),
            Back("toilet_stalls", "Toilet Stalls", 48, 56, 12, [RoomType.Bathroom, RoomType.Hall], hiding: true),
            Back("bakery_oven", "Bakery Oven", 52, 60, 14, [RoomType.Kitchen, RoomType.Shop]),
            Floor("butcher_block", "Butcher Block", 36, 30, 10, [RoomType.Kitchen, RoomType.Shop]),
            Floor("deli_case", "Deli Case", 60, 38, 12, [RoomType.Shop]),
            Floor("kids_table", "Kids Table", 40, 26, 8, [RoomType.Living, RoomType.Bedroom, RoomType.Classroom, RoomType.Dining]),
            Floor("rocking_horse", "Rocking Horse", 26, 28, 8, [RoomType.Bedroom, RoomType.Living, RoomType.Classroom]),
            Back("toy_kitchen", "Toy Kitchen", 36, 40, 10, [RoomType.Bedroom, RoomType.Living, RoomType.Classroom]),
            Back("cell_toilet", "Steel Toilet", 22, 26, 8, [RoomType.Cell]),
            Floor("lectern", "Lectern", 22, 36, 8, [RoomType.Classroom, RoomType.Sanctuary, RoomType.Hall, RoomType.Library]),
            Floor("vital_monitor", "Monitor Stand", 22, 44, 6, [RoomType.Medical]),
            Floor("bedside_curtain", "Ward Curtain", 48, 64, 6, [RoomType.Medical]),
            Back("pharmacy_counter", "Pharmacy Counter", 70, 40, 12, [RoomType.Shop, RoomType.Medical]),
            Floor("cleaning_cart", "Cleaning Cart", 30, 36, 10, [RoomType.Storage, RoomType.Hall, RoomType.Lobby, RoomType.Medical, RoomType.Bathroom, RoomType.Laundry, RoomType.Shop, RoomType.Workshop, RoomType.Garage, RoomType.Vault]),
            Floor("potted_palm", "Potted Palm", 28, 52, 8, [RoomType.Lobby, RoomType.Hall, RoomType.Dining, RoomType.Living, RoomType.Bar, RoomType.Office, RoomType.Sanctuary, RoomType.Library, RoomType.Bedroom]),
            Floor("sewing_table", "Sewing Table", 40, 30, 10, [RoomType.Bedroom, RoomType.Workshop, RoomType.Living, RoomType.Laundry]),
            Back("wine_rack", "Wine Rack", 36, 50, 8, [RoomType.Kitchen, RoomType.Dining, RoomType.Bar, RoomType.Storage]),
            Floor("weight_bench", "Weight Bench", 44, 24, 10, [RoomType.Garage, RoomType.Storage, RoomType.Hall, RoomType.Workshop, RoomType.Cell, RoomType.Office]),
            Floor("folding_screen", "Folding Screen", 44, 44, 5, [RoomType.Bedroom, RoomType.Medical, RoomType.Living]),
            Back("lab_hood", "Fume Hood", 56, 56, 14, [RoomType.Medical, RoomType.Workshop, RoomType.Classroom, RoomType.Shop]),
            Back("coat_rail", "Coat Rail", 50, 48, 8, [RoomType.Lobby, RoomType.Hall, RoomType.Bar, RoomType.Dining, RoomType.Classroom, RoomType.Office, RoomType.Shop, RoomType.Sanctuary]),
            Back("ice_machine", "Ice Machine", 30, 44, 10, [RoomType.Bar, RoomType.Kitchen, RoomType.Medical, RoomType.Lobby, RoomType.Shop]),
            Back("meat_hooks", "Meat Hooks", 56, 34, 0, [RoomType.Kitchen, RoomType.Shop, RoomType.Storage], blocks: false, wallHeight: 56),
            Back("fire_hose_cabinet", "Fire Hose", 22, 30, 0, [RoomType.Hall, RoomType.Lobby, RoomType.Storage, RoomType.Workshop, RoomType.Garage, RoomType.Classroom, RoomType.Office, RoomType.Medical, RoomType.Shop], blocks: false, wallHeight: 44),
            Back("wall_blood_spray", "Blood Spray", 34, 28, 0, anyRoom, blocks: false, wallHeight: 46),
            Back("wall_mold", "Mould", 36, 30, 0, [RoomType.Bathroom, RoomType.Storage, RoomType.Laundry, RoomType.Cell, RoomType.Kitchen, RoomType.Garage, RoomType.Hall, RoomType.Bedroom], blocks: false, wallHeight: 30),
            Back("wall_bullet_holes", "Bullet Holes", 28, 24, 0, [RoomType.Lobby, RoomType.Hall, RoomType.Office, RoomType.Shop, RoomType.Bar, RoomType.Cell, RoomType.Storage, RoomType.Vault], blocks: false, wallHeight: 52),
            Back("wall_pennants", "Pennants", 60, 16, 0, [RoomType.Bar, RoomType.Classroom, RoomType.Hall, RoomType.Bedroom, RoomType.Dining, RoomType.Shop, RoomType.Living, RoomType.Lobby, RoomType.Library], blocks: false, wallHeight: 70),
            Back("wall_graffiti_tag", "Graffiti", 44, 30, 0, [RoomType.Hall, RoomType.Garage, RoomType.Storage, RoomType.Workshop, RoomType.Cell, RoomType.Bar, RoomType.Laundry], blocks: false, wallHeight: 40),
            Back("wall_jars", "Jar Shelf", 44, 22, 0, [RoomType.Kitchen, RoomType.Shop, RoomType.Medical, RoomType.Dining], blocks: false, wallHeight: 56),
            Back("wall_water_stain", "Water Stain", 30, 36, 0, anyRoom, blocks: false, wallHeight: 40),
            Flat("floor_scuffs", "Scuffs", 34, 10, anyRoom),
            Flat("floor_ash", "Ash", 30, 12, anyRoom),
            Flat("drag_marks", "Drag Marks", 40, 10, anyRoom),
            Flat("shell_casings", "Shell Casings", 20, 8, [RoomType.Lobby, RoomType.Hall, RoomType.Office, RoomType.Shop, RoomType.Bar, RoomType.Cell, RoomType.Garage, RoomType.Storage, RoomType.Living, RoomType.Vault]),
            Flat("play_mat", "Play Mat", 40, 20, [RoomType.Bedroom, RoomType.Living, RoomType.Classroom]),
        ];
    }
}
