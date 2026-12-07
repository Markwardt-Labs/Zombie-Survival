namespace Markwardt.ZombieSurvival;

/// <summary>Reusable architectural parts of the manor: windows, doors, columns, chimneys, lanterns, ivy.</summary>
internal static class ManorParts
{
    public static readonly float[] Bayer = [0f, 0.5f, 0.75f, 0.25f];

    public static readonly Color[] LitRamp =
    [
        ManorPalette.Hex(0x6a2f24),
        ManorPalette.GlowDim,
        ManorPalette.GlowDeep,
        ManorPalette.GlowWarm,
        ManorPalette.Glow,
        ManorPalette.Hex(0xfff1b8),
    ];

    public static readonly Color[] DarkRamp =
    [
        ManorPalette.Hex(0x161a2a),
        ManorPalette.Hex(0x222b44),
        ManorPalette.Hex(0x32406a),
        ManorPalette.Hex(0x4a5a88),
        ManorPalette.Hex(0x6a7aa6),
    ];

    /// <summary>Picks a ramp color with ordered dithering so bands blend without smooth gradients.</summary>
    public static Color Ramp(Color[] ramp, float value, int px, int py)
    {
        float level = Math.Clamp(value, 0f, 1f) * (ramp.Length - 1);
        int index = (int)level;
        float fraction = level - index;
        if (index >= ramp.Length - 1)
        {
            return ramp[^1];
        }

        return fraction > Bayer[((py & 1) * 2) + (px & 1)] ? ramp[index + 1] : ramp[index];
    }

    /// <summary>Paints the dark glass of a window including lead lines, mullions and curtains.</summary>
    public static void Glass(PixelCanvas canvas, int x, int y, int w, int h, int archHeight, bool lit, RandomNumberGenerator random, bool curtains, int panes = 5)
    {
        // The estate has no power and no lamp behind its glass: every pane paints as dark reflective glass.
        lit = false;
        Color[] ramp = lit ? LitRamp : DarkRamp;
        float centerX = (w - 1) / 2f;
        float focus = h * (0.62f + (random.Randf() * 0.15f));
        float strength = lit ? 0.85f + (random.Randf() * 0.2f) : 0.35f;
        int transom = archHeight + (int)((h - archHeight) * 0.34f);
        for (int py = 0; py < h; py++)
        {
            for (int px = 0; px < w; px++)
            {
                if (!ManorMaterials.InArch(px, py, w, archHeight))
                {
                    continue;
                }

                float dx = (px - centerX) / (w * 0.85f);
                float dy = (py - focus) / (h * 0.85f);
                float value = (1f - MathF.Sqrt((dx * dx) + (dy * dy)) * 1.15f) * strength;
                if (!lit)
                {
                    float streak = ((px + py) % 9) < 2 ? 0.35f : 0f;
                    value = 0.28f + streak - (py * 0.1f / h);
                }

                Color pixel = Ramp(ramp, value + 0.12f, x + px, y + py);
                if (px < 2 || py < 2)
                {
                    pixel = pixel.Shadowed(0.3f);
                }

                canvas.Set(x + px, y + py, pixel);
            }
        }

        Color lead = lit ? ManorPalette.Hex(0x3a2418) : ManorPalette.Hex(0x14161f);
        int paneH = Math.Max(4, (h - archHeight) / 4);
        for (int py = 3; py < h; py += paneH)
        {
            for (int px = 0; px < w; px++)
            {
                if (ManorMaterials.InArch(px, py, w, archHeight))
                {
                    canvas.Set(x + px, y + py, canvas.Get(x + px, y + py).Mixed(lead, 0.6f));
                }
            }
        }

        int paneW = Math.Max(4, w / Math.Max(2, panes / 2));
        for (int px = paneW; px < w - 1; px += paneW)
        {
            for (int py = 0; py < h; py++)
            {
                if (ManorMaterials.InArch(px, py, w, archHeight) && py > 1)
                {
                    canvas.Set(x + px, y + py, canvas.Get(x + px, y + py).Mixed(lead, 0.5f));
                }
            }
        }

        if (curtains && w >= 14)
        {
            for (int py = 0; py < h - 2; py++)
            {
                int drape = py > h * 0.55f ? 2 : 3;
                for (int k = 0; k < drape; k++)
                {
                    foreach (int px in new[] { k, w - 1 - k })
                    {
                        if (ManorMaterials.InArch(px, py, w, archHeight))
                        {
                            Color fabric = ((px + (py / 3)) % 2 == 0) ? ManorPalette.Fabric : ManorPalette.FabricDark;
                            canvas.Set(x + px, y + py, k == 0 ? ManorPalette.FabricLight.Shadowed(0.1f) : fabric);
                        }
                    }
                }
            }
        }

        int mullionTop = 1;
        Color wood = ManorPalette.WoodDark;
        int mid = w / 2;
        for (int py = mullionTop; py < h; py++)
        {
            if (ManorMaterials.InArch(mid, py, w, archHeight))
            {
                canvas.Set(x + mid - 1, y + py, wood);
                canvas.Set(x + mid, y + py, wood.Shadowed(0.2f));
            }
        }

        for (int px = 0; px < w; px++)
        {
            if (ManorMaterials.InArch(px, transom, w, archHeight))
            {
                canvas.Set(x + px, y + transom, wood);
                canvas.Set(x + px, y + transom + 1, wood.Shadowed(0.25f));
            }
        }
    }

