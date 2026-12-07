namespace Markwardt.ZombieSurvival;

/// <summary>The painted mansion facade together with the positions of its lights.</summary>
internal sealed class ManorHouse
{
    public static readonly int Width = 520;
    public static readonly int Height = 280;
    public static readonly int DoorCenterX = 260;
    public static readonly int DoorWidth = 44;

    internal static readonly int Eave = 130;
    internal static readonly int Ridge = 46;
    internal static readonly int Floor = 267;

    private readonly PixelCanvas canvas = new(Width, Height);
    private readonly RandomNumberGenerator random;

    private ManorHouse(int seed)
        => random = ManorPalette.Random(seed);

    /// <summary>Gets the painted facade.</summary>
    public PixelCanvas Canvas => canvas;

    /// <summary>Gets the lit windows as boxes (x, y, width, height).</summary>
    public List<Rect2I> Lights { get; } = [];

    /// <summary>Gets the lantern positions.</summary>
    public List<Vector2I> Lanterns { get; } = [];

    public static ManorHouse Paint(int seed)
    {
        ManorHouse house = new(seed);
        house.PaintAll();
        return house;
    }

    private void PaintAll()
    {
        PaintRoof();
        PaintChimney(94, 8, 64, 3);
        PaintChimney(424, 8, 64, 3);
        PaintChimney(26, 18, 120, 2);
        PaintDormer(172, 130, 26, true);
        PaintDormer(348, 130, 26, random.Randf() > 0.3f);
        PaintWalls();
        PaintGutter();
        PaintBays();
        PaintCenterBlock();
        PaintGables();
        PaintWindows();
        PaintPorch();
        PaintDetails();
        canvas.Outline(ManorPalette.Outline);
    }

    private void PaintRoof()
    {
        PixelCanvas roof = new(492, Eave - Ridge + 2);
        ManorMaterials.Slate(roof, 0, 0, roof.Width, roof.Height, random, 0.07f);
        canvas.Blit(roof, 14, Ridge);
        // ridge cap with iron cresting
        canvas.Rect(12, Ridge - 4, 496, 6, ManorPalette.Outline);
        canvas.Rect(13, Ridge - 3, 494, 2, ManorPalette.SlateLight.Highlighted(0.1f));
        canvas.Rect(13, Ridge - 1, 494, 2, ManorPalette.Slate);
        canvas.Rect(13, Ridge + 1, 494, 1, ManorPalette.SlateDark);
        for (int x = 18; x < 506; x += 7)
        {
            canvas.Rect(x, Ridge - 8, 1, 5, ManorPalette.Iron);
            canvas.Set(x - 1, Ridge - 6, ManorPalette.Iron);
            canvas.Set(x + 1, Ridge - 6, ManorPalette.Iron);
            canvas.Set(x, Ridge - 9, ManorPalette.IronLight);
        }

        // shadow of the eave on the roof's lower edge and the dark roof slopes toward the sides
        for (int x = 14; x < 506; x++)
        {
            canvas.Set(x, Eave - 3, canvas.Get(x, Eave - 3).Shadowed(0.15f));
        }

        for (int y = Ridge + 2; y < Eave; y++)
        {
            canvas.Set(14, y, ManorPalette.SlateDark);
            canvas.Set(505, y, ManorPalette.SlateDeep);
            canvas.Set(15, y, ManorPalette.SlateLight);
        }
    }

    private void PaintChimney(int centerX, int top, int bottom, int pots)
    {
        ManorParts.Chimney(canvas, centerX - 9, top, bottom, 18, random, pots);
    }

