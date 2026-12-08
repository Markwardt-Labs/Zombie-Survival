namespace Markwardt.ZombieSurvival;

/// <summary>Two ranks of crisp, hazy towers standing behind the street's buildings, so the gaps above low roofs show a dense city instead of empty sky. Drawn in grey and tinted by the time of day like the sky; the far rank scrolls slower than the near one.</summary>
public sealed partial class SkylineView : Node2D
{
    private static readonly Color[] haze =
    [
        new(0.12f, 0.14f, 0.24f),
        new(0.56f, 0.48f, 0.6f),
        new(0.62f, 0.7f, 0.82f),
        new(0.46f, 0.38f, 0.52f),
    ];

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
        foreach (SkylineRank rank in ranks)
        {
            rank.SetNight(night, tint);
        }
    }

    /// <summary>Scrolls every rank for the camera's centre x.</summary>
    public void Follow(float cameraX)
    {
        foreach (SkylineRank rank in ranks)
        {
            rank.Follow(cameraX);
        }
    }
}
