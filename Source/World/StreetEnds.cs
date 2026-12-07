namespace Markwardt.ZombieSurvival;

/// <summary>The cut-off building drawn at one end of a street: the kind and district decide its look, the seed its details.</summary>
public sealed record StreetEndSpec(BuildingKind Kind, District District, int Seed, int Width);

/// <summary>Closes both ends of a street. The lane is shut by a seeded stack of large set pieces (wrecked buses, containers, rubble, barrier rows) across its whole depth, and the strip between the street end and the first building is filled by a cut-off building.</summary>
public static class StreetEnds
{
    /// <summary>The x from the street end up to which the walkable ground is always blocked, whatever the seed.</summary>
    public static readonly float SealX = 66f;

    /// <summary>How far the inner edge of one set piece may stand beyond <see cref="SealX"/>, so the edge of the walkable ground is ragged.</summary>
    public static readonly float Ragged = 10f;

    /// <summary>The width of the end building texture, enough to reach from the first building past the street end.</summary>
    public static readonly int BuildingWidth = CityMap.Margin + 44;

    /// <summary>How many pixels of the end building texture are empty on each side of its wall.</summary>
    public static readonly int BuildingInset = 2;

    private static readonly float overlap = 2f;

    private static readonly int maxPieces = 14;

    private static readonly string[][] generic =
    [
        ["crashed_bus", "burned_car", "truck", "rubble_heap_large", "car_wreck", "dumpster"],
        ["container_stack", "shipping_container", "truck", "jersey_wall_row", "dumpster", "car_van"],
        ["jersey_wall_row", "barricade_sandbags", "concrete_barrier", "rubble_heap_large", "truck", "construction_hoarding"],
        ["construction_hoarding", "scaffolding", "dumpster", "container_stack", "jersey_wall_row", "car_van"],
    ];

    private static readonly Dictionary<District, string[][]> themes = new()
    {
        [District.Downtown] =
        [
            ["crashed_bus", "burned_car", "truck", "car_wreck", "rubble_heap_large", "dumpster"],
            ["jersey_wall_row", "barricade_sandbags", "concrete_barrier", "rubble_heap_large", "truck", "construction_hoarding"],
            ["construction_hoarding", "container_stack", "dumpster", "jersey_wall_row", "car_van", "crashed_bus"],
        ],
        [District.Medical] =
        [
            ["ambulance_wreck", "crashed_bus", "rubble_heap_large", "burned_car", "jersey_wall_row", "barricade_wood"],
            ["rubble_heap_large", "collapsed_front", "ambulance_wreck", "burned_car", "truck", "jersey_wall_row"],
        ],
        [District.Military] =
        [
            ["army_truck", "sandbag_wall", "jersey_wall_row", "army_jeep", "container_stack", "generator_trailer"],
            ["sandbag_wall", "concrete_barrier", "army_truck", "jersey_wall_row", "container_stack", "barricade_sandbags"],
        ],
        [District.Industrial] =
        [
            ["container_stack", "shipping_container", "truck", "pipe_stack", "jersey_wall_row", "dumpster"],
            ["container_stack", "dumpster", "forklift_st", "jersey_wall_row", "truck", "construction_hoarding"],
        ],
        [District.Waterfront] =
        [
            ["container_stack", "boat_trailer", "boat_hull", "shipping_container", "truck", "jersey_wall_row"],
            ["boat_hull", "rubble_heap_large", "container_stack", "jersey_wall_row", "crashed_bus", "dumpster"],
        ],
        [District.OldTown] =
        [
            ["rubble_heap_large", "crashed_bus", "burned_car", "stone_wall_low", "barricade_wood", "jersey_wall_row"],
            ["collapsed_front", "rubble_heap_large", "car_wreck", "truck", "jersey_wall_row", "crashed_bus"],
        ],
    };

    /// <summary>Returns every prop id the end set pieces can use, so tests can check they exist, block and have painters.</summary>
    public static IEnumerable<string> Ids()
        => generic.Concat(themes.Values.SelectMany(t => t)).SelectMany(t => t).Distinct();