    private void PaintDormer(int centerX, int baseY, int w, bool lit)
    {
        int x = centerX - (w / 2);
        int wallTop = baseY - 24;
        PixelCanvas wall = new(w, 24);
        ManorMaterials.StoneBlocks(wall, 0, 0, w, 24, ManorPalette.Stone, ManorPalette.Mortar, random, 5, 7, 7, 12, 0.08f);
        canvas.Rect(x - 1, wallTop - 1, w + 2, 26, ManorPalette.Outline);
        canvas.Blit(wall, x, wallTop);
        for (int py = wallTop; py < baseY; py++)
        {
            canvas.Set(x + w - 1, py, canvas.Get(x + w - 1, py).Shadowed(0.3f));
            canvas.Set(x + w - 2, py, canvas.Get(x + w - 2, py).Shadowed(0.15f));
        }

        // pointed slate roof
        int roofHeight = (w / 2) + 6;
        int apexY = wallTop - roofHeight;
        for (int py = apexY; py < wallTop + 2; py++)
        {
            float t = (py - apexY) / (float)(roofHeight + 2);
            int half = (int)MathF.Round((t * ((w / 2f) + 3f)) + 0.5f);
            for (int px = centerX - half; px < centerX + half; px++)
            {
                bool leftSide = px < centerX;
                Color tone = ManorPalette.Slate;
                if (((px / 3) + (py / 3)) % 2 == 0)
                {
                    tone = tone.Shadowed(0.08f);
                }

                if (!leftSide)
                {
                    tone = tone.Shadowed(0.25f);
                }

                if (px == centerX - half || px == centerX + half - 1)
                {
                    tone = ManorPalette.Outline;
                }

                canvas.Set(px, py, tone);
            }
        }

        for (int py = apexY; py < wallTop + 2; py++)
        {
            float t = (py - apexY) / (float)(roofHeight + 2);
            int half = (int)MathF.Round((t * ((w / 2f) + 3f)) + 0.5f);
            canvas.Set(centerX - half + 1, py, ManorPalette.SlateLight);
            canvas.Set(centerX - half + 2, py, ManorPalette.SlateLight.Shadowed(0.2f));
        }

        canvas.Rect(centerX, apexY - 5, 1, 6, ManorPalette.IronDark);
        canvas.Set(centerX, apexY - 6, ManorPalette.IronLight);
        canvas.Rect(x - 3, wallTop + 1, w + 6, 2, ManorPalette.Outline);
        canvas.Rect(x - 2, wallTop + 1, w + 4, 1, ManorPalette.StoneLight);
        ManorParts.ArchWindow(canvas, centerX, baseY - 2, 12, 18, 6, lit, random, false, 2, true);
        if (lit)
        {
            Lights.Add(new Rect2I(centerX - 6, baseY - 20, 12, 18));
        }
    }

    private void PaintWalls()
    {
        PixelCanvas upper = new(472, 66);
        ManorMaterials.Bricks(upper, 0, 0, 472, 66, ManorPalette.Brick, ManorPalette.BrickMortar, random, 0.12f);
        // lighter polychrome band of bricks
        for (int px = 0; px < 472; px++)
        {
            for (int py = 33; py < 37; py++)
            {
                if ((px + (py / 4 * 5)) % 10 < 9 && py < 36)
                {
                    upper.Set(px, py, ((px / 10) % 2 == 0 ? ManorPalette.Plaster : ManorPalette.Plaster.Shadowed(0.1f)).Shadowed(py == 35 ? 0.12f : 0f));
                }
                else
                {
                    upper.Set(px, py, ManorPalette.BrickMortar);
                }
            }
        }

        canvas.Blit(upper, 24, Eave);
        PixelCanvas lower = new(472, 66);
        ManorMaterials.StoneBlocks(lower, 0, 0, 472, 66, ManorPalette.Stone, ManorPalette.Mortar, random);
        canvas.Blit(lower, 24, 201);
        // string course with dentils
        canvas.Rect(24, 195, 472, 7, ManorPalette.Outline);
        canvas.Rect(24, 196, 472, 2, ManorPalette.StoneLight.Highlighted(0.2f));
        canvas.Rect(24, 198, 472, 3, ManorPalette.StoneLight);
        canvas.Rect(24, 200, 472, 1, ManorPalette.Stone.Shadowed(0.3f));
        for (int px = 26; px < 494; px += 4)
        {
            canvas.Rect(px, 198, 2, 2, ManorPalette.Stone.Shadowed(0.3f));
        }

        for (int px = 24; px < 496; px++)
        {
            if (px % 2 == 0)
            {
                canvas.Set(px, 201, ManorPalette.Outline.WithAlpha(0.5f));
                canvas.Set(px + 1, 202, ManorPalette.Outline.WithAlpha(0.3f));
            }
        }

        // plinth
        PixelCanvas plinth = new(472, 12);
        ManorMaterials.StoneBlocks(plinth, 0, 0, 472, 12, ManorPalette.StoneDark, ManorPalette.StoneDeep, random, 5, 7, 14, 26, 0.08f);
        canvas.Blit(plinth, 24, Floor);
        canvas.Rect(22, Floor - 1, 476, 1, ManorPalette.Outline);
        canvas.Rect(22, Floor, 476, 2, ManorPalette.Stone.Highlighted(0.1f));
        canvas.Rect(22, Floor + 2, 476, 1, ManorPalette.StoneDark);
        canvas.Rect(22, Floor, 2, 12, ManorPalette.Outline);
        canvas.Rect(496, Floor, 2, 12, ManorPalette.Outline);

        // eave shadow
        for (int y = Eave; y < Eave + 9; y++)
        {
            float amount = 1f - ((y - Eave) / 9f);
            for (int x = 24; x < 496; x++)
            {
                if (amount > ManorParts.Bayer[((y & 1) * 2) + (x & 1)] * 0.9f)
                {
                    canvas.Put(x, y, canvas.Get(x, y).Mixed(ManorPalette.Outline, 0.5f));
                }
            }
        }

        // end quoins
        PaintQuoins(24, Eave, Floor - Eave, 0);
        PaintQuoins(490, Eave, Floor - Eave, 0);
        ManorMaterials.Weather(canvas, 24, Eave, 472, 66, random, 40, ManorPalette.Hex(0x2a2430));
        ManorMaterials.Weather(canvas, 24, 201, 472, 64, random, 30, ManorPalette.Hex(0x2a3a30));
    }

