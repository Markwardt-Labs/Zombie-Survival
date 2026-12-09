namespace Markwardt.ZombieSurvival;

/// <summary>One place players can be: a street strip, the manor yard or a single room. Everything in it uses its own coordinates.</summary>
public sealed class ZoneInfo
{
    public static readonly int WallHeight = 96;

    public static readonly int FloorTop = 96;

    /// <summary>The thickness of the drawn outer side walls of a floor, and the x where its walkable ground begins.</summary>
    public static readonly float SideWall = 14f;

    /// <summary>The height of the front wall strip at the bottom of a floor.</summary>
    public static readonly float FrontWall = 14f;

    /// <summary>How far a foot stays from the face of an outer side wall, so a body never overlaps the wall it stands beside.</summary>
    public static readonly float FootInset = 6f;

    /// <summary>Half the thickness of the blocker of a partition wall running front to back: the drawn wall is 12 px (6 px each side) and a foot stays as far from its face as <see cref="FootInset"/>.</summary>
    public static readonly float PartitionHalf = 12f;

    /// <summary>Returns the walkable floor rectangle of a floor with a width and a depth below the back wall: it keeps a foot <see cref="FootInset"/> clear of the outer side walls and 4 px clear of the front wall strip.</summary>
    public static Rect2 RoomFloor(float width, float depth)
        => new(SideWall + FootInset, FloorTop + 6, width - (2f * (SideWall + FootInset)), depth - 10);

    /// <summary>Half the width of a standing body: a mover keeps this far from the side of every prop, so its sprite never overlaps the side of one. It equals <see cref="FootInset"/>, which already keeps a foot this far from walls.</summary>
    public static readonly float BodyHalfWidth = 6f;

    /// <summary>Half the depth of the foot box of a body, the margin kept in front of and behind a prop.</summary>
    public static readonly float BodyHalfDepth = 3f;

    public required int Id { get; init; }

    public required ZoneKind Kind { get; init; }

    public required float Width { get; init; }

    public required float Height { get; init; }

    public required Rect2 Floor { get; init; }

    public string Name { get; set; } = string.Empty;

    public int Seed { get; init; }

    public int BuildingId { get; init; } = -1;

    public int StreetIndex { get; init; } = -1;

    /// <summary>Gets or sets the district the zone belongs to; rooms take the district of their building's street.</summary>
    public District District { get; set; } = District.Suburbs;

    /// <summary>Gets or sets how the zone is reached: the access type of its district, which for a tunnel is the way it is crossed.</summary>
    public AccessType Access { get; set; } = AccessType.Street;

    public RoomType RoomType { get; init; } = RoomType.Hall;

    /// <summary>Gets or sets the storey of a room in its building, with 0 for the ground floor.</summary>
    public int Level { get; set; }

    /// <summary>Gets the rooms of a floor, the back row from left to right and then the front row. Rooms of one floor are one zone, so walking between them never teleports.</summary>
    public List<RoomSection> Sections { get; } = [];

    /// <summary>Gets the gaps in the partition walls between the rooms of this floor, both the walls running front to back and the ones running side to side.</summary>
    public List<Doorway> Doorways { get; } = [];

    public List<GateInfo> Gates { get; } = [];

    public List<Rect2> Blockers { get; } = [];

    public List<StreetProp> StreetProps { get; } = [];

    /// <summary>Gets the x span and kind of every building along a street, which props that need a matching building behind them (graves, playgrounds) read.</summary>
    public List<(float X0, float X1, BuildingType Type)> Frontage { get; } = [];

    /// <summary>Gets the names of the district set pieces placed in the street, in the order they were placed.</summary>
    public List<string> SetPieces { get; } = [];

    /// <summary>Gets the names of the small scenes the round thirteen pass built in a tunnel (a collapsed section, a refugee camp and so on), in the order they were placed.</summary>
    public List<string> UndergroundScenes { get; } = [];

    /// <summary>Gets the props the last street pass (<see cref="CityMap"/> coverage) added, which the older passes did not place.</summary>
    public List<StreetProp> CoverageProps { get; } = [];

    /// <summary>Gets the windows in the outside walls of a room.</summary>
    public List<WindowInfo> Windows { get; } = [];

    public List<PlacedProp> Props { get; } = [];

    public List<ContainerInfo> Containers { get; } = [];

    public bool IsRoom => Kind == ZoneKind.Room;

    public bool IsOutdoors => Kind != ZoneKind.Room;

