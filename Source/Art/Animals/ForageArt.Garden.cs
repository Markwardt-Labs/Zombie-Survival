namespace Markwardt.ZombieSurvival;

public static partial class ForageArt
{
    private static void Pumpkins(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetRamp.Hex(0x5a8a3a);
        Color vine = StreetPalette.Hex(0x3e5e28);
        c.Ellipse(2, 20, 44, 9, StreetPalette.Hex(0x4a3826));
        c.Ellipse(6, 21, 36, 5, StreetPalette.Hex(0x6a5238));
        c.Line(5, 25, 16, 20, vine);
        c.Line(16, 20, 28, 23, vine);
        c.Line(28, 23, 42, 19, vine);

        // Broad leaves stand behind the fruit on short stalks.
        foreach ((int x, int y) in new[] { (3, 13), (15, 9), (29, 11), (37, 14), (21, 15) })
        {
            c.Line(x + 4, y + 5, x + 4, y + 10, vine);
            c.Ellipse(x, y + (variant * ((x % 3) - 1)), 10, 7, (x / 3) % 2 == 0 ? leaf.Mid : leaf.Dark);
            c.Line(x + 2, y + 3, x + 7, y + 3, leaf.Light);
        }

        if (stage == ForageLook.PlantRipe)
        {
            Color rind = StreetPalette.Hex(variant == 0 ? 0xe07a1c : 0xd89a28);
            Pumpkin(c, 6, 15, 15, 12, rind);
            Pumpkin(c, 27, 17, 13, 11, rind.Darkened(0.06f));
            Pumpkin(c, 19, 21, 9, 8, rind.Lightened(0.08f));
            return;
        }

        // Cut stalks where the pumpkins lay, in the flattened soil.
        foreach (int x in new[] { 12, 32 })
        {
            c.Ellipse(x - 5, 23, 11, 4, StreetPalette.Hex(0x35281a));
            c.Rect(x, 21, 2, 4, StreetPalette.Hex(0xa8b060));
        }

        if (stage == ForageLook.PlantSprouting)
        {
            // Small green fruit and a yellow flower.
            c.Ellipse(9, 20, 7, 6, leaf.Light);
            c.Ellipse(30, 21, 6, 5, leaf.Mid.Lightened(0.15f));
            c.Rect(21, 18, 4, 3, StreetPalette.Hex(0xf0c830));
            c.Set(22, 17, StreetPalette.Hex(0xf0c830));
        }
    }

    private static void Pumpkin(PixelCanvas c, int x, int y, int width, int height, Color rind)
    {
        c.Ellipse(x, y, width, height, rind.Darkened(0.22f));
        c.Ellipse(x + (width / 5), y, width - (2 * width / 5), height, rind);
        c.Ellipse(x + (width / 3), y + 1, Math.Max(3, width / 3), height - 2, rind.Lightened(0.16f));
        c.Line(x + (width / 5), y + 2, x + (width / 5), y + height - 3, rind.Darkened(0.35f));
        c.Line(x + width - (width / 5) - 1, y + 2, x + width - (width / 5) - 1, y + height - 3, rind.Darkened(0.35f));
        c.Rect(x + (width / 2) - 1, y - 2, 2, 3, StreetPalette.Hex(0x6a7a30));
        c.Set(x + (width / 2) + 1, y - 2, StreetPalette.Hex(0x8a9a40));
    }

    private static void Tomatoes(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetRamp.Hex(0x4e8a40);
        c.Ellipse(3, 38, 34, 7, StreetPalette.Hex(0x4a3826));
        int[] stems = [9, 20, 31];
        for (int i = 0; i < stems.Length; i++)
        {
            int x = stems[i];
            int top = 5 + (((i + variant) % 3) * 4);

            // The cane stands a little above the plant tied to it.
            c.Line(x + 1, 41, x + 1, top - 4, StreetPalette.Hex(0xc8a868));
            c.Line(x, 41, x, top + 2, leaf.Dark);
            for (int y = top + 2; y < 37; y += 5)
            {
                c.Ellipse(x - 7, y, 8, 5, (y + i) % 2 == 0 ? leaf.Mid : leaf.Dark);
                c.Ellipse(x + 1, y + 2, 8, 5, (y + i) % 2 == 0 ? leaf.Light : leaf.Mid);
            }

            c.Rect(x - 1, top + 6, 4, 1, StreetPalette.Hex(0xd8ccb0));
            foreach ((int dx, int dy) in new[] { (-5, 9), (3, 15), (-2, 22) })
            {
                int fy = top + dy;
                if (fy > 36)
                {
                    continue;
                }

                if (stage == ForageLook.PlantRipe)
                {
                    c.Ellipse(x + dx, fy, 5, 5, StreetPalette.Hex(0xd83428));
                    c.Set(x + dx + 1, fy + 1, StreetPalette.Hex(0xff9a80));
                    c.Set(x + dx + 2, fy, StreetPalette.Hex(0x3e6a28));
                }
                else if (stage == ForageLook.PlantSprouting)
                {
                    c.Ellipse(x + dx + 1, fy + 1, 3, 3, StreetPalette.Hex(0xb8d060));
                }
                else
                {
                    c.Set(x + dx + 2, fy + 2, leaf.Deep);
                }
            }
        }
    }