    private void PaintQuoins(int x, int y, int h, int side)
    {
        int cy = y;
        int index = 0;
        while (cy < y + h)
        {
            int bh = index % 2 == 0 ? 8 : 12;
            bh = Math.Min(bh, y + h - cy);
            int bw = index % 2 == 0 ? 6 : 9;
            int bx = side == 0 ? x : x - (bw - 6);
            if (x >= 400 || side == 1)
            {
                bx = x + 6 - bw;
            }

            Color tone = ManorPalette.Vary(ManorPalette.StoneLight, random, 0.06f);
            canvas.Rect(bx, cy, bw, bh, ManorPalette.Outline);
            canvas.Rect(bx + 1, cy + 1, bw - 1, bh - 1, tone);
            canvas.Rect(bx + 1, cy + 1, bw - 1, 1, tone.Highlighted(0.25f));
            canvas.Rect(bx + 1, cy + 1, 1, bh - 1, tone.Highlighted(0.12f));
            canvas.Rect(bx + 1, cy + bh - 1, bw - 1, 1, tone.Shadowed(0.2f));
            canvas.Rect(bx + bw - 1, cy + 1, 1, bh - 1, tone.Shadowed(0.2f));
            canvas.Set(bx + 3, cy + 3, tone.Shadowed(0.12f));
            cy += bh;
            index++;
        }
    }

    private void PaintGutter()
    {
        canvas.Rect(13, Eave - 4, 494, 7, ManorPalette.Outline);
        canvas.Rect(14, Eave - 3, 492, 2, ManorPalette.SlateDark);
        canvas.Rect(14, Eave - 1, 492, 1, ManorPalette.IronLight);
        canvas.Rect(14, Eave, 492, 2, ManorPalette.Iron);
        canvas.Rect(14, Eave + 1, 492, 1, ManorPalette.IronDark);
        for (int x = 20; x < 505; x += 24)
        {
            canvas.Rect(x, Eave - 1, 2, 3, ManorPalette.IronLight);
        }

        foreach (int px in new[] { 187, 331 })
        {
            canvas.Rect(px - 1, Eave + 2, 5, Floor - Eave - 1, ManorPalette.Outline);
            canvas.Rect(px, Eave + 2, 3, Floor - Eave - 2, ManorPalette.Iron);
            canvas.Rect(px, Eave + 2, 1, Floor - Eave - 2, ManorPalette.IronLight);
            canvas.Rect(px + 2, Eave + 2, 1, Floor - Eave - 2, ManorPalette.IronDark);
            for (int y = Eave + 20; y < Floor; y += 30)
            {
                canvas.Rect(px - 1, y, 5, 2, ManorPalette.IronDark);
                canvas.Set(px - 1, y, ManorPalette.IronLight);
            }
        }
    }

    private void PaintBays()
    {
        foreach ((int x0, int x1) in new[] { (36, 152), (368, 484) })
        {
            PaintQuoins(x0, Eave, Floor - Eave, 1);
            PaintQuoins(x1 - 6, Eave, Floor - Eave, 1);
            ShadeColumn(x1 + 1, Eave + 4, Floor - Eave - 4, 5);
        }
    }

