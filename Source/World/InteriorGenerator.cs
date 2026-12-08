namespace Markwardt.ZombieSurvival;

/// <summary>Builds the unique floor plan, furniture and containers of a building from its seed.</summary>
public sealed partial class InteriorGenerator
{
    /// <summary>How many times larger the inside of a building is than its facade.</summary>
    public static readonly float Scale = 5f;

    /// <summary>The narrowest a floor is, so that even the smallest house is wider than the view of 640 px and the camera always has something to follow.</summary>
    public static readonly float MinFootprint = 900f;

    /// <summary>The most rows of rooms a floor has.</summary>
    public static readonly int MaxRows = 3;

    /// <summary>The smallest footprint of a building that may have three rows of rooms.</summary>
    public static readonly float ThreeRowFootprint = 1000f;

    /// <summary>Half the width of a doorway between two rooms.</summary>
    public static readonly float DoorwayHalfWidth = 28f;

    private static readonly float minColumn = 240f;

    private SeededRandom random;

    private readonly BuildingInfo building;

    private readonly CityMap city;

    private readonly FacadeInfo facade;

    private readonly List<ZoneInfo> floorZones = [];

    private float[] bounds = [];

    private int rows = 1;

    public InteriorGenerator(CityMap city, BuildingInfo building, FacadeInfo facade)
    {
        this.city = city;
        this.building = building;
        this.facade = facade;
        random = SeededRandom.From(building.Seed, 5);
    }

    /// <summary>Creates the rooms of a building and joins them to each other and to the street.</summary>
    public static void Generate(CityMap city, BuildingInfo building, FacadeInfo facade)
        => new InteriorGenerator(city, building, facade).Build();

    /// <summary>Returns the width of the floors of a building whose facade image is the given width.</summary>
    public static float Footprint(float facadeWidth)
        => MathF.Max(MinFootprint, MathF.Round(facadeWidth * Scale));

    /// <summary>Returns whether a kind of building is big enough for rows of offices, wards, flats or aisles: three rows of rooms on a wide enough footprint.</summary>
    public static bool IsLarge(BuildingType type)
        => BuildingTypes.InteriorOf(type) is BuildingType.Apartments or BuildingType.Tenement or BuildingType.Office or BuildingType.Highrise or BuildingType.Hotel or BuildingType.School or BuildingType.Clinic or BuildingType.PoliceStation or BuildingType.Warehouse or BuildingType.Supermarket or BuildingType.Library or BuildingType.Theater or BuildingType.Bank;

