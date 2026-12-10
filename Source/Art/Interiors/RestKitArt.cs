namespace Markwardt.ZombieSurvival;

/// <summary>Paints the belongings kept by a bed or bedroll.</summary>
public static class RestKitArt
{
    private static readonly Dictionary<int, Texture2D> cache = [];

    /// <summary>Returns the picture for a shirt colour of <see cref="SurvivorLook.Shirts"/>; its foot is the bottom middle.</summary>
    public static Texture2D Texture(int shirt)
    {
        int key = Math.Clamp(shirt, 0, SurvivorLook.Shirts.Length - 1);
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(SurvivorLook.Shirts[key]).ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Paints the belongings with a rucksack of a colour.</summary>
    public static PixelCanvas Paint(Color cloth)
    {
        PixelCanvas c = new(34, 24);
        Color edge = new(0.08f, 0.07f, 0.09f);
        Color leather = new(0.34f, 0.22f, 0.12f);
        Color tin = new(0.62f, 0.65f, 0.7f);
        c.Ellipse(1, 18, 32, 5, new Color(0f, 0f, 0f, 0.28f));

        // The rucksack, with a rolled shirt strapped on top.
        c.Rect(1, 7, 13, 15, edge);
        c.Rect(2, 8, 11, 13, cloth.Shadowed(0.1f));
        c.Rect(2, 8, 11, 2, cloth.Lightened(0.2f));
        c.Rect(3, 14, 9, 6, cloth.Shadowed(0.28f));
        c.Rect(4, 8, 2, 13, leather);
        c.Rect(9, 8, 2, 13, leather);
        c.Rect(2, 3, 11, 5, edge);
        c.Rect(3, 4, 9, 3, cloth.Lightened(0.12f));
        c.Rect(5, 4, 1, 3, leather);
        c.Rect(9, 4, 1, 3, leather);

        // A photograph propped up: two people and a strip of sky.
        c.Rect(14, 10, 10, 11, edge);
        c.Rect(15, 11, 8, 9, new Color(0.82f, 0.66f, 0.3f));
        c.Rect(16, 12, 6, 7, new Color(0.62f, 0.78f, 0.9f));
        c.Rect(17, 14, 2, 2, new Color(0.88f, 0.66f, 0.5f));
        c.Rect(16, 16, 3, 3, new Color(0.7f, 0.24f, 0.22f));
        c.Rect(20, 15, 2, 2, new Color(0.7f, 0.5f, 0.36f));
        c.Rect(19, 17, 3, 2, new Color(0.22f, 0.3f, 0.52f));

        // A tin lantern with a small flame.
        c.Rect(27, 6, 3, 1, tin);
        c.Rect(26, 7, 1, 3, tin);
        c.Rect(30, 7, 1, 3, tin);
        c.Rect(25, 10, 7, 12, edge);
        c.Rect(26, 11, 5, 2, tin);
        c.Rect(26, 13, 5, 6, new Color(0.24f, 0.28f, 0.34f));
        c.Rect(28, 14, 1, 2, new Color(1f, 0.9f, 0.5f));
        c.Rect(27, 16, 3, 2, new Color(1f, 0.62f, 0.18f));
        c.Rect(26, 19, 5, 2, tin.Shadowed(0.25f));

        // A pair of boots set side by side.
        for (int i = 0; i < 2; i++)
        {
            int x = 11 + (i * 7);
            c.Rect(x, 18, 4, 5, edge);
            c.Rect(x + 1, 19, 2, 3, leather);
            c.Rect(x, 21, 6, 3, edge);
            c.Rect(x + 1, 22, 4, 1, leather.Lightened(0.2f));
        }

        return c;
    }
}
