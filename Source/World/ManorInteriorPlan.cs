namespace Markwardt.ZombieSurvival;

/// <summary>The hand designed rooms of the manor: a hall with a kitchen, dining room and, above them, a study, bedroom and workshop.</summary>
public static class ManorInteriorPlan
{
    /// <summary>Builds the six manor rooms and joins them to each other and to the yard.</summary>
    public static void Build(CityMap city, BuildingInfo building, ZoneInfo yard, out GateInfo houseGate)
    {
        SeededRandom random = SeededRandom.From(building.Seed, 6);
        ZoneInfo hall = Room(city, building, random, 560, 150);
        ZoneInfo kitchen = Room(city, building, random, 420, 140);
        ZoneInfo dining = Room(city, building, random, 460, 140);
        ZoneInfo study = Room(city, building, random, 420, 140);
        ZoneInfo bedroom = Room(city, building, random, 520, 140);
        ZoneInfo workshop = Room(city, building, random, 420, 140);
        float side = ZoneInfo.FloorTop + 75;
        (houseGate, _) = city.Connect(yard, GateSide.North, building.DoorX, hall, 280, GateKind.HouseDoor, building.DoorWidth / 2f, true, building.Id);
        city.Connect(kitchen, GateSide.East, side, hall, side, GateKind.RoomDoor, 18, true, building.Id);
        city.Connect(hall, GateSide.East, side, dining, side, GateKind.RoomDoor, 18, true, building.Id);
        city.Connect(hall, GateSide.North, 280, bedroom, 280, GateKind.RoomDoor, 18, true, building.Id);
        city.Connect(kitchen, GateSide.North, 330, study, 330, GateKind.RoomDoor, 18, true, building.Id);
        city.Connect(dining, GateSide.North, 90, workshop, 90, GateKind.RoomDoor, 18, true, building.Id);
        city.Connect(study, GateSide.East, side, bedroom, side, GateKind.RoomDoor, 18, true, building.Id);
        city.Connect(bedroom, GateSide.East, side, workshop, side, GateKind.RoomDoor, 18, true, building.Id);
        building.Rooms.AddRange([hall.Id, kitchen.Id, dining.Id, study.Id, bedroom.Id, workshop.Id]);
        float wall = ZoneInfo.FloorTop;
        Furnish(hall, random, [("rug", 280, 95, 0, false), ("manor_clock", 60, 10, 0, false), ("manor_armchair", 130, 14, 0, true), ("picture", 100, 0, 0, false), ("manor_chest", 470, 10, (int)ManorSpecial.Stash, false), ("manor_armchair", 420, 16, 0, true), ("picture", 520, 0, 0, false)]);
        Furnish(kitchen, random, [("manor_range", 70, 14, (int)ManorSpecial.Kitchen, false), ("manor_cupboard", 140, 12, 0, false), ("manor_cupboard", 190, 12, 0, false), ("kitchen_table", 250, 78, 0, false), ("picture", 240, 0, 0, false)]);
        Furnish(dining, random, [("manor_fireplace", 300, 12, 0, false), ("manor_table", 250, 70, 0, false), ("manor_armchair", 400, 20, 0, true), ("picture", 180, 0, 0, false), ("picture", 410, 0, 0, false), ("rug", 250, 100, 0, false)]);
        Furnish(study, random, [("manor_map", 140, 14, (int)ManorSpecial.Ledger, false), ("manor_bookcase", 60, 12, 0, false), ("manor_bookcase", 230, 12, 0, false), ("manor_bookcase", 290, 12, 0, false), ("picture", 190, 0, 0, false)]);
        Furnish(bedroom, random, [("manor_bed", 120, 18, (int)ManorSpecial.Bed, false), ("manor_bed", 420, 18, (int)ManorSpecial.Bed, true), ("manor_armchair", 270, 80, 0, false), ("rug", 270, 100, 0, false), ("picture", 190, 0, 0, false), ("picture", 350, 0, 0, false)]);
        Furnish(workshop, random, [("manor_workbench", 270, 14, (int)ManorSpecial.Workbench, false), ("crate_stack", 360, 70, 0, false), ("picture", 330, 0, 0, false)]);
        _ = wall;
        AddWindows(hall, (GateSide.South, 110, WindowKind.Wide), (GateSide.South, 450, WindowKind.Wide));
        AddWindows(kitchen, (GateSide.South, 110, WindowKind.Medium), (GateSide.West, ZoneInfo.FloorTop + 90, WindowKind.Medium));
        AddWindows(dining, (GateSide.South, 230, WindowKind.Medium), (GateSide.East, ZoneInfo.FloorTop + 90, WindowKind.Medium));
        AddWindows(study, (GateSide.North, 110, WindowKind.Tall), (GateSide.West, ZoneInfo.FloorTop + 90, WindowKind.Medium));
        AddWindows(bedroom, (GateSide.North, 270, WindowKind.Wide));
        AddWindows(workshop, (GateSide.North, 150, WindowKind.Medium), (GateSide.East, ZoneInfo.FloorTop + 90, WindowKind.Medium));
    }

    private static void AddWindows(ZoneInfo room, params (GateSide Side, float Position, WindowKind Kind)[] windows)
    {
        foreach ((GateSide side, float position, WindowKind kind) in windows)
        {
            room.Windows.Add(new WindowInfo { Side = side, Position = position, Kind = kind, Seed = room.Id * 31 + (int)position });
        }
    }

    private static ZoneInfo Room(CityMap city, BuildingInfo building, SeededRandom random, float width, float depth)
        => city.AddZone(ZoneKind.Room, width, ZoneInfo.FloorTop + depth + 14, new Rect2(14, ZoneInfo.FloorTop + 6, width - 28, depth - 10), RoomType.Manor, building.Id, seed: random.Int(1, 100000), name: "The Manor");

    private static void Furnish(ZoneInfo room, SeededRandom random, (string Id, float X, float Offset, int Special, bool Flip)[] props)
    {
        foreach ((string id, float x, float offset, int special, bool flip) in props)
        {
            PropDef def = PropCatalog.Get(id);
            float footY = ZoneInfo.FloorTop + offset;
            Vector2 use = new(x, Math.Min(footY + 12, room.Floor.End.Y - 2));
            room.Props.Add(new PlacedProp { Def = def, Index = room.Props.Count, X = x, FootY = footY, Seed = random.Int(1, 100000), Flip = flip, Special = special, UsePoint = use });
            if (def.Blocks)
            {
                room.Blockers.Add(new Rect2(x - (def.Width * 0.46f), footY - def.FootDepth, def.Width * 0.92f, def.FootDepth));
            }
        }
    }
}
