namespace Markwardt.ZombieSurvival;

/// <summary>Lays the outdoor props of a street out in layered rows on the sidewalk and the road, plus themed clusters and flat ground decals, keeping doors, alleys and the walking lane clear.</summary>
public static class StreetPropPlacer
{
    /// <summary>The foot rows props are placed in, from the building line down to the fence.</summary>
    public enum Row
    {
        Back,
        Front,
        RoadUpper,
        RoadLower,
    }

    /// <summary>One prop of a cluster: its id, its offset from the cluster centre and the row it stands in.</summary>
    public sealed record Piece(string Id, float Dx, Row Row);

    /// <summary>A themed group of props placed together.</summary>
    public sealed record Cluster(string Name, Piece[] Pieces);

    private static readonly float firstX = CityMap.Margin + 140f;

    [ThreadStatic]
    private static StreetStyle? style;

    /// <summary>The y between which nothing blocks, so the lane at <see cref="CityMap.LaneY"/> always stays walkable.</summary>
    private static readonly float laneTop = CityMap.LaneY - 8f - Colliders.FrontMargin;

    private static readonly float laneBottom = CityMap.LaneY + 10f;

    private static readonly string[] backPool =
    [
        "lamp_post", "street_sign", "stop_sign", "mailbox", "news_box", "phone_booth", "bus_stop", "newsstand", "porta_potty", "utility_box",
        "fence_chain", "bench", "bench", "bench_wood", "planter", "planter", "awning_table", "ladder_st", "street_vending", "trash_heap",
        "flower_pots", "crate_pile", "fire_barrel", "graffiti_wall", "stall_abandoned", "scaffolding", "bicycle", "bike_rack", "boxes_st",
        "trash_bags", "trash_can", "trash_can", "hydrant", "mailbox", "bike_rack", "bench_wood", "planter", "hydrant",
    ];

    private static readonly string[] frontPool =
    [
        "hydrant", "trash_can", "trash_can", "parking_meter", "parking_meter", "bollard", "bollard", "bike_rack", "bicycle", "bicycle", "scooter",
        "cart_street", "cart_street", "trash_bags", "trash_bags", "boxes_st", "suitcase_st", "stroller", "fire_barrel", "barrels_st",
        "tire_pile", "pallets_st", "trash_can", "flower_pots", "cable_spool", "cone", "cone", "debris", "debris", "crate_pile", "bike_wreck", "planter",
        "bench_wood", "mailbox", "news_box",
    ];

    private static readonly string[] roadPool =
    [
        "car_sedan", "car_sedan", "car_sedan", "car_van", "car_van", "car_wreck", "car_wreck", "car_wreck", "burned_car", "truck", "truck",
        "shipping_container", "concrete_barrier", "barricade_wood", "barricade_sandbags", "dumpster", "dumpster", "debris", "debris", "cone", "cone",
        "road_sign", "bike_wreck", "tire_pile", "trash_bags", "boxes_st", "cart_street", "suitcase_st",
    ];

    private static readonly string[] decalPool = ["puddle", "puddle", "manhole", "manhole", "blood_pool", "skid_marks", "skid_marks"];

