namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced form of <see cref="GardenState"/>.</summary>
public sealed record GardenData
{
    /// <summary>Gets the boxes that stand.</summary>
    public List<PlanterSave> Planters { get; init; } = [];

    /// <summary>Gets the number the next box takes.</summary>
    public int NextId { get; init; } = 1;
}

/// <summary>The stored form of one planter box.</summary>
public sealed record PlanterSave
{
    public int Id { get; init; }

    public int Zone { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public string Owner { get; init; } = string.Empty;

    public int Crop { get; init; }

    public float Grown { get; init; }

    public float Water { get; init; }

    public int Harvests { get; init; }

    public bool Knocked { get; init; }
}
