namespace Markwardt.ZombieSurvival;

/// <summary>Finds free ground in a street for things the animals and foraging systems add on top of the ordinary props: clear of gates, containers, props and each other.</summary>
public static class SpotFinder
{
    /// <summary>The distance from an alley, door or gate that stays clear.</summary>
    public static readonly float GateClearance = 100f;

    /// <summary>Finds a spot in a street zone, or null. <paramref name="halfWidth"/> is half the width of what stands there and <paramref name="taken"/> are spots already used.</summary>
    public static Vector2? Find(ZoneInfo zone, SeededRandom random, float halfWidth, float yMin, float yMax, IEnumerable<Vector2> taken, float spacing, float margin = 200f, float gateClearance = 100f)
    {
        List<Vector2> others = taken.ToList();
        for (int attempt = 0; attempt < 200; attempt++)
        {
            Vector2 point = new(MathF.Round(random.Range(margin, zone.Width - margin)), MathF.Round(random.Range(yMin, yMax)));
            if (Free(zone, point, halfWidth, others, spacing, gateClearance))
            {
                return point;
            }
        }

        return null;
    }

    /// <summary>Returns whether a spot is free: walkable in front of and beside it, clear of gates, props and containers, and apart from the other spots.</summary>
    public static bool Free(ZoneInfo zone, Vector2 point, float halfWidth, IReadOnlyList<Vector2> others, float spacing, float gateClearance = 100f)
    {
        // The cheap tests come first: only a spot that is clear of gates, props, containers and the other spots is asked about the blockers of the zone.
        if (zone.Gates.Any(g => g.Side.IsHorizontalEdge && Math.Abs(g.Position - point.X) < gateClearance + halfWidth))
        {
            return false;
        }

        foreach (StreetProp prop in zone.StreetProps)
        {
            if (Math.Abs(prop.Position.Y - point.Y) < 14f && Math.Abs(prop.Position.X - point.X) < (StreetPropCatalog.TryGet(prop.Id, out StreetPropDef? def) ? def.Width / 2f : 20f) + halfWidth)
            {
                return false;
            }
        }

        if (zone.Containers.Any(c => Math.Abs(c.UsePoint.X - point.X) < 40f + halfWidth && Math.Abs(c.UsePoint.Y - point.Y) < 28f))
        {
            return false;
        }

        if (!others.All(o => Math.Abs(o.X - point.X) >= spacing || Math.Abs(o.Y - point.Y) >= 36f))
        {
            return false;
        }

        return zone.CanStandBody(point) && zone.CanStandBody(point + new Vector2(0f, 16f)) && zone.CanStandBody(point + new Vector2(-halfWidth, 0f)) && zone.CanStandBody(point + new Vector2(halfWidth, 0f));
    }
}
