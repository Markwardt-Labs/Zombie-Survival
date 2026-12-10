namespace Markwardt.ZombieSurvival;

/// <summary>All animation frames of one figure, facing right, with the feet at <see cref="Feet"/>.</summary>
public sealed class FigureFrames
{
    public required Texture2D[] Idle { get; init; }

    public required Texture2D[] Walk { get; init; }

    public required Texture2D[] Attack { get; init; }

    public required Texture2D[] Hurt { get; init; }

    public required Texture2D[] Die { get; init; }

    public required Texture2D[] Sprint { get; init; }

    public required Texture2D[] Search { get; init; }

    public required int HitFrame { get; init; }

    public required Vector2 Feet { get; init; }

    /// <summary>Gets where the eye of a prowler sits in its frames; empty for every other figure.</summary>
    public EyeTrack Eyes { get; init; } = EyeTrack.None;
}
