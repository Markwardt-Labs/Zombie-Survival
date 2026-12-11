namespace Markwardt.ZombieSurvival;

/// <summary>A trash can that was tipped out: the same can lying on its side with its mouth to the left, its lid rolled off and the rubbish spilled over the paving. Painted in the paint of the can that stood there.</summary>
public static class TrashCanArt
{
    /// <summary>The width of the picture.</summary>
    public static readonly int Width = 48;

    /// <summary>The height of the picture.</summary>
    public static readonly int Height = 18;

    /// <summary>The column of the picture that stands on the spot where the can stood: the middle of the fallen drum.</summary>
    public static readonly int Foot = 24;

    private static readonly Dictionary<int, Texture2D> textures = [];

    /// <summary>Returns the picture of a tipped can of a look.</summary>
    public static Texture2D Get(int look)
    {
        if (!textures.TryGetValue(look, out Texture2D? texture))
        {
            textures[look] = texture = Paint(look).ToTexture();
        }

        return texture;
    }

    /// <summary>Paints a tipped can of a look.</summary>
    public static PixelCanvas Paint(int look)
    {
        PixelCanvas c = new(Width, Height);
        StreetRamp metal = StreetFurniture.CanPaint(look);
        SeededRandom random = SeededRandom.From(look, 9731);
        Drum(c, metal);
        Mouth(c, metal);
        Lid(c, metal);
        Bag(c);
        c.Outline(StreetPalette.Outline);
        Dents(c, metal, random);
        Rubbish(c, random);
        return c;
    }

    // The drum lies across the picture, a little thinner towards its base, lit along its upper side like anything round that lies level.
    private static void Drum(PixelCanvas c, StreetRamp metal)
    {
        for (int x = 17; x <= 32; x++)
        {
            int top = x < 27 ? 5 : 6;
            int height = 17 - top;
            for (int i = 0; i < height; i++)
            {
                float t = (i + 0.5f) / height;
                Color color = t < 0.1f ? metal.Mid : t < 0.32f ? metal.Light : t < 0.62f ? metal.Mid : t < 0.85f ? metal.Dark : metal.Deep;
                c.Set(x, top + i, i == 2 ? metal.Glint : color);
            }
        }

        // The pressed hoops that ran round the standing can now run over it from back to front.
        foreach (int x in new[] { 22, 28 })
        {
            int top = x < 27 ? 5 : 6;
            c.Rect(x, top + 1, 1, 15 - top, metal.Dark);
            c.Rect(x, top + 9, 1, 16 - top - 8, metal.Deep);
        }

        // The rolled edge of the base stands a little proud of the side, and a sliver of the underside shows past it.
        c.Rect(32, 5, 2, 12, metal.Mid);
        c.Rect(32, 5, 2, 4, metal.Light);
        c.Rect(32, 13, 2, 4, metal.Dark);
        c.Rect(34, 7, 1, 9, metal.Deep);
    }

    // The open end, seen at a slant: the rolled rim, the dark inside and what did not fall out yet.
    private static void Mouth(PixelCanvas c, StreetRamp metal)
    {
        c.Ellipse(13, 4, 7, 13, metal.Dark);
        c.Ellipse(13, 4, 6, 12, metal.Light);
        c.Ellipse(14, 6, 5, 10, StreetPalette.Soot);
        c.Rect(15, 12, 3, 3, Color.FromHtml("8a7a64"));
        c.Rect(15, 11, 2, 2, Color.FromHtml("c4bcac"));
    }

    // The lid came off and lies flat a hand beyond the base: a thin disc with its rolled rim lit and its arched handle up.
    private static void Lid(PixelCanvas c, StreetRamp metal)
    {
        c.Ellipse(36, 13, 11, 4, metal.Light);
        c.Ellipse(37, 14, 10, 3, metal.Dark);
        c.Ellipse(38, 14, 8, 2, metal.Mid);
        c.Rect(39, 12, 1, 2, metal.Dark);
        c.Rect(43, 12, 1, 2, metal.Dark);
        c.Rect(40, 11, 3, 1, metal.Light);
    }

