namespace Markwardt.ZombieSurvival;

/// <summary>The hand designed rooms of the manor: a hall with a kitchen, dining room and, above them, a study, bedroom and workshop.</summary>
public static class ManorInteriorPlan
{
    /// <summary>The depth of both manor floors, enough for a zone taller than the view so that the camera follows on both axes.</summary>
    public static readonly float ManorDepth = 262f;

    /// <summary>How far the furniture away from the back wall moves toward the middle of the deeper floors.</summary>
    private static readonly float floorShift = 56f;

    /// <summary>Builds the two manor floors, with three rooms each, and joins them to each other and to the yard.</summary>
    public static void Build(CityMap city, BuildingInfo building, ZoneInfo yard, out GateInfo houseGate)
    {
        SeededRandom random = SeededRandom.From(building.Seed, 6);
        ZoneInfo ground = Floor(city, building, random, 1440, ManorDepth, 0);
        ZoneInfo upper = Floor(city, building, random, 1360, ManorDepth, 1);
        building.Floors = 2;
        float side = ZoneInfo.FloorTop + 75 + floorShift;
        float hallX = 420f;
        float stairsX = 760f;
        Rooms(ground, random, (420, side), (980, side));
        Rooms(upper, random, (420, side), (940, side));
        (houseGate, _) = city.Connect(yard, GateSide.North, building.DoorX, ground, hallX + 280, GateKind.HouseDoor, building.DoorWidth / 2f, true, building.Id);
        city.ConnectStairs(ground, stairsX, upper, stairsX, building.Id);
        building.Rooms.AddRange([ground.Id, upper.Id]);
        Furnish(ground, random, 420, [("rug", 280, 95, 0, false), ("manor_clock", 60, 10, 0, false), ("manor_armchair", 130, 14, 0, true), ("picture", 100, 0, 0, false), ("manor_chest", 470, 10, (int)ManorSpecial.Stash, false), ("manor_armchair", 420, 16, 0, true), ("picture", 520, 0, 0, false)]);
        Furnish(ground, random, 0, [("manor_range", 70, 14, (int)ManorSpecial.Kitchen, false), ("manor_cupboard", 140, 12, 0, false), ("manor_cupboard", 190, 12, 0, false), ("kitchen_table", 250, 78, 0, false), ("picture", 240, 0, 0, false)]);
        Furnish(ground, random, 980, [("manor_fireplace", 300, 12, 0, false), ("manor_table", 250, 70, 0, false), ("manor_armchair", 400, 20, 0, true), ("picture", 180, 0, 0, false), ("picture", 410, 0, 0, false), ("rug", 250, 100, 0, false)]);
        Furnish(upper, random, 0, [("manor_map", 140, 14, (int)ManorSpecial.Ledger, false), ("manor_bookcase", 60, 12, 0, false), ("manor_bookcase", 230, 12, 0, false), ("manor_bookcase", 290, 12, 0, false), ("picture", 190, 0, 0, false)]);
        Furnish(upper, random, 420, [("manor_bed", 120, 18, (int)ManorSpecial.Bed, false), ("manor_bed", 420, 18, (int)ManorSpecial.Bed, true), ("manor_armchair", 270, 80, 0, false), ("rug", 270, 100, 0, false), ("picture", 190, 0, 0, false)]);
        Furnish(upper, random, 940, [("manor_workbench", 270, 14, (int)ManorSpecial.Workbench, false), ("crate_stack", 360, 70, 0, false), ("picture", 330, 0, 0, false)]);
        // The fifth round furnishing uses a random of its own so the rooms above are placed as before.
        SeededRandom extra = SeededRandom.From(building.Seed, 20);
        Furnish(ground, extra, 980, [("manor_grand_piano", 110, 14, 0, false), ("manor_palm_stand", 440, 22, 0, false)]);
        Furnish(ground, extra, 0, [("manor_wine_cask", 340, 14, 0, true)]);
        Furnish(upper, extra, 0, [("manor_globe_stand", 365, 20, 0, false)]);
        AddWindows(ground, (GateSide.South, 530, WindowKind.Wide), (GateSide.South, 870, WindowKind.Wide), (GateSide.South, 110, WindowKind.Medium), (GateSide.West, ZoneInfo.FloorTop + 90, WindowKind.Medium), (GateSide.South, 1210, WindowKind.Medium), (GateSide.East, ZoneInfo.FloorTop + 90, WindowKind.Medium));
        AddWindows(upper, (GateSide.North, 110, WindowKind.Tall), (GateSide.West, ZoneInfo.FloorTop + 90, WindowKind.Medium), (GateSide.North, 690, WindowKind.Wide), (GateSide.North, 1090, WindowKind.Medium), (GateSide.East, ZoneInfo.FloorTop + 90, WindowKind.Medium));
    }

    private static void Rooms(ZoneInfo floor, SeededRandom random, params (float X, float Y)[] partitions)
    {
        float last = 0;
        foreach ((float x, float y) in partitions)
        {
            floor.Sections.Add(new RoomSection(last, x, RoomType.Manor, random.Int(1, 100000), ZoneInfo.FloorTop, floor.Floor.End.Y));
            floor.AddPartition(x, y, InteriorGenerator.DoorwayHalfWidth);
            last = x;
        }

        floor.Sections.Add(new RoomSection(last, floor.Width, RoomType.Manor, random.Int(1, 100000), ZoneInfo.FloorTop, floor.Floor.End.Y));
    }

    private static void AddWindows(ZoneInfo room, params (GateSide Side, float Position, WindowKind Kind)[] windows)
    {
        foreach ((GateSide side, float position, WindowKind kind) in windows)
        {
            room.Windows.Add(new WindowInfo { Side = side, Position = position, Kind = kind, Seed = room.Id * 31 + (int)position });
        }
    }

    private static ZoneInfo Floor(CityMap city, BuildingInfo building, SeededRandom random, float width, float depth, int level)
    {
        ZoneInfo floor = city.AddZone(ZoneKind.Room, width, ZoneInfo.FloorTop + depth + ZoneInfo.FrontWall, ZoneInfo.RoomFloor(width, depth), RoomType.Manor, building.Id, seed: random.Int(1, 100000), name: level == 0 ? "The Manor" : "The Manor, floor 2");
        floor.Level = level;
        return floor;
    }

    private static void Furnish(ZoneInfo room, SeededRandom random, float shift, (string Id, float X, float Offset, int Special, bool Flip)[] props)
    {
        foreach ((string id, float local, float offset, int special, bool flip) in props)
        {
            float x = local + shift;
            PropDef def = PropCatalog.Get(id);
            float footY = ZoneInfo.FloorTop + (offset > 30f ? offset + floorShift : offset);
            Vector2 use = new(x, Math.Min(footY + 12, room.Floor.End.Y - 2));
            room.Props.Add(new PlacedProp { Def = def, Index = room.Props.Count, X = x, FootY = footY, Seed = random.Int(1, 100000), Flip = flip, Special = special, UsePoint = use });
            if (def.Blocks)
            {
                room.Blockers.Add(Colliders.Of(def, x, footY));
            }
        }
    }
}
