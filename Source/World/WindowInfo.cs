namespace Markwardt.ZombieSurvival;

/// <summary>A window in an outside wall of a room that lets the light of the day in.</summary>
public sealed record WindowInfo
{
    /// <summary>Gets the wall the window is in.</summary>
    public required GateSide Side { get; init; }

    /// <summary>Gets where along the wall it is: x for north and south walls, y for east and west walls.</summary>
    public required float Position { get; init; }

    /// <summary>Gets the shape.</summary>
    public required WindowKind Kind { get; init; }

    /// <summary>Gets whether planks cover it, which lets only a little light through.</summary>
    public bool Boarded { get; init; }

    /// <summary>Gets whether it has stained glass.</summary>
    public bool Stained { get; init; }

    /// <summary>Gets whether it has iron bars.</summary>
    public bool Barred { get; init; }

    /// <summary>Gets a number that varies curtains and glass colors.</summary>
    public int Seed { get; init; }

    /// <summary>Gets the width of the opening along the wall in pixels.</summary>
    public float Width => Kind switch
    {
        WindowKind.Small => 16f,
        WindowKind.Medium => 26f,
        WindowKind.Wide => 46f,
        WindowKind.Tall => 22f,
        WindowKind.Slit => 40f,
        _ => 66f,
    };

    /// <summary>Gets the height of the opening in pixels.</summary>
    public float Height => Kind switch
    {
        WindowKind.Small => 20f,
        WindowKind.Medium => 34f,
        WindowKind.Wide => 30f,
        WindowKind.Tall => 58f,
        WindowKind.Slit => 10f,
        _ => 40f,
    };

    /// <summary>Gets how far the bottom of the opening is above the floor of the wall.</summary>
    public float Sill => Kind switch
    {
        WindowKind.Small => 40f,
        WindowKind.Medium => 30f,
        WindowKind.Wide => 30f,
        WindowKind.Tall => 18f,
        WindowKind.Slit => 66f,
        _ => 22f,
    };

    /// <summary>Gets how much light the window lets in compared with a medium one.</summary>
    public float Strength => (Kind switch
    {
        WindowKind.Small => 0.55f,
        WindowKind.Medium => 1f,
        WindowKind.Wide => 1.5f,
        WindowKind.Tall => 1.4f,
        WindowKind.Slit => 0.5f,
        _ => 1.9f,
    }) * (Boarded ? 0.3f : 1f);
}
