namespace Markwardt.ZombieSurvival;

/// <summary>Builds the unique floor plan, furniture and containers of a building from its seed.</summary>
public sealed class InteriorGenerator
{
    private static readonly Dictionary<RoomType, (string Id, int Count)[]> required = new()
    {
        [RoomType.Living] = [("sofa", 1), ("tv_stand", 1)],
        [RoomType.Kitchen] = [("fridge", 1), ("stove", 1), ("sink_counter", 1)],
        [RoomType.Bedroom] = [("bed", 1), ("nightstand", 1)],
        [RoomType.Bathroom] = [("toilet", 1), ("bath_sink", 1), ("bathtub", 1)],
        [RoomType.Office] = [("desk", 1), ("filing_cabinet", 1)],
        [RoomType.Shop] = [("shelf_goods", 2), ("register", 1)],
        [RoomType.Dining] = [("booth", 2), ("round_table", 1)],
        [RoomType.Storage] = [("rack_shelving", 1), ("crate_stack", 1)],
        [RoomType.Medical] = [("hospital_bed", 2), ("med_cabinet", 1)],
        [RoomType.Classroom] = [("chalkboard", 1), ("school_desk", 5), ("desk", 1)],
        [RoomType.Sanctuary] = [("altar", 1), ("pew", 4)],
        [RoomType.Cell] = [("cell_bars", 1), ("evidence_locker", 1)],
        [RoomType.Lobby] = [("desk", 1), ("sofa", 1)],
        [RoomType.Workshop] = [("workbench", 1)],
        [RoomType.Laundry] = [("washer", 1), ("dryer", 1)],
        [RoomType.Library] = [("bookcase", 2), ("reading_table", 1)],
        [RoomType.Bar] = [("bar_counter", 1), ("round_table", 2)],
        [RoomType.Garage] = [("car", 1), ("workbench", 1)],
        [RoomType.Hall] = [("lockers", 1)],
        [RoomType.Vault] = [("safe", 1), ("desk", 1)],
        [RoomType.Manor] = [],
    };

    /// <summary>How many times larger the inside of a building is than its facade.</summary>
    public static readonly float Scale = 3.5f;

    /// <summary>Half the width of a doorway between two rooms.</summary>
    public static readonly float DoorwayHalfWidth = 28f;

    private static readonly float MinColumn = 200f;

    private readonly SeededRandom random;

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

    /// <summary>Returns the room sequence used for a building type.</summary>
    public static RoomType[][] Programs(BuildingType type)
        => type switch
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
        float footprint = MathF.Round(facade.Texture.GetWidth() * Scale);
        float ratio = footprint / facade.Texture.GetWidth();
        RoomType[] program = random.Pick(Programs(building.Type));

        // Half of the buildings have a back row of rooms and a front row, joined by doorways in the wall between them, as much as rooms side by side are.
        rows = random.Chance(0.55f) ? 2 : 1;
        int columns = rows == 2 ? Math.Clamp((int)MathF.Round(footprint / 420f), 1, 3) : Math.Clamp((int)MathF.Round(footprint / 300f), 1, 4);
        if (columns == 1 && rows == 1 && footprint >= MinColumn * 2f)
        {
            columns = 2;
        }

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
        bool[] windowless = Enumerable.Range(0, columns * rows).Select(cell => cell != entryCell && ((rows == 2 && cell < columns) || !facade.Openings.Any(o => o.Floor == 0 && (o.CenterX * ratio) >= bounds[cell % columns] && (o.CenterX * ratio) < bounds[(cell % columns) + 1]))).ToArray();
        RoomType[][] types = AssignTypes(program, floors, columns, entryCell, windowless);
        for (int level = 0; level < floors; level++)
        {
            floorZones.Add(CreateFloor(types[level], level, floors, footprint));
        }

        ZoneInfo ground = floorZones[0];
        for (int level = 0; level + 1 < floors; level++)
        {
            AddStairs(floorZones[level], floorZones[level + 1]);
        }

