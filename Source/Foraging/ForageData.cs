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

    /// <summary>Gets the heaviest of each kind of fish landed, which hang on the catch board.</summary>
    public List<CatchRecord> Records { get; init; } = [];

    /// <summary>Gets the groundbait floating on the ponds, by site id.</summary>
    public Dictionary<int, ChumSave> Chum { get; init; } = [];
}

/// <summary>The heaviest fish of one kind landed in a game and how many of the kind have been.</summary>
public sealed record CatchRecord
{
    /// <summary>Gets the kind, as its <see cref="CatchLook"/> number.</summary>
    public int Look { get; init; }

    /// <summary>Gets the weight of the heaviest one.</summary>
    public int Grams { get; init; }

    /// <summary>Gets who landed the heaviest one.</summary>
    public string Angler { get; init; } = string.Empty;

    /// <summary>Gets how many were landed.</summary>
    public int Count { get; init; }
}

/// <summary>A handful of groundbait floating on a pond.</summary>
public sealed record ChumSave
{
    /// <summary>Gets the item thrown in.</summary>
    public string Item { get; init; } = string.Empty;

    /// <summary>Gets the game second it has all sunk.</summary>
    public double Until { get; init; }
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