    private static void Sweetcorn(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetRamp.Hex(0x7a9a40);
        Color straw = StreetPalette.Hex(0xd8c070);
        c.Ellipse(3, 48, 38, 7, StreetPalette.Hex(0x4a3826));
        int[] stems = [9, 18, 27, 35];
        for (int i = 0; i < stems.Length; i++)
        {
            int x = stems[i];
            bool stubble = stage == ForageLook.PlantBare && i % 2 == 1;
            int top = stubble ? 34 : stage == ForageLook.PlantSprouting && i % 2 == 1 ? 24 : 7 + (((i * 3) + variant) % 7);
            c.Line(x, 51, x, top, leaf.Dark, 2);

            // Long leaves arch off the stalk and droop at the tip.
            for (int y = top + 6; y < 48; y += 8)
            {
                int side = ((y / 8) + i) % 2 == 0 ? -1 : 1;
                c.Line(x, y, x + (side * 5), y - 4, leaf.Mid);
                c.Line(x + (side * 5), y - 4, x + (side * 8), y + 1, leaf.Light);
            }

            if (stubble)
            {
                c.Line(x - 1, top, x + 2, top - 2, straw);
                continue;
            }

            // The tassel at the top.
            c.Line(x, top, x - 3, top - 5, straw);
            c.Line(x, top, x, top - 6, straw);
            c.Line(x, top, x + 3, top - 4, straw);
            if (stage != ForageLook.PlantRipe)
            {
                continue;
            }

            // A fat cob in its husk, silk spilling from the end.
            int cy = top + 11 + ((i % 2) * 4);
            int cx = i % 2 == 0 ? x + 1 : x - 5;
            c.Ellipse(cx, cy, 5, 12, StreetPalette.Hex(0xe8c030));
            c.Set(cx + 1, cy + 3, StreetPalette.Hex(0xfff0a0));
            c.Set(cx + 3, cy + 5, StreetPalette.Hex(0xfff0a0));
            c.Set(cx + 1, cy + 7, StreetPalette.Hex(0xfff0a0));
            c.Line(cx, cy + 5, cx + 2, cy + 11, leaf.Light, 2);
            c.Line(cx + 4, cy + 6, cx + 3, cy + 11, leaf.Mid);
            c.Line(cx + 2, cy, cx + (i % 2 == 0 ? 5 : -1), cy - 2, StreetPalette.Hex(0xb06830));
        }
    }

    private static void Grapes(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetRamp.Hex(0x58883e);
        StreetRamp wood = StreetPalette.Wood;

        // The trellis: two posts and two rails.
        c.Rect(5, 8, 3, 45, wood.Dark);
        c.Rect(43, 8, 3, 45, wood.Dark);
        c.Rect(5, 8, 1, 45, wood.Light);
        c.Rect(43, 8, 1, 45, wood.Light);
        c.Rect(3, 12, 45, 2, wood.Mid);
        c.Rect(3, 27, 45, 2, wood.Mid);

        // The vine climbs one post and runs along the top rail.
        c.Line(25, 53, 22, 38, StreetPalette.Bark.Dark, 3);
        c.Line(22, 38, 27, 24, StreetPalette.Bark.Mid, 2);
        c.Line(27, 24, 24, 11, StreetPalette.Bark.Mid, 2);
        c.Line(24, 12, 8, 14, StreetPalette.Bark.Dark);
        c.Line(24, 11, 44, 13, StreetPalette.Bark.Dark);
        foreach ((int x, int y) in new[] { (3, 7), (11, 5), (20, 3), (30, 5), (38, 6), (7, 15), (16, 12), (33, 13), (40, 17), (24, 18), (13, 23), (30, 25) })
        {
            int yy = y + (variant * ((x % 3) - 1));
            c.Ellipse(x, yy, 9, 8, (x + y) % 2 == 0 ? leaf.Mid : leaf.Light);
            c.Line(x + 4, yy + 2, x + 4, yy + 5, leaf.Dark);
        }

        foreach ((int x, int y) in new[] { (9, 22), (19, 29), (33, 20), (39, 27) })
        {
            if (stage == ForageLook.PlantRipe)
            {
                Bunch(c, x, y, StreetPalette.Hex(variant == 0 ? 0x5a2a7a : 0x9ac050), 3);
            }
            else if (stage == ForageLook.PlantSprouting)
            {
                Bunch(c, x + 1, y, StreetPalette.Hex(0xa8d070), 2);
            }
            else
            {
                // Bare stalks where a bunch was cut.
                c.Line(x + 3, y, x + 3, y + 4, StreetPalette.Bark.Dark);
                c.Set(x + 2, y + 3, StreetPalette.Bark.Mid);
            }
        }
    }

    // A hanging bunch, rows of berries narrowing to one.
    private static void Bunch(PixelCanvas c, int x, int y, Color color, int wide)
    {
        c.Line(x + wide, y - 2, x + wide, y, StreetPalette.Bark.Dark);
        for (int row = 0; row < wide + 1; row++)
        {
            int count = Math.Max(1, wide - (row == 0 ? 0 : row - 1));
            int left = x + wide - count;
            for (int i = 0; i < count; i++)
            {
                c.Rect(left + (i * 2), y + (row * 2), 2, 2, color.Darkened((row + i) % 2 == 0 ? 0f : 0.18f));
                c.Set(left + (i * 2), y + (row * 2), color.Lightened(0.4f));
            }
        }
    }
}
