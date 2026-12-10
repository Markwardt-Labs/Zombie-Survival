namespace Markwardt.ZombieSurvival;

/// <summary>A sweep of broken glass on the pavement or the road that crunches underfoot.</summary>
public sealed record GlassPatch
{
    public required int Id { get; init; }

    public required int Zone { get; init; }

    /// <summary>Gets the middle of the patch.</summary>
    public required Vector2 Position { get; init; }

    /// <summary>Gets half the width of the patch.</summary>
    public required float HalfWidth { get; init; }

    /// <summary>Gets the number its look is drawn from.</summary>
    public required int Seed { get; init; }
}
