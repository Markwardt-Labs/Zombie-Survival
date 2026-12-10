namespace Markwardt.ZombieSurvival;

/// <summary>The whole world: four street strips, the manor yard, the six deeper districts with their access zones and every room, linked by paired gates and built from a seed.</summary>
public sealed partial class CityMap
{
    public static readonly int StreetCount = 4;

    public static readonly int StreetWidth = 6000;

    public static readonly int Margin = 100;

    /// <summary>The width of an alley between two buildings, the width of its painted opening.</summary>
    public static readonly int AlleyWidth = 72;

    public static readonly int BaseY = 210;

    public static readonly int FloorTop = 216;

    public static readonly int FloorBottom = 336;

    public static readonly int ZoneHeight = 360;

    public static readonly int LaneY = 286;

    public static readonly int ManorSpan = 700;

    public static readonly int YardWidth = 1000;

    public static readonly int YardHeight = 690;

    private static readonly string[] streetNames = ["Maple Street", "Harbor Road", "Elm Avenue", "Fifth Street", "Mill Lane", "Station Road", "Ash Street", "Canal Row"];

    private readonly Dictionary<int, (int[] Distance, int[] Via)> routes = [];

    private readonly Dictionary<int, NavGrid> grids = [];

    private readonly Dictionary<int, List<float>> alleyPlans = [];

    private StagedGround? staged;

    private IReadOnlyList<FeralPack>? packs;

    private CityMap(int seed)
        => Seed = seed;

    /// <summary>Gets the seed the city was built from.</summary>
    public int Seed { get; }

    /// <summary>Gets the live cars, fuel leaks and broken glass of the streets. They are planned while the city is as it was generated, since a handcart or heap standing in a street later would move them on whichever machine planned after it came.</summary>
    public StreetHazardPlan StreetHazards { get; private set; } = StreetHazardPlan.Empty;

    /// <summary>Gets what the street encounters clear away and move forward. It is worked out beside the city, which stays as generated.</summary>
    public StagedGround Staged => staged ??= StagedGround.Of(this);

    /// <summary>Gets the wild dog packs of the city, so what is placed after them can keep off their dens.</summary>
    public IReadOnlyList<FeralPack> Packs => packs ??= FeralPlanner.Plan(this);

    public List<ZoneInfo> Zones { get; } = [];

    /// <summary>The first door id given to a doorway.</summary>
    public static readonly int DoorwayBase = 100000;

    public List<GateInfo> Gates { get; } = [];

    /// <summary>Gets the doorways that have doors, by door id. Their ids start above every gate id.</summary>
    public Dictionary<int, (ZoneInfo Zone, Doorway Doorway)> DoorwaysById { get; } = [];

    /// <summary>Gets all ordinary buildings, then the manor.</summary>
    public List<BuildingInfo> Buildings { get; } = [];

    public ManorGrounds Manor { get; private set; } = null!;

    /// <summary>Gets the building that holds each placed special source.</summary>
    public Dictionary<SourceKind, int> Sources { get; private set; } = [];

    /// <summary>Gets the districts that are built, in order from the suburbs.</summary>
    public List<DistrictInfo> Districts { get; } = [];

    /// <summary>Returns the district a zone belongs to.</summary>
    public District DistrictOf(int zone)
        => Zones[zone].District;

    /// <summary>Returns the info of a built district, or null.</summary>
    public DistrictInfo? Info(District district)
        => Districts.FirstOrDefault(d => d.District == district);

    /// <summary>Returns where a building is on the city-wide plane used for distances and the compass.</summary>
    public Vector2 BuildingPoint(int building)
    {
        BuildingInfo info = Buildings[building];
        return CampaignState.Plane(info.IsManor ? Manor.StreetZone : info.Street, info.IsManor ? StreetWidth - 200f : info.CenterX);
    }

