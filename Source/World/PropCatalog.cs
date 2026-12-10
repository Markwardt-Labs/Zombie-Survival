namespace Markwardt.ZombieSurvival;

/// <summary>Every piece of furniture the interior generator can place. Sprites are painted per id and size.</summary>
public static partial class PropCatalog
{
    private static readonly Dictionary<string, PropDef> props = Build();

    /// <summary>Gets all props.</summary>
    public static IReadOnlyCollection<PropDef> All => props.Values;

    /// <summary>Looks a prop up by id without failing when it does not exist.</summary>
    public static bool TryGet(string id, [NotNullWhen(true)] out PropDef? def)
        => props.TryGetValue(id, out def);

    /// <summary>Looks a prop up by id.</summary>
    public static PropDef Get(string id)
        => props[id];

    private static Dictionary<string, PropDef> Build()
    {
        RoomType[] any = Enum.GetValues<RoomType>();
        List<PropDef> list =
        [
            Back("sofa", "Sofa", 64, 32, 14, [RoomType.Living, RoomType.Lobby, RoomType.Office]),
            Back("armchair", "Armchair", 32, 34, 14, [RoomType.Living, RoomType.Library, RoomType.Lobby, RoomType.Bar]),
            Floor("coffee_table", "Coffee Table", 40, 18, 10, [RoomType.Living, RoomType.Lobby]),
            Back("tv_stand", "Television", 48, 36, 12, [RoomType.Living, RoomType.Bar], ContainerKind.Cabinet),
            Back("bookcase", "Bookcase", 44, 76, 12, [RoomType.Living, RoomType.Library, RoomType.Office, RoomType.Bedroom, RoomType.Classroom], ContainerKind.Bookcase),
            Back("floor_lamp", "Lamp", 14, 46, 8, [RoomType.Living, RoomType.Bedroom, RoomType.Library, RoomType.Lobby, RoomType.Hall]),
            Back("plant", "Potted Plant", 20, 34, 10, [RoomType.Living, RoomType.Lobby, RoomType.Office, RoomType.Hall, RoomType.Shop, RoomType.Sanctuary]),
            Back("piano", "Piano", 56, 46, 14, [RoomType.Living, RoomType.Sanctuary, RoomType.Bar]),
            Back("fridge", "Fridge", 28, 62, 14, [RoomType.Kitchen, RoomType.Bar, RoomType.Storage], ContainerKind.Fridge),
            Back("stove", "Stove", 34, 44, 14, [RoomType.Kitchen]),
            Back("sink_counter", "Sink Counter", 52, 40, 14, [RoomType.Kitchen, RoomType.Bar], ContainerKind.Cabinet),
            Back("counter", "Counter", 52, 40, 14, [RoomType.Kitchen, RoomType.Shop, RoomType.Bar], ContainerKind.Counter),
            Floor("kitchen_table", "Table", 48, 26, 12, [RoomType.Kitchen, RoomType.Dining]),
            Floor("chair", "Chair", 18, 28, 8, [RoomType.Kitchen, RoomType.Dining, RoomType.Office, RoomType.Classroom, RoomType.Library, RoomType.Cell]),
            Back("wall_cupboard", "Cupboard", 40, 30, 0, [RoomType.Kitchen, RoomType.Laundry, RoomType.Bathroom], ContainerKind.Cabinet, wallHeight: 46),
            Back("bed", "Bed", 68, 36, 16, [RoomType.Bedroom, RoomType.Cell], hiding: true, container: ContainerKind.Trunk),
            Back("nightstand", "Nightstand", 20, 24, 10, [RoomType.Bedroom], ContainerKind.Drawers),
            Back("wardrobe", "Wardrobe", 38, 66, 14, [RoomType.Bedroom, RoomType.Hall, RoomType.Shop, RoomType.Laundry], ContainerKind.Wardrobe, hiding: true),
            Back("dresser", "Dresser", 44, 38, 14, [RoomType.Bedroom, RoomType.Hall], ContainerKind.Drawers),
            Back("toilet", "Toilet", 20, 30, 12, [RoomType.Bathroom, RoomType.Medical, RoomType.Cell]),
            Back("bathtub", "Bathtub", 60, 28, 16, [RoomType.Bathroom]),
            Back("bath_sink", "Sink", 24, 36, 10, [RoomType.Bathroom, RoomType.Medical, RoomType.Cell]),
            Back("medicine_cabinet", "Medicine Cabinet", 22, 26, 0, [RoomType.Bathroom, RoomType.Medical], ContainerKind.Medical, wallHeight: 40),
            Back("desk", "Desk", 60, 34, 14, [RoomType.Office, RoomType.Classroom, RoomType.Lobby, RoomType.Cell, RoomType.Library, RoomType.Vault], ContainerKind.Desk),
            Floor("office_chair", "Office Chair", 20, 30, 8, [RoomType.Office, RoomType.Lobby, RoomType.Vault]),
            Back("filing_cabinet", "Filing Cabinet", 26, 50, 12, [RoomType.Office, RoomType.Cell, RoomType.Vault, RoomType.Medical], ContainerKind.Drawers),
            Back("printer", "Copier", 34, 36, 12, [RoomType.Office, RoomType.Classroom]),
            Back("water_cooler", "Water Cooler", 16, 42, 8, [RoomType.Office, RoomType.Lobby, RoomType.Hall, RoomType.Classroom, RoomType.Medical]),
            Back("shelf_goods", "Shelves", 60, 56, 14, [RoomType.Shop, RoomType.Storage], ContainerKind.Shelf),
            Back("register", "Register", 56, 40, 14, [RoomType.Shop, RoomType.Lobby, RoomType.Bar], ContainerKind.Register),
            Back("display_fridge", "Display Fridge", 40, 62, 14, [RoomType.Shop, RoomType.Bar], ContainerKind.Fridge),
            Floor("clothes_rack", "Clothes Rack", 44, 50, 10, [RoomType.Shop], ContainerKind.Wardrobe),
            Floor("crate_stack", "Crates", 38, 34, 14, [RoomType.Storage, RoomType.Garage, RoomType.Workshop], ContainerKind.Crate),
            Floor("barrels", "Barrels", 30, 32, 12, [RoomType.Storage, RoomType.Garage, RoomType.Workshop], ContainerKind.Crate),
            Floor("shopping_cart", "Shopping Cart", 30, 30, 8, [RoomType.Shop]),
            Floor("booth", "Booth", 64, 44, 14, [RoomType.Dining, RoomType.Bar]),
            Back("bar_counter", "Bar", 96, 40, 16, [RoomType.Bar, RoomType.Dining], ContainerKind.Counter),
            Floor("stool", "Stool", 14, 22, 6, [RoomType.Bar, RoomType.Kitchen]),
            Floor("round_table", "Table", 32, 26, 12, [RoomType.Dining, RoomType.Bar, RoomType.Lobby, RoomType.Sanctuary]),
            Back("jukebox", "Jukebox", 28, 50, 12, [RoomType.Bar, RoomType.Dining]),
            Floor("hospital_bed", "Hospital Bed", 64, 36, 16, [RoomType.Medical], hiding: true),
            Back("med_cabinet", "Supply Cabinet", 34, 58, 12, [RoomType.Medical], ContainerKind.Medical),
            Floor("iv_stand", "IV Stand", 12, 44, 6, [RoomType.Medical]),
            Floor("school_desk", "School Desk", 26, 24, 10, [RoomType.Classroom]),
            Back("chalkboard", "Chalkboard", 80, 40, 0, [RoomType.Classroom], blocks: false, wallHeight: 32),
            Back("lockers", "Lockers", 52, 62, 12, [RoomType.Classroom, RoomType.Hall, RoomType.Cell, RoomType.Garage], ContainerKind.Locker, hiding: true),
            Floor("pew", "Pew", 68, 26, 12, [RoomType.Sanctuary]),
            Back("altar", "Altar", 52, 40, 14, [RoomType.Sanctuary], ContainerKind.Cabinet),
            Back("pallet_boxes", "Boxes", 56, 44, 14, [RoomType.Storage, RoomType.Workshop], ContainerKind.Crate),
            Back("rack_shelving", "Shelving", 68, 70, 14, [RoomType.Storage, RoomType.Garage, RoomType.Workshop], ContainerKind.Shelf),
            Back("evidence_locker", "Evidence Locker", 40, 56, 12, [RoomType.Cell, RoomType.Office], ContainerKind.Locker, hiding: true),
            Back("cell_bars", "Cell", 72, 60, 6, [RoomType.Cell]),
            Back("teller_counter", "Teller Counter", 80, 42, 14, [RoomType.Lobby, RoomType.Vault], ContainerKind.Register),
            Back("safe", "Safe", 36, 40, 12, [RoomType.Vault, RoomType.Office], ContainerKind.Safe),
            Back("washer", "Washing Machine", 32, 40, 12, [RoomType.Laundry], ContainerKind.Cabinet),
            Back("dryer", "Dryer", 32, 40, 12, [RoomType.Laundry]),
            Floor("folding_table", "Folding Table", 52, 28, 12, [RoomType.Laundry, RoomType.Workshop]),
            Back("workbench", "Workbench", 70, 42, 14, [RoomType.Workshop, RoomType.Garage], ContainerKind.Tools),
            Floor("tire_stack", "Tires", 28, 30, 12, [RoomType.Garage]),
            Floor("toolbox", "Toolbox", 26, 18, 8, [RoomType.Garage, RoomType.Workshop], ContainerKind.Tools),
            Floor("car", "Car", 96, 46, 20, [RoomType.Garage], hiding: true, container: ContainerKind.Trunk),
            Back("reading_table", "Reading Table", 60, 30, 12, [RoomType.Library], ContainerKind.Desk),
            Back("picture", "Picture", 22, 26, 0, any, blocks: false, wallHeight: 44),
            Back("wall_clock", "Clock", 14, 14, 0, any, blocks: false, wallHeight: 66),
            Back("poster", "Poster", 22, 32, 0, any, blocks: false, wallHeight: 40),
            Flat("rug", "Rug", 76, 20, [RoomType.Living, RoomType.Bedroom, RoomType.Lobby, RoomType.Hall, RoomType.Library, RoomType.Sanctuary, RoomType.Dining]),
            Floor("boxes", "Boxes", 30, 24, 10, [RoomType.Storage, RoomType.Garage, RoomType.Workshop], ContainerKind.Crate),
            Floor("bin", "Bin", 16, 22, 8, any),
            Back("manor_fireplace", "Fireplace", 80, 72, 12, [RoomType.Manor]),
            Back("manor_table", "Banquet Table", 128, 40, 16, [RoomType.Manor]),
            Back("manor_bookcase", "Bookcase", 48, 90, 12, [RoomType.Manor]),
            Back("manor_clock", "Grand Clock", 20, 70, 10, [RoomType.Manor]),
            Back("manor_bed", "Four Poster", 96, 72, 18, [RoomType.Manor]),
            Back("manor_range", "Kitchen Range", 64, 64, 14, [RoomType.Manor]),
            Back("manor_workbench", "Workbench", 80, 48, 14, [RoomType.Manor]),
            Back("manor_map", "Map Table", 72, 40, 14, [RoomType.Manor]),
            Back("manor_chest", "Storage Chest", 32, 24, 10, [RoomType.Manor]),
            Back("manor_cupboard", "Cupboard", 40, 64, 12, [RoomType.Manor]),
            Back("manor_armchair", "Armchair", 36, 38, 14, [RoomType.Manor]),
        ];
        list.AddRange(Extra());
        list.AddRange(More());
        list.AddRange(Districts());
        list.AddRange(Safehouse());
        list.AddRange(Variety());
        list.AddRange(Third());
        list.AddRange(Fourth());
        list.AddRange(Sixth());
        list.AddRange(Seventh());
        list.AddRange(Eighth());
        list.AddRange(Ninth());
        list.AddRange(Tenth());
        list.AddRange(Eleventh());
        list.AddRange(Fifteenth());
        list.AddRange(Scenes());
        list.AddRange(Homes());
        return list.ToDictionary(p => p.Id);
    }

    private static PropDef Back(string id, string name, int width, int height, int foot, RoomType[] rooms, ContainerKind container = ContainerKind.None, bool hiding = false, bool blocks = true, int wallHeight = 0)
        => new() { Id = id, Name = name, Width = width, Height = height, FootDepth = foot, Placement = wallHeight > 0 ? PropPlacement.Wall : PropPlacement.Back, Rooms = rooms, Container = container, Hiding = hiding, Blocks = blocks && wallHeight == 0, WallHeight = wallHeight };

    private static PropDef Floor(string id, string name, int width, int height, int foot, RoomType[] rooms, ContainerKind container = ContainerKind.None, bool hiding = false, bool blocks = true)
        => new() { Id = id, Name = name, Width = width, Height = height, FootDepth = foot, Placement = PropPlacement.Floor, Rooms = rooms, Container = container, Hiding = hiding, Blocks = blocks };

    private static PropDef Flat(string id, string name, int width, int height, RoomType[] rooms)
        => new() { Id = id, Name = name, Width = width, Height = height, FootDepth = 0, Placement = PropPlacement.Flat, Rooms = rooms, Blocks = false };
}
