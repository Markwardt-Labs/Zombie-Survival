namespace Markwardt.ZombieSurvival;

/// <summary>Five tones of one material, from the deepest shadow to a glint, lit from the upper left.</summary>
internal readonly record struct StreetRamp(Color Deep, Color Dark, Color Mid, Color Light, Color Glint)
{
    public static StreetRamp Of(Color mid)
        => new(mid.Shadowed(0.55f), mid.Shadowed(0.3f), mid, mid.Highlighted(0.2f), mid.Highlighted(0.42f));

    public static StreetRamp Leafy(Color mid)
        => new(mid.Shadowed(0.62f), mid.Shadowed(0.4f), mid, mid.Highlighted(0.3f), mid.Highlighted(0.52f));

    public static StreetRamp Hex(int rgb)
        => Of(StreetPalette.Hex(rgb));
}
