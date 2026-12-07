namespace Markwardt.ZombieSurvival;

/// <summary>The whole outdoor city: street rows, avenues, buildings, props and the manor estate, all built from a seed.</summary>
public sealed class CityMap
{
    public static readonly int Rows = 4;

    public static readonly int Columns = 8;

    public static readonly int BlockDepth = 210;

    public static readonly int StreetDepth = 104;

    public static readonly int AvenueWidth = 112;

    public static readonly int Margin = 60;

    public static readonly int Width = 8000;

    public static readonly int ManorWidth = 820;

    public static readonly int ManorDepth = 300;

    private readonly List<Rect2> walkable = [];

    private readonly List<Rect2> blockers = [];

    private readonly Dictionary<int, List<Rect2>> blockerBuckets = [];

    private readonly List<NavNode> nodes = [];

    private CityMap(int seed)
        => Seed = seed;

    /// <summary>Gets the seed the city was built from.</summary>
    public int Seed { get; }

    /// <summary>Gets all ordinary buildings and the manor.</summary>
    public List<BuildingInfo> Buildings { get; } = [];

    /// <summary>Gets the avenues.</summary>
    public List<Avenue> Avenues { get; } = [];

    /// <summary>Gets the placed outdoor props.</summary>
    public List<StreetProp> Props { get; } = [];

    /// <summary>Gets the manor estate.</summary>
    public ManorGrounds Manor { get; private set; } = null!;

    /// <summary>Gets the area the camera may show.</summary>
    public Rect2 Bounds { get; private set; }

    /// <summary>Gets the walkable rectangles.</summary>
    public IReadOnlyList<Rect2> Walkable => walkable;

    /// <summary>Gets the rectangles that block walking (props, fences).</summary>
    public IReadOnlyList<Rect2> Blockers => blockers;

    /// <summary>Gets where new players begin.</summary>
    public Vector2 Start { get; private set; }

    /// <summary>Gets the y of the top of the street row.</summary>
    public static float StreetTop(int row)
        => (row * (BlockDepth + StreetDepth)) + BlockDepth;

    /// <summary>Gets the y of the road centre of the street row.</summary>
    public static float StreetCenter(int row)
        => StreetTop(row) + (StreetDepth / 2f);

    /// <summary>Builds a city from a seed.</summary>
    public static CityMap Generate(int seed)
    {
        CityMap map = new(seed);
        map.Build();
        return map;
    }

    /// <summary>Returns whether a point can be stood on. Zombies are also stopped by an intact gate.</summary>
    public bool CanStand(Vector2 point, bool zombie = false, bool gateBroken = false)
    {
        bool inside = false;
        foreach (Rect2 rect in walkable)
        {
            if (rect.HasPoint(point))
            {
                inside = true;
                break;
            }
        }

        if (!inside)
        {
            return false;
        }

        if (blockerBuckets.TryGetValue((int)MathF.Floor(point.X / 200f), out List<Rect2>? bucket))
        {
            foreach (Rect2 rect in bucket)
            {
                if (rect.HasPoint(point))
                {
                    return false;
                }
            }
        }

        return !(zombie && !gateBroken && Manor.GateGap.HasPoint(point));
    }

