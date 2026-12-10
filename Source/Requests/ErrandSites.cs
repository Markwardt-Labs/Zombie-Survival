namespace Markwardt.ZombieSurvival;

/// <summary>Finds free places in the streets for errands: on the pavement, clear of doors, scenery and the marks of everything else, and in plain view.</summary>
public static class ErrandSites
{
    /// <summary>The distance between the places looked at along a street.</summary>
    public static readonly float Spacing = 340f;

    /// <summary>Half the width of ground a work takes.</summary>
    public static readonly float HalfWidth = 20f;

    private static readonly float workHeight = 40f;

    /// <summary>Returns the free places of a street.</summary>
    /// <param name="city">The city.</param>
    /// <param name="zone">The street.</param>
    /// <param name="marks">Spots of other things in this street that places keep off.</param>
    /// <param name="random">The random stream that nudges the places.</param>
    public static List<ContractSpot> In(CityMap city, ZoneInfo zone, IReadOnlyList<Vector2> marks, SeededRandom random)
    {
        List<ContractSpot> found = [];
        if (zone.Kind != ZoneKind.Street)
        {
            return found;
        }

        HashSet<int> gone = city.HiddenProps(zone);
        List<(Vector2 Foot, float Width, float Height)> fronts = ForagePlan.Fronts(zone, city.PlannedEncounters.Where(e => e.Zone == zone.Id));
        List<(float X, float Radius)> keepClear = zone.Gates.Where(g => g.Side.IsHorizontalEdge).Select(g => (g.Position, 34f + HalfWidth)).ToList();
        keepClear.AddRange(city.Buildings.Where(b => b.Street == zone.Id).Select(b => (b.DoorX, 30f + HalfWidth)));
        keepClear.AddRange(city.Rubble.Where(r => r.Zone == zone.Id).Select(r => (r.X, 100f)));
        keepClear.AddRange(city.PlannedEncounters.Where(e => e.Zone == zone.Id).Select(e => (e.Anchor.X, 130f)));
        float end = zone.Id == city.StartZone ? Math.Min(zone.Width - 240f, city.Manor.SpanX0 - 220f) : zone.Width - 240f;
        // The streets are crowded, so each stretch is swept whole from a random start rather than tried at a few random points.
        for (float slot = 240f; slot < end; slot += Spacing)
        {
            float start = random.Range(0f, Spacing * 0.8f);
            float depth = random.Int(0, 5);
            ContractSpot? spot = null;
            for (float walked = 0f; walked < Spacing * 0.8f && spot == null; walked += 14f)
            {
                float x = MathF.Round(slot + ((start + walked) % (Spacing * 0.8f)));
                if (x >= end || keepClear.Any(c => Math.Abs(c.X - x) < c.Radius))
                {
                    continue;
                }

                for (int row = 0; row < 5 && spot == null; row++)
                {
                    Vector2 point = new(x, CityMap.FloorTop + 18f + (((depth + row) % 5) * 9f));
                    if (Free(city, zone, gone, fronts, marks, point))
                    {
                        spot = new ContractSpot { Zone = zone.Id, X = point.X, Y = point.Y };
                    }
                }
            }

            if (spot != null)
            {
                found.Add(spot);
            }
        }

        return found;
    }

    private static bool Free(CityMap city, ZoneInfo zone, HashSet<int> gone, List<(Vector2 Foot, float Width, float Height)> fronts, IReadOnlyList<Vector2> marks, Vector2 point)
    {
        foreach (Vector2 offset in new Vector2[] { new(0, 0), new(0, 10), new(-HalfWidth, 0), new(HalfWidth, 0) })
        {
            if (!zone.CanStandBody(point + offset))
            {
                return false;
            }
        }

        for (int i = 0; i < zone.StreetProps.Count; i++)
        {
            StreetProp prop = zone.StreetProps[i];
            if (!gone.Contains(i) && StreetPropCatalog.TryGet(prop.Id, out StreetPropDef? def) && Math.Abs(prop.Position.X - point.X) < (def.Width / 2f) + HalfWidth && Math.Abs(prop.Position.Y - point.Y) < 12f)
            {
                return false;
            }
        }

        // Nothing standing in front may cover much of the work.
        Rect2 work = new(point.X - HalfWidth, point.Y - workHeight, HalfWidth * 2f, workHeight);
        float covered = fronts.Where(f => f.Height >= 12f && f.Foot.Y >= point.Y - 2f).Sum(f => work.Intersection(new Rect2(f.Foot.X - (f.Width / 2f), f.Foot.Y - f.Height, f.Width, f.Height)).Area);
        if (covered > work.Area * 0.15f)
        {
            return false;
        }

        return zone.Containers.All(c => Math.Abs(c.UsePoint.X - point.X) >= 40f || Math.Abs(c.UsePoint.Y - point.Y) >= 24f)
            && city.Packs.All(p => p.Zone != zone.Id || p.Den.DistanceTo(point) >= 70f)
            && LairPlan.Sites(zone, city.Rubble, city.Seed).All(l => Math.Abs(l.Spot.X - point.X) >= 56f || Math.Abs(l.Spot.Y - point.Y) >= 30f)
            && marks.All(m => Math.Abs(m.X - point.X) >= 52f || Math.Abs(m.Y - point.Y) >= 32f);
    }
}
