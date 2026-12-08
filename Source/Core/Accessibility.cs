namespace Markwardt.ZombieSurvival;

/// <summary>Pure rules behind the accessibility settings.</summary>
public static class Accessibility
{
    /// <summary>How much of a colored screen flash is left when flashing is reduced.</summary>
    public static readonly float ReducedFlashAlpha = 0.4f;

    /// <summary>The extra font size the larger text option adds.</summary>
    public static readonly int LargeTextBonus = 2;

    /// <summary>Returns the flash to show: unchanged normally; with reduced flashing a white flash is dropped and a colored one is weakened.</summary>
    public static Color Flash(Color color, bool reduce)
    {
        if (!reduce)
        {
            return color;
        }

        bool white = Math.Min(color.R, Math.Min(color.G, color.B)) >= 0.8f;
        return white ? new Color(color.R, color.G, color.B, 0f) : new Color(color.R, color.G, color.B, color.A * ReducedFlashAlpha);
    }

    /// <summary>How much of the darkness a lightning flash lifts when flashing is reduced.</summary>
    public static readonly float ReducedLightning = 0.25f;

    /// <summary>Returns the factor the weather darkness is multiplied by during a lightning flash: one when there is none, zero at the peak of a full flash. <paramref name="remaining"/> counts down from <paramref name="length"/>; with reduced flashing the peak only lifts a quarter of the darkness.</summary>
    public static float Lightning(float remaining, float length, bool reduce)
    {
        float strength = Math.Clamp(remaining / Math.Max(0.001f, length), 0f, 1f);
        return 1f - (strength * (reduce ? ReducedLightning : 1f));
    }

    /// <summary>Returns the font size to use for a base size.</summary>
    public static int FontSize(int size, bool large)
        => large ? size + LargeTextBonus : size;
}
