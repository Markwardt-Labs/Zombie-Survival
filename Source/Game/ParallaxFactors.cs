namespace Markwardt.ZombieSurvival;

/// <summary>How much of the camera's movement each background layer follows: zero stays on the screen, one moves with the street. Nearer layers follow more.</summary>
public static class ParallaxFactors
{
    /// <summary>Gets the factor of the backdrop with the stars, sun and moon.</summary>
    public static readonly float Backdrop = 0f;

    /// <summary>Gets the factor of the clouds, which drift very slightly.</summary>
    public static readonly float Clouds = 0.03f;

    /// <summary>Gets the factor of the far horizon (hills, ridge, sea line, far towers and smoke columns), between the clouds and the nearest painted skyline rank.</summary>
    public static readonly float Horizon = 0.045f;

    /// <summary>Gets the factors of the painted distant skyline ranks, far to near.</summary>
    public static readonly float[] Skyline = [0.06f, 0.12f, 0.18f];

    /// <summary>Gets the factors of the two ranks of towers, index 0 the near rank and 1 the far rank.</summary>
    public static readonly float[] Towers = [0.42f, 0.28f];
}
