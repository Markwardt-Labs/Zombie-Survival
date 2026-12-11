namespace Markwardt.ZombieSurvival;

/// <summary>The dressings of the fence pieces: rust, bent and snapped bars, ivy, weeds and rags on the railings, patches, burst bags and tarps on the barricade, the narrow runs down the sides of the yard and the worn pillars.</summary>
internal static partial class ManorFences
{
    private static readonly Color ivy = ManorPalette.Hex(0x3f6038);

    private static readonly Color rust = ManorPalette.Hex(0x8a4a2a);

    /// <summary>A front segment of a level in one of its dressings; dressing 0 is the plain <see cref="Segment"/>.</summary>
    public static PixelCanvas Dressed(int level, int variant, RandomNumberGenerator random)
    {
        PixelCanvas canvas = Segment(level, random);
        if (variant == 0)
        {
            return canvas;
        }

        if (level == 2)
        {
            DressBarricade(canvas, variant, random);
        }
        else
        {
            DressRailing(canvas, level, variant, random);
        }

        return canvas;
    }

    /// <summary>A piece of the fence running front to back down a side of the yard, 16 by 62: its foot covers <see cref="ManorFencePlan.SideStep"/> px of ground and the iron stands over it.</summary>
    public static PixelCanvas Side(int level, int variant, RandomNumberGenerator random)
    {
        int step = ManorFencePlan.SideStep;
        int rise = level == 2 ? 24 : 34;
        PixelCanvas canvas = new(16, step + 34);
        int foot = canvas.Height - step;

        // The stone kerb along the ground.
        canvas.Rect(3, foot, 10, step, ManorPalette.StoneDark.Highlighted(0.1f));
        canvas.Rect(3, foot, 1, step, ManorPalette.Stone.Highlighted(0.15f));
        canvas.Rect(12, foot, 1, step, ManorPalette.StoneDeep);
        for (int y = foot; y < canvas.Height; y += step / 2)
        {
            canvas.Rect(3, y, 10, 1, ManorPalette.StoneDeep);
            canvas.Set(5 + random.RandiRange(0, 5), y + random.RandiRange(3, 10), ManorPalette.Stone);
        }

        if (level == 2)
        {
            // A wall of sandbags seen along its length, each course lapping the one behind.
            for (int depth = 0; depth < step; depth += 7)
            {
                int y = foot - rise + depth;
                int x = 2 + ((depth / 7) % 2);
                Color bag = ManorPalette.Vary(ManorPalette.Hex(0xa89868), random, 0.1f);
                canvas.Ellipse(x, y, 12, 11, ManorPalette.Outline);
                canvas.Ellipse(x + 1, y + 1, 10, 9, bag.Shadowed(0.2f));
                canvas.Ellipse(x + 1, y + 1, 10, 7, bag);
                canvas.Rect(x + 3, y + 2, 5, 1, bag.Highlighted(0.25f));
                canvas.Set(x + 6, y + 5, bag.Shadowed(0.35f));
                canvas.Set(x + 7, y + 4, bag.Shadowed(0.25f));
            }

            // The face of the wall under the nearest bags, down to the kerb.
            canvas.Rect(3, foot + step - rise + 4, 10, rise - 10, ManorPalette.WoodDark);
            for (int x = 4; x < 12; x += 3)
            {
                canvas.Rect(x, foot + step - rise + 4, 2, rise - 10, ManorPalette.Wood);
            }
        }
        else
        {
            // Bars from the far end of the piece to the near, so each nearer one stands over the one behind.
            for (int depth = 0; depth < step; depth += 7)
            {
                int bottom = foot + depth + 4;
                int top = bottom - rise;
                canvas.Rect(7, top + 3, 2, rise - 3, ManorPalette.Iron);
                canvas.Rect(7, top + 3, 1, rise - 3, ManorPalette.IronLight.Shadowed(0.1f));
                canvas.Rect(7, top, 2, 3, ManorPalette.Hex(0x9a9ab0));
                canvas.Rect(5, top + 3, 6, 2, ManorPalette.IronDark);
                canvas.Set(5, top + 3, ManorPalette.IronLight);
                canvas.Set(10, top + 3, ManorPalette.IronLight);
                canvas.Rect(9, top + 5, 1, rise - 5, ManorPalette.Outline);
            }

            canvas.Rect(5, foot - 22, 1, step, ManorPalette.IronDark);
            canvas.Rect(10, foot - 22, 1, step, ManorPalette.IronDark);
            if (level == 1)
            {
                for (int depth = 0; depth < step; depth += 7)
                {
                    int y = foot - rise + depth;
                    Color wire = ManorPalette.Hex(0xb0b0c4);
                    canvas.Line(4, y + 2, 7, y - 2, wire);
                    canvas.Line(8, y - 2, 11, y + 2, ManorPalette.IronLight);
                    canvas.Line(11, y + 3, 8, y + 6, ManorPalette.IronDark);
                    canvas.Set(3, y + 2, wire);
                    canvas.Set(12, y + 2, wire);
                }
            }
        }

        switch (variant)
        {
            case 1:
                // Ivy up the kerb and a bar or two.
                Leaves(canvas, 3, foot + random.RandiRange(2, 8), 10, 14, 26, random);
                Leaves(canvas, 5, foot - 10, 6, 14, 10, random);
                break;
            case 2:
                for (int i = 0; i < 14; i++)
                {
                    canvas.Set(7 + random.RandiRange(0, 1), foot - rise + 6 + random.RandiRange(0, step + rise - 14), rust);
                }

                canvas.Rect(7, foot - 6, 2, 5, rust.Shadowed(0.15f));
                break;
            case 3:
                Tuft(canvas, 3, canvas.Height - random.RandiRange(4, 14), random);
                Tuft(canvas, 11, canvas.Height - random.RandiRange(10, 22), random);
                break;
        }

        return canvas;
    }

