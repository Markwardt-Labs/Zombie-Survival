namespace Markwardt.ZombieSurvival;

/// <summary>One building of the city: where it stands, what it is and how infested it is.</summary>
public sealed class BuildingInfo
{
    public required int Id { get; init; }

    public required BuildingType Type { get; init; }

    public required int Seed { get; init; }

    public required int Width { get; init; }

    public required int Ruin { get; init; }

    public required float CenterX { get; init; }

    public required float BaseY { get; init; }

    public required Infestation Infestation { get; init; }

    public required int Row { get; init; }

    /// <summary>Gets or sets the x of the front door in the street; set once the facade is painted.</summary>
    public float DoorX { get; set; }

    public int DoorWidth { get; set; } = 28;

    public string Name { get; set; } = string.Empty;

    public int Height { get; set; } = 150;

    public bool IsManor => Type == BuildingType.Manor;

    /// <summary>Gets the zone id players are in while inside this building.</summary>
    public int Zone => Id + 1;

    /// <summary>Gets the world position of the front door at street level.</summary>
    public Vector2 DoorPosition => new(DoorX, BaseY + 6);
}