    /// <summary>Returns the room sequence used for a building type.</summary>
    public static RoomType[][] Programs(BuildingType type)
        => BuildingTypes.InteriorOf(type) switch
        {
            BuildingType.House => [[RoomType.Living, RoomType.Kitchen, RoomType.Bedroom], [RoomType.Hall, RoomType.Living, RoomType.Kitchen, RoomType.Bedroom, RoomType.Bathroom], [RoomType.Kitchen, RoomType.Dining, RoomType.Living, RoomType.Bedroom, RoomType.Bedroom, RoomType.Bathroom]],
            BuildingType.Cottage => [[RoomType.Living, RoomType.Bedroom], [RoomType.Kitchen, RoomType.Living, RoomType.Bedroom]],
            BuildingType.Apartments => [[RoomType.Hall, RoomType.Living, RoomType.Bedroom, RoomType.Kitchen, RoomType.Bathroom], [RoomType.Hall, RoomType.Bedroom, RoomType.Living, RoomType.Kitchen, RoomType.Bedroom, RoomType.Bathroom]],
            BuildingType.CornerShop => [[RoomType.Shop, RoomType.Storage], [RoomType.Shop, RoomType.Shop, RoomType.Storage]],
            BuildingType.Supermarket => [[RoomType.Shop, RoomType.Shop, RoomType.Storage], [RoomType.Shop, RoomType.Shop, RoomType.Shop, RoomType.Storage]],
            BuildingType.Diner => [[RoomType.Dining, RoomType.Kitchen, RoomType.Storage], [RoomType.Dining, RoomType.Dining, RoomType.Kitchen]],
            BuildingType.Bar => [[RoomType.Bar, RoomType.Storage, RoomType.Bathroom], [RoomType.Bar, RoomType.Bar, RoomType.Storage]],
            BuildingType.Office => [[RoomType.Lobby, RoomType.Office, RoomType.Office, RoomType.Storage], [RoomType.Lobby, RoomType.Office, RoomType.Bathroom, RoomType.Office]],
            BuildingType.Clinic => [[RoomType.Lobby, RoomType.Medical, RoomType.Medical, RoomType.Bathroom], [RoomType.Lobby, RoomType.Medical, RoomType.Office]],
            BuildingType.Pharmacy => [[RoomType.Shop, RoomType.Storage], [RoomType.Shop, RoomType.Medical]],
            BuildingType.Warehouse => [[RoomType.Storage, RoomType.Storage, RoomType.Workshop], [RoomType.Storage, RoomType.Workshop, RoomType.Storage, RoomType.Office]],
            BuildingType.Garage => [[RoomType.Garage, RoomType.Workshop, RoomType.Office], [RoomType.Garage, RoomType.Garage, RoomType.Workshop]],
            BuildingType.Church => [[RoomType.Sanctuary, RoomType.Sanctuary, RoomType.Hall], [RoomType.Hall, RoomType.Sanctuary, RoomType.Sanctuary, RoomType.Library]],
            BuildingType.School => [[RoomType.Hall, RoomType.Classroom, RoomType.Classroom, RoomType.Office], [RoomType.Classroom, RoomType.Hall, RoomType.Classroom, RoomType.Library, RoomType.Bathroom]],
            BuildingType.Hotel => [[RoomType.Lobby, RoomType.Hall, RoomType.Bedroom, RoomType.Bathroom, RoomType.Bedroom], [RoomType.Lobby, RoomType.Bar, RoomType.Hall, RoomType.Bedroom, RoomType.Bedroom]],
            BuildingType.PoliceStation => [[RoomType.Lobby, RoomType.Office, RoomType.Cell, RoomType.Storage], [RoomType.Lobby, RoomType.Cell, RoomType.Office, RoomType.Cell]],
            BuildingType.Bank => [[RoomType.Lobby, RoomType.Office, RoomType.Vault], [RoomType.Lobby, RoomType.Lobby, RoomType.Office, RoomType.Vault]],
            BuildingType.Bakery => [[RoomType.Shop, RoomType.Kitchen, RoomType.Storage], [RoomType.Shop, RoomType.Kitchen]],
            BuildingType.Laundromat => [[RoomType.Laundry, RoomType.Storage], [RoomType.Laundry, RoomType.Laundry, RoomType.Storage]],
            BuildingType.Library => [[RoomType.Library, RoomType.Library, RoomType.Office], [RoomType.Library, RoomType.Lobby, RoomType.Library]],
            BuildingType.Tenement => [[RoomType.Hall, RoomType.Living, RoomType.Bedroom, RoomType.Kitchen], [RoomType.Hall, RoomType.Bedroom, RoomType.Kitchen, RoomType.Bathroom, RoomType.Living]],
            BuildingType.Brownstone => [[RoomType.Hall, RoomType.Living, RoomType.Dining, RoomType.Bedroom, RoomType.Kitchen], [RoomType.Living, RoomType.Kitchen, RoomType.Bedroom, RoomType.Bathroom]],
            BuildingType.Highrise => [[RoomType.Lobby, RoomType.Office, RoomType.Office, RoomType.Storage], [RoomType.Lobby, RoomType.Office, RoomType.Bathroom, RoomType.Office, RoomType.Office]],
            BuildingType.Theater => [[RoomType.Lobby, RoomType.Hall, RoomType.Storage], [RoomType.Lobby, RoomType.Bar, RoomType.Hall, RoomType.Office]],
            BuildingType.Hardware => [[RoomType.Shop, RoomType.Workshop, RoomType.Storage], [RoomType.Shop, RoomType.Shop, RoomType.Storage]],
            _ => [[RoomType.Manor]],
        };