    /// <summary>Returns whether a straight walk between two points is free.</summary>
    public bool LineClear(Vector2 from, Vector2 to, bool zombie = false, bool gateBroken = false)
    {
        float distance = from.DistanceTo(to);
        int steps = Math.Max(1, (int)(distance / 5f));
        for (int i = 1; i <= steps; i++)
        {
            if (!CanStand(from.Lerp(to, i / (float)steps), zombie, gateBroken))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Finds the points to walk through to get from one place to another through the streets.</summary>
    public List<Vector2> FindPath(Vector2 from, Vector2 to, bool zombie = false, bool gateBroken = false)
    {
        if (LineClear(from, to, zombie, gateBroken))
        {
            return [to];
        }

        int start = NearestNode(from, zombie, gateBroken);
        int goal = NearestNode(to, zombie, gateBroken);
        if (start < 0 || goal < 0)
        {
            return [to];
        }

        float[] cost = new float[nodes.Count];
        int[] previous = new int[nodes.Count];
        Array.Fill(cost, float.MaxValue);
        Array.Fill(previous, -1);
        cost[start] = 0;
        PriorityQueue<int, float> queue = new();
        queue.Enqueue(start, 0);
        while (queue.TryDequeue(out int current, out float _))
        {
            if (current == goal)
            {
                break;
            }

            foreach (int next in nodes[current].Links)
            {
                bool gateEdge = zombie && !gateBroken && nodes[next].GateSide != nodes[current].GateSide;
                if (gateEdge)
                {
                    continue;
                }

                float step = cost[current] + nodes[current].Position.DistanceTo(nodes[next].Position);
                if (step < cost[next])
                {
                    cost[next] = step;
                    previous[next] = current;
                    queue.Enqueue(next, step);
                }
            }
        }

        List<Vector2> path = [to];
        int walk = goal;
        while (walk >= 0)
        {
            path.Add(nodes[walk].Position);
            walk = previous[walk];
        }

        path.Reverse();
        return path;
    }

    /// <summary>Finds a walkable street point at a distance from a position, for spawning.</summary>
    public Vector2? FindStreetPoint(SeededRandom random, Vector2 around, float minDistance, float maxDistance, bool zombie = true)
    {
        for (int attempt = 0; attempt < 40; attempt++)
        {
            float angle = random.Range(0, Mathf.Tau);
            float distance = random.Range(minDistance, maxDistance);
            Vector2 point = around + new Vector2(MathF.Cos(angle) * distance * 1.8f, MathF.Sin(angle) * distance * 0.7f);
            if (CanStand(point, zombie))
            {
                return point;
            }
        }

        return null;
    }

    private int NearestNode(Vector2 point, bool zombie, bool gateBroken)
    {
        int best = -1;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < nodes.Count; i++)
        {
            float distance = nodes[i].Position.DistanceTo(point);
            if (distance < bestDistance && LineClear(point, nodes[i].Position, zombie, gateBroken))
            {
                best = i;
                bestDistance = distance;
            }
        }

        if (best >= 0)
        {
            return best;
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            float distance = nodes[i].Position.DistanceTo(point);
            if (distance < bestDistance)
            {
                best = i;
                bestDistance = distance;
            }
        }

        return best;
    }

    private void Build()
    {
        SeededRandom random = SeededRandom.From(Seed, 1);
        int[] counts = new int[Enum.GetValues<BuildingType>().Length];
        List<List<float>> rowAvenues = [];
        for (int row = 0; row < Rows; row++)
        {
            float baseY = StreetTop(row);
            bool manorRow = row == 0;
            int groupCount = manorRow ? Columns - 1 : Columns;
            int avenueCount = manorRow ? 0 : Columns - 1;
            float available = Width - (2 * Margin) - (avenueCount * AvenueWidth) - (manorRow ? ManorWidth : 0);
            List<float> weights = [];
            for (int c = 0; c < groupCount; c++)
            {
                weights.Add(random.Range(0.75f, 1.3f));
            }

            float sum = weights.Sum();
            float x = Margin;
            List<float> avenueXs = [];
            for (int c = 0; c < groupCount; c++)
            {
                float groupWidth = available * weights[c] / sum;
                FillGroup(random, counts, row, x, groupWidth, baseY);
                x += groupWidth;
                if (c < groupCount - 1 && !manorRow)
                {
                    Avenue avenue = new() { Row = row, X0 = x, X1 = x + AvenueWidth };
                    Avenues.Add(avenue);
                    avenueXs.Add(avenue.CenterX);
                    x += AvenueWidth;
                }
            }

            rowAvenues.Add(avenueXs);
        }

        BuildManor();
        BuildWalkable();
        PlaceProps(random);
        BuildNavigation();
        Start = new Vector2(Margin + 60, StreetCenter(Rows - 1) + 6);
        float top = Manor.HouseBaseY - 340;
        Bounds = new Rect2(0, top, Width, StreetTop(Rows - 1) + StreetDepth + 20 - top);
        foreach (BuildingInfo building in Buildings)
        {
            building.DoorX = building.CenterX;
        }
    }

    private void FillGroup(SeededRandom random, int[] counts, int row, float startX, float groupWidth, float baseY)
    {
        List<BuildingType> kinds = [];
        List<int> widths = [];
        float used = 0;
        for (int guard = 0; guard < 12; guard++)
        {
            float remaining = groupWidth - used - 12;
            List<BuildingType> options = Enum.GetValues<BuildingType>().Where(t => t != BuildingType.Manor && BuildingSizes.Range(t).X <= remaining).ToList();
            if (options.Count == 0)
            {
                break;
            }

            List<float> weights = options.Select(t => KindWeight(t) / (1f + (counts[(int)t] * KindRepeatPenalty(t)))).ToList();
            BuildingType type = options[random.Weighted(weights)];
            Vector2I range = BuildingSizes.Range(type);
            int width = random.Int(range.X, Math.Min(range.Y, (int)remaining) + 1);
            kinds.Add(type);
            widths.Add(width);
            counts[(int)type]++;
            used += width + 8;
        }

        float spare = Math.Max(0, groupWidth - widths.Sum() - 2f);
        float gap = spare / (widths.Count + 1);
        float x = startX + gap;
        for (int i = 0; i < widths.Count; i++)
        {
            int id = Buildings.Count;
            int seed = SeededRandom.From(Seed, 77, id).Int(1, int.MaxValue);
            SeededRandom local = SeededRandom.From(Seed, 78, id);
            int ruin = local.Weighted([0.25f, 0.35f, 0.3f, 0.1f]);
            Infestation infestation = (Infestation)local.Weighted([0.38f, 0.27f, 0.2f, 0.15f]);
            Buildings.Add(new BuildingInfo
            {
                Id = id,
                Type = kinds[i],
                Seed = seed,
                Width = widths[i],
                Ruin = ruin,
                CenterX = x + (widths[i] / 2f),
                BaseY = baseY,
                Infestation = infestation,
                Row = row,
            });
            x += widths[i] + gap;
        }
    }

    private void BuildManor()
    {
        float baseY = StreetTop(0);
        float x1 = Width - Margin;
        float x0 = x1 - ManorWidth;
        float houseX = (x0 + x1) / 2f;
        Manor = new ManorGrounds
        {
            BuildingId = Buildings.Count,
            X0 = x0,
            X1 = x1,
            GateLeft = houseX - 48,
            GateRight = houseX + 48,
            FenceY = baseY,
            HouseBaseY = baseY - ManorDepth,
            HouseX = houseX,
        };
        Buildings.Add(new BuildingInfo
        {
            Id = Manor.BuildingId,
            Type = BuildingType.Manor,
            Seed = SeededRandom.From(Seed, 99).Int(1, int.MaxValue),
            Width = 520,
            Ruin = 0,
            CenterX = houseX,
            BaseY = Manor.HouseBaseY,
            Infestation = Infestation.Empty,
            Row = 0,
            Height = 280,
        });
    }

    private void BuildWalkable()
    {
        for (int row = 0; row < Rows; row++)
        {
            float top = StreetTop(row);
            walkable.Add(new Rect2(Margin - 20, top + 6, Width - (2 * Margin) + 40, StreetDepth - 12));
        }

        foreach (Avenue avenue in Avenues)
        {
            float top = StreetTop(avenue.Row - 1) + StreetDepth - 8;
            float bottom = StreetTop(avenue.Row) + 10;
            walkable.Add(new Rect2(avenue.X0, top, avenue.X1 - avenue.X0, bottom - top));
        }

        walkable.Add(Manor.Yard);
        AddBlocker(new Rect2(Manor.X0, Manor.FenceY - 3, Manor.GateLeft - Manor.X0, 6));
        AddBlocker(new Rect2(Manor.GateRight, Manor.FenceY - 3, Manor.X1 - Manor.GateRight, 6));
    }

    private void PlaceProps(SeededRandom random)
    {
        string[] sidewalk = ["lamp_post", "lamp_post", "lamp_post", "bench", "hydrant", "trash_can", "trash_can", "mailbox", "news_box", "planter", "tree_dead", "tree_oak", "bush", "bush", "phone_booth", "stop_sign", "bus_stop", "fence_chain", "crate_pile"];
        string[] road = ["car_sedan", "car_sedan", "car_van", "car_wreck", "car_wreck", "truck", "barricade_wood", "barricade_sandbags", "cone", "debris", "debris", "dumpster"];
        for (int row = 0; row < Rows; row++)
        {
            float top = StreetTop(row);
            float x = Margin + 160;
            while (x < Width - Margin - 100)
            {
                x += random.Range(120, 300);
                if (NearAvenueMouth(row, x, 90))
                {
                    continue;
                }

                if (row == 0 && x > Manor.X0 - 90 && x < Manor.X1 + 90 && Math.Abs(x - Manor.GateX) < 160)
                {
                    continue;
                }

                bool onRoad = random.Chance(0.5f);
                string id = onRoad ? random.Pick(road) : random.Pick(sidewalk);
                StreetPropDef def = StreetPropCatalog.Get(id);
                float y = onRoad ? RoadPropY(random, top, def) : top + random.Range(16, 30);
                if (id is "lamp_post" or "stop_sign" or "mailbox")
                {
                    y = top + 18;
                }

                Vector2 position = new(x, y);
                Props.Add(new StreetProp { Id = id, Position = position, Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) });
                if (def.Blocks)
                {
                    AddBlocker(new Rect2(position.X - (def.FootWidth / 2f), position.Y - def.FootDepth, def.FootWidth, def.FootDepth));
                }
            }
        }

        for (int i = 0; i < 6; i++)
        {
            float tx = Manor.X0 + 40 + (i * 140) + random.Range(-10, 10);
            if (Math.Abs(tx - Manor.GateX) > 100)
            {
                Props.Add(new StreetProp { Id = "bush", Position = new Vector2(tx, Manor.FenceY + 16), Seed = i + 1 });
            }
        }
    }