    private void PaintCenterBlock()
    {
        PaintQuoins(192, Eave, Floor - Eave, 1);
        PaintQuoins(322, Eave, Floor - Eave, 1);
        ShadeColumn(329, Eave + 4, Floor - Eave - 4, 5);
        // balcony slab above the porch
        canvas.Rect(198, 190, 124, 10, ManorPalette.Outline);
        canvas.Rect(199, 191, 122, 2, ManorPalette.StoneLight.Highlighted(0.2f));
        canvas.Rect(199, 193, 122, 3, ManorPalette.StoneLight);
        canvas.Rect(199, 196, 122, 2, ManorPalette.Stone.Shadowed(0.15f));
        canvas.Rect(199, 198, 122, 1, ManorPalette.StoneDark);
        for (int x = 201; x < 320; x += 5)
        {
            canvas.Rect(x, 196, 3, 2, ManorPalette.Stone.Shadowed(0.35f));
        }
    }

    private void ShadeColumn(int x, int y, int h, int w)
    {
        for (int px = 0; px < w; px++)
        {
            for (int py = 0; py < h; py++)
            {
                float amount = 1f - (px / (float)w);
                if (amount > ManorParts.Bayer[(((y + py) & 1) * 2) + ((x + px) & 1)] * 0.95f)
                {
                    canvas.Put(x + px, y + py, canvas.Get(x + px, y + py).Mixed(ManorPalette.Outline, 0.45f));
                }
            }
        }
    }

    private void PaintGables()
    {
        PaintTimberGable(94, 70, 60);
        PaintTimberGable(426, 70, 60);
        PaintStoneGable(260, 14, 70);
    }

    private void PaintTimberGable(int centerX, int apexY, int halfWidth)
    {
        int baseY = Eave + 4;
        int h = baseY - apexY;
        PixelCanvas panel = new(halfWidth * 2, h);
        panel.Rect(0, 0, panel.Width, panel.Height, ManorPalette.Plaster);
        panel.Speckle(0, 0, panel.Width, panel.Height, ManorPalette.Plaster, random.RandiRange(1, 9999), 0.2f, 0.07f);
        Color timber = ManorPalette.WoodDark;
        int cx = halfWidth;
        // beams
        panel.Rect(0, h - 5, panel.Width, 5, timber);
        panel.Rect(0, h - 5, panel.Width, 1, ManorPalette.WoodLight);
        panel.Rect(0, h - 28, panel.Width, 3, timber);
        foreach (int dx in new[] { -42, -22, 22, 42 })
        {
            panel.Rect(cx + dx - 1, 0, 3, h, timber);
            panel.Rect(cx + dx - 1, 0, 1, h, ManorPalette.Wood);
        }

        panel.Line(cx - 42, h - 28, cx - 22, h - 46, timber, 3);
        panel.Line(cx + 42, h - 28, cx + 22, h - 46, timber, 3);
        panel.Line(cx - 22, h - 28, cx - 42, h - 5, timber, 3);
        panel.Line(cx + 22, h - 28, cx + 42, h - 5, timber, 3);
        // shading on the timber
        for (int py = 0; py < h; py++)
        {
            for (int px = 0; px < panel.Width; px++)
            {
                Color pixel = panel.Get(px, py);
                if (pixel == timber && px % 2 == 1)
                {
                    panel.Set(px, py, timber.Shadowed(0.2f));
                }
            }
        }

        // shadow at top of plaster fields
        for (int px = 0; px < panel.Width; px++)
        {
            for (int py = 0; py < h - 5; py++)
            {
                if (panel.Get(px, py) == ManorPalette.Plaster && (py == h - 29 || py == h - 6 || px % 40 == 0))
                {
                    panel.Set(px, py, ManorPalette.PlasterDark);
                }
            }
        }

        float slope = halfWidth / (float)h;
        ManorMaterials.Stamp(canvas, panel, centerX - halfWidth, apexY, (px, py) => Math.Abs(px - halfWidth + 0.5f) <= (py * slope) + 0.5f);
        PaintRake(centerX, apexY, halfWidth, baseY, false);
        Rect2I window = new(centerX - 9, apexY + 24, 18, 36);
        bool lit = true;
        ManorParts.ArchWindow(canvas, centerX, apexY + 48, 16, 28, 8, lit, random, true, 2, false, ManorPalette.WoodLight);
        Lights.Add(new Rect2I(centerX - 8, apexY + 20, 16, 28));
        _ = window;
    }

