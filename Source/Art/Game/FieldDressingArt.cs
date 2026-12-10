namespace Markwardt.ZombieSurvival;

/// <summary>Paints what is left on the floor where someone was patched up and got back on their feet.</summary>
public static class FieldDressingArt
{
    private static Texture2D? cache;

    /// <summary>Returns the picture; its foot is the bottom middle.</summary>
    public static Texture2D Texture()
        => cache ??= Paint().ToTexture();

    /// <summary>Paints a stained blanket, a tin basin, a loose roll of bandage, bloody rags and an open satchel with a red cross.</summary>
    public static PixelCanvas Paint()
    {
        PixelCanvas c = new(46, 16);
        Color edge = new(0.08f, 0.07f, 0.09f);
        Color blanket = new(0.34f, 0.4f, 0.38f);
        Color tin = new(0.68f, 0.71f, 0.76f);
        Color linen = new(0.92f, 0.9f, 0.84f);
        Color blood = new(0.58f, 0.07f, 0.08f);

        // A blanket spread on the floor with the stain left on it.
        c.Ellipse(4, 8, 38, 8, edge);
        c.Ellipse(5, 9, 36, 6, blanket);
        c.Rect(10, 10, 26, 1, blanket.Lightened(0.14f));
        c.Ellipse(19, 10, 9, 4, blood.Darkened(0.2f));
        c.Rect(23, 12, 5, 1, blood);

        // A tin basin of reddened water.
        c.Rect(1, 7, 11, 6, edge);
        c.Rect(2, 8, 9, 4, tin);
        c.Rect(3, 8, 7, 2, new Color(0.66f, 0.24f, 0.24f));
        c.Rect(2, 11, 9, 1, tin.Darkened(0.3f));

        // A roll of bandage with its tail run out.
        c.Rect(28, 5, 5, 5, edge);
        c.Rect(29, 6, 3, 3, linen);
        c.Rect(30, 7, 1, 1, linen.Darkened(0.35f));
        c.Rect(23, 10, 7, 1, linen);
        c.Rect(21, 11, 3, 1, linen);

        // Used rags.
        c.Rect(14, 12, 4, 2, linen);
        c.Rect(15, 12, 2, 1, blood);
        c.Rect(13, 8, 3, 2, linen.Darkened(0.12f));
        c.Rect(13, 8, 1, 1, blood);

        // The open satchel.
        c.Rect(34, 3, 11, 10, edge);
        c.Rect(35, 4, 9, 3, linen.Darkened(0.2f));
        c.Rect(35, 7, 9, 5, linen);
        c.Rect(39, 7, 1, 5, blood);
        c.Rect(37, 9, 5, 1, blood);
        c.Rect(36, 2, 2, 3, tin);
        c.Rect(41, 2, 2, 3, blood.Lightened(0.15f));
        return c;
    }
}