    /// <summary>Paints an arched window with a voussoir surround, keystone, sill and dark glass.</summary>
    public static void ArchWindow(PixelCanvas canvas, int centerX, int bottom, int w, int h, int archHeight, bool lit, RandomNumberGenerator random, bool curtains = true, int ring = 3, bool sill = true, Color? stone = null)
    {
        Color stoneColor = stone ?? ManorPalette.StoneLight;
        int x = centerX - (w / 2);
        int top = bottom - h;
        ManorMaterials.FillArch(canvas, x - ring - 1, top - ring - 1, w + (2 * ring) + 2, h + ring + 1, archHeight + ring + 1, ManorPalette.Outline);
        float arcCenterX = x + (w / 2f);
        float arcCenterY = top + archHeight;
        for (int py = top - ring; py < bottom; py++)
        {
            for (int px = x - ring; px < x + w + ring; px++)
            {
                bool outer = ManorMaterials.InArch(px - (x - ring), py - (top - ring), w + (2 * ring), archHeight + ring);
                if (!outer || ManorMaterials.InArch(px - x, py - top, w, archHeight))
                {
                    continue;
                }

                Color color = stoneColor;
                if (py < arcCenterY)
                {
                    int sector = Sector(px, py, arcCenterX, arcCenterY);
                    color = sector % 2 == 0 ? stoneColor : stoneColor.Shadowed(0.1f);
                    if (sector == 4)
                    {
                        color = stoneColor.Highlighted(0.2f);
                    }

                    if (Sector(px + 1, py, arcCenterX, arcCenterY) != sector || Sector(px, py + 1, arcCenterX, arcCenterY) != sector)
                    {
                        color = stoneColor.Shadowed(0.35f);
                    }
                }
                else
                {
                    int block = (py - top) / 7;
                    color = block % 2 == 0 ? stoneColor : stoneColor.Shadowed(0.08f);
                    if ((py - top) % 7 == 6)
                    {
                        color = stoneColor.Shadowed(0.35f);
                    }
                    else if (px == x - ring)
                    {
                        color = color.Highlighted(0.12f);
                    }
                    else if (px == x + w + ring - 1)
                    {
                        color = color.Shadowed(0.22f);
                    }
                }

                canvas.Set(px, py, color);
            }
        }

        Glass(canvas, x, top, w, h, archHeight, lit, random, curtains);
        canvas.Rect(centerX - 2, top - ring - 2, 4, 2, stoneColor.Highlighted(0.15f));
        canvas.Rect(centerX - 2, top - ring - 2, 4, 1, stoneColor.Highlighted(0.3f));
        canvas.Rect(centerX - 3, top - ring - 2, 1, 1, ManorPalette.Outline);
        canvas.Rect(centerX + 2, top - ring - 2, 1, 1, ManorPalette.Outline);
        canvas.Rect(centerX - 2, top - ring - 3, 4, 1, ManorPalette.Outline);

        if (sill)
        {
            int sx = x - ring - 2;
            int sw = w + (2 * ring) + 4;
            canvas.Rect(sx - 1, bottom - 1, sw + 2, 5, ManorPalette.Outline);
            canvas.Rect(sx, bottom, sw, 3, stoneColor);
            canvas.Rect(sx, bottom, sw, 1, stoneColor.Highlighted(0.3f));
            canvas.Rect(sx, bottom + 2, sw, 1, stoneColor.Shadowed(0.32f));
            for (int px = sx + 2; px < sx + sw - 2; px++)
            {
                if ((px + bottom) % 2 == 0)
                {
                    canvas.Set(px, bottom + 4, ManorPalette.Outline.WithAlpha(0.35f));
                    canvas.Set(px, bottom + 5, ManorPalette.Outline.WithAlpha(0.2f));
                }
            }
        }
    }