    private void PaintStoneGable(int centerX, int apexY, int halfWidth)
    {
        int baseY = Eave + 4;
        int h = baseY - apexY;
        PixelCanvas panel = new(halfWidth * 2, h);
        ManorMaterials.Bricks(panel, 0, 0, panel.Width, h, ManorPalette.Brick, ManorPalette.BrickMortar, random, 0.12f);
        float slope = halfWidth / (float)h;
        ManorMaterials.Stamp(canvas, panel, centerX - halfWidth, apexY, (px, py) => Math.Abs(px - halfWidth + 0.5f) <= (py * slope) + 0.5f);
        PaintRake(centerX, apexY, halfWidth, baseY, true);
        // clock in a stone roundel
        int clockY = apexY + 56;
        canvas.Ellipse(centerX - 14, clockY - 14, 28, 28, ManorPalette.Outline);
        canvas.Ellipse(centerX - 13, clockY - 13, 26, 26, ManorPalette.StoneLight);
        canvas.Ellipse(centerX - 10, clockY - 10, 20, 20, ManorPalette.Stone.Shadowed(0.35f));
        canvas.Ellipse(centerX - 9, clockY - 9, 18, 18, ManorPalette.Hex(0xe6dab4));
        canvas.Ellipse(centerX - 9, clockY - 9, 18, 4, ManorPalette.Hex(0xf2e8c8));
        for (int i = 0; i < 12; i++)
        {
            float angle = i * MathF.PI / 6f;
            int tx = centerX + (int)MathF.Round(MathF.Sin(angle) * 7.5f);
            int ty = clockY - (int)MathF.Round(MathF.Cos(angle) * 7.5f);
            canvas.Set(tx, ty, ManorPalette.WoodDeep);
        }

        canvas.Line(centerX, clockY, centerX + 4, clockY - 4, ManorPalette.WoodDeep);
        canvas.Line(centerX, clockY, centerX - 1, clockY + 5, ManorPalette.WoodDeep);
        canvas.Set(centerX, clockY, ManorPalette.BrassDark);
        for (int i = 0; i < 4; i++)
        {
            canvas.Rect(centerX - 1, clockY - 15 - (i * 0), 2, 1, ManorPalette.StoneLight.Highlighted(0.2f));
        }

        canvas.Set(centerX - 14, clockY, ManorPalette.StoneLight.Highlighted(0.1f));
        // crest shield under the clock
        int shieldY = clockY + 20;
        canvas.Rect(centerX - 8, shieldY - 1, 16, 21, ManorPalette.Outline);
        canvas.Rect(centerX - 7, shieldY, 14, 16, ManorPalette.StoneLight);
        canvas.Rect(centerX - 5, shieldY + 16, 10, 2, ManorPalette.StoneLight);
        canvas.Rect(centerX - 3, shieldY + 18, 6, 1, ManorPalette.StoneLight);
        canvas.Rect(centerX - 6, shieldY + 1, 12, 14, ManorPalette.FabricDark);
        canvas.Rect(centerX - 6, shieldY + 1, 6, 7, ManorPalette.Fabric);
        canvas.Rect(centerX, shieldY + 8, 6, 7, ManorPalette.Fabric);
        canvas.Rect(centerX - 6, shieldY + 1, 12, 1, ManorPalette.FabricLight);
        canvas.Rect(centerX - 1, shieldY + 4, 2, 8, ManorPalette.Brass);
        canvas.Rect(centerX - 3, shieldY + 6, 6, 2, ManorPalette.Brass);
        canvas.Rect(centerX - 7, shieldY + 17, 14, 1, ManorPalette.Outline);
        canvas.Rect(centerX - 3, shieldY + 17, 6, 1, ManorPalette.StoneLight);
        // arched louvre windows flanking the crest
        foreach (int dx in new[] { -34, 34 })
        {
            ManorParts.ArchWindow(canvas, centerX + dx, clockY + 36, 10, 22, 5, true, random, false, 2, true);
            Lights.Add(new Rect2I(centerX + dx - 5, clockY + 14, 10, 22));
        }
    }