    /// <summary>Places the set pieces that shut both ends of a street, and their blockers. Pieces are stacked from the back of the lane to the front so their blockers overlap, each as wide as the margin needs, and the inner edge of each is at least <see cref="SealX"/> from the end. The left and right ends are drawn from the random one after the other.</summary>
    public static void Place(ZoneInfo street, SeededRandom random)
    {
        foreach (bool left in new[] { true, false })
        {
            foreach (StreetProp piece in Plan(street.District, left, street.Width, random))
            {
                street.StreetProps.Add(piece);
                street.Blockers.Add(Colliders.Of(StreetPropCatalog.Get(piece.Id), piece.Position));
            }
        }
    }

    /// <summary>Plans the set pieces of one end of a street of a district and a width.</summary>
    public static List<StreetProp> Plan(District district, bool left, float width, SeededRandom random)
    {
        string[][] options = themes.GetValueOrDefault(district) ?? generic;
        string[] pool = random.Pick(options);
        List<string> chosen = [];
        float depth = 0f;
        string last = string.Empty;
        float needed = CityMap.FloorBottom - CityMap.FloorTop + overlap;
        while (chosen.Count < maxPieces && depth + chosen.Count - 1 < needed)
        {
            string id = random.Pick(pool);
            if (id == last)
            {
                id = random.Pick(pool);
            }

            chosen.Add(id);
            depth += StreetPropCatalog.Get(id).FootDepth;
            last = id;
        }

        // Tall pieces stand at the back and low ones in front, so the pile reads as one slope toward the camera.
        List<string> ordered = chosen.Select((id, index) => (Id: id, Index: index)).OrderByDescending(p => StreetPropCatalog.Get(p.Id).Height).ThenBy(p => p.Index).Select(p => p.Id).ToList();
        List<StreetProp> pieces = [];
        float foot = CityMap.FloorTop - overlap;
        for (int i = 0; i < ordered.Count; i++)
        {
            StreetPropDef def = StreetPropCatalog.Get(ordered[i]);
            foot = i == 0 ? foot + def.FootDepth : foot + 1f + def.FootDepth;
            float y = i == ordered.Count - 1 ? Math.Min(foot, CityMap.FloorBottom) : foot;
            float inner = SealX + MathF.Round(random.Range(0f, Ragged));
            float half = def.FootWidth / 2f;
            float x = left ? MathF.Round(inner - half) : MathF.Round(width - inner + half);
            pieces.Add(new StreetProp { Id = def.Id, Position = new Vector2(x, MathF.Round(y)), Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) });
        }

        return pieces;
    }

    /// <summary>Returns the x where the walls on the right of a street end: the last building, or the manor grounds when they stand at the end.</summary>
    private static float EdgeRight(CityMap city, ZoneInfo street, BuildingInfo last)
        => street.Id == city.Manor.StreetZone ? Math.Max(last.CenterX + (last.WallWidth / 2f), city.Manor.SpanX1) : last.CenterX + (last.WallWidth / 2f);

    /// <summary>Returns the cut-off building of one end of a street and the x of its centre, drawn with its base on the building line. Its wall meets the first building of the street (or the last, or the manor grounds) and runs past the street end, where the view never reaches. Its look follows the neighbouring building and the district.</summary>
    public static (StreetEndSpec Spec, float CenterX)? Building(CityMap city, ZoneInfo street, bool left)
    {
        List<BuildingInfo> row = city.Buildings.Where(b => b.Street == street.Id && !b.IsManor).ToList();
        if (row.Count == 0)
        {
            return null;
        }

        BuildingInfo neighbour = left ? row.MinBy(b => b.CenterX)! : row.MaxBy(b => b.CenterX)!;
        float edge = left ? neighbour.CenterX - (neighbour.WallWidth / 2f) : EdgeRight(city, street, neighbour);
        float center = left ? edge - (BuildingWidth / 2f) + BuildingInset : edge + (BuildingWidth / 2f) - BuildingInset;
        int seed = SeededRandom.From(city.Seed, 13, street.Id, left ? 0 : 1).Int(1, int.MaxValue);
        StreetEndSpec spec = new(Enum.Parse<BuildingKind>(neighbour.Type.ToString()), street.District, seed, BuildingWidth);
        return (spec, center);
    }
}
