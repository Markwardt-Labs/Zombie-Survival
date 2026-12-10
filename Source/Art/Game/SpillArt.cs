namespace Markwardt.ZombieSurvival;

/// <summary>Paints the bundles of things lying on the ground. The bottom row of each picture is the ground.</summary>
public static class SpillArt
{
    public static readonly int Width = 20;

    public static readonly int Height = 16;

    private static readonly Color ink = new(0.09f, 0.07f, 0.06f);

    private static readonly Color tin = new(0.68f, 0.71f, 0.72f);

    private static readonly Color brass = new(0.87f, 0.68f, 0.28f);

    /// <summary>Paints one look.</summary>
    public static PixelCanvas Paint(SpillLook look)
    {
        PixelCanvas c = new(Width, Height);
        switch (look)
        {
            case SpillLook.Food:
                PaintFood(c);
                break;
            case SpillLook.Ammo:
                PaintAmmo(c);
                break;
            case SpillLook.Tools:
                PaintTools(c);
                break;
            case SpillLook.Medicine:
                PaintMedicine(c);
                break;
            default:
                PaintMixed(c);
                break;
        }

        c.Outline(ink);
        return c;
    }

    // A slumped sack with a rounded belly.
    private static void Sack(PixelCanvas c, int x, int y, int width, Color cloth)
    {
        c.Rect(x + 2, y, width - 4, 1, cloth);
        c.Rect(x + 1, y + 1, width - 2, 1, cloth);
        c.Rect(x, y + 2, width, 14 - y, cloth);
        c.Rect(x + 1, 14, width - 2, 1, cloth);
        c.Rect(x + 2, y + 1, 3, 2, cloth.Highlighted(0.25f));
        c.Rect(x + width - 3, y + 3, 2, 11 - y, cloth.Shadowed(0.25f));
        c.Rect(x + 1, 13, width - 2, 2, cloth.Shadowed(0.35f));
    }

    private static void PaintFood(PixelCanvas c)
    {
        Color burlap = new(0.72f, 0.56f, 0.33f);
        Sack(c, 2, 7, 12, burlap);
        c.Rect(4, 5, 8, 2, burlap.Shadowed(0.45f));
        c.Rect(5, 3, 3, 4, tin);
        c.Rect(5, 4, 3, 2, new Color(0.74f, 0.24f, 0.18f));
        c.Rect(9, 4, 3, 3, new Color(0.45f, 0.62f, 0.25f));
        c.Rect(14, 10, 4, 5, tin);
        c.Rect(14, 11, 4, 3, new Color(0.84f, 0.55f, 0.18f));
        c.Rect(5, 10, 5, 1, burlap.Shadowed(0.3f));
    }

    private static void PaintAmmo(PixelCanvas c)
    {
        Color olive = new(0.37f, 0.43f, 0.24f);
        c.Rect(2, 7, 13, 8, olive);
        c.Rect(2, 7, 13, 2, olive.Highlighted(0.2f));
        c.Rect(2, 9, 13, 1, olive.Shadowed(0.45f));
        c.Rect(7, 8, 3, 3, brass);
        c.Rect(4, 12, 9, 1, new Color(0.86f, 0.8f, 0.4f));
        c.Rect(5, 5, 7, 1, olive.Shadowed(0.3f));
        c.Set(5, 6, olive.Shadowed(0.3f));
        c.Set(11, 6, olive.Shadowed(0.3f));
        foreach (int x in new[] { 16, 18 })
        {
            c.Rect(x, 10, 1, 5, brass);
            c.Set(x, 9, new Color(0.7f, 0.38f, 0.22f));
            c.Set(x, 14, brass.Shadowed(0.35f));
        }
    }

    private static void PaintTools(PixelCanvas c)
    {
        Color canvas = new(0.3f, 0.42f, 0.52f);
        Color wood = new(0.66f, 0.45f, 0.24f);
        c.Line(5, 9, 3, 3, wood, 2);
        c.Rect(1, 2, 6, 3, tin.Shadowed(0.15f));
        c.Line(13, 9, 16, 3, tin);
        c.Rect(15, 1, 3, 3, tin);
        c.Rect(2, 8, 16, 7, canvas);
        c.Rect(2, 8, 16, 1, canvas.Highlighted(0.25f));
        c.Rect(2, 13, 16, 2, canvas.Shadowed(0.3f));
        c.Rect(6, 8, 2, 7, wood.Shadowed(0.2f));
        c.Rect(13, 8, 2, 7, wood.Shadowed(0.2f));
        c.Rect(9, 10, 3, 1, canvas.Shadowed(0.35f));
    }

    private static void PaintMedicine(PixelCanvas c)
    {
        Color linen = new(0.86f, 0.85f, 0.79f);
        Color red = new(0.75f, 0.18f, 0.16f);
        c.Rect(7, 4, 6, 1, linen.Shadowed(0.4f));
        c.Set(7, 5, linen.Shadowed(0.4f));
        c.Set(12, 5, linen.Shadowed(0.4f));
        Sack(c, 3, 6, 14, linen);
        c.Rect(9, 8, 2, 6, red);
        c.Rect(7, 10, 6, 2, red);
    }

    private static void PaintMixed(PixelCanvas c)
    {
        Color brown = new(0.52f, 0.36f, 0.23f);
        Color flap = new(0.4f, 0.27f, 0.17f);
        Sack(c, 3, 6, 14, brown);
        c.Rect(8, 3, 4, 3, brown);
        c.Rect(7, 1, 2, 2, brown.Highlighted(0.2f));
        c.Rect(11, 1, 2, 2, brown.Highlighted(0.2f));
        c.Rect(7, 5, 6, 1, new Color(0.88f, 0.76f, 0.46f));
        c.Rect(5, 9, 6, 4, flap);
        c.Rect(5, 9, 6, 1, flap.Highlighted(0.2f));
        c.Set(8, 11, brass);
        c.Rect(14, 4, 2, 4, tin);
    }
}
