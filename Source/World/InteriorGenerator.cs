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

    private InteriorLayout layout = null!;

    private int containerCount;

    public InteriorGenerator(BuildingInfo building)
    {
        this.building = building;
        random = SeededRandom.From(building.Seed, 5);
    }

    /// <summary>Creates the interior of a building.</summary>
    public static InteriorLayout Generate(BuildingInfo building)
        => new InteriorGenerator(building).Build();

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

    private InteriorLayout Build()
    {
        if (building.IsManor)
        {
            return ManorInteriorPlan.Build(building);
        }

        RoomType[][] programs = Programs(building.Type);
        RoomType[] program = random.Pick(programs);
        int wanted = Math.Clamp((int)MathF.Round(building.Width / 95f), 2, program.Length);
        List<RoomType> rooms = program.Take(Math.Max(2, wanted)).ToList();
        if (program.Length == 1)
        {
            rooms = [program[0]];
        }

        List<float> widths = rooms.Select(r => random.Range(RoomWidth(r) - 30, RoomWidth(r) + 70)).ToList();
        int total = (int)MathF.Round(widths.Sum());
        int minimum = 560;
        if (total < minimum)
        {
            float scale = minimum / (float)total;
            widths = widths.Select(w => w * scale).ToList();
            total = minimum;
        }

        int entryRoom = random.Int(0, rooms.Count);
        float entryX0 = widths.Take(entryRoom).Sum();
        float doorX = entryX0 + (widths[entryRoom] * random.Range(0.3f, 0.7f));
        layout = new InteriorLayout { Width = total, IsManor = false, DoorX = MathF.Round(doorX) };
        float x = 0;
        for (int i = 0; i < rooms.Count; i++)
        {
            float x1 = i == rooms.Count - 1 ? total : x + widths[i];
            layout.Rooms.Add(new RoomInfo { Type = rooms[i], X0 = MathF.Round(x), X1 = MathF.Round(x1), Seed = random.Int(1, 1000000) });
            if (i < rooms.Count - 1)
            {
                float gapStart = random.Range(12, 40);
                layout.Partitions.Add(new PartitionInfo { X = MathF.Round(x1), GapStart = gapStart, GapEnd = gapStart + random.Range(52, 70) });
            }

            x = x1;
        }

        foreach (PartitionInfo partition in layout.Partitions)
        {
            layout.AddBlocker(new Rect2(partition.X - 5, InteriorLayout.FloorTop, 10, partition.GapStart));
            layout.AddBlocker(new Rect2(partition.X - 5, InteriorLayout.FloorTop + partition.GapEnd, 10, InteriorLayout.FloorDepth - partition.GapEnd));
        }

        foreach (RoomInfo room in layout.Rooms)
        {
            Furnish(room);
        }

        EnsureContainers();
        return layout;
    }

    private float RoomWidth(RoomType type)
        => type switch
        {
            RoomType.Bathroom => 170,
            RoomType.Hall => 200,
            RoomType.Cell => 230,
            RoomType.Sanctuary => 330,
            RoomType.Classroom => 300,
            RoomType.Shop => 300,
            RoomType.Garage => 320,
            RoomType.Storage => 250,
            RoomType.Bar => 300,
            _ => 240,
        };

    private void Furnish(RoomInfo room)
    {
        List<Rect2> used = [];
        float doorLeft = layout.DoorX - 30;
        float doorRight = layout.DoorX + 30;
        bool hasDoor = layout.DoorX >= room.X0 && layout.DoorX < room.X1;
        PropDef[] all = PropCatalog.All.Where(p => p.Rooms.Contains(room.Type) && !p.Id.StartsWith("manor_", StringComparison.Ordinal)).ToArray();
        PropDef[] optionalBack = all.Where(p => p.Placement == PropPlacement.Back).ToArray();
        PropDef[] optionalFloor = all.Where(p => p.Placement is PropPlacement.Floor).ToArray();
        List<PropDef> backQueue = [];
        List<PropDef> floorQueue = [];
        List<PropDef> wallQueue = [];
        foreach ((string id, int count) in required[room.Type])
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
        float cursor = room.X0 + random.Range(14, 34);
        float limit = room.X1 - 14;
        foreach (PropDef def in backQueue)
        {
            for (int attempt = 0; attempt < 4; attempt++)
            {
                float left = cursor;
                float right = left + def.Width;
                if (right > limit)
                {
                    break;
                }

                if (hasDoor && right > doorLeft && left < doorRight)
                {
                    cursor = doorRight + 2;
                    continue;
                }

                PlaceBack(def, left + (def.Width / 2f), room, used);
                cursor = right + random.Range(4, 26);
                break;
            }
        }

        foreach (PropDef def in floorQueue)
        {
            PlaceFloor(def, room, used, hasDoor);
        }

        List<float> taken = [];
        if (hasDoor)
        {
            taken.Add(layout.DoorX);
        }

        PropDef[] wallExtras = all.Where(p => p.Placement == PropPlacement.Wall && p.Container != ContainerKind.None).ToArray();
        if (wallExtras.Length > 0 && random.Chance(0.6f))
        {
            wallQueue.Add(random.Pick(wallExtras));
        }

        foreach (PropDef def in wallQueue)
        {
            PlaceWall(def, room, taken);
        }

        DecorateWalls(room, taken);
        if (random.Chance(0.6f))
        {
            PropDef[] flats = all.Where(p => p.Placement == PropPlacement.Flat).ToArray();
            if (flats.Length > 0)
            {
                PropDef flat = random.Pick(flats);
                float fx = random.Range(room.X0 + (flat.Width / 2f) + 20, room.X1 - (flat.Width / 2f) - 20);
                AddProp(flat, fx, InteriorLayout.FloorTop + random.Range(66, 96), false);
            }
        }
    }

    private void PlaceBack(PropDef def, float x, RoomInfo room, List<Rect2> used)
    {
        float footY = InteriorLayout.FloorTop + def.FootDepth;
        AddProp(def, x, footY, random.Chance(0.5f) && def.Id != "register");
        if (def.Blocks)
        {
            Rect2 rect = new(x - (def.Width * 0.46f), footY - def.FootDepth, def.Width * 0.92f, def.FootDepth);
            layout.AddBlocker(rect);
            used.Add(rect);
        }
    }

    private void PlaceFloor(PropDef def, RoomInfo room, List<Rect2> used, bool hasDoor)
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            float x = random.Range(room.X0 + 30 + (def.Width / 2f), room.X1 - 30 - (def.Width / 2f));
            float footY = InteriorLayout.FloorTop + random.Range(46, InteriorLayout.FloorDepth - 18);
            Rect2 rect = new(x - (def.Width * 0.5f), footY - def.FootDepth, def.Width, def.FootDepth);
            Rect2 grown = rect.Grow(7);
            if (used.Any(u => u.Intersects(grown)))
            {
                continue;
            }

            if (layout.Partitions.Any(p => Math.Abs(p.X - x) < (def.Width / 2f) + 42))
            {
                continue;
            }

            if (hasDoor && Math.Abs(layout.DoorX - x) < (def.Width / 2f) + 28 && footY < InteriorLayout.FloorTop + 50)
            {
                continue;
            }

            AddProp(def, x, footY, random.Chance(0.5f));
            if (def.Blocks)
            {
                layout.AddBlocker(rect);
                used.Add(rect);
            }

            if (def.Id is "kitchen_table" or "round_table" or "booth" or "reading_table")
            {
                PropDef chair = PropCatalog.Get("chair");
                AddProp(chair, x - (def.Width / 2f) - 8, footY + 4, false);
                AddProp(chair, x + (def.Width / 2f) + 8, footY + 4, true);
            }

            return;
        }
    }

    private void PlaceWall(PropDef def, RoomInfo room, List<float> taken)
    {
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float x = random.Range(room.X0 + 24 + (def.Width / 2f), room.X1 - 24 - (def.Width / 2f));
            if (taken.Any(t => Math.Abs(t - x) < (def.Width / 2f) + 26))
            {
                continue;
            }

            taken.Add(x);
            AddProp(def, x, InteriorLayout.FloorTop, false);
            return;
        }
    }

    private void DecorateWalls(RoomInfo room, List<float> taken)
    {
        string[] decor = ["window", "window", "picture", "wall_clock", "poster"];
        int count = random.Int(2, 5);
        for (int i = 0; i < count; i++)
        {
            string id = random.Pick(decor);
            PropDef def = PropCatalog.Get(id);
            for (int attempt = 0; attempt < 10; attempt++)
            {
                float x = random.Range(room.X0 + 24 + (def.Width / 2f), room.X1 - 24 - (def.Width / 2f));
                if (taken.Any(t => Math.Abs(t - x) < (def.Width / 2f) + 30))
                {
                    continue;
                }

                taken.Add(x);
                AddProp(def, x, InteriorLayout.FloorTop, false);
                break;
            }
        }
    }

    private void AddProp(PropDef def, float x, float footY, bool flip)
    {
        int containerId = -1;
        int index = layout.Props.Count;
        if (def.Container != ContainerKind.None)
        {
            containerId = containerCount++;
            layout.Containers.Add(new ContainerInfo
            {
                Id = containerId,
                PropIndex = index,
                Kind = def.Container,
                Name = def.Name,
                UsePoint = new Vector2(x, Math.Min(footY + 12, InteriorLayout.FloorTop + InteriorLayout.FloorDepth - 6)),
            });
        }

        layout.Props.Add(new PlacedProp { Def = def, Index = index, X = MathF.Round(x), FootY = MathF.Round(footY), Seed = random.Int(1, 1000000), Flip = flip, ContainerId = containerId });
    }

    private void EnsureContainers()
    {
        RoomInfo[] rooms = layout.Rooms.ToArray();
        while (layout.Containers.Count < 4)
        {
            RoomInfo room = random.Pick(rooms);
            PlaceFloor(PropCatalog.Get("boxes"), room, [], false);
            if (layout.Containers.Count > 12)
            {
                break;
            }
        }
    }
}
