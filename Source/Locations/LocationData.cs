namespace Markwardt.ZombieSurvival;

/// <summary>The saved form of <see cref="LocationBook"/>, kept with each player. It only ever grows.</summary>
public sealed record LocationData
{
    /// <summary>Gets the keys of the known locations in the order they were found.</summary>
    public List<string> Known { get; init; } = [];

    /// <summary>Gets the pity the player has built up from searches that found nothing.</summary>
    public float Pity { get; init; }

    /// <summary>Gets the key of the tracked location, or empty.</summary>
    public string Tracked { get; init; } = string.Empty;

    /// <summary>Gets the keys of the locations the player moved to the archive. A save from before the archive has none.</summary>
    public List<string> Archived { get; init; } = [];
}
