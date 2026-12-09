namespace Markwardt.ZombieSurvival;

/// <summary>One placed outdoor prop.</summary>
public sealed record StreetProp
{
    public required string Id { get; init; }

    public required Vector2 Position { get; init; }

    public required int Seed { get; init; }

    /// <summary>Gets or sets whether the figure is drawn mirrored; props with lettering never are (<see cref="PropLettering"/>).</summary>
    public bool Flip
    {
        get => flip && PropLettering.CanFlipStreet(Id);
        init => flip = value;
    }

    private readonly bool flip;
}
