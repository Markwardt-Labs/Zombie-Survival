namespace Markwardt.ZombieSurvival;

/// <summary>The props of one zone sorted along it, so asking whether a spot is free only looks at the props beside it. It answers for the zone as it was when made.</summary>
public sealed class SpotField
{
    // Props whose picture nothing is known of are taken to be this wide on each side.
    private static readonly float unknownHalf = 20f;

    private readonly ZoneInfo zone;

    private readonly (float X, float Y, float Half)[] props;

    private readonly float[] columns;

    private readonly float widest;

    public SpotField(ZoneInfo zone)
    {
        this.zone = zone;
        props = [.. zone.StreetProps.Select(p => (p.Position.X, p.Position.Y, StreetPropCatalog.TryGet(p.Id, out StreetPropDef? def) ? def.Width / 2f : unknownHalf)).OrderBy(p => p.X)];
        columns = [.. props.Select(p => p.X)];
        widest = props.Length == 0 ? 0f : props.Max(p => p.Half);
    }

    /// <summary>Finds a free spot in the zone at random, or null; see <see cref="SpotFinder.Find"/>.</summary>
    public Vector2? Find(SeededRandom random, float halfWidth, float yMin, float yMax, IReadOnlyList<Vector2> taken, float spacing, float margin = 200f, float gateClearance = 100f)
    {
        for (int attempt = 0; attempt < 200; attempt++)
        {
            Vector2 point = new(MathF.Round(random.Range(margin, zone.Width - margin)), MathF.Round(random.Range(yMin, yMax)));
            if (Free(point, halfWidth, taken, spacing, gateClearance))
            {
                return point;
            }
        }

        return null;
    }

    /// <summary>Returns whether a spot is free: walkable in front of and beside it, clear of gates, props and containers, and apart from the other spots.</summary>
    public bool Free(Vector2 point, float halfWidth, IReadOnlyList<Vector2> others, float spacing, float gateClearance = 100f)
    {
        // The cheap tests come first: only a spot that is clear of gates, props, containers and the other spots is asked about the blockers of the zone.
        foreach (GateInfo gate in zone.Gates)
        {
            if (gate.Side.IsHorizontalEdge && Math.Abs(gate.Position - point.X) < gateClearance + halfWidth)
            {
                return false;
            }
        }

        float reach = widest + halfWidth;
        int first = Array.BinarySearch(columns, point.X - reach);
        for (int i = first < 0 ? ~first : first; i < props.Length && props[i].X <= point.X + reach; i++)
        {
            (float x, float y, float half) = props[i];
            if (Math.Abs(y - point.Y) < 14f && Math.Abs(x - point.X) < half + halfWidth)
            {
                return false;
            }
        }

        foreach (ContainerInfo container in zone.Containers)
        {
            if (Math.Abs(container.UsePoint.X - point.X) < 40f + halfWidth && Math.Abs(container.UsePoint.Y - point.Y) < 28f)
            {
                return false;
            }
        }

        foreach (Vector2 other in others)
        {
            if (Math.Abs(other.X - point.X) < spacing && Math.Abs(other.Y - point.Y) < 36f)
            {
                return false;
            }
        }

        return zone.CanStandBody(point) && zone.CanStandBody(point + new Vector2(0f, 16f)) && zone.CanStandBody(point + new Vector2(-halfWidth, 0f)) && zone.CanStandBody(point + new Vector2(halfWidth, 0f));
    }
}
