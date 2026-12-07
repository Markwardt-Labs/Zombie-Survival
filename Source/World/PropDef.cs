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

    public bool Hiding { get; init; }

    public bool Blocks { get; init; } = true;

    public int WallHeight { get; init; }
}
