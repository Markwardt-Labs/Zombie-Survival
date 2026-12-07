namespace Markwardt.ZombieSurvival;

/// <summary>A searchable piece of furniture, numbered within its room.</summary>
public sealed record ContainerInfo
{
    public required int Id { get; init; }

    public required int PropIndex { get; init; }

    public required ContainerKind Kind { get; init; }

    public required string Name { get; init; }

    public required Vector2 UsePoint { get; init; }
}
