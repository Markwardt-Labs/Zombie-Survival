namespace Markwardt.ZombieSurvival;

/// <summary>Two ranks of crisp, hazy towers standing behind the street's buildings, so the gaps above low roofs show a dense city instead of empty sky. Drawn in grey and tinted by the time of day like the sky; the far rank scrolls slower than the near one.</summary>
public sealed partial class SkylineView : Node2D
{
    // Night, dawn, day and dusk. Away from the day the towers stay close to the dark of the painted skyline behind them.
    private static readonly Color[] haze =
    [
        new(0.09f, 0.11f, 0.2f),
        new(0.4f, 0.34f, 0.46f),
        new(0.62f, 0.7f, 0.82f),
        new(0.26f, 0.21f, 0.34f),
    ];

    // The near towers are painted lighter than the far ones, which reads well against the bright sky of the day only.
    private static readonly float[] nearShade = [0.72f, 0.7f, 1f, 0.68f];

    private readonly List<SkylineRank> ranks = [];

    public SkylineView(float width, int seed, District district)
    {
        ZIndex = -3;
        TextureFilter = TextureFilterEnum.Nearest;
        for (int rank = ParallaxFactors.Towers.Length - 1; rank >= 0; rank--)
        {
            SkylineRank node = new(width, seed, rank, ParallaxFactors.Towers[rank], district);
            ranks.Add(node);
            AddChild(node);
        }
    }

    /// <summary>Tints the towers for the time of day, dividing out the scene ambient like the sky does.</summary>
    public void Apply(DayCycle cycle, Color ambient, Color weather)
    {
        (SkyPhase a, SkyPhase b, float t) = cycle.Sky;
        Color tint = haze[(int)a].Lerp(haze[(int)b], t);
        Modulate = new Color(tint.R * weather.R / Math.Max(0.05f, ambient.R), tint.G * weather.G / Math.Max(0.05f, ambient.G), tint.B * weather.B / Math.Max(0.05f, ambient.B));
        float[] dark = [1f, 0.3f, 0f, 0.65f];
        float night = Mathf.Lerp(dark[(int)a], dark[(int)b], t);
        float near = NearShade(a, b, t);
        foreach (SkylineRank rank in ranks)
        {
            rank.SetNight(night, tint, near);
        }
    }

    /// <summary>Returns how much of its painted brightness the near rank keeps between two times of day: all of it by day, and less than the far rank has under a darker sky, so the nearest towers are never the palest.</summary>
    public static float NearShade(SkyPhase a, SkyPhase b, float t)
        => Mathf.Lerp(nearShade[(int)a], nearShade[(int)b], t);

    /// <summary>Scrolls every rank for the camera's centre x.</summary>
    public void Follow(float cameraX)
    {
        foreach (SkylineRank rank in ranks)
        {
            rank.Follow(cameraX);
        }
    }
}