    /// <summary>Returns where a zone is on the city-wide plane; a street uses the given x, rooms the x of their building and the yard the manor end.</summary>
    public Vector2 ZonePoint(int zone, float x)
    {
        ZoneInfo info = Zones[zone];
        return info.Kind switch
        {
            ZoneKind.Street => CampaignState.Plane(info.Id, x),
            ZoneKind.Tunnel => CampaignState.AccessPlane(info.District, x),
            ZoneKind.Yard => CampaignState.Plane(Manor.StreetZone, StreetWidth - 200f),
            _ => BuildingPoint(info.BuildingId),
        };
    }

    /// <summary>Gets the street zone new players begin in.</summary>
    public int StartZone => StreetCount - 1;

    /// <summary>Gets where new players begin.</summary>
    public Vector2 Start => new(Margin + 60, LaneY + 6);

    /// <summary>Builds a city from a seed.</summary>
    public static CityMap Generate(int seed, LoadProgress? progress = null)
    {
        CityMap map = new(seed);
        map.Build(progress);
        map.StreetHazards = StreetHazardPlanner.Plan(map);
        return map;
    }

    /// <summary>Returns the street props of a zone that are not drawn: paint another covers, and clutter an encounter stands on.</summary>
    public HashSet<int> HiddenProps(ZoneInfo zone)
    {
        HashSet<int> hidden = StreetPropCatalog.Overpainted(zone.StreetProps);
        hidden.UnionWith(Staged.Cleared(zone.Id));
        return hidden;
    }

    /// <summary>Takes away the ground of the clutter that is not drawn, once, so nothing unseen stops anyone. Every machine does it on the city it just built.</summary>
    public void ClearStagedBlockers()
    {
        foreach (ZoneInfo zone in Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            foreach (int index in Staged.Cleared(zone.Id))
            {
                StreetProp prop = zone.StreetProps[index];
                StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                if (ColliderRule.MustBlock(def))
                {
                    zone.Blockers.Remove(Colliders.Of(def, prop.Position));
                }
            }

            ResetNavigation(zone.Id);
        }
    }

    /// <summary>Adds a zone and returns it.</summary>
    public ZoneInfo AddZone(ZoneKind kind, float width, float height, Rect2 floor, RoomType roomType = RoomType.Hall, int buildingId = -1, int streetIndex = -1, int seed = 0, string name = "")
    {
        ZoneInfo zone = new() { Id = Zones.Count, Kind = kind, Width = width, Height = height, Floor = floor, RoomType = roomType, BuildingId = buildingId, StreetIndex = streetIndex, Seed = seed, Name = name };
        Zones.Add(zone);
        return zone;
    }

    /// <summary>Joins two zones with a pair of gates on opposite sides; a doored pair shares one door.</summary>
    public (GateInfo A, GateInfo B) Connect(ZoneInfo first, GateSide side, float firstPosition, ZoneInfo second, float secondPosition, GateKind kind, float halfWidth, bool doored, int buildingId = -1)
    {
        GateInfo a = new() { Id = Gates.Count, ZoneId = first.Id, Side = side, Position = firstPosition, Kind = kind, HalfWidth = halfWidth, BuildingId = buildingId };
        Gates.Add(a);
        GateInfo b = new() { Id = Gates.Count, ZoneId = second.Id, Side = side.Opposite, Position = secondPosition, Kind = kind, HalfWidth = halfWidth, BuildingId = buildingId };
        Gates.Add(b);
        a.Target = b.Id;
        b.Target = a.Id;
        if (doored)
        {
            a.DoorId = a.Id;
            b.DoorId = a.Id;
        }

        first.Gates.Add(a);
        second.Gates.Add(b);
        return (a, b);
    }

