namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the estate scenery: trees, fountain, statue, hedge, lamp, pillar, paths.</summary>
internal static class ManorScenery
{
    public static PixelCanvas Tree(int kind, RandomNumberGenerator random)
    {
        Color dark = ManorPalette.Hex(0x1b3328);
        Color mid = ManorPalette.Hex(0x2a4d37);
        Color light = ManorPalette.Hex(0x45703f);
        Color bright = ManorPalette.Hex(0x7a9a4c);
        if (kind == 0)
        {
            // dark spreading oak
            PixelCanvas canvas = new(128, 160);
            Trunk(canvas, 64, 159, 14, 70, random, 2);
            Branch(canvas, 64, 100, 34, 62, 4, random);
            Branch(canvas, 64, 96, 98, 66, 4, random);
            Branch(canvas, 62, 120, 24, 86, 3, random);
            Branch(canvas, 66, 118, 106, 82, 3, random);
            List<Vector3> blobs = [];
            for (int i = 0; i < 46; i++)
            {
                float angle = random.Randf() * MathF.PI * 2f;
                float distance = MathF.Sqrt(random.Randf());
                float x = 64 + (MathF.Cos(angle) * distance * 52f);
                float y = 56 + (MathF.Sin(angle) * distance * 40f);
                blobs.Add(new Vector3(x, y, random.RandiRange(9, 15)));
            }

            Foliage(canvas, blobs, dark, mid, light, bright, random);
            return Finish(canvas);
        }

        if (kind == 1)
        {
            // tall cypress
            PixelCanvas canvas = new(56, 160);
            Trunk(canvas, 28, 159, 6, 20, random, 1);
            List<Vector3> blobs = [];
            for (int i = 0; i < 70; i++)
            {
                float t = random.Randf();
                float y = 14 + (t * 130f);
                float half = MathF.Sin(MathF.Pow(t, 0.6f) * MathF.PI * 0.5f + 0.15f) * 18f * (t < 0.1f ? 0.5f : 1f);
                float x = 28 + ((random.Randf() - 0.5f) * 2f * half * 0.8f);
                blobs.Add(new Vector3(x, y, random.RandiRange(6, 10)));
            }

            Foliage(canvas, blobs, dark.Shadowed(0.1f), mid.Shadowed(0.1f), light.Shadowed(0.1f), bright.Shadowed(0.15f), random);
            return Finish(canvas);
        }

        {
            // broad old elm with a gnarled trunk
            PixelCanvas canvas = new(104, 150);
            Trunk(canvas, 52, 149, 12, 60, random, 2);
            Branch(canvas, 52, 96, 22, 60, 3, random);
            Branch(canvas, 54, 90, 86, 56, 3, random);
            List<Vector3> blobs = [];
            for (int i = 0; i < 38; i++)
            {
                float angle = random.Randf() * MathF.PI * 2f;
                float distance = MathF.Sqrt(random.Randf());
                blobs.Add(new Vector3(52 + (MathF.Cos(angle) * distance * 40f), 50 + (MathF.Sin(angle) * distance * 38f), random.RandiRange(8, 13)));
            }

            Foliage(canvas, blobs, dark.Mixed(ManorPalette.Hex(0x3a3a2a), 0.25f), mid.Mixed(ManorPalette.Hex(0x4a5a30), 0.25f), light.Mixed(ManorPalette.Hex(0x7a7a3a), 0.2f), bright.Mixed(ManorPalette.Hex(0xb09a4a), 0.3f), random);
            return Finish(canvas);
        }
    }

    /// <summary>The size of the fountain's picture.</summary>
    public static readonly Vector2I FountainSize = new(72, 64);