    /// <summary>Paints the grand double front door under a dark fanlight with a stone surround.</summary>
    public static void GrandDoor(PixelCanvas canvas, int centerX, int bottom, int w, int h, RandomNumberGenerator random)
    {
        int x = centerX - (w / 2);
        int top = bottom - h;
        int fanHeight = 18;
        ManorMaterials.FillArch(canvas, x - 6, top - 6, w + 12, h + 6, fanHeight + 6, ManorPalette.Outline);
        for (int py = top - 5; py < bottom; py++)
        {
            for (int px = x - 5; px < x + w + 5; px++)
            {
                if (!ManorMaterials.InArch(px - (x - 5), py - (top - 5), w + 10, fanHeight + 5) || ManorMaterials.InArch(px - x, py - top, w, fanHeight))
                {
                    continue;
                }

                Color color = ManorPalette.StoneLight;
                float arcCenterY = top + fanHeight;
                if (py < arcCenterY)
                {
                    int sector = Sector(px, py, x + (w / 2f), arcCenterY, 11);
                    color = sector % 2 == 0 ? ManorPalette.StoneLight : ManorPalette.StoneLight.Shadowed(0.1f);
                    if (sector == 5)
                    {
                        color = ManorPalette.StoneLight.Highlighted(0.22f);
                    }

                    if (Sector(px + 1, py, x + (w / 2f), arcCenterY, 11) != sector || Sector(px, py + 1, x + (w / 2f), arcCenterY, 11) != sector)
                    {
                        color = ManorPalette.StoneLight.Shadowed(0.35f);
                    }
                }
                else
                {
                    color = ((py - top) / 8) % 2 == 0 ? ManorPalette.StoneLight : ManorPalette.StoneLight.Shadowed(0.09f);
                    if ((py - top) % 8 == 7)
                    {
                        color = ManorPalette.StoneLight.Shadowed(0.35f);
                    }
                    else if (px == x - 5)
                    {
                        color = color.Highlighted(0.12f);
                    }
                    else if (px >= x + w + 3)
                    {
                        color = color.Shadowed(0.2f);
                    }
                }

                canvas.Set(px, py, color);
            }
        }

        canvas.Rect(centerX - 3, top - 8, 6, 3, ManorPalette.StoneLight.Highlighted(0.2f));
        canvas.Rect(centerX - 3, top - 9, 6, 1, ManorPalette.Outline);

        Glass(canvas, x, top, w, fanHeight, fanHeight, true, random, false, 9);
        for (int px = 0; px < w; px += 1)
        {
            canvas.Set(x + px, top + fanHeight - 1, ManorPalette.WoodDark);
            canvas.Set(x + px, top + fanHeight, ManorPalette.WoodDeep);
        }

        int doorTop = top + fanHeight + 1;
        int doorHeight = bottom - doorTop;
        for (int leaf = 0; leaf < 2; leaf++)
        {
            int lx = x + (leaf * ((w / 2) + 0));
            int lw = (w / 2) - (leaf == 0 ? 0 : 0);
            canvas.Rect(lx, doorTop, lw, doorHeight, ManorPalette.Hex(0x5a2c20));
            canvas.Rect(lx, doorTop, lw, 1, ManorPalette.Hex(0x7a4430));
            canvas.Rect(lx + 1, doorTop, 1, doorHeight, ManorPalette.Hex(0x6c3a28));
            ManorMaterials.Planks(canvas, lx + 1, doorTop + 1, lw - 2, doorHeight - 2, ManorPalette.Hex(0x58301f), random, doorHeight);
            // raised panels
            int panelW = lw - 8;
            int panelH = (doorHeight - 14) / 2;
            for (int row = 0; row < 2; row++)
            {
                int py = doorTop + 4 + (row * (panelH + 3));
                int px = lx + 4;
                canvas.Rect(px, py, panelW, panelH, ManorPalette.Hex(0x41200f).Shadowed(0.1f));
                canvas.Rect(px + 1, py + 1, panelW - 2, panelH - 2, ManorPalette.Hex(0x66382a));
                canvas.Rect(px + 1, py + 1, panelW - 2, 1, ManorPalette.Hex(0x86503a));
                canvas.Rect(px + 1, py + 1, 1, panelH - 2, ManorPalette.Hex(0x7a4632));
                canvas.Rect(px + 1, py + panelH - 2, panelW - 2, 1, ManorPalette.Hex(0x45251a));
                canvas.Rect(px + panelW - 2, py + 2, 1, panelH - 3, ManorPalette.Hex(0x45251a));
                canvas.Rect(px + (panelW / 2) - 1, py + (panelH / 2) - 1, 3, 3, ManorPalette.BrassDark);
                canvas.Set(px + (panelW / 2) - 1, py + (panelH / 2) - 1, ManorPalette.Brass);
            }

            for (int sy = doorTop + 2; sy < bottom - 2; sy += 6)
            {
                int sx = leaf == 0 ? lx + 1 : lx + lw - 2;
                canvas.Set(sx, sy, ManorPalette.Brass);
            }
        }

        canvas.Rect(centerX - 1, doorTop, 2, doorHeight, ManorPalette.Outline);
        canvas.Set(centerX, doorTop + (doorHeight / 2), ManorPalette.IronDark);
        canvas.Set(centerX, doorTop + (doorHeight / 2) + 1, ManorPalette.Iron);
        canvas.Rect(centerX - 5, doorTop + (doorHeight / 2) - 1, 2, 6, ManorPalette.Brass);
        canvas.Rect(centerX + 3, doorTop + (doorHeight / 2) - 1, 2, 6, ManorPalette.Brass);
        canvas.Rect(centerX - 5, doorTop + (doorHeight / 2) + 3, 2, 3, ManorPalette.BrassDark);
        canvas.Rect(centerX + 3, doorTop + (doorHeight / 2) + 3, 2, 3, ManorPalette.BrassDark);
        canvas.Frame(x, doorTop, w, doorHeight, ManorPalette.WoodDeep);
        for (int py = doorTop; py < bottom; py++)
        {
            canvas.Set(x + w - 1, py, ManorPalette.WoodDeep);
        }

        canvas.Rect(x - 4, bottom - 2, w + 8, 2, ManorPalette.StoneDark);
    }

