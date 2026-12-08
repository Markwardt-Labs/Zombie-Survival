namespace Markwardt.ZombieSurvival;

/// <summary>The small glyphs of the pops: a gold star, a spark, a crate, a plate, a beam of light, price arrows and a heart. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/>, so it can run on a worker; the texture is only made on the main thread.</summary>
public static class CueArt
{
    private static readonly int mostTextures = 96;

    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>Starts painting a glyph in the background. Safe on any thread.</summary>
    public static void Prepare(string key)
        => WorkerPool.Art.Run(() => Painted(key).Value);

    /// <summary>Returns the texture of a glyph, made on the main thread on first use. Item glyphs are half the size of the icon.</summary>
    public static Texture2D Texture(string key)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            if (textures.Count >= mostTextures)
            {
                textures.Clear();
            }

            texture = ImageTexture.CreateFromImage(Painted(key).Value);
            textures[key] = texture;
        }

        return texture;
    }

    private static Lazy<Image> Painted(string key)
        => images.GetOrAdd(key, k => new Lazy<Image>(() => Paint(k)));

    private static Image Paint(string key)
    {
        if (key.StartsWith("item:", StringComparison.Ordinal))
        {
            Image icon = (Image)ItemIcons.Icon(key[5..]).Image.Duplicate();
            icon.Resize(14, 14, Image.Interpolation.Nearest);
            return icon;
        }

        PixelCanvas c;
        switch (key)
        {
            case "glint":
                c = new PixelCanvas(7, 7);
                c.Set(3, 0, new Color(1f, 0.95f, 0.6f, 0.9f));
                c.Set(3, 6, new Color(1f, 0.95f, 0.6f, 0.9f));
                c.Set(0, 3, new Color(1f, 0.95f, 0.6f, 0.9f));
                c.Set(6, 3, new Color(1f, 0.95f, 0.6f, 0.9f));
                c.Rect(2, 2, 3, 3, new Color(1f, 0.88f, 0.35f));
                c.Set(3, 3, Colors.White);
                break;
            case "spark":
                c = new PixelCanvas(9, 9);
                c.Line(4, 0, 4, 8, new Color(1f, 0.8f, 0.3f, 0.9f));
                c.Line(0, 4, 8, 4, new Color(1f, 0.8f, 0.3f, 0.9f));
                c.Line(1, 1, 7, 7, new Color(1f, 0.55f, 0.2f, 0.7f));
                c.Line(7, 1, 1, 7, new Color(1f, 0.55f, 0.2f, 0.7f));
                c.Rect(3, 3, 3, 3, new Color(1f, 0.95f, 0.7f));
                break;
            case "crate":
                c = new PixelCanvas(12, 11);
                c.Rect(0, 2, 12, 9, new Color(0.55f, 0.4f, 0.22f));
                c.Rect(0, 2, 12, 2, new Color(0.7f, 0.52f, 0.3f));
                c.Line(0, 6, 11, 6, new Color(0.38f, 0.26f, 0.14f));
                c.Frame(0, 2, 12, 9, new Color(0.25f, 0.17f, 0.1f));
                break;
            case "plate":
                c = new PixelCanvas(14, 9);
                c.Ellipse(0, 4, 14, 5, new Color(0.9f, 0.9f, 0.86f));
                c.Ellipse(2, 5, 10, 3, new Color(0.74f, 0.74f, 0.7f));
                c.Ellipse(4, 1, 6, 5, new Color(0.82f, 0.55f, 0.28f));
                c.Set(5, 2, new Color(0.95f, 0.8f, 0.5f));
                break;
            case "beam":
                c = new PixelCanvas(9, 120);
                for (int y = 0; y < 120; y++)
                {
                    float fade = 1f - (y / 120f);
                    c.Rect(3, y, 3, 1, new Color(1f, 0.93f, 0.6f, 0.55f * fade));
                    c.Rect(1, y, 7, 1, new Color(1f, 0.9f, 0.5f, 0.16f * fade));
                    c.Set(4, y, new Color(1f, 1f, 0.9f, 0.85f * fade));
                }

                break;
            case "done":
                c = new PixelCanvas(12, 20);
                c.Rect(1, 0, 1, 20, new Color(0.35f, 0.28f, 0.2f));
                c.Rect(2, 1, 9, 7, new Color(0.3f, 0.7f, 0.34f));
                c.Rect(2, 1, 9, 1, new Color(0.5f, 0.86f, 0.5f));
                c.Line(4, 5, 5, 6, Colors.White);
                c.Line(5, 6, 8, 3, Colors.White);
                c.Outline(new Color(0.08f, 0.18f, 0.1f, 0.85f));
                break;
            case "up":
                c = new PixelCanvas(9, 9);
                c.Polygon([new Vector2I(4, 0), new Vector2I(8, 5), new Vector2I(0, 5)], new Color(0.95f, 0.45f, 0.3f));
                c.Rect(3, 5, 3, 4, new Color(0.95f, 0.45f, 0.3f));
                c.Outline(new Color(0.2f, 0.08f, 0.05f, 0.8f));
                break;
            case "down":
                c = new PixelCanvas(9, 9);
                c.Polygon([new Vector2I(4, 8), new Vector2I(8, 3), new Vector2I(0, 3)], new Color(0.45f, 0.82f, 0.4f));
                c.Rect(3, 0, 3, 4, new Color(0.45f, 0.82f, 0.4f));
                c.Outline(new Color(0.06f, 0.18f, 0.06f, 0.8f));
                break;
            default:
                c = new PixelCanvas(9, 8);
                Color red = new(0.92f, 0.3f, 0.38f);
                c.Rect(1, 0, 3, 3, red);
                c.Rect(5, 0, 3, 3, red);
                c.Rect(0, 1, 9, 3, red);
                c.Rect(1, 4, 7, 1, red);
                c.Rect(2, 5, 5, 1, red);
                c.Rect(3, 6, 3, 1, red);
                c.Set(2, 1, new Color(1f, 0.7f, 0.74f));
                break;
        }

        return c.Image;
    }
}