    /// <summary>Gets whether the zone is the roof of a building.</summary>
    public bool IsRoof => Kind == ZoneKind.Roof;

    /// <summary>Gets whether the zone keeps its scenery and searchable pieces as <see cref="StreetProps"/>, which streets, tunnels and roofs do.</summary>
    public bool HasStreetProps => IsStreetLike || IsRoof;

    /// <summary>Gets whether the zone is a horizontal strip walked sideways, a street or a tunnel, where zombies roam and hordes spawn.</summary>
    public bool IsStreetLike => Kind is ZoneKind.Street or ZoneKind.Tunnel;

    /// <summary>Returns the room that covers an x of a floor, or null for zones without rooms.</summary>
    public RoomSection? SectionAt(float x)
        => Sections.Count == 0 ? null : Sections.FirstOrDefault(s => x >= s.X0 && x < s.X1) ?? (x < 0 ? Sections[0] : Sections[^1]);

    /// <summary>Returns the room that covers a point of a floor, or null for zones without rooms.</summary>
    public RoomSection? SectionAt(float x, float y)
        => Sections.Count == 0 ? null : Sections.FirstOrDefault(s => x >= s.X0 && x < s.X1 && y >= s.Y0 && y < s.Y1) ?? SectionAt(x);

    /// <summary>Adds a partition wall at an x with a doorway, as blockers on both sides of the gap. It runs the whole depth of the floor unless a stretch is given.</summary>
    public void AddPartition(float x, float doorwayY, float halfWidth, float? from = null, float? to = null)
    {
        float top = from ?? Floor.Position.Y;
        float bottom = to ?? Floor.End.Y;
        Doorways.Add(new Doorway(x, doorwayY, halfWidth, false, top, bottom));
        if (doorwayY - halfWidth > top)
        {
            Blockers.Add(new Rect2(x - PartitionHalf, top, PartitionHalf * 2f, doorwayY - halfWidth - top));
        }

        if (doorwayY + halfWidth < bottom)
        {
            Blockers.Add(new Rect2(x - PartitionHalf, doorwayY + halfWidth, PartitionHalf * 2f, bottom - doorwayY - halfWidth));
        }
    }

    /// <summary>Adds a partition wall running side to side at a y between two rooms, with a doorway, as blockers on both sides of the gap.</summary>
    public void AddCrossPartition(float y, float x0, float x1, float doorwayX, float halfWidth)
    {
        Doorways.Add(new Doorway(doorwayX, y, halfWidth, true, x0, x1));
        if (doorwayX - halfWidth > x0)
        {
            Blockers.Add(new Rect2(x0, y - 5f, doorwayX - halfWidth - x0, 10f + Colliders.FrontMargin));
        }

        if (doorwayX + halfWidth < x1)
        {
            Blockers.Add(new Rect2(doorwayX + halfWidth, y - 5f, x1 - doorwayX - halfWidth, 10f + Colliders.FrontMargin));
        }
    }

    /// <summary>Returns the ground a body may not stand on because of a blocker: it is widened by <see cref="BodyHalfWidth"/> on each side and <see cref="BodyHalfDepth"/> in front and behind. A partition wall (12 px drawn, 24 px blocker) therefore keeps a foot 18 px from its middle and the whole body clear of the drawn wall and its posts.</summary>
    public Rect2 BodyReach(Rect2 blocker)
        => blocker.GrowIndividual(BodyHalfWidth, BodyHalfDepth, BodyHalfWidth, BodyHalfDepth);

    /// <summary>Returns how deep a point is inside ground a body may not stand on, or 0 when the body fits there. The depth is the shortest way out of the worst blocker.</summary>
    public float BodyPenetration(Vector2 point, bool ignoreDoors = false)
    {
        float worst = 0f;
        foreach (Rect2 blocker in Blockers)
        {
            worst = Math.Max(worst, Depth(BodyReach(blocker), point));
        }

        if (!ignoreDoors && DoorShut != null)
        {
            foreach (Doorway doorway in Doorways)
            {
                if (doorway.DoorId >= 0 && DoorShut(doorway.DoorId))
                {
                    worst = Math.Max(worst, Depth(BodyReach(doorway.Block), point));
                }
            }
        }

        return worst;
    }

    /// <summary>Returns whether a whole body, not only its foot, can stand at a point.</summary>
    public bool CanStandBody(Vector2 point, bool ignoreDoors = false)
        => Floor.HasPoint(point) && BodyPenetration(point, ignoreDoors) <= 0f;

