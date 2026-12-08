namespace Markwardt.ZombieSurvival;

/// <summary>The small daytime birds of the sky (gulls and swallows far off, three wing poses), painted as tiny silhouettes without an outline. Distinct from the crows of <see cref="AmbientArt"/>, which are big, black and sit on the street. Painting is plain CPU work that may run on a worker; the textures are made on the main thread.</summary>
public static class SkyBirdArt
{
    /// <summary>The number of wing poses: wings up, level and down.</summary>
    public static readonly int Poses = 3;

    private static readonly ConcurrentDictionary<int, Lazy<Image>> images = [];

    private static readonly Dictionary<int, Texture2D> textures = [];

    /// <summary>Returns the image of a pose (0 up, 1 level, 2 down).</summary>
    public static Image ImageOf(int pose)
        => images.GetOrAdd(pose, p => new Lazy<Image>(() => Paint(p))).Value;

    /// <summary>Returns the texture of a pose, made on the main thread on first use.</summary>
    public static Texture2D Texture(int pose)
    {
        if (!textures.TryGetValue(pose, out Texture2D? texture))
        {
            texture = ImageTexture.CreateFromImage(ImageOf(pose));
            textures[pose] = texture;
        }

        return texture;
    }

    private static Image Paint(int pose)
    {
        PixelCanvas c = new(13, 7);
        Color wing = new(0.93f, 0.94f, 0.96f);
        Color tip = new(0.28f, 0.3f, 0.38f);
        Color body = new(1f, 1f, 1f);
        // Wings are two arms from the body at x 6; up lifts the tips, down drops them.
        int rise = pose switch { 0 => -3, 1 => 0, _ => 3 };
        c.Line(6, 3, 2, 3 - (rise / 3), wing, 1);
        c.Line(6, 3, 10, 3 - (rise / 3), wing, 1);
        c.Line(2, 3 - (rise / 3), 0, 3 - rise, wing, 1);
        c.Line(10, 3 - (rise / 3), 12, 3 - rise, wing, 1);
        c.Set(0, Math.Clamp(3 - rise, 0, 6), tip);
        c.Set(12, Math.Clamp(3 - rise, 0, 6), tip);
        c.Set(1, Math.Clamp(3 - (rise * 2 / 3), 0, 6), tip);
        c.Set(11, Math.Clamp(3 - (rise * 2 / 3), 0, 6), tip);
        c.Rect(5, 3, 3, 1, body);
        c.Set(6, 4, wing.Shadowed(0.2f));
        return c.Image;
    }
}
