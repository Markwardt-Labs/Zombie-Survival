namespace Markwardt.ZombieSurvival;

/// <summary>A piece of furniture placed inside a room.</summary>
public sealed record PlacedProp
{
    public required PropDef Def { get; init; }

    public required int Index { get; init; }

    public required float X { get; init; }

    public required float FootY { get; init; }

    public required int Seed { get; init; }

    /// <summary>Gets or sets whether the figure is drawn mirrored; props with lettering never are (<see cref="PropLettering"/>).</summary>
    public bool Flip
    {
        get => flip && PropLettering.CanFlipRoom(Def.Id);
        init => flip = value;
    }

    private readonly bool flip;

    public int ContainerId { get; init; } = -1;

    public int Special { get; init; }

    public Vector2 UsePoint { get; init; }
}