    /// <summary>Returns whether a body may step from a point to another: it may stand at the end, or it already overlaps a prop (it spawned there or the prop moved) and the step does not go deeper in, so it can always walk out.</summary>
    public bool CanMoveBody(Vector2 from, Vector2 to, bool ignoreDoors = false)
    {
        if (!Floor.HasPoint(to))
        {
            return false;
        }

        float after = BodyPenetration(to, ignoreDoors);
        return after <= 0f || after <= BodyPenetration(from, ignoreDoors);
    }

    /// <summary>Returns whether a straight walk of a body between two points is free. Only the blockers whose reach touches the box around the walk are looked at, so a long walk across a street with hundreds of props costs a handful of tests per step instead of hundreds.</summary>
    public bool BodyLineClear(Vector2 from, Vector2 to, bool ignoreDoors = false)
    {
        int steps = Math.Max(1, (int)(from.DistanceTo(to) / 5f));
        List<Rect2> reaches = ReachNear(from, to, ignoreDoors);
        Vector2 last = from;
        for (int i = 1; i <= steps; i++)
        {
            Vector2 next = from.Lerp(to, i / (float)steps);
            if (!Floor.HasPoint(next))
            {
                return false;
            }

            float after = Penetration(reaches, next);
            if (after > 0f && after > Penetration(reaches, last))
            {
                return false;
            }

            last = next;
        }

        return true;
    }

    // The body reach of every blocker, and of every shut door, that touches the box around a walk. The others cannot be touched by any step of it. The list is reused by the calling thread.
    private List<Rect2> ReachNear(Vector2 from, Vector2 to, bool ignoreDoors)
    {
        List<Rect2> reaches = nearReaches ??= [];
        reaches.Clear();
        Rect2 box = new(new Vector2(Math.Min(from.X, to.X), Math.Min(from.Y, to.Y)), Vector2.Zero);
        box = box.Expand(new Vector2(Math.Max(from.X, to.X), Math.Max(from.Y, to.Y)));
        foreach (Rect2 blocker in Blockers)
        {
            Rect2 reach = BodyReach(blocker);
            if (Touches(reach, box))
            {
                reaches.Add(reach);
            }
        }

        if (!ignoreDoors && DoorShut != null)
        {
            foreach (Doorway doorway in Doorways)
            {
                if (doorway.DoorId >= 0 && DoorShut(doorway.DoorId))
                {
                    Rect2 reach = BodyReach(doorway.Block);
                    if (Touches(reach, box))
                    {
                        reaches.Add(reach);
                    }
                }
            }
        }

        return reaches;
    }

    [ThreadStatic]
    private static List<Rect2>? nearReaches;

    private static bool Touches(Rect2 a, Rect2 b)
        => a.Position.X <= b.End.X && a.End.X >= b.Position.X && a.Position.Y <= b.End.Y && a.End.Y >= b.Position.Y;

    private static float Penetration(List<Rect2> reaches, Vector2 point)
    {
        float worst = 0f;
        foreach (Rect2 reach in reaches)
        {
            worst = Math.Max(worst, Depth(reach, point));
        }

        return worst;
    }

    private static float Depth(Rect2 rect, Vector2 point)
        => rect.HasPoint(point) ? Math.Min(Math.Min(point.X - rect.Position.X, rect.End.X - point.X), Math.Min(point.Y - rect.Position.Y, rect.End.Y - point.Y)) + 0.001f : 0f;

    /// <summary>Gets or sets how the world tells whether the door of a doorway is shut. Without it every doorway is open.</summary>
    public Func<int, bool>? DoorShut { get; set; }

