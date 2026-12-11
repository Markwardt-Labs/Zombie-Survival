namespace Markwardt.ZombieSurvival;

/// <summary>A painted building front and where its door is.</summary>
public sealed record FacadeInfo
{
    /// <summary>Gets the painted facade, whose texture is made on first use.</summary>
    public required FacadeResult Painted { get; init; }

    /// <summary>Gets the texture, made on first use; call it on the main thread.</summary>
    public Texture2D Texture => Painted.Texture;

    /// <summary>Gets the width in pixels, known without making the texture.</summary>
    public int Width => Painted.Size.X;

    /// <summary>Gets the height in pixels, known without making the texture.</summary>
    public int Height => Painted.Size.Y;

    public required int DoorCenterX { get; init; }

    public required int DoorWidth { get; init; }

    public required string Name { get; init; }

    /// <summary>Gets the leaf of the front door in the texture.</summary>
    public Rect2I DoorOpening { get; init; }

    /// <summary>Gets the sign board of the name in the texture, or an empty rectangle.</summary>
    public Rect2I SignArea { get; init; }

    /// <summary>Gets the house number plate in the texture, or an empty rectangle.</summary>
    public Rect2I NumberPlate { get; init; }

    /// <summary>Gets where words and tags are sprayed on the wall.</summary>
    public IReadOnlyList<Rect2I> Tags { get; init; } = [];

    /// <summary>Gets the windows of the facade with the storey each is on.</summary>
    public IReadOnlyList<FacadeOpening> Openings { get; init; } = [];

    /// <summary>Gets the number of storeys the facade shows.</summary>
    public int Floors { get; init; } = 1;

    /// <summary>Gets the measured roof line of the finished picture.</summary>
    public RoofLine? Roof { get; init; }

    /// <summary>Gets the things painted on the roof.</summary>
    public IReadOnlyList<RoofItem> RoofItems { get; init; } = [];
}
