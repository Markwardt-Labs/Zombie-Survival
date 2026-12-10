namespace Markwardt.ZombieSurvival;

/// <summary>Paints a planter box and what grows in it: the plank crate with its soil, dark and glinting when damp and pale and cracked when dry, the painted stake that names the crop, and the plant at each stage from the first mounds to the ripe fruit. A crop in dry soil droops and yellows.</summary>
public static class PlanterArt
{
    /// <summary>The width of the picture.</summary>
    public static readonly int Width = 40;

    /// <summary>The height of the picture; its foot is the bottom middle.</summary>
    public static readonly int Height = 42;

    // The row of the picture where the soil begins; plants stand on it.
    private static readonly int soil = 31;

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>Returns the picture of a box, made once for each crop, stage and dampness.</summary>
    public static Texture2D Texture(GardenCrop crop, int stage, bool wet)
    {
        string key = $"{crop}:{stage}:{wet}";
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(crop, stage, wet).ToTexture();
            textures[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns the picture of a box kicked over, made once for each crop.</summary>
    public static Texture2D Knocked(GardenCrop crop)
    {
        string key = $"knocked:{crop}";
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = PaintKnocked(crop).ToTexture();
            textures[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns the canvas of a box lying on its side: the soil spilled out of it across the ground, with what grew there flattened in it and the stake down.</summary>
    public static PixelCanvas PaintKnocked(GardenCrop crop)
    {
        PixelCanvas c = new(Width, Height);
        StreetRamp wood = StreetRamp.Hex(0x8a5c34);
        Color earth = StreetPalette.Hex(0x6a4a2c);
        Color crumb = StreetPalette.Hex(0x8a6844);

        // The heap of soil that ran out of the open top.
        c.Ellipse(13, 34, 25, 8, earth);
        c.Ellipse(14, 31, 14, 8, earth);
        foreach ((int x, int y) in new[] { (18, 33), (23, 36), (29, 35), (33, 38), (21, 39), (16, 37), (27, 40), (36, 37) })
        {
            c.Rect(x, y, 2, 1, crumb);
        }

        // The crate rolled onto its side: its bottom boards face up and the dark mouth faces the spill.
        c.Polygon([new Vector2I(2, 22), new Vector2I(13, 26), new Vector2I(11, 41), new Vector2I(1, 37)], wood.Mid);
        c.Polygon([new Vector2I(13, 26), new Vector2I(18, 29), new Vector2I(16, 40), new Vector2I(11, 41)], StreetPalette.Hex(0x2a1a10));
        c.Line(2, 22, 13, 26, wood.Light, 2);
        c.Line(13, 26, 11, 41, wood.Dark, 2);
        c.Line(1, 37, 11, 41, wood.Deep);
        c.Line(2, 27, 12, 31, wood.Dark);
        c.Line(2, 32, 12, 36, wood.Dark);
        c.Set(5, 25, StreetPalette.Iron.Dark);
        c.Set(8, 35, StreetPalette.Iron.Dark);

        if (crop != GardenCrop.None)
        {
            StreetRamp leaf = StreetRamp.Hex(0x6c7a30);
            c.Line(17, 35, 26, 31, leaf.Dark, 2);
            c.Line(20, 37, 33, 35, leaf.Mid, 2);
            c.Line(24, 33, 31, 31, leaf.Light);
            c.Line(26, 39, 36, 40, leaf.Dark);
            Color fruit = Mark(crop);
            c.Rect(27, 33, 3, 2, fruit);
            c.Rect(34, 36, 2, 2, fruit);
            c.Rect(22, 40, 2, 2, fruit);

            // The stake lies flat with its label up.
            c.Line(22, 29, 30, 27, StreetPalette.Wood.Mid);
            c.Rect(30, 24, 6, 5, StreetPalette.Hex(0xe6dcc0));
            c.Rect(32, 25, 2, 2, fruit);
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    /// <summary>Returns the canvas of a box, for tests and galleries.</summary>
    public static PixelCanvas Paint(GardenCrop crop, int stage, bool wet)
    {
        PixelCanvas c = new(Width, Height);
        Box(c, wet);
        if (crop != GardenCrop.None)
        {
            // A ripe crop is done drinking, so dry soil no longer makes it droop.
            bool wilted = !wet && stage < GardenRules.RipeStage;
            Plant(c, crop, Math.Clamp(stage, 0, GardenRules.RipeStage), wilted);
            Stake(c, crop);
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static void Box(PixelCanvas c, bool wet)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a5c34);
        Color earth = StreetPalette.Hex(wet ? 0x3a2618 : 0x8a6844);
        Color crumb = StreetPalette.Hex(wet ? 0x513422 : 0xa6825a);
        c.Rect(2, soil, 36, 4, earth);
        for (int x = 4; x < 36; x += 5)
        {
            c.Set(x, soil + 1 + (x % 2), crumb);
            c.Set(x + 2, soil + 2, wet ? StreetPalette.Hex(0x7c93a8) : StreetPalette.Hex(0x6a4c30));
        }

        c.Rect(2, soil + 4, 36, 7, wood.Mid);
        c.Rect(2, soil + 4, 36, 1, wood.Light);
        c.Rect(2, soil + 7, 36, 1, wood.Deep);
        c.Rect(2, soil + 10, 36, 1, wood.Dark);
        c.Rect(1, soil - 1, 3, 12, wood.Dark);
        c.Rect(36, soil - 1, 3, 12, wood.Dark);
        c.Rect(1, soil - 1, 3, 1, wood.Light);
        c.Rect(36, soil - 1, 3, 1, wood.Light);
        foreach (int x in new[] { 6, 20, 33 })
        {
            c.Set(x, soil + 5, StreetPalette.Iron.Dark);
            c.Set(x, soil + 9, StreetPalette.Iron.Dark);
        }
    }

    // The paper label on a stick at the left end, painted with the fruit it grows.
    private static void Stake(PixelCanvas c, GardenCrop crop)
    {
        c.Rect(6, soil - 5, 1, 8, StreetPalette.Wood.Mid);
        c.Rect(3, soil - 10, 7, 6, StreetPalette.Hex(0xe6dcc0));
        c.Rect(3, soil - 10, 7, 1, StreetPalette.Hex(0xf6efd8));
        c.Rect(5, soil - 8, 3, 3, Mark(crop));
    }

    private static Color Mark(GardenCrop crop)
        => crop switch
        {
            GardenCrop.Tomato => StreetPalette.Hex(0xc8362c),
            GardenCrop.Sweetcorn => StreetPalette.Hex(0xe8bc30),
            GardenCrop.Pumpkin => StreetPalette.Hex(0xd8741c),
            GardenCrop.Onion => StreetPalette.Hex(0x9a5c8c),
            _ => StreetPalette.Hex(0x4c8c40),
        };

    private static void Plant(PixelCanvas c, GardenCrop crop, int stage, bool wilted)
    {
        StreetRamp leaf = wilted ? StreetRamp.Hex(0x9a9038) : StreetRamp.Hex(0x4e8a38);
        int[] spots = crop == GardenCrop.Pumpkin ? [17, 29] : [14, 23, 32];
        if (stage == 0)
        {
            foreach (int x in new[] { 13, 18, 23, 28, 33 })
            {
                c.Rect(x - 1, soil - 1, 3, 2, StreetPalette.Hex(0x6a4a2c));
                c.Set(x, soil - 1, StreetPalette.Hex(0xe0cc96));
            }

            return;
        }

        if (stage == 1)
        {
            foreach (int x in new[] { 13, 18, 23, 28, 33 })
            {
                Sprout(c, x, wilted ? 2 : 4, leaf);
            }

            return;
        }

        for (int i = 0; i < spots.Length; i++)
        {
            int x = spots[i];
            int droop = wilted ? 3 : 0;
            switch (crop)
            {
                case GardenCrop.Tomato:
                    Tomato(c, x, stage, droop, leaf);
                    break;
                case GardenCrop.Sweetcorn:
                    Corn(c, x, stage, droop, leaf, i);
                    break;
                case GardenCrop.Pumpkin:
                    Pumpkin(c, x, stage, droop, leaf, i);
                    break;
                case GardenCrop.Onion:
                    Onion(c, x, stage, droop, leaf);
                    break;
                default:
                    Herb(c, x, stage, droop, leaf, i);
                    break;
            }
        }
    }

    private static void Sprout(PixelCanvas c, int x, int height, StreetRamp leaf)
    {
        c.Rect(x, soil - height, 1, height, leaf.Dark);
        c.Rect(x - 2, soil - height, 2, 1, leaf.Light);
        c.Rect(x + 1, soil - height - 1, 2, 1, leaf.Mid);
    }

    private static void Clump(PixelCanvas c, int x, int y, int width, int height, StreetRamp leaf)
    {
        c.Ellipse(x - (width / 2), y, width, height, leaf.Dark);
        c.Ellipse(x - (width / 2) + 1, y, width - 2, height - 2, leaf.Mid);
        c.Set(x - 2, y + 1, leaf.Light);
        c.Set(x + 1, y + 2, leaf.Light);
        c.Set(x - 1, y + 3, leaf.Glint);
    }

    private static void Tomato(PixelCanvas c, int x, int stage, int droop, StreetRamp leaf)
    {
        int top = soil - (stage == 2 ? 11 : 17) + droop;
        c.Rect(x + 3, soil - 19, 1, 20, StreetPalette.Wood.Light);
        c.Line(x, soil, x, top + 2, leaf.Dark);
        Clump(c, x, soil - 8 + droop, 9, 7, leaf);
        Clump(c, x, top, 8, 8, leaf);
        if (stage == 3)
        {
            foreach ((int dx, int dy) in new[] { (-3, 3), (2, 6), (-1, 10) })
            {
                c.Set(x + dx, top + dy, StreetPalette.Hex(0xf0d840));
            }
        }
        else if (stage >= 4)
        {
            foreach ((int dx, int dy) in new[] { (-4, 5), (1, 2), (2, 9), (-3, 11) })
            {
                c.Ellipse(x + dx, top + dy, 4, 4, StreetPalette.Hex(0xc22e26));
                c.Set(x + dx + 1, top + dy + 1, StreetPalette.Hex(0xff8a68));
            }
        }
    }

    private static void Corn(PixelCanvas c, int x, int stage, int droop, StreetRamp leaf, int which)
    {
        int top = soil - (stage == 2 ? 13 : 24) - (which % 2) + droop;
        c.Rect(x, top, 2, soil - top, leaf.Mid);
        c.Rect(x + 1, top, 1, soil - top, leaf.Dark);
        for (int y = soil - 4; y > top; y -= 6)
        {
            int side = ((y / 6) + which) % 2 == 0 ? 1 : -1;
            c.Line(x, y, x + (side * 5), y - 3 + droop, leaf.Light);
            c.Line(x + (side * 5), y - 3 + droop, x + (side * 7), y + droop, leaf.Mid);
            c.Line(x, y + 2, x - (side * 4), y - 1 + droop, leaf.Dark);
        }

        if (stage >= 3)
        {
            // The tassel at the head.
            Color tassel = StreetPalette.Hex(0xd8c070);
            c.Line(x, top, x - 2, top - 4, tassel);
            c.Line(x + 1, top, x + 1, top - 5, tassel);
            c.Line(x + 1, top, x + 3, top - 3, tassel);
        }

        if (stage >= 4)
        {
            c.Ellipse(x + 2, soil - 16, 4, 9, StreetPalette.Hex(0xe6b82c));
            c.Set(x + 3, soil - 14, StreetPalette.Hex(0xfce47a));
            c.Set(x + 4, soil - 11, StreetPalette.Hex(0xb88a1c));
            c.Line(x + 2, soil - 8, x + 5, soil - 13, leaf.Light);
        }
    }

    private static void Pumpkin(PixelCanvas c, int x, int stage, int droop, StreetRamp leaf, int which)
    {
        Clump(c, x - 5, soil - 8 + droop, 9, 7, leaf);
        Clump(c, x + 5, soil - 6 + droop, 9, 6, leaf);
        Clump(c, x, soil - (stage == 2 ? 10 : 13) + droop, 11, 8, leaf);
        c.Line(x - 8, soil - 1, x + 8, soil - 2, leaf.Dark);
        if (stage == 3)
        {
            c.Ellipse(x - 2, soil - 15, 5, 4, StreetPalette.Hex(0xf0c428));
            c.Set(x, soil - 14, StreetPalette.Hex(0xfff0a0));
        }
        else if (stage >= 4)
        {
            int wide = which == 0 ? 13 : 10;
            int tall = which == 0 ? 10 : 8;
            int left = x - (wide / 2);
            int top = soil + 2 - tall;
            StreetRamp skin = StreetRamp.Hex(0xd8701c);
            c.Ellipse(left, top, wide, tall, skin.Dark);
            c.Ellipse(left + 1, top, wide - 2, tall - 1, skin.Mid);
            c.Line(left + (wide / 2), top + 1, left + (wide / 2), top + tall - 2, skin.Dark);
            c.Line(left + 3, top + 2, left + 3, top + tall - 3, skin.Light);
            c.Rect(left + (wide / 2) - 1, top - 2, 2, 3, StreetPalette.Hex(0x5c6a2c));
        }
    }

    private static void Onion(PixelCanvas c, int x, int stage, int droop, StreetRamp leaf)
    {
        int tall = stage == 2 ? 9 : 14;
        foreach (int lean in new[] { -3, 0, 3 })
        {
            c.Line(x, soil - 1, x + lean + (droop * Math.Sign(lean)), soil - tall + Math.Abs(lean) + droop, lean == 0 ? leaf.Light : leaf.Mid);
        }

        if (stage == 3)
        {
            c.Ellipse(x - 2, soil - tall - 4 + droop, 5, 5, StreetPalette.Hex(0xd6c4e4));
            c.Set(x, soil - tall - 3 + droop, StreetPalette.Hex(0x9a74b8));
        }
        else if (stage >= 4)
        {
            c.Ellipse(x - 3, soil - 4, 7, 6, StreetPalette.Hex(0x9a5c80));
            c.Ellipse(x - 2, soil - 4, 5, 4, StreetPalette.Hex(0xc28aa4));
            c.Set(x - 1, soil - 3, StreetPalette.Hex(0xf0d0dc));
        }
    }

    private static void Herb(PixelCanvas c, int x, int stage, int droop, StreetRamp leaf, int which)
    {
        int tall = stage == 2 ? 8 : stage == 3 ? 11 : 14;
        Clump(c, x, soil - tall + droop, which == 1 ? 10 : 8, tall + 1 - droop, leaf);
        for (int i = -3; i <= 3; i += 3)
        {
            c.Line(x, soil - 2, x + i, soil - tall - 1 + droop + Math.Abs(i / 2), leaf.Light);
        }

        if (stage >= 4)
        {
            Color bloom = which == 1 ? StreetPalette.Hex(0xf0ecd8) : StreetPalette.Hex(0xa87cd0);
            foreach ((int dx, int dy) in new[] { (-3, 1), (0, -2), (3, 2), (1, 4), (-2, 6) })
            {
                c.Rect(x + dx, soil - tall + dy, 2, 2, bloom);
            }
        }
    }
}