    /// <summary>Returns whether a point can be stood on. Shut doors in doorways block unless they are ignored, as they are when planning routes.</summary>
    public bool CanStand(Vector2 point, bool ignoreDoors = false)
    {
        if (!Floor.HasPoint(point))
        {
            return false;
        }

        if (!ignoreDoors && DoorShut != null)
        {
            foreach (Doorway doorway in Doorways)
            {
                if (doorway.DoorId >= 0 && doorway.Block.HasPoint(point) && DoorShut(doorway.DoorId))
                {
                    return false;
                }
            }
        }

        foreach (Rect2 rect in Blockers)
        {
            if (rect.HasPoint(point))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Returns whether a straight walk between two points is free. Only the blockers that touch the box around the walk are tested at each step.</summary>
    public bool LineClear(Vector2 from, Vector2 to, bool ignoreDoors = false)
    {
        int steps = Math.Max(1, (int)(from.DistanceTo(to) / 5f));
        List<Rect2> near = StandNear(from, to);
        for (int i = 1; i <= steps; i++)
        {
            Vector2 point = from.Lerp(to, i / (float)steps);
            if (!Floor.HasPoint(point))
            {
                return false;
            }

            if (!ignoreDoors && DoorShut != null && DoorShutAt(point))
            {
                return false;
            }

            foreach (Rect2 rect in near)
            {
                if (rect.HasPoint(point))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool DoorShutAt(Vector2 point)
    {
        foreach (Doorway doorway in Doorways)
        {
            if (doorway.DoorId >= 0 && doorway.Block.HasPoint(point) && DoorShut!(doorway.DoorId))
            {
                return true;
            }
        }

        return false;
    }

    // The blockers that touch the box around a walk.
    private List<Rect2> StandNear(Vector2 from, Vector2 to)
    {
        List<Rect2> near = nearReaches ??= [];
        near.Clear();
        Rect2 box = new(new Vector2(Math.Min(from.X, to.X), Math.Min(from.Y, to.Y)), Vector2.Zero);
        box = box.Expand(new Vector2(Math.Max(from.X, to.X), Math.Max(from.Y, to.Y)));
        foreach (Rect2 blocker in Blockers)
        {
            if (Touches(blocker, box))
            {
                near.Add(blocker);
            }
        }

        return near;
    }

    /// <summary>Gets the spot just inside the edge where a gate is.</summary>
    public Vector2 Standing(GateInfo gate)
        => gate.Side switch
        {
            GateSide.North => new Vector2(gate.Position, Floor.Position.Y + 3),
            GateSide.South => new Vector2(gate.Position, Floor.End.Y - 3),
            GateSide.West => new Vector2(Floor.Position.X + 3, gate.Position),
            _ => new Vector2(Floor.End.X - 3, gate.Position),
        };

    /// <summary>Gets where someone arriving through a gate is put.</summary>
    public Vector2 Arrival(GateInfo gate)
        => Standing(gate) + (gate.Side.Inward * 14f);

    /// <summary>Returns whether a point is pressed against a gate, close enough to walk through it.</summary>
    public bool AtGate(GateInfo gate, Vector2 point)
        => Near(gate, point, gate.HalfWidth + 6f, 7f);

    /// <summary>Returns whether a point is close enough to a gate to use or fix its door.</summary>
    public bool NearGate(GateInfo gate, Vector2 point, float extra = 0f)
        => Near(gate, point, gate.HalfWidth + 16f, 24f + extra);

    private bool Near(GateInfo gate, Vector2 point, float along, float across)
    {
        Vector2 standing = Standing(gate);
        return gate.Side.IsHorizontalEdge
            ? Math.Abs(point.X - gate.Position) <= along && Math.Abs(point.Y - standing.Y) <= across
            : Math.Abs(point.Y - gate.Position) <= along && Math.Abs(point.X - standing.X) <= across;
    }

    /// <summary>Returns the nearest point a whole body can stand on to a wanted one, searching outward in rings of 2 px up to a radius, or null when none is found. The same on every peer.</summary>
    public Vector2? NearestStandable(Vector2 wanted, float radius = 80f)
    {
        if (CanStandBody(wanted))
        {
            return wanted;
        }

        for (float ring = 2f; ring <= radius; ring += 2f)
        {
            Vector2? best = null;
            float bestDistance = float.MaxValue;
            for (float dy = -ring; dy <= ring; dy += 2f)
            {
                for (float dx = -ring; dx <= ring; dx += 2f)
                {
                    if (Math.Max(Math.Abs(dx), Math.Abs(dy)) < ring)
                    {
                        continue;
                    }

                    Vector2 point = wanted + new Vector2(dx, dy);
                    float distance = point.DistanceSquaredTo(wanted);
                    if (distance < bestDistance && CanStandBody(point))
                    {
                        best = point;
                        bestDistance = distance;
                    }
                }
            }

            if (best != null)
            {
                return best;
            }
        }

        return null;
    }

    /// <summary>Finds a free point with x in a range, or null when none is found.</summary>
    public Vector2? FreePoint(SeededRandom random, float x0, float x1)
    {
        for (int attempt = 0; attempt < 40; attempt++)
        {
            Vector2 point = new(random.Range(x0, x1), random.Range(Floor.Position.Y + 12, Floor.End.Y - 6));
            if (CanStandBody(point))
            {
                return point;
            }
        }

        return null;
    }
}
