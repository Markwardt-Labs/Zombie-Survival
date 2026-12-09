namespace Markwardt.ZombieSurvival;

/// <summary>A dark radial vignette texture, clear in the middle and near black at the edges, for screens that go dark like fading sight.</summary>
public static class HudVignette
{
    private static GradientTexture2D? texture;

    /// <summary>Gets the shared vignette texture.</summary>
    public static GradientTexture2D Texture()
    {
        if (texture == null)
        {
            Gradient gradient = new();
            gradient.SetColor(0, new Color(0f, 0f, 0f, 0f));
            gradient.SetColor(1, new Color(0f, 0f, 0f, 0.85f));
            gradient.SetOffset(0, 0.35f);
            texture = new GradientTexture2D { Gradient = gradient, Fill = GradientTexture2D.FillEnum.Radial, FillFrom = new Vector2(0.5f, 0.5f), FillTo = new Vector2(1f, 0.5f), Width = 128, Height = 128 };
        }

        return texture;
    }
}