    /// <summary>Paints a round stone column with fluting, capital and base, lit from the left.</summary>
    public static void Column(PixelCanvas canvas, int x, int top, int bottom, int w)
    {
        Color stone = ManorPalette.StoneLight;
        canvas.Rect(x - 1, top - 1, w + 2, bottom - top + 2, ManorPalette.Outline);
        for (int py = top + 4; py < bottom - 5; py++)
        {
            for (int px = 0; px < w; px++)
            {
                Color color = stone;
                if (px == 0)
                {
                    color = stone.Highlighted(0.3f);
                }
                else if (px == 1)
                {
                    color = stone.Highlighted(0.12f);
                }
                else if (px >= w - 2)
                {
                    color = stone.Shadowed(px == w - 1 ? 0.4f : 0.22f);
                }
                else if (px % 3 == 0)
                {
                    color = stone.Shadowed(0.1f);
                }

                canvas.Set(x + px, py, color);
            }
        }

        canvas.Rect(x - 2, top, w + 4, 2, stone.Highlighted(0.2f));
        canvas.Rect(x - 2, top + 2, w + 4, 2, stone);
        canvas.Rect(x - 2, top + 3, w + 4, 1, stone.Shadowed(0.3f));
        canvas.Rect(x - 2, bottom - 5, w + 4, 2, stone.Highlighted(0.1f));
        canvas.Rect(x - 2, bottom - 3, w + 4, 3, stone.Shadowed(0.12f));
        canvas.Rect(x - 2, bottom - 1, w + 4, 1, stone.Shadowed(0.4f));
        canvas.Rect(x - 3, top - 1, w + 6, 1, ManorPalette.Outline);
        canvas.Rect(x - 3, bottom, w + 6, 1, ManorPalette.Outline);
        canvas.Rect(x - 3, top - 1, 1, 6, ManorPalette.Outline);
        canvas.Rect(x + w + 2, top - 1, 1, 6, ManorPalette.Outline);
    }

