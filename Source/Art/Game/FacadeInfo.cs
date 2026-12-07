namespace Markwardt.ZombieSurvival;

/// <summary>A painted building front and where its door is.</summary>
public sealed record FacadeInfo
{
    public required Texture2D Texture { get; init; }

    public required int DoorCenterX { get; init; }

    public required int DoorWidth { get; init; }

    public required string Name { get; init; }
}