    private void PaintRake(int centerX, int apexY, int halfWidth, int baseY, bool stone)
    {
        int h = baseY - apexY;
        float slope = halfWidth / (float)h;
        int band = (int)MathF.Ceiling(slope) + 3;
        for (int py = apexY; py < baseY; py++)
        {
            int half = (int)MathF.Round(((py - apexY) * slope) + 0.5f);
            int xl = centerX - half;
            int xr = centerX + half - 1;
            for (int k = 1; k <= band; k++)
            {
                Color left = ((py + k) % 4 < 2) ? ManorPalette.Slate.Highlighted(0.05f) : ManorPalette.Slate;
                canvas.Set(xl - k, py, k == band ? ManorPalette.Outline : (k == band - 1 ? ManorPalette.SlateLight : left));
                Color right = ((py + k) % 4 < 2) ? ManorPalette.SlateDark : ManorPalette.SlateDark.Shadowed(0.1f);
                canvas.Set(xr + k, py, k == band ? ManorPalette.Outline : (k == band - 1 ? ManorPalette.Slate : right));
            }

            Color trim = stone ? ManorPalette.StoneLight : ManorPalette.WoodLight;
            Color trimDark = stone ? ManorPalette.StoneDark : ManorPalette.Wood;
            canvas.Set(xl, py, trim.Highlighted(0.15f));
            canvas.Set(xl + 1, py, trim);
            canvas.Set(xr, py, trimDark);
            canvas.Set(xr - 1, py, trim.Shadowed(0.15f));
        }

        // finial
        canvas.Rect(centerX - 1, apexY - 10, 2, 11, ManorPalette.IronDark);
        canvas.Rect(centerX - 2, apexY - 7, 4, 2, ManorPalette.Iron);
        canvas.Rect(centerX - 2, apexY - 14, 4, 4, ManorPalette.Outline);
        canvas.Rect(centerX - 1, apexY - 13, 2, 2, ManorPalette.Brass);
        canvas.Set(centerX - 1, apexY - 13, ManorPalette.Glow);
        canvas.Rect(centerX - 1, apexY - 16, 2, 2, ManorPalette.IronDark);
        // shadow below the overhanging rake on the face
        for (int py = apexY + 1; py < baseY; py += 1)
        {
            int half = (int)MathF.Round(((py - apexY) * slope) + 0.5f);
            for (int k = 0; k < 2; k++)
            {
                if ((py + k) % 2 == 0)
                {
                    canvas.Put(centerX - half + 2 + k, py, canvas.Get(centerX - half + 2 + k, py).Mixed(ManorPalette.Outline, 0.35f));
                }
            }
        }

        // eave bracket under base of the gable
        canvas.Rect(centerX - halfWidth - 2, baseY, (halfWidth * 2) + 4, 2, ManorPalette.Outline);
        canvas.Rect(centerX - halfWidth - 1, baseY, (halfWidth * 2) + 2, 1, stone ? ManorPalette.StoneLight : ManorPalette.WoodLight);
    }

    private void Window(int centerX, int bottom, int w, int h, int archHeight, int ring = 3, bool sill = true)
    {
        bool lit = random.Randf() > 0.14f;
        if (lit)
        {
            ManorParts.Halo(canvas, centerX, bottom - (h / 2), (w / 2) + 20, ManorPalette.GlowWarm, 0.34f);
            Lights.Add(new Rect2I(centerX - (w / 2), bottom - h, w, h));
        }

        ManorParts.ArchWindow(canvas, centerX, bottom, w, h, archHeight, lit, random, true, ring, sill);
    }

    private void PaintWindows()
    {
        foreach (int x in new[] { 64, 124 })
        {
            Window(x, 255, 22, 40, 11);
            Window(x, 186, 22, 36, 11);
        }

        foreach (int x in new[] { 396, 456 })
        {
            Window(x, 186, 22, 36, 11);
        }

        foreach (int x in new[] { 172, 348 })
        {
            Window(x, 253, 14, 44, 13, 3, true);
            Window(x, 184, 14, 40, 13, 3, true);
        }

        foreach (int x in new[] { 380, 472 })
        {
            Window(x, 253, 12, 40, 9, 3, true);
        }

        PaintBayWindow();
        // upper balcony French doors and flanking windows
        ManorParts.Halo(canvas, 260, 164, 34, ManorPalette.GlowWarm, 0.3f);
        ManorParts.ArchWindow(canvas, 260, 190, 26, 52, 13, true, random, true, 3, false);
        Lights.Add(new Rect2I(247, 138, 26, 52));
        foreach (int x in new[] { 224, 296 })
        {
            Window(x, 176, 18, 34, 9, 3, true);
        }

        PaintBalustrade();
    }