    private static readonly Cluster[] clusters =
    [
        new("crash", [new("car_wreck", 0, Row.RoadUpper), new("cone", 66, Row.RoadUpper), new("debris", -64, Row.RoadUpper), new("blood_pool", 20, Row.RoadLower), new("suitcase_st", 40, Row.RoadLower), new("skid_marks", -60, Row.RoadLower)]),
        new("camp", [new("tent", 0, Row.Back), new("fire_barrel", 58, Row.Front), new("mattress_st", -62, Row.Front), new("trash_bags", 96, Row.Front), new("cart_street", -104, Row.Front), new("bicycle", 130, Row.Back)]),
        new("market", [new("stall_abandoned", 0, Row.Back), new("awning_table", 86, Row.Back), new("boxes_st", 10, Row.Front), new("crate_pile", -64, Row.Front), new("barrels_st", 100, Row.Front)]),
        new("bus", [new("bus_stop", 0, Row.Back), new("bench_wood", 84, Row.Back), new("trash_can", -56, Row.Front), new("street_sign", -70, Row.Back), new("parking_meter", 60, Row.Front)]),
        new("construction", [new("scaffolding", 0, Row.Back), new("barrels_st", 62, Row.Front), new("barricade_wood", 0, Row.RoadUpper), new("cone", -50, Row.Front), new("cone", 90, Row.Front), new("concrete_barrier", 100, Row.RoadUpper), new("road_sign", -70, Row.RoadUpper)]),
        new("bikes", [new("bike_rack", 0, Row.Front), new("bicycle", 8, Row.Back), new("bicycle", -30, Row.Back), new("scooter", 50, Row.Front), new("bike_wreck", -64, Row.Front)]),
        new("rubbish", [new("trash_heap", 0, Row.Back), new("trash_bags", 54, Row.Front), new("boxes_st", -48, Row.Front), new("cart_street", 90, Row.Front), new("debris", -100, Row.Front)]),
        new("junk", [new("trash_heap", 0, Row.Back), new("trash_bags", 54, Row.Front), new("boxes_st", -48, Row.Front), new("cart_street", 90, Row.Front), new("mattress_st", -100, Row.Front)]),
        new("roadblock", [new("truck", 0, Row.RoadUpper), new("barricade_sandbags", 112, Row.RoadUpper), new("cone", -90, Row.RoadUpper), new("concrete_barrier", 0, Row.RoadLower), new("debris", 100, Row.RoadLower)]),
        new("shops", [new("newsstand", 0, Row.Back), new("street_vending", 56, Row.Back), new("trash_can", 20, Row.Front), new("flower_pots", -54, Row.Front), new("bench", 110, Row.Front)]),
        new("toilets", [new("porta_potty", 0, Row.Back), new("porta_potty", 28, Row.Back), new("fence_chain", -60, Row.Back), new("bollard", 60, Row.Front), new("trash_bags", -30, Row.Front)]),
        new("evacuation", [new("car_van", 0, Row.RoadLower), new("suitcase_st", 70, Row.RoadLower), new("stroller", -66, Row.RoadLower), new("boxes_st", 92, Row.RoadLower), new("debris", -100, Row.RoadLower)]),
        new("yard", [new("shipping_container", 0, Row.RoadUpper), new("pallets_st", 100, Row.Front), new("barrels_st", -100, Row.Front), new("cable_spool", 60, Row.Front), new("ladder_st", -60, Row.Back)]),
        new("breakdown", [new("car_sedan", 0, Row.RoadLower), new("cone", 66, Row.RoadLower), new("road_sign", -64, Row.RoadLower), new("tire_pile", 94, Row.RoadLower)]),
        new("utility", [new("utility_box", 0, Row.Back), new("cable_spool", 40, Row.Front), new("ladder_st", 70, Row.Back), new("cone", -30, Row.Front), new("manhole", 0, Row.RoadUpper)]),
    ];

    /// <summary>Returns the ids of every prop the placer can choose, so tests can check they exist and have painters.</summary>
    public static IEnumerable<string> Ids()
        => backPool.Concat(frontPool).Concat(roadPool).Concat(decalPool).Concat(clusters.SelectMany(c => c.Pieces.Select(p => p.Id))).Concat(DistrictStyles.Ids()).Distinct();

    /// <summary>Gets the pools and clusters of an ordinary midtown street, so tests can check them like a district style.</summary>
    public static StreetStyle Standard { get; } = new() { Back = backPool, Front = frontPool, Road = roadPool, Decals = decalPool, Clusters = clusters };

    /// <summary>Returns the standard clusters with the given names.</summary>
    public static Cluster[] Named(params string[] names)
        => clusters.Where(c => names.Contains(c.Name)).ToArray();

    /// <summary>Fills a street with props. Nothing that blocks is placed near the keep clear positions (doors and alleys), beyond the limit (the manor span) or on the walking lane. A style replaces the pools and clusters and may keep a band of the street free of anything that blocks.</summary>
    public static void Fill(SeededRandom random, ZoneInfo street, IReadOnlyCollection<float> keepClear, float limit, StreetStyle? streetStyle = null)
    {
        style = streetStyle;
        try
        {
            FillRows(random, street, keepClear, limit);
        }
        finally
        {
            style = null;
        }
    }

