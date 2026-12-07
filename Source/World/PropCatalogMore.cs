namespace Markwardt.ZombieSurvival;

/// <summary>The second wave of furniture and clutter: closets and crates, heavy plain furniture, wall decoration, floor decals and small litter.</summary>
public static partial class PropCatalog
{
    private static IEnumerable<PropDef> More()
    {
        RoomType[] any = Enum.GetValues<RoomType>().Where(t => t != RoomType.Manor).ToArray();
        return
        [
            // Closets and big crates, tall or large enough to hide in.
            Back("closet", "Closet", 44, 74, 12, [RoomType.Bedroom, RoomType.Hall, RoomType.Storage, RoomType.Laundry]),
            Back("supply_closet", "Supply Closet", 42, 72, 12, [RoomType.Storage, RoomType.Workshop, RoomType.Office, RoomType.Classroom, RoomType.Medical]),
            Floor("big_crate", "Big Crate", 50, 48, 18, [RoomType.Storage, RoomType.Garage, RoomType.Workshop]),

            // Heavy plain furniture: large, blocking and not searchable.
            Back("heavy_dresser", "Heavy Dresser", 48, 40, 14, [RoomType.Bedroom, RoomType.Hall, RoomType.Living, RoomType.Dining, RoomType.Cell]),
            Back("heavy_bookcase", "Heavy Bookcase", 50, 74, 12, [RoomType.Living, RoomType.Library, RoomType.Office, RoomType.Bedroom, RoomType.Classroom, RoomType.Hall, RoomType.Dining]),
            Floor("heavy_table", "Heavy Table", 64, 30, 14, [RoomType.Dining, RoomType.Kitchen, RoomType.Living, RoomType.Bar, RoomType.Classroom, RoomType.Library, RoomType.Lobby, RoomType.Cell]),
            Back("workbench_empty", "Bare Workbench", 72, 42, 14, [RoomType.Workshop, RoomType.Garage, RoomType.Storage]),
            Floor("long_bench", "Long Bench", 64, 30, 10, [RoomType.Lobby, RoomType.Hall, RoomType.Medical, RoomType.Garage, RoomType.Laundry, RoomType.Sanctuary, RoomType.Cell, RoomType.Workshop, RoomType.Classroom]),
            Back("snack_machine", "Snack Machine", 32, 62, 12, [RoomType.Hall, RoomType.Lobby, RoomType.Office, RoomType.Medical, RoomType.Laundry, RoomType.Classroom, RoomType.Garage, RoomType.Shop]),
            Back("soda_machine", "Soda Machine", 32, 62, 12, [RoomType.Hall, RoomType.Lobby, RoomType.Office, RoomType.Medical, RoomType.Laundry, RoomType.Classroom, RoomType.Garage, RoomType.Bar, RoomType.Shop]),
            Back("sofa_large", "Large Sofa", 84, 36, 14, [RoomType.Living, RoomType.Lobby, RoomType.Office, RoomType.Bar]),
            Back("armoire_empty", "Armoire", 46, 72, 14, [RoomType.Bedroom, RoomType.Hall, RoomType.Shop, RoomType.Dining, RoomType.Laundry]),
            Back("cabinet_heavy", "Steel Cabinet", 44, 56, 12, [RoomType.Office, RoomType.Storage, RoomType.Cell, RoomType.Workshop, RoomType.Garage, RoomType.Medical, RoomType.Library, RoomType.Kitchen]),
            Back("heavy_desk", "Heavy Desk", 72, 38, 14, [RoomType.Office, RoomType.Classroom, RoomType.Library, RoomType.Cell, RoomType.Lobby, RoomType.Vault]),
            Back("dining_hutch", "Hutch", 52, 66, 12, [RoomType.Dining, RoomType.Living, RoomType.Kitchen]),
            Back("upright_piano", "Upright Piano", 50, 50, 12, [RoomType.Living, RoomType.Bar, RoomType.Sanctuary, RoomType.Classroom, RoomType.Lobby, RoomType.Hall]),
            Floor("deep_freezer", "Deep Freezer", 58, 32, 14, [RoomType.Kitchen, RoomType.Storage, RoomType.Shop, RoomType.Bar]),
            Back("steel_shelving", "Steel Shelving", 66, 68, 14, [RoomType.Storage, RoomType.Garage, RoomType.Workshop]),
            Back("trophy_case", "Trophy Case", 54, 62, 12, [RoomType.Classroom, RoomType.Hall, RoomType.Lobby, RoomType.Library, RoomType.Office]),
            Back("arcade_cabinet", "Arcade Cabinet", 30, 58, 12, [RoomType.Bar, RoomType.Lobby, RoomType.Hall, RoomType.Dining]),
            Back("statue_saint", "Statue", 26, 58, 10, [RoomType.Sanctuary, RoomType.Hall, RoomType.Lobby]),
            Back("grandfather_clock", "Grandfather Clock", 22, 70, 10, [RoomType.Living, RoomType.Hall, RoomType.Lobby, RoomType.Dining, RoomType.Library]),
            Floor("ping_pong_table", "Ping Pong Table", 72, 34, 16, [RoomType.Bar, RoomType.Hall, RoomType.Classroom, RoomType.Lobby]),
            Floor("display_table", "Display Table", 56, 28, 12, [RoomType.Shop]),
            Floor("gurney", "Gurney", 62, 32, 14, [RoomType.Medical, RoomType.Hall]),
            Back("low_shelf", "Low Shelf", 48, 30, 10, [RoomType.Office, RoomType.Bedroom, RoomType.Classroom, RoomType.Library, RoomType.Living, RoomType.Hall, RoomType.Kitchen]),
            Back("tool_chest", "Tool Chest", 40, 50, 12, [RoomType.Garage, RoomType.Workshop], ContainerKind.Tools),
            Floor("engine_block", "Engine", 32, 28, 12, [RoomType.Garage, RoomType.Workshop]),
            Floor("oil_drum", "Oil Drum", 20, 28, 10, [RoomType.Garage, RoomType.Workshop, RoomType.Storage]),
            Floor("sale_bin", "Sale Bin", 40, 24, 10, [RoomType.Shop]),
            Floor("bullion_stack", "Bullion", 30, 20, 8, [RoomType.Vault]),
            Floor("stack_of_chairs", "Stacked Chairs", 24, 44, 8, [RoomType.Dining, RoomType.Classroom, RoomType.Sanctuary, RoomType.Bar, RoomType.Storage, RoomType.Hall]),
            Floor("fern_stand", "Fern", 22, 44, 8, [RoomType.Living, RoomType.Lobby, RoomType.Hall, RoomType.Dining, RoomType.Office, RoomType.Bedroom, RoomType.Bathroom, RoomType.Medical]),
            Floor("suitcase", "Suitcase", 26, 20, 8, [RoomType.Hall, RoomType.Lobby, RoomType.Bedroom, RoomType.Cell, RoomType.Storage]),

            // Wall decoration.
            Back("wall_painting_large", "Large Painting", 54, 34, 0, [RoomType.Living, RoomType.Dining, RoomType.Lobby, RoomType.Hall, RoomType.Sanctuary, RoomType.Library, RoomType.Bar], blocks: false, wallHeight: 58),
            Back("wall_photos", "Photographs", 38, 24, 0, [RoomType.Living, RoomType.Bedroom, RoomType.Hall, RoomType.Kitchen, RoomType.Dining], blocks: false, wallHeight: 54),
            Back("wall_sconce", "Wall Light", 10, 20, 0, [RoomType.Hall, RoomType.Lobby, RoomType.Living, RoomType.Dining, RoomType.Sanctuary, RoomType.Bedroom, RoomType.Bar], blocks: false, wallHeight: 56),
            Back("mounted_antlers", "Antlers", 36, 26, 0, [RoomType.Living, RoomType.Bar, RoomType.Dining, RoomType.Hall], blocks: false, wallHeight: 64),
            Back("wall_guitar", "Guitar", 18, 40, 0, [RoomType.Living, RoomType.Bedroom, RoomType.Bar], blocks: false, wallHeight: 50),
            Back("wall_hooks", "Coat Hooks", 30, 20, 0, [RoomType.Hall, RoomType.Kitchen, RoomType.Laundry, RoomType.Garage, RoomType.Workshop, RoomType.Classroom, RoomType.Bedroom], blocks: false, wallHeight: 54),
            Back("wall_tv", "Wall TV", 40, 26, 0, [RoomType.Living, RoomType.Bar, RoomType.Lobby, RoomType.Bedroom, RoomType.Medical], blocks: false, wallHeight: 56),
            Back("wall_banner", "Banner", 20, 50, 0, [RoomType.Sanctuary, RoomType.Classroom, RoomType.Lobby, RoomType.Bar, RoomType.Hall], blocks: false, wallHeight: 40),
            Back("wall_vent", "Vent", 28, 14, 0, [RoomType.Storage, RoomType.Garage, RoomType.Workshop, RoomType.Kitchen, RoomType.Hall, RoomType.Laundry, RoomType.Bathroom, RoomType.Cell, RoomType.Vault], blocks: false, wallHeight: 74),
            Back("exit_sign", "Exit Sign", 26, 12, 0, [RoomType.Hall, RoomType.Lobby, RoomType.Office, RoomType.Classroom, RoomType.Medical, RoomType.Storage, RoomType.Garage, RoomType.Shop, RoomType.Library, RoomType.Bar], blocks: false, wallHeight: 78),
            Back("wall_damage", "Wall Damage", 30, 28, 0, any, blocks: false, wallHeight: 50),
            Back("first_aid_box", "First Aid", 20, 20, 0, [RoomType.Office, RoomType.Hall, RoomType.Workshop, RoomType.Garage, RoomType.Kitchen, RoomType.Storage, RoomType.Classroom, RoomType.Shop], blocks: false, wallHeight: 50),
            Back("wall_chart", "Anatomy Chart", 26, 36, 0, [RoomType.Medical, RoomType.Classroom], blocks: false, wallHeight: 52),
            Back("pot_rack", "Pot Rack", 36, 18, 0, [RoomType.Kitchen, RoomType.Dining], blocks: false, wallHeight: 62),
            Back("neon_sign", "Neon Sign", 36, 18, 0, [RoomType.Bar, RoomType.Dining, RoomType.Shop], blocks: false, wallHeight: 64),

            // Flat decals: rugs, stains, litter and debris drawn onto the floor.
            Flat("scattered_papers", "Papers", 30, 14, [RoomType.Office, RoomType.Classroom, RoomType.Library, RoomType.Cell, RoomType.Lobby, RoomType.Hall, RoomType.Medical, RoomType.Vault, RoomType.Bedroom]),
            Flat("floor_stain", "Stain", 26, 10, any),
            Flat("blood_smear", "Blood", 34, 12, any),
            Flat("broken_glass", "Broken Glass", 24, 10, any),
            Flat("puddle_indoor", "Puddle", 30, 12, [RoomType.Bathroom, RoomType.Kitchen, RoomType.Laundry, RoomType.Storage, RoomType.Garage, RoomType.Hall, RoomType.Workshop]),
            Flat("rubble_flat", "Rubble", 28, 10, [RoomType.Storage, RoomType.Hall, RoomType.Garage, RoomType.Workshop, RoomType.Lobby, RoomType.Shop, RoomType.Cell]),
            Flat("runner_rug", "Runner", 90, 14, [RoomType.Hall, RoomType.Lobby, RoomType.Living, RoomType.Bedroom, RoomType.Dining, RoomType.Sanctuary, RoomType.Library]),
            Flat("round_rug", "Round Rug", 44, 22, [RoomType.Living, RoomType.Bedroom, RoomType.Library, RoomType.Dining, RoomType.Sanctuary, RoomType.Lobby]),
            Flat("doormat", "Doormat", 30, 12, [RoomType.Hall, RoomType.Lobby, RoomType.Kitchen, RoomType.Shop, RoomType.Living, RoomType.Bar]),
            Flat("oil_stain", "Oil Stain", 30, 12, [RoomType.Garage, RoomType.Workshop, RoomType.Storage]),
            Flat("drop_cloth", "Drop Cloth", 40, 14, [RoomType.Workshop, RoomType.Storage, RoomType.Garage, RoomType.Living, RoomType.Bedroom]),
            Flat("bedroll", "Bedroll", 40, 14, [RoomType.Hall, RoomType.Storage, RoomType.Living, RoomType.Cell, RoomType.Sanctuary, RoomType.Lobby, RoomType.Medical]),
            Flat("clothes_pile", "Clothes", 26, 12, [RoomType.Laundry, RoomType.Bedroom, RoomType.Bathroom, RoomType.Shop, RoomType.Hall]),

            // Small floor clutter that never blocks the way.
            Floor("shopping_bags", "Shopping Bags", 18, 18, 8, [RoomType.Shop, RoomType.Kitchen, RoomType.Hall, RoomType.Lobby, RoomType.Living], blocks: false),
            Floor("trash_bag", "Trash Bag", 20, 20, 8, [RoomType.Kitchen, RoomType.Storage, RoomType.Hall, RoomType.Bar, RoomType.Shop, RoomType.Garage, RoomType.Workshop, RoomType.Laundry, RoomType.Cell], blocks: false),
            Floor("bottles_floor", "Bottles", 16, 14, 6, [RoomType.Bar, RoomType.Living, RoomType.Kitchen, RoomType.Dining, RoomType.Cell, RoomType.Hall], blocks: false),
            Floor("toy_blocks", "Toy Blocks", 22, 12, 6, [RoomType.Bedroom, RoomType.Living, RoomType.Classroom], blocks: false),
            Floor("teddy_bear", "Teddy Bear", 14, 18, 6, [RoomType.Bedroom, RoomType.Living, RoomType.Classroom, RoomType.Medical], blocks: false),
            Floor("bucket", "Bucket", 16, 18, 8, [RoomType.Storage, RoomType.Garage, RoomType.Workshop, RoomType.Laundry, RoomType.Bathroom, RoomType.Hall, RoomType.Kitchen], blocks: false),
            Floor("cactus_pot", "Cactus", 14, 26, 6, [RoomType.Living, RoomType.Office, RoomType.Kitchen, RoomType.Bedroom, RoomType.Bar, RoomType.Lobby], blocks: false),
            Floor("lantern", "Lantern", 12, 16, 6, [RoomType.Bar, RoomType.Storage, RoomType.Workshop, RoomType.Cell, RoomType.Sanctuary, RoomType.Garage, RoomType.Living], blocks: false),
            Floor("duffel_bag", "Duffel Bag", 28, 14, 8, [RoomType.Garage, RoomType.Hall, RoomType.Cell, RoomType.Bedroom, RoomType.Medical, RoomType.Storage, RoomType.Workshop, RoomType.Classroom], blocks: false),
            Floor("backpack_floor", "Backpack", 14, 16, 6, [RoomType.Classroom, RoomType.Hall, RoomType.Bedroom, RoomType.Library, RoomType.Lobby, RoomType.Living], blocks: false),
            Floor("dog_bed", "Dog Bed", 34, 12, 8, [RoomType.Living, RoomType.Kitchen, RoomType.Bedroom, RoomType.Hall], blocks: false),
            Back("broom_mop", "Broom", 12, 44, 4, [RoomType.Kitchen, RoomType.Storage, RoomType.Laundry, RoomType.Bathroom, RoomType.Hall, RoomType.Classroom, RoomType.Garage], blocks: false),
            Floor("wet_floor_sign", "Wet Floor Sign", 14, 22, 6, [RoomType.Hall, RoomType.Lobby, RoomType.Bathroom, RoomType.Kitchen, RoomType.Shop, RoomType.Medical, RoomType.Laundry], blocks: false),
            Floor("gas_can", "Gas Can", 14, 18, 6, [RoomType.Garage, RoomType.Workshop, RoomType.Storage], blocks: false),
            Floor("paint_cans", "Paint Cans", 18, 14, 6, [RoomType.Workshop, RoomType.Garage, RoomType.Storage, RoomType.Shop], blocks: false),
            Floor("ice_chest", "Cooler", 28, 18, 8, [RoomType.Garage, RoomType.Bar, RoomType.Storage, RoomType.Kitchen, RoomType.Living], blocks: false),
            Floor("overturned_chair", "Fallen Chair", 22, 18, 8, [RoomType.Dining, RoomType.Office, RoomType.Kitchen, RoomType.Classroom, RoomType.Bar, RoomType.Living, RoomType.Library, RoomType.Cell], blocks: false),
            Floor("book_pile", "Books", 22, 14, 6, [RoomType.Library, RoomType.Classroom, RoomType.Office, RoomType.Living, RoomType.Bedroom], blocks: false),
            Floor("paper_shredder", "Shredder", 20, 26, 8, [RoomType.Office, RoomType.Lobby, RoomType.Cell], blocks: false),
            Floor("biohazard_bin", "Biohazard Bin", 16, 24, 8, [RoomType.Medical, RoomType.Bathroom], blocks: false),
            Floor("prayer_kneeler", "Kneeler", 40, 16, 8, [RoomType.Sanctuary], blocks: false),
            Floor("sandwich_board", "Sign Board", 22, 34, 8, [RoomType.Shop, RoomType.Dining, RoomType.Bar, RoomType.Lobby], blocks: false),
            Floor("ironing_board", "Ironing Board", 54, 30, 10, [RoomType.Laundry, RoomType.Bedroom, RoomType.Hall], blocks: false),
        ];
    }
}