    /// <summary>Paints a stone balustrade with turned balusters between a rail and a base.</summary>
    public static void Balustrade(PixelCanvas canvas, int x, int top, int w, int h)
    {
        Color stone = ManorPalette.StoneLight;
        canvas.Rect(x - 1, top - 1, w + 2, h + 2, ManorPalette.Outline);
        for (int px = x; px < x + w; px += 1)
        {
            canvas.Set(px, top, stone.Highlighted(0.3f));
            canvas.Set(px, top + 1, stone);
            canvas.Set(px, top + 2, stone.Shadowed(0.25f));
            canvas.Set(px, top + h - 3, stone.Highlighted(0.1f));
            canvas.Set(px, top + h - 2, stone.Shadowed(0.1f));
            canvas.Set(px, top + h - 1, stone.Shadowed(0.35f));
        }

        for (int px = x + 2; px < x + w - 3; px += 6)
        {
            for (int py = top + 3; py < top + h - 3; py++)
            {
                float t = (py - (top + 3)) / (float)Math.Max(1, h - 7);
                int width = 2 + (int)MathF.Round(2f * MathF.Sin(MathF.PI * t));
                int start = px + ((4 - width) / 2);
                canvas.Rect(start, py, width, 1, stone);
                canvas.Set(start, py, stone.Highlighted(0.25f));
                canvas.Set(start + width - 1, py, stone.Shadowed(0.35f));
            }
        }

        for (int px = x + 2; px < x + w - 3; px += 6)
        {
            canvas.Rect(px + 4, top + 3, 2, h - 6, ManorPalette.Outline.WithAlpha(0.45f));
        }
    }

    /// <summary>Paints a brick chimney stack with corbelled cap, stone bands and clay pots.</summary>
    public static void Chimney(PixelCanvas canvas, int x, int top, int bottom, int w, RandomNumberGenerator random, int pots = 2)
    {
        PixelCanvas shaft = new(w, bottom - top);
        ManorMaterials.Bricks(shaft, 0, 0, w, bottom - top, ManorPalette.Brick.Shadowed(0.05f), ManorPalette.BrickMortar, random, 0.12f);
        for (int py = 0; py < shaft.Height; py++)
        {
            shaft.Set(w - 1, py, shaft.Get(w - 1, py).Shadowed(0.35f));
            shaft.Set(w - 2, py, shaft.Get(w - 2, py).Shadowed(0.2f));
            shaft.Set(0, py, shaft.Get(0, py).Highlighted(0.15f));
        }

        for (int px = 0; px < w; px++)
        {
            shaft.Set(px, 14, ManorPalette.Stone.Highlighted(0.1f));
            shaft.Set(px, 15, ManorPalette.Stone.Shadowed(0.2f));
            shaft.Set(px, 16, ManorPalette.StoneDark);
        }

        canvas.Rect(x - 1, top + 8, w + 2, bottom - top - 8, ManorPalette.Outline);
        canvas.Blit(shaft, x, top + 9);
        // corbelled cap
        int capTop = top + 3;
        canvas.Rect(x - 4, capTop - 1, w + 8, 8, ManorPalette.Outline);
        canvas.Rect(x - 3, capTop, w + 6, 2, ManorPalette.StoneLight.Highlighted(0.2f));
        canvas.Rect(x - 3, capTop + 2, w + 6, 2, ManorPalette.StoneLight);
        canvas.Rect(x - 2, capTop + 4, w + 4, 2, ManorPalette.Stone.Shadowed(0.1f));
        canvas.Rect(x - 1, capTop + 6, w + 2, 1, ManorPalette.StoneDark);
        canvas.Rect(x + w + 1, capTop + 1, 2, 5, ManorPalette.Stone.Shadowed(0.3f));
        int potWidth = 5;
        int gap = (w - (pots * potWidth)) / (pots + 1);
        for (int i = 0; i < pots; i++)
        {
            int px = x + gap + (i * (potWidth + gap)) + 1;
            int potTop = top - (i % 2 == 0 ? 3 : 0);
            canvas.Rect(px - 1, potTop - 1, potWidth + 2, capTop - potTop + 2, ManorPalette.Outline);
            Color clay = ManorPalette.Hex(0xa65a38);
            canvas.Rect(px, potTop + 2, potWidth, capTop - potTop - 2, clay);
            canvas.Rect(px, potTop + 2, 1, capTop - potTop - 2, clay.Highlighted(0.25f));
            canvas.Rect(px + potWidth - 1, potTop + 2, 1, capTop - potTop - 2, clay.Shadowed(0.35f));
            canvas.Rect(px - 1, potTop, potWidth + 2, 2, clay.Highlighted(0.1f));
            canvas.Rect(px - 1, potTop + 1, potWidth + 2, 1, clay.Shadowed(0.2f));
            canvas.Rect(px + 1, potTop - 1, potWidth - 2, 1, ManorPalette.Hex(0x1a1418));
        }
    }

