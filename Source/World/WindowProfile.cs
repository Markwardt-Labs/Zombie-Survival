namespace Markwardt.ZombieSurvival;

/// <summary>How likely and how large the windows are in each outside wall of a kind of room: 0 for never, 1 for always.</summary>
public sealed record WindowProfile
{
    /// <summary>Gets the chance and count weight for the back (north) wall.</summary>
    public float Back { get; init; }

    public WindowKind BackKind { get; init; } = WindowKind.Medium;

    /// <summary>Gets the chance and count weight for the front (south) wall.</summary>
    public float Front { get; init; }

    public WindowKind FrontKind { get; init; } = WindowKind.Medium;

    /// <summary>Gets the chance of a window in each side (east or west) wall.</summary>
    public float Side { get; init; }

    public WindowKind SideKind { get; init; } = WindowKind.Medium;

    public bool Stained { get; init; }

    public bool Barred { get; init; }
}