    private void Build()
    {
        int floors = Math.Clamp(facade.Floors, 1, 4);
        building.Floors = floors;
        float footprint = Footprint(facade.Width);
        float ratio = footprint / facade.Width;
        FacadeStyle style = FacadeStyles.Of(building.Type, building.Seed, building.District);
        RoomType[][] pool = FacadeStyles.Programs(style) ?? Programs(building.Type);
        RoomType[] program = random.Pick(pool);
        program = style == FacadeStyle.Plain ? SixthProgram(program) : program;

        // Most buildings have a back row of rooms and a front row, joined by doorways in the wall between them, and large ones a middle row as well.
        rows = ChooseRows(footprint);
        int columns = rows switch
        {
            1 => Math.Clamp((int)MathF.Round(footprint / 340f), 2, 5),
            2 => Math.Clamp((int)MathF.Round(footprint / 440f), 2, 4),
            _ => Math.Clamp((int)MathF.Round(footprint / 480f), 2, 4),
        };

        float doorFoot = MathF.Round(facade.DoorCenterX * ratio);
        List<(float Center, float Half)> blocked = [(doorFoot, (building.DoorWidth / 2f) + 60f)];
        foreach (FacadeOpening opening in facade.Openings)
        {
            blocked.Add((opening.CenterX * ratio, (new WindowInfo { Side = GateSide.South, Position = 0f, Kind = WindowPlanner.KindOf(opening) }.Width / 2f) + 18f));
        }

        bounds = ChooseBounds(columns, footprint, blocked);
        columns = bounds.Length - 1;
        int entryColumn = Math.Clamp(Enumerable.Range(0, columns).First(c => doorFoot < bounds[c + 1] || c == columns - 1), 0, columns - 1);
        int entryCell = ((rows - 1) * columns) + entryColumn;
        bool[] windowless = Enumerable.Range(0, columns * rows).Select(cell => cell != entryCell && ((rows > 1 && cell < columns * (rows - 1)) || !facade.Openings.Any(o => o.Floor == 0 && (o.CenterX * ratio) >= bounds[cell % columns] && (o.CenterX * ratio) < bounds[(cell % columns) + 1]))).ToArray();
        RoomType[][] types = AssignTypes(program, floors, columns, entryCell, windowless);
        SixthAttic(types);
        for (int level = 0; level < floors; level++)
        {
            floorZones.Add(CreateFloor(types[level], level, floors, footprint));
        }

        ZoneInfo ground = floorZones[0];
        for (int level = 0; level + 1 < floors; level++)
        {
            AddStairs(floorZones[level], floorZones[level + 1]);
        }

        AddRoof(footprint);

        ZoneInfo street = city.Zones[building.Street];
        (GateInfo front, _) = city.Connect(street, GateSide.North, building.DoorX, ground, doorFoot, GateKind.FrontDoor, building.DoorWidth / 2f, true, building.Id);
        building.FrontGate = front.Id;
        if (building.Street > 0 && building.Street < CityMap.StreetCount && random.Chance(0.1f))
        {
            float? streetX = city.ReserveBackDoor(building, building.Street - 1, random);
            if (streetX != null)
            {
                float roomX = PickAlong(ground, GateSide.North, 80, ground.Width - 80);
                city.Connect(ground, GateSide.North, roomX, city.Zones[building.Street - 1], streetX.Value, GateKind.BackDoor, 18, true, building.Id);
            }
        }

        for (int level = 0; level < floors; level++)
        {
            List<WindowInfo> frontWindows = [];
            foreach (FacadeOpening opening in facade.Openings.Where(o => o.Floor == level))
            {
                frontWindows.Add(WindowPlanner.FromFacade(opening, opening.CenterX * ratio, random));
            }

            WindowPlanner.Plan(floorZones[level], building.Type, random, frontWindows);
        }

        building.Rooms.AddRange(floorZones.Select(z => z.Id));
        foreach (ZoneInfo floor in floorZones)
        {
            foreach (RoomSection section in floor.Sections)
            {
                Furnish(floor, section);
            }
        }

        ChooseSearchables();
        foreach (ZoneInfo floor in floorZones)
        {
            ClearArrivals(floor);
        }
    }

