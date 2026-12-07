namespace Markwardt.ZombieSurvival;

/// <summary>The generated floor plan of one building's inside, in the building's own coordinates (back wall top at y 0).</summary>
public sealed class InteriorLayout
{
    public static readonly int WallHeight = 96;

    public static readonly int FloorTop = 96;

    public static readonly int FloorDepth = 124;

    private readonly List<Rect2> blockers = [];

    public required int Width { get; init; }

    public required bool IsManor { get; init; }

    public required float DoorX { get; init; }

    public List<RoomInfo> Rooms { get; } = [];

    public List<PlacedProp> Props { get; } = [];

    public List<PartitionInfo> Partitions { get; } = [];

    public List<ContainerInfo> Containers { get; } = [];

    /// <summary>Gets the rectangle the floor covers.</summary>
    public Rect2 Floor => new(8, FloorTop + 6, Width - 16, FloorDepth - 10);

    /// <summary>Gets the position just inside the exit door.</summary>
    public Vector2 DoorSpawn => new(DoorX, FloorTop + 16);

    /// <summary>Gets the blocking rectangles of furniture and walls.</summary>
    public IReadOnlyList<Rect2> Blockers => blockers;

    /// <summary>Returns whether a point can be stood on.</summary>
    public bool CanStand(Vector2 point)
    {
        if (!Floor.HasPoint(point))
        {
            return false;
        }

        foreach (Rect2 rect in blockers)
        {
            if (rect.HasPoint(point))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Adds a blocking rectangle.</summary>
    public void AddBlocker(Rect2 rect)
        => blockers.Add(rect);

    /// <summary>Finds a free point in a range of x, or null when none is found.</summary>
    public Vector2? FreePoint(SeededRandom random, float x0, float x1)
    {
        for (int attempt = 0; attempt < 40; attempt++)
        {
            Vector2 point = new(random.Range(x0, x1), random.Range(FloorTop + 14, FloorTop + FloorDepth - 10));
            if (CanStand(point))
            {
                return point;
            }
        }

        return null;
    }

    /// <summary>Returns the room that covers an x.</summary>
    public RoomInfo RoomAt(float x)
        => Rooms.FirstOrDefault(r => x >= r.X0 && x < r.X1) ?? Rooms[^1];
}
