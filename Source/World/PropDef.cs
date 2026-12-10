namespace Markwardt.ZombieSurvival;

/// <summary>Description of one piece of furniture or decoration that can appear inside a building.</summary>
public sealed record PropDef
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required int Width { get; init; }

    public required int Height { get; init; }

    public required int FootDepth { get; init; }

    public required PropPlacement Placement { get; init; }

    public required RoomType[] Rooms { get; init; }

    public ContainerKind Container { get; init; }

    /// <summary>Gets whether a person fits inside or under this piece and can hide in it (a closet, locker, bed, booth or big crate), unless the generator made this very piece searchable. It is the only source of <see cref="Shelters.IsInterior"/>.</summary>
    public bool Hiding { get; init; }

    public bool Blocks { get; init; } = true;

    public int WallHeight { get; init; }

    /// <summary>Gets whether a player can hide in this prop.</summary>
    public bool Shelter => Hiding;

    /// <summary>Gets whether this is a heavy piece of plain furniture that a player can slowly push against a door: large, blocking, not searchable, not a hiding place and not a room scene, which stays as it was left.</summary>
    public bool Pushable => Blocks && Container == ContainerKind.None && !Hiding && Placement is PropPlacement.Back or PropPlacement.Floor && Width >= 30 && Height >= 26 && !Id.StartsWith("manor_", StringComparison.Ordinal) && !Id.StartsWith("scene_", StringComparison.Ordinal);
}
