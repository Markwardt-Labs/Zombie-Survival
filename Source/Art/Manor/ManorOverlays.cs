namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the upgrade overlays: watchtower, workshop, garden and the window glow.</summary>
internal static class ManorOverlays
{
    public static PixelCanvas Watchtower(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(64, 150);
        // stone footing
        PixelCanvas footing = new(44, 14);
        ManorMaterials.StoneBlocks(footing, 0, 0, 44, 14, ManorPalette.Stone, ManorPalette.Mortar, random, 6, 7, 9, 14);
        canvas.Blit(footing, 10, 136);
        canvas.Rect(9, 135, 46, 2, ManorPalette.StoneLight);
        canvas.Rect(9, 135, 46, 1, ManorPalette.StoneLight.Highlighted(0.3f));
        // legs and bracing
        foreach (int side in new[] { 0, 1 })
        {
            int xBottom = side == 0 ? 14 : 46;
            int xTop = side == 0 ? 18 : 42;
            for (int py = 60; py < 136; py++)
            {
                float t = (py - 60) / 75f;
                int px = (int)MathF.Round(xTop + ((xBottom - xTop) * t));
                canvas.Rect(px - 2, py, 5, 1, ManorPalette.WoodDark);
                canvas.Set(px - 2, py, ManorPalette.WoodLight);
                canvas.Set(px - 1, py, ManorPalette.Wood);
                canvas.Set(px + 2, py, ManorPalette.WoodDeep);
            }
        }

        for (int level = 0; level < 3; level++)
        {
            int y0 = 62 + (level * 25);
            int y1 = y0 + 25;
            float t0 = (y0 - 60) / 75f;
            float t1 = (y1 - 60) / 75f;
            int xl0 = (int)MathF.Round(18 + (-4 * t0));
            int xr0 = (int)MathF.Round(42 + (4 * t0));
            int xl1 = (int)MathF.Round(18 + (-4 * t1));
            int xr1 = (int)MathF.Round(42 + (4 * t1));
            canvas.Line(xl0, y0, xr1, y1, ManorPalette.Wood, 2);
            canvas.Line(xr0, y0, xl1, y1, ManorPalette.Wood, 2);
            canvas.Rect(xl1 - 1, y1, xr1 - xl1 + 3, 3, ManorPalette.WoodDark);
            canvas.Rect(xl1 - 1, y1, xr1 - xl1 + 3, 1, ManorPalette.WoodLight);
        }

        // ladder
        canvas.Rect(32, 62, 1, 74, ManorPalette.WoodDark);
        canvas.Rect(37, 62, 1, 74, ManorPalette.WoodDark);
        for (int py = 66; py < 136; py += 5)
        {
            canvas.Rect(32, py, 6, 1, ManorPalette.WoodLight);
        }

        // platform
        canvas.Rect(4, 52, 56, 10, ManorPalette.Outline);
        ManorMaterials.Planks(canvas, 5, 53, 54, 8, ManorPalette.Wood, random, 4);
        canvas.Rect(5, 53, 54, 1, ManorPalette.WoodLight);
        canvas.Rect(5, 60, 54, 1, ManorPalette.WoodDeep);
        for (int px = 8; px < 58; px += 8)
        {
            canvas.Rect(px, 58, 3, 4, ManorPalette.WoodDark);
        }

        // cabin
        int cx = 10;
        int cw = 44;
        canvas.Rect(cx - 1, 24, cw + 2, 29, ManorPalette.Outline);
        ManorMaterials.Planks(canvas, cx, 25, cw, 28, ManorPalette.Hex(0x58402c), random, 4);
        for (int py = 25; py < 53; py++)
        {
            canvas.Set(cx + cw - 1, py, canvas.Get(cx + cw - 1, py).Shadowed(0.4f));
            canvas.Set(cx + cw - 2, py, canvas.Get(cx + cw - 2, py).Shadowed(0.2f));
        }

        // lit window slit and a door shape
        canvas.Rect(cx + 6, 33, 18, 10, ManorPalette.Outline);
        canvas.Rect(cx + 7, 34, 16, 8, ManorPalette.Glow);
        canvas.Rect(cx + 7, 34, 16, 2, ManorPalette.GlowWarm);
        canvas.Rect(cx + 14, 34, 1, 8, ManorPalette.WoodDark);
        canvas.Rect(cx + 7, 38, 16, 1, ManorPalette.WoodDark);
        canvas.Rect(cx + 26, 36, 12, 17, ManorPalette.Outline);
        canvas.Rect(cx + 27, 37, 10, 16, ManorPalette.Hex(0x3a281c));
        canvas.Rect(cx + 27, 37, 1, 16, ManorPalette.Wood);
        canvas.Set(cx + 35, 46, ManorPalette.Brass);
        // sandbag rail around the platform front
        for (int i = 0; i < 6; i++)
        {
            int bx = 4 + (i * 10);
            canvas.Rect(bx, 49, 9, 4, ManorPalette.Outline);
            canvas.Rect(bx + 1, 49, 7, 3, ManorPalette.Hex(0xa89868));
            canvas.Rect(bx + 1, 49, 7, 1, ManorPalette.Hex(0xc4b484));
            canvas.Rect(bx + 1, 51, 7, 1, ManorPalette.Hex(0x7a6c48));
        }

        // roof
        for (int py = 0; py < 14; py++)
        {
            int inset = 13 - py;
            int xl = 2 + (inset / 2);
            int xr = 62 - (inset / 2);
            for (int px = xl; px < xr; px++)
            {
                Color tone = ManorPalette.Hex(0x54364a).Mixed(ManorPalette.Slate, 0.3f);
                tone = ((px + (py / 3 * 2)) % 6 < 5) ? tone : tone.Shadowed(0.3f);
                if (py == 0 || px < xl + 2)
                {
                    tone = tone.Highlighted(0.2f);
                }

                if (py > 11)
                {
                    tone = tone.Shadowed(0.35f);
                }

                canvas.Set(px, 14 + py - 14 + 10, tone);
            }
        }

        canvas.Rect(30, 4, 4, 6, ManorPalette.Iron);
        canvas.Rect(31, 0, 2, 5, ManorPalette.IronLight);
        // searchlight on a bracket, hot lens with glare
        canvas.Rect(46, 40, 10, 4, ManorPalette.Outline);
        canvas.Rect(48, 36, 12, 12, ManorPalette.Outline);
        canvas.Rect(49, 37, 10, 10, ManorPalette.Iron);
        canvas.Rect(49, 37, 10, 2, ManorPalette.IronLight);
        canvas.Rect(55, 38, 4, 8, ManorPalette.Hex(0xfff6d0));
        canvas.Rect(56, 40, 3, 4, Colors.White);
        canvas.Rect(59, 38, 2, 8, ManorPalette.GlowWarm.WithAlpha(0.7f));
        for (int py = 30; py < 54; py++)
        {
            for (int px = 54; px < 64; px++)
            {
                float dx = px - 59;
                float dy = (py - 42) / 1.4f;
                float distance = MathF.Sqrt((dx * dx) + (dy * dy)) / 10f;
                if (distance < 1f && canvas.Get(px, py).A < 0.1f && ((px + py) & 1) == 0)
                {
                    canvas.Set(px, py, ManorPalette.Glow.WithAlpha((1f - distance) * 0.4f));
                }
            }
        }

        canvas.Rect(46, 44, 4, 8, ManorPalette.IronDark);
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Workshop(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(116, 84);
        // back wall of planks
        canvas.Rect(8, 22, 100, 62, ManorPalette.Outline);
        ManorMaterials.Planks(canvas, 9, 23, 98, 61, ManorPalette.Hex(0x4a3226), random, 6);
        for (int px = 9; px < 107; px += 12)
        {
            canvas.Rect(px, 23, 1, 61, ManorPalette.WoodDeep);
        }

        // shadow near the top
        for (int py = 23; py < 34; py++)
        {
            for (int px = 9; px < 107; px++)
            {
                if ((1f - ((py - 23) / 11f)) > ManorParts.Bayer[((py & 1) * 2) + (px & 1)])
                {
                    canvas.Put(px, py, canvas.Get(px, py).Mixed(ManorPalette.Outline, 0.45f));
                }
            }
        }

        // glow of the forge on the wall
        ManorParts.Halo(canvas, 88, 66, 30, ManorPalette.GlowWarm, 0.5f);
        // stone forge at right with chimney
        PixelCanvas forge = new(34, 56);
        ManorMaterials.StoneBlocks(forge, 0, 0, 34, 56, ManorPalette.Stone.Shadowed(0.06f), ManorPalette.Mortar, random, 6, 7, 8, 12);
        canvas.Rect(74, 28, 36, 58, ManorPalette.Outline);
        canvas.Blit(forge, 75, 29);
        canvas.Rect(81, 52, 22, 26, ManorPalette.Outline);
        canvas.Rect(82, 53, 20, 25, ManorPalette.Hex(0x1a1018));
        canvas.Rect(83, 66, 18, 12, ManorPalette.GlowDeep);
        canvas.Rect(85, 62, 14, 16, ManorPalette.GlowWarm);
        canvas.Rect(87, 58, 10, 20, ManorPalette.Glow);
        canvas.Rect(89, 64, 6, 14, ManorPalette.Hex(0xfff1b8));
        for (int i = 0; i < 6; i++)
        {
            canvas.Rect(84 + (i * 3), 72 + (i % 2) * 3, 3, 5, ManorPalette.GlowDeep);
        }

        canvas.Rect(81, 52, 22, 2, ManorPalette.StoneDark);
        canvas.Rect(80, 50, 24, 3, ManorPalette.StoneLight);
        canvas.Rect(80, 50, 24, 1, ManorPalette.StoneLight.Highlighted(0.2f));
        PixelCanvas flue = new(14, 30);
        ManorMaterials.StoneBlocks(flue, 0, 0, 14, 30, ManorPalette.Stone, ManorPalette.Mortar, random, 5, 6, 6, 8);
        canvas.Rect(84, 0, 16, 32, ManorPalette.Outline);
        canvas.Blit(flue, 85, 0);
        canvas.Rect(83, 0, 18, 3, ManorPalette.StoneLight);
        for (int py = 0; py < 30; py++)
        {
            canvas.Set(98, py, canvas.Get(98, py).Shadowed(0.35f));
        }

        // lean to roof, higher at the back left
        for (int px = 0; px < 116; px++)
        {
            int top = 14 + (int)(px * 0.09f);
            for (int py = top; py < top + 9; py++)
            {
                if (px >= 84 && px < 101 && py < 30)
                {
                    continue;
                }

                Color tone = ManorPalette.Wood;
                int plank = (px + (py * 2)) / 12;
                tone = plank % 2 == 0 ? ManorPalette.Wood : ManorPalette.Wood.Shadowed(0.12f);
                if (py == top)
                {
                    tone = ManorPalette.WoodLight.Highlighted(0.1f);
                }
                else if (py == top + 1)
                {
                    tone = tone.Highlighted(0.1f);
                }
                else if (py >= top + 7)
                {
                    tone = ManorPalette.WoodDeep;
                }

                canvas.Set(px, py, tone);
            }

            if (px % 11 == 3)
            {
                canvas.Set(px, top + 3, ManorPalette.WoodDark);
                canvas.Set(px, top + 4, ManorPalette.WoodDark);
            }
        }

        // posts
        foreach (int x in new[] { 2, 106 })
        {
            canvas.Rect(x - 1, 20, 7, 64, ManorPalette.Outline);
            canvas.Rect(x, 20, 5, 64, ManorPalette.Wood);
            canvas.Rect(x, 20, 1, 64, ManorPalette.WoodLight);
            canvas.Rect(x + 4, 20, 1, 64, ManorPalette.WoodDark);
            canvas.Rect(x, 24, 5, 3, ManorPalette.Iron);
        }

        // tools on the wall
        for (int i = 0; i < 5; i++)
        {
            int x = 18 + (i * 10);
            canvas.Rect(x, 34, 1, 12, ManorPalette.WoodLight);
            canvas.Rect(x - 1, 34, 3, 2, ManorPalette.IronLight);
            if (i % 2 == 0)
            {
                canvas.Rect(x - 2, 42, 5, 4, ManorPalette.Iron);
            }
            else
            {
                canvas.Rect(x, 44, 1, 3, ManorPalette.Iron);
                canvas.Rect(x - 1, 46, 3, 1, ManorPalette.IronLight);
            }
        }

        canvas.Rect(14, 30, 48, 2, ManorPalette.WoodDark);
        // workbench
        canvas.Rect(16, 62, 48, 4, ManorPalette.Outline);
        canvas.Rect(15, 63, 50, 4, ManorPalette.WoodLight.Shadowed(0.05f));
        canvas.Rect(15, 63, 50, 1, ManorPalette.WoodLight.Highlighted(0.2f));
        canvas.Rect(15, 66, 50, 1, ManorPalette.WoodDeep);
        foreach (int x in new[] { 18, 58 })
        {
            canvas.Rect(x, 67, 4, 17, ManorPalette.Wood);
            canvas.Rect(x, 67, 1, 17, ManorPalette.WoodLight);
            canvas.Rect(x + 3, 67, 1, 17, ManorPalette.WoodDark);
        }

        canvas.Rect(22, 76, 38, 3, ManorPalette.Wood);
        canvas.Rect(22, 76, 38, 1, ManorPalette.WoodLight);
        // vise and tools on the bench
        canvas.Rect(20, 57, 6, 6, ManorPalette.Iron);
        canvas.Rect(20, 57, 6, 1, ManorPalette.IronLight);
        canvas.Rect(26, 60, 4, 2, ManorPalette.IronDark);
        canvas.Rect(44, 60, 8, 3, ManorPalette.Hex(0x8a6a3a));
        canvas.Rect(52, 58, 2, 5, ManorPalette.WoodLight);
        canvas.Rect(50, 57, 6, 2, ManorPalette.IronLight);
        canvas.Rect(34, 59, 5, 4, ManorPalette.Hex(0x5a4a38));
        canvas.Rect(34, 59, 5, 1, ManorPalette.Hex(0x7a6a52));
        // anvil on a stump
        canvas.Rect(66, 70, 12, 14, ManorPalette.Outline);
        canvas.Rect(67, 71, 10, 13, ManorPalette.Wood);
        canvas.Rect(67, 71, 2, 13, ManorPalette.WoodLight);
        canvas.Rect(75, 71, 2, 13, ManorPalette.WoodDark);
        canvas.Rect(66, 66, 14, 5, ManorPalette.Outline);
        canvas.Rect(67, 67, 12, 3, ManorPalette.IronLight);
        canvas.Rect(67, 67, 12, 1, Colors.White.Darkened(0.35f));
        canvas.Rect(79, 67, 4, 2, ManorPalette.Iron);
        canvas.Rect(69, 70, 8, 2, ManorPalette.Iron);
        // firewood stack
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 4; i++)
            {
                int x = 8 + (i * 6) + (row % 2 * 3);
                int y = 70 + (row * 5);
                canvas.Rect(x - 1, y - 1, 7, 6, ManorPalette.Outline);
                canvas.Ellipse(x, y, 5, 5, ManorPalette.Hex(0x7a5030));
                canvas.Set(x + 2, y + 2, ManorPalette.Hex(0xb08050));
                canvas.Set(x + 1, y + 1, ManorPalette.Hex(0xc09460));
            }
        }