    /// <summary>Joins a room to the room above it with a staircase in the back wall of each. Both ends share one stairwell door, keyed by the id of the lower gate.</summary>
    public (GateInfo Up, GateInfo Down) ConnectStairs(ZoneInfo lower, float lowerPosition, ZoneInfo upper, float upperPosition, int buildingId)
    {
        GateInfo up = new() { Id = Gates.Count, ZoneId = lower.Id, Side = GateSide.North, Position = lowerPosition, Kind = GateKind.StairsUp, HalfWidth = 26, BuildingId = buildingId };
        Gates.Add(up);
        GateInfo down = new() { Id = Gates.Count, ZoneId = upper.Id, Side = GateSide.North, Position = upperPosition, Kind = GateKind.StairsDown, HalfWidth = 26, BuildingId = buildingId };
        Gates.Add(down);
        up.Target = down.Id;
        down.Target = up.Id;
        up.DoorId = up.Id;
        down.DoorId = up.Id;
        lower.Gates.Add(up);
        upper.Gates.Add(down);
        return (up, down);
    }

    /// <summary>Returns whether an id names a door, either between two zones or in a doorway.</summary>
    public bool HasDoor(int doorId)
        => DoorwaysById.ContainsKey(doorId) || (doorId >= 0 && doorId < Gates.Count && Gates[doorId].HasDoor);

    /// <summary>Returns the doorway of a door id, or null when the door is between zones.</summary>
    public (ZoneInfo Zone, Doorway Doorway)? DoorwayOf(int doorId)
        => DoorwaysById.TryGetValue(doorId, out (ZoneInfo Zone, Doorway Doorway) found) ? found : null;

    /// <summary>Returns the gate on the other side of a gate.</summary>
    public GateInfo Other(GateInfo gate)
        => Gates[gate.Target];

    /// <summary>Returns the number of gates to pass to get from one zone to another, or minus one when there is no way.</summary>
    public int Distance(int from, int to)
        => Route(to).Distance[from];

    /// <summary>Forgets the walkability grid of a zone, for when its furniture has moved.</summary>
    public void ResetNavigation(int zoneId)
        => grids.Remove(zoneId);

    /// <summary>Returns the walkability grid of a zone, building it the first time.</summary>
    public NavGrid Navigation(int zoneId)
    {
        if (!grids.TryGetValue(zoneId, out NavGrid? grid))
        {
            grid = new NavGrid(Zones[zoneId]);
            grids[zoneId] = grid;
        }

        return grid;
    }

    /// <summary>Returns the gate to take in a zone to get closer to another zone, or null when already there or unreachable.</summary>
    public GateInfo? NextGate(int from, int to)
    {
        int via = Route(to).Via[from];
        return via < 0 ? null : Gates[via];
    }

    /// <summary>Returns the street zone a zone belongs to or leads out to; manor rooms and the yard count as street 0.</summary>
    public int OuterStreet(int zone)
    {
        ZoneInfo info = Zones[zone];
        if (info.IsStreetLike)
        {
            return info.Id;
        }

        if (info.Kind == ZoneKind.Yard)
        {
            return Manor.StreetZone;
        }

        return Buildings[info.BuildingId].IsManor ? Manor.StreetZone : Buildings[info.BuildingId].Street;
    }

    /// <summary>Finds a walkable point on a street at a distance from a position, for spawning.</summary>
    public Vector2? FindStreetPoint(SeededRandom random, int street, Vector2 around, float minDistance, float maxDistance)
    {
        ZoneInfo zone = Zones[street];
        for (int attempt = 0; attempt < 40; attempt++)
        {
            float side = random.Chance(0.5f) ? 1f : -1f;
            float x = Math.Clamp(around.X + (side * random.Range(minDistance, maxDistance)), zone.Floor.Position.X + 10, zone.Floor.End.X - 10);
            Vector2 point = new(x, random.Range(zone.Floor.Position.Y + 14, zone.Floor.End.Y - 10));
            if (zone.CanStand(point))
            {
                return point;
            }
        }

        return null;
    }