    private static void DressRailing(PixelCanvas canvas, int level, int variant, RandomNumberGenerator random)
    {
        int bar = (random.RandiRange(2, 5) * 4) + 1;
        switch (variant)
        {
            case 1:
                // Flaking rust down a run of bars.
                for (int i = 0; i < 60; i++)
                {
                    int x = Math.Clamp(bar + random.RandiRange(-9, 9), 0, 31);
                    int y = random.RandiRange(13, 42);
                    if (canvas.Get(x, y).A > 0.5f)
                    {
                        canvas.Set(x, y, i % 3 == 0 ? rust.Highlighted(0.15f) : rust);
                        if (i % 4 == 0 && canvas.Get(x, y + 1).A > 0.5f)
                        {
                            canvas.Set(x, y + 1, rust.Shadowed(0.2f));
                        }
                    }
                }

                break;
            case 2:
                // A bar bowed out by something that leant on it.
                canvas.Erase(bar - 1, 23, 4, 13);
                canvas.Line(bar, 22, bar + 3, 29, ManorPalette.Iron, 2);
                canvas.Line(bar + 3, 29, bar, 36, ManorPalette.Iron, 2);
                canvas.Line(bar, 22, bar + 3, 29, ManorPalette.IronLight);
                break;
            case 3:
                // A snapped bar, its head hanging from a twist of wire.
                int clear = level == 0 ? 6 : 14;
                canvas.Erase(bar - 1, clear, 4, 20 - clear);
                canvas.Erase(bar - 1, 23, 4, 8);
                canvas.Set(bar, 31, ManorPalette.IronLight);
                canvas.Set(bar + 1, 30, ManorPalette.Hex(0xc0c0d4));
                canvas.Line(bar + 1, 23, bar + 3, 31, ManorPalette.IronDark);
                canvas.Rect(bar + 2, 31, 2, 3, ManorPalette.Iron);
                canvas.Rect(bar - 1, 21, 4, 2, ManorPalette.Hex(0xb08a4a));
                break;
            case 4:
                Leaves(canvas, bar - 7, 34, 18, 12, 46, random);
                Leaves(canvas, bar - 3, 20, 10, 18, 24, random);
                break;
            default:
                Tuft(canvas, bar - 5, 44, random);
                Tuft(canvas, bar + 6, 45, random);

                // A rag tied to the top rail, faded and torn.
                Color cloth = ManorPalette.Vary(ManorPalette.Hex(random.Randf() < 0.5f ? 0x8a3a3a : 0x9a9078), random, 0.1f);
                int knot = level == 0 ? 15 : 21;
                canvas.Rect(bar - 1, knot - 1, 4, 3, cloth.Shadowed(0.2f));
                canvas.Rect(bar, knot + 2, 4, 6, cloth);
                canvas.Rect(bar + 1, knot + 8, 3, 3, cloth);
                canvas.Rect(bar + 3, knot + 11, 1, 3, cloth.Shadowed(0.1f));
                canvas.Rect(bar, knot + 2, 1, 6, cloth.Highlighted(0.2f));
                break;
        }
    }