    private void PaintBalustrade()
    {
        ManorParts.Balustrade(canvas, 202, 176, 116, 16);
        foreach (int x in new[] { 200, 313 })
        {
            canvas.Rect(x - 1, 170, 9, 24, ManorPalette.Outline);
            canvas.Rect(x, 171, 7, 22, ManorPalette.StoneLight);
            canvas.Rect(x, 171, 7, 2, ManorPalette.StoneLight.Highlighted(0.25f));
            canvas.Rect(x + 6, 173, 1, 20, ManorPalette.Stone.Shadowed(0.3f));
            canvas.Rect(x, 175, 1, 18, ManorPalette.StoneLight.Highlighted(0.15f));
            canvas.Rect(x + 2, 166, 3, 4, ManorPalette.StoneLight);
            canvas.Rect(x + 1, 165, 5, 1, ManorPalette.Outline);
            canvas.Rect(x + 3, 164, 1, 1, ManorPalette.Outline);
            canvas.Rect(x + 2, 166, 1, 3, ManorPalette.StoneLight.Highlighted(0.3f));
            canvas.Rect(x + 1, 170, 5, 1, ManorPalette.Stone.Shadowed(0.3f));
        }
    }

    private void PaintBayWindow()
    {
        int x0 = 395;
        int x1 = 457;
        int roofTop = 200;
        int bottom = 256;
        // base
        canvas.Rect(x0 - 3, bottom, x1 - x0 + 6, Floor - bottom + 1, ManorPalette.Outline);
        PixelCanvas baseStone = new(x1 - x0 + 4, Floor - bottom);
        ManorMaterials.StoneBlocks(baseStone, 0, 0, baseStone.Width, baseStone.Height, ManorPalette.StoneLight.Shadowed(0.05f), ManorPalette.Mortar, random, 5, 6, 8, 14);
        canvas.Blit(baseStone, x0 - 2, bottom + 1);
        canvas.Rect(x0 - 3, bottom, x1 - x0 + 6, 2, ManorPalette.StoneLight.Highlighted(0.2f));
        // body panels
        int[] edges = [x0, x0 + 17, x1 - 17, x1];
        for (int i = 0; i < 3; i++)
        {
            int px = edges[i];
            int pw = edges[i + 1] - px;
            canvas.Rect(px - 1, roofTop + 6, pw + 2, bottom - roofTop - 5, ManorPalette.Outline);
            PixelCanvas panel = new(pw, bottom - roofTop - 6);
            ManorMaterials.StoneBlocks(panel, 0, 0, pw, panel.Height, ManorPalette.Stone, ManorPalette.Mortar, random, 6, 8, 8, 14);
            canvas.Blit(panel, px, roofTop + 7);
            if (i == 2)
            {
                ShadeColumn(px, roofTop + 7, panel.Height, pw);
            }
            else if (i == 0)
            {
                ShadeColumn(px + pw - 6, roofTop + 7, panel.Height, 6);
            }
        }

        // windows
        ManorParts.Halo(canvas, 426, 230, 28, ManorPalette.GlowWarm, 0.35f);
        ManorParts.ArchWindow(canvas, 426, bottom - 1, 14, 38, 7, true, random, true, 2, false, ManorPalette.StoneLight);
        Lights.Add(new Rect2I(419, bottom - 39, 14, 38));
        foreach (int x in new[] { 406, 446 })
        {
            ManorParts.ArchWindow(canvas, x, bottom - 1, 8, 32, 4, true, random, false, 2, false, ManorPalette.StoneLight);
            Lights.Add(new Rect2I(x - 4, bottom - 33, 8, 32));
        }

        // mullion columns between panels
        foreach (int x in new[] { x0 + 17, x1 - 17 })
        {
            canvas.Rect(x - 1, roofTop + 7, 3, bottom - roofTop - 6, ManorPalette.StoneLight);
            canvas.Rect(x - 1, roofTop + 7, 1, bottom - roofTop - 6, ManorPalette.StoneLight.Highlighted(0.2f));
            canvas.Rect(x + 1, roofTop + 7, 1, bottom - roofTop - 6, ManorPalette.Stone.Shadowed(0.2f));
        }

        // verdigris roof
        for (int py = 0; py < 8; py++)
        {
            int inset = 8 - py - 1;
            for (int px = x0 - 4 + inset; px < x1 + 4 - inset; px++)
            {
                Color tone = ManorPalette.Hex(0x4c7c68);
                if (py == 0)
                {
                    tone = tone.Highlighted(0.25f);
                }
                else if (py > 5)
                {
                    tone = tone.Shadowed(0.3f);
                }

                if ((px + py) % 5 == 0)
                {
                    tone = tone.Shadowed(0.15f);
                }

                canvas.Set(px, roofTop + py, tone);
            }

            canvas.Set(x0 - 5 + inset, roofTop + py, ManorPalette.Outline);
            canvas.Set(x1 + 4 - inset, roofTop + py, ManorPalette.Outline);
        }

        canvas.Rect(x0 - 3, roofTop + 7, x1 - x0 + 6, 1, ManorPalette.Outline);
        canvas.Rect(x0 - 4, roofTop - 1, x1 - x0 + 8, 1, ManorPalette.Outline);
    }

