namespace Markwardt.ZombieSurvival;

/// <summary>One place of the city where something can be gathered, planned from the seed so every machine agrees.</summary>
public sealed record ForageSite
{
    /// <summary>Gets the id, unique in the city.</summary>
    public required int Id { get; init; }

    public required int Zone { get; init; }

    public required ForageKind Kind { get; init; }

    /// <summary>Gets the point on the ground the site stands on (its foot).</summary>
    public required Vector2 Position { get; init; }

    public required District District { get; init; }

    /// <summary>Gets what grows here, for a plant site.</summary>
    public PlantKind Plant { get; init; }

    /// <summary>Gets the index of the street prop, for a wreck.</summary>
    public int PropIndex { get; init; } = -1;

    /// <summary>Gets whether a pond is the pool of a burst water main, away from the Waterfront.</summary>
    public bool Flooded { get; init; }

    /// <summary>Gets half the width of the site.</summary>
    public float HalfWidth => Kind switch
    {
        ForageKind.Pond => 36f,
        ForageKind.Barrel => 9f,
        ForageKind.Wreck => 46f,
        _ => 18f,
    };

    /// <summary>Returns whether a point is close enough to use the site: beside it, or for a pond at its near edge.</summary>
    public bool Reaches(Vector2 point)
    {
        float dx = Math.Abs(point.X - Position.X);
        return Kind switch
        {
            ForageKind.Pond => dx <= HalfWidth + 6f && point.Y >= Position.Y - 4f && point.Y <= Position.Y + 24f,
            ForageKind.Wreck => dx <= HalfWidth + 14f && Math.Abs(point.Y - Position.Y) <= 26f,
            _ => dx <= HalfWidth + 12f && Math.Abs(point.Y - Position.Y) <= 18f,
        };
    }
}
