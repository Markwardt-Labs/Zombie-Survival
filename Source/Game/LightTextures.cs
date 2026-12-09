namespace Markwardt.ZombieSurvival;

/// <summary>Soft light shapes painted at run time for the 2D lights.</summary>
public static class LightTextures
{
    private static ImageTexture? radial;

    private static ImageTexture? aura;

    /// <summary>Gets a round light that fades smoothly from the center to the edge of a 128 pixel square.</summary>
    public static Texture2D Radial => radial ??= Paint(128, (x, y) =>
    {
        float d = MathF.Sqrt((x * x) + (y * y));
        return Falloff(d);
    });

    /// <summary>Gets the wide round light of a flashlight, bright around its holder and fading smoothly to the edge of a 256 pixel square.</summary>
    public static Texture2D Aura => aura ??= Paint(256, (x, y) => AuraLevel(MathF.Sqrt((x * x) + (y * y))));

    /// <summary>Returns how bright the flashlight is at a distance from the middle, where 1 is the edge: full over the inner quarter, then a long soft fade.</summary>
    public static float AuraLevel(float distance)
    {
        float t = Math.Clamp((1f - distance) / 0.75f, 0f, 1f);
        return t * t * (3f - (2f * t));
    }

    /// <summary>Returns how bright a round light is at a distance from the center, where 1 is the edge.</summary>
    public static float Falloff(float distance)
    {
        float t = Math.Clamp(1f - distance, 0f, 1f);
        return t * t * (0.6f + (0.4f * t));
    }

    private static ImageTexture Paint(int size, Func<float, float, float> intensity)
    {
        byte[] data = new byte[size * size * 4];
        float half = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float v = intensity((x + 0.5f - half) / half, (y + 0.5f - half) / half);
                byte value = (byte)Math.Clamp((int)MathF.Round(v * 255f), 0, 255);
                int i = ((y * size) + x) * 4;
                data[i] = value;
                data[i + 1] = value;
                data[i + 2] = value;
                data[i + 3] = 255;
            }
        }

        return ImageTexture.CreateFromImage(Image.CreateFromData(size, size, false, Image.Format.Rgba8, data));
    }
}
