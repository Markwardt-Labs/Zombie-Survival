namespace Markwardt.ZombieSurvival;

/// <summary>Adds the props that make each planned district's street read as its own place: army trucks and sandbags, factory pipes, boats on trailers, stone statuary, hospital wrecks and rubble.</summary>
public static class DistrictStreetProps
{
    private static readonly float laneTop = CityMap.LaneY - 8f - Colliders.FrontMargin;

    private static readonly float laneBottom = CityMap.LaneY + 10f;

    private enum Row
    {
        Back,
        Front,
        Upper,
        Lower,
        Any,
    }

    private sealed record Plan(string Id, int Count, Row Row);

    private static readonly Dictionary<District, Plan[]> plans = new()
    {
        [District.Downtown] =
        [
            new("sewer_grate", 5, Row.Any),
        ],
        [District.Medical] =
        [
            new("ambulance_wreck", 4, Row.Lower),
            new("ambulance_wreck", 2, Row.Upper),
            new("hospital_sign", 3, Row.Back),
            new("rubble_pile_small", 5, Row.Front),
            new("rubble_slab", 3, Row.Lower),
            new("hazard_barrel", 4, Row.Front),
            new("barbed_wire", 3, Row.Lower),
            new("sewer_grate", 4, Row.Any),
        ],
        [District.Military] =
        [
            new("sandbag_wall", 3, Row.Upper),
            new("sandbag_wall", 3, Row.Lower),
            new("army_truck", 4, Row.Lower),
            new("army_jeep", 4, Row.Upper),
            new("barbed_wire", 5, Row.Lower),
            new("hazard_barrel", 4, Row.Front),
            new("generator_trailer", 2, Row.Lower),
            new("antenna_post", 2, Row.Back),
            new("sewer_grate", 3, Row.Any),
        ],
        [District.Industrial] =
        [
            new("pipe_stack", 5, Row.Front),
            new("storage_tank", 4, Row.Back),
            new("forklift_st", 3, Row.Lower),
            new("hazard_barrel", 8, Row.Front),
            new("generator_trailer", 2, Row.Lower),
            new("rubble_pile_small", 2, Row.Front),
            new("antenna_post", 1, Row.Back),
            new("sewer_grate", 4, Row.Any),
        ],
        [District.Waterfront] =
        [
            new("boat_trailer", 4, Row.Lower),
            new("mooring_post", 8, Row.Front),
            new("fishing_net", 5, Row.Front),
            new("storage_tank", 1, Row.Back),
            new("forklift_st", 2, Row.Lower),
            new("hazard_barrel", 3, Row.Front),
            new("antenna_post", 1, Row.Back),
            new("sewer_grate", 3, Row.Any),
        ],
        [District.OldTown] =
        [
            new("stone_fountain", 2, Row.Front),
            new("monument_obelisk", 2, Row.Back),
            new("stone_wall_low", 5, Row.Front),
            new("rubble_pile_small", 3, Row.Front),
            new("sewer_grate", 4, Row.Any),
        ],
    };

    /// <summary>Returns the ids of every prop the district plans use, so tests can check they exist and have painters.</summary>
    public static IEnumerable<string> Ids()
        => plans.Values.SelectMany(p => p.Select(x => x.Id)).Append("subway_sign").Distinct();

    /// <summary>Returns the ids the plan of a district places.</summary>
    public static IEnumerable<string> IdsOf(District district)
        => (plans.GetValueOrDefault(district) ?? []).Select(p => p.Id).Distinct();

    /// <summary>Dresses the street of a planned district after its ordinary props.</summary>
    public static void Dress(ZoneInfo street, SeededRandom random)
    {
        if (street.District == District.Downtown)
        {
            foreach (GateInfo stairs in street.Gates.Where(g => g.Kind == GateKind.StationStairs))
            {
                Vector2 foot = new(MathF.Round(stairs.Position + 52f), CityMap.FloorBottom - 6f);
                street.StreetProps.Add(new StreetProp { Id = "subway_sign", Position = foot, Seed = random.Int(1, 1000000), Flip = false });
                street.Blockers.Add(Colliders.Of(StreetPropCatalog.Get("subway_sign"), foot));
            }
        }

        if (!plans.TryGetValue(street.District, out Plan[]? list))
        {
            return;
        }

        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        foreach (Plan plan in list)
        {
            for (int i = 0; i < plan.Count; i++)
            {
                for (int attempt = 0; attempt < 14; attempt++)
                {
                    if (TryPlace(street, random, plan, band))
                    {
                        break;
                    }
                }
            }
        }
    }

    private static bool TryPlace(ZoneInfo street, SeededRandom random, Plan plan, (float Top, float Bottom)? band)
    {
        StreetPropDef def = StreetPropCatalog.Get(plan.Id);
        float half = def.Width / 2f;
        float x = random.Range(180f + half, street.Width - 180f - half);
        float y = YOf(random, def, plan.Row);
        if (!StreetPlacements.Allows(def.Placement, y) || !StreetPropContext.Fits(street, plan.Id, x))
        {
            return false;
        }

        if (def.Blocks)
        {
            bool crossesLane = y > laneTop && y - def.FootDepth < laneBottom;
            bool inBand = band is { } free && y > free.Top && y - def.FootDepth < free.Bottom;
            if (crossesLane || inBand)
            {
                return false;
            }
        }

        float reach = def.Blocks ? (def.FootWidth / 2f) + 56f : half + 6f;
        if (street.Gates.Any(g => Math.Abs(g.Position - x) < reach))
        {
            return false;
        }

        Vector2 foot = new(MathF.Round(x), MathF.Round(y));
        Rect2 rect = Colliders.Of(def, foot);
        if (def.Blocks && street.Blockers.Any(b => b.Grow(6f).Intersects(rect)))
        {
            return false;
        }

        if (LairPlan.Hides(street, def, foot))
        {
            return false;
        }

        if (!def.Blocks && def.FootDepth > 0 && street.StreetProps.Any(p => StreetPropCatalog.Get(p.Id).Blocks == false && Math.Abs(p.Position.X - x) < half && Math.Abs(p.Position.Y - y) < 8f))
        {
            return false;
        }

        if (def.Blocks)
        {
            street.Blockers.Add(rect);
        }

        street.StreetProps.Add(new StreetProp { Id = plan.Id, Position = foot, Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) });
        return true;
    }

    private static float YOf(SeededRandom random, StreetPropDef def, Row row)
    {
        float depth = def.Blocks ? def.FootDepth : 0f;
        return row switch
        {
            Row.Back => CityMap.FloorTop + random.Range(14f, 24f),
            Row.Front => CityMap.FloorTop + random.Range(28f, 42f),
            Row.Upper => random.Range(laneTop - 14f, laneTop),
            Row.Lower => random.Range(Math.Min(CityMap.FloorBottom - 6f, laneBottom + depth + 4f), CityMap.FloorBottom - 6f),
            _ => random.Range(CityMap.FloorTop + 54f, CityMap.FloorBottom - 4f),
        };
    }
}
