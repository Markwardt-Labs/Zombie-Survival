namespace Markwardt.ZombieSurvival;

/// <summary>Finds the spots in the streets that survey and salvage jobs use: on the ground above the lane, far from doors, gates, rubble, props and street encounters.</summary>
public static class ContractSites
{
    /// <summary>Gets the distance spots keep from doors, from gates onto the street, from rubble and from street encounters.</summary>
    public static readonly (float Door, float Gate, float Rubble, float Encounter) Clearance = (32f, 32f, 100f, 120f);

    /// <summary>Gets the distance between candidate spots of a street.</summary>
    public static readonly float Spacing = 520f;

    /// <summary>Returns the candidate spots of every district of a city. The same seed always gives the same spots.</summary>
    public static Dictionary<District, IReadOnlyList<ContractSpot>> Plan(CityMap city, IReadOnlyList<EncounterPlan> encounters)
    {
        Dictionary<District, List<ContractSpot>> found = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            SeededRandom random = SeededRandom.From(city.Seed, 971, zone.Id);
            // A back ladder stands at the near edge, far from where a job spot lies, so it takes no ground from the jobs.
            List<(float X, float Radius)> keepClear = zone.Gates.Where(g => g.Side.IsHorizontalEdge && g.Kind != GateKind.BackLadder).Select(g => (g.Position, Clearance.Gate)).ToList();
            keepClear.AddRange(city.Buildings.Where(b => b.Street == zone.Id).Select(b => (b.DoorX, Clearance.Door)));
            keepClear.AddRange(city.Rubble.Where(r => r.Zone == zone.Id).Select(r => (r.X, Clearance.Rubble)));
            keepClear.AddRange(encounters.Where(e => e.Zone == zone.Id).Select(e => (e.Anchor.X, Clearance.Encounter)));
            float end = Math.Min(zone.Width - 420f, zone.Id == 0 ? city.Manor.SpanX0 - 220f : zone.Width);
            for (float slot = 420f + random.Range(0f, 120f); slot < end; slot += Spacing)
            {
                Vector2? point = null;
                for (int attempt = 0; attempt < 10 && point == null; attempt++)
                {
                    float x = MathF.Round(slot + random.Range(0f, Spacing * 0.7f));
                    if (x >= end || keepClear.Any(c => Math.Abs(c.X - x) < c.Radius))
                    {
                        continue;
                    }

                    Vector2 candidate = new(x, CityMap.FloorTop + 24f + MathF.Round(random.Range(0f, 14f)));
                    point = Free(zone, candidate) && !city.Packs.Any(p => p.Zone == zone.Id && p.Den.DistanceTo(candidate) < 60f) ? candidate : null;
                }

                if (point == null)
                {
                    continue;
                }

                if (!found.TryGetValue(zone.District, out List<ContractSpot>? list))
                {
                    list = [];
                    found[zone.District] = list;
                }

                list.Add(new ContractSpot { Zone = zone.Id, X = point.Value.X, Y = point.Value.Y });
            }
        }

        return found.ToDictionary(p => p.Key, p => (IReadOnlyList<ContractSpot>)p.Value);
    }

    private static bool Free(ZoneInfo zone, Vector2 point)
    {
        foreach (Vector2 offset in new Vector2[] { new(0, 0), new(0, 9), new(-24, 0), new(24, 0), new(-24, 9), new(24, 9) })
        {
            if (!zone.CanStand(point + offset, true))
            {
                return false;
            }
        }

        foreach (StreetProp other in zone.StreetProps)
        {
            StreetPropDef def = StreetPropCatalog.Get(other.Id);
            if ((def.FootDepth > 0 || def.Blocks) && Math.Abs(other.Position.X - point.X) < (def.Width / 2f) + 24f && Math.Abs(other.Position.Y - point.Y) < 16f)
            {
                return false;
            }
        }

        return true;
    }
}