    private void PaintPorch()
    {
        // dark porch interior
        for (int py = 199; py < Floor; py++)
        {
            for (int px = 205; px < 315; px++)
            {
                canvas.Put(px, py, canvas.Get(px, py).Mixed(ManorPalette.Hex(0x1a1624), 0.58f));
            }
        }

        ManorParts.GrandDoor(canvas, DoorCenterX, Floor, DoorWidth, 62, random);
        Lights.Add(new Rect2I(DoorCenterX - 22, Floor - 62, 44, 18));
        foreach (int cx in new[] { 211, 229, 291, 309 })
        {
            ManorParts.Column(canvas, cx - 4, 199, Floor, 8);
        }

        // keep the slab over the door's keystone
        canvas.Rect(198, 190, 124, 10, ManorPalette.Outline);
        canvas.Rect(199, 191, 122, 2, ManorPalette.StoneLight.Highlighted(0.2f));
        canvas.Rect(199, 193, 122, 3, ManorPalette.StoneLight);
        canvas.Rect(199, 196, 122, 2, ManorPalette.Stone.Shadowed(0.15f));
        canvas.Rect(199, 198, 122, 1, ManorPalette.StoneDark);
        for (int x = 201; x < 320; x += 5)
        {
            canvas.Rect(x, 196, 3, 2, ManorPalette.Stone.Shadowed(0.35f));
        }

        foreach (int x in new[] { 220, 300 })
        {
            ManorParts.Lantern(canvas, x, 204);
            Lanterns.Add(new Vector2I(x, 214));
        }

        // wide steps
        (int x, int y, int w)[] steps = [(200, 267, 120), (194, 271, 132), (188, 275, 144)];
        foreach ((int x, int y, int w) in steps)
        {
            canvas.Rect(x - 1, y, w + 2, 6, ManorPalette.Outline);
            canvas.Rect(x, y, w, 2, ManorPalette.StoneLight.Highlighted(0.15f));
            canvas.Rect(x, y + 2, w, 3, ManorPalette.StoneLight.Shadowed(0.18f));
            canvas.Rect(x, y + 4, w, 1, ManorPalette.StoneDark);
            canvas.Rect(x + w - 3, y + 2, 3, 3, ManorPalette.Stone.Shadowed(0.3f));
            for (int px = x + 3; px < x + w - 3; px += 9)
            {
                canvas.Set(px, y + 3, ManorPalette.StoneDark);
            }
        }

    }

    private void PaintDetails()
    {
        // ivy on the left corner and climbing the bay
        ManorParts.Ivy(canvas, random, 22, 266, 46, 140, 1.1f);
        ManorParts.Ivy(canvas, random, 28, 266, 24, 80, 1.2f);
        for (int i = 0; i < 6; i++)
        {
            ManorParts.Ivy(canvas, random, 24 + random.RandiRange(0, 10), 150 + random.RandiRange(0, 50), 12, 18, 0.5f);
        }

        // weeds at the base of the wall
        for (int i = 0; i < 40; i++)
        {
            int x = random.RandiRange(24, 496);
            if (x > 186 && x < 334)
            {
                continue;
            }

            int h = random.RandiRange(2, 5);
            Color blade = ManorPalette.Vary(ManorPalette.Leaf, random, 0.2f);
            canvas.Rect(x, Height - h, 1, h, blade);
            canvas.Set(x + 1, Height - h + 1, blade.Highlighted(0.2f));
        }
    }
}