        // barrel with quenching water
        canvas.Rect(104, 70, 10, 14, ManorPalette.Outline);
        canvas.Rect(105, 71, 8, 13, ManorPalette.Wood);
        canvas.Rect(105, 71, 2, 13, ManorPalette.WoodLight);
        canvas.Rect(105, 74, 8, 1, ManorPalette.Iron);
        canvas.Rect(105, 80, 8, 1, ManorPalette.Iron);
        canvas.Rect(105, 71, 8, 2, ManorPalette.Hex(0x4b7a98));
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Garden(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(128, 56);
        // beds
        for (int bed = 0; bed < 3; bed++)
        {
            int x = 4 + (bed * 40);
            canvas.Rect(x - 1, 32, 38, 18, ManorPalette.Outline);
            canvas.Rect(x, 33, 36, 16, ManorPalette.Hex(0x4a3226));
            canvas.Speckle(x, 33, 36, 16, ManorPalette.Hex(0x4a3226), 100 + bed, 0.35f, 0.16f);
            canvas.Rect(x, 33, 36, 2, ManorPalette.Hex(0x3a281e));
            for (int row = 0; row < 3; row++)
            {
                for (int i = 0; i < 6; i++)
                {
                    int px = x + 3 + (i * 6) + (row % 2) * 2;
                    int py = 36 + (row * 4);
                    PaintVegetable(canvas, px, py, (bed + i + row) % 4, random);
                }
            }

            canvas.Rect(x - 1, 46, 38, 5, ManorPalette.Outline);
            ManorMaterials.Planks(canvas, x, 47, 36, 3, ManorPalette.Wood, random, 3);
            canvas.Rect(x, 46, 36, 1, ManorPalette.WoodLight);
        }

        // tomato stakes
        foreach (int x in new[] { 18, 98 })
        {
            canvas.Rect(x, 14, 1, 24, ManorPalette.WoodLight);
            for (int py = 20; py < 36; py += 5)
            {
                canvas.Set(x - 1, py, ManorPalette.LeafLight);
                canvas.Set(x + 1, py + 1, ManorPalette.Leaf);
                canvas.Set(x - 1, py + 1, ManorPalette.Hex(0xc0392b));
                canvas.Set(x + 1, py + 3, ManorPalette.Hex(0xe04a32));
            }
        }

        // scarecrow in the center
        int cx = 64;
        canvas.Rect(cx, 8, 2, 32, ManorPalette.WoodLight);
        canvas.Rect(cx - 12, 18, 26, 2, ManorPalette.WoodLight);
        canvas.Rect(cx - 6, 18, 14, 14, ManorPalette.Outline);
        canvas.Rect(cx - 5, 19, 12, 12, ManorPalette.Hex(0x5a6a8a));
        canvas.Rect(cx - 5, 19, 4, 12, ManorPalette.Hex(0x6a7a9a));
        canvas.Rect(cx - 5, 23, 12, 2, ManorPalette.Hex(0x8a4a3a));
        canvas.Rect(cx - 1, 26, 3, 3, ManorPalette.Hex(0x3a4a68));
        for (int i = 0; i < 4; i++)
        {
            canvas.Line(cx - 13 - i, 20, cx - 15 - i, 24 + i, ManorPalette.Hex(0xd0b050));
            canvas.Line(cx + 14 + i, 20, cx + 16 + i, 24 + i, ManorPalette.Hex(0xd0b050));
        }

        canvas.Line(cx - 3, 31, cx - 4, 36, ManorPalette.Hex(0xd0b050));
        canvas.Line(cx + 5, 31, cx + 6, 36, ManorPalette.Hex(0xb89a40));
        canvas.Ellipse(cx - 4, 8, 10, 10, ManorPalette.Hex(0xc4a470));
        canvas.Rect(cx - 2, 12, 2, 2, ManorPalette.Outline);
        canvas.Rect(cx + 2, 12, 2, 2, ManorPalette.Outline);
        canvas.Rect(cx - 1, 15, 4, 1, ManorPalette.WoodDeep);
        canvas.Rect(cx - 8, 6, 18, 3, ManorPalette.Outline);
        canvas.Rect(cx - 7, 6, 16, 2, ManorPalette.Hex(0x9a7a3a));
        canvas.Rect(cx - 3, 0, 8, 7, ManorPalette.Outline);
        canvas.Rect(cx - 2, 1, 6, 6, ManorPalette.Hex(0xb08a46));
        canvas.Rect(cx - 2, 5, 6, 1, ManorPalette.Hex(0x5a3a28));
        canvas.Rect(cx - 2, 1, 2, 6, ManorPalette.Hex(0xc4a05a));
        canvas.Set(cx + 10, 12, ManorPalette.Hex(0x1a1a22));
        canvas.Set(cx + 11, 11, ManorPalette.Hex(0x1a1a22));
        // picket fence in front
        canvas.Rect(0, 50, 128, 6, ManorPalette.Outline.WithAlpha(0f));
        for (int px = 0; px < 128; px += 5)
        {
            canvas.Rect(px, 46, 4, 10, ManorPalette.Outline);
            canvas.Rect(px, 47, 3, 9, ManorPalette.Hex(0xb8a888));
            canvas.Rect(px, 47, 1, 9, ManorPalette.Hex(0xd4c6a6));
            canvas.Rect(px + 2, 47, 1, 9, ManorPalette.Hex(0x8a7a62));
            canvas.Set(px + 1, 45, ManorPalette.Outline);
            canvas.Rect(px + 1, 46, 1, 1, ManorPalette.Hex(0xd4c6a6));
        }

        canvas.Rect(0, 49, 128, 2, ManorPalette.Hex(0x8a7a62));
        canvas.Rect(0, 49, 128, 1, ManorPalette.Hex(0xb8a888));
        canvas.Rect(0, 53, 128, 2, ManorPalette.Hex(0x8a7a62));
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    /// <summary>Lays warm dithered light over the windows and lanterns of the house; mostly transparent.</summary>
    public static PixelCanvas Glow(ManorHouse house)
    {
        PixelCanvas canvas = new(ManorHouse.Width, ManorHouse.Height);
        foreach (Rect2I light in house.Lights)
        {
            GlowAt(canvas, light.Position.X + (light.Size.X / 2), light.Position.Y + (light.Size.Y / 2), (light.Size.X / 2) + 12, (light.Size.Y / 2) + 12, 0.34f);
        }

        foreach (Vector2I lantern in house.Lanterns)
        {
            GlowAt(canvas, lantern.X, lantern.Y, 22, 22, 0.42f);
        }

        return canvas;
    }

    private static void GlowAt(PixelCanvas canvas, int cx, int cy, int rx, int ry, float strength)
    {
        for (int py = cy - ry; py <= cy + ry; py++)
        {
            for (int px = cx - rx; px <= cx + rx; px++)
            {
                float dx = (px - cx) / (float)rx;
                float dy = (py - cy) / (float)ry;
                float distance = MathF.Sqrt((dx * dx) + (dy * dy));
                if (distance >= 1f)
                {
                    continue;
                }

                float amount = (1f - distance) * strength;
                float threshold = ManorParts.Bayer[((py & 1) * 2) + (px & 1)] * 0.3f;
                if (amount > threshold * 0.6f + 0.02f)
                {
                    float existing = canvas.Get(px, py).A;
                    float alpha = Math.Min(0.34f, MathF.Max(existing, amount * 0.9f));
                    canvas.Put(px, py, ManorPalette.Hex(0xffc060).WithAlpha(alpha));
                }
            }
        }
    }

    private static void PaintVegetable(PixelCanvas canvas, int x, int y, int kind, RandomNumberGenerator random)
    {
        switch (kind)
        {
            case 0:
                // cabbage
                canvas.Rect(x, y - 3, 5, 5, ManorPalette.Hex(0x5a8a48));
                canvas.Rect(x + 1, y - 4, 3, 1, ManorPalette.Hex(0x7aaa58));
                canvas.Rect(x, y - 3, 1, 4, ManorPalette.Hex(0x7aaa58));
                canvas.Rect(x + 4, y - 2, 1, 4, ManorPalette.Hex(0x3a6a38));
                canvas.Set(x + 2, y - 2, ManorPalette.Hex(0xa0c878));
                break;
            case 1:
                // carrots
                canvas.Set(x + 1, y - 1, ManorPalette.Hex(0xe0803a));
                canvas.Set(x + 1, y - 4, ManorPalette.LeafLight);
                canvas.Set(x, y - 3, ManorPalette.Leaf);
                canvas.Set(x + 2, y - 3, ManorPalette.Leaf);
                canvas.Set(x + 1, y - 3, ManorPalette.LeafLight);
                canvas.Set(x + 1, y - 2, ManorPalette.Leaf);
                break;
            case 2:
                // lettuce
                canvas.Rect(x, y - 2, 4, 3, ManorPalette.Hex(0x7aaa48));
                canvas.Set(x, y - 3, ManorPalette.Hex(0x9aca68));
                canvas.Set(x + 3, y - 3, ManorPalette.Hex(0x9aca68));
                canvas.Set(x + 1, y, ManorPalette.Hex(0x4a7a38));
                break;
            default:
                // pumpkin
                canvas.Rect(x, y - 2, 5, 4, ManorPalette.Hex(0xc8702a));
                canvas.Rect(x, y - 2, 1, 4, ManorPalette.Hex(0xe8903a));
                canvas.Rect(x + 4, y - 1, 1, 3, ManorPalette.Hex(0x8a4a22));
                canvas.Rect(x + 2, y - 3, 1, 1, ManorPalette.Leaf);
                canvas.Set(x + 2, y - 1, ManorPalette.Hex(0x8a4a22));
                break;
        }

        _ = random;
    }
}