    /// <summary>Picks a road position that leaves the middle lane, where zombies and people walk, clear.</summary>
    private static float RoadPropY(SeededRandom random, float top, StreetPropDef def)
    {
        float depth = def.Blocks ? def.FootDepth : 0;
        float lowest = top + 90;
        float lowerMin = top + 74 + depth;
        if (lowerMin <= lowest && random.Chance(0.5f))
        {
            return random.Range(lowerMin, lowest);
        }

        return random.Range(top + 30, top + 52);
    }

    private bool NearAvenueMouth(int row, float x, float margin)
    {
        foreach (Avenue avenue in Avenues)
        {
            if ((avenue.Row == row || avenue.Row == row + 1) && x > avenue.X0 - margin && x < avenue.X1 + margin)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Adds a rectangle that blocks walking, for scenery placed after generation.</summary>
    public void AddObstacle(Rect2 rect)
        => AddBlocker(rect);

    private void AddBlocker(Rect2 rect)
    {
        blockers.Add(rect);
        int first = (int)MathF.Floor(rect.Position.X / 200f);
        int last = (int)MathF.Floor(rect.End.X / 200f);
        for (int bucket = first; bucket <= last; bucket++)
        {
            if (!blockerBuckets.TryGetValue(bucket, out List<Rect2>? list))
            {
                list = [];
                blockerBuckets[bucket] = list;
            }

            list.Add(rect);
        }
    }

    private void BuildNavigation()
    {
        Dictionary<(int Row, int Index), int> rowNodes = [];
        List<List<int>> byRow = [];
        for (int row = 0; row < Rows; row++)
        {
            List<float> xs = [Margin, Width - Margin];
            foreach (Avenue avenue in Avenues.Where(a => a.Row == row || a.Row == row + 1))
            {
                xs.Add(avenue.CenterX);
            }

            if (row == 0)
            {
                xs.Add(Manor.GateX);
            }

            xs.Sort();
            List<int> ids = [];
            foreach (float x in xs)
            {
                ids.Add(AddNode(new Vector2(x, StreetCenter(row) + 10)));
            }

            for (int i = 1; i < ids.Count; i++)
            {
                Link(ids[i - 1], ids[i]);
            }

            byRow.Add(ids);
        }

        foreach (Avenue avenue in Avenues)
        {
            int upper = byRow[avenue.Row - 1].First(id => Math.Abs(nodes[id].Position.X - avenue.CenterX) < 0.5f);
            int lower = byRow[avenue.Row].First(id => Math.Abs(nodes[id].Position.X - avenue.CenterX) < 0.5f);
            int middle = AddNode(new Vector2(avenue.CenterX, (nodes[upper].Position.Y + nodes[lower].Position.Y) / 2f));
            Link(upper, middle);
            Link(middle, lower);
        }

        int gate = byRow[0].First(id => Math.Abs(nodes[id].Position.X - Manor.GateX) < 0.5f);
        int inside = AddNode(new Vector2(Manor.GateX, Manor.FenceY - 50), true);
        int deep = AddNode(new Vector2(Manor.GateX, Manor.HouseBaseY + 40), true);
        Link(gate, inside);
        Link(inside, deep);
    }

    private int AddNode(Vector2 position, bool gateSide = false)
    {
        nodes.Add(new NavNode { Position = position, GateSide = gateSide });
        return nodes.Count - 1;
    }

    private void Link(int a, int b)
    {
        nodes[a].Links.Add(b);
        nodes[b].Links.Add(a);
    }

    private static float KindWeight(BuildingType type)
        => type switch
        {
            BuildingType.House => 10,
            BuildingType.Cottage => 8,
            BuildingType.Apartments => 7,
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

    private static float KindRepeatPenalty(BuildingType type)
        => type is BuildingType.Church or BuildingType.School or BuildingType.PoliceStation or BuildingType.Bank or BuildingType.Library or BuildingType.Hotel or BuildingType.Supermarket ? 1.6f : 0.25f;

    private sealed class NavNode
    {
        public required Vector2 Position { get; init; }

        public bool GateSide { get; init; }

        public List<int> Links { get; } = [];
    }
}
