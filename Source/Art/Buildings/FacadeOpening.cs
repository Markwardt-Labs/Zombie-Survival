namespace Markwardt.ZombieSurvival;

/// <summary>A window painted on a facade, remembered so the rooms behind it can have the same windows.</summary>
public sealed record FacadeOpening
{
    /// <summary>Gets the x of the window center in the facade texture.</summary>
    public required int CenterX { get; init; }

    /// <summary>Gets the top of the window in the facade texture.</summary>
    public required int Top { get; init; }

    public required int Width { get; init; }

    public required int Height { get; init; }

    /// <summary>Gets whether it is a big shop display window.</summary>
    public bool Shop { get; init; }

    public bool Barred { get; init; }

    /// <summary>Gets whether its glass is smashed, so no lamp shows through it whole.</summary>
    public bool Broken { get; init; }

    public bool Stained { get; set; }

    /// <summary>Gets or sets the storey the window is on, with 0 for the ground floor.</summary>
    public int Floor { get; set; }
}
