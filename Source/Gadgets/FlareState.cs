namespace Markwardt.ZombieSurvival;

/// <summary>A flare burning on the ground; every machine counts its seconds down by itself.</summary>
public sealed class FlareState
{
    public required int Id { get; init; }

    public required int Zone { get; init; }

    public required Vector2 Position { get; init; }

    /// <summary>Gets or sets the seconds the flare still burns.</summary>
    public float Left { get; set; }
}