    private static void DressBarricade(PixelCanvas canvas, int variant, RandomNumberGenerator random)
    {
        switch (variant)
        {
            case 1:
                // A sheet of corrugated iron nailed over the planks.
                int x = random.RandiRange(3, 9);
                canvas.Rect(x, 13, 20, 15, ManorPalette.Outline);
                for (int i = 0; i < 18; i++)
                {
                    Color rib = ManorPalette.Hex(0x6a6e80);
                    canvas.Rect(x + 1 + i, 14, 1, 13, i % 3 == 0 ? rib.Highlighted(0.22f) : (i % 3 == 2 ? rib.Shadowed(0.25f) : rib));
                }

                for (int i = 0; i < 18; i++)
                {
                    canvas.Set(x + 1 + random.RandiRange(0, 17), 20 + random.RandiRange(0, 6), rust);
                }

                break;
            case 2:
                // A burst bag, its sand run down over the planks.
                Color sand = ManorPalette.Hex(0xc8b478);
                int tear = random.RandiRange(8, 22);
                canvas.Rect(tear - 3, 9, 7, 2, ManorPalette.Outline);
                for (int row = 0; row < 16; row++)
                {
                    int half = 1 + (row / 5);
                    for (int px = tear - half; px <= tear + half; px++)
                    {
                        if (random.Randf() < 0.75f - (row * 0.02f))
                        {
                            canvas.Set(px, 10 + row, random.Randf() < 0.3f ? sand.Shadowed(0.2f) : sand);
                        }
                    }
                }

                break;
            case 3:
                // A tarp thrown over the bags and tied down.
                Color tarp = ManorPalette.Vary(ManorPalette.Hex(random.Randf() < 0.5f ? 0x46606a : 0x586040), random, 0.08f);
                int left = random.RandiRange(1, 6);
                canvas.Rect(left, 1, 24, 14, tarp);
                canvas.Rect(left, 1, 24, 2, tarp.Highlighted(0.2f));
                for (int i = 0; i < 24; i++)
                {
                    int hang = (int)MathF.Round(2f + (MathF.Sin(i * 0.7f) * 2f));
                    canvas.Rect(left + i, 15, 1, hang, tarp.Shadowed(0.12f));
                    canvas.Set(left + i, 15 + hang, tarp.Shadowed(0.4f));
                }

                canvas.Line(left + 7, 3, left + 5, 16, tarp.Shadowed(0.3f));
                canvas.Line(left + 17, 3, left + 19, 17, tarp.Shadowed(0.3f));
                canvas.Line(left + 1, 17, left + 1, 24, ManorPalette.Hex(0xb08a4a));
                break;
            case 4:
                Leaves(canvas, random.RandiRange(0, 8), 30, 22, 18, 60, random);
                Leaves(canvas, random.RandiRange(10, 20), 18, 10, 14, 20, random);
                break;
            default:
                // Scorch from a fire thrown at the wall.
                int at = random.RandiRange(8, 22);
                for (int i = 0; i < 150; i++)
                {
                    float up = random.Randf();
                    int px = at + (int)((random.Randf() - 0.5f) * 18f * (1f - (up * 0.6f)));
                    int py = 44 - (int)(up * 32f);
                    Color under = canvas.Get(Math.Clamp(px, 0, 31), py);
                    if (under.A > 0.5f)
                    {
                        canvas.Set(Math.Clamp(px, 0, 31), py, under.Shadowed(0.45f));
                    }
                }

                break;
        }
    }

    // A loose mass of small leaves, thickest in its middle and its foot.
    private static void Leaves(PixelCanvas canvas, int x, int y, int width, int height, int count, RandomNumberGenerator random)
    {
        for (int i = 0; i < count; i++)
        {
            float up = random.Randf() * random.Randf();
            int py = y + height - 2 - (int)(up * height);
            int px = x + (width / 2) + (int)((random.Randf() - 0.5f) * width * (1f - (up * 0.7f)));
            Color leaf = ManorPalette.Vary(ivy, random, 0.22f);
            if (px >= 0 && px < canvas.Width - 1 && py >= 0 && py < canvas.Height - 1)
            {
                canvas.Set(px, py, leaf.Highlighted(0.18f));
                canvas.Set(px + 1, py, leaf);
                canvas.Set(px, py + 1, leaf.Shadowed(0.25f));
            }
        }
    }

    // Blades of grass grown up at the foot.
    private static void Tuft(PixelCanvas canvas, int x, int y, RandomNumberGenerator random)
    {
        for (int i = -3; i <= 3; i++)
        {
            int px = x + i;
            if (px < 0 || px >= canvas.Width)
            {
                continue;
            }

            Color blade = ManorPalette.Vary(ManorPalette.Hex(0x667a3a), random, 0.2f);
            int tall = random.RandiRange(2, 8 - Math.Abs(i));
            for (int row = 0; row < tall && y - row >= 0 && y - row < canvas.Height; row++)
            {
                canvas.Set(px, y - row, row == tall - 1 ? blade.Highlighted(0.2f) : blade);
            }
        }
    }
}