    /// <summary>Finds a spot along a street's bottom edge for a building's back door, or null when none is free.</summary>
    public float? ReserveBackDoor(BuildingInfo building, int streetAbove, SeededRandom random)
    {
        ZoneInfo zone = Zones[streetAbove];
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float x = Math.Clamp(building.CenterX + random.Range(-building.Width / 3f, building.Width / 3f), 260, zone.Width - 260);
            if (zone.Gates.Where(g => g.Side == GateSide.South).All(g => Math.Abs(g.Position - x) > 150))
            {
                return MathF.Round(x);
            }
        }

        return null;
    }

    private (int[] Distance, int[] Via) Route(int target)
    {
        if (routes.TryGetValue(target, out (int[] Distance, int[] Via) known))
        {
            return known;
        }

        int[] distance = new int[Zones.Count];
        int[] via = new int[Zones.Count];
        Array.Fill(distance, -1);
        Array.Fill(via, -1);
        distance[target] = 0;
        Queue<int> queue = new();
        queue.Enqueue(target);
        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            foreach (GateInfo gate in Zones[current].Gates)
            {
                GateInfo back = Gates[gate.Target];
                if (distance[back.ZoneId] >= 0)
                {
                    continue;
                }

                distance[back.ZoneId] = distance[current] + 1;
                via[back.ZoneId] = back.Id;
                queue.Enqueue(back.ZoneId);
            }
        }

        routes[target] = (distance, via);
        return (distance, via);
    }

    private void Build(LoadProgress? progress)
    {
        ArtLibrary.PrepareManorExterior(Seed);
        SeededRandom random = SeededRandom.From(Seed, 1);
        List<string> names = streetNames.ToList();
        random.Shuffle(names);
        for (int street = 0; street < StreetCount; street++)
        {
            AddZone(ZoneKind.Street, StreetWidth, ZoneHeight, new Rect2(40, FloorTop, StreetWidth - 80, FloorBottom - FloorTop), streetIndex: street, seed: SeededRandom.From(Seed, 2, street).Int(1, int.MaxValue), name: names[street]);
        }

        for (int lower = 1; lower < StreetCount; lower++)
        {
            List<float> positions = PlanAlleys(random, lower);
            alleyPlans[lower] = positions;
            foreach (float x in positions)
            {
                Connect(Zones[lower], GateSide.North, x, Zones[lower - 1], x, GateKind.Alley, 34, false);
            }
        }

        using StartupTrace.Scope scope = StartupTrace.Begin("CityMap.Build");
        using (StartupTrace.Begin("BuildDistrictZones"))
        {
            BuildDistrictZones();
        }

        int[] counts = new int[Enum.GetValues<BuildingType>().Length];
        progress?.Report(0.03f);
        using (StartupTrace.Begin("FillStreets"))
        {
            for (int street = 0; street < StreetCount; street++)
            {
                FillStreet(random, counts, street);
                progress?.Report(0.03f + (0.37f * (street + 1) / StreetCount));
            }
        }

        BuildManor();
        progress?.Report(0.45f);
        using (StartupTrace.Begin("FillDistrictStreets"))
        {
            FillDistrictStreets();
        }

        progress?.Report(0.7f);
        using (StartupTrace.Begin("ConnectDistricts"))
        {
            ConnectDistricts();
            AssignDistricts();
        }

        foreach (BuildingInfo building in Buildings.Where(b => !b.IsManor))
        {
            Zones[building.Street].Frontage.Add((building.CenterX - (building.WallWidth / 2f), building.CenterX + (building.WallWidth / 2f), building.Type));
        }

        Sources = SourcePlanner.Plan(Buildings, Seed, DistrictOf);
        using (StartupTrace.Begin("PlaceProps+AddVariety"))
        {
            for (int street = 0; street < StreetCount; street++)
            {
                PlaceProps(SeededRandom.From(Seed, 3, street), Zones[street]);
                AddVariety(Zones[street]);
            }
        }

        progress?.Report(0.78f);
        using (StartupTrace.Begin("PlaceDistrictProps"))
        {
            PlaceDistrictProps();
        }

        using (StartupTrace.Begin("PlaceYardScenery"))
        {
            PlaceYardScenery();
        }

        progress?.Report(0.85f);
        using (StartupTrace.Begin("StreetContainers.Plan"))
        {
            StreetContainers.Plan(this);
        }

        using (StartupTrace.Begin("StreetCoverage"))
        {
            ApplyCoverage();
        }

        using (StartupTrace.Begin("Underground"))
        {
            ApplyUnderground();
        }

        AddBackLadders();

        NumberDoorways();
    }

    private void NumberDoorways()
    {
        int next = DoorwayBase;
        foreach (ZoneInfo zone in Zones)
        {
            foreach (Doorway doorway in zone.Doorways)
            {
                doorway.DoorId = next++;
                DoorwaysById[doorway.DoorId] = (zone, doorway);
            }
        }
    }

    private static List<float> PlanAlleys(SeededRandom random, int lower)
    {
        _ = lower;
        // Streets run sideways; only a couple of alleys lead to the next one, one in each half.
        float half = StreetWidth / 2f;
        return [MathF.Round(random.Range(900, half - 500)), MathF.Round(random.Range(half + 500, StreetWidth - 900))];
    }

    private void FillStreet(SeededRandom random, int[] counts, int street, DistrictProfile? profile = null)
    {
        float width = Zones[street].Width;
        List<(float X0, float X1)> reserved = [];
        if (alleyPlans.TryGetValue(street, out List<float>? alleys))
        {
            reserved.AddRange(alleys.Select(x => (x - (AlleyWidth / 2f), x + (AlleyWidth / 2f))));
        }

        if (street == 0)
        {
            reserved.Add((width - Margin - ManorSpan, width - Margin));
        }

        reserved.Sort();
        float cursor = Margin;
        foreach ((float x0, float x1) in reserved)
        {
            if (x0 - cursor > 120)
            {
                FillGroup(random, counts, street, cursor, x0 - cursor, profile);
            }

            cursor = Math.Max(cursor, x1);
        }

        if (width - Margin - cursor > 120)
        {
            FillGroup(random, counts, street, cursor, width - Margin - cursor, profile);
        }
    }

    private void FillGroup(SeededRandom random, int[] counts, int street, float startX, float groupWidth, DistrictProfile? profile = null)
    {
        int smallest = Enum.GetValues<BuildingType>().Where(t => t != BuildingType.Manor && (profile == null ? !BuildingTypes.IsLandmark(t) : profile.Weights.ContainsKey(t))).Min(t => BuildingSizes.WallRange(t).X);
        List<BuildingType> kinds = [];
        List<int> widths = [];
        int remaining = (int)MathF.Floor(groupWidth);
        while (remaining >= smallest)
        {
            List<BuildingType> options = Enum.GetValues<BuildingType>().Where(t => t != BuildingType.Manor && (profile == null ? !BuildingTypes.IsLandmark(t) : profile.Weights.ContainsKey(t)) && BuildingSizes.WallRange(t).X <= remaining).ToList();
            List<BuildingType> exact = options.Where(t => BuildingSizes.WallRange(t).Y >= remaining).ToList();
            bool last = exact.Count > 0;
            if (!last)
            {
                options = options.Where(t => BuildingSizes.WallRange(t).X <= remaining - smallest).ToList();
                if (options.Count == 0)
                {
                    break;
                }
            }
            else
            {
                options = exact;
            }

            List<float> weights = options.Select(t => (profile?.WeightOf(t, Buildings.Where(b => b.Street == street).Select(b => b.Type).Concat(kinds)) ?? KindWeight(t)) / (1f + (counts[(int)t] * KindRepeatPenalty(t))) * NeighbourFactor(kinds, t)).ToList();
            BuildingType type = options[random.Weighted(weights)];
            Vector2I range = BuildingSizes.WallRange(type);
            int wall = last ? remaining : random.Int(range.X, Math.Min(range.Y, remaining - smallest) + 1);
            kinds.Add(type);
            widths.Add(wall);
            counts[(int)type]++;
            remaining -= wall;
        }

        // Buildings stand wall to wall; a sliver too small for a building is given to the neighbours.
        for (int i = 0; remaining > 0 && widths.Count > 0; i = (i + 1) % widths.Count)
        {
            widths[i]++;
            remaining--;
        }

        for (int i = 0; i < widths.Count; i++)
        {
            widths[i] += 2 * BuildingSizes.Inset(kinds[i]);
        }

        // The buildings of the group are all created first so their facades paint on worker threads side by side; the interiors are then made one after the other in the same order as before, each as soon as its facade is done.
        float x = startX;
        List<BuildingInfo> placed = [];
        for (int i = 0; i < widths.Count; i++)
        {
            int id = Buildings.Count;
            int seed = SeededRandom.From(Seed, 77, id).Int(1, int.MaxValue);
            SeededRandom local = SeededRandom.From(Seed, 78, id);
            int ruin = local.Weighted([0.25f, 0.35f, 0.3f, 0.1f]);
            Infestation infestation = (Infestation)local.Weighted([0.38f, 0.27f, 0.2f, 0.15f]);
            BuildingInfo building = new()
            {
                Id = id,
                Type = kinds[i],
                Seed = seed,
                Width = widths[i],
                Ruin = ruin,
                CenterX = x - BuildingSizes.Inset(kinds[i]) + (widths[i] / 2),
                Infestation = infestation,
                Street = street,
                CustomName = profile?.NameFor(kinds[i], Buildings.Count(b => b.Street == street && b.Type == kinds[i]), (Seed & 255) + street),
                District = street < StreetCount ? (street >= StreetCount / 2 ? District.Suburbs : District.Midtown) : Zones[street].District,
                NameRotation = (Seed & 255) + street,
                NameSlot = Buildings.Count(b => b.Street == street && b.Type == kinds[i]),
            };
            Buildings.Add(building);
            ArtLibrary.PrepareFacade(building);
            placed.Add(building);
            x += widths[i] - (2 * BuildingSizes.Inset(kinds[i]));
        }

        foreach (BuildingInfo building in placed)
        {
            FacadeInfo facade;
            using (StartupTrace.Begin("Facade (wait)"))
            {
                facade = ArtLibrary.Facade(building);
            }

            building.DoorX = building.CenterX - (building.Width / 2) + facade.DoorCenterX;
            building.DoorWidth = facade.DoorWidth;
            building.Name = facade.Name;
            building.Height = facade.Height;
            using (StartupTrace.Begin("InteriorGenerator"))
            {
                InteriorGenerator.Generate(this, building, facade);
            }
        }
    }

    private void BuildManor()
    {
        ManorArt art;
        using (StartupTrace.Begin("ManorExterior"))
        {
            art = ArtLibrary.ManorExterior(Seed);
        }

        float houseX = YardWidth / 2f;
        float houseBase = 290;
        float fenceY = 652;
        ZoneInfo yard = AddZone(ZoneKind.Yard, YardWidth, YardHeight, new Rect2(36, houseBase + 20, YardWidth - 72, fenceY - 12 - (houseBase + 20)), name: "The Manor Grounds", seed: SeededRandom.From(Seed, 98).Int(1, int.MaxValue));
        float spanX1 = StreetWidth - Margin;
        float spanX0 = spanX1 - ManorSpan;
        float streetGateX = MathF.Round((spanX0 + spanX1) / 2f);
        (GateInfo streetGate, GateInfo yardGate) = Connect(Zones[0], GateSide.North, streetGateX, yard, houseX, GateKind.ManorGate, 44, false);
        BuildingInfo house = new()
        {
            Id = Buildings.Count,
            Type = BuildingType.Manor,
            Seed = SeededRandom.From(Seed, 99).Int(1, int.MaxValue),
            Width = 520,
            Ruin = 0,
            CenterX = houseX,
            Infestation = Infestation.Empty,
            Street = 0,
            DoorX = houseX - (art.HouseSize.X / 2f) + art.HouseDoorCenterX,
            DoorWidth = art.HouseDoorWidth,
            Name = "The Manor",
            Height = art.HouseSize.Y,
        };
        Buildings.Add(house);
        yard.Name = "The Manor Grounds";
        ManorInteriorPlan.Build(this, house, yard, out GateInfo houseGate);
        Manor = new ManorGrounds
        {
            BuildingId = house.Id,
            YardZone = yard.Id,
            StreetZone = 0,
            SpanX0 = spanX0,
            SpanX1 = spanX1,
            StreetGateX = streetGateX,
            HouseX = houseX,
            HouseBaseY = houseBase,
            YardGateX = houseX,
            FenceY = fenceY,
            StreetGate = streetGate.Id,
            YardGate = yardGate.Id,
            HouseGate = houseGate.Id,
        };
    }

    private void PlaceYardScenery()
    {
        ZoneInfo yard = Zones[Manor.YardZone];
        float gx = Manor.YardGateX;
        float baseY = Manor.HouseBaseY;
        void Add(string kind, float x, float y, bool flip = false, int variant = 0)
        {
            Manor.Scenery.Add(new YardDecor { Kind = kind, Foot = new Vector2(x, y), Flip = flip, Variant = variant });
            if (YardScenery.Blocker(kind, variant, new Vector2(x, y)) is { } block)
            {
                yard.Blockers.Add(block);
            }
        }

        foreach (Vector2 lamp in YardScenery.StreetLamps(Manor.StreetGateX))
        {
            Zones[Manor.StreetZone].Blockers.Add(YardScenery.Blocker("lamp", 0, lamp)!.Value);
        }

        Add("path", gx, baseY + 4);
        Add("fountain", gx, baseY + 190);
        Add("statue", gx - 130, baseY + 160);
        Add("statue", gx + 130, baseY + 160, true);
        Vector2[] trees = [new(70, baseY + 110), new(YardWidth - 70, baseY + 100), new(80, Manor.FenceY - 50), new(YardWidth - 90, Manor.FenceY - 46)];
        for (int i = 0; i < trees.Length; i++)
        {
            Add("tree", trees[i].X, trees[i].Y, false, i);
        }

        foreach (float side in new[] { -1f, 1f })
        {
            Add("lamp", gx + (side * 62), Manor.FenceY - 36);
            Add("lamp", gx + (side * 62), baseY + 150);
            for (int i = 1; i <= 4; i++)
            {
                Add("hedge", Manor.HouseX + (side * (260 - 20 - ((i - 1) * 50))), baseY + 34);
            }
        }
    }

    private List<float> KeepClear(ZoneInfo street)
    {
        List<float> keepClear = street.Gates.Select(g => g.Position).ToList();
        keepClear.AddRange(Buildings.Where(b => b.Street == street.Id && !b.IsManor).Select(b => b.DoorX));
        keepClear.AddRange(rubble.Where(r => r.Zone == street.Id).SelectMany(r => new[] { r.X - 50f, r.X, r.X + 50f }));
        return keepClear;
    }

    /// <summary>Runs the variety pass of a street (look-alike swaps and district set pieces) from its own seeded random, after all of its other props.</summary>
    private void AddVariety(ZoneInfo street)
    {
        float limit = street.Id == 0 ? Manor.SpanX0 - 40 : street.Width;
        StreetVariety.Apply(street, SeededRandom.From(Seed, 14, street.Id), KeepClear(street), limit);
        StreetSetPieces.Apply(street, SeededRandom.From(Seed, 6100, street.Id), KeepClear(street), limit);
        StreetSetPieces.ApplyMore(street, SeededRandom.From(Seed, 6200, street.Id), KeepClear(street), limit);
        StreetSetPieces.Guarantee(street, SeededRandom.From(Seed, 6300, street.Id), KeepClear(street), limit);
        StreetSetPieces.ApplySixth(street, SeededRandom.From(Seed, 6400, street.Id), KeepClear(street), limit);
        StreetSetPieces.ApplySeventh(street, SeededRandom.From(Seed, 6500, street.Id), KeepClear(street), limit);
        StreetSetPieces.ApplyEighth(street, SeededRandom.From(Seed, 6600, street.Id), KeepClear(street), limit);
        StreetSetPieces.ApplyNinth(street, SeededRandom.From(Seed, 6700, street.Id), KeepClear(street), limit);
        StreetSetPieces.GuaranteeLoopCarriers(street, SeededRandom.From(Seed, 6800, street.Id), KeepClear(street), limit);
        StreetSetPieces.ApplyEleventh(street, SeededRandom.From(Seed, 6900, street.Id), KeepClear(street), limit);
        StreetSetPieces.ApplyLairs(street, SeededRandom.From(Seed, 7000, street.Id), KeepClear(street), limit);
    }

    private void PlaceProps(SeededRandom random, ZoneInfo street)
    {
        List<float> keepClear = KeepClear(street);
        float limit = street.Id == 0 ? Manor.SpanX0 - 40 : street.Width;
        StreetPropPlacer.Fill(random, street, keepClear, limit, DistrictStyles.Of(street.District));
        StreetEnds.Place(street, SeededRandom.From(Seed, 12, street.Id));
        foreach (bool left in new[] { true, false })
        {
            if (StreetEnds.Building(this, street, left) is { } end)
            {
                ArtLibrary.PrepareStreetEndBuilding(end.Spec);
            }
        }
    }

    private static float KindWeight(BuildingType type)
        => type switch
        {
            BuildingType.House => 3,
            BuildingType.Cottage => 2,
            BuildingType.Apartments => 7,
            BuildingType.Tenement => 7,
            BuildingType.Brownstone => 5,
            BuildingType.Highrise => 4.5f,
            BuildingType.Theater => 1.6f,
            BuildingType.Hardware => 3,
            BuildingType.CornerShop => 5,
            BuildingType.Supermarket => 2,
            BuildingType.Diner => 4,
            BuildingType.Bar => 3,
            BuildingType.Office => 5,
            BuildingType.Clinic => 2.2f,
            BuildingType.Pharmacy => 2.2f,
            BuildingType.Warehouse => 3,
            BuildingType.Garage => 3,
            BuildingType.Church => 1.2f,
            BuildingType.School => 1.2f,
            BuildingType.Hotel => 1.6f,
            BuildingType.PoliceStation => 1.2f,
            BuildingType.Bank => 1.2f,
            BuildingType.Bakery => 3,
            BuildingType.Laundromat => 2,
            BuildingType.Library => 1.2f,
            _ => 0,
        };

    /// <summary>Makes a building unlikely to stand beside one of its own kind, so a block never reads as a row of copies.</summary>
    private static float NeighbourFactor(List<BuildingType> placed, BuildingType type)
        => placed.Count > 0 && placed[^1] == type ? 0.04f : placed.Count > 1 && placed[^2] == type ? 0.4f : 1f;

    private static float KindRepeatPenalty(BuildingType type)
        => type is BuildingType.Church or BuildingType.School or BuildingType.PoliceStation or BuildingType.Bank or BuildingType.Library or BuildingType.Hotel or BuildingType.Supermarket || BuildingTypes.IsLandmark(type) ? 1.6f : 0.25f;
}
