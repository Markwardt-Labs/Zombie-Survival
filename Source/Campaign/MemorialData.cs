namespace Markwardt.ZombieSurvival;

/// <summary>A place where a survivor of the crew or a player died, saved and sent to other players.</summary>
public sealed record MemorialData
{
    /// <summary>Gets the zone the memorial stands in.</summary>
    public int Zone { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    /// <summary>Gets the name of the dead.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the day they died.</summary>
    public int Day { get; init; }
}