    // A black sack that slid out of the mouth and slumped in front of it.
    private static void Bag(PixelCanvas c)
    {
        StreetRamp sack = StreetRamp.Hex(0x30343e);
        StreetPaint.Puff(c, 10, 13, 4, 3, sack);
        c.Rect(12, 13, 4, 3, sack.Mid);
        c.Rect(12, 15, 4, 1, sack.Dark);
        c.Set(8, 11, sack.Glint);
        c.Set(9, 11, Color.FromHtml("7a8090"));
        c.Set(14, 13, sack.Light);

        // The tied neck.
        c.Set(6, 11, sack.Mid);
        c.Set(5, 10, sack.Light);
        c.Set(6, 10, sack.Mid);
    }

    private static void Dents(PixelCanvas c, StreetRamp metal, SeededRandom random)
    {
        int x = random.Int(23, 26);
        c.Rect(x, 10, 2, 1, metal.Deep);
        c.Set(x + 2, 11, metal.Deep);
        StreetPaint.Blotch(c, random.Int(24, 27), 14, 2, 1, StreetPalette.Rust.Mid, StreetPalette.Random(random.Int(0, 1000)), 0.9f);
        StreetPaint.Blotch(c, 30, 8, 1, 1, StreetPalette.Rust.Dark, StreetPalette.Random(random.Int(0, 1000)), 0.9f);
    }

    // Loose rubbish on the paving, each piece with its own shade under it rather than an outline, so it reads as flat litter.
    private static void Rubbish(PixelCanvas c, SeededRandom random)
    {
        Color shade = new(0f, 0f, 0f, 0.35f);
        int jitter = random.Int(0, 2);

        // Crumpled paper.
        Color paper = Color.FromHtml("d8d0c0");
        c.Rect(2 + jitter, 17, 5, 1, shade);
        c.Rect(2 + jitter, 14, 4, 3, paper);
        c.Set(1 + jitter, 15, paper);
        c.Set(3 + jitter, 13, paper);
        c.Set(4 + jitter, 15, Color.FromHtml("a89c84"));
        c.Set(5 + jitter, 16, Color.FromHtml("a89c84"));

        // A dented tin with its label, rolled out in front of the mouth.
        Color label = random.Chance(0.5f) ? Color.FromHtml("a83c30") : Color.FromHtml("3a6a9a");
        int tin = 17 + random.Int(0, 3);
        c.Rect(tin, 17, 5, 1, shade);
        c.Rect(tin, 15, 5, 2, Color.FromHtml("9aa0a8"));
        c.Rect(tin + 1, 15, 3, 2, label);
        c.Set(tin + 2, 15, label.Lightened(0.3f));

        // A peel.
        Color peel = Color.FromHtml("c8a838");
        c.Set(0, 16, peel.Darkened(0.4f));
        c.Rect(1, 17, 3, 1, shade);
        c.Rect(1, 16, 2, 1, peel);
        c.Set(1, 15, peel.Lightened(0.2f));

        // A bottle that rolled clear, between the drum and its lid.
        Color glass = Color.FromHtml("4a7a4a");
        int roll = 33 + random.Int(0, 2);
        c.Rect(roll, 17, 6, 1, shade);
        c.Rect(roll, 15, 4, 2, glass);
        c.Rect(roll + 4, 16, 2, 1, glass);
        c.Rect(roll + 1, 15, 2, 1, glass.Lightened(0.45f));

        for (int i = 0; i < 6; i++)
        {
            int x = random.Int(0, 15);
            int y = random.Int(15, 18);
            if (c.Get(x, y).A < 0.1f)
            {
                c.Set(x, y, i % 2 == 0 ? Color.FromHtml("8a7a64") : Color.FromHtml("c4bcac"));
            }
        }
    }
}
