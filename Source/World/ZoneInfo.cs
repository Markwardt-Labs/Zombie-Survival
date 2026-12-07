namespace Markwardt.ZombieSurvival;

/// <summary>One place players can be: a street strip, the manor yard or a single room. Everything in it uses its own coordinates.</summary>
public sealed class ZoneInfo
{
    public static readonly int WallHeight = 96;

    public static readonly int FloorTop = 96;

    public required int Id { get; init; }

    public required ZoneKind Kind { get; init; }

    public required float Width { get; init; }

    public required float Height { get; init; }

    public required Rect2 Floor { get; init; }

    public string Name { get; set; } = string.Empty;

    public int Seed { get; init; }

    public int BuildingId { get; init; } = -1;

    public int StreetIndex { get; init; } = -1;

    public RoomType RoomType { get; init; } = RoomType.Hall;

    /// <summary>Gets or sets the storey of a room in its building, with 0 for the ground floor.</summary>
    public int Level { get; set; }

    /// <summary>Gets the rooms of a floor from left to right. Rooms of one floor are one zone, so walking between them never teleports.</summary>
    public List<RoomSection> Sections { get; } = [];

    /// <summary>Gets the gaps in the partition walls between the rooms of this floor.</summary>
    public List<Doorway> Doorways { get; } = [];

    public List<GateInfo> Gates { get; } = [];

    public List<Rect2> Blockers { get; } = [];

    public List<StreetProp> StreetProps { get; } = [];

    /// <summary>Gets the windows in the outside walls of a room.</summary>
    public List<WindowInfo> Windows { get; } = [];

    public List<PlacedProp> Props { get; } = [];

    public List<ContainerInfo> Containers { get; } = [];

    public bool IsRoom => Kind == ZoneKind.Room;

    public bool IsOutdoors => Kind != ZoneKind.Room;

    /// <summary>Returns the room that covers an x of a floor, or null for zones without rooms.</summary>
    public RoomSection? SectionAt(float x)
        => Sections.Count == 0 ? null : Sections.FirstOrDefault(s => x >= s.X0 && x < s.X1) ?? (x < 0 ? Sections[0] : Sections[^1]);

    /// <summary>Adds a partition wall at an x with a doorway, as blockers on both sides of the gap.</summary>
    public void AddPartition(float x, float doorwayY, float halfWidth)
    {
        Doorways.Add(new Doorway(x, doorwayY, halfWidth));
        float top = Floor.Position.Y;
        float bottom = Floor.End.Y;
        if (doorwayY - halfWidth > top)
        {
            Blockers.Add(new Rect2(x - 5f, top, 10f, doorwayY - halfWidth - top));
        }

        if (doorwayY + halfWidth < bottom)
        {
            Blockers.Add(new Rect2(x - 5f, doorwayY + halfWidth, 10f, bottom - doorwayY - halfWidth));
        }
    }

    /// <summary>Returns whether a point can be stood on.</summary>
    public bool CanStand(Vector2 point)
    {
        if (!Floor.HasPoint(point))
        {
            return false;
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

    /// <summary>Returns whether a straight walk between two points is free.</summary>
    public bool LineClear(Vector2 from, Vector2 to)
    {
        int steps = Math.Max(1, (int)(from.DistanceTo(to) / 5f));
        for (int i = 1; i <= steps; i++)
        {
            if (!CanStand(from.Lerp(to, i / (float)steps)))
            {
                return false;
            }
        }

        return true;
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
    public bool NearGate(GateInfo gate, Vector2 point)
        => Near(gate, point, gate.HalfWidth + 16f, 24f);

    private bool Near(GateInfo gate, Vector2 point, float along, float across)
    {
        Vector2 standing = Standing(gate);
        return gate.Side.IsHorizontalEdge
            ? Math.Abs(point.X - gate.Position) <= along && Math.Abs(point.Y - standing.Y) <= across
            : Math.Abs(point.Y - gate.Position) <= along && Math.Abs(point.X - standing.X) <= across;
    }

    /// <summary>Finds a free point with x in a range, or null when none is found.</summary>
    public Vector2? FreePoint(SeededRandom random, float x0, float x1)
    {
        for (int attempt = 0; attempt < 40; attempt++)
        {
            Vector2 point = new(random.Range(x0, x1), random.Range(Floor.Position.Y + 12, Floor.End.Y - 6));
            if (CanStand(point))
            {
                return point;
            }
        }

        return null;
    }
}