    /// <summary>Paints a hanging iron lantern, dead and unlit with dark glass. The halo argument is ignored.</summary>
    public static void Lantern(PixelCanvas canvas, int centerX, int top, bool halo = true)
    {
        _ = halo;
        canvas.Rect(centerX, top, 1, 4, ManorPalette.IronDark);
        canvas.Rect(centerX - 3, top + 3, 7, 2, ManorPalette.Outline);
        canvas.Rect(centerX - 2, top + 3, 5, 1, ManorPalette.IronLight);
        canvas.Rect(centerX - 3, top + 5, 7, 10, ManorPalette.Outline);
        canvas.Rect(centerX - 2, top + 6, 5, 8, ManorPalette.Hex(0x161a2a));
        canvas.Rect(centerX - 2, top + 6, 1, 4, ManorPalette.Hex(0x32406a));
        canvas.Set(centerX - 1, top + 7, ManorPalette.Hex(0x4a5a88));
        canvas.Rect(centerX, top + 6, 1, 8, ManorPalette.Iron);
        canvas.Rect(centerX - 3, top + 15, 7, 2, ManorPalette.Outline);
        canvas.Rect(centerX - 2, top + 15, 5, 1, ManorPalette.Iron);
        canvas.Rect(centerX - 1, top + 17, 3, 1, ManorPalette.Outline);
    }

    /// <summary>Lays a dithered warm halo over what is already painted, using only whole pixel blends.</summary>
    public static void Halo(PixelCanvas canvas, int centerX, int centerY, int radius, Color color, float strength)
    {
        for (int py = centerY - radius; py <= centerY + radius; py++)
        {
            for (int px = centerX - radius; px <= centerX + radius; px++)
            {
                float distance = MathF.Sqrt(((px - centerX) * (px - centerX)) + ((py - centerY) * (py - centerY))) / radius;
                if (distance >= 1f)
                {
                    continue;
                }

                Color below = canvas.Get(px, py);
                if (below.A < 0.5f)
                {
                    continue;
                }

                float amount = (1f - distance) * strength;
                float threshold = Bayer[((py & 1) * 2) + (px & 1)] * 0.4f;
                if (amount * 1.6f > threshold + 0.02f)
                {
                    canvas.Put(px, py, below.Mixed(color, Math.Min(0.5f, amount)));
                }
            }
        }
    }

    /// <summary>Paints an ivy mass that climbs a wall edge with leaves and vines.</summary>
    public static void Ivy(PixelCanvas canvas, RandomNumberGenerator random, int x, int bottom, int width, int height, float density)
    {
        int leaves = (int)(width * height * density);
        for (int i = 0; i < leaves; i++)
        {
            float t = MathF.Pow(random.Randf(), 0.7f);
            int py = bottom - (int)(t * height);
            float reach = width * (1f - (t * 0.8f)) * (0.35f + (random.Randf() * 0.65f));
            int px = x + (int)(random.Randf() * reach * (0.6f + (random.Randf() * 0.4f)));
            Color leaf = ManorPalette.Vary(ManorPalette.Leaf, random, 0.18f);
            canvas.Set(px, py, leaf.Shadowed(0.35f));
            canvas.Set(px + 1, py, leaf.Shadowed(0.2f));
            canvas.Set(px, py - 1, leaf);
            canvas.Set(px + 1, py - 1, leaf.Highlighted(0.1f));
            canvas.Set(px - 1, py - 1, leaf.Highlighted(0.22f));
            canvas.Set(px, py - 2, leaf.Highlighted(random.Randf() < 0.4f ? 0.3f : 0.12f));
        }
    }

    private static int Sector(int px, int py, float centerX, float centerY, int count = 9)
    {
        float angle = MathF.Atan2(centerY - py, px - centerX);
        if (angle < 0f)
        {
            angle += MathF.PI * 2f;
        }

        float t = Math.Clamp(angle / MathF.PI, 0f, 0.9999f);
        return (int)(t * count);
    }
}
