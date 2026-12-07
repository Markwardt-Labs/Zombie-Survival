namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced form of <see cref="ProgressStats"/>.</summary>
public sealed record ProgressData
{
    /// <summary>Gets the metres walked by all players.</summary>
    public float Distance { get; init; }

    /// <summary>Gets the zombies put down by kind name.</summary>
    public Dictionary<string, int> Kinds { get; init; } = [];

    /// <summary>Gets the districts entered, as district numbers.</summary>
    public List<int> Districts { get; init; } = [];

    public int HostileKills { get; init; }

    public int Blockages { get; init; }

    public int Ambushes { get; init; }

    public int Raids { get; init; }

    public int NoHitHordes { get; init; }

    public int Nights { get; init; }

    public int Tunnels { get; init; }

    public int Deaths { get; init; }

    public int SafeDrinks { get; init; }

    public int BestParty { get; init; }

    /// <summary>Gets the seconds played, as the host counts them.</summary>
    public double PlaySeconds { get; init; }

    /// <summary>Gets the hints already shown.</summary>
    public List<string> Hints { get; init; } = [];
}