    public static PixelCanvas Fountain(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(FountainSize.X, FountainSize.Y);
        Color stone = ManorPalette.StoneLight.Shadowed(0.05f);
        Color water = ManorPalette.Hex(0x4b7a98);
        // lower basin
        canvas.Rect(2, 44, 68, 20, stone.Shadowed(0.1f));
        ManorMaterials.StoneBlocks(canvas, 2, 46, 68, 18, stone.Shadowed(0.05f), ManorPalette.Mortar, random, 5, 6, 9, 14);
        for (int px = 2; px < 70; px++)
        {
            canvas.Set(px, 63, stone.Shadowed(0.35f));
        }

        canvas.Rect(0, 40, 72, 6, stone);
        canvas.Rect(0, 40, 72, 2, stone.Highlighted(0.25f));
        canvas.Rect(0, 44, 72, 2, stone.Shadowed(0.25f));
        canvas.Rect(4, 36, 64, 5, water.Shadowed(0.25f));
        canvas.Rect(6, 37, 60, 3, water);
        for (int px = 8; px < 64; px += 3)
        {
            canvas.Set(px + ((px / 3) % 2), 38, water.Highlighted(0.5f));
        }

        canvas.Rect(4, 36, 64, 1, stone.Shadowed(0.1f));
        // column and bowls
        canvas.Rect(32, 22, 8, 16, stone);
        canvas.Rect(32, 22, 2, 16, stone.Highlighted(0.25f));
        canvas.Rect(38, 22, 2, 16, stone.Shadowed(0.3f));
        canvas.Rect(24, 30, 24, 4, stone);
        canvas.Rect(24, 30, 24, 1, stone.Highlighted(0.3f));
        canvas.Rect(26, 34, 20, 2, stone.Shadowed(0.2f));
        canvas.Rect(18, 18, 36, 5, stone);
        canvas.Rect(18, 18, 36, 1, stone.Highlighted(0.3f));
        canvas.Rect(20, 23, 32, 2, stone.Shadowed(0.2f));
        canvas.Rect(21, 16, 30, 3, water);
        canvas.Rect(21, 16, 30, 1, water.Highlighted(0.4f));
        canvas.Rect(34, 6, 4, 12, stone);
        canvas.Rect(34, 6, 1, 12, stone.Highlighted(0.3f));
        canvas.Rect(32, 4, 8, 3, stone.Highlighted(0.1f));
        canvas.Rect(35, 0, 2, 5, stone.Highlighted(0.2f));
        // The spray is painted over this by WaterArt, so a stagnant fountain can stand without it.
        ManorMaterials.Weather(canvas, 2, 44, 68, 20, random, 10, ManorPalette.Moss);
        return Finish(canvas);
    }

    public static PixelCanvas Statue(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(36, 76);
        Color stone = ManorPalette.StoneLight.Shadowed(0.08f);
        // pedestal
        canvas.Rect(4, 58, 28, 18, stone.Shadowed(0.05f));
        ManorMaterials.StoneBlocks(canvas, 4, 60, 28, 16, stone, ManorPalette.Mortar, random, 5, 6, 9, 13);
        canvas.Rect(2, 56, 32, 4, stone.Highlighted(0.1f));
        canvas.Rect(2, 56, 32, 1, stone.Highlighted(0.3f));
        canvas.Rect(2, 59, 32, 1, stone.Shadowed(0.3f));
        canvas.Rect(11, 64, 14, 6, stone.Shadowed(0.3f));
        canvas.Rect(12, 65, 12, 4, stone.Shadowed(0.1f));
        // wings
        Color body = ManorPalette.Hex(0xc4c0b2);
        List<Vector2I> wingLeft = [new(18, 24), new(4, 12), new(3, 30), new(8, 44), new(17, 50)];
        List<Vector2I> wingRight = [new(18, 24), new(32, 12), new(33, 30), new(28, 44), new(19, 50)];
        canvas.Polygon(wingLeft, body.Shadowed(0.12f));
        canvas.Polygon(wingRight, body.Shadowed(0.3f));
        for (int i = 0; i < 4; i++)
        {
            canvas.Line(16 - (i * 3), 28 + (i * 4), 6 - (i * 1), 24 + (i * 7), body.Shadowed(0.35f));
            canvas.Line(20 + (i * 3), 28 + (i * 4), 30 + (i * 1), 24 + (i * 7), body.Shadowed(0.45f));
        }

        // robe
        List<Vector2I> robe = [new(14, 24), new(22, 24), new(26, 56), new(10, 56)];
        canvas.Polygon(robe, body);
        canvas.Rect(11, 50, 14, 6, body.Shadowed(0.1f));
        for (int px = 12; px < 25; px += 3)
        {
            canvas.Line(px, 34, px - 1, 55, body.Shadowed(0.22f));
        }

        canvas.Line(14, 25, 11, 55, body.Highlighted(0.3f));
        canvas.Line(22, 25, 25, 55, body.Shadowed(0.4f));
        // head and arms: a bowed head with its hair falling to the shoulders, set on a neck
        canvas.Rect(16, 20, 4, 5, body.Shadowed(0.2f));
        canvas.Ellipse(13, 11, 10, 11, body.Shadowed(0.18f));
        canvas.Ellipse(15, 13, 6, 9, body.Highlighted(0.12f));
        canvas.Rect(15, 11, 4, 1, body.Highlighted(0.3f));
        canvas.Set(16, 17, body.Shadowed(0.4f));
        canvas.Set(19, 17, body.Shadowed(0.4f));
        canvas.Rect(13, 24, 10, 3, body.Highlighted(0.05f));
        canvas.Rect(15, 28, 6, 6, body.Shadowed(0.18f));
        canvas.Rect(16, 28, 4, 2, body.Highlighted(0.1f));
        canvas.Rect(17, 30, 2, 5, body.Highlighted(0.25f));
        ManorMaterials.Weather(canvas, 4, 12, 28, 60, random, 14, ManorPalette.Moss);
        return Finish(canvas);
    }

