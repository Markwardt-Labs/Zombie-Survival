namespace Markwardt.ZombieSurvival;

/// <summary>A five tone material ramp from highlight to deep shadow.</summary>
internal readonly record struct InteriorMat(Color Hi, Color Light, Color Mid, Color Dark, Color Deep)
{
    /// <summary>Builds a ramp around a base color, warm highlights and cool shadows.</summary>
    public static InteriorMat From(Color baseColor)
        => new(baseColor.Highlighted(0.38f), baseColor.Highlighted(0.16f), baseColor, baseColor.Shadowed(0.24f), baseColor.Shadowed(0.5f));

    /// <summary>Builds a ramp from a hex rgb value.</summary>
    public static InteriorMat Hex(int rgb)
        => From(InteriorPalette.Hex(rgb));
}
