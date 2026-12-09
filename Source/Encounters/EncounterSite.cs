namespace Markwardt.ZombieSurvival;

/// <summary>A place in a street where an encounter may be laid out, with the checks that keep it off doors, gates, props and the lane.</summary>
public sealed class EncounterSite(CityMap city, ZoneInfo zone, int index, float x, IReadOnlyList<(float X, float Radius)> keepClear, Lazy<NavGrid> baseGrid)
{
    /// <summary>Gets how far an encounter stands along the street from the door of a building (which covers safehouses).</summary>
    public static readonly float DoorClearance = 44f;

    /// <summary>Gets how far an encounter stands along the street from an alley or other gate onto the street.</summary>
    public static readonly float GateClearance = 44f;

    /// <summary>Gets how far an encounter stands from a heap of rubble.</summary>
    public static readonly float RubbleClearance = 110f;

    /// <summary>Gets the top of the band of the street an encounter may not stand in, the lane the players and zombies walk along.</summary>
    public static readonly float LaneTop = CityMap.LaneY - 10f;

    public CityMap City { get; } = city;

    public ZoneInfo Zone { get; } = zone;

    public int Index { get; } = index;

    public float X { get; } = x;

    /// <summary>Creates the empty plan of a kind at this site, standing on the sidewalk above the lane, or on the near edge of the road above the lane for a kind with vehicles.</summary>
    public EncounterPlan NewPlan(EncounterKind kind, SeededRandom random, bool onRoad = false)
        => new()
        {
            Key = EncounterKeys.Of(Zone.Id, Index),
            Kind = kind,
            Zone = Zone.Id,
            Index = Index,
            District = Zone.District,
            Anchor = new Vector2(MathF.Round(X), MathF.Round(onRoad ? random.Range(StreetPlacements.RoadTop, StreetPlacements.RoadTop + 1f) : random.Range(CityMap.FloorTop + 22f, CityMap.FloorTop + 38f))),
            Seed = random.Int(1, 1000000),
        };

    /// <summary>Returns whether a laid out plan fits: every piece stands on the ground above the lane, clear of rubble and other props, with the anchor and every spot clear of doors and gates, and every spot can be stood on with room around it.</summary>
    public bool Accepts(EncounterPlan plan)
    {
        if (keepClear.Any(c => Math.Abs(c.X - plan.Anchor.X) < c.Radius || plan.Spots.Any(s => Math.Abs(c.X - s.Point.X) < c.Radius)))
        {
            return false;
        }

        foreach (Vector2 foot in plan.Points.Values)
        {
            if (!Zone.Floor.HasPoint(foot) || foot.Y > LaneTop - 6f)
            {
                return false;
            }

            foreach (StreetProp other in Zone.StreetProps)
            {
                StreetPropDef def = StreetPropCatalog.Get(other.Id);
                if ((def.FootDepth > 0 || def.Blocks) && Math.Abs(other.Position.X - foot.X) < (def.Width / 2f) + 3f && Math.Abs(other.Position.Y - foot.Y) < 9f)
                {
                    return false;
                }
            }
        }

        foreach (EncounterSpot spot in plan.Spots)
        {
            if (!Clear(spot.Point) || spot.Point.Y > LaneTop || Zone.StreetProps.Any(o => Blocking(o, spot.Point, 12f, 12f)))
            {
                return false;
            }
        }

        List<Rect2> blocks = EncounterBlockers.Of(plan, new EncounterState(plan, []));
        foreach (EncounterSpot spot in plan.Spots)
        {
            if (blocks.Any(b => b.Grow(4f).HasPoint(spot.Point)))
            {
                return false;
            }
        }

        if (blocks.Any(b => Zone.Gates.Any(g => b.Grow(6f).HasPoint(Zone.Arrival(g)))))
        {
            return false;
        }

        return plan.Spots.Count > 0 && LeavesSpotsAndGatesConnected(plan, blocks);
    }

    /// <summary>Returns whether the spots of a plan and the doors of the street still reach each other with the encounter closed and opened, and so with every piece it can have. A pocket can form between the pieces and the props beside them, so it is always worked out.</summary>
    private bool LeavesSpotsAndGatesConnected(EncounterPlan plan, List<Rect2> closed)
    {
        List<Rect2> union = [.. closed, .. EncounterBlockers.Of(plan, new EncounterState(plan, [$"{plan.Key}:open", $"{plan.Key}:switch", plan.Key]))];
        NavGrid grid = baseGrid.Value.WithBlockers(union);
        List<Vector2> spots = [.. plan.Spots.Select(s => s.Point)];
        int first = grid.Region(spots[0]);
        if (first <= 0 || spots.Any(p => grid.Region(p) != first))
        {
            return false;
        }

        // A street cut in pieces by rubble (the Medical District) keeps its pieces: only the doors the spots could reach before must still be reached.
        int before = baseGrid.Value.Region(spots[0]);
        return Zone.Gates.Select(g => Zone.Standing(g) + (g.Side.Inward * 6f)).Where(p => baseGrid.Value.Region(p) == before).All(p => grid.Region(p) == first);
    }

    private static bool Blocking(StreetProp other, Vector2 point, float marginX, float marginY)
    {
        StreetPropDef def = StreetPropCatalog.Get(other.Id);
        return (def.FootDepth > 0 || def.Blocks) && Math.Abs(other.Position.X - point.X) < (def.Width / 2f) + marginX && Math.Abs(other.Position.Y - point.Y) < marginY;
    }

    /// <summary>Returns whether a whole body can stand at a point with a few pixels of room around it, so it is never in a slot the navigation grid cannot route through.</summary>
    public bool Clear(Vector2 point)
        => Zone.CanStandBody(point, true) && Zone.CanStandBody(point + new Vector2(3f, 0f), true) && Zone.CanStandBody(point - new Vector2(3f, 0f), true) && Zone.CanStandBody(point + new Vector2(0f, 3f), true) && Zone.CanStandBody(point - new Vector2(0f, 3f), true);
}
