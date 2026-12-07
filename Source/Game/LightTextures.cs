namespace Markwardt.ZombieSurvival;

/// <summary>Soft light shapes painted at run time for the 2D lights.</summary>
public static class LightTextures
{
    private static ImageTexture? radial;

    private static ImageTexture? cone;

    /// <summary>Gets a round light that fades smoothly from the center to the edge of a 128 pixel square.</summary>
    public static Texture2D Radial => radial ??= Paint(128, (x, y) =>
    {
        float d = MathF.Sqrt((x * x) + (y * y));
        return Falloff(d);
    });

    /// <summary>Gets a flashlight beam that points right from the center of a 256 pixel square, with a faint glow around its source.</summary>
    public static Texture2D Cone => cone ??= Paint(256, (x, y) =>
    {
        float d = MathF.Sqrt((x * x) + (y * y));
        float angle = MathF.Abs(MathF.Atan2(y * 1.15f, x));
        float beam = x > 0f ? Math.Clamp(1f - (angle / 0.62f), 0f, 1f) : 0f;
        beam = beam * beam * (3f - (2f * beam));
        float glow = Math.Clamp(1f - (d / 0.2f), 0f, 1f) * 0.8f;
        return Math.Clamp((Falloff(d) * beam) + glow, 0f, 1f);
    });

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
