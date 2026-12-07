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

    /// <summary>Returns the font size to use for a base size.</summary>
    public static int FontSize(int size, bool large)
        => large ? size + LargeTextBonus : size;
}