    /// <summary>The number of shapes of a hedge block.</summary>
    public static readonly int HedgeLooks = 4;

    /// <summary>A 48 by 34 block of hedge in one of its shapes: still clipped, grown out, domed or dying back.</summary>
    public static PixelCanvas Hedge(RandomNumberGenerator random, int look = 0)
    {
        int w = 48;
        int h = 34;
        PixelCanvas canvas = new(w, h);
        Color dark = ManorPalette.Hex(0x1b3328);
        Color mid = ManorPalette.Hex(0x2d5237);
        Color light = ManorPalette.Hex(0x4a7640);
        int[] tops = new int[w];
        for (int px = 0; px < w; px++)
        {
            float edge = Math.Min(px, w - 1 - px);
            float wave = MathF.Sin(px * MathF.PI * 2f / 6f) * 1.2f;
            float top = look switch
            {
                1 => 5f + (MathF.Sin((px * 0.37f) + 1.1f) * 2.4f) + (MathF.Sin(px * 0.91f) * 1.3f),
                2 => 3f + (6f * MathF.Pow(MathF.Abs((px - 23.5f) / 23.5f), 2f)) + wave,
                3 => 6f + wave + (px is > 26 and < 40 ? 3f * MathF.Sin((px - 26) * MathF.PI / 14f) : 0f),
                _ => 5f + wave,
            };
            tops[px] = (int)MathF.Round(top + MathF.Max(0f, 3f - edge));
            for (int py = tops[px]; py < h; py++)
            {
                canvas.Set(px, py, py < tops[px] + 2 ? light : (py > h - 7 ? dark : mid));
            }
        }

        for (int i = 0; i < 70; i++)
        {
            int cx = random.RandiRange(0, w - 3);
            int cy = random.RandiRange(7, h - 4);
            int tone = random.RandiRange(0, 2);
            Color color = tone == 0 ? dark : (tone == 1 ? light : light.Highlighted(0.15f));
            for (int dx = 0; dx < 3; dx++)
            {
                canvas.Set(cx + dx, cy, color);
            }

            canvas.Set(cx + 1, cy - 1, color);
        }

        for (int i = 0; i < (look == 1 ? 3 : 8); i++)
        {
            canvas.Set(random.RandiRange(1, w - 2), random.RandiRange(10, h - 8), ManorPalette.Hex(look == 2 ? 0xd8d4c0 : 0xb04a58));
        }

        if (look == 1)
        {
            // Nobody has clipped this one: shoots stand clear of the top and one trails down the front.
            foreach (int x in new[] { 6, 17, 29, 38 })
            {
                canvas.Line(x, tops[x], x + random.RandiRange(-2, 2), 1, mid);
                canvas.Set(x + 1, 2, light);
                canvas.Set(x - 1, 3, light);
            }

            canvas.Line(33, 12, 36, 26, ManorPalette.Hex(0x66804a));
        }
        else if (look == 3)
        {
            // A patch has died back to bare twigs.
            for (int i = 0; i < 90; i++)
            {
                int x = random.RandiRange(26, 40);
                int y = random.RandiRange(tops[x] + 1, 25);
                canvas.Set(x, y, ManorPalette.Hex((i % 3) switch { 0 => 0x5a4c34, 1 => 0x6e5c3c, _ => 0x40382a }));
            }

            canvas.Line(32, 27, 29, 14, ManorPalette.Hex(0x2c231a));
            canvas.Line(32, 22, 37, 13, ManorPalette.Hex(0x2c231a));
        }

        for (int px = 0; px < w; px++)
        {
            canvas.Set(px, h - 1, dark.Shadowed(0.4f));
            canvas.Set(px, h - 2, dark.Shadowed(0.2f));
        }

        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas LampPost(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(48, 100);
        Color iron = ManorPalette.Iron;
        // pole
        canvas.Rect(22, 34, 4, 62, iron);
        canvas.Rect(22, 34, 1, 62, ManorPalette.IronLight);
        canvas.Rect(25, 34, 1, 62, ManorPalette.IronDark);
        canvas.Rect(21, 36, 6, 2, iron.Shadowed(0.2f));
        canvas.Rect(20, 60, 8, 2, iron);
        canvas.Rect(20, 60, 8, 1, ManorPalette.IronLight);
        canvas.Rect(18, 86, 12, 4, iron);
        canvas.Rect(18, 86, 12, 1, ManorPalette.IronLight);
        canvas.Rect(16, 90, 16, 6, iron);
        canvas.Rect(16, 90, 16, 1, ManorPalette.IronLight);
        canvas.Rect(16, 95, 16, 5, iron.Shadowed(0.15f));
        canvas.Rect(30, 94, 2, 6, ManorPalette.IronDark);
        canvas.Rect(20, 92, 8, 1, ManorPalette.Brass);
        // scroll arms
        canvas.Line(22, 68, 16, 64, iron);
        canvas.Line(16, 64, 15, 68, iron);
        canvas.Line(26, 68, 32, 64, iron);
        canvas.Line(32, 64, 33, 68, iron);
        // lantern, dead since the power went: the panes smashed out, the cap knocked askew and the finial snapped off
        Color hollow = ManorPalette.Hex(0x07080d);
        Color glass = ManorPalette.Hex(0x7c8cb4);
        canvas.Rect(19, 31, 10, 3, iron);
        canvas.Rect(20, 28, 8, 3, ManorPalette.IronLight.Shadowed(0.1f));
        canvas.Rect(18, 13, 12, 16, hollow);

        // what is left of the panes: teeth of glass in the corners
        canvas.Rect(19, 14, 4, 1, glass);
        canvas.Rect(19, 15, 2, 2, glass);
        canvas.Rect(19, 17, 1, 3, glass.Shadowed(0.2f));
        canvas.Rect(28, 14, 1, 5, glass.Shadowed(0.3f));
        canvas.Rect(27, 14, 1, 2, glass);
        canvas.Rect(19, 26, 1, 2, glass.Shadowed(0.1f));
        canvas.Rect(20, 27, 3, 1, glass);
        canvas.Rect(26, 26, 3, 2, glass.Shadowed(0.2f));
        canvas.Rect(27, 24, 1, 2, glass);

        // the bare burner, bent over
        canvas.Rect(23, 23, 2, 5, ManorPalette.IronDark);
        canvas.Rect(24, 22, 2, 1, ManorPalette.Brass.Shadowed(0.35f));
        canvas.Rect(18, 13, 1, 16, iron);
        canvas.Rect(29, 13, 1, 16, ManorPalette.IronDark);
        canvas.Rect(18, 13, 12, 1, iron);
        canvas.Rect(18, 28, 12, 1, iron);

        // the cap hangs off one side
        canvas.Line(17, 8, 29, 12, iron);
        canvas.Line(17, 9, 29, 13, iron);
        canvas.Line(18, 7, 27, 10, ManorPalette.IronLight.Shadowed(0.15f));
        canvas.Rect(20, 7, 5, 2, iron);
        canvas.Rect(21, 5, 2, 2, ManorPalette.IronDark);

        // a pane still hanging by its lead, and its splinters at the foot
        canvas.Line(30, 28, 31, 33, ManorPalette.IronDark);
        canvas.Rect(30, 34, 2, 3, glass.Shadowed(0.15f));
        canvas.Set(18, 99, glass);
        canvas.Set(19, 99, glass.Highlighted(0.2f));
        canvas.Set(27, 98, glass);
        return Finish(canvas);
    }

    /// <summary>A pillar in one of its states: sound, its finial broken off, wound with ivy or mossed and cracked.</summary>
    public static PixelCanvas FencePost(RandomNumberGenerator random, int look)
    {
        PixelCanvas canvas = FencePost(random);
        switch (look)
        {
            case 1:
                // The ball is gone from the cap, leaving a jagged stump.
                canvas.Erase(0, 0, canvas.Width, 9);
                canvas.Rect(6, 7, 4, 2, ManorPalette.StoneDark);
                canvas.Set(6, 6, ManorPalette.Stone);
                canvas.Set(9, 5, ManorPalette.Stone);
                canvas.Set(9, 6, ManorPalette.StoneDark);
                break;
            case 2:
                Color ivy = ManorPalette.Hex(0x3f6038);
                for (int i = 0; i < 90; i++)
                {
                    float up = random.Randf();
                    int y = 60 - (int)(up * up * 46f) - random.RandiRange(0, 3);
                    int x = 7 + (int)(MathF.Sin(y * 0.22f) * 4f) + random.RandiRange(-2, 2);
                    Color leaf = ManorPalette.Vary(ivy, random, 0.22f);
                    canvas.Set(Math.Clamp(x, 1, 14), y, leaf.Highlighted(0.18f));
                    canvas.Set(Math.Clamp(x + 1, 1, 14), y, leaf);
                    canvas.Set(Math.Clamp(x, 1, 14), y + 1, leaf.Shadowed(0.25f));
                }

                break;
            case 3:
                int crack = 6;
                for (int y = 17; y < 50; y++)
                {
                    crack = Math.Clamp(crack + random.RandiRange(-1, 1), 3, 11);
                    canvas.Set(crack, y, ManorPalette.Outline);
                }

                ManorMaterials.Weather(canvas, 2, 36, 12, 26, random, 14, ManorPalette.Moss);
                break;
        }

        return canvas;
    }

    public static PixelCanvas FencePost(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(16, 64);
        Color stone = ManorPalette.StoneLight.Shadowed(0.08f);
        PixelCanvas shaft = new(12, 52);
        ManorMaterials.StoneBlocks(shaft, 0, 0, 12, 52, stone, ManorPalette.Mortar, random, 6, 8, 12, 12, 0.06f);
        for (int py = 0; py < 52; py++)
        {
            shaft.Set(0, py, shaft.Get(0, py).Highlighted(0.12f));
            shaft.Set(10, py, shaft.Get(10, py).Shadowed(0.2f));
            shaft.Set(11, py, shaft.Get(11, py).Shadowed(0.3f));
        }

        canvas.Blit(shaft, 2, 12);
        canvas.Rect(1, 60, 14, 4, stone.Shadowed(0.1f));
        canvas.Rect(1, 60, 14, 1, stone.Highlighted(0.15f));
        canvas.Rect(0, 12, 16, 4, stone.Highlighted(0.05f));
        canvas.Rect(0, 12, 16, 1, stone.Highlighted(0.3f));
        canvas.Rect(0, 15, 16, 1, stone.Shadowed(0.3f));
        canvas.Rect(13, 13, 3, 3, stone.Shadowed(0.25f));
        canvas.Rect(4, 9, 8, 3, stone);
        canvas.Rect(4, 9, 8, 1, stone.Highlighted(0.25f));
        canvas.Ellipse(4, 2, 8, 8, stone);
        canvas.Rect(5, 3, 2, 2, stone.Highlighted(0.4f));
        canvas.Rect(9, 6, 3, 3, stone.Shadowed(0.3f));
        canvas.Rect(7, 0, 2, 2, ManorPalette.IronLight);
        ManorMaterials.Weather(canvas, 2, 14, 12, 48, random, 6, ManorPalette.Moss);
        return Finish(canvas);
    }

    /// <summary>A gravel path with cobble edging whose top end meets the porch steps.</summary>
    public static PixelCanvas Path(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(64, 120);
        Color gravel = ManorPalette.Hex(0x8a7d68);
        for (int py = 0; py < 120; py++)
        {
            int wobble = (int)MathF.Round(MathF.Sin(py * 0.17f) * 1.5f);
            for (int px = 5; px < 59; px++)
            {
                int dx = px + wobble;
                if (dx < 4 || dx > 60)
                {
                    continue;
                }

                canvas.Set(px, py, gravel);
            }
        }

        for (int i = 0; i < 700; i++)
        {
            int px = random.RandiRange(5, 58);
            int py = random.RandiRange(0, 119);
            canvas.Put(px, py, random.Randf() < 0.5f ? gravel.Shadowed(0.18f) : gravel.Highlighted(0.16f));
        }

        for (int i = 0; i < 90; i++)
        {
            int px = random.RandiRange(7, 56);
            int py = random.RandiRange(0, 118);
            Color pebble = ManorPalette.Vary(ManorPalette.Hex(0xa09680), random, 0.12f);
            canvas.Set(px, py, pebble.Highlighted(0.2f));
            canvas.Set(px + 1, py, pebble);
            canvas.Set(px + 1, py + 1, pebble.Shadowed(0.3f));
        }

        // cart ruts
        foreach (int rut in new[] { 20, 44 })
        {
            for (int py = 0; py < 120; py++)
            {
                int px = rut + (int)MathF.Round(MathF.Sin((py * 0.11f) + rut) * 1.2f);
                canvas.Set(px, py, canvas.Get(px, py).Shadowed(0.14f));
            }
        }

        // cobble edging
        foreach (int side in new[] { 0, 1 })
        {
            int baseX = side == 0 ? 0 : 56;
            for (int py = 0; py < 120; py += 6)
            {
                int offset = random.RandiRange(0, 2);
                int cw = random.RandiRange(6, 8);
                int px = side == 0 ? baseX + offset : baseX + 8 - cw - offset;
                Color cobble = ManorPalette.Vary(ManorPalette.Stone, random, 0.12f);
                canvas.Rect(px, py, cw, 5, ManorPalette.Outline);
                canvas.Rect(px + 1, py + 1, cw - 2, 3, cobble);
                canvas.Rect(px + 1, py + 1, cw - 2, 1, cobble.Highlighted(0.2f));
                canvas.Rect(px + cw - 2, py + 2, 1, 2, cobble.Shadowed(0.25f));
            }
        }

        return canvas;
    }

    /// <summary>A forecourt apron of gravel and paving stones, 560 by 80 with grassy ragged edges left transparent.</summary>
    public static PixelCanvas Yard(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(560, 80);
        Color gravel = ManorPalette.Hex(0x7f7462);
        for (int px = 0; px < 560; px++)
        {
            int top = 10 + (int)MathF.Round(MathF.Sin(px * 0.05f) * 3f) + random.RandiRange(0, 1);
            int bottom = 72 + (int)MathF.Round(MathF.Sin((px * 0.07f) + 2f) * 3f) + random.RandiRange(0, 1);
            for (int py = top; py < bottom; py++)
            {
                canvas.Set(px, py, gravel);
            }
        }

        for (int i = 0; i < 6000; i++)
        {
            int px = random.RandiRange(0, 559);
            int py = random.RandiRange(8, 76);
            if (canvas.Get(px, py).A > 0.5f)
            {
                canvas.Put(px, py, random.Randf() < 0.5f ? gravel.Shadowed(0.16f) : gravel.Highlighted(0.14f));
            }
        }

        for (int i = 0; i < 260; i++)
        {
            int px = random.RandiRange(0, 556);
            int py = random.RandiRange(10, 72);
            if (canvas.Get(px, py).A > 0.5f && canvas.Get(px + 2, py + 1).A > 0.5f)
            {
                Color pebble = ManorPalette.Vary(ManorPalette.Hex(0x9a907a), random, 0.12f);
                canvas.Set(px, py, pebble.Highlighted(0.2f));
                canvas.Set(px + 1, py, pebble);
                canvas.Set(px + 1, py + 1, pebble.Shadowed(0.3f));
                canvas.Set(px + 2, py + 1, pebble.Shadowed(0.4f));
            }
        }

        return canvas;
    }

    private static PixelCanvas Finish(PixelCanvas canvas)
    {
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    private static void Trunk(PixelCanvas canvas, int centerX, int bottom, int w, int h, RandomNumberGenerator random, int flare)
    {
        Color bark = ManorPalette.Hex(0x4a3226);
        int top = bottom - h;
        for (int py = top; py <= bottom; py++)
        {
            float t = (py - top) / (float)h;
            int half = (w / 2) + (int)(t * t * 6f * flare);
            half += (int)MathF.Round(MathF.Sin(py * 0.3f) * 1f);
            for (int px = centerX - half; px < centerX + half; px++)
            {
                int dx = px - (centerX - half);
                Color tone = bark;
                if (dx < 2)
                {
                    tone = bark.Highlighted(0.2f);
                }
                else if (dx > (half * 2) - 4)
                {
                    tone = bark.Shadowed(0.4f);
                }
                else if (((px * 3) + (py / 5)) % 7 == 0)
                {
                    tone = bark.Shadowed(0.25f);
                }
                else if (random.Randf() < 0.05f)
                {
                    tone = bark.Highlighted(0.12f);
                }

                canvas.Set(px, py, tone);
            }
        }
    }

    private static void Branch(PixelCanvas canvas, int x0, int y0, int x1, int y1, int thickness, RandomNumberGenerator random)
    {
        Color bark = ManorPalette.Hex(0x4a3226);
        canvas.Line(x0, y0, x1, y1, bark.Shadowed(0.3f), thickness);
        canvas.Line(x0 - 1, y0 - 1, x1 - 1, y1 - 1, bark, Math.Max(1, thickness - 2));
    }

    private static void Foliage(PixelCanvas canvas, List<Vector3> blobs, Color dark, Color mid, Color light, Color bright, RandomNumberGenerator random)
    {
        List<Vector3> ordered = [.. blobs.OrderBy(b => b.Y)];
        foreach (Vector3 blob in ordered)
        {
            int radius = (int)blob.Z;
            canvas.Ellipse((int)blob.X - radius, (int)blob.Y - radius, radius * 2, (int)(radius * 1.8f), dark);
        }

        foreach (Vector3 blob in ordered)
        {
            int radius = (int)blob.Z;
            int diameter = (radius * 2) - 3;
            canvas.Ellipse((int)blob.X - radius + 1, (int)blob.Y - radius, diameter, (int)(radius * 1.5f), mid);
            canvas.Ellipse((int)blob.X - radius + 2, (int)blob.Y - radius + 1, Math.Max(3, diameter - 5), Math.Max(3, (int)(radius * 0.95f)), light);
            for (int i = 0; i < radius; i++)
            {
                int px = (int)blob.X - radius + 2 + random.RandiRange(0, Math.Max(1, diameter - 5));
                int py = (int)blob.Y - radius + 1 + random.RandiRange(0, Math.Max(1, radius - 3));
                canvas.Set(px, py, random.Randf() < 0.5f ? bright : mid);
                canvas.Set(px + 1, py, bright.Shadowed(0.1f));
            }
        }

        // leafy edge flecks
        foreach (Vector3 blob in ordered)
        {
            for (int i = 0; i < 5; i++)
            {
                float angle = random.Randf() * MathF.PI * 2f;
                int px = (int)(blob.X + (MathF.Cos(angle) * blob.Z));
                int py = (int)(blob.Y + (MathF.Sin(angle) * blob.Z * 0.85f));
                if (canvas.Get(px, py).A > 0.5f && canvas.Get(px, py - 1).A < 0.5f)
                {
                    canvas.Set(px, py - 1, mid);
                    canvas.Set(px + 1, py - 1, light);
                }
            }
        }
    }
}