    private static void FillRows(SeededRandom random, ZoneInfo street, IReadOnlyCollection<float> keepClear, float limit)
    {
        Dictionary<Row, List<(float X0, float X1)>> used = Enum.GetValues<Row>().ToDictionary(r => r, _ => new List<(float, float)>());
        float end = Math.Min(street.Width - CityMap.Margin - 100f, limit);
        float scale = Math.Min(1f, street.Width / CityMap.StreetWidth * 1.15f);
        PlaceLamps(random, street, keepClear, used, end);
        foreach (Row row in Enum.GetValues<Row>())
        {
            string[] pool = row switch
            {
                Row.Back => style?.Back ?? backPool,
                Row.Front => style?.Front ?? frontPool,
                _ => style?.Road ?? roadPool,
            };
            float gapLow = row is Row.Back or Row.Front ? 34f : 60f;
            float gapHigh = row is Row.Back or Row.Front ? 150f : 230f;
            float x = firstX + random.Range(0f, 120f);
            while (x < end)
            {
                string id = random.Pick(pool);
                StreetPropDef def = StreetPropCatalog.Get(id);
                float center = x + (def.Width / 2f);
                if (Place(random, street, keepClear, used, end, id, center, row))
                {
                    x = center + (def.Width / 2f) + random.Range(gapLow, gapHigh);
                }
                else
                {
                    x += random.Range(24f, 70f);
                }
            }
        }

        Cluster[] pickFrom = style?.Clusters ?? clusters;
        int groups = (int)MathF.Round(random.Int(7, 11) * scale);
        for (int i = 0; i < groups; i++)
        {
            Cluster cluster = random.Pick(pickFrom);
            float anchor = random.Range(firstX + 100f, Math.Max(firstX + 101f, end - 100f));
            foreach (Piece piece in cluster.Pieces)
            {
                Place(random, street, keepClear, used, end, piece.Id, anchor + piece.Dx, piece.Row);
            }
        }

        int decals = (int)MathF.Round(random.Int(14, 22) * scale);
        for (int i = 0; i < decals; i++)
        {
            string id = random.Pick(style?.Decals ?? decalPool);
            float x = random.Range(firstX, Math.Max(firstX + 1f, end));
            float y = random.Range(CityMap.FloorTop + 54f, CityMap.FloorBottom - 4f);
            Add(random, street, id, x, y);
        }
    }

    private static void PlaceLamps(SeededRandom random, ZoneInfo street, IReadOnlyCollection<float> keepClear, Dictionary<Row, List<(float X0, float X1)>> used, float end)
    {
        float x = firstX + random.Range(0f, 200f);
        while (x < end)
        {
            Place(random, street, keepClear, used, end, style?.Lamp ?? "lamp_post", x, Row.Back);
            x += random.Range(300f, 460f);
        }
    }

    private static bool Place(SeededRandom random, ZoneInfo street, IReadOnlyCollection<float> keepClear, Dictionary<Row, List<(float X0, float X1)>> used, float end, string id, float x, Row row)
    {
        StreetPropDef def = StreetPropCatalog.Get(id);
        float half = def.Width / 2f;
        if (x - half < firstX - 60f || x + half > end)
        {
            return false;
        }

        if (!StreetPlacements.Allows(def.Placement, row) || !StreetPropContext.Fits(street, id, x))
        {
            return false;
        }

        if (IsDecal(def))
        {
            return Add(random, street, id, x, RowY(random, def, row));
        }

        float reach = def.Blocks ? (def.FootWidth / 2f) + 38f : half + 6f;
        if (row is Row.Back or Row.Front || def.Blocks)
        {
            foreach (float clear in keepClear)
            {
                if (Math.Abs(clear - x) < reach)
                {
                    return false;
                }
            }
        }

        float margin = def.Blocks ? 14f : 2f;
        foreach ((float x0, float x1) in used[row])
        {
            if (x + half + margin > x0 && x - half - margin < x1)
            {
                return false;
            }
        }

        used[row].Add((x - half, x + half));
        return Add(random, street, id, x, RowY(random, def, row));
    }

    private static float RowY(SeededRandom random, StreetPropDef def, Row row)
    {
        float depth = def.Blocks ? def.FootDepth : 0f;
        return def.Id switch
        {
            "lamp_post" or "gas_lamp" or "stop_sign" or "mailbox" or "street_sign" => CityMap.FloorTop + 20f,
            _ => row switch
            {
                Row.Back => CityMap.FloorTop + random.Range(14f, 24f),
                Row.Front => CityMap.FloorTop + random.Range(28f, 42f),
                Row.RoadUpper => random.Range(laneTop - 14f, laneTop),
                _ => random.Range(Math.Min(CityMap.FloorBottom - 6f, laneBottom + depth + 4f), CityMap.FloorBottom - 6f),
            },
        };
    }

    private static bool Add(SeededRandom random, ZoneInfo street, string id, float x, float y)
    {
        StreetPropDef def = StreetPropCatalog.Get(id);
        if (def.Blocks && style?.FreeBand is { } band && y > band.Top && y - def.FootDepth < band.Bottom)
        {
            return false;
        }

        // The blocker follows the rounded foot, the place the sprite is drawn at.
        Vector2 foot = new(MathF.Round(x), MathF.Round(y));
        street.StreetProps.Add(new StreetProp { Id = id, Position = foot, Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) });
        if (def.Blocks)
        {
            street.Blockers.Add(Colliders.Of(def, foot));
        }

        return true;
    }

    private static bool IsDecal(StreetPropDef def)
        => def.FootDepth == 0 && !def.Blocks;
}