    private int ChooseRows(float footprint)
    {
        if (IsLarge(building.Type) && footprint >= ThreeRowFootprint)
        {
            float roll = random.Float();
            return roll < 0.2f ? 1 : roll < 0.6f ? 2 : 3;
        }

        return random.Chance(0.6f) ? 2 : 1;
    }

    private ZoneInfo CreateFloor(RoomType[] types, int level, int floors, float width)
    {
        int columns = bounds.Length - 1;
        float depth = rows switch { 1 => random.Int(300, 381), 2 => random.Int(440, 561), _ => random.Int(600, 721) };
        string name = floors == 1 || level == 0 ? building.Name : $"{building.Name}, floor {level + 1}";
        ZoneInfo floor = city.AddZone(ZoneKind.Room, width, ZoneInfo.FloorTop + depth + ZoneInfo.FrontWall, ZoneInfo.RoomFloor(width, depth), types[0], building.Id, seed: random.Int(1, 1000000), name: name);
        floor.Level = level;

        // The walls between rows: one for two rows, two for three, so the back row is the shallowest of the rooms the player sees first.
        float[] splits = new float[rows - 1];
        float span = floor.Floor.Size.Y;
        for (int i = 0; i < splits.Length; i++)
        {
            float low = rows == 2 ? 0.42f : i == 0 ? 0.3f : 0.62f;
            float high = rows == 2 ? 0.5f : i == 0 ? 0.36f : 0.68f;
            splits[i] = MathF.Round(floor.Floor.Position.Y + (span * random.Range(low, high)));
        }

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                float y0 = row == 0 ? ZoneInfo.FloorTop : splits[row - 1];
                float y1 = row == rows - 1 ? floor.Floor.End.Y : splits[row];
                floor.Sections.Add(new RoomSection(bounds[column], bounds[column + 1], types[(row * columns) + column], random.Int(1, 1000000), y0, y1, row));
            }
        }

        for (int boundary = 1; boundary < columns; boundary++)
        {
            for (int row = 0; row < rows; row++)
            {
                float from = row == 0 ? floor.Floor.Position.Y : splits[row - 1] + 5f;
                float to = row == rows - 1 ? floor.Floor.End.Y : splits[row] - 5f;
                float margin = rows == 1 ? 36f : 34f;
                float low = from + margin;
                float high = to - margin;
                floor.AddPartition(bounds[boundary], MathF.Round(random.Range(low, Math.Max(low + 1f, high))), DoorwayHalfWidth, from, to);
            }
        }

        for (int wall = 0; wall < splits.Length; wall++)
        {
            for (int column = 0; column < columns; column++)
            {
                float x0 = column == 0 ? ZoneInfo.SideWall : bounds[column];
                float x1 = column == columns - 1 ? width - ZoneInfo.SideWall : bounds[column + 1];
                float low = x0 + DoorwayHalfWidth + 40f;
                float high = x1 - DoorwayHalfWidth - 40f;
                floor.AddCrossPartition(splits[wall], x0, x1, MathF.Round(random.Range(low, Math.Max(low + 1f, high))), DoorwayHalfWidth);
            }
        }

        return floor;
    }

    private float[] ChooseBounds(int columns, float footprint, List<(float Center, float Half)> blocked)
    {
        for (int n = columns; n > 1; n--)
        {
            float[] result = new float[n + 1];
            result[n] = footprint;
            bool fits = true;
            for (int i = 1; i < n && fits; i++)
            {
                float ideal = (footprint * i / n) + (random.Range(-0.12f, 0.12f) * footprint / n);
                float low = result[i - 1] + minColumn;
                float high = footprint - ((n - i) * minColumn);
                float? found = null;
                for (float d = 0f; d <= footprint && found == null && low <= high; d += 4f)
                {
                    foreach (float candidate in new[] { ideal - d, ideal + d })
                    {
                        if (candidate >= low && candidate <= high && blocked.All(b => Math.Abs(b.Center - candidate) >= b.Half))
                        {
                            found = candidate;
                            break;
                        }
                    }
                }

                if (found == null)
                {
                    fits = false;
                }
                else
                {
                    result[i] = MathF.Round(found.Value);
                }
            }

            if (fits)
            {
                return result;
            }
        }

        return [0f, footprint];
    }

    private RoomType[][] AssignTypes(RoomType[] program, int floors, int columns, int entryCell, bool[] windowless)
    {
        int cells = columns * rows;
        RoomType[][] types = new RoomType[floors][];
        List<int> slots = [entryCell, .. Enumerable.Range(0, cells).Where(c => c != entryCell)];
        RoomType[] common = program.Where(t => t != RoomType.Vault).ToArray();
        types[0] = new RoomType[cells];
        for (int i = 0; i < slots.Count; i++)
        {
            types[0][slots[i]] = i < common.Length ? common[i] : random.Pick(common);
        }

        if (program.Contains(RoomType.Vault))
        {
            int quiet = Array.IndexOf(windowless, true);
            if (quiet >= 0)
            {
                types[0][quiet] = RoomType.Vault;
            }
        }

        for (int level = 1; level < floors; level++)
        {
            RoomType[] upper = UpperRooms(building.Type);
            random.Shuffle(upper);
            types[level] = Enumerable.Range(0, cells).Select(c => upper[c % upper.Length]).ToArray();
        }

        // A classroom needs a back wall for its chalkboard, which the front row does not have.
        foreach (RoomType[] level in types)
        {
            for (int cell = columns; rows > 1 && cell < cells; cell++)
            {
                if (level[cell] == RoomType.Classroom)
                {
                    level[cell] = RoomType.Hall;
                }
            }
        }

        return types;
    }

    /// <summary>Returns the kinds of room found on the floors above the ground floor of a kind of building.</summary>
    public static RoomType[] UpperRooms(BuildingType type)
        => BuildingTypes.InteriorOf(type) switch
        {
            BuildingType.House or BuildingType.Cottage => [RoomType.Bedroom, RoomType.Bedroom, RoomType.Bathroom, RoomType.Living],
            BuildingType.Apartments or BuildingType.Tenement or BuildingType.Brownstone => [RoomType.Bedroom, RoomType.Living, RoomType.Kitchen, RoomType.Bathroom, RoomType.Bedroom],
            BuildingType.Hotel => [RoomType.Bedroom, RoomType.Bedroom, RoomType.Bathroom, RoomType.Hall],
            BuildingType.Office or BuildingType.Bank or BuildingType.Highrise => [RoomType.Office, RoomType.Office, RoomType.Storage, RoomType.Bathroom],
            BuildingType.PoliceStation => [RoomType.Office, RoomType.Cell, RoomType.Storage],
            BuildingType.Clinic => [RoomType.Medical, RoomType.Medical, RoomType.Office, RoomType.Bathroom],
            BuildingType.School => [RoomType.Classroom, RoomType.Classroom, RoomType.Library, RoomType.Hall],
            BuildingType.Library => [RoomType.Library, RoomType.Office, RoomType.Library],
            BuildingType.CornerShop or BuildingType.Bakery or BuildingType.Bar or BuildingType.Pharmacy or BuildingType.Laundromat or BuildingType.Diner or BuildingType.Supermarket or BuildingType.Hardware => [RoomType.Living, RoomType.Bedroom, RoomType.Kitchen, RoomType.Storage],
            _ => [RoomType.Storage, RoomType.Office, RoomType.Storage],
        };

    private void AddStairs(ZoneInfo lower, ZoneInfo upper)
    {
        float chosen = lower.Width / 2f;
        for (int attempt = 0; attempt < 60; attempt++)
        {
            float x = MathF.Round(random.Range(90f, Math.Max(91f, lower.Width - 90f)));
            chosen = x;
            if (lower.Gates.Concat(upper.Gates).All(g => g.Side != GateSide.North || Math.Abs(g.Position - x) > 110f) && NearPartition(x) > 50f)
            {
                break;
            }
        }

        city.ConnectStairs(lower, chosen, upper, chosen, building.Id);
    }

    private float NearPartition(float x)
        => bounds.Length <= 2 ? float.MaxValue : bounds.Skip(1).Take(bounds.Length - 2).Min(b => Math.Abs(b - x));

    private float PickAlong(ZoneInfo zone, GateSide side, float low, float high)
    {
        float last = low;
        for (int attempt = 0; attempt < 30; attempt++)
        {
            float candidate = MathF.Round(random.Range(low, Math.Max(low + 1, high)));
            last = candidate;
            if (zone.Gates.Where(g => g.Side == side).All(g => Math.Abs(g.Position - candidate) > 90) && NearPartition(candidate) > 50f)
            {
                return candidate;
            }
        }

        return last;
    }

    private static List<Rect2> Reserved(ZoneInfo zone)
    {
        List<Rect2> reserved = [];
        foreach (GateInfo gate in zone.Gates)
        {
            reserved.Add(gate.Side switch
            {
                GateSide.North => new Rect2(gate.Position - 30, ZoneInfo.FloorTop, 60, 44),
                GateSide.South => new Rect2(gate.Position - 30, zone.Floor.End.Y - 40, 60, 44),
                GateSide.West => new Rect2(zone.Floor.Position.X, gate.Position - 30, 46, 60),
                _ => new Rect2(zone.Floor.End.X - 46, gate.Position - 30, 46, 60),
            });
        }

        foreach (Doorway doorway in zone.Doorways)
        {
            reserved.Add(doorway.Horizontal
                ? new Rect2(doorway.X - doorway.HalfWidth - 8, doorway.Y - 30, (doorway.HalfWidth * 2f) + 16, 60)
                : new Rect2(doorway.X - 30, doorway.Y - doorway.HalfWidth - 8, 60, (doorway.HalfWidth * 2f) + 16));
        }

        return reserved;
    }

    private void ClearArrivals(ZoneInfo zone)
    {
        foreach (GateInfo gate in zone.Gates)
        {
            Vector2 arrival = zone.Arrival(gate);
            Rect2 clear = new(arrival - new Vector2(10, 10), new Vector2(20, 20));
            zone.Blockers.RemoveAll(b => b.Intersects(clear));
        }
    }

    private void PlaceBack(ZoneInfo room, PropDef def, float x, List<Rect2> used, float baseY)
    {
        float footY = baseY + def.FootDepth;
        AddProp(room, def, x, footY, random.Chance(0.5f) && def.Id != "register");
        if (def.Blocks)
        {
            Rect2 rect = Colliders.Of(def, x, footY);
            room.Blockers.Add(rect);
            used.Add(rect);
        }
    }

    private void AddProp(ZoneInfo room, PropDef def, float x, float footY, bool flip)
    {
        int index = room.Props.Count;
        Vector2 use = new(x, Math.Min(footY + 12, room.Floor.End.Y - 2));
        room.Props.Add(new PlacedProp { Def = def, Index = index, X = MathF.Round(x), FootY = MathF.Round(footY), Seed = random.Int(1, 1000000), Flip = flip, UsePoint = use });
    }
}
