namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced form of <see cref="ForageState"/>.</summary>
public sealed record ForageData
{
    /// <summary>Gets the game second each picked plant site is ready again, by site id.</summary>
    public Dictionary<int, double> Picked { get; init; } = [];

    /// <summary>Gets the ids of the wrecks that were stripped.</summary>
    public List<int> Stripped { get; init; } = [];

    /// <summary>Gets the units of water each barrel holds, by site id.</summary>
    public Dictionary<int, int> Barrels { get; init; } = [];

    public List<SnareSave> Snares { get; init; } = [];

    /// <summary>Gets the fish caught in all.</summary>
    public int Fish { get; init; }

    /// <summary>Gets the times something was gathered: plants, wrecks, barrels and snares.</summary>
    public int Gathered { get; init; }

    public int NextSnare { get; init; } = 1;
}

/// <summary>The stored form of one snare.</summary>
public sealed record SnareSave
{
    public int Id { get; init; }

    public int Zone { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public string Owner { get; init; } = string.Empty;

    public double SetAt { get; init; }

    public int Checks { get; init; }
}
