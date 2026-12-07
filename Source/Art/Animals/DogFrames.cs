namespace Markwardt.ZombieSurvival;

/// <summary>The painted frames of one breed of dog, all facing right and sharing one foot point.</summary>
public sealed class DogFrames
{
    public required Texture2D[] Idle { get; init; }

    public required Texture2D[] Walk { get; init; }

    public required Texture2D[] Sit { get; init; }

    public required Texture2D[] Bark { get; init; }

    public required Texture2D[] Bite { get; init; }

    public required Texture2D[] Down { get; init; }

    /// <summary>Gets the point of a frame that stands on the ground, in pixels from its top left.</summary>
    public Vector2 Feet { get; init; } = new(DogArt.FeetX, DogArt.FeetY);
}
