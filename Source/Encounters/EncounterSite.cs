namespace Markwardt.ZombieSurvival;

/// <summary>A place in a street where an encounter may be laid out, with the checks that keep it off doors, gates, props and the lane.</summary>
public sealed class EncounterSite(CityMap city, ZoneInfo zone, int index, float x, IReadOnlyList<(float X, float Radius)> keepClear, Lazy<NavGrid> baseGrid, Lazy<(float X, float Y, float Half)[]>? blockingProps = null)
{
    private readonly Lazy<(float X, float Y, float Half)[]> solid = blockingProps ?? Solid(zone);

    /// <summary>Gets how far an encounter stands along the street from the door of a building (which covers safehouses).</summary>
    public static readonly float DoorClearance = 44f;

    /// <summary>Gets how far an encounter stands along the street from an alley or other gate onto the street.</summary>
    public static readonly float GateClearance = 44f;

    /// <summary>Gets how far an encounter stands from a heap of rubble.</summary>
    public static readonly float RubbleClearance = 110f;

    /// <summary>Gets the top of the band of the street an encounter may not stand in, the lane the players and zombies walk along.</summary>
    public static readonly float LaneTop = CityMap.LaneY - 10f;

    /// <summary>Returns the props of a street that block or have a foot, as their place and half width, for the checks that every candidate site makes against all of them. The street does not change while a plan is made, so the list is made once for all its sites.</summary>
    public static Lazy<(float X, float Y, float Half)[]> Solid(ZoneInfo zone)
        => new(() => [.. zone.StreetProps.Select(o => (Def: StreetPropCatalog.Get(o.Id), Prop: o)).Where(p => p.Def.FootDepth > 0 || p.Def.Blocks).Select(p => (p.Prop.Position.X, p.Prop.Position.Y, p.Def.Width / 2f))]);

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
        foreach ((float clearX, float radius) in keepClear)
        {
            if (Math.Abs(clearX - plan.Anchor.X) < radius)
            {
                return false;
            }

            foreach (EncounterSpot spot in plan.Spots)
            {
                if (Math.Abs(clearX - spot.Point.X) < radius)
                {
                    return false;
                }
            }
        }

        foreach (Vector2 foot in plan.Points.Values)
        {
            if (!Zone.Floor.HasPoint(foot) || foot.Y > LaneTop - 6f)
            {
                return false;
            }

            foreach ((float otherX, float otherY, float half) in solid.Value)
            {
                if (Math.Abs(otherX - foot.X) < half + 3f && Math.Abs(otherY - foot.Y) < 9f)
                {
                    return false;
                }
            }
        }

        foreach (EncounterSpot spot in plan.Spots)
        {
            if (!Clear(spot.Point) || spot.Point.Y > LaneTop || Blocking(spot.Point, 12f, 12f))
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

    /// <summary>Returns whether every searchable container of the street that the gates reach is still reached with a plan standing among the other encounters of the street, closed and opened, and no piece covers the spot it is searched from.</summary>
    public bool LeavesContainersReachable(EncounterPlan plan, IEnumerable<EncounterPlan> others)
    {
        if (Zone.Containers.Count == 0 || Zone.Gates.Count == 0)
        {
            return true;
        }

        // Only what the new plan takes away counts: a container the older encounters already cover is not its doing.
        List<Rect2> older = [.. others.SelectMany(BlocksOf)];
        List<Rect2> own = [.. BlocksOf(plan)];
        NavGrid before = older.Count == 0 ? baseGrid.Value : baseGrid.Value.WithBlockers(older);
        NavGrid after = baseGrid.Value.WithBlockers([.. older, .. own]);
        Vector2 gate = Zone.Arrival(Zone.Gates[0]);
        int homeBefore = before.Region(gate);
        int homeAfter = after.Region(gate);
        return Zone.Containers.Where(c => before.Region(c.UsePoint) == homeBefore && !older.Any(b => b.Grow(4f).HasPoint(c.UsePoint))).All(c => after.Region(c.UsePoint) == homeAfter && !own.Any(b => b.Grow(4f).HasPoint(c.UsePoint)));
    }

    private static List<Rect2> BlocksOf(EncounterPlan plan)
        => [.. EncounterBlockers.Of(plan, new EncounterState(plan, [])), .. EncounterBlockers.Of(plan, new EncounterState(plan, [$"{plan.Key}:open", $"{plan.Key}:switch", plan.Key]))];

    private bool Blocking(Vector2 point, float marginX, float marginY)
    {
        foreach ((float otherX, float otherY, float half) in solid.Value)
        {
            if (Math.Abs(otherX - point.X) < half + marginX && Math.Abs(otherY - point.Y) < marginY)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether a whole body can stand at a point with a few pixels of room around it, so it is never in a slot the navigation grid cannot route through.</summary>
    public bool Clear(Vector2 point)
        => Zone.CanStandBody(point, true) && Zone.CanStandBody(point + new Vector2(3f, 0f), true) && Zone.CanStandBody(point - new Vector2(3f, 0f), true) && Zone.CanStandBody(point + new Vector2(0f, 3f), true) && Zone.CanStandBody(point - new Vector2(0f, 3f), true);

    /// <summary>Returns whether nothing on the street would hide an accepted plan or sit in the middle of it: no searchable container within reach of its pieces, and no tall prop standing just in front of them.</summary>
    public bool Roomy(EncounterPlan plan)
    {
        float left = plan.Points.Values.Min(p => p.X) - 14f;
        float right = plan.Points.Values.Max(p => p.X) + 14f;
        if (Zone.Containers.Any(c => c.UsePoint.X > left && c.UsePoint.X < right && Math.Abs(c.UsePoint.Y - plan.Anchor.Y) < 30f))
        {
            return false;
        }

        return !Zone.StreetProps.Any(p =>
        {
            StreetPropDef def = StreetPropCatalog.Get(p.Id);
            float half = def.Width / 2f;
            return def.Height >= 28 && p.Position.Y > plan.Anchor.Y - 4f && p.Position.Y < plan.Anchor.Y + 28f && p.Position.X + half > left + 10f && p.Position.X - half < right - 10f;
        });
    }
}
