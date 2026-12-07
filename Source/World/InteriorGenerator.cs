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

    private readonly SeededRandom random;

    private readonly BuildingInfo building;

    private readonly CityMap city;

    private readonly List<ZoneInfo> rooms = [];

    public InteriorGenerator(CityMap city, BuildingInfo building)
    {
        this.city = city;
        this.building = building;
        random = SeededRandom.From(building.Seed, 5);
    }

    /// <summary>Creates the rooms of a building and joins them to each other and to the street.</summary>
    public static void Generate(CityMap city, BuildingInfo building)
        => new InteriorGenerator(city, building).Build();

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
            _ => [[RoomType.Manor]],
        };

    private void Build()
    {
        RoomType[] program = random.Pick(Programs(building.Type));
        int wanted = Math.Clamp((int)MathF.Round(building.Width / 95f), 2, program.Length);
        List<RoomType> types = program.Take(Math.Max(2, wanted)).ToList();
        int count = types.Count;
        int rowCount = count <= 2 ? 1 : (random.Chance(0.5f) ? 2 : 1);
        List<(int Col, int Row)> cells = [];
        if (rowCount == 1)
        {
            for (int i = 0; i < count; i++)
            {
                cells.Add((i, 0));
            }
        }
        else
        {
            int bottom = (count + 1) / 2;
            int top = count - bottom;
            int offset = random.Int(0, bottom - top + 1);
            for (int i = 0; i < bottom; i++)
            {
                cells.Add((i, 1));
            }

            for (int j = 0; j < top; j++)
            {
                cells.Add((offset + j, 0));
            }
        }

        for (int i = 0; i < count; i++)
        {
            rooms.Add(CreateRoom(types[i]));
        }

        int bottomRow = cells.Max(c => c.Row);
        for (int i = 0; i < count; i++)
        {
            for (int j = i + 1; j < count; j++)
            {
                if (cells[i].Row == cells[j].Row && Math.Abs(cells[i].Col - cells[j].Col) == 1)
                {
                    bool iLeft = cells[i].Col < cells[j].Col;
                    Link(iLeft ? rooms[i] : rooms[j], GateSide.East, iLeft ? rooms[j] : rooms[i], GateKind.RoomDoor, true);
                }
            }
        }

        if (rowCount == 2)
        {
            List<(int Lower, int Upper)> pairs = [];
            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < count; j++)
                {
                    if (cells[i].Row == bottomRow && cells[j].Row == 0 && cells[i].Col == cells[j].Col)
                    {
                        pairs.Add((i, j));
                    }
                }
            }

            random.Shuffle(pairs);
            for (int k = 0; k < pairs.Count; k++)
            {
                if (k == 0 || random.Chance(0.5f))
                {
                    Link(rooms[pairs[k].Lower], GateSide.North, rooms[pairs[k].Upper], GateKind.RoomDoor, true);
                }
            }
        }

        List<int> frontRow = Enumerable.Range(0, count).Where(i => cells[i].Row == bottomRow).ToList();
        int entry = random.Pick(frontRow);
        ZoneInfo street = city.Zones[building.Street];
        float entryX = PickAlong(rooms[entry], GateSide.South, null, 80, rooms[entry].Width - 80);
        (GateInfo front, _) = city.Connect(street, GateSide.North, building.DoorX, rooms[entry], entryX, GateKind.FrontDoor, building.DoorWidth / 2f, true, building.Id);
        building.FrontGate = front.Id;
        if (building.Street > 0 && random.Chance(0.55f))
        {
            List<int> backRow = Enumerable.Range(0, count).Where(i => cells[i].Row == 0 && (rowCount == 2 || i != entry)).ToList();
            float? streetX = backRow.Count > 0 ? city.ReserveBackDoor(building, building.Street - 1, random) : null;
            if (streetX != null)
            {
                ZoneInfo room = rooms[random.Pick(backRow)];
                float roomX = PickAlong(room, GateSide.North, null, 80, room.Width - 80);
                city.Connect(room, GateSide.North, roomX, city.Zones[building.Street - 1], streetX.Value, GateKind.BackDoor, 18, true, building.Id);
            }
        }

        for (int i = 0; i < count; i++)
        {
            (int col, int row) = cells[i];
            WindowPlanner.Plan(
                rooms[i],
                building.Type,
                building.Ruin,
                !cells.Any(c => c.Col == col && c.Row == row - 1),
                !cells.Any(c => c.Col == col && c.Row == row + 1),
                !cells.Any(c => c.Col == col - 1 && c.Row == row),
                !cells.Any(c => c.Col == col + 1 && c.Row == row),
                random);
        }

        building.Rooms.Add(rooms[entry].Id);
        building.Rooms.AddRange(rooms.Where((_, i) => i != entry).Select(r => r.Id));
        foreach (ZoneInfo room in rooms)
        {
            Furnish(room);
        }

        EnsureContainers();
        foreach (ZoneInfo room in rooms)
        {
            ClearArrivals(room);
        }
    }

    private ZoneInfo CreateRoom(RoomType type)
    {
        float width = MathF.Round(RoomWidth(type) + random.Range(0, 120));
        float depth = random.Int(126, 167);
        return city.AddZone(ZoneKind.Room, width, ZoneInfo.FloorTop + depth + 14, new Rect2(14, ZoneInfo.FloorTop + 6, width - 28, depth - 10), type, building.Id, seed: random.Int(1, 1000000), name: building.Name);
    }

    private void Link(ZoneInfo first, GateSide side, ZoneInfo second, GateKind kind, bool doored)
    {
        float position;
        if (side.IsHorizontalEdge)
        {
            float limit = Math.Min(first.Width, second.Width) - 80;
            position = PickAlong(first, side, (second, side.Opposite), 80, limit);
        }
        else
        {
            float depth = Math.Min(first.Height, second.Height) - ZoneInfo.FloorTop - 14;
            position = PickAlong(first, side, (second, side.Opposite), ZoneInfo.FloorTop + 36, ZoneInfo.FloorTop + depth - 44);
        }

        city.Connect(first, side, position, second, position, kind, 18, doored, building.Id);
    }

    private float PickAlong(ZoneInfo zone, GateSide side, (ZoneInfo Other, GateSide Side)? pair, float low, float high)
    {
        float last = low;
        for (int attempt = 0; attempt < 24; attempt++)
        {
            float candidate = MathF.Round(random.Range(low, Math.Max(low + 1, high)));
            last = candidate;
            bool free = zone.Gates.Where(g => g.Side == side).All(g => Math.Abs(g.Position - candidate) > 90);
            if (free && pair != null)
            {
                free = pair.Value.Other.Gates.Where(g => g.Side == pair.Value.Side).All(g => Math.Abs(g.Position - candidate) > 90);
            }

            if (free)
            {
                return candidate;
            }
        }

        return last;
    }

    private float RoomWidth(RoomType type)
        => type switch
        {
            RoomType.Bathroom => 210,
            RoomType.Hall => 270,
            RoomType.Cell => 290,
            RoomType.Sanctuary => 400,
            RoomType.Classroom => 360,
            RoomType.Shop => 360,
            RoomType.Garage => 380,
            RoomType.Storage => 300,
            RoomType.Bar => 360,
            _ => 300,
        };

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

    private void Furnish(ZoneInfo room)
    {
        List<Rect2> reserved = Reserved(room);
        List<Rect2> used = [.. reserved];
        float roomWidth = room.Width;
        PropDef[] all = PropCatalog.All.Where(p => p.Rooms.Contains(room.RoomType) && !p.Id.StartsWith("manor_", StringComparison.Ordinal)).ToArray();
        PropDef[] optionalBack = all.Where(p => p.Placement == PropPlacement.Back).ToArray();
        PropDef[] optionalFloor = all.Where(p => p.Placement is PropPlacement.Floor).ToArray();
        List<PropDef> backQueue = [];
        List<PropDef> floorQueue = [];
        List<PropDef> wallQueue = [];
        foreach ((string id, int count) in required[room.RoomType])
        {
            PropDef def = PropCatalog.Get(id);
            for (int i = 0; i < count; i++)
            {
                (def.Placement switch { PropPlacement.Back => backQueue, PropPlacement.Wall => wallQueue, _ => floorQueue }).Add(def);
            }
        }

        PropDef[] solidBack = optionalBack.Where(p => p.Blocks && p.Placement == PropPlacement.Back).ToArray();
        int extraBack = random.Int(1, 4);
        for (int i = 0; i < extraBack && solidBack.Length > 0; i++)
        {
            backQueue.Add(random.Pick(solidBack));
        }

        PropDef[] floorExtras = optionalFloor.Where(p => p.Blocks).ToArray();
        int extraFloor = random.Int(0, 3);
        for (int i = 0; i < extraFloor && floorExtras.Length > 0; i++)
        {
            floorQueue.Add(random.Pick(floorExtras));
        }

        random.Shuffle(backQueue);
        float cursor = 14 + random.Range(14, 34);
        float limit = roomWidth - 28;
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

                Rect2 rect = new(left, ZoneInfo.FloorTop, def.Width, def.FootDepth + 4);
                Rect2? hit = reserved.Where(r => r.Intersects(rect)).Cast<Rect2?>().FirstOrDefault();
                if (hit != null)
                {
                    cursor = hit.Value.End.X + 2;
                    continue;
                }

                PlaceBack(room, def, left + (def.Width / 2f), used);
                cursor = right + random.Range(4, 26);
                break;
            }
        }

        foreach (PropDef def in floorQueue)
        {
            PlaceFloor(room, def, used);
        }

        List<float> taken = room.Gates.Where(g => g.Side == GateSide.North).Select(g => g.Position).Concat(room.Windows.Where(w => w.Side == GateSide.North).Select(w => w.Position)).ToList();
        PropDef[] wallExtras = all.Where(p => p.Placement == PropPlacement.Wall && p.Container != ContainerKind.None).ToArray();
        if (wallExtras.Length > 0 && random.Chance(0.6f))
        {
            wallQueue.Add(random.Pick(wallExtras));
        }

        foreach (PropDef def in wallQueue)
        {
            PlaceWall(room, def, taken);
        }

        DecorateWalls(room, taken);
        if (random.Chance(0.6f))
        {
            PropDef[] flats = all.Where(p => p.Placement == PropPlacement.Flat).ToArray();
            if (flats.Length > 0)
            {
                PropDef flat = random.Pick(flats);
                float fx = random.Range((flat.Width / 2f) + 30, roomWidth - (flat.Width / 2f) - 30);
                AddProp(room, flat, fx, ZoneInfo.FloorTop + random.Range(66, 96), false);
            }
        }
    }

    private void PlaceBack(ZoneInfo room, PropDef def, float x, List<Rect2> used)
    {
        float footY = ZoneInfo.FloorTop + def.FootDepth;
        AddProp(room, def, x, footY, random.Chance(0.5f) && def.Id != "register");
        if (def.Blocks)
        {
            Rect2 rect = new(x - (def.Width * 0.46f), footY - def.FootDepth, def.Width * 0.92f, def.FootDepth);
            room.Blockers.Add(rect);
            used.Add(rect);
        }
    }

    private void PlaceFloor(ZoneInfo room, PropDef def, List<Rect2> used)
    {
        float depth = room.Floor.End.Y - ZoneInfo.FloorTop;
        for (int attempt = 0; attempt < 30; attempt++)
        {
            float x = random.Range(46 + (def.Width / 2f), room.Width - 46 - (def.Width / 2f));
            float footY = ZoneInfo.FloorTop + random.Range(46, depth - 14);
            Rect2 rect = new(x - (def.Width * 0.5f), footY - def.FootDepth, def.Width, def.FootDepth);
            Rect2 grown = rect.Grow(7);
            if (used.Any(u => u.Intersects(grown)))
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

    private void PlaceWall(ZoneInfo room, PropDef def, List<float> taken)
    {
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float x = random.Range(38 + (def.Width / 2f), room.Width - 38 - (def.Width / 2f));
            if (taken.Any(t => Math.Abs(t - x) < (def.Width / 2f) + 30))
            {
                continue;
            }

            taken.Add(x);
            AddProp(room, def, x, ZoneInfo.FloorTop, false);
            return;
        }
    }

    private void DecorateWalls(ZoneInfo room, List<float> taken)
    {
        string[] decor = ["picture", "wall_clock", "poster"];
        int count = random.Int(1, 4);
        for (int i = 0; i < count; i++)
        {
            string id = random.Pick(decor);
            PropDef def = PropCatalog.Get(id);
            for (int attempt = 0; attempt < 10; attempt++)
            {
                float x = random.Range(38 + (def.Width / 2f), room.Width - 38 - (def.Width / 2f));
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
        for (int guard = 0; guard < 20 && rooms.Sum(r => r.Containers.Count) < 4; guard++)
        {
            ZoneInfo room = random.Pick(rooms);
            List<Rect2> used = [.. room.Blockers, .. Reserved(room)];
            PlaceFloor(room, PropCatalog.Get("boxes"), used);
        }
    }
}