        ZoneInfo street = city.Zones[building.Street];
        (GateInfo front, _) = city.Connect(street, GateSide.North, building.DoorX, ground, doorFoot, GateKind.FrontDoor, building.DoorWidth / 2f, true, building.Id);
        building.FrontGate = front.Id;
        if (building.Street > 0 && random.Chance(0.1f))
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

            WindowPlanner.Plan(floorZones[level], building.Type, building.Ruin, random, frontWindows);
        }

        building.Rooms.AddRange(floorZones.Select(z => z.Id));
        foreach (ZoneInfo floor in floorZones)
        {
            foreach (RoomSection section in floor.Sections)
            {
                Furnish(floor, section);
            }
        }

        EnsureContainers();
        foreach (ZoneInfo floor in floorZones)
        {
            ClearArrivals(floor);
        }
    }

    private ZoneInfo CreateFloor(RoomType[] types, int level, int floors, float width)
    {
        int columns = bounds.Length - 1;
        float depth = rows == 1 ? random.Int(130, 176) : random.Int(262, 296);
        string name = floors == 1 || level == 0 ? building.Name : $"{building.Name}, floor {level + 1}";
        ZoneInfo floor = city.AddZone(ZoneKind.Room, width, ZoneInfo.FloorTop + depth + 14, new Rect2(14, ZoneInfo.FloorTop + 6, width - 28, depth - 10), types[0], building.Id, seed: random.Int(1, 1000000), name: name);
        floor.Level = level;
        float split = rows == 2 ? ZoneInfo.FloorTop + 6f + random.Int(112, 128) : floor.Floor.End.Y;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                float y0 = row == 0 ? ZoneInfo.FloorTop : split;
                float y1 = row == 0 ? split : floor.Floor.End.Y;
                floor.Sections.Add(new RoomSection(bounds[column], bounds[column + 1], types[(row * columns) + column], random.Int(1, 1000000), y0, y1, row));
            }
        }

        for (int boundary = 1; boundary < columns; boundary++)
        {
            for (int row = 0; row < rows; row++)
            {
                float from = rows == 1 ? floor.Floor.Position.Y : row == 0 ? floor.Floor.Position.Y : split + 5f;
                float to = rows == 1 ? floor.Floor.End.Y : row == 0 ? split - 5f : floor.Floor.End.Y;
                float low = from + (rows == 1 ? 36f : 34f);
                float high = to - (rows == 1 ? 36f : 34f);
                floor.AddPartition(bounds[boundary], MathF.Round(random.Range(low, Math.Max(low + 1f, high))), DoorwayHalfWidth, from, to);
            }
        }

        if (rows == 2)
        {
            for (int column = 0; column < columns; column++)
            {
                float x0 = column == 0 ? floor.Floor.Position.X : bounds[column];
                float x1 = column == columns - 1 ? floor.Floor.End.X : bounds[column + 1];
                float low = x0 + DoorwayHalfWidth + 40f;
                float high = x1 - DoorwayHalfWidth - 40f;
                floor.AddCrossPartition(split, x0, x1, MathF.Round(random.Range(low, Math.Max(low + 1f, high))), DoorwayHalfWidth);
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
                float low = result[i - 1] + MinColumn;
                float high = footprint - ((n - i) * MinColumn);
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
            for (int cell = columns; rows == 2 && cell < cells; cell++)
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
        => type switch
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

    private void Furnish(ZoneInfo room, RoomSection section)
    {
        List<Rect2> reserved = Reserved(room);
        List<Rect2> used = [.. reserved];
        float x0 = section.X0;
        float x1 = section.X1;
        PropDef[] all = PropCatalog.All.Where(p => p.Rooms.Contains(section.Type) && !p.Id.StartsWith("manor_", StringComparison.Ordinal)).ToArray();
        PropDef[] optionalBack = all.Where(p => p.Placement == PropPlacement.Back).ToArray();
        PropDef[] optionalFloor = all.Where(p => p.Placement is PropPlacement.Floor).ToArray();
        List<PropDef> backQueue = [];
        List<PropDef> floorQueue = [];
        List<PropDef> wallQueue = [];
        foreach ((string id, int count) in required[section.Type])
        {
            PropDef def = PropCatalog.Get(id);
            for (int i = 0; i < count; i++)
            {
                (def.Placement switch { PropPlacement.Back => backQueue, PropPlacement.Wall => wallQueue, _ => floorQueue }).Add(def);
            }
        }

        PropDef[] solidBack = optionalBack.Where(p => p.Blocks && p.Placement == PropPlacement.Back).ToArray();
        int extraBack = random.Int(1, 4) + (int)(section.Width / 320f);
        for (int i = 0; i < extraBack && solidBack.Length > 0; i++)
        {
            backQueue.Add(random.Pick(solidBack));
        }

        PropDef[] floorExtras = optionalFloor.Where(p => p.Blocks).ToArray();
        int extraFloor = random.Int(0, 3) + (int)(section.Width / 400f);
        for (int i = 0; i < extraFloor && floorExtras.Length > 0; i++)
        {
            floorQueue.Add(random.Pick(floorExtras));
        }

        random.Shuffle(backQueue);
        float backBase = section.Row == 0 ? ZoneInfo.FloorTop : section.Y0 + 6f;
        float cursor = x0 + 14 + random.Range(14, 34);
        float limit = x1 - 14;
        foreach (PropDef def in backQueue)
        {
            for (int attempt = 0; attempt < 14; attempt++)
            {
                float left = cursor;
                float right = left + def.Width;
                if (right > limit)
                {
                    break;
                }

                Rect2 rect = new(left, backBase, def.Width, def.FootDepth + 4);
                Rect2? hit = reserved.Where(r => r.Intersects(rect)).Cast<Rect2?>().FirstOrDefault();
                if (hit != null)
                {
                    cursor = hit.Value.End.X + 2;
                    continue;
                }

                PlaceBack(room, def, left + (def.Width / 2f), used, backBase);
                cursor = right + random.Range(4, 26);
                break;
            }
        }

        foreach (PropDef def in floorQueue)
        {
            PlaceFloor(room, section, def, used);
        }

        List<float> taken = room.Gates.Where(g => g.Side == GateSide.North).Select(g => g.Position).Concat(room.Windows.Where(w => w.Side == GateSide.North).Select(w => w.Position)).Concat(room.Doorways.Where(d => !d.Horizontal).Select(d => d.X)).ToList();
        PropDef[] wallExtras = all.Where(p => p.Placement == PropPlacement.Wall && p.Container != ContainerKind.None).ToArray();
        if (section.Row != 0)
        {
            wallQueue.Clear();
            wallExtras = [];
        }

        if (wallExtras.Length > 0 && random.Chance(0.6f))
        {
            wallQueue.Add(random.Pick(wallExtras));
        }

        foreach (PropDef def in wallQueue)
        {
            PlaceWall(room, section, def, taken);
        }

        if (section.Row == 0)
        {
            DecorateWalls(room, section, taken);
        }

        if (random.Chance(0.6f))
        {
            PropDef[] flats = all.Where(p => p.Placement == PropPlacement.Flat).ToArray();
            if (flats.Length > 0)
            {
                PropDef flat = random.Pick(flats);
                float fx = random.Range(x0 + (flat.Width / 2f) + 30, Math.Max(x0 + (flat.Width / 2f) + 31, x1 - (flat.Width / 2f) - 30));
                AddProp(room, flat, fx, section.Y0 + (section.Row == 0 ? random.Range(66, 96) : random.Range(40, 90)), false);
            }
        }
    }

    private void PlaceBack(ZoneInfo room, PropDef def, float x, List<Rect2> used, float baseY)
    {
        float footY = baseY + def.FootDepth;
        AddProp(room, def, x, footY, random.Chance(0.5f) && def.Id != "register");
        if (def.Blocks)
        {
            Rect2 rect = new(x - (def.Width * 0.46f), footY - def.FootDepth, def.Width * 0.92f, def.FootDepth);
            room.Blockers.Add(rect);
            used.Add(rect);
        }
    }

    private void PlaceFloor(ZoneInfo room, RoomSection section, PropDef def, List<Rect2> used)
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            float low = section.X0 + 46 + (def.Width / 2f);
            float high = section.X1 - 46 - (def.Width / 2f);
            float x = random.Range(low, Math.Max(low + 1, high));
            float lowY = section.Y0 + (section.Row == 0 ? 46f : 22f);
            float footY = random.Range(lowY, Math.Max(lowY + 1f, section.Y1 - 14f));
            Rect2 rect = new(x - (def.Width * 0.5f), footY - def.FootDepth, def.Width, def.FootDepth);
            Rect2 grown = rect.Grow(7);
            if (used.Any(u => u.Intersects(grown)) || room.Blockers.Any(b => b.Intersects(grown)))
            {
                continue;
            }

            AddProp(room, def, x, footY, random.Chance(0.5f));
            if (def.Blocks)
            {
                room.Blockers.Add(rect);
                used.Add(rect);
            }

            if (def.Id is "kitchen_table" or "round_table" or "booth" or "reading_table")
            {
                PropDef chair = PropCatalog.Get("chair");
                AddProp(room, chair, x - (def.Width / 2f) - 8, footY + 4, false);
                AddProp(room, chair, x + (def.Width / 2f) + 8, footY + 4, true);
            }

            return;
        }
    }

    private void PlaceWall(ZoneInfo room, RoomSection section, PropDef def, List<float> taken)
    {
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float low = section.X0 + 38 + (def.Width / 2f);
            float x = random.Range(low, Math.Max(low + 1, section.X1 - 38 - (def.Width / 2f)));
            if (taken.Any(t => Math.Abs(t - x) < (def.Width / 2f) + 30))
            {
                continue;
            }

            taken.Add(x);
            AddProp(room, def, x, ZoneInfo.FloorTop, false);
            return;
        }
    }

    private void DecorateWalls(ZoneInfo room, RoomSection section, List<float> taken)
    {
        string[] decor = ["picture", "wall_clock", "poster"];
        int count = random.Int(1, 4);
        for (int i = 0; i < count; i++)
        {
            string id = random.Pick(decor);
            PropDef def = PropCatalog.Get(id);
            for (int attempt = 0; attempt < 10; attempt++)
            {
                float low = section.X0 + 38 + (def.Width / 2f);
                float x = random.Range(low, Math.Max(low + 1, section.X1 - 38 - (def.Width / 2f)));
                if (taken.Any(t => Math.Abs(t - x) < (def.Width / 2f) + 32))
                {
                    continue;
                }

                taken.Add(x);
                AddProp(room, def, x, ZoneInfo.FloorTop, false);
                break;
            }
        }
    }

    private void AddProp(ZoneInfo room, PropDef def, float x, float footY, bool flip)
    {
        int containerId = -1;
        int index = room.Props.Count;
        Vector2 use = new(x, Math.Min(footY + 12, room.Floor.End.Y - 2));
        if (def.Container != ContainerKind.None)
        {
            containerId = room.Containers.Count;
            room.Containers.Add(new ContainerInfo { Id = containerId, PropIndex = index, Kind = def.Container, Name = def.Name, UsePoint = use });
        }

        room.Props.Add(new PlacedProp { Def = def, Index = index, X = MathF.Round(x), FootY = MathF.Round(footY), Seed = random.Int(1, 1000000), Flip = flip, ContainerId = containerId, UsePoint = use });
    }

    private void EnsureContainers()
    {
        for (int guard = 0; guard < 20 && floorZones.Sum(r => r.Containers.Count) < 4; guard++)
        {
            ZoneInfo floor = random.Pick(floorZones);
            RoomSection section = random.Pick(floor.Sections);
            List<Rect2> used = [.. Reserved(floor)];
            PlaceFloor(floor, section, PropCatalog.Get("boxes"), used);
        }
    }
}
